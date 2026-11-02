using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;

namespace StoneToolkit.WpfControl
{
    /// <summary>
    /// 标准调色板：主题颜色、标准颜色与最近使用颜色。
    /// </summary>
    [TemplatePart(Name = PART_AvailableColors, Type = typeof(ListBox))]
    [TemplatePart(Name = PART_BaseThemeColors, Type = typeof(ListBox))]
    [TemplatePart(Name = PART_SubThemeColors, Type = typeof(ListBox))]
    [TemplatePart(Name = PART_StandardColors, Type = typeof(ListBox))]
    [TemplatePart(Name = PART_RecentColors, Type = typeof(ListBox))]
    public class ColorPalette : Control
    {
        private const string PART_AvailableColors = "PART_AvailableColors";
        private const string PART_BaseThemeColors = "PART_BaseThemeColors";
        private const string PART_SubThemeColors = "PART_SubThemeColors";
        private const string PART_StandardColors = "PART_StandardColors";
        private const string PART_RecentColors = "PART_RecentColors";

        private ListBox _availableColors;
        private ListBox _baseThemeColors;
        private ListBox _subThemeColors;
        private ListBox _standardColors;
        private ListBox _recentColors;

        static ColorPalette()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(ColorPalette), new FrameworkPropertyMetadata(typeof(ColorPalette)));
        }

        public ColorPalette()
        {
            SetCurrentValue(RecentColorsProperty, new ObservableCollection<ColorItem>());
        }

        #region AvailableColors

        public static readonly DependencyProperty AvailableColorsProperty = DependencyProperty.Register(
            "AvailableColors", typeof(ObservableCollection<ColorItem>), typeof(ColorPalette), new UIPropertyMetadata(CreateAvailableColors()));

        public ObservableCollection<ColorItem> AvailableColors
        {
            get
            {
                return (ObservableCollection<ColorItem>)GetValue(AvailableColorsProperty);
            }
            set
            {
                SetValue(AvailableColorsProperty, value);
            }
        }

        #endregion

        #region AvailableColorsSortingMode

        public static readonly DependencyProperty AvailableColorsSortingModeProperty = DependencyProperty.Register(
            "AvailableColorsSortingMode", typeof(ColorSortingMode), typeof(ColorPalette), new UIPropertyMetadata(ColorSortingMode.Alphabetical, OnAvailableColorsSortingModeChanged));

        public ColorSortingMode AvailableColorsSortingMode
        {
            get
            {
                return (ColorSortingMode)GetValue(AvailableColorsSortingModeProperty);
            }
            set
            {
                SetValue(AvailableColorsSortingModeProperty, value);
            }
        }

        private static void OnAvailableColorsSortingModeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            ColorPalette colorPalette = (ColorPalette)d;
            if (colorPalette != null)
            {
                colorPalette.OnAvailableColorsSortingModeChanged((ColorSortingMode)e.OldValue, (ColorSortingMode)e.NewValue);
            }
        }

        private void OnAvailableColorsSortingModeChanged(ColorSortingMode oldValue, ColorSortingMode newValue)
        {
            ListCollectionView listCollectionView = (ListCollectionView)(CollectionViewSource.GetDefaultView(AvailableColors));
            if (listCollectionView != null)
            {
                listCollectionView.CustomSort = (AvailableColorsSortingMode == ColorSortingMode.HueSaturationBrightness) ? new ColorSorter() : null;
            }
        }

        #endregion //AvailableColorsSortingMode

        #region BaseThemeColors

        public static readonly DependencyProperty BaseThemeColorsProperty = DependencyProperty.Register(
            "BaseThemeColors", typeof(ObservableCollection<ColorItem>), typeof(ColorPalette), new UIPropertyMetadata(CreateBaseThemeColors()));

        public ObservableCollection<ColorItem> BaseThemeColors
        {
            get
            {
                return (ObservableCollection<ColorItem>)GetValue(BaseThemeColorsProperty);
            }
            set
            {
                SetValue(BaseThemeColorsProperty, value);
            }
        }

        #endregion

        #region SubThemeColors

        public static readonly DependencyProperty SubThemeColorsProperty = DependencyProperty.Register(
            "SubThemeColors", typeof(ObservableCollection<ColorItem>), typeof(ColorPalette), new UIPropertyMetadata(CreateSubThemeColors()));

        public ObservableCollection<ColorItem> SubThemeColors
        {
            get
            {
                return (ObservableCollection<ColorItem>)GetValue(SubThemeColorsProperty);
            }
            set
            {
                SetValue(SubThemeColorsProperty, value);
            }
        }

        #endregion

        #region StandardColors

        public static readonly DependencyProperty StandardColorsProperty = DependencyProperty.Register(
            "StandardColors", typeof(ObservableCollection<ColorItem>), typeof(ColorPalette), new UIPropertyMetadata(CreateStandardColors()));

        public ObservableCollection<ColorItem> StandardColors
        {
            get
            {
                return (ObservableCollection<ColorItem>)GetValue(StandardColorsProperty);
            }
            set
            {
                SetValue(StandardColorsProperty, value);
            }
        }

        #endregion

        #region RecentColors

        public static readonly DependencyProperty RecentColorsProperty = DependencyProperty.Register(
            "RecentColors", typeof(ObservableCollection<ColorItem>), typeof(ColorPalette), new UIPropertyMetadata(null));

        public ObservableCollection<ColorItem> RecentColors
        {
            get
            {
                return (ObservableCollection<ColorItem>)GetValue(RecentColorsProperty);
            }
            set
            {
                SetValue(RecentColorsProperty, value);
            }
        }

        #endregion

        #region SelectedColor

        public static readonly DependencyProperty SelectedColorProperty = DependencyProperty.Register(
            "SelectedColor", typeof(Color?), typeof(ColorPalette), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, new PropertyChangedCallback(OnSelectedColorPropertyChanged)));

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
            ColorPalette colorPalette = (ColorPalette)d;
            if (colorPalette != null)
            {
                colorPalette.OnSelectedColorChanged((Color?)e.OldValue, (Color?)e.NewValue);
            }
        }

        private void OnSelectedColorChanged(Color? oldValue, Color? newValue)
        {
            RoutedPropertyChangedEventArgs<Color?> args = new RoutedPropertyChangedEventArgs<Color?>(oldValue, newValue);
            args.RoutedEvent = SelectedColorChangedEvent;
            RaiseEvent(args);
        }

        #endregion

        #region SelectedColorChangedEvent

        public static readonly RoutedEvent SelectedColorChangedEvent = EventManager.RegisterRoutedEvent(
            "SelectedColorChanged", RoutingStrategy.Bubble, typeof(RoutedPropertyChangedEventHandler<Color?>), typeof(ColorPalette));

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

        #region SelectionChanged Event

        public static readonly RoutedEvent SelectionChangedEvent = EventManager.RegisterRoutedEvent(
            "SelectionChanged", RoutingStrategy.Bubble, typeof(EventHandler), typeof(ColorPalette));

        public event EventHandler SelectionChanged
        {
            add
            {
                AddHandler(SelectionChangedEvent, value);
            }
            remove
            {
                RemoveHandler(SelectionChangedEvent, value);
            }
        }

        private void OnSelectionChanged()
        {
            RoutedEventArgs routedEventArgs = new RoutedEventArgs();
            routedEventArgs.RoutedEvent = SelectionChangedEvent;

            RaiseEvent(routedEventArgs);
        }

        #endregion

        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();

            // Available Colors
            if (_availableColors != null)
            {
                _availableColors.SelectionChanged -= Color_SelectionChanged;
            }

            _availableColors = GetTemplateChild(PART_AvailableColors) as ListBox;
            if (_availableColors != null)
            {
                _availableColors.SelectionChanged += Color_SelectionChanged;
            }

            // Base Theme Colors
            if (_baseThemeColors != null)
            {
                _baseThemeColors.SelectionChanged -= Color_SelectionChanged;
            }

            _baseThemeColors = GetTemplateChild(PART_BaseThemeColors) as ListBox;
            if (_baseThemeColors != null)
            {
                _baseThemeColors.SelectionChanged += Color_SelectionChanged;
            }

            // Sub Theme Colors
            if (_subThemeColors != null)
            {
                _subThemeColors.SelectionChanged -= Color_SelectionChanged;
            }

            _subThemeColors = GetTemplateChild(PART_SubThemeColors) as ListBox;
            if (_subThemeColors != null)
            {
                _subThemeColors.SelectionChanged += Color_SelectionChanged;
            }

            // Standard Colors
            if (_standardColors != null)
            {
                _standardColors.SelectionChanged -= Color_SelectionChanged;
            }

            _standardColors = GetTemplateChild(PART_StandardColors) as ListBox;
            if (_standardColors != null)
            {
                _standardColors.SelectionChanged += Color_SelectionChanged;
            }

            // Recent Colors
            if (_recentColors != null)
            {
                _recentColors.SelectionChanged -= Color_SelectionChanged;
            }

            _recentColors = GetTemplateChild(PART_RecentColors) as ListBox;
            if (_recentColors != null)
            {
                _recentColors.SelectionChanged += Color_SelectionChanged;
            }
        }

        private void Color_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ListBox listBox = (ListBox)sender;

            ColorItem colorItem = listBox.SelectedItem as ColorItem;
            if (colorItem != null)
            {
                SelectedColor = colorItem.Color;

                UpdateRecentColors(colorItem);
                listBox.SelectedIndex = -1;

                OnSelectionChanged();
            }
        }

        internal void UpdateRecentColors(ColorItem colorItem)
        {
            if (!RecentColors.Contains(colorItem))
            {
                RecentColors.Add(colorItem);
            }

            if (RecentColors.Count > 10)
            {
                RecentColors.RemoveAt(0);
            }
        }

        private static ObservableCollection<ColorItem> CreateAvailableColors()
        {
            ObservableCollection<ColorItem> availableColors = new ObservableCollection<ColorItem>();

            foreach (KeyValuePair<string, Color> item in ColorUtilities.KnownColors)
            {
                if (!string.Equals(item.Key, "Transparent"))
                {
                    ColorItem colorItem = new ColorItem(item.Value, item.Key);
                    if (!availableColors.Contains(colorItem))
                    {
                        availableColors.Add(colorItem);
                    }
                }
            }

            return availableColors;
        }

        private static ObservableCollection<ColorItem> CreateBaseThemeColors()
        {
            string[] baseThemeColorStrings =
            {
                "FFFFFFFF", "FF000000", "FFEEECE1", "FF1F497D", "FF4F81BD", "FFC0504D", "FF9BBB59", "FF8064A2", "FF4BACC6", "FFF79646"
            };

            ObservableCollection<ColorItem> baseThemeColors = new ObservableCollection<ColorItem>();
            foreach (string baseThemeColorString in baseThemeColorStrings)
            {
                string colorString = "#" + baseThemeColorString;
                ColorItem colorItem = new ColorItem((Color?)ColorConverter.ConvertFromString(colorString), colorString);
                baseThemeColors.Add(colorItem);
            }

            return baseThemeColors;
        }

        private static ObservableCollection<ColorItem> CreateSubThemeColors()
        {
            string[] subThemeColorStrings =
            {
                "FFF2F2F2", "FF7F7F7F", "FFDDD9C3", "FFC6D9F0", "FFDBE5F1", "FFF2DCDB", "FFEBF1DD", "FFE5E0EC", "FFDBEEF3", "FFFDEADA",
                "FFD8D8D8", "FF595959", "FFC4BD97", "FF8DB3E2", "FFB8CCE4", "FFE5B9B7", "FFD7E3BC", "FFCCC1D9", "FFB7DDE8", "FFFBD5B5",
                "FFBFBFBF", "FF3F3F3F", "FF938953", "FF548DD4", "FF95B3D7", "FFD99694", "FFC3D69B", "FFB2A2C7", "FF92CDDC", "FFFAC08F",
                "FFA5A5A5", "FF262626", "FF494429", "FF17365D", "FF366092", "FF953734", "FF76923C", "FF5F497A", "FF31859B", "FFE36C09",
                "FF7F7F7F", "FF0C0C0C", "FF1D1B10", "FF0F243E", "FF244061", "FF632423", "FF4F6128", "FF3F3151", "FF205867", "FF974806"
            };

            ObservableCollection<ColorItem> subThemeColors = new ObservableCollection<ColorItem>();
            foreach (string baseThemeColorString in subThemeColorStrings)
            {
                string colorString = "#" + baseThemeColorString;
                ColorItem colorItem = new ColorItem((Color?)ColorConverter.ConvertFromString(colorString), colorString);
                subThemeColors.Add(colorItem);
            }

            return subThemeColors;
        }

        private static ObservableCollection<ColorItem> CreateStandardColors()
        {
            ObservableCollection<ColorItem> standardColors = new ObservableCollection<ColorItem>();
            standardColors.Add(new ColorItem(Colors.Transparent, "Transparent"));
            standardColors.Add(new ColorItem(Colors.White, "White"));
            standardColors.Add(new ColorItem(Colors.Gray, "Gray"));
            standardColors.Add(new ColorItem(Colors.Black, "Black"));
            standardColors.Add(new ColorItem(Colors.Red, "Red"));
            standardColors.Add(new ColorItem(Colors.Green, "Green"));
            standardColors.Add(new ColorItem(Colors.Blue, "Blue"));
            standardColors.Add(new ColorItem(Colors.Yellow, "Yellow"));
            standardColors.Add(new ColorItem(Colors.Orange, "Orange"));
            standardColors.Add(new ColorItem(Colors.Purple, "Purple"));

            return standardColors;
        }
    }
}
