// The five programs that use most of the processor, memory, graphics card and its memory, for the panels that open from the figures on the bar
// (widgets\bar\bar.js). It measures only while such a panel is on the screen. Processes of one program count together.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

static class Top {
  [DllImport("ntdll.dll")] static extern int NtQuerySystemInformation(int what, IntPtr buf, int size, out int need);
  [DllImport("kernel32.dll")] static extern IntPtr OpenProcess(int access, bool inherit, int pid);
  [DllImport("kernel32.dll")] static extern bool CloseHandle(IntPtr h);
  [DllImport("kernel32.dll", CharSet = CharSet.Unicode)] static extern bool QueryFullProcessImageName(IntPtr h, int flags, StringBuilder s, ref int n);
  [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern IntPtr FindWindow(string c, string t);
  [DllImport("user32.dll")] static extern bool IsWindowVisible(IntPtr h);
  [DllImport("dxgi.dll")] static extern int CreateDXGIFactory1(ref Guid id, out IntPtr factory);
  [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)] struct Card { [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string Name; public uint Vendor, Device, Sub, Rev; public UIntPtr Own, System, Shared; public uint Low; public int High; public uint Flags; }
  [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate int EnumCards(IntPtr me, uint i, out IntPtr card);
  [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate int Describe(IntPtr me, out Card c);

  class Proc { public int Pid, Parent; public string Name; public long Cpu, Ram, Born; }
  class Sum { public string Name, Path; public double Value; public int Count; }
  static readonly string[] Kinds = { "cpu", "ram", "gpu", "vram" };

  static T Method<T>(IntPtr o, int slot) { return (T)(object)Marshal.GetDelegateForFunctionPointer(Marshal.ReadIntPtr(Marshal.ReadIntPtr(o), slot * IntPtr.Size), typeof(T)); }
  // The card with the most memory of its own: the one whose figures are on the bar. As its name in the counters.
  static double cardMemory;
  static string MainCard() {
    var id = new Guid("770aae78-f26f-4dba-a829-253c83d1b387"); IntPtr f, c; string best = null; ulong most = 0; if (CreateDXGIFactory1(ref id, out f) != 0) return null;
    for (uint i = 0; Method<EnumCards>(f, 12)(f, i, out c) == 0; i++) { Card d; if (Method<Describe>(c, 10)(c, out d) == 0 && (best == null || d.Own.ToUInt64() > most)) { cardMemory = most = d.Own.ToUInt64(); best = string.Format("luid_0x{0:x8}_0x{1:x8}", d.High, d.Low); } Marshal.Release(c); }
    Marshal.Release(f); return best;
  }

  static Dictionary<int, Proc> All() {
    int size = 1 << 20, need; var all = new Dictionary<int, Proc>();
    while (true) {
      var b = Marshal.AllocHGlobal(size);
      try {
        int r = NtQuerySystemInformation(5, b, size, out need); if (r == unchecked((int)0xC0000004)) { size = need + (1 << 17); continue; } if (r != 0) return all;
        for (var p = b; ; ) {
          int len = Marshal.ReadInt16(p, 56) & 0xffff; var s = Marshal.ReadIntPtr(p, 64); int pid = (int)Marshal.ReadInt64(p, 80);
          if (pid != 0) all[pid] = new Proc { Pid = pid, Parent = (int)Marshal.ReadInt64(p, 88), Name = s == IntPtr.Zero ? "System" : Marshal.PtrToStringUni(s, len / 2), Ram = Marshal.ReadInt64(p, 8), Born = Marshal.ReadInt64(p, 32), Cpu = Marshal.ReadInt64(p, 40) + Marshal.ReadInt64(p, 48) };
          int next = Marshal.ReadInt32(p); if (next == 0) break; p = IntPtr.Add(p, next);
        }
        return all;
      } finally { Marshal.FreeHGlobal(b); }
    }
  }
  static bool Is(Proc p, string exe) { return p.Name.Equals(exe, StringComparison.OrdinalIgnoreCase); }
  // WebView2 works for another program: count it there.
  static Proc Owner(Proc p, Dictionary<int, Proc> all) {
    for (int i = 0; i < 6 && Is(p, "msedgewebview2.exe"); i++) { Proc up; if (!all.TryGetValue(p.Parent, out up) || up.Born > p.Born || Is(up, "svchost.exe") || Is(up, "explorer.exe")) break; p = up; }
    return p;
  }
  static string PathOf(int pid) {
    var h = OpenProcess(0x1000, false, pid); if (h == IntPtr.Zero) return null;
    try { var s = new StringBuilder(1024); int n = 1024; return QueryFullProcessImageName(h, 0, s, ref n) ? s.ToString() : null; } finally { CloseHandle(h); }
  }
  static readonly Dictionary<string, string[]> known = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase);
  // What to call it, and its icon.
  static string[] Look(Sum s) {
    string[] r; if (known.TryGetValue(s.Path ?? s.Name, out r)) return r;
    string name = null, icon = null;
    if (s.Path != null) {
      try { name = FileVersionInfo.GetVersionInfo(s.Path).FileDescription; } catch (IOException) { }
      try { using (var i = Icon.ExtractAssociatedIcon(s.Path)) using (var b = i.ToBitmap()) using (var m = new MemoryStream()) { b.Save(m, System.Drawing.Imaging.ImageFormat.Png); icon = "data:image/png;base64," + Convert.ToBase64String(m.ToArray()); } } catch (Exception) { }
    }
    var exe = s.Name.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) ? s.Name.Substring(0, s.Name.Length - 4) : s.Name;
    if (exe == "System" || exe == "Memory Compression" || exe == "Registry") name = exe == "System" ? "Windows (System)" : exe;
    else if (exe.Equals("svchost", StringComparison.OrdinalIgnoreCase)) name = "Dịch vụ Windows";
    else if (exe.StartsWith("Lively.Player", StringComparison.OrdinalIgnoreCase)) name = "Hình nền động (Lively)";
    else if (exe == "MsMpEng") name = "Microsoft Defender";
    else if (exe == "dwm") name = "Đồ họa Windows (dwm)";
    return known[s.Path ?? s.Name] = new[] { string.IsNullOrWhiteSpace(name) ? exe : name.Trim(), icon };
  }
  static object[] Five(Dictionary<int, double> by, Dictionary<int, Proc> all, double least) {
    var sums = new Dictionary<string, Sum>(StringComparer.OrdinalIgnoreCase);
    foreach (var k in by) { Proc p; if (k.Value <= 0 || !all.TryGetValue(k.Key, out p)) continue; p = Owner(p, all); Sum s; if (!sums.TryGetValue(p.Name, out s)) sums[p.Name] = s = new Sum { Name = p.Name }; s.Value += k.Value; s.Count++; if (s.Path == null) s.Path = PathOf(p.Pid); }
    return sums.Values.Where(s => s.Value >= least).OrderByDescending(s => s.Value).Take(5).Select(s => { var l = Look(s); return (object)new { name = l[0], icon = l[1], count = s.Count, value = Math.Round(s.Value, 2) }; }).ToArray();
  }
  static int PidOf(string n) { int e = n.IndexOf('_', 4), pid; return n.StartsWith("pid_") && e > 0 && int.TryParse(n.Substring(4, e - 4), out pid) ? pid : -1; }
  static IEnumerable<KeyValuePair<string, long>> Counter(string category, string what, string card) {
    InstanceDataCollection d; try { d = new PerformanceCounterCategory(category).ReadCategory()[what]; } catch (InvalidOperationException) { yield break; } if (d == null) yield break;
    foreach (InstanceData i in d.Values) if (card == null || i.InstanceName.IndexOf(card, StringComparison.OrdinalIgnoreCase) >= 0) yield return new KeyValuePair<string, long>(i.InstanceName, i.RawValue);
  }

  class Sample { public long At; public Dictionary<int, Proc> All; public Dictionary<string, long> Gpu; }
  static Sample Take(string card) { var g = new Dictionary<string, long>(); foreach (var k in Counter("GPU Engine", "Utilization Percentage", card)) g[k.Key] = k.Value; return new Sample { All = All(), Gpu = g, At = Stopwatch.GetTimestamp() }; }
  static string Figures(Sample a, Sample b, string card) {
    double ticks = (b.At - a.At) * 1e7 / Stopwatch.Frequency; var cpu = new Dictionary<int, double>(); var ram = new Dictionary<int, double>(); var vram = new Dictionary<int, double>();
    foreach (var p in b.All.Values) { Proc q; ram[p.Pid] = p.Ram / 1048576.0; cpu[p.Pid] = a.All.TryGetValue(p.Pid, out q) && q.Born == p.Born ? 100 * (p.Cpu - q.Cpu) / ticks / Environment.ProcessorCount : 0; }
    // A program may work on several engines of the card: the busiest one counts, as in Task Manager.
    var gpu = new Dictionary<int, double>();
    foreach (var e in b.Gpu) { long was; if (!a.Gpu.TryGetValue(e.Key, out was)) continue; int pid = PidOf(e.Key); double v = Math.Min(100, 100 * (e.Value - was) / ticks), old; if (!gpu.TryGetValue(pid, out old) || v > old) gpu[pid] = v; }
    foreach (var e in Counter("GPU Process Memory", "Dedicated Usage", card)) { int pid = PidOf(e.Key); double old; vram.TryGetValue(pid, out old); vram[pid] = old + e.Value / 1048576.0; }
    return Program.Json.Serialize(new { at = (long)(DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalMilliseconds, cpu = Five(cpu, b.All, .05), ram = Five(ram, b.All, 1), gpu = Five(gpu, b.All, .05), vram = Five(vram, b.All, 1) });
  }
  public static string Once() { var card = MainCard(); var a = Take(card); Thread.Sleep(700); return Figures(a, Take(card), card); }
  static bool Open() {
    // theme-widgets.exe has no windows for these panels: it touches a file while one is unfolded.
    if ((DateTime.UtcNow - File.GetLastWriteTimeUtc(mark)).TotalSeconds < 4) return true;
    return Kinds.Any(k => { var h = FindWindow(null, "Descent: top " + k); return h != IntPtr.Zero && IsWindowVisible(h); }); }

  static string mark = "";
  // The figures of the whole machine, for the bar at the top.
  [DllImport("kernel32.dll")] static extern bool GetSystemTimes(out long idle, out long kernel, out long user);
  [StructLayout(LayoutKind.Sequential)] struct Memory { public int Size, Load; public ulong All, Free, a, b, c, d, e; }
  [DllImport("kernel32.dll")] static extern bool GlobalMemoryStatusEx(ref Memory m);
  // One question for all four; reading whole categories the .NET way costs many times as much.
  [DllImport("pdh.dll", CharSet = CharSet.Unicode)] static extern int PdhOpenQuery(string source, IntPtr user, out IntPtr q);
  [DllImport("pdh.dll", CharSet = CharSet.Unicode)] static extern int PdhAddEnglishCounter(IntPtr q, string path, IntPtr user, out IntPtr c);
  [DllImport("pdh.dll")] static extern int PdhCollectQueryData(IntPtr q);
  [DllImport("pdh.dll", CharSet = CharSet.Unicode)] static extern int PdhGetRawCounterArray(IntPtr c, ref int size, out int n, IntPtr b);
  static IntPtr query, engine, memory, reads, writes;
  static void Ask() {
    if (query == IntPtr.Zero) { int e = PdhOpenQuery(null, IntPtr.Zero, out query); if (e != 0) throw new InvalidOperationException("pdh " + e.ToString("x")); PdhAddEnglishCounter(query, @"\GPU Engine(*)\Utilization Percentage", IntPtr.Zero, out engine); PdhAddEnglishCounter(query, @"\GPU Adapter Memory(*)\Dedicated Usage", IntPtr.Zero, out memory); PdhAddEnglishCounter(query, @"\PhysicalDisk(_Total)\Disk Read Bytes/sec", IntPtr.Zero, out reads); PdhAddEnglishCounter(query, @"\PhysicalDisk(_Total)\Disk Write Bytes/sec", IntPtr.Zero, out writes); }
    PdhCollectQueryData(query);
  }
  static List<KeyValuePair<string, long>> Raw(IntPtr c, string card) {
    var l = new List<KeyValuePair<string, long>>(); int size = 0, n; if (c == IntPtr.Zero) return l; PdhGetRawCounterArray(c, ref size, out n, IntPtr.Zero); if (size == 0) return l; var b = Marshal.AllocHGlobal(size);
    try { if (PdhGetRawCounterArray(c, ref size, out n, b) == 0) for (int i = 0; i < n; i++) { var name = Marshal.PtrToStringUni(Marshal.ReadIntPtr(b, i * 48)); if (card == null || name.IndexOf(card, StringComparison.OrdinalIgnoreCase) >= 0) l.Add(new KeyValuePair<string, long>(name, Marshal.ReadInt64(b, i * 48 + 24))); } } finally { Marshal.FreeHGlobal(b); }
    return l;
  }
  static long Total(IntPtr c) { var l = Raw(c, null); return l.Count == 0 ? 0 : l[0].Value; }
  class State { public long Read, Wrote, At, Idle, Busy; public Dictionary<string, long> Gpu = new Dictionary<string, long>(); public Dictionary<string, long[]> Net = new Dictionary<string, long[]>(); }
  static State Now(string card) {
    var s = new State(); long k, u; GetSystemTimes(out s.Idle, out k, out u); s.Busy = k + u;
    Ask(); foreach (var e in Raw(engine, card)) s.Gpu[e.Key] = e.Value; s.Read = Total(reads); s.Wrote = Total(writes);
    foreach (var n in System.Net.NetworkInformation.NetworkInterface.GetAllNetworkInterfaces()) if (n.OperationalStatus == System.Net.NetworkInformation.OperationalStatus.Up && n.NetworkInterfaceType != System.Net.NetworkInformation.NetworkInterfaceType.Loopback) { var i = n.GetIPStatistics(); s.Net[n.Id] = new[] { i.BytesReceived, i.BytesSent }; }
    s.At = Stopwatch.GetTimestamp(); return s;
  }
  public static void Machine(string path, Action<string, string> write, Action<Exception> note) {
    State last = null; string card = null;
    while (true) {
      try {
        if (!Program.Beside()) { last = null; Thread.Sleep(3000); continue; }
        if (last == null) { card = MainCard(); last = Now(card); Thread.Sleep(1000); }
        var s = Now(card); double sec = (s.At - last.At) / (double)Stopwatch.Frequency, down = 0, up = 0, vram = 0;
        // All programs on one engine add up; the busiest engine counts, as in Task Manager.
        var engines = new Dictionary<string, double>();
        foreach (var e in s.Gpu) { long was; int at = e.Key.IndexOf("_luid_"); if (at < 0 || !last.Gpu.TryGetValue(e.Key, out was) || e.Value < was) continue; var k = e.Key.Substring(at); double old; engines.TryGetValue(k, out old); engines[k] = old + (e.Value - was) / 1e5 / sec; }
        // A VPN sends everything a second time through its own adapter: the busiest one counts.
        foreach (var n in s.Net) { long[] was; if (!last.Net.TryGetValue(n.Key, out was)) continue; down = Math.Max(down, (n.Value[0] - was[0]) / sec); up = Math.Max(up, (n.Value[1] - was[1]) / sec); }
        foreach (var e in Raw(memory, card)) vram += e.Value;
        var m = new Memory(); m.Size = Marshal.SizeOf(m); GlobalMemoryStatusEx(ref m); double busy = s.Busy - last.Busy;
        write(path, Program.Json.Serialize(new { at = (long)(DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalMilliseconds, cpu = busy > 0 ? Math.Round(100 * (1 - (s.Idle - last.Idle) / busy), 1) : 0, ram = m.Load,
          gpu = engines.Count == 0 ? 0 : Math.Round(Math.Min(100, engines.Values.Max()), 1), vram = Math.Round(vram / 1073741824, 2), vramAll = Math.Round(cardMemory / 1073741824), down, up, read = Math.Max(0, (s.Read - last.Read) / sec), write = Math.Max(0, (s.Wrote - last.Wrote) / sec) }));
        last = s; Thread.Sleep(2000);
      } catch (Exception x) { note(x); last = null; Thread.Sleep(10000); }
    }
  }

  public static void Run(string path, Action<string, string> write, Action<Exception> note) {
    mark = Path.ChangeExtension(path, ".mo");
    Sample last = null; string card = null;
    // The first look at the counters takes Windows some seconds: get it over with before anyone waits for it.
    try { Once(); } catch (Exception x) { note(x); }
    while (true) {
      try {
        if (!Open()) { last = null; Thread.Sleep(200); continue; }
        if (last == null) { card = MainCard(); last = Take(card); Thread.Sleep(500); }
        var now = Take(card); write(path, Figures(last, now, card)); last = now; Thread.Sleep(1200);
      } catch (Exception x) { note(x); last = null; Thread.Sleep(3000); }
    }
  }
}
