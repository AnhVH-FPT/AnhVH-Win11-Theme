# Sets one picture on every monitor through the Windows wallpaper interface, then prints what each one shows.
param([string]$Path)
Add-Type @"
using System; using System.Runtime.InteropServices;
[ComImport, Guid("B92B56A9-8B55-4E14-9A89-0199BBB6F93B"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
public interface IDesktopWallpaper {
  void SetWallpaper([MarshalAs(UnmanagedType.LPWStr)] string monitor, [MarshalAs(UnmanagedType.LPWStr)] string path);
  [return: MarshalAs(UnmanagedType.LPWStr)] string GetWallpaper([MarshalAs(UnmanagedType.LPWStr)] string monitor);
  [return: MarshalAs(UnmanagedType.LPWStr)] string GetMonitorDevicePathAt(uint i);
  uint GetMonitorDevicePathCount();
  void GetMonitorRECT([MarshalAs(UnmanagedType.LPWStr)] string monitor, out long a, out long b);
  void SetBackgroundColor(uint c); uint GetBackgroundColor();
  void SetPosition(int p); int GetPosition();
}
public static class Wall {
  static IDesktopWallpaper W() { return (IDesktopWallpaper)Activator.CreateInstance(Type.GetTypeFromCLSID(new Guid("C2CF3110-460E-4fc1-B9D0-8A1C0C9CC4BD"))); }
  public static void Set(string p) { var w = W(); w.SetPosition(4); w.SetWallpaper(null, p); }
  public static void Show() { var w = W(); for (uint i = 0; i < w.GetMonitorDevicePathCount(); i++) Console.WriteLine("monitor " + i + ": " + w.GetWallpaper(w.GetMonitorDevicePathAt(i))); Console.WriteLine("position " + w.GetPosition()); }
}
"@
"before"; [Wall]::Show()
if ($Path) { [Wall]::Set((Resolve-Path $Path).Path); Start-Sleep 2; "after"; [Wall]::Show() }
