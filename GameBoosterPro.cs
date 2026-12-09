using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace GameBoosterPro
{
    public static class ApplePalette
    {
        // Exact attached monochrome palette:
        // #F2F2F2 | #BFBFBF | #8C8C8C | #404040 | #000000
        public static readonly Color White = Color.FromRgb(242, 242, 242);    // #F2F2F2
        public static readonly Color Silver = Color.FromRgb(191, 191, 191);   // #BFBFBF
        public static readonly Color Gray = Color.FromRgb(140, 140, 140);     // #8C8C8C
        public static readonly Color Graphite = Color.FromRgb(64, 64, 64);    // #404040
        public static readonly Color Black = Color.FromRgb(0, 0, 0);          // #000000

        public static SolidColorBrush BrushWhite { get { return new SolidColorBrush(White); } }
        public static SolidColorBrush BrushSilver { get { return new SolidColorBrush(Silver); } }
        public static SolidColorBrush BrushGray { get { return new SolidColorBrush(Gray); } }
        public static SolidColorBrush BrushGraphite { get { return new SolidColorBrush(Graphite); } }
        public static SolidColorBrush BrushBlack { get { return new SolidColorBrush(Black); } }

        public static Brush GlassSurface(byte topAlpha, byte bottomAlpha)
        {
            LinearGradientBrush lgb = new LinearGradientBrush();
            lgb.StartPoint = new Point(0, 0);
            lgb.EndPoint = new Point(0.2, 1);
            lgb.GradientStops.Add(new GradientStop(Color.FromArgb(topAlpha, 64, 64, 64), 0.0));
            lgb.GradientStops.Add(new GradientStop(Color.FromArgb(bottomAlpha, 64, 64, 64), 1.0));
            return lgb;
        }

        public static Brush GlassSurfaceLight()
        {
            LinearGradientBrush lgb = new LinearGradientBrush();
            lgb.StartPoint = new Point(0, 0);
            lgb.EndPoint = new Point(0.5, 1);
            lgb.GradientStops.Add(new GradientStop(Color.FromArgb(46, 242, 242, 242), 0.0));
            lgb.GradientStops.Add(new GradientStop(Color.FromArgb(72, 64, 64, 64), 0.45));
            lgb.GradientStops.Add(new GradientStop(Color.FromArgb(48, 64, 64, 64), 1.0));
            return lgb;
        }

        public static Brush GlassSpecularBorder(bool strong)
        {
            LinearGradientBrush lgb = new LinearGradientBrush();
            lgb.StartPoint = new Point(0, 0);
            lgb.EndPoint = new Point(1, 1);
            if (strong)
            {
                lgb.GradientStops.Add(new GradientStop(Color.FromArgb(140, 242, 242, 242), 0.0));
                lgb.GradientStops.Add(new GradientStop(Color.FromArgb(55, 191, 191, 191), 0.5));
                lgb.GradientStops.Add(new GradientStop(Color.FromArgb(85, 140, 140, 140), 1.0));
            }
            else
            {
                lgb.GradientStops.Add(new GradientStop(Color.FromArgb(85, 242, 242, 242), 0.0));
                lgb.GradientStops.Add(new GradientStop(Color.FromArgb(30, 191, 191, 191), 0.5));
                lgb.GradientStops.Add(new GradientStop(Color.FromArgb(55, 140, 140, 140), 1.0));
            }
            return lgb;
        }
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
    public class MEMORYSTATUSEX
    {
        public uint dwLength;
        public uint dwMemoryLoad;
        public ulong ullTotalPhys;
        public ulong ullAvailPhys;
        public ulong ullTotalPageFile;
        public ulong ullAvailPageFile;
        public ulong ullTotalVirtual;
        public ulong ullAvailVirtual;
        public ulong ullAvailExtendedVirtual;

        public MEMORYSTATUSEX()
        {
            this.dwLength = (uint)Marshal.SizeOf(typeof(MEMORYSTATUSEX));
        }
    }

    public partial class MainWindow : Window
    {
        [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        public static extern bool GlobalMemoryStatusEx([In, Out] MEMORYSTATUSEX lpBuffer);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern bool GetSystemTimes(out long idleTime, out long kernelTime, out long userTime);

        // Core state
        private HardwareProfile hwProfile;
        private AppSettings appSettings;
        private long prevIdle = 0;
        private long prevKernel = 0;
        private long prevUser = 0;

        // Window Chrome / Root elements
        private Border rootBorder;
        private Border sideBorder;

        // Navigation elements
        private List<Border> navBorders = new List<Border>();
        private List<Grid> viewPanels = new List<Grid>();
        private int currentViewIndex = 0;

        // Clean cache data
        private List<CleanTargetItem> scannedTempCache = new List<CleanTargetItem>();
        private List<CleanTargetItem> scannedLeftovers = new List<CleanTargetItem>();

        // View 0 (Dashboard) Elements
        private System.Windows.Shapes.Path arcProgress;
        private TextBlock txtScorePercent;
        private TextBlock txtScoreStatus;

        private TextBlock txtCpuVal;
        private TextBlock txtRamVal;
        private TextBlock txtDiskVal;
        private TextBlock txtTempVal;

        private System.Windows.Shapes.Path sparkCpu;
        private System.Windows.Shapes.Path sparkRam;
        private System.Windows.Shapes.Path sparkDisk;
        private System.Windows.Shapes.Path sparkTemp;

        private TextBlock tbBannerTitle;
        private TextBlock tbBannerSub;
        private Border bannerOpt;

        private Canvas canvasHistory;
        private System.Windows.Shapes.Path pathHistoryCpuLine;
        private System.Windows.Shapes.Path pathHistoryCpuArea;
        private System.Windows.Shapes.Path pathHistoryRamLine;
        private System.Windows.Shapes.Path pathHistoryRamArea;
        private TextBlock txtTimePill;
        private int timeRangeMode = 0;

        private StackPanel panelProcessesDash;
        private TextBlock txtCleanSize;
        private Button btnCleanFiles;

        private TextBlock txtTipMsg;
        private int tipIndex = 0;
        private string[] tipsList = new string[] {
            "Verifique na aba Hardware se o seu monitor está operando na taxa máxima de atualização (Hz).",
            "Fechar navegadores e launchers em segundo plano melhora diretamente o 1% Low FPS em jogos competitivos.",
            "Na aba CS2 Pro, gere seu autoexec.cfg e copie as Launch Options calculadas para os núcleos da sua CPU.",
            "Em GPUs AMD e NVIDIA, desativar MPO e limpar caches de shaders antigos elimina travamentos sutis.",
            "Use a Limpeza Profunda regularmente para remover arquivos temporários, caches e restos de apps removidos."
        };

        private TextBlock txtFooterTime;
        private TextBlock txtTopStatus;
        private Ellipse dotTopStatus;

        // Dynamic Island Toast System
        private Border toastBorder;
        private TranslateTransform toastTranslate;
        private TextBlock txtToastTitle;
        private TextBlock txtToastMsg;
        private DispatcherTimer toastTimer;

        // Hardware Monitor Timer
        private DispatcherTimer timer;
        private List<double> cpuHistory = new List<double>();
        private List<double> ramHistory = new List<double>();
        private Random rnd = new Random();

        public MainWindow()
        {
            for (int i = 0; i < 15; i++)
            {
                cpuHistory.Add(14 + rnd.Next(-3, 6));
                ramHistory.Add(34 + rnd.Next(-2, 4));
            }

            appSettings = AppSettings.Load();
            hwProfile = new HardwareProfile();

            ApplyAppleGlassThemeStyles();
            InitializeComponent();
            InitTimer();
            UpdateMetrics();

            ThreadPool.QueueUserWorkItem(delegate {
                HardwareProfile detected = SystemEngine.DetectHardware();
                Dispatcher.Invoke((Action)delegate {
                    hwProfile = detected;
                    if (hwProfile.MonitorMaxSupportedHz > hwProfile.MonitorRefreshHz)
                    {
                        tipsList[0] = string.Format("Seu monitor está em {0} Hz, mas suporta {1} Hz — acesse Hardware para ajustar no Windows!", hwProfile.MonitorRefreshHz, hwProfile.MonitorMaxSupportedHz);
                    }
                    else
                    {
                        tipsList[0] = string.Format("Monitor operando na taxa máxima de {0} Hz ({1}) — fluidez ideal!", hwProfile.MonitorRefreshHz, hwProfile.MonitorResolution);
                    }
                    tipsList[3] = hwProfile.IsNvidiaGpu
                        ? "GPU NVIDIA detectada: ative NVIDIA Reflex (Ativado + Boost) no CS2 e limpe NV_Cache periodicamente."
                        : (hwProfile.IsAmdGpu
                            ? "GPU AMD Radeon detectada: ative Radeon Anti-Lag no Adrenalin, desative MPO e limpe AMD DxCache."
                            : "Limpe o cache de shaders DirectX e mantenha o driver de vídeo atualizado para evitar stutters.");
                    if (txtTipMsg != null && tipIndex == 0) txtTipMsg.Text = tipsList[0];
                    RefreshHardwareView();
                    SelectCs2Profile(selectedCs2Profile);
                });
            });

            ScanAllCleanTargets();
        }

        // ================= WINDOW DRAG & STATE MANAGEMENT =================
        private static bool IsInteractiveControl(DependencyObject source)
        {
            while (source != null)
            {
                if (source is ButtonBase || source is TextBoxBase || source is ComboBox || source is ScrollBar || source is Thumb || source is Slider)
                    return true;
                source = VisualTreeHelper.GetParent(source);
            }
            return false;
        }

        private void HandleWindowDrag(object sender, MouseButtonEventArgs e, bool allowDoubleClickMax)
        {
            if (e.ChangedButton != MouseButton.Left) return;
            if (IsInteractiveControl(e.OriginalSource as DependencyObject)) return;

            if (allowDoubleClickMax && e.ClickCount == 2)
            {
                ToggleMaximizeRestore();
                e.Handled = true;
                return;
            }

            if (e.ButtonState == MouseButtonState.Pressed)
            {
                try
                {
                    if (this.WindowState == WindowState.Maximized)
                    {
                        double pctX = this.ActualWidth > 0 ? e.GetPosition(this).X / this.ActualWidth : 0.5;
                        Point screenPos = this.PointToScreen(e.GetPosition(this));
                        this.WindowState = WindowState.Normal;
                        this.Left = screenPos.X - (this.Width * pctX);
                        this.Top = Math.Max(0, screenPos.Y - 18);
                    }
                    this.DragMove();
                }
                catch { }
            }
        }

        private void ToggleMaximizeRestore()
        {
            if (this.WindowState == WindowState.Maximized)
            {
                this.WindowState = WindowState.Normal;
            }
            else
            {
                this.MaxHeight = SystemParameters.WorkArea.Height + 12;
                this.MaxWidth = SystemParameters.WorkArea.Width + 12;
                this.WindowState = WindowState.Maximized;
            }
        }

        // ================= APPLE LIQUID GLASS GLOBAL STYLES =================
        private void ApplyAppleGlassThemeStyles()
        {
            try
            {
                string xaml = "<ResourceDictionary xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\" xmlns:x=\"http://schemas.microsoft.com/winfx/2006/xaml\">"
                    // Ultra-thin Liquid Glass ScrollBar
                    + "<Style TargetType=\"ScrollBar\">"
                    + "  <Setter Property=\"Width\" Value=\"6\"/>"
                    + "  <Setter Property=\"Background\" Value=\"Transparent\"/>"
                    + "  <Setter Property=\"Template\">"
                    + "    <Setter.Value>"
                    + "      <ControlTemplate TargetType=\"ScrollBar\">"
                    + "        <Grid Background=\"Transparent\">"
                    + "          <Track Name=\"PART_Track\" IsDirectionReversed=\"true\">"
                    + "            <Track.Thumb>"
                    + "              <Thumb>"
                    + "                <Thumb.Template>"
                    + "                  <ControlTemplate TargetType=\"Thumb\">"
                    + "                    <Border Name=\"thumbBorder\" Background=\"#55BFBFBF\" CornerRadius=\"3\"/>"
                    + "                    <ControlTemplate.Triggers>"
                    + "                      <Trigger Property=\"IsMouseOver\" Value=\"true\">"
                    + "                        <Setter TargetName=\"thumbBorder\" Property=\"Background\" Value=\"#AAF2F2F2\"/>"
                    + "                      </Trigger>"
                    + "                    </ControlTemplate.Triggers>"
                    + "                  </ControlTemplate>"
                    + "                </Thumb.Template>"
                    + "              </Thumb>"
                    + "            </Track.Thumb>"
                    + "          </Track>"
                    + "        </Grid>"
                    + "      </ControlTemplate>"
                    + "    </Setter.Value>"
                    + "  </Setter>"
                    + "</Style>"
                    // Apple iOS / macOS Liquid Glass Toggle Switch for all CheckBoxes
                    + "<Style TargetType=\"CheckBox\">"
                    + "  <Setter Property=\"Cursor\" Value=\"Hand\"/>"
                    + "  <Setter Property=\"Foreground\" Value=\"#F2F2F2\"/>"
                    + "  <Setter Property=\"Template\">"
                    + "    <Setter.Value>"
                    + "      <ControlTemplate TargetType=\"CheckBox\">"
                    + "        <StackPanel Orientation=\"Horizontal\" VerticalAlignment=\"Center\" Background=\"Transparent\">"
                    + "          <Border Name=\"track\" Width=\"36\" Height=\"20\" CornerRadius=\"10\" Background=\"#66404040\" BorderBrush=\"#55BFBFBF\" BorderThickness=\"1\" VerticalAlignment=\"Center\">"
                    + "            <Border Name=\"knob\" Width=\"14\" Height=\"14\" CornerRadius=\"7\" Background=\"#BFBFBF\" HorizontalAlignment=\"Left\" VerticalAlignment=\"Center\" Margin=\"2,0,2,0\"/>"
                    + "          </Border>"
                    + "          <ContentPresenter Name=\"cp\" Margin=\"10,0,0,0\" VerticalAlignment=\"Center\" RecognizesAccessKey=\"True\"/>"
                    + "        </StackPanel>"
                    + "        <ControlTemplate.Triggers>"
                    + "          <Trigger Property=\"IsChecked\" Value=\"true\">"
                    + "            <Setter TargetName=\"track\" Property=\"Background\" Value=\"#F2F2F2\"/>"
                    + "            <Setter TargetName=\"track\" Property=\"BorderBrush\" Value=\"#F2F2F2\"/>"
                    + "            <Setter TargetName=\"knob\" Property=\"Background\" Value=\"#000000\"/>"
                    + "            <Setter TargetName=\"knob\" Property=\"HorizontalAlignment\" Value=\"Right\"/>"
                    + "          </Trigger>"
                    + "          <Trigger Property=\"Content\" Value=\"{x:Null}\">"
                    + "            <Setter TargetName=\"cp\" Property=\"Margin\" Value=\"0\"/>"
                    + "          </Trigger>"
                    + "        </ControlTemplate.Triggers>"
                    + "      </ControlTemplate>"
                    + "    </Setter.Value>"
                    + "  </Setter>"
                    + "</Style>"
                    // Apple Minimalist Pill ProgressBar
                    + "<Style TargetType=\"ProgressBar\">"
                    + "  <Setter Property=\"Template\">"
                    + "    <Setter.Value>"
                    + "      <ControlTemplate TargetType=\"ProgressBar\">"
                    + "        <Grid>"
                    + "          <Border Name=\"PART_Track\" Background=\"{TemplateBinding Background}\" CornerRadius=\"3\"/>"
                    + "          <Border Name=\"PART_Indicator\" Background=\"{TemplateBinding Foreground}\" CornerRadius=\"3\" HorizontalAlignment=\"Left\"/>"
                    + "        </Grid>"
                    + "      </ControlTemplate>"
                    + "    </Setter.Value>"
                    + "  </Setter>"
                    + "</Style>"
                    + "</ResourceDictionary>";

                ResourceDictionary rd = (ResourceDictionary)XamlReader.Parse(xaml);
                this.Resources.MergedDictionaries.Add(rd);
            }
            catch { }
        }

        private void InitializeComponent()
        {
            this.Title = "PC Booster Pro";
            this.Width = 1140;
            this.Height = 760;
            this.MinWidth = 980;
            this.MinHeight = 660;
            this.WindowStartupLocation = WindowStartupLocation.CenterScreen;
            this.WindowStyle = WindowStyle.None;
            this.AllowsTransparency = true;
            this.ResizeMode = ResizeMode.CanResizeWithGrip;
            this.Background = Brushes.Transparent;
            this.FontFamily = new FontFamily("Segoe UI");

            this.StateChanged += delegate {
                bool isMax = (this.WindowState == WindowState.Maximized);
                if (rootBorder != null)
                {
                    rootBorder.CornerRadius = isMax ? new CornerRadius(0) : new CornerRadius(22);
                    rootBorder.BorderThickness = isMax ? new Thickness(0) : new Thickness(1);
                }
                if (sideBorder != null)
                {
                    sideBorder.CornerRadius = isMax ? new CornerRadius(0) : new CornerRadius(18);
                }
            };

            // Outer Obsidian Liquid Glass Shell (94% opaque #000000 with 22px Apple rounding & specular rim)
            rootBorder = new Border
            {
                Background = new SolidColorBrush(Color.FromArgb(240, 0, 0, 0)),
                BorderBrush = ApplePalette.GlassSpecularBorder(true),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(22),
                ClipToBounds = true
            };

            rootBorder.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e) {
                HandleWindowDrag(s, e, false);
            };

            // Layered container: Ambient Liquid Light Orbs (monochrome) + Main UI Grid
            Grid shellStack = new Grid();

            // Subtle ambient monochrome refraction glows behind the frosted glass cards
            Canvas ambientCanvas = new Canvas { IsHitTestVisible = false, ClipToBounds = true };

            RadialGradientBrush orbTopLeft = new RadialGradientBrush();
            orbTopLeft.GradientStops.Add(new GradientStop(Color.FromArgb(42, 242, 242, 242), 0.0));
            orbTopLeft.GradientStops.Add(new GradientStop(Color.FromArgb(14, 191, 191, 191), 0.45));
            orbTopLeft.GradientStops.Add(new GradientStop(Color.FromArgb(0, 0, 0, 0), 1.0));
            Ellipse e1 = new Ellipse { Width = 540, Height = 540, Fill = orbTopLeft };
            Canvas.SetLeft(e1, -140);
            Canvas.SetTop(e1, -180);

            RadialGradientBrush orbBottomRight = new RadialGradientBrush();
            orbBottomRight.GradientStops.Add(new GradientStop(Color.FromArgb(55, 64, 64, 64), 0.0));
            orbBottomRight.GradientStops.Add(new GradientStop(Color.FromArgb(20, 140, 140, 140), 0.45));
            orbBottomRight.GradientStops.Add(new GradientStop(Color.FromArgb(0, 0, 0, 0), 1.0));
            Ellipse e2 = new Ellipse { Width = 620, Height = 620, Fill = orbBottomRight };
            Canvas.SetLeft(e2, 560);
            Canvas.SetTop(e2, 300);

            RadialGradientBrush orbTopRight = new RadialGradientBrush();
            orbTopRight.GradientStops.Add(new GradientStop(Color.FromArgb(28, 191, 191, 191), 0.0));
            orbTopRight.GradientStops.Add(new GradientStop(Color.FromArgb(0, 0, 0, 0), 1.0));
            Ellipse e3 = new Ellipse { Width = 420, Height = 420, Fill = orbTopRight };
            Canvas.SetLeft(e3, 760);
            Canvas.SetTop(e3, -120);

            ambientCanvas.Children.Add(e1);
            ambientCanvas.Children.Add(e2);
            ambientCanvas.Children.Add(e3);
            shellStack.Children.Add(ambientCanvas);

            Grid mainGrid = new Grid { Margin = new Thickness(10) };
            mainGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(232) });
            mainGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            // ================= FLOATING LIQUID GLASS SIDEBAR (macOS Tahoe Style) =================
            sideBorder = new Border
            {
                Background = ApplePalette.GlassSurface(92, 56),
                BorderBrush = ApplePalette.GlassSpecularBorder(false),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(18),
                Margin = new Thickness(0, 0, 12, 0)
            };

            Grid sideGrid = new Grid();
            sideGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(96) });
            sideGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            sideGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(142) });

            // Minimalist Apple Brand Header (draggable)
            StackPanel logoPanel = new StackPanel
            {
                Orientation = Orientation.Vertical,
                HorizontalAlignment = HorizontalAlignment.Stretch,
                VerticalAlignment = VerticalAlignment.Center,
                Background = Brushes.Transparent,
                Margin = new Thickness(16, 12, 16, 0)
            };
            logoPanel.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e) {
                HandleWindowDrag(s, e, true);
            };

            StackPanel brandRow = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Center };
            Border logoGlassBadge = new Border
            {
                Width = 36,
                Height = 36,
                CornerRadius = new CornerRadius(11),
                Background = ApplePalette.BrushWhite,
                Margin = new Thickness(0, 0, 11, 0)
            };
            logoGlassBadge.Child = CreateLucideIcon(
                "M13 2L3 14h9l-1 8 10-12h-9l1-8z",
                ApplePalette.Black,
                18,
                2.2
            );

            StackPanel brandTexts = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            brandTexts.Children.Add(new TextBlock
            {
                Text = "PC Booster",
                FontSize = 16,
                FontWeight = FontWeights.SemiBold,
                Foreground = ApplePalette.BrushWhite
            });
            brandTexts.Children.Add(new TextBlock
            {
                Text = "Pro Studio 2.0",
                FontSize = 10.5,
                Foreground = ApplePalette.BrushGray
            });

            brandRow.Children.Add(logoGlassBadge);
            brandRow.Children.Add(brandTexts);
            logoPanel.Children.Add(brandRow);

            // Hairline glass divider
            Border sepTop = new Border { Height = 1, Background = new SolidColorBrush(Color.FromArgb(35, 242, 242, 242)), Margin = new Thickness(0, 16, 0, 0) };
            logoPanel.Children.Add(sepTop);

            Grid.SetRow(logoPanel, 0);
            sideGrid.Children.Add(logoPanel);

            // Sidebar Nav Pills
            StackPanel navPanel = new StackPanel { Margin = new Thickness(10, 6, 10, 0) };

            string[] navItems = new string[] {
                "Visão Geral|M3 3h7v9H3z M14 3h7v5h-7z M14 12h7v9h-7z M3 16h7v5H3z",
                "Windows|M12 2L2 7l10 5 10-5-10-5z M2 17l10 5 10-5 M2 12l10 5 10-5",
                "Jogos|M6 12h4 M8 10v4 M15 13h.01 M18 11h.01 M2 12a10 10 0 0 0 20 0c0-4.42-3-8-8-8H10c-5 0-8 3.58-8 8z",
                "CS2 Pro|M12 22a10 10 0 1 0 0-20 10 10 0 0 0 0 20z M12 16a4 4 0 1 0 0-8 4 4 0 0 0 0 8z M12 2v4 M12 18v4 M2 12h4 M18 12h4",
                "Limpeza|M3 6h18 M19 6v14a2 2 0 0 1-2 2H7a2 2 0 0 1-2-2V6 M8 6V4a2 2 0 0 1 2-2h4a2 2 0 0 1 2 2v2",
                "Hardware|M4 4h16v16H4z M9 9h6v6H9z M9 1v3 M15 1v3 M9 20v3 M15 20v3 M20 9h3 M20 15h3 M1 9h3 M1 15h3",
                "Processos|M22 12h-4l-3 9L9 3l-3 9H2",
                "Ajustes|M4 21v-7 M4 10V3 M12 21v-9 M12 8V3 M20 21v-5 M20 12V3 M1 14h6 M9 8h6 M17 16h6"
            };

            for (int i = 0; i < navItems.Length; i++)
            {
                int viewIdx = i;
                string[] parts = navItems[i].Split('|');
                string text = parts[0];
                string pathData = parts[1];

                Border itemBorder = new Border
                {
                    Height = 38,
                    CornerRadius = new CornerRadius(11),
                    Margin = new Thickness(0, 2, 0, 2),
                    Cursor = Cursors.Hand,
                    Background = Brushes.Transparent,
                    BorderThickness = new Thickness(1),
                    BorderBrush = Brushes.Transparent
                };

                StackPanel row = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(12, 0, 0, 0) };
                System.Windows.Shapes.Path icon = CreateLucideIcon(
                    pathData,
                    (i == 0) ? ApplePalette.Black : ApplePalette.Silver,
                    15,
                    1.9
                );
                icon.Margin = new Thickness(0, 0, 11, 0);

                TextBlock tb = new TextBlock
                {
                    Text = text,
                    Foreground = (i == 0) ? ApplePalette.BrushBlack : ApplePalette.BrushSilver,
                    FontSize = 12.5,
                    FontWeight = (i == 0) ? FontWeights.SemiBold : FontWeights.Normal
                };
                row.Children.Add(icon);
                row.Children.Add(tb);
                itemBorder.Child = row;

                itemBorder.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e) {
                    e.Handled = true;
                    SwitchView(viewIdx);
                };

                itemBorder.MouseEnter += delegate(object s, MouseEventArgs e) {
                    if (currentViewIndex != viewIdx)
                        ((Border)s).Background = new SolidColorBrush(Color.FromArgb(42, 242, 242, 242));
                };
                itemBorder.MouseLeave += delegate(object s, MouseEventArgs e) {
                    if (currentViewIndex != viewIdx)
                        ((Border)s).Background = Brushes.Transparent;
                };

                navBorders.Add(itemBorder);
                navPanel.Children.Add(itemBorder);
            }

            Grid.SetRow(navPanel, 1);
            sideGrid.Children.Add(navPanel);

            // Bottom Minimalist Liquid Glass Action Pod
            Border promoCard = new Border
            {
                Background = ApplePalette.GlassSurfaceLight(),
                BorderBrush = ApplePalette.GlassSpecularBorder(false),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(14),
                Margin = new Thickness(10, 0, 10, 10),
                Padding = new Thickness(12)
            };
            StackPanel promoStack = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            promoStack.Children.Add(new TextBlock
            {
                Text = "Modo Competitivo",
                FontWeight = FontWeights.SemiBold,
                FontSize = 12,
                Foreground = ApplePalette.BrushWhite
            });
            promoStack.Children.Add(new TextBlock
            {
                Text = "Otimiza RAM, DNS e inicia o CS2 com prioridade.",
                FontSize = 10,
                Foreground = ApplePalette.BrushSilver,
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 3, 0, 10)
            });

            Button btnPromo = CreatePrimaryAppleButton("Iniciar CS2", 32, delegate {
                ExecuteFullBoost(true);
            });
            promoStack.Children.Add(btnPromo);
            promoCard.Child = promoStack;

            Grid.SetRow(promoCard, 2);
            sideGrid.Children.Add(promoCard);

            sideBorder.Child = sideGrid;
            Grid.SetColumn(sideBorder, 0);
            mainGrid.Children.Add(sideBorder);

            // ================= RIGHT CONTENT AREA =================
            Grid contentWrapper = new Grid { Margin = new Thickness(4, 2, 6, 4) };
            contentWrapper.RowDefinitions.Add(new RowDefinition { Height = new GridLength(40) }); // Top Bar
            contentWrapper.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) }); // Views
            contentWrapper.RowDefinitions.Add(new RowDefinition { Height = new GridLength(26) }); // Footer Bar

            // --- APPLE MINIMALIST TOP BAR ---
            Grid topBar = new Grid { Background = Brushes.Transparent };
            topBar.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e) {
                HandleWindowDrag(s, e, true);
            };

            // Status Pill (Apple frosted capsule)
            Border statusCapsule = new Border
            {
                Background = ApplePalette.GlassSurface(85, 55),
                BorderBrush = ApplePalette.GlassSpecularBorder(false),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(12),
                Padding = new Thickness(10, 4, 12, 4),
                HorizontalAlignment = HorizontalAlignment.Left,
                VerticalAlignment = VerticalAlignment.Center
            };
            StackPanel statusInner = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            dotTopStatus = new Ellipse { Width = 7, Height = 7, Fill = ApplePalette.BrushWhite, Margin = new Thickness(0, 0, 7, 0) };
            txtTopStatus = new TextBlock
            {
                Text = SystemEngine.IsAdministrator() ? "Sistema Otimizado • Admin" : "Sistema Otimizado",
                Foreground = ApplePalette.BrushWhite,
                FontSize = 11,
                FontWeight = FontWeights.Medium
            };
            statusInner.Children.Add(dotTopStatus);
            statusInner.Children.Add(txtTopStatus);
            statusCapsule.Child = statusInner;
            topBar.Children.Add(statusCapsule);

            // Minimalist Apple Glass Window Controls Capsule
            Border winCtrlPill = new Border
            {
                Background = ApplePalette.GlassSurface(80, 50),
                BorderBrush = ApplePalette.GlassSpecularBorder(false),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(13),
                Padding = new Thickness(4, 2, 4, 2),
                HorizontalAlignment = HorizontalAlignment.Right,
                VerticalAlignment = VerticalAlignment.Center
            };
            StackPanel winControls = new StackPanel { Orientation = Orientation.Horizontal };
            winControls.Children.Add(CreateWinButton("—", delegate { this.WindowState = WindowState.Minimized; }));
            winControls.Children.Add(CreateWinButton("▢", delegate { ToggleMaximizeRestore(); }));
            winControls.Children.Add(CreateWinButton("✕", delegate { this.Close(); }));
            winCtrlPill.Child = winControls;
            topBar.Children.Add(winCtrlPill);

            Grid.SetRow(topBar, 0);
            contentWrapper.Children.Add(topBar);

            // Views Container
            Grid viewsContainer = new Grid { Margin = new Thickness(0, 4, 0, 0) };
            Grid.SetRow(viewsContainer, 1);
            contentWrapper.Children.Add(viewsContainer);

            viewsContainer.Children.Add(BuildView0_Dashboard());
            viewsContainer.Children.Add(BuildView1_WindowsOptimizer());
            viewsContainer.Children.Add(BuildView2_GameOptimizer());
            viewsContainer.Children.Add(BuildView3_Cs2ProConfig());
            viewsContainer.Children.Add(BuildView4_DeepClean());
            viewsContainer.Children.Add(BuildView5_HardwareBoost());
            viewsContainer.Children.Add(BuildView6_ProcessesStartup());
            viewsContainer.Children.Add(BuildView7_Settings());

            // Dynamic Island Liquid Glass Toast
            toastTranslate = new TranslateTransform(0, -35);
            toastBorder = new Border
            {
                Background = new SolidColorBrush(Color.FromArgb(242, 20, 20, 20)),
                BorderBrush = ApplePalette.GlassSpecularBorder(true),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(20),
                Padding = new Thickness(18, 10, 20, 10),
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Top,
                Margin = new Thickness(0, 6, 0, 0),
                Opacity = 0.0,
                Visibility = Visibility.Collapsed,
                RenderTransform = toastTranslate,
                IsHitTestVisible = false
            };

            StackPanel toastStack = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            Border toastDotWrap = new Border { Width = 24, Height = 24, CornerRadius = new CornerRadius(12), Background = ApplePalette.BrushWhite, Margin = new Thickness(0, 0, 11, 0) };
            toastDotWrap.Child = CreateLucideIcon("M20 6L9 17l-5-5", ApplePalette.Black, 13, 2.4);

            StackPanel toastTexts = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            txtToastTitle = new TextBlock { Text = "Concluído", FontWeight = FontWeights.SemiBold, FontSize = 12, Foreground = ApplePalette.BrushWhite };
            txtToastMsg = new TextBlock { Text = "Ação finalizada.", FontSize = 11, Foreground = ApplePalette.BrushSilver };
            toastTexts.Children.Add(txtToastTitle);
            toastTexts.Children.Add(txtToastMsg);
            toastStack.Children.Add(toastDotWrap);
            toastStack.Children.Add(toastTexts);
            toastBorder.Child = toastStack;

            Grid.SetRow(toastBorder, 1);
            Panel.SetZIndex(toastBorder, 999);
            contentWrapper.Children.Add(toastBorder);

            // Minimalist Footer
            Grid footer = new Grid { Margin = new Thickness(4, 4, 4, 0) };
            footer.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            footer.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(150) });

            txtFooterTime = new TextBlock
            {
                Text = string.Format("Última verificação às {0}", DateTime.Now.ToString("HH:mm")),
                FontSize = 10.5,
                Foreground = ApplePalette.BrushGray,
                VerticalAlignment = VerticalAlignment.Center
            };
            Grid.SetColumn(txtFooterTime, 0);
            footer.Children.Add(txtFooterTime);

            TextBlock footRight = new TextBlock
            {
                Text = "v2.0 Liquid Glass  ↻",
                FontSize = 10.5,
                Foreground = ApplePalette.BrushGray,
                HorizontalAlignment = HorizontalAlignment.Right,
                VerticalAlignment = VerticalAlignment.Center,
                Cursor = Cursors.Hand
            };
            footRight.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e) {
                e.Handled = true;
                UpdateMetrics();
                ScanAllCleanTargets();
                ShowToast("Atualizado", "Telemetria e análise de sistema renovadas.", true);
            };
            Grid.SetColumn(footRight, 1);
            footer.Children.Add(footRight);

            Grid.SetRow(footer, 2);
            contentWrapper.Children.Add(footer);

            Grid.SetColumn(contentWrapper, 1);
            mainGrid.Children.Add(contentWrapper);

            shellStack.Children.Add(mainGrid);
            rootBorder.Child = shellStack;
            this.Content = rootBorder;

            SwitchView(0);
        }

        // ================= VIEW SWITCHER =================
        private void SwitchView(int targetIndex)
        {
            currentViewIndex = targetIndex;
            for (int i = 0; i < navBorders.Count; i++)
            {
                StackPanel sp = (StackPanel)navBorders[i].Child;
                System.Windows.Shapes.Path ico = (System.Windows.Shapes.Path)sp.Children[0];
                TextBlock tb = (TextBlock)sp.Children[1];

                if (i == targetIndex)
                {
                    navBorders[i].Background = ApplePalette.BrushWhite;
                    navBorders[i].BorderBrush = ApplePalette.BrushWhite;
                    ico.Stroke = ApplePalette.BrushBlack;
                    tb.Foreground = ApplePalette.BrushBlack;
                    tb.FontWeight = FontWeights.SemiBold;
                }
                else
                {
                    navBorders[i].Background = Brushes.Transparent;
                    navBorders[i].BorderBrush = Brushes.Transparent;
                    ico.Stroke = ApplePalette.BrushSilver;
                    tb.Foreground = ApplePalette.BrushSilver;
                    tb.FontWeight = FontWeights.Normal;
                }
            }

            for (int j = 0; j < viewPanels.Count; j++)
            {
                viewPanels[j].Visibility = (j == targetIndex) ? Visibility.Visible : Visibility.Collapsed;
            }

            if (targetIndex == 1) RefreshWinOptimizerStatus();
            else if (targetIndex == 2) { RefreshWinOptimizerStatus(); LoadDetectedGamesList(); }
            else if (targetIndex == 5) RefreshHardwareView();
            else if (targetIndex == 6) { if (procSubTab == 0) LoadProcessesFullList(); else LoadStartupFullList(); }
        }

        // ================= DYNAMIC ISLAND TOAST =================
        private void ShowToast(string title, string msg, bool isSuccess)
        {
            txtToastTitle.Text = title;
            txtToastMsg.Text = msg;
            toastBorder.Visibility = Visibility.Visible;

            DoubleAnimation fadeIn = new DoubleAnimation(0.0, 1.0, TimeSpan.FromMilliseconds(220));
            DoubleAnimation slideDown = new DoubleAnimation(-24.0, 0.0, TimeSpan.FromMilliseconds(260));
            slideDown.DecelerationRatio = 0.4;

            toastBorder.BeginAnimation(UIElement.OpacityProperty, fadeIn);
            toastTranslate.BeginAnimation(TranslateTransform.YProperty, slideDown);

            if (toastTimer != null) toastTimer.Stop();
            toastTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(3.5) };
            toastTimer.Tick += delegate {
                toastTimer.Stop();
                DoubleAnimation fadeOut = new DoubleAnimation(1.0, 0.0, TimeSpan.FromMilliseconds(280));
                DoubleAnimation slideUp = new DoubleAnimation(0.0, -24.0, TimeSpan.FromMilliseconds(280));
                fadeOut.Completed += delegate { toastBorder.Visibility = Visibility.Collapsed; };
                toastBorder.BeginAnimation(UIElement.OpacityProperty, fadeOut);
                toastTranslate.BeginAnimation(TranslateTransform.YProperty, slideUp);
            };
            toastTimer.Start();
        }

        // ================= VIEW 0: VISÃO GERAL (APPLE LIQUID GLASS DASHBOARD) =================
        private Grid BuildView0_Dashboard()
        {
            Grid dash = new Grid();
            dash.RowDefinitions.Add(new RowDefinition { Height = new GridLength(196) });
            dash.RowDefinitions.Add(new RowDefinition { Height = new GridLength(68) });
            dash.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            dash.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

            // ROW 1: HEALTH RING & 4 METRICS
            Grid row1Grid = new Grid { Margin = new Thickness(0, 2, 0, 10) };
            row1Grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(280) });
            row1Grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            Border cardGauge = CreateModernCard(true);
            cardGauge.Margin = new Thickness(0, 0, 10, 0);

            Grid gaugeGrid = new Grid();
            Canvas gaugeCanvas = new Canvas { Width = 166, Height = 166, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };

            System.Windows.Shapes.Path trackPath = new System.Windows.Shapes.Path
            {
                Data = CreateArcGeometry(83, 83, 66, 135, 405),
                Stroke = new SolidColorBrush(Color.FromArgb(140, 64, 64, 64)),
                StrokeThickness = 10,
                StrokeStartLineCap = PenLineCap.Round,
                StrokeEndLineCap = PenLineCap.Round
            };
            gaugeCanvas.Children.Add(trackPath);

            arcProgress = new System.Windows.Shapes.Path
            {
                Data = CreateArcGeometry(83, 83, 66, 135, 394),
                Stroke = new LinearGradientBrush(ApplePalette.White, ApplePalette.Silver, 45.0),
                StrokeThickness = 10,
                StrokeStartLineCap = PenLineCap.Round,
                StrokeEndLineCap = PenLineCap.Round
            };
            gaugeCanvas.Children.Add(arcProgress);

            StackPanel centerGauge = new StackPanel { HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 6, 0, 0) };
            txtScorePercent = new TextBlock { Text = "94%", FontSize = 36, FontWeight = FontWeights.Light, Foreground = ApplePalette.BrushWhite, TextAlignment = TextAlignment.Center };
            centerGauge.Children.Add(txtScorePercent);
            centerGauge.Children.Add(new TextBlock { Text = "SAÚDE DO SISTEMA", FontSize = 9, FontWeight = FontWeights.SemiBold, Foreground = ApplePalette.BrushGray, TextAlignment = TextAlignment.Center, Margin = new Thickness(0, -2, 0, 2) });
            txtScoreStatus = new TextBlock { Text = "Excelente", FontSize = 11.5, FontWeight = FontWeights.Medium, Foreground = ApplePalette.BrushSilver, TextAlignment = TextAlignment.Center };
            centerGauge.Children.Add(txtScoreStatus);

            gaugeGrid.Children.Add(gaugeCanvas);
            gaugeGrid.Children.Add(centerGauge);
            cardGauge.Child = gaugeGrid;
            Grid.SetColumn(cardGauge, 0);
            row1Grid.Children.Add(cardGauge);

            // 4 Metric Glass Tiles
            Border cardNumbers = CreateModernCard(false);
            Grid numbersGrid = new Grid { Margin = new Thickness(14, 12, 14, 12) };
            numbersGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(22) });
            numbersGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

            numbersGrid.Children.Add(new TextBlock { Text = "Telemetria em Tempo Real", FontWeight = FontWeights.SemiBold, FontSize = 12.5, Foreground = ApplePalette.BrushWhite, VerticalAlignment = VerticalAlignment.Center });

            Grid subCardGrid = new Grid { Margin = new Thickness(0, 6, 0, 0) };
            subCardGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            subCardGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            subCardGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            subCardGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

            Border bCpu = CreateMetricSubCard("CPU", "M4 4h16v16H4z M9 9h6v6H9z", out txtCpuVal, "12%", out sparkCpu, ApplePalette.White);
            bCpu.Margin = new Thickness(0, 0, 6, 6);
            Grid.SetRow(bCpu, 0); Grid.SetColumn(bCpu, 0);
            subCardGrid.Children.Add(bCpu);

            Border bRam = CreateMetricSubCard("Memória RAM", "M6 2v20 M18 2v20 M2 6h20 M2 18h20", out txtRamVal, "36%", out sparkRam, ApplePalette.Silver);
            bRam.Margin = new Thickness(4, 0, 0, 6);
            Grid.SetRow(bRam, 0); Grid.SetColumn(bRam, 1);
            subCardGrid.Children.Add(bRam);

            Border bDisk = CreateMetricSubCard("Disco C:", "M22 12H2 M5.45 5.11L2 12v6a2 2 0 0 0 2 2h16a2 2 0 0 0 2-2v-6", out txtDiskVal, "68%", out sparkDisk, ApplePalette.Silver);
            bDisk.Margin = new Thickness(0, 4, 6, 0);
            Grid.SetRow(bDisk, 1); Grid.SetColumn(bDisk, 0);
            subCardGrid.Children.Add(bDisk);

            Border bTemp = CreateMetricSubCard("Processos", "M22 12h-4l-3 9L9 3l-3 9H2", out txtTempVal, "140", out sparkTemp, ApplePalette.Gray);
            bTemp.Margin = new Thickness(4, 4, 0, 0);
            Grid.SetRow(bTemp, 1); Grid.SetColumn(bTemp, 1);
            subCardGrid.Children.Add(bTemp);

            Grid.SetRow(subCardGrid, 1);
            numbersGrid.Children.Add(subCardGrid);
            cardNumbers.Child = numbersGrid;
            Grid.SetColumn(cardNumbers, 1);
            row1Grid.Children.Add(cardNumbers);

            Grid.SetRow(row1Grid, 0);
            dash.Children.Add(row1Grid);

            // ROW 2: APPLE LIQUID GLASS HERO BOOST BAR
            bannerOpt = new Border
            {
                Background = ApplePalette.BrushWhite,
                BorderBrush = ApplePalette.BrushWhite,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(16),
                Height = 58,
                Margin = new Thickness(0, 0, 0, 10),
                Cursor = Cursors.Hand
            };
            bannerOpt.MouseEnter += delegate { bannerOpt.Opacity = 0.93; };
            bannerOpt.MouseLeave += delegate { bannerOpt.Opacity = 1.0; };
            bannerOpt.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e) {
                e.Handled = true;
                ExecuteFullBoost(false);
            };

            Grid bannerGrid = new Grid { Margin = new Thickness(18, 0, 18, 0) };
            bannerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(40) });
            bannerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            bannerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(36) });

            Border boltBadge = new Border { Width = 32, Height = 32, CornerRadius = new CornerRadius(10), Background = ApplePalette.BrushBlack, HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Center };
            boltBadge.Child = CreateLucideIcon("M13 2L3 14h9l-1 8 10-12h-9l1-8z", ApplePalette.White, 16, 2.2);
            Grid.SetColumn(boltBadge, 0);
            bannerGrid.Children.Add(boltBadge);

            StackPanel bannerTexts = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            tbBannerTitle = new TextBlock { Text = "Otimizar Agora", FontSize = 15.5, FontWeight = FontWeights.SemiBold, Foreground = ApplePalette.BrushBlack };
            tbBannerSub = new TextBlock { Text = "Libera memória RAM, limpa cache DNS, encerra apps pesados e ativa energia máxima", FontSize = 11, Foreground = ApplePalette.BrushGraphite };
            bannerTexts.Children.Add(tbBannerTitle);
            bannerTexts.Children.Add(tbBannerSub);
            Grid.SetColumn(bannerTexts, 1);
            bannerGrid.Children.Add(bannerTexts);

            Border arrowCircle = new Border { Width = 30, Height = 30, CornerRadius = new CornerRadius(15), Background = new SolidColorBrush(Color.FromArgb(24, 0, 0, 0)), HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Center };
            arrowCircle.Child = CreateLucideIcon("M9 18l6-6-6-6", ApplePalette.Black, 13, 2.4);
            Grid.SetColumn(arrowCircle, 2);
            bannerGrid.Children.Add(arrowCircle);

            bannerOpt.Child = bannerGrid;
            Grid.SetRow(bannerOpt, 1);
            dash.Children.Add(bannerOpt);

            // ROW 3: DEEP CLEAN & TOP PROCESSES
            Grid row3Grid = new Grid { Margin = new Thickness(0, 0, 0, 10) };
            row3Grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            row3Grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            Border cardClean = CreateModernCard(false);
            cardClean.Margin = new Thickness(0, 0, 6, 0);

            Grid cleanGrid = new Grid { Margin = new Thickness(16, 12, 16, 12) };
            cleanGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(20) });
            cleanGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(22) });
            cleanGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

            cleanGrid.Children.Add(new TextBlock { Text = "Armazenamento & Caches", FontWeight = FontWeights.SemiBold, FontSize = 12.5, Foreground = ApplePalette.BrushWhite });
            TextBlock tbCleanDesc = new TextBlock { Text = "Temporários, shaders AMD/NVIDIA/DirectX e resíduos órfãos.", FontSize = 10.5, Foreground = ApplePalette.BrushGray };
            Grid.SetRow(tbCleanDesc, 1);
            cleanGrid.Children.Add(tbCleanDesc);

            Grid cleanLower = new Grid { VerticalAlignment = VerticalAlignment.Bottom };
            cleanLower.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            cleanLower.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            StackPanel cleanStat = new StackPanel();
            txtCleanSize = new TextBlock { Text = "Analisando...", FontSize = 24, FontWeight = FontWeights.Light, Foreground = ApplePalette.BrushWhite };
            cleanStat.Children.Add(txtCleanSize);
            cleanStat.Children.Add(new TextBlock { Text = "recuperáveis agora", FontSize = 10.5, Foreground = ApplePalette.BrushGray });
            Grid.SetColumn(cleanStat, 0);
            cleanLower.Children.Add(cleanStat);

            btnCleanFiles = CreateGlassButton("Limpar ›", 32, delegate { SwitchView(4); }, true);
            btnCleanFiles.VerticalAlignment = VerticalAlignment.Bottom;
            Grid.SetColumn(btnCleanFiles, 1);
            cleanLower.Children.Add(btnCleanFiles);

            Grid.SetRow(cleanLower, 2);
            cleanGrid.Children.Add(cleanLower);
            cardClean.Child = cleanGrid;
            Grid.SetColumn(cardClean, 0);
            row3Grid.Children.Add(cardClean);

            // Top Real Processes
            Border cardProcs = CreateModernCard(false);
            cardProcs.Margin = new Thickness(6, 0, 0, 0);

            Grid procGrid = new Grid { Margin = new Thickness(16, 12, 16, 12) };
            procGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(22) });
            procGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            procGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(18) });

            procGrid.Children.Add(new TextBlock { Text = "Maior Consumo de Memória", FontWeight = FontWeights.SemiBold, FontSize = 12.5, Foreground = ApplePalette.BrushWhite });
            panelProcessesDash = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            Grid.SetRow(panelProcessesDash, 1);
            procGrid.Children.Add(panelProcessesDash);

            TextBlock linkProcs = new TextBlock { Text = "Gerenciar Processos ›", Foreground = ApplePalette.BrushSilver, FontSize = 10.5, FontWeight = FontWeights.Medium, HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Bottom, Cursor = Cursors.Hand };
            linkProcs.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e) { e.Handled = true; SwitchView(6); };
            Grid.SetRow(linkProcs, 2);
            procGrid.Children.Add(linkProcs);

            cardProcs.Child = procGrid;
            Grid.SetColumn(cardProcs, 1);
            row3Grid.Children.Add(cardProcs);

            Grid.SetRow(row3Grid, 2);
            dash.Children.Add(row3Grid);

            // ROW 4: MONOCHROME WAVE CHART & INSIGHTS
            Grid row4Grid = new Grid();
            row4Grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            row4Grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            Border cardGraph = CreateModernCard(false);
            cardGraph.Margin = new Thickness(0, 0, 6, 0);

            Grid histGrid = new Grid { Margin = new Thickness(16, 12, 16, 12) };
            histGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(24) });
            histGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

            Grid histHeader = new Grid();
            histHeader.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            histHeader.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            histHeader.Children.Add(new TextBlock { Text = "Atividade CPU & RAM", FontWeight = FontWeights.SemiBold, FontSize = 12.5, Foreground = ApplePalette.BrushWhite, VerticalAlignment = VerticalAlignment.Center });

            StackPanel legendStack = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            legendStack.Children.Add(new Ellipse { Width = 6, Height = 6, Fill = ApplePalette.BrushWhite, Margin = new Thickness(0, 0, 5, 0) });
            legendStack.Children.Add(new TextBlock { Text = "CPU", Foreground = ApplePalette.BrushSilver, FontSize = 10, Margin = new Thickness(0, 0, 10, 0) });
            legendStack.Children.Add(new Ellipse { Width = 6, Height = 6, Fill = ApplePalette.BrushGray, Margin = new Thickness(0, 0, 5, 0) });
            legendStack.Children.Add(new TextBlock { Text = "RAM", Foreground = ApplePalette.BrushGray, FontSize = 10, Margin = new Thickness(0, 0, 10, 0) });

            Border pillTime = new Border { Background = ApplePalette.GlassSurface(85, 50), BorderBrush = ApplePalette.GlassSpecularBorder(false), BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(8), Padding = new Thickness(8, 2, 8, 2), Cursor = Cursors.Hand };
            txtTimePill = new TextBlock { Text = "Ao Vivo", FontSize = 9.5, Foreground = ApplePalette.BrushSilver };
            pillTime.Child = txtTimePill;
            pillTime.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e) {
                e.Handled = true;
                timeRangeMode = (timeRangeMode + 1) % 2;
                txtTimePill.Text = timeRangeMode == 0 ? "Ao Vivo" : "Recente";
                RedrawHistoryChart();
            };
            legendStack.Children.Add(pillTime);
            Grid.SetColumn(legendStack, 1);
            histHeader.Children.Add(legendStack);

            Grid.SetRow(histHeader, 0);
            histGrid.Children.Add(histHeader);

            canvasHistory = new Canvas { ClipToBounds = true, Margin = new Thickness(0, 8, 0, 0) };
            pathHistoryRamArea = new System.Windows.Shapes.Path { Fill = new LinearGradientBrush(Color.FromArgb(45, 140, 140, 140), Color.FromArgb(0, 140, 140, 140), 90.0) };
            pathHistoryCpuArea = new System.Windows.Shapes.Path { Fill = new LinearGradientBrush(Color.FromArgb(55, 242, 242, 242), Color.FromArgb(0, 242, 242, 242), 90.0) };
            pathHistoryRamLine = new System.Windows.Shapes.Path { Stroke = ApplePalette.BrushGray, StrokeThickness = 1.6 };
            pathHistoryCpuLine = new System.Windows.Shapes.Path { Stroke = ApplePalette.BrushWhite, StrokeThickness = 2.0 };

            canvasHistory.Children.Add(pathHistoryRamArea);
            canvasHistory.Children.Add(pathHistoryRamLine);
            canvasHistory.Children.Add(pathHistoryCpuArea);
            canvasHistory.Children.Add(pathHistoryCpuLine);
            canvasHistory.SizeChanged += delegate { RedrawHistoryChart(); };

            Grid.SetRow(canvasHistory, 1);
            histGrid.Children.Add(canvasHistory);
            cardGraph.Child = histGrid;
            Grid.SetColumn(cardGraph, 0);
            row4Grid.Children.Add(cardGraph);

            // Smart Insights Card
            Border cardTips = CreateModernCard(false);
            cardTips.Margin = new Thickness(6, 0, 0, 0);

            Grid tipGrid = new Grid { Margin = new Thickness(16, 12, 16, 12) };
            tipGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(22) });
            tipGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            tipGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(20) });

            tipGrid.Children.Add(new TextBlock { Text = "Recomendações do Setup", FontWeight = FontWeights.SemiBold, FontSize = 12.5, Foreground = ApplePalette.BrushWhite });

            Border tipBox = new Border
            {
                Background = new SolidColorBrush(Color.FromArgb(55, 0, 0, 0)),
                BorderBrush = new SolidColorBrush(Color.FromArgb(45, 191, 191, 191)),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(12),
                Padding = new Thickness(13, 10, 13, 10),
                VerticalAlignment = VerticalAlignment.Center
            };
            txtTipMsg = new TextBlock { Text = tipsList[0], Foreground = ApplePalette.BrushSilver, FontSize = 11.5, TextWrapping = TextWrapping.Wrap };
            tipBox.Child = txtTipMsg;
            Grid.SetRow(tipBox, 1);
            tipGrid.Children.Add(tipBox);

            Grid tipFoot = new Grid();
            tipFoot.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            tipFoot.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            TextBlock linkCs2 = new TextBlock { Text = "Configurar CS2 ›", Foreground = ApplePalette.BrushWhite, FontSize = 10.5, FontWeight = FontWeights.Medium, VerticalAlignment = VerticalAlignment.Bottom, Cursor = Cursors.Hand };
            linkCs2.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e) { e.Handled = true; SwitchView(3); };
            Grid.SetColumn(linkCs2, 0);
            tipFoot.Children.Add(linkCs2);

            TextBlock linkTips = new TextBlock { Text = "Próxima dica ›", Foreground = ApplePalette.BrushGray, FontSize = 10.5, FontWeight = FontWeights.Medium, HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Bottom, Cursor = Cursors.Hand };
            linkTips.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e) {
                e.Handled = true;
                tipIndex = (tipIndex + 1) % tipsList.Length;
                txtTipMsg.Text = tipsList[tipIndex];
            };
            Grid.SetColumn(linkTips, 1);
            tipFoot.Children.Add(linkTips);

            Grid.SetRow(tipFoot, 2);
            tipGrid.Children.Add(tipFoot);
            cardTips.Child = tipGrid;
            Grid.SetColumn(cardTips, 1);
            row4Grid.Children.Add(cardTips);

            Grid.SetRow(row4Grid, 3);
            dash.Children.Add(row4Grid);

            viewPanels.Add(dash);
            return dash;
        }

        // ================= APPLE LIQUID GLASS UI HELPERS =================
        private static System.Windows.Shapes.Path CreateLucideIcon(string pathData, Color color, double size, double strokeWidth = 1.9)
        {
            return new System.Windows.Shapes.Path
            {
                Data = Geometry.Parse(pathData),
                Stroke = new SolidColorBrush(color),
                StrokeThickness = strokeWidth,
                StrokeStartLineCap = PenLineCap.Round,
                StrokeEndLineCap = PenLineCap.Round,
                StrokeLineJoin = PenLineJoin.Round,
                Width = size,
                Height = size,
                Stretch = Stretch.Uniform,
                VerticalAlignment = VerticalAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Center
            };
        }

        private Border CreateModernCard(bool elevated)
        {
            return new Border
            {
                Background = elevated ? ApplePalette.GlassSurfaceLight() : ApplePalette.GlassSurface(86, 52),
                BorderBrush = ApplePalette.GlassSpecularBorder(elevated),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(16)
            };
        }

        private Border CreateGlassRowBorder()
        {
            return new Border
            {
                Background = new SolidColorBrush(Color.FromArgb(62, 64, 64, 64)),
                BorderBrush = new SolidColorBrush(Color.FromArgb(42, 191, 191, 191)),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(12),
                Padding = new Thickness(14, 10, 14, 10),
                Margin = new Thickness(0, 3, 6, 4)
            };
        }

        private Button CreateWinButton(string txt, RoutedEventHandler handler)
        {
            Button btn = new Button
            {
                Content = txt,
                Width = 26,
                Height = 22,
                Background = Brushes.Transparent,
                Foreground = ApplePalette.BrushSilver,
                BorderThickness = new Thickness(0),
                FontWeight = FontWeights.Medium,
                FontSize = 10.5,
                Cursor = Cursors.Hand,
                Margin = new Thickness(1, 0, 1, 0)
            };

            ControlTemplate tpl = new ControlTemplate(typeof(Button));
            FrameworkElementFactory bd = new FrameworkElementFactory(typeof(Border));
            bd.Name = "bd";
            bd.SetValue(Border.CornerRadiusProperty, new CornerRadius(9));
            bd.SetValue(Border.BackgroundProperty, Brushes.Transparent);
            FrameworkElementFactory cp = new FrameworkElementFactory(typeof(ContentPresenter));
            cp.SetValue(ContentPresenter.HorizontalAlignmentProperty, HorizontalAlignment.Center);
            cp.SetValue(ContentPresenter.VerticalAlignmentProperty, VerticalAlignment.Center);
            bd.AppendChild(cp);
            tpl.VisualTree = bd;

            Trigger over = new Trigger { Property = Button.IsMouseOverProperty, Value = true };
            over.Setters.Add(new Setter(Border.BackgroundProperty, new SolidColorBrush(Color.FromArgb(55, 242, 242, 242)), "bd"));
            over.Setters.Add(new Setter(Button.ForegroundProperty, ApplePalette.BrushWhite));
            tpl.Triggers.Add(over);

            btn.Template = tpl;
            btn.Click += handler;
            return btn;
        }

        // Apple Primary Pill Button (#F2F2F2 solid crisp pill, #000000 text)
        private Button CreatePrimaryAppleButton(string text, int height, RoutedEventHandler handler)
        {
            Button btn = new Button
            {
                Content = text,
                Height = height,
                Foreground = ApplePalette.BrushBlack,
                FontWeight = FontWeights.SemiBold,
                FontSize = 11.5,
                Cursor = Cursors.Hand,
                BorderThickness = new Thickness(0),
                Background = Brushes.Transparent
            };

            ControlTemplate template = new ControlTemplate(typeof(Button));
            FrameworkElementFactory border = new FrameworkElementFactory(typeof(Border));
            border.Name = "border";
            border.SetValue(Border.CornerRadiusProperty, new CornerRadius(height / 2.0));
            border.SetValue(Border.BackgroundProperty, ApplePalette.BrushWhite);
            border.SetValue(Border.PaddingProperty, new Thickness(16, 0, 16, 0));

            FrameworkElementFactory content = new FrameworkElementFactory(typeof(ContentPresenter));
            content.SetValue(ContentPresenter.HorizontalAlignmentProperty, HorizontalAlignment.Center);
            content.SetValue(ContentPresenter.VerticalAlignmentProperty, VerticalAlignment.Center);
            border.AppendChild(content);
            template.VisualTree = border;

            Trigger triggerOver = new Trigger { Property = Button.IsMouseOverProperty, Value = true };
            triggerOver.Setters.Add(new Setter(Border.BackgroundProperty, ApplePalette.BrushSilver, "border"));
            template.Triggers.Add(triggerOver);

            Trigger triggerPress = new Trigger { Property = Button.IsPressedProperty, Value = true };
            triggerPress.Setters.Add(new Setter(Border.OpacityProperty, 0.80, "border"));
            template.Triggers.Add(triggerPress);

            btn.Template = template;
            if (handler != null) btn.Click += handler;
            return btn;
        }

        // Apple Secondary Liquid Glass Pill Button
        private Button CreateGlassButton(string text, int height, RoutedEventHandler handler, bool emphasized)
        {
            Button btn = new Button
            {
                Content = text,
                Height = height,
                Foreground = ApplePalette.BrushWhite,
                FontWeight = emphasized ? FontWeights.SemiBold : FontWeights.Medium,
                FontSize = 11.0,
                Cursor = Cursors.Hand,
                BorderThickness = new Thickness(0),
                Background = Brushes.Transparent
            };

            ControlTemplate template = new ControlTemplate(typeof(Button));
            FrameworkElementFactory border = new FrameworkElementFactory(typeof(Border));
            border.Name = "border";
            border.SetValue(Border.CornerRadiusProperty, new CornerRadius(height / 2.0));
            border.SetValue(Border.BackgroundProperty, emphasized ? ApplePalette.GlassSurface(130, 88) : ApplePalette.GlassSurface(86, 54));
            border.SetValue(Border.BorderBrushProperty, ApplePalette.GlassSpecularBorder(emphasized));
            border.SetValue(Border.BorderThicknessProperty, new Thickness(1));
            border.SetValue(Border.PaddingProperty, new Thickness(14, 0, 14, 0));

            FrameworkElementFactory content = new FrameworkElementFactory(typeof(ContentPresenter));
            content.SetValue(ContentPresenter.HorizontalAlignmentProperty, HorizontalAlignment.Center);
            content.SetValue(ContentPresenter.VerticalAlignmentProperty, VerticalAlignment.Center);
            border.AppendChild(content);
            template.VisualTree = border;

            Trigger triggerOver = new Trigger { Property = Button.IsMouseOverProperty, Value = true };
            triggerOver.Setters.Add(new Setter(Border.BackgroundProperty, new SolidColorBrush(Color.FromArgb(65, 242, 242, 242)), "border"));
            template.Triggers.Add(triggerOver);

            Trigger triggerPress = new Trigger { Property = Button.IsPressedProperty, Value = true };
            triggerPress.Setters.Add(new Setter(Border.OpacityProperty, 0.78, "border"));
            template.Triggers.Add(triggerPress);

            btn.Template = template;
            if (handler != null) btn.Click += handler;
            return btn;
        }

        private Border CreateMetricSubCard(string title, string iconPath, out TextBlock txtVal, string defaultVal, out System.Windows.Shapes.Path sparkline, Color sparkColor)
        {
            Border b = new Border
            {
                Background = new SolidColorBrush(Color.FromArgb(65, 0, 0, 0)),
                BorderBrush = new SolidColorBrush(Color.FromArgb(40, 191, 191, 191)),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(12),
                Padding = new Thickness(11, 8, 11, 8)
            };

            Grid g = new Grid();
            g.RowDefinitions.Add(new RowDefinition { Height = new GridLength(18) });
            g.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

            StackPanel head = new StackPanel { Orientation = Orientation.Horizontal };
            System.Windows.Shapes.Path ico = CreateLucideIcon(iconPath, ApplePalette.Gray, 12, 1.8);
            ico.Margin = new Thickness(0, 0, 6, 0);
            head.Children.Add(ico);
            head.Children.Add(new TextBlock { Text = title, FontSize = 10.5, Foreground = ApplePalette.BrushGray });
            Grid.SetRow(head, 0);
            g.Children.Add(head);

            Grid valGrid = new Grid();
            valGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(74) });
            valGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            txtVal = new TextBlock { Text = defaultVal, FontSize = 20, FontWeight = FontWeights.Light, Foreground = ApplePalette.BrushWhite, VerticalAlignment = VerticalAlignment.Center };
            Grid.SetColumn(txtVal, 0);
            valGrid.Children.Add(txtVal);

            Canvas sparkCanvas = new Canvas { Height = 20, VerticalAlignment = VerticalAlignment.Center };
            sparkline = new System.Windows.Shapes.Path { Stroke = new SolidColorBrush(sparkColor), StrokeThickness = 1.8, StrokeStartLineCap = PenLineCap.Round, StrokeEndLineCap = PenLineCap.Round };
            sparkCanvas.Children.Add(sparkline);
            Grid.SetColumn(sparkCanvas, 1);
            valGrid.Children.Add(sparkCanvas);

            Grid.SetRow(valGrid, 1);
            g.Children.Add(valGrid);
            b.Child = g;
            return b;
        }

        private static Point PolarToCartesian(double cx, double cy, double r, double angleDegrees)
        {
            double rad = (angleDegrees - 90.0) * Math.PI / 180.0;
            return new Point(cx + r * Math.Cos(rad), cy + r * Math.Sin(rad));
        }

        private static Geometry CreateArcGeometry(double cx, double cy, double r, double startAngle, double endAngle)
        {
            Point start = PolarToCartesian(cx, cy, r, startAngle);
            Point end = PolarToCartesian(cx, cy, r, endAngle);
            double diff = endAngle - startAngle;
            bool isLarge = diff > 180.0;

            PathGeometry geom = new PathGeometry();
            PathFigure fig = new PathFigure { StartPoint = start };
            fig.Segments.Add(new ArcSegment(end, new Size(r, r), 0, isLarge, SweepDirection.Clockwise, true));
            geom.Figures.Add(fig);
            return geom;
        }

        private void InitTimer()
        {
            timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(2.0) };
            timer.Tick += delegate { UpdateMetrics(); };
            timer.Start();
        }

        private void UpdateMetrics()
        {
            try
            {
                MEMORYSTATUSEX mem = new MEMORYSTATUSEX();
                int ramPercent = 36;
                if (GlobalMemoryStatusEx(mem)) ramPercent = (int)mem.dwMemoryLoad;
                txtRamVal.Text = string.Format("{0}%", ramPercent);

                long idle, kernel, user;
                int cpuPercent = 12;
                if (GetSystemTimes(out idle, out kernel, out user))
                {
                    if (prevIdle != 0)
                    {
                        long usr = user - prevUser;
                        long ker = kernel - prevKernel;
                        long idl = idle - prevIdle;
                        long sys = usr + ker;
                        if (sys > 0)
                        {
                            double cpuVal = (double)(sys - idl) * 100.0 / (double)sys;
                            cpuPercent = Math.Max(1, Math.Min(99, (int)cpuVal));
                        }
                    }
                    prevIdle = idle;
                    prevKernel = kernel;
                    prevUser = user;
                }
                txtCpuVal.Text = string.Format("{0}%", cpuPercent);

                int diskPercent = 60;
                try
                {
                    DriveInfo cDrive = new DriveInfo("C");
                    if (cDrive.IsReady && cDrive.TotalSize > 0)
                        diskPercent = (int)(((double)(cDrive.TotalSize - cDrive.AvailableFreeSpace) / (double)cDrive.TotalSize) * 100.0);
                }
                catch { }
                txtDiskVal.Text = string.Format("{0}%", diskPercent);

                Process[] allProcs = Process.GetProcesses();
                int procCount = allProcs.Length;
                txtTempVal.Text = procCount.ToString();

                int healthScore = Math.Max(65, Math.Min(99, 100 - (cpuPercent / 3) - (ramPercent / 4)));
                txtScorePercent.Text = string.Format("{0}%", healthScore);
                txtScoreStatus.Text = healthScore >= 88 ? "Excelente" : (healthScore >= 75 ? "Estável" : "Carga Elevada");
                double sweep = 135.0 + (270.0 * (healthScore / 100.0));
                arcProgress.Data = CreateArcGeometry(83, 83, 66, 135, sweep);

                UpdateSparkline(sparkCpu, cpuPercent, 20, 70);
                UpdateSparkline(sparkRam, ramPercent, 20, 70);
                UpdateSparkline(sparkDisk, diskPercent, 20, 70);
                UpdateSparkline(sparkTemp, Math.Min(100, procCount / 2.5), 20, 70);

                cpuHistory.RemoveAt(0);
                cpuHistory.Add(cpuPercent);
                ramHistory.RemoveAt(0);
                ramHistory.Add(ramPercent);

                RedrawHistoryChart();
                if (currentViewIndex == 0) RefreshProcessesDash(allProcs);
            }
            catch { }
        }

        private void UpdateSparkline(System.Windows.Shapes.Path path, double currentVal, double h, double w)
        {
            PathGeometry geom = new PathGeometry();
            PathFigure fig = new PathFigure();
            double[] pts = new double[] { currentVal * 0.88, currentVal * 1.12, currentVal * 0.92, currentVal * 1.18, currentVal * 0.96, currentVal };
            double step = w / 5.0;
            fig.StartPoint = new Point(0, h - (Math.Min(100, Math.Max(5, pts[0])) / 100.0 * (h - 4)));
            for (int i = 1; i < pts.Length; i++)
            {
                fig.Segments.Add(new LineSegment(new Point(i * step, h - (Math.Min(100, Math.Max(5, pts[i])) / 100.0 * (h - 4))), true));
            }
            geom.Figures.Add(fig);
            path.Data = geom;
        }

        private void RedrawHistoryChart()
        {
            if (canvasHistory == null || canvasHistory.ActualWidth < 10 || canvasHistory.ActualHeight < 10) return;
            double w = canvasHistory.ActualWidth;
            double h = canvasHistory.ActualHeight;
            pathHistoryCpuLine.Data = CreateSmoothWave(cpuHistory, w, h, false);
            pathHistoryCpuArea.Data = CreateSmoothWave(cpuHistory, w, h, true);
            pathHistoryRamLine.Data = CreateSmoothWave(ramHistory, w, h, false);
            pathHistoryRamArea.Data = CreateSmoothWave(ramHistory, w, h, true);
        }

        private Geometry CreateSmoothWave(List<double> values, double w, double h, bool isArea)
        {
            PathGeometry geom = new PathGeometry();
            PathFigure fig = new PathFigure();
            int n = values.Count;
            double step = w / (n - 1);
            double firstY = h - (values[0] / 100.0 * (h - 8));

            if (isArea)
            {
                fig.StartPoint = new Point(0, h);
                fig.Segments.Add(new LineSegment(new Point(0, firstY), true));
            }
            else
            {
                fig.StartPoint = new Point(0, firstY);
            }

            for (int i = 1; i < n; i++)
            {
                double x = i * step;
                double y = h - (values[i] / 100.0 * (h - 8));
                fig.Segments.Add(new LineSegment(new Point(x, y), true));
            }

            if (isArea)
            {
                fig.Segments.Add(new LineSegment(new Point(w, h), true));
                fig.IsClosed = true;
            }
            geom.Figures.Add(fig);
            return geom;
        }

        private void RefreshProcessesDash(Process[] allProcs)
        {
            if (panelProcessesDash == null) return;
            panelProcessesDash.Children.Clear();

            Dictionary<string, long> memByName = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);
            foreach (Process p in allProcs)
            {
                try
                {
                    if (p.WorkingSet64 < 20 * 1024 * 1024) continue;
                    string n = p.ProcessName;
                    if (n.Equals("Memory Compression", StringComparison.OrdinalIgnoreCase) || n.Equals("Idle", StringComparison.OrdinalIgnoreCase)) continue;
                    if (!memByName.ContainsKey(n)) memByName[n] = 0;
                    memByName[n] += p.WorkingSet64;
                }
                catch { }
            }

            List<KeyValuePair<string, long>> sorted = new List<KeyValuePair<string, long>>(memByName);
            sorted.Sort(delegate(KeyValuePair<string, long> a, KeyValuePair<string, long> b) {
                return b.Value.CompareTo(a.Value);
            });

            Color[] palette = new Color[] { ApplePalette.White, ApplePalette.Silver, ApplePalette.Gray };
            for (int i = 0; i < Math.Min(3, sorted.Count); i++)
            {
                long mb = sorted[i].Value / (1024 * 1024);
                panelProcessesDash.Children.Add(CreateProcessRow(sorted[i].Key, mb, palette[i]));
            }
        }

        private Grid CreateProcessRow(string name, long mb, Color barColor)
        {
            Grid g = new Grid { Margin = new Thickness(0, 4, 0, 4) };
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(14) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(120) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(66) });

            Ellipse dot = new Ellipse { Width = 6, Height = 6, Fill = new SolidColorBrush(barColor), VerticalAlignment = VerticalAlignment.Center };
            Grid.SetColumn(dot, 0);
            g.Children.Add(dot);

            TextBlock tbName = new TextBlock { Text = name, Foreground = ApplePalette.BrushWhite, FontSize = 11, FontWeight = FontWeights.Medium, VerticalAlignment = VerticalAlignment.Center, TextTrimming = TextTrimming.CharacterEllipsis };
            Grid.SetColumn(tbName, 1);
            g.Children.Add(tbName);

            ProgressBar bar = new ProgressBar { Height = 5, Maximum = 1500, Value = Math.Min(1500, mb), Background = new SolidColorBrush(Color.FromArgb(110, 64, 64, 64)), Foreground = new SolidColorBrush(barColor), BorderThickness = new Thickness(0), VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(6, 0, 10, 0) };
            Grid.SetColumn(bar, 2);
            g.Children.Add(bar);

            TextBlock tbVal = new TextBlock { Text = string.Format("{0} MB", mb), Foreground = ApplePalette.BrushSilver, FontSize = 10.5, HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Center };
            Grid.SetColumn(tbVal, 3);
            g.Children.Add(tbVal);

            return g;
        }

        private void ExecuteFullBoost(bool startCs2)
        {
            txtTopStatus.Text = "Otimizando...";
            dotTopStatus.Fill = ApplePalette.BrushGray;
            tbBannerTitle.Text = "Otimizando Sistema...";
            tbBannerSub.Text = "Liberando RAM, renovando DNS e priorizando hardware...";

            ThreadPool.QueueUserWorkItem(delegate {
                if (appSettings.KillBloatOnBoost)
                {
                    string[] targets = new string[] { "EpicGamesLauncher", "UnrealCEFSubProcess", "EADesktop", "EALocalHostSvc", "DubbingAI", "OneDrive" };
                    foreach (string t in targets)
                    {
                        try
                        {
                            Process[] ps = Process.GetProcessesByName(t);
                            foreach (Process p in ps) try { p.Kill(); } catch { }
                        }
                        catch { }
                    }
                }

                if (appSettings.ClearRamOnBoost)
                {
                    try
                    {
                        Process[] allProcs = Process.GetProcesses();
                        foreach (Process p in allProcs) try { SystemEngine.EmptyWorkingSet(p.Handle); } catch { }
                        GC.Collect();
                        GC.WaitForPendingFinalizers();
                    }
                    catch { }
                }

                if (appSettings.FlushDnsOnBoost)
                {
                    SystemEngine.RunCommandSilent("ipconfig", "/flushdns", 2000);
                }

                if (appSettings.ForceHighPerfPowerPlan)
                {
                    SystemEngine.ActivateBestPowerPlan();
                    if (hwProfile == null || !hwProfile.IsHybridIntelCpu)
                        SystemEngine.SetCoreParkingDisabled(true);
                }

                if (startCs2)
                {
                    try { Process.Start("steam://rungameid/730"); } catch { }
                    if (appSettings.AutoBoostCs2Priority)
                    {
                        for (int i = 0; i < 20; i++)
                        {
                            Thread.Sleep(2000);
                            Process[] csPs = Process.GetProcessesByName("cs2");
                            if (csPs.Length > 0)
                            {
                                foreach (Process p in csPs) try { p.PriorityClass = ProcessPriorityClass.AboveNormal; } catch { }
                                break;
                            }
                        }
                    }
                }

                Dispatcher.Invoke((Action)delegate {
                    txtTopStatus.Text = SystemEngine.IsAdministrator() ? "Sistema Otimizado • Admin" : "Sistema Otimizado";
                    dotTopStatus.Fill = ApplePalette.BrushWhite;
                    txtFooterTime.Text = string.Format("Última otimização às {0}", DateTime.Now.ToString("HH:mm"));
                    tbBannerTitle.Text = "Sistema Otimizado";
                    tbBannerSub.Text = "Memória liberada, DNS renovado e hardware em alto desempenho.";

                    ShowToast(startCs2 ? "CS2 Iniciado" : "Otimização Concluída",
                        startCs2 ? "Prioridade aplicada e plano de energia ativo." : "RAM liberada, DNS renovado e CPU priorizada.", true);

                    UpdateMetrics();

                    DispatcherTimer resetBanner = new DispatcherTimer { Interval = TimeSpan.FromSeconds(3.5) };
                    resetBanner.Tick += delegate {
                        tbBannerTitle.Text = "Otimizar Agora";
                        tbBannerSub.Text = "Libera memória RAM, limpa cache DNS, encerra apps pesados e ativa energia máxima";
                        resetBanner.Stop();
                    };
                    resetBanner.Start();
                });
            });
        }

        [STAThread]
        public static void Main()
        {
            Application app = new Application();
            MainWindow win = new MainWindow();
            app.Run(win);
        }
    }
}
