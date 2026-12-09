using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Shapes;
using Microsoft.Win32;

namespace PCBoosterSetup
{
    public class SetupWindow : Window
    {
        private bool isUninstallMode;
        private bool isSilent;
        private string installDir;
        private string exePath;
        private string icoPath;
        private string uninstPath;

        private CheckBox chkDesktop;
        private CheckBox chkStartMenu;
        private CheckBox chkStartup;
        private ProgressBar pbStatus;
        private TextBlock txtStatus;
        private Button btnPrimary;
        private Button btnSecondary;
        private StackPanel panelOptions;
        private bool completed = false;

        public SetupWindow(bool uninstallMode, bool silentMode)
        {
            isUninstallMode = uninstallMode;
            isSilent = silentMode;
            installDir = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "GameBoosterPro");
            exePath = System.IO.Path.Combine(installDir, "GameBoosterPro.exe");
            icoPath = System.IO.Path.Combine(installDir, "app.ico");
            uninstPath = System.IO.Path.Combine(installDir, "Uninstall.exe");

            ApplyStyles();
            BuildUI();
        }

        private void ApplyStyles()
        {
            try
            {
                string xaml = "<ResourceDictionary xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\" xmlns:x=\"http://schemas.microsoft.com/winfx/2006/xaml\">"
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
                    + "          <ContentPresenter Margin=\"10,0,0,0\" VerticalAlignment=\"Center\"/>"
                    + "        </StackPanel>"
                    + "        <ControlTemplate.Triggers>"
                    + "          <Trigger Property=\"IsChecked\" Value=\"true\">"
                    + "            <Setter TargetName=\"track\" Property=\"Background\" Value=\"#F2F2F2\"/>"
                    + "            <Setter TargetName=\"track\" Property=\"BorderBrush\" Value=\"#F2F2F2\"/>"
                    + "            <Setter TargetName=\"knob\" Property=\"Background\" Value=\"#000000\"/>"
                    + "            <Setter TargetName=\"knob\" Property=\"HorizontalAlignment\" Value=\"Right\"/>"
                    + "          </Trigger>"
                    + "        </ControlTemplate.Triggers>"
                    + "      </ControlTemplate>"
                    + "    </Setter.Value>"
                    + "  </Setter>"
                    + "</Style>"
                    + "<Style TargetType=\"ProgressBar\">"
                    + "  <Setter Property=\"Template\">"
                    + "    <Setter.Value>"
                    + "      <ControlTemplate TargetType=\"ProgressBar\">"
                    + "        <Grid>"
                    + "          <Border Name=\"PART_Track\" Background=\"#55404040\" CornerRadius=\"3\"/>"
                    + "          <Border Name=\"PART_Indicator\" Background=\"#F2F2F2\" CornerRadius=\"3\" HorizontalAlignment=\"Left\"/>"
                    + "        </Grid>"
                    + "      </ControlTemplate>"
                    + "    </Setter.Value>"
                    + "  </Setter>"
                    + "</Style>"
                    + "</ResourceDictionary>";
                this.Resources.MergedDictionaries.Add((ResourceDictionary)XamlReader.Parse(xaml));
            }
            catch { }
        }

        private void BuildUI()
        {
            this.Title = isUninstallMode ? "Desinstalar PC Booster Pro" : "Instalar PC Booster Pro 2.0";
            this.Width = 520;
            this.Height = isUninstallMode ? 330 : 410;
            this.WindowStartupLocation = WindowStartupLocation.CenterScreen;
            this.WindowStyle = WindowStyle.None;
            this.AllowsTransparency = true;
            this.ResizeMode = ResizeMode.NoResize;
            this.Background = Brushes.Transparent;
            this.FontFamily = new FontFamily("Segoe UI");

            LinearGradientBrush borderGrad = new LinearGradientBrush(Color.FromArgb(140, 242, 242, 242), Color.FromArgb(75, 140, 140, 140), 45.0);
            Border root = new Border
            {
                Background = new SolidColorBrush(Color.FromArgb(242, 0, 0, 0)),
                BorderBrush = borderGrad,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(22),
                Padding = new Thickness(24, 18, 24, 22)
            };

            root.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e) {
                DependencyObject src = e.OriginalSource as DependencyObject;
                while (src != null)
                {
                    if (src is ButtonBase) return;
                    src = VisualTreeHelper.GetParent(src);
                }
                if (e.ButtonState == MouseButtonState.Pressed)
                {
                    try { this.DragMove(); } catch { }
                }
            };

