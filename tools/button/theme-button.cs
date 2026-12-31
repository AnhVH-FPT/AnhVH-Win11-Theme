// The button on the dock that opens "Chỉnh sửa giao diện" (light and dark, wallpapers, themes). The dock shows notification-area icons that
// are pinned; this puts one there.
// It also sees to the wallpaper when screens come and go (switch.ps1).
// Switched off in its menu it leaves the file state\button.off, and stays off until install.ps1 runs again. Build: ..\build.ps1.
using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Threading;
using System.Windows.Forms;
using Microsoft.Win32;

static class Program {
  static readonly string Script = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\switch.ps1"));
  static readonly string Look = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\chooser\theme-chooser"));
  static NotifyIcon icon; static Process work;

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
      // Another screen was plugged in or taken away: once that has settled, see that each one has the wallpaper.
      var late = new System.Windows.Forms.Timer { Interval = 6000 }; late.Tick += delegate { if (Busy) return; late.Stop(); Run("check"); };
      SystemEvents.DisplaySettingsChanged += delegate { late.Stop(); late.Start(); };
      Application.Run(); icon.Visible = false; icon.Dispose();
    }
  }
}
