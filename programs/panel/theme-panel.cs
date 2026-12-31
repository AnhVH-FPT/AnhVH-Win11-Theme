// Lists the newest sessions of Claude Desktop, and which of them are at work, in one small file for the Claude Code panel on the desktop
// (widgets\desktop), with the steps of their last task list. Runs while theme-widgets.exe does and ends by itself when that is gone.
// watch.cs keeps the widgets and icons in their place and tells when the screens change.
// top.cs measures the programs that use most, while a panel for that is open.
// notes.cs reads the newest notes of Windows Sticky Notes.
// research.cs reads how far the research projects are, running.cs which code of them runs.
// It keeps no conversation text, touches no sign-in and sends nothing anywhere. Build: ..\..\tools\build.ps1.
//   --once file.json   writes the sessions there once and quits;  --top file.json   the programs that use most;  --notes file.json   the notes;  --note what   opens Sticky Notes;  --research file.json   the research projects
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Web.Script.Serialization;

class Step { public string Text; public int State; } // 0 to do, 1 on it, 2 done
class Work { public long Read; public bool Over; public List<Step> Steps = new List<Step>(); }
class Desk { public string Id, Title, Folder, Cli, Says; public bool Waits, Done; public bool Archived; public double At; public DateTime Written; }

static class Program {
  public static readonly JavaScriptSerializer Json = new JavaScriptSerializer { MaxJsonLength = int.MaxValue, RecursionLimit = 200 };
  static readonly Dictionary<string, Desk> desk = new Dictionary<string, Desk>(StringComparer.OrdinalIgnoreCase);
  static readonly DateTime Epoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
  static readonly string Here = AppDomain.CurrentDomain.BaseDirectory;
  static string Dir(Environment.SpecialFolder f, string more) { return Path.Combine(Environment.GetFolderPath(f), more); }

