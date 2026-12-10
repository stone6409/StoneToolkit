using System.Windows.Media;

namespace StoneToolkit.WpfControl
{
    /// <summary>
    /// 调色板中的颜色项，包含颜色值、英文原名与中文显示名。
    /// </summary>
    public class ColorItem
    {
        public Color? Color { get; set; }

        /// <summary>英文原名（系统色名 / WPF 已知色名 / 十六进制字符串），供代码使用。</summary>
        public string Name { get; set; }

        /// <summary>中文显示名，供界面绑定使用；未收录的名称回退为英文原名。</summary>
        public string DisplayName
        {
            get
            {
                return ColorNameLocalizer.ToChinese(Name);
            }
        }

        public ColorItem(Color? color, string name)
        {
            Color = color;
            Name = name;
        }

        public override bool Equals(object obj)
        {
            ColorItem colorItem = obj as ColorItem;
            if (colorItem == null)
            {
                return false;
            }

            return colorItem.Color.Equals(Color) && colorItem.Name.Equals(Name);
        }

        public override int GetHashCode()
        {
            return Color.GetHashCode() ^ Name.GetHashCode();
        }
    }
}
