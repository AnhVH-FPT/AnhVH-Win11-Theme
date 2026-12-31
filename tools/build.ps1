# Makes the four small programs in ..\programs (dock.ps1 makes the dock and theme-widgets.exe) with the C# compiler that comes with Windows. They must not be running (install.ps1 sees to that).
$ErrorActionPreference = 'Stop'; $programs = "$(Split-Path $PSScriptRoot)\programs"
$net = "$env:SystemRoot\Microsoft.NET\Framework64\v4.0.30319"
if (-not (Test-Path "$net\csc.exe")) { throw ".NET Framework 4.8 compiler not found: $net\csc.exe" }
function Make($out, [string[]]$more) {
  & "$net\csc.exe" /nologo /target:winexe /optimize /codepage:65001 "/out:$programs\$out" @more
  if ($LASTEXITCODE) { throw "the build of $out failed" }; "built: programs\$out"
}
Make 'button\theme-button.exe' '/r:System.Windows.Forms.dll', '/r:System.Drawing.dll', "$programs\button\theme-button.cs"
Make 'panel\theme-panel.exe' '/r:System.Web.Extensions.dll', '/r:System.Drawing.dll', "/r:$net\WPF\UIAutomationClient.dll", "/r:$net\WPF\UIAutomationTypes.dll", "/r:$net\WPF\WindowsBase.dll", "$programs\panel\theme-panel.cs", "$programs\panel\watch.cs", "$programs\panel\top.cs", "$programs\panel\notes.cs", "$programs\panel\research.cs", "$programs\panel\running.cs"
Make 'lively\open-lively.exe' '/platform:x64', "$programs\lively\open-lively.cs"
Make 'chooser\theme-chooser.exe' "/win32icon:$programs\chooser\chooser.ico", "/lib:$net\WPF", '/r:PresentationFramework.dll', '/r:PresentationCore.dll', '/r:WindowsBase.dll', '/r:System.Xaml.dll', '/r:System.Windows.Forms.dll', '/r:System.Drawing.dll', "$programs\chooser\chooser.cs", "$programs\chooser\desk-icons.cs", "$programs\chooser\list-font.cs", "$programs\chooser\dock-colour.cs"
