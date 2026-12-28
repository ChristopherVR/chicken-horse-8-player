<#
.SYNOPSIS
    Removes the mod from a game folder, whichever edition it is. Keeps its settings.
.PARAMETER WithBepInEx
    Removes BepInEx too, with every other mod in it.
#>
[CmdletBinding(SupportsShouldProcess)]
param([Parameter(Mandatory)][string]$GameDir, [switch]$WithBepInEx)
$ErrorActionPreference = 'Stop'

$own = @('UchMorePlayers/*.dll', 'UchMorePlayers/*.log', 'UchMorePlayers/*.txt', 'UchMorePlayers*.dll', 'UchMorePlayers*.log', 'UchMorePlayers.licenses.txt', 'BepInEx/plugins/MorePlayers')
$loader = @('winhttp.dll', 'doorstop_config.ini', '.doorstop_version')
$config = Join-Path $GameDir 'doorstop_config.ini'
$startsOnlyThisMod = (Test-Path $config) -and (Select-String $config -Pattern '^target_assembly\s*=\s*UchMorePlayers' -Quiet)
if ($startsOnlyThisMod -or $WithBepInEx) { $own += $loader }
if ($WithBepInEx) { $own += 'BepInEx' }

$own | ForEach-Object { Join-Path $GameDir $_ } | Where-Object { Test-Path $_ } | ForEach-Object { Remove-Item $_ -Recurse -Force }
