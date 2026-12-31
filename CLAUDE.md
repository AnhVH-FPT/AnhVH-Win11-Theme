# AnhVH-Win11-Theme: guide for Claude Code

A Windows 11 theme of its own: a dock that takes the place of the taskbar (`shell\`, Rust, made from Smooth 0.6.0), a bar at the top and panels on the desktop (`widgets\`, C# with WebView2 pages), and Lively Wallpaper for moving wallpapers. All but the dock runs in place from this folder. README.md (English) and README.vi.md (Vietnamese) are the guides for people: change both together. Answer in the user's language (most write Vietnamese; the interface is Vietnamese).

## Installing for the user

1. **Look first.** This changes nothing:
   `powershell.exe -NoProfile -ExecutionPolicy Bypass -File install.ps1 -Check`
2. **Is the folder where it can stay?** Not in Downloads or Temp: the task and the programs point here. If it is, propose another place before installing.
3. **Lively missing?** Ask before installing software. On a yes add `-InstallApps` (winget; accepts its licence terms). It must be the winget/GitHub build, not the one of the Microsoft Store. The user opens it once and finishes its first steps.
4. **Rust missing?** The dock is built here. Say that `-GetRust` downloads some 145 MB from static.rust-lang.org into `state\rust` and installs nothing in Windows; add it on a yes. **Another dock** (Seelen UI, Smooth) must be closed by the user and must not start with Windows.
5. **Ask for what you do not know, in one go:** town for the weather (default Hà Nội), wallpaper (default Descent), moving or still, dark or light. Offer `-Icons` and `-LockScreen`, but use them only on a yes: they rearrange the desktop icons and change the lock screen.
6. **Say that the dock will take the place of the taskbar**, then install, for example:
   `powershell.exe -NoProfile -ExecutionPolicy Bypass -File install.ps1 -GetRust -City "Đà Nẵng" -Wallpaper Convolution -Kind moving -Mode dark`
   The first time takes some minutes (download, build): allow 15.
7. **Check:** `install.ps1 -Check` again, the last lines of `state\switch.log`, and ask the user whether bar, dock and wallpaper are there on every screen. Say what you could not see yourself.

### Where to run the commands

- Claude Code in a normal terminal: run them yourself.
- Claude Code inside the Claude desktop app (Code tab): commands of the Bash/PowerShell tools may see a private copy of the registry (HKCU) and of new folders in `%APPDATA%`/`%LOCALAPPDATA%`, so changes would not reach Windows. Run everything except `-Check` in the app's Terminal panel (`run_in_terminal`, if you have it), or give the user the command to paste into PowerShell.
- Use `powershell.exe` (5.1), not `pwsh`: WinRT calls need it. No administrator rights.

`install.ps1` can be run again at any time: it updates, and keeps what was there before in `state\windows-before.json`.

## Everyday requests

| Request | Command (each after `powershell.exe -NoProfile -ExecutionPolicy Bypass -File`) |
|---|---|
| Another wallpaper | `tools\switch.ps1 -Set Fourier -Kind moving` (`still` frees graphics memory) |
| Dark / light | `tools\switch.ps1 -Mode dark` |
| A screen has no wallpaper | `tools\switch.ps1 -Mode check` |
| Bar or panels gone | `tools\switch.ps1` (log: `state\widgets.log`) |
| Windows as it comes / the theme again | `tools\look.ps1 windows` / `theme` |
| Settings of the dock as the theme wants them | `tools\dock.ps1 -Settings` |
| Effects off for a game / on again | `tools\effects.ps1 -Off` / `-On` (without either: says how things stand) |
| Hide / show the desktop icons | run `programs\chooser\theme-chooser.exe --icons off` / `on` |
| Font of icons, File Explorer, panels and dock | `tools\icon-font.ps1 -Font "Cascadia Code" -Size 9 -Files 11` (`-Undo` goes back); one font for all, two sizes (icons, File Explorer); also in the chooser. The panels read `state\icon-font.txt`, the dock is told with `anhvh-theme.exe --font NAME` |
| Colour of the dock, line round its icons | `& "$env:LOCALAPPDATA\Programs\AnhVH Theme\anhvh-theme.exe" --dock-colour clear` or `--dock-colour "#1e2347" 60` (percent), `--icon-edge on` / `off`; at once, also in the chooser. A direct command, not after `-File` |
| Icons behind the dock | `tools\icons.ps1` (`-Check` looks, `-Undo` goes back) |
| Research panel empty, or a study to add | see `docs\research-panel.md` |
| Weather elsewhere | `install.ps1 -City "Huế"` |
| By the clock | `"byClock": true` in `config.json`, then `install.ps1` |
| Remove all | `uninstall.ps1`; the data folder of the dock stays (`%LOCALAPPDATA%\AnhVH Theme`: settings, files on its shelf) |

Names of the sets are the folders in `wallpapers\moving` without ` dark` / ` light`.

## Rules

- Do not delete `state\` while the theme is installed: `uninstall.ps1` needs the backup in it.
- The dock reads `%LOCALAPPDATA%\AnhVH Theme\config.toml` only when it starts, and writes it itself: change it while the dock is closed (`Stop-Dock`, `Start-Dock` in `tools\common.ps1`).
- `shell\` is GPL-3 (made from Smooth), the rest MIT: do not copy code from `shell\` into the rest. List changes to it in `shell\CHANGES.md`.
- Do not turn off Defender or add exclusions. If a program is blocked, say so; its source is here.
- Do not end programs other than `theme-button`, `theme-panel`, `theme-chooser`, `theme-widgets`. The dock is closed with `anhvh-theme.exe --quit`, never by force: it gives the taskbar of Windows back. Do not use its `--uninstall`.
- Before changing the look, keep both dark and light in mind.

## How it works

- `tools\` has the scripts only, `programs\` the C# programs they start, `widgets\` the bar (`bar\`), the panels (`desktop\`) and their colours. `tools\common.ps1`: paths and helpers of all scripts. `config.json`: the user's choices. `state\` (not in git): backup, `wallpaper.txt` (set, kind), logs.
- `tools\dock.ps1`: builds `anhvh-theme.exe` (`cargo`, target in `state\dock-build`; adds icon and manifest where no resource compiler is there) and `widgets\theme-widgets.exe`, copies the dock to `%LOCALAPPDATA%\Programs\AnhVH Theme`, writes its settings.
- `widgets\theme-widgets.exe`: two transparent windows per screen, `bar.html` (`bar\bar.js`, `bar\bar.cs`) and `desktop.html` (`desktop\index.js` with `desktop\extra.js`; `host.js` answers what the page asks). Both lie on the desktop: `watch.cs` keeps every window whose title begins with "AnhVH Theme: widgets" right above it; only while a panel of the bar is open is the bar in front. `ring.cs` turns the ring of a session at work in a small window of its own (turned by the page it costs a third of a core; as a child window it would not show). `tray.cs` repairs the layer of the tray. It fills in the `const town` line and ends by itself when the dock is gone.
- `tools\switch.ps1`: Windows wallpaper, taskbar colour (dock and panels follow it), then Lively (`setwp` per screen; `closewp` for still ones). Without parameters it is what the scheduled task runs: it starts the dock first, then Lively.
- `programs\lively\open-lively.exe` (`Start-Lively` in `common.ps1`): opens Lively with `WEBVIEW2_ADDITIONAL_BROWSER_ARGUMENTS=--force_low_power_gpu`, so that moving wallpapers use the graphics card inside the processor. Always open Lively this way. It writes its own `Run` entry anew at every start, so `install.ps1` switches that off (`StartupApproved`) and the task opens it.
- `tools\look.ps1`: the theme or plain Windows; `state\plain.txt` keeps what to bring back, and the task starts nothing while it is there.
- `tools\build.ps1`: builds the four C# programs in `programs\` with the compiler of Windows (C# 5: no `?.`, no `$""`). `theme-panel.exe` (sources in `programs\panel`) writes the data of the panels to `state\figures`: `machine.json` (figures of the machine), `sessions.json`, `research.json` (`research.cs`; `running.cs` finds the code of a project that runs), `notes.json` (`notes.cs`, reads Sticky Notes only) and, while such a panel is open, `top.json` (`top.cs`). `watch.cs` keeps the panels right above the desktop and calls `switch.ps1 -Mode check -NewScreen` when the screens change.
- `tools\screens.ps1`: finds the screens without a wallpaper by where the players of Lively lie (its names for screens differ from those of Windows), and draws a still of the same layout for each screen with Edge (`state\per-screen`).

### Trying changes safely

`tools\dock.ps1 -BuildOnly` builds without touching what runs. With the variable `SMOOTH_HOME` set to a folder the dock keeps its data there. Tests of the dock: `cargo test` in `shell\`.

### Pictures for the README

Never from a real desktop: names of projects, notes and sessions would be public. The dock draws itself with made-up data: `anhvh-theme.exe --render bar out.png vi scale=2 accent=#a78bfa theme=programs\button\palette.png wall=strip.png` (also `notice`, `calendar`, `quick`; `light`, `colour=#4c3a9e,0.6`, `edge=off`; `wall` is what lies behind it). Bar and panels are plain pages: open them in a browser with a made-up `window.__TAURI_INTERNALS__` in place of `host.js`.

### Words on the screen

Vietnamese, sentence case: labels, headings, buttons and statuses that stand alone begin with a capital (`cap()` in `desktop\index.js`); what goes on after " · " or a number does not. GPU, VRAM, CPU, RAM in capitals. Words of the dock: `shell\crates\core\src\lang\vi.txt`.

### Pitfalls

- Rust alone has to build the dock: no crate may use `raw-dylib`, which needs an assembler. `shell\vendor\windows-link` sees to that; keep it when updating the crates of Windows.
- Notifications: the dock shows them in its island (`[alerts] island`) and moves the window of Windows away (`shell\crates\platform\src\banner.rs`); Windows puts that window back into its corner when it closes. An island that never comes: is the dock allowed to read notifications (Settings, Privacy, Notifications)? Then the window of Windows shows at the top instead.
- The window class of the dock is still `SmoothShell`; `theme-widgets.exe` looks for it.
- Tray icons go to the first window called `Shell_TrayWnd`, which has to be the one of the dock. An icon added while the taskbar of Windows is in front (right after signing in) never reaches the dock, so `theme-button.exe` asks every 4 seconds and adds its icon again.
- `.ps1` files keep their UTF-8 BOM; without it Windows PowerShell 5.1 garbles Vietnamese.

### Wallpapers

Scenes are pure functions of time in `wallpapers\src\scenes.js` (listed in `SCENES`; names in `build.js`). `node wallpapers\src\build.js` rewrites `wallpapers\moving\*\index.html`; it makes no pictures. `index.html?t=12` shows the still at second 12. A set shows in the chooser only with all of: `moving\<Name> dark` and `light` (each `index.html`, `thumbnail.jpg` 640×360) and `still\<Name> dark.jpg` and `light.jpg` (3840×2160); its Vietnamese name goes into `Says` in `programs\chooser\chooser.cs`. The desktop icons cover the left fifth and the widget the top right: keep the subject between them. The panels are 480 points wide; that figure stands in `widgets\bar\bar.css`, `widgets\desktop\index.js` and, with the margin (488), in the scene `convolution`: change them together.
