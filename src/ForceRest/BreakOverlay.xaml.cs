using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Threading;

namespace ForceRest
{
    public partial class BreakOverlay : Window
    {
        private readonly DispatcherTimer _tick;
        private int _remaining;
        private bool _allowClose;
        private (string Question, long Answer) _challenge;

        public BreakOverlay(RestConfig config)
        {
            InitializeComponent();
            Icon = AppIcon.GetSource();

            _remaining = Math.Max(10, config.BreakSeconds);
            _challenge = MathChallenge.Generate(config.ChallengeLevel);
            QuestionText.Text = _challenge.Question;
            // 矩阵等长题目用小一号字体
            if (_challenge.Question.IndexOf('\n') >= 0 || _challenge.Question.Length > 40)
                QuestionText.FontSize = 22;
            UpdateCountdown();

            _tick = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
            _tick.Tick += OnTick;
        }

        protected override void OnSourceInitialized(EventArgs e)
        {
            base.OnSourceInitialized(e);

            // 覆盖整个虚拟屏幕（含所有显示器）
            Left = SystemParameters.VirtualScreenLeft;
            Top = SystemParameters.VirtualScreenTop;
            Width = SystemParameters.VirtualScreenWidth;
            Height = SystemParameters.VirtualScreenHeight;

            // 不在 Alt+Tab 列表中出现，防止误切走
            var hwnd = new WindowInteropHelper(this).Handle;
            int exStyle = GetWindowLong(hwnd, GWL_EXSTYLE);
            SetWindowLong(hwnd, GWL_EXSTYLE, exStyle | WS_EX_TOOLWINDOW);
        }

        protected override void OnContentRendered(EventArgs e)
        {
            base.OnContentRendered(e);
            Activate();
            AnswerBox.Focus();
            _tick.Start();
        }

        private void OnTick(object? sender, EventArgs e)
        {
            _remaining--;
            if (_remaining <= 0)
            {
                Finish();
                return;
            }
            UpdateCountdown();
            UpdateTopmostState();
        }

        /// <summary>
        /// 任务管理器在前台时主动让位（取消置顶、不抢焦点），
        /// 保证急事时用户可以打开任务管理器结束本程序；任务管理器退出后自动恢复覆盖。
        /// </summary>
        private void UpdateTopmostState()
        {
            var hwnd = new WindowInteropHelper(this).Handle;
            bool taskManagerForeground = IsTaskManagerForeground();

            if (taskManagerForeground)
            {
                SetWindowPos(hwnd, HwndNotTopmost, 0, 0, 0, 0,
                    SwpNoSize | SwpNoMove | SwpNoActivate);
            }
            else
            {
                SetWindowPos(hwnd, HwndTopmost, 0, 0, 0, 0,
                    SwpNoSize | SwpNoMove | SwpNoActivate);
                if (!IsActive) Activate();
            }
        }

        private static bool IsTaskManagerForeground()
        {
            var fg = GetForegroundWindow();
            if (fg == IntPtr.Zero) return false;
            GetWindowThreadProcessId(fg, out uint pid);
            try
            {
                using var proc = Process.GetProcessById((int)pid);
                return string.Equals(proc.ProcessName, "Taskmgr", StringComparison.OrdinalIgnoreCase);
            }
            catch
            {
                return false;
            }
        }

        private void UpdateCountdown() =>
            CountdownText.Text = $"剩余时间 {TimeSpan.FromSeconds(_remaining):mm\\:ss}";

        private void OnSolve(object sender, RoutedEventArgs e)
        {
            var input = AnswerBox.Text.Trim().Replace(",", "").Replace("，", "");
            if (!long.TryParse(input, out long value) || value != _challenge.Answer)
            {
                ErrorText.Text = "答案不对，再想一会儿吧";
                return;
            }
            Finish();
        }

        private void Finish()
        {
            _tick.Stop();
            _allowClose = true;
            Close();
        }

        protected override void OnClosing(CancelEventArgs e)
        {
            // 禁止通过 Alt+F4 / 系统菜单关闭，只能等待倒计时结束或答对题目
            if (!_allowClose) e.Cancel = true;
            base.OnClosing(e);
        }

        private const int GWL_EXSTYLE = -20;
        private const int WS_EX_TOOLWINDOW = 0x80;

        private static readonly IntPtr HwndTopmost = new(-1);
        private static readonly IntPtr HwndNotTopmost = new(-2);
        private const uint SwpNoSize = 0x0001;
        private const uint SwpNoMove = 0x0002;
        private const uint SwpNoActivate = 0x0010;

        [DllImport("user32.dll")]
        private static extern int GetWindowLong(IntPtr hwnd, int index);

        [DllImport("user32.dll")]
        private static extern int SetWindowLong(IntPtr hwnd, int index, int newStyle);

        [DllImport("user32.dll")]
        private static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll")]
        private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

        [DllImport("user32.dll")]
        private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter,
            int x, int y, int cx, int cy, uint flags);
    }
}
