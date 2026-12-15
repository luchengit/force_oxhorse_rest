using System;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace ForceRest
{
    public static class AppIcon
    {
        private static ImageSource? _source;

        /// <summary>从当前 exe 提取应用图标作为窗口图标。</summary>
        public static ImageSource? GetSource()
        {
            if (_source != null) return _source;
            try
            {
                if (!string.IsNullOrEmpty(Environment.ProcessPath))
                {
                    using var icon = System.Drawing.Icon.ExtractAssociatedIcon(Environment.ProcessPath);
                    if (icon != null)
                    {
                        _source = Imaging.CreateBitmapSourceFromHIcon(
                            icon.Handle, Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions());
                        _source.Freeze();
                    }
                }
            }
            catch
            {
                // 图标提取失败不影响主流程
            }
            return _source;
        }
    }
}
