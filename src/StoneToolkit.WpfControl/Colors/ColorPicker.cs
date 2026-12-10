using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;

namespace StoneToolkit.WpfControl
{
    /// <summary>
    /// 颜色选择器：显示当前颜色与文本，点击下拉展开 Standard / System / Advanced 三个颜色面板。
    /// </summary>
    [TemplatePart(Name = PART_ColorPickerToggleButton, Type = typeof(ToggleButton))]
    [TemplatePart(Name = PART_ColorPickerPalettePopup, Type = typeof(Popup))]
    [TemplatePart(Name = PART_ColorPalette, Type = typeof(ColorPalette))]
    [TemplatePart(Name = PART_SystemColorPalette, Type = typeof(SystemColorPalette))]
    public class ColorPicker : Control
    {
        private const string PART_ColorPickerToggleButton = "PART_ColorPickerToggleButton";
        private const string PART_ColorPickerPalettePopup = "PART_ColorPickerPalettePopup";
        private const string PART_ColorPalette = "PART_ColorPalette";
        private const string PART_SystemColorPalette = "PART_SystemColorPalette";

        private Popup _popup;
        private ColorPalette _colorPalette;
        private SystemColorPalette _systemColorPalette;
        private Color? _initialColor;

        private bool _selectionChanged;

