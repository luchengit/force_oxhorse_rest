using System;
using System.Collections.Generic;
using System.Windows.Threading;

namespace ForceRest
{
    public class BreakScheduler
    {
        public RestConfig Config { get; private set; }

        public event Action? BreakRequested;

        private readonly DispatcherTimer _timer;
        private DateTime _nextIntervalBreak;
        private readonly HashSet<string> _triggered = new();

        public BreakScheduler(RestConfig config)
        {
            Config = config;
            _timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(5) };
            _timer.Tick += (s, e) => Check();
        }

        public void Start()
        {
            ResetNext();
            _timer.Start();
        }

        public void ReloadConfig(RestConfig config)
        {
            Config = config;
            ResetNext();
        }

        public void TriggerNow() => BreakRequested?.Invoke();

        public void OnBreakFinished() => ResetNext();

        private void ResetNext() =>
            _nextIntervalBreak = DateTime.Now.AddMinutes(Math.Max(1, Config.IntervalMinutes));

        private void Check()
        {
            if (!Config.Enabled) return;

            var now = DateTime.Now;

            if (Config.Mode == ScheduleMode.Interval)
            {
                if (now >= _nextIntervalBreak)
                {
                    _nextIntervalBreak = now.AddMinutes(Math.Max(1, Config.IntervalMinutes));
                    BreakRequested?.Invoke();
                }
            }
            else
            {
                foreach (var s in Config.FixedTimes)
                {
                    if (!TimeSpan.TryParse(s, out var t)) continue;
                    if (now.TimeOfDay >= t && now.TimeOfDay < t.Add(TimeSpan.FromMinutes(1)))
                    {
                        var key = now.ToString("yyyyMMdd") + s;
                        if (_triggered.Add(key))
                        {
                            BreakRequested?.Invoke();
                            break;
                        }
                    }
                }
            }
        }
    }
}
