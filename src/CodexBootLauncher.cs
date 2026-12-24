using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Web.Script.Serialization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Threading;

[assembly: AssemblyTitle("Codex Dragon Boot Pro")]
[assembly: AssemblyProduct("Codex Dragon Boot Pro")]
[assembly: AssemblyDescription("Fullscreen DWM-fusion cinematic boot animation launcher for Codex Desktop (Unofficial)")]
[assembly: AssemblyVersion("1.0.0.0")]
[assembly: AssemblyFileVersion("1.0.0.0")]

namespace CodexDragonBootPro
{
    public sealed class LauncherConfig
    {
        public string DisplayName { get; set; }
        public string Video { get; set; }
        public string AppLaunch { get; set; }
        public string ProcessPathContains { get; set; }
        public string[] ProcessNames { get; set; }
        public bool Fullscreen { get; set; }
        public double HoldAt { get; set; }
        public double TransitionStart { get; set; }
        public double TransitionEnd { get; set; }
        public double MaxWaitSeconds { get; set; }
        public double Volume { get; set; }
        public int FallbackWidth { get; set; }
        public int FallbackHeight { get; set; }

        public LauncherConfig()
        {
            DisplayName = "Codex Dragon Boot Pro";
            Video = "media\\startup_ultimate_hud_60fps.mp4";
            AppLaunch = "auto";
            ProcessPathContains = "OpenAI.Codex_";
            ProcessNames = new[] { "ChatGPT", "Codex" };
            Fullscreen = true;
            HoldAt = 12.15;
            TransitionStart = 12.65;
            TransitionEnd = 13.92;
            MaxWaitSeconds = 45.0;
            Volume = 0.70;
            FallbackWidth = 1920;
            FallbackHeight = 1080;
        }
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct RectBox
    {
        public int Left, Top, Right, Bottom;
        public int Width { get { return Right - Left; } }
        public int Height { get { return Bottom - Top; } }
        public RectBox(int x, int y, int w, int h) { Left = x; Top = y; Right = x + w; Bottom = y + h; }
    }

    public static class FusionMath
    {
        public static double Clamp(double x) { return x < 0 ? 0 : (x > 1 ? 1 : x); }
        public static double SmoothEase(double x)
        {
            x = Clamp(x);
            return x < 0.5 ? 4 * x * x * x : 1 - Math.Pow(-2 * x + 2, 3) / 2.0;
        }

        public static RectBox Lerp(RectBox a, RectBox b, double t)
        {
            return new RectBox(
                (int)Math.Round(a.Left + (b.Left - a.Left) * t),
                (int)Math.Round(a.Top + (b.Top - a.Top) * t),
                (int)Math.Round(a.Width + (b.Width - a.Width) * t),
                (int)Math.Round(a.Height + (b.Height - a.Height) * t)
            );
        }

        public static RectBox ComputeFusionRect(RectBox hostPhysical, RectBox targetClientPhysical, double progress)
        {
            int fl = Math.Max(0, Math.Min(hostPhysical.Width - 120, targetClientPhysical.Left - hostPhysical.Left));
            int ft = Math.Max(0, Math.Min(hostPhysical.Height - 120, targetClientPhysical.Top - hostPhysical.Top));
            int fw = Math.Max(120, Math.Min(hostPhysical.Width - fl, targetClientPhysical.Width));
            int fh = Math.Max(120, Math.Min(hostPhysical.Height - ft, targetClientPhysical.Height));
            RectBox targetLocal = new RectBox(fl, ft, fw, fh);

            double startScale = 0.84;
            int sw = Math.Max(120, (int)Math.Round(fw * startScale));
            int sh = Math.Max(120, (int)Math.Round(fh * startScale));
            double finalCx = fl + fw / 2.0, finalCy = ft + fh / 2.0;
            double startCx = finalCx * 0.70 + (hostPhysical.Width / 2.0) * 0.30;
            double startCy = finalCy * 0.70 + (hostPhysical.Height / 2.0) * 0.30;
            RectBox originLocal = new RectBox((int)Math.Round(startCx - sw / 2.0), (int)Math.Round(startCy - sh / 2.0), sw, sh);

            return Lerp(originLocal, targetLocal, SmoothEase(progress));
        }
    }

    internal static class Win32
    {
        public delegate bool EnumWindowsProc(IntPtr hwnd, IntPtr lParam);

        [StructLayout(LayoutKind.Sequential)]
        public struct Pt { public int X, Y; }

