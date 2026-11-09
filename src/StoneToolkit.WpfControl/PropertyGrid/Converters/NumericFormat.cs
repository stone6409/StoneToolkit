using System;
using System.Globalization;

namespace StoneToolkit.WpfControl.PropertyGrid.Converters
{
    /// <summary>
    /// 数值显示格式化工具：统一小数位舍入、格式串与区域设置的处理。
    /// </summary>
    internal static class NumericFormat
    {
        /// <summary>可保留的最大小数位数（受 <see cref="Math.Round(double, int)"/> 限制）。</summary>
        internal const int MaxSupportedDecimalPlaces = 15;

        /// <summary>按指定位数四舍五入，并消除 -0。</summary>
        internal static double Round(double value, int digits)
        {
            double rounded = Math.Round(value, digits, MidpointRounding.AwayFromZero);

            // 消除 -0，避免显示成“-0”。
            return (rounded == 0d) ? 0d : rounded;
        }

        /// <summary>构造格式化文本：用 '#' 让尾部多余的 0 自动省略。</summary>
        internal static string BuildFormat(int digits)
        {
            return (digits > 0) ? "0." + new string('#', digits) : "0";
        }

        /// <summary>取实际使用的区域设置。</summary>
        internal static CultureInfo GetCulture(CultureInfo culture)
        {
            return (culture != null) ? culture : CultureInfo.CurrentCulture;
        }

        /// <summary>把 double 值格式化为显示文本；NaN 与无穷大原样输出。</summary>
        internal static string ToText(double value, int digits, CultureInfo culture)
        {
            if (double.IsNaN(value) || double.IsInfinity(value))
            {
                return value.ToString(culture);
            }

            return Round(value, digits).ToString(BuildFormat(digits), culture);
        }
    }
}
