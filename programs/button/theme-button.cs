// The button on the dock that opens "Chỉnh sửa giao diện" (light and dark, wallpapers, themes). The dock shows notification-area icons that
// are pinned; this puts one there.
// It also sees to the wallpaper when screens come and go (switch.ps1).
// Switched off in its menu it leaves the file state\button.off, and stays off until install.ps1 runs again. Build: ..\..\tools\build.ps1.
using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using Microsoft.Win32;

static class Program {
  static readonly string Script = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\tools\switch.ps1"));
  static readonly string Look = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\chooser\theme-chooser"));
  static NotifyIcon icon; static Process work;

  // Right after signing in, the hidden taskbar of Windows can be in front of the dock for a moment, and an icon added then never reaches the dock.
  // So ask now and then: whoever is in front answers no when it does not know this icon. Then it is added again.
  [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)] struct Note {
    public int size; public IntPtr window; public int id, flags, message; public IntPtr icon; [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string tip; public int state, mask;
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)] public string info; public int version; [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 64)] public string title; public int infoFlags; public Guid guid; public IntPtr balloon;
  }
  [DllImport("shell32.dll", CharSet = CharSet.Unicode)] static extern bool Shell_NotifyIcon(int what, ref Note n);
  static object Inside(string name) { return typeof(NotifyIcon).GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(icon); }
  static void Stay() {
    var n = new Note { window = ((NativeWindow)Inside("window")).Handle, id = (int)Inside("id") }; n.size = Marshal.SizeOf(n);
    if (!Shell_NotifyIcon(1, ref n)) { icon.Visible = false; icon.Visible = true; }
  }

  static bool Busy { get { return work != null && !work.HasExited; } }
  static void Run(string mode) {
    if (Busy) return;
    work = Process.Start(new ProcessStartInfo("powershell.exe", "-NoProfile -ExecutionPolicy Bypass -File \"" + Script + "\" -Mode " + mode) { UseShellExecute = false, CreateNoWindow = true, WorkingDirectory = Path.GetDirectoryName(Script) });
  }
  // Straight away: the way through Explorer took up to half a second more.
  static void Open() { using (Process.Start(new ProcessStartInfo(Look + ".exe") { UseShellExecute = false, WorkingDirectory = Path.GetDirectoryName(Look) })) { } }
  [STAThread] static void Main() {
    bool first; using (new Mutex(true, @"Local\anhvh-theme-button", out first)) {
      if (!first) return;
      Application.EnableVisualStyles();
      var menu = new ContextMenuStrip();
      menu.Items.Add("Chỉnh sửa giao diện", null, delegate { Open(); });
      menu.Items.Add(new ToolStripSeparator());
      menu.Items.Add("Tắt nút này", null, delegate { File.WriteAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\state\button.off"), ""); Application.Exit(); });
      icon = new NotifyIcon { ContextMenuStrip = menu, Text = "Chỉnh sửa giao diện" };
      icon.MouseClick += (s, e) => { if (e.Button == MouseButtons.Left) Open(); };
      using (var b = new Bitmap(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "palette.png"))) icon.Icon = Icon.FromHandle(b.GetHicon());
      icon.Visible = true;
      var stay = new System.Windows.Forms.Timer { Interval = 4000 }; stay.Tick += delegate { Stay(); }; stay.Start();
      // Another screen was plugged in or taken away: once that has settled, see that each one has the wallpaper.
      var late = new System.Windows.Forms.Timer { Interval = 6000 }; late.Tick += delegate { if (Busy) return; late.Stop(); Run("check"); };
      SystemEvents.DisplaySettingsChanged += delegate { late.Stop(); late.Start(); };
      Application.Run(); icon.Visible = false; icon.Dispose();
    }
  }
}