        static ColorPicker()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(ColorPicker), new FrameworkPropertyMetadata(typeof(ColorPicker)));
        }

        public ColorPicker()
        {
            Mouse.AddPreviewMouseDownOutsideCapturedElementHandler(this, OnMouseDownOutsideCapturedElement);
        }

        #region Properties

        #region SelectedColor

        public static readonly DependencyProperty SelectedColorProperty =
            DependencyProperty.Register("SelectedColor", typeof(Color?), typeof(ColorPicker), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, new PropertyChangedCallback(OnSelectedColorPropertyChanged)));

        public Color? SelectedColor
        {
            get
            {
                return (Color?)GetValue(SelectedColorProperty);
            }
            set
            {
                SetValue(SelectedColorProperty, value);
            }
        }

        private static void OnSelectedColorPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            ColorPicker colorPicker = (ColorPicker)d;
            if (colorPicker != null)
            {
                colorPicker.OnSelectedColorChanged((Color?)e.OldValue, (Color?)e.NewValue);
            }
        }

        private void OnSelectedColorChanged(Color? oldValue, Color? newValue)
        {
            UpdateColorTexts(newValue);

            RoutedPropertyChangedEventArgs<Color?> args = new RoutedPropertyChangedEventArgs<Color?>(oldValue, newValue);
            args.RoutedEvent = SelectedColorChangedEvent;
            RaiseEvent(args);
        }

        #endregion

        #region SelectedColorName

        public static readonly DependencyProperty SelectedColorNameProperty =
            DependencyProperty.Register("SelectedColorName", typeof(string), typeof(ColorPicker), new UIPropertyMetadata(string.Empty));

        /// <summary>
        /// 当前颜色的<b>英文原名</b>（系统色名 / WPF 已知色名 / 十六进制字符串），供代码使用。
        /// <para>界面显示请绑定 <see cref="SelectedColorText"/>（中文）。</para>
        /// </summary>
        public string SelectedColorName
        {
            get
            {
                return (string)GetValue(SelectedColorNameProperty);
            }
            protected set
            {
                SetValue(SelectedColorNameProperty, value);
            }
        }

        #endregion

        #region SelectedColorText

        public static readonly DependencyProperty SelectedColorTextProperty =
            DependencyProperty.Register("SelectedColorText", typeof(string), typeof(ColorPicker), new UIPropertyMetadata(""));

        public string SelectedColorText
        {
            get
            {
                return (string)GetValue(SelectedColorTextProperty);
            }
            protected set
            {
                SetValue(SelectedColorTextProperty, value);
            }
        }

        #endregion

        #region IsHighlightText Property

        public static readonly DependencyProperty IsHighlightTextProperty =
            DependencyProperty.Register("IsHighlightText", typeof(bool), typeof(ColorPicker), new FrameworkPropertyMetadata(false));

        public bool IsHighlightText
        {
            get
            {
                return (bool)GetValue(IsHighlightTextProperty);
            }
            set
            {
                SetValue(IsHighlightTextProperty, value);
            }
        }

        #endregion

        #region UsingAlphaChannel

        public static readonly DependencyProperty UsingAlphaChannelProperty =
            DependencyProperty.Register("UsingAlphaChannel", typeof(bool), typeof(ColorPicker), new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, new PropertyChangedCallback(OnUsingAlphaChannelPropertyChanged)));

        public bool UsingAlphaChannel
        {
            get
            {
                return (bool)GetValue(UsingAlphaChannelProperty);
            }
            set
            {
                SetValue(UsingAlphaChannelProperty, value);
            }
        }

        private static void OnUsingAlphaChannelPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            ColorPicker colorPicker = (ColorPicker)d;
            if (colorPicker != null)
            {
                colorPicker.OnUsingAlphaChannelChanged();
            }
        }

        private void OnUsingAlphaChannelChanged()
        {
            UpdateColorTexts(SelectedColor);
        }

        #endregion

        #region IsOpen

        public static readonly DependencyProperty IsOpenProperty =
            DependencyProperty.Register("IsOpen", typeof(bool), typeof(ColorPicker), new UIPropertyMetadata(false, OnIsOpenChanged));

        public bool IsOpen
        {
            get
            {
                return (bool)GetValue(IsOpenProperty);
            }
            set
            {
                SetValue(IsOpenProperty, value);
            }
        }

        private static void OnIsOpenChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            ColorPicker colorPicker = (ColorPicker)d;
            if (colorPicker != null)
            {
                colorPicker.OnIsOpenChanged((bool)e.OldValue, (bool)e.NewValue);
            }
        }

        private void OnIsOpenChanged(bool oldValue, bool newValue)
        {
            if (newValue)
            {
                _initialColor = SelectedColor;
            }

            RoutedEventArgs args = new RoutedEventArgs(newValue ? OpenedEvent : ClosedEvent, this);
            RaiseEvent(args);
        }

        #endregion

        #region IsShowDropDownButton Property

        public static readonly DependencyProperty IsShowDropDownButtonProperty =
            DependencyProperty.Register("IsShowDropDownButton", typeof(bool), typeof(ColorPicker), new UIPropertyMetadata(true));

        public bool IsShowDropDownButton
        {
            get
            {
                return (bool)GetValue(IsShowDropDownButtonProperty);
            }
            set
            {
                SetValue(IsShowDropDownButtonProperty, value);
            }
        }

        #endregion

        #endregion // Properties

        #region Events

        #region SelectedColorChangedEvent

        public static readonly RoutedEvent SelectedColorChangedEvent =
            EventManager.RegisterRoutedEvent("SelectedColorChanged", RoutingStrategy.Bubble, typeof(RoutedPropertyChangedEventHandler<Color?>), typeof(ColorPicker));

        public event RoutedPropertyChangedEventHandler<Color?> SelectedColorChanged
        {
            add
            {
                AddHandler(SelectedColorChangedEvent, value);
            }
            remove
            {
                RemoveHandler(SelectedColorChangedEvent, value);
            }
        }

        #endregion

        #region OpenedEvent

        public static readonly RoutedEvent OpenedEvent =
            EventManager.RegisterRoutedEvent("OpenedEvent", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(ColorPicker));

        public event RoutedEventHandler Opened
        {
            add
            {
                AddHandler(OpenedEvent, value);
            }
            remove
            {
                RemoveHandler(OpenedEvent, value);
            }
        }

        #endregion

        #region ClosedEvent

        public static readonly RoutedEvent ClosedEvent =
            EventManager.RegisterRoutedEvent("ClosedEvent", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(ColorPicker));

        public event RoutedEventHandler Closed
        {
            add
            {
                AddHandler(ClosedEvent, value);
            }
            remove
            {
                RemoveHandler(ClosedEvent, value);
            }
        }

        #endregion

        #endregion

        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();

            if (_popup != null)
            {
                _popup.Opened -= Popup_Opened;
            }

            _popup = GetTemplateChild(PART_ColorPickerPalettePopup) as Popup;
            if (_popup != null)
            {
                _popup.Opened += Popup_Opened;
            }

            if (_colorPalette != null)
            {
                _colorPalette.SelectionChanged -= ColorPalette_SelectionChanged;
            }

            _colorPalette = GetTemplateChild(PART_ColorPalette) as ColorPalette;
            if (_colorPalette != null)
            {
                _colorPalette.SelectionChanged += ColorPalette_SelectionChanged;
            }

            if (_systemColorPalette != null)
            {
                _systemColorPalette.SelectionChanged -= ColorPalette_SelectionChanged;
            }

            _systemColorPalette = GetTemplateChild(PART_SystemColorPalette) as SystemColorPalette;
            if (_systemColorPalette != null)
            {
                _systemColorPalette.SelectionChanged += ColorPalette_SelectionChanged;
            }
        }

        protected override void OnMouseUp(MouseButtonEventArgs e)
        {
            base.OnMouseUp(e);

            // 在 MouseUp 时关闭 ColorPicker，避免 MouseUp 穿透到后方的控件。
            if (_selectionChanged)
            {
                CloseColorPicker(true);
                _selectionChanged = false;
            }
        }

        private void Popup_Opened(object sender, EventArgs e)
        {
        }

        private void OnMouseDownOutsideCapturedElement(object sender, MouseButtonEventArgs e)
        {
            CloseColorPicker(true);
        }

        private void ColorPalette_SelectionChanged(object sender, EventArgs e)
        {
            _selectionChanged = true;
        }

        private void CloseColorPicker(bool isFocusOnColorPicker)
        {
            if (IsOpen)
            {
                IsOpen = false;
            }

            ReleaseMouseCapture();

            if (_colorPalette != null)
            {
                _colorPalette.UpdateRecentColors(new ColorItem(SelectedColor, SelectedColorName));
            }
        }

        /// <summary>
        /// 同步颜色的显示文本：<see cref="SelectedColorName"/> 保留英文原名，
        /// <see cref="SelectedColorText"/> 使用中文显示名。
        /// </summary>
        private void UpdateColorTexts(Color? colorToFormat)
        {
            if ((colorToFormat == null) || !colorToFormat.HasValue)
            {
                SelectedColorName = string.Empty;
                SelectedColorText = string.Empty;
                return;
            }

            SelectedColorName = colorToFormat.Value.GetColorName();
            SelectedColorText = ColorUtilities.FormatColorString(
                colorToFormat.Value.GetColorDisplayName(), UsingAlphaChannel);
        }
    }
}
