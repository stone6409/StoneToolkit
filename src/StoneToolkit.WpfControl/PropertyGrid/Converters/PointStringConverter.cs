using System;
using System.ComponentModel;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace StoneToolkit.WpfControl.PropertyGrid.Converters
{
    /// <summary>
    /// 二维数值显示转换器：把 Point / Size / Vector 的每个分量格式化为限定位数的文本，
    /// 并把用户输入的文本解析回原类型，避免属性网格显示过多小数位。
    /// </summary>
    [ValueConversion(typeof(object), typeof(string))]
    public sealed class PointStringConverter : IValueConverter
    {
        private readonly TypeConverter _valueConverter;

        public PointStringConverter(Type valueType, int maxDecimalPlaces)
        {
            if (valueType == null)
            {
                throw new ArgumentNullException(nameof(valueType));
            }

            if (!IsSupported(valueType))
            {
                throw new ArgumentException("仅支持 Point、Size 与 Vector。", nameof(valueType));
            }

            if ((maxDecimalPlaces < 0) || (maxDecimalPlaces > NumericFormat.MaxSupportedDecimalPlaces))
            {
                throw new ArgumentOutOfRangeException(nameof(maxDecimalPlaces));
            }

            ValueType = valueType;
            MaxDecimalPlaces = maxDecimalPlaces;
            _valueConverter = TypeDescriptor.GetConverter(valueType);
        }

        /// <summary>值类型（Point / Size / Vector），文本回写时用于还原类型。</summary>
        public Type ValueType { get; private set; }

        /// <summary>每个分量保留的最大小数位数；尾部多余的 0 会被去掉。</summary>
        public int MaxDecimalPlaces { get; private set; }

        /// <summary>是否为支持分量化格式的类型。</summary>
        public static bool IsSupported(Type type)
        {
            return (type == typeof(Point)) || (type == typeof(Size)) || (type == typeof(Vector));
        }

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null)
            {
                // 多选时各对象取值不一致，访问器返回 null，此处保持空白。
                return string.Empty;
            }

            double first;
            double second;
            if (!TryGetComponents(value, out first, out second))
            {
                return value.ToString();
            }

            CultureInfo effectiveCulture = NumericFormat.GetCulture(culture);

            // 与 WPF 原生 Point/Size/Vector 的文本格式保持一致（逗号分隔、无空格）。
            return NumericFormat.ToText(first, MaxDecimalPlaces, effectiveCulture)
                + ","
                + NumericFormat.ToText(second, MaxDecimalPlaces, effectiveCulture);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            string text = value as string;
            if (text == null)
            {
                return Binding.DoNothing;
            }

            text = text.Trim();
            if (text.Length == 0)
            {
                // 空文本视为“不修改”，避免把零值写进业务对象。
                return Binding.DoNothing;
            }

            object parsed;
            try
            {
                parsed = _valueConverter.ConvertFromString(null, NumericFormat.GetCulture(culture), text);
            }
            catch (Exception)
            {
                // 输入不合法时放弃本次提交，保留用户输入继续修改。
                return Binding.DoNothing;
            }

            if (parsed == null)
            {
                return Binding.DoNothing;
            }

            return RoundToType(parsed, MaxDecimalPlaces);
        }

        /// <summary>按显示位数舍入每个分量，保证“所见即所存”。</summary>
        private static object RoundToType(object value, int digits)
        {
            double first;
            double second;
            if (!TryGetComponents(value, out first, out second))
            {
                return value;
            }

            first = NumericFormat.Round(first, digits);
            second = NumericFormat.Round(second, digits);

            if (value is Point)
            {
                return new Point(first, second);
            }

            if (value is Size)
            {
                return new Size(first, second);
            }

            return new Vector(first, second);
        }

        private static bool TryGetComponents(object value, out double first, out double second)
        {
            if (value is Point)
            {
                Point point = (Point)value;
                first = point.X;
                second = point.Y;
                return true;
            }

            if (value is Size)
            {
                Size size = (Size)value;
                first = size.Width;
                second = size.Height;
                return true;
            }

            if (value is Vector)
            {
                Vector vector = (Vector)value;
                first = vector.X;
                second = vector.Y;
                return true;
            }

            first = 0d;
            second = 0d;
            return false;
        }
    }
}
