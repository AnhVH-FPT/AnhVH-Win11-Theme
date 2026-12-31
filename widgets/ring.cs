// The turning part of the ring beside a session at work. Turned by the page it costs a third of a core at 30 pictures a second, since the whole page is
// put together anew for each. Here it is a small window of its own over the page, with pictures drawn once: smooth, and next to nothing to do.
// The page says where its rings are and hides its own arc (desktop\extra.js).
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;

static class Rings {
  [StructLayout(LayoutKind.Sequential)] struct P { public int x, y; }
  [StructLayout(LayoutKind.Sequential, Pack = 1)] struct Blend { public byte op, flags, alpha, format; }
  [DllImport("user32.dll")] static extern bool UpdateLayeredWindow(IntPtr h, IntPtr screen, ref P at, ref P size, IntPtr from, ref P start, int key, ref Blend b, int how);
  [DllImport("user32.dll")] static extern bool IsWindowVisible(IntPtr h);
  [DllImport("user32.dll")] static extern IntPtr GetWindow(IntPtr h, int which);
  [DllImport("user32.dll")] static extern bool SetWindowPos(IntPtr h, IntPtr after, int x, int y, int w, int t, uint flags);
  [DllImport("gdi32.dll")] static extern IntPtr CreateCompatibleDC(IntPtr dc);
  [DllImport("gdi32.dll")] static extern IntPtr SelectObject(IntPtr dc, IntPtr o);
  const int Steps = 90; const double Turn = 1100; // ms
  class One : NativeWindow { public Sheet On; public int X, Y, Size, Now = -1; public Point Seen; public IntPtr[] Pictures; }
  static readonly List<One> all = new List<One>(); static readonly Dictionary<string, IntPtr[]> drawn = new Dictionary<string, IntPtr[]>();
  static readonly Stopwatch clock = Stopwatch.StartNew(); static readonly IntPtr dc = CreateCompatibleDC(IntPtr.Zero); static Timer timer;

  // x, y and size of each, in pixels of the window; they need not be whole ones
  public static void Set(Sheet p, IEnumerable<double[]> at, Color c) {
    foreach (var o in all.Where(o => o.On == p).ToList()) { all.Remove(o); o.DestroyHandle(); }
    foreach (var a in at) {
      int x = (int)Math.Floor(a[0]), y = (int)Math.Floor(a[1]), size = (int)Math.Ceiling(a[2]) + 1;
      var o = new One { On = p, X = x, Y = y, Size = size, Pictures = Draw(size, a[2] / 16, a[0] - x, a[1] - y, c) };
      // Owned by the window of the panels, so always right above it (inside it nothing would show: that window has no surface of its own).
      // Layered, see-through for the mouse, never active. The title is one of those that are kept on the desktop.
      o.CreateHandle(new CreateParams { Caption = "AnhVH Theme: widgets, ring", Parent = p.Handle, Style = unchecked((int)0x80000000), ExStyle = 0x80000 | 0x20 | 0x80 | 0x08000000, X = p.Left + x, Y = p.Top + y, Width = size, Height = size });
      all.Add(o);
    }
    if (timer == null) { timer = new Timer { Interval = 15 }; timer.Tick += (o, e) => Step(); }
    timer.Enabled = all.Count > 0; Step(); Show();
  }
  // Another program may have hidden them. Each goes right above its panels, without a word to them: brought to the top, it would take them along, over
  // the windows of all programs.
  public static void Show() { foreach (var o in all) if (o.Handle != IntPtr.Zero && o.On.Visible && !IsWindowVisible(o.Handle)) SetWindowPos(o.Handle, GetWindow(o.On.Handle, 3), 0, 0, 0, 0, 0x253); }
  static IntPtr[] Draw(int size, double scale, double dx, double dy, Color c) {
    var key = string.Join("|", size, scale.ToString("f3"), dx.ToString("f1"), dy.ToString("f1"), c.ToArgb()); IntPtr[] l; if (drawn.TryGetValue(key, out l)) return l;
    l = new IntPtr[Steps];
    for (int i = 0; i < Steps; i++) using (var b = new Bitmap(size, size, PixelFormat.Format32bppArgb)) using (var g = Graphics.FromImage(b)) using (var pen = new Pen(c, 2) { StartCap = LineCap.Round, EndCap = LineCap.Round }) {
      g.SmoothingMode = SmoothingMode.AntiAlias; g.PixelOffsetMode = PixelOffsetMode.HighQuality;
      g.TranslateTransform((float)dx, (float)dy); g.ScaleTransform((float)scale, (float)scale); g.TranslateTransform(8, 8); g.RotateTransform(360f * i / Steps);
      g.DrawArc(pen, -6, -6, 12, 12, -90, 90); l[i] = b.GetHbitmap(Color.FromArgb(0));
    }
    return drawn[key] = l;
  }
  static void Step() {
    int now = (int)(clock.Elapsed.TotalMilliseconds % Turn / Turn * Steps);
    for (int i = all.Count - 1; i >= 0; i--) {
      var o = all[i]; if (o.Handle == IntPtr.Zero) { all.RemoveAt(i); continue; } // went with its window
      var at = new P { x = o.On.Left + o.X, y = o.On.Top + o.Y };
      if (o.Now == now && o.Seen == o.On.Location) continue; o.Now = now; o.Seen = o.On.Location;
      var was = SelectObject(dc, o.Pictures[now]); var size = new P { x = o.Size, y = o.Size }; var start = new P(); var blend = new Blend { alpha = 255, format = 1 };
      UpdateLayeredWindow(o.Handle, IntPtr.Zero, ref at, ref size, dc, ref start, 0, ref blend, 2); SelectObject(dc, was);
    }
    if (all.Count == 0) timer.Enabled = false;
  }
}
