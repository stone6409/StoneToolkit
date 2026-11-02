using System.Windows.Media;

namespace StoneToolkit.WpfControl
{
    /// <summary>
    /// 调色板中的颜色项，包含颜色值与显示名称。
    /// </summary>
    public class ColorItem
    {
        public Color? Color { get; set; }

        public string Name { get; set; }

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
