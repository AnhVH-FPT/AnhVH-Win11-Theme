# Light or dark, and which wallpaper: the wallpaper, the taskbar colour of Windows together; the dock and the panels follow that colour.
#   switch.ps1 -Mode light     one of them now (also dark); stays until the other one is chosen
#   switch.ps1 -Set Neural -Kind still    another set of pictures, moving or still (the chooser on the dock calls this); kept in state\wallpaper.txt
#   switch.ps1 -Mode check     gives the wallpaper to screens that have none, as after another one was plugged in, and leaves the others alone;
#                              with -NewScreen (theme-panel.exe, when the screens change) also to one that still shows an earlier wallpaper
#   switch.ps1                 the same, and starts the button and the panel; changes by the clock if "byClock" in config.json is true
param([ValidateSet('auto','check','light','dark')][string]$Mode = 'auto', [switch]$NoButton, [string]$Set, [ValidateSet('','moving','still')][string]$Kind, [switch]$NewScreen)
$ErrorActionPreference = 'Stop'

. "$PSScriptRoot\common.ps1"
$cfg = Get-Config; $ByClock = [bool]$cfg.byClock; $DayStarts = $cfg.dayStarts; $NightStarts = $cfg.nightStarts
$pics = "$Root\wallpapers"; $partFile = "$State\part.txt"; $log = "$State\switch.log"; New-Item -ItemType Directory -Force $State | Out-Null
function Say($m) { $l = '{0:yyyy-MM-dd HH:mm:ss}  {1}' -f (Get-Date), $m; $l; $l | Out-File $log -Append -Encoding utf8 }
if ((Test-Path $log) -and (Get-Item $log).Length -gt 200KB) { Remove-Item $log }

# Which set of pictures (a folder "<set> light" and "<set> dark" in wallpapers\moving), and whether it moves.
$choice = "$State\wallpaper.txt"
$kept = @(if (Test-Path $choice) { Get-Content $choice }); $switch = $Set -or $Kind
if (-not $Set) { $Set = if ($kept[0]) { $kept[0] } else { 'Descent' } }
if (-not $Kind) { $Kind = if ($kept[1] -eq 'still') { 'still' } else { 'moving' } }
$Light = "$Set light"; $Dark = "$Set dark"
. "$PSScriptRoot\screens.ps1"
$StartAt = 6                                             # the moment every moving wallpaper starts with (scenes.js: show)
$StillAt = if ($Set -eq 'Convolution') { 79.5 } else { 6 } # the moment to show when nothing moves
$exe = Get-Lively; if (-not $exe) { $Kind = 'still' } # nothing to move it with
if ($switch -and $Mode -eq 'auto') { $Mode = Get-Now; $NoButton = $true }

# Effects switched off for a game (effects.ps1): start nothing. Signing in anew starts everything, and that ends it.
if ($Mode -eq 'auto' -and (Test-Path "$State\plain.txt")) { return } # Windows as it comes was chosen (look.ps1)
# After signing in this starts the dock, before anything else. It takes the place of the taskbar of Windows, so that has to be there first.
if ($Mode -eq 'auto' -and (Test-Path $Exe) -and -not (Test-Dock)) {
  Add-Type 'using System;using System.Runtime.InteropServices;public class Bar0{[DllImport("user32.dll",CharSet=CharSet.Unicode)]public static extern IntPtr FindWindow(string c,string t);}'
  for ($i = 0; $i -lt 150 -and [Bar0]::FindWindow('Shell_TrayWnd', $null) -eq [IntPtr]::Zero; $i++) { Start-Sleep -Milliseconds 200 }
  try { Start-Dock } catch { Say $_.Exception.Message }
  Start-Lively # its own start with Windows is off (install.ps1)
}
$quiet = $false; $new = $false; $offFile = "$State\effects.off"
if (Test-Path $offFile) {
  if ($Mode -eq 'auto') {
    $new = ((Get-Date) - (Get-Process explorer | Sort-Object StartTime | Select-Object -First 1).StartTime).TotalMinutes -lt 3
  }
  if ($new -and (Test-Dock)) { Remove-Item $offFile } elseif ($Mode -in 'auto', 'check') { return } else { $quiet = $true; $NoButton = $true }
}

# The button on the bar. Started through Explorer, so that it outlives this task.
$button = "$Root\programs\button\theme-button.exe"
if (-not $NoButton -and (Test-Path $button) -and -not (Test-Path "$State\button.off") -and -not (Get-Process theme-button -ErrorAction SilentlyContinue)) { explorer.exe $button }

