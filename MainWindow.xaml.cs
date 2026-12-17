using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Animation;

namespace RefTab
{
    /// <summary>
    /// Painel flutuante (flyout) que abre junto à área de notificação, no estilo do OneDrive:
    /// clique no ícone da bandeja para abrir/fechar; clicar fora ou Esc oculta o painel.
    /// </summary>
    public partial class MainWindow : Window
    {
        private const double PreferredWidth = 1000;
        private const double PreferredHeight = 780;

        /// <summary>Zoom compartilhado (recurso "Zoom" do XAML) aplicado ao conteúdo das seções e à busca.</summary>
        private System.Windows.Media.ScaleTransform ZoomTransform => (System.Windows.Media.ScaleTransform)Resources["Zoom"];
        private const double MinZoom = 0.8;
        private const double MaxZoom = 1.5;
        private const double EdgeGap = 0; // a margem do RootBorder já afasta o painel da barra de tarefas
        private const double SlideOffset = 24;
        private static readonly Duration AnimationDuration = TimeSpan.FromMilliseconds(180);

        private enum TaskbarEdge { Bottom, Top, Left, Right }

        private DateTime _lastHiddenAt = DateTime.MinValue;
        private bool _isOpen;
        private bool _isPinned;
        private bool _modalOpen;
        private readonly Services.Settings _settings = Services.Settings.Load();

        private ViewModels.MainViewModel Vm => (ViewModels.MainViewModel)DataContext;

        public MainWindow()
        {
            Controls.Theme.Apply(_settings.Escuro); // pincéis precisam existir antes do XAML
            InitializeComponent();
            DataContext = new ViewModels.MainViewModel();
            ThemeButton.IsChecked = _settings.Escuro;
            UpdateThemeButton();

            ApplyZoom(_settings.Zoom);
            if (_settings.Aba >= 0 && _settings.Aba < Tabs.Items.Count)
            {
                Tabs.SelectedIndex = _settings.Aba;
            }

            // Ctrl + roda do mouse: zoom
            PreviewMouseWheel += (_, e) =>
            {
                if (Keyboard.Modifiers == ModifierKeys.Control)
                {
                    ApplyZoom(ZoomTransform.ScaleX + (e.Delta > 0 ? 0.1 : -0.1));
                    e.Handled = true;
                }
            };

            Deactivated += (_, _) =>
            {
                if (!_isPinned && !_modalOpen)
                {
                    HideFlyout();
                }
            };

            PreviewKeyDown += (_, e) =>
            {
                if (e.Key == Key.Escape)
                {
                    // Esc limpa a busca primeiro; depois oculta o painel.
                    if (Vm.Buscando)
                    {
                        Vm.Busca = "";
                    }
                    else
                    {
                        HideFlyout();
                    }

                    e.Handled = true;
                }
                else if (e.Key == Key.F && Keyboard.Modifiers == ModifierKeys.Control)
                {
                    SearchBox.Focus();
                    SearchBox.SelectAll();
                    e.Handled = true;
                }
            };
        }

        public bool IsOpen => _isOpen;

