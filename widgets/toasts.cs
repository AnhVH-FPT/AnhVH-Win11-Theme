using System;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;

// Notifications of Windows come up at the bottom right, on top of the bar. This moves their window to the middle of the upper edge; what is in it, and
// what it does, stays Windows' own. the copy in the dock is switched off (tools\shell.ps1).
static class Toasts {
  delegate void Heard(IntPtr hook, uint ev, IntPtr h, int o, int c, uint t, uint at); [StructLayout(LayoutKind.Sequential)] struct R { public int l, t, r, b; }
  [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern IntPtr FindWindowEx(IntPtr p, IntPtr after, string c, string t);
  [DllImport("user32.dll")] static extern bool IsWindow(IntPtr h);
  [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr h, out uint p);
  [DllImport("user32.dll")] static extern bool GetWindowRect(IntPtr h, out R r);
  [DllImport("user32.dll")] static extern bool SetWindowPos(IntPtr h, IntPtr after, int x, int y, int w, int t, uint flags);
  [DllImport("user32.dll")] static extern IntPtr SetWinEventHook(uint from, uint to, IntPtr m, Heard f, uint pid, uint thread, uint flags);
  [DllImport("user32.dll")] static extern bool UnhookWinEvent(IntPtr h);
  static IntPtr window, hook; static readonly Heard ear = (a, b, h, o, c, t, at) => { if (h == window && o == 0) Move(); };
  // Once in a while: its host starts late and may start anew. It is the larger of the two windows of ShellExperienceHost; its title depends on the language.
  public static void Look() {
    if (window != IntPtr.Zero && IsWindow(window)) { Move(); return; }
    window = IntPtr.Zero; if (hook != IntPtr.Zero) { UnhookWinEvent(hook); hook = IntPtr.Zero; } var hosts = System.Diagnostics.Process.GetProcessesByName("ShellExperienceHost"); uint pid = 0;
    for (var h = IntPtr.Zero; (h = FindWindowEx(IntPtr.Zero, h, "Windows.UI.Core.CoreWindow", null)) != IntPtr.Zero; ) { uint p; GetWindowThreadProcessId(h, out p); R r; if (hosts.Any(x => x.Id == p) && GetWindowRect(h, out r) && r.r - r.l > 200 && r.r - r.l < 1200) { window = h; pid = p; } }
    foreach (var x in hosts) x.Dispose(); if (window != IntPtr.Zero) { hook = SetWinEventHook(0x8002, 0x8018, IntPtr.Zero, ear, pid, 0, 0); Move(); }
  }
  static void Move() {
    R r; if (!GetWindowRect(window, out r) || r.b - r.t < 20) return; var s = Screen.FromRectangle(Rectangle.FromLTRB(r.l, r.t, r.r, r.b)).Bounds; int x = s.Left + (s.Width - (r.r - r.l)) / 2;
    if (r.l != x || r.t != s.Top) SetWindowPos(window, IntPtr.Zero, x, s.Top, 0, 0, 0x15);
  }
}

// Icons of programs go to the first window called Shell_TrayWnd, which has to be the dock's. After a change of screens Windows sometimes leaves its own
// hidden taskbar in the layer it has while Start is open, above everything the dock can reach, and the icons on the bar are gone. Opening Start and
// closing it again puts that right. Only when it has stayed so for a while, nothing of Windows is open, and nothing fills the screen.
static class TrayPlace {
  [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern IntPtr FindWindow(string c, string t);
  [DllImport("user32.dll")] static extern bool GetWindowBand(IntPtr h, out int band);
  [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
  [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr h, out uint p);
  [DllImport("user32.dll")] static extern bool PostMessage(IntPtr h, uint m, IntPtr w, IntPtr l);
  [DllImport("shell32.dll")] static extern int SHQueryUserNotificationState(out int state);
  static readonly string[] windows = { "searchhost", "startmenuexperiencehost", "shellexperiencehost", "shellhost", "lockapp", "logonui" };
  static int wrong; static DateTime done = DateTime.MinValue;
  static bool Quiet() {
    int s; if (SHQueryUserNotificationState(out s) != 0 || s != 5) return false; uint p; GetWindowThreadProcessId(GetForegroundWindow(), out p);
    try { using (var x = System.Diagnostics.Process.GetProcessById((int)p)) return !windows.Contains(x.ProcessName.ToLowerInvariant()); } catch (ArgumentException) { return false; }
  }
  // once a second
  public static void Look(Action<string> note) {
    var h = FindWindow("Shell_TrayWnd", null); int band; if (h == IntPtr.Zero || !GetWindowBand(h, out band) || band <= 1) { wrong = 0; return; }
    if (++wrong < 8 || (DateTime.UtcNow - done).TotalSeconds < 60 || !Quiet()) return;
    wrong = 0; done = DateTime.UtcNow; note("tray: the taskbar of Windows was in layer " + band); PostMessage(h, 0x112, (IntPtr)0xF130, IntPtr.Zero);
    var t = new Timer { Interval = 450 }; t.Tick += (o, e) => { t.Dispose(); PostMessage(h, 0x112, (IntPtr)0xF130, IntPtr.Zero); }; t.Start();
  }
}
