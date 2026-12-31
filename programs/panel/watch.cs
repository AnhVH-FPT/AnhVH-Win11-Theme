// After sleep the wallpaper of Lively sometimes comes to lie over the desktop icons: this puts the icons on top again.
// "Show desktop" (Win+D, the corner of the taskbar) lifts the desktop over the panels (widgets\desktop): they are kept right above it.
// When another set of screens is connected, ..\..\tools\switch.ps1 gives the new one its wallpaper.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

static class Watch {
  delegate bool Each(IntPtr h, IntPtr l);
  [DllImport("user32.dll")] static extern bool EnumWindows(Each e, IntPtr l);
  [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern int GetWindowText(IntPtr h, StringBuilder s, int n);
  [DllImport("user32.dll")] static extern int GetWindowThreadProcessId(IntPtr h, out int pid);
  [DllImport("user32.dll")] static extern int GetSystemMetrics(int i);
  [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern IntPtr FindWindow(string c, string t);
  [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern IntPtr FindWindowEx(IntPtr p, IntPtr after, string c, string t);
  [DllImport("user32.dll")] static extern IntPtr GetWindow(IntPtr h, uint which);
  [DllImport("user32.dll")] static extern bool SetWindowPos(IntPtr h, IntPtr after, int x, int y, int w, int t, uint flags);
  [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)] struct Device { public int Size; [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string Name; [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string Text; public int State; [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string Id; [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string Key; }
  [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern bool EnumDisplayDevices(string of, uint i, ref Device d, uint flags);
  static string known, seen; static DateTime changed;

  static string Connected() {
    var all = new List<string>(); var d = new Device { Size = Marshal.SizeOf(typeof(Device)) };
    for (uint i = 0; EnumDisplayDevices(null, i, ref d, 0); i++) { if ((d.State & 1) == 0) continue; var m = new Device { Size = d.Size }; if (EnumDisplayDevices(d.Name, 0, ref m, 1)) all.Add(m.Id); }
    all.Sort(); return string.Join("|", all);
  }
  // Another set of screens, and it has stayed for a while: the bars come by themselves, the wallpaper and the icons need a hand.
  static void Screens() {
    var now = Connected(); if (now == "") return; if (known == null) { known = seen = now; return; }
    if (now != seen) { seen = now; changed = DateTime.UtcNow; }
    if (now == known || (DateTime.UtcNow - changed).TotalSeconds < 4) return;
    known = now; Script("switch.ps1", "-Mode check -NewScreen");
  }
  static void Script(string name, string args) {
    var script = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\tools\" + name));
    using (Process.Start(new ProcessStartInfo("powershell.exe", "-NoProfile -ExecutionPolicy Bypass -File \"" + script + "\" " + args) { UseShellExecute = false, CreateNoWindow = true })) { }
  }
  // The icons and the wallpapers are neighbours in one window: the icons belong first.
  static void Icons() {
    var icons = FindWindowEx(FindWindow("Progman", null), IntPtr.Zero, "SHELLDLL_DefView", null);
    if (icons != IntPtr.Zero && GetWindow(icons, 3) != IntPtr.Zero) SetWindowPos(icons, IntPtr.Zero, 0, 0, 0, 0, 0x4013); // no move, no size, no focus, do not wait
  }
  [StructLayout(LayoutKind.Sequential)] struct Box { public int l, t, r, b; }
  [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
  [DllImport("user32.dll")] static extern bool IsWindowVisible(IntPtr h);
  [DllImport("user32.dll")] static extern bool IsIconic(IntPtr h);
  [DllImport("user32.dll")] static extern int GetWindowLong(IntPtr h, int i);
  [DllImport("user32.dll")] static extern bool GetWindowRect(IntPtr h, out Box r);
  [DllImport("dwmapi.dll")] static extern int DwmGetWindowAttribute(IntPtr h, int what, out int v, int size);
  // The panels belong right above the desktop: over it also when it is shown, and never over a program.
  static void Panels() {
    var desk = FindWindow("Progman", null); if (desk == IntPtr.Zero) return;
    var panels = new List<IntPtr>(); var wrong = false; var past = false; var before = IntPtr.Zero;
    EnumWindows((h, l) => {
      if (h == desk) { past = true; return true; }
      var s = new StringBuilder(64); GetWindowText(h, s, 64); int v;
      if (s.ToString().StartsWith("AnhVH Theme: widgets") && IsWindowVisible(h)) { panels.Add(h); if (past) wrong = true; return true; }
      if (past) return true;
      before = h; if (panels.Count == 0 || wrong || !IsWindowVisible(h) || IsIconic(h) || (GetWindowLong(h, -20) & 8) != 0) return true;
      Box b; if (!GetWindowRect(h, out b) || b.r - b.l < 2 || b.b - b.t < 2 || (DwmGetWindowAttribute(h, 14, out v, 4) == 0 && v != 0)) return true;
      wrong = true; return true; // a program lies between a panel and the desktop
    }, IntPtr.Zero);
    if (!wrong || before == IntPtr.Zero) return;
    // 0x400: the panel is not asked, since it would send itself below the desktop.
    foreach (var p in panels) SetWindowPos(p, before, 0, 0, 0, 0, 0x4413);
  }
  public static void Keep(Action<Exception> note) {
    var front = IntPtr.Zero; int soon = 0, n = 0;
    while (true) {
      try { var f = GetForegroundWindow(); if (f != front) { front = f; soon = 5; } if (soon > 0 || n % 8 == 0) Panels(); } catch (Exception x) { note(x); }
      if (soon > 0) soon--; n++; System.Threading.Thread.Sleep(250);
    }
  }
  public static void Look() { Icons(); Screens(); }
}
