// Which code of a research project runs, and since when: programs like Python or R whose files, command or working folder lie in the folder of the project.
// What a run is for and what comes out of it stands in "jobs" of the project's widget_status.json; without that, the words with which Claude started it in the
// background are taken from the log of the session.
// It only looks at the list of programs of Windows; what a program does or prints is not read. A script that starts others counts once, from its own start.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;

static class Runs {
  [DllImport("kernel32.dll", SetLastError = true)] static extern IntPtr OpenProcess(int access, bool inherit, int pid);
  [DllImport("kernel32.dll")] static extern bool CloseHandle(IntPtr h);
  [DllImport("kernel32.dll")] static extern bool ReadProcessMemory(IntPtr h, IntPtr at, byte[] to, IntPtr size, out IntPtr read);
  [DllImport("kernel32.dll", CharSet = CharSet.Unicode)] static extern bool QueryFullProcessImageName(IntPtr h, int flags, StringBuilder s, ref int n);
  [DllImport("ntdll.dll")] static extern int NtQueryInformationProcess(IntPtr h, int what, IntPtr buf, int size, out int need);

  class One { public int Pid, Parent; public DateTime Start; public string Exe = "", Line = "", Home = "", Told; public DateTime Asked; }
  static readonly Regex Code = new Regex(@"^(python[\d.]*|pythonw|rscript|rterm|julia|matlab|octave[\w-]*|torchrun|accelerate|curl|wget|aria2c|ffmpeg|rclone)$", RegexOptions.IgnoreCase);
  // Helpers that stay open without anything being computed.
  static readonly Regex Idle = new Regex(@"\b(ipykernel\w*|jupyter[\w-]*|debugpy|jedi\w*|pylsp|pyright\w*|tensorboard|http\.server|language_server|lsp_server|mcp\w*)\b", RegexOptions.IgnoreCase);
  static readonly Regex Tool = new Regex(@"^(curl|wget|aria2c|ffmpeg|rclone)$", RegexOptions.IgnoreCase); // their arguments may hold addresses with keys: only the name is shown
  static Dictionary<int, One> known = new Dictionary<int, One>(); static List<One> now = new List<One>(); static DateTime looked;

