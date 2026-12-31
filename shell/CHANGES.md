# The dock of this theme

This folder is the source of `anhvh-theme.exe`. It is made from [Smooth](https://github.com/SmoothShell/Smooth) **0.6.0** by the Smooth contributors and was changed for this theme on 31 December 2026. It is free software under the **GNU General Public License, version 3** ([LICENSE](LICENSE)), as the original is. This is not a version of the Smooth project: please do not report its faults there. The README of the original is [README.smooth.md](README.smooth.md).

What was changed (also in [changes.patch](changes.patch)):

| Where | What |
|---|---|
| Name | "AnhVH Theme": program `anhvh-theme.exe`, data folder `%LOCALAPPDATA%\AnhVH Theme`, its own icon |
| `config.toml`, `[look]` `bar_dark`, `bar_light` | A colour (`#rrggbb`) for the dock in dark and light mode. Empty: glass, as in the original. What is behind the colour is not blurred, which spares the graphics card |
| `config.toml`, `[look]` `bar_opacity` | How solid that colour is, 0.3 to 1.0 |
| `config.toml`, `[look]` `bar_shadow` | `false`: no shadow under the dock. Panels and menus keep theirs |
| Updates | Off, and no longer in the settings: the dock is updated with the theme |
| `vendor/windows-link`, `crates/platform/src/sqlite.rs` | The functions of Windows come from the ready-made import libraries of Microsoft (`windows_x86_64_gnu`), and `winsqlite3.dll` is looked up at run time, so that Rust alone builds the program |

Left out of the copy, since the program does not need them: `film/`, `docs/images/`, `.github/`.
