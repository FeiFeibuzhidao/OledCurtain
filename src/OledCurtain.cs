using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using Microsoft.Win32;

namespace OledCurtain
{
    static class Native
    {
        [StructLayout(LayoutKind.Sequential)]
        public struct LUID { public uint LowPart; public int HighPart; }

        [StructLayout(LayoutKind.Sequential)]
        public struct DISPLAYCONFIG_DEVICE_INFO_HEADER
        {
            public uint type; public uint size; public LUID adapterId; public uint id;
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        public struct SOURCE_NAME
        {
            public DISPLAYCONFIG_DEVICE_INFO_HEADER header;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string viewGdiDeviceName;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct PATH_SOURCE_INFO { public LUID adapterId; public uint id; public uint modeInfoIdx; public uint statusFlags; }

        [StructLayout(LayoutKind.Sequential)]
        public struct RATIONAL { public uint Numerator; public uint Denominator; }

        [StructLayout(LayoutKind.Sequential)]
        public struct PATH_TARGET_INFO
        {
            public LUID adapterId; public uint id; public uint modeInfoIdx; public uint outputTechnology;
            public uint rotation; public uint scaling; public RATIONAL refreshRate; public uint scanLineOrdering;
            public int targetAvailable; public uint statusFlags;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct PATH_INFO { public PATH_SOURCE_INFO sourceInfo; public PATH_TARGET_INFO targetInfo; public uint flags; }

        [StructLayout(LayoutKind.Sequential)]
        public struct LASTINPUTINFO { public uint cbSize; public uint dwTime; }

        [StructLayout(LayoutKind.Sequential)]
        public struct RECT { public int Left, Top, Right, Bottom; }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        public struct MONITORINFOEX
        {
            public int cbSize;
            public RECT rcMonitor;
            public RECT rcWork;
            public uint dwFlags;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
            public string szDevice;
        }

        public delegate bool MonitorEnumProc(IntPtr hMonitor, IntPtr hdcMonitor, ref RECT lprcMonitor, IntPtr dwData);
        public delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

        [DllImport("user32.dll")] public static extern bool SetProcessDpiAwarenessContext(IntPtr value);
        [DllImport("user32.dll")] public static extern bool SetProcessDPIAware();
        [DllImport("user32.dll")] public static extern int GetDisplayConfigBufferSizes(uint flags, out uint numPath, out uint numMode);
        [DllImport("user32.dll")] public static extern int QueryDisplayConfig(uint flags, ref uint numPath, [Out] PATH_INFO[] paths, ref uint numMode, IntPtr modes, IntPtr topoId);
        [DllImport("user32.dll")] public static extern int DisplayConfigGetDeviceInfo(ref SOURCE_NAME packet);
        [DllImport("user32.dll")] public static extern bool GetLastInputInfo(ref LASTINPUTINFO plii);
        [DllImport("user32.dll")] public static extern IntPtr GetForegroundWindow();
        [DllImport("user32.dll")] public static extern IntPtr MonitorFromWindow(IntPtr hwnd, uint dwFlags);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern bool GetMonitorInfo(IntPtr hMonitor, ref MONITORINFOEX lpmi);
        [DllImport("user32.dll")] public static extern bool EnumDisplayMonitors(IntPtr hdc, IntPtr lprcClip, MonitorEnumProc lpfnEnum, IntPtr dwData);
        [DllImport("user32.dll")] public static extern bool EnumWindows(EnumWindowsProc lpEnumFunc, IntPtr lParam);
        [DllImport("user32.dll")] public static extern bool IsWindowVisible(IntPtr hWnd);
        [DllImport("user32.dll")] public static extern bool IsIconic(IntPtr hWnd);
        [DllImport("user32.dll")] public static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);
        [DllImport("user32.dll")] public static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern int GetClassName(IntPtr hWnd, StringBuilder lpClassName, int nMaxCount);
        [DllImport("user32.dll")] public static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);
        [DllImport("user32.dll")] public static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);
        [DllImport("user32.dll")] public static extern bool UnregisterHotKey(IntPtr hWnd, int id);
        [DllImport("kernel32.dll")] public static extern uint SetThreadExecutionState(uint esFlags);
        [DllImport("dwmapi.dll")] public static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);
        [DllImport("dwmapi.dll")] public static extern int DwmGetWindowAttribute(IntPtr hwnd, int attr, out int attrValue, int attrSize);
        [DllImport("user32.dll")] public static extern bool DestroyIcon(IntPtr hIcon);

        public static readonly IntPtr DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 = new IntPtr(-4);
        public static readonly IntPtr HWND_TOPMOST = new IntPtr(-1);
        public const uint SWP_NOACTIVATE = 0x0010;
        public const uint SWP_SHOWWINDOW = 0x0040;
        public const uint ES_CONTINUOUS = 0x80000000;
        public const uint ES_SYSTEM_REQUIRED = 0x00000001;
        public const uint ES_DISPLAY_REQUIRED = 0x00000002;
        public const uint MOD_ALT = 0x0001;
        public const uint MOD_CONTROL = 0x0002;
        public const uint MOD_NOREPEAT = 0x4000;
        public const int DWMWA_CLOAKED = 14;
        public const int DWMWA_WINDOW_CORNER_PREFERENCE = 33;
        public const int DWMWCP_DONOTROUND = 1;
        public const int WS_EX_TOPMOST = 0x00000008;
        public const int WS_EX_TOOLWINDOW = 0x00000080;
        public const int WS_EX_NOACTIVATE = 0x08000000;
        public const int WM_HOTKEY = 0x0312;

        // DISPLAYCONFIG_OUTPUT_TECHNOLOGY_INTERNAL = 0x80000000
        // DISPLAYCONFIG_OUTPUT_TECHNOLOGY_DISPLAYPORT_EMBEDDED = 11
        public static bool IsAcOnline()
        {
            return SystemInformation.PowerStatus.PowerLineStatus == PowerLineStatus.Online;
        }

