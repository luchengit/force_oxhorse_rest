using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;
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

        private static string FilePath => Path.Combine(Dir, "config.xml");

        public static RestConfig Load()
        {
            try
            {
                if (File.Exists(FilePath))
                {
                    using var fs = File.OpenRead(FilePath);
                    return (RestConfig)new XmlSerializer(typeof(RestConfig)).Deserialize(fs);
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
            using var fs = File.Create(FilePath);
            new XmlSerializer(typeof(RestConfig)).Serialize(fs, this);
        }

        public void ApplyAutoStart()
        {
            const string runKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
            const string valueName = "ForceRest";
            using var key = Registry.CurrentUser.OpenSubKey(runKey, true);
            if (key == null) return;
            if (AutoStart && !string.IsNullOrEmpty(AppPaths.ExePath))
            {
                key.SetValue(valueName, $"\"{AppPaths.ExePath}\"");
            }
            else
            {
                key.DeleteValue(valueName, false);
            }
        }
    }
}
