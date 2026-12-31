# Installs the theme. Everything stays in this folder and runs from here: put it where it can stay before installing.
#   install.ps1 -Check              only says what is there and what is missing; changes nothing
#   install.ps1                     installs, or brings an installation up to date
#   install.ps1 -InstallApps        also installs Lively Wallpaper with winget where it is missing
#   install.ps1 -GetRust            also downloads Rust, which builds the dock, into state\rust where it is missing (some 145 MB)
#   install.ps1 -City "Da Nang"     the town of the weather panel (looked up once at open-meteo.com, kept in config.json)
#   install.ps1 -Wallpaper Neural -Kind still -Mode light      what to begin with (otherwise Descent, moving, dark)
#   install.ps1 -Icons              also lays the desktop icons out above the dock (switches "Auto arrange icons" off) and gives their names and File Explorer the font of the theme
#   install.ps1 -LockScreen         also puts the Descent picture on the lock screen
#   install.ps1 -NoAutostart        no Windows task: the theme does not start after signing in
[CmdletBinding()] param([switch]$Check, [switch]$InstallApps, [switch]$GetRust, [string]$City, [string]$Wallpaper, [ValidateSet('','moving','still')][string]$Kind, [ValidateSet('','dark','light')][string]$Mode, [switch]$Icons, [switch]$LockScreen, [switch]$NoAutostart)
$ErrorActionPreference = 'Stop'
if ($PSVersionTable.PSVersion.Major -gt 5) { throw 'Run this with Windows PowerShell 5.1: powershell.exe -NoProfile -ExecutionPolicy Bypass -File install.ps1' }
. "$PSScriptRoot\tools\common.ps1"; $tools = "$Root\tools"
function Step($m) { Write-Host "`n== $m" -ForegroundColor Cyan }
function Tell($ok, $what, $help) { if ($ok) { Write-Host "  [ok]      $what" -ForegroundColor Green } else { Write-Host "  [missing] $what  ->  $help" -ForegroundColor Yellow } }
function Test-Cargo { (Test-Path "$State\rust\bin\cargo.exe") -or [bool](Get-Command cargo -ErrorAction SilentlyContinue) }
function Get-Facts {
  $o = [Environment]::OSVersion.Version.Build
  Tell ($o -ge 22000) "Windows 11 (build $o)" 'this theme is made for Windows 11'
  Tell (Test-Path "$env:SystemRoot\Microsoft.NET\Framework64\v4.0.30319\csc.exe") 'C# compiler of Windows' '.NET Framework 4.8 is needed'
  Tell (Test-Cargo) 'Rust, to build the dock' 'install.ps1 -GetRust puts it into this folder, or install it from https://rustup.rs'
  Tell (-not (Get-Process smooth, seelen-ui -ErrorAction SilentlyContinue)) 'no other dock or taskbar program (Seelen UI, Smooth) is running' 'close it, and switch its start with Windows off'
  Tell ([bool](Get-Lively)) "Lively Wallpaper" 'winget install --id rocksdanister.LivelyWallpaper -e   (or -InstallApps); the panels need its WebView2 files, and it moves the wallpapers'
  Tell ([bool](Get-Process Lively -ErrorAction SilentlyContinue)) 'Lively is running' 'open it once and finish its first steps; keep "Start with Windows" on'
  Tell ((Test-Path "$Root\programs\chooser\theme-chooser.exe") -and (Test-Path "$Root\widgets\theme-widgets.exe")) 'small programs built' 'install.ps1 does it'
  Tell (Test-Path $Exe) 'dock installed' 'install.ps1 does it'
  Tell ([bool](Get-ScheduledTask -TaskName $TaskName -ErrorAction SilentlyContinue)) 'starts after signing in' 'install.ps1 does it'
  if (Test-Path "$State\wallpaper.txt") { Write-Host "  wallpaper: $((Get-Content "$State\wallpaper.txt") -join ', '), $(Get-Now)" }
}
if ($Check) { Get-Facts; return }
if ($Wallpaper -and -not (Test-Path "$Root\wallpapers\moving\$Wallpaper dark\index.html")) { throw "no wallpaper called $Wallpaper. There are: $((Get-ChildItem "$Root\wallpapers\moving" -Filter '* dark' | ForEach-Object { $_.Name -replace ' dark$', '' }) -join ', ')" }

