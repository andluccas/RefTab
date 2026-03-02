using System;
using System.Drawing;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Animation;
using System.Windows.Threading;
using WinForms = System.Windows.Forms;

namespace RefTab
{
    public partial class MainWindow : Window
    {
        private const double VisibleMargin = 5;
        private const int MonitorIntervalMs = 100;
        private const int CloseMargin = 200;
        private const int ExpandAnimationMs = 300;

        private readonly double _panelWidth;
        private readonly DispatcherTimer _monitorTimer;
        private bool _isExpanded;

        public MainWindow()
        {
            InitializeComponent();

            Width = 820;
            Height = 620;
            _panelWidth = Width;

            // Start collapsed, leaving a thin strip visible at the left edge.
            Left = -_panelWidth + VisibleMargin;
            Top = (SystemParameters.PrimaryScreenHeight - Height) / 2;
            DataContext = new ViewModels.MainViewModel();

            _monitorTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(MonitorIntervalMs) };
            _monitorTimer.Tick += MonitorTimer_Tick;
            _monitorTimer.Start();

            Expand();
        }

        private void MonitorTimer_Tick(object? sender, EventArgs e)
        {
            if (WinForms.Control.MouseButtons != WinForms.MouseButtons.None)
            {
                return;
            }

            var cursor = WinForms.Cursor.Position;
            var closeRect = BuildExpandedCloseRect();
            var currentRect = new Rectangle((int)Left, (int)Top, (int)Width, (int)Height);

            if (currentRect.Contains(cursor))
            {
                Expand();
            }
            else if (!closeRect.Contains(cursor))
            {
                Collapse();
            }
        }

        // Route wheel movement from inner grids to the main scroll area.
        private void DataGrid_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
        {
            MainScrollViewer.ScrollToVerticalOffset(MainScrollViewer.VerticalOffset - e.Delta);
            e.Handled = true;
        }

        private Rectangle BuildExpandedCloseRect()
        {
            return new Rectangle(
                0 - CloseMargin,
                (int)Top - CloseMargin,
                (int)Width + CloseMargin * 2,
                (int)Height + CloseMargin * 2);
        }

        private void Expand()
        {
            if (_isExpanded)
            {
                return;
            }

            AnimateLeft(Left, 0);
            _isExpanded = true;
        }

        private void Collapse()
        {
            if (!_isExpanded)
            {
                return;
            }

            AnimateLeft(Left, -_panelWidth + VisibleMargin);
            _isExpanded = false;
        }

        private void AnimateLeft(double from, double to)
        {
            var animation = new DoubleAnimation(from, to, TimeSpan.FromMilliseconds(ExpandAnimationMs))
            {
                EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut }
            };

            BeginAnimation(LeftProperty, animation);
        }
    }
}
