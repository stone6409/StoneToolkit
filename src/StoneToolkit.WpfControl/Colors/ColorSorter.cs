using System;
using System.Collections;
using System.Windows.Media;

namespace StoneToolkit.WpfControl
{
    /// <summary>
    /// 按 色相 → 饱和度 → 明度 的顺序比较 <see cref="ColorItem"/>。
    /// </summary>
    internal class ColorSorter : IComparer
    {
        public int Compare(object firstItem, object secondItem)
        {
            if (firstItem == null || secondItem == null)
            {
                return -1;
            }

            ColorItem colorItem1 = (ColorItem)firstItem;
            ColorItem colorItem2 = (ColorItem)secondItem;

            if ((colorItem1.Color == null) || !colorItem1.Color.HasValue ||
                (colorItem2.Color == null) || !colorItem2.Color.HasValue)
            {
                return -1;
            }

            Color color1 = colorItem1.Color.Value;
            Color color2 = colorItem2.Color.Value;

            HsvColor hsvColor1 = ColorUtilities.ConvertRgbToHsv(color1.R, color1.G, color1.B);
            HsvColor hsvColor2 = ColorUtilities.ConvertRgbToHsv(color2.R, color2.G, color2.B);

            // Compare Hue
            double hue1 = Math.Round(hsvColor1.H, 3);
            double hue2 = Math.Round(hsvColor2.H, 3);

            if (hue1 > hue2)
            {
                return 1;
            }
            else if (hue1 < hue2)
            {
                return -1;
            }
            else
            {
                // Hue is equal, compare Saturation
                double saturation1 = Math.Round(hsvColor1.S, 3);
                double saturation2 = Math.Round(hsvColor2.S, 3);

                if (saturation1 > saturation2)
                {
                    return 1;
                }
                else if (saturation1 < saturation2)
                {
                    return -1;
                }
                else
                {
                    // Saturation is equal, compare Brightness
                    double brightness1 = Math.Round(hsvColor1.V, 3);
                    double brightness2 = Math.Round(hsvColor2.V, 3);

                    if (brightness1 > brightness2)
                    {
                        return 1;
                    }
                    else if (brightness1 < brightness2)
                    {
                        return -1;
                    }
                }
            }

            return 0;
        }
    }
}
