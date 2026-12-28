<#
.SYNOPSIS
    Makes the zips of a release and returns their paths. Unpacked in the game folder, either is all that
    a player needs. Builds without the game.
.DESCRIPTION
    Standalone  UchMorePlayers-<version>.zip: the mod starts by itself.
    BepInEx     UchMorePlayers-BepInEx-<version>.zip: the mod is a BepInEx plugin, next to other mods.
.EXAMPLE
    ./scripts/New-Package.ps1 -Version 0.1.5
#>
[CmdletBinding()]
param(
    [Parameter(Mandatory)][ValidatePattern('^\d+\.\d+\.\d+$')][string]$Version,
    [ValidateSet('Standalone', 'BepInEx')][string[]]$Edition = @('Standalone', 'BepInEx'),
    [string]$OutputFolder = (Join-Path $PSScriptRoot '../artifacts')
)
$ErrorActionPreference = 'Stop'
$repo = Split-Path $PSScriptRoot
$OutputFolder = [IO.Path]::GetFullPath($OutputFolder)
$loader = & "$PSScriptRoot/Get-BepInEx.ps1" $OutputFolder

foreach ($name in $Edition) {
    $project = "$repo/src/MorePlayers.$name"
    dotnet build $project -c Release -p:UseGameStubs=true -p:Version=$Version -v q --nologo | Out-Host
    if ($LASTEXITCODE) { throw "Building $name failed." }

    # Start empty, so that nothing of an earlier package comes along.
    $staging = Join-Path $OutputFolder "package/$name"
    if (Test-Path $staging) { Remove-Item $staging -Recurse -Force }
    Expand-Archive $loader $staging -Force

    # Only what the game loads. The .xml files are documentation for programmers.
    if ($name -eq 'BepInEx') {
        Remove-Item "$staging/changelog.txt", "$staging/BepInEx/core/*.xml"
        $target = New-Item -ItemType Directory "$staging/BepInEx/plugins/MorePlayers"
        $zip = Join-Path $OutputFolder "UchMorePlayers-BepInEx-$Version.zip"
    }
    else {
        Get-ChildItem $staging -Force -Exclude winhttp.dll | Remove-Item -Recurse -Force
        Copy-Item "$project/doorstop_config.ini" $staging
        $target = New-Item -ItemType Directory "$staging/UchMorePlayers"
        Copy-Item "$project/bin/Stubs/MonoMod.*.dll", "$project/bin/Stubs/Mono.Cecil.dll" $target
        $zip = Join-Path $OutputFolder "UchMorePlayers-$Version.zip"
    }
    Copy-Item "$project/bin/Stubs/UchMorePlayers.dll" $target
    Get-ChildItem "$repo/third-party" | Sort-Object { $_.Extension -ne '.md' }, Name | ForEach-Object { "===== $($_.BaseName) =====`n"; Get-Content $_ -Raw } |
        Set-Content "$target/UchMorePlayers.licenses.txt"

    # Not Compress-Archive: it leaves out files that start with a dot on Linux.
    if (Test-Path $zip) { Remove-Item $zip }
    [IO.Compression.ZipFile]::CreateFromDirectory($staging, $zip, [IO.Compression.CompressionLevel]::SmallestSize, $false)
    $zip
}
