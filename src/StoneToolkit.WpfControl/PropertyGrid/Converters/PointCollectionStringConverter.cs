using System;
using System.ComponentModel;
using System.Globalization;
using System.Text;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace StoneToolkit.WpfControl.PropertyGrid.Converters
{
    /// <summary>
    /// 点集显示转换器：把 PointCollection 的每个分量格式化为限定位数的文本，
    /// 并把用户输入的文本解析回 PointCollection，避免属性网格显示过多小数位。
    /// <para>文本格式与 WPF 原生一致："x1,y1 x2,y2 ..."。</para>
    /// </summary>
    [ValueConversion(typeof(PointCollection), typeof(string))]
    public sealed class PointCollectionStringConverter : IValueConverter
    {
        private readonly TypeConverter _valueConverter;

        public PointCollectionStringConverter(int maxDecimalPlaces)
        {
            if ((maxDecimalPlaces < 0) || (maxDecimalPlaces > NumericFormat.MaxSupportedDecimalPlaces))
            {
                throw new ArgumentOutOfRangeException(nameof(maxDecimalPlaces));
            }

            MaxDecimalPlaces = maxDecimalPlaces;
            _valueConverter = TypeDescriptor.GetConverter(typeof(PointCollection));
        }

        /// <summary>每个分量保留的最大小数位数；尾部多余的 0 会被去掉。</summary>
        public int MaxDecimalPlaces { get; private set; }

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            PointCollection points = value as PointCollection;
            if (points == null)
            {
                // 多选时各对象取值不一致，访问器返回 null，此处保持空白。
                return string.Empty;
            }

            CultureInfo effectiveCulture = NumericFormat.GetCulture(culture);
            StringBuilder builder = new StringBuilder();

            for (int index = 0; index < points.Count; index++)
            {
                if (index > 0)
                {
                    // 点之间用空格分隔，与 WPF PointCollectionConverter 保持一致。
                    builder.Append(' ');
                }

                builder.Append(NumericFormat.ToText(points[index].X, MaxDecimalPlaces, effectiveCulture))
                    .Append(',')
                    .Append(NumericFormat.ToText(points[index].Y, MaxDecimalPlaces, effectiveCulture));
            }

            return builder.ToString();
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
                // 空文本视为“不修改”，避免把空集合写进业务对象。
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

            PointCollection points = parsed as PointCollection;
            if (points == null)
            {
                return Binding.DoNothing;
            }

            return RoundToCollection(points, MaxDecimalPlaces);
        }

        /// <summary>按显示位数舍入每个分量，保证“所见即所存”。</summary>
        private static PointCollection RoundToCollection(PointCollection points, int digits)
        {
            PointCollection rounded = new PointCollection(points.Count);

            for (int index = 0; index < points.Count; index++)
            {
                Point point = points[index];
                rounded.Add(new Point(
                    NumericFormat.Round(point.X, digits),
                    NumericFormat.Round(point.Y, digits)));
            }

            return rounded;
        }
    }
}
