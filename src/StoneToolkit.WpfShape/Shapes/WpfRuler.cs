using StoneToolkit.WpfShape.Types;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace StoneToolkit.WpfShape.Shapes
{
    public class WpfRuler : Shape
    {
        public WpfRuler()
        {
        }

        protected override Geometry DefiningGeometry
        {
            get
            {
                Rect rect = GetRenderRect();

                if (rect.Width <= 0d || rect.Height <= 0d)
                {
                    return Geometry.Empty;
                }

                return new RectangleGeometry(rect);
            }
        }

        /// <summary>
        /// 形状矩形：由当前尺寸实时计算。
        /// <para>
        /// 不内缩描边：标尺按 <c>0..Width</c> / <c>0..Height</c> 全幅绘制刻度线，
        /// 几何仅用于包围盒与命中测试，故与绘制区域保持一致。
        /// </para>
        /// <para>
        /// 不使用缓存字段：WPF 会在 <see cref="OnRender"/> 之外的测量阶段读取
        /// <see cref="DefiningGeometry"/>，缓存字段会导致尺寸变化后仍按旧矩形计算。
        /// </para>
        /// </summary>
        private Rect GetRenderRect()
        {
            double width = Width;
            double height = Height;

            if (double.IsNaN(width) || double.IsInfinity(width))
            {
                width = ActualWidth;
            }

            if (double.IsNaN(height) || double.IsInfinity(height))
            {
                height = ActualHeight;
            }

            return new Rect(0d, 0d, System.Math.Max(width, 0d), System.Math.Max(height, 0d));
        }

        public static readonly DependencyProperty OrientationProperty =
            DependencyProperty.Register("Orientation", typeof(Orientation), typeof(WpfRuler),
                new FrameworkPropertyMetadata(Orientation.Vertical, FrameworkPropertyMetadataOptions.AffectsRender));


        public Orientation Orientation
        {
            get
            {
                return (Orientation)GetValue(OrientationProperty);
            }
            set
            {
                SetValue(OrientationProperty, value);
            }
        }


        public static readonly DependencyProperty MinValueProperty =
            DependencyProperty.Register("MinValue", typeof(double), typeof(WpfRuler),
                new FrameworkPropertyMetadata(0d, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender));

        public double MinValue
        {
            get
            {
                return (double)GetValue(MinValueProperty);
            }
            set
            {
                SetValue(MinValueProperty, value);
            }
        }

        public static readonly DependencyProperty MaxValueProperty =
            DependencyProperty.Register("MaxValue", typeof(double), typeof(WpfRuler),
                new FrameworkPropertyMetadata(100d, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender));

        public double MaxValue
        {
            get
            {
                return (double)GetValue(MaxValueProperty);
            }
            set
            {
                SetValue(MaxValueProperty, value);
            }
        }

        public static readonly DependencyProperty MajorTickCountProperty =
            DependencyProperty.Register("MajorTickCount", typeof(int), typeof(WpfRuler),
                new FrameworkPropertyMetadata(11, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender));

        public int MajorTickCount
        {
            get
            {
                return (int)GetValue(MajorTickCountProperty);
            }
            set
            {
                SetValue(MajorTickCountProperty, value);
            }
        }

        public static readonly DependencyProperty MinorTickCountProperty =
            DependencyProperty.Register("MinorTickCount", typeof(int), typeof(WpfRuler),
                new FrameworkPropertyMetadata(4, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender));

        public int MinorTickCount
        {
            get
            {
                return (int)GetValue(MinorTickCountProperty);
            }
            set
            {
                SetValue(MinorTickCountProperty, value);
            }
        }

        public static readonly DependencyProperty ShowScaleLabelProperty =
            DependencyProperty.Register("ShowScaleLabel", typeof(bool), typeof(WpfRuler),
                new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender));

        public bool ShowScaleLabel
        {
            get
            {
                return (bool)GetValue(ShowScaleLabelProperty);
            }
            set
            {
                SetValue(ShowScaleLabelProperty, value);
            }
        }

        public static readonly DependencyProperty TickSideProperty =
            DependencyProperty.Register("TickSide", typeof(TickSide), typeof(WpfRuler),
                new FrameworkPropertyMetadata(TickSide.LeftOrBottom, FrameworkPropertyMetadataOptions.AffectsRender));

        /// <summary>
        /// 刻度贴靠的矩形边。
        /// <para><see cref="TickSide.LeftOrBottom"/>：刻度贴左边（垂直）/ 下边（水平）。</para>
        /// <para><see cref="TickSide.RightOrTop"/>：刻度贴右边（垂直）/ 上边（水平）。</para>
        /// <para>刻度恒朝矩形内部延伸，刻度值恒贴在刻度对边。</para>
        /// </summary>
        public TickSide TickSide
        {
            get
            {
                return (TickSide)GetValue(TickSideProperty);
            }
            set
            {
                SetValue(TickSideProperty, value);
            }
        }

        public static readonly DependencyProperty DecimalDigitsProperty =
            DependencyProperty.Register("DecimalDigits", typeof(int), typeof(WpfRuler),
                new FrameworkPropertyMetadata(0, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender));

        public int DecimalDigits
        {
            get
            {
                return (int)GetValue(DecimalDigitsProperty);
            }
            set
            {
                SetValue(DecimalDigitsProperty, value);
            }
        }

        public static readonly DependencyProperty MajorTickMarkHeightProperty =
            DependencyProperty.Register("MajorTickMarkHeight", typeof(double), typeof(WpfRuler),
                new FrameworkPropertyMetadata(10d, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender));

        public double MajorTickMarkHeight
        {
            get
            {
                return (double)GetValue(MajorTickMarkHeightProperty);
            }
            set
            {
                SetValue(MajorTickMarkHeightProperty, value);
            }
        }

        public static readonly DependencyProperty MinorTickMarkHeightProperty =
            DependencyProperty.Register("MinorTickMarkHeight", typeof(double), typeof(WpfRuler),
                new FrameworkPropertyMetadata(5d, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender));

        public double MinorTickMarkHeight
        {
            get
            {
                return (double)GetValue(MinorTickMarkHeightProperty);
            }
            set
            {
                SetValue(MinorTickMarkHeightProperty, value);
            }
        }

        public static readonly DependencyProperty LineColorProperty =
            DependencyProperty.Register("LineColor", typeof(Color), typeof(WpfRuler),
                new FrameworkPropertyMetadata(Colors.Black, FrameworkPropertyMetadataOptions.AffectsRender));

        public Color LineColor
        {
            get
            {
                return (Color)GetValue(LineColorProperty);
            }
            set
            {
                SetValue(LineColorProperty, value);
            }
        }

        public static readonly DependencyProperty MajorTickMarkColorProperty =
            DependencyProperty.Register("MajorTickMarkColor", typeof(Color), typeof(WpfRuler),
                new FrameworkPropertyMetadata(Colors.Black, FrameworkPropertyMetadataOptions.AffectsRender));

        public Color MajorTickMarkColor
        {
            get
            {
                return (Color)GetValue(MajorTickMarkColorProperty);
            }
            set
            {
                SetValue(MajorTickMarkColorProperty, value);
            }
        }

        public static readonly DependencyProperty MinorTickMarkColorProperty =
            DependencyProperty.Register("MinorTickMarkColor", typeof(Color), typeof(WpfRuler),
                new FrameworkPropertyMetadata(Colors.Black, FrameworkPropertyMetadataOptions.AffectsRender));

        public Color MinorTickMarkColor
        {
            get
            {
                return (Color)GetValue(MinorTickMarkColorProperty);
            }
            set
            {
                SetValue(MinorTickMarkColorProperty, value);
            }
        }

        #region Font

        public static readonly DependencyProperty FontProperty =
            DependencyProperty.Register("Font", typeof(Font), typeof(WpfRuler),
                new FrameworkPropertyMetadata(new Font(), FrameworkPropertyMetadataOptions.AffectsRender));

        public Font Font
        {
            get
            {
                return (Font)GetValue(FontProperty);
            }
            set
            {
                SetValue(FontProperty, value);
            }
        }

        #endregion

        #region LabelColor

        public static readonly DependencyProperty LabelColorProperty =
            DependencyProperty.Register("LabelColor", typeof(Color), typeof(WpfRuler),
                new FrameworkPropertyMetadata(Colors.Black, FrameworkPropertyMetadataOptions.AffectsRender));

        public Color LabelColor
        {
            get
            {
                return (Color)GetValue(LabelColorProperty);
            }
            set
            {
                SetValue(LabelColorProperty, value);
            }
        }

        #endregion

        protected override void OnRender(DrawingContext drawingContext)
        {
            Brush brush = new SolidColorBrush(LabelColor);
            Pen linePen = new Pen(new SolidColorBrush(LineColor), 1);
            Typeface typeface = new Typeface(Font.FontFamily, Font.FontStyle, Font.FontWeight, FontStretches.Normal);
            NumberFormatInfo numberInfo = new NumberFormatInfo();
            numberInfo.NumberDecimalDigits = DecimalDigits;

            double range = MaxValue - MinValue;
            int majorTickIntervalCount = MajorTickCount - 1;
            Pen majorTickPen = new Pen(new SolidColorBrush(MajorTickMarkColor), 1);
            int minorTickIntervalCount = MinorTickCount + 1;
            Pen minorTickPen = new Pen(new SolidColorBrush(MinorTickMarkColor), 1);

            // 刻度恒朝矩形内部延伸，刻度值恒贴在刻度对边，故只有一个自由度：
            // 由 TickSide 决定刻度贴哪条边（LeftOrBottom = 垂直贴左、水平贴下；RightOrTop = 垂直贴右、水平贴上）。
            bool tickOnLeftOrBottom = TickSide == TickSide.LeftOrBottom;
            bool labelOnLeftOrBottom = !tickOnLeftOrBottom;

            if (Orientation == Orientation.Horizontal)
            {
                double datumY = tickOnLeftOrBottom ? Height - HalfStroke : HalfStroke;
                double tickSign = tickOnLeftOrBottom ? -1d : 1d;

                drawingContext.DrawLine(linePen, new Point(0d, datumY), new Point(Width, datumY));

                for (int i = 0; i < MajorTickCount; i++)
                {
                    double x = (double)i / majorTickIntervalCount * Width;

                    if (ShowScaleLabel)
                    {
                        double value = (double)i / majorTickIntervalCount * range + MinValue;
                        string text = value.ToString("N", numberInfo);
                        FormattedText formattedText = new FormattedText(text, CultureInfo.CurrentCulture, FlowDirection.LeftToRight, typeface, Font.FontSize, brush, 1);
                        formattedText.TextAlignment = TextAlignment.Center;

                        double labelY = labelOnLeftOrBottom
                            ? Height - formattedText.Height
                            : 0d;

                        drawingContext.DrawText(formattedText, new Point(x, Clamp(labelY, 0d, Height - formattedText.Height)));
                    }

                    drawingContext.DrawLine(majorTickPen, new Point(x, datumY), new Point(x, datumY + tickSign * MajorTickMarkHeight));

                    if (i < MajorTickCount - 1)
                    {
                        for (int j = 1; j <= MinorTickCount; j++)
                        {
                            double minorX = x + (double)j / (majorTickIntervalCount * minorTickIntervalCount) * Width;

                            drawingContext.DrawLine(minorTickPen, new Point(minorX, datumY), new Point(minorX, datumY + tickSign * MinorTickMarkHeight));
                        }
                    }
                }
            }
            else
            {
                FormattedText maxFormattedText = new FormattedText(MaxValue.ToString("N", numberInfo), CultureInfo.CurrentCulture, FlowDirection.LeftToRight, typeface, Font.FontSize, brush, 1);
                Size maxLabelSize = new Size(maxFormattedText.Width + 2, maxFormattedText.Height + 2);
                double datumX = tickOnLeftOrBottom ? HalfStroke : Width - HalfStroke;
                double tickSign = tickOnLeftOrBottom ? 1d : -1d;

                drawingContext.DrawLine(linePen, new Point(datumX, 0d), new Point(datumX, Height));

                for (int i = 0; i < MajorTickCount; i++)
                {
                    double y = (double)i / majorTickIntervalCount * Height;

                    if (ShowScaleLabel)
                    {
                        double value = (double)i / majorTickIntervalCount * range + MinValue;
                        string text = value.ToString("N", numberInfo);
                        FormattedText formattedText = new FormattedText(text, CultureInfo.CurrentCulture, FlowDirection.LeftToRight, typeface, Font.FontSize, brush, 1);
                        formattedText.TextAlignment = labelOnLeftOrBottom ? TextAlignment.Left : TextAlignment.Right;

                        double labelX = labelOnLeftOrBottom ? 0d : Width;
                        labelX = labelOnLeftOrBottom
                            ? Clamp(labelX, 0d, Width - formattedText.Width)
                            : Clamp(labelX, formattedText.Width, Width);

                        drawingContext.DrawText(formattedText, new Point(labelX, y - maxLabelSize.Height / 2));
                    }

                    drawingContext.DrawLine(majorTickPen, new Point(datumX, y), new Point(datumX + tickSign * MajorTickMarkHeight, y));

                    if (i < MajorTickCount - 1)
                    {
                        for (int j = 1; j <= MinorTickCount; j++)
                        {
                            double minorY = y + (double)j / (majorTickIntervalCount * minorTickIntervalCount) * Height;

                            drawingContext.DrawLine(minorTickPen, new Point(datumX, minorY), new Point(datumX + tickSign * MinorTickMarkHeight, minorY));
                        }
                    }
                }
            }
        }

        /// <summary>
        /// 轴线描边宽度的一半，用于把贴边绘制的轴线完整落在矩形内。
        /// </summary>
        private const double HalfStroke = 0.5d;

        private static double Clamp(double value, double min, double max)
        {
            if (max < min)
            {
                max = min;
            }

            if (value < min)
            {
                return min;
            }

            if (value > max)
            {
                return max;
            }

            return value;
        }
    }
}
