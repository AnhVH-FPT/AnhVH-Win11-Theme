# The screens and what covers them; for switch.ps1, which loads this file.
#   Get-Screens            every screen: Path (its id in Windows), Number (as Lively counts), W, H, Scale, Players (process ids of the moving wallpapers that cover it)
#   Set-Stills <name> <t>  puts under the moving wallpaper a still one of the same layout, drawn for that very screen (kept in state\per-screen)
# Lively does not always call a screen by the name Windows has for it, so wallpapers are found by where they lie.
Add-Type @"
using System; using System.Collections.Generic; using System.Runtime.InteropServices; using System.Text;
public class OneScreen { public string Path, Device; public int X, Y, W, H, Number; public double Scale; public int[] Players; }
public static class ScreenList {
  delegate bool Each(IntPtr h, IntPtr l); delegate bool EachMon(IntPtr m, IntPtr dc, IntPtr r, IntPtr l);
  [StructLayout(LayoutKind.Sequential)] struct R { public int l, t, r, b; }
  [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)] struct MI { public int cb; public R all, work; public int flags; [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string name; }
  [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)] struct D { public int cb; [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string name; [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string text; public int flags; [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string id; [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string key; }
  [DllImport("user32.dll")] static extern IntPtr SetThreadDpiAwarenessContext(IntPtr v);
  [DllImport("user32.dll")] static extern bool EnumDisplayMonitors(IntPtr dc, IntPtr r, EachMon e, IntPtr l);
  [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern bool GetMonitorInfo(IntPtr m, ref MI i);
  [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern bool EnumDisplayDevices(string d, uint i, ref D o, uint f);
  [DllImport("shcore.dll")] static extern int GetDpiForMonitor(IntPtr m, int kind, out uint x, out uint y);
  [DllImport("user32.dll")] static extern bool EnumWindows(Each e, IntPtr l);
  [DllImport("user32.dll")] static extern bool EnumChildWindows(IntPtr p, Each e, IntPtr l);
  [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern int GetClassName(IntPtr h, StringBuilder s, int n);
  [DllImport("user32.dll")] static extern int GetWindowThreadProcessId(IntPtr h, out int p);
  [DllImport("user32.dll")] static extern bool GetWindowRect(IntPtr h, out R r);
  [DllImport("user32.dll")] static extern bool IsWindowVisible(IntPtr h);
  public static OneScreen[] All(int[] players) {
    var old = SetThreadDpiAwarenessContext((IntPtr)(-4));
    try {
      var l = new List<OneScreen>();
      EnumDisplayMonitors(IntPtr.Zero, IntPtr.Zero, (m, a, b, c) => {
        var i = new MI(); i.cb = Marshal.SizeOf(i); if (!GetMonitorInfo(m, ref i)) return true; uint x, y; GetDpiForMonitor(m, 0, out x, out y);
        var d = new D(); d.cb = Marshal.SizeOf(d); EnumDisplayDevices(i.name, 0, ref d, 1);
        l.Add(new OneScreen { Path = d.id, Device = i.name, X = i.all.l, Y = i.all.t, W = i.all.r - i.all.l, H = i.all.b - i.all.t, Scale = x / 96.0 }); return true; }, IntPtr.Zero);
      l.Sort((a, b) => a.Device.Length != b.Device.Length ? a.Device.Length - b.Device.Length : string.CompareOrdinal(a.Device, b.Device)); // Lively counts them in this order
      var on = new List<KeyValuePair<int, R>>();
      EnumWindows((h, z) => { var s = new StringBuilder(64); GetClassName(h, s, 64); var c = s.ToString(); if (c == "Progman" || c == "WorkerW") EnumChildWindows(h, (k, q) => { int p; GetWindowThreadProcessId(k, out p); R r; if (Array.IndexOf(players, p) >= 0 && IsWindowVisible(k) && GetWindowRect(k, out r)) on.Add(new KeyValuePair<int, R>(p, r)); return true; }, IntPtr.Zero); return true; }, IntPtr.Zero);
      for (int n = 0; n < l.Count; n++) { var s = l[n]; s.Number = n + 1; var ids = new HashSet<int>(); foreach (var w in on) { var r = w.Value; if (Math.Abs(r.l - s.X) < 3 && Math.Abs(r.t - s.Y) < 3 && Math.Abs(r.r - r.l - s.W) < 3 && Math.Abs(r.b - r.t - s.H) < 3) ids.Add(w.Key); } s.Players = new int[ids.Count]; ids.CopyTo(s.Players); }
      return l.ToArray();
    } finally { SetThreadDpiAwarenessContext(old); }
  }
}
[ComImport, Guid("B92B56A9-8B55-4E14-9A89-0199BBB6F93B"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface IOneWallpaper { void SetWallpaper([MarshalAs(UnmanagedType.LPWStr)] string m, [MarshalAs(UnmanagedType.LPWStr)] string p); [return: MarshalAs(UnmanagedType.LPWStr)] string GetWallpaper([MarshalAs(UnmanagedType.LPWStr)] string m); }
public static class OneWall {
  static IOneWallpaper W() { return (IOneWallpaper)Activator.CreateInstance(Type.GetTypeFromCLSID(new Guid("C2CF3110-460E-4fc1-B9D0-8A1C0C9CC4BD"))); }
  public static bool Set(string m, string p) { var w = W(); try { if (string.Equals(w.GetWallpaper(m), p, StringComparison.OrdinalIgnoreCase)) return false; } catch (COMException) { } w.SetWallpaper(m, p); return true; }
}
"@
function Get-Screens([string]$Playing) { # -Playing: count only players that show this folder
  $run = @(Get-CimInstance Win32_Process -Filter "Name like 'Lively.Player%'" | Where-Object { -not $Playing -or ($_.CommandLine -and $_.CommandLine.IndexOf($Playing, [StringComparison]::OrdinalIgnoreCase) -ge 0) } | ForEach-Object { [int]$_.ProcessId })
  [ScreenList]::All([int[]]$run)
}
function Set-Stills([string]$Name, [double]$At, $Screens = (Get-Screens)) {
  $page = "$(Split-Path $PSScriptRoot)\wallpapers\moving\$Name\index.html"; $dir = "$(Split-Path $PSScriptRoot)\state\per-screen"
  $edge = "${env:ProgramFiles(x86)}\Microsoft\Edge\Application\msedge.exe"; [void](New-Item -ItemType Directory -Force $dir); $jobs = @()
  $want = foreach ($s in $Screens) { [pscustomobject]@{ s = $s; file = [string]::Format([Globalization.CultureInfo]::InvariantCulture, '{0}\{1} {2}x{3} {4:0.##} t{5}.png', $dir, $Name, $s.W, $s.H, $s.Scale, $At) } }
  foreach ($g in $want | Group-Object file) { $f = $g.Name; $s = $g.Group[0].s
    if ((Test-Path $f) -and (Get-Item $f).LastWriteTime -ge (Get-Item $page).LastWriteTime) { continue }
    if (-not (Test-Path $edge)) { continue }
    $tmp = Join-Path $env:TEMP ('anhvh-theme-' + [guid]::NewGuid().ToString('N')); $c = [Globalization.CultureInfo]::InvariantCulture
    $url = ([Uri]$page).AbsoluteUri + '?t=' + $At.ToString($c)
    $size = "$([int][Math]::Ceiling($s.W / $s.Scale)),$([int][Math]::Ceiling($s.H / $s.Scale))"
    $p = Start-Process $edge -PassThru -WindowStyle Hidden -ArgumentList '--headless=new', "--user-data-dir=`"$tmp`"", '--no-first-run', '--hide-scrollbars', "--window-size=$size", "--force-device-scale-factor=$($s.Scale.ToString($c))", '--virtual-time-budget=1500', "--screenshot=`"$tmp.png`"", "`"$url`""
    $jobs += [pscustomobject]@{ p = $p; tmp = $tmp; file = $f }
  }
  foreach ($j in $jobs) { if (-not $j.p.WaitForExit(25000)) { try { $j.p.Kill() } catch { } }; if (Test-Path "$($j.tmp).png") { Move-Item "$($j.tmp).png" $j.file -Force }; Remove-Item $j.tmp -Recurse -Force -ErrorAction SilentlyContinue }
  $all = $true; foreach ($w in $want) { if ($w.s.Path -and (Test-Path $w.file)) { [void][OneWall]::Set($w.s.Path, $w.file) } else { $all = $false } }
  $all # false: some screen got none
}
