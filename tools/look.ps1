# Chooses what the desktop looks like: the theme, or Windows as it comes. "Chỉnh sửa giao diện" runs this.
#   look.ps1 theme      the dock, the bar at the top, the panels and the wallpaper
#   look.ps1 windows    the taskbar of Windows, light, its own wallpaper, no panels. What was there is kept in state\plain.txt and comes back with the theme
#   look.ps1            only says how things stand
param([ValidateSet('windows', 'theme', '')][string]$To = '')
$ErrorActionPreference = 'Stop'; . "$PSScriptRoot\common.ps1"; New-Item -ItemType Directory -Force $State | Out-Null
$kept = "$State\plain.txt"; $off = "$State\effects.off"; $log = "$State\switch.log"; $lively = Get-Lively
function Test-Lively { [bool](Get-Process Lively -ErrorAction SilentlyContinue) }
# Whether Lively starts with Windows, the same switch as in the task manager. Says whether it was on.
function Set-LivelyStart([bool]$on) {
  $k = 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Explorer\StartupApproved\Run'; if (-not (Test-Path $k)) { return $false }; $v = (Get-Item $k).GetValue('Lively'); if (-not $v) { return $false }
  $was = $v[0] % 2 -eq 0; if ($was -ne $on) { $n = New-Object byte[] 12; $n[0] = if ($on) { 2 } else { 3 }; Set-ItemProperty $k Lively $n -Type Binary }; $was
}
function Set-Plain {
  if (Test-Lively) { & $lively closewp --monitor -1; Start-Sleep 1; & $lively app --shutdown true; for ($i = 0; $i -lt 25 -and (Test-Lively); $i++) { Start-Sleep -Milliseconds 400 } }
  Set-ItemProperty $Colours SystemUsesLightTheme 1 -Type DWord
  Add-Type 'using System;using System.Runtime.InteropServices;public class Tell3{[DllImport("user32.dll",CharSet=CharSet.Unicode)]public static extern IntPtr SendMessageTimeout(IntPtr h,uint m,IntPtr w,string l,uint f,uint t,out IntPtr r);}'
  $r = [IntPtr]::Zero; [void][Tell3]::SendMessageTimeout([IntPtr]0xffff, 0x1A, [IntPtr]::Zero, 'ImmersiveColorSet', 2, 1000, [ref]$r)
  & "$PSScriptRoot\set-wall.ps1" -Path "$env:SystemRoot\Web\Wallpaper\Windows\img0.jpg" | Out-Null
}
if (-not $To) { "look: $(if (Test-Dock) { 'theme' } else { 'windows' })"; return }
$before = Test-Dock
try {
  if ($To -eq 'theme' -and -not (Test-Path $Exe)) { throw 'the theme is not installed: run install.ps1' }
  # Choosing one of them ends "effects off": what that had closed comes back.
  $run = Test-Lively; if (Test-Path $off) { $run = @(Get-Content $off) -notcontains 'lively=0'; Remove-Item $off }
  if ($To -eq 'windows') {
    if (-not (Test-Path $kept)) { @((Get-Now), "lively=$([int]$run)", "livelystart=$([int](Set-LivelyStart $false))") | Out-File $kept -Encoding ascii }
    Stop-Mine 'theme-widgets', 'theme-panel', 'theme-button'; Stop-Dock; Set-Plain
  } else {
    $mode = 'check'; if (Test-Path $kept) { $old = @(Get-Content $kept); $mode = $old[0]; $run = $old -contains 'lively=1'; if ($old -contains 'livelystart=1') { [void](Set-LivelyStart $true) } }
    if ($run -and $lively -and -not (Test-Lively)) { explorer.exe $lively }
    Start-Dock; Start-Sleep 6; Remove-Item $kept -ErrorAction SilentlyContinue; & "$PSScriptRoot\switch.ps1" -Mode $mode
  }
  "now: $To"
} catch {
  $why = $_.Exception.Message; '{0:yyyy-MM-dd HH:mm:ss}  {1}: {2}' -f (Get-Date), $To, $why | Out-File $log -Append -Encoding utf8
  if ($before -and -not (Test-Dock)) { try { Start-Dock } catch { 'the dock could not be opened again' } }
  "could not change: $why"; exit 1
}
exit 0