if ($InstallApps -and -not (Get-Lively)) {
  Step 'Lively Wallpaper (winget)'
  winget install --id rocksdanister.LivelyWallpaper -e --source winget --accept-package-agreements --accept-source-agreements
  if ($LASTEXITCODE) { throw 'winget could not install Lively Wallpaper' }
}
if (-not (Get-Lively)) { Get-Facts; throw 'Lively Wallpaper is not installed. Run install.ps1 -InstallApps, or install it yourself first.' }
if (-not $GetRust -and -not (Test-Cargo)) { Get-Facts; throw 'Rust is needed to build the dock. Run this again with -GetRust (downloads some 145 MB into state\rust), or install it from https://rustup.rs' }
# Two programs cannot both stand in for the taskbar.
if (Get-Process smooth, seelen-ui -ErrorAction SilentlyContinue) { throw 'Another dock is running (Seelen UI or Smooth). Close it, switch its start with Windows off, then run this again.' }
if (-not (Get-Process Lively -ErrorAction SilentlyContinue)) { explorer.exe (Get-Lively) }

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
Step 'Building the small programs'; Stop-Mine
# They used to stand in tools\.
foreach ($d in 'button', 'chooser', 'lively', 'panel') { if (Test-Path "$tools\$d") { Remove-Item "$tools\$d\theme-*.exe", "$tools\$d\open-lively.exe" -ErrorAction SilentlyContinue; if (-not (Get-ChildItem "$tools\$d" -Force)) { Remove-Item "$tools\$d" } } }
& "$tools\build.ps1"
Step 'Dock, bar and panels'; & "$tools\dock.ps1" -GetRust:$GetRust
Remove-Item "$State\button.off", "$State\plain.txt", "$State\effects.off" -ErrorAction SilentlyContinue
if (-not $Mode) { $Mode = if (Test-Path "$State\wallpaper.txt") { Get-Now } else { 'dark' } }
if (-not $NoAutostart) {
  Step 'Start with Windows'; & "$tools\autostart.ps1"
  # The task opens Lively too, on the graphics card inside the processor: its own start would put it on the other one.
  if (Set-LivelyStart $false) { Put "$State\lively-start.on" '' }
}
# Lively may be open without that: open it anew.
if (Get-Process Lively -ErrorAction SilentlyContinue) { & (Get-Lively) app --shutdown true; for ($i = 0; $i -lt 40 -and (Get-Process Lively -ErrorAction SilentlyContinue); $i++) { Start-Sleep -Milliseconds 400 } }
Start-Lively
Step 'Wallpaper'
$kept = @(if (Test-Path "$State\wallpaper.txt") { Get-Content "$State\wallpaper.txt" })
if (-not $Wallpaper) { $Wallpaper = if ($kept[0]) { $kept[0] } else { 'Descent' } }
if (-not $Kind) { $Kind = if ($kept[1]) { $kept[1] } else { 'moving' } }
& "$tools\switch.ps1" -NoButton -Mode $Mode -Set $Wallpaper -Kind $Kind
if ($LASTEXITCODE) { Write-Warning 'The wallpaper could not be changed: see state\switch.log' }
if ($Icons) { Step 'Desktop icons'; Put "$State\icons.on" ''; try { if (-not (Test-Path "$State\icon-font.txt")) { & "$tools\icon-font.ps1" -Font "Cascadia Code" -Size 9 -Files 11 } } catch { Write-Warning $_.Exception.Message }; & "$tools\icons.ps1" }
if ($LockScreen) { Step 'Lock screen'; Put "$State\lockscreen.on" ''; & "$tools\lockscreen.ps1" }
Step 'Bar, panels and button'; & "$tools\switch.ps1" -Mode check
Step 'Done'; Get-Facts
