// The light and dark button among the tray icons: a sun when it is light, a moon when it is dark. A click runs switch.ps1, which does the work.
// Switched off in its menu it leaves the file state\button.off, and stays off until install.ps1 runs again. Build: ..\build.ps1.
using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using Microsoft.Win32;

static class Program {
  [DllImport("user32.dll")] static extern bool DestroyIcon(IntPtr h);
  static readonly string Script = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\switch.ps1"));
  static NotifyIcon icon; static Process work; static bool? shown; static bool shownBusy;

  static bool Light() {
    using (var k = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize"))
      return k != null && Equals(k.GetValue("SystemUsesLightTheme"), 1);
  }
  static bool Busy { get { return work != null && !work.HasExited; } }

  static Icon Draw(bool light, bool busy) {
    using (var b = new Bitmap(64, 64)) {
      using (var g = Graphics.FromImage(b)) {
        g.SmoothingMode = SmoothingMode.AntiAlias;
        int a = busy ? 120 : 255;
        if (light) {
          var c = Color.FromArgb(a, 232, 132, 10);
          using (var f = new SolidBrush(c)) g.FillEllipse(f, 19, 19, 26, 26);
          using (var p = new Pen(c, 5.5f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
            for (int i = 0; i < 8; i++) { double r = i * Math.PI / 4; float x = (float)Math.Cos(r), y = (float)Math.Sin(r); g.DrawLine(p, 32 + 20.5f * x, 32 + 20.5f * y, 32 + 27f * x, 32 + 27f * y); }
        } else {
          using (var moon = new GraphicsPath()) using (var cut = new GraphicsPath()) {
            moon.AddEllipse(9, 9, 46, 46); cut.AddEllipse(25, 1, 42, 42);
            using (var r = new Region(moon)) using (var f = new SolidBrush(Color.FromArgb(255, 214, 224, 255))) {
              // A region has hard edges: draw it large and let it shrink.
              using (var big = new Bitmap(256, 256)) {
                using (var h = Graphics.FromImage(big)) { r.Exclude(cut); h.ScaleTransform(4, 4); h.FillRegion(f, r); }
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                var m = new System.Drawing.Imaging.ColorMatrix { Matrix33 = a / 255f };
                using (var at = new System.Drawing.Imaging.ImageAttributes()) { at.SetColorMatrix(m); g.DrawImage(big, new Rectangle(0, 0, 64, 64), 0, 0, 256, 256, GraphicsUnit.Pixel, at); }
              }
            }
          }
        }
      }
      return Icon.FromHandle(b.GetHicon());
    }
  }
  static void Show(bool light, bool busy) {
    if (shown == light && shownBusy == busy) return;
    shown = light; shownBusy = busy;
    var old = icon.Icon; icon.Icon = Draw(light, busy);
    icon.Text = busy ? "Đang đổi giao diện…" : light ? "Đang sáng. Bấm để chuyển sang tối" : "Đang tối. Bấm để chuyển sang sáng";
    if (old != null) { DestroyIcon(old.Handle); old.Dispose(); }
  }
  static void Run(string mode) {
    if (Busy) return;
    work = Process.Start(new ProcessStartInfo("powershell.exe", "-NoProfile -ExecutionPolicy Bypass -File \"" + Script + "\" -Mode " + mode) { UseShellExecute = false, CreateNoWindow = true, WorkingDirectory = Path.GetDirectoryName(Script) });
    if (mode == "check") return;
    // Show at once what it will be.
    { Show(mode == "light", true); Bar(mode == "light"); }
  }

  // The bar changes at once; the script needs some seconds for the wallpaper.
  [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern IntPtr SendMessageTimeout(IntPtr h, uint m, IntPtr w, string l, uint f, uint t, out IntPtr r);
  static void Bar(bool light) {
    new Thread(() => {
      Registry.SetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize", "SystemUsesLightTheme", light ? 1 : 0, RegistryValueKind.DWord);
      IntPtr r; SendMessageTimeout((IntPtr)0xffff, 0x1A, IntPtr.Zero, "ImmersiveColorSet", 2, 500, out r);
    }) { IsBackground = true }.Start();
  }
  [STAThread] static void Main() {
    bool first; using (new Mutex(true, @"Local\anhvh-theme-button", out first)) {
      if (!first) return;
      Application.EnableVisualStyles();
      var menu = new ContextMenuStrip();
      menu.Items.Add("Giao diện sáng", null, delegate { Run("light"); });
      menu.Items.Add("Giao diện tối", null, delegate { Run("dark"); });
      menu.Items.Add(new ToolStripSeparator());
      menu.Items.Add("Tắt nút này", null, delegate { File.WriteAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\state\button.off"), ""); Application.Exit(); });
      icon = new NotifyIcon { ContextMenuStrip = menu };
      icon.MouseClick += (s, e) => { if (e.Button == MouseButtons.Left) Run(Light() ? "dark" : "light"); };
      Show(Light(), false); icon.Visible = true;
      // The clock or a menu may change it too.
      var t = new System.Windows.Forms.Timer { Interval = 700 }; t.Tick += delegate { if (!Busy) Show(Light(), false); }; t.Start();
      // Another screen was plugged in or taken away: once that has settled, see that each one has the wallpaper.
      var late = new System.Windows.Forms.Timer { Interval = 6000 }; late.Tick += delegate { if (Busy) return; late.Stop(); Run("check"); };
      SystemEvents.DisplaySettingsChanged += delegate { late.Stop(); late.Start(); };
      Application.Run(); icon.Visible = false; icon.Dispose();
    }
  }
}
