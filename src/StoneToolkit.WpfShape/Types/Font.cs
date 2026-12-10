using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Windows;
using System.Windows.Media;

namespace StoneToolkit.WpfShape.Types
{
    public class Font : Freezable, IEquatable<Font>
    {
        public Font()
        {

        }

        protected override Freezable CreateInstanceCore()
        {
            return new Font();
        }

        #region 默认值

        /// <summary>系统默认字体族；只解析一次，作为 <see cref="FontFamilyProperty"/> 的共享默认值。</summary>
        private static readonly FontFamily DefaultFontFamily = ResolveDefaultFontFamily();

        private static FontFamily ResolveDefaultFontFamily()
        {
            try
            {
                FontFamily family = SystemFonts.MessageFontFamily;

                if (family != null)
                {
                    return family;
                }
            }
            catch (Exception)
            {
                // 无系统度量环境（如无窗口宿主）下回退；字体缺失时由 WPF 字体回退兜底
            }

            return new FontFamily("Segoe UI");
        }

        #endregion

        #region Equatable

        public static bool operator ==(Font obj1, Font obj2)
        {
            if (ReferenceEquals(obj1, obj2))
            {
                return true;
            }
            if (ReferenceEquals(obj1, null))
            {
                return false;
            }
            if (ReferenceEquals(obj2, null))
            {
                return false;
            }

            return obj1.Equals(obj2);
        }

        public static bool operator !=(Font obj1, Font obj2)
        {
            return !(obj1 == obj2);
        }

        public bool Equals(Font other)
        {
            if (ReferenceEquals(other, null))
            {
                return false;
            }
            if (ReferenceEquals(this, other))
            {
                return true;
            }

            return FontFamily.Equals(other.FontFamily)
                && FontSize.Equals(other.FontSize)
                && FontWeight.Equals(other.FontWeight)
                && FontStyle.Equals(other.FontStyle)
                && FontStretch.Equals(other.FontStretch)
                && IsStrikethrough.Equals(other.IsStrikethrough)
                && IsUnderline.Equals(other.IsUnderline);
        }

        #endregion

        #region FontFamily

        public static readonly DependencyProperty FontFamilyProperty =
            DependencyProperty.Register("FontFamily", typeof(FontFamily), typeof(Font),
                new FrameworkPropertyMetadata(DefaultFontFamily, FrameworkPropertyMetadataOptions.AffectsRender));

        public FontFamily FontFamily
        {
            get
            {
                return (FontFamily)GetValue(FontFamilyProperty);
            }
            set
            {
                SetValue(FontFamilyProperty, value);
            }
        }

        #endregion

        #region FontSize

        public static readonly DependencyProperty FontSizeProperty =
            DependencyProperty.Register("FontSize", typeof(double), typeof(Font),
                new FrameworkPropertyMetadata(15d, FrameworkPropertyMetadataOptions.AffectsRender));

        public double FontSize
        {
            get
            {
                return (double)GetValue(FontSizeProperty);
            }
            set
            {
                SetValue(FontSizeProperty, value);
            }
        }

        #endregion

        #region FontWeight

        public static readonly DependencyProperty FontWeightProperty =
            DependencyProperty.Register("FontWeight", typeof(FontWeight), typeof(Font),
                new FrameworkPropertyMetadata(FontWeights.Normal, FrameworkPropertyMetadataOptions.AffectsRender));

        public FontWeight FontWeight
        {
            get
            {
                return (FontWeight)GetValue(FontWeightProperty);
            }
            set
            {
                SetValue(FontWeightProperty, value);
            }
        }

        #endregion

        #region FontStyle

        public static readonly DependencyProperty FontStyleProperty =
            DependencyProperty.Register("FontStyle", typeof(FontStyle), typeof(Font),
                new FrameworkPropertyMetadata(FontStyles.Normal, FrameworkPropertyMetadataOptions.AffectsRender));

        public FontStyle FontStyle
        {
            get
            {
                return (FontStyle)GetValue(FontStyleProperty);
            }
            set
            {
                SetValue(FontStyleProperty, value);
            }
        }

        #endregion

        #region FontStretch

        public static readonly DependencyProperty FontStretchProperty =
            DependencyProperty.Register("FontStretch", typeof(FontStretch), typeof(Font),
                new FrameworkPropertyMetadata(FontStretches.Normal, FrameworkPropertyMetadataOptions.AffectsRender));

        public FontStretch FontStretch
        {
            get
            {
                return (FontStretch)GetValue(FontStretchProperty);
            }
            set
            {
                SetValue(FontStretchProperty, value);
            }
        }

        #endregion

        #region IsStrikethrough

        public static readonly DependencyProperty IsStrikethroughProperty =
            DependencyProperty.Register("IsStrikethrough", typeof(bool), typeof(Font),
                new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.AffectsRender));

        public bool IsStrikethrough
        {
            get
            {
                return (bool)GetValue(IsStrikethroughProperty);
            }
            set
            {
                SetValue(IsStrikethroughProperty, value);
            }
        }

        #endregion

        #region IsUnderline

        public static readonly DependencyProperty IsUnderlineProperty =
            DependencyProperty.Register("IsUnderline", typeof(bool), typeof(Font),
                new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.AffectsRender));

        public bool IsUnderline
        {
            get
            {
                return (bool)GetValue(IsUnderlineProperty);
            }
            set
            {
                SetValue(IsUnderlineProperty, value);
            }
        }

        #endregion
    }
}
