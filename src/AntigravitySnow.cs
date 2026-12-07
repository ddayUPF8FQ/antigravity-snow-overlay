using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;

namespace AntigravitySnow
{
    internal static class NativeMethods
    {
        public const int GWL_EXSTYLE = -20;
        public const int WS_EX_LAYERED = 0x00080000;
        public const int WS_EX_TRANSPARENT = 0x00000020;
        public const int WS_EX_TOOLWINDOW = 0x00000080;
        public const int WS_EX_NOACTIVATE = 0x08000000;
        public const int WS_EX_TOPMOST = 0x00000008;

        public const uint SWP_NOSIZE = 0x0001;
        public const uint SWP_NOMOVE = 0x0002;
        public const uint SWP_NOZORDER = 0x0004;
        public const uint SWP_NOACTIVATE = 0x0010;
        public const uint SWP_SHOWWINDOW = 0x0040;
        public const uint SWP_HIDEWINDOW = 0x0080;

        public static readonly IntPtr HWND_TOP = new IntPtr(0);
        public static readonly IntPtr HWND_TOPMOST = new IntPtr(-1);
        public static readonly IntPtr HWND_NOTOPMOST = new IntPtr(-2);

        public const uint GW_HWNDPREV = 3;
        public const uint GW_OWNER = 4;

        public const int DWMWA_EXTENDED_FRAME_BOUNDS = 9;
        public const int DWMWA_CLOAKED = 14;

        public const int ULW_ALPHA = 0x00000002;
        public const byte AC_SRC_OVER = 0x00;
        public const byte AC_SRC_ALPHA = 0x01;
        public const uint PROCESS_QUERY_LIMITED_INFORMATION = 0x1000;

        public delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

        [StructLayout(LayoutKind.Sequential)]
        public struct RECT
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;