        [StructLayout(LayoutKind.Sequential)]
        public struct WindowPos { public IntPtr Hwnd, InsertAfter; public int X, Y, W, H; public uint Flags; }

        [StructLayout(LayoutKind.Sequential)]
        public struct DwmThumbProps
        {
            public uint Flags;
            public RectBox Destination;
            public RectBox Source;
            public byte Opacity;
            [MarshalAs(UnmanagedType.Bool)] public bool Visible;
            [MarshalAs(UnmanagedType.Bool)] public bool ClientOnly;
        }

        [DllImport("user32.dll")] public static extern bool SetProcessDPIAware();
        [DllImport("user32.dll")] public static extern bool SetProcessDpiAwarenessContext(IntPtr val);
        [DllImport("user32.dll")] public static extern bool EnumWindows(EnumWindowsProc cb, IntPtr lParam);
        [DllImport("user32.dll")] public static extern bool IsWindow(IntPtr h);
        [DllImport("user32.dll")] public static extern bool IsWindowVisible(IntPtr h);
        [DllImport("user32.dll")] public static extern bool IsIconic(IntPtr h);
        [DllImport("user32.dll")] public static extern bool GetClientRect(IntPtr h, out RectBox r);
        [DllImport("user32.dll")] public static extern bool ClientToScreen(IntPtr h, ref Pt pt);
        [DllImport("user32.dll")] public static extern uint GetWindowThreadProcessId(IntPtr h, out uint pid);
        [DllImport("user32.dll")] public static extern IntPtr GetWindow(IntPtr h, uint cmd);
        [DllImport("user32.dll")] public static extern int GetWindowLong(IntPtr h, int idx);
        [DllImport("user32.dll")] public static extern bool ShowWindow(IntPtr h, int cmd);
        [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr h);
        [DllImport("user32.dll")] public static extern bool SetWindowPos(IntPtr h, IntPtr after, int x, int y, int w, int ht, uint flags);
        [DllImport("user32.dll")] public static extern IntPtr SendMessageTimeout(IntPtr h, uint msg, IntPtr w, IntPtr l, uint flags, uint ms, out IntPtr res);
        [DllImport("kernel32.dll")] public static extern IntPtr OpenProcess(uint access, bool inherit, int pid);
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode)] public static extern bool QueryFullProcessImageName(IntPtr h, uint flags, StringBuilder buf, ref int len);
        [DllImport("kernel32.dll")] public static extern bool CloseHandle(IntPtr h);
        [DllImport("dwmapi.dll")] public static extern int DwmRegisterThumbnail(IntPtr dest, IntPtr src, out IntPtr thumb);
        [DllImport("dwmapi.dll")] public static extern int DwmUnregisterThumbnail(IntPtr thumb);
        [DllImport("dwmapi.dll")] public static extern int DwmUpdateThumbnailProperties(IntPtr thumb, ref DwmThumbProps props);
        [DllImport("dwmapi.dll")] public static extern int DwmGetWindowAttribute(IntPtr h, int attr, out int val, int size);

        public static void EnablePerMonitorDpi()
        {
            try { if (SetProcessDpiAwarenessContext(new IntPtr(-4))) return; } catch { }
            try { SetProcessDPIAware(); } catch { }
        }

        public static RectBox GetClientScreenRect(IntPtr h)
        {
            RectBox r;
            Pt p = new Pt();
            if (!GetClientRect(h, out r) || !ClientToScreen(h, ref p)) return new RectBox();
            return new RectBox(p.X, p.Y, r.Width, r.Height);
        }

        public static bool IsResponsive(IntPtr h)
        {
            IntPtr res;
            return h != IntPtr.Zero && SendMessageTimeout(h, 0, IntPtr.Zero, IntPtr.Zero, 2, 80, out res) != IntPtr.Zero;
        }

