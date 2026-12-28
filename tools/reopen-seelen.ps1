# Opens Seelen UI anew, as when the dock is missing on a screen after sleep. theme-panel.exe calls it by itself; it may be run by hand too.
param([string]$Why = 'by hand')
. "$PSScriptRoot\common.ps1"
$log = "$State\reopen.log"; New-Item -ItemType Directory -Force $State | Out-Null
if ((Test-Path $log) -and (Get-Item $log).Length -gt 50KB) { Remove-Item $log }
"{0:yyyy-MM-dd HH:mm:ss}  {1}" -f (Get-Date), $Why | Out-File $log -Append -Encoding utf8
Stop-Seelen; Start-Seelen
# Windows brings an old layout of the desktop icons back when Seelen starts.
if (Test-Path "$State\icons.on") { Start-Sleep 12; & "$PSScriptRoot\icons.ps1" -IfNeeded | Out-Null }
