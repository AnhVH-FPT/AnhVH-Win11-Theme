# Installs the theme. Everything stays in this folder and runs from here: put it where it can stay before installing.
#   install.ps1 -Check              only says what is there and what is missing; changes nothing
#   install.ps1                     installs, or brings an installation up to date
#   install.ps1 -InstallApps        also installs Seelen UI and Lively Wallpaper with winget where they are missing
#   install.ps1 -City "Da Nang"     the town of the weather panel (looked up once at open-meteo.com, kept in config.json)
#   install.ps1 -Wallpaper Neural -Kind still -Mode light      what to begin with (otherwise Descent, moving, dark)
#   install.ps1 -Icons              also lays the desktop icons out above the dock (switches "Auto arrange icons" off)
#   install.ps1 -LockScreen         also puts the Descent picture on the lock screen
#   install.ps1 -NoAutostart        no Windows task: the button and the panel do not start after signing in
[CmdletBinding()] param([switch]$Check, [switch]$InstallApps, [string]$City, [string]$Wallpaper, [ValidateSet('','moving','still')][string]$Kind, [ValidateSet('','dark','light')][string]$Mode, [switch]$Icons, [switch]$LockScreen, [switch]$NoAutostart)
$ErrorActionPreference = 'Stop'
if ($PSVersionTable.PSVersion.Major -gt 5) { throw 'Run this with Windows PowerShell 5.1: powershell.exe -NoProfile -ExecutionPolicy Bypass -File install.ps1' }
. "$PSScriptRoot\tools\common.ps1"; $tools = "$Root\tools"; $data = "$env:APPDATA\com.seelen.seelen-ui"
function Step($m) { Write-Host "`n== $m" -ForegroundColor Cyan }
function Tell($ok, $what, $help) { if ($ok) { Write-Host "  [ok]      $what" -ForegroundColor Green } else { Write-Host "  [missing] $what  ->  $help" -ForegroundColor Yellow } }
function Get-SeelenPackage { Get-AppxPackage -Name Seelen.SeelenUI }
function Get-Facts {
  $o = [Environment]::OSVersion.Version.Build; $p = Get-SeelenPackage
  Tell ($o -ge 22000) "Windows 11 (build $o)" 'this theme is made for Windows 11'
  Tell (Test-Path "$env:SystemRoot\Microsoft.NET\Framework64\v4.0.30319\csc.exe") 'C# compiler of Windows' '.NET Framework 4.8 is needed'
  Tell ([bool]$p) "Seelen UI $($p.Version)" 'winget install --id Seelen.SeelenUI -e   (or -InstallApps)'
  Tell (Test-Path "$data\settings.json") 'Seelen UI has been opened once' 'open Seelen UI and finish its first steps'
  Tell ([bool](Get-Lively)) "Lively Wallpaper" 'winget install --id rocksdanister.LivelyWallpaper -e   (or -InstallApps); without it only still wallpapers'
  Tell ([bool](Get-Process Lively -ErrorAction SilentlyContinue)) 'Lively is running' 'open it once and finish its first steps; keep "Start with Windows" on'
  Tell (Test-Path "$tools\chooser\theme-chooser.exe") 'programs built' 'install.ps1 does it'
  Tell (Test-Path "$data\themes\descent\metadata.yml") 'theme in Seelen UI' 'install.ps1 does it'
  Tell ([bool](Get-ScheduledTask -TaskName $TaskName -ErrorAction SilentlyContinue)) 'starts after signing in' 'install.ps1 does it'
  if (Test-Path "$State\wallpaper.txt") { Write-Host "  wallpaper: $((Get-Content "$State\wallpaper.txt") -join ', '), $(Get-Now)" }
}
if ($Check) { Get-Facts; return }
if ($Wallpaper -and -not (Test-Path "$Root\wallpapers\moving\$Wallpaper dark\index.html")) { throw "no wallpaper called $Wallpaper. There are: $((Get-ChildItem "$Root\wallpapers\moving" -Filter '* dark' | ForEach-Object { $_.Name -replace ' dark$', '' }) -join ', ')" }

if ($InstallApps) {
  Step 'Seelen UI and Lively Wallpaper (winget)'
  foreach ($a in @(@('Seelen.SeelenUI', [bool](Get-SeelenPackage)), @('rocksdanister.LivelyWallpaper', [bool](Get-Lively)))) {
    if ($a[1]) { "  $($a[0]) is there"; continue }
    winget install --id $a[0] -e --source winget --accept-package-agreements --accept-source-agreements
    if ($LASTEXITCODE) { throw "winget could not install $($a[0])" }
  }
  if (-not (Get-Process Lively -ErrorAction SilentlyContinue)) { explorer.exe (Get-Lively) }
}
if (-not (Get-SeelenPackage)) { Get-Facts; throw 'Seelen UI is not installed. Run install.ps1 -InstallApps, or install it yourself first.' }
if (-not (Test-Path "$data\settings.json")) { if (-not (Test-Seelen)) { Start-Seelen }; throw 'Seelen UI has not been set up yet. Finish its first steps in its window, then run install.ps1 again.' }

if ($City) {
  Step "Weather: $City"
  $f = Invoke-RestMethod ('https://geocoding-api.open-meteo.com/v1/search?count=1&language=vi&name=' + [uri]::EscapeDataString($City))
  if (-not $f.results) { throw "town not found: $City" }
  $r = $f.results[0]; $c = Get-Config; $c.town = [pscustomobject]@{ name = $r.name; lat = $r.latitude; lon = $r.longitude }
  Put "$Root\config.json" ($c | ConvertTo-Json); "  $($r.name), $($r.admin1), $($r.country)"
}

New-Item -ItemType Directory -Force $State | Out-Null
if (-not (Test-Path "$State\windows-before.json")) {
  Put "$State\windows-before.json" (@{ wallpaper = (Get-ItemProperty 'HKCU:\Control Panel\Desktop').WallPaper; light = (Get-ItemProperty $Colours).SystemUsesLightTheme } | ConvertTo-Json)
}
Step 'Building the programs'; Stop-Mine; & "$tools\build.ps1"
Remove-Item "$State\button.off" -ErrorAction SilentlyContinue
if (-not $Mode) { $Mode = if (Test-Path "$State\wallpaper.txt") { Get-Now } else { 'dark' } }
Step 'Theme, bar, dock and widget (Seelen UI starts anew)'; & "$tools\theme.ps1" -Setup -Mode $Mode
if (-not $NoAutostart) { Step 'Start with Windows'; & "$tools\autostart.ps1" }
Step 'Wallpaper'
$kept = @(if (Test-Path "$State\wallpaper.txt") { Get-Content "$State\wallpaper.txt" })
if (-not $Wallpaper) { $Wallpaper = if ($kept[0]) { $kept[0] } else { 'Descent' } }
if (-not $Kind) { $Kind = if ($kept[1]) { $kept[1] } else { 'moving' } }
for ($i = 0; $i -lt 40 -and -not (Test-Seelen); $i++) { Start-Sleep -Milliseconds 500 }; Start-Sleep 5
& "$tools\switch.ps1" -NoButton -Mode $Mode -Set $Wallpaper -Kind $Kind
if ($LASTEXITCODE) { Write-Warning 'The wallpaper could not be changed: see state\switch.log' }
if ($Icons) { Step 'Desktop icons'; Put "$State\icons.on" ''; & "$tools\icons.ps1" }
if ($LockScreen) { Step 'Lock screen'; Put "$State\lockscreen.on" ''; & "$tools\lockscreen.ps1" }
Step 'Button and panel'; & "$tools\switch.ps1" -Mode check
Step 'Done'; Get-Facts
