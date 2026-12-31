# AnhVH-Win11-Theme

**English** | [Tiếng Việt](README.vi.md)

A Windows 11 desktop for people who write code and do AI research: a top bar, a dock and desktop panels in a "deep blue glass" style, with **15 animated wallpapers** about AI and computer science. Every wallpaper comes **dark and light**, **moving and as a 4K still**.

It is a theme of its own: its dock takes the place of the taskbar, and no other dock program is needed. [Lively Wallpaper](https://github.com/rocksdanister/lively) moves the wallpapers.

![The desktop with the theme: top bar and panels on the right, the dock below](docs/images/desktop-dark.jpg)

> **The interface is in Vietnamese.** This guide gives the meaning of the words you will see on the screen.

## Contents

- [A tour](#a-tour)
- [What you get](#what-you-get)
- [Before you start](#before-you-start)
- [Install, step by step](#install-step-by-step)
- [Install with Claude Code](#install-with-claude-code)
- [Install options](#install-options)
- [Using it](#using-it)
- [Make it your own](#make-it-your-own)
- [Update, move, uninstall](#update-move-uninstall)
- [Troubleshooting](#troubleshooting)
- [What the installer changes](#what-the-installer-changes)
- [Privacy](#privacy)
- [Folders](#folders)
- [Credits and license](#credits-and-license)

## A tour

All pictures show made-up data.

### The desktop, dark and light

![The theme in its light version](docs/images/desktop-light.jpg)

One press changes the wallpaper, the dock, the bar and the panels together.

### The dock

![The dock over a dark wallpaper, a light wallpaper, a white window, and in two colours of its own](docs/images/dock.jpg)

The dock is clear by default. Its letters turn dark or light by themselves, over a dark wallpaper, a light one or a white window (the first three rows). You can also give it a colour and say how solid that is (the last two). It takes the place of the taskbar and gives way to windows: move the mouse to the bottom edge to see it. Pins that do not fit go behind a **⋯** button.

![Icons with the thin line, and without](docs/images/icon-edge.jpg)

A thin line keeps light icons visible on light ground and dark ones on dark. Above with it, below without: one switch.

### Notifications, calendar, quick settings

![A notification, the calendar and the quick settings](docs/images/islands.jpg)

A notification opens as a small island at the top. The clock opens a whole month, the network and sound icons open the quick settings.

### The bar at the top

![The five programs that use most graphics memory](docs/images/top5.jpg)

Quick buttons, and the figures of the machine. Click GPU, VRAM, CPU or RAM to see the five programs that use most of it.

### The panels

![Bar and panels, dark and light](docs/images/panels.jpg)

Weather, research projects, the newest Claude Code sessions and Sticky Notes. A panel with nothing to show stays hidden.

### The research panel

![The details of a research project beside the panel](docs/images/research.jpg)

While code of a project runs, you see for how long, how far it is, what it is for and what comes out of it. Click the project for its tasks, results and open decisions.

### The customize window

![The window Chỉnh sửa giao diện](docs/images/chooser.jpg)

Wallpaper, dark or light, moving or still, font, colour of the dock, line round the icons, and the way back to plain Windows, in one place.

### The wallpapers

![The 15 wallpapers: dark on the left half, light on the right half](docs/images/wallpapers.jpg)

## What you get

| Part | What it does |
|---|---|
| **Top bar** | At the top right, one row of quick buttons (snip, terminal, Downloads, Task Manager, calculator, network, sound, power) and one row of figures: GPU, VRAM, CPU, RAM, network and disk speed. It lies on the wallpaper like the panels, and windows cover it |
| **Top 5 programs** | Click the GPU, VRAM, CPU or RAM figure to see the five programs that use most of it |
| **Dock** | Show desktop, your programs, the button "Chỉnh sửa giao diện" (customize), a music player (cover, title, previous, play/pause, next; the volume appears there too while you change it), weather, network, sound, battery, date and clock. The dock is clear, or has a colour you choose: the wallpaper shows through, a window behind it is softly blurred, and the letters turn dark or light to stay readable. A thin line round each icon keeps it visible on any ground. The clock opens a calendar of the whole month. It takes the place of the taskbar and gives way to windows |
| **Notifications** | An island at the top center: a small drop opens into the message and closes again after some seconds. Click it to open the app, X to dismiss. It takes the place of the notification window of Windows, so there is no quick reply in it; alarms, reminders and calls keep the window of Windows with its buttons |
| **Weather** | The next 24 hours and the coming days for your town |
| **Research panel** | For each research project: the phase, the latest result, the next step and what waits for your decision. While code of a project runs (Python, R, Julia, MATLAB and others), it also shows which script, for how long, how far it is, what it is for and what comes out of it. Finished studies are listed below. See [docs/research-panel.md](docs/research-panel.md) |
| **Claude Code panel** | Your five newest Claude Desktop sessions (Code tab) with their progress. Click one to open it |
| **Notes** | Your three newest notes from Windows Sticky Notes |
| **Wallpapers** | 15 sets, chosen in a window that opens from the dock. The same window changes between the theme and plain Windows |

Panels with nothing to show stay hidden. When you plug in another screen, it gets the bar, the panels and the wallpaper too.

<details>
<summary><b>The 15 wallpapers</b></summary>

| Name in commands | Name on the screen | What it shows |
|---|---|---|
| `Attention` | Mạng chú ý | A language model guesses the next word |
| `Bits` | Dòng bit | Waves of light run over bits |
| `Boundary` | Phân lớp | A model learns the border between two groups of points |
| `Circuit` | Mạch điện tử | A processor and data on its circuits |
| `Code` | Dòng code | An editor that writes algorithms by itself |
| `Commits` | Nhánh Git | Branches split and merge again |
| `Convolution` | Mạng CNN | A CNN reads handwritten digits, layer by layer |
| `Descent` | Gradient descent | Balls roll down to the lowest point |
| `Diffusion` | Khuếch tán | Noise becomes a shape |
| `Embedding` | Không gian từ | Clusters of related words in 3D |
| `Fourier` | Vòng Fourier | Turning circles draw mathematical symbols |
| `Network` | Mạng toàn cầu | A globe that passes data around |
| `Neural` | Mạng nơ-ron | Signals run through the layers |
| `Pathfinder` | Tìm đường | A* finds its way through a maze |
| `Sorting` | Sắp xếp | Sorting algorithms on a circle |

</details>

## Before you start

| You need | Notes |
|---|---|
| Windows 11, 64-bit | Made and used on an Insider build (26300) |
| Internet, about 145 MB, once | The dock is built on your computer with [Rust](https://www.rust-lang.org). The installer can download Rust into the folder of the theme; nothing of it is installed in Windows. Skip this if you already have `cargo` |
| [Lively Wallpaper](https://github.com/rocksdanister/lively) **2.2.1** | From winget or GitHub, **not from the Microsoft Store**. It also has the WebView2 files that the panels need |
| Windows PowerShell 5.1 and .NET Framework 4.8 | Already part of Windows 11 |
| Optional: Git, Claude Desktop, Microsoft Sticky Notes, Microsoft Edge | Git to download and update; Claude and Sticky Notes for their panels; Edge draws a matching still picture for each screen |

- You do not need administrator rights, unless the Lively installer asks for them.
- There is no `.exe` in this repository. The dock is built on your computer from `shell/` (Rust), four small programs from `widgets/` and `programs/` with the C# compiler that comes with Windows.
- Another program that replaces the taskbar (Seelen UI, Smooth, …) must be closed first, and must not start with Windows.
- Moving wallpapers use memory: on the computer this was made on, about 575 MB VRAM and 280 MB RAM with two screens. Still wallpapers use none.

## Install, step by step

### Step 1. Put the theme where it can stay

The theme runs from its own folder, so do not leave it in Downloads. Open **PowerShell** (Start menu, type `powershell`) and run these lines one by one. You can use another folder than `C:\Themes`.

```powershell
mkdir C:\Themes
```

```powershell
cd C:\Themes
```

```powershell
git clone https://github.com/AnhVH-FPT/AnhVH-Win11-Theme.git
```

```powershell
cd AnhVH-Win11-Theme
```

No Git? On the GitHub page choose **Code → Download ZIP**, unpack it to `C:\Themes\AnhVH-Win11-Theme`, then run the last line from `C:\Themes`.

### Step 2. Install Lively Wallpaper

Skip this if you already have it.

```powershell
winget install --id rocksdanister.LivelyWallpaper -e
```

### Step 3. Open it once

Open **Lively Wallpaper** from the Start menu, finish its welcome steps, and keep its option to start with Windows switched on. The installer then lets the theme open Lively, so that moving wallpapers are drawn by the graphics card inside the processor, if there is one. On a laptop with an NVIDIA card this took some 50 MB of its memory instead of 260 MB. If you open Lively from the Start menu yourself, it uses the card Windows picks.

### Step 4. Check your computer

This changes nothing. It lists what is there (`[ok]`) and what is missing (`[missing]`, with the way to fix it).

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File install.ps1 -Check
```

Before the first install these lines are normally `[missing]`: *Rust, to build the dock*, *small programs built*, *dock installed*, *starts after signing in*. The installer takes care of them.

### Step 5. Install

Write your own town. The name is looked up once to find the weather.

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File install.ps1 -GetRust -City "London"
```

`-GetRust` downloads Rust (about 145 MB) if it is missing. The first time takes some minutes, mostly for building the dock; then the taskbar gives way to the dock and the wallpaper changes. At the end you see the same list as in step 4, now all `[ok]`.

When Rust is there, you can also double-click `install.cmd`. It installs with the default choices (weather for Hà Nội, wallpaper Descent, dark).

### Step 6. Optional extras

Lift the desktop icons so that the dock does not cover them (this switches "Auto arrange icons" off):

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File install.ps1 -Icons
```

Put the Descent picture on the lock screen:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File install.ps1 -LockScreen
```

You can run `install.ps1` as often as you like. It keeps your wallpaper, your town and the first backup.

## Install with Claude Code

Do step 1 above, then start Claude Code in the folder:

```powershell
claude
```

Tell it what you want, for example:

> Install this theme for me. Weather for Da Nang, the CNN wallpaper, moving, dark.

Claude reads [CLAUDE.md](CLAUDE.md), which tells it how to check the computer, ask you before it installs software, install the theme and check the result. Later you can ask for things like:

- "Change to the Fourier wallpaper, still"
- "One of my screens has no wallpaper, fix it"
- "Make the CNN wallpaper slower"
- "Remove the theme and put everything back"

> **Claude desktop app (Code tab):** run the install command in the app's **Terminal** panel or in your own PowerShell window. Commands that Claude runs in the background of the app may write to a private copy of the registry, and Windows would not see the changes.

## Install options

| Option | What it does |
|---|---|
| `-Check` | Only reports what is there and what is missing |
| `-InstallApps` | Installs Lively with winget if it is missing. This accepts its license terms |
| `-GetRust` | Downloads Rust into `state\rust` if it is missing, to build the dock |
| `-City "London"` | Town for the weather. Default: Hà Nội |
| `-Wallpaper Neural` | First wallpaper. Default: `Descent` |
| `-Kind still` | Still picture. Default: `moving` |
| `-Mode light` | Light version. Default: `dark` |
| `-Icons` | Lays the desktop icons out above the dock and shows their names, and the lists of File Explorer, in the font of the theme |
| `-LockScreen` | Puts the Descent picture on the lock screen |
| `-NoAutostart` | Creates no task that runs after signing in |

Several at once:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File install.ps1 -InstallApps -GetRust -City "London" -Wallpaper Convolution -Icons
```

## Using it

### "Chỉnh sửa giao diện" (customize)

Click the **palette** on the dock to open it. Click a wallpaper to use it. The rows above the wallpapers ([picture](docs/images/chooser.jpg)):

| On the screen | Meaning |
|---|---|
| **Icon**: Bật / Tắt | Show / hide the desktop icons. The dock stays. Shown again, the icons go back to their places |
| **Hiệu ứng**: Bật / Tắt | Effects on / off. Off closes the top bar, the panels, the moving wallpaper and the button, to leave the computer to a game. The dock stays |
| **Động / Tĩnh** | Moving / still wallpaper. Choose still while the graphics card has heavy work |
| **Tối / Sáng** | Dark / light |
| **Theme**: Theme / Windows | The theme, or Windows as it comes: its own taskbar, light, without panels. Choose Theme to come back; everything returns as it was |
| **Font**, **Cỡ chữ** | The font of desktop icons, File Explorer, panels and dock; the size for icons and for File Explorer |
| **Màu dock** | Colour of the dock: "Trong suốt" (clear), one of seven, or "Màu khác…" (another colour) |
| **Độ đậm** | How solid that colour is, 10 to 100 % |
| **Viền icon**: Bật / Tắt | The thin line round the icons of the dock, on / off |

Close it with **✕**, **Esc** or a click outside.

With the effects off, or with plain Windows, the palette is gone from the dock. Open `programs\chooser\theme-chooser.exe` (pin it to Start if you like), or run one of these:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File tools\effects.ps1 -On
```

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File tools\look.ps1 theme
```

### Everyday

| You want to | Do this |
|---|---|
| See the dock over a full window | Move the mouse to the bottom edge |
| Change the dock itself | Right-click an empty place on it and open its settings |
| Open the calendar | Click the clock on the dock |
| See what slows the computer down | Click the GPU, VRAM, CPU or RAM figure |
| Write a note | Click **+** in the notes panel. Click a note to open it in Sticky Notes |
| See the details of a research project | Click it. A panel opens beside it |

### By command

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File tools\switch.ps1 -Set Fourier -Kind still
```

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File tools\switch.ps1 -Mode light
```

## Make it your own

| To change | Edit | Then run |
|---|---|---|
| Town for the weather | `install.ps1 -City "..."`, or `town` in `config.json` | `install.ps1` |
| Dark and light by the clock | `"byClock": true`, `dayStarts`, `nightStarts` in `config.json` | `install.ps1` |
| Colors | `widgets/colours/dark.css`, `light.css` for bar and panels; the dock: the row "Màu dock" in "Chỉnh sửa giao diện", at once and without the installer | `install.ps1` |
| Buttons and look of the top bar | `widgets/bar/bar.js`, `bar.css` | `install.ps1` |
| What stands on the dock, its size | The settings of the dock | nothing |
| The program of the dock | `shell/` (Rust) | `install.ps1` |
| Size and spacing of the desktop icons | `tools\icons.ps1 -Size 32 -Space 74 -Rows 80` (room for each icon, across and down) | |
| Font | In "Chỉnh sửa giao diện": the row "Font" (seven to choose from) changes the desktop icons, File Explorer, the panels and the dock at once. The row "Cỡ chữ" sets the size for icons and File Explorer; panels and dock keep theirs. Or `tools\icon-font.ps1 -Font "Cascadia Code" -Size 9 -Files 11`; `-Undo` goes back | |
| Projects in the research panel | [docs/research-panel.md](docs/research-panel.md) | nothing, it reads the files by itself |

**Change or add a wallpaper** (needs [Node.js](https://nodejs.org)): every scene is in `wallpapers/src/scenes.js`. After a change run `node wallpapers/src/build.js` and choose the wallpaper again. In the scenes `convolution` and `descent` a larger `SLOW` makes the picture slower. A new set needs the folders `wallpapers/moving/<Name> dark` and `<Name> light`, each with `thumbnail.jpg`, and two `.jpg` pictures of the same names in `wallpapers/still`.

## Update, move, uninstall

**Update.** In the folder of the theme:

```powershell
git pull
```

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File install.ps1
```

**Uninstall.** This puts back the settings from before the first install:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File uninstall.ps1
```

Delete the folder only after that. Please note:

- Lively stays installed, and starts with Windows by itself again if it did before.
- The settings of the dock, and files that you put on its shelf, stay in `%LOCALAPPDATA%\AnhVH Theme`. Delete that folder yourself if you do not need them.
- The old wallpaper comes back only if its picture is still where it was.

**Move the folder.** Uninstall, move the folder, then install again.

## Troubleshooting

Start with `install.ps1 -Check`, then look at the log files in `state\`. Scripts in `tools\` are run like this: `powershell -NoProfile -ExecutionPolicy Bypass -File tools\<name>.ps1`.

| Problem | What to do |
|---|---|
| "running scripts is disabled" | Use the full command with `-ExecutionPolicy Bypass`, or double-click `install.cmd` |
| "Rust is needed to build the dock" | Run the command again with `-GetRust` |
| "the dock could not be built" | Look at the end of `state\dock-build.log`. Often the connection broke: run it again |
| "Another dock is running" | Close Seelen UI or Smooth and switch its start with Windows off |
| The wallpaper does not change | Look at `state\switch.log`. Open Lively and try again |
| One screen has no wallpaper | Wait a quarter of a minute after plugging it in, then run `tools\switch.ps1 -Mode check` |
| Top bar or panels are gone | Run `tools\switch.ps1`. Its log is `state\widgets.log` |
| The customize button does nothing | The folder was moved, or an antivirus program blocked `theme-chooser.exe`. Run `install.ps1` again |
| The dock is gone and Windows shows its own taskbar | Plain Windows was chosen, or the dock was closed. Run `tools\look.ps1 theme` |
| No palette on the dock | It may have been switched off in its menu ("Tắt nút này"). Run `install.ps1` again |
| Desktop icons lie behind the dock | Run `tools\icons.ps1`. Undo it with `tools\icons.ps1 -Undo` |
| No weather | The computer needs to reach `api.open-meteo.com` |
| A panel is missing | It has nothing to show: no Claude Desktop session, no note, or no research project with a roadmap |

## What the installer changes

| Where | What |
|---|---|
| `%LOCALAPPDATA%\Programs\AnhVH Theme` | The program of the dock, with a shortcut in the Start menu |
| `%LOCALAPPDATA%\AnhVH Theme` | The settings and lists of the dock |
| Library of Lively | Copies of the wallpapers you choose, named `cs-*` |
| Your user registry | Dark or light taskbar (`SystemUsesLightTheme`) and the Windows wallpaper |
| Task Scheduler | A task `AnhVH-Win11-Theme` that runs after signing in and unlocking |
| Only with `-Icons` or `-LockScreen` | Layout of the desktop icons, picture of the lock screen |

## Privacy

- The theme sends nothing about you anywhere, except for the weather: the coordinates of your town go to [Open-Meteo](https://open-meteo.com), and `-City` sends the name of the town once to look it up.
- The Claude Code panel reads the list and the logs of your sessions on this computer. Titles, folders, states and steps are written to a file in `state\figures`.
- The notes panel only reads the Sticky Notes database. The beginning of your three newest notes is written to the same folder.
- The research panel only reads the files of your projects. To see running code it looks at the list of programs in Windows: name, command line, folder and start time. What a run is for comes from the files of the project, or from the words with which Claude Code started it, in the log of the session. Nothing is sent anywhere.
- The settings of Claude Code are not changed.

These texts are visible on your desktop. Keep that in mind when you share your screen.

## Folders

```
install.ps1, uninstall.ps1    install and uninstall (.cmd files to double-click)
config.json                   town for the weather, dark and light by the clock
CLAUDE.md                     guide for Claude Code
docs/research-panel.md        the files that the research panel reads
shell/                        the dock (Rust, GPL-3; see shell/CHANGES.md)
widgets/bar, desktop          the bar at the top, the panels
widgets/colours               their colours, dark and light
wallpapers/moving, still      moving wallpapers (HTML) and 4K stills
wallpapers/src                source of the wallpapers
tools/switch.ps1              changes the wallpaper, dark and light
tools/effects.ps1             effects off and on
tools/look.ps1                the theme, or Windows as it comes
tools/dock.ps1                builds the dock and writes its settings
programs/                     source of the small programs: chooser, button, panel, lively
state/                        made on your computer: backup, choices, logs (not in Git)
```

## Credits and license

The dock is made from [Smooth](https://github.com/SmoothShell/Smooth) 0.6.0 by the Smooth contributors; what was changed is listed in [shell/CHANGES.md](shell/CHANGES.md). The wallpapers move with [Lively Wallpaper](https://github.com/rocksdanister/lively), and the weather comes from [Open-Meteo](https://open-meteo.com). This is a personal project. It is not part of those projects, Microsoft or Anthropic: please report faults here, not there.

**Two licenses:** everything in `shell/` is under the [GNU General Public License 3.0](shell/LICENSE), as Smooth is. The rest is under the [MIT license](LICENSE). Lively Wallpaper has its own license and is not included here.
