using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Microsoft.Win32;

namespace GameBoosterPro
{
    public partial class MainWindow : Window
    {
        // View 1: Windows Optimizer elements
        private Dictionary<string, CheckBox> winTweakChecks = new Dictionary<string, CheckBox>();
        private Dictionary<string, TextBlock> winTweakBadges = new Dictionary<string, TextBlock>();

        // View 2: Game Optimizer elements
        private StackPanel panelDetectedGames;
        private TextBlock txtGameModeStatus;
        private TextBlock txtMmcssStatus;
        private TextBlock txtMouseStatus;

        // View 3: CS2 Pro Config elements
        private TextBox txtCs2Preview;
        private int selectedCs2Profile = 0;
        private List<Border> cs2ProfileCards = new List<Border>();
        private TextBlock txtCs2PathInfo;
        private TextBlock txtCs2LaunchTitle;
        private TextBlock txtCs2LaunchCmd;
        private TextBlock txtCs2LaunchNote;
        private StackPanel panelCs2VideoTips;
        private TextBlock txtCs2VideoHeader;

        // View 4: Deep Clean elements
        private TextBlock txtDeepCleanTotal;
        private TextBlock txtDeepCleanSub;
        private ProgressBar pbDeepClean;
        private TextBlock txtDeepCleanStatus;
        private StackPanel panelTempItems;
        private StackPanel panelCacheItems;
        private StackPanel panelLeftoverItems;
        private TextBlock txtLeftoverHeader;
        private Dictionary<string, CheckBox> cleanCheckBoxes = new Dictionary<string, CheckBox>();
        private int cleanSubTab = 0;
        private List<Border> cleanTabButtons = new List<Border>();
        private List<UIElement> cleanTabPanels = new List<UIElement>();

        // View 5: Hardware Boost elements
        private StackPanel panelHardwareCards;
        private StackPanel panelPowerPlans;
        private Border bannerMonitorAlert;
        private TextBlock txtMonitorAlertDesc;
        private Button btnFixHzAlert;
        private TextBlock txtHwSubtitle;
        private CheckBox chkHwCoreParking;
        private TextBlock badgeHwCoreParking;
        private TextBlock descHwCoreParking;
        private CheckBox chkHwPcieOff;
        private TextBlock badgeHwPcieOff;
        private CheckBox chkHwMpoOff;
        private TextBlock badgeHwMpoOff;
        private CheckBox chkHwHags;
        private TextBlock badgeHwHags;
        private Button btnHwTrimAction;
        private TextBlock txtHwActionFeedback;
        private bool isUpdatingHwToggles = false;

        // View 6: Processes & Startup elements
        private StackPanel listProcessesFull;
        private StackPanel listStartupFull;
        private TextBox txtProcSearch;
        private int procSubTab = 0;
        private Border tabBtnProcs;
        private Border tabBtnStartup;
        private UIElement panelProcsWrap;
        private UIElement panelStartupWrap;

        // View 7: Settings elements
        private CheckBox chkSetStartup;
        private CheckBox chkSetCs2Prio;
        private CheckBox chkSetPowerPlan;
        private CheckBox chkSetClearRam;
        private CheckBox chkSetFlushDns;
        private CheckBox chkSetKillBloat;

        // =========================================================================
        // VIEW 1: OTIMIZADOR DE WINDOWS (APPLE LIQUID GLASS)
        // =========================================================================
        private Grid BuildView1_WindowsOptimizer()
        {
            Grid view = new Grid();
            view.RowDefinitions.Add(new RowDefinition { Height = new GridLength(60) });
            view.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

            Grid head = new Grid();
            head.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            StackPanel spTitle = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            spTitle.Children.Add(new TextBlock { Text = "Otimizador de Windows", FontSize = 20, FontWeight = FontWeights.SemiBold, Foreground = ApplePalette.BrushWhite });
            spTitle.Children.Add(new TextBlock { Text = "Reduza latência, telemetria e tarefas em segundo plano com precisão.", FontSize = 11.5, Foreground = ApplePalette.BrushGray, Margin = new Thickness(0, 2, 0, 0) });
            Grid.SetColumn(spTitle, 0);
            head.Children.Add(spTitle);

            StackPanel headBtns = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            if (!SystemEngine.IsAdministrator())
            {
                Button btnAdmin = CreateGlassButton("Modo Admin", 32, delegate {
                    if (SystemEngine.RestartAsAdmin()) this.Close();
                }, false);
                btnAdmin.Margin = new Thickness(0, 0, 8, 0);
                headBtns.Children.Add(btnAdmin);
            }
            Button btnRestoreWin = CreateGlassButton("Restaurar", 32, delegate {
                ApplySelectedWinTweaks(false);
            }, false);
            btnRestoreWin.Margin = new Thickness(0, 0, 8, 0);

            Button btnApplyWin = CreatePrimaryAppleButton("Aplicar Selecionados", 32, delegate {
                ApplySelectedWinTweaks(true);
            });

            headBtns.Children.Add(btnRestoreWin);
            headBtns.Children.Add(btnApplyWin);
            Grid.SetColumn(headBtns, 1);
            head.Children.Add(headBtns);

            Grid.SetRow(head, 0);
            view.Children.Add(head);

            ScrollViewer scroller = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
            StackPanel stack = new StackPanel { Margin = new Thickness(0, 4, 8, 10) };

            if (!SystemEngine.IsAdministrator())
            {
                Border warn = CreateModernCard(true);
                warn.Padding = new Thickness(14, 10, 14, 10);
                warn.Margin = new Thickness(0, 0, 0, 10);
                warn.Child = new TextBlock
                {
                    Text = "Nota: Ajustes marcados com [Admin] (MMCSS, Rede avançada e MPO) requerem elevação. Clique em 'Modo Admin' para liberar todos os controles.",
                    Foreground = ApplePalette.BrushSilver,
                    FontSize = 11,
                    TextWrapping = TextWrapping.Wrap
                };
                stack.Children.Add(warn);
            }

            AddWinTweakRow(stack, "gamemode", "Modo de Jogo do Windows", "Prioriza CPU e pausa processos secundários durante partidas.", false);
            AddWinTweakRow(stack, "gamedvr", "Desativar Xbox Game Bar & DVR", "Remove gravação oculta que consome GPU/VRAM e aumenta frametime.", false);
            AddWinTweakRow(stack, "bgapps", "Desativar Apps UWP em Segundo Plano", "Impede aplicativos da Microsoft Store de consumir recursos ocultos.", false);
            AddWinTweakRow(stack, "visuals", "Reduzir Transparência & Menu Rápido (10ms)", "Desativa efeitos acrílicos pesados do Windows e acelera menus.", false);
            AddWinTweakRow(stack, "telemetry", "Reduzir Telemetria & Anúncios", "Desativa ID de publicidade, sugestões e coleta diagnóstica.", false);
            AddWinTweakRow(stack, "mouse1to1", "Precisão 1:1 de Mouse (Sem Aceleração)", "Remove curva de aceleração do ponteiro para mira consistente em FPS.", false);
            AddWinTweakRow(stack, "network", "Latência de Rede & DNS [Admin]", "Renova DNS, remove NetworkThrottlingIndex e P2P do Windows Update.", true);
            AddWinTweakRow(stack, "mmcss", "Agendador MMCSS de Jogos [Admin]", "Define SystemResponsiveness=0 e GPU Priority=8 no kernel multimídia.", true);
            AddWinTweakRow(stack, "mpo", "Desativar MPO (Multi-Plane Overlay) [Admin]", "Recomendado para GPUs AMD e NVIDIA (elimina stutters em Alt+Tab e tela preta).", true);

            scroller.Content = stack;
            Grid.SetRow(scroller, 1);
            view.Children.Add(scroller);

            RefreshWinOptimizerStatus();
            viewPanels.Add(view);
            return view;
        }

        private void AddWinTweakRow(StackPanel parent, string id, string title, string desc, bool adminOnly)
        {
            Border card = CreateModernCard(false);
            card.CornerRadius = new CornerRadius(14);
            card.Padding = new Thickness(15, 11, 15, 11);
            card.Margin = new Thickness(0, 3, 0, 5);

            Grid g = new Grid();
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(105) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(46) });

            StackPanel sp = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            sp.Children.Add(new TextBlock { Text = title, FontSize = 12.5, FontWeight = FontWeights.SemiBold, Foreground = ApplePalette.BrushWhite });
            sp.Children.Add(new TextBlock { Text = desc, FontSize = 10.5, Foreground = ApplePalette.BrushGray, Margin = new Thickness(0, 2, 0, 0), TextWrapping = TextWrapping.Wrap });
            Grid.SetColumn(sp, 0);
            g.Children.Add(sp);

