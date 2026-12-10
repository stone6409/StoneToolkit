using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Windows.Media;

namespace StoneToolkit.WpfControl
{
    /// <summary>
    /// 颜色相关的工具方法：已知颜色/系统颜色字典、颜色名称解析、颜色字符串格式化、RGB 与 HSV 互转。
    /// </summary>
    internal static class ColorUtilities
    {
        public static readonly Dictionary<string, Color> KnownColors = GetKnownColors();

        public static readonly Dictionary<string, Color> SystemColors = GetSystemColors();

        /// <summary>
        /// 系统色名的固定匹配顺序（与 <see cref="GetSystemColors"/> 的插入顺序一致）。
        /// <para>
        /// <see cref="Dictionary{TKey,TValue}"/> 的枚举顺序未定义，且多个系统色可能取值相同
        /// （如浅色主题下 Window / Menu / HighlightText 都是纯白），
        /// 因此必须用显式顺序匹配，保证结果确定。
        /// </para>
        /// </summary>
        private static readonly string[] SystemColorOrder = new string[]
        {
            "Window",
            "ScrollBar",
            "MenuText",
            "MenuHighlight",
            "MenuBar",
            "Menu",
            "InfoText",
            "Info",
            "InactiveCaptionText",
            "InactiveCaption",
            "InactiveBorder",
            "HotTrack",
            "HighlightText",
            "Highlight",
            "GrayText",
            "GradientInactiveCaption",
            "GradientActiveCaption",
            "Desktop",
            "ControlText",
            "ControlLightLight",
            "ControlLight",
            "ControlDarkDark",
            "ControlDark",
            "Control",
            "AppWorkspace",
            "ActiveCaptionText",
            "ActiveCaption",
            "WindowFrame",
            "WindowText",
        };

        /// <summary>
        /// WPF 已知色名（<see cref="Colors"/>）的固定匹配顺序，取自反射属性顺序，保证结果确定。
        /// </summary>
        private static readonly string[] KnownColorOrder = GetKnownColorOrder();

        /// <summary>
        /// 颜色的英文原名。
        /// <para>
        /// 匹配优先级：WPF 已知色（White / Black / Red …）→ 系统色（Window / MenuHighlight …）→ 十六进制字符串。
        /// 已知色优先是因为系统色名是「主题角色名」（如 WindowText），用它给用户选的颜色命名会误导；
        /// 系统色仅作为没有同名标准色时的兜底。
        /// </para>
        /// </summary>
        public static string GetColorName(this Color color)
        {
            string colorName = FindKnownColorName(color);

            if (string.IsNullOrEmpty(colorName))
            {
                colorName = FindSystemColorName(color);
            }

            if (string.IsNullOrEmpty(colorName))
            {
                colorName = color.ToString();
            }

            return colorName;
        }

        private static string FindKnownColorName(Color color)
        {
            for (int i = 0; i < KnownColorOrder.Length; i++)
            {
                string name = KnownColorOrder[i];

                Color knownColor;
                if (KnownColors.TryGetValue(name, out knownColor) && knownColor.Equals(color))
                {
                    return name;
                }
            }

            return null;
        }

        private static string FindSystemColorName(Color color)
        {
            for (int i = 0; i < SystemColorOrder.Length; i++)
            {
                string name = SystemColorOrder[i];

                Color systemColor;
                if (SystemColors.TryGetValue(name, out systemColor) && systemColor.Equals(color))
                {
                    return name;
                }
            }

            return null;
        }

        /// <summary>
        /// 颜色的中文显示名：先取英文原名，再经 <see cref="ColorNameLocalizer"/> 转换。
        /// <para>英文原名请继续使用 <see cref="GetColorName"/>。</para>
        /// </summary>
        public static string GetColorDisplayName(this Color color)
        {
            return ColorNameLocalizer.ToChinese(color.GetColorName());
        }

        public static string FormatColorString(string stringToFormat, bool isUsingAlphaChannel)
        {
            if (!isUsingAlphaChannel && (stringToFormat.Length == 9))
            {
                return stringToFormat.Remove(1, 2);
            }

            return stringToFormat;
        }

        private static Dictionary<string, Color> GetKnownColors()
        {
            PropertyInfo[] colorProperties = typeof(Colors).GetProperties(BindingFlags.Static | BindingFlags.Public);
            return colorProperties.ToDictionary(p => p.Name, p => (Color)p.GetValue(null, null));
        }

        private static string[] GetKnownColorOrder()
        {
            PropertyInfo[] colorProperties = typeof(Colors).GetProperties(BindingFlags.Static | BindingFlags.Public);
            string[] names = new string[colorProperties.Length];

            for (int i = 0; i < colorProperties.Length; i++)
            {
                names[i] = colorProperties[i].Name;
            }

            return names;
        }