        public bool IsPinned
        {
            get => _isPinned;
            set
            {
                _isPinned = value;
                if (PinButton.IsChecked != value)
                {
                    PinButton.IsChecked = value;
                }

                PinnedChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        public event EventHandler? PinnedChanged;

        /// <summary>Alterna o painel. Chamado no clique do ícone da bandeja.</summary>
        public void Toggle()
        {
            if (_isOpen)
            {
                HideFlyout();
                return;
            }

            // Clicar no ícone com o painel aberto primeiro desativa a janela (que se oculta);
            // ignora o clique logo em seguida para não reabrir imediatamente.
            if ((DateTime.Now - _lastHiddenAt).TotalMilliseconds < 300)
            {
                return;
            }

            ShowFlyout();
        }

        public void ShowFlyout()
        {
            if (_isOpen)
            {
                Activate();
                return;
            }

            var edge = PlaceNearTray();
            _isOpen = true;

            Show();
            Activate();
            Focus();

            var (fromX, fromY) = edge switch
            {
                TaskbarEdge.Top => (0.0, -SlideOffset),
                TaskbarEdge.Left => (-SlideOffset, 0.0),
                TaskbarEdge.Right => (SlideOffset, 0.0),
                _ => (0.0, SlideOffset)
            };

            var ease = new CubicEase { EasingMode = EasingMode.EaseOut };
            SlideTransform.BeginAnimation(System.Windows.Media.TranslateTransform.XProperty, new DoubleAnimation(fromX, 0, AnimationDuration) { EasingFunction = ease });
            SlideTransform.BeginAnimation(System.Windows.Media.TranslateTransform.YProperty, new DoubleAnimation(fromY, 0, AnimationDuration) { EasingFunction = ease });
            RootBorder.BeginAnimation(OpacityProperty, new DoubleAnimation(0, 1, AnimationDuration));
        }

        public void HideFlyout()
        {
            if (!_isOpen)
            {
                return;
            }

            _isOpen = false;
            _lastHiddenAt = DateTime.Now;

            var fade = new DoubleAnimation(1, 0, TimeSpan.FromMilliseconds(120));
            fade.Completed += (_, _) =>
            {
                if (!_isOpen)
                {
                    Hide();
                }
            };
            RootBorder.BeginAnimation(OpacityProperty, fade);
        }

        /// <summary>
        /// Posiciona o painel no canto da área de trabalho junto à área de notificação,
        /// detectando em qual borda está a barra de tarefas (inferior, superior, esquerda ou direita).
        /// Usa SystemParameters (em DIPs), então funciona com qualquer escala de DPI.
        /// </summary>
        private TaskbarEdge PlaceNearTray()
        {
            var work = SystemParameters.WorkArea;
            var screenW = SystemParameters.PrimaryScreenWidth;

            TaskbarEdge edge;
            if (work.Left > 0)
            {
                edge = TaskbarEdge.Left;
            }
            else if (work.Top > 0)
            {
                edge = TaskbarEdge.Top;
            }
            else if (work.Right < screenW)
            {
                edge = TaskbarEdge.Right;
            }
            else
            {
                edge = TaskbarEdge.Bottom; // padrão (também quando a barra se oculta automaticamente)
            }

            Width = Math.Min(PreferredWidth, work.Width);
            Height = Math.Min(PreferredHeight, work.Height);

            // A área de notificação fica no canto inferior direito (barra inferior/direita),
            // inferior esquerdo (barra à esquerda) ou superior direito (barra superior).
            Left = edge == TaskbarEdge.Left ? work.Left + EdgeGap : work.Right - Width - EdgeGap;
            Top = edge == TaskbarEdge.Top ? work.Top + EdgeGap : work.Bottom - Height - EdgeGap;
            return edge;
        }

        private void Header_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            // Permite arrastar o painel quando estiver fixado.
            if (_isPinned && e.ButtonState == MouseButtonState.Pressed)
            {
                DragMove();
            }
        }

        private void PinButton_Changed(object sender, RoutedEventArgs e)
        {
            var pinned = PinButton.IsChecked == true;
            if (pinned != _isPinned)
            {
                IsPinned = pinned;
            }
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e) => HideFlyout();

        // ------------------------------------------------------------------ Navegação, busca e zoom
        private void TabItem_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            // Clicar numa seção do menu sai da busca.
            if (Vm.Buscando)
            {
                Vm.Busca = "";
            }
        }

        private void Tabs_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (e.Source != Tabs)
            {
                return; // eventos de controles internos (DataGrid etc.) também sobem até aqui
            }

            _settings.Aba = Tabs.SelectedIndex;
            _settings.Save();
        }

        private void LimparBusca_Click(object sender, RoutedEventArgs e)
        {
            Vm.Busca = "";
            SearchBox.Focus();
        }

        private void ThemeButton_Changed(object sender, RoutedEventArgs e)
        {
            var dark = ThemeButton.IsChecked == true;
            if (dark != Controls.Theme.Dark)
            {
                Controls.Theme.Apply(dark);
            }

            UpdateThemeButton();
            if (_settings.Escuro != dark)
            {
                _settings.Escuro = dark;
                _settings.Save();
            }
        }

        private void UpdateThemeButton()
        {
            var dark = Controls.Theme.Dark;
            ThemeButton.Content = dark ? "\uE706" : "\uE708"; // sol / lua
            ThemeButton.ToolTip = dark ? "Modo claro" : "Modo escuro";
        }

