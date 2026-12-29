// The newest notes of Windows Sticky Notes for the small panel on the desktop (seelen\widgets\descent-tray), and opening them there.
// Its database is only ever read. New notes and changes are made in Sticky Notes itself, which also keeps them in step with the Microsoft account.
//   theme-panel.exe --note new | list | <id of a note>
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Automation;

static class Notes {
  const string App = "Microsoft.MicrosoftStickyNotes_8wekyb3d8bbwe";
  [DllImport("winsqlite3.dll", CallingConvention = CallingConvention.StdCall)] static extern int sqlite3_open_v2(byte[] file, out IntPtr db, int flags, IntPtr vfs);
  [DllImport("winsqlite3.dll", CallingConvention = CallingConvention.StdCall)] static extern int sqlite3_close_v2(IntPtr db);
  [DllImport("winsqlite3.dll", CallingConvention = CallingConvention.StdCall)] static extern int sqlite3_busy_timeout(IntPtr db, int ms);
  [DllImport("winsqlite3.dll", CallingConvention = CallingConvention.StdCall)] static extern int sqlite3_prepare_v2(IntPtr db, byte[] sql, int n, out IntPtr st, IntPtr tail);
  [DllImport("winsqlite3.dll", CallingConvention = CallingConvention.StdCall)] static extern int sqlite3_step(IntPtr st);
  [DllImport("winsqlite3.dll", CallingConvention = CallingConvention.StdCall)] static extern int sqlite3_finalize(IntPtr st);
  [DllImport("winsqlite3.dll", CallingConvention = CallingConvention.StdCall)] static extern IntPtr sqlite3_column_text(IntPtr st, int i);
  [DllImport("winsqlite3.dll", CallingConvention = CallingConvention.StdCall)] static extern int sqlite3_column_bytes(IntPtr st, int i);
  [DllImport("winsqlite3.dll", CallingConvention = CallingConvention.StdCall)] static extern long sqlite3_column_int64(IntPtr st, int i);
  [ComImport, Guid("2e941141-7f97-4756-ba1d-9decde894a3d"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)] interface IActivate { [PreserveSig] int ActivateApplication([MarshalAs(UnmanagedType.LPWStr)] string id, [MarshalAs(UnmanagedType.LPWStr)] string args, int options, out int pid); }

  class Note { public string Id, Text, Theme; public long At; }
  static string File { get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), @"Packages\" + App + @"\LocalState\plum.sqlite"); } }
  static byte[] Z(string s) { return Encoding.UTF8.GetBytes(s + "\0"); }
  static string Col(IntPtr st, int i) { var p = sqlite3_column_text(st, i); if (p == IntPtr.Zero) return ""; var b = new byte[sqlite3_column_bytes(st, i)]; Marshal.Copy(p, b, 0, b.Length); return Encoding.UTF8.GetString(b); }
  // Each paragraph begins with \id=..., bold and the like are \b, \i ...; a real backslash is written twice.
  static string Plain(string t) { return Regex.Replace(t, @"\\(\\|id=[0-9A-Fa-f-]+ ?|[a-z]+\d* ?)", m => m.Value == @"\\" ? "\\" : "").Trim(); }
  static List<Note> Read(int most) {
    var all = new List<Note>(); if (!System.IO.File.Exists(File)) return null; IntPtr db, st;
    int r = sqlite3_open_v2(Z(File), out db, 1, IntPtr.Zero); // 1: read only
    try {
      if (r != 0) throw new IOException("sticky notes: open " + r); sqlite3_busy_timeout(db, 500);
      r = sqlite3_prepare_v2(db, Z("select Id, Text, Theme, UpdatedAt from Note where DeletedAt is null order by UpdatedAt desc"), -1, out st, IntPtr.Zero); if (r != 0) throw new IOException("sticky notes: read " + r);
      try { while (all.Count < most && (r = sqlite3_step(st)) == 100) { var t = Plain(Col(st, 1)); if (t != "") all.Add(new Note { Id = Col(st, 0), Text = t, Theme = Col(st, 2), At = (sqlite3_column_int64(st, 3) - 621355968000000000) / 10000 }); } if (all.Count < most && r != 101) throw new IOException("sticky notes: row " + r); } finally { sqlite3_finalize(st); }
    } finally { sqlite3_close_v2(db); }
    return all;
  }
  static string Cut(string s, int n) { return s.Length <= n ? s : s.Substring(0, char.IsHighSurrogate(s[n - 1]) ? n - 1 : n) + "…"; }
  // Only the beginning of the three newest leaves the database.
  public static string Figures() {
    var l = Read(3);
    return Program.Json.Serialize(new { version = 1, here = l != null, tool = System.Reflection.Assembly.GetExecutingAssembly().Location, notes = (l ?? new List<Note>()).Select(n => new { id = n.Id, line = Cut(n.Text.Split('\n')[0].Trim(), 90), more = Cut(n.Text, 240), theme = n.Theme, at = n.At }) });
  }
  static string last;
  public static void Look(string path, Action<string, string> write) { var now = Figures(); if (now == last && System.IO.File.Exists(path)) return; write(path, now); last = now; }

  static int Start(string what) { int pid; var a = (IActivate)Activator.CreateInstance(Type.GetTypeFromCLSID(new Guid("45BA127D-10A8-46EA-8AB7-56EA9078943C"))); int r = a.ActivateApplication(App + "!App", "/JumpList:" + what, 0, out pid); if (r < 0) Marshal.ThrowExceptionForHR(r); return pid; }
  static string Letters(string s) { return new string(s.Where(char.IsLetterOrDigit).ToArray()); }
  public static int Open(string what) {
    if (what == "new") { Start("NewNote"); return 0; }
    var pid = Start("OpenNotesList"); if (what == "list") return 0;
    var n = Read(int.MaxValue).FirstOrDefault(x => x.Id == what); if (n == null) return 2; var key = Letters(n.Text); if (key.Length > 80) key = key.Substring(0, 80); if (key == "") return 0;
    // The list of Sticky Notes names each entry by its text; pressing one opens that note.
    var list = new AndCondition(new PropertyCondition(AutomationElement.AutomationIdProperty, "NotesList"), new PropertyCondition(AutomationElement.ProcessIdProperty, pid));
    for (int i = 0; i < 25; i++, Thread.Sleep(200)) {
      foreach (AutomationElement w in AutomationElement.RootElement.FindAll(TreeScope.Children, new PropertyCondition(AutomationElement.ClassNameProperty, "ApplicationFrameWindow"))) try {
        var l = w.FindFirst(TreeScope.Descendants, list); if (l == null) continue;
        foreach (AutomationElement e in l.FindAll(TreeScope.Children, new PropertyCondition(AutomationElement.ControlTypeProperty, ControlType.ListItem))) if (Letters(e.Current.Name).Contains(key)) { ((InvokePattern)e.GetCurrentPattern(InvokePattern.Pattern)).Invoke(); return 0; }
      } catch (ElementNotAvailableException) { }
    }
    return 3; // the list is open at least
  }
}
