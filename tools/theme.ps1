# Puts the Descent theme for Seelen UI in place.
#   theme.ps1 [-Mode dark|light]   copies the colours and styles (default: what Windows has now); Seelen takes them up at once
#   theme.ps1 -Setup               also the plugins, the widget, the bar, the dock and the settings (Seelen UI starts anew)
#   theme.ps1 -Remove              takes all of it away and puts back the settings kept in state\backup (Seelen UI starts anew)
#   -Target <folder>               works on a copy of Seelen's data folder instead, and starts and stops nothing: for trying it out
param([ValidateSet('auto','light','dark')][string]$Mode = 'auto', [switch]$Setup, [switch]$Remove, [string]$Target)
$ErrorActionPreference = 'Stop'; . "$PSScriptRoot\common.ps1"
$src = "$Root\seelen"; $live = -not $Target
$app = if ($live) { "$env:APPDATA\com.seelen.seelen-ui" } else { $Target }
$backup = if ($live) { "$State\backup" } else { "$Target\_backup" }
if (-not (Test-Path $app)) { throw "no data folder of Seelen UI at $app. Start Seelen UI once, then run this again." }
$bar = 'data\seelen-fancy-toolbar\state.yml'; $weg = "$app\data\seelen-weg\state.yml"
$Tops = 'cpu', 'ram', 'gpu', 'vram'
function Copy-To($from, $to) { New-Item -ItemType Directory -Force (Split-Path $to) | Out-Null; Copy-Item $from $to -Force }