            Grid g = new Grid();
            g.RowDefinitions.Add(new RowDefinition { Height = new GridLength(36) });
            g.RowDefinitions.Add(new RowDefinition { Height = new GridLength(76) });
            g.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            g.RowDefinitions.Add(new RowDefinition { Height = new GridLength(56) });

            // Top bar
            Grid topBar = new Grid { Background = Brushes.Transparent };
            topBar.Children.Add(new TextBlock
            {
                Text = isUninstallMode ? "DESINSTALADOR OFICIAL" : "INSTALADOR OFICIAL • v2.0.0",
                FontSize = 10,
                FontWeight = FontWeights.SemiBold,
                Foreground = new SolidColorBrush(Color.FromRgb(140, 140, 140)),
                VerticalAlignment = VerticalAlignment.Center
            });
            Button btnClose = CreateGlassBtn("✕", 26, delegate { this.Close(); });
            btnClose.HorizontalAlignment = HorizontalAlignment.Right;
            topBar.Children.Add(btnClose);
            Grid.SetRow(topBar, 0);
            g.Children.Add(topBar);

            // Brand header
            StackPanel headRow = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            Border badge = new Border
            {
                Width = 46,
                Height = 46,
                CornerRadius = new CornerRadius(14),
                Background = new SolidColorBrush(Color.FromRgb(242, 242, 242)),
                Margin = new Thickness(0, 0, 14, 0)
            };
            badge.Child = new System.Windows.Shapes.Path
            {
                Data = Geometry.Parse("M13 2L3 14h9l-1 8 10-12h-9l1-8z"),
                Stroke = Brushes.Black,
                StrokeThickness = 2.2,
                Width = 22,
                Height = 22,
                Stretch = Stretch.Uniform
            };

            StackPanel titles = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            titles.Children.Add(new TextBlock
            {
                Text = isUninstallMode ? "Desinstalar PC Booster Pro" : "PC Booster Pro 2.0",
                FontSize = 20,
                FontWeight = FontWeights.SemiBold,
                Foreground = new SolidColorBrush(Color.FromRgb(242, 242, 242))
            });
            titles.Children.Add(new TextBlock
            {
                Text = isUninstallMode
                    ? "Remove o aplicativo, atalhos e registro do Painel de Controle."
                    : "Otimizador Universal de Windows, Jogos & Hardware (Liquid Glass)",
                FontSize = 11.5,
                Foreground = new SolidColorBrush(Color.FromRgb(191, 191, 191)),
                Margin = new Thickness(0, 2, 0, 0)
            });
            headRow.Children.Add(badge);
            headRow.Children.Add(titles);
            Grid.SetRow(headRow, 1);
            g.Children.Add(headRow);

            // Body Glass Card
            Border bodyCard = new Border
            {
                Background = new SolidColorBrush(Color.FromArgb(75, 64, 64, 64)),
                BorderBrush = new SolidColorBrush(Color.FromArgb(55, 191, 191, 191)),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(16),
                Padding = new Thickness(16, 14, 16, 14),
                Margin = new Thickness(0, 8, 0, 12)
            };

            StackPanel bodyStack = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            panelOptions = new StackPanel();

            if (isUninstallMode)
            {
                panelOptions.Children.Add(new TextBlock
                {
                    Text = "Tem certeza que deseja desinstalar o PC Booster Pro?",
                    FontSize = 13,
                    FontWeight = FontWeights.SemiBold,
                    Foreground = new SolidColorBrush(Color.FromRgb(242, 242, 242))
                });
                panelOptions.Children.Add(new TextBlock
                {
                    Text = "Os atalhos da Área de Trabalho e Menu Iniciar, inicialização automática e a entrada em Programas e Recursos serão removidos.",
                    FontSize = 11,
                    Foreground = new SolidColorBrush(Color.FromRgb(191, 191, 191)),
                    TextWrapping = TextWrapping.Wrap,
                    Margin = new Thickness(0, 6, 0, 4)
                });
            }
            else
            {
                chkDesktop = new CheckBox { Content = "Criar atalho na Área de Trabalho", IsChecked = true, FontSize = 12, Margin = new Thickness(0, 4, 0, 6) };
                chkStartMenu = new CheckBox { Content = "Criar atalho no Menu Iniciar", IsChecked = true, FontSize = 12, Margin = new Thickness(0, 4, 0, 6) };
                chkStartup = new CheckBox { Content = "Iniciar automaticamente com o Windows", IsChecked = false, FontSize = 12, Margin = new Thickness(0, 4, 0, 8) };
                panelOptions.Children.Add(chkDesktop);
                panelOptions.Children.Add(chkStartMenu);
                panelOptions.Children.Add(chkStartup);
                panelOptions.Children.Add(new TextBlock
                {
                    Text = "Pasta: " + installDir + "  •  Registrado no Painel de Controle",
                    FontSize = 10,
                    Foreground = new SolidColorBrush(Color.FromRgb(140, 140, 140)),
                    TextTrimming = TextTrimming.CharacterEllipsis,
                    Margin = new Thickness(0, 6, 0, 0)
                });
            }

