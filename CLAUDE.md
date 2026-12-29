# AnhVH-Win11-Theme: guide for Claude Code

A Windows 11 theme: Seelen UI (bar, dock, widget) + Lively Wallpaper (moving wallpapers). It runs in place from this folder. README.md (English) and README.vi.md (Vietnamese) are the guides for people: change both together. Answer in the user's language (most write Vietnamese; the interface is Vietnamese).

## Installing for the user

1. **Look first.** This changes nothing:
   `powershell.exe -NoProfile -ExecutionPolicy Bypass -File install.ps1 -Check`
2. **Is the folder where it can stay?** Not in Downloads or Temp: the task and the dock button point here. If it is, propose another place before installing.
3. **Missing Seelen UI or Lively?** Ask before installing software. On a yes add `-InstallApps` (winget; accepts the licence terms of both). Lively must be the winget/GitHub build, not the one of the Microsoft Store.
4. **Both have to be opened once** and their first steps finished by the user. `install.ps1` stops with a message when Seelen has no settings yet: ask the user to finish, then run the same command again.
5. **Ask for what you do not know, in one go:** town for the weather (default Hà Nội), wallpaper (default Descent), moving or still, dark or light. Offer `-Icons` and `-LockScreen`, but use them only on a yes: they rearrange the desktop icons and change the lock screen.
6. **Say that Seelen UI will close and open again**, then install, for example:
   `powershell.exe -NoProfile -ExecutionPolicy Bypass -File install.ps1 -City "Đà Nẵng" -Wallpaper Convolution -Kind moving -Mode dark`
   It takes about a minute, more with `-InstallApps`: allow 10 minutes.
7. **Check:** `install.ps1 -Check` again, the last lines of `state\switch.log`, and ask the user whether bar, dock and wallpaper are there on every screen. Say what you could not see yourself.

### Where to run the commands

- Claude Code in a normal terminal: run them yourself.
- Claude Code inside the Claude desktop app (Code tab): commands of the Bash/PowerShell tools may see a private copy of the registry (HKCU) and of new folders in `%APPDATA%`/`%LOCALAPPDATA%`, so changes would not reach Windows. Run everything except `-Check` in the app's Terminal panel (`run_in_terminal`, if you have it), or give the user the command to paste into PowerShell.
- Use `powershell.exe` (5.1), not `pwsh`: Appx and WinRT calls need it. No administrator rights.

`install.ps1` can be run again at any time: it updates, and keeps the first backup in `state\backup`.

## Everyday requests

| Request | Command (each after `powershell.exe -NoProfile -ExecutionPolicy Bypass -File`) |
|---|---|
| Another wallpaper | `tools\switch.ps1 -Set Fourier -Kind moving` (`still` frees graphics memory) |
| Dark / light | `tools\switch.ps1 -Mode dark` |
| A screen has no wallpaper | `tools\switch.ps1 -Mode check` |
| Dock or bar gone | `tools\reopen-seelen.ps1` |
| Effects off for a game / on again | `tools\effects.ps1 -Off` / `-On` (without either: says how things stand) |
| Hide / show the desktop icons | run `tools\chooser\theme-chooser.exe --icons off` / `on` |
| Icons behind the dock | `tools\icons.ps1` (`-Check` looks, `-Undo` goes back) |
| Research panel empty, or a study to add | see `docs\research-panel.md` |
| Weather elsewhere | `install.ps1 -City "Huế"` |
| By the clock | `"byClock": true` in `config.json`, then `install.ps1` |
| Remove all | `uninstall.ps1`; tell the user first that later changes to Seelen's settings go back too |

Names of the sets are the folders in `wallpapers\moving` without ` dark` / ` light`.

## Rules

- Do not delete `state\` while the theme is installed: `uninstall.ps1` needs the backup in it.
- Do not edit files under `%APPDATA%\com.seelen.seelen-ui` by hand: change `seelen\` here and deploy.
- Do not turn off Defender or add exclusions. If a program is blocked, say so; its source is in `tools\`.
- Do not end programs other than `theme-button`, `theme-panel`, `theme-chooser`. Seelen is closed by `slu quit` (`Stop-Seelen` in `tools\common.ps1`).
- Before changing the look, keep both dark and light in mind.

## How it works

- `tools\common.ps1`: paths and helpers of all scripts. `config.json`: the user's choices. `state\` (not in git): backup, `wallpaper.txt` (set, kind), logs.
- `tools\theme.ps1`: `-Mode` copies colours and CSS, which Seelen takes up at once. `-Setup` also deploys plugins, widget, `toolbar.yml`, dock buttons and settings, and restarts Seelen, since it reads those only at start. It fills in `__CHOOSER__` (plugin descent-wall) and the `const town` line (widget).
- `tools\switch.ps1`: Windows wallpaper, taskbar colour, theme colours, then Lively (`setwp` per screen; `closewp` for still ones). Without parameters it is what the scheduled task runs.
- `tools\build.ps1`: builds the three C# programs with the compiler of Windows (C# 5: no `?.`, no `$""`). `theme-panel.exe` (sources in `tools\panel`) writes the data of the panels to `%APPDATA%\com.seelen.seelen-ui\data\descent-claude`: `sessions.json`, `research.json` (`research.cs`), `notes.json` (`notes.cs`, reads Sticky Notes only) and, while such a panel is open, `top.json` (`top.cs`). `watch.cs` reopens Seelen when a dock is missing after sleep and calls `switch.ps1 -Mode check -NewScreen` when the screens change.
- `tools\screens.ps1`: finds the screens without a wallpaper by where the players of Lively lie (its names for screens differ from those of Windows), and draws a still of the same layout for each screen with Edge (`state\per-screen`).
- `seelen\widgets\descent-top` is one source for four widgets (cpu, ram, gpu, vram); `theme.ps1` fills in `__KIND__`.

### Trying changes safely

`tools\theme.ps1 -Setup -Target <folder>` works on a copy of `%APPDATA%\com.seelen.seelen-ui` and starts or stops nothing; `-Remove -Target <folder>` undoes it there.

### Pitfalls

- Themes sit in a CSS layer below Seelen's own rules: use `!important`.
- Plugin code runs in a sandbox: no `measureText().width`; scope names such as `date` clash; `isDarkMode` follows the colour of the apps, not of the theme (look at `themeTokens.foregroundColor`); in YAML use `|-` blocks for code, and no `: ` in plain text: Seelen drops a plugin it cannot parse, also from the dock.
- `.ps1` files keep their UTF-8 BOM; without it Windows PowerShell 5.1 garbles Vietnamese.

### Wallpapers

Scenes are pure functions of time in `wallpapers\src\scenes.js` (listed in `SCENES`; names in `build.js`). `node wallpapers\src\build.js` rewrites `wallpapers\moving\*\index.html`; it makes no pictures. `index.html?t=12` shows the still at second 12. A set shows in the chooser only with all of: `moving\<Name> dark` and `light` (each `index.html`, `thumbnail.jpg` 640×360) and `still\<Name> dark.jpg` and `light.jpg` (3840×2160); its Vietnamese name goes into `Says` in `tools\chooser\chooser.cs`. The desktop icons cover the left fifth and the widget the top right: keep the subject between them. The panels are 480 points wide; that figure stands in `toolbar.css`, `descent-tray\index.js` and, with the margin (488), in the scene `convolution`: change them together.
