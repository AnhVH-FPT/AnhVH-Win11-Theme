// The font of the names under the desktop icons and of the lists in File Explorer. Windows has one setting for both. File Explorer gets it for good;
// the desktop is told to read it while it holds another size for a moment, so that the two sizes can differ. The desktop forgets its own when Explorer
// starts anew: Again() after signing in. Used by the chooser and by the script beside it. Sizes count at 100 %; Windows itself has Segoe UI 12.
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

public static class ListFont {
  [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)] struct LF { public int h, w, e, o, weight; public byte i, u, s, cs, op, cp, q, pf; [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string face; }
  [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)] static extern bool SystemParametersInfo(uint a, uint b, ref LF l, uint f);
  [DllImport("user32.dll")] static extern IntPtr SetThreadDpiAwarenessContext(IntPtr c);
  delegate bool Each(IntPtr h, IntPtr p);
  [DllImport("user32.dll")] static extern bool EnumWindows(Each e, IntPtr p);
  [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern int GetClassName(IntPtr h, StringBuilder s, int n);
  [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern IntPtr FindWindowEx(IntPtr p, IntPtr after, string c, string t);
  [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern IntPtr SendMessageTimeout(IntPtr h, uint m, IntPtr w, string l, uint f, uint t, out IntPtr r);
  static readonly uint size = (uint)Marshal.SizeOf(typeof(LF));

  static LF Get() { var l = new LF(); if (!SystemParametersInfo(0x1F, size, ref l, 0)) throw new System.ComponentModel.Win32Exception(); return l; }
  static void Set(LF l, bool keep) { if (!SystemParametersInfo(0x22, size, ref l, keep ? 1u : 0u)) throw new System.ComponentModel.Win32Exception(); }
  static bool Tell(IntPtr h) { IntPtr r; return SendMessageTimeout(h, 0x1A, new IntPtr(0x22), "WindowMetrics", 2, 3000, out r) != IntPtr.Zero; }
  static LF With(LF l, string face, int points) { l.face = face; l.h = -points; l.w = 0; l.weight = 400; return l; }

  // Windows gives and takes the size in the measure of the thread that asks: always ask in that of 100 %.
  static T At100<T>(Func<T> f) { var was = SetThreadDpiAwarenessContext(new IntPtr(-1)); try { return f(); } finally { if (was != IntPtr.Zero) SetThreadDpiAwarenessContext(was); } }

  static bool Show(string face, int icons, int files) {
    return At100(() => {
      IntPtr desk = IntPtr.Zero; var open = new List<IntPtr>(); var name = new StringBuilder(64);
      EnumWindows((h, p) => {
        var v = FindWindowEx(h, IntPtr.Zero, "SHELLDLL_DefView", null); if (v != IntPtr.Zero && FindWindowEx(v, IntPtr.Zero, "SysListView32", null) != IntPtr.Zero) desk = v;
        GetClassName(h, name, 64); if (name.ToString() == "CabinetWClass") open.Add(h); return true;
      }, IntPtr.Zero);
      var now = Get(); var own = With(now, face, files);
      if (now.face != face || now.h != -files || now.weight != 400) { Set(own, true); foreach (var h in open) Tell(h); }
      if (desk == IntPtr.Zero) return false;
      try { Set(With(own, face, icons), false); return Tell(desk); } finally { Set(own, false); }
    });
  }

  // chosen: a file with the font, the size under the icons and the size in File Explorer. Beside it, in ".before", what Windows had.
  public static bool Read(string chosen, out string face, out int icons, out int files) {
    face = "Segoe UI"; icons = files = 12; if (!File.Exists(chosen)) return false;
    var l = File.ReadAllLines(chosen); if (l.Length == 0 || l[0].Trim() == "") return false;
    face = l[0].Trim(); if (l.Length > 1) int.TryParse(l[1], out icons); files = icons; if (l.Length > 2) int.TryParse(l[2], out files);
    icons = Math.Max(8, Math.Min(20, icons)); files = Math.Max(8, Math.Min(20, files)); return true;
  }
  public static bool Choose(string chosen, string face, int icons, int files) {
    var before = chosen + ".before"; if (!File.Exists(before)) { var l = At100(() => Get()); File.WriteAllLines(before, new[] { l.face, (-l.h).ToString() }); }
    File.WriteAllLines(chosen, new[] { face, icons.ToString(), files.ToString() }); Dock(face); return Show(face, icons, files);
  }
  // The dock takes the font only, at once; the widgets look at the file by themselves.
  static void Dock(string face) {
    var exe = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), @"Programs\AnhVH Theme\anhvh-theme.exe"); if (!File.Exists(exe)) return;
    try { using (System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(exe, "--font \"" + face.Replace("\"", "") + "\"") { UseShellExecute = false, CreateNoWindow = true })) { } } catch (System.ComponentModel.Win32Exception) { }
  }
  public static bool Again(string chosen) { string f; int i, x; return !Read(chosen, out f, out i, out x) || Show(f, i, x); }
  // What Windows had. forget: for good, else until Again().
  public static bool Before(string chosen, bool forget) {
    var before = chosen + ".before"; if (!File.Exists(before)) return true;
    string f; int i, x; Read(before, out f, out i, out x); var ok = Show(f, i, i); if (forget) { Dock("Cascadia Code"); File.Delete(before); File.Delete(chosen); } return ok;
  }
}
