// What belongs to the theme beside its dock (..\shell): the bar at the top (folder bar), the layer of the tray (tray.cs), and the desktop panels (desktop).
// Each in a window of its own on every screen.
// host.js answers what the page asks; extra.js adds the figures of the machine, since the dock shows the tray icons itself.
// theme-panel.exe writes the figures and keeps the windows right above the desktop (it knows them by their title).
// Started by ..\tools\switch.ps1; ends by itself when the bar is gone.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web.Script.Serialization;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

// A window that is only what its page draws.
class Sheet : Form {
  [DllImport("user32.dll")] static extern bool SetWindowPos(IntPtr h, IntPtr after, int x, int y, int w, int t, uint flags);
  public readonly Program.Mon On; public readonly WebView2 View = new WebView2(); bool shown;
  protected override bool ShowWithoutActivation { get { return true; } }
  // tool window, never in front, and no surface of its own: what the page leaves empty shows the desktop
  protected override CreateParams CreateParams { get { var p = base.CreateParams; p.ExStyle |= 0x80 | 0x08000000 | 0x00200000; return p; } }
  public Sheet(Program.Mon m, string title) {
    On = m; Text = title; FormBorderStyle = FormBorderStyle.None; ShowInTaskbar = false; AutoScaleMode = AutoScaleMode.None; StartPosition = FormStartPosition.Manual;
    // Out of sight until the page has said how large it is, but on its own screen, for the right scale.
    Bounds = new Rectangle(m.Right - 4, m.Top + 4, 2, 2);
    View.DefaultBackgroundColor = Color.Transparent; View.Dock = DockStyle.Fill; Controls.Add(View);
  }
  public void Put(int l, int t, int r, int b) { SetWindowPos(Handle, IntPtr.Zero, l, t, r - l, b - t, 0x14); shown = true; }
  public bool Placed { get { return shown; } }
}

