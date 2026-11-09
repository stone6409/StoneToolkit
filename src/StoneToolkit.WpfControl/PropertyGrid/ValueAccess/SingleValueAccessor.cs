using System;
using System.ComponentModel;

namespace StoneToolkit.WpfControl.PropertyGrid.ValueAccess
{
    /// <summary>
    /// 单对象属性访问器：直接通过 <see cref="PropertyDescriptor"/> 读写目标对象的属性，
    /// 并订阅 <see cref="INotifyPropertyChanged"/> 以便外部改动能被感知。
    /// </summary>
    internal sealed class SingleValueAccessor : IValueAccessor
    {
        private readonly object _target;
        private readonly PropertyDescriptor _descriptor;
        private readonly INotifyPropertyChanged _notifier;

        internal SingleValueAccessor(object target, PropertyDescriptor descriptor)
        {
            if (target == null)
            {
                throw new ArgumentNullException(nameof(target));
            }

            if (descriptor == null)
            {
                throw new ArgumentNullException(nameof(descriptor));
            }

            _target = target;
            _descriptor = descriptor;
            _notifier = target as INotifyPropertyChanged;

            if (_notifier != null)
            {
                _notifier.PropertyChanged += OnTargetPropertyChanged;
            }
        }

        public event EventHandler ValueChanged;

        public Type ValueType
        {
            get { return _descriptor.PropertyType; }
        }

        public bool CanWrite
        {
            get { return !_descriptor.IsReadOnly; }
        }

        public bool IsMixed
        {
            get { return false; }
        }

        internal object Target
        {
            get { return _target; }
        }

        internal PropertyDescriptor Descriptor
        {
            get { return _descriptor; }
        }

        public object GetValue()
        {
            try
            {
                return _descriptor.GetValue(_target);
            }
            catch (Exception)
            {
                return null;
            }
        }

        public void SetValue(object value)
        {
            if (!CanWrite)
            {
                return;
            }

            object converted;
            if (!TryCoerce(value, out converted))
            {
                return;
            }

            object current = GetValue();
            if (Equals(current, converted))
            {
                return;
            }

            _descriptor.SetValue(_target, converted);
        }

        public void Detach()
        {
            if (_notifier != null)
            {
                _notifier.PropertyChanged -= OnTargetPropertyChanged;
            }
        }

        /// <summary>
        /// 把编辑器产出的值调整为目标属性可接受的形式。
        /// 返回 <c>false</c> 表示该值不应写回（例如把 null 写进不可空的值类型）。
        /// </summary>
        private bool TryCoerce(object value, out object converted)
        {
            converted = value;

            if (value == null)
            {
                Type propertyType = _descriptor.PropertyType;
                bool isNonNullableValueType = propertyType.IsValueType && (Nullable.GetUnderlyingType(propertyType) == null);
                return !isNonNullableValueType;
            }

            if (_descriptor.PropertyType.IsInstanceOfType(value))
            {
                return true;
            }

            TypeConverter converter = _descriptor.Converter;
            if ((converter != null) && converter.CanConvertFrom(value.GetType()))
            {
                converted = converter.ConvertFrom(value);
                return true;
            }

            return false;
        }

        private void OnTargetPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (!string.IsNullOrEmpty(e.PropertyName)
                && !string.Equals(e.PropertyName, _descriptor.Name, StringComparison.Ordinal))
            {
                return;
            }

            EventHandler handler = ValueChanged;
            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }
    }
}
