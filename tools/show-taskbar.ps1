# Shows the taskbar of Windows again. Seelen 2.9.0 leaves it hidden when it quits: its guard inside Explorer waits for a message of its own.
# Run it only once Seelen UI is closed. Says "taskbar shown" or ends with an error.
$ErrorActionPreference = 'Stop'
Add-Type @'
using System; using System.Runtime.InteropServices;
public static class Tray {
  [StructLayout(LayoutKind.Sequential)] struct Bar { public int size; public IntPtr h; public uint msg, edge; public int l, t, r, b; public IntPtr p; }
  [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern IntPtr FindWindowEx(IntPtr p, IntPtr after, string c, IntPtr t);
  [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern uint RegisterWindowMessage(string s);
  [DllImport("user32.dll")] static extern IntPtr SendMessageTimeout(IntPtr h, uint m, IntPtr w, IntPtr l, uint f, uint ms, IntPtr r);
  [DllImport("user32.dll")] static extern bool ShowWindowAsync(IntPtr h, int c);
  [DllImport("user32.dll")] static extern bool IsWindowVisible(IntPtr h);
  [DllImport("shell32.dll")] static extern IntPtr SHAppBarMessage(uint m, ref Bar b);
  [DllImport("dwmapi.dll")] static extern int DwmGetWindowAttribute(IntPtr h, int a, out int v, int n);
  // True once every taskbar is there to see.
  public static bool Show() {
    uint detach = RegisterWindowMessage("SeelenUI.TaskbarGuard.Detach"); bool all = true, any = false;
    foreach (var c in new[] { "Shell_TrayWnd", "Shell_SecondaryTrayWnd" })
      for (var h = FindWindowEx(IntPtr.Zero, IntPtr.Zero, c, IntPtr.Zero); h != IntPtr.Zero; h = FindWindowEx(IntPtr.Zero, h, c, IntPtr.Zero)) {
        int cloak; DwmGetWindowAttribute(h, 14, out cloak, 4); any = true;
        if (cloak == 0 && IsWindowVisible(h)) continue;
        all = false;
        SendMessageTimeout(h, detach, IntPtr.Zero, IntPtr.Zero, 2, 1500, IntPtr.Zero);
        var b = new Bar { h = h, p = (IntPtr)2 }; b.size = Marshal.SizeOf(typeof(Bar)); SHAppBarMessage(10, ref b); // always on top, not hiding by itself
        ShowWindowAsync(h, 1);
      }
    return any && all;
  }
}
'@
for ($i = 0; $i -lt 10; $i++) { if ([Tray]::Show()) { 'taskbar shown'; return }; Start-Sleep -Milliseconds 500 }
throw 'the taskbar of Windows stays hidden'
