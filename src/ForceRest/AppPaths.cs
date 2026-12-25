using System;
using System.Diagnostics;
using System.Reflection;

namespace ForceRest
{
    /// <summary>.NET Framework 下获取当前 exe 路径的兼容实现。</summary>
    public static class AppPaths
    {
        private static string? _exePath;

        public static string ExePath
        {
            get
            {
                if (_exePath != null) return _exePath;
                try
                {
                    _exePath = Process.GetCurrentProcess().MainModule?.FileName;
                }
                catch
                {
                    // 某些宿主环境下 MainModule 不可用
                }
                if (string.IsNullOrEmpty(_exePath))
                {
                    _exePath = Assembly.GetExecutingAssembly().Location;
                }
                return _exePath;
            }
        }
    }
}
