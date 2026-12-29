// After sleep the wallpaper of Lively sometimes comes to lie over the desktop icons: this puts the icons on top again.
// When another set of screens is connected, ..\switch.ps1 gives the new one its wallpaper.
// And Seelen UI sometimes fails to put its dock and bar back on a screen. This notices it and has reopen-seelen.ps1 open Seelen anew.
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
  // Another set of screens, and it has stayed for a while: Seelen makes its bars itself, the wallpaper and the icons need a hand.
  static void Screens() {
    var now = Connected(); if (now == "") return; if (known == null) { known = seen = now; return; }
    if (now != seen) { seen = now; changed = DateTime.UtcNow; }
    if (now == known || (DateTime.UtcNow - changed).TotalSeconds < 4) return;
    known = now; Script("switch.ps1", "-Mode check -NewScreen");
  }
  static void Script(string name, string args) {
    var script = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\" + name));
    using (Process.Start(new ProcessStartInfo("powershell.exe", "-NoProfile -ExecutionPolicy Bypass -File \"" + script + "\" " + args) { UseShellExecute = false, CreateNoWindow = true })) { }
  }
  static DateTime since, last; static int screens; static readonly List<DateTime> done = new List<DateTime>();

  static bool Broken(out string what) {
    what = null; var ids = new HashSet<int>(); var now = DateTime.Now;
    foreach (var p in Process.GetProcessesByName("seelen-ui")) using (p) { if ((now - p.StartTime).TotalSeconds < 45) return false; ids.Add(p.Id); }
    // Behind the lock screen nothing can be told.
    var locked = Process.GetProcessesByName("LogonUI"); foreach (var p in locked) p.Dispose();
    if (ids.Count == 0 || locked.Length > 0) return false;
    int bars = 0, docks = 0, n = GetSystemMetrics(80); if (n != screens) { screens = n; return false; }
    EnumWindows((h, l) => { int pid; GetWindowThreadProcessId(h, out pid); if (ids.Contains(pid)) { var s = new StringBuilder(64); GetWindowText(h, s, 64); var t = s.ToString(); if (t == "Fancy Toolbar") bars++; else if (t == "Dock/Taskbar") docks++; } return true; }, IntPtr.Zero);
    what = "screens " + n + ", bars " + bars + ", docks " + docks;
    // None at all of one kind while the other is there: switched off in the settings.
    return (bars < n && (bars > 0 || docks == 0)) || (docks < n && (docks > 0 || bars == 0));
  }
  // The icons and the wallpapers are neighbours in one window: the icons belong first.
  static void Icons() {
    var icons = FindWindowEx(FindWindow("Progman", null), IntPtr.Zero, "SHELLDLL_DefView", null);
    if (icons != IntPtr.Zero && GetWindow(icons, 3) != IntPtr.Zero) SetWindowPos(icons, IntPtr.Zero, 0, 0, 0, 0, 0x4013); // no move, no size, no focus, do not wait
  }
  public static void Look() {
    Icons(); Screens();
    var now = DateTime.UtcNow; string what;
    // A long gap means the computer slept: count anew.
    if (!Broken(out what) || (now - last).TotalSeconds > 15) { since = now; last = now; return; }
    last = now; if ((now - since).TotalSeconds < 20) return;
    done.RemoveAll(t => (now - t).TotalHours > 1); if (done.Count >= 3 || done.Any(t => (now - t).TotalMinutes < 3)) return; // not for ever
    done.Add(now); since = now;
    Script("reopen-seelen.ps1", "-Why \"" + what + "\"");
  }
}