        public static IntPtr FindTargetWindow(LauncherConfig cfg)
        {
            HashSet<int> pids = new HashSet<int>();
            foreach (string name in cfg.ProcessNames)
            {
                foreach (Process p in Process.GetProcessesByName(name))
                {
                    try
                    {
                        string path = "";
                        IntPtr hp = OpenProcess(0x1000, false, p.Id);
                        if (hp != IntPtr.Zero)
                        {
                            try
                            {
                                StringBuilder sb = new StringBuilder(4096);
                                int len = sb.Capacity;
                                if (QueryFullProcessImageName(hp, 0, sb, ref len)) path = sb.ToString();
                            }
                            finally { CloseHandle(hp); }
                        }
                        if (String.IsNullOrEmpty(cfg.ProcessPathContains) ||
                            path.IndexOf(cfg.ProcessPathContains, StringComparison.OrdinalIgnoreCase) >= 0)
                        {
                            pids.Add(p.Id);
                        }
                    }
                    catch { }
                    finally { p.Dispose(); }
                }
            }

            IntPtr found = IntPtr.Zero;
            EnumWindows(delegate(IntPtr h, IntPtr unused)
            {
                uint pid;
                GetWindowThreadProcessId(h, out pid);
                if (!pids.Contains((int)pid) || !IsWindowVisible(h) || GetWindow(h, 4) != IntPtr.Zero || (GetWindowLong(h, -20) & 0x80) != 0)
                    return true;
                int cloaked;
                if (DwmGetWindowAttribute(h, 14, out cloaked, 4) == 0 && cloaked != 0) return true;
                RectBox b = GetClientScreenRect(h);
                if (!IsIconic(h) && (b.Width < 450 || b.Height < 280)) return true;
                found = h;
                return false;
            }, IntPtr.Zero);
            return found;
        }

