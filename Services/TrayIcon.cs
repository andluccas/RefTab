using System.Drawing;
using Microsoft.Win32;
using WinForms = System.Windows.Forms;

namespace RefTab.Services
{
    /// <summary>
    /// Ícone na área de notificação (bandeja) do Windows, no estilo do OneDrive:
    /// clique esquerdo abre/fecha o painel; clique direito mostra o menu.
    /// </summary>
    public sealed class TrayIcon : IDisposable
    {
        private const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
        private const string RunValue = "RefTab";

        private readonly WinForms.NotifyIcon _icon;
        private readonly MainWindow _window;
        private readonly WinForms.ToolStripMenuItem _pinItem;
        private readonly WinForms.ToolStripMenuItem _startupItem;

        public TrayIcon(MainWindow window, Icon icon, Action exit)
        {
            _window = window;

            var openItem = new WinForms.ToolStripMenuItem("Abrir tabelas", null, (_, _) => _window.ShowFlyout())
            {
                Font = new Font(WinForms.Control.DefaultFont, FontStyle.Bold)
            };
            _pinItem = new WinForms.ToolStripMenuItem("Manter aberto", null, (_, _) => TogglePin());
            _startupItem = new WinForms.ToolStripMenuItem("Iniciar com o Windows", null, (_, _) => ToggleStartup())
            {
                Checked = IsStartupEnabled()
            };

            var menu = new WinForms.ContextMenuStrip();
            menu.Items.Add(openItem);
            menu.Items.Add(_pinItem);
            menu.Items.Add(new WinForms.ToolStripSeparator());
            menu.Items.Add(_startupItem);
            menu.Items.Add(new WinForms.ToolStripSeparator());
            menu.Items.Add(new WinForms.ToolStripMenuItem("Sair", null, (_, _) => exit()));

            _icon = new WinForms.NotifyIcon
            {
                Icon = icon,
                Text = "RefTab – Tabelas NBR 6118:2026",
                ContextMenuStrip = menu,
                Visible = true
            };

            _icon.MouseClick += (_, e) =>
            {
                if (e.Button == WinForms.MouseButtons.Left)
                {
                    _window.Toggle();
                }
            };

            _window.PinnedChanged += (_, _) => _pinItem.Checked = _window.IsPinned;
        }

        public void ShowWelcome() =>
            _icon.ShowBalloonTip(
                3000,
                "RefTab está na bandeja",
                "Clique no ícone para abrir as tabelas da NBR 6118. Dica: arraste o ícone para fora do menu \"^\" para deixá-lo sempre visível.",
                WinForms.ToolTipIcon.Info);

        private void TogglePin()
        {
            _window.IsPinned = !_window.IsPinned;
            if (_window.IsPinned)
            {
                _window.ShowFlyout();
            }
        }

        private static bool IsStartupEnabled()
        {
            using var key = Registry.CurrentUser.OpenSubKey(RunKey);
            return key?.GetValue(RunValue) is string;
        }

        private void ToggleStartup()
        {
            using var key = Registry.CurrentUser.CreateSubKey(RunKey);
            if (IsStartupEnabled())
            {
                key.DeleteValue(RunValue, throwOnMissingValue: false);
            }
            else if (Environment.ProcessPath is { } exe)
            {
                key.SetValue(RunValue, $"\"{exe}\" --tray");
            }

            _startupItem.Checked = IsStartupEnabled();
        }

        public void Dispose()
        {
            _icon.Visible = false;
            _icon.Dispose();
        }
    }
}
