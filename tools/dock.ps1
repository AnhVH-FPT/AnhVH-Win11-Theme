# The dock and what belongs beside it: builds the dock from ..\shell (Rust, GPL-3), the bar and the panels from ..\widgets, and puts the dock in place.
# install.ps1 calls this; by itself:
#   dock.ps1 -GetRust     also downloads Rust (some 145 MB, from static.rust-lang.org) into state\rust where cargo is missing; nothing is installed in Windows
#   dock.ps1 -BuildOnly   builds and changes nothing else
#   dock.ps1 -Settings    only writes the settings of the dock again
#   dock.ps1 -Remove      closes the dock and takes it away; its data folder stays, since the shelf may hold files
param([switch]$GetRust, [switch]$BuildOnly, [switch]$Settings, [switch]$Remove)
$ErrorActionPreference = 'Stop'; . "$PSScriptRoot\common.ps1"
$rust = "$State\rust"; $target = "$State\dock-build"; $made = "$target\release\anhvh-theme.exe"; $cfg = "$DockData\config.toml"; $shell = "$Root\shell"; $widgets = "$Root\widgets"
New-Item -ItemType Directory -Force $State | Out-Null

function Get-Rust {
  $v = '1.92.0'; $d = "$State\rust-download"; New-Item -ItemType Directory -Force $d, $rust | Out-Null
  [Net.ServicePointManager]::SecurityProtocol = 'Tls12'; $ProgressPreference = 'SilentlyContinue'
  foreach ($p in 'rustc', 'cargo', 'rust-std', 'rust-mingw') {
    $n = "$p-$v-x86_64-pc-windows-gnu"; $f = "$d\$n.tar.xz"; "  $n"
    Invoke-WebRequest "https://static.rust-lang.org/dist/$n.tar.xz" -OutFile $f -UseBasicParsing
    $sum = (Invoke-RestMethod "https://static.rust-lang.org/dist/$n.tar.xz.sha256").Split(' ')[0]
    if ((Get-FileHash $f -Algorithm SHA256).Hash -ne $sum) { throw "$n is damaged: run this again" }
    & "$env:SystemRoot\System32\tar.exe" -xf $f -C $d; if ($LASTEXITCODE) { throw "could not unpack $n. An up-to-date Windows 11 is needed, or install Rust from https://rustup.rs" }
    foreach ($part in Get-ChildItem "$d\$n" -Directory) { Copy-Item "$($part.FullName)\*" $rust -Recurse -Force -Exclude manifest.in }
  }
  Remove-Item $d -Recurse -Force
}
# Without a resource compiler the program has neither its icon nor the manifest that tells Windows about sharp text: put both in afterwards.
function Add-Resources($exe) {
  if (-not ('Res9' -as [type])) { Add-Type @'
using System;using System.IO;using System.Runtime.InteropServices;
public class Res9 {
  [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)] static extern IntPtr BeginUpdateResource(string f, bool clear);
  [DllImport("kernel32.dll", SetLastError = true)] static extern bool UpdateResource(IntPtr h, IntPtr type, IntPtr name, ushort lang, byte[] b, int n);
  [DllImport("kernel32.dll", SetLastError = true)] static extern bool EndUpdateResource(IntPtr h, bool discard);
  [DllImport("kernel32.dll", CharSet = CharSet.Unicode)] static extern IntPtr LoadLibraryEx(string f, IntPtr z, uint how);
  [DllImport("kernel32.dll")] static extern IntPtr FindResource(IntPtr m, IntPtr name, IntPtr type);
  [DllImport("kernel32.dll")] static extern bool FreeLibrary(IntPtr m);
  public static bool Has(string exe) { var m = LoadLibraryEx(exe, IntPtr.Zero, 2); try { return FindResource(m, (IntPtr)1, (IntPtr)24) != IntPtr.Zero; } finally { FreeLibrary(m); } }
  static void Put(IntPtr h, int type, int name, byte[] b) { if (!UpdateResource(h, (IntPtr)type, (IntPtr)name, 0, b, b.Length)) throw new System.ComponentModel.Win32Exception(); }
  public static void Add(string exe, string manifest, string ico) {
    var h = BeginUpdateResource(exe, false); if (h == IntPtr.Zero) throw new System.ComponentModel.Win32Exception();
    Put(h, 24, 1, File.ReadAllBytes(manifest)); var i = File.ReadAllBytes(ico); int n = BitConverter.ToUInt16(i, 4); var group = new MemoryStream(); group.Write(i, 0, 6);
    for (int k = 0; k < n; k++) { int at = 6 + 16 * k, size = BitConverter.ToInt32(i, at + 8), from = BitConverter.ToInt32(i, at + 12); var one = new byte[size]; Buffer.BlockCopy(i, from, one, 0, size); Put(h, 3, k + 1, one); group.Write(i, at, 12); group.Write(BitConverter.GetBytes((ushort)(k + 1)), 0, 2); }
    Put(h, 14, 1, group.ToArray()); if (!EndUpdateResource(h, false)) throw new System.ComponentModel.Win32Exception();
  }
}
'@ }
  if (-not [Res9]::Has($exe)) { [Res9]::Add($exe, "$shell\crates\shell\res\smooth.manifest", "$shell\crates\shell\res\smooth.ico") }
}
function Use-Rust { $env:PATH = "$rust\bin;$env:PATH"; $env:CARGO_HOME = "$State\cargo" }
function Build-Dock {
  if (Test-Path "$rust\bin\cargo.exe") { Use-Rust }
  elseif (-not (Get-Command cargo -ErrorAction SilentlyContinue)) {
    if (-not $GetRust) { throw 'Rust is needed to build the dock. Run this again with -GetRust (downloads some 145 MB into state\rust), or install it from https://rustup.rs' }
    '  downloading Rust'; Get-Rust; Use-Rust
  }
  $env:CARGO_TARGET_DIR = $target; '  building the dock: some minutes the first time'
  Push-Location $shell; try { cmd /c 'cargo build --release --locked -p smooth-shell 2>&1' | Out-File "$State\dock-build.log" -Encoding utf8; if ($LASTEXITCODE) { throw 'the dock could not be built: see state\dock-build.log' } } finally { Pop-Location }
  Add-Resources $made; "  built: $made"
}
function Build-Widgets {
  $net = "$env:SystemRoot\Microsoft.NET\Framework64\v4.0.30319"; $p = $widgets; $l = Get-Lively
  $from = if ($l) { "$(Split-Path $l)\Plugins\WebView2" }
  foreach ($d in 'Microsoft.Web.WebView2.Core.dll', 'Microsoft.Web.WebView2.WinForms.dll', 'WebView2Loader.dll') {
    if (Test-Path "$p\$d") { continue }
    $f = if ($from) { Get-ChildItem $from -Recurse -Filter $d -ErrorAction SilentlyContinue | Where-Object { $_.FullName -notmatch 'x86|arm64' } | Select-Object -First 1 }
    if (-not $f) { throw "$d was not found in the folder of Lively Wallpaper, where the widgets take it from. Install Lively first." }
    Copy-Item $f.FullName $p
  }
  & "$net\csc.exe" /nologo /target:winexe /platform:x64 /optimize /codepage:65001 "/out:$p\theme-widgets.exe" /r:System.Web.Extensions.dll /r:System.Drawing.dll /r:System.Windows.Forms.dll "/r:$p\Microsoft.Web.WebView2.Core.dll" "/r:$p\Microsoft.Web.WebView2.WinForms.dll" "$p\theme-widgets.cs" "$p\bar\bar.cs" "$p\tray.cs" "$p\ring.cs"
  if ($LASTEXITCODE) { throw 'the build of theme-widgets.exe failed' }; '  built: widgets\theme-widgets.exe'
}
# One value in one section; what is not there yet is added at its top. A list may run over several lines.
function Put-Value($section, $key, $value) {
  $m = [regex]::Match($script:t, "(?ms)^\[$section\]\r?\n(.*?)(?=^\[|\z)"); if (-not $m.Success) { $script:t = ($script:t.TrimEnd() + "`n`n[$section]`n$key = $value`n").TrimStart(); return }
  $body = $m.Groups[1].Value; $line = "(?m)^$key = (\[[^\]]*\]|[^\r\n]*)"
  $body = if ($body -match $line) { [regex]::Replace($body, $line, { "$key = $value" }) } else { "$key = $value`n" + $body }
  $script:t = $script:t.Substring(0, $m.Groups[1].Index) + $body + $script:t.Substring($m.Groups[1].Index + $m.Groups[1].Length)
}
function Set-Dock($file) {
  $script:t = if (Test-Path $file) { Get-Text $file } else { '' }
  Put-Value general replace_taskbar 'true'; Put-Value general updates 'false'
  Put-Value bar order '["show-desktop", "apps", "tray", "pill", "status"]'; Put-Value bar edge '"bottom"'; Put-Value bar hide '"covered"'; Put-Value bar reserve_space 'false'; Put-Value bar all_screens 'true'; Put-Value bar floating_panels 'true'
  if ($script:t -notmatch 'app:theme-button:1') { $pins = [regex]::Match($script:t, '(?m)^tray_pins = \[([^\]]*)\]').Groups[1].Value.Trim().TrimEnd(','); Put-Value bar tray_pins "[$(@('"app:theme-button:1"', $pins | Where-Object { $_ }) -join ', ')]" }
  Put-Value alerts in_pill 'true'; Put-Value alerts island 'true' # they come up in an island at the top, in place of the window of Windows
  Put-Value look accent '"#a78bfa"'; Put-Value look font "`"$(if (Test-Path "$State\icon-font.txt") { @(Get-Content "$State\icon-font.txt")[0] } else { 'Cascadia Code' })`""; # the one chosen in the chooser
  Put-Value look theme '"auto"'; Put-Value look glass '"live"'; Put-Value look tint '0.75'
  Put-Value look bar_dark '"#1e2347"'; Put-Value look bar_light '"#f3f5fd"'; if ($script:t -notmatch '(?m)^bar_colour = "#') { Put-Value look bar_opacity '0' }; Put-Value look bar_follow 'true'; Put-Value home calendar_apart 'true'; Put-Value look bar_shadow 'false'; Put-Value look lively 'true'
  New-Item -ItemType Directory -Force (Split-Path $file) | Out-Null; Put $file $script:t
}

if ($Settings) { $ran = Test-Dock; Stop-Dock; try { Set-Dock $cfg } finally { if ($ran) { Start-Dock } }; '  settings of the dock written'; return }
if ($Remove) {
  Stop-Dock; Remove-Item $Exe, $DockLink -Force -ErrorAction SilentlyContinue
  $d = Split-Path $Exe; if ((Test-Path $d) -and -not (Get-ChildItem $d -Force)) { Remove-Item $d }
  if (Test-Path $DockData) { "  the dock is gone. Its settings and what lay on its shelf are still in $DockData" } else { '  the dock is gone' }; return
}
Build-Dock; Build-Widgets
if ($BuildOnly) { return }
Stop-Dock; New-Item -ItemType Directory -Force (Split-Path $Exe) | Out-Null; Copy-Item $made $Exe -Force; Set-Dock $cfg
if (-not (Test-Path $DockLink)) { $s = (New-Object -ComObject WScript.Shell).CreateShortcut($DockLink); $s.TargetPath = $Exe; $s.Save() }
Start-Dock; '  the dock is in place'