if ($Remove) {
  $ran = $live -and (Test-Seelen); if ($live) { Stop-Seelen }
  foreach ($f in 'settings.json', $bar) { if (Test-Path "$backup\$f") { Copy-To "$backup\$f" "$app\$f" } elseif ($f -eq $bar -and (Test-Path "$app\$f") -and (Get-Text "$app\$f") -match '@descent/') { Remove-Item "$app\$f" } }
  # The dock's list is the user's own: take out only the buttons that -Setup added.
  if (Test-Path $weg) { Put $weg ([regex]::Replace((Get-Text $weg), "(?m)^- type: Plugin\r?\n  id: \S+\r?\n  plugin: '?`"?@descent/(more|clock|wall)'?`"?\r?\n", '')) }
  foreach ($d in @("$app\themes\descent", "$app\widgets\descent-tray", "$app\data\descent-claude") + @($Tops | ForEach-Object { "$app\widgets\descent-top-$_" }) + @(Get-ChildItem "$src\plugins" -Directory | ForEach-Object { "$app\plugins\$($_.Name)" })) { if (Test-Path $d) { Remove-Item $d -Recurse -Force } }
  if ($ran) { Start-Seelen }
  'The Descent theme is gone; the settings from before are back.'; return
}

if ($Mode -eq 'auto') { $Mode = Get-Now }
if ($Setup -and $live) { Stop-Seelen }
if ($Setup) {
  # Once only: a second -Setup must not keep its own work as "before".
  if (-not (Test-Path $backup)) { foreach ($f in 'settings.json', $bar, 'data\seelen-weg\state.yml') { if (Test-Path "$app\$f") { Copy-To "$app\$f" "$backup\$f" } } }
}
$t = "$app\themes\descent"; New-Item -ItemType Directory -Force "$t\styles", "$t\shared" | Out-Null
Copy-Item "$src\theme\styles\*.css" "$t\styles" -Force
Put "$t\shared\index.css" ((Get-Text "$src\theme\shared\$Mode.css") + (Get-Text "$src\theme\shared\base.css"))
# Last, since it is the file Seelen reads the others from.
Put "$t\metadata.yml" (Get-Text "$src\theme\metadata.yml")

if ($Setup) {
  foreach ($kind in 'plugins', 'widgets') { foreach ($p in Get-ChildItem "$src\$kind" -Directory | Where-Object Name -ne 'descent-top') {
    New-Item -ItemType Directory -Force "$app\$kind\$($p.Name)" | Out-Null
    Copy-Item "$($p.FullName)\*" "$app\$kind\$($p.Name)" -Force
  } }
  # One source, four panels: what uses most of the processor, memory, graphics card and its memory.
  foreach ($k in $Tops) {
    $to = "$app\widgets\descent-top-$k"; New-Item -ItemType Directory -Force $to | Out-Null
    Copy-Item "$src\widgets\descent-top\index.*" $to -Force
    Put "$to\metadata.yml" (Get-Text "$src\widgets\descent-top\metadata.yml").Replace('__KIND__', $k)
  }
  # What differs from one computer to the next: where the chooser is, and the town of the weather.
  $f = "$app\plugins\descent-wall\metadata.yml"; Put $f (Get-Text $f).Replace('__CHOOSER__', "$PSScriptRoot\chooser\theme-chooser.exe".Replace('\', '\\'))
  $town = (Get-Config).town; $c = [Globalization.CultureInfo]::InvariantCulture
  $line = 'const town = { name: ' + (ConvertTo-Json ([string]$town.name)) + ', lat: ' + ([double]$town.lat).ToString($c) + ', lon: ' + ([double]$town.lon).ToString($c) + ' };'
  $f = "$app\widgets\descent-tray\index.js"; Put $f ([regex]::Replace((Get-Text $f), '(?m)^const town = .*?;\r?$', { param($m) $line }))
  Copy-To "$src\toolbar.yml" "$app\$bar"

  # The dock's own list stays as the user has it; three buttons are added on the right where they are missing: more, wallpapers, clock.
  if (Test-Path $weg) {
    $w = (Get-Text $weg).Replace("`r`n", "`n").TrimEnd() + "`n"
    function Item($n, $name) { "- type: Plugin`n  id: 7d0c5b52-3f0e-4a55-9f0b-d35ce470000$n`n  plugin: '@descent/$name'`n" }
    if ($w -notmatch '(?m)^right:') { $w += "right:`n" }
    $w = [regex]::Replace($w, '(?m)^right:[ \t]*\[\][ \t]*$', 'right:')
    if ($w -notmatch '@descent/more') { $w = [regex]::Replace($w, '(?m)^right:[ \t]*\n', { param($m) "right:`n" + (Item 1 'more') }) }
    $new = ''; if ($w -notmatch '@descent/wall') { $new += Item 3 'wall' }; if ($w -notmatch '@descent/clock') { $new += Item 2 'clock' }
    if ($new) { $w = [regex]::Replace($w, '(?m)^right:[ \t]*\n(?:(?:- |  ).*\n)*', { param($m) $m.Value + $new }) }
    Put $weg $w
  } else { 'The dock has no list yet: open Seelen UI once and run install.ps1 again for the buttons on it.' }

  $s = if (Test-Path "$app\settings.json") { Get-Text "$app\settings.json" | ConvertFrom-Json } else { [pscustomobject]@{} }
  function Set-In($o, $values) { foreach ($k in $values.Keys) { $o | Add-Member -Force -NotePropertyName $k -NotePropertyValue $values[$k] } }
  if (-not $s.byWidget) { Set-In $s @{ byWidget = [pscustomobject]@{} } }
  function Set-Widget($id, $values) { if (-not $s.byWidget.$id) { Set-In $s.byWidget @{ $id = [pscustomobject]@{} } }; Set-In $s.byWidget.$id $values }
  $themes = @(@($s.activeThemes) | Where-Object { $_ -and $_ -ne '@descent/theme' }); if (-not $themes) { $themes = @('@default/theme') }
  Set-In $s @{ activeThemes = @($themes + '@descent/theme'); dateFormat = 'ddd DD/MM  HH:mm' }
  # padding 21: high enough for the two rows of the right island, see toolbar.css.
  # Windows may use the whole screen: bar and dock give way. The mouse at the bottom edge brings the dock back.
  Set-Widget '@seelen/fancy-toolbar' @{ enabled = $true; margin = 6; padding = 21; itemSize = 16; hideMode = 'OnOverlap'; delayToHide = 250; delayToShow = 2000 }
  Set-Widget '@seelen/weg' @{ enabled = $true; hideMode = 'OnOverlap'; margin = 8; size = 34; padding = 7; spaceBetweenItems = 6; revealOnAttention = 'Never' }
  # Lively and Windows draw the wallpaper. The one of Seelen would only run unseen below it.
  Set-Widget '@seelen/wallpaper-manager' @{ enabled = $false }
  Set-Widget '@descent/tray' @{ enabled = $true }
  foreach ($k in $Tops) { Set-Widget "@descent/top-$k" @{ enabled = $true } }
  Put "$app\settings.json" ($s | ConvertTo-Json -Depth 30)
  if ($live) { Start-Seelen }
}
"Descent for Seelen UI: $Mode"
