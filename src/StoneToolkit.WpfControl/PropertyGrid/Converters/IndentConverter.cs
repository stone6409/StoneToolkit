using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace StoneToolkit.WpfControl.PropertyGrid.Converters
{
    /// <summary>
    /// 按层级计算左侧缩进，用于展示可展开属性的嵌套深度。
    /// </summary>
    public class IndentConverter : IValueConverter
    {
        /// <summary>每一级的缩进像素。</summary>
        public double Step { get; set; } = 15d;

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            int level = 0;

            if (value is int)
            {
                level = (int)value;
            }
            else if (value != null)
            {
                int parsed;
                if (int.TryParse(value.ToString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out parsed))
                {
                    level = parsed;
                }
            }

            if (level < 0)
            {
                level = 0;
            }

            return new Thickness(level * Step, 0d, 0d, 0d);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }
}
