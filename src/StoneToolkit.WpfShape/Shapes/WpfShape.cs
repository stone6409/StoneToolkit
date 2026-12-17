using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Shapes;

namespace StoneToolkit.WpfShape.Shapes
{
    public abstract class WpfShape : Shape
    {
        protected WpfShape()
        {
            RenderTransformOrigin = new Point(0.5, 0.5);
        }

        public Rect Bounds
        {
            get
            {
                return DefiningGeometry.Bounds;
            }
        }

        protected virtual void CacheDefiningGeometry()
        {

        }

        /// <summary>
        /// 参与几何内缩的描边粗细：仅在真正描边（<see cref="Shape.Stroke"/> 非空）时内缩。
        /// <para>
        /// 无描边画刷时不内缩，否则形状会凭空缩小一个 <see cref="Shape.StrokeThickness"/>，
        /// 宽或高不足描边粗细的薄形状（如 1px 宽的竖条）内缩后尺寸归零、完全不可见。
        /// </para>
        /// </summary>
        protected double GetInsetThickness()
        {
            return Stroke == null ? 0d : Math.Abs(StrokeThickness);
        }

        public Pen GetPen()
        {
            Pen pen = new Pen();
            pen.Thickness = Math.Abs(StrokeThickness);
            pen.Brush = Stroke;
            pen.StartLineCap = StrokeStartLineCap;
            pen.EndLineCap = StrokeEndLineCap;
            pen.DashCap = StrokeDashCap;
            pen.LineJoin = StrokeLineJoin;
            pen.MiterLimit = StrokeMiterLimit;

            DoubleCollection dashes = StrokeDashArray;
            double strokeDashOffset = StrokeDashOffset;
            if ((dashes != null) || (strokeDashOffset != 0.0))
            {
                pen.DashStyle = new DashStyle(dashes, strokeDashOffset);
            }

            return pen;
        }

        internal static bool IsDoubleFinite(object o)
        {
            double d = (double)o;
            return !(Double.IsInfinity(d) || Double.IsNaN(d));
        }

        internal static bool IsFillRuleValid(object valueObject)
        {
            FillRule value = (FillRule)valueObject;

            return (value == FillRule.EvenOdd) ||
                   (value == FillRule.Nonzero);
        }
    }
}
