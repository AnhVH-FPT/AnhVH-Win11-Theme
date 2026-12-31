# The font of the names under the desktop icons and of the lists in File Explorer; the chooser changes the same (..\programs\chooser\list-font.cs).
#   icon-font.ps1                                     only says which one it is
#   icon-font.ps1 -Font "Cascadia Code" -Size 9 -Files 11     the font, the size under the icons and the size in File Explorer (Windows: Segoe UI, 12, 12)
#   icon-font.ps1 -Again     the chosen one once more: the desktop forgets it when Explorer starts anew (switch.ps1 does this after signing in)
#   icon-font.ps1 -Plain     as Windows had it, until -Again
#   icon-font.ps1 -Undo      as Windows had it, for good
param([string]$Font, [ValidateRange(8, 20)][int]$Size, [ValidateRange(8, 20)][int]$Files, [switch]$Undo, [switch]$Plain, [switch]$Again)
$ErrorActionPreference = 'Stop'; $kept = "$(Split-Path $PSScriptRoot)\state\icon-font.txt"; New-Item -ItemType Directory -Force (Split-Path $kept) | Out-Null
Add-Type -Path "$(Split-Path $PSScriptRoot)\programs\chooser\list-font.cs"
if ($Undo -or $Plain) { $ok = [ListFont]::Before($kept, [bool]$Undo) }
elseif ($Again) { $ok = [ListFont]::Again($kept) }
elseif ($Font -or $Size -or $Files) {
  $f = ''; $i = 0; $x = 0; [void][ListFont]::Read($kept, [ref]$f, [ref]$i, [ref]$x)
  if ($Font) { $f = $Font }; if ($Size) { $i = $Size }; if ($Files) { $x = $Files }
  Add-Type -AssemblyName System.Drawing
  if ((New-Object Drawing.Text.InstalledFontCollection).Families.Name -notcontains $f) { throw "the font $f is not installed" }
  $ok = [ListFont]::Choose($kept, $f, $i, $x)
} else { $ok = $true }
$f = ''; $i = 0; $x = 0; $any = [ListFont]::Read($kept, [ref]$f, [ref]$i, [ref]$x)
"$(if ($any) { 'chosen' } else { 'nothing chosen' }): $f, icons $i, File Explorer $x"
if (-not $ok) { throw 'the desktop did not answer' }
