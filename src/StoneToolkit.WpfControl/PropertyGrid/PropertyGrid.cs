using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using StoneToolkit.WpfControl.PropertyGrid.Converters;
using StoneToolkit.WpfControl.PropertyGrid.Model;
using StoneToolkit.WpfControl.PropertyGrid.Sources;
using StoneToolkit.WpfControl.PropertyGrid.UIAutomation;

namespace StoneToolkit.WpfControl.PropertyGrid
{
    /// <summary>
    /// 属性网格：把选中对象的属性投影为分组后的属性项列表并支持编辑。
    /// </summary>
    [TemplatePart(Name = PartItemsHost, Type = typeof(PropertyItemsControl))]
    [TemplatePart(Name = PartColumnResizer, Type = typeof(Thumb))]
    [StyleTypedProperty(Property = "PropertyContainerStyle", StyleTargetType = typeof(PropertyItemBase))]
    public class PropertyGrid : Control, INotifyPropertyChanged
    {
        private const string PartItemsHost = "PART_ItemsHost";
        private const string PartColumnResizer = "PART_ColumnResizer";

        private static readonly PropertyItem[] EmptyItems = new PropertyItem[0];

        private Thumb _columnResizer;
        private IPropertySource _source;

        /// <summary>分类名 → 展开状态，用于重建后恢复各分类的折叠状态。</summary>
        private readonly Dictionary<string, bool> _groupExpandedStates = new Dictionary<string, bool>(StringComparer.Ordinal);

        private IReadOnlyList<PropertyItem> _items = EmptyItems;
        private ObservableCollection<PropertyGroup> _groups = new ObservableCollection<PropertyGroup>();
        private bool _isRebuilding;

        #region 构造