  static object Get(object o, string k) { var d = o as Dictionary<string, object>; object v; return d != null && d.TryGetValue(k, out v) ? v : null; }
  static string Str(object o, string k) { return Get(o, k) as string; }
  static double Num(object o, string k) { var v = Get(o, k); try { return v == null ? 0 : Convert.ToDouble(v, CultureInfo.InvariantCulture); } catch { return 0; } }
  public static object Parse(string path) {
    using (var f = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete)) using (var r = new StreamReader(f, Encoding.UTF8)) return Json.DeserializeObject(r.ReadToEnd());
  }
  static void Note(Exception x) { try { File.WriteAllText(Path.Combine(Here, @"..\..\state\panel-error.log"), DateTime.Now + "  " + x); } catch { } }

  // --- the sessions
  static void ReadDesktop() {
    var all = Dir(Environment.SpecialFolder.LocalApplicationData, "Claude-Data");
    var homes = (Directory.Exists(all) ? Directory.GetDirectories(all) : new string[0]).Concat(new[] { Dir(Environment.SpecialFolder.ApplicationData, "Claude") });
    var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
    foreach (var home in homes) {
      var root = Path.Combine(home, "claude-code-sessions"); if (!Directory.Exists(root)) continue;
      foreach (var f in new DirectoryInfo(root).EnumerateFiles("local_*.json", SearchOption.AllDirectories)) try {
        seen.Add(f.FullName);
        Desk k; if (desk.TryGetValue(f.FullName, out k) && k.Written == f.LastWriteTimeUtc) continue;
        var o = Parse(f.FullName);
        desk[f.FullName] = new Desk { Id = Str(o, "sessionId"), Title = Str(o, "title"), Folder = Str(o, "cwd"), Cli = Str(o, "cliSessionId"), Says = Str(Get(o, "postTurnSummary"), "status_detail"), Waits = Str(Get(o, "postTurnSummary"), "status_category") == "blocked", Done = Str(Get(o, "postTurnSummary"), "status_category") == "completed", Archived = Equals(Get(o, "isArchived"), true), At = Num(o, "lastActivityAt"), Written = f.LastWriteTimeUtc };
      } catch { } // being written: next time
    }
    foreach (var gone in desk.Keys.Where(k => !seen.Contains(k)).ToList()) desk.Remove(gone);
  }
  // What the running ones say of themselves: session -> busy, idle, ...
  static Dictionary<string, string> Running() {
    var all = new Dictionary<string, string>(); var dir = Dir(Environment.SpecialFolder.UserProfile, @".claude\sessions");
    if (Directory.Exists(dir)) foreach (var f in Directory.GetFiles(dir, "*.json")) try {
      var o = Parse(f); using (Process.GetProcessById((int)Num(o, "pid"))) { }
      var id = Str(o, "hostSessionId"); if (id != null) all[id] = Str(o, "status") ?? "";
    } catch { }
    return all;
  }
  // --- the steps, from the log of the session
  static readonly Dictionary<string, Work> works = new Dictionary<string, Work>();
  static readonly Dictionary<string, string> logs = new Dictionary<string, string>();
  const string Call = "\"name\":\"mcp__ccd_turn__update_plan\"";
  public static string LogOf(string cli) {
    if (cli == null || cli.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0) return null;
    string path; if (logs.TryGetValue(cli, out path) && File.Exists(path)) return path;
    var root = Dir(Environment.SpecialFolder.UserProfile, @".claude\projects"); if (!Directory.Exists(root)) return null;
    path = Directory.GetDirectories(root).Select(d => Path.Combine(d, cli + ".jsonl")).FirstOrDefault(File.Exists); if (path != null) logs[cli] = path;
    return path;
  }
  static Work Steps(string cli) {
    var path = LogOf(cli); if (path == null) return null;
    using (var f = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete)) {
      Work w; if (!works.TryGetValue(cli, out w) || f.Length < w.Read) works[cli] = w = new Work { Read = Last(f) };
      if (f.Length == w.Read) return w;
      // Only what was added since the last time, up to the last whole line.
      f.Position = w.Read; var part = new byte[1 << 16]; var hold = new MemoryStream(); int n;
      while ((n = f.Read(part, 0, part.Length)) > 0) {
        int from = 0;
        for (int i = 0; i < n; i++) if (part[i] == 10) {
          hold.Write(part, from, i - from); from = i + 1; w.Read += hold.Length + 1;
          Line(w, Encoding.UTF8.GetString(hold.GetBuffer(), 0, (int)hold.Length)); hold.SetLength(0);
        }
        hold.Write(part, from, n - from);
      }
      return w;
    }
  }
  // Where the newest task list begins. Logs grow to hundreds of megabytes: look from the end, and not for ever.
  static long Last(FileStream f) {
    const int size = 1 << 20, over = 1 << 16; var b = new byte[size + over];
    for (long at = f.Length - size, left = 60; left > 0; at -= size, left--) {
      var start = Math.Max(0, at); f.Position = start; int n = 0, r; int want = (int)(Math.Min(at + size + over, f.Length) - start);
      while (n < want && (r = f.Read(b, n, want - n)) > 0) n += r;
      var t = Encoding.GetEncoding(28591).GetString(b, 0, n);
      for (int i = t.LastIndexOf(Call, StringComparison.Ordinal); i >= 0; i = i == 0 ? -1 : t.LastIndexOf(Call, i - 1, StringComparison.Ordinal)) {
        int from = t.LastIndexOf('\n', i) + 1, to = t.IndexOf('\n', i); if (to < 0) to = t.Length;
        if ((from > 0 || start == 0) && t.IndexOf("\"items\":", from, to - from, StringComparison.Ordinal) >= 0
          && t.IndexOf("\"type\":\"assistant\"", from, to - from, StringComparison.Ordinal) >= 0) return start + from; // the log keeps a second copy of another type
      }
      if (start == 0) break;
    }
    return f.Length;
  }
  static void Line(Work w, string s) {
    if (!s.Contains("\"type\":\"assistant\"") || s.Contains("\"isSidechain\":true")) return;
    bool plan = s.Contains(Call), end = s.Contains("\"stop_reason\":\"end_turn\""); if (!plan && !end) return;
    object m; try { m = Get(Json.DeserializeObject(s), "message"); } catch { return; }
    foreach (var c in Many(Get(m, "content"))) {
      if (Str(c, "type") != "tool_use" || Str(c, "name") != "mcp__ccd_turn__update_plan") continue;
      var i = Get(c, "input"); w.Over = false;
      if (Get(i, "items") != null) { w.Steps = Many(Get(i, "items")).Select(x => new Step { Text = Str(x, "content") ?? "", State = Str(x, "status") == "completed" ? 2 : Str(x, "status") == "in_progress" ? 1 : 0 }).ToList(); continue; }
      if (Equals(Get(i, "advance"), true)) {
        foreach (var x in w.Steps.Where(x => x.State == 1)) x.State = 2;
        var next = w.Steps.FirstOrDefault(x => x.State == 0); if (next != null) next.State = 1;
      }
      foreach (var n in Many(Get(i, "done"))) { int k; if (int.TryParse(Convert.ToString(n), out k) && k >= 1 && k <= w.Steps.Count) w.Steps[k - 1].State = 2; }
      int go = (int)Num(i, "start"); if (go >= 1 && go <= w.Steps.Count) w.Steps[go - 1].State = 1;
    }
    if (Str(m, "stop_reason") == "end_turn") w.Over = true;
  }
  static IEnumerable<object> Many(object o) { return o as object[] ?? new object[0]; }

  // Sessions at work, with the step they are on; for the research panel.
  public static Dictionary<string, string> Live = new Dictionary<string, string>();
  static string Figures() {
    var busy = new Dictionary<string, string>(); ReadDesktop(); var running = Running(); var now = (DateTime.UtcNow - Epoch).TotalMilliseconds;
    var sessions = desk.Values.Where(k => k.Id != null && !k.Archived).OrderByDescending(k => k.At).Take(5).Select(k => {
      string says; running.TryGetValue(k.Id, out says);
      var state = says == "busy" ? "busy" : !string.IsNullOrEmpty(says) && says != "idle" ? "asks" : now - k.At < 4 * 3600000 ? "yours" : "old";
      Work w = null; try { w = Steps(k.Cli); } catch (IOException) { } catch (UnauthorizedAccessException) { }
      var live = state == "busy" || state == "asks"; var steps = w == null || (live && w.Over) ? new List<Step>() : w.Steps;
      // The step under way when the answer ended counts as done, as the app has it; so do all when it calls the work completed.
      var done = steps.Count(x => x.State == 2 || (!live && (x.State == 1 || k.Done))); var on = live ? steps.FirstOrDefault(x => x.State == 1) : null; if (live) busy[k.Id] = on == null ? "" : on.Text;
      return new { done, steps = steps.Count, step = on == null ? null : on.Text, says = live ? null : k.Says, waits = !live && k.Waits, id = k.Id, title = k.Title ?? "Phiên chưa đặt tên", path = k.Folder, state, at = (long)k.At };
    }).ToList(); Live = busy;
    return Json.Serialize(new { version = 4, at = (long)now, sessions });
  }
  static void Write(string path, string text) {
    Directory.CreateDirectory(Path.GetDirectoryName(path)); var temp = path + ".tmp";
    File.WriteAllText(temp, text, new UTF8Encoding(false));
    if (File.Exists(path)) File.Replace(temp, path, null); else File.Move(temp, path);
  }

  // Whoever shows the figures: theme-widgets.exe. Its mutex tells at once; going through all processes takes milliseconds.
  public static bool Beside() { Mutex m; if (!Mutex.TryOpenExisting("anhvh-theme-widgets", out m)) return false; m.Dispose(); return true; }
  static int Main(string[] a) {
    if (a.Length == 2 && a[0] == "--once") { Write(Path.GetFullPath(a[1]), Figures()); return 0; }
    if (a.Length == 2 && a[0] == "--top") { Write(Path.GetFullPath(a[1]), Top.Once()); return 0; }
    if (a.Length == 2 && a[0] == "--notes") { Write(Path.GetFullPath(a[1]), Notes.Figures()); return 0; }
    if (a.Length == 2 && a[0] == "--research") { Figures(); Write(Path.GetFullPath(a[1]), Research.Figures(desk.Values)); return 0; }
    if (a.Length == 2 && a[0] == "--note") try { return Notes.Open(a[1]); } catch (Exception x) { Note(x); return 1; }
    bool first; using (new Mutex(true, "anhvh-theme-panel", out first)) {
      if (!first) return 0;
      try { Process.GetCurrentProcess().PriorityClass = ProcessPriorityClass.BelowNormal; } catch { }
      var path = Path.GetFullPath(Path.Combine(Here, @"..\..\state\figures\sessions.json")); var seen = DateTime.UtcNow;
      new Thread(() => Top.Run(Path.Combine(Path.GetDirectoryName(path), "top.json"), Write, Note)) { IsBackground = true }.Start();
      new Thread(() => Watch.Keep(Note)) { IsBackground = true }.Start();
      new Thread(() => Top.Machine(Path.Combine(Path.GetDirectoryName(path), "machine.json"), Write, Note)) { IsBackground = true }.Start();
      while (true) {
        if (Beside()) seen = DateTime.UtcNow; else if ((DateTime.UtcNow - seen).TotalSeconds > 60) return 0;
        try { Write(path, Figures()); } catch (Exception x) { Note(x); }
        try { Research.Look(desk.Values, Path.Combine(Path.GetDirectoryName(path), "research.json"), Write); } catch (Exception x) { Note(x); }
        try { Notes.Look(Path.Combine(Path.GetDirectoryName(path), "notes.json"), Write); } catch (Exception x) { Note(x); }
        try { Watch.Look(); } catch (Exception x) { Note(x); }
        Thread.Sleep(4000);
      }
    }
  }
}