        private void ExpandirTudo_Click(object sender, RoutedEventArgs e) => Controls.RefTableView.ExpandAll(true);

        private void RecolherTudo_Click(object sender, RoutedEventArgs e) => Controls.RefTableView.ExpandAll(false);

        private void ZoomIn_Click(object sender, RoutedEventArgs e) => ApplyZoom(ZoomTransform.ScaleX + 0.1);

        private void ZoomOut_Click(object sender, RoutedEventArgs e) => ApplyZoom(ZoomTransform.ScaleX - 0.1);

        private void ApplyZoom(double zoom)
        {
            zoom = Math.Round(Math.Clamp(zoom, MinZoom, MaxZoom), 1);
            ZoomTransform.ScaleX = zoom;
            ZoomTransform.ScaleY = zoom;
            ZoomLabel.Text = $"{zoom * 100:0}%";
            if (Math.Abs(_settings.Zoom - zoom) > 0.001)
            {
                _settings.Zoom = zoom;
                _settings.Save();
            }
        }

        /// <summary>Abre um diálogo sem que o painel se oculte ao perder o foco.</summary>
        private T Modal<T>(Func<T> show)
        {
            _modalOpen = true;
            try
            {
                return show();
            }
            finally
            {
                _modalOpen = false;
                Activate();
            }
        }

        private void Info(string text) =>
            Modal(() => MessageBox.Show(this, text, "RefTab", MessageBoxButton.OK, MessageBoxImage.Information));

        // ------------------------------------------------------------------ Quantitativo
        private void ColarQuantitativo_Click(object sender, RoutedEventArgs e) => ColarQuantitativo();

        private void ColarQuantitativo()
        {
            if (!Clipboard.ContainsText())
            {
                Info("A área de transferência não contém texto. Copie as linhas (φ, Q, comp. em cm) no Excel.");
                return;
            }

            var n = Vm.Quantitativo.Colar(Clipboard.GetText());
            if (n == 0)
            {
                Info("Nenhuma linha reconhecida. Formato esperado por linha: φ, Q, comp. (cm) — ou N, φ, Q, comp. como na planilha.");
            }
        }

        private void QuantGrid_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            // Ctrl+V fora do modo de edição cola linhas do Excel.
            if (e.Key == Key.V && Keyboard.Modifiers == ModifierKeys.Control && e.OriginalSource is not TextBox)
            {
                ColarQuantitativo();
                e.Handled = true;
            }
        }

        private void CopiarResumo_Click(object sender, RoutedEventArgs e)
        {
            var texto = Vm.Quantitativo.ResumoTexto;
            if (string.IsNullOrEmpty(texto))
            {
                Info("Preencha a tabela de ferros primeiro.");
                return;
            }

            Clipboard.SetText(texto);
        }

        // ------------------------------------------------------------------ Renomeador
        private void EscolherPasta_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new Microsoft.Win32.OpenFolderDialog { Title = "Pasta com os arquivos a renomear" };
            if (Modal(() => dialog.ShowDialog(this)) == true)
            {
                Vm.Renomeador.Pasta = dialog.FolderName;
            }
        }

        private void AtualizarPasta_Click(object sender, RoutedEventArgs e) => Vm.Renomeador.Carregar();

        private void Renomear_Click(object sender, RoutedEventArgs e)
        {
            var r = Vm.Renomeador;
            if (r.Alterados == 0)
            {
                Info("Nenhum arquivo com nome novo diferente do atual.");
                return;
            }

            var confirm = Modal(() => MessageBox.Show(this,
                $"Renomear {r.Alterados} arquivo(s) em\n{r.Pasta}?\n\nArquivos existentes não serão sobrescritos.",
                "Renomear arquivos", MessageBoxButton.YesNo, MessageBoxImage.Question));
            if (confirm == MessageBoxResult.Yes)
            {
                r.Renomear();
            }
        }

        private void CopiarComandos_Click(object sender, RoutedEventArgs e)
        {
            var comandos = Vm.Renomeador.Comandos();
            if (string.IsNullOrEmpty(comandos))
            {
                Info("Nenhum comando para gerar.");
                return;
            }

            Clipboard.SetText(comandos);
            Info("Comandos \"ren\" copiados. Cole no cmd aberto na pasta dos arquivos.");
        }
    }
}