        public static string FindInternalGdiName()
        {
            try
            {
                uint np, nm;
                if (GetDisplayConfigBufferSizes(2, out np, out nm) != 0 || np == 0) return null;
                var paths = new PATH_INFO[np];
                IntPtr modeBuf = Marshal.AllocHGlobal((int)nm * 64);
                try
                {
                    if (QueryDisplayConfig(2, ref np, paths, ref nm, modeBuf, IntPtr.Zero) != 0) return null;
                }
                finally { Marshal.FreeHGlobal(modeBuf); }

                string embeddedDp = null;
                for (int i = 0; i < np; i++)
                {
                    var sn = new SOURCE_NAME();
                    sn.header.type = 1;
                    sn.header.size = (uint)Marshal.SizeOf(typeof(SOURCE_NAME));
                    sn.header.adapterId = paths[i].sourceInfo.adapterId;
                    sn.header.id = paths[i].sourceInfo.id;
                    if (DisplayConfigGetDeviceInfo(ref sn) != 0) continue;

                    uint tech = paths[i].targetInfo.outputTechnology;
                    if (tech == 0x80000000) return sn.viewGdiDeviceName;
                    if (tech == 11) embeddedDp = sn.viewGdiDeviceName;
                }
                return embeddedDp;
            }
            catch { return null; }
        }

        public class MonitorEntry
        {
            public string DeviceName;
            public Rectangle Bounds;
            public bool IsPrimary;
        }

        public static List<MonitorEntry> ListMonitors()
        {
            var list = new List<MonitorEntry>();
            EnumDisplayMonitors(IntPtr.Zero, IntPtr.Zero, (IntPtr h, IntPtr hdc, ref RECT r, IntPtr d) =>
            {
                var info = new MONITORINFOEX();
                info.cbSize = Marshal.SizeOf(typeof(MONITORINFOEX));
                if (GetMonitorInfo(h, ref info))
                {
                    list.Add(new MonitorEntry
                    {
                        DeviceName = info.szDevice,
                        Bounds = Rectangle.FromLTRB(info.rcMonitor.Left, info.rcMonitor.Top, info.rcMonitor.Right, info.rcMonitor.Bottom),
                        IsPrimary = (info.dwFlags & 1) != 0
                    });
                }
                return true;
            }, IntPtr.Zero);
            return list;
        }

        public static int GetMonitorCount()
        {
            return ListMonitors().Count;
        }

        public static string GetForegroundMonitorGdi()
        {
            IntPtr fg = GetForegroundWindow();
            if (fg == IntPtr.Zero) return null;
            IntPtr hm = MonitorFromWindow(fg, 2);
            if (hm == IntPtr.Zero) return null;
            var info = new MONITORINFOEX();
            info.cbSize = Marshal.SizeOf(typeof(MONITORINFOEX));
            if (GetMonitorInfo(hm, ref info)) return info.szDevice;
            return null;
        }

