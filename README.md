<div align="center">

# OledCurtain

**Blank only your laptop's OLED panel after idle — keep your external monitor, projector, and background tasks running.**

[![Release](https://img.shields.io/github/v/release/FeiFeibuzhidao/OledCurtain?label=release)](https://github.com/FeiFeibuzhidao/OledCurtain/releases/latest)
[![Build](https://github.com/FeiFeibuzhidao/OledCurtain/actions/workflows/build.yml/badge.svg)](https://github.com/FeiFeibuzhidao/OledCurtain/actions/workflows/build.yml)
[![License: MIT](https://img.shields.io/badge/license-MIT-blue.svg)](LICENSE)
![Platform](https://img.shields.io/badge/platform-Windows%2010%2F11%20x64-0078D6.svg)
![Size](https://img.shields.io/badge/size-~37%20KB-brightgreen.svg)

**[中文说明](README.zh-CN.md)** · **[Download Latest Release](https://github.com/FeiFeibuzhidao/OledCurtain/releases/latest)** · **[Report Issue](https://github.com/FeiFeibuzhidao/OledCurtain/issues)**

</div>

---

## Why OledCurtain?

Windows' built-in screen timeout turns off **every** connected display at once and triggers S0 Modern Standby (locking the screen and pausing background work). On OLED panels, pure `#000000` pixels physically emit zero light — so a non-activating borderless black curtain solves this cleanly in ~37 KB:

| Behavior | Windows Display Timeout | OledCurtain |
| --- | :---: | :---: |
| Blank laptop OLED only, keep external display / projector live | No | **Yes** |
| Avoid S0 Modern Standby lock while plugged in or dual-screen | No | **Yes** |
| Skip blanking during video playback (incl. muted fullscreen) | Partial | **Yes** |
| Still blank when only music apps are playing (Spotify, etc.) | No | **Yes** |
| Incoming toast notifications keep screen dark | No | **Yes** |
| Footprint & dependencies | Built-in | **~37 KB, zero deps** |

## Features

- **Smart target selection**: Auto-detects the built-in laptop panel via `QueryDisplayConfig` (`INTERNAL` / `eDP`), or pick any display manually from the tray menu.
- **Video-playback detection**: Reads Windows CoreAudio (`IAudioSessionManager2` + peak meter) across active audio endpoints plus true-fullscreen edge matching — pauses blanking for browsers and video players, ignores music-only players.
- **Non-intrusive overlay**: Never steals keyboard focus (`WS_EX_NOACTIVATE`), covers the taskbar, disables Win11 rounded corners via DWM, and handles mixed-DPI setups (`Per-Monitor DPI v2`).
- **Quick controls**: Global hotkey **`Ctrl + Alt + H`** to blank/wake anytime (doesn't clash with Windows HDR's `Win + Alt + B`). Wake by moving the cursor back onto the target screen, clicking it, or pressing any key in single-screen mode.
- **Power-aware**: Holds `ES_SYSTEM_REQUIRED | ES_DISPLAY_REQUIRED` only on multi-monitor setups or single-screen AC power. On single-screen battery, it steps aside for normal OS power saving.
- **Clean & private**: Single C# source file compiled with Windows' built-in `.NET Framework 4.x csc.exe`. No Electron, no background service, no telemetry, no network access.
- **Bilingual UI**: Automatically switches between English and Chinese (`Language=auto|en|zh`), with an optional startup toggle (off by default).

## Quick Start

### Option 1: Download the Binary
1. Grab `OledCurtain.exe` from the [Latest Release](https://github.com/FeiFeibuzhidao/OledCurtain/releases/latest).
2. Double-click to run — a small moon-monitor icon appears in the system tray.
3. Right-click the tray icon to pick timeout, target screen, or options, or press **`Ctrl + Alt + H`** to test immediately.

### Option 2: Build from Source
Requires only Windows 10/11 (uses the built-in `.NET Framework 4.x csc.exe`, no extra SDKs):

```powershell
.\build.ps1
```

Outputs `dist\OledCurtain.exe` (~37 KB).

## Configuration (`settings.ini`)

Automatically created next to `OledCurtain.exe` when you change a tray setting (see [settings.example.ini](settings.example.ini)):

| Key | Default | Description |
| --- | --- | --- |
| `TimeoutMinutes` | `5` | Idle minutes before blanking (`1`, `3`, `5`, `10`, `15`, `30`) |
| `SingleScreenOnAC` | `True` | Also auto-blank when using a single display while plugged in |
| `KeepAwake` | `True` | Hold awake flag on multi-monitor / single-screen AC |
| `SkipDuringVideo` | `True` | Pause auto-blanking during video playback on the target screen |
| `TargetMonitor` | `auto` | `auto` (internal/primary) or a specific GDI name like `\\.\DISPLAY1` |
| `Language` | `auto` | `auto`, `en`, or `zh` |
| `ExtraVideoApps` | *(empty)* | Extra comma-separated process names (without `.exe`) treated as video apps |
| `ExcludedApps` | *(empty)* | Process names to always exclude from video detection |

## Diagnostic Mode

If video detection or monitor targeting behaves unexpectedly, run:

```powershell
.\dist\OledCurtain.exe --probe probe.txt
```

This writes detected displays, AC power state, active audio sessions, and the video match result to `probe.txt` without launching the tray icon.

## Notes

- `#000000` black physically turns off pixels on **OLED** displays. On LCD screens, the backlight stays lit.
- `OledCurtain` intentionally does not lock your workstation — press `Win + L` when leaving your laptop unattended in public spaces.

## License

[MIT](LICENSE)
