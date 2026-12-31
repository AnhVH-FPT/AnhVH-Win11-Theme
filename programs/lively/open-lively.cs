// Opens Lively Wallpaper so that its moving wallpapers are drawn by the graphics card inside the processor (Intel, AMD) and leave the memory of the
// other one alone: some 40 MB there instead of 260 to 310. Lively has no setting for it, and the one of Windows would count for every program that uses
// WebView2. So it goes along as a word in the surroundings of this one program. With a single card nothing changes. Build: ..\..\tools\build.ps1
using System;
using System.Diagnostics;
using System.IO;
using System.Linq;

static class OpenLively {
  static int Main() {
    if (Process.GetProcessesByName("Lively").Length > 0) return 0;
    var exe = new[] { Environment.GetEnvironmentVariable("ProgramW6432"), Environment.GetEnvironmentVariable("ProgramFiles(x86)"), Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Programs") }
      .Where(d => !string.IsNullOrEmpty(d)).Select(d => Path.Combine(d, "Lively Wallpaper", "Lively.exe")).FirstOrDefault(File.Exists);
    if (exe == null) return 1;
    var how = new ProcessStartInfo(exe) { UseShellExecute = false, WorkingDirectory = Path.GetDirectoryName(exe) };
    how.EnvironmentVariables["WEBVIEW2_ADDITIONAL_BROWSER_ARGUMENTS"] = "--force_low_power_gpu";
    using (Process.Start(how)) return 0;
  }
}
