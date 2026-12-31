// The bar at the top (bar.js, bar.css): its window, and what it has to know of Windows. One window per screen; it is cut to the islands and
// to the panel that is open, so that everything else keeps its clicks. It gives way to any window that reaches it.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

class TopBar : Sheet {
  [DllImport("gdi32.dll")] static extern IntPtr CreateRectRgn(int l, int t, int r, int b);
  [DllImport("gdi32.dll")] static extern int CombineRgn(IntPtr to, IntPtr a, IntPtr b, int how);
  [DllImport("gdi32.dll")] static extern bool DeleteObject(IntPtr o);
  [DllImport("user32.dll")] static extern int SetWindowRgn(IntPtr h, IntPtr r, bool draw);
  public List<Rectangle> Islands = new List<Rectangle>(); public bool PanelOpen; public DateTime Clear = DateTime.UtcNow, Hit = DateTime.MinValue; public bool Out = true;
  public TopBar(Program.Mon m) : base(m, "AnhVH Theme: top bar") { TopMost = true; }
  // px, against the corner of the screen; "panel" is the last one while one is open
  public void Cut(List<Rectangle> all, bool panel) {
    PanelOpen = panel; Islands = panel ? all.Take(all.Count - 1).ToList() : all; if (all.Count == 0) return;
    Put(On.All.Left, On.All.Top, On.All.Right, On.All.Top + all.Max(r => r.Bottom) + 2);
    var sum = CreateRectRgn(0, 0, 0, 0); foreach (var r in all) { var one = CreateRectRgn(r.Left, r.Top, r.Right, r.Bottom); CombineRgn(sum, sum, one, 2); DeleteObject(one); }
    SetWindowRgn(Handle, sum, true); // the window owns it now
  }
}

