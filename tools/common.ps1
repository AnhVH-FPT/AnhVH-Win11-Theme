# What the scripts share. Loaded with: . "$PSScriptRoot\common.ps1"
$Root = Split-Path $PSScriptRoot; $State = "$Root\state"
$TaskName = 'AnhVH-Win11-Theme'
# The dock, built from shell\ (its data folder keeps its settings).
$Exe = "$env:LOCALAPPDATA\Programs\AnhVH Theme\anhvh-theme.exe"; $DockData = "$env:LOCALAPPDATA\AnhVH Theme"; $DockLink = "$env:APPDATA\Microsoft\Windows\Start Menu\Programs\AnhVH Theme.lnk"
$Colours = 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize'
function Get-Text($path) { [IO.File]::ReadAllText($path) }
function Put($path, $text) { [IO.File]::WriteAllText($path, $text, (New-Object Text.UTF8Encoding $false)) }
function Get-Config { Get-Text "$Root\config.json" | ConvertFrom-Json }
function Get-Now { if ((Get-ItemProperty $Colours).SystemUsesLightTheme -eq 1) { 'light' } else { 'dark' } }
function Get-Lively { "$env:ProgramFiles\Lively Wallpaper\Lively.exe", "${env:ProgramFiles(x86)}\Lively Wallpaper\Lively.exe", "$env:LOCALAPPDATA\Programs\Lively Wallpaper\Lively.exe" | Where-Object { Test-Path $_ } | Select-Object -First 1 }
function Test-Dock { [bool](Get-Process anhvh-theme -ErrorAction SilentlyContinue) }
# The dock reads its settings only when it starts: change them while it is closed. Closing, it gives the taskbar of Windows back.
function Stop-Dock {
  if (-not (Test-Dock)) { return }
  Start-Process $Exe -ArgumentList '--quit' -Wait
  for ($i = 0; $i -lt 40 -and (Test-Dock); $i++) { Start-Sleep -Milliseconds 250 }
  if (Test-Dock) { throw 'The dock (anhvh-theme.exe) did not close.' }
}
# Through Explorer, so that it outlives the script.
function Start-Dock {
  if (Test-Dock) { return }
  explorer.exe $Exe
  for ($i = 0; $i -lt 50 -and -not (Test-Dock); $i++) { Start-Sleep -Milliseconds 400 }
  if (-not (Test-Dock)) { throw 'The dock (anhvh-theme.exe) did not start.' }
}
# Only the programs of this folder, not others of the same name.
$Mine = 'theme-button', 'theme-panel', 'theme-chooser', 'theme-widgets'
function Stop-Mine([string[]]$names = $Mine) { Get-Process $names -ErrorAction SilentlyContinue | Where-Object { $_.Path -like "$Root\*" } | ForEach-Object { Stop-Process -Id $_.Id -Force; $_.WaitForExit(3000) | Out-Null } }
