# OledCurtain

[中文说明](README.zh-CN.md)

A tiny (~37 KB), zero-dependency Windows tray utility that **blanks only your laptop's OLED panel** with pure `#000000` black after idle — without sleeping, locking, or blanking your external monitor/projector.

## Why?

Windows' built-in display timeout turns off **all** monitors at once and triggers S0 Modern Standby (locking the screen and suspending background tasks). On an OLED laptop, pure `#000000` pixels emit zero light, so a non-activating borderless black curtain gives you:

- **Per-display idle blanking** — keep working/watching on your projector or external monitor while your laptop OLED rests.
- **Background tasks keep running** — holds `ES_SYSTEM_REQUIRED | ES_DISPLAY_REQUIRED` only when multi-monitor or plugged in on AC (single display on battery falls back to normal OS power saving).
- **Video-playback detection** — uses Windows CoreAudio (`IAudioSessionManager2` + peak meter) and true-fullscreen detection so watching videos in browsers or players won't trigger blanking, while pure music apps (Spotify, NetEase Cloud Music, etc.) still let the OLED turn off.
- **Tiny & transparent** — single C# source file compiled with Windows' built-in .NET Framework `csc.exe`. No Electron, no background service, no telemetry, no internet access.

## Features

- Automatically targets the built-in laptop panel (via `QueryDisplayConfig`), or pick any monitor manually from the tray menu.
- Global hotkey **`Ctrl + Alt + H`** to manually blank/wake anytime (doesn't clash with Windows HDR's `Win + Alt + B`).
- Wake by moving the cursor back onto the blanked display, clicking it, or pressing any key in single-screen mode.
- Does **not** steal keyboard focus from your external monitor (`WS_EX_NOACTIVATE`).
- Per-Monitor DPI v2 aware (exact full pixel coverage on mixed 175% / 150% setups) with rounded corners disabled via DWM.
- Covers the taskbar and stays topmost; incoming toast notifications cannot wake the panel.
- Bilingual UI (auto-detects Chinese / English, or set `Language=en|zh`).
- Optional startup toggle (off by default).

## Build from Source

Requires only Windows 10/11 (uses the built-in `.NET Framework 4.x csc.exe`):

```powershell
.\build.ps1
```

This creates `dist\OledCurtain.exe` (~37 KB). Run it directly — a moon-monitor icon will appear in your system tray.

## Configuration (`settings.ini`)

Created automatically next to `OledCurtain.exe` when you change a tray setting (see [settings.example.ini](settings.example.ini)):

| Key | Default | Description |
| --- | --- | --- |
| `TimeoutMinutes` | `5` | Idle minutes before blanking (`1`, `3`, `5`, `10`, `15`, `30`) |
| `SingleScreenOnAC` | `True` | Also auto-blank when using a single display while plugged in |
| `KeepAwake` | `True` | Hold awake flag on multi-monitor / single-screen AC |
| `SkipDuringVideo` | `True` | Pause auto-blanking during video playback on the target screen |
| `TargetMonitor` | `auto` | `auto` (internal/primary) or a specific GDI name like `\\.\DISPLAY1` |
| `Language` | `auto` | `auto`, `en`, or `zh` |
| `ExtraVideoApps` | *(empty)* | Extra comma-separated process names (no `.exe`) treated as video apps |
| `ExcludedApps` | *(empty)* | Process names to exclude from video detection |

## Diagnostic Mode

```powershell
.\dist\OledCurtain.exe --probe probe.txt
```

Writes detected monitors, power state, active audio sessions, and video match result to `probe.txt` without starting the tray app.

## Notes

- This covers the screen with `#000000` black pixels (which physically turn off on OLED panels). On LCD panels, the backlight remains on.
- `OledCurtain` intentionally does not lock the workstation — press `Win + L` when leaving your laptop unattended in public spaces.

## License

[MIT](LICENSE)
