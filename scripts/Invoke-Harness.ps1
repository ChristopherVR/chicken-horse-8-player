<#
.SYNOPSIS
    Builds the mod, puts it in the sandbox and plays the game with virtual gamepads.
.EXAMPLE
    ./scripts/Invoke-Harness.ps1 -Levels FARM,PIER
.EXAMPLE
    ./scripts/Invoke-Harness.ps1 -Levels All -Instances 4    # Every level, four games side by side.
.EXAMPLE
    ./scripts/Invoke-Harness.ps1 -Edition BepInEx    # Not the main edition, but the one for BepInEx.
.EXAMPLE
    ./scripts/Invoke-Harness.ps1 -Package UchMorePlayers-0.1.5.zip    # A release instead of your own build.
.EXAMPLE
    ./scripts/Invoke-Harness.ps1 -Players 4 -MaxPlayers 4    # The untouched game, as a baseline.
#>
[CmdletBinding()]
param(
    [ValidateRange(1, 8)][int]$Players = 8,
    [ValidateRange(4, 8)][int]$MaxPlayers = 8,
    [string[]]$Levels = @('FARM'),
    [ValidateRange(1, 6)][int]$Instances = 1,
    [string]$Sandbox = (Join-Path $PSScriptRoot '..\.sandbox\game'),
    [string]$Name = "$Players-of-$MaxPlayers",
    [int]$TimeoutSeconds = 540,
    [ValidateSet('Standalone', 'BepInEx')][string]$Edition = 'Standalone',
    [string]$Package,
    [switch]$SkipBuild
)
$ErrorActionPreference = 'Stop'
$repo = Split-Path $PSScriptRoot
$Sandbox = [IO.Path]::GetFullPath($Sandbox)
if (-not (Test-Path "$Sandbox\UltimateChickenHorse.exe")) { throw 'Run scripts/New-Sandbox.ps1 first.' }

$allLevels = 'FARM', 'ROOFTOPS', 'OLDMANSION', 'WATERFALL', 'PYRAMID', 'WINDMILL', 'METALPLANT', 'ICEBERG', 'DANCEPARTY', 'PIER',
    'BLANKLEVEL', 'JUNGLETEMPLE', 'VOLCANO', 'CRUMBLINGBRIDGE', 'NUCLEARPLANT', 'TRONLEVEL', 'SPACELEVEL', 'BALLROOM',
    'ROLLERCOASTER', 'METRO', 'WATERTOWER', 'RAFT', 'PICTUREFRAME', 'SPACESTATION'
$Levels = @($Levels -split ',')
if ($Levels -contains 'All') { $Levels = $allLevels }
$Instances = [Math]::Min($Instances, $Levels.Count)

if (-not $SkipBuild) {
    dotnet build "$repo\src\MorePlayers.Harness" -c Release -v q --nologo | Out-Host
    if ($LASTEXITCODE) { throw 'The build failed.' }
}
if (-not $Package) { $Package = & "$PSScriptRoot/New-Package.ps1" -Version 0.1.0 -Edition $Edition }

# As for a new player: everything has to come out of the package.
& "$PSScriptRoot/Remove-Mod.ps1" $Sandbox -WithBepInEx
Expand-Archive $Package $Sandbox -Force
$harness = "$repo\src\MorePlayers.Harness\bin\Release\netstandard2.1\UchMorePlayers.Harness.dll"
if (Test-Path "$Sandbox\BepInEx") {
    Copy-Item $harness "$Sandbox\BepInEx\plugins\MorePlayers"
    New-Item -ItemType Directory -Force "$Sandbox\BepInEx\config" | Out-Null
    $settings = "$Sandbox\BepInEx\config\christophervr.uch.moreplayers.cfg"
    $logs = "$Sandbox\BepInEx\LogOutput.log*"
    $start = @()
}
else {
    Copy-Item $harness "$Sandbox\UchMorePlayers"
    $settings = "$Sandbox\UchMorePlayers\UchMorePlayers.cfg"
    $logs = "$Sandbox\UchMorePlayers\*.log"
    $start = '--doorstop-target-assembly', 'UchMorePlayers\UchMorePlayers.Harness.dll' # Starts the mod, then itself.
}
Set-Content $settings "[General]`nMaxPlayers = $MaxPlayers"

$results = "$repo\.sandbox\results\$Name"
if (Test-Path $results) { Remove-Item $results -Recurse -Force }

$games = foreach ($i in 0..($Instances - 1)) {
    $mine = @(for ($l = $i; $l -lt $Levels.Count; $l += $Instances) { $Levels[$l] })
    $out = "$results\$i"
    New-Item -ItemType Directory $out | Out-Null
    $arguments = $start + @(
        '-screen-fullscreen', '0', '-screen-width', '1280', '-screen-height', '720',
        '-logFile', "`"$out\Player.log`"",
        '-harness', "players=$Players", "max=$MaxPlayers", "levels=$($mine -join ',')", "instance=$i", "`"out=$out`""
    )
    $process = Start-Process "$Sandbox\UltimateChickenHorse.exe" $arguments -WorkingDirectory $Sandbox -PassThru

    # Loaders cannot start twice at the same moment, so wait until this game has loaded the mod.
    $loaded = $false
    foreach ($attempt in 1..60) {
        $loaded = (Test-Path "$out\Player.log") -and (Select-String -Path "$out\Player.log" -Pattern 'Stage: ' -SimpleMatch -Quiet)
        if ($loaded -or $process.HasExited) { break }
        Start-Sleep -Milliseconds 500
    }
    if (-not $loaded -and -not $process.HasExited) {
        Write-Warning "The mod did not load for $($mine -join ', '). Stopping that game."
        $process.Kill()
    }
    [pscustomobject]@{ Process = $process; Out = $out; Levels = $mine }
}

$deadline = (Get-Date).AddSeconds($TimeoutSeconds)
$allPassed = $true
foreach ($game in $games) {
    $left = [Math]::Max(1, ($deadline - (Get-Date)).TotalMilliseconds)
    if (-not $game.Process.WaitForExit([int]$left)) {
        $game.Process.Kill()
        Write-Warning "Stopped a game after $TimeoutSeconds seconds."
    }

    if (-not (Test-Path "$($game.Out)\report.json")) {
        $allPassed = $false
        "NO REPORT for $($game.Levels -join ', '). See $($game.Out)\Player.log"
        Select-String -Path $logs -Pattern 'Error' -Context 0, 3 | Out-String
        continue
    }

    $report = Get-Content "$($game.Out)\report.json" -Raw | ConvertFrom-Json
    $failed = @($report.checks | Where-Object { -not $_.passed })
    $good = $report.passed -and $report.checks.Count -gt 0
    $allPassed = $allPassed -and $good
    '{0} {1}: {2} checks, {3} failed, {4} exceptions, {5:n0}s' -f ($good ? 'PASSED' : 'FAILED'), ($report.levels -join ', '), $report.checks.Count, $failed.Count, $report.exceptions.Count, $report.seconds
    $failed | ForEach-Object { "  FAIL [$($_.Stage)] $($_.name): $($_.detail)" }
    if ($report.abortedBecause) { "  ABORTED $($report.abortedBecause)" }
    $report.exceptions | ForEach-Object { "  EXCEPTION $(($_ -split "`n" | Select-Object -First 4) -join ' | ')" }
}

Copy-Item $logs $results -ErrorAction Ignore
"Results: $results"
exit ($allPassed ? 0 : 1)
