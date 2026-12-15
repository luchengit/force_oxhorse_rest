using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace ForceRest
{
    public class TrayIconManager : IDisposable
    {
        private readonly NotifyIcon _icon;
        private readonly BreakScheduler _scheduler;
        private readonly Action _openSettings;
        private readonly Action _exitApp;
        private ToolStripMenuItem? _pauseItem;

        public TrayIconManager(BreakScheduler scheduler, Action openSettings, Action exitApp)
        {
            _scheduler = scheduler;
            _openSettings = openSettings;
            _exitApp = exitApp;

            _icon = new NotifyIcon
            {
                Text = "强制休息",
                Icon = LoadIcon(),
                Visible = true
            };

            var menu = new ContextMenuStrip();

            menu.Items.Add(new ToolStripMenuItem("设置…", null, (s, e) => _openSettings()));
            menu.Items.Add(new ToolStripMenuItem("立即休息", null, (s, e) => _scheduler.TriggerNow()));

            _pauseItem = new ToolStripMenuItem("暂停调度", null, (s, e) =>
            {
                _scheduler.Config.Enabled = !_scheduler.Config.Enabled;
                UpdatePauseItem();
            });
            menu.Items.Add(_pauseItem);

            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(new ToolStripMenuItem("退出", null, (s, e) =>
            {
                _icon.Visible = false;
                _exitApp();
            }));

            _icon.ContextMenuStrip = menu;
            _icon.DoubleClick += (s, e) => _openSettings();
        }

        public void Initialize() => UpdatePauseItem();

        private void UpdatePauseItem()
        {
            if (_pauseItem == null) return;
            bool enabled = _scheduler.Config.Enabled;
            _pauseItem.Text = enabled ? "暂停调度" : "恢复调度";
        }

        private static Icon LoadIcon()
        {
            try
            {
                if (!string.IsNullOrEmpty(Environment.ProcessPath))
                {
                    using var extracted = Icon.ExtractAssociatedIcon(Environment.ProcessPath);
                    if (extracted != null) return (Icon)extracted.Clone();
                }
            }
            catch
            {
                // 回退到绘制的默认图标
            }
            return CreateFallbackIcon();
        }

        private static Icon CreateFallbackIcon()
        {
            using var bmp = new Bitmap(32, 32);
            using (var g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.Transparent);
                using var brush = new SolidBrush(Color.FromArgb(76, 175, 80));
                g.FillEllipse(brush, 2, 2, 28, 28);
                using var pen = new Pen(Color.White, 4);
                pen.StartCap = pen.EndCap = LineCap.Round;
                g.DrawLine(pen, 10, 18, 15, 23);
                g.DrawLine(pen, 15, 23, 23, 9);
            }
            return Icon.FromHandle(bmp.GetHicon());
        }

        public void Dispose()
        {
            _icon.Visible = false;
            _icon.Dispose();
        }
    }
}