        public static uint GetLastInputTick()
        {
            var lii = new LASTINPUTINFO();
            lii.cbSize = (uint)Marshal.SizeOf(typeof(LASTINPUTINFO));
            if (GetLastInputInfo(ref lii)) return lii.dwTime;
            return 0;
        }
    }

    static class L
    {
        public static bool Zh = true;
        public static void Init(string pref)
        {
            if (string.Equals(pref, "zh", StringComparison.OrdinalIgnoreCase)) Zh = true;
            else if (string.Equals(pref, "en", StringComparison.OrdinalIgnoreCase)) Zh = false;
            else Zh = CultureInfo.CurrentUICulture.Name.StartsWith("zh", StringComparison.OrdinalIgnoreCase);
        }
        public static string T(string zh, string en) { return Zh ? zh : en; }
    }

    static class VideoDetector
    {
        private static readonly HashSet<string> DefaultVideoAndBrowserApps = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            // Browsers
            "chrome", "msedge", "firefox", "brave", "opera", "vivaldi", "quark",
            "360chrome", "360chromex", "360se", "liebao", "sogouexplorer", "qqbrowser",
            "ucbrowser", "yandex", "zen", "floorp", "arc", "tor",
            // Video & streaming players
            "bilibili", "potplayermini64", "potplayermini", "potplayer64", "potplayer",
            "vlc", "mpv", "mpvnet", "mpc-hc", "mpc-hc64", "mpc-be", "mpc-be64",
            "smplayer", "kmplayer", "kmplayer64", "wmplayer", "microsoft.media.player",
            "video.ui", "qyclient", "qqlive", "tencentvideo", "youku", "mgtv",
            "douyin", "kuaishou", "plex", "plexmediaplayer", "jellyfinmediaplayer",
            "emby", "kodi", "netflix", "primevideo", "dandanplay", "ddplay",
            "zyfun", "kazumi", "stellarplayer", "splayer", "shooterplayer",
            "xmp", "iplay", "quicktimeplayer", "realplay", "baofeng", "iqiyi",
            "acfun", "huya", "douyu"
        };

        private static readonly HashSet<string> IgnoredWindowClasses = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "Progman", "WorkerW", "Shell_TrayWnd", "Shell_SecondaryTrayWnd",
            "Windows.UI.Core.CoreWindow", "DV2ControlHost", "TopLevelWindowForOverflowXamlIsland"
        };

        [ComImport, Guid("BCDE0395-E52F-467C-8E3D-C4579291692E")]
        private class MMDeviceEnumerator { }

        [ComImport, Guid("A95664D2-9614-4F35-A746-DE8DB63617E6"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IMMDeviceEnumerator
        {
            [PreserveSig] int EnumAudioEndpoints(int dataFlow, int dwStateMask, out IMMDeviceCollection ppDevices);
            [PreserveSig] int GetDefaultAudioEndpoint(int dataFlow, int role, out IMMDevice ppEndpoint);
        }

        [ComImport, Guid("0BD7A1BE-7A1A-44DB-8397-CC5392387B5E"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IMMDeviceCollection
        {
            [PreserveSig] int GetCount(out uint pcDevices);
            [PreserveSig] int Item(uint nDevice, out IMMDevice ppDevice);
        }

        [ComImport, Guid("D666063F-1587-4E43-81F1-B948E807363F"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IMMDevice
        {
            [PreserveSig] int Activate(ref Guid iid, int dwClsCtx, IntPtr pActivationParams, [MarshalAs(UnmanagedType.IUnknown)] out object ppInterface);
        }

        [ComImport, Guid("77AA99A0-1BD6-484F-8BC7-2C654C9A9B6F"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IAudioSessionManager2
        {
            [PreserveSig] int GetAudioSessionControl(IntPtr AudioSessionGuid, int StreamFlags, out IntPtr SessionControl);
            [PreserveSig] int GetSimpleAudioVolume(IntPtr AudioSessionGuid, int StreamFlags, out IntPtr AudioVolume);
            [PreserveSig] int GetSessionEnumerator(out IAudioSessionEnumerator SessionEnum);
        }

        [ComImport, Guid("E2F5BB11-0570-40CA-ACDD-3AA01277DEE8"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IAudioSessionEnumerator
        {
            [PreserveSig] int GetCount(out int SessionCount);
            [PreserveSig] int GetSession(int SessionCount, out IAudioSessionControl Session);
        }

        [ComImport, Guid("F4B1A599-7266-4319-A8CA-E70ACB11E8CD"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IAudioSessionControl
        {
            [PreserveSig] int GetState(out int pRetVal);
        }

        [ComImport, Guid("bfb7ff88-7239-4fc9-8fa2-07c950be9c6d"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IAudioSessionControl2
        {
            [PreserveSig] int GetState(out int pRetVal);
            [PreserveSig] int GetDisplayName([MarshalAs(UnmanagedType.LPWStr)] out string pRetVal);
            [PreserveSig] int SetDisplayName([MarshalAs(UnmanagedType.LPWStr)] string Value, ref Guid EventContext);
            [PreserveSig] int GetIconPath([MarshalAs(UnmanagedType.LPWStr)] out string pRetVal);
            [PreserveSig] int SetIconPath([MarshalAs(UnmanagedType.LPWStr)] string Value, ref Guid EventContext);
            [PreserveSig] int GetGroupingParam(out Guid pRetVal);
            [PreserveSig] int SetGroupingParam(ref Guid Override, ref Guid EventContext);
            [PreserveSig] int RegisterAudioSessionNotification(IntPtr NewNotifications);
            [PreserveSig] int UnregisterAudioSessionNotification(IntPtr NewNotifications);
            [PreserveSig] int GetSessionIdentifier([MarshalAs(UnmanagedType.LPWStr)] out string pRetVal);
            [PreserveSig] int GetSessionInstanceIdentifier([MarshalAs(UnmanagedType.LPWStr)] out string pRetVal);
            [PreserveSig] int GetProcessId(out uint pRetVal);
            [PreserveSig] int IsSystemSoundsSession();
        }

        [ComImport, Guid("C02216F6-8C67-4B5B-9D00-D008E73E0064"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IAudioMeterInformation
        {
            [PreserveSig] int GetPeakValue(out float pfPeak);
        }

        private static readonly Guid IID_IAudioSessionManager2 = new Guid("77AA99A0-1BD6-484F-8BC7-2C654C9A9B6F");
        private const int eRender = 0;
        private const int DEVICE_STATE_ACTIVE = 1;
        private const int CLSCTX_ALL = 23;
        private const int AudioSessionStateActive = 1;

        private static string GetProcessNameSafe(uint pid)
        {
            if (pid == 0) return null;
            try
            {
                using (var p = Process.GetProcessById((int)pid))
                {
                    return p.ProcessName;
                }
            }
            catch { return null; }
        }

        private static bool IsCandidateApp(string procName, HashSet<string> extraApps, HashSet<string> excludedApps)
        {
            if (string.IsNullOrEmpty(procName)) return false;
            if (excludedApps != null && excludedApps.Contains(procName)) return false;
            if (extraApps != null && extraApps.Contains(procName)) return true;
            return DefaultVideoAndBrowserApps.Contains(procName);
        }

        public static HashSet<string> GetActiveAudioAppNames(List<string> debugLines = null)
        {
            var result = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            IMMDeviceEnumerator enumerator = null;
            IMMDeviceCollection devices = null;
            try
            {
                enumerator = (IMMDeviceEnumerator)new MMDeviceEnumerator();
                if (enumerator.EnumAudioEndpoints(eRender, DEVICE_STATE_ACTIVE, out devices) != 0 || devices == null)
                    return result;

                uint devCount;
                if (devices.GetCount(out devCount) != 0) return result;

                for (uint d = 0; d < devCount; d++)
                {
                    IMMDevice dev = null;
                    object mgrObj = null;
                    IAudioSessionManager2 mgr = null;
                    IAudioSessionEnumerator sessions = null;
                    try
                    {
                        if (devices.Item(d, out dev) != 0 || dev == null) continue;
                        Guid iid = IID_IAudioSessionManager2;
                        if (dev.Activate(ref iid, CLSCTX_ALL, IntPtr.Zero, out mgrObj) != 0 || mgrObj == null) continue;
                        mgr = (IAudioSessionManager2)mgrObj;
                        if (mgr.GetSessionEnumerator(out sessions) != 0 || sessions == null) continue;

                        int count;
                        if (sessions.GetCount(out count) != 0) continue;

                        for (int i = 0; i < count; i++)
                        {
                            IAudioSessionControl ctrl = null;
                            try
                            {
                                if (sessions.GetSession(i, out ctrl) != 0 || ctrl == null) continue;
                                var ctrl2 = ctrl as IAudioSessionControl2;
                                if (ctrl2 == null) continue;

                                int state;
                                if (ctrl2.GetState(out state) != 0) continue;

                                uint pid;
                                if (ctrl2.GetProcessId(out pid) != 0) continue;

                                float peak = 0f;
                                var meter = ctrl as IAudioMeterInformation;
                                if (meter != null) meter.GetPeakValue(out peak);

                                string name = GetProcessNameSafe(pid);
                                if (debugLines != null && (state == AudioSessionStateActive || peak > 0.0001f))
                                {
                                    debugLines.Add(string.Format("AUDIO dev={0} pid={1} name={2} state={3} peak={4:F5}", d, pid, name ?? "?", state, peak));
                                }

                                if (state == AudioSessionStateActive && peak > 0.0001f && !string.IsNullOrEmpty(name))
                                {
                                    result.Add(name);
                                }
                            }
                            finally
                            {
                                if (ctrl != null) Marshal.ReleaseComObject(ctrl);
                            }
                        }
                    }
                    finally
                    {
                        if (sessions != null) Marshal.ReleaseComObject(sessions);
                        if (mgrObj != null) Marshal.ReleaseComObject(mgrObj);
                        if (dev != null) Marshal.ReleaseComObject(dev);
                    }
                }
            }
            catch (Exception ex)
            {
                if (debugLines != null) debugLines.Add("AUDIO_ERR: " + ex.Message);
            }
            finally
            {
                if (devices != null) Marshal.ReleaseComObject(devices);
                if (enumerator != null) Marshal.ReleaseComObject(enumerator);
            }
            return result;
        }

        private static bool IsCloaked(IntPtr hwnd)
        {
            int cloaked = 0;
            try
            {
                if (Native.DwmGetWindowAttribute(hwnd, Native.DWMWA_CLOAKED, out cloaked, sizeof(int)) == 0)
                    return cloaked != 0;
            }
            catch { }
            return false;
        }

        public static string DetectVideoOnMonitor(Rectangle targetBounds, IntPtr ownCurtainHwnd, HashSet<string> extraApps, HashSet<string> excludedApps, out bool isFullscreen, List<string> debugLines = null)
        {
            isFullscreen = false;
            if (targetBounds.IsEmpty) return null;

            HashSet<string> activeAudioApps = GetActiveAudioAppNames(debugLines);
            HashSet<string> matchingVideoAudioApps = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var app in activeAudioApps)
            {
                if (IsCandidateApp(app, extraApps, excludedApps)) matchingVideoAudioApps.Add(app);
            }

            string foundApp = null;
            bool foundFs = false;
            uint myPid = (uint)Process.GetCurrentProcess().Id;

            Native.EnumWindows((IntPtr hWnd, IntPtr lParam) =>
            {
                if (hWnd == ownCurtainHwnd) return true;
                if (!Native.IsWindowVisible(hWnd) || Native.IsIconic(hWnd)) return true;
                if (IsCloaked(hWnd)) return true;

                uint pid;
                Native.GetWindowThreadProcessId(hWnd, out pid);
                if (pid == 0 || pid == myPid) return true;

                var clsSb = new StringBuilder(128);
                Native.GetClassName(hWnd, clsSb, clsSb.Capacity);
                string cls = clsSb.ToString();
                if (IgnoredWindowClasses.Contains(cls)) return true;

                Native.RECT rc;
                if (!Native.GetWindowRect(hWnd, out rc)) return true;
                var winRect = Rectangle.FromLTRB(rc.Left, rc.Top, rc.Right, rc.Bottom);
                var inter = Rectangle.Intersect(winRect, targetBounds);
                if (inter.Width < 160 || inter.Height < 100) return true;

                string procName = GetProcessNameSafe(pid);
                if (!IsCandidateApp(procName, extraApps, excludedApps)) return true;

                // 1) True fullscreen window covering all 4 edges (catches muted fullscreen video, ignores maximized windows with taskbar)
                bool coversAllEdges =
                    winRect.Left <= targetBounds.Left + 2 &&
                    winRect.Top <= targetBounds.Top + 2 &&
                    winRect.Right >= targetBounds.Right - 2 &&
                    winRect.Bottom >= targetBounds.Bottom - 2;

                if (coversAllEdges)
                {
                    if (debugLines != null) debugLines.Add("MATCH_FULLSCREEN: " + procName + " rect=" + winRect);
                    foundApp = procName;
                    foundFs = true;
                    return false;
                }

                // 2) Visible window on target monitor for a video/browser app currently playing audio
                if (matchingVideoAudioApps.Contains(procName))
                {
                    if (debugLines != null) debugLines.Add("MATCH_AUDIO_WIN: " + procName + " rect=" + winRect + " inter=" + inter);
                    foundApp = procName;
                    foundFs = false;
                    if (debugLines == null) return false;
                }

                return true;
            }, IntPtr.Zero);

            isFullscreen = foundFs;
            return foundApp;
        }
    }

    class BlackCurtainForm : Form
    {
        public event Action UserDismissed;
        private bool _cursorHidden = false;

        public BlackCurtainForm()
        {
            FormBorderStyle = FormBorderStyle.None;
            BackColor = Color.Black;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.Manual;
            TopMost = true;
            DoubleBuffered = false;
            Cursor = Cursors.Default;
        }

        protected override bool ShowWithoutActivation { get { return true; } }

        protected override CreateParams CreateParams
        {
            get
            {
                var cp = base.CreateParams;
                cp.ExStyle |= Native.WS_EX_TOPMOST | Native.WS_EX_TOOLWINDOW | Native.WS_EX_NOACTIVATE;
                return cp;
            }
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            int noRound = Native.DWMWCP_DONOTROUND;
            try { Native.DwmSetWindowAttribute(Handle, Native.DWMWA_WINDOW_CORNER_PREFERENCE, ref noRound, sizeof(int)); } catch { }
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (UserDismissed != null) UserDismissed();
        }

        public void ShowOnBounds(Rectangle bounds)
        {
            Bounds = bounds;
            if (!Visible) Show();
            Native.SetWindowPos(Handle, Native.HWND_TOPMOST, bounds.X, bounds.Y, bounds.Width, bounds.Height,
                Native.SWP_NOACTIVATE | Native.SWP_SHOWWINDOW);
            if (!_cursorHidden)
            {
                Cursor.Hide();
                _cursorHidden = true;
            }
        }

        public void HideCurtain()
        {
            if (_cursorHidden)
            {
                Cursor.Show();
                _cursorHidden = false;
            }
            if (Visible) Hide();
        }
    }

    class HotkeyWindow : Form
    {
        public event Action HotkeyPressed;
        private const int HOTKEY_ID = 1001;

        public HotkeyWindow()
        {
            ShowInTaskbar = false;
            WindowState = FormWindowState.Minimized;
            CreateHandle();
            Native.RegisterHotKey(Handle, HOTKEY_ID, Native.MOD_CONTROL | Native.MOD_ALT | Native.MOD_NOREPEAT, (uint)Keys.H);
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == Native.WM_HOTKEY && m.WParam.ToInt32() == HOTKEY_ID)
            {
                if (HotkeyPressed != null) HotkeyPressed();
            }
            base.WndProc(ref m);
        }

        protected override void Dispose(bool disposing)
        {
            if (IsHandleCreated) Native.UnregisterHotKey(Handle, HOTKEY_ID);
            base.Dispose(disposing);
        }
    }

    class Settings
    {
        public int TimeoutMinutes = 5;
        public bool SingleScreenOnAC = true;
        public bool KeepAwake = true;
        public bool SkipDuringVideo = true;
        public bool Paused = false;
        public string TargetMonitor = "auto";
        public string Language = "auto";
        public string ExtraVideoAppsRaw = "";
        public string ExcludedAppsRaw = "";

        public HashSet<string> ExtraVideoApps = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        public HashSet<string> ExcludedApps = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        private static string FilePath
        {
            get { return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "settings.ini"); }
        }

        private static HashSet<string> ParseList(string raw)
        {
            var set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if (string.IsNullOrWhiteSpace(raw)) return set;
            foreach (var part in raw.Split(new[] { ',', ';', '|' }, StringSplitOptions.RemoveEmptyEntries))
            {
                var name = part.Trim();
                if (name.EndsWith(".exe", StringComparison.OrdinalIgnoreCase)) name = name.Substring(0, name.Length - 4);
                if (name.Length > 0) set.Add(name);
            }
            return set;
        }

        public static Settings Load()
        {
            var s = new Settings();
            try
            {
                if (File.Exists(FilePath))
                {
                    foreach (var raw in File.ReadAllLines(FilePath))
                    {
                        var line = raw.Trim();
                        if (line.Length == 0 || line.StartsWith("#") || line.StartsWith(";")) continue;
                        int idx = line.IndexOf('=');
                        if (idx <= 0) continue;
                        string k = line.Substring(0, idx).Trim();
                        string v = line.Substring(idx + 1).Trim();
                        int n; bool b;
                        if (k == "TimeoutMinutes" && int.TryParse(v, out n) && n >= 1 && n <= 120) s.TimeoutMinutes = n;
                        else if (k == "SingleScreenOnAC" && bool.TryParse(v, out b)) s.SingleScreenOnAC = b;
                        else if ((k == "KeepAwake" || k == "KeepExternalAwake") && bool.TryParse(v, out b)) s.KeepAwake = b;
                        else if (k == "SkipDuringVideo" && bool.TryParse(v, out b)) s.SkipDuringVideo = b;
                        else if (k == "Paused" && bool.TryParse(v, out b)) s.Paused = b;
                        else if (k == "TargetMonitor" && v.Length > 0) s.TargetMonitor = v;
                        else if (k == "Language" && v.Length > 0) s.Language = v;
                        else if (k == "ExtraVideoApps") s.ExtraVideoAppsRaw = v;
                        else if (k == "ExcludedApps") s.ExcludedAppsRaw = v;
                    }
                }
            }
            catch { }
            s.ExtraVideoApps = ParseList(s.ExtraVideoAppsRaw);
            s.ExcludedApps = ParseList(s.ExcludedAppsRaw);
            return s;
        }

        public void Save()
        {
            try
            {
                File.WriteAllLines(FilePath, new[]
                {
                    "TimeoutMinutes=" + TimeoutMinutes,
                    "SingleScreenOnAC=" + SingleScreenOnAC,
                    "KeepAwake=" + KeepAwake,
                    "SkipDuringVideo=" + SkipDuringVideo,
                    "Paused=" + Paused,
                    "TargetMonitor=" + TargetMonitor,
                    "Language=" + Language,
                    "ExtraVideoApps=" + ExtraVideoAppsRaw,
                    "ExcludedApps=" + ExcludedAppsRaw
                });
            }
            catch { }
        }
    }

    static class AutoStart
    {
        private const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
        private const string AppName = "OledCurtain";

        public static bool IsEnabled()
        {
            try
            {
                using (var key = Registry.CurrentUser.OpenSubKey(RunKey, false))
                {
                    return key != null && key.GetValue(AppName) != null;
                }
            }
            catch { return false; }
        }

        public static void SetEnabled(bool enable)
        {
            try
            {
                using (var key = Registry.CurrentUser.OpenSubKey(RunKey, true))
                {
                    if (key == null) return;
                    if (enable) key.SetValue(AppName, "\"" + Application.ExecutablePath + "\"");
                    else key.DeleteValue(AppName, false);
                }
            }
            catch { }
        }
    }

    class TrayApp : ApplicationContext
    {
        private NotifyIcon _tray;
        private Icon _icon;
        private BlackCurtainForm _curtain;
        private HotkeyWindow _hotkey;
        private System.Windows.Forms.Timer _timer;
        private Settings _cfg;
        private ToolStripMenuItem _miStatus;
        private ToolStripMenuItem _miToggleCurtain;
        private ToolStripMenuItem _miTargetMenu;
        private ToolStripMenuItem _miPause;
        private ToolStripMenuItem _miSingleOnAC;
        private ToolStripMenuItem _miKeepAwake;
        private ToolStripMenuItem _miSkipVideo;
        private ToolStripMenuItem _miAutoStart;
        private Dictionary<int, ToolStripMenuItem> _timeoutItems = new Dictionary<int, ToolStripMenuItem>();

        private DateTime _lastTargetActive = DateTime.UtcNow;
        private Point _lastCursorPos = Point.Empty;
        private uint _lastInputTick = 0;
        private bool _manualBlank = false;
        private DateTime _manualBlankAt = DateTime.MinValue;
        private bool _keepAwakeActive = false;
        private string _targetGdi = null;
        private Rectangle _targetBounds = Rectangle.Empty;
        private DateTime _lastDisplayProbe = DateTime.MinValue;
        private int _tickCount = 0;
        private int _videoHitStreak = 0;
        private string _activeVideoApp = null;
        private bool _activeVideoFs = false;

        public TrayApp()
        {
            _cfg = Settings.Load();
            L.Init(_cfg.Language);
            _lastCursorPos = Cursor.Position;
            _lastInputTick = Native.GetLastInputTick();

            _curtain = new BlackCurtainForm();
            _curtain.UserDismissed += OnWakeRequested;

            _hotkey = new HotkeyWindow();
            _hotkey.HotkeyPressed += ToggleCurtainManual;

            _icon = CreateTrayIcon();
            _tray = new NotifyIcon
            {
                Icon = _icon,
                Visible = true,
                Text = "OledCurtain"
            };
            _tray.ContextMenuStrip = BuildMenu();
            _tray.DoubleClick += (s, e) => ToggleCurtainManual();

            SystemEvents.DisplaySettingsChanged += (s, e) =>
            {
                _lastDisplayProbe = DateTime.MinValue;
                RefreshDisplayTarget();
                if (!ShouldAutoManage(Native.GetMonitorCount(), Native.IsAcOnline()) && !_manualBlank)
                {
                    HideCurtainInternal();
                }
            };

            _timer = new System.Windows.Forms.Timer { Interval = 250 };
            _timer.Tick += OnTick;
            _timer.Start();

            RefreshDisplayTarget();
            UpdateKeepAwake(Native.GetMonitorCount(), Native.IsAcOnline());
            UpdateMenuState();
            _tray.ShowBalloonTip(3000,
                L.T("OledCurtain 已启动", "OledCurtain started"),
                L.T("闲置 " + _cfg.TimeoutMinutes + " 分钟仅熄灭目标 OLED 屏，保持后台运行。\n快捷键：Ctrl+Alt+H",
                    "Blanks only the target OLED display after " + _cfg.TimeoutMinutes + " min idle.\nHotkey: Ctrl+Alt+H"),
                ToolTipIcon.Info);
        }

        private bool ShouldAutoManage(int monCount, bool isAC)
        {
            return (monCount >= 2) || (isAC && _cfg.SingleScreenOnAC);
        }

        private Icon CreateTrayIcon()
        {
            using (var bmp = new Bitmap(32, 32))
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                using (var bg = new SolidBrush(Color.FromArgb(24, 24, 30)))
                using (var pen = new Pen(Color.FromArgb(140, 200, 255), 2.5f))
                {
                    g.FillRectangle(bg, 3, 5, 26, 18);
                    g.DrawRectangle(pen, 3, 5, 26, 18);
                    g.DrawLine(pen, 1, 26, 31, 26);
                }
                using (var crescent = new SolidBrush(Color.FromArgb(140, 200, 255)))
                {
                    g.FillEllipse(crescent, 11, 9, 10, 10);
                }
                using (var cut = new SolidBrush(Color.FromArgb(24, 24, 30)))
                {
                    g.FillEllipse(cut, 14, 8, 9, 9);
                }
                IntPtr hIcon = bmp.GetHicon();
                try { return (Icon)Icon.FromHandle(hIcon).Clone(); }
                finally { Native.DestroyIcon(hIcon); }
            }
        }

        private void RebuildTargetMenu()
        {
            _miTargetMenu.DropDownItems.Clear();
            var miAuto = new ToolStripMenuItem(L.T("自动（内置屏 / 主屏）", "Auto (Internal / Primary)"))
            {
                Checked = string.Equals(_cfg.TargetMonitor, "auto", StringComparison.OrdinalIgnoreCase)
            };
            miAuto.Click += (s, e) =>
            {
                _cfg.TargetMonitor = "auto";
                _cfg.Save();
                HideCurtainInternal();
                RefreshDisplayTarget();
                UpdateMenuState();
            };
            _miTargetMenu.DropDownItems.Add(miAuto);
            _miTargetMenu.DropDownItems.Add(new ToolStripSeparator());

            foreach (var mon in Native.ListMonitors())
            {
                string dev = mon.DeviceName;
                string label = string.Format("{0} ({1}x{2}){3}", dev, mon.Bounds.Width, mon.Bounds.Height,
                    mon.IsPrimary ? L.T(" [主屏]", " [Primary]") : "");
                var item = new ToolStripMenuItem(label)
                {
                    Checked = string.Equals(_cfg.TargetMonitor, dev, StringComparison.OrdinalIgnoreCase)
                };
                item.Click += (s, e) =>
                {
                    _cfg.TargetMonitor = dev;
                    _cfg.Save();
                    HideCurtainInternal();
                    RefreshDisplayTarget();
                    UpdateMenuState();
                };
                _miTargetMenu.DropDownItems.Add(item);
            }
        }

        private ContextMenuStrip BuildMenu()
        {
            var menu = new ContextMenuStrip();
            _miStatus = new ToolStripMenuItem("...") { Enabled = false };
            menu.Items.Add(_miStatus);
            menu.Items.Add(new ToolStripSeparator());

            _miToggleCurtain = new ToolStripMenuItem(L.T("立即黑屏 / 唤醒 (Ctrl+Alt+H)", "Blank / Wake now (Ctrl+Alt+H)"));
            _miToggleCurtain.Click += (s, e) => ToggleCurtainManual();
            menu.Items.Add(_miToggleCurtain);

            _miTargetMenu = new ToolStripMenuItem(L.T("目标屏幕", "Target display"));
            _miTargetMenu.DropDownOpening += (s, e) => RebuildTargetMenu();
            RebuildTargetMenu();
            menu.Items.Add(_miTargetMenu);

            var miTimeouts = new ToolStripMenuItem(L.T("闲置超时", "Idle timeout"));
            foreach (int min in new[] { 1, 3, 5, 10, 15, 30 })
            {
                int m = min;
                var item = new ToolStripMenuItem(L.T(m + " 分钟", m + " min"));
                item.Click += (s, e) => { _cfg.TimeoutMinutes = m; _cfg.Save(); _lastTargetActive = DateTime.UtcNow; UpdateMenuState(); };
                _timeoutItems[m] = item;
                miTimeouts.DropDownItems.Add(item);
            }
            menu.Items.Add(miTimeouts);

            _miSkipVideo = new ToolStripMenuItem(L.T("播放视频时不黑屏", "Skip while video is playing"));
            _miSkipVideo.Click += (s, e) =>
            {
                _cfg.SkipDuringVideo = !_cfg.SkipDuringVideo;
                _cfg.Save();
                if (!_cfg.SkipDuringVideo) { _activeVideoApp = null; _activeVideoFs = false; _videoHitStreak = 0; }
                UpdateMenuState();
            };
            menu.Items.Add(_miSkipVideo);

            _miSingleOnAC = new ToolStripMenuItem(L.T("单屏插电时也自动纯黑", "Also auto-blank single display on AC"));
            _miSingleOnAC.Click += (s, e) =>
            {
                _cfg.SingleScreenOnAC = !_cfg.SingleScreenOnAC;
                _cfg.Save();
                bool isAC = Native.IsAcOnline();
                int mc = Native.GetMonitorCount();
                if (!ShouldAutoManage(mc, isAC) && !_manualBlank) HideCurtainInternal();
                UpdateKeepAwake(mc, isAC);
                UpdateMenuState();
            };
            menu.Items.Add(_miSingleOnAC);

            _miKeepAwake = new ToolStripMenuItem(L.T("保持唤醒不休眠不锁屏（插电/多屏）", "Keep system awake (AC / multi-monitor)"));
            _miKeepAwake.Click += (s, e) =>
            {
                _cfg.KeepAwake = !_cfg.KeepAwake;
                _cfg.Save();
                UpdateKeepAwake(Native.GetMonitorCount(), Native.IsAcOnline());
                UpdateMenuState();
            };
            menu.Items.Add(_miKeepAwake);

            _miPause = new ToolStripMenuItem(L.T("暂停自动黑屏", "Pause auto-blanking"));
            _miPause.Click += (s, e) =>
            {
                _cfg.Paused = !_cfg.Paused;
                _cfg.Save();
                if (_cfg.Paused) HideCurtainInternal();
                else _lastTargetActive = DateTime.UtcNow;
                UpdateKeepAwake(Native.GetMonitorCount(), Native.IsAcOnline());
                UpdateMenuState();
            };
            menu.Items.Add(_miPause);

            _miAutoStart = new ToolStripMenuItem(L.T("开机自动启动", "Launch at startup"));
            _miAutoStart.Click += (s, e) =>
            {
                AutoStart.SetEnabled(!AutoStart.IsEnabled());
                UpdateMenuState();
            };
            menu.Items.Add(_miAutoStart);

            menu.Items.Add(new ToolStripSeparator());
            var miExit = new ToolStripMenuItem(L.T("退出", "Exit"));
            miExit.Click += (s, e) => ExitThread();
            menu.Items.Add(miExit);
            return menu;
        }

        private void RefreshDisplayTarget()
        {
            var monitors = Native.ListMonitors();
            Native.MonitorEntry chosen = null;

            if (!string.Equals(_cfg.TargetMonitor, "auto", StringComparison.OrdinalIgnoreCase))
            {
                chosen = monitors.Find(m => string.Equals(m.DeviceName, _cfg.TargetMonitor, StringComparison.OrdinalIgnoreCase));
            }
            if (chosen == null)
            {
                string internalGdi = Native.FindInternalGdiName();
                if (!string.IsNullOrEmpty(internalGdi))
                {
                    chosen = monitors.Find(m => string.Equals(m.DeviceName, internalGdi, StringComparison.OrdinalIgnoreCase));
                }
            }
            if (chosen == null)
            {
                chosen = monitors.Find(m => m.IsPrimary) ?? (monitors.Count > 0 ? monitors[0] : null);
            }

            if (chosen != null)
            {
                _targetGdi = chosen.DeviceName;
                _targetBounds = chosen.Bounds;
            }
            else
            {
                _targetGdi = null;
                _targetBounds = Rectangle.Empty;
            }
            _lastDisplayProbe = DateTime.UtcNow;
        }

        private void UpdateKeepAwake(int monCount, bool isAC)
        {
            bool shouldKeep = _cfg.KeepAwake && !_cfg.Paused && ShouldAutoManage(monCount, isAC);
            if (shouldKeep != _keepAwakeActive)
            {
                Native.SetThreadExecutionState(shouldKeep
                    ? (Native.ES_CONTINUOUS | Native.ES_SYSTEM_REQUIRED | Native.ES_DISPLAY_REQUIRED)
                    : Native.ES_CONTINUOUS);
                _keepAwakeActive = shouldKeep;
            }
        }

        private void ShowCurtainInternal(bool manual)
        {
            RefreshDisplayTarget();
            if (_targetBounds.IsEmpty) return;
            _manualBlank = manual;
            if (manual) _manualBlankAt = DateTime.UtcNow;
            _lastCursorPos = Cursor.Position;
            _lastInputTick = Native.GetLastInputTick();
            _curtain.ShowOnBounds(_targetBounds);
            UpdateMenuState();
        }

        private void HideCurtainInternal()
        {
            _manualBlank = false;
            _curtain.HideCurtain();
            _lastTargetActive = DateTime.UtcNow;
            _lastCursorPos = Cursor.Position;
            _lastInputTick = Native.GetLastInputTick();
            UpdateMenuState();
        }

        private void ToggleCurtainManual()
        {
            if (_curtain.Visible) HideCurtainInternal();
            else ShowCurtainInternal(true);
        }

        private void OnWakeRequested()
        {
            if (_manualBlank && (DateTime.UtcNow - _manualBlankAt).TotalSeconds < 1.0) return;
            HideCurtainInternal();
        }

        private void OnTick(object sender, EventArgs e)
        {
            _tickCount++;
            if ((DateTime.UtcNow - _lastDisplayProbe).TotalSeconds >= 5)
            {
                RefreshDisplayTarget();
            }

            int monCount = Native.GetMonitorCount();
            bool isAC = Native.IsAcOnline();
            bool autoManage = ShouldAutoManage(monCount, isAC);
            UpdateKeepAwake(monCount, isAC);

            Point cur = Cursor.Position;
            bool cursorMoved = (cur != _lastCursorPos);
            _lastCursorPos = cur;
            bool cursorOnTarget = !_targetBounds.IsEmpty && _targetBounds.Contains(cur);

            uint inputTick = Native.GetLastInputTick();
            bool anyNewInput = (inputTick != _lastInputTick);
            _lastInputTick = inputTick;

            if (!_curtain.Visible)
            {
                if (cursorMoved && cursorOnTarget)
                {
                    _lastTargetActive = DateTime.UtcNow;
                }
                else if (anyNewInput && !string.IsNullOrEmpty(_targetGdi))
                {
                    string fgGdi = Native.GetForegroundMonitorGdi();
                    if (monCount < 2 || string.Equals(fgGdi, _targetGdi, StringComparison.OrdinalIgnoreCase))
                    {
                        _lastTargetActive = DateTime.UtcNow;
                    }
                }

                if (_cfg.SkipDuringVideo && !_cfg.Paused && (_tickCount % 8 == 0))
                {
                    IntPtr ownHwnd = _curtain.IsHandleCreated ? _curtain.Handle : IntPtr.Zero;
                    bool isFs;
                    string hit = VideoDetector.DetectVideoOnMonitor(_targetBounds, ownHwnd, _cfg.ExtraVideoApps, _cfg.ExcludedApps, out isFs);
                    if (!string.IsNullOrEmpty(hit))
                    {
                        _videoHitStreak++;
                        if (_videoHitStreak >= 2 || isFs)
                        {
                            _activeVideoApp = hit;
                            _activeVideoFs = isFs;
                            _lastTargetActive = DateTime.UtcNow;
                        }
                    }
                    else
                    {
                        _videoHitStreak = 0;
                        _activeVideoApp = null;
                        _activeVideoFs = false;
                    }
                }
                else if (!_cfg.SkipDuringVideo)
                {
                    _videoHitStreak = 0;
                    _activeVideoApp = null;
                    _activeVideoFs = false;
                }
            }
            else
            {
                bool inManualGrace = _manualBlank && (DateTime.UtcNow - _manualBlankAt).TotalSeconds < 1.0;
                if (!inManualGrace && ((cursorMoved && cursorOnTarget) || (monCount < 2 && anyNewInput)))
                {
                    OnWakeRequested();
                    return;
                }
                if (!autoManage && !_manualBlank)
                {
                    HideCurtainInternal();
                    return;
                }
                if (_tickCount % 12 == 0)
                {
                    Native.SetWindowPos(_curtain.Handle, Native.HWND_TOPMOST,
                        _targetBounds.X, _targetBounds.Y, _targetBounds.Width, _targetBounds.Height,
                        Native.SWP_NOACTIVATE | Native.SWP_SHOWWINDOW);
                }
                return;
            }

            if (_cfg.Paused) return;
            if (!autoManage) { _lastTargetActive = DateTime.UtcNow; return; }
            if (_cfg.SkipDuringVideo && !string.IsNullOrEmpty(_activeVideoApp))
            {
                _lastTargetActive = DateTime.UtcNow;
                if (_tickCount % 16 == 0) UpdateMenuState();
                return;
            }

            double idleSec = (DateTime.UtcNow - _lastTargetActive).TotalSeconds;
            if (idleSec >= _cfg.TimeoutMinutes * 60.0)
            {
                ShowCurtainInternal(false);
            }
            else if (_tickCount % 20 == 0)
            {
                UpdateMenuState();
            }
        }

        private string FormatVideoLabel()
        {
            if (string.IsNullOrEmpty(_activeVideoApp)) return "";
            return _activeVideoFs ? L.T("全屏 ", "fullscreen ") + _activeVideoApp : _activeVideoApp;
        }

        private void UpdateMenuState()
        {
            if (_miStatus == null) return;
            int monCount = Native.GetMonitorCount();
            bool isAC = Native.IsAcOnline();
            bool autoManage = ShouldAutoManage(monCount, isAC);
            string modeTag = monCount >= 2 ? L.T("多屏", "Multi") : (isAC ? L.T("单屏插电", "Single AC") : L.T("单屏电池", "Battery"));
            string status;
            if (_curtain.Visible)
                status = L.T("目标屏已熄灭（" + modeTag + " · Ctrl+Alt+H 唤醒）", "Display blanked (" + modeTag + " - Ctrl+Alt+H to wake)");
            else if (_cfg.Paused)
                status = L.T("已暂停自动黑屏（" + modeTag + "）", "Paused (" + modeTag + ")");
            else if (!autoManage)
                status = L.T("单屏电池模式（交由系统省电）", "Single display on battery (OS power rules)");
            else if (_cfg.SkipDuringVideo && !string.IsNullOrEmpty(_activeVideoApp))
                status = L.T("检测到视频播放 (" + FormatVideoLabel() + ")，暂不熄屏",
                    "Video active (" + FormatVideoLabel() + ") - skipping");
            else
            {
                int rem = Math.Max(0, (int)Math.Ceiling(_cfg.TimeoutMinutes * 60.0 - (DateTime.UtcNow - _lastTargetActive).TotalSeconds));
                status = L.T(
                    string.Format("{0} | 约 {1}分{2:00}秒 后熄屏", modeTag, rem / 60, rem % 60),
                    string.Format("{0} | Blanks in {1}:{2:00}", modeTag, rem / 60, rem % 60));
            }
            _miStatus.Text = status;
            _miToggleCurtain.Text = _curtain.Visible
                ? L.T("唤醒目标屏 (Ctrl+Alt+H)", "Wake display (Ctrl+Alt+H)")
                : L.T("立即黑掉目标屏 (Ctrl+Alt+H)", "Blank display now (Ctrl+Alt+H)");
            _miPause.Checked = _cfg.Paused;
            _miSkipVideo.Checked = _cfg.SkipDuringVideo;
            _miSingleOnAC.Checked = _cfg.SingleScreenOnAC;
            _miKeepAwake.Checked = _cfg.KeepAwake;
            _miAutoStart.Checked = AutoStart.IsEnabled();
            foreach (var kv in _timeoutItems) kv.Value.Checked = (kv.Key == _cfg.TimeoutMinutes);

            string tip;
            if (_curtain.Visible) tip = L.T("OledCurtain：已熄灭", "OledCurtain: Blanked");
            else if (_cfg.SkipDuringVideo && !string.IsNullOrEmpty(_activeVideoApp))
                tip = L.T("OledCurtain：视频中 (", "OledCurtain: Video (") + FormatVideoLabel() + ")";
            else tip = string.Format("OledCurtain ({0}) - {1}m", modeTag, _cfg.TimeoutMinutes);
            _tray.Text = tip.Length > 63 ? tip.Substring(0, 63) : tip;
        }

        protected override void ExitThreadCore()
        {
            if (_timer != null) { _timer.Stop(); _timer.Dispose(); }
            if (_keepAwakeActive) Native.SetThreadExecutionState(Native.ES_CONTINUOUS);
            if (_curtain != null) { _curtain.HideCurtain(); _curtain.Dispose(); }
            if (_hotkey != null) _hotkey.Dispose();
            if (_tray != null) { _tray.Visible = false; _tray.Dispose(); }
            if (_icon != null) _icon.Dispose();
            base.ExitThreadCore();
        }
    }

    static class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            if (args != null && args.Length >= 2 && args[0] == "--probe")
            {
                try { Native.SetProcessDpiAwarenessContext(Native.DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2); }
                catch { try { Native.SetProcessDPIAware(); } catch { } }
                var cfg = Settings.Load();
                var lines = new List<string>();
                var monitors = Native.ListMonitors();
                string internalGdi = Native.FindInternalGdiName();
                lines.Add("INTERNAL_GDI: " + (internalGdi ?? "(none)"));
                foreach (var m in monitors)
                {
                    lines.Add(string.Format("MON: {0} bounds={1} primary={2}", m.DeviceName, m.Bounds, m.IsPrimary));
                }
                Native.MonitorEntry target = null;
                if (!string.Equals(cfg.TargetMonitor, "auto", StringComparison.OrdinalIgnoreCase))
                    target = monitors.Find(m => string.Equals(m.DeviceName, cfg.TargetMonitor, StringComparison.OrdinalIgnoreCase));
                if (target == null && !string.IsNullOrEmpty(internalGdi))
                    target = monitors.Find(m => string.Equals(m.DeviceName, internalGdi, StringComparison.OrdinalIgnoreCase));
                if (target == null)
                    target = monitors.Find(m => m.IsPrimary) ?? (monitors.Count > 0 ? monitors[0] : null);
                lines.Add("TARGET: " + (target != null ? (target.DeviceName + " " + target.Bounds) : "(none)"));
                lines.Add("IS_AC: " + Native.IsAcOnline());
                if (target != null)
                {
                    bool isFs;
                    string hit = VideoDetector.DetectVideoOnMonitor(target.Bounds, IntPtr.Zero, cfg.ExtraVideoApps, cfg.ExcludedApps, out isFs, lines);
                    lines.Add("VIDEO_RESULT: " + (hit != null ? ((isFs ? "fullscreen " : "") + hit) : "(none)"));
                }
                File.WriteAllLines(args[1], lines, Encoding.UTF8);
                return;
            }

            bool createdNew;
            using (var mutex = new Mutex(true, "Local\\OledCurtain_Singleton", out createdNew))
            {
                if (!createdNew) return;
                try { Native.SetProcessDpiAwarenessContext(Native.DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2); }
                catch { try { Native.SetProcessDPIAware(); } catch { } }
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new TrayApp());
            }
        }
    }
}
