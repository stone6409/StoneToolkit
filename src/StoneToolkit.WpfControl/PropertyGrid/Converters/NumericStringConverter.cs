using System;
using System.ComponentModel;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace StoneToolkit.WpfControl.PropertyGrid.Converters
{
    /// <summary>
    /// 浮点数值显示转换器：把 double / float / decimal 格式化为限定位数的文本，
    /// 并把用户输入的文本解析回原类型，避免属性网格显示过多小数位。
    /// </summary>
    [ValueConversion(typeof(object), typeof(string))]
    public sealed class NumericStringConverter : IValueConverter
    {
        private readonly TypeConverter _valueConverter;

        public NumericStringConverter(Type valueType, int maxDecimalPlaces)
        {
            if (valueType == null)
            {
                throw new ArgumentNullException(nameof(valueType));
            }

            if ((maxDecimalPlaces < 0) || (maxDecimalPlaces > NumericFormat.MaxSupportedDecimalPlaces))
            {
                throw new ArgumentOutOfRangeException(nameof(maxDecimalPlaces));
            }

            ValueType = valueType;
            MaxDecimalPlaces = maxDecimalPlaces;
            _valueConverter = TypeDescriptor.GetConverter(valueType);
        }

        /// <summary>值类型（double / float / decimal），文本回写时用于还原类型。</summary>
        public Type ValueType { get; private set; }

        /// <summary>保留的最大小数位数；尾部多余的 0 会被去掉。</summary>
        public int MaxDecimalPlaces { get; private set; }

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null)
            {
                // 多选时各对象取值不一致，访问器返回 null，此处保持空白。
                return string.Empty;
            }

            double number;
            if (!TryGetDouble(value, out number))
            {
                return value.ToString();
            }

            return NumericFormat.ToText(number, MaxDecimalPlaces, NumericFormat.GetCulture(culture));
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
                // 空文本视为“不修改”，避免把 0 或 null 写进业务对象。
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

        /// <summary>按显示位数舍入，保证“所见即所存”。</summary>
        private static object RoundToType(object value, int digits)
        {
            if (value is double)
            {
                return NumericFormat.Round((double)value, digits);
            }

            if (value is float)
            {
                return (float)NumericFormat.Round((float)value, digits);
            }

            if (value is decimal)
            {
                return Math.Round((decimal)value, digits, MidpointRounding.AwayFromZero);
            }

            return value;
        }

        private static bool TryGetDouble(object value, out double result)
        {
            if (value is double)
            {
                result = (double)value;
                return true;
            }

            if (value is float)
            {
                result = (float)value;
                return true;
            }

            if (value is decimal)
            {
                result = (double)(decimal)value;
                return true;
            }

            result = 0d;
            return false;
        }
    }
}
