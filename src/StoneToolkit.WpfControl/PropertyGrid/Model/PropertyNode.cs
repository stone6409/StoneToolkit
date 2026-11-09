using System;
using System.ComponentModel;
using StoneToolkit.WpfControl.PropertyGrid.ValueAccess;

namespace StoneToolkit.WpfControl.PropertyGrid.Model
{
    /// <summary>
    /// 属性节点：元数据 + 值访问器。是界面层与数据层之间唯一的桥，
    /// 自身实现 <see cref="INotifyPropertyChanged"/>，不再继承 <c>DependencyObject</c>。
    /// </summary>
    internal sealed class PropertyNode : INotifyPropertyChanged
    {
        private readonly IValueAccessor _accessor;

        private object _value;
        private bool _isPushing;

        internal PropertyNode(PropertyDescriptorMetadata metadata, IValueAccessor accessor, object owner, PropertyNode parent)
        {
            if (metadata == null)
            {
                throw new ArgumentNullException(nameof(metadata));
            }

            if (accessor == null)
            {
                throw new ArgumentNullException(nameof(accessor));
            }

            Metadata = metadata;
            _accessor = accessor;
            Owner = owner;
            Parent = parent;
            Depth = (parent == null) ? 0 : parent.Depth + 1;

            // 只有单对象节点才允许展开；多对象公共属性没有唯一的子对象。
            IsExpandable = metadata.IsExpandable && (accessor is SingleValueAccessor);

            _accessor.ValueChanged += OnAccessorValueChanged;
            _value = _accessor.GetValue();
        }

        public event PropertyChangedEventHandler PropertyChanged;

        internal PropertyDescriptorMetadata Metadata { get; private set; }

        internal IValueAccessor Accessor
        {
            get { return _accessor; }
        }

        /// <summary>该属性所属的对象实例，用于展开时的环引用检测。</summary>
        internal object Owner { get; private set; }

        internal PropertyNode Parent { get; private set; }

        /// <summary>展开层级，根节点为 0。</summary>
        internal int Depth { get; private set; }

        internal string Name
        {
            get { return Metadata.Name; }
        }

        internal string DisplayName
        {
            get { return Metadata.DisplayName; }
        }

        internal string Category
        {
            get { return Metadata.Category; }
        }

        internal string Description
        {
            get { return Metadata.Description; }
        }

        internal int Order
        {
            get { return Metadata.Order; }
        }

        internal Type ValueType
        {
            get { return Metadata.ValueType; }
        }

        internal object DefaultValue
        {
            get { return Metadata.DefaultValue; }
        }

        internal bool IsReadOnly
        {
            get { return Metadata.IsReadOnly || !_accessor.CanWrite; }
        }

        internal bool IsExpandable { get; private set; }

        internal bool IsMixed
        {
            get { return _accessor.IsMixed; }
        }

        internal object Value
        {
            get { return _value; }
            set
            {
                if (_isPushing)
                {
                    return;
                }

                if (Equals(_value, value))
                {
                    return;
                }

                _isPushing = true;
                try
                {
                    _accessor.SetValue(value);
                }
                finally
                {
                    _isPushing = false;
                }

                Refresh();
            }
        }

        internal bool IsDefaultValue
        {
            get
            {
                if (IsMixed)
                {
                    return false;
                }

                object defaultValue = Metadata.DefaultValue;
                if (defaultValue == null)
                {
                    return _value == null;
                }

                return defaultValue.Equals(_value);
            }
        }

        /// <summary>从数据源重新读取值并通知界面。</summary>
        internal void Refresh()
        {
            _value = _accessor.GetValue();

            RaisePropertyChanged("Value");
            RaisePropertyChanged("IsDefaultValue");
            RaisePropertyChanged("IsMixed");
        }

        /// <summary>判断把 <paramref name="candidate"/> 作为子对象展开是否会造成环引用。</summary>
        internal bool IsCyclicOwner(object candidate)
        {
            PropertyNode node = this;
            while (node != null)
            {
                if (ReferenceEquals(node.Owner, candidate))
                {
                    return true;
                }

                node = node.Parent;
            }

            return false;
        }

        internal void Detach()
        {
            _accessor.ValueChanged -= OnAccessorValueChanged;
            _accessor.Detach();
        }

        private void OnAccessorValueChanged(object sender, EventArgs e)
        {
            if (_isPushing)
            {
                return;
            }

            Refresh();
        }

        private void RaisePropertyChanged(string propertyName)
        {
            PropertyChangedEventHandler handler = PropertyChanged;
            if (handler != null)
            {
                handler(this, new PropertyChangedEventArgs(propertyName));
            }
        }
    }
}
