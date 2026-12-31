# The dock of this theme

This folder is the source of `anhvh-theme.exe`. It is made from [Smooth](https://github.com/SmoothShell/Smooth) **0.6.0** by the Smooth contributors and was changed for this theme on 31 December 2026. It is free software under the **GNU General Public License, version 3** ([LICENSE](LICENSE)), as the original is. This is not a version of the Smooth project: please do not report its faults there. The README of the original is [README.smooth.md](README.smooth.md).

What was changed (also in [changes.patch](changes.patch)):

| Where | What |
|---|---|
| Name | "AnhVH Theme": program `anhvh-theme.exe`, data folder `%LOCALAPPDATA%\AnhVH Theme`, its own icon |
| `config.toml`, `[look]` `bar_dark`, `bar_light` | A colour (`#rrggbb`) for the dock in dark and light mode. Empty: glass, as in the original. What is behind the colour is not blurred, which spares the graphics card |
| `config.toml`, `[look]` `bar_opacity` | How solid that colour is over the wallpaper, 0.0 to 1.0. While a window lies behind the dock it is at least 0.95, so that letters do not shine through |
| `config.toml`, `[look]` `bar_shadow` | `false`: no shadow under the dock. Panels and menus keep theirs |
| `config.toml`, `[alerts]` `island` | `true` (with `in_pill = true`): notifications get an island of their own at the edge across from the dock, a drop that opens and closes again, instead of a place in the pill. The window Windows shows them in is moved out of sight meanwhile. It stays visible, at the top in the middle, for alarms, reminders and calls, and when a notification cannot be read (`crates/platform/src/banner.rs`) |
| `config.toml`, `[look]` `bar_follow` | `true`: the dock looks which colour lies behind it, a window or the wallpaper, and its letters turn dark or light to match; that colour takes the place of `bar_dark` and `bar_light`. Over a window what is behind is blurred. With `bar_opacity = 0` the dock is clear (`crates/platform/src/behind.rs`) |
| `config.toml`, `[look]` `bar_colour` | With `bar_follow`: a colour (`#rrggbb`) of one's own in place of the one behind the dock, as solid as `bar_opacity` says. The letters suit what is seen of both. `anhvh-theme.exe --dock-colour clear`, or `--dock-colour "#1e2347" 60`, sets both at once, or in the settings while the dock does not run |
| `config.toml`, `[look]` `icon_edge` | With `bar_follow`: `true` draws a thin line round every icon of the dock, light on dark ground and dark on light, so that none gets lost. `anhvh-theme.exe --icon-edge on` or `off` changes it at once. The quieter letters of the dock are stronger too |
| `bar_follow`, mended | The dock no longer stays solid when it starts over a window, and while it is out over a program it looks at the colour behind it every 0.7 seconds, so that letters follow another page or a film |
| `crates/core/src/lang/vi.txt` | Vietnamese words corrected |
| `--render`, `theme=` | Draws the dock and its panels as this theme has them, with made-up data, for the pictures in the README (`crates/shell/src/render.rs`) |
| `views/home.rs`, `views/quick.rs` | Buttons for the timer and tiles of the quick settings fit their words in a wider font |
| `config.toml`, `[home]` `calendar_apart` | `true`: the clock opens a calendar with the whole month, and the home panel goes without one |
| `anhvh-theme.exe --font NAME` | Changes the font of the dock at once, or in its settings while it does not run |
| `crates/shell/src/views/bar.rs` | The middle island is as high as the others |
| `config.toml`, `[look]` `lively` | `true`: the islands of the dock change size, and notifications come and go, in motion even while "Animation effects" is off in Windows. All else keeps to Windows |
| Music in the pill | Buttons for previous, play or pause, and next; the title takes less room |
| The list of notifications (`notify.rs`) | Read straight from the list Windows keeps. Asking Windows took one to two seconds and made it write its whole list anew, which looked like news and was asked about again, without end |
| Updates | Off, and no longer in the settings: the dock is updated with the theme |
| `vendor/windows-link`, `crates/platform/src/sqlite.rs` | The functions of Windows come from the ready-made import libraries of Microsoft (`windows_x86_64_gnu`), and `winsqlite3.dll` is looked up at run time, so that Rust alone builds the program |

Left out of the copy, since the program does not need them: `film/`, `docs/images/`, `.github/`.
