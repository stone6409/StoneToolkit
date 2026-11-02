namespace StoneToolkit.WpfControl
{
    /// <summary>
    /// HSV（色相 Hue、饱和度 Saturation、明度 Value）颜色表示。
    /// </summary>
    internal struct HsvColor
    {
        public double H;
        public double S;
        public double V;

        public HsvColor(double h, double s, double v)
        {
            H = h;
            S = s;
            V = v;
        }
    }
}
