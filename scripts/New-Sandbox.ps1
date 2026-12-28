<#
.SYNOPSIS
    Makes a separate copy of the game for the test harness, with BepInEx installed.
.DESCRIPTION
    The copy is renamed inside its Unity settings, so it uses its own save folder and registry
    key. The installed game and its saves are never touched.
#>
[CmdletBinding()]
param(
    [string]$GameDir = 'C:\Program Files (x86)\Steam\steamapps\common\Ultimate Chicken Horse',
    [string]$Sandbox = (Join-Path $PSScriptRoot '..\.sandbox\game')
)
$ErrorActionPreference = 'Stop'

$bepInExUrl = 'https://github.com/BepInEx/BepInEx/releases/download/v5.4.23.6/BepInEx_win_x64_5.4.23.6.zip'
$bepInExHash = '6c57a714a892efb4e9e1fef63d608a3391f30ec984031c465404e4ee381a0755'
$oldName = 'Ultimate Chicken Horse'
$newName = 'Ultimate Chicken Tests' # Must be as long as the old name: it is patched in place.

if (-not (Test-Path "$GameDir\UltimateChickenHorse.exe")) { throw "No game at '$GameDir'. Pass -GameDir." }
$Sandbox = [IO.Path]::GetFullPath($Sandbox)

robocopy $GameDir $Sandbox /E /XD BepInEx /NFL /NDL /NJH /NJS /NP /MT:16 | Out-Null
if ($LASTEXITCODE -ge 8) { throw "Copying the game failed (robocopy $LASTEXITCODE)." }
$global:LASTEXITCODE = 0

$zip = Join-Path (Split-Path $Sandbox) (Split-Path $bepInExUrl -Leaf)
if (-not (Test-Path $zip) -or (Get-FileHash $zip).Hash -ne $bepInExHash) { Invoke-WebRequest $bepInExUrl -OutFile $zip }
if ((Get-FileHash $zip).Hash -ne $bepInExHash) { throw 'The BepInEx download does not match the expected hash.' }
Expand-Archive $zip $Sandbox -Force

# Lets the copy start without going through the Steam client's launcher.
Set-Content "$Sandbox\steam_appid.txt" '386940' -NoNewline

$settings = "$Sandbox\UltimateChickenHorse_Data\globalgamemanagers"
$latin1 = [Text.Encoding]::GetEncoding(28591)
$text = $latin1.GetString([IO.File]::ReadAllBytes($settings))
if (-not $text.Contains($newName)) {
    if (-not $text.Contains($oldName)) { throw 'Could not find the product name to isolate the saves.' }
    [IO.File]::WriteAllBytes($settings, $latin1.GetBytes($text.Replace($oldName, $newName)))
}
$appInfo = "$Sandbox\UltimateChickenHorse_Data\app.info"
[IO.File]::WriteAllText($appInfo, [IO.File]::ReadAllText($appInfo).Replace($oldName, $newName))

Write-Host "Sandbox ready at $Sandbox"