        static PropertyGrid()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(PropertyGrid), new FrameworkPropertyMetadata(typeof(PropertyGrid)));
        }

        public PropertyGrid()
        {
            AddHandler(PropertyItemBase.ItemSelectionChangedEvent, new RoutedEventHandler(OnItemSelectionChanged));
        }

        #endregion

        #region SelectedObject

        public static readonly DependencyProperty SelectedObjectProperty = DependencyProperty.Register(
            "SelectedObject", typeof(object), typeof(PropertyGrid),
            new PropertyMetadata(null, new PropertyChangedCallback(OnSelectionChanged)));

        /// <summary>单对象模式下的选中对象。</summary>
        public object SelectedObject
        {
            get { return GetValue(SelectedObjectProperty); }
            set { SetValue(SelectedObjectProperty, value); }
        }

        #endregion

        #region SelectedObjects

        public static readonly DependencyProperty SelectedObjectsProperty = DependencyProperty.Register(
            "SelectedObjects", typeof(IList), typeof(PropertyGrid),
            new PropertyMetadata(null, new PropertyChangedCallback(OnSelectionChanged)));

        /// <summary>
        /// 多对象模式下的选中对象集合；非空时优先于 <see cref="SelectedObject"/>，
        /// 网格只显示所有对象的公共属性。
        /// </summary>
        public IList SelectedObjects
        {
            get { return (IList)GetValue(SelectedObjectsProperty); }
            set { SetValue(SelectedObjectsProperty, value); }
        }

        private static void OnSelectionChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            PropertyGrid grid = d as PropertyGrid;
            if (grid != null)
            {
                grid.RebuildProperties();
            }
        }

        #endregion

        #region SelectedPropertyItem

        public static readonly DependencyProperty SelectedPropertyItemProperty = DependencyProperty.Register(
            "SelectedPropertyItem", typeof(PropertyItem), typeof(PropertyGrid),
            new PropertyMetadata(null, new PropertyChangedCallback(OnSelectedPropertyItemChanged)));

        public PropertyItem SelectedPropertyItem
        {
            get { return (PropertyItem)GetValue(SelectedPropertyItemProperty); }
            set { SetValue(SelectedPropertyItemProperty, value); }
        }

        private static void OnSelectedPropertyItemChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            PropertyGrid grid = d as PropertyGrid;
            if (grid != null)
            {
                grid.OnSelectedPropertyItemChanged((PropertyItem)e.OldValue, (PropertyItem)e.NewValue);
            }
        }

        protected virtual void OnSelectedPropertyItemChanged(PropertyItem oldValue, PropertyItem newValue)
        {
            if (oldValue != null)
            {
                oldValue.IsSelected = false;
            }

            if (newValue != null)
            {
                newValue.IsSelected = true;
            }

            RaiseEvent(new RoutedPropertyChangedEventArgs<PropertyItem>(oldValue, newValue, SelectedPropertyItemChangedEvent));
        }

        #endregion

        #region NameColumnWidth / PropertyNameLeftPadding

        public static readonly DependencyProperty NameColumnWidthProperty = DependencyProperty.Register(
            "NameColumnWidth", typeof(double), typeof(PropertyGrid), new PropertyMetadata(120.0));

        /// <summary>名称列宽度。</summary>
        public double NameColumnWidth
        {
            get { return (double)GetValue(NameColumnWidthProperty); }
            set { SetValue(NameColumnWidthProperty, value); }
        }

        public static readonly DependencyProperty PropertyNameLeftPaddingProperty = DependencyProperty.Register(
            "PropertyNameLeftPadding", typeof(double), typeof(PropertyGrid), new PropertyMetadata(15.0));

        /// <summary>展开按钮列宽度，用于对齐名称文本。</summary>
        public double PropertyNameLeftPadding
        {
            get { return (double)GetValue(PropertyNameLeftPaddingProperty); }
            set { SetValue(PropertyNameLeftPaddingProperty, value); }
        }

        #endregion

        #region FloatingPointDigits

        /// <summary>浮点数属性显示小数的默认位数。</summary>
        public const int DefaultFloatingPointDigits = 3;

        public static readonly DependencyProperty FloatingPointDigitsProperty = DependencyProperty.Register(
            "FloatingPointDigits", typeof(int), typeof(PropertyGrid),
            new PropertyMetadata(DefaultFloatingPointDigits,
                new PropertyChangedCallback(OnFloatingPointDigitsChanged),
                new CoerceValueCallback(CoerceFloatingPointDigits)));

        /// <summary>
        /// 浮点数（double / float / decimal）属性显示的最大小数位数；
        /// 尾部多余的 0 会被省略，回写时按同样位数舍入。
        /// </summary>
        public int FloatingPointDigits
        {
            get { return (int)GetValue(FloatingPointDigitsProperty); }
            set { SetValue(FloatingPointDigitsProperty, value); }
        }

        private static object CoerceFloatingPointDigits(DependencyObject d, object baseValue)
        {
            int digits = (int)baseValue;

            if (digits < 0)
            {
                return 0;
            }

            if (digits > NumericFormat.MaxSupportedDecimalPlaces)
            {
                return NumericFormat.MaxSupportedDecimalPlaces;
            }

            return digits;
        }

        private static void OnFloatingPointDigitsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            PropertyGrid grid = d as PropertyGrid;
            if (grid != null)
            {
                grid.RebuildEditors();
            }
        }

        /// <summary>位数变化后重建编辑器，让新的格式立即生效。</summary>
        private void RebuildEditors()
        {
            for (int i = 0; i < _items.Count; i++)
            {
                RebuildEditor(_items[i]);
            }
        }

        private static void RebuildEditor(PropertyItem item)
        {
            item.RebuildEditor();

            IReadOnlyList<PropertyItem> children = item.Properties;
            for (int i = 0; i < children.Count; i++)
            {
                RebuildEditor(children[i]);
            }
        }

        #endregion

        #region IsCategorized / IsCategorizable

        public static readonly DependencyProperty IsCategorizedProperty = DependencyProperty.Register(
            "IsCategorized", typeof(bool), typeof(PropertyGrid),
            new FrameworkPropertyMetadata(true,
                FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                new PropertyChangedCallback(OnIsCategorizedChanged)));

        /// <summary>是否按分类分组；为 <c>false</c> 时按显示顺序平铺。</summary>
        public bool IsCategorized
        {
            get { return (bool)GetValue(IsCategorizedProperty); }
            set { SetValue(IsCategorizedProperty, value); }
        }

        private static void OnIsCategorizedChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            PropertyGrid grid = d as PropertyGrid;
            if (grid != null)
            {
                grid.RebuildProperties();
            }
        }

        public static readonly DependencyProperty IsCategorizableProperty = DependencyProperty.Register(
            "IsCategorizable", typeof(bool), typeof(PropertyGrid), new PropertyMetadata(true));

        /// <summary>是否显示分类/字母切换按钮。</summary>
        public bool IsCategorizable
        {
            get { return (bool)GetValue(IsCategorizableProperty); }
            set { SetValue(IsCategorizableProperty, value); }
        }

        #endregion

        #region CategoryOrder

        public static readonly DependencyProperty CategoryOrderProperty = DependencyProperty.Register(
            "CategoryOrder", typeof(IList), typeof(PropertyGrid),
            new PropertyMetadata(null, new PropertyChangedCallback(OnCategoryOrderChanged)));

        /// <summary>
        /// 分类显示顺序（分类名列表）。列表中存在而当前对象没有的分类会被跳过；
        /// 未列入的分类按首次出现顺序追加在末尾。为 <c>null</c> 时完全按首次出现顺序排列。
        /// </summary>
        public IList CategoryOrder
        {
            get { return (IList)GetValue(CategoryOrderProperty); }
            set { SetValue(CategoryOrderProperty, value); }
        }

        private static void OnCategoryOrderChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            PropertyGrid grid = d as PropertyGrid;
            if (grid != null)
            {
                grid.RebuildProperties();
            }
        }

        #endregion

        #region PropertyContainerStyle

        public static readonly DependencyProperty PropertyContainerStyleProperty = DependencyProperty.Register(
            "PropertyContainerStyle", typeof(Style), typeof(PropertyGrid), new PropertyMetadata(null));

        /// <summary>应用于所有属性项容器的样式。</summary>
        public Style PropertyContainerStyle
        {
            get { return (Style)GetValue(PropertyContainerStyleProperty); }
            set { SetValue(PropertyContainerStyleProperty, value); }
        }

        #endregion

        #region Properties / Groups

        /// <summary>属性项扁平列表（已排序）。</summary>
        public IReadOnlyList<PropertyItem> Properties
        {
            get { return _items; }
        }

        /// <summary>属性项分组结果，供模板渲染。</summary>
        public ObservableCollection<PropertyGroup> Groups
        {
            get { return _groups; }
        }

        #endregion

        #region 路由事件

        public static readonly RoutedEvent PropertyValueChangedEvent = EventManager.RegisterRoutedEvent(
            "PropertyValueChanged", RoutingStrategy.Bubble, typeof(PropertyValueChangedEventHandler), typeof(PropertyGrid));

        public event PropertyValueChangedEventHandler PropertyValueChanged
        {
            add { AddHandler(PropertyValueChangedEvent, value); }
            remove { RemoveHandler(PropertyValueChangedEvent, value); }
        }

        public static readonly RoutedEvent SelectedPropertyItemChangedEvent = EventManager.RegisterRoutedEvent(
            "SelectedPropertyItemChanged", RoutingStrategy.Bubble, typeof(RoutedPropertyChangedEventHandler<PropertyItem>), typeof(PropertyGrid));

        public event RoutedPropertyChangedEventHandler<PropertyItem> SelectedPropertyItemChanged
        {
            add { AddHandler(SelectedPropertyItemChangedEvent, value); }
            remove { RemoveHandler(SelectedPropertyItemChangedEvent, value); }
        }

        // 与 PropertyItemsControl 上的同名事件共用同一个路由事件实例。
        public static readonly RoutedEvent PreparePropertyItemEvent = PropertyItemsControl.PreparePropertyItemEvent;

        public static readonly RoutedEvent ClearPropertyItemEvent = PropertyItemsControl.ClearPropertyItemEvent;

        public event PropertyItemEventHandler PreparePropertyItem
        {
            add { AddHandler(PreparePropertyItemEvent, value); }
            remove { RemoveHandler(PreparePropertyItemEvent, value); }
        }

        public event PropertyItemEventHandler ClearPropertyItem
        {
            add { AddHandler(ClearPropertyItemEvent, value); }
            remove { RemoveHandler(ClearPropertyItemEvent, value); }
        }

        public static void AddPreparePropertyItemHandler(UIElement element, PropertyItemEventHandler handler)
        {
            element.AddHandler(PreparePropertyItemEvent, handler);
        }

        public static void RemovePreparePropertyItemHandler(UIElement element, PropertyItemEventHandler handler)
        {
            element.RemoveHandler(PreparePropertyItemEvent, handler);
        }

        public static void AddClearPropertyItemHandler(UIElement element, PropertyItemEventHandler handler)
        {
            element.AddHandler(ClearPropertyItemEvent, handler);
        }

        public static void RemoveClearPropertyItemHandler(UIElement element, PropertyItemEventHandler handler)
        {
            element.RemoveHandler(ClearPropertyItemEvent, handler);
        }

        public event PropertyChangedEventHandler PropertyChanged;

        #endregion

        #region 模板与输入

        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();

            if (_columnResizer != null)
            {
                _columnResizer.DragDelta -= OnColumnResizerDragDelta;
            }

            _columnResizer = GetTemplateChild(PartColumnResizer) as Thumb;
            if (_columnResizer != null)
            {
                _columnResizer.DragDelta += OnColumnResizerDragDelta;
            }
        }

        protected override void OnPreviewKeyDown(KeyEventArgs e)
        {
            base.OnPreviewKeyDown(e);

            if ((SelectedPropertyItem == null) || (e.Key != Key.Enter))
            {
                return;
            }

            TextBox textBox = e.OriginalSource as TextBox;
            if ((textBox == null) || textBox.AcceptsReturn)
            {
                return;
            }

            BindingExpression bindingExpression = textBox.GetBindingExpression(TextBox.TextProperty);
            if (bindingExpression != null)
            {
                bindingExpression.UpdateSource();
            }
        }

        private void OnColumnResizerDragDelta(object sender, DragDeltaEventArgs e)
        {
            double width = NameColumnWidth + e.HorizontalChange;
            NameColumnWidth = Math.Min(Math.Max(ActualWidth * 0.1, width), ActualWidth * 0.9);
        }

        #endregion

        #region 事件处理

        private void OnItemSelectionChanged(object sender, RoutedEventArgs args)
        {
            PropertyItem propertyItem = args.OriginalSource as PropertyItem;
            if (propertyItem == null)
            {
                return;
            }

            if (propertyItem.IsSelected)
            {
                SelectedPropertyItem = propertyItem;
            }
            else if (ReferenceEquals(propertyItem, SelectedPropertyItem))
            {
                SelectedPropertyItem = null;
            }
        }

        #endregion

        #region 构建

        private void RebuildProperties()
        {
            if (_isRebuilding)
            {
                return;
            }

            _isRebuilding = true;
            try
            {
                CaptureGroupExpandedStates();
                DetachCurrent();

                IPropertySource source = PropertySourceFactory.Create(SelectedObject, SelectedObjects, IsCategorized);
                IReadOnlyList<PropertyNode> nodes = source.GetNodes();
                _source = source;

                List<PropertyItem> items = new List<PropertyItem>(nodes.Count);
                for (int i = 0; i < nodes.Count; i++)
                {
                    items.Add(new PropertyItem(nodes[i], null, this));
                }

                _items = items;
                PropertyGroupMode mode = IsCategorized ? PropertyGroupMode.Categorized : PropertyGroupMode.Alphabetical;
                _groups = PropertyGroupBuilder.Build(items, mode, _groupExpandedStates, CategoryOrder);

                SelectedPropertyItem = null;

                RaisePropertyChanged("Properties");
                RaisePropertyChanged("Groups");
            }
            finally
            {
                _isRebuilding = false;
            }
        }

        /// <summary>把当前各分类的展开状态记下来，供重建后回填。</summary>
        private void CaptureGroupExpandedStates()
        {
            for (int i = 0; i < _groups.Count; i++)
            {
                PropertyGroup group = _groups[i];
                if (!string.IsNullOrEmpty(group.Name))
                {
                    _groupExpandedStates[group.Name] = group.IsExpanded;
                }
            }
        }

        private void DetachCurrent()
        {
            for (int i = 0; i < _items.Count; i++)
            {
                _items[i].Detach();
            }

            _items = EmptyItems;

            if (_source != null)
            {
                _source.Detach();
                _source = null;
            }
        }

        private void RaisePropertyChanged(string propertyName)
        {
            PropertyChangedEventHandler handler = PropertyChanged;
            if (handler != null)
            {
                handler(this, new PropertyChangedEventArgs(propertyName));
            }
        }

        #endregion

        #region UI Automation

        protected override AutomationPeer OnCreateAutomationPeer()
        {
            return new GenericAutomationPeer(this);
        }

        #endregion
    }
}
