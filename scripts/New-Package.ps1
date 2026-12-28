<#
.SYNOPSIS
    Makes the zip of a release: the mod, BepInEx and the licenses. Unpacked in the game folder, it is
    all that a player needs. Builds without the game.
.EXAMPLE
    ./scripts/New-Package.ps1 -Version 0.1.5
#>
[CmdletBinding()]
param(
    [Parameter(Mandatory)][ValidatePattern('^\d+\.\d+\.\d+$')][string]$Version,
    [string]$OutputFolder = (Join-Path $PSScriptRoot '../artifacts')
)
$ErrorActionPreference = 'Stop'
$repo = Split-Path $PSScriptRoot
$staging = Join-Path $OutputFolder 'package'
$plugin = Join-Path $staging 'BepInEx/plugins/MorePlayers'
$zip = Join-Path $OutputFolder "UchMorePlayers-$Version.zip"

dotnet build "$repo/src/MorePlayers" -c Release -p:UseGameStubs=true -p:Version=$Version --nologo
if ($LASTEXITCODE) { throw 'The build failed.' }

# Start empty, so that nothing of an earlier package comes along.
if (Test-Path $staging) { Remove-Item $staging -Recurse -Force }
New-Item -ItemType Directory $plugin | Out-Null
Expand-Archive (& "$PSScriptRoot/Get-BepInEx.ps1" $OutputFolder) $staging -Force
# Only what the game loads. The .xml files are documentation for programmers.
Remove-Item (Join-Path $staging 'changelog.txt'), (Join-Path $staging 'BepInEx/core/*.xml')
Copy-Item "$repo/src/MorePlayers/bin/Stubs/UchMorePlayers.dll" $plugin
Get-ChildItem "$repo/third-party" | Sort-Object { $_.Extension -ne '.md' }, Name | ForEach-Object { "===== $($_.BaseName) =====`n"; Get-Content $_ -Raw } |
    Set-Content (Join-Path $plugin 'LICENSES.txt')

# Not Compress-Archive: it leaves out files that start with a dot on Linux.
if (Test-Path $zip) { Remove-Item $zip }
[IO.Compression.ZipFile]::CreateFromDirectory([IO.Path]::GetFullPath($staging), [IO.Path]::GetFullPath($zip), [IO.Compression.CompressionLevel]::SmallestSize, $false)
"Packed $zip"
