using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace StoneToolkit.WpfCommon.Converters
{
    /// <summary>
    /// 将 <see cref="Color"/> 转换为 <see cref="SolidColorBrush"/>，用于颜色预览块的填充。
    /// </summary>
    [ValueConversion(typeof(Color), typeof(SolidColorBrush))]
    public sealed class ColorToSolidColorBrushConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is Color color)
            {
                return new SolidColorBrush(color);
            }

            return null;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is SolidColorBrush solidColorBrush)
            {
                return solidColorBrush.Color;
            }

            return null;
        }
    }
}
