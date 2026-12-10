using System;
using System.Collections.Generic;

namespace StoneToolkit.WpfControl
{
    /// <summary>
    /// 颜色名称本地化：把英文颜色名（系统色名 / WPF 已知色名）映射为中文显示名。
    /// <para>
    /// 字典的 <b>键始终是英文原名</b>，英文信息完整保留在代码中，
    /// 仅界面显示时经 <see cref="ToChinese"/> 转换；未收录的名称原样返回（如 <c>#FFFFFAF0</c>）。
    /// </para>
    /// </summary>
    internal static class ColorNameLocalizer
    {
        private static readonly Dictionary<string, string> ChineseNames =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                // ---- 系统颜色（SystemColors）----
                { "Window", "窗口" },
                { "WindowText", "窗口文本" },
                { "WindowFrame", "窗口框架" },
                { "ScrollBar", "滚动条" },
                { "Menu", "菜单" },
                { "MenuBar", "菜单栏" },
                { "MenuText", "菜单文本" },
                { "MenuHighlight", "菜单高亮" },
                { "Info", "提示背景" },
                { "InfoText", "提示文本" },
                { "InactiveCaption", "非活动标题栏" },
                { "InactiveCaptionText", "非活动标题文本" },
                { "InactiveBorder", "非活动边框" },
                { "HotTrack", "热跟踪" },
                { "Highlight", "高亮" },
                { "HighlightText", "高亮文本" },
                { "GrayText", "灰色文本" },
                { "GradientInactiveCaption", "非活动标题渐变" },
                { "GradientActiveCaption", "活动标题渐变" },
                { "Desktop", "桌面" },
                { "Control", "控件" },
                { "ControlText", "控件文本" },
                { "ControlLight", "控件浅色" },
                { "ControlLightLight", "控件浅亮色" },
                { "ControlDark", "控件深色" },
                { "ControlDarkDark", "控件深暗色" },
                { "AppWorkspace", "应用程序工作区" },
                { "ActiveCaption", "活动标题栏" },
                { "ActiveCaptionText", "活动标题文本" },

