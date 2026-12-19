<div align="center">

<img src="marketing/aegis-site-banner.png" alt="Aegis PC Monitor — Free Open-Source Windows Hardware Monitor & Game HUD" width="100%" />

# Aegis PC Monitor

**Your PC, made clear.**  
Free, lightweight, open-source Windows hardware monitoring, customizable in-game HUD, live FPS pacing, and shareable game session reports.  
**No account. No ads. No bloat. No AI assistant. 100% local.**

[![Latest Release](https://img.shields.io/github/v/release/ZerionIA/aegis-pc?include_prereleases&style=flat-square&color=c1f68b)](https://github.com/ZerionIA/aegis-pc/releases)
[![Total Downloads](https://img.shields.io/github/downloads/ZerionIA/aegis-pc/total?style=flat-square&color=52daee)](https://github.com/ZerionIA/aegis-pc/releases)
[![CI Build](https://img.shields.io/github/actions/workflow/status/ZerionIA/aegis-pc/ci.yml?style=flat-square&label=build)](https://github.com/ZerionIA/aegis-pc/actions/workflows/ci.yml)
[![License: MIT](https://img.shields.io/badge/license-MIT-blue?style=flat-square)](LICENSE)
[![Platform](https://img.shields.io/badge/platform-Windows%2010%2F11%20x64-0078D6?style=flat-square)](#installation)

**[Download Windows Installer (.exe)](https://zerionia.com/apps/aegis/download)** · **[Official Website](https://zerionia.com/apps/aegis)** · **[Lire en français (README.fr.md)](README.fr.md)** · **[Report a Bug / Suggest a Feature](https://github.com/ZerionIA/aegis-pc/issues)**

</div>

---

## Why Aegis?

Most PC monitoring tools force an ugly tradeoff: either cluttered 2005-era sensor tables with paywalled overlays, or bloated vendor suites requiring cloud accounts and background telemetry.

**Aegis gives gamers and builders the essentials in a clean, native Windows app (C# / .NET 10 / WPF):**

| Feature | What Aegis Does |
| :--- | :--- |
| **Live In-Game HUD** | Borderless, click-through, non-focus-stealing overlay (`Horizontal bar` or `Compact vertical block`), 6 screen positions, adjustable opacity & scale, theme-matched (`Forest`, `Midnight`, `Light`). |
| **Real-Time FPS & 1% Low** | Live FPS & 1% low streamed directly from **Intel PresentMon 2.6.0** (ETW — zero DLL injection), plus full end-of-session frame pacing analysis (`Avg FPS`, `1% low`, `p99 ms`). |
| **Customizable Metrics** | Pick exactly what appears on your HUD: **FPS**, **CPU %**, **GPU %**, **RAM %**, **VRAM**, **CPU °C**, **GPU °C**, **SSD/NVMe °C**, and **CPU/GPU Power (W)**. |
| **50+ Auto-Detected Games** | Automatically starts & stops sessions for League of Legends *(smartly ignores the LoL client until the match starts)*, CS2, VALORANT, Fortnite, Apex, Elden Ring, Cyberpunk 2077, Marvel Rivals, Helldivers 2, PoE 2, Warzone, and more — plus a **1-click active window picker**. |
| **Instant Stutter Markers** | Press `Ctrl+Alt+F8` mid-game to flag any lag spike or frame drop directly on your session timeline. |
| **Shareable PNG Session Cards** | Export a sleek **1200×630 PNG summary card** (FPS, peaks, timeline sparkline & markers) ready to drop into Discord, Reddit, or X — alongside **CSV** (formula-safe) and standalone **HTML reports with SVG charts**. |
| **Extended Hardware Sensors** | CPU, GPU, RAM, SSD/NVMe temperatures, fans & motherboard sensors via **LibreHardwareMonitor** + bundled officially signed **PawnIO 2.2.0** driver. |
| **Privacy First** | Zero cloud sync, zero ads, zero account. Optional anonymous active-install counter is **strictly opt-in** (disabled until you explicitly consent). See [PRIVACY.md](PRIVACY.md). |

---

## How Aegis Compares

| Capability | Aegis (MIT) | HWiNFO Free | MSI Afterburner + RTSS | AIDA64 Extreme | NZXT CAM |
| :--- | :---: | :---: | :---: | :---: | :---: |
| **Free & Open Source** | **Yes (MIT)** | Freeware | Freeware | Paid | Freeware |
| **No Account / No Ads** | **Yes** | Yes | Yes | Paid | Account / Telemetry |
| **Customizable In-Game HUD** | **Yes (unlimited)** | 5 OSD items (Pro for more) | Yes (RTSS setup) | Paid SensorPanel | Limited |
| **Zero DLL Injection (ETW)** | **Yes (PresentMon)** | Via RTSS | DLL hook | Via RTSS | DLL hook |
| **Auto Game Sessions & Stutter Markers** | **Yes** | Manual logging | Manual logging | Manual logging | Basic |
| **Shareable PNG Session Card + HTML/CSV** | **Yes** | CSV only | CSV only | HTML/Text | No |

> **Honest boundaries:** Aegis is focused on **clean monitoring, HUD overlay, and session clarity**. It does **not** include overclocking, fan-curve control, stress testing, or remote monitoring. Because the HUD is a passive desktop window (no DLL injection), use **Borderless** or **Windowed** display mode in games — exclusive fullscreen may hide external overlays.

---

## Installation

### Option 1 — Windows Installer (Recommended)
1. Download the latest **`Aegis-x.y.z-Setup.exe`** from **[zerionia.com/apps/aegis/download](https://zerionia.com/apps/aegis/download)** or **[GitHub Releases](https://github.com/ZerionIA/aegis-pc/releases)**.
2. Everything is bundled: `.NET 10` runtime, `PresentMon 2.6.0`, and the officially signed `PawnIO 2.2.0` installer for full CPU sensors.
3. Verify the checksum against `SHA256SUMS.txt` if desired.

> **SmartScreen note:** Until Aegis completes open-source code signing (see [docs/CODE-SIGNING.md](docs/CODE-SIGNING.md)), Windows SmartScreen may show an *"Unknown publisher"* prompt on new releases. PawnIO itself carries its own official signature. Aegis never asks you to disable Windows security features.

### Option 2 — Package Managers (Coming / Manifests Included)
Manifests for **Winget** and **Scoop** are generated automatically with every release under `packaging/`:
```powershell
winget install ZerionIA.Aegis
```

---

## Everyday Workflow

1. **Launch Aegis** — The HUD appears immediately by default (configurable in *Settings → In-game display*).
2. **Play normally** — Recognized games are detected every second and automatically recorded. Closing the main window (`×`) minimizes Aegis to the system tray so your HUD and session keep running.
3. **Press `Ctrl+Alt+F8`** whenever you feel a stutter or frame drop to drop a marker on the timeline.
4. **Review & Share** — Open *Sessions* to inspect findings, compare two sessions side by side, or export a **PNG Session Card**, **HTML Report**, or **CSV**.

---

## Architecture & Building from Source

Aegis is structured with clean separation of concerns in C# / .NET 10:

* `src/Aegis.Domain` — Metrics, rolling `LiveFrameMeter`, `FrameAnalysis`, `GameCatalog`, `GameSessionPlanner`, `ThresholdMonitor`, `SessionAnalysis`.
* `src/Aegis.Application` — `ISessionStore`, bounded `SessionRecorder` (8-hour safety cap).
* `src/Aegis.Infrastructure` — SQLite persistence (with safe corrupt-DB quarantine), `PresentMonCapture` (live stdout streaming + CSV), formula-safe CSV & SVG HTML reports, SHA-256 verified GitHub `ReleaseUpdateClient`.
* `src/Aegis.Collector` — Isolated sensor collection process communicating over a `CurrentUserOnly` named pipe (keeps the UI completely unprivileged).
* `src/Aegis.Desktop` — Native WPF / MVVM UI, passive Win32 click-through `SensorWidget` HUD, `SessionCardExporter` (PNG), built-in `EN`/`FR` packs, 3 themes.
* `src/Aegis.Updater` — Clean post-exit verified update runner.
* `tests/Aegis.Tests` — Automated verification suite (100+ checks covering telemetry, PresentMon live streaming, game detection, SQLite recovery, updates, and privacy).

### Build & Test
Requirements: **Windows x64**, **.NET SDK 10.0.401**, **NSIS 3** (for installer packaging).

```powershell
# Restore, build (warnings as errors), and run all automated tests
./scripts/build.ps1

# Build full self-contained installer + SHA256SUMS.txt + Winget/Scoop manifests
./scripts/package.ps1 -Dotnet dotnet -Makensis 'C:/Program Files (x86)/NSIS/makensis.exe'
```

---

## Documentation & Community

* [Version française (README.fr.md)](README.fr.md) · [Getting Started Guide (FR)](docs/PRISE-EN-MAIN.md) · [Detailed Comparison](docs/COMPARATIF.md)
* [Changelog](CHANGELOG.md) · [Privacy Policy](PRIVACY.md) · [Security](SECURITY.md) · [Code Signing Roadmap](docs/CODE-SIGNING.md)
* [Contributing](CONTRIBUTING.md) · [Third-Party Notices](THIRD-PARTY-NOTICES.md)

## License

Aegis source code is released under the **[MIT License](LICENSE)**, copyright ZerionIA and contributors. Bundled dependencies keep their respective licenses ([THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md)).

Independent project by **[Zerionia](https://zerionia.com)** ([@ZerioniaHQ](https://x.com/ZerioniaHQ) · `contact@zerionia.com`). Not affiliated with HWiNFO, MSI, AIDA64, NZXT, Microsoft, Intel, AMD, or NVIDIA.
