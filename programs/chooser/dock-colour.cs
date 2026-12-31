// The colour of the dock: clear, or a colour of one's own and how solid it is. The dock keeps both in its settings and takes them at once
// (anhvh-theme.exe --dock-colour); its letters turn dark or light by themselves. --icon-edge: the thin line round its icons. Used by the chooser.
using System;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;

static class DockColour {
  static readonly string Local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
  // A few that suit the wallpapers.
  public static readonly string[][] Few = { new[] { "#1e2347", "Đêm" }, new[] { "#23262f", "Than" }, new[] { "#4c3a9e", "Tím" }, new[] { "#1f4b8f", "Xanh dương" }, new[] { "#0f6260", "Ngọc" }, new[] { "#8f2f62", "Hồng" }, new[] { "#f3f5fd", "Trắng" } };

  // colour: "" while it is clear.
  public static void Read(out string colour, out int share, out bool edge) {
    edge = true; colour = ""; share = 60; string t; try { t = File.ReadAllText(Path.Combine(Local, @"AnhVH Theme\config.toml")); } catch (IOException) { return; }
    edge = !Regex.IsMatch(t, "(?m)^icon_edge = false"); var c = Regex.Match(t, "(?m)^bar_colour = \"(#[0-9A-Fa-f]{6})\""); var o = Regex.Match(t, @"(?m)^bar_opacity = ([0-9.]+)"); double v;
    if (!c.Success || !o.Success || !double.TryParse(o.Groups[1].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out v) || v <= 0) return;
    colour = c.Groups[1].Value.ToLowerInvariant(); share = Math.Max(10, Math.Min(100, (int)Math.Round(v * 10) * 10));
  }
  public static bool Give(string colour, int share) { return Tell("--dock-colour " + (colour == "" ? "clear" : colour + " " + share)); }
  public static bool Edge(bool on) { return Tell("--icon-edge " + (on ? "on" : "off")); }
  static bool Tell(string words) {
    var exe = Path.Combine(Local, @"Programs\AnhVH Theme\anhvh-theme.exe"); if (!File.Exists(exe)) return false;
    try { using (System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(exe, words) { UseShellExecute = false, CreateNoWindow = true })) return true; } catch (System.ComponentModel.Win32Exception) { return false; }
  }
}
