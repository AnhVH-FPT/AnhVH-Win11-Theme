# Light or dark, and which wallpaper: the wallpaper, the taskbar colour of Windows and the Descent theme of Seelen UI together.
#   switch.ps1 -Mode light     one of them now (also dark); stays until the other one is chosen
#   switch.ps1 -Set Neural -Kind still    another set of pictures, moving or still (the chooser on the dock calls this); kept in state\wallpaper.txt
#   switch.ps1 -Mode check     gives the wallpaper to screens that have none, as after another one was plugged in
#   switch.ps1                 the same, and starts the button and the panel; changes by the clock if "byClock" in config.json is true
param([ValidateSet('auto','check','light','dark')][string]$Mode = 'auto', [switch]$NoButton, [string]$Set, [ValidateSet('','moving','still')][string]$Kind)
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
$exe = Get-Lively; if (-not $exe) { $Kind = 'still' } # nothing to move it with
if ($switch -and $Mode -eq 'auto') { $Mode = Get-Now; $NoButton = $true }

# The button on the bar. Started through Explorer, so that it outlives this task.
$button = "$PSScriptRoot\button\theme-button.exe"
if (-not $NoButton -and (Test-Path $button) -and -not (Test-Path "$State\button.off") -and -not (Get-Process theme-button -ErrorAction SilentlyContinue)) { explorer.exe $button }

# Windows moves the desktop icons when Seelen starts. Give both time, then lift any that ended up level with the dock.
if ($Mode -eq 'auto' -and (Test-Path "$State\icons.on")) {
  for ($i = 0; $i -lt 30 -and -not (Get-Process seelen-ui -ErrorAction SilentlyContinue); $i++) { if (-not (Get-Process slu-service -ErrorAction SilentlyContinue)) { break }; Start-Sleep 1 }
  $s = Get-Process seelen-ui -ErrorAction SilentlyContinue | Select-Object -First 1
  if ($s) {
    if (((Get-Date) - $s.StartTime).TotalSeconds -lt 40) { Start-Sleep 20 }
    try { & "$PSScriptRoot\icons.ps1" -IfNeeded | Out-Null } catch { Say "icons: $($_.Exception.Message)" }
  }
}
# The figures for the Claude Code panel of Seelen. It ends by itself when Seelen is gone.
$figures = "$PSScriptRoot\panel\theme-panel.exe"
if ((Test-Path $figures) -and (Get-Process seelen-ui -ErrorAction SilentlyContinue) -and -not (Get-Process theme-panel -ErrorAction SilentlyContinue)) { explorer.exe $figures }
if ($Mode -eq 'auto' -and -not $ByClock) { $Mode = 'check' }
if ($Mode -eq 'check') {
  if ($Kind -eq 'still') { return } # Windows itself puts a still picture on every screen
  # Lively keeps a wallpaper for each screen it knows. One it has not seen shows whatever lies below.
  Add-Type 'using System;using System.Collections.Generic;using System.Runtime.InteropServices;public class Screens{[StructLayout(LayoutKind.Sequential,CharSet=CharSet.Unicode)]struct D{public int cb;[MarshalAs(UnmanagedType.ByValTStr,SizeConst=32)]public string name;[MarshalAs(UnmanagedType.ByValTStr,SizeConst=128)]public string text;public int flags;[MarshalAs(UnmanagedType.ByValTStr,SizeConst=128)]public string id;[MarshalAs(UnmanagedType.ByValTStr,SizeConst=128)]public string key;}[DllImport("user32.dll",CharSet=CharSet.Unicode)]static extern bool EnumDisplayDevices(string d,uint i,ref D o,uint f);public static string[] Ids(){var l=new List<string>();for(uint i=0;;i++){var a=new D();a.cb=Marshal.SizeOf(a);if(!EnumDisplayDevices(null,i,ref a,0))break;if((a.flags&1)==0)continue;for(uint j=0;;j++){var m=new D();m.cb=Marshal.SizeOf(m);if(!EnumDisplayDevices(a.name,j,ref m,1))break;if((m.flags&1)!=0)l.Add(m.id);}}return l.ToArray();}}'
  function Missing { $run = @(Get-CimInstance Win32_Process -Filter "Name like 'Lively.Player%'" | ForEach-Object CommandLine) -join ' '; @([Screens]::Ids() | Where-Object { $run.IndexOf($_, [StringComparison]::OrdinalIgnoreCase) -lt 0 }) }
  # After signing in Lively comes late and then puts up what it remembers: give it time.
  for ($i = 0; $i -lt 60; $i++) {
    if (-not (Missing).Count) { return }
    $l = Get-Process Lively -ErrorAction SilentlyContinue | Select-Object -First 1
    if ($l -and ((Get-Date) - $l.StartTime).TotalSeconds -gt 30) { break }
    Start-Sleep 2
  }
  $gone = Missing; if (-not $gone.Count) { return }
  Say "no wallpaper on: $(($gone | ForEach-Object { $_.Split('#')[1] }) -join ', ')"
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
  & "$PSScriptRoot\set-wall.ps1" -Path $still | Out-Null

  Add-Type 'using System;using System.Runtime.InteropServices;public class Tell2{[DllImport("user32.dll",CharSet=CharSet.Unicode)]public static extern IntPtr SendMessageTimeout(IntPtr h,uint m,IntPtr w,string l,uint f,uint t,out IntPtr r);}'
  $r = [IntPtr]::Zero
  if (-not $switch -or (Get-Now) -ne $want) {
  # 2. The taskbar theme of Windows. The programs (AppsUseLightTheme) stay as they are.
  Set-ItemProperty $Colours SystemUsesLightTheme ([int]($want -eq 'light')) -Type DWord
  [void][Tell2]::SendMessageTimeout([IntPtr]0xffff, 0x1A, [IntPtr]::Zero, 'ImmersiveColorSet', 2, 1000, [ref]$r)

  # The Descent theme of Seelen UI has a light and a dark set of colours too; Seelen takes them up at once.
  if (Get-Process seelen-ui -ErrorAction SilentlyContinue) { try { & "$PSScriptRoot\theme.ps1" -Mode $want | Out-Null } catch { Say "Seelen theme: $($_.Exception.Message)" } }
  }

  # 3. The moving picture. After signing in Lively may need a moment.
  $lib = "$env:LOCALAPPDATA\Lively Wallpaper\Library\wallpapers\cs-" + $name.ToLower().Replace(' ', '-')
  if ($Kind -eq 'still') {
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
      Say 'Lively had crashed: started again'; explorer.exe $exe; Start-Sleep 12
    }
  } else { Say 'Lively is not running: only the still picture was changed' }
  }

  $part | Out-File $partFile -Encoding ascii
  Say "$want ($Mode): $name, $Kind"
} catch { Say "failed: $($_.Exception.Message)"; exit 1 }

exit 0
