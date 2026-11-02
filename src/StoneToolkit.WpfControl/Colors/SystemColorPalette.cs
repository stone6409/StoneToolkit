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
    /// 系统颜色调色板。
    /// </summary>
    [TemplatePart(Name = PART_SystemColors, Type = typeof(ListBox))]
    public class SystemColorPalette : Control
    {
        private const string PART_SystemColors = "PART_SystemColors";

        private ListBox _systemColors;

        static SystemColorPalette()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(SystemColorPalette), new FrameworkPropertyMetadata(typeof(SystemColorPalette)));
        }

        #region SystemColors

        public static readonly DependencyProperty SystemColorsProperty = DependencyProperty.Register(
            "SystemColors", typeof(ObservableCollection<ColorItem>), typeof(SystemColorPalette), new UIPropertyMetadata(CreateSystemColors()));

        public ObservableCollection<ColorItem> SystemColors
        {
            get
            {
                return (ObservableCollection<ColorItem>)GetValue(SystemColorsProperty);
            }
            set
            {
                SetValue(SystemColorsProperty, value);
            }
        }

        #endregion

        #region SystemColorsSortingMode

        public static readonly DependencyProperty SystemColorsSortingModeProperty = DependencyProperty.Register(
            "SystemColorsSortingMode", typeof(ColorSortingMode), typeof(SystemColorPalette), new UIPropertyMetadata(ColorSortingMode.Alphabetical, OnSystemColorsSortingModeChanged));

        public ColorSortingMode SystemColorsSortingMode
        {
            get
            {
                return (ColorSortingMode)GetValue(SystemColorsSortingModeProperty);
            }
            set
            {
                SetValue(SystemColorsSortingModeProperty, value);
            }
        }

        private static void OnSystemColorsSortingModeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            SystemColorPalette colorPalette = (SystemColorPalette)d;
            if (colorPalette != null)
            {
                colorPalette.OnSystemColorsSortingModeChanged((ColorSortingMode)e.OldValue, (ColorSortingMode)e.NewValue);
            }
        }

        private void OnSystemColorsSortingModeChanged(ColorSortingMode oldValue, ColorSortingMode newValue)
        {
            ListCollectionView listCollectionView = (ListCollectionView)(CollectionViewSource.GetDefaultView(SystemColors));
            if (listCollectionView != null)
            {
                listCollectionView.CustomSort = (SystemColorsSortingMode == ColorSortingMode.HueSaturationBrightness) ? new ColorSorter() : null;
            }
        }

        #endregion //SystemColorsSortingMode

        #region SelectedColor

        public static readonly DependencyProperty SelectedColorProperty = DependencyProperty.Register(
            "SelectedColor", typeof(Color?), typeof(SystemColorPalette), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, new PropertyChangedCallback(OnSelectedColorPropertyChanged)));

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
            SystemColorPalette systemColorPalette = (SystemColorPalette)d;
            if (systemColorPalette != null)
            {
                systemColorPalette.OnSelectedColorChanged((Color?)e.OldValue, (Color?)e.NewValue);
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
            "SelectedColorChanged", RoutingStrategy.Bubble, typeof(RoutedPropertyChangedEventHandler<Color?>), typeof(SystemColorPalette));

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
            "SelectionChanged", RoutingStrategy.Bubble, typeof(EventHandler), typeof(SystemColorPalette));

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

            // System Colors
            if (_systemColors != null)
            {
                _systemColors.SelectionChanged -= Color_SelectionChanged;
            }

            _systemColors = GetTemplateChild(PART_SystemColors) as ListBox;
            if (_systemColors != null)
            {
                _systemColors.SelectionChanged += Color_SelectionChanged;
            }
        }

        private void Color_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ListBox listBox = (ListBox)sender;

            ColorItem colorItem = listBox.SelectedItem as ColorItem;
            if (colorItem != null)
            {
                SelectedColor = colorItem.Color;
                listBox.SelectedIndex = -1;

                OnSelectionChanged();
            }
        }

        private static ObservableCollection<ColorItem> CreateSystemColors()
        {
            ObservableCollection<ColorItem> systemColors = new ObservableCollection<ColorItem>();

            foreach (KeyValuePair<string, Color> item in ColorUtilities.SystemColors)
            {
                if (!string.Equals(item.Key, "Transparent"))
                {
                    ColorItem colorItem = new ColorItem(item.Value, item.Key);
                    if (!systemColors.Contains(colorItem))
                    {
                        systemColors.Add(colorItem);
                    }
                }
            }

            return systemColors;
        }
    }
}