  static string Text(IntPtr h, long at) { // a UNICODE_STRING of the other program
    var b = Read(h, at, 16); if (b == null) return ""; int n = BitConverter.ToUInt16(b, 0); if (n == 0 || n > 65534) return ""; var t = Read(h, BitConverter.ToInt64(b, 8), n); return t == null ? "" : Encoding.Unicode.GetString(t);
  }
  static byte[] Read(IntPtr h, long at, int n) { var b = new byte[n]; IntPtr got; return ReadProcessMemory(h, new IntPtr(at), b, new IntPtr(n), out got) && got.ToInt64() == n ? b : null; }
  static One Ask(int pid, DateTime start) {
    var o = new One { Pid = pid, Start = start }; var h = OpenProcess(0x410, false, pid); if (h == IntPtr.Zero) return o; var buf = Marshal.AllocHGlobal(48); // may ask and read
    try {
      var s = new StringBuilder(1024); int n = s.Capacity, need; if (QueryFullProcessImageName(h, 0, s, ref n)) o.Exe = s.ToString();
      if (IntPtr.Size == 8 && NtQueryInformationProcess(h, 0, buf, 48, out need) == 0) {
        o.Parent = (int)Marshal.ReadInt64(buf, 40); var p = Read(h, Marshal.ReadInt64(buf, 8) + 0x20, 8); // PEB: ProcessParameters
        if (p != null) { long a = BitConverter.ToInt64(p, 0); o.Home = Text(h, a + 0x38); o.Line = Text(h, a + 0x70); }
      }
    } finally { Marshal.FreeHGlobal(buf); CloseHandle(h); }
    return o;
  }
  static void Look() {
    if ((DateTime.UtcNow - looked).TotalSeconds < 10) return; looked = DateTime.UtcNow; var next = new Dictionary<int, One>();
    foreach (var p in Process.GetProcesses()) using (p) try {
      if (!Code.IsMatch(p.ProcessName)) continue; var start = p.StartTime; One o; if (!known.TryGetValue(p.Id, out o) || o.Start != start) o = Ask(p.Id, start); next[p.Id] = o;
    } catch (Exception) { } // gone meanwhile, or not ours to ask
    known = next; now = next.Values.Where(o => !Idle.IsMatch(o.Line)).ToList();
  }
  static List<string> Words(string line) { return Regex.Matches(line, "\"([^\"]*)\"|(\\S+)").Cast<Match>().Select(m => m.Groups[1].Success ? m.Groups[1].Value : m.Groups[2].Value).ToList(); }
  // "python -u scripts\train.py --runs A" -> train.py, --runs A
  static void Name(One o, out string what, out string more) {
    more = ""; what = Path.GetFileNameWithoutExtension(o.Exe); if (Tool.IsMatch(what)) return;
    var w = Words(o.Line).Skip(1).ToList(); int i = 0; what = null;
    for (; i < w.Count; i++) {
      if (w[i] == "-m" && i + 1 < w.Count) { what = w[++i]; break; }
      if (w[i] == "-c" || w[i] == "-e") { what = "lệnh ngắn"; i = w.Count; break; }
      if (w[i] == "-W" || w[i] == "-X") { i++; continue; }
      if (!w[i].StartsWith("-")) { what = Path.GetFileName(w[i].Replace('/', '\\')); break; }
    }
    if (string.IsNullOrEmpty(what)) what = Path.GetFileNameWithoutExtension(o.Exe); more = i + 1 < w.Count ? string.Join(" ", w.Skip(i + 1)) : ""; if (more.Length > 160) more = more.Substring(0, 160) + "…";
  }
  static bool Under(string path, string dir) { return path != null && path.Replace('/', '\\').IndexOf(dir, StringComparison.OrdinalIgnoreCase) >= 0; }
  // The description of the newest background command that names this script and was given before it started. Read once for each run, from the end of the log.
  static string Told(One o, string what, IEnumerable<string> logs) {
    if (o.Told != null || (DateTime.Now - o.Start).TotalMinutes > 3 && o.Asked != default(DateTime) || (DateTime.UtcNow - o.Asked).TotalSeconds < 20) return o.Told; o.Asked = DateTime.UtcNow;
    var best = default(DateTime);
    foreach (var log in logs) try {
      using (var f = new FileStream(log, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete)) {
        f.Position = Math.Max(0, f.Length - (48L << 20));
        using (var r = new StreamReader(f, Encoding.UTF8)) for (string l; (l = r.ReadLine()) != null; ) {
          if (l.IndexOf("\"run_in_background\":true", StringComparison.Ordinal) < 0 || l.IndexOf(what, StringComparison.OrdinalIgnoreCase) < 0 || l.IndexOf("\"type\":\"assistant\"", StringComparison.Ordinal) < 0) continue;
          object all; try { all = Program.Json.DeserializeObject(l); } catch (Exception) { continue; }
          DateTime at; if (!DateTime.TryParse(Research.Str(all, "timestamp"), out at) || at > o.Start.AddSeconds(5) || at < best) continue;
          foreach (var c in Research.Many(Research.Get(Research.Get(all, "message"), "content"))) {
            var i = Research.Get(c, "input"); var says = Research.Str(i, "description");
            if (says != null && Equals(Research.Get(i, "run_in_background"), true) && (Convert.ToString(Research.Get(i, "command")) ?? "").IndexOf(what, StringComparison.OrdinalIgnoreCase) >= 0) { best = at; o.Told = says; }
          }
        }
      }
    } catch (IOException) { } catch (UnauthorizedAccessException) { }
    return o.Told;
  }
  public static List<object> In(string folder, object says, IEnumerable<string> logs) {
    Look(); var dir = folder.TrimEnd('\\') + "\\";
    var here = now.Where(o => (o.Home.TrimEnd('\\') + "\\").StartsWith(dir, StringComparison.OrdinalIgnoreCase) || Under(o.Exe, dir) || Under(o.Line, dir)).ToDictionary(o => o.Pid);
    // Only those that no other one of them has started; short ones are over before anybody reads them.
    return here.Values.Where(o => { One up; return !(here.TryGetValue(o.Parent, out up) && up.Start <= o.Start) && (DateTime.Now - o.Start).TotalSeconds > 30; }).OrderBy(o => o.Start)
      .Select(o => { string what, more; Name(o, out what, out more); 
        // The first job whose "run" stands in the command: "train.py", or "train.py --runs M02" to tell two apart.
        var job = Research.Many(Research.Get(says, "jobs")).FirstOrDefault(j => { var run = Research.Str(j, "run"); return !string.IsNullOrEmpty(run) && (o.Line.Replace('\\', '/').IndexOf(run.Replace('\\', '/'), StringComparison.OrdinalIgnoreCase) >= 0 || string.Equals(run, what, StringComparison.OrdinalIgnoreCase)); });
        return (object)new { what, more, since = new DateTimeOffset(o.Start).ToUnixTimeMilliseconds(), aim = Research.Str(job, "for") ?? Told(o, what, logs), gives = Research.Str(job, "gives") }; }).Take(6).ToList();
  }
}