            bodyStack.Children.Add(panelOptions);

            pbStatus = new ProgressBar { Height = 6, Maximum = 100, Value = 0, Margin = new Thickness(0, 10, 0, 6), Visibility = Visibility.Collapsed };
            txtStatus = new TextBlock { Text = "", FontSize = 11.5, Foreground = new SolidColorBrush(Color.FromRgb(242, 242, 242)), TextWrapping = TextWrapping.Wrap, Visibility = Visibility.Collapsed };
            bodyStack.Children.Add(pbStatus);
            bodyStack.Children.Add(txtStatus);

            bodyCard.Child = bodyStack;
            Grid.SetRow(bodyCard, 2);
            g.Children.Add(bodyCard);

            // Footer buttons
            Grid foot = new Grid { VerticalAlignment = VerticalAlignment.Bottom };
            btnSecondary = CreateGlassBtn("Cancelar", 36, delegate { this.Close(); });
            btnSecondary.HorizontalAlignment = HorizontalAlignment.Left;

            btnPrimary = CreatePrimaryBtn(isUninstallMode ? "Desinstalar Agora" : "Instalar Agora", 36, delegate {
                if (completed)
                {
                    if (!isUninstallMode && File.Exists(exePath))
                    {
                        try { Process.Start(exePath); } catch { }
                    }
                    this.Close();
                    return;
                }
                if (isUninstallMode) RunUninstallAsync();
                else RunInstallAsync();
            });
            btnPrimary.HorizontalAlignment = HorizontalAlignment.Right;

            foot.Children.Add(btnSecondary);
            foot.Children.Add(btnPrimary);
            Grid.SetRow(foot, 3);
            g.Children.Add(foot);

