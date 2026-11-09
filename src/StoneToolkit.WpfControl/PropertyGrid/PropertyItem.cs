using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows;
using StoneToolkit.WpfControl.PropertyGrid.Editors;
using StoneToolkit.WpfControl.PropertyGrid.Model;
using StoneToolkit.WpfControl.PropertyGrid.Sources;

namespace StoneToolkit.WpfControl.PropertyGrid
{
    /// <summary>
    /// 单个属性项：把 <see cref="PropertyNode"/> 的状态映射到依赖属性，
    /// 并按需创建编辑元素与子属性项。
    /// </summary>
    public sealed class PropertyItem : PropertyItemBase
    {
        private IPropertySource _childSource;
        private bool _isSyncing;

        #region 构造

        static PropertyItem()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(PropertyItem), new FrameworkPropertyMetadata(typeof(PropertyItem)));
        }

        internal PropertyItem(PropertyNode node, PropertyItemBase parentItem, PropertyGrid grid)
        {
            if (node == null)
            {
                throw new ArgumentNullException(nameof(node));
            }

            Initialize(node, parentItem, grid);
            SyncFromNode();

            node.PropertyChanged += OnNodePropertyChanged;
            Loaded += OnLoaded;
        }

        #endregion

        #region Value

        public static readonly DependencyProperty ValueProperty = DependencyProperty.Register(
            "Value", typeof(object), typeof(PropertyItem),
            new PropertyMetadata(null, new PropertyChangedCallback(OnValuePropertyChanged)));

        /// <summary>当前值。编辑元素绑定到该属性，写入时经节点回写到业务对象。</summary>
        public object Value
        {
            get { return GetValue(ValueProperty); }
            set { SetValue(ValueProperty, value); }
        }

        private static void OnValuePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            PropertyItem item = d as PropertyItem;
            if (item != null)
            {
                item.OnValueChanged(e.OldValue, e.NewValue);
            }
        }

        private void OnValueChanged(object oldValue, object newValue)
        {
            if (_isSyncing || (Node == null))
            {
                return;
            }

            Node.Value = newValue;

            object actual = Node.Value;
            if (!Equals(actual, newValue))
            {
                // 写回被拒绝（例如把 null 写进不可空值类型），把界面恢复成真实值。
                _isSyncing = true;
                try
                {
                    SetCurrentValue(ValueProperty, actual);
                }
                finally
                {
                    _isSyncing = false;
                }

                return;
            }

            RaiseEvent(new PropertyValueChangedEventArgs(
                PropertyGrid.PropertyValueChangedEvent, this, PropertyName, oldValue, newValue));
        }

        #endregion

        #region 只读展示属性

        /// <summary>属性的默认值。</summary>
        public object DefaultValue
        {
            get { return (Node != null) ? Node.DefaultValue : null; }
        }

        /// <summary>属性名称。</summary>
        public string PropertyName
        {
            get { return (Node != null) ? Node.Name : null; }
        }

        /// <summary>属性类型。</summary>
        public Type PropertyType
        {
            get { return (Node != null) ? Node.ValueType : null; }
        }

        /// <summary>属性描述符。</summary>
        public PropertyDescriptor PropertyDescriptor
        {
            get { return (Node != null) ? Node.Metadata.Descriptor : null; }
        }

        #endregion

        #region 模板

        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();
            EnsureEditor();
        }

        #endregion

        #region 展开

        protected override void OnIsExpandedChanged(bool oldValue, bool newValue)
        {
            base.OnIsExpandedChanged(oldValue, newValue);

            if (newValue)
            {
                EnsureChildren();
            }
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            if (IsExpanded)
            {
                EnsureChildren();
            }
        }

        private void EnsureChildren()
        {
            if ((_childSource != null) || (Node == null) || !Node.IsExpandable)
            {
                return;
            }

            _childSource = new NestedPropertySource(Node, IsCategorized);
            IReadOnlyList<PropertyNode> nodes = _childSource.GetNodes();

            List<PropertyItem> items = new List<PropertyItem>(nodes.Count);
            for (int i = 0; i < nodes.Count; i++)
            {
                items.Add(new PropertyItem(nodes[i], this, Grid));
            }

            SetChildren(items);
        }

        private void ResetChildren()
        {
            if (_childSource == null)
            {
                return;
            }

            _childSource.Detach();
            _childSource = null;

            IReadOnlyList<PropertyItem> children = Properties;
            for (int i = 0; i < children.Count; i++)
            {
                children[i].Detach();
            }

            SetChildren(null);
        }

        #endregion

        #region 编辑器

        internal void RebuildEditor()
        {
            EditorElement = null;
            EnsureEditor();
        }

        private void EnsureEditor()
        {
            if ((EditorElement != null) || (Node == null))
            {
                return;
            }

            PropertyEditorBase editor = EditorRegistry.Resolve(Node);
            if (editor != null)
            {
                EditorElement = editor.ResolveEditor(this);
            }
        }

        #endregion

        #region 生命周期

        internal void Detach()
        {
            if (Node != null)
            {
                Node.PropertyChanged -= OnNodePropertyChanged;
                Node.Detach();
            }

            ResetChildren();
        }

        private void OnNodePropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (!string.IsNullOrEmpty(e.PropertyName) && !string.Equals(e.PropertyName, "Value", StringComparison.Ordinal))
            {
                return;
            }

            _isSyncing = true;
            try
            {
                SetCurrentValue(ValueProperty, Node.Value);
                IsDefaultValue = Node.IsDefaultValue;
            }
            finally
            {
                _isSyncing = false;
            }

            // 父对象被替换后，已展开的子项需要重新投影。
            if ((_childSource != null) && Node.IsExpandable)
            {
                ResetChildren();
                if (IsExpanded)
                {
                    EnsureChildren();
                }
            }
        }

        private void SyncFromNode()
        {
            _isSyncing = true;
            try
            {
                DisplayName = Node.DisplayName;
                Category = Node.Category;
                Description = Node.Description;
                PropertyOrder = Node.Order;
                IsReadOnly = Node.IsReadOnly;
                IsExpandable = Node.IsExpandable;
                SetCurrentValue(ValueProperty, Node.Value);
                IsDefaultValue = Node.IsDefaultValue;
            }
            finally
            {
                _isSyncing = false;
            }
        }

        #endregion
    }
}