        private static Dictionary<string, Color> GetSystemColors()
        {
            Dictionary<string, Color> systemColorsMap = new Dictionary<string, Color>();
            systemColorsMap.Add("Window", System.Windows.SystemColors.WindowColor);
            systemColorsMap.Add("ScrollBar", System.Windows.SystemColors.ScrollBarColor);
            systemColorsMap.Add("MenuText", System.Windows.SystemColors.MenuTextColor);
            systemColorsMap.Add("MenuHighlight", System.Windows.SystemColors.MenuHighlightColor);
            systemColorsMap.Add("MenuBar", System.Windows.SystemColors.MenuBarColor);
            systemColorsMap.Add("Menu", System.Windows.SystemColors.MenuColor);
            systemColorsMap.Add("InfoText", System.Windows.SystemColors.InfoTextColor);
            systemColorsMap.Add("Info", System.Windows.SystemColors.InfoColor);
            systemColorsMap.Add("InactiveCaptionText", System.Windows.SystemColors.InactiveCaptionTextColor);
            systemColorsMap.Add("InactiveCaption", System.Windows.SystemColors.InactiveCaptionColor);
            systemColorsMap.Add("InactiveBorder", System.Windows.SystemColors.InactiveBorderColor);
            systemColorsMap.Add("HotTrack", System.Windows.SystemColors.HotTrackColor);
            systemColorsMap.Add("HighlightText", System.Windows.SystemColors.HighlightTextColor);
            systemColorsMap.Add("Highlight", System.Windows.SystemColors.HighlightColor);
            systemColorsMap.Add("GrayText", System.Windows.SystemColors.GrayTextColor);
            systemColorsMap.Add("GradientInactiveCaption", System.Windows.SystemColors.GradientInactiveCaptionColor);
            systemColorsMap.Add("GradientActiveCaption", System.Windows.SystemColors.GradientActiveCaptionColor);
            systemColorsMap.Add("Desktop", System.Windows.SystemColors.DesktopColor);
            systemColorsMap.Add("ControlText", System.Windows.SystemColors.ControlTextColor);
            systemColorsMap.Add("ControlLightLight", System.Windows.SystemColors.ControlLightLightColor);
            systemColorsMap.Add("ControlLight", System.Windows.SystemColors.ControlLightColor);
            systemColorsMap.Add("ControlDarkDark", System.Windows.SystemColors.ControlDarkDarkColor);
            systemColorsMap.Add("ControlDark", System.Windows.SystemColors.ControlDarkColor);
            systemColorsMap.Add("Control", System.Windows.SystemColors.ControlColor);
            systemColorsMap.Add("AppWorkspace", System.Windows.SystemColors.AppWorkspaceColor);
            systemColorsMap.Add("ActiveCaptionText", System.Windows.SystemColors.ActiveCaptionTextColor);
            systemColorsMap.Add("ActiveCaption", System.Windows.SystemColors.ActiveCaptionColor);
            systemColorsMap.Add("WindowFrame", System.Windows.SystemColors.WindowFrameColor);
            systemColorsMap.Add("WindowText", System.Windows.SystemColors.WindowTextColor);

            return systemColorsMap;
        }

        public static HsvColor ConvertRgbToHsv(int r, int g, int b)
        {
            double delta, min;
            double h = 0, s, v;

            min = Math.Min(Math.Min(r, g), b);
            v = Math.Max(Math.Max(r, g), b);
            delta = v - min;

            if (v == 0.0)
            {
                s = 0;
            }
            else
            {
                s = delta / v;
            }

            if (s == 0)
            {
                h = 0.0;
            }
            else
            {
                if (r == v)
                {
                    h = (g - b) / delta;
                }
                else if (g == v)
                {
                    h = 2 + ((b - r) / delta);
                }
                else if (b == v)
                {
                    h = 4 + ((r - g) / delta);
                }

                h *= 60;
                if (h < 0.0)
                {
                    h = h + 360;
                }
            }

            return new HsvColor
            {
                H = h,
                S = s,
                V = v / 255
            };
        }

        public static Color ConvertHsvToRgb(double h, double s, double v)
        {
            double r = 0, g = 0, b = 0;

            if (s == 0)
            {
                r = v;
                g = v;
                b = v;
            }
            else
            {
                int i;
                double f, p, q, t;

                if (h == 360)
                {
                    h = 0;
                }
                else
                {
                    h = h / 60;
                }

                i = (int)Math.Truncate(h);
                f = h - i;

                p = v * (1.0 - s);
                q = v * (1.0 - (s * f));
                t = v * (1.0 - (s * (1.0 - f)));

                switch (i)
                {
                    case 0:
                        {
                            r = v;
                            g = t;
                            b = p;
                            break;
                        }
                    case 1:
                        {
                            r = q;
                            g = v;
                            b = p;
                            break;
                        }
                    case 2:
                        {
                            r = p;
                            g = v;
                            b = t;
                            break;
                        }
                    case 3:
                        {
                            r = p;
                            g = q;
                            b = v;
                            break;
                        }
                    case 4:
                        {
                            r = t;
                            g = p;
                            b = v;
                            break;
                        }
                    default:
                        {
                            r = v;
                            g = p;
                            b = q;
                            break;
                        }
                }
            }

            return Color.FromArgb(255, (byte)Math.Round(r * 255), (byte)Math.Round(g * 255), (byte)Math.Round(b * 255));
        }

        /// <summary>
        /// 生成饱和度与明度均为 1、色相覆盖 0~360 的颜色列表，用于色相光谱条。
        /// </summary>
        public static List<Color> GenerateHsvSpectrum()
        {
            List<Color> colorsList = new List<Color>();
            int hStep = 60;

            for (int h = 0; h < 360; h += hStep)
            {
                colorsList.Add(ConvertHsvToRgb(h, 1, 1));
            }

            colorsList.Add(ConvertHsvToRgb(0, 1, 1));

            return colorsList;
        }
    }
}
