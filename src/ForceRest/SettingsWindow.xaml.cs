using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace ForceRest
{
    public partial class SettingsWindow : Window
    {
        private readonly BreakScheduler _scheduler;

        public SettingsWindow(BreakScheduler scheduler)
        {
            InitializeComponent();
            Icon = AppIcon.GetSource();
            _scheduler = scheduler;
            LoadConfig();
        }

        private void LoadConfig()
        {
            var c = _scheduler.Config;
            ModeCombo.SelectedIndex = c.Mode == ScheduleMode.Interval ? 0 : 1;
            IntervalBox.Text = c.IntervalMinutes.ToString();
            BreakBox.Text = Math.Max(1, Math.Max(1, c.BreakSeconds) / 60).ToString();
            ChallengeCombo.SelectedIndex = Math.Max(0, Math.Min(2, c.ChallengeLevel));
            EnabledCheck.IsChecked = c.Enabled;
            AutoStartCheck.IsChecked = c.AutoStart;
            TimesList.Items.Clear();
            foreach (var t in c.FixedTimes) TimesList.Items.Add(t);
            UpdateModeVisibility();
        }

        private void UpdateModeVisibility()
        {
            bool interval = ModeCombo.SelectedIndex == 0;
            IntervalPanel.Visibility = interval ? Visibility.Visible : Visibility.Collapsed;
            FixedPanel.Visibility = interval ? Visibility.Collapsed : Visibility.Visible;
        }

        private void OnModeChanged(object sender, SelectionChangedEventArgs e)
        {
            if (IntervalPanel != null) UpdateModeVisibility();
        }

        private void OnAddTime(object sender, RoutedEventArgs e)
        {
            var text = TimeBox.Text.Trim();
            if (!TimeSpan.TryParse(text, out var t) || t.TotalHours >= 24 || t < TimeSpan.Zero)
            {
                MessageBox.Show("时间格式不正确，请输入如 10:30（24小时制）。", "强制休息",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            var normalized = t.ToString(@"hh\:mm");
            if (TimesList.Items.Cast<string>().Contains(normalized))
            {
                MessageBox.Show("该时间点已存在。", "强制休息",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            TimesList.Items.Add(normalized);
            TimeBox.Text = "";
        }

        private void OnRemoveTime(object sender, RoutedEventArgs e)
        {
            if (TimesList.SelectedItem is string selected)
            {
                TimesList.Items.Remove(selected);
            }
        }

        private void OnSave(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(IntervalBox.Text.Trim(), out int interval) || interval < 1 || interval > 1440)
            {
                MessageBox.Show("间隔分钟数需在 1 ~ 1440 之间。", "强制休息",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!int.TryParse(BreakBox.Text.Trim(), out int breakMinutes) || breakMinutes < 1 || breakMinutes > 120)
            {
                MessageBox.Show("休息时长需在 1 ~ 120 分钟之间。", "强制休息",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var fixedTimes = TimesList.Items.Cast<string>().ToList();
            if (ModeCombo.SelectedIndex == 1 && fixedTimes.Count == 0)
            {
                MessageBox.Show("固定时间模式下至少添加一个时间点。", "强制休息",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var config = new RestConfig
            {
                Mode = ModeCombo.SelectedIndex == 0 ? ScheduleMode.Interval : ScheduleMode.FixedTimes,
                IntervalMinutes = interval,
                FixedTimes = fixedTimes,
                BreakSeconds = breakMinutes * 60,
                ChallengeLevel = ChallengeCombo.SelectedIndex,
                Enabled = EnabledCheck.IsChecked == true,
                AutoStart = AutoStartCheck.IsChecked == true,
                Configured = true
            };

            try
            {
                config.ApplyAutoStart();
            }
            catch (Exception ex)
            {
                MessageBox.Show("设置开机自启失败：" + ex.Message, "强制休息",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }

            config.Save();
            _scheduler.ReloadConfig(config);
            MessageBox.Show("设置已保存。", "强制休息",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void OnRestNow(object sender, RoutedEventArgs e) => _scheduler.TriggerNow();

        private void OnClose(object sender, RoutedEventArgs e) => Close();
    }
}
