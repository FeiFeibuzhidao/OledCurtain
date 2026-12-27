# OledCurtain

[English README](README.md)

一个极轻量（约 **37 KB**）、**零依赖、纯本地、不联网**的 Windows 托盘小工具：在笔记本闲置时，**只把目标 OLED 屏幕盖成纯黑 `#000000`（OLED 像素彻底熄灭不发光）**，同时**不影响外接显示器/投影仪正常工作，也不休眠不锁屏**。

## 解决什么痛点？

Windows 原生的「关闭显示」会把所有屏幕一起关掉，而且在 S0 现代待机笔记本上会顺带锁屏、挂起后台任务。OledCurtain 适合：

- **接投影仪 / 外接显示器**：在副屏看片、写东西时，笔记本 OLED 闲置自动纯黑休息，不抢焦点；
- **插电挂机跑任务**：双屏或单屏插电时自动保持唤醒不锁屏（单屏用电池时交回系统省电休眠）；
- **播放视频时不误黑屏**：结合 Windows CoreAudio 活跃音频流与真全屏检测，浏览器/播放器放视频（含静音全屏）自动保持亮屏，同时忽略纯音乐软件（如网易云、QQ 音乐、Spotify）；
- **消息通知不唤醒**：只认真实鼠标移回/点击（单屏下多认任意按键），微信/邮件/弹窗不会把黑屏叫醒。

## 功能特点

- 自动识别笔记本内置屏（`QueryDisplayConfig`），也支持在托盘菜单手动选择任意屏幕；
- 全局快捷键 **`Ctrl + Alt + H`** 随时手动熄灭/唤醒（避开 HDR 快捷键 `Win + Alt + B`）；
- 支持多屏混合 DPI（Per-Monitor DPI v2），无边框、无 Win11 圆角漏光、连任务栏一起盖住；
- 托盘 UI 中英双语自动切换；
- 可选开机自启（默认关闭）；
- 单文件 C# 源码，仅使用 Windows 自带的 `.NET Framework 4.x csc.exe` 编译，无任何第三方包。

## 编译与运行

无需安装 Visual Studio / Node / Python，直接用 PowerShell 运行：

```powershell
.\build.ps1
```

会生成 `dist\OledCurtain.exe`（约 37 KB），双击运行后在右下角托盘出现蓝色月亮小屏幕图标。

## 配置（`settings.ini`）

修改任意托盘选项后会自动在 exe 同目录生成 `settings.ini`（示例见 [settings.example.ini](settings.example.ini)）：

- `TimeoutMinutes`：闲置超时分钟数（默认 `5`）
- `SingleScreenOnAC`：单屏插电时是否也自动纯黑（默认 `True`）
- `KeepAwake`：插电/多屏时是否阻止系统熄屏/休眠（默认 `True`）
- `SkipDuringVideo`：播放视频时是否跳过黑屏（默认 `True`）
- `TargetMonitor`：`auto`（内置屏/主屏）或指定 `\\.\DISPLAY1`
- `Language`：`auto` / `zh` / `en`
- `ExtraVideoApps`：追加识别为视频/播放器的进程名（逗号分隔，不带 `.exe`）
- `ExcludedApps`：强制忽略的进程名（逗号分隔）

## 调试自检

```powershell
.\dist\OledCurtain.exe --probe probe.txt
```

会把识别到的显示器、插电状态、活跃音频流和视频命中结果写入 `probe.txt`，方便排查问题。

## 许可

[MIT](LICENSE)
