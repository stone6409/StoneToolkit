using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Input;
using StoneToolkit.WpfControl.PropertyGrid.Model;
using StoneToolkit.WpfControl.PropertyGrid.UIAutomation;

namespace StoneToolkit.WpfControl.PropertyGrid
{
    /// <summary>
    /// 属性项基类：只承载界面状态（显示名、展开、选中、编辑元素）与子项容器。
    /// 数据与元数据来自 <see cref="PropertyNode"/>，本类型不持有任何指向业务对象的绑定。
    /// </summary>
    public abstract class PropertyItemBase : Control, INotifyPropertyChanged
    {
        private static readonly PropertyItem[] EmptyItems = new PropertyItem[0];

        private IReadOnlyList<PropertyItem> _items = EmptyItems;
        private ObservableCollection<PropertyGroup> _groups = new ObservableCollection<PropertyGroup>();

        #region 构造

        static PropertyItemBase()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(PropertyItemBase), new FrameworkPropertyMetadata(typeof(PropertyItemBase)));
        }

        internal PropertyItemBase()
        {
            GotFocus += OnGotFocus;
        }

        #endregion

        #region 节点与结构

        /// <summary>对应的属性节点。</summary>
        internal PropertyNode Node { get; set; }

        /// <summary>父属性项；根级属性项为 <c>null</c>。</summary>
        internal PropertyItemBase ParentItem { get; private set; }

        /// <summary>所属的属性网格。</summary>
        internal PropertyGrid Grid { get; private set; }

        /// <summary>是否为分类模式（跟随所属网格）。</summary>
        internal bool IsCategorized
        {
            get { return (Grid != null) && Grid.IsCategorized; }
        }

        internal void Initialize(PropertyNode node, PropertyItemBase parentItem, PropertyGrid grid)
        {
            Node = node;
            ParentItem = parentItem;
            Grid = grid;
            Level = (parentItem == null) ? 0 : parentItem.Level + 1;
        }

        #endregion

        #region Level

        /// <summary>层级：根级为 0，每展开一层加一，用于计算缩进。</summary>
        public int Level { get; internal set; }

        #endregion

        #region DisplayName

        public static readonly DependencyProperty DisplayNameProperty = DependencyProperty.Register(
            "DisplayName", typeof(string), typeof(PropertyItemBase), new PropertyMetadata(null));

        public string DisplayName
        {
            get { return (string)GetValue(DisplayNameProperty); }
            set { SetValue(DisplayNameProperty, value); }
        }

        #endregion

        #region EditorElement

        public static readonly DependencyProperty EditorElementProperty = DependencyProperty.Register(
            "EditorElement", typeof(FrameworkElement), typeof(PropertyItemBase), new PropertyMetadata(null));

        /// <summary>由编辑器层生成的编辑元素。</summary>
        public FrameworkElement EditorElement
        {
            get { return (FrameworkElement)GetValue(EditorElementProperty); }
            set { SetValue(EditorElementProperty, value); }
        }

        #endregion

        #region Category / PropertyOrder / Description / IsReadOnly / IsDefaultValue

        public static readonly DependencyProperty CategoryProperty = DependencyProperty.Register(
            "Category", typeof(string), typeof(PropertyItemBase), new PropertyMetadata(null));

        public string Category
        {
            get { return (string)GetValue(CategoryProperty); }
            set { SetValue(CategoryProperty, value); }
        }

        public static readonly DependencyProperty PropertyOrderProperty = DependencyProperty.Register(
            "PropertyOrder", typeof(int), typeof(PropertyItemBase), new PropertyMetadata(int.MaxValue));

        public int PropertyOrder
        {
            get { return (int)GetValue(PropertyOrderProperty); }
            set { SetValue(PropertyOrderProperty, value); }
        }

        public static readonly DependencyProperty DescriptionProperty = DependencyProperty.Register(
            "Description", typeof(string), typeof(PropertyItemBase), new PropertyMetadata(null));

        public string Description
        {
            get { return (string)GetValue(DescriptionProperty); }
            set { SetValue(DescriptionProperty, value); }
        }

        public static readonly DependencyProperty IsReadOnlyProperty = DependencyProperty.Register(
            "IsReadOnly", typeof(bool), typeof(PropertyItemBase), new PropertyMetadata(false));

        public bool IsReadOnly
        {
            get { return (bool)GetValue(IsReadOnlyProperty); }
            set { SetValue(IsReadOnlyProperty, value); }
        }

        public static readonly DependencyProperty IsDefaultValueProperty = DependencyProperty.Register(
            "IsDefaultValue", typeof(bool), typeof(PropertyItemBase), new PropertyMetadata(true));

        /// <summary>当前值是否等于默认值；为 <c>false</c> 时编辑器加粗显示。</summary>
        public bool IsDefaultValue
        {
            get { return (bool)GetValue(IsDefaultValueProperty); }
            set { SetValue(IsDefaultValueProperty, value); }
        }

        #endregion

        #region IsExpanded / IsExpandable

        public static readonly DependencyProperty IsExpandedProperty = DependencyProperty.Register(
            "IsExpanded", typeof(bool), typeof(PropertyItemBase),
            new PropertyMetadata(false, new PropertyChangedCallback(OnIsExpandedChanged)));

        public bool IsExpanded
        {
            get { return (bool)GetValue(IsExpandedProperty); }
            set { SetValue(IsExpandedProperty, value); }
        }

        private static void OnIsExpandedChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            PropertyItemBase propertyItem = d as PropertyItemBase;
            if (propertyItem != null)
            {
                propertyItem.OnIsExpandedChanged((bool)e.OldValue, (bool)e.NewValue);
            }
        }

        protected virtual void OnIsExpandedChanged(bool oldValue, bool newValue)
        {
        }

        public static readonly DependencyProperty IsExpandableProperty = DependencyProperty.Register(
            "IsExpandable", typeof(bool), typeof(PropertyItemBase), new PropertyMetadata(false));

        public bool IsExpandable
        {
            get { return (bool)GetValue(IsExpandableProperty); }
            set { SetValue(IsExpandableProperty, value); }
        }

        #endregion

        #region IsSelected

        public static readonly DependencyProperty IsSelectedProperty = DependencyProperty.Register(
            "IsSelected", typeof(bool), typeof(PropertyItemBase),
            new PropertyMetadata(false, new PropertyChangedCallback(OnIsSelectedChanged)));

        public bool IsSelected
        {
            get { return (bool)GetValue(IsSelectedProperty); }
            set { SetValue(IsSelectedProperty, value); }
        }

        private static void OnIsSelectedChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            PropertyItemBase propertyItem = d as PropertyItemBase;
            if (propertyItem != null)
            {
                propertyItem.OnIsSelectedChanged((bool)e.OldValue, (bool)e.NewValue);
            }
        }

        protected virtual void OnIsSelectedChanged(bool oldValue, bool newValue)
        {
            RaiseEvent(new RoutedEventArgs(ItemSelectionChangedEvent, this));
        }

        #endregion

        #region 子项

        /// <summary>子属性项的扁平列表。</summary>
        public IReadOnlyList<PropertyItem> Properties
        {
            get { return _items; }
        }

        /// <summary>子属性项的分组结果，供模板渲染。</summary>
        public ObservableCollection<PropertyGroup> Groups
        {
            get { return _groups; }
        }

        /// <summary>
        /// 设置子属性项。仅用于嵌套层（根层分组由 <see cref="PropertyGrid"/> 负责），
        /// 因此这里恒按"不分组建组"处理：子属性直接跟在父行下方、靠缩进表达层级，
        /// 避免产生与顶层同级的分类标题（例如子属性未标注 [Category] 时出现的"杂项"）。
        /// </summary>
        internal void SetChildren(IReadOnlyList<PropertyItem> items)
        {
            _items = items ?? EmptyItems;
            _groups = PropertyGroupBuilder.Build(_items, PropertyGroupMode.Flat, null, null);

            RaisePropertyChanged("Properties");
            RaisePropertyChanged("Groups");
        }

        #endregion

        #region 事件

        public static readonly RoutedEvent ItemSelectionChangedEvent = EventManager.RegisterRoutedEvent(
            "ItemSelectionChanged", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(PropertyItemBase));

        public event RoutedEventHandler ItemSelectionChanged
        {
            add { AddHandler(ItemSelectionChangedEvent, value); }
            remove { RemoveHandler(ItemSelectionChangedEvent, value); }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        internal void RaisePropertyChanged(string propertyName)
        {
            PropertyChangedEventHandler handler = PropertyChanged;
            if (handler != null)
            {
                handler(this, new PropertyChangedEventArgs(propertyName));
            }
        }

        #endregion

        #region 交互

        protected override void OnMouseDown(MouseButtonEventArgs e)
        {
            IsSelected = true;

            if (!IsKeyboardFocusWithin)
            {
                Focus();
            }

            // 阻断冒泡，避免父级属性项也被选中。
            e.Handled = true;
        }

        protected override AutomationPeer OnCreateAutomationPeer()
        {
            return new PropertyItemAutomationPeer(this);
        }

        private void OnGotFocus(object sender, RoutedEventArgs e)
        {
            IsSelected = true;
            e.Handled = true;
        }

        #endregion
    }
}