# The bar at the top and the panels on the desktop; they end by themselves when the dock is gone.
$widgets = "$Root\widgets\theme-widgets.exe"; $beside = -not $quiet -and (Test-Path $widgets) -and (Test-Dock)
if ($beside -and -not (Get-Process theme-widgets -ErrorAction SilentlyContinue)) { explorer.exe $widgets; Start-Sleep 2 }
# The figures for them. It ends by itself when they are gone.
$figures = "$Root\programs\panel\theme-panel.exe"
if ((Test-Path $figures) -and $beside -and -not (Get-Process theme-panel -ErrorAction SilentlyContinue)) { explorer.exe $figures }
# The font under the desktop icons (icon-font.ps1), which Explorer forgets when it starts anew.
function Names { try { & "$PSScriptRoot\icon-font.ps1" -Again | Out-Null } catch { Say "icon font: $($_.Exception.Message)" } }
if ($Mode -in 'auto', 'check') { Names }
# Windows moves the desktop icons when the dock starts, and the font changes the height of their rows: so this comes after both. Give both time, then lift any that ended up level with the dock.
if ($Mode -eq 'auto' -and (Test-Path "$State\icons.on")) {
  $s = Get-Process anhvh-theme -ErrorAction SilentlyContinue | Select-Object -First 1
  if ($s) {
    if (((Get-Date) - $s.StartTime).TotalSeconds -lt 40) { Start-Sleep 20 }
    try { & "$PSScriptRoot\icons.ps1" -IfNeeded | Out-Null } catch { Say "icons: $($_.Exception.Message)" }
  }
}
if ($Mode -eq 'auto' -and -not $ByClock) { $Mode = 'check' }
if ($Mode -eq 'check') {
  # Only what is missing: a screen that already shows its wallpaper is left alone, so nothing is loaded twice.
  $name = if ((Get-Now) -eq 'light') { $Light } else { $Dark }; $began = Get-Date
  function Icons { if ($NewScreen -and (Test-Path "$State\icons.on")) { try { & "$PSScriptRoot\icons.ps1" -IfNeeded | Out-Null } catch { Say "icons: $($_.Exception.Message)" } } } # Windows moves them when the screens change
  if ($Kind -eq 'moving' -or $Set -eq 'Convolution') { try { [void](Set-Stills $name $(if ($Kind -eq 'still') { $StillAt } else { $StartAt })) } catch { Say "stills: $($_.Exception.Message)" } }
  # Windows itself keeps a still picture; Lively may remember a moving one for a screen it knows.
  if ($Kind -eq 'still') { if ($NewScreen -and (Get-Process Lively.Player* -ErrorAction SilentlyContinue)) { & $exe closewp --monitor -1 }; Icons; return }
  $lib = "$env:LOCALAPPDATA\Lively Wallpaper\Library\wallpapers\cs-" + $name.ToLower().Replace(' ', '-')
  function Missing { @(Get-Screens $(if ($NewScreen) { "$lib\" }) | Where-Object { -not $_.Players.Count }) }
  # Lively puts up by itself what it remembers for a screen: give it a moment, and more after signing in, when it comes late.
  for ($i = 0; $i -lt 120; $i++) {
    if (-not (Missing).Count) { Icons; return }
    $l = Get-Process Lively -ErrorAction SilentlyContinue | Select-Object -First 1
    if ($l -and $i -ge 5 -and ((Get-Date) - $l.StartTime).TotalSeconds -gt 30) { break }
    Start-Sleep 1
  }
  if ((Get-Process Lively -ErrorAction SilentlyContinue) -and (Test-Path $lib)) {
    $gone = Missing
    foreach ($s in $gone) { & $exe setwp --file $lib --monitor $s.Number; for ($i = 0; $i -lt 16; $i++) { Start-Sleep -Milliseconds 500; if (@(Get-Screens "$lib\" | Where-Object { $_.Device -eq $s.Device -and $_.Players.Count }).Count) { break } }; Start-Sleep 1 }
    if (-not (Missing).Count) { Say "wallpaper added on $(($gone | ForEach-Object { "$($_.W)x$($_.H)" }) -join ', '), $([int]((Get-Date) - $began).TotalSeconds) s"; Icons; return }
  }
  Say 'no wallpaper on some screen: all of them anew'
  $Mode = Get-Now
}

try {
  $now = Get-Date
  $day = $now.Hour -ge $DayStarts -and $now.Hour -lt $NightStarts
  # The night belongs to the day it began on.
  $began = if ($day -or $now.Hour -ge $NightStarts) { $now.Date } else { $now.Date.AddDays(-1) }
  $part = '{0:yyyy-MM-dd} {1}' -f $began, $(if ($day) { 'day' } else { 'night' })
  if ($Mode -eq 'auto') {
    if ((Test-Path $partFile) -and (Get-Content $partFile -Raw).Trim() -eq $part) { return }
    $want = if ($day) { 'light' } else { 'dark' }
  } else { $want = $Mode }
  $name = if ($want -eq 'light') { $Light } else { $Dark }
  if (-not (Test-Path "$pics\moving\$name\index.html")) { throw "no wallpaper called $name" }

  if ($switch) { @($Set, $Kind) | Out-File $choice -Encoding ascii }

  # 1. The still picture. Under a moving one it shows until Lively has started.
  $still = "$pics\still\$name.jpg"
  # For each screen the one of the same layout as the moving wallpaper, so that nothing jumps when that comes. Not for sets whose best still is the 4K one.
  $fits = $false
  if ($Kind -eq 'moving' -or $Set -eq 'Convolution') { try { $fits = Set-Stills $name $(if ($Kind -eq 'still' -or $quiet) { $StillAt } else { $StartAt }) } catch { Say "stills: $($_.Exception.Message)" } }
  if (-not $fits) { & "$PSScriptRoot\set-wall.ps1" -Path $still | Out-Null }

  Add-Type 'using System;using System.Runtime.InteropServices;public class Tell2{[DllImport("user32.dll",CharSet=CharSet.Unicode)]public static extern IntPtr SendMessageTimeout(IntPtr h,uint m,IntPtr w,string l,uint f,uint t,out IntPtr r);}'
  $r = [IntPtr]::Zero
  if (-not $switch -or (Get-Now) -ne $want) {
  # 2. The taskbar theme of Windows. The programs (AppsUseLightTheme) stay as they are.
  Set-ItemProperty $Colours SystemUsesLightTheme ([int]($want -eq 'light')) -Type DWord
  [void][Tell2]::SendMessageTimeout([IntPtr]0xffff, 0x1A, [IntPtr]::Zero, 'ImmersiveColorSet', 2, 1000, [ref]$r)

  }

  # 3. The moving picture. After signing in Lively may need a moment.
  $lib = "$env:LOCALAPPDATA\Lively Wallpaper\Library\wallpapers\cs-" + $name.ToLower().Replace(' ', '-')
  if ($quiet) { Say 'effects are off: the still picture only' } elseif ($Kind -eq 'still') {
    # Nothing left to draw: Lively lets go of its players and of the memory they had on the graphics card.
    if (Get-Process Lively -ErrorAction SilentlyContinue) { & $exe closewp --monitor -1 }
  } else {
  for ($i = 0; $i -lt 45 -and -not (Get-Process Lively -ErrorAction SilentlyContinue); $i++) { Start-Sleep 2 }
  if (Get-Process Lively -ErrorAction SilentlyContinue) {
    if (((Get-Date) - (Get-Process Lively | Select-Object -First 1).StartTime).TotalSeconds -lt 20) { Start-Sleep 15 }
    if (-not (Test-Path $lib)) { Copy-Item "$pics\moving\$name" $lib -Recurse }
    else { Copy-Item "$pics\moving\$name\index.html" "$lib\index.html" -Force }
    Add-Type -AssemblyName System.Windows.Forms
    # Lively 2.2.1 can fall over its own list when two screens change shortly after each other: leave it time, and take it up again.
    foreach ($try in 1..2) {
      foreach ($n in 1..[System.Windows.Forms.Screen]::AllScreens.Count) { if (Get-Process Lively -ErrorAction SilentlyContinue) { & $exe setwp --file $lib --monitor $n; Start-Sleep 4 } }
      if (Get-Process Lively -ErrorAction SilentlyContinue) { break }
      Say 'Lively had crashed: started again'; Start-Lively; Start-Sleep 12
    }
  } else { Say 'Lively is not running: only the still picture was changed' }
  }

  $part | Out-File $partFile -Encoding ascii
  Names
  Say "$want ($Mode): $name, $Kind"
} catch { Say "failed: $($_.Exception.Message)"; exit 1 }

exit 0
