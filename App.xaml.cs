using System.Drawing;
using System.Threading;
using System.Windows;
using RefTab.Services;

namespace RefTab
{
    public partial class App : System.Windows.Application
    {
        private const string MutexName = "RefTab.SingleInstance";
        private const string ShowEventName = "RefTab.ShowFlyout";

        private Mutex? _mutex;
        private EventWaitHandle? _showEvent;
        private TrayIcon? _tray;

        protected override void OnStartup(StartupEventArgs e)
        {
            try
            {
                base.OnStartup(e);

                // Instância única: se já estiver rodando, pede para a instância existente abrir o painel.
                _mutex = new Mutex(true, MutexName, out var isFirstInstance);
                if (!isFirstInstance)
                {
                    if (EventWaitHandle.TryOpenExisting(ShowEventName, out var existing))
                    {
                        existing.Set();
                        existing.Dispose();
                    }

                    Shutdown();
                    return;
                }

                ShutdownMode = ShutdownMode.OnExplicitShutdown;

                var window = new MainWindow();
                _tray = new TrayIcon(window, LoadIcon(), ExitApp);

                _showEvent = new EventWaitHandle(false, EventResetMode.AutoReset, ShowEventName);
                var listener = new Thread(() =>
                {
                    while (_showEvent.WaitOne())
                    {
                        Dispatcher.BeginInvoke(window.ShowFlyout);
                    }
                })
                {
                    IsBackground = true
                };
                listener.Start();

                // Iniciado com o Windows (--tray): fica só na bandeja. Aberto manualmente: mostra o painel.
                if (e.Args.Contains("--tray", StringComparer.OrdinalIgnoreCase))
                {
                    _tray.ShowWelcome();
                }
                else
                {
                    window.ShowFlyout();
                }
            }
            catch (Exception ex)
            {
                // show error and ensure we don't silently exit
                MessageBox.Show(ex.ToString(), "Startup error", MessageBoxButton.OK, MessageBoxImage.Error);
                Shutdown();
            }
        }

        private static Icon LoadIcon()
        {
            var resource = GetResourceStream(new Uri("pack://application:,,,/Logos.ico"));
            return resource is not null
                ? new Icon(resource.Stream, System.Windows.Forms.SystemInformation.SmallIconSize)
                : SystemIcons.Application;
        }

        private void ExitApp()
        {
            _tray?.Dispose();
            _tray = null;
            Shutdown();
        }

        protected override void OnExit(ExitEventArgs e)
        {
            _tray?.Dispose();
            if (_mutex is not null)
            {
                try
                {
                    _mutex.ReleaseMutex();
                }
                catch (ApplicationException)
                {
                    // mutex não pertence a esta instância
                }

                _mutex.Dispose();
            }

            base.OnExit(e);
        }
    }
}