static class Program {
  public class Mon { public Rectangle All; public string Id; public int Left, Top, Right, Bottom; public double Scale; public string Key { get { return Id + "," + Left + "," + Top + "," + Right + "," + Bottom + "," + Scale; } } }
  [StructLayout(LayoutKind.Sequential)] struct R { public int l, t, r, b; }
  [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)] struct MI { public int cb; public R all, work; public int flags; [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string name; }
  delegate bool EachMon(IntPtr m, IntPtr dc, IntPtr r, IntPtr l);
  [DllImport("user32.dll")] static extern bool EnumDisplayMonitors(IntPtr dc, IntPtr r, EachMon e, IntPtr l);
  [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern bool GetMonitorInfo(IntPtr m, ref MI i);
  [DllImport("shcore.dll")] static extern int GetDpiForMonitor(IntPtr m, int kind, out uint x, out uint y);
  [DllImport("user32.dll")] static extern bool SetProcessDpiAwarenessContext(IntPtr c);

  static readonly JavaScriptSerializer Json = new JavaScriptSerializer { MaxJsonLength = 1 << 24 };
  static readonly string Here = AppDomain.CurrentDomain.BaseDirectory.TrimEnd('\\'), Root = Path.GetFullPath(Path.Combine(Here, ".."));
  static readonly string Widget = Path.Combine(Root, @"widgets\desktop"), Shared = Path.Combine(Root, @"widgets\colours"), Keep = Path.Combine(Root, @"state\widgets");
  static readonly string Figures = Path.Combine(Root, @"state\figures");
  static readonly List<Sheet> open = new List<Sheet>(); static CoreWebView2Environment env; static string mode, font = Font(), seen = ""; static DateTime changed, smooth = DateTime.UtcNow; static bool again;

  static void Note(string s) { try { var f = Path.Combine(Root, @"state\widgets.log"); if (File.Exists(f) && new FileInfo(f).Length > 50000) File.Delete(f); File.AppendAllText(f, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss  ") + s + "\r\n"); } catch (IOException) { } }
  [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern IntPtr FindWindow(string c, string t);
  static string Mode() { var v = Microsoft.Win32.Registry.GetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize", "SystemUsesLightTheme", 0); return v is int && (int)v == 1 ? "light" : "dark"; }
  // The font chosen in "Chỉnh sửa giao diện" (first line of state\icon-font.txt), without a choice that of the theme. Signs it lacks come from the next ones.
  static string Font() { try { var l = File.ReadAllLines(Path.Combine(Root, @"state\icon-font.txt")); if (l.Length > 0 && Regex.IsMatch(l[0], @"^[\w .\-]{1,40}$")) return l[0].Trim(); } catch (IOException) { } return "Cascadia Code"; }
  static string Letters() {
    // Verdana is much wider than the others: a little smaller it fits the same places.
    return (font == "Verdana" ? "@font-face{font-family:\"Verdana here\";src:local(\"Verdana\");font-weight:400;size-adjust:91%}@font-face{font-family:\"Verdana here\";src:local(\"Verdana Bold\");font-weight:600 700;size-adjust:91%}" : "")
      + ":root{--d-code:\"" + (font == "Verdana" ? "Verdana here" : font) + "\",\"Cascadia Code\",Consolas,\"Segoe UI Symbol\",monospace !important}";
  }
  static object Themes() { return new[] { new { id = "@descent/theme", sharedStyles = File.ReadAllText(Path.Combine(Shared, Mode() + ".css")) + File.ReadAllText(Path.Combine(Shared, "base.css")) + Letters() } }; }
  static List<Mon> Screens() {
    var l = new List<Mon>();
    EnumDisplayMonitors(IntPtr.Zero, IntPtr.Zero, (m, a, b, c) => { var i = new MI(); i.cb = Marshal.SizeOf(i); uint x, y; if (GetMonitorInfo(m, ref i)) { GetDpiForMonitor(m, 0, out x, out y); l.Add(new Mon { All = Rectangle.FromLTRB(i.all.l, i.all.t, i.all.r, i.all.b), Id = i.name.TrimStart('\\', '.'), Left = i.work.l, Top = i.work.t, Right = i.work.r, Bottom = i.work.b, Scale = x / 96.0 }); } return true; }, IntPtr.Zero);
    return l;
  }
  // The town of the weather is the one of config.json.
  static string Town() { var c = Json.Deserialize<Dictionary<string, object>>(File.ReadAllText(Path.Combine(Root, "config.json"))); return "const town = " + Json.Serialize(c["town"]) + ";"; }
  static object Out(Mon m) { return new { id = m.Id, scaleFactor = m.Scale, rect = new { left = m.Left, top = m.Top, right = m.Right, bottom = m.Bottom } }; }
  static void Page() {
    Directory.CreateDirectory(Keep); var v = DateTime.UtcNow.Ticks;
    File.WriteAllText(Path.Combine(Keep, "bar.html"), "<!doctype html><html lang=\"vi\"><head><meta charset=\"utf-8\"><link rel=\"stylesheet\" href=\"https://extra.example/bar/bar.css?" + v + "\"></head><body><script type=\"module\" src=\"https://extra.example/bar/bar.js?" + v + "\"></script></body></html>", new UTF8Encoding(false));
    File.WriteAllText(Path.Combine(Keep, "index.js"), Regex.Replace(File.ReadAllText(Path.Combine(Widget, "index.js")), "(?m)^const town = .*$", m => Town()), new UTF8Encoding(false));
    File.WriteAllText(Path.Combine(Keep, "desktop.html"), "<!doctype html><html lang=\"vi\"><head><meta charset=\"utf-8\"><link rel=\"stylesheet\" href=\"https://widget.example/index.css?" + v + "\"><link rel=\"stylesheet\" href=\"https://extra.example/desktop/extra.css?" + v + "\"></head><body>"
      + File.ReadAllText(Path.Combine(Widget, "index.html")) + "<script type=\"module\" src=\"https://pages.example/index.js?" + v + "\"></script><script type=\"module\" src=\"https://extra.example/desktop/extra.js?" + v + "\"></script></body></html>", new UTF8Encoding(false));
  }

  // What the page may ask for. Programs: only the addresses of Claude and the notes tool of this folder.
  static object Do(Sheet p, string name, Dictionary<string, object> a) {
    switch (name) {
      case "get_connected_monitors": return new[] { Out(p.On) };
      case "state_get_themes": return Themes();
      case "get_system_tray_icons": return new object[0];
      case "get_user_envs": return new { APPDATA = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) };
      // The page leaves room for the bar at the top, which is 58 points high.
      case "state_get_settings": return new { byWidget = new Dictionary<string, object> { { "@seelen/fancy-toolbar", new { itemSize = 16, padding = 21, margin = 6 } } } };
      case "bar_place": { var b = p as TopBar; if (b == null) return null; var all = new List<Rectangle>(); foreach (System.Collections.ArrayList r in (System.Collections.ArrayList)a["islands"]) all.Add(Rectangle.FromLTRB(Convert.ToInt32(r[0]), Convert.ToInt32(r[1]), Convert.ToInt32(r[2]), Convert.ToInt32(r[3]))); b.Cut(all, (bool)a["panel"]); return null; }
      case "rings": {
        var c = Regex.Matches((string)a["color"], "[0-9]+"); var at = ((System.Collections.ArrayList)a["at"]).Cast<System.Collections.ArrayList>().Select(r => r.Cast<object>().Select(Convert.ToDouble).ToArray());
        Rings.Set(p, at, c.Count < 3 ? Color.FromArgb(167, 139, 250) : Color.FromArgb(int.Parse(c[0].Value), int.Parse(c[1].Value), int.Parse(c[2].Value))); return null; }
      case "log": Note("page: " + a["text"]); return null;
      case "files": told.Clear(); return null; // a page has just come up
      case "bar_news": return Facts.News(true);
      case "do": Doing.It((string)a["what"]); return null;
      case "set_self_position": { var r = (Dictionary<string, object>)a["rect"]; p.Put(Convert.ToInt32(r["left"]), Convert.ToInt32(r["top"]), Convert.ToInt32(r["right"]), Convert.ToInt32(r["bottom"])); return null; }
      case "top_alive": File.WriteAllText(Path.Combine(Figures, "top.mo"), ""); return null;
      case "open_file": { var d = (string)a["path"]; if (Directory.Exists(d)) using (Process.Start("explorer.exe", "\"" + d.TrimEnd('\\') + "\"")) { } return null; }
      case "run": {
        string exe = (string)a["program"], args = (string)a["args"];
        if (exe == "explorer.exe" && Regex.IsMatch(args, "^\"claude://code/[A-Za-z0-9_?=&%.~!*'()-]*\"$")) using (Process.Start(exe, args)) { }
        else if (string.Equals(Path.GetFullPath(exe), Path.Combine(Root, @"programs\panel\theme-panel.exe"), StringComparison.OrdinalIgnoreCase) && Regex.IsMatch(args, "^--note [A-Za-z0-9-]{1,64}$")) using (Process.Start(exe, args)) { }
        else throw new InvalidOperationException("not allowed");
        return null; }
      default: return null; // status, show: nothing to do here
    }
  }
  // Files with figures go to the pages when they have changed; a page that asks for one has it already (host.js).
  static readonly Dictionary<string, DateTime> told = new Dictionary<string, DateTime>();
  static void Push() {
    foreach (var f in new DirectoryInfo(Figures).GetFiles("*.json")) {
      DateTime was; if (told.TryGetValue(f.Name, out was) && was == f.LastWriteTimeUtc) continue; string text;
      try { using (var s = new FileStream(f.FullName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete)) using (var r = new StreamReader(s, Encoding.UTF8)) text = r.ReadToEnd(); } catch (IOException) { continue; }
      told[f.Name] = f.LastWriteTimeUtc; foreach (var p in open) Tell(p, "file", new { name = f.Name, text });
    }
  }
  static void Tell(Sheet p, string what, object payload) { if (p.View.CoreWebView2 != null) p.View.CoreWebView2.PostWebMessageAsJson(Json.Serialize(new { @event = what, payload })); }
  static async void Open(Sheet p, string page) {
    var m = p.On; open.Add(p); p.Show();
    try {
      await p.View.EnsureCoreWebView2Async(env); var c = p.View.CoreWebView2; var s = c.Settings;
      s.AreDefaultContextMenusEnabled = s.AreDevToolsEnabled = s.IsZoomControlEnabled = s.IsStatusBarEnabled = s.AreBrowserAcceleratorKeysEnabled = false;
      c.SetVirtualHostNameToFolderMapping("pages.example", Keep, CoreWebView2HostResourceAccessKind.DenyCors);
      c.SetVirtualHostNameToFolderMapping("widget.example", Widget, CoreWebView2HostResourceAccessKind.Allow);
      c.SetVirtualHostNameToFolderMapping("extra.example", Here, CoreWebView2HostResourceAccessKind.Allow);
      c.SetVirtualHostNameToFolderMapping("figures.example", Figures, CoreWebView2HostResourceAccessKind.Allow);
      c.NavigationStarting += (o, e) => { if (!e.Uri.StartsWith("https://pages.example/")) e.Cancel = true; };
      c.NewWindowRequested += (o, e) => e.Handled = true;
      c.ProcessFailed += (o, e) => { Note("webview: " + e.ProcessFailedKind); again = true; };
      c.WebMessageReceived += (o, e) => {
        var q = Json.Deserialize<Dictionary<string, object>>(e.WebMessageAsJson); object id = q["id"], value = null; string error = null;
        try { value = Do(p, (string)q["name"], q["args"] as Dictionary<string, object> ?? new Dictionary<string, object>()); } catch (Exception x) { error = x.Message; Note(q["name"] + ": " + x.Message); }
        c.PostWebMessageAsJson(Json.Serialize(new { id, error, value }));
      };
      await c.AddScriptToExecuteOnDocumentCreatedAsync("window.__MONITOR__=" + Json.Serialize(m.Id) + ";" + File.ReadAllText(Path.Combine(Here, "host.js")));
      c.Navigate("https://pages.example/" + page);
    } catch (Exception x) { Note("open: " + x.Message); }
  }
  static int beat;
  static void Bars() {
    var bars = open.OfType<TopBar>().ToList(); foreach (var b in bars) if (b.PanelOpen && b.Away) Tell(b, "close", null);
    var news = beat++ % 3 == 0 ? Facts.News(false) : null; if (news != null) foreach (var b in bars) Tell(b, "news", news);
  }
  [DllImport("user32.dll")] static extern bool ShowWindow(IntPtr h, int how);
  [DllImport("user32.dll")] static extern bool IsIconic(IntPtr h);
  [DllImport("user32.dll")] static extern bool IsWindowVisible(IntPtr h);
  static void Look() {
    // Some programs minimise or hide every window there is, these too: they belong on the desktop at all times.
    foreach (var p in open) if (IsIconic(p.Handle) || !IsWindowVisible(p.Handle)) ShowWindow(p.Handle, 4);
    Rings.Show();
    var now = DateTime.UtcNow; TrayPlace.Look(Note); Push();
    if (FindWindow("SmoothShell", null) != IntPtr.Zero) smooth = now; else if ((now - smooth).TotalSeconds > 20) { Application.Exit(); return; } // an update of the dock takes a second or two
    string m = Mode(), f = Font(); if (m != mode || f != font) { mode = m; font = f; var t = Themes(); foreach (var p in open) Tell(p, "themes", t); }
    var all = Screens(); var key = string.Join("|", all.Select(x => x.Key)); if (key != seen) { seen = key; changed = now; }
    var old = string.Join("|", open.Where(x => !(x is TopBar)).Select(x => x.On.Key));
    if (all.Count == 0 || (key == old && !again) || (now - changed).TotalSeconds < 2) return;
    again = false; foreach (var p in open.ToArray()) { open.Remove(p); p.Dispose(); }
    foreach (var x in all) { var s = new Sheet(x, "AnhVH Theme: widgets"); Open(s, "desktop.html"); Open(new TopBar(x, s), "bar.html"); }
  }
  [STAThread] static void Main() {
    bool first; using (new Mutex(true, "anhvh-theme-widgets", out first)) {
      if (!first) return;
      SetProcessDpiAwarenessContext((IntPtr)(-4)); Application.EnableVisualStyles(); mode = Mode();
      Application.ThreadException += (o, e) => Note(e.Exception.ToString());
      SynchronizationContext.SetSynchronizationContext(new WindowsFormsSynchronizationContext()); Begin(); Application.Run();
    }
  }
  static async void Begin() {
    try {
      Directory.CreateDirectory(Figures); Page();
      // All pages are ours: one renderer does for them, and nothing of a browser around them is needed.
      env = await CoreWebView2Environment.CreateAsync(null, Path.Combine(Keep, "webview"), new CoreWebView2EnvironmentOptions("--renderer-process-limit=1 --disable-background-networking --disable-component-update --disable-extensions --disable-sync --no-pings"));
    } catch (Exception x) { Note("start: " + x); Application.Exit(); return; }
    var quick = new System.Windows.Forms.Timer { Interval = 200 }; quick.Tick += (o, e) => { try { Bars(); } catch (Exception x) { Note(x.ToString()); } }; quick.Start();
    var t = new System.Windows.Forms.Timer { Interval = 1000 }; t.Tick += (o, e) => { try { Look(); } catch (Exception x) { Note(x.ToString()); } }; t.Start();
  }
}
