# What the scripts share. Loaded with: . "$PSScriptRoot\common.ps1"
$Root = Split-Path $PSScriptRoot; $State = "$Root\state"
$TaskName = 'AnhVH-Win11-Theme'; $SeelenApp = 'Seelen.SeelenUI_p6yyn03m1894e!App'
$Colours = 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize'
function Get-Text($path) { [IO.File]::ReadAllText($path) }
function Put($path, $text) { [IO.File]::WriteAllText($path, $text, (New-Object Text.UTF8Encoding $false)) }
function Get-Config { Get-Text "$Root\config.json" | ConvertFrom-Json }
function Get-Now { if ((Get-ItemProperty $Colours).SystemUsesLightTheme -eq 1) { 'light' } else { 'dark' } }
function Get-Lively { "$env:ProgramFiles\Lively Wallpaper\Lively.exe", "${env:ProgramFiles(x86)}\Lively Wallpaper\Lively.exe", "$env:LOCALAPPDATA\Programs\Lively Wallpaper\Lively.exe" | Where-Object { Test-Path $_ } | Select-Object -First 1 }
function Test-Seelen { [bool](Get-Process seelen-ui -ErrorAction SilentlyContinue) }
# Seelen reads its settings only when it starts: change them while it is closed.
function Stop-Seelen {
  if (-not (Test-Seelen)) { return }
  & "$env:LOCALAPPDATA\Microsoft\WindowsApps\slu.exe" quit
  for ($i = 0; $i -lt 30 -and (Test-Seelen); $i++) { Start-Sleep -Milliseconds 500 }
  if (Test-Seelen) { throw 'Seelen UI did not close. Quit it from its tray icon and run this again.' }
}
function Start-Seelen { Start-Process explorer.exe "shell:AppsFolder\$SeelenApp" }
# Only the programs of this folder, not others of the same name.
function Stop-Mine { Get-Process theme-button, theme-panel, theme-chooser -ErrorAction SilentlyContinue | Where-Object { $_.Path -like "$Root\*" } | ForEach-Object { Stop-Process -Id $_.Id -Force; $_.WaitForExit(3000) | Out-Null } }
