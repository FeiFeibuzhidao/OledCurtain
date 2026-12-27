<div align="center">

# OledCurtain

**闲置时只把笔记本 OLED 屏盖成纯黑休息，外接显示器、投影仪和后台任务照常运转。**

[![Release](https://img.shields.io/github/v/release/FeiFeibuzhidao/OledCurtain?label=release)](https://github.com/FeiFeibuzhidao/OledCurtain/releases/latest)
[![Build](https://github.com/FeiFeibuzhidao/OledCurtain/actions/workflows/build.yml/badge.svg)](https://github.com/FeiFeibuzhidao/OledCurtain/actions/workflows/build.yml)
[![License: MIT](https://img.shields.io/badge/license-MIT-blue.svg)](LICENSE)
![Platform](https://img.shields.io/badge/platform-Windows%2010%2F11%20x64-0078D6.svg)
![Size](https://img.shields.io/badge/size-~37%20KB-brightgreen.svg)

**[English README](README.md)** · **[下载最新正式版](https://github.com/FeiFeibuzhidao/OledCurtain/releases/latest)** · **[反馈问题](https://github.com/FeiFeibuzhidao/OledCurtain/issues)**

</div>

---

## 为什么做这个工具？

Windows 自带的「关闭显示」会把所有屏幕**一起关掉**，而且在 S0 现代待机笔记本上会顺带锁屏、挂起后台任务。对于 OLED 屏幕来说，纯黑 `#000000` 像素本身不发光，用一个约 **37 KB**、不抢焦点的纯黑无边框遮罩就能干净解决：

| 场景 | Windows 自带熄屏 | OledCurtain |
| --- | :---: | :---: |
| 只黑笔记本 OLED，投影仪/副屏继续正常工作 | 不行 | **支持** |
| 插电挂机/双屏时不进 S0 待机锁屏 | 不行 | **支持** |
| 放视频（含静音全屏）时不误黑屏 | 部分 | **支持** |
| 单纯听歌（网易云、Spotify 等）仍可正常黑屏 | 不行 | **支持** |
| 微信/邮件/系统通知弹窗不唤醒黑屏 | 不行 | **支持** |
| 体积与依赖 | 系统自带 | **~37 KB，零依赖** |

## 功能亮点

- **智能选屏**：通过 `QueryDisplayConfig` 自动识别笔记本内置屏（`INTERNAL` / `eDP`），也可在托盘菜单手动选择任意显示器。
- **视频播放检测**：结合 Windows CoreAudio（`IAudioSessionManager2` + 实时电平）与真全屏边缘检测，浏览器/播放器放视频自动暂停熄屏，忽略纯音乐软件。
- **零打扰覆盖**：`WS_EX_NOACTIVATE` 不抢焦点、连任务栏一起盖住、禁用 Win11 圆角漏光、支持多屏混合 DPI（Per-Monitor DPI v2）。
- **快捷控制**：全局快捷键 **`Ctrl + Alt + H`** 随时手动熄灭/唤醒（避开 HDR 快捷键 `Win + Alt + B`）；鼠标移回目标屏、点击黑屏（或单屏下按任意键）即可瞬间唤醒。
- **电源感知**：仅在多屏或单屏插电时保持系统唤醒；单屏使用电池时自动放手，交回系统省电休眠。
- **极简透明**：单文件 C# 源码，仅使用 Windows 自带的 `.NET Framework 4.x csc.exe` 编译。无 Electron、无后台服务、无联网、无遥测。
- **中英双语**：按系统语言自动切换（或配置 `Language=zh|en`），开机自启可选（默认关闭）。

## 快速开始

### 方式一：直接下载运行
1. 前往 [Releases 页面](https://github.com/FeiFeibuzhidao/OledCurtain/releases/latest) 下载 `OledCurtain.exe`。
2. 双击运行，右下角托盘会出现一个蓝色月亮小屏幕图标。
3. 右键图标可调整超时、目标屏与选项；按 **`Ctrl + Alt + H`** 可立即测试熄灭/唤醒。

### 方式二：从源码编译
只需 Windows 10/11（调用系统自带 `csc.exe`，无需安装任何 SDK）：

```powershell
.\build.ps1
```

会生成 `dist\OledCurtain.exe`（约 37 KB）。

## 配置说明（`settings.ini`）

修改任意托盘选项后会自动在 exe 同目录生成 `settings.ini`（示例见 [settings.example.ini](settings.example.ini)）：

| 配置项 | 默认值 | 说明 |
| --- | --- | --- |
| `TimeoutMinutes` | `5` | 闲置超时分钟数（`1` / `3` / `5` / `10` / `15` / `30`） |
| `SingleScreenOnAC` | `True` | 单屏插电时是否也自动纯黑 |
| `KeepAwake` | `True` | 多屏 / 单屏插电时是否阻止系统熄屏与休眠 |
| `SkipDuringVideo` | `True` | 目标屏播放视频时是否暂不黑屏 |
| `TargetMonitor` | `auto` | `auto`（内置屏/主屏）或指定 `\\.\DISPLAY1` |
| `Language` | `auto` | `auto` / `zh` / `en` |
| `ExtraVideoApps` | *(空)* | 追加识别为视频/播放器的进程名（逗号分隔，不带 `.exe`） |
| `ExcludedApps` | *(空)* | 强制忽略的进程名（逗号分隔） |

## 调试自检

如遇播放器未识别或目标屏不对，可运行：

```powershell
.\dist\OledCurtain.exe --probe probe.txt
```

会把识别到的显示器、插电状态、活跃音频流和视频命中结果写入 `probe.txt`（不启动托盘常驻）。

## 注意事项

- 纯黑 `#000000` 在 **OLED** 屏上像素会物理熄灭；在 LCD 屏上背光依然会亮。
- 本工具不会锁定系统，离开公共场合时请记得按 `Win + L` 锁屏。

## 许可

[MIT](LICENSE)
