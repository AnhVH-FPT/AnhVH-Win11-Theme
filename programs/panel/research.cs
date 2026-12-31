// The research panel (how the files look: docs\research-panel.md): every project of Claude Desktop that has a roadmap (configs\research\phases.yaml). Read only.
//   phases and tasks   the roadmap and logs\system\checklist_state.json, the project's own records
//   finished studies   the projects whose widget_status.json has "closed" (true, or the day), and what stands in finished-studies.json (in the folder of the theme) by hand,
//                      for studies that have no such records: [{"name", "closed": "2026-12-29", "goal", "results": [{"date", "text", "ok"}], "path", "session"}]
//   result, next step, open decisions   logs\system\widget_status.json, which Claude writes at the end of a session (rule in the project's CLAUDE.md)
//   code at work       running.cs
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

static class Research {
  class Task { public string Id, Title; } class Phase { public int Id; public string Name; public List<Task> Tasks = new List<Task>(); }
  class Kept { public DateTime Written; public object What; }
  static readonly Dictionary<string, Kept> kept = new Dictionary<string, Kept>(StringComparer.OrdinalIgnoreCase);
  // A file is read again only when it changed; one that is being written counts as it was.
  static T Of<T>(string path, Func<string, T> read) where T : class {
    Kept k; kept.TryGetValue(path, out k); var f = new FileInfo(path); if (!f.Exists) { kept.Remove(path); return null; }
    if (k != null && k.Written == f.LastWriteTimeUtc) return (T)k.What;
    try { var w = read(path); kept[path] = new Kept { Written = f.LastWriteTimeUtc, What = w }; return w; } catch (Exception) { return k == null ? null : (T)k.What; }
  }
  static string Text(string path) { using (var f = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete)) using (var r = new StreamReader(f)) return r.ReadToEnd(); }
  static List<Phase> Roadmap(string path) {
    var all = new List<Phase>();
    foreach (var l in Text(path).Split('\n')) {
      var m = Regex.Match(l, @"^  - id:\s*(\d+)\s*$"); if (m.Success) { all.Add(new Phase { Id = int.Parse(m.Groups[1].Value), Name = "" }); continue; }
      if (all.Count == 0) continue; var p = all[all.Count - 1];
      m = Regex.Match(l, @"^    name:\s*(.+?)\s*$"); if (m.Success) { p.Name = m.Groups[1].Value.Trim('"'); continue; }
      m = Regex.Match(l, "\\{id:\\s*\"([\\d.]+)\",\\s*title:\\s*\"((?:[^\"\\\\]|\\\\.)*)\""); if (m.Success) p.Tasks.Add(new Task { Id = m.Groups[1].Value, Title = m.Groups[2].Value.Replace("\\\"", "\"") });
    }
    return all;
  }
  // Decisions of the roadmap that are taken: "- [D6, ..., "Taken by ..."]"; the open ones end in "Open".
  static HashSet<string> Taken(string path) { return new HashSet<string>(Regex.Matches(Text(path), "^\\s+- \\[(D\\d+), .*\"([^\"]*)\"\\]\\s*$", RegexOptions.Multiline).Cast<Match>().Where(m => m.Groups[2].Value != "Open").Select(m => m.Groups[1].Value)); }

  public static object Get(object o, string k) { var d = o as Dictionary<string, object>; object v; return d != null && d.TryGetValue(k, out v) ? v : null; }
  public static string Str(object o, string k) { var v = Get(o, k); if (v == null || v is object[] || v is Dictionary<string, object>) return null; var s = Regex.Replace(Convert.ToString(v, CultureInfo.InvariantCulture), @"\s+", " ").Trim(); return s.Length > 300 ? s.Substring(0, 300) : s; }
  public static IEnumerable<object> Many(object o) { return o as object[] ?? new object[0]; }
  static long When(string s) { DateTimeOffset t; return s != null && DateTimeOffset.TryParse(s, CultureInfo.InvariantCulture, DateTimeStyles.AssumeLocal, out t) ? t.ToUnixTimeMilliseconds() : 0; }

  static object One(string dir, Desk newest, string doing, List<string> logs) {
    var road = Of(Path.Combine(dir, @"configs\research\phases.yaml"), Roadmap); if (road == null || road.Count == 0) return null;
    var state = Of(Path.Combine(dir, @"logs\system\checklist_state.json"), Program.Parse); var says = Of(Path.Combine(dir, @"logs\system\widget_status.json"), Program.Parse);
    if (Closed(says)) return null; // listed among the finished ones
    var taken = Of(Path.Combine(dir, @"configs\research\checklist_content.yaml"), Taken) ?? new HashSet<string>();
    var tasks = Get(state, "tasks"); var marks = Get(state, "phases"); var proposals = Get(state, "proposals");
    Func<Phase, bool> passed = p => Equals(Get(Get(Get(marks, p.Id.ToString()), "pi_approval"), "approved"), true);
    Func<string, string> status = id => (Str(Get(tasks, id), "status") ?? "").Trim('[', ']').ToUpperInvariant();
    var now = road.FirstOrDefault(p => !passed(p)) ?? road[road.Count - 1];
    var name = Str(Get(says, "phase"), "id") == now.Id.ToString() ? Str(Get(says, "phase"), "name") : null;
    var own = Many(Get(says, "tasks")).GroupBy(t => Str(t, "id") ?? "").ToDictionary(g => g.Key, g => g.First());
    var list = now.Tasks.Select(t => { object o; own.TryGetValue(t.Id, out o); return new { id = t.Id, text = Str(o, "text") ?? t.Title, note = Str(o, "note"), status = status(t.Id) }; }).ToList();
    // What the records already call settled is no longer waited for, whatever the summary says.
    var waiting = Many(Get(says, "waiting")).Select(w => new { id = Str(w, "id") ?? "", text = Str(w, "text") ?? "", blocks = Str(w, "blocks") })
      .Where(w => w.text != "" && !taken.Contains(w.id) && (Str(Get(proposals, w.id), "status") ?? "PROPOSED") == "PROPOSED").Take(12).ToList();
    var results = Results(says);
    var at = When(Str(says, "updated")); var todo = list.FirstOrDefault(t => t.status != "DONE");
    return new {
      name = Str(says, "name") ?? Path.GetFileName(dir), goal = Str(says, "goal"), path = dir, session = newest.Id, at = at != 0 ? at : (long)newest.At, told = says != null,
      // Worked on since the summary: what the session is doing, or how the app itself summed up its last answer.
      late = at != 0 && newest.At - at > 3 * 60000, doing, touched = (long)newest.At,
      phase = new { id = now.Id, name = name ?? now.Name, done = list.Count(t => t.status == "DONE"), all = list.Count },
      phases = road.Select(p => new { id = p.Id, name = p.Name, state = p == now ? "now" : !passed(p) ? "" : Str(Get(marks, p.Id.ToString()), "outcome") == "AS EXPECTED" ? "ok" : "less" }).ToList(),
      runs = Runs.In(dir, says, logs), tasks = list, results, next = Str(says, "next") ?? (todo == null ? null : todo.id + ": " + todo.text), prompt = Str(says, "next_prompt"), waiting, deadline = Str(says, "deadline"), says = says == null || newest.At - at > 3 * 60000 ? newest.Says : null };
  }
  static bool Closed(object says) { var c = Get(says, "closed"); return Equals(c, true) || (c is string && When((string)c) != 0); }
  static List<object> Results(object says) { return Many(Get(says, "results")).Select(r => new { date = Str(r, "date"), text = Str(r, "text") ?? "", ok = !Equals(Get(r, "ok"), false), source = Str(r, "source") }).Where(r => r.text != "").Take(3).Cast<object>().ToList(); }
  class Finished { public long At; public object What; }
  static Finished Over(string dir, object says, string session) {
    var road = dir == null ? null : Of(Path.Combine(dir, @"configs\research\phases.yaml"), Roadmap) ?? new List<Phase>(); var marks = dir == null ? null : Get(Of(Path.Combine(dir, @"logs\system\checklist_state.json"), Program.Parse), "phases");
    var name = Str(says, "name") ?? (dir == null ? null : Path.GetFileName(dir)); if (string.IsNullOrEmpty(name)) return null;
    var at = Get(says, "closed") is string ? When(Str(says, "closed")) : When(Str(says, "updated"));
    return new Finished { At = at, What = new { key = name + "|" + dir, name, goal = Str(says, "goal"), path = dir, session, at, results = Results(says),
      phases = (road ?? new List<Phase>()).Select(p => new { id = p.Id, name = p.Name, state = Str(Get(marks, p.Id.ToString()), "outcome") == "AS EXPECTED" ? "ok" : "less" }).ToList() } };
  }
  static readonly string ByHand = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\finished-studies.json"));
  static List<object> Done(List<KeyValuePair<string, string>> known) {
    // A finished study stays in the list when its session is deleted: look beside the projects that are known, too.
    var dirs = known.ToDictionary(k => k.Key, k => k.Value, StringComparer.OrdinalIgnoreCase);
    foreach (var up in known.Where(k => File.Exists(Path.Combine(k.Key, @"configs\research\phases.yaml"))).Select(k => Path.GetDirectoryName(k.Key)).Where(d => d != null).Distinct(StringComparer.OrdinalIgnoreCase).ToList())
      try { foreach (var d in Directory.GetDirectories(up)) if (!dirs.ContainsKey(d)) dirs[d] = null; } catch (Exception) { }
    var all = new List<Finished>();
    foreach (var d in dirs) { var says = Of(Path.Combine(d.Key, @"logs\system\widget_status.json"), Program.Parse); if (Closed(says)) all.Add(Over(d.Key, says, d.Value)); }
    var hand = Of(ByHand, p => Program.Json.DeserializeObject(Text(p)));
    foreach (var h in Many(hand)) { var dir = Str(h, "path"); if (dir != null && !Directory.Exists(dir)) dir = null; string session = null; if (dir != null) dirs.TryGetValue(dir.TrimEnd('\\'), out session); var o = Over(dir, h, Str(h, "session") ?? session); if (o != null) { all.Add(o); } }
    return all.Where(x => x != null).OrderByDescending(x => x.At).Take(100).Select(x => x.What).ToList();
  }
  public static string Figures(IEnumerable<Desk> desk) {
    var all = desk.Where(k => !string.IsNullOrEmpty(k.Folder) && k.Id != null).GroupBy(k => k.Folder.TrimEnd('\\'), StringComparer.OrdinalIgnoreCase)
      .Select(g => new { dir = g.Key, doing = g.Where(k => Program.Live.ContainsKey(k.Id)).Select(k => Program.Live[k.Id]).FirstOrDefault(), newest = g.OrderBy(k => k.Archived).ThenByDescending(k => k.At).First(), logs = g.OrderByDescending(k => k.At).Take(3).Select(k => Program.LogOf(k.Cli)).Where(l => l != null).ToList() }).OrderByDescending(x => x.newest.At).Select(x => One(x.dir, x.newest, x.doing, x.logs)).Where(x => x != null).Take(6).ToList();
    var known = desk.Where(k => !string.IsNullOrEmpty(k.Folder) && k.Id != null).GroupBy(k => k.Folder.TrimEnd('\\'), StringComparer.OrdinalIgnoreCase).Select(g => new KeyValuePair<string, string>(g.Key, g.OrderBy(k => k.Archived).ThenByDescending(k => k.At).First().Id)).ToList();
    return Program.Json.Serialize(new { version = 1, projects = all, done = Done(known) });
  }
  static string last;
  public static void Look(IEnumerable<Desk> desk, string path, Action<string, string> write) { var now = Figures(desk); if (now == last && File.Exists(path)) return; write(path, now); last = now; }
}