            root.Child = g;
            this.Content = root;
        }

        private Button CreatePrimaryBtn(string text, int h, RoutedEventHandler handler)
        {
            Button btn = new Button
            {
                Content = text,
                Height = h,
                Foreground = Brushes.Black,
                FontWeight = FontWeights.SemiBold,
                FontSize = 12,
                Cursor = Cursors.Hand,
                Background = Brushes.Transparent,
                BorderThickness = new Thickness(0)
            };
            ControlTemplate tpl = new ControlTemplate(typeof(Button));
            FrameworkElementFactory bd = new FrameworkElementFactory(typeof(Border));
            bd.Name = "bd";
            bd.SetValue(Border.CornerRadiusProperty, new CornerRadius(h / 2.0));
            bd.SetValue(Border.BackgroundProperty, new SolidColorBrush(Color.FromRgb(242, 242, 242)));
            bd.SetValue(Border.PaddingProperty, new Thickness(20, 0, 20, 0));
            FrameworkElementFactory cp = new FrameworkElementFactory(typeof(ContentPresenter));
            cp.SetValue(ContentPresenter.HorizontalAlignmentProperty, HorizontalAlignment.Center);
            cp.SetValue(ContentPresenter.VerticalAlignmentProperty, VerticalAlignment.Center);
            bd.AppendChild(cp);
            tpl.VisualTree = bd;
            btn.Template = tpl;
            btn.Click += handler;
            return btn;
        }

        private Button CreateGlassBtn(string text, int h, RoutedEventHandler handler)
        {
            Button btn = new Button
            {
                Content = text,
                Height = h,
                Foreground = new SolidColorBrush(Color.FromRgb(242, 242, 242)),
                FontWeight = FontWeights.Medium,
                FontSize = 11.5,
                Cursor = Cursors.Hand,
                Background = Brushes.Transparent,
                BorderThickness = new Thickness(0)
            };
            ControlTemplate tpl = new ControlTemplate(typeof(Button));
            FrameworkElementFactory bd = new FrameworkElementFactory(typeof(Border));
            bd.SetValue(Border.CornerRadiusProperty, new CornerRadius(h / 2.0));
            bd.SetValue(Border.BackgroundProperty, new SolidColorBrush(Color.FromArgb(80, 64, 64, 64)));
            bd.SetValue(Border.BorderBrushProperty, new SolidColorBrush(Color.FromArgb(80, 191, 191, 191)));
            bd.SetValue(Border.BorderThicknessProperty, new Thickness(1));
            bd.SetValue(Border.PaddingProperty, new Thickness(16, 0, 16, 0));
            FrameworkElementFactory cp = new FrameworkElementFactory(typeof(ContentPresenter));
            cp.SetValue(ContentPresenter.HorizontalAlignmentProperty, HorizontalAlignment.Center);
            cp.SetValue(ContentPresenter.VerticalAlignmentProperty, VerticalAlignment.Center);
            bd.AppendChild(cp);
            tpl.VisualTree = bd;
            btn.Template = tpl;
            btn.Click += handler;
            return btn;
        }

        private void RunInstallAsync()
        {
            bool createDesktop = chkDesktop.IsChecked == true;
            bool createStart = chkStartMenu.IsChecked == true;
            bool runAtStartup = chkStartup.IsChecked == true;

            btnPrimary.IsEnabled = false;
            btnSecondary.IsEnabled = false;
            panelOptions.Visibility = Visibility.Collapsed;
            pbStatus.Visibility = Visibility.Visible;
            txtStatus.Visibility = Visibility.Visible;
            txtStatus.Text = "Preparando instalação...";
            pbStatus.Value = 15;

            ThreadPool.QueueUserWorkItem(delegate {
                try
                {
                    PerformInstall(installDir, exePath, icoPath, uninstPath, createDesktop, createStart, runAtStartup, delegate(int pct, string msg) {
                        Dispatcher.Invoke((Action)delegate {
                            pbStatus.Value = pct;
                            txtStatus.Text = msg;
                        });
                    });

                    Dispatcher.Invoke((Action)delegate {
                        completed = true;
                        pbStatus.Value = 100;
                        txtStatus.Text = "Instalação concluída com sucesso! O PC Booster Pro já aparece no Painel de Controle (Programas e Recursos) e no Menu Iniciar.";
                        btnPrimary.Content = "Abrir PC Booster Pro";
                        btnPrimary.IsEnabled = true;
                        btnSecondary.Content = "Fechar";
                        btnSecondary.IsEnabled = true;
                    });
                }
                catch (Exception ex)
                {
                    Dispatcher.Invoke((Action)delegate {
                        txtStatus.Text = "Erro na instalação: " + ex.Message;
                        btnSecondary.Content = "Fechar";
                        btnSecondary.IsEnabled = true;
                    });
                }
            });
        }

        private void RunUninstallAsync()
        {
            btnPrimary.IsEnabled = false;
            btnSecondary.IsEnabled = false;
            panelOptions.Visibility = Visibility.Collapsed;
            pbStatus.Visibility = Visibility.Visible;
            txtStatus.Visibility = Visibility.Visible;
            txtStatus.Text = "Removendo PC Booster Pro...";
            pbStatus.Value = 30;

            ThreadPool.QueueUserWorkItem(delegate {
                bool keptDevRepo = PerformUninstall(installDir, exePath, uninstPath);
                Dispatcher.Invoke((Action)delegate {
                    completed = true;
                    pbStatus.Value = 100;
                    txtStatus.Text = keptDevRepo
                        ? "PC Booster Pro removido do Painel de Controle, Menu Iniciar e Área de Trabalho (arquivos-fonte .git preservados)."
                        : "PC Booster Pro foi desinstalado completamente do seu computador.";
                    btnPrimary.Content = "Concluir";
                    btnPrimary.IsEnabled = true;
                    btnSecondary.Visibility = Visibility.Collapsed;
                });
            });
        }

        public static void PerformInstall(string installDir, string exePath, string icoPath, string uninstPath, bool createDesktop, bool createStart, bool runAtStartup, Action<int, string> progress)
        {
            if (progress != null) progress(20, "Encerrando instâncias em execução...");
            KillRunningApp();

            if (!Directory.Exists(installDir)) Directory.CreateDirectory(installDir);

            if (progress != null) progress(40, "Extraindo arquivos do aplicativo...");
            Assembly asm = Assembly.GetExecutingAssembly();
            ExtractResourceIfPresent(asm, "GameBoosterPro.exe", exePath);
            ExtractResourceIfPresent(asm, "app.ico", icoPath);

            // Copy self as Uninstall.exe so Control Panel has a native uninstaller
            string selfPath = Process.GetCurrentProcess().MainModule.FileName;
            if (!string.Equals(selfPath, uninstPath, StringComparison.OrdinalIgnoreCase))
            {
                try { File.Copy(selfPath, uninstPath, true); } catch { }
            }

            if (progress != null) progress(65, "Criando atalhos no Windows...");
            string desktopLnk = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "PC Booster Pro.lnk");
            string startLnk = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), @"Microsoft\Windows\Start Menu\Programs\PC Booster Pro.lnk");

            if (createDesktop) CreateShortcut(desktopLnk, exePath, installDir, icoPath, "PC Booster Pro - Otimizador de Windows, Jogos & Hardware");
            if (createStart) CreateShortcut(startLnk, exePath, installDir, icoPath, "PC Booster Pro - Otimizador de Windows, Jogos & Hardware");

            if (progress != null) progress(85, "Registrando no Painel de Controle (Programas e Recursos)...");
            RegisterInControlPanel(installDir, exePath, icoPath, uninstPath);

            // Base Windows Game Mode + optional Startup
            try
            {
                using (RegistryKey gb = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\GameBar"))
                {
                    if (gb != null)
                    {
                        gb.SetValue("AllowAutoGameMode", 1, RegistryValueKind.DWord);
                        gb.SetValue("AutoGameModeEnabled", 1, RegistryValueKind.DWord);
                    }
                }
                using (RegistryKey run = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run", true))
                {
                    if (run != null)
                    {
                        if (runAtStartup) run.SetValue("PCBoosterPro", "\"" + exePath + "\"");
                        else if (run.GetValue("PCBoosterPro") != null) run.DeleteValue("PCBoosterPro", false);
                    }
                }
            }
            catch { }

            if (progress != null) progress(100, "Concluído!");
        }

        public static void RegisterInControlPanel(string installDir, string exePath, string icoPath, string uninstPath)
        {
            long totalBytes = 0;
            try
            {
                if (File.Exists(exePath)) totalBytes += new FileInfo(exePath).Length;
                if (File.Exists(icoPath)) totalBytes += new FileInfo(icoPath).Length;
                if (File.Exists(uninstPath)) totalBytes += new FileInfo(uninstPath).Length;
            }
            catch { }
            int sizeKb = Math.Max(350, (int)(totalBytes / 1024));

            using (RegistryKey rk = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\Windows\CurrentVersion\Uninstall\PCBoosterPro"))
            {
                if (rk != null)
                {
                    rk.SetValue("DisplayName", "PC Booster Pro", RegistryValueKind.String);
                    rk.SetValue("DisplayVersion", "2.0.0", RegistryValueKind.String);
                    rk.SetValue("Publisher", "PC Booster Studio", RegistryValueKind.String);
                    rk.SetValue("DisplayIcon", File.Exists(icoPath) ? icoPath : exePath, RegistryValueKind.String);
                    rk.SetValue("InstallLocation", installDir, RegistryValueKind.String);
                    rk.SetValue("InstallDate", DateTime.Now.ToString("yyyyMMdd"), RegistryValueKind.String);
                    rk.SetValue("EstimatedSize", sizeKb, RegistryValueKind.DWord);
                    rk.SetValue("UninstallString", "\"" + uninstPath + "\" --uninstall", RegistryValueKind.String);
                    rk.SetValue("QuietUninstallString", "\"" + uninstPath + "\" --uninstall --silent", RegistryValueKind.String);
                    rk.SetValue("NoModify", 1, RegistryValueKind.DWord);
                    rk.SetValue("NoRepair", 1, RegistryValueKind.DWord);
                    rk.SetValue("URLInfoAbout", "https://github.com/jhonxtan/PC-Booster-Pro", RegistryValueKind.String);
                }
            }
        }

        public static bool PerformUninstall(string installDir, string exePath, string uninstPath)
        {
            KillRunningApp();

            // Remove shortcuts
            string[] shortcuts = new string[] {
                System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "PC Booster Pro.lnk"),
                System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "PC Booster.lnk"),
                System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "Game Booster Pro.lnk"),
                System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), @"Microsoft\Windows\Start Menu\Programs\PC Booster Pro.lnk")
            };
            foreach (string s in shortcuts) try { if (File.Exists(s)) File.Delete(s); } catch { }

            // Remove Startup & Uninstall Registry keys
            try
            {
                using (RegistryKey run = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run", true))
                {
                    if (run != null && run.GetValue("PCBoosterPro") != null) run.DeleteValue("PCBoosterPro", false);
                }
            }
            catch { }
            try
            {
                using (RegistryKey un = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Uninstall", true))
                {
                    if (un != null) un.DeleteSubKeyTree("PCBoosterPro", false);
                }
            }
            catch { }

            // Protect developer repo if .git exists; otherwise schedule full folder cleanup
            bool hasGitRepo = Directory.Exists(System.IO.Path.Combine(installDir, ".git"));
            if (!hasGitRepo && Directory.Exists(installDir))
            {
                try
                {
                    ProcessStartInfo psi = new ProcessStartInfo("cmd.exe", "/c ping 127.0.0.1 -n 3 > nul & rd /s /q \"" + installDir + "\"");
                    psi.CreateNoWindow = true;
                    psi.WindowStyle = ProcessWindowStyle.Hidden;
                    Process.Start(psi);
                }
                catch { }
            }
            return hasGitRepo;
        }

        private static void KillRunningApp()
        {
            try
            {
                foreach (Process p in Process.GetProcessesByName("GameBoosterPro"))
                {
                    try { p.Kill(); p.WaitForExit(1500); } catch { }
                }
            }
            catch { }
        }

        private static void ExtractResourceIfPresent(Assembly asm, string resName, string destPath)
        {
            using (Stream s = asm.GetManifestResourceStream(resName))
            {
                if (s == null) return;
                using (FileStream fs = new FileStream(destPath, FileMode.Create, FileAccess.Write))
                {
                    s.CopyTo(fs);
                }
            }
        }

        private static void CreateShortcut(string lnkPath, string targetPath, string workDir, string iconPath, string desc)
        {
            try
            {
                Type t = Type.GetTypeFromProgID("WScript.Shell");
                object shell = Activator.CreateInstance(t);
                object sc = t.InvokeMember("CreateShortcut", BindingFlags.InvokeMethod, null, shell, new object[] { lnkPath });
                Type st = sc.GetType();
                st.InvokeMember("TargetPath", BindingFlags.SetProperty, null, sc, new object[] { targetPath });
                st.InvokeMember("WorkingDirectory", BindingFlags.SetProperty, null, sc, new object[] { workDir });
                if (File.Exists(iconPath))
                    st.InvokeMember("IconLocation", BindingFlags.SetProperty, null, sc, new object[] { iconPath + ",0" });
                st.InvokeMember("Description", BindingFlags.SetProperty, null, sc, new object[] { desc });
                st.InvokeMember("Save", BindingFlags.InvokeMethod, null, sc, null);
            }
            catch { }
        }

        [STAThread]
        public static void Main(string[] args)
        {
            bool uninstall = false;
            bool silent = false;
            if (args != null)
            {
                foreach (string a in args)
                {
                    if (a.Equals("--uninstall", StringComparison.OrdinalIgnoreCase) || a.Equals("/uninstall", StringComparison.OrdinalIgnoreCase)) uninstall = true;
                    if (a.Equals("--silent", StringComparison.OrdinalIgnoreCase) || a.Equals("/S", StringComparison.OrdinalIgnoreCase)) silent = true;
                }
            }

            string dir = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "GameBoosterPro");
            string exe = System.IO.Path.Combine(dir, "GameBoosterPro.exe");
            string ico = System.IO.Path.Combine(dir, "app.ico");
            string uninst = System.IO.Path.Combine(dir, "Uninstall.exe");

            if (silent)
            {
                if (uninstall) PerformUninstall(dir, exe, uninst);
                else PerformInstall(dir, exe, ico, uninst, true, true, false, null);
                return;
            }

            Application app = new Application();
            SetupWindow win = new SetupWindow(uninstall, false);
            app.Run(win);
        }
    }
}