            TextBlock badge = new TextBlock
            {
                Text = "Padrão",
                FontSize = 10.5,
                FontWeight = FontWeights.Medium,
                HorizontalAlignment = HorizontalAlignment.Right,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 0, 12, 0)
            };
            Grid.SetColumn(badge, 1);
            g.Children.Add(badge);

            CheckBox cb = new CheckBox
            {
                IsChecked = (!adminOnly || SystemEngine.IsAdministrator()),
                VerticalAlignment = VerticalAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Right
            };
            Grid.SetColumn(cb, 2);
            g.Children.Add(cb);

            card.Child = g;
            parent.Children.Add(card);

            winTweakChecks[id] = cb;
            winTweakBadges[id] = badge;
        }

        private void RefreshWinOptimizerStatus()
        {
            SetTweakBadge("gamemode", SystemEngine.IsGameModeEnabled());
            SetTweakBadge("gamedvr", SystemEngine.IsGameDvrDisabled());
            SetTweakBadge("bgapps", SystemEngine.IsBackgroundAppsDisabled());
            SetTweakBadge("visuals", SystemEngine.IsTransparencyDisabled() || SystemEngine.IsMenuDelayFast());
            SetTweakBadge("telemetry", SystemEngine.IsTelemetryReduced());
            SetTweakBadge("mouse1to1", SystemEngine.IsMouseAccelDisabled());
            SetTweakBadge("network", SystemEngine.GetRegDwordEquals(Registry.LocalMachine, @"SOFTWARE\Microsoft\Windows NT\CurrentVersion\Multimedia\SystemProfile", "NetworkThrottlingIndex", unchecked((int)0xffffffff)));
            SetTweakBadge("mmcss", SystemEngine.IsMmcssOptimized());
            SetTweakBadge("mpo", SystemEngine.IsMpoDisabled());

            if (txtGameModeStatus != null) txtGameModeStatus.Text = SystemEngine.IsGameModeEnabled() ? "Ativo" : "Inativo";
            if (txtMmcssStatus != null) txtMmcssStatus.Text = SystemEngine.IsMmcssOptimized() ? "Otimizado" : (SystemEngine.IsAdministrator() ? "Padrão" : "Requer Admin");
            if (txtMouseStatus != null) txtMouseStatus.Text = SystemEngine.IsMouseAccelDisabled() ? "Precisão 1:1" : "Aceleração On";
            SyncHardwareControlStates();
        }

        private void SetTweakBadge(string id, bool active)
        {
            if (!winTweakBadges.ContainsKey(id)) return;
            TextBlock tb = winTweakBadges[id];
            tb.Text = active ? "● Otimizado" : "○ Padrão";
            tb.Foreground = active ? ApplePalette.BrushWhite : ApplePalette.BrushGray;
        }

        private void ApplySelectedWinTweaks(bool enable)
        {
            int applied = 0;
            int skippedAdmin = 0;
            foreach (KeyValuePair<string, CheckBox> kv in winTweakChecks)
            {
                if (kv.Value.IsChecked == true)
                {
                    bool ok = SystemEngine.ApplyWinTweak(kv.Key, enable);
                    if (ok) applied++;
                    else skippedAdmin++;
                }
            }
            RefreshWinOptimizerStatus();
            if (enable)
            {
                string extra = skippedAdmin > 0 ? string.Format(" ({0} exigem Modo Admin)", skippedAdmin) : "";
                ShowToast("Windows Otimizado", string.Format("{0} ajustes aplicados{1}.", applied, extra), true);
            }
            else
            {
                ShowToast("Padrão Restaurado", string.Format("{0} ajustes retornaram ao padrão.", applied), true);
            }
        }

        // =========================================================================
        // VIEW 2: OTIMIZAÇÃO DE JOGOS
        // =========================================================================
        private Grid BuildView2_GameOptimizer()
        {
            Grid view = new Grid();
            view.RowDefinitions.Add(new RowDefinition { Height = new GridLength(60) });
            view.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

            StackPanel spTitle = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            spTitle.Children.Add(new TextBlock { Text = "Otimização de Jogos", FontSize = 20, FontWeight = FontWeights.SemiBold, Foreground = ApplePalette.BrushWhite });
            spTitle.Children.Add(new TextBlock { Text = "Priorize sua GPU dedicada, elimine ruído em segundo plano e estabilize frametimes.", FontSize = 11.5, Foreground = ApplePalette.BrushGray, Margin = new Thickness(0, 2, 0, 0) });
            Grid.SetRow(spTitle, 0);
            view.Children.Add(spTitle);

            ScrollViewer scroller = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
            StackPanel stack = new StackPanel { Margin = new Thickness(0, 4, 8, 10) };

            Border cardTurbo = CreateModernCard(true);
            cardTurbo.Padding = new Thickness(18);
            cardTurbo.Margin = new Thickness(0, 0, 0, 10);
            StackPanel spTurbo = new StackPanel();
            spTurbo.Children.Add(new TextBlock { Text = "Motor Turbo Gamer", FontSize = 14.5, FontWeight = FontWeights.SemiBold, Foreground = ApplePalette.BrushWhite });
            spTurbo.Children.Add(new TextBlock { Text = "Encerra launchers em segundo plano, libera RAM standby, limpa cache DNS e ativa energia máxima.", FontSize = 11, Foreground = ApplePalette.BrushSilver, Margin = new Thickness(0, 4, 0, 14), TextWrapping = TextWrapping.Wrap });

            StackPanel btnRow = new StackPanel { Orientation = Orientation.Horizontal };
            btnRow.Children.Add(CreatePrimaryAppleButton("Executar Super Boost", 34, delegate {
                ExecuteFullBoost(false);
            }));
            Button btnStartCs = CreateGlassButton("Iniciar CS2 com Boost", 34, delegate {
                ExecuteFullBoost(true);
            }, true);
            btnStartCs.Margin = new Thickness(10, 0, 0, 0);
            btnRow.Children.Add(btnStartCs);

            Button btnGamingTweaks = CreateGlassButton("Aplicar Pacote Gamer", 34, delegate {
                SystemEngine.ApplyWinTweak("gamemode", true);
                SystemEngine.ApplyWinTweak("gamedvr", true);
                SystemEngine.ApplyWinTweak("mouse1to1", true);
                SystemEngine.ApplyWinTweak("mmcss", true);
                SystemEngine.ActivateBestPowerPlan();
                RefreshWinOptimizerStatus();
                ShowToast("Pacote Gamer Aplicado", "Game Mode, DVR Off, Mouse 1:1 e Plano de Energia ativos.", true);
            }, false);
            btnGamingTweaks.Margin = new Thickness(10, 0, 0, 0);
            btnRow.Children.Add(btnGamingTweaks);
            spTurbo.Children.Add(btnRow);
            cardTurbo.Child = spTurbo;
            stack.Children.Add(cardTurbo);

            // 3 Minimalist Glass Status Tiles
            Grid statusRow = new Grid { Margin = new Thickness(0, 0, 0, 10) };
            statusRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            statusRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            statusRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            Border st1 = CreateMiniStatusCard("MODO DE JOGO", out txtGameModeStatus);
            st1.Margin = new Thickness(0, 0, 6, 0);
            Border st2 = CreateMiniStatusCard("PRIORIDADE MMCSS", out txtMmcssStatus);
            st2.Margin = new Thickness(3, 0, 3, 0);
            Border st3 = CreateMiniStatusCard("MOUSE", out txtMouseStatus);
            st3.Margin = new Thickness(6, 0, 0, 0);
            Grid.SetColumn(st1, 0); Grid.SetColumn(st2, 1); Grid.SetColumn(st3, 2);
            statusRow.Children.Add(st1); statusRow.Children.Add(st2); statusRow.Children.Add(st3);
            stack.Children.Add(statusRow);

            // Detected Games Card
            Border cardGames = CreateModernCard(false);
            cardGames.Padding = new Thickness(18);
            StackPanel spGames = new StackPanel();

            Grid gamesHead = new Grid { Margin = new Thickness(0, 0, 0, 12) };
            gamesHead.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            gamesHead.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            StackPanel ght = new StackPanel();
            ght.Children.Add(new TextBlock { Text = "Biblioteca & GPU de Alto Desempenho", FontSize = 13.5, FontWeight = FontWeights.SemiBold, Foreground = ApplePalette.BrushWhite });
            ght.Children.Add(new TextBlock { Text = "Força sua placa de vídeo dedicada (AMD ou NVIDIA) em desempenho máximo no DirectX.", FontSize = 10.5, Foreground = ApplePalette.BrushGray });
            Grid.SetColumn(ght, 0);
            gamesHead.Children.Add(ght);

            StackPanel gBtns = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            Button btnAddGame = CreateGlassButton("+ Adicionar .exe", 30, delegate {
                OpenFileDialog ofd = new OpenFileDialog { Filter = "Executáveis (*.exe)|*.exe", Title = "Selecione o executável do jogo" };
                if (ofd.ShowDialog() == true)
                {
                    SystemEngine.SetGameHighPerfGpu(ofd.FileName, true);
                    LoadDetectedGamesList();
                    ShowToast("Jogo Adicionado", System.IO.Path.GetFileName(ofd.FileName) + " configurado para GPU Alto Desempenho.", true);
                }
            }, false);
            Button btnOptAll = CreatePrimaryAppleButton("Otimizar Todos", 30, delegate {
                List<DetectedGameItem> list = SystemEngine.DetectInstalledGames();
                foreach (DetectedGameItem gi in list) SystemEngine.SetGameHighPerfGpu(gi.ExePath, true);
                LoadDetectedGamesList();
                ShowToast("Biblioteca Otimizada", string.Format("{0} jogos configurados para GPU máxima.", list.Count), true);
            });
            btnOptAll.Margin = new Thickness(8, 0, 0, 0);
            gBtns.Children.Add(btnAddGame);
            gBtns.Children.Add(btnOptAll);
            Grid.SetColumn(gBtns, 1);
            gamesHead.Children.Add(gBtns);

            spGames.Children.Add(gamesHead);
            panelDetectedGames = new StackPanel();
            spGames.Children.Add(panelDetectedGames);
            cardGames.Child = spGames;
            stack.Children.Add(cardGames);

            scroller.Content = stack;
            Grid.SetRow(scroller, 1);
            view.Children.Add(scroller);

            RefreshWinOptimizerStatus();
            LoadDetectedGamesList();
            viewPanels.Add(view);
            return view;
        }

        private Border CreateMiniStatusCard(string label, out TextBlock valTxt)
        {
            Border b = CreateModernCard(false);
            b.CornerRadius = new CornerRadius(14);
            b.Padding = new Thickness(14, 11, 14, 11);
            StackPanel sp = new StackPanel();
            sp.Children.Add(new TextBlock { Text = label, FontSize = 9.5, FontWeight = FontWeights.SemiBold, Foreground = ApplePalette.BrushGray });
            valTxt = new TextBlock { Text = "...", FontSize = 14, FontWeight = FontWeights.SemiBold, Foreground = ApplePalette.BrushWhite, Margin = new Thickness(0, 3, 0, 0) };
            sp.Children.Add(valTxt);
            b.Child = sp;
            return b;
        }

        private void LoadDetectedGamesList()
        {
            if (panelDetectedGames == null) return;
            panelDetectedGames.Children.Clear();

            List<DetectedGameItem> games = SystemEngine.DetectInstalledGames();
            if (games.Count == 0)
            {
                panelDetectedGames.Children.Add(new TextBlock { Text = "Nenhum jogo detectado automaticamente. Utilize '+ Adicionar .exe' acima.", Foreground = ApplePalette.BrushGray, FontSize = 11.5, Margin = new Thickness(0, 6, 0, 6) });
                return;
            }

            foreach (DetectedGameItem game in games)
            {
                DetectedGameItem gItem = game;
                Border rowB = CreateGlassRowBorder();
                rowB.Margin = new Thickness(0, 3, 0, 3);
                Grid g = new Grid();
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(145) });

                StackPanel info = new StackPanel();
                info.Children.Add(new TextBlock { Text = gItem.Name, FontSize = 12, FontWeight = FontWeights.SemiBold, Foreground = ApplePalette.BrushWhite });
                info.Children.Add(new TextBlock { Text = gItem.ExePath, FontSize = 9.5, Foreground = ApplePalette.BrushGray, TextTrimming = TextTrimming.CharacterEllipsis });
                Grid.SetColumn(info, 0);
                g.Children.Add(info);

                Button btnToggle = gItem.HighPerfGpuEnabled
                    ? CreatePrimaryAppleButton("GPU Alta • Ativa", 26, delegate { SystemEngine.SetGameHighPerfGpu(gItem.ExePath, false); LoadDetectedGamesList(); })
                    : CreateGlassButton("Ativar GPU Alta", 26, delegate { SystemEngine.SetGameHighPerfGpu(gItem.ExePath, true); LoadDetectedGamesList(); }, false);
                btnToggle.HorizontalAlignment = HorizontalAlignment.Right;
                Grid.SetColumn(btnToggle, 1);
                g.Children.Add(btnToggle);

                rowB.Child = g;
                panelDetectedGames.Children.Add(rowB);
            }
        }

        // =========================================================================
        // VIEW 3: CS2 PRO CONFIG
        // =========================================================================
        private Grid BuildView3_Cs2ProConfig()
        {
            Grid view = new Grid();
            view.RowDefinitions.Add(new RowDefinition { Height = new GridLength(60) });
            view.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

            Grid head = new Grid();
            head.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            StackPanel spTitle = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            spTitle.Children.Add(new TextBlock { Text = "CS2 Pro Config", FontSize = 20, FontWeight = FontWeights.SemiBold, Foreground = ApplePalette.BrushWhite });
            txtCs2PathInfo = new TextBlock { Text = SystemEngine.FindCs2CfgDirectory(), FontSize = 10.5, Foreground = ApplePalette.BrushGray, Margin = new Thickness(0, 2, 0, 0) };
            spTitle.Children.Add(txtCs2PathInfo);
            Grid.SetColumn(spTitle, 0);
            head.Children.Add(spTitle);

            StackPanel hBtns = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            Button btnOpenCfg = CreateGlassButton("Abrir Pasta cfg", 32, delegate {
                try { Process.Start("explorer.exe", SystemEngine.FindCs2CfgDirectory()); } catch { }
            }, false);
            Button btnLaunchCs2 = CreatePrimaryAppleButton("Iniciar CS2", 32, delegate {
                ExecuteFullBoost(true);
            });
            btnLaunchCs2.Margin = new Thickness(8, 0, 0, 0);
            hBtns.Children.Add(btnOpenCfg);
            hBtns.Children.Add(btnLaunchCs2);
            Grid.SetColumn(hBtns, 1);
            head.Children.Add(hBtns);

            Grid.SetRow(head, 0);
            view.Children.Add(head);

            ScrollViewer scroller = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
            StackPanel stack = new StackPanel { Margin = new Thickness(0, 4, 8, 10) };

            // 3 Apple Profile Selector Cards
            Grid profGrid = new Grid { Margin = new Thickness(0, 0, 0, 10) };
            profGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            profGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            profGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            string[][] profDefs = new string[][] {
                new string[] { "Competitivo Max FPS", "fps_max 0 • Menor input lag possível adaptado à sua CPU e GPU." },
                new string[] { "Zero Stutter (1% Low)", "Trava FPS em 2x do monitor para máxima estabilidade de frametime." },
                new string[] { "Equilibrado Pro", "Visibilidade competitiva com telemetria discreta e áudio natural." }
            };

            cs2ProfileCards.Clear();
            for (int i = 0; i < 3; i++)
            {
                int idx = i;
                Border pCard = CreateModernCard(false);
                pCard.CornerRadius = new CornerRadius(14);
                pCard.Padding = new Thickness(14, 11, 14, 11);
                pCard.Margin = new Thickness(i == 0 ? 0 : 5, 0, i == 2 ? 0 : 5, 0);
                pCard.Cursor = Cursors.Hand;

                StackPanel psp = new StackPanel();
                psp.Children.Add(new TextBlock { Text = profDefs[i][0], FontSize = 12.5, FontWeight = FontWeights.SemiBold, Foreground = ApplePalette.BrushWhite });
                psp.Children.Add(new TextBlock { Text = profDefs[i][1], FontSize = 10, Foreground = ApplePalette.BrushGray, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 3, 0, 0) });
                pCard.Child = psp;

                pCard.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e) {
                    e.Handled = true;
                    SelectCs2Profile(idx);
                };

                Grid.SetColumn(pCard, i);
                profGrid.Children.Add(pCard);
                cs2ProfileCards.Add(pCard);
            }
            stack.Children.Add(profGrid);

            // Launch Options Card
            Border launchCard = CreateModernCard(false);
            launchCard.Padding = new Thickness(16, 12, 16, 12);
            launchCard.Margin = new Thickness(0, 0, 0, 10);
            Grid lg = new Grid();
            lg.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            lg.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            StackPanel lsp = new StackPanel();
            txtCs2LaunchTitle = new TextBlock { Text = "Opções de Inicialização Steam (Calculadas para sua CPU)", FontSize = 12.5, FontWeight = FontWeights.SemiBold, Foreground = ApplePalette.BrushWhite };
            txtCs2LaunchCmd = new TextBlock { Text = SystemEngine.GetRecommendedCs2LaunchOptions(hwProfile), FontFamily = new FontFamily("Consolas"), FontSize = 12, Foreground = ApplePalette.BrushWhite, Margin = new Thickness(0, 4, 0, 3) };
            txtCs2LaunchNote = new TextBlock { Text = "Calculado automaticamente com base nos núcleos físicos da sua CPU. Evite '-high' pois causa micro-stutters no Source 2.", FontSize = 10, Foreground = ApplePalette.BrushGray, TextWrapping = TextWrapping.Wrap };
            lsp.Children.Add(txtCs2LaunchTitle);
            lsp.Children.Add(txtCs2LaunchCmd);
            lsp.Children.Add(txtCs2LaunchNote);
            Grid.SetColumn(lsp, 0);
            lg.Children.Add(lsp);

            Button btnCopyLaunch = CreateGlassButton("Copiar", 30, delegate {
                try { Clipboard.SetText(txtCs2LaunchCmd.Text); ShowToast("Copiado", "Cole nas Opções de Inicialização do CS2 na Steam.", true); } catch { }
            }, true);
            btnCopyLaunch.VerticalAlignment = VerticalAlignment.Center;
            btnCopyLaunch.Margin = new Thickness(12, 0, 0, 0);
            Grid.SetColumn(btnCopyLaunch, 1);
            lg.Children.Add(btnCopyLaunch);
            launchCard.Child = lg;
            stack.Children.Add(launchCard);

            // Autoexec Editor
            Border edCard = CreateModernCard(false);
            edCard.Padding = new Thickness(16);
            edCard.Margin = new Thickness(0, 0, 0, 10);
            StackPanel edSp = new StackPanel();

            Grid edHead = new Grid { Margin = new Thickness(0, 0, 0, 10) };
            edHead.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            edHead.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            edHead.Children.Add(new TextBlock { Text = "autoexec.cfg (Backup automático ao salvar)", FontSize = 12.5, FontWeight = FontWeights.SemiBold, Foreground = ApplePalette.BrushWhite, VerticalAlignment = VerticalAlignment.Center });

            StackPanel edBtns = new StackPanel { Orientation = Orientation.Horizontal };
            Button btnClearShaders = CreateGlassButton("Limpar Shaders", 30, delegate {
                List<CleanTargetItem> items = SystemEngine.ScanTempAndCacheTargets();
                foreach (CleanTargetItem it in items) it.Selected = (it.Id == "cache_gpu_amd");
                int df, di;
                long freed = SystemEngine.ExecuteCleanItems(items, out df, out di);
                ShowToast("Shaders Limpos", string.Format("{0} liberados ({1} arquivos).", SystemEngine.FormatBytes(freed), df), true);
            }, false);
            Button btnSaveAutoexec = CreatePrimaryAppleButton("Aplicar autoexec.cfg", 30, delegate {
                string saved, backup;
                if (SystemEngine.SaveCs2Autoexec(txtCs2Preview.Text, out saved, out backup))
                    ShowToast("autoexec.cfg Aplicada", string.IsNullOrEmpty(backup) ? "Salvo com sucesso no CS2." : "Salvo com backup automático da anterior.", true);
                else
                    ShowToast("Erro ao Salvar", "Verifique permissões na pasta cfg do CS2.", false);
            });
            btnSaveAutoexec.Margin = new Thickness(8, 0, 0, 0);
            edBtns.Children.Add(btnClearShaders);
            edBtns.Children.Add(btnSaveAutoexec);
            Grid.SetColumn(edBtns, 1);
            edHead.Children.Add(edBtns);
            edSp.Children.Add(edHead);

            txtCs2Preview = new TextBox
            {
                Height = 190,
                AcceptsReturn = true,
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                HorizontalScrollBarVisibility = ScrollBarVisibility.Auto,
                FontFamily = new FontFamily("Consolas"),
                FontSize = 11,
                Background = new SolidColorBrush(Color.FromArgb(145, 0, 0, 0)),
                Foreground = ApplePalette.BrushWhite,
                CaretBrush = ApplePalette.BrushWhite,
                BorderBrush = new SolidColorBrush(Color.FromArgb(55, 191, 191, 191)),
                BorderThickness = new Thickness(1),
                Padding = new Thickness(12)
            };
            edSp.Children.Add(txtCs2Preview);
            edCard.Child = edSp;
            stack.Children.Add(edCard);

            // Recommended In-Game Video Settings (Universal AMD / NVIDIA / Intel)
            Border vidCard = CreateModernCard(false);
            vidCard.Padding = new Thickness(16);
            StackPanel vidSp = new StackPanel();
            txtCs2VideoHeader = new TextBlock { Text = "Ajustes de Vídeo Recomendados para sua GPU", FontSize = 12.5, FontWeight = FontWeights.SemiBold, Foreground = ApplePalette.BrushWhite, Margin = new Thickness(0, 0, 0, 6) };
            panelCs2VideoTips = new StackPanel();
            vidSp.Children.Add(txtCs2VideoHeader);
            vidSp.Children.Add(panelCs2VideoTips);
            vidCard.Child = vidSp;
            stack.Children.Add(vidCard);

            scroller.Content = stack;
            Grid.SetRow(scroller, 1);
            view.Children.Add(scroller);

            SelectCs2Profile(0);
            RefreshCs2HardwareRecommendations();
            viewPanels.Add(view);
            return view;
        }

        private void RefreshCs2HardwareRecommendations()
        {
            if (hwProfile == null) return;
            if (txtCs2LaunchTitle != null)
                txtCs2LaunchTitle.Text = string.Format("Opções de Inicialização Steam ({0} • {1}C/{2}T)", hwProfile.CpuVendorLabel, hwProfile.CpuCores, hwProfile.CpuThreads);
            if (txtCs2LaunchCmd != null)
                txtCs2LaunchCmd.Text = SystemEngine.GetRecommendedCs2LaunchOptions(hwProfile);
            if (txtCs2LaunchNote != null)
            {
                txtCs2LaunchNote.Text = hwProfile.IsAmdCpu
                    ? string.Format("Calculado para {0} núcleos físicos. Evite '-high' em processadores AMD Ryzen (causa micro-stutters no Source 2).", hwProfile.CpuCores)
                    : string.Format("Calculado automaticamente para {0} núcleos físicos ({1}). Evite '-high' para preservar estabilidade de áudio e rede.", hwProfile.CpuCores, hwProfile.CpuVendorLabel);
            }

            if (txtCs2VideoHeader != null)
                txtCs2VideoHeader.Text = string.Format("Ajustes de Vídeo & Driver ({0})", hwProfile.GpuName);

            if (panelCs2VideoTips != null)
            {
                panelCs2VideoTips.Children.Clear();
                List<string> vidTips = new List<string>();
                vidTips.Add("• Contraste dos Jogadores: Ativado  |  Qualidade Global de Sombras: Alto");
                vidTips.Add("• Modelos/Texturas: Baixo  |  Shaders & Partículas: Baixo  |  Oclusão de Ambiente: Desativado");
                vidTips.Add("• MSAA: 2x ou 4x  |  Filtragem Anisotrópica: 4x  |  HDR: Desempenho  |  FSR: Desativado");

                if (hwProfile.IsNvidiaGpu)
                {
                    vidTips.Add("• NVIDIA Reflex Baixa Latência (In-Game): Ativado + Boost (reduz drasticamente o input lag)");
                    vidTips.Add("• Painel NVIDIA: Gerenciamento de Energia = Preferência por desempenho máximo • Filtragem = Alto Desempenho • G-Sync + V-Sync Off");
                }
                else if (hwProfile.IsAmdGpu)
                {
                    vidTips.Add("• AMD Adrenalin: Radeon Anti-Lag Ativado  •  Radeon Chill Desativado  •  Enhanced Sync Desativado");
                    vidTips.Add("• Qualidade de Filtragem de Textura: Desempenho  •  Otimização de Formato de Superfície: Ativado");
                }
                else
                {
                    vidTips.Add("• Driver Gráfico: Modo de Baixa Latência Ativado  •  V-Sync Desativado  •  Energia em Alto Desempenho");
                }

                foreach (string vt in vidTips)
                    panelCs2VideoTips.Children.Add(new TextBlock { Text = vt, FontSize = 11, Foreground = ApplePalette.BrushSilver, Margin = new Thickness(0, 2, 0, 2), TextWrapping = TextWrapping.Wrap });
            }
        }

        private void SelectCs2Profile(int idx)
        {
            selectedCs2Profile = idx;
            for (int i = 0; i < cs2ProfileCards.Count; i++)
            {
                StackPanel psp = (StackPanel)cs2ProfileCards[i].Child;
                TextBlock t1 = (TextBlock)psp.Children[0];
                TextBlock t2 = (TextBlock)psp.Children[1];
                if (i == idx)
                {
                    cs2ProfileCards[i].Background = ApplePalette.BrushWhite;
                    cs2ProfileCards[i].BorderBrush = ApplePalette.BrushWhite;
                    t1.Foreground = ApplePalette.BrushBlack;
                    t2.Foreground = ApplePalette.BrushGraphite;
                }
                else
                {
                    cs2ProfileCards[i].Background = ApplePalette.GlassSurface(86, 52);
                    cs2ProfileCards[i].BorderBrush = ApplePalette.GlassSpecularBorder(false);
                    t1.Foreground = ApplePalette.BrushWhite;
                    t2.Foreground = ApplePalette.BrushGray;
                }
            }
            if (txtCs2Preview != null) txtCs2Preview.Text = SystemEngine.GenerateCs2Autoexec(idx, hwProfile);
            RefreshCs2HardwareRecommendations();
        }

        // =========================================================================
        // VIEW 4: LIMPEZA PROFUNDA (TEMPORÁRIOS + CACHES + RESTOS DE APPS)
        // =========================================================================
        private Grid BuildView4_DeepClean()
        {
            Grid view = new Grid();
            view.RowDefinitions.Add(new RowDefinition { Height = new GridLength(56) });
            view.RowDefinitions.Add(new RowDefinition { Height = new GridLength(86) });
            view.RowDefinitions.Add(new RowDefinition { Height = new GridLength(42) });
            view.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

            Grid head = new Grid();
            head.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            StackPanel spTitle = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            spTitle.Children.Add(new TextBlock { Text = "Limpeza Profunda", FontSize = 20, FontWeight = FontWeights.SemiBold, Foreground = ApplePalette.BrushWhite });
            spTitle.Children.Add(new TextBlock { Text = "Temporários, caches de GPU/navegadores/launchers e resíduos de apps removidos.", FontSize = 11.5, Foreground = ApplePalette.BrushGray, Margin = new Thickness(0, 2, 0, 0) });
            Grid.SetColumn(spTitle, 0);
            head.Children.Add(spTitle);

            Button btnRescan = CreateGlassButton("Reanalisar ↻", 32, delegate { ScanAllCleanTargets(); }, false);
            btnRescan.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(btnRescan, 1);
            head.Children.Add(btnRescan);
            Grid.SetRow(head, 0);
            view.Children.Add(head);

            // Summary Glass Pod
            Border sumBox = CreateModernCard(true);
            sumBox.Padding = new Thickness(18, 12, 18, 12);
            sumBox.Margin = new Thickness(0, 2, 0, 10);
            Grid sumGrid = new Grid();
            sumGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            sumGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            StackPanel sumSp = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            txtDeepCleanTotal = new TextBlock { Text = "Analisando sistema...", FontSize = 19, FontWeight = FontWeights.Light, Foreground = ApplePalette.BrushWhite };
            txtDeepCleanSub = new TextBlock { Text = "Escaneando pastas temporárias, caches e resíduos órfãos...", FontSize = 10.5, Foreground = ApplePalette.BrushSilver, Margin = new Thickness(0, 2, 0, 0) };
            pbDeepClean = new ProgressBar { Height = 5, Maximum = 100, Value = 0, Foreground = ApplePalette.BrushWhite, Background = new SolidColorBrush(Color.FromArgb(100, 64, 64, 64)), BorderThickness = new Thickness(0), Margin = new Thickness(0, 6, 18, 0), Visibility = Visibility.Collapsed };
            txtDeepCleanStatus = new TextBlock { Text = "", FontSize = 10.5, Foreground = ApplePalette.BrushWhite, Margin = new Thickness(0, 2, 0, 0) };
            sumSp.Children.Add(txtDeepCleanTotal);
            sumSp.Children.Add(txtDeepCleanSub);
            sumSp.Children.Add(pbDeepClean);
            sumSp.Children.Add(txtDeepCleanStatus);
            Grid.SetColumn(sumSp, 0);
            sumGrid.Children.Add(sumSp);

            Button btnExecuteClean = CreatePrimaryAppleButton("Limpar Selecionados", 36, delegate { ExecuteDeepCleanSelected(); });
            btnExecuteClean.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(btnExecuteClean, 1);
            sumGrid.Children.Add(btnExecuteClean);
            sumBox.Child = sumGrid;
            Grid.SetRow(sumBox, 1);
            view.Children.Add(sumBox);

            // Apple Segmented Control Pill Bar
            Border segOuter = new Border
            {
                Background = ApplePalette.GlassSurface(78, 48),
                BorderBrush = ApplePalette.GlassSpecularBorder(false),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(12),
                Padding = new Thickness(3),
                HorizontalAlignment = HorizontalAlignment.Left,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 0, 0, 8)
            };
            StackPanel tabRow = new StackPanel { Orientation = Orientation.Horizontal };
            cleanTabButtons.Clear();
            cleanTabPanels.Clear();

            string[] tabTitles = new string[] { "Temporários", "Caches", "Restos de Apps" };
            for (int i = 0; i < 3; i++)
            {
                int tIdx = i;
                Border tb = new Border { CornerRadius = new CornerRadius(9), Padding = new Thickness(16, 6, 16, 6), Cursor = Cursors.Hand };
                tb.Child = new TextBlock { Text = tabTitles[i], FontSize = 11.5, FontWeight = FontWeights.Medium, Foreground = ApplePalette.BrushSilver };
                tb.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e) { e.Handled = true; SwitchCleanSubTab(tIdx); };
                cleanTabButtons.Add(tb);
                tabRow.Children.Add(tb);
            }
            segOuter.Child = tabRow;
            Grid.SetRow(segOuter, 2);
            view.Children.Add(segOuter);

            // List Container
            Border listCard = CreateModernCard(false);
            listCard.Padding = new Thickness(14);
            Grid tabsContainer = new Grid();

            ScrollViewer svTemp = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
            panelTempItems = new StackPanel();
            svTemp.Content = panelTempItems;

            ScrollViewer svCache = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Visibility = Visibility.Collapsed };
            panelCacheItems = new StackPanel();
            svCache.Content = panelCacheItems;

            ScrollViewer svLeft = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Visibility = Visibility.Collapsed };
            StackPanel leftRoot = new StackPanel();
            txtLeftoverHeader = new TextBlock
            {
                Text = "Pastas órfãs em AppData/ProgramData, entradas quebradas de registro e atalhos inválidos. Por segurança, pastas órfãs iniciam desmarcadas para revisão.",
                FontSize = 10.5,
                Foreground = ApplePalette.BrushSilver,
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(4, 2, 4, 10)
            };
            panelLeftoverItems = new StackPanel();
            leftRoot.Children.Add(txtLeftoverHeader);
            leftRoot.Children.Add(panelLeftoverItems);
            svLeft.Content = leftRoot;

            tabsContainer.Children.Add(svTemp);
            tabsContainer.Children.Add(svCache);
            tabsContainer.Children.Add(svLeft);
            cleanTabPanels.Add(svTemp);
            cleanTabPanels.Add(svCache);
            cleanTabPanels.Add(svLeft);

            listCard.Child = tabsContainer;
            Grid.SetRow(listCard, 3);
            view.Children.Add(listCard);

            SwitchCleanSubTab(0);
            viewPanels.Add(view);
            return view;
        }

        private void SwitchCleanSubTab(int idx)
        {
            cleanSubTab = idx;
            for (int i = 0; i < cleanTabButtons.Count; i++)
            {
                bool active = (i == idx);
                TextBlock txt = (TextBlock)cleanTabButtons[i].Child;
                cleanTabButtons[i].Background = active ? ApplePalette.BrushWhite : Brushes.Transparent;
                txt.Foreground = active ? ApplePalette.BrushBlack : ApplePalette.BrushSilver;
                txt.FontWeight = active ? FontWeights.SemiBold : FontWeights.Medium;
                cleanTabPanels[i].Visibility = active ? Visibility.Visible : Visibility.Collapsed;
            }
        }

        private void ScanAllCleanTargets()
        {
            if (txtDeepCleanTotal != null) txtDeepCleanTotal.Text = "Escaneando sistema...";
            if (txtDeepCleanStatus != null) txtDeepCleanStatus.Text = "";

            ThreadPool.QueueUserWorkItem(delegate {
                List<CleanTargetItem> tempCache = SystemEngine.ScanTempAndCacheTargets();
                List<CleanTargetItem> leftovers = SystemEngine.ScanUninstalledAppLeftovers();

                Dispatcher.Invoke((Action)delegate {
                    scannedTempCache = tempCache;
                    scannedLeftovers = leftovers;
                    PopulateCleanUI();
                });
            });
        }

        private void PopulateCleanUI()
        {
            cleanCheckBoxes.Clear();
            if (panelTempItems != null) panelTempItems.Children.Clear();
            if (panelCacheItems != null) panelCacheItems.Children.Clear();
            if (panelLeftoverItems != null) panelLeftoverItems.Children.Clear();

            long totalTemp = 0;
            long totalCache = 0;
            long totalLeft = 0;

            foreach (CleanTargetItem item in scannedTempCache)
            {
                if (item.Category == "Temp")
                {
                    totalTemp += item.SizeBytes;
                    if (panelTempItems != null) panelTempItems.Children.Add(CreateCleanItemRow(item));
                }
                else
                {
                    totalCache += item.SizeBytes;
                    if (panelCacheItems != null) panelCacheItems.Children.Add(CreateCleanItemRow(item));
                }
            }

            if (scannedLeftovers.Count == 0 && panelLeftoverItems != null)
            {
                panelLeftoverItems.Children.Add(new TextBlock { Text = "Nenhum resíduo órfão relevante encontrado.", Foreground = ApplePalette.BrushSilver, FontSize = 12, Margin = new Thickness(6, 12, 6, 12) });
            }
            else
            {
                foreach (CleanTargetItem item in scannedLeftovers)
                {
                    totalLeft += item.SizeBytes;
                    if (panelLeftoverItems != null) panelLeftoverItems.Children.Add(CreateCleanItemRow(item));
                }
            }

            long grandTotal = totalTemp + totalCache + totalLeft;
            if (txtCleanSize != null) txtCleanSize.Text = SystemEngine.FormatBytes(totalTemp + totalCache);
            if (txtDeepCleanTotal != null) txtDeepCleanTotal.Text = SystemEngine.FormatBytes(grandTotal) + " encontrados";
            if (txtDeepCleanSub != null)
            {
                txtDeepCleanSub.Text = string.Format("Temporários: {0}  •  Caches: {1}  •  Restos de apps: {2} ({3} itens)",
                    SystemEngine.FormatBytes(totalTemp), SystemEngine.FormatBytes(totalCache), SystemEngine.FormatBytes(totalLeft), scannedLeftovers.Count);
            }
        }

        private Border CreateCleanItemRow(CleanTargetItem item)
        {
            CleanTargetItem target = item;
            Border b = CreateGlassRowBorder();

            Grid g = new Grid();
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(95) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(46) });

            StackPanel info = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            string titleText = target.Name + (target.RequiresAdmin ? " [Admin]" : "");
            info.Children.Add(new TextBlock { Text = titleText, FontSize = 12, FontWeight = FontWeights.SemiBold, Foreground = ApplePalette.BrushWhite });
            info.Children.Add(new TextBlock { Text = target.Description, FontSize = 10, Foreground = ApplePalette.BrushGray, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 2, 0, 0) });
            Grid.SetColumn(info, 0);
            g.Children.Add(info);

            string rightText = target.IsSpecialAction && target.SizeBytes == 0 ? "Ação" : SystemEngine.FormatBytes(target.SizeBytes);
            TextBlock tbSz = new TextBlock
            {
                Text = rightText,
                FontSize = 11.5,
                FontWeight = FontWeights.SemiBold,
                Foreground = target.SizeBytes > 50 * 1024 * 1024 ? ApplePalette.BrushWhite : ApplePalette.BrushSilver,
                HorizontalAlignment = HorizontalAlignment.Right,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 0, 12, 0)
            };
            Grid.SetColumn(tbSz, 1);
            g.Children.Add(tbSz);

            CheckBox cb = new CheckBox { IsChecked = target.Selected, VerticalAlignment = VerticalAlignment.Center, HorizontalAlignment = HorizontalAlignment.Right };
            cb.Checked += delegate { target.Selected = true; };
            cb.Unchecked += delegate { target.Selected = false; };
            cleanCheckBoxes[target.Id] = cb;
            Grid.SetColumn(cb, 2);
            g.Children.Add(cb);

            b.Child = g;
            return b;
        }

        private void ExecuteDeepCleanSelected()
        {
            List<CleanTargetItem> all = new List<CleanTargetItem>();
            all.AddRange(scannedTempCache);
            all.AddRange(scannedLeftovers);

            int selCount = 0;
            foreach (CleanTargetItem it in all) if (it.Selected) selCount++;
            if (selCount == 0)
            {
                ShowToast("Nada Selecionado", "Ative ao menos um item para limpar.", false);
                return;
            }

            if (pbDeepClean != null) { pbDeepClean.Visibility = Visibility.Visible; pbDeepClean.Value = 35; }
            if (txtDeepCleanStatus != null) txtDeepCleanStatus.Text = "Executando limpeza profunda...";

            ThreadPool.QueueUserWorkItem(delegate {
                int delFiles, delItems;
                long freed = SystemEngine.ExecuteCleanItems(all, out delFiles, out delItems);
                List<CleanTargetItem> newTC = SystemEngine.ScanTempAndCacheTargets();
                List<CleanTargetItem> newLeft = SystemEngine.ScanUninstalledAppLeftovers();

                Dispatcher.Invoke((Action)delegate {
                    scannedTempCache = newTC;
                    scannedLeftovers = newLeft;
                    PopulateCleanUI();
                    if (pbDeepClean != null) pbDeepClean.Value = 100;
                    if (txtDeepCleanStatus != null) txtDeepCleanStatus.Text = string.Format("Concluído • {0} liberados ({1} arquivos removidos).", SystemEngine.FormatBytes(freed), delFiles);
                    if (btnCleanFiles != null) btnCleanFiles.Content = "Limpo";
                    ShowToast("Limpeza Concluída", string.Format("{0} liberados em {1} categorias.", SystemEngine.FormatBytes(freed), delItems), true);
                });
            });
        }

        // =========================================================================
        // VIEW 5: MEU HARDWARE (100% UNIVERSAL AMD / INTEL / NVIDIA + REAL TOGGLES)
        // =========================================================================
        private Grid BuildView5_HardwareBoost()
        {
            Grid view = new Grid();
            view.RowDefinitions.Add(new RowDefinition { Height = new GridLength(60) });
            view.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

            Grid head = new Grid();
            head.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            StackPanel spTitle = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            spTitle.Children.Add(new TextBlock { Text = "Meu Hardware", FontSize = 20, FontWeight = FontWeights.SemiBold, Foreground = ApplePalette.BrushWhite });
            txtHwSubtitle = new TextBlock { Text = "Ajustes inteligentes em tempo real para CPUs AMD/Intel, GPUs NVIDIA/Radeon e SSDs.", FontSize = 11.5, Foreground = ApplePalette.BrushGray, Margin = new Thickness(0, 2, 0, 0) };
            spTitle.Children.Add(txtHwSubtitle);
            Grid.SetColumn(spTitle, 0);
            head.Children.Add(spTitle);

            Button btnOptimizeHw = CreatePrimaryAppleButton("Otimizar Hardware", 34, delegate {
                ThreadPool.QueueUserWorkItem(delegate {
                    string plan = SystemEngine.ActivateBestPowerPlan();
                    if (hwProfile == null || !hwProfile.IsHybridIntelCpu) SystemEngine.SetCoreParkingDisabled(true);
                    SystemEngine.SetPciePowerSavingOff(true);
                    if (SystemEngine.IsAdministrator())
                    {
                        SystemEngine.SetMpoDisabled(true);
                        SystemEngine.SetHagsEnabled(true);
                    }
                    HardwareProfile updated = SystemEngine.DetectHardware();
                    Dispatcher.Invoke((Action)delegate {
                        hwProfile = updated;
                        RefreshHardwareView();
                        RefreshWinOptimizerStatus();
                        ShowToast("Hardware Otimizado", "Ajustes recomendados aplicados para " + hwProfile.CpuVendorLabel + " & " + hwProfile.GpuVendorLabel + ".", true);
                    });
                });
            });
            btnOptimizeHw.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(btnOptimizeHw, 1);
            head.Children.Add(btnOptimizeHw);

            Grid.SetRow(head, 0);
            view.Children.Add(head);

            ScrollViewer scroller = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
            StackPanel stack = new StackPanel { Margin = new Thickness(0, 4, 8, 10) };

            // Smart Monitor Hz Alert Banner (Dynamically compares Current Hz vs Max Supported Hz!)
            bannerMonitorAlert = new Border
            {
                Background = ApplePalette.BrushWhite,
                CornerRadius = new CornerRadius(14),
                Padding = new Thickness(16, 12, 16, 12),
                Margin = new Thickness(0, 0, 0, 10),
                Visibility = Visibility.Collapsed
            };
            Grid monG = new Grid();
            monG.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            monG.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            txtMonitorAlertDesc = new TextBlock { Text = "", Foreground = ApplePalette.BrushBlack, FontSize = 11.5, FontWeight = FontWeights.Medium, TextWrapping = TextWrapping.Wrap, VerticalAlignment = VerticalAlignment.Center };
            Grid.SetColumn(txtMonitorAlertDesc, 0);
            monG.Children.Add(txtMonitorAlertDesc);

            btnFixHzAlert = new Button
            {
                Content = "Ajustar Hz",
                Height = 30,
                Foreground = ApplePalette.BrushWhite,
                FontWeight = FontWeights.SemiBold,
                FontSize = 11,
                Cursor = Cursors.Hand,
                Margin = new Thickness(12, 0, 0, 0)
            };
            ControlTemplate blkTpl = new ControlTemplate(typeof(Button));
            FrameworkElementFactory blkBd = new FrameworkElementFactory(typeof(Border));
            blkBd.SetValue(Border.CornerRadiusProperty, new CornerRadius(15));
            blkBd.SetValue(Border.BackgroundProperty, ApplePalette.BrushBlack);
            blkBd.SetValue(Border.PaddingProperty, new Thickness(14, 0, 14, 0));
            FrameworkElementFactory blkCp = new FrameworkElementFactory(typeof(ContentPresenter));
            blkCp.SetValue(ContentPresenter.HorizontalAlignmentProperty, HorizontalAlignment.Center);
            blkCp.SetValue(ContentPresenter.VerticalAlignmentProperty, VerticalAlignment.Center);
            blkBd.AppendChild(blkCp);
            blkTpl.VisualTree = blkBd;
            btnFixHzAlert.Template = blkTpl;
            btnFixHzAlert.Click += delegate { try { Process.Start("ms-settings:display-advanced"); } catch { } };

            Grid.SetColumn(btnFixHzAlert, 1);
            monG.Children.Add(btnFixHzAlert);
            bannerMonitorAlert.Child = monG;
            stack.Children.Add(bannerMonitorAlert);

            // Interactive Dedicated Hardware Controls (Apple Toggle Switches with REAL live state!)
            Border hwActionsCard = CreateModernCard(false);
            hwActionsCard.Padding = new Thickness(16);
            hwActionsCard.Margin = new Thickness(0, 0, 0, 10);
            StackPanel hwActSp = new StackPanel();

            Grid hwCardHead = new Grid { Margin = new Thickness(0, 0, 0, 8) };
            hwCardHead.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            hwCardHead.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            StackPanel hwCardTitles = new StackPanel();
            hwCardTitles.Children.Add(new TextBlock { Text = "Controles Dedicados de Hardware", FontSize = 13.5, FontWeight = FontWeights.SemiBold, Foreground = ApplePalette.BrushWhite });
            hwCardTitles.Children.Add(new TextBlock { Text = "Ative ou desative ajustes de baixo nível para CPU, GPU e SSD com leitura instantânea do Windows.", FontSize = 10.5, Foreground = ApplePalette.BrushGray, Margin = new Thickness(0, 2, 0, 0) });
            Grid.SetColumn(hwCardTitles, 0);
            hwCardHead.Children.Add(hwCardTitles);

            if (!SystemEngine.IsAdministrator())
            {
                Button btnHwAdmin = CreateGlassButton("Modo Admin (Liberar MPO/HAGS)", 28, delegate {
                    if (SystemEngine.RestartAsAdmin()) this.Close();
                }, true);
                btnHwAdmin.VerticalAlignment = VerticalAlignment.Center;
                btnHwAdmin.Margin = new Thickness(10, 0, 0, 0);
                Grid.SetColumn(btnHwAdmin, 1);
                hwCardHead.Children.Add(btnHwAdmin);
            }
            hwActSp.Children.Add(hwCardHead);

            txtHwActionFeedback = new TextBlock
            {
                Text = "",
                FontSize = 11,
                FontWeight = FontWeights.Medium,
                Foreground = ApplePalette.BrushWhite,
                Margin = new Thickness(2, 0, 0, 8),
                Visibility = Visibility.Collapsed
            };
            hwActSp.Children.Add(txtHwActionFeedback);

            // 1. Core Parking Toggle
            hwActSp.Children.Add(CreateHwToggleRow(
                "CPU • Desativar Core Parking (100% Núcleos Ativos)",
                "Impede o Windows de pausar núcleos ociosos durante jogos, reduzindo quedas de 1% Low FPS.",
                out chkHwCoreParking, out badgeHwCoreParking, out descHwCoreParking,
                delegate(bool on) {
                    bool ok = SystemEngine.SetCoreParkingDisabled(on);
                    SyncHardwareControlStates();
                    string msg = ok
                        ? (on ? "● Core Parking desativado — 100% dos núcleos ativos no plano atual." : "○ Core Parking restaurado para o padrão (5% mínimo).")
                        : "Não foi possível alterar o plano de energia atual (tente em Modo Admin).";
                    SetHwInlineFeedback(msg);
                    ShowToast(ok ? "CPU Atualizada" : "Aviso", msg, ok);
                }
            ));

            // 2. PCIe Power Saving Off Toggle
            TextBlock dummyPcieDesc;
            hwActSp.Children.Add(CreateHwToggleRow(
                "GPU • Desativar Economia de Energia PCI Express",
                "Evita quedas de clock e latência no barramento PCIe em placas AMD Radeon e NVIDIA GeForce.",
                out chkHwPcieOff, out badgeHwPcieOff, out dummyPcieDesc,
                delegate(bool on) {
                    bool ok = SystemEngine.SetPciePowerSavingOff(on);
                    SyncHardwareControlStates();
                    string msg = ok
                        ? (on ? "● Economia PCI Express desativada (ASPM Off — desempenho máximo)." : "○ Economia moderada PCI Express restaurada.")
                        : "Não foi possível alterar a política PCIe (tente em Modo Admin).";
                    SetHwInlineFeedback(msg);
                    ShowToast(ok ? "PCIe Atualizado" : "Aviso", msg, ok);
                }
            ));

            // 3. MPO Fix Toggle [Admin]
            TextBlock dummyMpoDesc;
            hwActSp.Children.Add(CreateHwToggleRow(
                "GPU/DWM • Desativar MPO (Multi-Plane Overlay) [Admin]",
                "Elimina travamentos em Alt+Tab, vídeos engasgando em 2º monitor e tela preta (AMD & NVIDIA).",
                out chkHwMpoOff, out badgeHwMpoOff, out dummyMpoDesc,
                delegate(bool on) {
                    if (!SystemEngine.IsAdministrator())
                    {
                        SyncHardwareControlStates();
                        string req = "Requer Modo Administrador — clique em 'Modo Admin' acima para alterar o MPO.";
                        SetHwInlineFeedback(req);
                        ShowToast("Requer Admin", req, false);
                        return;
                    }
                    bool ok = SystemEngine.SetMpoDisabled(on);
                    RefreshWinOptimizerStatus();
                    string msg = ok
                        ? (on ? "● MPO desativado no Registro (reinicie o PC para aplicar)." : "○ MPO restaurado para o padrão (reinicie o PC).")
                        : "Falha ao gravar MPO no Registro.";
                    SetHwInlineFeedback(msg);
                    ShowToast("MPO Atualizado", msg, ok);
                }
            ));

            // 4. HAGS Toggle [Admin]
            TextBlock dummyHagsDesc;
            hwActSp.Children.Add(CreateHwToggleRow(
                "GPU • HAGS (Agendamento Acelerado por Hardware) [Admin]",
                "Transfere gerenciamento de fila da VRAM para a GPU (recomendado para NVIDIA RTX/GTX e AMD recentes).",
                out chkHwHags, out badgeHwHags, out dummyHagsDesc,
                delegate(bool on) {
                    if (!SystemEngine.IsAdministrator())
                    {
                        SyncHardwareControlStates();
                        string req = "Requer Modo Administrador — clique em 'Modo Admin' acima para alterar o HAGS.";
                        SetHwInlineFeedback(req);
                        ShowToast("Requer Admin", req, false);
                        return;
                    }
                    bool ok = SystemEngine.SetHagsEnabled(on);
                    SyncHardwareControlStates();
                    string msg = ok
                        ? (on ? "● HAGS ativado no Registro (reinicie o PC para aplicar)." : "○ HAGS desativado no Registro (reinicie o PC).")
                        : "Falha ao gravar HAGS no Registro.";
                    SetHwInlineFeedback(msg);
                    ShowToast("HAGS Atualizado", msg, ok);
                }
            ));

            // 5. SSD ReTrim Action Row
            Border trimRow = CreateGlassRowBorder();
            trimRow.Margin = new Thickness(0, 4, 0, 0);
            Grid tg = new Grid();
            tg.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            tg.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            StackPanel tsp = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            tsp.Children.Add(new TextBlock { Text = "SSD • Otimizar Blocos com ReTrim (C:)", FontSize = 12, FontWeight = FontWeights.SemiBold, Foreground = ApplePalette.BrushWhite });
            tsp.Children.Add(new TextBlock { Text = "Mantém a velocidade de leitura/escrita do SSD NVMe ou SATA sem desgastar a memória flash.", FontSize = 10, Foreground = ApplePalette.BrushGray, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 2, 0, 0) });
            Grid.SetColumn(tsp, 0);
            tg.Children.Add(tsp);

            btnHwTrimAction = CreateGlassButton("Executar ReTrim", 28, delegate {
                btnHwTrimAction.Content = "Executando...";
                btnHwTrimAction.IsEnabled = false;
                ThreadPool.QueueUserWorkItem(delegate {
                    bool ok = SystemEngine.RunSsdTrim("C");
                    Dispatcher.Invoke((Action)delegate {
                        btnHwTrimAction.IsEnabled = true;
                        btnHwTrimAction.Content = ok ? "● Concluído" : "Requer Admin";
                        ShowToast(ok ? "SSD Otimizado" : "Aviso TRIM", ok ? "Comando ReTrim concluído no disco C:." : "Execute em Modo Admin para rodar TRIM no SSD.", ok);
                    });
                });
            }, true);
            btnHwTrimAction.VerticalAlignment = VerticalAlignment.Center;
            btnHwTrimAction.Margin = new Thickness(12, 0, 0, 0);
            Grid.SetColumn(btnHwTrimAction, 1);
            tg.Children.Add(btnHwTrimAction);
            trimRow.Child = tg;
            hwActSp.Children.Add(trimRow);

            hwActionsCard.Child = hwActSp;
            stack.Children.Add(hwActionsCard);

            // Power Plans Card
            Border ppCard = CreateModernCard(false);
            ppCard.Padding = new Thickness(16);
            ppCard.Margin = new Thickness(0, 0, 0, 10);
            StackPanel ppSp = new StackPanel();
            ppSp.Children.Add(new TextBlock { Text = "Planos de Energia do Windows (Clique para ativar)", FontSize = 13.5, FontWeight = FontWeights.SemiBold, Foreground = ApplePalette.BrushWhite, Margin = new Thickness(0, 0, 0, 10) });
            panelPowerPlans = new StackPanel();
            ppSp.Children.Add(panelPowerPlans);
            ppCard.Child = ppSp;
            stack.Children.Add(ppCard);

            panelHardwareCards = new StackPanel();
            stack.Children.Add(panelHardwareCards);

            scroller.Content = stack;
            Grid.SetRow(scroller, 1);
            view.Children.Add(scroller);

            RefreshHardwareView();
            viewPanels.Add(view);
            return view;
        }

        private Border CreateHwToggleRow(string title, string desc, out CheckBox cb, out TextBlock badge, out TextBlock descBlock, Action<bool> onToggle)
        {
            Border row = CreateGlassRowBorder();
            row.Margin = new Thickness(0, 3, 0, 4);

            Grid g = new Grid();
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(96) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(46) });

            StackPanel sp = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            sp.Children.Add(new TextBlock { Text = title, FontSize = 12, FontWeight = FontWeights.SemiBold, Foreground = ApplePalette.BrushWhite });
            descBlock = new TextBlock { Text = desc, FontSize = 10, Foreground = ApplePalette.BrushGray, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 2, 0, 0) };
            sp.Children.Add(descBlock);
            Grid.SetColumn(sp, 0);
            g.Children.Add(sp);

            badge = new TextBlock { Text = "○ Padrão", FontSize = 10.5, FontWeight = FontWeights.Medium, Foreground = ApplePalette.BrushGray, HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 10, 0) };
            Grid.SetColumn(badge, 1);
            g.Children.Add(badge);

            CheckBox localCb = new CheckBox { VerticalAlignment = VerticalAlignment.Center, HorizontalAlignment = HorizontalAlignment.Right };
            localCb.Click += delegate {
                if (isUpdatingHwToggles) return;
                onToggle(localCb.IsChecked == true);
            };
            cb = localCb;
            Grid.SetColumn(localCb, 2);
            g.Children.Add(localCb);

            row.Child = g;
            return row;
        }

        private void SetHwInlineFeedback(string msg)
        {
            if (txtHwActionFeedback == null) return;
            txtHwActionFeedback.Text = msg;
            txtHwActionFeedback.Visibility = string.IsNullOrEmpty(msg) ? Visibility.Collapsed : Visibility.Visible;
        }

        private void SyncHardwareControlStates()
        {
            if (chkHwCoreParking == null) return;
            // Native Win32 PowrProf + Registry reads take <1ms so we update synchronously and deterministically!
            bool cpOff = SystemEngine.IsCoreParkingDisabled();
            bool pcieOff = SystemEngine.IsPciePowerSavingOff();
            bool mpoOff = SystemEngine.IsMpoDisabled();
            bool hagsOn = SystemEngine.IsHagsEnabled();
            bool isAdmin = SystemEngine.IsAdministrator();

            isUpdatingHwToggles = true;
            SetHwToggleVisual(chkHwCoreParking, badgeHwCoreParking, cpOff, "● Ativo", "○ Padrão");
            SetHwToggleVisual(chkHwPcieOff, badgeHwPcieOff, pcieOff, "● Ativo", "○ Padrão");
            SetHwToggleVisual(chkHwMpoOff, badgeHwMpoOff, mpoOff, "● Ativo", isAdmin ? "○ Padrão" : "Admin");
            SetHwToggleVisual(chkHwHags, badgeHwHags, hagsOn, "● Ativo", isAdmin ? "○ Padrão" : "Admin");
            isUpdatingHwToggles = false;
        }

        private void SetHwToggleVisual(CheckBox cb, TextBlock badge, bool active, string onText, string offText)
        {
            if (cb != null) cb.IsChecked = active;
            if (badge != null)
            {
                badge.Text = active ? onText : offText;
                badge.Foreground = active ? ApplePalette.BrushWhite : ApplePalette.BrushGray;
            }
        }

        private void RefreshHardwareView()
        {
            if (hwProfile == null || panelHardwareCards == null) return;

            if (txtHwSubtitle != null)
                txtHwSubtitle.Text = string.Format("Perfil detectado: {0} ({1}C/{2}T) • {3}", hwProfile.CpuVendorLabel, hwProfile.CpuCores, hwProfile.CpuThreads, hwProfile.GpuVendorLabel);

            if (descHwCoreParking != null && hwProfile.IsHybridIntelCpu)
                descHwCoreParking.Text = "Atenção (Intel Híbrido): Em CPUs Intel 12ª–14ª gen com P-Cores/E-Cores, o padrão do Windows geralmente funciona melhor com o Intel Thread Director.";

            if (bannerMonitorAlert != null)
            {
                if (hwProfile.MonitorMaxSupportedHz > hwProfile.MonitorRefreshHz)
                {
                    bannerMonitorAlert.Visibility = Visibility.Visible;
                    txtMonitorAlertDesc.Text = string.Format("Monitor operando em {0} Hz ({1}), mas suporta até {2} Hz. Ajuste nas Configurações Avançadas de Tela para máxima fluidez.",
                        hwProfile.MonitorRefreshHz, hwProfile.MonitorResolution, hwProfile.MonitorMaxSupportedHz);
                    if (btnFixHzAlert != null) btnFixHzAlert.Content = string.Format("Ajustar {0} Hz", hwProfile.MonitorMaxSupportedHz);
                }
                else
                {
                    bannerMonitorAlert.Visibility = Visibility.Collapsed;
                }
            }

            if (panelPowerPlans != null)
            {
                panelPowerPlans.Children.Clear();
                WrapPanel wp = new WrapPanel();
                foreach (PowerPlanItem pp in hwProfile.PowerPlans)
                {
                    PowerPlanItem item = pp;
                    Button btnP = item.IsActive
                        ? CreatePrimaryAppleButton("● " + item.Name, 30, delegate { })
                        : CreateGlassButton(item.Name, 30, delegate {
                            if (SystemEngine.SetActivePowerPlan(item.Guid))
                            {
                                hwProfile.PowerPlans = SystemEngine.GetPowerPlans();
                                RefreshHardwareView();
                                ShowToast("Energia Atualizada", "Plano ativo: " + item.Name, true);
                            }
                        }, false);
                    btnP.Margin = new Thickness(0, 0, 8, 6);
                    wp.Children.Add(btnP);
                }
                panelPowerPlans.Children.Add(wp);
            }

            panelHardwareCards.Children.Clear();
            string cpuDetail = string.Format("{0} Núcleos / {1} Threads • Clock Base {2:F2} GHz{3}",
                hwProfile.CpuCores, hwProfile.CpuThreads, hwProfile.CpuMaxMhz / 1000.0,
                hwProfile.IsLowThreadCpu ? " • Dica: feche navegadores ao jogar" : "");
            panelHardwareCards.Children.Add(CreateSpecCard("PROCESSADOR (" + hwProfile.CpuVendorLabel.ToUpper() + ")", hwProfile.CpuName, cpuDetail));

            string gpuVramText = hwProfile.GpuVramMb >= 1024 ? string.Format("{0:F0} GB VRAM", hwProfile.GpuVramMb / 1024.0) : hwProfile.GpuVramMb + " MB";
            panelHardwareCards.Children.Add(CreateSpecCard("PLACA DE VÍDEO (" + hwProfile.GpuVendorLabel.ToUpper() + ") & TELA", hwProfile.GpuName,
                string.Format("{0} • Driver {1} • {2} @ {3} Hz (Máx: {4} Hz)", gpuVramText, hwProfile.GpuDriver, hwProfile.MonitorResolution, hwProfile.MonitorRefreshHz, hwProfile.MonitorMaxSupportedHz)));

            panelHardwareCards.Children.Add(CreateSpecCard("MEMÓRIA RAM",
                string.Format("{0} GB ({1} módulos)", hwProfile.RamTotalGb, hwProfile.RamModules),
                hwProfile.RamSpeedMhz > 0 ? string.Format("Frequência {0} MHz", hwProfile.RamSpeedMhz) : "Memória principal do sistema"));

            StringBuilder diskSb = new StringBuilder();
            foreach (DiskInfoItem d in hwProfile.Disks)
            {
                if (diskSb.Length > 0) diskSb.Append("   •   ");
                diskSb.Append(string.Format("{0} ({1}) {2:F0}/{3:F0} GB livres ({4:F0}% usado)", d.DriveLetter, d.Label, d.FreeGb, d.TotalGb, d.UsedPercent));
            }
            panelHardwareCards.Children.Add(CreateSpecCard("ARMAZENAMENTO", string.Format("{0} volumes ativos", hwProfile.Disks.Count), diskSb.ToString()));
            panelHardwareCards.Children.Add(CreateSpecCard("SISTEMA & REDE", hwProfile.OsName + " (Build " + hwProfile.OsBuild + ")", hwProfile.NetworkAdapter));

            SyncHardwareControlStates();
            RefreshCs2HardwareRecommendations();
        }

        private Border CreateSpecCard(string category, string title, string detail)
        {
            Border b = CreateModernCard(false);
            b.CornerRadius = new CornerRadius(14);
            b.Margin = new Thickness(0, 3, 0, 5);
            b.Padding = new Thickness(16, 11, 16, 11);

            StackPanel sp = new StackPanel();
            sp.Children.Add(new TextBlock { Text = category, FontSize = 9.5, FontWeight = FontWeights.SemiBold, Foreground = ApplePalette.BrushGray });
            sp.Children.Add(new TextBlock { Text = title, FontSize = 13.5, FontWeight = FontWeights.SemiBold, Foreground = ApplePalette.BrushWhite, Margin = new Thickness(0, 2, 0, 2) });
            sp.Children.Add(new TextBlock { Text = detail, FontSize = 11, Foreground = ApplePalette.BrushSilver, TextWrapping = TextWrapping.Wrap });
            b.Child = sp;
            return b;
        }

        // =========================================================================
        // VIEW 6: PROCESSOS & INICIALIZAÇÃO
        // =========================================================================
        private Grid BuildView6_ProcessesStartup()
        {
            Grid view = new Grid();
            view.RowDefinitions.Add(new RowDefinition { Height = new GridLength(56) });
            view.RowDefinitions.Add(new RowDefinition { Height = new GridLength(42) });
            view.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

            Grid head = new Grid();
            head.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            StackPanel spTitle = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            spTitle.Children.Add(new TextBlock { Text = "Processos & Boot", FontSize = 20, FontWeight = FontWeights.SemiBold, Foreground = ApplePalette.BrushWhite });
            spTitle.Children.Add(new TextBlock { Text = "Encerre aplicativos em segundo plano e gerencie a inicialização do sistema.", FontSize = 11.5, Foreground = ApplePalette.BrushGray, Margin = new Thickness(0, 2, 0, 0) });
            Grid.SetColumn(spTitle, 0);
            head.Children.Add(spTitle);

            StackPanel btnRow = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            Button btnRefresh = CreateGlassButton("Atualizar ↻", 32, delegate {
                if (procSubTab == 0) LoadProcessesFullList(); else LoadStartupFullList();
            }, false);
            btnRefresh.Margin = new Thickness(0, 0, 8, 0);
            btnRow.Children.Add(btnRefresh);
            btnRow.Children.Add(CreatePrimaryAppleButton("Fechar Não-Essenciais", 32, delegate { KillNonEssentialApps(); }));
            Grid.SetColumn(btnRow, 1);
            head.Children.Add(btnRow);

            Grid.SetRow(head, 0);
            view.Children.Add(head);

            // Segmented Control + Glass Search Input
            Grid subBar = new Grid { Margin = new Thickness(0, 0, 0, 8) };
            subBar.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            subBar.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            Border segOuter = new Border
            {
                Background = ApplePalette.GlassSurface(78, 48),
                BorderBrush = ApplePalette.GlassSpecularBorder(false),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(12),
                Padding = new Thickness(3),
                VerticalAlignment = VerticalAlignment.Center
            };
            StackPanel tStack = new StackPanel { Orientation = Orientation.Horizontal };
            tabBtnProcs = new Border { CornerRadius = new CornerRadius(9), Padding = new Thickness(14, 5, 14, 5), Cursor = Cursors.Hand };
            tabBtnProcs.Child = new TextBlock { Text = "Processos Ativos", FontSize = 11.5, FontWeight = FontWeights.Medium, Foreground = ApplePalette.BrushSilver };
            tabBtnProcs.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e) { e.Handled = true; SwitchProcSubTab(0); };

            tabBtnStartup = new Border { CornerRadius = new CornerRadius(9), Padding = new Thickness(14, 5, 14, 5), Cursor = Cursors.Hand };
            tabBtnStartup.Child = new TextBlock { Text = "Inicialização", FontSize = 11.5, FontWeight = FontWeights.Medium, Foreground = ApplePalette.BrushSilver };
            tabBtnStartup.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e) { e.Handled = true; SwitchProcSubTab(1); };

            tStack.Children.Add(tabBtnProcs);
            tStack.Children.Add(tabBtnStartup);
            segOuter.Child = tStack;
            Grid.SetColumn(segOuter, 0);
            subBar.Children.Add(segOuter);

            Border searchGlass = new Border
            {
                Width = 220,
                Height = 32,
                CornerRadius = new CornerRadius(16),
                Background = ApplePalette.GlassSurface(78, 48),
                BorderBrush = ApplePalette.GlassSpecularBorder(false),
                BorderThickness = new Thickness(1),
                HorizontalAlignment = HorizontalAlignment.Right,
                VerticalAlignment = VerticalAlignment.Center,
                Padding = new Thickness(12, 0, 12, 0)
            };
            txtProcSearch = new TextBox
            {
                VerticalContentAlignment = VerticalAlignment.Center,
                Background = Brushes.Transparent,
                Foreground = ApplePalette.BrushWhite,
                CaretBrush = ApplePalette.BrushWhite,
                BorderThickness = new Thickness(0),
                FontSize = 11.5,
                ToolTip = "Buscar processo..."
            };
            txtProcSearch.TextChanged += delegate { if (procSubTab == 0) LoadProcessesFullList(); };
            searchGlass.Child = txtProcSearch;
            Grid.SetColumn(searchGlass, 1);
            subBar.Children.Add(searchGlass);

            Grid.SetRow(subBar, 1);
            view.Children.Add(subBar);

            Border cardList = CreateModernCard(false);
            cardList.Padding = new Thickness(16);
            Grid wrap = new Grid();

            ScrollViewer svP = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
            listProcessesFull = new StackPanel();
            svP.Content = listProcessesFull;
            panelProcsWrap = svP;

            ScrollViewer svS = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Visibility = Visibility.Collapsed };
            listStartupFull = new StackPanel();
            svS.Content = listStartupFull;
            panelStartupWrap = svS;

            wrap.Children.Add(svP);
            wrap.Children.Add(svS);
            cardList.Child = wrap;

            Grid.SetRow(cardList, 2);
            view.Children.Add(cardList);

            SwitchProcSubTab(0);
            viewPanels.Add(view);
            return view;
        }

        private void SwitchProcSubTab(int idx)
        {
            procSubTab = idx;
            TextBlock t0 = (TextBlock)tabBtnProcs.Child;
            TextBlock t1 = (TextBlock)tabBtnStartup.Child;
            tabBtnProcs.Background = idx == 0 ? ApplePalette.BrushWhite : Brushes.Transparent;
            t0.Foreground = idx == 0 ? ApplePalette.BrushBlack : ApplePalette.BrushSilver;
            t0.FontWeight = idx == 0 ? FontWeights.SemiBold : FontWeights.Medium;

            tabBtnStartup.Background = idx == 1 ? ApplePalette.BrushWhite : Brushes.Transparent;
            t1.Foreground = idx == 1 ? ApplePalette.BrushBlack : ApplePalette.BrushSilver;
            t1.FontWeight = idx == 1 ? FontWeights.SemiBold : FontWeights.Medium;

            panelProcsWrap.Visibility = idx == 0 ? Visibility.Visible : Visibility.Collapsed;
            panelStartupWrap.Visibility = idx == 1 ? Visibility.Visible : Visibility.Collapsed;

            if (idx == 0) LoadProcessesFullList(); else LoadStartupFullList();
        }

        private void LoadProcessesFullList()
        {
            if (listProcessesFull == null) return;
            string filter = txtProcSearch != null ? txtProcSearch.Text.Trim() : "";
            listProcessesFull.Children.Clear();

            Grid header = new Grid { Margin = new Thickness(4, 0, 10, 8) };
            header.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(220) });
            header.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(80) });
            header.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(120) });
            header.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            TextBlock h1 = new TextBlock { Text = "PROCESSO", FontWeight = FontWeights.SemiBold, FontSize = 10, Foreground = ApplePalette.BrushGray };
            TextBlock h2 = new TextBlock { Text = "PID", FontWeight = FontWeights.SemiBold, FontSize = 10, Foreground = ApplePalette.BrushGray };
            TextBlock h3 = new TextBlock { Text = "MEMÓRIA", FontWeight = FontWeights.SemiBold, FontSize = 10, Foreground = ApplePalette.BrushGray };
            TextBlock h4 = new TextBlock { Text = "AÇÃO", FontWeight = FontWeights.SemiBold, FontSize = 10, Foreground = ApplePalette.BrushGray, HorizontalAlignment = HorizontalAlignment.Right };
            Grid.SetColumn(h1, 0); Grid.SetColumn(h2, 1); Grid.SetColumn(h3, 2); Grid.SetColumn(h4, 3);
            header.Children.Add(h1); header.Children.Add(h2); header.Children.Add(h3); header.Children.Add(h4);
            listProcessesFull.Children.Add(header);

            ThreadPool.QueueUserWorkItem(delegate {
                Process[] procs = Process.GetProcesses();
                Array.Sort(procs, delegate(Process a, Process b) {
                    try { return b.WorkingSet64.CompareTo(a.WorkingSet64); } catch { return 0; }
                });

                List<Tuple<int, string, long>> rows = new List<Tuple<int, string, long>>();
                int myPid = Process.GetCurrentProcess().Id;
                foreach (Process p in procs)
                {
                    try
                    {
                        if (p.Id == myPid) continue;
                        if (p.WorkingSet64 < 12 * 1024 * 1024 && string.IsNullOrEmpty(filter)) continue;
                        if (!string.IsNullOrEmpty(filter) && p.ProcessName.IndexOf(filter, StringComparison.OrdinalIgnoreCase) < 0) continue;
                        rows.Add(new Tuple<int, string, long>(p.Id, p.ProcessName, p.WorkingSet64 / (1024 * 1024)));
                        if (rows.Count >= 40) break;
                    }
                    catch { }
                }

                Dispatcher.Invoke((Action)delegate {
                    foreach (Tuple<int, string, long> item in rows)
                    {
                        int pid = item.Item1;
                        string name = item.Item2;
                        long mb = item.Item3;

                        Border rowWrap = CreateGlassRowBorder();
                        rowWrap.Padding = new Thickness(12, 7, 12, 7);
                        rowWrap.Margin = new Thickness(0, 2, 6, 3);

                        Grid row = new Grid();
                        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(210) });
                        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(80) });
                        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(120) });
                        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

                        TextBlock c1 = new TextBlock { Text = name, Foreground = ApplePalette.BrushWhite, FontSize = 11.5, FontWeight = FontWeights.Medium, VerticalAlignment = VerticalAlignment.Center };
                        TextBlock c2 = new TextBlock { Text = pid.ToString(), Foreground = ApplePalette.BrushGray, FontSize = 11, VerticalAlignment = VerticalAlignment.Center };
                        TextBlock c3 = new TextBlock { Text = string.Format("{0} MB", mb), Foreground = ApplePalette.BrushSilver, FontSize = 11, FontWeight = FontWeights.SemiBold, VerticalAlignment = VerticalAlignment.Center };

                        Button btnKill = CreateGlassButton("Finalizar", 24, delegate {
                            try
                            {
                                Process target = Process.GetProcessById(pid);
                                target.Kill();
                                listProcessesFull.Children.Remove(rowWrap);
                                ShowToast("Encerrado", name + " foi finalizado.", true);
                            }
                            catch { ShowToast("Protegido", "Processo exige Modo Administrador.", false); }
                        }, false);
                        btnKill.HorizontalAlignment = HorizontalAlignment.Right;

                        Grid.SetColumn(c1, 0); Grid.SetColumn(c2, 1); Grid.SetColumn(c3, 2); Grid.SetColumn(btnKill, 3);
                        row.Children.Add(c1); row.Children.Add(c2); row.Children.Add(c3); row.Children.Add(btnKill);
                        rowWrap.Child = row;
                        listProcessesFull.Children.Add(rowWrap);
                    }
                });
            });
        }

        private void LoadStartupFullList()
        {
            if (listStartupFull == null) return;
            listStartupFull.Children.Clear();
            List<StartupEntryItem> entries = SystemEngine.GetStartupEntries();

            if (entries.Count == 0)
            {
                listStartupFull.Children.Add(new TextBlock { Text = "Nenhum item de inicialização encontrado.", Foreground = ApplePalette.BrushGray, FontSize = 12 });
                return;
            }

            foreach (StartupEntryItem e in entries)
            {
                StartupEntryItem item = e;
                Border b = CreateGlassRowBorder();
                Grid g = new Grid();
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(110) });
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(95) });

                StackPanel info = new StackPanel();
                info.Children.Add(new TextBlock { Text = item.Name, FontSize = 12, FontWeight = FontWeights.SemiBold, Foreground = ApplePalette.BrushWhite });
                info.Children.Add(new TextBlock { Text = item.Command, FontSize = 9.5, Foreground = ApplePalette.BrushGray, TextTrimming = TextTrimming.CharacterEllipsis });
                Grid.SetColumn(info, 0);
                g.Children.Add(info);

                TextBlock src = new TextBlock { Text = item.Source, FontSize = 10, Foreground = ApplePalette.BrushSilver, HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 10, 0) };
                Grid.SetColumn(src, 1);
                g.Children.Add(src);

                Button btnRem = CreateGlassButton(item.CanDelete ? "Desativar" : "Admin", 24, delegate {
                    if (!item.CanDelete) { ShowToast("Requer Admin", "Entradas HKLM exigem Modo Administrador.", false); return; }
                    if (SystemEngine.RemoveStartupEntry(item))
                    {
                        LoadStartupFullList();
                        ShowToast("Removido", item.Name + " removido da inicialização.", true);
                    }
                }, false);
                btnRem.HorizontalAlignment = HorizontalAlignment.Right;
                Grid.SetColumn(btnRem, 2);
                g.Children.Add(btnRem);

                b.Child = g;
                listStartupFull.Children.Add(b);
            }
        }

        private void KillNonEssentialApps()
        {
            string[] targets = new string[] { "EpicGamesLauncher", "UnrealCEFSubProcess", "EADesktop", "EALocalHostSvc", "DubbingAI", "Spotify", "WhatsApp", "OneDrive", "Teams", "Cortana", "YourPhone" };
            int killed = 0;
            foreach (string t in targets)
            {
                try
                {
                    Process[] ps = Process.GetProcessesByName(t);
                    foreach (Process p in ps) { try { p.Kill(); killed++; } catch { } }
                }
                catch { }
            }
            LoadProcessesFullList();
            UpdateMetrics();
            ShowToast("Apps Encerrados", string.Format("{0} processos não-essenciais finalizados.", killed), true);
        }

        // =========================================================================
        // VIEW 7: AJUSTES & SOBRE
        // =========================================================================
        private Grid BuildView7_Settings()
        {
            Grid view = new Grid();
            view.RowDefinitions.Add(new RowDefinition { Height = new GridLength(60) });
            view.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

            StackPanel spTitle = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            spTitle.Children.Add(new TextBlock { Text = "Ajustes", FontSize = 20, FontWeight = FontWeights.SemiBold, Foreground = ApplePalette.BrushWhite });
            spTitle.Children.Add(new TextBlock { Text = "Preferências persistentes do PC Booster Pro e atalhos do sistema.", FontSize = 11.5, Foreground = ApplePalette.BrushGray, Margin = new Thickness(0, 2, 0, 0) });
            Grid.SetRow(spTitle, 0);
            view.Children.Add(spTitle);

            ScrollViewer scroller = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
            StackPanel stack = new StackPanel { Margin = new Thickness(0, 4, 8, 10) };

            Border card = CreateModernCard(false);
            card.Padding = new Thickness(18);
            card.Margin = new Thickness(0, 0, 0, 10);
            StackPanel content = new StackPanel();

            chkSetStartup = CreateSettingsToggle("Iniciar automaticamente com o Windows", appSettings.StartWithWindows);
            chkSetCs2Prio = CreateSettingsToggle("Elevar prioridade do Counter-Strike 2 (Acima do Normal)", appSettings.AutoBoostCs2Priority);
            chkSetPowerPlan = CreateSettingsToggle("Ativar melhor plano de energia de Alto Desempenho durante o Boost", appSettings.ForceHighPerfPowerPlan);
            chkSetClearRam = CreateSettingsToggle("Esvaziar RAM inativa ao executar Super Boost", appSettings.ClearRamOnBoost);
            chkSetFlushDns = CreateSettingsToggle("Renovar cache DNS durante o Super Boost", appSettings.FlushDnsOnBoost);
            chkSetKillBloat = CreateSettingsToggle("Fechar launchers não-essenciais durante o Boost", appSettings.KillBloatOnBoost);

            content.Children.Add(chkSetStartup);
            content.Children.Add(chkSetCs2Prio);
            content.Children.Add(chkSetPowerPlan);
            content.Children.Add(chkSetClearRam);
            content.Children.Add(chkSetFlushDns);
            content.Children.Add(chkSetKillBloat);

            Button btnSaveCfg = CreatePrimaryAppleButton("Salvar Preferências", 34, delegate {
                appSettings.StartWithWindows = chkSetStartup.IsChecked == true;
                appSettings.AutoBoostCs2Priority = chkSetCs2Prio.IsChecked == true;
                appSettings.ForceHighPerfPowerPlan = chkSetPowerPlan.IsChecked == true;
                appSettings.ClearRamOnBoost = chkSetClearRam.IsChecked == true;
                appSettings.FlushDnsOnBoost = chkSetFlushDns.IsChecked == true;
                appSettings.KillBloatOnBoost = chkSetKillBloat.IsChecked == true;
                appSettings.Save();
                ShowToast("Preferências Salvas", "Suas configurações foram gravadas.", true);
            });
            btnSaveCfg.HorizontalAlignment = HorizontalAlignment.Left;
            btnSaveCfg.Margin = new Thickness(0, 14, 0, 18);
            content.Children.Add(btnSaveCfg);

            content.Children.Add(new TextBlock { Text = "Atalhos do Sistema", FontSize = 13, FontWeight = FontWeights.SemiBold, Foreground = ApplePalette.BrushWhite, Margin = new Thickness(0, 0, 0, 10) });

            WrapPanel btnRow = new WrapPanel();
            Button b1 = CreateGlassButton("Modo de Jogo", 30, delegate { try { Process.Start("ms-settings:gaming-gamemode"); } catch { } }, false);
            b1.Margin = new Thickness(0, 0, 8, 8);
            Button b2 = CreateGlassButton("Taxa de Atualização (Hz)", 30, delegate { try { Process.Start("ms-settings:display-advanced"); } catch { } }, false);
            b2.Margin = new Thickness(0, 0, 8, 8);
            Button b3 = CreateGlassButton("Elementos Gráficos", 30, delegate { try { Process.Start("ms-settings:display-advancedgraphics"); } catch { } }, false);
            b3.Margin = new Thickness(0, 0, 8, 8);
            Button b4 = CreateGlassButton("Apps de Inicialização", 30, delegate { try { Process.Start("ms-settings:startupapps"); } catch { } }, false);
            b4.Margin = new Thickness(0, 0, 8, 8);
            btnRow.Children.Add(b1); btnRow.Children.Add(b2); btnRow.Children.Add(b3); btnRow.Children.Add(b4);
            content.Children.Add(btnRow);

            card.Child = content;
            stack.Children.Add(card);

            Border aboutCard = CreateModernCard(true);
            aboutCard.Padding = new Thickness(18);
            StackPanel abSp = new StackPanel();
            abSp.Children.Add(new TextBlock { Text = "PC Booster Pro Studio 2.0 — Liquid Glass Edition", FontSize = 14.5, FontWeight = FontWeights.SemiBold, Foreground = ApplePalette.BrushWhite });
            abSp.Children.Add(new TextBlock { Text = "Privilégio: " + (SystemEngine.IsAdministrator() ? "Administrador" : "Usuário Padrão"), FontSize = 11, Foreground = ApplePalette.BrushSilver, Margin = new Thickness(0, 4, 0, 6) });
            abSp.Children.Add(new TextBlock { Text = "Interface minimalista em Liquid Glass monocromático (#F2F2F2 • #BFBFBF • #8C8C8C • #404040 • #000000) aliada a otimização real de Windows, jogos, CS2, limpeza profunda e hardware.", FontSize = 11, Foreground = ApplePalette.BrushGray, TextWrapping = TextWrapping.Wrap });
            aboutCard.Child = abSp;
            stack.Children.Add(aboutCard);

            scroller.Content = stack;
            Grid.SetRow(scroller, 1);
            view.Children.Add(scroller);

            viewPanels.Add(view);
            return view;
        }

        private CheckBox CreateSettingsToggle(string label, bool defChecked)
        {
            return new CheckBox
            {
                Content = label,
                IsChecked = defChecked,
                Foreground = ApplePalette.BrushWhite,
                FontSize = 12,
                Margin = new Thickness(0, 7, 0, 7)
            };
        }
    }
}
