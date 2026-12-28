<#
.SYNOPSIS
    Builds the mod and copies it into the installed game. Needs BepInEx 5 (x64) there already.
.EXAMPLE
    ./scripts/Install-Mod.ps1
.EXAMPLE
    ./scripts/Install-Mod.ps1 -Uninstall
#>
[CmdletBinding(SupportsShouldProcess)]
param(
    [string]$GameDir = 'C:\Program Files (x86)\Steam\steamapps\common\Ultimate Chicken Horse',
    [switch]$Uninstall
)
$ErrorActionPreference = 'Stop'
$repo = Split-Path $PSScriptRoot
$target = "$GameDir\BepInEx\plugins\MorePlayers"

if ($Uninstall) {
    if (Test-Path $target) { Remove-Item "$target\UchMorePlayers*.dll" }
    "Removed the mod from $target"
    return
}

if (-not (Test-Path "$GameDir\BepInEx\core\BepInEx.dll")) {
    throw "BepInEx is not installed in '$GameDir'. Unpack BepInEx_win_x64_5.4.23.6.zip there first: https://github.com/BepInEx/BepInEx/releases/tag/v5.4.23.6"
}

dotnet build "$repo\src\MorePlayers" -c Release -v q --nologo
if ($LASTEXITCODE) { throw 'The build failed.' }
New-Item -ItemType Directory -Force $target | Out-Null
Copy-Item "$repo\src\MorePlayers\bin\Release\netstandard2.1\UchMorePlayers*.dll" $target
"Installed in $target. The limit is in BepInEx\config\christophervr.uch.moreplayers.cfg after the first start."
