using System;
using System.Globalization;
using System.Windows.Data;

namespace StoneToolkit.WpfCommon.Converters
{
    /// <summary>
    /// 将任意对象转换为其字符串表示；<c>null</c> 显示为 <c>(none)</c>。
    /// </summary>
    [ValueConversion(typeof(object), typeof(string))]
    public sealed class ObjectToStringConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value == null ? "(none)" : value.ToString();
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }
}
