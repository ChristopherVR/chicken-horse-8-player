<#
.SYNOPSIS
    Downloads the BepInEx version that the mod is made for, checks it, and returns the path of the zip.
#>
[CmdletBinding()]
param([Parameter(Mandatory)][string]$Folder)
$ErrorActionPreference = 'Stop'

$url = 'https://github.com/BepInEx/BepInEx/releases/download/v5.4.23.6/BepInEx_win_x64_5.4.23.6.zip'
$hash = '6c57a714a892efb4e9e1fef63d608a3391f30ec984031c465404e4ee381a0755'

New-Item -ItemType Directory -Force $Folder | Out-Null
$zip = Join-Path $Folder (Split-Path $url -Leaf)
if (-not (Test-Path $zip) -or (Get-FileHash $zip).Hash -ne $hash) { Invoke-WebRequest $url -OutFile $zip }
if ((Get-FileHash $zip).Hash -ne $hash) { throw 'The BepInEx download does not match the expected hash.' }
$zip
