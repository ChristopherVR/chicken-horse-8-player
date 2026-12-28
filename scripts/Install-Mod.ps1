<#
.SYNOPSIS
    Builds the mod and installs it in the game. Replaces the edition that is there.
.EXAMPLE
    ./scripts/Install-Mod.ps1
.EXAMPLE
    ./scripts/Install-Mod.ps1 -Edition BepInEx
.EXAMPLE
    ./scripts/Install-Mod.ps1 -Uninstall
#>
[CmdletBinding(SupportsShouldProcess)]
param(
    [string]$GameDir = 'C:\Program Files (x86)\Steam\steamapps\common\Ultimate Chicken Horse',
    [ValidateSet('Standalone', 'BepInEx')][string]$Edition = 'Standalone',
    [switch]$Uninstall
)
$ErrorActionPreference = 'Stop'
if (-not (Test-Path "$GameDir\UltimateChickenHorse.exe")) { throw "No game at '$GameDir'. Pass -GameDir." }

if (-not $Uninstall) { $package = & "$PSScriptRoot/New-Package.ps1" -Version 0.1.0 -Edition $Edition }
& "$PSScriptRoot/Remove-Mod.ps1" $GameDir
if ($Uninstall) { "Removed the mod from $GameDir"; return }

if ($PSCmdlet.ShouldProcess($GameDir, "Install the $Edition edition")) {
    Expand-Archive $package $GameDir -Force
    "Installed the $Edition edition in $GameDir"
}
