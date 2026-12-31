using System;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;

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
