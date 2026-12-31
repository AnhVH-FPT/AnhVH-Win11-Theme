# Lays out the desktop icons above the dock and switches "Auto arrange icons" off, so that they stay there.
#   icons.ps1          lay out again (also after adding many icons)
#   icons.ps1 -Check   only says where the icons are
#   icons.ps1 -Undo    "Auto arrange icons" on again
#   icons.ps1 -Size 38  icons of that size, laid out anew (Windows' own medium size: 48)
#   icons.ps1 -Space 74 -Rows 80  room for each icon, across and down, in points of 100 % (without -Rows the same for both; Windows' own: about 75)
#   icons.ps1 -IfNeeded   lay out only if some stand level with the dock (runs when the dock starts)
param([switch]$Check, [switch]$Undo, [switch]$IfNeeded, [ValidateRange(0, 96)][int]$Size, [ValidateRange(50, 150)][int]$Space, [ValidateRange(50, 150)][int]$Rows)
$ErrorActionPreference = 'Stop'; New-Item -ItemType Directory -Force "$(Split-Path $PSScriptRoot)\state" | Out-Null
Add-Type @'
using System; using System.Runtime.InteropServices; using System.Threading;
public static class DeskIcons {
  [StructLayout(LayoutKind.Sequential)] public struct P { public int x, y; }
  [StructLayout(LayoutKind.Sequential)] public struct R { public int l, t, r, b; }
  [StructLayout(LayoutKind.Sequential)] struct MI { public int cb; public R mon, work; public int flags; }
  [DllImport("user32.dll")] static extern IntPtr SetThreadDpiAwarenessContext(IntPtr c);
  [DllImport("user32.dll")] static extern IntPtr MonitorFromPoint(long p, int f);
  [DllImport("user32.dll")] static extern bool GetMonitorInfo(IntPtr m, ref MI i);
  [DllImport("shcore.dll")] static extern int GetDpiForMonitor(IntPtr m, int t, out int x, out int y);
  [DllImport("user32.dll")] static extern bool SystemParametersInfo(int a, int p, ref R r, int w);
  [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern IntPtr FindWindow(string c, string t);
  [DllImport("user32.dll")] static extern IntPtr SendMessageTimeout(IntPtr h, uint m, IntPtr w, IntPtr l, uint f, uint t, out IntPtr r);

  [ComImport, Guid("85CB6900-4D95-11CF-960C-0080C7F4EE85"), InterfaceType(ComInterfaceType.InterfaceIsDual)] interface IShellWindows {
    int Count(); [return: MarshalAs(UnmanagedType.IDispatch)] object Item(object i); [return: MarshalAs(UnmanagedType.IUnknown)] object NewEnum();
    void a(); void b(); void c(); void d(); void e();
    [return: MarshalAs(UnmanagedType.IDispatch)] object FindWindowSW([In] ref object loc, [In] ref object root, int cls, out int hwnd, int opt);
  }
  [ComImport, Guid("6D5140C1-7436-11CE-8034-00AA006009FA"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)] interface ISP {
    [return: MarshalAs(UnmanagedType.IUnknown)] object QueryService(ref Guid s, ref Guid i);
  }
  [ComImport, Guid("000214E2-0000-0000-C000-000000000046"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)] interface IShellBrowser {
    void a(); void b(); void c(); void d(); void e(); void f(); void g(); void h(); void i(); void j(); void k(); void l();
    [return: MarshalAs(UnmanagedType.IUnknown)] object QueryActiveShellView();
  }
  [ComImport, Guid("1AF3A467-214F-4298-908E-06B03E0B39F9"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)] interface IFolderView2 {
    void a(); void b(); void c(); IntPtr Item(int i); int ItemCount(int f); void d(); void e(); void f(); P GetItemPosition(IntPtr pidl);
    void g(); void h(); [PreserveSig] int GetAutoArrange(); void i();
    void SelectAndPositionItems(uint n, [In, MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 0)] IntPtr[] ids, [In, MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 0)] P[] at, uint flags);
    void k(); void l(); void m(); void n(); void o(); void p(); void q();
    void SetCurrentFolderFlags(uint mask, uint flags); uint GetCurrentFolderFlags();
    void r(); void s(); void t(); void u(); void v(); void w(); void x(); void y(); void z(); void SetViewModeAndIconSize(int mode, int size); void GetViewModeAndIconSize(out int mode, out int size);
  }
  [ComImport, Guid("000214E3-0000-0000-C000-000000000046"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)] interface IShellView {
    void a(); void b(); void c(); void d(); void e(); void f(); void g(); void h(); void i(); void j(); void SaveViewState();
  }
  static IFolderView2 View() {
    var w = (IShellWindows)Activator.CreateInstance(Type.GetTypeFromCLSID(new Guid("9BA05972-F6A8-11CF-A442-00A0C90A8F39")));
    object loc = 0, root = null; int h; var d = (ISP)w.FindWindowSW(ref loc, ref root, 8, out h, 1);
    var s = new Guid("4C96BE40-915C-11CF-99D3-00AA004AE837"); var i = typeof(IShellBrowser).GUID;
    return (IFolderView2)((IShellBrowser)d.QueryService(ref s, ref i)).QueryActiveShellView();
  }
  public static bool Auto { get { return (View().GetCurrentFolderFlags() & 1) != 0; } set { View().SetCurrentFolderFlags(1, value ? 1u : 0u); } }
  public static int Size { get { int m, s; View().GetViewModeAndIconSize(out m, out s); return s; } set { View().SetViewModeAndIconSize(1, value); } }
  [DllImport("user32.dll")] static extern bool SystemParametersInfo(int a, int p, IntPtr r, int w);
  [DllImport("user32.dll")] static extern int GetDpiForSystem();
  // Kept by Windows, for every folder view with icons.
  public static void Space(int points, int rows) {
    SetThreadDpiAwarenessContext((IntPtr)(-2)); int px = points * GetDpiForSystem() / 96, py = rows * GetDpiForSystem() / 96;
    SystemParametersInfo(0x0D, px, IntPtr.Zero, 3); SystemParametersInfo(0x18, py, IntPtr.Zero, 3);
  }
  public static P[] Places() {
    var v = View(); var r = new P[v.ItemCount(2)];
    for (int i = 0; i < r.Length; i++) { var id = v.Item(i); try { r[i] = v.GetItemPosition(id); } finally { Marshal.FreeCoTaskMem(id); } }
    return r;
  }
  // How many stand level with the dock on the main screen. 75: about the height of an icon with its name.
  public static int Level(int keep) {
    SetThreadDpiAwarenessContext((IntPtr)(-4));
    var i = Info(); int dx, dy, n = 0; GetDpiForMonitor(MonitorFromPoint(0, 1), 0, out dx, out dy);
    foreach (var p in Places()) if (p.x >= i.mon.l && p.x < i.mon.r && p.y < i.mon.b && p.y + 75 * dx / 96 > i.mon.b - keep * dx / 96) n++;
    return n;
  }
  // What makes Windows lay the icons out anew: the news that the work area changed.
  public static void Shake() { IntPtr r; SendMessageTimeout(FindWindow("Progman", null), 0x1A, (IntPtr)0x2F, IntPtr.Zero, 2, 3000, out r); }
  static MI Info() { var i = new MI(); i.cb = Marshal.SizeOf(i); GetMonitorInfo(MonitorFromPoint(0, 1), ref i); return i; }
  // With auto arrange on, the icons follow the work area: make it shorter for a moment, then fix them where they are.
  public static void LayOut(int keep) {
    SetThreadDpiAwarenessContext((IntPtr)(-4));
    var i = Info(); int dx, dy; GetDpiForMonitor(MonitorFromPoint(0, 1), 0, out dx, out dy);
    var full = i.work; var low = full; low.b = Math.Min(full.b, i.mon.b - keep * dx / 96); IntPtr r;
    Auto = true;
    try {
      SystemParametersInfo(0x2F, 0, ref low, 0);
      SendMessageTimeout(FindWindow("Progman", null), 0x1A, (IntPtr)0x2F, IntPtr.Zero, 2, 3000, out r);
      Thread.Sleep(2500);
      Auto = false;
      var v = View(); var at = Places(); var ids = new IntPtr[at.Length];
      for (int n = 0; n < ids.Length; n++) ids[n] = v.Item(n);
      SystemParametersInfo(0x2F, 0, ref full, 0);
      // Windows remembers a layout for each size of the work area, and goes back to the old one for this size.
      // Let it do so first, then put every icon in its new place.
      Shake(); Thread.Sleep(1500);
      try { v.SelectAndPositionItems((uint)ids.Length, ids, at, 0x80); ((IShellView)v).SaveViewState(); } finally { foreach (var id in ids) Marshal.FreeCoTaskMem(id); }
    } finally { SystemParametersInfo(0x2F, 0, ref full, 0); }
  }
}
'@
function Show-Icons {
  $p = [DeskIcons]::Places()
  "icon size: $([DeskIcons]::Size); auto arrange: $([DeskIcons]::Auto); icons: $($p.Count); columns: $(@($p.x | Sort-Object -Unique).Count); rows: $(@($p.y | Sort-Object -Unique).Count); lowest top edge: $(($p.y | Measure-Object -Maximum).Maximum)"
}
# The shape of the layout. Those from before are kept: Windows brings it back when the dock starts, and -IfNeeded knows it by this.
function Get-Shape { $p = [DeskIcons]::Places(); "$(@($p.x | Sort-Object -Unique).Count) $(@($p.y | Sort-Object -Unique).Count) $(($p.y | Measure-Object -Maximum).Maximum)" }
$old = "$(Split-Path $PSScriptRoot)\state\icons.txt"
Show-Icons
$level = [DeskIcons]::Level(64)
"level with the dock: $level"
if ($Space) { [DeskIcons]::Space($Space, $(if ($Rows) { $Rows } else { $Space })); Start-Sleep 1 }
if ($Size) { [DeskIcons]::Size = $Size; Start-Sleep 1 }
if ($Check) { return }
$before = Get-Shape
if ($IfNeeded -and -not $level -and -not ((Test-Path $old) -and [IO.File]::ReadAllLines($old) -contains $before)) { return }
if ($Undo) { [DeskIcons]::Auto = $true; Remove-Item $old -ErrorAction SilentlyContinue } else {
  [DeskIcons]::LayOut(64); Start-Sleep 1
  $now = Get-Shape; $all = @(if (Test-Path $old) { [IO.File]::ReadAllLines($old) }) + $before | Where-Object { $_ -and $_ -ne $now } | Select-Object -Unique -Last 6
  [IO.File]::WriteAllLines($old, [string[]]@($all))
}
Start-Sleep 1
Show-Icons