            public int Width { get { return Right - Left; } }
            public int Height { get { return Bottom - Top; } }
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct POINT
        {
            public int X;
            public int Y;
            public POINT(int x, int y) { X = x; Y = y; }
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct SIZE
        {
            public int cx;
            public int cy;
            public SIZE(int w, int h) { cx = w; cy = h; }
        }

        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct BLENDFUNCTION
        {
            public byte BlendOp;
            public byte BlendFlags;
            public byte SourceConstantAlpha;
            public byte AlphaFormat;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct BITMAPINFOHEADER
        {
            public uint biSize;
            public int biWidth;
            public int biHeight;
            public ushort biPlanes;
            public ushort biBitCount;
            public uint biCompression;
            public uint biSizeImage;
            public int biXPelsPerMeter;
            public int biYPelsPerMeter;
            public uint biClrUsed;
            public uint biClrImportant;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct BITMAPINFO
        {
            public BITMAPINFOHEADER bmiHeader;
            public uint bmiColors;
        }

        [DllImport("user32.dll")]
        public static extern bool SetProcessDpiAwarenessContext(IntPtr dpiContext);

        [DllImport("user32.dll")]
        public static extern bool SetProcessDPIAware();

        [DllImport("user32.dll")]
        public static extern bool EnumWindows(EnumWindowsProc lpEnumFunc, IntPtr lParam);

        [DllImport("user32.dll")]
        public static extern bool IsWindow(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern bool IsWindowVisible(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern bool IsIconic(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern bool IsZoomed(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll")]
        public static extern IntPtr GetWindow(IntPtr hWnd, uint uCmd);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern int GetWindowLong(IntPtr hWnd, int nIndex);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        public static extern int GetWindowText(IntPtr hWnd, StringBuilder lpString, int nMaxCount);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        public static extern int GetWindowTextLength(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

        [DllImport("user32.dll")]
        public static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);

        [DllImport("user32.dll")]
        public static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);

        [DllImport("user32.dll", ExactSpelling = true, SetLastError = true)]
        public static extern bool UpdateLayeredWindow(
            IntPtr hwnd,
            IntPtr hdcDst,
            ref POINT pptDst,
            ref SIZE psize,
            IntPtr hdcSrc,
            ref POINT pptSrc,
            int crKey,
            ref BLENDFUNCTION pblend,
            int dwFlags);

        [DllImport("user32.dll", ExactSpelling = true)]
        public static extern IntPtr GetDC(IntPtr hWnd);

        [DllImport("user32.dll", ExactSpelling = true)]
        public static extern int ReleaseDC(IntPtr hWnd, IntPtr hDC);

        [DllImport("user32.dll")]
        public static extern bool DestroyIcon(IntPtr handle);

        [DllImport("gdi32.dll", ExactSpelling = true, SetLastError = true)]
        public static extern IntPtr CreateCompatibleDC(IntPtr hDC);

        [DllImport("gdi32.dll", ExactSpelling = true, SetLastError = true)]
        public static extern bool DeleteDC(IntPtr hdc);

        [DllImport("gdi32.dll", ExactSpelling = true)]
        public static extern IntPtr SelectObject(IntPtr hDC, IntPtr hObject);

        [DllImport("gdi32.dll", ExactSpelling = true, SetLastError = true)]
        public static extern bool DeleteObject(IntPtr hObject);

        [DllImport("gdi32.dll", ExactSpelling = true, SetLastError = true)]
        public static extern IntPtr CreateDIBSection(
            IntPtr hdc,
            [In] ref BITMAPINFO pbmi,
            uint iUsage,
            out IntPtr ppvBits,
            IntPtr hSection,
            uint dwOffset);

        [DllImport("dwmapi.dll")]
        public static extern int DwmGetWindowAttribute(IntPtr hwnd, int dwAttribute, out RECT pvAttribute, int cbAttribute);

        [DllImport("dwmapi.dll")]
        public static extern int DwmGetWindowAttribute(IntPtr hwnd, int dwAttribute, out int pvAttribute, int cbAttribute);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern IntPtr OpenProcess(uint processAccess, bool bInheritHandle, uint processId);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern bool CloseHandle(IntPtr hObject);

        [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        public static extern bool QueryFullProcessImageName(IntPtr hProcess, int dwFlags, StringBuilder lpExeName, ref int lpdwSize);

        public static string QueryProcessImagePath(uint pid)
        {
            if (pid == 0) return string.Empty;
            IntPtr hProc = OpenProcess(PROCESS_QUERY_LIMITED_INFORMATION, false, pid);
            if (hProc == IntPtr.Zero) return string.Empty;
            try
            {
                int size = 1024;
                StringBuilder sb = new StringBuilder(size);
                if (QueryFullProcessImageName(hProc, 0, sb, ref size))
                    return sb.ToString();
            }
            catch { }
            finally
            {
                CloseHandle(hProc);
            }
            return string.Empty;
        }

        public static void EnablePerMonitorDpi()
        {
            try
            {
                // DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 = -4
                if (SetProcessDpiAwarenessContext(new IntPtr(-4)))
                    return;
            }
            catch { }

            try
            {
                SetProcessDPIAware();
            }
            catch { }
        }

        public static string GetWindowTitle(IntPtr hWnd)
        {
            int len = GetWindowTextLength(hWnd);
            if (len <= 0) return string.Empty;
            StringBuilder sb = new StringBuilder(len + 2);
            GetWindowText(hWnd, sb, sb.Capacity);
            return sb.ToString();
        }

        public static bool TryGetVisibleWindowBounds(IntPtr hWnd, out RECT rect)
        {
            int hr = DwmGetWindowAttribute(hWnd, DWMWA_EXTENDED_FRAME_BOUNDS, out rect, Marshal.SizeOf(typeof(RECT)));
            if (hr == 0 && rect.Width > 0 && rect.Height > 0)
                return true;
            return GetWindowRect(hWnd, out rect);
        }

        public static bool IsWindowCloaked(IntPtr hWnd)
        {
            int cloaked = 0;
            int hr = DwmGetWindowAttribute(hWnd, DWMWA_CLOAKED, out cloaked, sizeof(int));
            return hr == 0 && cloaked != 0;
        }
    }

    internal enum SnowDensity
    {
        Light = 70,
        Medium = 140,
        Heavy = 250
    }

    internal sealed class SnowSettings
    {
        public bool Paused = false;
        public SnowDensity Density = SnowDensity.Medium;
        public bool ShowTopFrost = true;
        public bool CursorBreeze = true;
        public bool OnlyWhenFocused = false;
        public IntPtr ManualTargetHwnd = IntPtr.Zero; // Zero = Auto-detect Antigravity windows

        public static string DefaultStateFilePath()
        {
            return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "state.json");
        }

        public void LoadFromFile(string path)
        {
            try
            {
                if (string.IsNullOrEmpty(path) || !File.Exists(path))
                    return;
                string json = File.ReadAllText(path, Encoding.UTF8);
                bool b;
                if (TryParseBool(json, "enabled", out b)) Paused = !b;
                if (TryParseBool(json, "topFrost", out b)) ShowTopFrost = b;
                if (TryParseBool(json, "cursorBreeze", out b)) CursorBreeze = b;
                if (TryParseBool(json, "onlyWhenFocused", out b)) OnlyWhenFocused = b;

                string d = ParseString(json, "density");
                if (string.Equals(d, "light", StringComparison.OrdinalIgnoreCase))
                    Density = SnowDensity.Light;
                else if (string.Equals(d, "heavy", StringComparison.OrdinalIgnoreCase))
                    Density = SnowDensity.Heavy;
                else if (string.Equals(d, "medium", StringComparison.OrdinalIgnoreCase))
                    Density = SnowDensity.Medium;
            }
            catch { }
        }

        public void SaveToFile(string path)
        {
            try
            {
                if (string.IsNullOrEmpty(path)) return;
                string dir = Path.GetDirectoryName(path);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                    Directory.CreateDirectory(dir);

                string densityStr = "medium";
                if (Density == SnowDensity.Light) densityStr = "light";
                else if (Density == SnowDensity.Heavy) densityStr = "heavy";

                string json = string.Format(
                    "{{\n  \"enabled\": {0},\n  \"density\": \"{1}\",\n  \"topFrost\": {2},\n  \"cursorBreeze\": {3},\n  \"onlyWhenFocused\": {4}\n}}\n",
                    (!Paused) ? "true" : "false",
                    densityStr,
                    ShowTopFrost ? "true" : "false",
                    CursorBreeze ? "true" : "false",
                    OnlyWhenFocused ? "true" : "false");

                string tmp = path + ".tmp";
                File.WriteAllText(tmp, json, Encoding.UTF8);
                if (File.Exists(path)) File.Delete(path);
                File.Move(tmp, path);
            }
            catch { }
        }

        private static bool TryParseBool(string json, string key, out bool value)
        {
            value = false;
            Match m = Regex.Match(json, "\"" + Regex.Escape(key) + "\"\\s*:\\s*(true|false)", RegexOptions.IgnoreCase);
            if (!m.Success) return false;
            value = string.Equals(m.Groups[1].Value, "true", StringComparison.OrdinalIgnoreCase);
            return true;
        }

        private static string ParseString(string json, string key)
        {
            Match m = Regex.Match(json, "\"" + Regex.Escape(key) + "\"\\s*:\\s*\"([^\"]*)\"", RegexOptions.IgnoreCase);
            return m.Success ? m.Groups[1].Value : string.Empty;
        }
    }

    internal sealed class SpriteAtlas : IDisposable
    {
        // Soft dot sprites: [opacityTier 0..2][sizeTier 0..2]
        public readonly Bitmap[][] SoftDots;
        // Crystal sprites: [opacityTier 0..1][rotationStep 0..23] (covers 0..60 deg due to 6-fold symmetry)
        public readonly Bitmap[][] Crystals;

        public const int RotationSteps = 24;

        public SpriteAtlas()
        {
            int[] dotAlphas = new int[] { 95, 155, 220 };
            int[] dotSizes = new int[] { 6, 10, 16 };
            SoftDots = new Bitmap[dotAlphas.Length][];
            for (int a = 0; a < dotAlphas.Length; a++)
            {
                SoftDots[a] = new Bitmap[dotSizes.Length];
                for (int s = 0; s < dotSizes.Length; s++)
                {
                    SoftDots[a][s] = CreateSoftDotSprite(dotSizes[s], dotAlphas[a]);
                }
            }

            int[] crystalAlphas = new int[] { 130, 200 };
            Crystals = new Bitmap[crystalAlphas.Length][];
            for (int a = 0; a < crystalAlphas.Length; a++)
            {
                Crystals[a] = new Bitmap[RotationSteps];
                for (int r = 0; r < RotationSteps; r++)
                {
                    float angleDeg = (60.0f / RotationSteps) * r;
                    Crystals[a][r] = CreateCrystalSprite(22, crystalAlphas[a], angleDeg);
                }
            }
        }

        private static Bitmap CreateSoftDotSprite(int size, int maxAlpha)
        {
            Bitmap bmp = new Bitmap(size, size, PixelFormat.Format32bppPArgb);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                using (GraphicsPath path = new GraphicsPath())
                {
                    path.AddEllipse(0.5f, 0.5f, size - 1f, size - 1f);
                    using (PathGradientBrush pgb = new PathGradientBrush(path))
                    {
                        pgb.CenterPoint = new PointF(size * 0.5f, size * 0.5f);
                        pgb.CenterColor = Color.FromArgb(maxAlpha, 245, 250, 255);
                        pgb.SurroundColors = new Color[] { Color.FromArgb(0, 210, 235, 255) };
                        pgb.FocusScales = new PointF(0.22f, 0.22f);
                        g.FillPath(pgb, path);
                    }
                }
            }
            return bmp;
        }

        private static Bitmap CreateCrystalSprite(int size, int alpha, float angleDegrees)
        {
            Bitmap bmp = new Bitmap(size, size, PixelFormat.Format32bppPArgb);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                float cx = size * 0.5f;
                float cy = size * 0.5f;
                float radius = size * 0.40f;

                // Subtle soft glow behind crystal center
                using (GraphicsPath glowPath = new GraphicsPath())
                {
                    glowPath.AddEllipse(cx - radius, cy - radius, radius * 2f, radius * 2f);
                    using (PathGradientBrush pgb = new PathGradientBrush(glowPath))
                    {
                        pgb.CenterColor = Color.FromArgb(alpha / 3, 215, 238, 255);
                        pgb.SurroundColors = new Color[] { Color.FromArgb(0, 215, 238, 255) };
                        g.FillPath(pgb, glowPath);
                    }
                }

                g.TranslateTransform(cx, cy);
                g.RotateTransform(angleDegrees);

                using (Pen mainPen = new Pen(Color.FromArgb(alpha, 240, 248, 255), 1.25f))
                using (Pen branchPen = new Pen(Color.FromArgb((alpha * 4) / 5, 225, 242, 255), 1.0f))
                {
                    mainPen.StartCap = LineCap.Round;
                    mainPen.EndCap = LineCap.Round;
                    branchPen.StartCap = LineCap.Round;
                    branchPen.EndCap = LineCap.Round;

                    for (int i = 0; i < 6; i++)
                    {
                        g.DrawLine(mainPen, 0f, 0f, 0f, -radius);

                        // Inner V branch
                        float b1 = -radius * 0.48f;
                        float l1 = radius * 0.28f;
                        g.DrawLine(branchPen, 0f, b1, -l1 * 0.866f, b1 - l1 * 0.5f);
                        g.DrawLine(branchPen, 0f, b1, l1 * 0.866f, b1 - l1 * 0.5f);

                        // Outer V branch
                        float b2 = -radius * 0.74f;
                        float l2 = radius * 0.20f;
                        g.DrawLine(branchPen, 0f, b2, -l2 * 0.866f, b2 - l2 * 0.5f);
                        g.DrawLine(branchPen, 0f, b2, l2 * 0.866f, b2 - l2 * 0.5f);

                        g.RotateTransform(60f);
                    }
                }
            }
            return bmp;
        }

        public static Icon CreateTraySnowIcon()
        {
            using (Bitmap bmp = new Bitmap(32, 32, PixelFormat.Format32bppArgb))
            {
                using (Graphics g = Graphics.FromImage(bmp))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.Clear(Color.Transparent);

                    using (LinearGradientBrush bg = new LinearGradientBrush(
                        new Rectangle(2, 2, 28, 28),
                        Color.FromArgb(255, 38, 92, 168),
                        Color.FromArgb(255, 20, 48, 102),
                        LinearGradientMode.ForwardDiagonal))
                    {
                        g.FillEllipse(bg, 2, 2, 28, 28);
                    }

                    g.TranslateTransform(16f, 16f);
                    using (Pen pen = new Pen(Color.FromArgb(250, 245, 252, 255), 2.0f))
                    {
                        pen.StartCap = LineCap.Round;
                        pen.EndCap = LineCap.Round;
                        for (int i = 0; i < 6; i++)
                        {
                            g.DrawLine(pen, 0f, 0f, 0f, -10.5f);
                            g.DrawLine(pen, 0f, -6.2f, -3.0f, -8.4f);
                            g.DrawLine(pen, 0f, -6.2f, 3.0f, -8.4f);
                            g.RotateTransform(60f);
                        }
                    }
                }
                IntPtr hIcon = bmp.GetHicon();
                Icon temp = Icon.FromHandle(hIcon);
                Icon cloned = (Icon)temp.Clone();
                NativeMethods.DestroyIcon(hIcon);
                return cloned;
            }
        }

        public void Dispose()
        {
            if (SoftDots != null)
            {
                for (int a = 0; a < SoftDots.Length; a++)
                    for (int s = 0; s < SoftDots[a].Length; s++)
                        if (SoftDots[a][s] != null) SoftDots[a][s].Dispose();
            }
            if (Crystals != null)
            {
                for (int a = 0; a < Crystals.Length; a++)
                    for (int r = 0; r < Crystals[a].Length; r++)
                        if (Crystals[a][r] != null) Crystals[a][r].Dispose();
            }
        }
    }

    internal struct Snowflake
    {
        public float X;
        public float Y;
        public float SpeedY;
        public float DriftAmp;
        public float DriftFreq;
        public float Phase;
        public float Size;
        public float Vx;
        public float Vy;
        public float Angle;      // 0..60 degrees
        public float SpinSpeed;
        public byte Kind;        // 0 = soft dot, 1 = crystal
        public byte OpacityTier;
        public byte SizeTier;
    }

    internal sealed class SnowOverlayWindow : Form
    {
        private readonly IntPtr _targetHwnd;
        private readonly SpriteAtlas _atlas;
        private readonly SnowSettings _settings;
        private readonly Random _rng;

        private Snowflake[] _flakes;
        private int _activeCount;

        // Shared DIB section for zero-copy UpdateLayeredWindow
        private IntPtr _memDc = IntPtr.Zero;
        private IntPtr _hDib = IntPtr.Zero;
        private IntPtr _oldObj = IntPtr.Zero;
        private Bitmap _surfaceBitmap = null;
        private Graphics _surfaceGraphics = null;
        private int _surfaceW = 0;
        private int _surfaceH = 0;

        private int _lastX = int.MinValue;
        private int _lastY = int.MinValue;
        private int _lastW = 0;
        private int _lastH = 0;
        private bool _isShown = false;
        private bool _isMaximized = false;

        private float _time = 0f;
        private Point _prevCursor;
        private bool _hasPrevCursor = false;

        public IntPtr TargetHwnd { get { return _targetHwnd; } }

        public SnowOverlayWindow(IntPtr targetHwnd, SpriteAtlas atlas, SnowSettings settings, int seed)
        {
            _targetHwnd = targetHwnd;
            _atlas = atlas;
            _settings = settings;
            _rng = new Random(seed);

            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.Manual;
            Text = "AntigravitySnowOverlay";

            _flakes = new Snowflake[300];
            _activeCount = (int)_settings.Density;

            // Create window handle immediately without showing/activating
            CreateHandle();
        }

        protected override bool ShowWithoutActivation
        {
            get { return true; }
        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= NativeMethods.WS_EX_LAYERED
                            | NativeMethods.WS_EX_TRANSPARENT
                            | NativeMethods.WS_EX_TOOLWINDOW
                            | NativeMethods.WS_EX_NOACTIVATE;
                return cp;
            }
        }

        public bool SyncWithTargetAndStep(float dt, IntPtr foregroundHwnd, uint foregroundPid, uint targetPid)
        {
            if (!NativeMethods.IsWindow(_targetHwnd))
                return false;

            if (_settings.Paused
                || !NativeMethods.IsWindowVisible(_targetHwnd)
                || NativeMethods.IsIconic(_targetHwnd)
                || NativeMethods.IsWindowCloaked(_targetHwnd))
            {
                HideOverlay();
                return true;
            }

            bool targetActive = (foregroundHwnd == _targetHwnd) || (foregroundPid != 0 && foregroundPid == targetPid);
            if (_settings.OnlyWhenFocused && !targetActive)
            {
                HideOverlay();
                return true;
            }

            NativeMethods.RECT rect;
            if (!NativeMethods.TryGetVisibleWindowBounds(_targetHwnd, out rect))
            {
                HideOverlay();
                return true;
            }

            int w = rect.Width;
            int h = rect.Height;
            if (w < 120 || h < 120)
            {
                HideOverlay();
                return true;
            }

            _isMaximized = NativeMethods.IsZoomed(_targetHwnd);

            bool boundsChanged = (rect.Left != _lastX || rect.Top != _lastY || w != _lastW || h != _lastH);
            if (_surfaceW == 0 && _surfaceH == 0)
            {
                InitFlakes(w, h);
            }
            else if (w != _lastW || h != _lastH)
            {
                RescaleFlakes(_lastW, _lastH, w, h);
            }

            EnsureSurface(w, h);
            if (!UpdateZOrderAndPosition(rect.Left, rect.Top, w, h, boundsChanged, targetActive))
            {
                HideOverlay();
                return true;
            }

            _lastX = rect.Left;
            _lastY = rect.Top;
            _lastW = w;
            _lastH = h;

            StepPhysics(dt, rect.Left, rect.Top, w, h);
            RenderFrame(rect.Left, rect.Top, w, h);
            return true;
        }

        private void HideOverlay()
        {
            if (_isShown && IsHandleCreated)
            {
                NativeMethods.SetWindowPos(
                    Handle,
                    IntPtr.Zero,
                    0, 0, 0, 0,
                    NativeMethods.SWP_NOMOVE | NativeMethods.SWP_NOSIZE | NativeMethods.SWP_NOZORDER | NativeMethods.SWP_NOACTIVATE | NativeMethods.SWP_HIDEWINDOW);
                _isShown = false;
            }
        }

        private bool UpdateZOrderAndPosition(int x, int y, int w, int h, bool boundsChanged, bool targetActive)
        {
            IntPtr prev = NativeMethods.GetWindow(_targetHwnd, NativeMethods.GW_HWNDPREV);
            bool selfTopMost = (NativeMethods.GetWindowLong(Handle, NativeMethods.GWL_EXSTYLE) & NativeMethods.WS_EX_TOPMOST) != 0;
            bool targetTopMost = (NativeMethods.GetWindowLong(_targetHwnd, NativeMethods.GWL_EXSTYLE) & NativeMethods.WS_EX_TOPMOST) != 0;

            // If we previously elevated ourselves to TOPMOST as a UIPI fallback for an elevated target window,
            // drop TOPMOST / hide as soon as the elevated target window is no longer active.
            if (selfTopMost && !targetTopMost)
            {
                if (!targetActive)
                {
                    NativeMethods.SetWindowPos(
                        Handle,
                        NativeMethods.HWND_NOTOPMOST,
                        0, 0, 0, 0,
                        NativeMethods.SWP_NOMOVE | NativeMethods.SWP_NOSIZE | NativeMethods.SWP_NOACTIVATE | NativeMethods.SWP_HIDEWINDOW);
                    _isShown = false;
                    return false;
                }
                if (!boundsChanged && _isShown)
                    return true;

                NativeMethods.SetWindowPos(Handle, NativeMethods.HWND_TOPMOST, x, y, w, h, NativeMethods.SWP_NOACTIVATE | NativeMethods.SWP_SHOWWINDOW);
                _isShown = true;
                return true;
            }

            bool alreadyDirectlyAbove = (prev == Handle);

            uint flags = NativeMethods.SWP_NOACTIVATE;
            if (!_isShown)
                flags |= NativeMethods.SWP_SHOWWINDOW;
            if (!boundsChanged)
                flags |= (NativeMethods.SWP_NOMOVE | NativeMethods.SWP_NOSIZE);

            if (alreadyDirectlyAbove)
            {
                if (!boundsChanged && _isShown)
                    return true;

                NativeMethods.SetWindowPos(Handle, IntPtr.Zero, x, y, w, h, flags | NativeMethods.SWP_NOZORDER);
                _isShown = true;
                return true;
            }

            if (targetTopMost != selfTopMost)
            {
                NativeMethods.SetWindowPos(
                    Handle,
                    targetTopMost ? NativeMethods.HWND_TOPMOST : NativeMethods.HWND_NOTOPMOST,
                    x, y, w, h,
                    flags);
            }

            // Re-query predecessor of target window
            prev = NativeMethods.GetWindow(_targetHwnd, NativeMethods.GW_HWNDPREV);
            if (prev == Handle)
            {
                _isShown = true;
                return true;
            }

            IntPtr insertAfter;
            if (prev == IntPtr.Zero)
            {
                insertAfter = targetTopMost ? NativeMethods.HWND_TOPMOST : NativeMethods.HWND_TOP;
            }
            else
            {
                bool prevTopMost = (NativeMethods.GetWindowLong(prev, NativeMethods.GWL_EXSTYLE) & NativeMethods.WS_EX_TOPMOST) != 0;
                if (!targetTopMost && prevTopMost)
                {
                    insertAfter = NativeMethods.HWND_TOP;
                }
                else
                {
                    insertAfter = prev;
                }
            }

            NativeMethods.SetWindowPos(Handle, insertAfter, x, y, w, h, flags);

            // Check if UIPI prevented non-topmost placement above an Administrator target window
            IntPtr newPrev = NativeMethods.GetWindow(_targetHwnd, NativeMethods.GW_HWNDPREV);
            if (newPrev != Handle && !targetTopMost)
            {
                if (targetActive)
                {
                    NativeMethods.SetWindowPos(Handle, NativeMethods.HWND_TOPMOST, x, y, w, h, NativeMethods.SWP_NOACTIVATE | NativeMethods.SWP_SHOWWINDOW);
                    _isShown = true;
                    return true;
                }
                return false;
            }

            _isShown = true;
            return true;
        }

        private void InitFlakes(int w, int h)
        {
            for (int i = 0; i < _flakes.Length; i++)
            {
                ResetFlake(ref _flakes[i], w, h, true);
            }
        }

        private void RescaleFlakes(int oldW, int oldH, int newW, int newH)
        {
            if (oldW <= 0 || oldH <= 0) return;
            float sx = (float)newW / oldW;
            float sy = (float)newH / oldH;
            for (int i = 0; i < _flakes.Length; i++)
            {
                _flakes[i].X *= sx;
                _flakes[i].Y *= sy;
            }
        }

        private void ResetFlake(ref Snowflake f, int w, int h, bool randomY)
        {
            double roll = _rng.NextDouble();
            f.X = (float)(_rng.NextDouble() * (w + 40) - 20);
            f.Y = randomY ? (float)(_rng.NextDouble() * h) : -18f - (float)(_rng.NextDouble() * 25.0);
            f.Vx = 0f;
            f.Vy = 0f;
            f.Phase = (float)(_rng.NextDouble() * Math.PI * 2.0);

            if (roll < 0.45)
            {
                // Far background fine snow dust
                f.Kind = 0;
                f.SizeTier = 0;
                f.OpacityTier = (byte)(_rng.Next(0, 2)); // 0 or 1
                f.Size = 2.6f + (float)(_rng.NextDouble() * 2.2);
                f.SpeedY = 26f + (float)(_rng.NextDouble() * 22.0);
                f.DriftAmp = 8f + (float)(_rng.NextDouble() * 12.0);
                f.DriftFreq = 0.7f + (float)(_rng.NextDouble() * 0.8);
                f.Angle = 0f;
                f.SpinSpeed = 0f;
            }
            else if (roll < 0.87)
            {
                // Mid-layer soft glowing snow
                f.Kind = 0;
                f.SizeTier = (byte)(_rng.Next(1, 3)); // 1 or 2
                f.OpacityTier = (byte)(_rng.Next(1, 3)); // 1 or 2
                f.Size = 5.0f + (float)(_rng.NextDouble() * 4.8);
                f.SpeedY = 44f + (float)(_rng.NextDouble() * 34.0);
                f.DriftAmp = 14f + (float)(_rng.NextDouble() * 20.0);
                f.DriftFreq = 0.9f + (float)(_rng.NextDouble() * 1.0);
                f.Angle = 0f;
                f.SpinSpeed = 0f;
            }
            else
            {
                // Foreground 6-point ice crystal
                f.Kind = 1;
                f.SizeTier = 0;
                f.OpacityTier = (byte)(_rng.Next(0, 2));
                f.Size = 11.0f + (float)(_rng.NextDouble() * 7.5);
                f.SpeedY = 54f + (float)(_rng.NextDouble() * 36.0);
                f.DriftAmp = 18f + (float)(_rng.NextDouble() * 24.0);
                f.DriftFreq = 0.8f + (float)(_rng.NextDouble() * 0.9);
                f.Angle = (float)(_rng.NextDouble() * 60.0);
                f.SpinSpeed = (float)((_rng.NextDouble() * 36.0 + 12.0) * (_rng.Next(2) == 0 ? 1 : -1));
            }
        }

        private void StepPhysics(float dt, int winX, int winY, int w, int h)
        {
            _time += dt;
            _activeCount = Math.Min(_flakes.Length, (int)_settings.Density);

            // Natural slow-varying ambient breeze
            float globalWind = (float)(Math.Sin(_time * 0.37) * 14.0 + Math.Sin(_time * 0.13) * 9.0);

            // Passive cursor breeze
            float curLocalX = -9999f;
            float curLocalY = -9999f;
            float curVelX = 0f;
            float curVelY = 0f;
            bool applyBreeze = false;

            if (_settings.CursorBreeze)
            {
                Point cur = Cursor.Position;
                if (_hasPrevCursor)
                {
                    curVelX = (cur.X - _prevCursor.X) / Math.Max(0.008f, dt);
                    curVelY = (cur.Y - _prevCursor.Y) / Math.Max(0.008f, dt);
                    curLocalX = cur.X - winX;
                    curLocalY = cur.Y - winY;
                    float speedSq = curVelX * curVelX + curVelY * curVelY;
                    if (speedSq > 900f && curLocalX >= -30 && curLocalX <= w + 30 && curLocalY >= -30 && curLocalY <= h + 30)
                    {
                        applyBreeze = true;
                        // Clamp impulse
                        curVelX = Math.Max(-900f, Math.Min(900f, curVelX));
                        curVelY = Math.Max(-900f, Math.Min(900f, curVelY));
                    }
                }
                _prevCursor = cur;
                _hasPrevCursor = true;
            }

            float damping = (float)Math.Exp(-3.2 * dt);
            const float breezeRadiusSq = 95f * 95f;

            for (int i = 0; i < _activeCount; i++)
            {
                Snowflake f = _flakes[i];

                if (applyBreeze)
                {
                    float dx = f.X - curLocalX;
                    float dy = f.Y - curLocalY;
                    float distSq = dx * dx + dy * dy;
                    if (distSq < breezeRadiusSq)
                    {
                        float factor = (1.0f - distSq / breezeRadiusSq) * 0.20f;
                        f.Vx += curVelX * factor + (dx * 0.35f) * factor;
                        f.Vy += curVelY * factor * 0.5f;
                    }
                }

                float sway = (float)Math.Sin(_time * f.DriftFreq + f.Phase) * f.DriftAmp;
                f.X += (globalWind + sway + f.Vx) * dt;
                f.Y += (f.SpeedY + f.Vy) * dt;

                f.Vx *= damping;
                f.Vy *= damping;

                if (f.Kind == 1)
                {
                    f.Angle += f.SpinSpeed * dt;
                    while (f.Angle >= 60f) f.Angle -= 60f;
                    while (f.Angle < 0f) f.Angle += 60f;
                }

                if (f.Y > h + 20f)
                {
                    ResetFlake(ref f, w, h, false);
                }
                else if (f.X < -30f)
                {
                    f.X = w + 25f;
                }
                else if (f.X > w + 30f)
                {
                    f.X = -25f;
                }

                _flakes[i] = f;
            }
        }

        private void EnsureSurface(int w, int h)
        {
            if (_surfaceBitmap != null && _surfaceW == w && _surfaceH == h)
                return;

            ReleaseSurface();

            IntPtr screenDc = NativeMethods.GetDC(IntPtr.Zero);
            try
            {
                _memDc = NativeMethods.CreateCompatibleDC(screenDc);

                NativeMethods.BITMAPINFO bmi = new NativeMethods.BITMAPINFO();
                bmi.bmiHeader.biSize = (uint)Marshal.SizeOf(typeof(NativeMethods.BITMAPINFOHEADER));
                bmi.bmiHeader.biWidth = w;
                bmi.bmiHeader.biHeight = -h; // top-down DIB
                bmi.bmiHeader.biPlanes = 1;
                bmi.bmiHeader.biBitCount = 32;
                bmi.bmiHeader.biCompression = 0; // BI_RGB

                IntPtr pBits;
                _hDib = NativeMethods.CreateDIBSection(screenDc, ref bmi, 0, out pBits, IntPtr.Zero, 0);
                _oldObj = NativeMethods.SelectObject(_memDc, _hDib);

                _surfaceBitmap = new Bitmap(w, h, w * 4, PixelFormat.Format32bppPArgb, pBits);
                _surfaceGraphics = Graphics.FromImage(_surfaceBitmap);
                _surfaceGraphics.CompositingMode = CompositingMode.SourceOver;
                _surfaceGraphics.InterpolationMode = InterpolationMode.Bilinear;
                _surfaceGraphics.SmoothingMode = SmoothingMode.None;

                _surfaceW = w;
                _surfaceH = h;
            }
            finally
            {
                NativeMethods.ReleaseDC(IntPtr.Zero, screenDc);
            }
        }

        private static GraphicsPath CreateRoundedRectPath(int w, int h, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int d = radius * 2;
            path.AddArc(0, 0, d, d, 180, 90);
            path.AddArc(w - d, 0, d, d, 270, 90);
            path.AddArc(w - d, h - d, d, d, 0, 90);
            path.AddArc(0, h - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        private void RenderFrame(int x, int y, int w, int h)
        {
            if (_surfaceGraphics == null || _memDc == IntPtr.Zero)
                return;

            _surfaceGraphics.ResetClip();
            _surfaceGraphics.Clear(Color.Transparent);

            // Clip slightly for Windows 11 rounded corners when window is not maximized
            if (!_isMaximized)
            {
                using (GraphicsPath clipPath = CreateRoundedRectPath(w, h, 8))
                {
                    _surfaceGraphics.SetClip(clipPath);
                }
            }

            if (_settings.ShowTopFrost)
            {
                int frostH = Math.Min(32, h / 6);
                if (frostH > 4)
                {
                    using (LinearGradientBrush frostBrush = new LinearGradientBrush(
                        new Rectangle(0, 0, w, frostH),
                        Color.FromArgb(30, 195, 228, 255),
                        Color.FromArgb(0, 195, 228, 255),
                        LinearGradientMode.Vertical))
                    {
                        _surfaceGraphics.FillRectangle(frostBrush, 0, 0, w, frostH);
                    }
                }
            }

            for (int i = 0; i < _activeCount; i++)
            {
                Snowflake f = _flakes[i];
                Bitmap sprite;
                if (f.Kind == 0)
                {
                    sprite = _atlas.SoftDots[f.OpacityTier][f.SizeTier];
                }
                else
                {
                    int rotIdx = (int)(f.Angle * (SpriteAtlas.RotationSteps / 60.0f));
                    if (rotIdx < 0) rotIdx = 0;
                    else if (rotIdx >= SpriteAtlas.RotationSteps) rotIdx = SpriteAtlas.RotationSteps - 1;
                    sprite = _atlas.Crystals[f.OpacityTier][rotIdx];
                }

                float half = f.Size * 0.5f;
                _surfaceGraphics.DrawImage(sprite, f.X - half, f.Y - half, f.Size, f.Size);
            }

            _surfaceGraphics.Flush();

            IntPtr screenDc = NativeMethods.GetDC(IntPtr.Zero);
            try
            {
                NativeMethods.POINT topPos = new NativeMethods.POINT(x, y);
                NativeMethods.SIZE size = new NativeMethods.SIZE(w, h);
                NativeMethods.POINT ptSrc = new NativeMethods.POINT(0, 0);
                NativeMethods.BLENDFUNCTION blend = new NativeMethods.BLENDFUNCTION();
                blend.BlendOp = NativeMethods.AC_SRC_OVER;
                blend.BlendFlags = 0;
                blend.SourceConstantAlpha = 255;
                blend.AlphaFormat = NativeMethods.AC_SRC_ALPHA;

                NativeMethods.UpdateLayeredWindow(
                    Handle,
                    screenDc,
                    ref topPos,
                    ref size,
                    _memDc,
                    ref ptSrc,
                    0,
                    ref blend,
                    NativeMethods.ULW_ALPHA);
            }
            finally
            {
                NativeMethods.ReleaseDC(IntPtr.Zero, screenDc);
            }
        }

        private void ReleaseSurface()
        {
            if (_surfaceGraphics != null)
            {
                _surfaceGraphics.Dispose();
                _surfaceGraphics = null;
            }
            if (_surfaceBitmap != null)
            {
                _surfaceBitmap.Dispose();
                _surfaceBitmap = null;
            }
            if (_memDc != IntPtr.Zero)
            {
                if (_oldObj != IntPtr.Zero)
                {
                    NativeMethods.SelectObject(_memDc, _oldObj);
                    _oldObj = IntPtr.Zero;
                }
                if (_hDib != IntPtr.Zero)
                {
                    NativeMethods.DeleteObject(_hDib);
                    _hDib = IntPtr.Zero;
                }
                NativeMethods.DeleteDC(_memDc);
                _memDc = IntPtr.Zero;
            }
            _surfaceW = 0;
            _surfaceH = 0;
        }

        protected override void Dispose(bool disposing)
        {
            ReleaseSurface();
            base.Dispose(disposing);
        }
    }

    internal sealed class SnowAppContext : ApplicationContext
    {
        private readonly SnowSettings _settings = new SnowSettings();
        private readonly SpriteAtlas _atlas = new SpriteAtlas();
        private readonly Dictionary<IntPtr, SnowOverlayWindow> _overlays = new Dictionary<IntPtr, SnowOverlayWindow>();
        private readonly Dictionary<uint, string> _pidNameCache = new Dictionary<uint, string>();
        private readonly uint _selfPid = (uint)Process.GetCurrentProcess().Id;

        private readonly NotifyIcon _trayIcon;
        private readonly Icon _iconHandle;
        private readonly System.Windows.Forms.Timer _frameTimer;
        private readonly Stopwatch _clock;
        private readonly EventWaitHandle _quitEvent;
        private readonly EventWaitHandle _reloadEvent;
        private readonly string _stateFilePath;

        private double _lastTimeSec = 0.0;
        private int _scanCounter = 0;

        private ToolStripMenuItem _pauseItem;
        private ToolStripMenuItem _lightItem;
        private ToolStripMenuItem _mediumItem;
        private ToolStripMenuItem _heavyItem;
        private ToolStripMenuItem _frostItem;
        private ToolStripMenuItem _breezeItem;
        private ToolStripMenuItem _zOrderModeItem;
        private ToolStripMenuItem _focusOnlyModeItem;
        private ToolStripMenuItem _targetMenu;

        public SnowAppContext(EventWaitHandle quitEvent, EventWaitHandle reloadEvent, string stateFilePath, bool suppressBalloon)
        {
            _quitEvent = quitEvent;
            _reloadEvent = reloadEvent;
            _stateFilePath = stateFilePath;

            if (File.Exists(_stateFilePath))
                _settings.LoadFromFile(_stateFilePath);
            else
                _settings.SaveToFile(_stateFilePath);

            _iconHandle = SpriteAtlas.CreateTraySnowIcon();

            ContextMenuStrip menu = BuildTrayMenu();
            SyncMenuWithSettings();

            _trayIcon = new NotifyIcon();
            _trayIcon.Icon = _iconHandle;
            _trayIcon.Text = "Antigravity 窗口飘雪特效 (左键暂停/恢复，右键设置)";
            _trayIcon.ContextMenuStrip = menu;
            _trayIcon.Visible = true;
            _trayIcon.MouseClick += OnTrayMouseClick;

            ScanTargetWindows();

            _clock = Stopwatch.StartNew();
            _lastTimeSec = _clock.Elapsed.TotalSeconds;

            _frameTimer = new System.Windows.Forms.Timer();
            _frameTimer.Interval = _settings.Paused ? 50 : 20;
            _frameTimer.Tick += OnFrameTick;
            _frameTimer.Start();

            if (!suppressBalloon)
            {
                _trayIcon.ShowBalloonTip(
                    2200,
                    "Antigravity 窗口飘雪已开启",
                    "雪花已自动贴合 Antigravity 窗口。可在 Antigravity 侧边栏雪花面板或托盘图标随时开关。",
                    ToolTipIcon.Info);
            }
        }

        private ContextMenuStrip BuildTrayMenu()
        {
            ContextMenuStrip menu = new ContextMenuStrip();

            ToolStripMenuItem header = new ToolStripMenuItem("❄️ Antigravity 窗口飘雪");
            header.Enabled = false;
            menu.Items.Add(header);
            menu.Items.Add(new ToolStripSeparator());

            _pauseItem = new ToolStripMenuItem("暂停飘雪", null, delegate { TogglePause(); });
            menu.Items.Add(_pauseItem);

            // Density submenu
            ToolStripMenuItem densityMenu = new ToolStripMenuItem("雪量大小");
            _lightItem = new ToolStripMenuItem("轻柔微雪", null, delegate { SetDensity(SnowDensity.Light); });
            _mediumItem = new ToolStripMenuItem("冬日飘雪 (默认)", null, delegate { SetDensity(SnowDensity.Medium); });
            _heavyItem = new ToolStripMenuItem("漫天飞雪", null, delegate { SetDensity(SnowDensity.Heavy); });
            _mediumItem.Checked = true;
            densityMenu.DropDownItems.Add(_lightItem);
            densityMenu.DropDownItems.Add(_mediumItem);
            densityMenu.DropDownItems.Add(_heavyItem);
            menu.Items.Add(densityMenu);

            // Visual & interactive toggles
            _frostItem = new ToolStripMenuItem("顶部冰霜微光", null, delegate
            {
                _settings.ShowTopFrost = !_settings.ShowTopFrost;
                SyncMenuWithSettings();
                _settings.SaveToFile(_stateFilePath);
            });
            _frostItem.Checked = _settings.ShowTopFrost;
            menu.Items.Add(_frostItem);

            _breezeItem = new ToolStripMenuItem("鼠标微风拂雪", null, delegate
            {
                _settings.CursorBreeze = !_settings.CursorBreeze;
                SyncMenuWithSettings();
                _settings.SaveToFile(_stateFilePath);
            });
            _breezeItem.Checked = _settings.CursorBreeze;
            menu.Items.Add(_breezeItem);

            // Display mode submenu
            ToolStripMenuItem modeMenu = new ToolStripMenuItem("显示层级模式");
            _zOrderModeItem = new ToolStripMenuItem("跟随窗口层级 (推荐，被遮挡时自动退后)", null, delegate { SetFocusMode(false); });
            _focusOnlyModeItem = new ToolStripMenuItem("仅在窗口激活时飘雪", null, delegate { SetFocusMode(true); });
            _zOrderModeItem.Checked = true;
            modeMenu.DropDownItems.Add(_zOrderModeItem);
            modeMenu.DropDownItems.Add(_focusOnlyModeItem);
            menu.Items.Add(modeMenu);

            // Target window submenu (populated dynamically when opened)
            _targetMenu = new ToolStripMenuItem("目标窗口");
            _targetMenu.DropDownItems.Add(new ToolStripMenuItem("加载中..."));
            _targetMenu.DropDownOpening += OnTargetMenuOpening;
            menu.Items.Add(_targetMenu);

            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(new ToolStripMenuItem("退出飘雪", null, delegate { ExitCleanly(true); }));

            return menu;
        }

        private void OnTrayMouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                TogglePause();
            }
        }

        private void SyncMenuWithSettings()
        {
            if (_pauseItem != null) _pauseItem.Text = _settings.Paused ? "恢复飘雪" : "暂停飘雪";
            if (_lightItem != null) _lightItem.Checked = (_settings.Density == SnowDensity.Light);
            if (_mediumItem != null) _mediumItem.Checked = (_settings.Density == SnowDensity.Medium);
            if (_heavyItem != null) _heavyItem.Checked = (_settings.Density == SnowDensity.Heavy);
            if (_frostItem != null) _frostItem.Checked = _settings.ShowTopFrost;
            if (_breezeItem != null) _breezeItem.Checked = _settings.CursorBreeze;
            if (_zOrderModeItem != null) _zOrderModeItem.Checked = !_settings.OnlyWhenFocused;
            if (_focusOnlyModeItem != null) _focusOnlyModeItem.Checked = _settings.OnlyWhenFocused;
            if (_frameTimer != null)
            {
                int desired = _settings.Paused ? 50 : 20;
                if (_frameTimer.Interval != desired) _frameTimer.Interval = desired;
            }
        }

        private void TogglePause()
        {
            _settings.Paused = !_settings.Paused;
            SyncMenuWithSettings();
            _settings.SaveToFile(_stateFilePath);
        }

        private void SetDensity(SnowDensity d)
        {
            _settings.Density = d;
            SyncMenuWithSettings();
            _settings.SaveToFile(_stateFilePath);
        }

        private void SetFocusMode(bool onlyWhenFocused)
        {
            _settings.OnlyWhenFocused = onlyWhenFocused;
            SyncMenuWithSettings();
            _settings.SaveToFile(_stateFilePath);
        }

        private void OnTargetMenuOpening(object sender, EventArgs e)
        {
            _targetMenu.DropDownItems.Clear();

            ToolStripMenuItem autoItem = new ToolStripMenuItem("自动识别 Antigravity 窗口 (默认)", null, delegate
            {
                _settings.ManualTargetHwnd = IntPtr.Zero;
                ClearAllOverlays();
                ScanTargetWindows();
            });
            autoItem.Checked = (_settings.ManualTargetHwnd == IntPtr.Zero);
            _targetMenu.DropDownItems.Add(autoItem);
            _targetMenu.DropDownItems.Add(new ToolStripSeparator());

            List<KeyValuePair<IntPtr, string>> candidates = ListCandidateWindows();
            for (int i = 0; i < candidates.Count; i++)
            {
                IntPtr hwnd = candidates[i].Key;
                string label = candidates[i].Value;
                if (label.Length > 56) label = label.Substring(0, 53) + "...";

                ToolStripMenuItem item = new ToolStripMenuItem(label, null, delegate
                {
                    _settings.ManualTargetHwnd = hwnd;
                    ClearAllOverlays();
                    ScanTargetWindows();
                });
                item.Checked = (_settings.ManualTargetHwnd == hwnd);
                _targetMenu.DropDownItems.Add(item);
            }
        }

        private void OnFrameTick(object sender, EventArgs e)
        {
            if (_quitEvent != null && _quitEvent.WaitOne(0))
            {
                ExitCleanly(false);
                return;
            }

            if (_reloadEvent != null && _reloadEvent.WaitOne(0))
            {
                _settings.LoadFromFile(_stateFilePath);
                SyncMenuWithSettings();
            }

            double now = _clock.Elapsed.TotalSeconds;
            float dt = (float)(now - _lastTimeSec);
            _lastTimeSec = now;
            if (dt <= 0f || dt > 0.1f) dt = 0.02f;

            _scanCounter++;
            if (_scanCounter >= 35) // Rescan open Antigravity windows every ~0.7s
            {
                _scanCounter = 0;
                ScanTargetWindows();
            }

            if (_overlays.Count == 0)
                return;

            IntPtr fgHwnd = NativeMethods.GetForegroundWindow();
            uint fgPid = 0;
            if (fgHwnd != IntPtr.Zero)
                NativeMethods.GetWindowThreadProcessId(fgHwnd, out fgPid);

            List<IntPtr> deadTargets = null;
            foreach (KeyValuePair<IntPtr, SnowOverlayWindow> kv in _overlays)
            {
                uint targetPid = 0;
                NativeMethods.GetWindowThreadProcessId(kv.Key, out targetPid);

                if (!kv.Value.SyncWithTargetAndStep(dt, fgHwnd, fgPid, targetPid))
                {
                    if (deadTargets == null) deadTargets = new List<IntPtr>();
                    deadTargets.Add(kv.Key);
                }
            }

            if (deadTargets != null)
            {
                for (int i = 0; i < deadTargets.Count; i++)
                {
                    IntPtr h = deadTargets[i];
                    SnowOverlayWindow win;
                    if (_overlays.TryGetValue(h, out win))
                    {
                        _overlays.Remove(h);
                        win.Close();
                        win.Dispose();
                    }
                }
            }
        }

        private string GetProcessImagePathCached(uint pid)
        {
            if (pid == 0) return string.Empty;
            string cached;
            if (_pidNameCache.TryGetValue(pid, out cached))
                return cached;

            string fullPath = NativeMethods.QueryProcessImagePath(pid);
            if (string.IsNullOrEmpty(fullPath))
            {
                try
                {
                    using (Process p = Process.GetProcessById((int)pid))
                    {
                        fullPath = p.ProcessName ?? string.Empty;
                    }
                }
                catch { }
            }

            if (_pidNameCache.Count > 256)
                _pidNameCache.Clear();
            _pidNameCache[pid] = fullPath;
            return fullPath;
        }

        private string GetProcessNameSafe(uint pid)
        {
            string fullPath = GetProcessImagePathCached(pid);
            if (string.IsNullOrEmpty(fullPath)) return string.Empty;
            try
            {
                return Path.GetFileNameWithoutExtension(fullPath);
            }
            catch
            {
                return fullPath;
            }
        }

        private static bool IsBrowserOrExplorerProcess(string procNameLower)
        {
            return procNameLower == "chrome"
                || procNameLower == "msedge"
                || procNameLower == "firefox"
                || procNameLower == "brave"
                || procNameLower == "opera"
                || procNameLower == "vivaldi"
                || procNameLower == "arc"
                || procNameLower == "iexplore"
                || procNameLower == "explorer";
        }

        private bool IsOverlayHandle(IntPtr hWnd)
        {
            foreach (KeyValuePair<IntPtr, SnowOverlayWindow> kv in _overlays)
            {
                if (kv.Value.IsHandleCreated && kv.Value.Handle == hWnd)
                    return true;
            }
            return false;
        }

        private List<KeyValuePair<IntPtr, string>> ListCandidateWindows()
        {
            List<KeyValuePair<IntPtr, string>> list = new List<KeyValuePair<IntPtr, string>>();
            NativeMethods.EnumWindows(delegate (IntPtr hWnd, IntPtr lParam)
            {
                if (!NativeMethods.IsWindowVisible(hWnd)) return true;
                if (IsOverlayHandle(hWnd)) return true;
                if (NativeMethods.GetWindow(hWnd, NativeMethods.GW_OWNER) != IntPtr.Zero) return true;

                int exStyle = NativeMethods.GetWindowLong(hWnd, NativeMethods.GWL_EXSTYLE);
                if ((exStyle & NativeMethods.WS_EX_TOOLWINDOW) != 0) return true;
                if (NativeMethods.IsWindowCloaked(hWnd)) return true;

                NativeMethods.RECT r;
                if (!NativeMethods.TryGetVisibleWindowBounds(hWnd, out r) || r.Width < 200 || r.Height < 200)
                    return true;

                uint pid;
                NativeMethods.GetWindowThreadProcessId(hWnd, out pid);
                if (pid == _selfPid) return true;

                string procName = GetProcessNameSafe(pid);
                string title = NativeMethods.GetWindowTitle(hWnd);
                if (string.IsNullOrEmpty(title) && string.IsNullOrEmpty(procName)) return true;
                string displayTitle = string.IsNullOrEmpty(title) ? "(主窗口)" : title;
                list.Add(new KeyValuePair<IntPtr, string>(hWnd, string.Format("[{0}] {1}", procName, displayTitle)));
                return true;
            }, IntPtr.Zero);
            return list;
        }

        private void ScanTargetWindows()
        {
            HashSet<IntPtr> matched = new HashSet<IntPtr>();

            if (_settings.ManualTargetHwnd != IntPtr.Zero)
            {
                if (NativeMethods.IsWindow(_settings.ManualTargetHwnd))
                {
                    matched.Add(_settings.ManualTargetHwnd);
                }
                else
                {
                    // Manual window closed -> revert to auto
                    _settings.ManualTargetHwnd = IntPtr.Zero;
                }
            }

            if (_settings.ManualTargetHwnd == IntPtr.Zero)
            {
                List<IntPtr> tier1ProcessMatches = new List<IntPtr>();
                List<IntPtr> tier2TitleMatches = new List<IntPtr>();

                NativeMethods.EnumWindows(delegate (IntPtr hWnd, IntPtr lParam)
                {
                    if (!NativeMethods.IsWindowVisible(hWnd) && !NativeMethods.IsIconic(hWnd))
                        return true;
                    if (IsOverlayHandle(hWnd))
                        return true;
                    if (NativeMethods.GetWindow(hWnd, NativeMethods.GW_OWNER) != IntPtr.Zero)
                        return true;

                    int exStyle = NativeMethods.GetWindowLong(hWnd, NativeMethods.GWL_EXSTYLE);
                    if ((exStyle & NativeMethods.WS_EX_TOOLWINDOW) != 0)
                        return true;

                    if (!NativeMethods.IsIconic(hWnd))
                    {
                        NativeMethods.RECT r;
                        if (NativeMethods.TryGetVisibleWindowBounds(hWnd, out r))
                        {
                            if (r.Width < 200 || r.Height < 200)
                                return true;
                        }
                    }

                    uint pid;
                    NativeMethods.GetWindowThreadProcessId(hWnd, out pid);
                    if (pid == _selfPid)
                        return true;

                    if (NativeMethods.IsWindowCloaked(hWnd))
                        return true;

                    string fullPath = GetProcessImagePathCached(pid);
                    string fullPathLower = fullPath.ToLowerInvariant();
                    string proc = GetProcessNameSafe(pid);
                    string procLower = proc.ToLowerInvariant();

                    if (procLower.IndexOf("antigravitysnow", StringComparison.Ordinal) >= 0)
                        return true;

                    // Tier 1: Owning process executable or install path belongs to Antigravity app
                    bool isAppExe = (procLower.IndexOf("antigravity", StringComparison.Ordinal) >= 0)
                                 || procLower == "agy"
                                 || procLower.StartsWith("agy-", StringComparison.Ordinal)
                                 || (fullPathLower.IndexOf("\\antigravity\\", StringComparison.Ordinal) >= 0
                                     && fullPathLower.IndexOf("\\.gemini\\", StringComparison.Ordinal) < 0);

                    if (isAppExe)
                    {
                        tier1ProcessMatches.Add(hWnd);
                        return true;
                    }

                    string title = NativeMethods.GetWindowTitle(hWnd);
                    if (string.IsNullOrEmpty(title))
                        return true;

                    // Tier 2 fallback: Any non-browser application window whose title contains "Antigravity"
                    if (!IsBrowserOrExplorerProcess(procLower)
                        && title.IndexOf("Antigravity", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        tier2TitleMatches.Add(hWnd);
                    }

                    return true;
                }, IntPtr.Zero);

                List<IntPtr> chosen = tier1ProcessMatches.Count > 0 ? tier1ProcessMatches : tier2TitleMatches;
                for (int i = 0; i < chosen.Count && i < 6; i++)
                {
                    matched.Add(chosen[i]);
                }
            }

            // Remove overlays whose target no longer matches
            List<IntPtr> toRemove = null;
            foreach (IntPtr existing in _overlays.Keys)
            {
                if (!matched.Contains(existing))
                {
                    if (toRemove == null) toRemove = new List<IntPtr>();
                    toRemove.Add(existing);
                }
            }
            if (toRemove != null)
            {
                for (int i = 0; i < toRemove.Count; i++)
                {
                    IntPtr h = toRemove[i];
                    SnowOverlayWindow win = _overlays[h];
                    _overlays.Remove(h);
                    win.Close();
                    win.Dispose();
                }
            }

            // Add overlays for newly discovered Antigravity windows
            foreach (IntPtr target in matched)
            {
                if (!_overlays.ContainsKey(target))
                {
                    int seed = Environment.TickCount ^ (int)target.ToInt64();
                    _overlays[target] = new SnowOverlayWindow(target, _atlas, _settings, seed);
                }
            }
        }

        public int CountDetectedAntigravityWindows()
        {
            ScanTargetWindows();
            return _overlays.Count;
        }

        private void WriteStartupStatus()
        {
            try
            {
                string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "status.log");
                StringBuilder sb = new StringBuilder();
                sb.AppendFormat("Running PID={0}, Overlays={1}", _selfPid, _overlays.Count).AppendLine();
                foreach (IntPtr h in _overlays.Keys)
                {
                    uint pid;
                    NativeMethods.GetWindowThreadProcessId(h, out pid);
                    NativeMethods.RECT r;
                    NativeMethods.TryGetVisibleWindowBounds(h, out r);
                    sb.AppendFormat("Target HWND=0x{0:X} Proc=[{1}] Title=[{2}] Bounds=({3},{4} {5}x{6})",
                        h.ToInt64(), GetProcessNameSafe(pid), NativeMethods.GetWindowTitle(h), r.Left, r.Top, r.Width, r.Height).AppendLine();
                }
                if (_overlays.Count == 0)
                {
                    sb.AppendLine("Candidates:");
                    List<KeyValuePair<IntPtr, string>> cands = ListCandidateWindows();
                    for (int i = 0; i < cands.Count; i++)
                    {
                        uint cpid;
                        NativeMethods.GetWindowThreadProcessId(cands[i].Key, out cpid);
                        sb.AppendFormat("  HWND=0x{0:X} Path=[{1}] Label={2}",
                            cands[i].Key.ToInt64(), GetProcessImagePathCached(cpid), cands[i].Value).AppendLine();
                    }
                }
                File.WriteAllText(path, sb.ToString(), Encoding.UTF8);
            }
            catch { }
        }

        private void ClearAllOverlays()
        {
            foreach (KeyValuePair<IntPtr, SnowOverlayWindow> kv in _overlays)
            {
                kv.Value.Close();
                kv.Value.Dispose();
            }
            _overlays.Clear();
        }

        private void ExitCleanly(bool markDisabledInState)
        {
            if (markDisabledInState)
            {
                _settings.Paused = true;
                _settings.SaveToFile(_stateFilePath);
            }
            _frameTimer.Stop();
            _frameTimer.Dispose();
            ClearAllOverlays();

            _trayIcon.Visible = false;
            _trayIcon.Dispose();
            _iconHandle.Dispose();
            _atlas.Dispose();

            Application.ExitThread();
        }
    }

    internal static class Program
    {
        private const string LegacyV1QuitEventName = "Local\\AntigravityWindowSnowOverlay_v1_Quit";
        private const string MutexName = "Local\\AntigravityWindowSnowOverlay_v2_Mutex";
        private const string QuitEventName = "Local\\AntigravityWindowSnowOverlay_v2_Quit";
        private const string ReloadEventName = "Local\\AntigravityWindowSnowOverlay_v2_Reload";

        private static int RunSelfTest()
        {
            using (SpriteAtlas atlas = new SpriteAtlas())
            using (Icon trayIcon = SpriteAtlas.CreateTraySnowIcon())
            using (Form dummyTarget = new Form())
            {
                dummyTarget.Text = "SelfTest - Antigravity";
                dummyTarget.StartPosition = FormStartPosition.Manual;
                dummyTarget.Bounds = new Rectangle(100, 100, 800, 600);
                dummyTarget.Show();
                Application.DoEvents();

                SnowSettings settings = new SnowSettings();
                uint selfPid = (uint)Process.GetCurrentProcess().Id;

                using (SnowOverlayWindow overlay = new SnowOverlayWindow(dummyTarget.Handle, atlas, settings, 12345))
                {
                    for (int i = 0; i < 15; i++)
                    {
                        if (!overlay.SyncWithTargetAndStep(0.02f, dummyTarget.Handle, selfPid, selfPid))
                            throw new InvalidOperationException("SyncWithTargetAndStep returned false unexpectedly.");
                        Application.DoEvents();
                    }

                    // Test window resize & DIB reallocation
                    dummyTarget.Bounds = new Rectangle(120, 120, 1024, 720);
                    Application.DoEvents();
                    for (int i = 0; i < 5; i++)
                    {
                        if (!overlay.SyncWithTargetAndStep(0.02f, dummyTarget.Handle, selfPid, selfPid))
                            throw new InvalidOperationException("SyncWithTargetAndStep after resize returned false.");
                        Application.DoEvents();
                    }
                }
                dummyTarget.Close();
            }
            return 0;
        }

        [STAThread]
        private static void Main(string[] args)
        {
            bool stopRequested = false;
            bool checkRequested = false;
            bool selfTestRequested = false;
            bool silentRequested = false;
            string stateFilePath = null;
            if (args != null)
            {
                for (int i = 0; i < args.Length; i++)
                {
                    if (string.Equals(args[i], "--stop", StringComparison.OrdinalIgnoreCase)
                        || string.Equals(args[i], "/stop", StringComparison.OrdinalIgnoreCase))
                    {
                        stopRequested = true;
                    }
                    else if (string.Equals(args[i], "--check", StringComparison.OrdinalIgnoreCase))
                    {
                        checkRequested = true;
                    }
                    else if (string.Equals(args[i], "--selftest", StringComparison.OrdinalIgnoreCase))
                    {
                        selfTestRequested = true;
                    }
                    else if (string.Equals(args[i], "--silent", StringComparison.OrdinalIgnoreCase))
                    {
                        silentRequested = true;
                    }
                    else if (string.Equals(args[i], "--state", StringComparison.OrdinalIgnoreCase) && i + 1 < args.Length)
                    {
                        stateFilePath = args[++i];
                    }
                }
            }

            if (string.IsNullOrEmpty(stateFilePath))
                stateFilePath = SnowSettings.DefaultStateFilePath();

            if (stopRequested)
            {
                SignalNamedEvent(LegacyV1QuitEventName);
                SignalNamedEvent(QuitEventName);
                return;
            }

            NativeMethods.EnablePerMonitorDpi();

            if (selfTestRequested)
            {
                string stPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "selftest.log");
                try
                {
                    int rc = RunSelfTest();
                    File.WriteAllText(stPath, "SELFTEST_PASSED", Encoding.UTF8);
                    Environment.ExitCode = rc;
                }
                catch (Exception ex)
                {
                    File.WriteAllText(stPath, "SELFTEST_FAILED: " + ex.ToString(), Encoding.UTF8);
                    Environment.ExitCode = 1;
                }
                return;
            }

            if (checkRequested)
            {
                string logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "diag.log");
                StringBuilder report = new StringBuilder();
                int found = 0;
                uint selfPid = (uint)Process.GetCurrentProcess().Id;
                NativeMethods.EnumWindows(delegate (IntPtr hWnd, IntPtr lParam)
                {
                    if (!NativeMethods.IsWindowVisible(hWnd) && !NativeMethods.IsIconic(hWnd))
                        return true;
                    if (NativeMethods.GetWindow(hWnd, NativeMethods.GW_OWNER) != IntPtr.Zero)
                        return true;
                    int exStyle = NativeMethods.GetWindowLong(hWnd, NativeMethods.GWL_EXSTYLE);
                    if ((exStyle & NativeMethods.WS_EX_TOOLWINDOW) != 0)
                        return true;
                    if (NativeMethods.IsWindowCloaked(hWnd))
                        return true;
                    NativeMethods.RECT r;
                    NativeMethods.TryGetVisibleWindowBounds(hWnd, out r);
                    if (!NativeMethods.IsIconic(hWnd) && (r.Width < 200 || r.Height < 200))
                        return true;

                    uint pid;
                    NativeMethods.GetWindowThreadProcessId(hWnd, out pid);
                    if (pid == selfPid) return true;
                    string pn = string.Empty;
                    try
                    {
                        using (Process p = Process.GetProcessById((int)pid))
                        {
                            pn = p.ProcessName ?? string.Empty;
                        }
                    }
                    catch (Exception ex)
                    {
                        pn = "ERR:" + ex.GetType().Name;
                    }
                    string title = NativeMethods.GetWindowTitle(hWnd);
                    report.AppendFormat("HWND=0x{0:X} PID={1} Proc=[{2}] Size={3}x{4} Title=[{5}]", hWnd.ToInt64(), pid, pn, r.Width, r.Height, title).AppendLine();
                    string pnLower = pn.ToLowerInvariant();
                    if ((pnLower.IndexOf("antigravity", StringComparison.Ordinal) >= 0 && pnLower.IndexOf("snow", StringComparison.Ordinal) < 0)
                        || title.IndexOf("Antigravity", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        found++;
                    }
                    return true;
                }, IntPtr.Zero);
                report.AppendFormat("MatchedCount={0}", found).AppendLine();
                try { File.WriteAllText(logPath, report.ToString(), Encoding.UTF8); } catch { }
                Environment.ExitCode = found > 0 ? 0 : 2;
                return;
            }

            try
            {
                // Cleanly retire legacy v1 instance if running so we don't duplicate snow
                if (SignalNamedEvent(LegacyV1QuitEventName))
                    Thread.Sleep(120);

                bool createdNew;
                using (Mutex singleInstanceMutex = new Mutex(true, MutexName, out createdNew))
                {
                    if (!createdNew)
                    {
                        // Already running -> signal reload in case state.json changed
                        SignalNamedEvent(ReloadEventName);
                        return;
                    }

                    using (EventWaitHandle quitEvent = new EventWaitHandle(false, EventResetMode.ManualReset, QuitEventName))
                    using (EventWaitHandle reloadEvent = new EventWaitHandle(false, EventResetMode.AutoReset, ReloadEventName))
                    {
                        Application.EnableVisualStyles();
                        Application.SetCompatibleTextRenderingDefault(false);
                        Application.Run(new SnowAppContext(quitEvent, reloadEvent, stateFilePath, silentRequested));
                    }
                }
            }
            catch (Exception ex)
            {
                try
                {
                    string errPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "error.log");
                    File.WriteAllText(errPath, ex.ToString(), Encoding.UTF8);
                }
                catch { }
            }
        }

        private static bool SignalNamedEvent(string name)
        {
            try
            {
                using (EventWaitHandle evt = EventWaitHandle.OpenExisting(name))
                {
                    evt.Set();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}
