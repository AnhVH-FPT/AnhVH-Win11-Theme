# Effects off, to leave memory, graphics card and processor to a game; and on again, as they were.
#   effects.ps1 -Off    closes Seelen UI, Lively and the small programs of this folder. Windows shows its own taskbar and the still wallpaper.
#   effects.ps1 -On     opens all of it again, with the wallpaper that is chosen now
#   effects.ps1         only says how things stand
# Needs no administrator: the service of Seelen (some 15 MB) stays. Signing in to Windows anew starts everything, and so ends "off".
# The file state\effects.off is there while the effects are off; switch.ps1 and the chooser look at it.
param([switch]$Off, [switch]$On)
$ErrorActionPreference = 'Stop'
. "$PSScriptRoot\common.ps1"; New-Item -ItemType Directory -Force $State | Out-Null
$flag = "$State\effects.off"; $log = "$State\switch.log"; $lively = Get-Lively
function Say($m) { $l = '{0:yyyy-MM-dd HH:mm:ss}  {1}' -f (Get-Date), $m; $l; $l | Out-File $log -Append -Encoding utf8 }
function Running($name) { [bool](Get-Process $name -ErrorAction SilentlyContinue) }
function Wait-For($name, [bool]$there) { for ($i = 0; $i -lt 40 -and (Running $name) -ne $there; $i++) { Start-Sleep -Milliseconds 400 }; (Running $name) -eq $there }
if (-not $Off -and -not $On) { "effects: $(if ((Test-Path $flag) -and -not (Running seelen-ui)) { 'off' } else { 'on' })"; return }
try {
  if ($Off) {
    # What ran before is what comes back. A second -Off must not forget it.
    if (-not (Test-Path $flag)) { @("lively=$([int](Running Lively))", "button=$([int](Running theme-button))") | Out-File $flag -Encoding ascii }
    # The still picture of the chosen set, for behind the windows once nothing moves any more.
    $set = @(Get-Content "$State\wallpaper.txt" -ErrorAction SilentlyContinue)[0]; if (-not $set) { $set = 'Descent' }
    $still = "$Root\wallpapers\still\$set $(Get-Now).jpg"
    if (Test-Path $still) { & "$PSScriptRoot\set-wall.ps1" -Path $still | Out-Null }
    # The watcher first: it would open Seelen again.
    Get-Process theme-panel, theme-button -ErrorAction SilentlyContinue | Where-Object { $_.Path -like "$Root\*" } | ForEach-Object { Stop-Process -Id $_.Id -Force } # not the chooser: it waits for this
    Stop-Seelen
    & "$PSScriptRoot\show-taskbar.ps1" | Out-Null
    if (Running Lively) { & $lively app --shutdown true; if (-not (Wait-For Lively $false)) { & $lively closewp --monitor -1; Say 'Lively stays open, without wallpapers' } }
    Say 'effects off'
  } else {
    $was = @(Get-Content $flag -ErrorAction SilentlyContinue); Remove-Item $flag -ErrorAction SilentlyContinue
    if ($lively -and $was -notcontains 'lively=0' -and -not (Running Lively)) { explorer.exe $lively }
    if (-not (Running seelen-ui)) { Start-Seelen; if (-not (Wait-For seelen-ui $true)) { throw 'Seelen UI does not start' } }
    Start-Sleep 5
    # Wallpaper, theme, button and panel, all by the script that always does it.
    & "$PSScriptRoot\switch.ps1" -Mode (Get-Now) -NoButton:($was -contains 'button=0')
    if (Test-Path "$State\icons.on") { & "$PSScriptRoot\icons.ps1" -IfNeeded | Out-Null }
    Say 'effects on'
  }
  exit 0
} catch { Say "effects failed: $($_.Exception.Message)"; exit 1 }
