// Hides the icons of the desktop and shows them again, as "Show desktop icons" in the menu of the desktop does. Windows brings back an old
// layout on that occasion: the place of every icon is written to state\icon-places.txt before, and given back after.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

static class DeskIcons {
  [StructLayout(LayoutKind.Sequential)] struct P { public int x, y; }
  [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern IntPtr FindWindowEx(IntPtr parent, IntPtr after, string cls, string title);
  [DllImport("user32.dll")] static extern int GetWindowLong(IntPtr h, int i);
  [DllImport("user32.dll")] static extern IntPtr SendMessageTimeout(IntPtr h, uint m, IntPtr w, IntPtr l, uint how, uint ms, out IntPtr r);
  [DllImport("shell32.dll")] static extern int SHGetNameFromIDList(IntPtr id, uint kind, out IntPtr name);
  [ComImport, Guid("85CB6900-4D95-11CF-960C-0080C7F4EE85"), InterfaceType(ComInterfaceType.InterfaceIsDual)] interface IShellWindows {
    int Count(); [return: MarshalAs(UnmanagedType.IDispatch)] object Item(object i); [return: MarshalAs(UnmanagedType.IUnknown)] object NewEnum();
    void a(); void b(); void c(); void d(); void e();
    [return: MarshalAs(UnmanagedType.IDispatch)] object FindWindowSW([In] ref object loc, [In] ref object root, int cls, out int hwnd, int opt);
  }
  [ComImport, Guid("6D5140C1-7436-11CE-8034-00AA006009FA"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)] interface ISP { [return: MarshalAs(UnmanagedType.IUnknown)] object QueryService(ref Guid s, ref Guid i); }
  [ComImport, Guid("000214E2-0000-0000-C000-000000000046"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)] interface IShellBrowser {
    void a(); void b(); void c(); void d(); void e(); void f(); void g(); void h(); void i(); void j(); void k(); void l();
    [return: MarshalAs(UnmanagedType.IUnknown)] object QueryActiveShellView();
  }
  [ComImport, Guid("1AF3A467-214F-4298-908E-06B03E0B39F9"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)] interface IFolderView2 {
    void a(); void b(); void c(); IntPtr Item(int i); int ItemCount(int f); void d(); void e(); void f(); P GetItemPosition(IntPtr id);
    void g(); void h(); [PreserveSig] int GetAutoArrange(); void i();
    void SelectAndPositionItems(uint n, [In, MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 0)] IntPtr[] ids, [In, MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 0)] P[] at, uint flags);
  }
  [ComImport, Guid("000214E3-0000-0000-C000-000000000046"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)] interface IShellView {
    void a(); void b(); void c(); void d(); void e(); void f(); void g(); void h(); void i(); void j(); void SaveViewState();
  }
  static IFolderView2 View() {
    var w = (IShellWindows)Activator.CreateInstance(Type.GetTypeFromCLSID(new Guid("9BA05972-F6A8-11CF-A442-00A0C90A8F39")));
    object loc = 0, root = null; int h; var d = (ISP)w.FindWindowSW(ref loc, ref root, 8, out h, 1);
    var s = new Guid("4C96BE40-915C-11CF-99D3-00AA004AE837"); var i = typeof(IShellBrowser).GUID; return (IFolderView2)((IShellBrowser)d.QueryService(ref s, ref i)).QueryActiveShellView();
  }

  static readonly string Places = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\state\icon-places.txt"));
  // Places only mean something on the same screens.
  static string Screens() { return string.Join(" ", System.Windows.Forms.Screen.AllScreens.Select(s => s.Bounds.ToString()).OrderBy(s => s)); }
  static string Name(IntPtr id) { IntPtr n; if (SHGetNameFromIDList(id, 0x80028000, out n) != 0) return ""; var s = Marshal.PtrToStringUni(n); Marshal.FreeCoTaskMem(n); return s; }
  static void Each(IFolderView2 v, Action<IntPtr, string> what) { for (int i = 0, n = v.ItemCount(2); i < n; i++) { var id = v.Item(i); try { what(id, Name(id)); } finally { Marshal.FreeCoTaskMem(id); } } }
  static void Keep() {
    var v = View(); var l = new List<string> { Screens() }; Each(v, (id, n) => { var p = v.GetItemPosition(id); l.Add(p.x + "\t" + p.y + "\t" + n); });
    File.WriteAllLines(Places, l, new UTF8Encoding(false));
  }
  static void GiveBack() {
    if (!File.Exists(Places)) return; var l = File.ReadAllLines(Places); if (l.Length < 2 || l[0] != Screens()) return;
    var at = new Dictionary<string, P>(StringComparer.OrdinalIgnoreCase); foreach (var x in l.Skip(1)) { var t = x.Split(new[] { '\t' }, 3); P p; if (t.Length == 3 && t[2] != "" && int.TryParse(t[0], out p.x) && int.TryParse(t[1], out p.y)) at[t[2]] = p; }
    // Windows may still be busy with its own layout: look again until all stand right.
    for (int round = 0; round < 8; round++) {
      var v = View(); if (v.GetAutoArrange() == 0) return; int wrong = 0; // 0: Windows arranges them itself, as the user has it
      Each(v, (id, n) => { P to; if (!at.TryGetValue(n, out to)) return; var p = v.GetItemPosition(id); if (p.x == to.x && p.y == to.y) return; wrong++; v.SelectAndPositionItems(1, new[] { id }, new[] { to }, 0x80); });
      if (wrong == 0 && round > 1) { ((IShellView)v).SaveViewState(); return; } Thread.Sleep(150);
    }
  }

  // The desktop with its icons lies in Progman, or in one of the windows that Windows and Lively put beside it.
  static IntPtr Desktop() {
    foreach (var cls in new[] { "Progman", "WorkerW" }) for (var w = FindWindowEx(IntPtr.Zero, IntPtr.Zero, cls, null); w != IntPtr.Zero; w = FindWindowEx(IntPtr.Zero, w, cls, null)) { var v = FindWindowEx(w, IntPtr.Zero, "SHELLDLL_DefView", null); if (v != IntPtr.Zero) return v; }
    return IntPtr.Zero;
  }
  public static bool Shown { get { var l = FindWindowEx(Desktop(), IntPtr.Zero, "SysListView32", null); return l == IntPtr.Zero || (GetWindowLong(l, -16) & 0x10000000) != 0; } }
  public static bool Show(bool show) {
    if (Shown == show) return true; var v = Desktop(); if (v == IntPtr.Zero) return false;
    if (!show) try { Keep(); } catch (Exception) { try { File.Delete(Places); } catch (IOException) { } } // then Windows places them
    IntPtr r; SendMessageTimeout(v, 0x111, (IntPtr)0x7402, IntPtr.Zero, 2, 3000, out r); for (int i = 0; i < 20 && Shown != show; i++) Thread.Sleep(50);
    if (show) try { GiveBack(); } catch (Exception) { }
    return Shown == show;
  }
}
