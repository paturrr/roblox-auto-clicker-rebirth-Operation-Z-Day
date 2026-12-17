using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace RobloxAutoClicker
{
    internal static class NativeMethods
    {
        public const int WM_HOTKEY = 0x0312;
        public const uint MOD_ALT = 0x0001;
        public const uint MOD_CONTROL = 0x0002;
        public const uint MOD_SHIFT = 0x0004;
        public const uint MOD_NOREPEAT = 0x4000;

        public const uint VK_V = 0x56;
        public const uint VK_1 = 0x31;
        public const uint VK_2 = 0x32;
        public const uint VK_3 = 0x33;
        public const uint VK_4 = 0x34;
        public const int VK_MENU = 0x12;

        public const uint INPUT_MOUSE = 0;
        public const uint MOUSEEVENTF_MOVE = 0x0001;
        public const uint MOUSEEVENTF_LEFTDOWN = 0x0002;
        public const uint MOUSEEVENTF_LEFTUP = 0x0004;
        public const uint MOUSEEVENTF_RIGHTDOWN = 0x0008;
        public const uint MOUSEEVENTF_RIGHTUP = 0x0010;

        public const uint WM_MOUSEMOVE = 0x0200;
        public const uint WM_LBUTTONDOWN = 0x0201;
        public const uint WM_LBUTTONUP = 0x0202;
        public const uint WM_RBUTTONDOWN = 0x0204;
        public const uint WM_RBUTTONUP = 0x0205;
        public static readonly IntPtr MK_LBUTTON = (IntPtr)0x0001;
        public static readonly IntPtr MK_RBUTTON = (IntPtr)0x0002;

        [StructLayout(LayoutKind.Sequential)]
        public struct POINT
        {
            public int X;
            public int Y;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct RECT
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct INPUT
        {
            public uint type;
            public InputUnion U;
        }

        [StructLayout(LayoutKind.Explicit)]
        public struct InputUnion
        {
            [FieldOffset(0)]
            public MOUSEINPUT mi;
            [FieldOffset(0)]
            public KEYBDINPUT ki;
            [FieldOffset(0)]
            public HARDWAREINPUT hi;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct MOUSEINPUT
        {
            public int dx;
            public int dy;
            public uint mouseData;
            public uint dwFlags;
            public uint time;
            public IntPtr dwExtraInfo;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct KEYBDINPUT
        {
            public ushort wVk;
            public ushort wScan;
            public uint dwFlags;
            public uint time;
            public IntPtr dwExtraInfo;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct HARDWAREINPUT
        {
            public uint uMsg;
            public ushort wParamL;
            public ushort wParamH;
        }

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern uint SendInput(uint nInputs, INPUT[] pInputs, int cbSize);

        [DllImport("user32.dll")]
        public static extern short GetAsyncKeyState(int vKey);

        [DllImport("user32.dll")]
        public static extern bool SetCursorPos(int X, int Y);

        [DllImport("user32.dll")]
        public static extern bool GetCursorPos(out POINT lpPoint);

        [DllImport("user32.dll")]
        public static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll", SetLastError = true)]
        public static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

        [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        public static extern int GetWindowText(IntPtr hWnd, StringBuilder lpString, int nMaxCount);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool GetClientRect(IntPtr hWnd, out RECT lpRect);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool ClientToScreen(IntPtr hWnd, ref POINT lpPoint);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool ScreenToClient(IntPtr hWnd, ref POINT lpPoint);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool PostMessage(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll")]
        public static extern bool IsWindow(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern bool SetProcessDPIAware();

        [DllImport("user32.dll")]
        public static extern bool SetProcessDpiAwarenessContext(IntPtr dpiContext);

        public static void EnablePerMonitorDpiAwareness()
        {
            try
            {
                // DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 = -4
                if (SetProcessDpiAwarenessContext((IntPtr)(-4)))
                {
                    return;
                }
                // DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE = -3
                if (SetProcessDpiAwarenessContext((IntPtr)(-3)))
                {
                    return;
                }
            }
            catch
            {
                // Fallback for older Windows
            }
            SetProcessDPIAware();
        }

        [DllImport("winmm.dll")]
        public static extern uint timeBeginPeriod(uint uPeriod);

        [DllImport("winmm.dll")]
        public static extern uint timeEndPeriod(uint uPeriod);

        public static void SendMouseFlags(uint flags)
        {
            INPUT[] inputs = new INPUT[1];
            inputs[0].type = INPUT_MOUSE;
            inputs[0].U.mi.dwFlags = flags;
            SendInput(1, inputs, Marshal.SizeOf(typeof(INPUT)));
        }

        public static void MoveCursorAndNudge(int x, int y)
        {
            SetCursorPos(x, y);
            // Tiny relative move event so Roblox UI reliably registers hover at the new coordinates
            INPUT[] moves = new INPUT[2];
            moves[0].type = INPUT_MOUSE;
            moves[0].U.mi.dwFlags = MOUSEEVENTF_MOVE;
            moves[0].U.mi.dx = 1;
            moves[0].U.mi.dy = 0;
            moves[1].type = INPUT_MOUSE;
            moves[1].U.mi.dwFlags = MOUSEEVENTF_MOVE;
            moves[1].U.mi.dx = -1;
            moves[1].U.mi.dy = 0;
            SendInput(2, moves, Marshal.SizeOf(typeof(INPUT)));
        }

        public static bool IsRobloxWindow(IntPtr hWnd)
        {
            if (hWnd == IntPtr.Zero)
            {
                return false;
            }

            try
            {
                uint pid;
                GetWindowThreadProcessId(hWnd, out pid);
                if (pid != 0)
                {
                    using (Process proc = Process.GetProcessById((int)pid))
                    {
                        string name = proc.ProcessName;
                        if (string.Equals(name, "RobloxPlayerBeta", StringComparison.OrdinalIgnoreCase) ||
                            string.Equals(name, "RobloxPlayerLauncher", StringComparison.OrdinalIgnoreCase))
                        {
                            return true;
                        }
                        return false;
                    }
                }
            }
            catch
            {
                // Fallback only if process lookup fails (e.g. elevated process)
                StringBuilder sb = new StringBuilder(128);
                GetWindowText(hWnd, sb, sb.Capacity);
                string title = sb.ToString();
                return string.Equals(title, "Roblox", StringComparison.OrdinalIgnoreCase);
            }

            return false;
        }

        public static IntPtr FindRobloxWindow()
        {
            string[] names = new string[] { "RobloxPlayerBeta", "RobloxPlayerLauncher" };
            foreach (string procName in names)
            {
                try
                {
                    Process[] procs = Process.GetProcessesByName(procName);
                    foreach (Process proc in procs)
                    {
                        try
                        {
                            IntPtr h = proc.MainWindowHandle;
                            if (h != IntPtr.Zero && IsWindow(h))
                            {
                                return h;
                            }
                        }
                        finally
                        {
                            proc.Dispose();
                        }
                    }
                }
                catch
                {
                    // Ignore process access errors
                }
            }
            return IntPtr.Zero;
        }

        public static IntPtr MakeLParam(int x, int y)
        {
            return (IntPtr)(((y & 0xFFFF) << 16) | (x & 0xFFFF));
        }

        public static bool TryGetClientScreenRect(IntPtr hWnd, out Rectangle rect)
        {
            rect = Rectangle.Empty;
            if (hWnd == IntPtr.Zero)
            {
                return false;
            }

            RECT cr;
            if (!GetClientRect(hWnd, out cr))
            {
                return false;
            }

            int width = cr.Right - cr.Left;
            int height = cr.Bottom - cr.Top;
            if (width < 200 || height < 200)
            {
                return false;
            }

            POINT pt = new POINT();
            pt.X = cr.Left;
            pt.Y = cr.Top;
            if (!ClientToScreen(hWnd, ref pt))
            {
                return false;
            }

            rect = new Rectangle(pt.X, pt.Y, width, height);
            return true;
        }
    }

    internal static class RebirthDetector
    {
        // Normalized regions measured from the game's UI (works across resolutions/window sizes)
        public const double BottomX0 = 0.600;
        public const double BottomY0 = 0.755;
        public const double BottomX1 = 0.720;
        public const double BottomY1 = 0.950;

        public const double PopupX0 = 0.386;
        public const double PopupY0 = 0.662;
        public const double PopupX1 = 0.614;
        public const double PopupY1 = 0.725;

        public const double RushX0 = 0.785;
        public const double RushY0 = 0.690;
        public const double RushX1 = 0.900;
        public const double RushY1 = 0.805;

        public const double DailyCloseX0 = 0.752;
        public const double DailyCloseY0 = 0.250;
        public const double DailyCloseX1 = 0.828;
        public const double DailyCloseY1 = 0.296;

        public const double ProfileCloseX0 = 0.662;
        public const double ProfileCloseY0 = 0.184;
        public const double ProfileCloseX1 = 0.735;
        public const double ProfileCloseY1 = 0.226;

        public const double SafeTrainX = 0.500;
        public const double SafeTrainY = 0.420;

        public const double GoldThreshold = 0.40;
        public const double RushThreshold = 0.04;
        public const double RushCustomThreshold = 0.45;
        public const double CloseThreshold = 0.45;

        public static bool IsGoldRebirthColor(Color c)
        {
            // Matches the gold/ochre REBIRTH! button (~RGB 148-165, 119-135, 50-65) plus hover brightening
            int rg = c.R - c.G;
            int gb = c.G - c.B;
            return c.R >= 115 && c.R <= 240 &&
                   c.G >= 95 && c.G <= 215 &&
                   c.B >= 20 && c.B <= 105 &&
                   rg >= 8 && rg <= 60 &&
                   gb >= 40;
        }

        public static bool IsStrengthRushReadyColor(Color c)
        {
            // Matches the exact terracotta/orange STRENGTH RUSH button (~RGB 170-185, 72-93, 27-49) plus hover brightening.
            // Rejects gold Rebirth buttons (R-G <= 55), dark ON timer, and yellow/blue/green background UI.
            int rg = c.R - c.G;
            int gb = c.G - c.B;
            return c.R >= 140 && c.R <= 235 &&
                   c.G >= 55 && c.G <= 125 &&
                   c.B >= 15 && c.B <= 75 &&
                   rg >= 60 &&
                   gb >= 20;
        }

        public static bool IsCloseRedColor(Color c)
        {
            // Matches the bright red CLOSE button (~RGB 188-244, 59-78, 49-79) on Daily Reward & Profile popups.
            return c.R >= 175 && c.G <= 95 && c.B <= 90 && (c.R - c.G) >= 100 && (c.R - c.B) >= 100;
        }

        public static Rectangle GetNormalizedRect(Rectangle clientRect, double x0, double y0, double x1, double y1)
        {
            int left = clientRect.Left + (int)Math.Round(clientRect.Width * x0);
            int top = clientRect.Top + (int)Math.Round(clientRect.Height * y0);
            int right = clientRect.Left + (int)Math.Round(clientRect.Width * x1);
            int bottom = clientRect.Top + (int)Math.Round(clientRect.Height * y1);
            int w = Math.Max(4, right - left);
            int h = Math.Max(4, bottom - top);
            return new Rectangle(left, top, w, h);
        }

        public static Rectangle GetCenteredRect(Point center, int halfW, int halfH)
        {
            return new Rectangle(center.X - halfW, center.Y - halfH, halfW * 2, halfH * 2);
        }

        public static double ComputeColorRatioFromBitmap(Bitmap bmp, Rectangle region, Func<Color, bool> predicate)
        {
            Rectangle clipped = Rectangle.Intersect(region, new Rectangle(0, 0, bmp.Width, bmp.Height));
            if (clipped.Width < 4 || clipped.Height < 4)
            {
                return 0.0;
            }

            const int cols = 12;
            const int rows = 8;
            int hits = 0;
            int total = 0;

            for (int r = 0; r < rows; r++)
            {
                int y = clipped.Top + (int)((clipped.Height * (r + 0.5)) / rows);
                if (y >= bmp.Height) y = bmp.Height - 1;
                for (int c = 0; c < cols; c++)
                {
                    int x = clipped.Left + (int)((clipped.Width * (c + 0.5)) / cols);
                    if (x >= bmp.Width) x = bmp.Width - 1;
                    Color px = bmp.GetPixel(x, y);
                    total++;
                    if (predicate(px))
                    {
                        hits++;
                    }
                }
            }

            return total > 0 ? ((double)hits / total) : 0.0;
        }

        public static double ComputeColorRatioOnScreen(Rectangle screenRegion, Func<Color, bool> predicate)
        {
            if (screenRegion.Width < 4 || screenRegion.Height < 4)
            {
                return 0.0;
            }

            try
            {
                using (Bitmap bmp = new Bitmap(screenRegion.Width, screenRegion.Height, PixelFormat.Format32bppArgb))
                {
                    using (Graphics g = Graphics.FromImage(bmp))
                    {
                        g.CopyFromScreen(screenRegion.Left, screenRegion.Top, 0, 0, screenRegion.Size, CopyPixelOperation.SourceCopy);
                    }
                    return ComputeColorRatioFromBitmap(bmp, new Rectangle(0, 0, bmp.Width, bmp.Height), predicate);
                }
            }
            catch
            {
                return 0.0;
            }
        }

        public static double ComputeGoldRatioFromBitmap(Bitmap bmp, Rectangle region)
        {
            return ComputeColorRatioFromBitmap(bmp, region, IsGoldRebirthColor);
        }

        public static double ComputeGoldRatioOnScreen(Rectangle screenRegion)
        {
            return ComputeColorRatioOnScreen(screenRegion, IsGoldRebirthColor);
        }

        public static double ComputeRushTargetFromBitmap(Bitmap bmp, Rectangle region, Point screenOffset, out Point centroid)
        {
            centroid = new Point(screenOffset.X + region.Left + region.Width / 2, screenOffset.Y + region.Top + region.Height / 2);
            Rectangle clipped = Rectangle.Intersect(region, new Rectangle(0, 0, bmp.Width, bmp.Height));
            if (clipped.Width < 4 || clipped.Height < 4)
            {
                return 0.0;
            }

            const int cols = 24;
            const int rows = 16;
            int hits = 0;
            int total = 0;
            long sumX = 0;
            long sumY = 0;

            for (int r = 0; r < rows; r++)
            {
                int y = clipped.Top + (int)((clipped.Height * (r + 0.5)) / rows);
                if (y >= bmp.Height) y = bmp.Height - 1;
                for (int c = 0; c < cols; c++)
                {
                    int x = clipped.Left + (int)((clipped.Width * (c + 0.5)) / cols);
                    if (x >= bmp.Width) x = bmp.Width - 1;
                    Color px = bmp.GetPixel(x, y);
                    total++;
                    if (IsStrengthRushReadyColor(px))
                    {
                        hits++;
                        sumX += x;
                        sumY += y;
                    }
                }
            }

            if (hits > 0)
            {
                centroid = new Point(screenOffset.X + (int)(sumX / hits), screenOffset.Y + (int)(sumY / hits));
            }
            return total > 0 ? ((double)hits / total) : 0.0;
        }

        public static double ComputeRushTargetOnScreen(Rectangle screenRegion, out Point centroid)
        {
            centroid = new Point(screenRegion.Left + screenRegion.Width / 2, screenRegion.Top + screenRegion.Height / 2);
            if (screenRegion.Width < 4 || screenRegion.Height < 4)
            {
                return 0.0;
            }

            try
            {
                using (Bitmap bmp = new Bitmap(screenRegion.Width, screenRegion.Height, PixelFormat.Format32bppArgb))
                {
                    using (Graphics g = Graphics.FromImage(bmp))
                    {
                        g.CopyFromScreen(screenRegion.Left, screenRegion.Top, 0, 0, screenRegion.Size, CopyPixelOperation.SourceCopy);
                    }
                    return ComputeRushTargetFromBitmap(bmp, new Rectangle(0, 0, bmp.Width, bmp.Height), screenRegion.Location, out centroid);
                }
            }
            catch
            {
                return 0.0;
            }
        }

        public static double ComputeRushRatioFromBitmap(Bitmap bmp, Rectangle region)
        {
            Point dummy;
            return ComputeRushTargetFromBitmap(bmp, region, Point.Empty, out dummy);
        }

        public static double ComputeRushRatioOnScreen(Rectangle screenRegion)
        {
            Point dummy;
            return ComputeRushTargetOnScreen(screenRegion, out dummy);
        }

        public static double ComputeCloseRatioFromBitmap(Bitmap bmp, Rectangle region)
        {
            return ComputeColorRatioFromBitmap(bmp, region, IsCloseRedColor);
        }

        public static double ComputeCloseRatioOnScreen(Rectangle screenRegion)
        {
            return ComputeColorRatioOnScreen(screenRegion, IsCloseRedColor);
        }
    }

    internal class AppConfig
    {
        public int IntervalMs = 50;
        public int CheckIntervalMs = 250;
        public int ModeIndex = 0; // 0 = Auto Train + Auto Rebirth, 1 = Auto Click Biasa
        public int MouseButtonIndex = 0; // 0 = Left, 1 = Right
        public bool OnlyWhenRobloxActive = true;
        public bool BackgroundClick = false;
        public bool AutoStrengthRush = true;
        public bool AutoClosePopups = true;
        public bool TopMost = false;
        public string MonitorDeviceName = "";
        public uint ToggleModifiers = NativeMethods.MOD_ALT;
        public uint ToggleKey = NativeMethods.VK_V;

        public bool HasCustomTrain;
        public Point CustomTrain;
        public bool HasCustomBottomRebirth;
        public Point CustomBottomRebirth;
        public bool HasCustomPopupRebirth;
        public Point CustomPopupRebirth;
        public bool HasCustomStrengthRush;
        public Point CustomStrengthRush;

        public static string GetConfigPath()
        {
            string exeDir = AppDomain.CurrentDomain.BaseDirectory;
            return Path.Combine(exeDir, "config.ini");
        }

        public void Save()
        {
            try
            {
                List<string> lines = new List<string>();
                lines.Add("IntervalMs=" + IntervalMs);
                lines.Add("CheckIntervalMs=" + CheckIntervalMs);
                lines.Add("ModeIndex=" + ModeIndex);
                lines.Add("MouseButtonIndex=" + MouseButtonIndex);
                lines.Add("OnlyWhenRobloxActive=" + (OnlyWhenRobloxActive ? "1" : "0"));
                lines.Add("BackgroundClick=" + (BackgroundClick ? "1" : "0"));
                lines.Add("AutoStrengthRush=" + (AutoStrengthRush ? "1" : "0"));
                lines.Add("AutoClosePopups=" + (AutoClosePopups ? "1" : "0"));
                lines.Add("TopMost=" + (TopMost ? "1" : "0"));
                lines.Add("MonitorDeviceName=" + (MonitorDeviceName ?? ""));
                lines.Add("ToggleModifiers=" + ToggleModifiers);
                lines.Add("ToggleKey=" + ToggleKey);
                if (HasCustomTrain)
                {
                    lines.Add("CustomTrain=" + CustomTrain.X + "," + CustomTrain.Y);
                }
                if (HasCustomBottomRebirth)
                {
                    lines.Add("CustomBottomRebirth=" + CustomBottomRebirth.X + "," + CustomBottomRebirth.Y);
                }
                if (HasCustomPopupRebirth)
                {
                    lines.Add("CustomPopupRebirth=" + CustomPopupRebirth.X + "," + CustomPopupRebirth.Y);
                }
                if (HasCustomStrengthRush)
                {
                    lines.Add("CustomStrengthRush=" + CustomStrengthRush.X + "," + CustomStrengthRush.Y);
                }
                File.WriteAllLines(GetConfigPath(), lines.ToArray(), Encoding.UTF8);
            }
            catch
            {
                // Ignore config write failures
            }
        }

        public static AppConfig Load()
        {
            AppConfig cfg = new AppConfig();
            string path = GetConfigPath();
            if (!File.Exists(path))
            {
                return cfg;
            }

            try
            {
                string[] lines = File.ReadAllLines(path, Encoding.UTF8);
                foreach (string raw in lines)
                {
                    int eq = raw.IndexOf('=');
                    if (eq <= 0) continue;
                    string key = raw.Substring(0, eq).Trim();
                    string val = raw.Substring(eq + 1).Trim();
                    int n;
                    uint un;
                    Point p;

                    if (key == "IntervalMs" && int.TryParse(val, out n) && n >= 10 && n <= 60000) cfg.IntervalMs = n;
                    else if (key == "CheckIntervalMs" && int.TryParse(val, out n) && n >= 80 && n <= 5000) cfg.CheckIntervalMs = n;
                    else if (key == "ModeIndex" && int.TryParse(val, out n) && (n == 0 || n == 1)) cfg.ModeIndex = n;
                    else if (key == "MouseButtonIndex" && int.TryParse(val, out n) && (n == 0 || n == 1)) cfg.MouseButtonIndex = n;
                    else if (key == "OnlyWhenRobloxActive") cfg.OnlyWhenRobloxActive = (val == "1");
                    else if (key == "BackgroundClick") cfg.BackgroundClick = (val == "1");
                    else if (key == "AutoStrengthRush") cfg.AutoStrengthRush = (val == "1");
                    else if (key == "AutoClosePopups") cfg.AutoClosePopups = (val == "1");
                    else if (key == "TopMost") cfg.TopMost = (val == "1");
                    else if (key == "MonitorDeviceName") cfg.MonitorDeviceName = val;
                    else if (key == "ToggleModifiers" && uint.TryParse(val, out un)) cfg.ToggleModifiers = (un & (NativeMethods.MOD_ALT | NativeMethods.MOD_CONTROL | NativeMethods.MOD_SHIFT));
                    else if (key == "ToggleKey" && uint.TryParse(val, out un) && un > 0 && un <= 0xFE) cfg.ToggleKey = un;
                    else if (key == "CustomTrain" && TryParsePoint(val, out p)) { cfg.HasCustomTrain = true; cfg.CustomTrain = p; }
                    else if (key == "CustomBottomRebirth" && TryParsePoint(val, out p)) { cfg.HasCustomBottomRebirth = true; cfg.CustomBottomRebirth = p; }
                    else if (key == "CustomPopupRebirth" && TryParsePoint(val, out p)) { cfg.HasCustomPopupRebirth = true; cfg.CustomPopupRebirth = p; }
                    else if (key == "CustomStrengthRush" && TryParsePoint(val, out p)) { cfg.HasCustomStrengthRush = true; cfg.CustomStrengthRush = p; }
                }
            }
            catch
            {
                // Ignore corrupted config
            }
            return cfg;
        }

        private static bool TryParsePoint(string s, out Point pt)
        {
            pt = Point.Empty;
            string[] parts = s.Split(',');
            int x, y;
            if (parts.Length == 2 && int.TryParse(parts[0], out x) && int.TryParse(parts[1], out y))
            {
                pt = new Point(x, y);
                return true;
            }
            return false;
        }
    }

    public class MainForm : Form
    {
        private const int HOTKEY_TOGGLE = 0xA101;
        private const int HOTKEY_CAL_TRAIN = 0xA102;
        private const int HOTKEY_CAL_BOTTOM = 0xA103;
        private const int HOTKEY_CAL_POPUP = 0xA104;
        private const int HOTKEY_CAL_RUSH = 0xA105;

        private Panel statusPanel;
        private Label statusLabel;
        private Label hotkeyBadgeLabel;

        private ComboBox modeCombo;
        private NumericUpDown intervalInput;
        private Label cpsLabel;
        private ComboBox buttonCombo;
        private ComboBox monitorCombo;
        private List<string> monitorDevices = new List<string>();
        private CheckBox onlyRobloxCheck;
        private CheckBox backgroundClickCheck;
        private CheckBox autoStrengthRushCheck;
        private CheckBox autoClosePopupsCheck;
        private CheckBox topMostCheck;
        private Button hotkeyButton;
        private bool isCapturingHotkey;

        private GroupBox calGroup;
        private Label calInfoLabel;
        private Button resetCalButton;

        private Label statsLabel;
        private Label lastActionLabel;
        private Button toggleButton;

        private System.Windows.Forms.Timer uiTimer;
        private AppConfig config;

        private volatile bool isRunning;
        private volatile string liveStatusText = "NONAKTIF";
        private volatile int liveStatusState = 0; // 0=off, 1=training, 2=rebirthing, 3=paused_focus
        private volatile string liveLogText = "Siap. Buka Roblox lalu tekan Alt + V.";
        private bool hotkeyToggleRegistered;
        private bool hotkeysCalRegistered;
        private long totalClicks;
        private long totalRebirths;

        private CancellationTokenSource cts;
        private Thread workerThread;
        private readonly object syncLock = new object();

        public MainForm()
        {
            config = AppConfig.Load();
            InitializeUI();
            ApplyConfigToUI();
        }

        private void InitializeUI()
        {
            this.Text = "Auto Clicker + Auto Rebirth V2.5 (Alt + V)";
            this.ClientSize = new Size(380, 648);
            this.KeyPreview = true;
            this.KeyDown += MainForm_KeyDown;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            // Start near top-left so it never blocks center popup or bottom Rebirth buttons
            this.StartPosition = FormStartPosition.Manual;
            this.Location = new Point(24, 60);
            this.BackColor = Color.FromArgb(24, 24, 30);
            this.ForeColor = Color.FromArgb(238, 238, 244);
            this.Font = new Font("Segoe UI", 9.2f, FontStyle.Regular);

            statusPanel = new Panel();
            statusPanel.Location = new Point(16, 14);
            statusPanel.Size = new Size(348, 62);
            statusPanel.BackColor = Color.FromArgb(36, 36, 46);

            statusLabel = new Label();
            statusLabel.Text = "● NONAKTIF";
            statusLabel.Font = new Font("Segoe UI", 12.5f, FontStyle.Bold);
            statusLabel.ForeColor = Color.FromArgb(235, 95, 95);
            statusLabel.AutoSize = false;
            statusLabel.TextAlign = ContentAlignment.MiddleCenter;
            statusLabel.Location = new Point(8, 6);
            statusLabel.Size = new Size(332, 28);

            hotkeyBadgeLabel = new Label();
            hotkeyBadgeLabel.Text = "Hotkey Utama: Alt + V (Mulai / Berhenti)";
            hotkeyBadgeLabel.Font = new Font("Segoe UI", 8.5f, FontStyle.Regular);
            hotkeyBadgeLabel.ForeColor = Color.FromArgb(175, 175, 195);
            hotkeyBadgeLabel.AutoSize = false;
            hotkeyBadgeLabel.TextAlign = ContentAlignment.MiddleCenter;
            hotkeyBadgeLabel.Location = new Point(8, 36);
            hotkeyBadgeLabel.Size = new Size(332, 20);

            statusPanel.Controls.Add(statusLabel);
            statusPanel.Controls.Add(hotkeyBadgeLabel);
            this.Controls.Add(statusPanel);

            int y = 90;

            Label modeTitle = new Label();
            modeTitle.Text = "Mode:";
            modeTitle.Location = new Point(18, y + 2);
            modeTitle.Size = new Size(125, 22);
            this.Controls.Add(modeTitle);

            modeCombo = new ComboBox();
            modeCombo.DropDownStyle = ComboBoxStyle.DropDownList;
            modeCombo.Items.Add("Auto Train + Auto Rebirth");
            modeCombo.Items.Add("Auto Click Biasa (di kursor)");
            modeCombo.Location = new Point(148, y);
            modeCombo.Size = new Size(216, 26);
            modeCombo.BackColor = Color.FromArgb(38, 38, 48);
            modeCombo.ForeColor = Color.White;
            modeCombo.FlatStyle = FlatStyle.Flat;
            modeCombo.SelectedIndexChanged += SettingsChanged;
            this.Controls.Add(modeCombo);

            y += 36;

            Label intervalTitle = new Label();
            intervalTitle.Text = "Interval klik (ms):";
            intervalTitle.Location = new Point(18, y + 2);
            intervalTitle.Size = new Size(125, 22);
            this.Controls.Add(intervalTitle);

            intervalInput = new NumericUpDown();
            intervalInput.Minimum = 10;
            intervalInput.Maximum = 60000;
            intervalInput.Value = 50;
            intervalInput.Increment = 5;
            intervalInput.Location = new Point(148, y);
            intervalInput.Size = new Size(88, 26);
            intervalInput.BackColor = Color.FromArgb(38, 38, 48);
            intervalInput.ForeColor = Color.White;
            intervalInput.BorderStyle = BorderStyle.FixedSingle;
            intervalInput.ValueChanged += SettingsChanged;
            this.Controls.Add(intervalInput);

            cpsLabel = new Label();
            cpsLabel.Location = new Point(242, y + 2);
            cpsLabel.Size = new Size(122, 22);
            cpsLabel.ForeColor = Color.FromArgb(160, 195, 255);
            this.Controls.Add(cpsLabel);

            y += 36;

            Label buttonTitle = new Label();
            buttonTitle.Text = "Tombol mouse:";
            buttonTitle.Location = new Point(18, y + 2);
            buttonTitle.Size = new Size(125, 22);
            this.Controls.Add(buttonTitle);

            buttonCombo = new ComboBox();
            buttonCombo.DropDownStyle = ComboBoxStyle.DropDownList;
            buttonCombo.Items.Add("Klik Kiri");
            buttonCombo.Items.Add("Klik Kanan");
            buttonCombo.Location = new Point(148, y);
            buttonCombo.Size = new Size(216, 26);
            buttonCombo.BackColor = Color.FromArgb(38, 38, 48);
            buttonCombo.ForeColor = Color.White;
            buttonCombo.FlatStyle = FlatStyle.Flat;
            buttonCombo.SelectedIndexChanged += SettingsChanged;
            this.Controls.Add(buttonCombo);

            y += 34;

            Label monitorTitle = new Label();
            monitorTitle.Text = "Target monitor:";
            monitorTitle.Location = new Point(18, y + 2);
            monitorTitle.Size = new Size(125, 22);
            this.Controls.Add(monitorTitle);

            monitorCombo = new ComboBox();
            monitorCombo.DropDownStyle = ComboBoxStyle.DropDownList;
            monitorCombo.Location = new Point(148, y);
            monitorCombo.Size = new Size(216, 26);
            monitorCombo.BackColor = Color.FromArgb(38, 38, 48);
            monitorCombo.ForeColor = Color.White;
            monitorCombo.FlatStyle = FlatStyle.Flat;
            monitorCombo.DropDown += MonitorCombo_DropDown;
            monitorCombo.SelectedIndexChanged += SettingsChanged;
            this.Controls.Add(monitorCombo);
            PopulateMonitors(config.MonitorDeviceName);

            y += 34;

            Label hotkeyTitle = new Label();
            hotkeyTitle.Text = "Shortcut Play/Stop:";
            hotkeyTitle.Location = new Point(18, y + 2);
            hotkeyTitle.Size = new Size(125, 22);
            this.Controls.Add(hotkeyTitle);

            hotkeyButton = new Button();
            hotkeyButton.Location = new Point(148, y);
            hotkeyButton.Size = new Size(216, 26);
            hotkeyButton.FlatStyle = FlatStyle.Flat;
            hotkeyButton.FlatAppearance.BorderColor = Color.FromArgb(70, 75, 95);
            hotkeyButton.BackColor = Color.FromArgb(38, 38, 48);
            hotkeyButton.ForeColor = Color.White;
            hotkeyButton.Font = new Font("Segoe UI", 8.6f, FontStyle.Regular);
            hotkeyButton.Cursor = Cursors.Hand;
            hotkeyButton.Click += HotkeyButton_Click;
            this.Controls.Add(hotkeyButton);

            y += 34;

            onlyRobloxCheck = new CheckBox();
            onlyRobloxCheck.Text = "Hanya aktif saat Roblox fokus (aman Alt+Tab)";
            onlyRobloxCheck.Location = new Point(18, y);
            onlyRobloxCheck.Size = new Size(346, 24);
            onlyRobloxCheck.CheckedChanged += SettingsChanged;
            this.Controls.Add(onlyRobloxCheck);

            y += 26;

            backgroundClickCheck = new CheckBox();
            backgroundClickCheck.Text = "Background Click (tetap klik Roblox saat Alt+Tab)";
            backgroundClickCheck.Location = new Point(18, y);
            backgroundClickCheck.Size = new Size(346, 24);
            backgroundClickCheck.CheckedChanged += SettingsChanged;
            this.Controls.Add(backgroundClickCheck);

            y += 26;

            autoStrengthRushCheck = new CheckBox();
            autoStrengthRushCheck.Text = "Auto Strength Rush (+10X) saat siap";
            autoStrengthRushCheck.Location = new Point(18, y);
            autoStrengthRushCheck.Size = new Size(346, 24);
            autoStrengthRushCheck.CheckedChanged += SettingsChanged;
            this.Controls.Add(autoStrengthRushCheck);

            y += 26;

            autoClosePopupsCheck = new CheckBox();
            autoClosePopupsCheck.Text = "Auto Close Popup (Daily / Profile)";
            autoClosePopupsCheck.Location = new Point(18, y);
            autoClosePopupsCheck.Size = new Size(346, 24);
            autoClosePopupsCheck.CheckedChanged += SettingsChanged;
            this.Controls.Add(autoClosePopupsCheck);

            y += 26;

            topMostCheck = new CheckBox();
            topMostCheck.Text = "Selalu di atas layar (Always on Top)";
            topMostCheck.Location = new Point(18, y);
            topMostCheck.Size = new Size(346, 24);
            topMostCheck.CheckedChanged += SettingsChanged;
            this.Controls.Add(topMostCheck);

            y += 32;

            calGroup = new GroupBox();
            calGroup.Text = "Deteksi Tombol (Otomatis / Kalibrasi Opsional)";
            calGroup.ForeColor = Color.FromArgb(190, 200, 220);
            calGroup.Location = new Point(16, y);
            calGroup.Size = new Size(348, 136);

            calInfoLabel = new Label();
            calInfoLabel.Location = new Point(12, 22);
            calInfoLabel.Size = new Size(324, 76);
            calInfoLabel.Font = new Font("Segoe UI", 8.3f, FontStyle.Regular);
            calInfoLabel.ForeColor = Color.FromArgb(180, 185, 205);
            calGroup.Controls.Add(calInfoLabel);

            resetCalButton = new Button();
            resetCalButton.Text = "Reset ke Deteksi Otomatis";
            resetCalButton.Location = new Point(12, 100);
            resetCalButton.Size = new Size(324, 26);
            resetCalButton.FlatStyle = FlatStyle.Flat;
            resetCalButton.FlatAppearance.BorderColor = Color.FromArgb(70, 75, 95);
            resetCalButton.BackColor = Color.FromArgb(40, 42, 54);
            resetCalButton.ForeColor = Color.FromArgb(220, 225, 240);
            resetCalButton.Font = new Font("Segoe UI", 8.4f, FontStyle.Regular);
            resetCalButton.Cursor = Cursors.Hand;
            resetCalButton.Click += ResetCalButton_Click;
            calGroup.Controls.Add(resetCalButton);

            this.Controls.Add(calGroup);

            y += 146;

            statsLabel = new Label();
            statsLabel.Text = "Total klik: 0   |   Total Rebirth: 0";
            statsLabel.Location = new Point(18, y);
            statsLabel.Size = new Size(346, 20);
            statsLabel.Font = new Font("Segoe UI", 9.0f, FontStyle.Bold);
            statsLabel.ForeColor = Color.FromArgb(205, 215, 235);
            this.Controls.Add(statsLabel);

            y += 22;

            lastActionLabel = new Label();
            lastActionLabel.Text = liveLogText;
            lastActionLabel.Location = new Point(18, y);
            lastActionLabel.Size = new Size(346, 20);
            lastActionLabel.Font = new Font("Segoe UI", 8.2f, FontStyle.Regular);
            lastActionLabel.ForeColor = Color.FromArgb(150, 155, 175);
            this.Controls.Add(lastActionLabel);

            y += 26;

            toggleButton = new Button();
            toggleButton.Text = "Mulai (Alt + V)";
            toggleButton.Location = new Point(16, y);
            toggleButton.Size = new Size(348, 38);
            toggleButton.FlatStyle = FlatStyle.Flat;
            toggleButton.FlatAppearance.BorderSize = 0;
            toggleButton.BackColor = Color.FromArgb(62, 130, 246);
            toggleButton.ForeColor = Color.White;
            toggleButton.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            toggleButton.Cursor = Cursors.Hand;
            toggleButton.Click += ToggleButton_Click;
            this.Controls.Add(toggleButton);

            uiTimer = new System.Windows.Forms.Timer();
            uiTimer.Interval = 120;
            uiTimer.Tick += UiTimer_Tick;
            uiTimer.Start();
        }

        private void MonitorCombo_DropDown(object sender, EventArgs e)
        {
            string current = (monitorCombo.SelectedIndex >= 0 && monitorCombo.SelectedIndex < monitorDevices.Count)
                ? monitorDevices[monitorCombo.SelectedIndex]
                : "";
            PopulateMonitors(current);
        }

        private void PopulateMonitors(string selectedDevice)
        {
            bool prevSuppress = (config == null);
            AppConfig savedCfg = config;
            config = null;
            try
            {
                monitorCombo.Items.Clear();
                monitorDevices.Clear();

                monitorCombo.Items.Add("Otomatis (Ikuti Roblox)");
                monitorDevices.Add("");

                Screen[] screens = Screen.AllScreens;
                int selectIdx = 0;
                for (int i = 0; i < screens.Length; i++)
                {
                    Screen s = screens[i];
                    string shortName = s.DeviceName.Replace("\\\\.\\", "");
                    string primaryTag = s.Primary ? " [Utama]" : "";
                    string label = string.Format("Layar {0}: {1}{2} ({3}x{4})", i + 1, shortName, primaryTag, s.Bounds.Width, s.Bounds.Height);
                    monitorCombo.Items.Add(label);
                    monitorDevices.Add(s.DeviceName);
                    if (!string.IsNullOrEmpty(selectedDevice) &&
                        string.Equals(s.DeviceName, selectedDevice, StringComparison.OrdinalIgnoreCase))
                    {
                        selectIdx = i + 1;
                    }
                }
                monitorCombo.SelectedIndex = selectIdx;
            }
            finally
            {
                if (!prevSuppress) config = savedCfg;
            }
        }

        private Screen FindSelectedMonitor(string deviceName)
        {
            if (!string.IsNullOrEmpty(deviceName))
            {
                foreach (Screen s in Screen.AllScreens)
                {
                    if (string.Equals(s.DeviceName, deviceName, StringComparison.OrdinalIgnoreCase))
                    {
                        return s;
                    }
                }
            }
            return Screen.PrimaryScreen;
        }

        private void ApplyConfigToUI()
        {
            modeCombo.SelectedIndex = config.ModeIndex;
            intervalInput.Value = Math.Max(intervalInput.Minimum, Math.Min(intervalInput.Maximum, config.IntervalMs));
            buttonCombo.SelectedIndex = config.MouseButtonIndex;
            PopulateMonitors(config.MonitorDeviceName);
            onlyRobloxCheck.Checked = config.OnlyWhenRobloxActive;
            backgroundClickCheck.Checked = config.BackgroundClick;
            autoStrengthRushCheck.Checked = config.AutoStrengthRush;
            autoClosePopupsCheck.Checked = config.AutoClosePopups;
            topMostCheck.Checked = config.TopMost;
            this.TopMost = config.TopMost;
            UpdateCpsLabel();
            UpdateCalibrationLabel();
            UpdateHotkeyUI();
        }

        private static string FormatHotkey(uint mods, uint vk)
        {
            List<string> parts = new List<string>();
            if ((mods & NativeMethods.MOD_CONTROL) != 0) parts.Add("Ctrl");
            if ((mods & NativeMethods.MOD_ALT) != 0) parts.Add("Alt");
            if ((mods & NativeMethods.MOD_SHIFT) != 0) parts.Add("Shift");
            Keys k = (Keys)vk;
            parts.Add(k.ToString());
            return string.Join(" + ", parts.ToArray());
        }

        private void UpdateHotkeyUI()
        {
            string hk = FormatHotkey(config.ToggleModifiers, config.ToggleKey);
            if (!isCapturingHotkey)
            {
                hotkeyButton.Text = hk + " (Klik ganti)";
                hotkeyButton.BackColor = Color.FromArgb(38, 38, 48);
            }
            if (hotkeyToggleRegistered)
            {
                hotkeyBadgeLabel.Text = "Hotkey Utama: " + hk + " (Mulai / Berhenti)";
                hotkeyBadgeLabel.ForeColor = Color.FromArgb(175, 175, 195);
            }
            toggleButton.Text = isRunning ? ("Berhenti (" + hk + ")") : ("Mulai (" + hk + ")");
            this.Text = "Auto Clicker + Auto Rebirth V2.5 (" + hk + ")";
        }

        private void HotkeyButton_Click(object sender, EventArgs e)
        {
            if (isRunning)
            {
                liveLogText = "Hentikan auto clicker dulu sebelum ganti shortcut.";
                return;
            }
            isCapturingHotkey = true;
            hotkeyButton.Text = "Tekan tombol baru... (Esc batal)";
            hotkeyButton.BackColor = Color.FromArgb(75, 60, 30);
            this.Focus();
        }

        private void MainForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (!isCapturingHotkey) return;

            e.SuppressKeyPress = true;
            e.Handled = true;

            if (e.KeyCode == Keys.Escape)
            {
                isCapturingHotkey = false;
                UpdateHotkeyUI();
                return;
            }

            if (e.KeyCode == Keys.ControlKey || e.KeyCode == Keys.LControlKey || e.KeyCode == Keys.RControlKey ||
                e.KeyCode == Keys.ShiftKey || e.KeyCode == Keys.LShiftKey || e.KeyCode == Keys.RShiftKey ||
                e.KeyCode == Keys.Menu || e.KeyCode == Keys.LMenu || e.KeyCode == Keys.RMenu ||
                e.KeyCode == Keys.LWin || e.KeyCode == Keys.RWin)
            {
                return;
            }

            uint newMods = 0;
            if (e.Control) newMods |= NativeMethods.MOD_CONTROL;
            if (e.Alt) newMods |= NativeMethods.MOD_ALT;
            if (e.Shift) newMods |= NativeMethods.MOD_SHIFT;
            uint newKey = (uint)e.KeyCode;

            uint oldMods = config.ToggleModifiers;
            uint oldKey = config.ToggleKey;

            if (hotkeyToggleRegistered)
            {
                NativeMethods.UnregisterHotKey(this.Handle, HOTKEY_TOGGLE);
                hotkeyToggleRegistered = false;
            }

            bool ok = NativeMethods.RegisterHotKey(this.Handle, HOTKEY_TOGGLE, newMods | NativeMethods.MOD_NOREPEAT, newKey);
            if (ok)
            {
                hotkeyToggleRegistered = true;
                config.ToggleModifiers = newMods;
                config.ToggleKey = newKey;
                config.Save();
                liveLogText = "Shortcut diubah ke " + FormatHotkey(newMods, newKey) + ".";
            }
            else
            {
                hotkeyToggleRegistered = NativeMethods.RegisterHotKey(this.Handle, HOTKEY_TOGGLE, oldMods | NativeMethods.MOD_NOREPEAT, oldKey);
                liveLogText = "Gagal pakai " + FormatHotkey(newMods, newKey) + " (dipakai app lain).";
            }

            isCapturingHotkey = false;
            UpdateHotkeyUI();
        }

        private void SettingsChanged(object sender, EventArgs e)
        {
            if (config == null) return;
            config.ModeIndex = Math.Max(0, modeCombo.SelectedIndex);
            config.IntervalMs = (int)intervalInput.Value;
            config.MouseButtonIndex = Math.Max(0, buttonCombo.SelectedIndex);
            config.MonitorDeviceName = (monitorCombo.SelectedIndex >= 0 && monitorCombo.SelectedIndex < monitorDevices.Count)
                ? monitorDevices[monitorCombo.SelectedIndex]
                : "";
            config.OnlyWhenRobloxActive = onlyRobloxCheck.Checked;
            config.BackgroundClick = backgroundClickCheck.Checked;
            config.AutoStrengthRush = autoStrengthRushCheck.Checked;
            config.AutoClosePopups = autoClosePopupsCheck.Checked;
            config.TopMost = topMostCheck.Checked;
            this.TopMost = config.TopMost;
            UpdateCpsLabel();
            config.Save();
        }

        private void UpdateCpsLabel()
        {
            double ms = (double)intervalInput.Value;
            double cps = 1000.0 / ms;
            cpsLabel.Text = string.Format("({0:0.#} klik/dtk)", cps);
        }

        private void UpdateCalibrationLabel()
        {
            string sTrain = config.HasCustomTrain
                ? string.Format("({0},{1})", config.CustomTrain.X, config.CustomTrain.Y)
                : "Auto (posisi kursor)";
            string sBottom = config.HasCustomBottomRebirth
                ? string.Format("({0},{1})", config.CustomBottomRebirth.X, config.CustomBottomRebirth.Y)
                : "Auto";
            string sPopup = config.HasCustomPopupRebirth
                ? string.Format("({0},{1})", config.CustomPopupRebirth.X, config.CustomPopupRebirth.Y)
                : "Auto";
            string sRush = config.HasCustomStrengthRush
                ? string.Format("({0},{1})", config.CustomStrengthRush.X, config.CustomStrengthRush.Y)
                : "Auto";

            calInfoLabel.Text = string.Format(
                "Alt+1 Titik Train   : {0}\r\nAlt+2 Rebirth Bawah : {1}\r\nAlt+3 Rebirth Popup : {2}\r\nAlt+4 Strength Rush : {3}",
                sTrain, sBottom, sPopup, sRush);
        }

        private void ResetCalButton_Click(object sender, EventArgs e)
        {
            config.HasCustomTrain = false;
            config.HasCustomBottomRebirth = false;
            config.HasCustomPopupRebirth = false;
            config.HasCustomStrengthRush = false;
            config.Save();
            UpdateCalibrationLabel();
            liveLogText = "Kalibrasi direset ke Deteksi Otomatis.";
        }

        private void UiTimer_Tick(object sender, EventArgs e)
        {
            long clicks = Interlocked.Read(ref totalClicks);
            long rebirths = Interlocked.Read(ref totalRebirths);
            statsLabel.Text = string.Format("Total klik: {0:N0}   |   Total Rebirth: {1:N0}", clicks, rebirths);
            lastActionLabel.Text = liveLogText;

            int st = liveStatusState;
            statusLabel.Text = "● " + liveStatusText;
            if (st == 0)
            {
                statusLabel.ForeColor = Color.FromArgb(235, 95, 95);
            }
            else if (st == 1)
            {
                statusLabel.ForeColor = Color.FromArgb(80, 220, 125);
            }
            else if (st == 2)
            {
                statusLabel.ForeColor = Color.FromArgb(245, 198, 75);
            }
            else
            {
                statusLabel.ForeColor = Color.FromArgb(240, 170, 80);
            }
        }

        private void ToggleButton_Click(object sender, EventArgs e)
        {
            ToggleRunning(false);
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            RegisterGlobalHotkeys();
        }

        private void RegisterGlobalHotkeys()
        {
            if (!hotkeyToggleRegistered)
            {
                hotkeyToggleRegistered = NativeMethods.RegisterHotKey(
                    this.Handle,
                    HOTKEY_TOGGLE,
                    config.ToggleModifiers | NativeMethods.MOD_NOREPEAT,
                    config.ToggleKey);

                if (!hotkeyToggleRegistered)
                {
                    hotkeyBadgeLabel.Text = "Gagal daftar " + FormatHotkey(config.ToggleModifiers, config.ToggleKey) + " (dipakai aplikasi lain)";
                    hotkeyBadgeLabel.ForeColor = Color.FromArgb(255, 190, 90);
                }
            }

            if (!hotkeysCalRegistered)
            {
                bool r1 = NativeMethods.RegisterHotKey(this.Handle, HOTKEY_CAL_TRAIN, NativeMethods.MOD_ALT | NativeMethods.MOD_NOREPEAT, NativeMethods.VK_1);
                bool r2 = NativeMethods.RegisterHotKey(this.Handle, HOTKEY_CAL_BOTTOM, NativeMethods.MOD_ALT | NativeMethods.MOD_NOREPEAT, NativeMethods.VK_2);
                bool r3 = NativeMethods.RegisterHotKey(this.Handle, HOTKEY_CAL_POPUP, NativeMethods.MOD_ALT | NativeMethods.MOD_NOREPEAT, NativeMethods.VK_3);
                bool r4 = NativeMethods.RegisterHotKey(this.Handle, HOTKEY_CAL_RUSH, NativeMethods.MOD_ALT | NativeMethods.MOD_NOREPEAT, NativeMethods.VK_4);
                hotkeysCalRegistered = r1 || r2 || r3 || r4;
            }
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == NativeMethods.WM_HOTKEY)
            {
                int id = m.WParam.ToInt32();
                if (id == HOTKEY_TOGGLE)
                {
                    ToggleRunning(true);
                    return;
                }
                if (id == HOTKEY_CAL_TRAIN || id == HOTKEY_CAL_BOTTOM || id == HOTKEY_CAL_POPUP || id == HOTKEY_CAL_RUSH)
                {
                    HandleCalibrationHotkey(id);
                    return;
                }
            }
            base.WndProc(ref m);
        }

        private void HandleCalibrationHotkey(int id)
        {
            NativeMethods.POINT pt;
            if (!NativeMethods.GetCursorPos(out pt))
            {
                return;
            }

            Point p = new Point(pt.X, pt.Y);
            if (id == HOTKEY_CAL_TRAIN)
            {
                config.HasCustomTrain = true;
                config.CustomTrain = p;
                liveLogText = string.Format("Titik Train disimpan di ({0}, {1})", p.X, p.Y);
            }
            else if (id == HOTKEY_CAL_BOTTOM)
            {
                config.HasCustomBottomRebirth = true;
                config.CustomBottomRebirth = p;
                liveLogText = string.Format("Tombol Rebirth Bawah disimpan di ({0}, {1})", p.X, p.Y);
            }
            else if (id == HOTKEY_CAL_POPUP)
            {
                config.HasCustomPopupRebirth = true;
                config.CustomPopupRebirth = p;
                liveLogText = string.Format("Tombol Rebirth Popup disimpan di ({0}, {1})", p.X, p.Y);
            }
            else if (id == HOTKEY_CAL_RUSH)
            {
                config.HasCustomStrengthRush = true;
                config.CustomStrengthRush = p;
                liveLogText = string.Format("Tombol Strength Rush disimpan di ({0}, {1})", p.X, p.Y);
            }

            config.Save();
            UpdateCalibrationLabel();
        }

        private void ToggleRunning(bool fromHotkey)
        {
            if (isRunning)
            {
                StopRunning();
            }
            else
            {
                StartRunning(fromHotkey);
            }
        }

        private void StartRunning(bool fromHotkey)
        {
            lock (syncLock)
            {
                if (isRunning)
                {
                    return;
                }

                bool autoRebirthMode = (modeCombo.SelectedIndex == 0);
                int intervalMs = (int)intervalInput.Value;
                bool useRightClick = (buttonCombo.SelectedIndex == 1);
                string targetMonitor = (monitorCombo.SelectedIndex >= 0 && monitorCombo.SelectedIndex < monitorDevices.Count)
                    ? monitorDevices[monitorCombo.SelectedIndex]
                    : "";
                bool onlyRoblox = onlyRobloxCheck.Checked;
                bool bgClick = backgroundClickCheck.Checked;
                bool autoRush = autoStrengthRushCheck.Checked;
                bool autoClose = autoClosePopupsCheck.Checked;

                NativeMethods.POINT startCursor;
                NativeMethods.GetCursorPos(out startCursor);
                Point capturedTrain = new Point(startCursor.X, startCursor.Y);

                isRunning = true;
                modeCombo.Enabled = false;
                intervalInput.Enabled = false;
                buttonCombo.Enabled = false;
                monitorCombo.Enabled = false;
                autoStrengthRushCheck.Enabled = false;
                autoClosePopupsCheck.Enabled = false;

                liveStatusState = 1;
                liveStatusText = autoRebirthMode
                    ? string.Format("AKTIF — AUTO REBIRTH ({0} ms)", intervalMs)
                    : string.Format("AKTIF ({0} ms)", intervalMs);
                liveLogText = autoRebirthMode
                    ? "Auto Train + Auto Rebirth berjalan..."
                    : "Auto Click berjalan...";

                toggleButton.Text = "Berhenti (" + FormatHotkey(config.ToggleModifiers, config.ToggleKey) + ")";
                toggleButton.BackColor = Color.FromArgb(215, 65, 65);
                hotkeyButton.Enabled = false;

                cts = new CancellationTokenSource();
                CancellationToken token = cts.Token;

                workerThread = new Thread(delegate()
                {
                    RunWorker(autoRebirthMode, intervalMs, useRightClick, targetMonitor, onlyRoblox, bgClick, autoRush, autoClose, fromHotkey, capturedTrain, token);
                });
                workerThread.IsBackground = true;
                workerThread.Priority = ThreadPriority.AboveNormal;
                workerThread.Start();
            }
        }

        private void StopRunning()
        {
            Thread threadToJoin = null;
            CancellationTokenSource oldCts = null;

            lock (syncLock)
            {
                if (!isRunning)
                {
                    return;
                }

                isRunning = false;
                oldCts = cts;
                cts = null;
                threadToJoin = workerThread;
                workerThread = null;
            }

            if (oldCts != null)
            {
                oldCts.Cancel();
            }

            if (threadToJoin != null && threadToJoin.IsAlive)
            {
                threadToJoin.Join(600);
            }

            if (oldCts != null)
            {
                oldCts.Dispose();
            }

            liveStatusState = 0;
            liveStatusText = "NONAKTIF";
            liveLogText = "Dihentikan. Tekan " + FormatHotkey(config.ToggleModifiers, config.ToggleKey) + " untuk mulai lagi.";

            if (!this.IsDisposed)
            {
                modeCombo.Enabled = true;
                intervalInput.Enabled = true;
                buttonCombo.Enabled = true;
                monitorCombo.Enabled = true;
                autoStrengthRushCheck.Enabled = true;
                autoClosePopupsCheck.Enabled = true;
                hotkeyButton.Enabled = true;
                toggleButton.Text = "Mulai (" + FormatHotkey(config.ToggleModifiers, config.ToggleKey) + ")";
                toggleButton.BackColor = Color.FromArgb(62, 130, 246);
            }
        }

        private Point ResolveTrainPoint(Rectangle clientRect, Point startCursor, bool fromHotkey)
        {
            if (config.HasCustomTrain && (clientRect.IsEmpty || clientRect.Contains(config.CustomTrain)))
            {
                return config.CustomTrain;
            }

            // If triggered via Alt+V while cursor is in safe area of Roblox window (not bottom HUD / top Play banner), keep cursor spot
            if (fromHotkey && !clientRect.IsEmpty && clientRect.Contains(startCursor))
            {
                double relY = (double)(startCursor.Y - clientRect.Top) / clientRect.Height;
                if (relY >= 0.16 && relY <= 0.78)
                {
                    return startCursor;
                }
            }

            // Otherwise use safe neutral spot in center-upper area of the Roblox window
            if (!clientRect.IsEmpty)
            {
                return new Point(
                    clientRect.Left + (int)Math.Round(clientRect.Width * RebirthDetector.SafeTrainX),
                    clientRect.Top + (int)Math.Round(clientRect.Height * RebirthDetector.SafeTrainY));
            }

            return startCursor;
        }

        private Rectangle GetBottomRebirthRegion(Rectangle clientRect)
        {
            if (config.HasCustomBottomRebirth && (clientRect.IsEmpty || clientRect.Contains(config.CustomBottomRebirth)))
            {
                return RebirthDetector.GetCenteredRect(config.CustomBottomRebirth, 46, 18);
            }
            return RebirthDetector.GetNormalizedRect(
                clientRect,
                RebirthDetector.BottomX0,
                RebirthDetector.BottomY0,
                RebirthDetector.BottomX1,
                RebirthDetector.BottomY1);
        }

        private Rectangle GetPopupRebirthRegion(Rectangle clientRect)
        {
            if (config.HasCustomPopupRebirth && (clientRect.IsEmpty || clientRect.Contains(config.CustomPopupRebirth)))
            {
                return RebirthDetector.GetCenteredRect(config.CustomPopupRebirth, 80, 22);
            }
            return RebirthDetector.GetNormalizedRect(
                clientRect,
                RebirthDetector.PopupX0,
                RebirthDetector.PopupY0,
                RebirthDetector.PopupX1,
                RebirthDetector.PopupY1);
        }

        private Rectangle GetStrengthRushRegion(Rectangle clientRect)
        {
            if (config.HasCustomStrengthRush && (clientRect.IsEmpty || clientRect.Contains(config.CustomStrengthRush)))
            {
                return RebirthDetector.GetCenteredRect(config.CustomStrengthRush, 28, 10);
            }
            return RebirthDetector.GetNormalizedRect(
                clientRect,
                RebirthDetector.RushX0,
                RebirthDetector.RushY0,
                RebirthDetector.RushX1,
                RebirthDetector.RushY1);
        }

        private Point GetRegionCenter(Rectangle r)
        {
            return new Point(r.Left + r.Width / 2, r.Top + r.Height / 2);
        }

        private void SendSingleClick(uint downFlag, uint upFlag, int holdMs, CancellationToken token)
        {
            bool buttonDown = false;
            try
            {
                NativeMethods.SendMouseFlags(downFlag);
                buttonDown = true;

                if (token.WaitHandle.WaitOne(holdMs))
                {
                    return;
                }

                NativeMethods.SendMouseFlags(upFlag);
                buttonDown = false;
                Interlocked.Increment(ref totalClicks);
            }
            finally
            {
                if (buttonDown)
                {
                    NativeMethods.SendMouseFlags(upFlag);
                }
            }
        }

        private bool ClickUiTarget(Point target, CancellationToken token)
        {
            NativeMethods.MoveCursorAndNudge(target.X, target.Y);
            if (token.WaitHandle.WaitOne(70))
            {
                return false;
            }

            SendSingleClick(NativeMethods.MOUSEEVENTF_LEFTDOWN, NativeMethods.MOUSEEVENTF_LEFTUP, 35, token);
            return !token.IsCancellationRequested;
        }

        private void SendBackgroundClick(IntPtr hWnd, bool useRightClick, Point screenPoint, int holdMs, CancellationToken token)
        {
            NativeMethods.RECT cr;
            if (!NativeMethods.GetClientRect(hWnd, out cr))
            {
                return;
            }

            int width = cr.Right - cr.Left;
            int height = cr.Bottom - cr.Top;
            if (width <= 0 || height <= 0)
            {
                return;
            }

            NativeMethods.POINT pt = new NativeMethods.POINT { X = screenPoint.X, Y = screenPoint.Y };
            if (!NativeMethods.ScreenToClient(hWnd, ref pt) || pt.X < 0 || pt.Y < 0 || pt.X >= width || pt.Y >= height)
            {
                pt.X = width / 2;
                pt.Y = height / 2;
            }

            IntPtr lParam = NativeMethods.MakeLParam(pt.X, pt.Y);
            uint downMsg = useRightClick ? NativeMethods.WM_RBUTTONDOWN : NativeMethods.WM_LBUTTONDOWN;
            uint upMsg = useRightClick ? NativeMethods.WM_RBUTTONUP : NativeMethods.WM_LBUTTONUP;
            IntPtr downWParam = useRightClick ? NativeMethods.MK_RBUTTON : NativeMethods.MK_LBUTTON;

            bool buttonDown = false;
            try
            {
                NativeMethods.PostMessage(hWnd, NativeMethods.WM_MOUSEMOVE, IntPtr.Zero, lParam);
                NativeMethods.PostMessage(hWnd, downMsg, downWParam, lParam);
                buttonDown = true;

                if (token.WaitHandle.WaitOne(holdMs))
                {
                    return;
                }

                NativeMethods.PostMessage(hWnd, upMsg, IntPtr.Zero, lParam);
                buttonDown = false;
                Interlocked.Increment(ref totalClicks);
            }
            finally
            {
                if (buttonDown)
                {
                    NativeMethods.PostMessage(hWnd, upMsg, IntPtr.Zero, lParam);
                }
            }
        }

        private void RunWorker(
            bool autoRebirthMode,
            int intervalMs,
            bool useRightClick,
            string targetMonitor,
            bool onlyRoblox,
            bool bgClick,
            bool autoRush,
            bool autoClose,
            bool fromHotkey,
            Point startCursor,
            CancellationToken token)
        {
            uint downFlag = useRightClick ? NativeMethods.MOUSEEVENTF_RIGHTDOWN : NativeMethods.MOUSEEVENTF_LEFTDOWN;
            uint upFlag = useRightClick ? NativeMethods.MOUSEEVENTF_RIGHTUP : NativeMethods.MOUSEEVENTF_LEFTUP;
            int holdMs = Math.Min(10, Math.Max(1, intervalMs / 4));
            int checkEveryMs = Math.Max(100, config.CheckIntervalMs);

            NativeMethods.timeBeginPeriod(1);
            try
            {
                if (fromHotkey)
                {
                    Stopwatch altWait = Stopwatch.StartNew();
                    while (!token.IsCancellationRequested && altWait.ElapsedMilliseconds < 400)
                    {
                        if ((NativeMethods.GetAsyncKeyState(NativeMethods.VK_MENU) & 0x8000) == 0)
                        {
                            break;
                        }
                        Thread.Sleep(5);
                    }
                }
                else
                {
                    if (token.WaitHandle.WaitOne(1200))
                    {
                        return;
                    }
                }

                Stopwatch sw = Stopwatch.StartNew();
                long nextClickAt = sw.ElapsedMilliseconds;
                long lastRebirthCheckAt = -checkEveryMs;
                long lastRushClickedAt = -10000;
                long lastCloseClickedAt = -5000;
                bool positionedForTrain = false;

                while (!token.IsCancellationRequested)
                {
                    IntPtr fg = NativeMethods.GetForegroundWindow();
                    bool robloxFocused = NativeMethods.IsRobloxWindow(fg);

                    if (!robloxFocused && bgClick)
                    {
                        IntPtr robloxHwnd = NativeMethods.FindRobloxWindow();
                        if (robloxHwnd == IntPtr.Zero)
                        {
                            liveStatusState = 3;
                            liveStatusText = "JEDA (Roblox tidak ditemukan)";
                            positionedForTrain = false;
                            if (token.WaitHandle.WaitOne(250))
                            {
                                break;
                            }
                            nextClickAt = sw.ElapsedMilliseconds;
                            continue;
                        }

                        liveStatusState = 1;
                        liveStatusText = string.Format("AKTIF — BACKGROUND ({0} ms)", intervalMs);
                        Point bgTarget = config.HasCustomTrain ? config.CustomTrain : startCursor;
                        SendBackgroundClick(robloxHwnd, useRightClick, bgTarget, holdMs, token);
                    }
                    else if (onlyRoblox && !robloxFocused)
                    {
                        liveStatusState = 3;
                        liveStatusText = "JEDA (Menunggu jendela Roblox)";
                        positionedForTrain = false;
                        if (token.WaitHandle.WaitOne(150))
                        {
                            break;
                        }
                        nextClickAt = sw.ElapsedMilliseconds;
                        continue;
                    }
                    else if (!string.IsNullOrEmpty(targetMonitor) && robloxFocused &&
                             !string.Equals(Screen.FromHandle(fg).DeviceName, targetMonitor, StringComparison.OrdinalIgnoreCase))
                    {
                        liveStatusState = 3;
                        liveStatusText = "JEDA (Roblox di monitor lain)";
                        positionedForTrain = false;
                        if (token.WaitHandle.WaitOne(150))
                        {
                            break;
                        }
                        nextClickAt = sw.ElapsedMilliseconds;
                        continue;
                    }
                    else if (!autoRebirthMode)
                    {
                        liveStatusState = 1;
                        liveStatusText = string.Format("AKTIF ({0} ms)", intervalMs);
                        SendSingleClick(downFlag, upFlag, holdMs, token);
                    }
                    else
                    {
                        Rectangle clientRect;
                        bool hasClient = NativeMethods.TryGetClientScreenRect(fg, out clientRect);
                        if (!hasClient)
                        {
                            clientRect = FindSelectedMonitor(targetMonitor).Bounds;
                        }

                        long nowMs = sw.ElapsedMilliseconds;
                        if (nowMs - lastRebirthCheckAt >= checkEveryMs)
                        {
                            lastRebirthCheckAt = nowMs;

                            Rectangle popupRegion = GetPopupRebirthRegion(clientRect);
                            double popupRatio = RebirthDetector.ComputeGoldRatioOnScreen(popupRegion);

                            if (popupRatio >= RebirthDetector.GoldThreshold)
                            {
                                liveStatusState = 2;
                                liveStatusText = "REBIRTH — KONFIRMASI POPUP";
                                liveLogText = "Popup Rebirth terdeteksi! Mengklik konfirmasi...";

                                Point popupCenter = config.HasCustomPopupRebirth
                                    ? config.CustomPopupRebirth
                                    : GetRegionCenter(popupRegion);

                                if (ClickUiTarget(popupCenter, token))
                                {
                                    Interlocked.Increment(ref totalRebirths);
                                    liveLogText = string.Format("Rebirth #{0} selesai! Kembali training...", Interlocked.Read(ref totalRebirths));
                                    token.WaitHandle.WaitOne(450);

                                    // Return mouse to safe Train spot and resume
                                    Point trainBack = ResolveTrainPoint(clientRect, startCursor, fromHotkey);
                                    NativeMethods.MoveCursorAndNudge(trainBack.X, trainBack.Y);
                                    positionedForTrain = true;
                                }

                                nextClickAt = sw.ElapsedMilliseconds + 100;
                                lastRebirthCheckAt = sw.ElapsedMilliseconds;
                                continue;
                            }

                            if (autoClose && (nowMs - lastCloseClickedAt >= 1500))
                            {
                                Rectangle dailyCloseR = RebirthDetector.GetNormalizedRect(
                                    clientRect, RebirthDetector.DailyCloseX0, RebirthDetector.DailyCloseY0,
                                    RebirthDetector.DailyCloseX1, RebirthDetector.DailyCloseY1);
                                Rectangle profileCloseR = RebirthDetector.GetNormalizedRect(
                                    clientRect, RebirthDetector.ProfileCloseX0, RebirthDetector.ProfileCloseY0,
                                    RebirthDetector.ProfileCloseX1, RebirthDetector.ProfileCloseY1);

                                double dailyCloseRatio = RebirthDetector.ComputeCloseRatioOnScreen(dailyCloseR);
                                double profileCloseRatio = (dailyCloseRatio >= RebirthDetector.CloseThreshold)
                                    ? 0.0
                                    : RebirthDetector.ComputeCloseRatioOnScreen(profileCloseR);

                                if (dailyCloseRatio >= RebirthDetector.CloseThreshold || profileCloseRatio >= RebirthDetector.CloseThreshold)
                                {
                                    bool isDaily = (dailyCloseRatio >= RebirthDetector.CloseThreshold);
                                    Rectangle targetCloseR = isDaily ? dailyCloseR : profileCloseR;
                                    liveStatusState = 2;
                                    liveStatusText = isDaily ? "MENUTUP DAILY REWARD" : "MENUTUP PROFILE";
                                    liveLogText = isDaily ? "Popup Daily Reward terdeteksi! Menutup..." : "Popup Profile terdeteksi! Menutup...";

                                    if (ClickUiTarget(GetRegionCenter(targetCloseR), token))
                                    {
                                        lastCloseClickedAt = sw.ElapsedMilliseconds;
                                        token.WaitHandle.WaitOne(300);

                                        Point trainBack = ResolveTrainPoint(clientRect, startCursor, fromHotkey);
                                        NativeMethods.MoveCursorAndNudge(trainBack.X, trainBack.Y);
                                        positionedForTrain = true;
                                    }

                                    nextClickAt = sw.ElapsedMilliseconds + 100;
                                    lastRebirthCheckAt = sw.ElapsedMilliseconds;
                                    continue;
                                }
                            }

                            Rectangle bottomRegion = GetBottomRebirthRegion(clientRect);
                            double bottomRatio = RebirthDetector.ComputeGoldRatioOnScreen(bottomRegion);

                            if (bottomRatio >= RebirthDetector.GoldThreshold)
                            {
                                liveStatusState = 2;
                                liveStatusText = "REBIRTH — MEMBUKA POPUP";
                                liveLogText = "Tombol Rebirth terdeteksi! Mengklik Rebirth...";

                                Point bottomCenter = config.HasCustomBottomRebirth
                                    ? config.CustomBottomRebirth
                                    : GetRegionCenter(bottomRegion);

                                if (ClickUiTarget(bottomCenter, token))
                                {
                                    // Wait briefly for confirmation popup to appear and click it right away
                                    Stopwatch popWait = Stopwatch.StartNew();
                                    bool confirmed = false;
                                    while (!token.IsCancellationRequested && popWait.ElapsedMilliseconds < 1800)
                                    {
                                        if (token.WaitHandle.WaitOne(90))
                                        {
                                            break;
                                        }

                                        Rectangle pr = GetPopupRebirthRegion(clientRect);
                                        double prRatio = RebirthDetector.ComputeGoldRatioOnScreen(pr);
                                        if (prRatio >= RebirthDetector.GoldThreshold)
                                        {
                                            liveStatusText = "REBIRTH — KONFIRMASI POPUP";
                                            liveLogText = "Popup muncul! Mengklik REBIRTH! konfirmasi...";
                                            if (token.WaitHandle.WaitOne(80))
                                            {
                                                break;
                                            }

                                            Point pc = config.HasCustomPopupRebirth
                                                ? config.CustomPopupRebirth
                                                : GetRegionCenter(pr);

                                            if (ClickUiTarget(pc, token))
                                            {
                                                Interlocked.Increment(ref totalRebirths);
                                                liveLogText = string.Format("Rebirth #{0} berhasil! Lanjut training...", Interlocked.Read(ref totalRebirths));
                                                confirmed = true;
                                                token.WaitHandle.WaitOne(450);
                                            }
                                            break;
                                        }
                                    }

                                    Point trainBack = ResolveTrainPoint(clientRect, startCursor, fromHotkey);
                                    NativeMethods.MoveCursorAndNudge(trainBack.X, trainBack.Y);
                                    positionedForTrain = true;

                                    if (!confirmed && !token.IsCancellationRequested)
                                    {
                                        liveLogText = "Popup belum muncul, akan dicek ulang...";
                                    }
                                }

                                nextClickAt = sw.ElapsedMilliseconds + 100;
                                lastRebirthCheckAt = sw.ElapsedMilliseconds;
                                continue;
                            }

                            if (autoClose && (nowMs - lastCloseClickedAt >= 1500))
                            {
                                Rectangle dailyCloseR = RebirthDetector.GetNormalizedRect(
                                    clientRect, RebirthDetector.DailyCloseX0, RebirthDetector.DailyCloseY0,
                                    RebirthDetector.DailyCloseX1, RebirthDetector.DailyCloseY1);
                                Rectangle profileCloseR = RebirthDetector.GetNormalizedRect(
                                    clientRect, RebirthDetector.ProfileCloseX0, RebirthDetector.ProfileCloseY0,
                                    RebirthDetector.ProfileCloseX1, RebirthDetector.ProfileCloseY1);

                                double dailyCloseRatio = RebirthDetector.ComputeCloseRatioOnScreen(dailyCloseR);
                                double profileCloseRatio = (dailyCloseRatio >= RebirthDetector.CloseThreshold)
                                    ? 0.0
                                    : RebirthDetector.ComputeCloseRatioOnScreen(profileCloseR);

                                if (dailyCloseRatio >= RebirthDetector.CloseThreshold || profileCloseRatio >= RebirthDetector.CloseThreshold)
                                {
                                    bool isDaily = (dailyCloseRatio >= RebirthDetector.CloseThreshold);
                                    Rectangle targetCloseR = isDaily ? dailyCloseR : profileCloseR;
                                    liveStatusState = 2;
                                    liveStatusText = isDaily ? "MENUTUP DAILY REWARD" : "MENUTUP PROFILE";
                                    liveLogText = isDaily ? "Popup Daily Reward terdeteksi! Menutup..." : "Popup Profile terdeteksi! Menutup...";

                                    if (ClickUiTarget(GetRegionCenter(targetCloseR), token))
                                    {
                                        lastCloseClickedAt = sw.ElapsedMilliseconds;
                                        token.WaitHandle.WaitOne(300);

                                        Point trainBack = ResolveTrainPoint(clientRect, startCursor, fromHotkey);
                                        NativeMethods.MoveCursorAndNudge(trainBack.X, trainBack.Y);
                                        positionedForTrain = true;
                                    }

                                    nextClickAt = sw.ElapsedMilliseconds + 100;
                                    lastRebirthCheckAt = sw.ElapsedMilliseconds;
                                    continue;
                                }
                            }

                            if (autoRush && (nowMs - lastRushClickedAt >= 5000))
                            {
                                Rectangle rushRegion = GetStrengthRushRegion(clientRect);
                                Point rushCentroid;
                                double rushRatio = RebirthDetector.ComputeRushTargetOnScreen(rushRegion, out rushCentroid);
                                double threshold = config.HasCustomStrengthRush
                                    ? RebirthDetector.RushCustomThreshold
                                    : RebirthDetector.RushThreshold;

                                if (rushRatio >= threshold)
                                {
                                    liveStatusState = 2;
                                    liveStatusText = "AKTIF — STRENGTH RUSH +10X";
                                    liveLogText = "Strength Rush +10X siap! Mengklik CLAIM...";

                                    Point rushCenter = config.HasCustomStrengthRush
                                        ? config.CustomStrengthRush
                                        : rushCentroid;

                                    if (ClickUiTarget(rushCenter, token))
                                    {
                                        lastRushClickedAt = sw.ElapsedMilliseconds;
                                        liveLogText = "Strength Rush +10X diaktifkan! Lanjut training...";
                                        token.WaitHandle.WaitOne(350);

                                        Point trainBack = ResolveTrainPoint(clientRect, startCursor, fromHotkey);
                                        NativeMethods.MoveCursorAndNudge(trainBack.X, trainBack.Y);
                                        positionedForTrain = true;
                                    }

                                    nextClickAt = sw.ElapsedMilliseconds + 100;
                                    lastRebirthCheckAt = sw.ElapsedMilliseconds;
                                    continue;
                                }
                            }
                        }

                        // Normal 50ms training click
                        liveStatusState = 1;
                        liveStatusText = string.Format("AKTIF — TRAINING ({0} ms)", intervalMs);

                        if (!positionedForTrain)
                        {
                            Point trainPt = ResolveTrainPoint(clientRect, startCursor, fromHotkey);
                            NativeMethods.MoveCursorAndNudge(trainPt.X, trainPt.Y);
                            positionedForTrain = true;
                        }

                        SendSingleClick(downFlag, upFlag, holdMs, token);
                    }

                    nextClickAt += intervalMs;
                    long after = sw.ElapsedMilliseconds;
                    if (nextClickAt < after)
                    {
                        nextClickAt = after;
                    }

                    int remaining = (int)(nextClickAt - after);
                    if (remaining > 0)
                    {
                        if (token.WaitHandle.WaitOne(remaining))
                        {
                            break;
                        }
                    }
                }
            }
            finally
            {
                NativeMethods.timeEndPeriod(1);
            }
        }

        protected override void OnHandleDestroyed(EventArgs e)
        {
            if (hotkeyToggleRegistered)
            {
                NativeMethods.UnregisterHotKey(this.Handle, HOTKEY_TOGGLE);
                hotkeyToggleRegistered = false;
            }
            if (hotkeysCalRegistered)
            {
                NativeMethods.UnregisterHotKey(this.Handle, HOTKEY_CAL_TRAIN);
                NativeMethods.UnregisterHotKey(this.Handle, HOTKEY_CAL_BOTTOM);
                NativeMethods.UnregisterHotKey(this.Handle, HOTKEY_CAL_POPUP);
                NativeMethods.UnregisterHotKey(this.Handle, HOTKEY_CAL_RUSH);
                hotkeysCalRegistered = false;
            }
            base.OnHandleDestroyed(e);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            StopRunning();
            if (uiTimer != null)
            {
                uiTimer.Stop();
                uiTimer.Dispose();
                uiTimer = null;
            }
            base.OnFormClosing(e);
        }

        public static int RunSelfTest(string[] imagePaths)
        {
            int inputSize = Marshal.SizeOf(typeof(NativeMethods.INPUT));
            int expectedSize = (IntPtr.Size == 8) ? 40 : 28;
            if (inputSize != expectedSize)
            {
                Console.Error.WriteLine(string.Format("FAIL: INPUT size={0}, expected={1}", inputSize, expectedSize));
                return 1;
            }

            NativeMethods.timeBeginPeriod(1);
            NativeMethods.timeEndPeriod(1);

            using (MainForm form = new MainForm())
            {
                IntPtr h = form.Handle;
                if (h == IntPtr.Zero)
                {
                    Console.Error.WriteLine("FAIL: Could not create form handle.");
                    return 2;
                }
                Console.WriteLine(string.Format("OK: Hotkey Alt+V registered={0}, CalHotkeys={1}.", form.hotkeyToggleRegistered, form.hotkeysCalRegistered));
                Console.WriteLine(string.Format("OK: INPUT size={0} bytes ({1}-bit), default interval={2} ms.", inputSize, IntPtr.Size * 8, form.intervalInput.Value));
            }

            if (imagePaths != null && imagePaths.Length > 0)
            {
                for (int i = 0; i < imagePaths.Length; i++)
                {
                    string path = imagePaths[i];
                    if (!File.Exists(path))
                    {
                        Console.Error.WriteLine("FAIL: Missing test image " + path);
                        return 3;
                    }
                    using (Bitmap bmp = new Bitmap(path))
                    {
                        Rectangle full = new Rectangle(0, 0, bmp.Width, bmp.Height);
                        Rectangle bottomR = RebirthDetector.GetNormalizedRect(full, RebirthDetector.BottomX0, RebirthDetector.BottomY0, RebirthDetector.BottomX1, RebirthDetector.BottomY1);
                        Rectangle popupR = RebirthDetector.GetNormalizedRect(full, RebirthDetector.PopupX0, RebirthDetector.PopupY0, RebirthDetector.PopupX1, RebirthDetector.PopupY1);
                        Rectangle rushR = RebirthDetector.GetNormalizedRect(full, RebirthDetector.RushX0, RebirthDetector.RushY0, RebirthDetector.RushX1, RebirthDetector.RushY1);
                        Rectangle dailyR = RebirthDetector.GetNormalizedRect(full, RebirthDetector.DailyCloseX0, RebirthDetector.DailyCloseY0, RebirthDetector.DailyCloseX1, RebirthDetector.DailyCloseY1);
                        Rectangle profileR = RebirthDetector.GetNormalizedRect(full, RebirthDetector.ProfileCloseX0, RebirthDetector.ProfileCloseY0, RebirthDetector.ProfileCloseX1, RebirthDetector.ProfileCloseY1);
                        double br = RebirthDetector.ComputeGoldRatioFromBitmap(bmp, bottomR);
                        double pr = RebirthDetector.ComputeGoldRatioFromBitmap(bmp, popupR);
                        double rr = RebirthDetector.ComputeRushRatioFromBitmap(bmp, rushR);
                        double dr = RebirthDetector.ComputeCloseRatioFromBitmap(bmp, dailyR);
                        double pfr = RebirthDetector.ComputeCloseRatioFromBitmap(bmp, profileR);
                        string state = (pr >= RebirthDetector.GoldThreshold) ? "POPUP_REBIRTH" :
                                       (dr >= RebirthDetector.CloseThreshold) ? "DAILY_CLOSE" :
                                       (pfr >= RebirthDetector.CloseThreshold) ? "PROFILE_CLOSE" :
                                       (br >= RebirthDetector.GoldThreshold) ? "BOTTOM_REBIRTH" : "NORMAL_TRAINING";
                        Console.WriteLine(string.Format("IMG {0}: state={1} (bottom={2:P1}, popup={3:P1}, rush={4:P1}, daily={5:P1}, profile={6:P1})", i + 1, state, br, pr, rr, dr, pfr));
                    }
                }
            }

            return 0;
        }
    }

    internal static class Program
    {
        [STAThread]
        private static int Main(string[] args)
        {
            NativeMethods.EnablePerMonitorDpiAwareness();

            if (args != null && args.Length > 0 && args[0] == "--self-test")
            {
                string[] imgs = new string[Math.Max(0, args.Length - 1)];
                for (int i = 1; i < args.Length; i++)
                {
                    imgs[i - 1] = args[i];
                }
                return MainForm.RunSelfTest(imgs);
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
            return 0;
        }
    }
}