                // ---- WPF 已知颜色（Colors）----
                { "Transparent", "透明" },
                { "AliceBlue", "爱丽丝蓝" },
                { "AntiqueWhite", "古董白" },
                { "Aqua", "水绿" },
                { "Aquamarine", "海蓝宝石" },
                { "Azure", "天蓝" },
                { "Beige", "米色" },
                { "Bisque", "橘黄" },
                { "Black", "黑色" },
                { "BlanchedAlmond", "杏仁白" },
                { "Blue", "蓝色" },
                { "BlueViolet", "蓝紫色" },
                { "Brown", "棕色" },
                { "BurlyWood", "原木色" },
                { "CadetBlue", "军校蓝" },
                { "Chartreuse", "黄绿色" },
                { "Chocolate", "巧克力色" },
                { "Coral", "珊瑚色" },
                { "CornflowerBlue", "矢车菊蓝" },
                { "Cornsilk", "玉米丝色" },
                { "Crimson", "深红色" },
                { "Cyan", "青色" },
                { "DarkBlue", "深蓝色" },
                { "DarkCyan", "深青色" },
                { "DarkGoldenrod", "暗金菊色" },
                { "DarkGray", "深灰色" },
                { "DarkGreen", "深绿色" },
                { "DarkKhaki", "深卡其色" },
                { "DarkMagenta", "深洋红" },
                { "DarkOliveGreen", "深橄榄绿" },
                { "DarkOrange", "深橙色" },
                { "DarkOrchid", "深兰花紫" },
                { "DarkRed", "暗红色" },
                { "DarkSalmon", "深鲑鱼色" },
                { "DarkSeaGreen", "深海绿色" },
                { "DarkSlateBlue", "深石板蓝" },
                { "DarkSlateGray", "深石板灰" },
                { "DarkTurquoise", "深绿松石" },
                { "DarkViolet", "深紫罗兰" },
                { "DeepPink", "深粉色" },
                { "DeepSkyBlue", "深天蓝" },
                { "DimGray", "暗灰色" },
                { "DodgerBlue", "道奇蓝" },
                { "Firebrick", "砖红色" },
                { "FloralWhite", "花白色" },
                { "ForestGreen", "森林绿" },
                { "Fuchsia", "洋红" },
                { "Gainsboro", "亮灰色" },
                { "GhostWhite", "幽灵白" },
                { "Gold", "金色" },
                { "Goldenrod", "金菊色" },
                { "Gray", "灰色" },
                { "Green", "绿色" },
                { "GreenYellow", "黄绿色" },
                { "Honeydew", "蜜瓜色" },
                { "HotPink", "亮粉色" },
                { "IndianRed", "印度红" },
                { "Indigo", "靛青色" },
                { "Ivory", "象牙白" },
                { "Khaki", "卡其色" },
                { "Lavender", "薰衣草紫" },
                { "LavenderBlush", "薰衣草粉" },
                { "LawnGreen", "草坪绿" },
                { "LemonChiffon", "柠檬绸" },
                { "LightBlue", "浅蓝色" },
                { "LightCoral", "浅珊瑚色" },
                { "LightCyan", "浅青色" },
                { "LightGoldenrodYellow", "浅金菊黄" },
                { "LightGray", "浅灰色" },
                { "LightGreen", "浅绿色" },
                { "LightPink", "浅粉色" },
                { "LightSalmon", "浅鲑鱼色" },
                { "LightSeaGreen", "浅海绿" },
                { "LightSkyBlue", "浅天蓝" },
                { "LightSlateGray", "浅石板灰" },
                { "LightSteelBlue", "浅钢蓝" },
                { "LightYellow", "浅黄色" },
                { "Lime", "亮绿" },
                { "LimeGreen", "亮绿色" },
                { "Linen", "亚麻色" },
                { "Magenta", "品红" },
                { "Maroon", "栗色" },
                { "MediumAquamarine", "中海蓝宝石" },
                { "MediumBlue", "中蓝色" },
                { "MediumOrchid", "中兰花紫" },
                { "MediumPurple", "中紫色" },
                { "MediumSeaGreen", "中海绿" },
                { "MediumSlateBlue", "中石板蓝" },
                { "MediumSpringGreen", "中春绿" },
                { "MediumTurquoise", "中绿松石" },
                { "MediumVioletRed", "中紫罗兰红" },
                { "MidnightBlue", "午夜蓝" },
                { "MintCream", "薄荷奶油" },
                { "MistyRose", "雾玫瑰" },
                { "Moccasin", "莫卡辛色" },
                { "NavajoWhite", "纳瓦霍白" },
                { "Navy", "藏青色" },
                { "OldLace", "旧蕾丝色" },
                { "Olive", "橄榄色" },
                { "OliveDrab", "橄榄褐" },
                { "Orange", "橙色" },
                { "OrangeRed", "橙红色" },
                { "Orchid", "兰花紫" },
                { "PaleGoldenrod", "淡金菊色" },
                { "PaleGreen", "淡绿色" },
                { "PaleTurquoise", "淡绿松石" },
                { "PaleVioletRed", "淡紫罗兰红" },
                { "PapayaWhip", "木瓜色" },
                { "PeachPuff", "桃色" },
                { "Peru", "秘鲁色" },
                { "Pink", "粉色" },
                { "Plum", "李子色" },
                { "PowderBlue", "粉蓝色" },
                { "Purple", "紫色" },
                { "Red", "红色" },
                { "RosyBrown", "玫瑰褐" },
                { "RoyalBlue", "宝蓝色" },
                { "SaddleBrown", "马鞍棕" },
                { "Salmon", "鲑鱼色" },
                { "SandyBrown", "沙褐色" },
                { "SeaGreen", "海绿色" },
                { "SeaShell", "贝壳色" },
                { "Sienna", "赭色" },
                { "Silver", "银白色" },
                { "SkyBlue", "天蓝色" },
                { "SlateBlue", "石板蓝" },
                { "SlateGray", "石板灰" },
                { "Snow", "雪白色" },
                { "SpringGreen", "春绿色" },
                { "SteelBlue", "钢蓝色" },
                { "Tan", "棕褐色" },
                { "Teal", "水鸭色" },
                { "Thistle", "蓟色" },
                { "Tomato", "番茄色" },
                { "Turquoise", "绿松石" },
                { "Violet", "紫罗兰" },
                { "Wheat", "小麦色" },
                { "White", "白色" },
                { "WhiteSmoke", "烟白色" },
                { "Yellow", "黄色" },
                { "YellowGreen", "黄绿色" },
            };

        /// <summary>
        /// 把英文颜色名转换为中文显示名；未收录时原样返回（十六进制写法、自定义名称等）。
        /// </summary>
        public static string ToChinese(string englishName)
        {
            if (string.IsNullOrEmpty(englishName))
            {
                return string.Empty;
            }

            string chineseName;
            if (ChineseNames.TryGetValue(englishName, out chineseName))
            {
                return chineseName;
            }

            return englishName;
        }
    }
}
