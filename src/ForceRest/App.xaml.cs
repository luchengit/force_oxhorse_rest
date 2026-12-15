using System.Threading;
using System.Windows;

namespace ForceRest
{
    public partial class App : Application
    {
        private static Mutex? _mutex;
        private TrayIconManager? _tray;
        private BreakScheduler? _scheduler;
        private BreakOverlay? _overlay;

        protected override void OnStartup(StartupEventArgs e)
        {
            _mutex = new Mutex(true, "ForceRest_SingleInstance_Mutex", out bool createdNew);
            if (!createdNew)
            {
                MessageBox.Show("强制休息程序已经在运行了。", "强制休息",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                Shutdown();
                return;
            }

            base.OnStartup(e);

            var config = RestConfig.Load();
            _scheduler = new BreakScheduler(config);
            _scheduler.BreakRequested += OnBreakRequested;
            _scheduler.Start();

            _tray = new TrayIconManager(_scheduler, () => ShowSettings(), () => Shutdown());
            _tray.Initialize();

            if (!config.Configured)
            {
                ShowSettings();
            }
        }

        private void OnBreakRequested()
        {
            Dispatcher.Invoke(() =>
            {
                if (_overlay != null) return;
                _overlay = new BreakOverlay(_scheduler!.Config);
                _overlay.Closed += (s, e) =>
                {
                    _overlay = null;
                    _scheduler!.OnBreakFinished();
                };
                _overlay.Show();
                _overlay.Activate();
            });
        }

        private void ShowSettings()
        {
            Dispatcher.Invoke(() =>
            {
                var win = new SettingsWindow(_scheduler!);
                win.Show();
                win.Activate();
            });
        }

        protected override void OnExit(ExitEventArgs e)
        {
            _tray?.Dispose();
            _mutex?.Dispose();
            base.OnExit(e);
        }
    }
}