        public static string ResolveCodexLaunchUri(string configured)
        {
            if (!String.IsNullOrWhiteSpace(configured) && !configured.Equals("auto", StringComparison.OrdinalIgnoreCase))
                return configured;
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo("powershell.exe",
                    "-NoProfile -Command \"(Get-AppxPackage -Name OpenAI.Codex | Sort-Object Version -Descending | Select-Object -First 1).PackageFamilyName\"")
                {
                    UseShellExecute = false, RedirectStandardOutput = true, CreateNoWindow = true
                };
                using (Process pr = Process.Start(psi))
                {
                    string fam = pr.StandardOutput.ReadToEnd().Trim();
                    pr.WaitForExit(4000);
                    if (!String.IsNullOrWhiteSpace(fam)) return "shell:AppsFolder\\" + fam + "!App";
                }
            }
            catch { }
            return "shell:AppsFolder\\OpenAI.Codex_2p2nqsd0c76g0!App";
        }
    }

    public sealed class FullscreenBootWindow : Window
    {
        private readonly LauncherConfig cfg;
        private readonly string rootDir;
        private readonly bool previewOnly;
        private readonly MediaElement player;
        private readonly TextBlock statusLabel;
        private readonly Button skipBtn;
        private readonly DispatcherTimer tickTimer;
        private readonly Stopwatch clock = new Stopwatch();
        private RectBox hostBounds;
        private IntPtr hostHwnd, targetHwnd, thumbHandle, stableHwnd;
        private double stableSince, lastProbe = -1, lastGuard = -1, mediaEndedAt = -1;
        private bool opened, ready, holding, fading, closing, dwmFailed;

        public FullscreenBootWindow(LauncherConfig config, string baseDir, bool isPreview)
        {
            cfg = config;
            rootDir = baseDir;
            previewOnly = isPreview;

            Title = cfg.DisplayName;
            WindowStyle = WindowStyle.None;
            ResizeMode = ResizeMode.NoResize;
            ShowInTaskbar = false;
            AllowsTransparency = false;
            Topmost = true;
            Background = new SolidColorBrush(Color.FromRgb(4, 6, 14));
            WindowStartupLocation = WindowStartupLocation.Manual;

            targetHwnd = previewOnly ? IntPtr.Zero : Win32.FindTargetWindow(cfg);
            System.Windows.Forms.Screen scr = targetHwnd != IntPtr.Zero
                ? System.Windows.Forms.Screen.FromHandle(targetHwnd)
                : System.Windows.Forms.Screen.PrimaryScreen;
            System.Drawing.Rectangle mon = scr.Bounds;
            hostBounds = cfg.Fullscreen
                ? new RectBox(mon.Left, mon.Top, mon.Width, mon.Height)
                : new RectBox(mon.Left + (mon.Width - cfg.FallbackWidth) / 2, mon.Top + (mon.Height - cfg.FallbackHeight) / 2, cfg.FallbackWidth, cfg.FallbackHeight);

            Grid root = new Grid { Background = new SolidColorBrush(Color.FromRgb(4, 6, 14)) };
            player = new MediaElement
            {
                LoadedBehavior = MediaState.Manual,
                UnloadedBehavior = MediaState.Manual,
                Stretch = Stretch.Uniform,
                ScrubbingEnabled = true,
                Volume = FusionMath.Clamp(cfg.Volume)
            };
            root.Children.Add(player);

            statusLabel = new TextBlock
            {
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Bottom,
                Margin = new Thickness(20, 20, 20, 46),
                FontSize = 15,
                Foreground = new SolidColorBrush(Color.FromRgb(182, 212, 248)),
                Visibility = Visibility.Collapsed
            };
            root.Children.Add(statusLabel);

            skipBtn = new Button
            {
                Content = "Skip  Esc",
                HorizontalAlignment = HorizontalAlignment.Right,
                VerticalAlignment = VerticalAlignment.Top,
                Margin = new Thickness(20),
                Padding = new Thickness(12, 5, 12, 5),
                Background = new SolidColorBrush(Color.FromArgb(145, 8, 13, 28)),
                BorderBrush = new SolidColorBrush(Color.FromArgb(115, 165, 208, 250)),
                BorderThickness = new Thickness(1),
                Foreground = new SolidColorBrush(Color.FromRgb(220, 236, 255)),
                Opacity = 0.24
            };
            skipBtn.Click += delegate { WriteLog("skip-click"); CompleteHandOff(); };
            skipBtn.MouseEnter += delegate { skipBtn.Opacity = 0.92; };
            skipBtn.MouseLeave += delegate { skipBtn.Opacity = 0.24; };
            root.Children.Add(skipBtn);
            Content = root;

            PreviewKeyDown += delegate(object s, KeyEventArgs e)
            {
                if (e.Key == Key.Escape) { e.Handled = true; WriteLog("skip-esc"); CompleteHandOff(); }
            };

            SourceInitialized += delegate
            {
                hostHwnd = new WindowInteropHelper(this).Handle;
                HwndSource src = HwndSource.FromHwnd(hostHwnd);
                if (src != null && src.CompositionTarget != null)
                {
                    Matrix m = src.CompositionTarget.TransformFromDevice;
                    Left = hostBounds.Left * m.M11;
                    Top = hostBounds.Top * m.M22;
                    Width = hostBounds.Width * m.M11;
                    Height = hostBounds.Height * m.M22;
                }
                else
                {
                    Left = hostBounds.Left; Top = hostBounds.Top; Width = hostBounds.Width; Height = hostBounds.Height;
                }
                src.AddHook(BoundsLockHook);
                Win32.SetWindowPos(hostHwnd, new IntPtr(-1), hostBounds.Left, hostBounds.Top, hostBounds.Width, hostBounds.Height, 0x40);
            };

            Loaded += delegate
            {
                clock.Start();
                if (!previewOnly && targetHwnd == IntPtr.Zero) LaunchTargetApp();
                string mediaPath = Path.GetFullPath(Path.Combine(rootDir, cfg.Video));
                player.Source = new Uri(mediaPath);
                player.Play();
                tickTimer.Start();
                WriteLog("started fullscreen=" + cfg.Fullscreen + " bounds=" + hostBounds.Width + "x" + hostBounds.Height + " preview=" + previewOnly);
            };

            player.MediaOpened += delegate
            {
                opened = true;
                Win32.SetWindowPos(hostHwnd, new IntPtr(-1), hostBounds.Left, hostBounds.Top, hostBounds.Width, hostBounds.Height, 0x40);
                Win32.SetForegroundWindow(hostHwnd);
                WriteLog("media-opened");
            };
            player.MediaFailed += delegate(object s, ExceptionRoutedEventArgs e)
            {
                WriteLog("media-failed: " + e.ErrorException.Message);
                CompleteHandOff();
            };
            player.MediaEnded += delegate
            {
                mediaEndedAt = clock.Elapsed.TotalSeconds;
                WriteLog("media-ended");
                CompleteHandOff();
            };

            tickTimer = new DispatcherTimer(DispatcherPriority.Render) { Interval = TimeSpan.FromMilliseconds(16) };
            tickTimer.Tick += OnTick;
            Closed += delegate { tickTimer.Stop(); player.Stop(); ReleaseThumb(); };
        }

        private void LaunchTargetApp()
        {
            try
            {
                string targetUri = Win32.ResolveCodexLaunchUri(cfg.AppLaunch);
                WriteLog("launching target=" + targetUri);
                Process.Start(new ProcessStartInfo("explorer.exe", targetUri) { UseShellExecute = true });
            }
            catch (Exception ex) { WriteLog("launch-error: " + ex.Message); }
        }

        private IntPtr BoundsLockHook(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            if (msg == 0x0046 && !closing && lParam != IntPtr.Zero)
            {
                Win32.WindowPos wp = (Win32.WindowPos)Marshal.PtrToStructure(lParam, typeof(Win32.WindowPos));
                wp.X = hostBounds.Left; wp.Y = hostBounds.Top; wp.W = hostBounds.Width; wp.H = hostBounds.Height;
                wp.Flags &= ~(uint)0x3;
                Marshal.StructureToPtr(wp, lParam, false);
                handled = true;
            }
            return IntPtr.Zero;
        }

        private void EnforceCover()
        {
            if (hostHwnd == IntPtr.Zero || closing) return;
            double now = clock.Elapsed.TotalSeconds;
            if (now - lastGuard < 0.20) return;
            lastGuard = now;
            Win32.SetWindowPos(hostHwnd, new IntPtr(-1), hostBounds.Left, hostBounds.Top, hostBounds.Width, hostBounds.Height, 0x10 | 0x40);
            if (!previewOnly && targetHwnd != IntPtr.Zero && Win32.IsWindow(targetHwnd))
            {
                Win32.SetWindowPos(targetHwnd, hostHwnd, 0, 0, 0, 0, 0x1 | 0x2 | 0x10);
            }
        }

        private void ProbeTarget()
        {
            if (previewOnly) { ready = true; return; }
            double now = clock.Elapsed.TotalSeconds;
            if (now - lastProbe < 0.25) return;
            lastProbe = now;
            IntPtr cand = Win32.FindTargetWindow(cfg);
            if (cand == IntPtr.Zero || !Win32.IsResponsive(cand)) { ready = false; stableHwnd = IntPtr.Zero; return; }
            if (Win32.IsIconic(cand)) Win32.ShowWindow(cand, 4);
            if (cand != stableHwnd) { stableHwnd = cand; stableSince = now; ready = false; }
            else { ready = (now - stableSince >= 0.7); }
            targetHwnd = cand;
        }

        private void BindThumbnail()
        {
            if (thumbHandle != IntPtr.Zero || dwmFailed || targetHwnd == IntPtr.Zero) return;
            int hr = Win32.DwmRegisterThumbnail(hostHwnd, targetHwnd, out thumbHandle);
            if (hr != 0) { thumbHandle = IntPtr.Zero; dwmFailed = true; WriteLog("dwm-fail=" + hr); }
            else WriteLog("dwm-connected");
        }

        private void ReleaseThumb()
        {
            if (thumbHandle != IntPtr.Zero) { Win32.DwmUnregisterThumbnail(thumbHandle); thumbHandle = IntPtr.Zero; }
        }

        private void OnTick(object sender, EventArgs e)
        {
            if (closing) return;
            ProbeTarget();
            EnforceCover();
            if (clock.Elapsed.TotalSeconds > cfg.MaxWaitSeconds + 15) { WriteLog("timeout"); CompleteHandOff(); return; }
            if (!opened)
            {
                if (clock.Elapsed.TotalSeconds > 10) { WriteLog("open-timeout"); CompleteHandOff(); }
                return;
            }
            if (previewOnly) return;

            double t = player.Position.TotalSeconds;
            if (!ready && !fading && t >= cfg.HoldAt)
            {
                if (!holding) { player.Pause(); player.Position = TimeSpan.FromSeconds(cfg.HoldAt); holding = true; WriteLog("holding"); }
                statusLabel.Text = "Synchronizing Codex Core…  Press Esc to skip";
                statusLabel.Visibility = Visibility.Visible;
                return;
            }
            if (holding && ready)
            {
                holding = false; statusLabel.Visibility = Visibility.Collapsed; player.Play(); WriteLog("resumed");
            }
            if (t >= cfg.TransitionStart && ready)
            {
                if (!fading) { fading = true; skipBtn.Visibility = Visibility.Collapsed; BindThumbnail(); WriteLog("fusion-start t=" + t.ToString("F2")); }
                double p = FusionMath.Clamp((t - cfg.TransitionStart) / (cfg.TransitionEnd - cfg.TransitionStart));
                double a = FusionMath.SmoothEase(p);
                RectBox clientBox = Win32.GetClientScreenRect(targetHwnd);
                if (clientBox.Width < 450) { CompleteHandOff(); return; }
                player.Opacity = 1.0 - 0.82 * a;
                if (thumbHandle != IntPtr.Zero)
                {
                    Win32.DwmThumbProps props = new Win32.DwmThumbProps
                    {
                        Flags = 1 | 4 | 8 | 16,
                        Destination = FusionMath.ComputeFusionRect(hostBounds, clientBox, p),
                        Opacity = (byte)Math.Round(255 * a),
                        Visible = true,
                        ClientOnly = true
                    };
                    if (Win32.DwmUpdateThumbnailProperties(thumbHandle, ref props) != 0) { ReleaseThumb(); dwmFailed = true; }
                }
                if (dwmFailed) Opacity = 1.0 - a;
                if (p >= 1.0) { WriteLog("fusion-complete"); CompleteHandOff(); return; }
            }
            if (mediaEndedAt >= 0 && clock.Elapsed.TotalSeconds - mediaEndedAt > 0.2) CompleteHandOff();
        }

        private void CompleteHandOff()
        {
            if (closing) return;
            closing = true;
            tickTimer.Stop();
            ReleaseThumb();
            if (!previewOnly)
            {
                IntPtr app = Win32.FindTargetWindow(cfg);
                if (app != IntPtr.Zero)
                {
                    if (Win32.IsIconic(app)) Win32.ShowWindow(app, 9);
                    Topmost = false;
                    Win32.SetWindowPos(hostHwnd, new IntPtr(-2), hostBounds.Left, hostBounds.Top, hostBounds.Width, hostBounds.Height, 0x10);
                    bool ok = Win32.SetForegroundWindow(app);
                    WriteLog("handoff ok=" + ok + " hwnd=" + app.ToInt64());
                }
            }
            Close();
        }

        private void WriteLog(string msg)
        {
            try
            {
                Directory.CreateDirectory(Path.Combine(rootDir, "logs"));
                File.AppendAllText(Path.Combine(rootDir, "logs", "boot.log"), DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss ") + msg + Environment.NewLine);
            }
            catch { }
        }
    }

    public static class Program
    {
        private static LauncherConfig LoadConfig(string root)
        {
            string p = Path.Combine(root, "config.json");
            if (!File.Exists(p)) return new LauncherConfig();
            return new JavaScriptSerializer().Deserialize<LauncherConfig>(File.ReadAllText(p, Encoding.UTF8)) ?? new LauncherConfig();
        }

        private static int RunSelfTest(string root)
        {
            LauncherConfig c = LoadConfig(root);
            int cases = 0;
            foreach (int[] mon in new[] { new[] { 1920, 1080 }, new[] { 2560, 1440 }, new[] { 3072, 1920 }, new[] { 3840, 2160 } })
            {
                RectBox host = new RectBox(0, 0, mon[0], mon[1]);
                RectBox tgt = new RectBox(140, 90, mon[0] - 280, mon[1] - 180);
                RectBox s = FusionMath.ComputeFusionRect(host, tgt, 0.0);
                RectBox e = FusionMath.ComputeFusionRect(host, tgt, 1.0);
                if (s.Width <= 0 || e.Left != tgt.Left || e.Top != tgt.Top || e.Width != tgt.Width || e.Height != tgt.Height)
                    throw new Exception("Fusion geometry verification failed.");
                cases++;
            }
            Directory.CreateDirectory(Path.Combine(root, "qa"));
            File.WriteAllText(Path.Combine(root, "qa", "self-test.json"),
                new JavaScriptSerializer().Serialize(new { ok = true, fullscreen = c.Fullscreen, testedMonitors = cases, videoConfigured = c.Video }));
            return 0;
        }

        [STAThread]
        public static int Main(string[] args)
        {
            Win32.EnablePerMonitorDpi();
            string root = AppDomain.CurrentDomain.BaseDirectory;
            try
            {
                if (args.Contains("--self-test")) return RunSelfTest(root);
                bool preview = args.Contains("--preview");
                bool owns;
                using (Mutex mtx = new Mutex(true, "Local\\CodexDragonBootPro_SingleInstance", out owns))
                {
                    if (!owns) return 0;
                    LauncherConfig cfg = LoadConfig(root);
                    string vid = Path.GetFullPath(Path.Combine(root, cfg.Video));
                    if (!File.Exists(vid))
                    {
                        MessageBox.Show("Startup video not found:\n" + vid + "\n\nPlease place your MP4 inside the media/ folder or update config.json.",
                            cfg.DisplayName, MessageBoxButton.OK, MessageBoxImage.Information);
                        return 1;
                    }
                    Application app = new Application();
                    return app.Run(new FullscreenBootWindow(cfg, root, preview));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Codex Dragon Boot Pro error: " + ex.Message, "Codex Dragon Boot Pro", MessageBoxButton.OK, MessageBoxImage.Error);
                return 1;
            }
        }
    }
}
