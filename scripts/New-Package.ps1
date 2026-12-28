<#
.SYNOPSIS
    Builds the mod without the game and packs it into a zip that unpacks into the game folder.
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

New-Item -ItemType Directory -Force $plugin | Out-Null
Copy-Item "$repo/src/MorePlayers/bin/Stubs/UchMorePlayers*.dll" $plugin
Copy-Item "$repo/README.md" $plugin
Compress-Archive (Join-Path $staging 'BepInEx') $zip -Force
"Packed $zip"
