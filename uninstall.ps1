# Takes the theme away and puts back what was there before install.ps1. Lively Wallpaper stays installed, and the data folder of the dock stays too.
#   This folder may be deleted afterwards.
$ErrorActionPreference = 'Stop'
. "$PSScriptRoot\tools\common.ps1"; $tools = "$Root\tools"
if ($PSVersionTable.PSVersion.Major -gt 5) { throw 'Run this with Windows PowerShell 5.1: powershell.exe -NoProfile -ExecutionPolicy Bypass -File uninstall.ps1' }
& "$tools\autostart.ps1" -Remove; Stop-Mine
# Icons hidden with the chooser would stay hidden without it.
if ((Test-Path "$State\icon-places.txt") -and (Test-Path "$Root\programs\chooser\theme-chooser.exe")) { Start-Process "$Root\programs\chooser\theme-chooser.exe" '--icons on' -Wait }
& "$tools\dock.ps1" -Remove
$lively = Get-Lively
if ($lively -and (Get-Process Lively -ErrorAction SilentlyContinue)) { & $lively closewp --monitor -1; Start-Sleep 2 }
# Only the copies switch.ps1 made in Lively's library.
foreach ($d in Get-ChildItem "$Root\wallpapers\moving" -Directory) { $c = "$env:LOCALAPPDATA\Lively Wallpaper\Library\wallpapers\cs-" + $d.Name.ToLower().Replace(' ', '-'); if (Test-Path $c) { Remove-Item $c -Recurse -Force } }
if (Test-Path "$State\lively-start.on") { [void](Set-LivelyStart $true) }
if (Test-Path "$State\icon-font.txt") { try { & "$tools\icon-font.ps1" -Undo | Out-Null } catch { } }
if (Test-Path "$State\icons.on") { & "$tools\icons.ps1" -Undo | Out-Null }
if (Test-Path "$State\lockscreen.on") { & "$tools\lockscreen.ps1" -Undo | Out-Null }
if (Test-Path "$State\windows-before.json") {
  $b = Get-Text "$State\windows-before.json" | ConvertFrom-Json
  if ($null -ne $b.light) { Set-ItemProperty $Colours SystemUsesLightTheme ([int]$b.light) -Type DWord }
  if ($b.wallpaper -and (Test-Path $b.wallpaper)) { & "$tools\set-wall.ps1" -Path $b.wallpaper | Out-Null }
}
Remove-Item $State -Recurse -Force -ErrorAction SilentlyContinue
'Uninstalled. Lively Wallpaper is still there; remove it in the settings of Windows if you want.'
