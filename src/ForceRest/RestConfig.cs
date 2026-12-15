using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Microsoft.Win32;

namespace ForceRest
{
    public enum ScheduleMode
    {
        Interval = 0,
        FixedTimes = 1
    }

    public class RestConfig
    {
        public ScheduleMode Mode { get; set; } = ScheduleMode.Interval;
        public int IntervalMinutes { get; set; } = 60;
        public List<string> FixedTimes { get; set; } = new() { "10:30", "15:30" };
        public int BreakSeconds { get; set; } = 300;
        /// <summary>0=普通 1=困难 2=地狱</summary>
        public int ChallengeLevel { get; set; } = 1;
        public bool Enabled { get; set; } = true;
        public bool AutoStart { get; set; }
        public bool Configured { get; set; }

        private static string Dir =>
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "ForceRest");

        private static string FilePath => Path.Combine(Dir, "config.json");

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            WriteIndented = true
        };

        public static RestConfig Load()
        {
            try
            {
                if (File.Exists(FilePath))
                {
                    var json = File.ReadAllText(FilePath);
                    return JsonSerializer.Deserialize<RestConfig>(json) ?? new RestConfig();
                }
            }
            catch
            {
                // 配置损坏时使用默认值
            }
            return new RestConfig();
        }

        public void Save()
        {
            Directory.CreateDirectory(Dir);
            File.WriteAllText(FilePath, JsonSerializer.Serialize(this, JsonOptions));
        }

        public void ApplyAutoStart()
        {
            const string runKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
            const string valueName = "ForceRest";
            using var key = Registry.CurrentUser.OpenSubKey(runKey, true);
            if (key == null) return;
            if (AutoStart && !string.IsNullOrEmpty(Environment.ProcessPath))
            {
                key.SetValue(valueName, $"\"{Environment.ProcessPath}\"");
            }
            else
            {
                key.DeleteValue(valueName, false);
            }
        }
    }
}
