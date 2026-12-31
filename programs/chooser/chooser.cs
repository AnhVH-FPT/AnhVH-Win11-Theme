// "Chỉnh sửa giao diện", the choice of wallpapers and of what else shows: opened by the button on the dock, closes on a click elsewhere. Every set has a light and a dark picture, each
// moving and still. It only shows and asks; ..\..\tools\switch.ps1 does the change. "Hiệu ứng" closes the bar at the top, the panels and Lively
// for a game and opens them again (..\..\tools\effects.ps1). "Theme" changes between the theme and Windows as it comes (..\..\tools\look.ps1); with the
// last one there is nothing else to choose. "Icon" hides the icons of the desktop and shows them again; the dock is not touched.
// "Font" is that of the desktop icons and of File Explorer (list-font.cs), "Màu dock" the colour of the dock (dock-colour.cs).
//   --icons on|off   does only that. Build: ..\..\tools\build.ps1.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Microsoft.Win32;
using IO = System.IO.Path;

[assembly: AssemblyTitle("Chỉnh sửa giao diện")] // the name that the bar and the task manager show

class Chooser : Window {
  [DllImport("kernel32.dll", CharSet = CharSet.Unicode)] static extern int GetCurrentPackageFullName(ref int n, StringBuilder s);
  static readonly string Tools = IO.GetFullPath(IO.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\tools")), Pics = IO.GetFullPath(IO.Combine(Tools, @"..\wallpapers"));
  const string Theme = @"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize";

  string set = "Descent", doing = ""; bool still, light, busy, off, theme; string wrong;
  Brush text, dim, violet, teal, line, tile, hover;
  readonly Border shell = new Border();

  static readonly string FontFile = IO.Combine(Tools, @"..\state\icon-font.txt");
  string face = "Segoe UI"; int icons = 12, files = 12;
  string dock = ""; int solid = 60; bool picking, edge = true;

  static Brush B(string c) { var b = (SolidColorBrush)new BrushConverter().ConvertFromString(c); b.Freeze(); return b; }
  static bool Runs(string name) { var all = Process.GetProcessesByName(name); foreach (var p in all) p.Dispose(); return all.Length > 0; }
  void Read() {
    try { var l = File.ReadAllLines(IO.Combine(Tools, @"..\state\wallpaper.txt")); if (l.Length > 0 && l[0].Trim() != "") set = l[0].Trim(); still = l.Length > 1 && l[1].Trim() == "still"; } catch (IOException) { }
    theme = Runs("anhvh-theme");
    try { ListFont.Read(FontFile, out face, out icons, out files); } catch (IOException) { }
    off = File.Exists(IO.Combine(Tools, @"..\state\effects.off")); DockColour.Read(out dock, out solid, out edge);
    light = Equals(Registry.GetValue(Theme, "SystemUsesLightTheme", 0), 1);
  }
  void Colours() {
    text = B(light ? "#1b2350" : "#e6eaff"); dim = B(light ? "#5a659c" : "#8d99cf"); violet = B(light ? "#6d4ae6" : "#a78bfa"); teal = B(light ? "#0b7f74" : "#5eead4");
    line = B(light ? "#336d4ae6" : "#447aa2ff"); tile = B(light ? "#14304aa0" : "#1c96a5ff"); hover = B(light ? "#2a304aa0" : "#3896a5ff");
    shell.Background = B(light ? "#f8eef1fc" : "#f80d1228"); shell.BorderBrush = line;
  }
  static List<string> Sets() {
    var dir = IO.Combine(Pics, "moving"); if (!Directory.Exists(dir)) return new List<string>();
    return Directory.GetDirectories(dir, "* dark").Select(d => IO.GetFileName(d)).Select(n => n.Substring(0, n.Length - 5))
      .Where(n => new[] { " dark", " light" }.All(m => File.Exists(IO.Combine(dir, n + m, "index.html")) && File.Exists(IO.Combine(Pics, "still", n + m + ".jpg")))).OrderBy(n => n).ToList();
  }
  static readonly Dictionary<string, string> Says = new Dictionary<string, string> {
    { "Attention", "Mạng chú ý" }, { "Bits", "Dòng bit" }, { "Circuit", "Mạch điện tử" }, { "Code", "Dòng code" }, { "Commits", "Nhánh Git" }, { "Descent", "Gradient descent" }, { "Neural", "Mạng nơ-ron" }, { "Pathfinder", "Tìm đường" }, { "Sorting", "Sắp xếp" },
    { "Embedding", "Không gian từ" }, { "Diffusion", "Khuếch tán" }, { "Convolution", "Mạng CNN" }, { "Boundary", "Phân lớp" }, { "Fourier", "Vòng Fourier" }, { "Network", "Mạng toàn cầu" } };

  // Read beside each other, from the first moment on, and kept: drawing anew after a press needs them again. The window does not wait for them.
  static readonly Dictionary<string, Task<ImageSource>> pictures = new Dictionary<string, Task<ImageSource>>();
  static Task<ImageSource> Picture(string name) { Task<ImageSource> t; if (!pictures.TryGetValue(name, out t)) pictures[name] = t = Task.Run(() => Load(name)); return t; }
  Image Show(string name) {
    var i = new Image { Stretch = Stretch.UniformToFill }; var t = Picture(name);
    if (t.IsCompleted) { if (t.Status == TaskStatus.RanToCompletion) i.Source = t.Result; } else t.ContinueWith(d => Dispatcher.BeginInvoke((Action)(() => i.Source = d.Result)), TaskContinuationOptions.OnlyOnRanToCompletion);
    return i;
  }
  static ImageSource Load(string name) {
    var f = IO.Combine(Pics, "moving", name, "thumbnail.jpg"); if (!File.Exists(f)) return null;
    var b = new BitmapImage(); b.BeginInit(); b.CacheOption = BitmapCacheOption.OnLoad; b.DecodePixelWidth = 360; b.UriSource = new Uri(f); b.EndInit(); b.Freeze(); return b;
  }
  TextBlock T(string s, double size, Brush c, bool bold) { return new TextBlock { Text = s, FontSize = size, Foreground = c, FontWeight = bold ? FontWeights.SemiBold : FontWeights.Normal, VerticalAlignment = VerticalAlignment.Center }; }

  // Something to press, by mouse or keyboard.
  Border Key(UIElement inside, bool on, Thickness pad, string name, Action act) {
    var b = new Border { Child = inside, Padding = pad, CornerRadius = new CornerRadius(9), BorderThickness = new Thickness(1.5), Background = on ? hover : Brushes.Transparent, BorderBrush = on ? violet : Brushes.Transparent, Cursor = Cursors.Hand, Focusable = true, FocusVisualStyle = null };
    System.Windows.Automation.AutomationProperties.SetName(b, name);
    MouseButtonEventHandler up = (s, e) => { if (!busy) act(); }; b.MouseLeftButtonUp += up;
    b.KeyDown += (s, e) => { if ((e.Key == Key_Enter || e.Key == System.Windows.Input.Key.Space) && !busy) { e.Handled = true; act(); } };
    b.MouseEnter += (s, e) => b.Background = hover; b.MouseLeave += (s, e) => b.Background = on ? hover : Brushes.Transparent;
    b.GotKeyboardFocus += (s, e) => { if (Keyboard.PrimaryDevice.IsKeyDown(System.Windows.Input.Key.Tab)) b.BorderBrush = teal; }; b.LostKeyboardFocus += (s, e) => b.BorderBrush = on ? violet : Brushes.Transparent;
    return b;
  }
  const System.Windows.Input.Key Key_Enter = System.Windows.Input.Key.Enter;
  Border Pair(string a, bool aOn, Action doA, string b, Action doB) { return Pair(a, aOn, doA, b, !aOn, doB); }
  Border Pair(string a, bool aOn, Action doA, string b, bool bOn, Action doB) {
    var p = new StackPanel { Orientation = Orientation.Horizontal };
    p.Children.Add(Key(T(a, 13, aOn ? text : dim, aOn), aOn, new Thickness(14, 5, 14, 6), a, () => { if (!aOn) doA(); }));
    p.Children.Add(Key(T(b, 13, bOn ? text : dim, bOn), bOn, new Thickness(14, 5, 14, 6), b, () => { if (!bOn) doB(); }));
    return new Border { Child = p, Background = tile, CornerRadius = new CornerRadius(10), Margin = new Thickness(10, 0, 0, 0) };
  }
  UIElement Card(string name) {
    const double w = 176, h = 99; bool on = name == set;
    var both = new Grid { Width = w, Height = h, Clip = new RectangleGeometry(new Rect(0, 0, w, h), 7, 7) };
    both.Children.Add(Show(name + " dark"));
    // the light one over the right part, cut on a slant
    var right = Show(name + " light"); right.Clip = Geometry.Parse("M 104,0 L 176,0 176,99 72,99 Z"); both.Children.Add(right);
    var p = new StackPanel(); p.Children.Add(both);
    var row = new DockPanel { Margin = new Thickness(2, 6, 2, 0) };
    if (on) { var tick = T("✓", 13, teal, true); DockPanel.SetDock(tick, Dock.Right); row.Children.Add(tick); }
    row.Children.Add(T(Says.ContainsKey(name) ? Says[name] : name, 12.5, on ? text : dim, on)); p.Children.Add(row);
    var k = Key(p, on, new Thickness(6), name, () => { if (name != set) Apply(name, still, light); }); k.Margin = new Thickness(3); return k;
  }
  // A few that suit the theme, all with Vietnamese letters: that of Windows, that of the theme, and others of a technical look. Only those that are there.
  static List<string> few;
  static List<string> Few() { if (few == null) using (var c = new System.Drawing.Text.InstalledFontCollection()) { var have = new HashSet<string>(c.Families.Select(f => f.Name)); few = new[] { "Segoe UI", "Cascadia Code", "Consolas", "Bahnschrift", "Roboto", "Tahoma", "Verdana" }.Where(have.Contains).ToList(); } return few; }
  Border FontKey(string name) {
    bool on = name == face; var t = T(name, 13, on ? text : dim, on); t.FontFamily = new FontFamily(name + ", Segoe UI"); t.LineHeight = 18; t.LineStackingStrategy = LineStackingStrategy.BlockLineHeight;
    var k = Key(t, on, new Thickness(11, 5, 11, 6), "Font " + name, () => { if (!on) Letters(name, icons, files); }); if (name == "Segoe UI") k.ToolTip = "Font gốc của Windows"; else if (name == "Cascadia Code") k.ToolTip = "Font của theme"; return k;
  }
  UIElement Step(string what, int now, Action<int> to) {
    var p = new StackPanel { Orientation = Orientation.Horizontal }; var n = T(now.ToString(), 13, text, true); n.Width = 22; n.TextAlignment = TextAlignment.Center;
    p.Children.Add(Key(T("−", 14, text, true), false, new Thickness(10, 3, 10, 5), "Chữ " + what.Replace("Icon", "icon") + " nhỏ hơn", () => { if (now > 8) to(now - 1); })); p.Children.Add(n);
    p.Children.Add(Key(T("+", 14, text, true), false, new Thickness(10, 3, 10, 5), "Chữ " + what.Replace("Icon", "icon") + " to hơn", () => { if (now < 20) to(now + 1); }));
    var all = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 18, 0) }; all.Children.Add(T(what, 13, dim, false));
    all.Children.Add(new Border { Child = p, Background = tile, CornerRadius = new CornerRadius(10), Margin = new Thickness(10, 0, 0, 0) }); return all;
  }
  // The font and its two sizes, in two lines.
  UIElement FontRows() {
    var a = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(6, 0, 6, 8) }; a.Children.Add(T("Font", 13, dim, false));
    var keys = new StackPanel { Orientation = Orientation.Horizontal }; var names = Few().ToList(); if (!names.Contains(face)) names.Insert(0, face);
    foreach (var n in names) keys.Children.Add(FontKey(n));
    a.Children.Add(new Border { Child = keys, Background = tile, CornerRadius = new CornerRadius(10), Margin = new Thickness(10, 0, 0, 0) });
    var s = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(6, 0, 6, 10) }; s.Children.Add(T("Cỡ chữ", 13, dim, false)); ((TextBlock)s.Children[0]).Margin = new Thickness(0, 0, 18, 0);
    s.Children.Add(Step("Icon desktop", icons, n => Letters(face, n, files))); s.Children.Add(Step("File Explorer", files, n => Letters(face, icons, n)));
    if (face != "Segoe UI" || icons != 12 || files != 12) s.Children.Add(Key(T("Như Windows", 13, violet, false), false, new Thickness(10, 5, 10, 6), "Font như Windows", () => Letters("Segoe UI", 12, 12)));
    var both = new StackPanel(); both.Children.Add(a); both.Children.Add(s); return both;
  }
  // The colour of the dock: clear, a few that suit, one of one's own, and how much of what lies behind it hides.
  UIElement DockRow() {
    var a = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(6, 0, 6, 10) }; a.Children.Add(T("Màu dock", 13, dim, false));
    var keys = new StackPanel { Orientation = Orientation.Horizontal };
    keys.Children.Add(Key(T("Trong suốt", 13, dock == "" ? text : dim, dock == ""), dock == "", new Thickness(11, 5, 11, 6), "Dock trong suốt", () => { if (dock != "") Tint("", solid); }));
    foreach (var c in DockColour.Few) keys.Children.Add(Dot(c[0], c[1]));
    bool own = dock != "" && DockColour.Few.All(c => c[0] != dock); if (own) keys.Children.Add(Dot(dock, "Màu bạn chọn"));
    keys.Children.Add(Key(T("Màu khác…", 13, dim, false), false, new Thickness(11, 5, 11, 6), "Chọn màu khác cho dock", Pick));
    a.Children.Add(new Border { Child = keys, Background = tile, CornerRadius = new CornerRadius(10), Margin = new Thickness(10, 0, 18, 0) });
    // Always there, so that nothing moves when a colour is chosen; without one it does nothing.
    { var much = new StackPanel { Orientation = Orientation.Horizontal, IsEnabled = dock != "", Opacity = dock != "" ? 1 : .4 }; a.Children.Add(much);
      much.Children.Add(T("Độ đậm", 13, dim, false)); var p = new StackPanel { Orientation = Orientation.Horizontal }; var n = T(solid + "%", 13, text, true); n.Width = 40; n.TextAlignment = TextAlignment.Center;
      p.Children.Add(Key(T("−", 14, text, true), false, new Thickness(10, 3, 10, 5), "Màu dock nhạt hơn", () => { if (solid > 10) Tint(dock, solid - 10); })); p.Children.Add(n);
      p.Children.Add(Key(T("+", 14, text, true), false, new Thickness(10, 3, 10, 5), "Màu dock đậm hơn", () => { if (solid < 100) Tint(dock, solid + 10); }));
      much.Children.Add(new Border { Child = p, Background = tile, CornerRadius = new CornerRadius(10), Margin = new Thickness(10, 0, 0, 0) });
    }
    var t = T("Viền icon", 13, dim, false); t.Margin = new Thickness(18, 0, 0, 0); a.Children.Add(t);
    var pair = Pair("Bật", edge, () => Edge(true), "Tắt", () => Edge(false)); pair.ToolTip = "Đường viền mảnh quanh icon trên dock, giúp icon không lẫn vào nền."; a.Children.Add(pair);
    return a;
  }
  void Edge(bool on) { edge = on; wrong = DockColour.Edge(on) ? null : "Chưa đổi được viền icon. Bạn thử lại nhé."; Draw(); }
  Border Dot(string colour, string name) {
    var d = new Border { Width = 18, Height = 18, CornerRadius = new CornerRadius(9), Background = B(colour), BorderBrush = dim, BorderThickness = new Thickness(1) };
    var k = Key(d, colour == dock, new Thickness(6, 5, 6, 5), "Dock màu " + name, () => { if (colour != dock) Tint(colour, solid); }); k.ToolTip = name; return k;
  }
  void Pick() {
    // Closing on a click elsewhere waits: that click is in the window with the colours.
    busy = picking = true; string got = null;
    try { using (var d = new System.Windows.Forms.ColorDialog { FullOpen = true, Color = System.Drawing.ColorTranslator.FromHtml(dock == "" ? "#1e2347" : dock) }) if (d.ShowDialog(new Holder(this)) == System.Windows.Forms.DialogResult.OK) got = "#" + (d.Color.ToArgb() & 0xffffff).ToString("x6"); } finally { busy = picking = false; }
    if (got != null) Tint(got, solid);
  }
  class Holder : System.Windows.Forms.IWin32Window { readonly IntPtr h; public Holder(Window w) { h = new System.Windows.Interop.WindowInteropHelper(w).Handle; } public IntPtr Handle { get { return h; } } }
  void Tint(string colour, int share) { dock = colour; solid = share; wrong = DockColour.Give(colour, share) ? null : "Chưa đổi được màu dock. Bạn thử lại nhé."; Draw(); }
  void Letters(string name, int i, int f) {
    face = name; icons = i; files = f; wrong = null;
    try { if (!ListFont.Choose(FontFile, name, i, f)) wrong = "Desktop chưa nhận font mới. Bạn thử lại nhé."; } catch (Exception e) { if (!(e is IOException || e is UnauthorizedAccessException || e is System.ComponentModel.Win32Exception)) throw; wrong = "Chưa đổi được font. Bạn thử lại nhé."; }
    Draw();
  }

  void Draw() {
    Colours();
    var all = new StackPanel { Margin = new Thickness(18, 14, 18, 14) };
    var head = new DockPanel { Margin = new Thickness(6, 0, 6, 10) };
    // closing works during a change too: that runs on by itself
    var x = Key(T("✕", 14, text, true), false, new Thickness(10, 4, 10, 5), "Đóng", () => { }); x.ToolTip = "Đóng (Esc)"; x.Margin = new Thickness(12, 0, 0, 0); x.Background = tile;
    x.MouseLeave += (s, e) => x.Background = tile; x.MouseLeftButtonUp += (s, e) => Close(); x.KeyDown += (s, e) => { if (e.Key == Key_Enter || e.Key == System.Windows.Input.Key.Space) Close(); };
    DockPanel.SetDock(x, Dock.Right); head.Children.Add(x);
    var lightPair = Pair("Tối", !light, () => Apply(set, still, false), "Sáng", () => Apply(set, still, true)); DockPanel.SetDock(lightPair, Dock.Right); head.Children.Add(lightPair);
    var kindPair = Pair("Động", !still, () => Apply(set, false, light), "Tĩnh", () => Apply(set, true, light)); DockPanel.SetDock(kindPair, Dock.Right); head.Children.Add(kindPair);
    var fxPair = Pair("Bật", !off, () => Effects(true), "Tắt", () => Effects(false)); fxPair.ToolTip = "Tắt: đóng thanh trên, widget, hình nền động và các chương trình nền để nhường máy cho game.\nBật: mở lại như cũ."; DockPanel.SetDock(fxPair, Dock.Right); head.Children.Add(fxPair);
    var fx = T("Hiệu ứng", 13, dim, false); DockPanel.SetDock(fx, Dock.Right); head.Children.Add(fx);
    bool iconsOn = DeskIcons.Shown; var iconPair = Pair("Bật", iconsOn, () => Desk(true), "Tắt", () => Desk(false)); iconPair.ToolTip = "Tắt: ẩn các icon trên desktop, dock vẫn giữ nguyên.\nBật: hiện lại đúng chỗ cũ."; DockPanel.SetDock(iconPair, Dock.Right); iconPair.Margin = new Thickness(8, 0, 14, 0); head.Children.Add(iconPair);
    var ic = T("Icon", 13, dim, false); DockPanel.SetDock(ic, Dock.Right); head.Children.Add(ic);
    head.Children.Add(T("❯ Chỉnh sửa giao diện", 15, teal, true)); all.Children.Add(head);
    // who draws the bars
    var bars = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(6, 0, 6, 10) }; bars.Children.Add(T("Theme", 13, dim, false));
    bool plain = !theme; var themePair = Pair("Theme", theme, () => Bars("theme"), "Windows", plain, () => Bars("windows")); bars.Children.Add(themePair);
    var about = T(theme ? "Theme riêng của bạn. Chọn Windows để về giao diện mặc định." : "Mặc định của Windows: giao diện sáng, không widget. Mở lại bảng này từ menu Start.", 12, dim, false); about.Margin = new Thickness(12, 0, 0, 0); bars.Children.Add(about); all.Children.Add(bars);
    var letters = FontRows(); all.Children.Add(letters); var tint = DockRow(); all.Children.Add(tint);
    var cards = new WrapPanel { Width = 5 * 197.5 }; foreach (var s in Sets()) cards.Children.Add(Card(s));
    all.Children.Add(cards);
    var foot = T(wrong ?? (busy ? doing : plain ? "Hình nền, sáng/tối và hiệu ứng thuộc về theme: chọn Theme để chỉnh." : off ? "Hiệu ứng đang tắt để nhường máy cho game. Bấm Bật để mở lại như cũ." : !iconsOn ? "Icon trên desktop đang ẩn, dock vẫn giữ nguyên. Bấm Bật để hiện lại đúng chỗ cũ." : still ? "Hình tĩnh 4K: không dùng VRAM cho hình nền." : "Hình động: đẹp hơn, nhưng dùng thêm VRAM. Chọn Tĩnh khi chạy code nặng."), 12, wrong != null ? B(light ? "#c4357a" : "#f58ab8") : busy ? violet : dim, false);
    if (plain && !busy) foreach (var u in new UIElement[] { letters, tint, cards, lightPair, kindPair, fxPair }) { u.IsEnabled = false; u.Opacity = .4; }
    foot.Margin = new Thickness(8, 10, 0, 0); all.Children.Add(foot); if (busy) { cards.Opacity = .55; lightPair.Opacity = themePair.Opacity = kindPair.Opacity = fxPair.Opacity = iconPair.Opacity = .55; }
    shell.Child = all;
  }

  void Apply(string s, bool st, bool li) {
    set = s; still = st; light = li; doing = "Đang đổi hình nền…";
    Run("switch.ps1", "-NoButton -Mode " + (li ? "light" : "dark") + " -Set \"" + s + "\" -Kind " + (st ? "still" : "moving"));
  }
  void Effects(bool on) { off = !on; doing = on ? "Đang mở lại giao diện và hình nền, khoảng nửa phút…" : "Đang tắt hiệu ứng…"; Run("effects.ps1", on ? "-On" : "-Off"); }
  void Bars(string to) { theme = to == "theme"; doing = "Đang chuyển sang " + (theme ? "Theme" : "Windows") + ", khoảng 20 giây…"; Run("look.ps1", to); }
  void Desk(bool show) { wrong = DeskIcons.Show(show) ? null : "Windows chưa đổi được icon desktop. Bạn thử lại nhé."; Draw(); }
  void Run(string script, string args) {
    busy = true; wrong = null; Draw();
    // It runs on by itself when this window is closed meanwhile.
    var p = new Process { EnableRaisingEvents = true, StartInfo = new ProcessStartInfo("powershell.exe", "-NoProfile -ExecutionPolicy Bypass -File \"" + IO.Combine(Tools, script) + "\" " + args) { UseShellExecute = false, CreateNoWindow = true } };
    p.Exited += (o, e) => { int code = p.ExitCode; Dispatcher.BeginInvoke((Action)(() => { busy = false; Read(); if (code != 0) wrong = "Chưa đổi được. Xem state\\switch.log."; Draw(); })); };
    p.Start();
  }

  Chooser(bool stay) {
    Title = "Chỉnh sửa giao diện"; WindowStyle = WindowStyle.None; AllowsTransparency = true; Background = Brushes.Transparent; ResizeMode = ResizeMode.NoResize; ShowInTaskbar = false; Topmost = true; SizeToContent = SizeToContent.WidthAndHeight;
    FontFamily = new FontFamily("Cascadia Code, Consolas"); TextOptions.SetTextFormattingMode(this, TextFormattingMode.Display); UseLayoutRounding = true;
    shell.CornerRadius = new CornerRadius(18); shell.BorderThickness = new Thickness(1); shell.Margin = new Thickness(16);
    // The shadow takes a tenth of a second to draw: it comes once the window is there.
    EventHandler first = null; first = (s, e) => { ContentRendered -= first; Dispatcher.BeginInvoke((Action)(() => shell.Effect = new DropShadowEffect { BlurRadius = 16, ShadowDepth = 2, Opacity = .45 }), System.Windows.Threading.DispatcherPriority.Background); }; ContentRendered += first;
    Content = shell; Read(); Draw();
    // above the dock, on the screen with the mouse
    var at = System.Windows.Forms.Screen.FromPoint(System.Windows.Forms.Cursor.Position).Bounds; double k; using (var g = System.Drawing.Graphics.FromHwnd(IntPtr.Zero)) k = 96 / g.DpiX;
    Opacity = 0; Loaded += (s, e) => { Left = (at.Left + at.Width / 2.0) * k - ActualWidth / 2; Top = (at.Bottom) * k - 72 - ActualHeight; Opacity = 1; Activate(); };
    PreviewKeyDown += (s, e) => { if (e.Key == System.Windows.Input.Key.Escape) Close(); };
    // Windows may refuse this window the focus, and then never says that it lost it: look for a press outside as well.
    if (!stay) {
      var look = new System.Windows.Threading.DispatcherTimer { Interval = TimeSpan.FromMilliseconds(60) };
      look.Tick += (s, e) => { if (Opacity > 0 && !picking && System.Windows.Forms.Control.MouseButtons != System.Windows.Forms.MouseButtons.None) { var m = PointFromScreen(new Point(System.Windows.Forms.Cursor.Position.X, System.Windows.Forms.Cursor.Position.Y)); if (m.X < 0 || m.Y < 0 || m.X > ActualWidth || m.Y > ActualHeight) { look.Stop(); Close(); } } };
      Loaded += (s, e) => look.Start(); Closed += (s, e) => look.Stop();
    }
    if (!stay) Deactivated += (s, e) => { if (!busy) try { Close(); } catch (InvalidOperationException) { } };
  }

  [STAThread] static void Main(string[] a) {
    if (a.Length == 2 && a[0] == "--icons") { Environment.ExitCode = DeskIcons.Show(a[1] == "on") ? 0 : 1; return; }
    // Opened by a Store program, what is written to the registry would stay in a copy of its own: start again from Explorer.
    int n = 0; if (GetCurrentPackageFullName(ref n, null) != 15700) { Process.Start("explorer.exe", "\"" + Assembly.GetExecutingAssembly().Location + "\""); return; }
    bool first; using (new Mutex(true, "anhvh-theme-chooser", out first)) if (first) {
      // Nothing here moves: waking the graphics card for it took longer than drawing it, and half of the memory.
      RenderOptions.ProcessRenderMode = System.Windows.Interop.RenderMode.SoftwareOnly;
      foreach (var s in Sets()) { Picture(s + " dark"); Picture(s + " light"); }
      new Application().Run(new Chooser(a.Contains("--stay")));
    }
  }
}