static class Facts {
  delegate bool Each(IntPtr h, IntPtr l);
  [StructLayout(LayoutKind.Sequential)] public struct R { public int l, t, r, b; }
  [DllImport("user32.dll")] static extern bool EnumWindows(Each e, IntPtr l);
  [DllImport("user32.dll")] static extern bool IsWindowVisible(IntPtr h);
  [DllImport("user32.dll")] static extern bool IsIconic(IntPtr h);
  [DllImport("user32.dll")] static extern int GetWindowLong(IntPtr h, int i);
  [DllImport("user32.dll")] static extern bool GetWindowRect(IntPtr h, out R r);
  [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern int GetClassName(IntPtr h, StringBuilder s, int n);
  [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
  [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr h, out uint p);
  [DllImport("user32.dll")] static extern IntPtr GetKeyboardLayout(uint thread);
  [DllImport("dwmapi.dll")] static extern int DwmGetWindowAttribute(IntPtr h, int a, out int v, int s);
  [DllImport("dwmapi.dll", EntryPoint = "DwmGetWindowAttribute")] static extern int Frame(IntPtr h, int a, out R r, int s);
  [DllImport("kernel32.dll")] static extern IntPtr OpenProcess(int access, bool inherit, uint pid);
  [DllImport("kernel32.dll")] static extern bool CloseHandle(IntPtr h);
  [DllImport("kernel32.dll", CharSet = CharSet.Unicode)] static extern bool QueryFullProcessImageName(IntPtr h, int flags, StringBuilder s, ref int n);

  static string PathOf(uint pid) { var h = OpenProcess(0x1000, false, pid); if (h == IntPtr.Zero) return ""; try { var s = new StringBuilder(1024); int n = 1024; return QueryFullProcessImageName(h, 0, s, ref n) ? s.ToString() : ""; } finally { CloseHandle(h); } }
  static readonly Dictionary<uint, string> paths = new Dictionary<uint, string>();
  static readonly HashSet<string> own = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "anhvh-theme.exe", "theme-widgets.exe" };
  // Windows of programs, as people see them: not the desktop, not layers without substance, not what belongs to the bars.
  public static List<R> Programs() {
    var l = new List<R>(); if (paths.Count > 500) paths.Clear();
    EnumWindows((h, x) => {
      if (!IsWindowVisible(h) || IsIconic(h)) return true; int ex = GetWindowLong(h, -20); if ((ex & (0x80 | 0x20 | 0x08000000)) != 0) return true;
      int v; if (DwmGetWindowAttribute(h, 14, out v, 4) == 0 && v != 0) return true;
      var c = new StringBuilder(64); GetClassName(h, c, 64); var k = c.ToString(); if (k == "Progman" || k == "WorkerW" || k == "Shell_TrayWnd" || k == "Shell_SecondaryTrayWnd") return true;
      R r; if (Frame(h, 9, out r, 16) != 0 && !GetWindowRect(h, out r)) return true; if (r.r - r.l < 8 || r.b - r.t < 8) return true;
      uint pid; GetWindowThreadProcessId(h, out pid); string p; if (!paths.TryGetValue(pid, out p)) paths[pid] = p = Path.GetFileName(PathOf(pid)); if (own.Contains(p)) return true;
      l.Add(r); return true; }, IntPtr.Zero);
    return l;
  }

  static string lastKey = "";
  static uint lang;
  // The keyboard language of the program in front. The bars themselves do not count: the one before them stays.
  static void Focus() {
    var h = GetForegroundWindow(); if (h == IntPtr.Zero) return; uint pid, thread = GetWindowThreadProcessId(h, out pid); var path = PathOf(pid); if (own.Contains(Path.GetFileName(path))) return;
    lang = (uint)GetKeyboardLayout(thread).ToInt64() & 0xffff;
  }

  static string Net() {
    bool wired = false, air = false;
    foreach (var n in NetworkInterface.GetAllNetworkInterfaces()) { if (n.OperationalStatus != OperationalStatus.Up || n.NetworkInterfaceType == NetworkInterfaceType.Loopback) continue; if (!n.GetIPProperties().GatewayAddresses.Any(g => !g.Address.Equals(System.Net.IPAddress.Any))) continue; if (n.NetworkInterfaceType == NetworkInterfaceType.Wireless80211) air = true; else wired = true; }
    return air ? "wifi" : wired ? "wired" : "none";
  }
  [ComImport, Guid("BCDE0395-E52F-467C-8E3D-C4579291692E")] class Devices { }
  [ComImport, Guid("A95664D2-9614-4F35-A746-DE8DB63617E6"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)] interface IDevices { int skip(); [PreserveSig] int GetDefaultAudioEndpoint(int flow, int role, out IDevice d); }
  [ComImport, Guid("D666063F-1587-4E43-81F1-B948E807363F"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)] interface IDevice { [PreserveSig] int Activate(ref Guid id, int ctx, IntPtr p, [MarshalAs(UnmanagedType.IUnknown)] out object o); }
  [ComImport, Guid("5CDF2C82-841E-4546-9722-0CF74078229A"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)] interface IVolume { int a(); int b(); int c(); int d(); int e(); int f(); [PreserveSig] int GetMasterVolumeLevelScalar(out float v); int g(); int h(); int i(); int j(); int k(); [PreserveSig] int GetMute([MarshalAs(UnmanagedType.Bool)] out bool m); }
  static int Volume() { // -1: muted
    try { IDevice d; if (((IDevices)new Devices()).GetDefaultAudioEndpoint(0, 1, out d) != 0) return -1; var id = typeof(IVolume).GUID; object o; if (d.Activate(ref id, 23, IntPtr.Zero, out o) != 0) return -1; var v = (IVolume)o; float f; bool m; v.GetMasterVolumeLevelScalar(out f); v.GetMute(out m); return m ? -1 : (int)Math.Round(f * 100); } catch (COMException) { return -1; }
  }
  static int n; static string net = "none"; static int volume;
  // What the bar shows, or null when nothing changed. Called twice a second or so; the slow parts are looked at less often, the network when Windows says it changed.
  static volatile bool moved = true; static Facts() { NetworkChange.NetworkAddressChanged += (o, e) => moved = true; NetworkChange.NetworkAvailabilityChanged += (o, e) => moved = true; }
  public static object News(bool all) {
    Focus(); if (moved || n % 50 == 0) { moved = false; net = Net(); } if (n % 3 == 0) volume = Volume(); n++;
    var p = SystemInformation.PowerStatus; int battery = p.BatteryChargeStatus.HasFlag(BatteryChargeStatus.NoSystemBattery) ? -1 : (int)Math.Round(p.BatteryLifePercent * 100); bool plugged = p.PowerLineStatus == PowerLineStatus.Online;
    var culture = "ENG"; try { culture = new System.Globalization.CultureInfo((int)(lang == 0 ? 0x409 : lang)).ThreeLetterISOLanguageName.ToUpperInvariant(); } catch (ArgumentException) { }
    var key = string.Join("|", net, volume, battery, plugged, culture); if (key == lastKey && !all) return null; lastKey = key;
    return new { net, volume, battery, plugged, lang = culture };
  }
}

// Whether a window came, went, or changed places since the last question. Told by Windows, so that nobody has to look all the time.
static class Stirs {
  delegate void Heard(IntPtr hook, uint ev, IntPtr h, int o, int c, uint t, uint at);
  [DllImport("user32.dll")] static extern IntPtr SetWinEventHook(uint from, uint to, IntPtr m, Heard f, uint pid, uint thread, uint flags);
  [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
  [DllImport("user32.dll")] static extern bool GetWindowRect(IntPtr h, out Facts.R r);
  static Facts.R at0; static bool stirred = true; static readonly Heard ear = (a, b, h, o, c, t, at) => { if (o == 0 && c == 0) stirred = true; }; static bool on;
  public static bool Take() {
    // in front, moved or sized by hand, minimised; shown and hidden; cloaked
    if (!on) { on = true; SetWinEventHook(3, 3, IntPtr.Zero, ear, 0, 0, 0); SetWinEventHook(0xA, 0xB, IntPtr.Zero, ear, 0, 0, 0); SetWinEventHook(0x16, 0x17, IntPtr.Zero, ear, 0, 0, 0); SetWinEventHook(0x8002, 0x8003, IntPtr.Zero, ear, 0, 0, 0); SetWinEventHook(0x8017, 0x8018, IntPtr.Zero, ear, 0, 0, 0); }
    // the one in front may be made larger without any of those
    Facts.R r; if (GetWindowRect(GetForegroundWindow(), out r) && !r.Equals(at0)) { at0 = r; stirred = true; }
    var was = stirred; stirred = false; return was;
  }
}

static class Doing {
  [DllImport("user32.dll")] static extern void keybd_event(byte vk, byte scan, uint flags, UIntPtr extra);
  [DllImport("user32.dll")] static extern bool LockWorkStation();
  static void Keys(params byte[] k) { foreach (var x in k) keybd_event(x, 0, 0, UIntPtr.Zero); foreach (var x in k.Reverse()) keybd_event(x, 0, 2, UIntPtr.Zero); }
  static void Start(string f, string a) { using (Process.Start(new ProcessStartInfo(f, a) { UseShellExecute = true })) { } }
  // Everything the bar can set off, by name; nothing else can be asked for.
  public static void It(string what) {
    switch (what) {
      case "snip": Start("ms-screenclip:", ""); break;
      case "terminal": Start("wt.exe", ""); break;
      case "downloads": Start("explorer.exe", "shell:Downloads"); break;
      case "tasks": Start("taskmgr.exe", ""); break;
      case "calc": Start("calc.exe", ""); break;
      case "quick": Keys(0x5B, 0x41); break;      // Win+A, Win+N: the dock answers to these
      case "notes": Keys(0x5B, 0x4E); break;
      case "language": Keys(0x5B, 0x20); break;
      case "bluetooth": Start("ms-settings:bluetooth", ""); break;
      case "lock": LockWorkStation(); break;
      case "sleep": Application.SetSuspendState(PowerState.Suspend, false, false); break;
      case "signout": Start("shutdown.exe", "/l"); break;
      case "restart": Start("shutdown.exe", "/r /t 0"); break;
      case "off": Start("shutdown.exe", "/s /t 0"); break;
      default: throw new InvalidOperationException("not known: " + what);
    }
  }
}
