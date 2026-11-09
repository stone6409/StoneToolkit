using System;
using System.Collections.Generic;

namespace StoneToolkit.WpfControl.PropertyGrid.ValueAccess
{
    /// <summary>
    /// 多对象公共属性访问器：读取时要求所有源一致（否则视为"多值不一致"），
    /// 写入时广播到所有可写的源。
    /// </summary>
    internal sealed class CompositeValueAccessor : IValueAccessor
    {
        private readonly IReadOnlyList<IValueAccessor> _sources;
        private bool _isMixed;

        internal CompositeValueAccessor(IReadOnlyList<IValueAccessor> sources)
        {
            if (sources == null)
            {
                throw new ArgumentNullException(nameof(sources));
            }

            if (sources.Count == 0)
            {
                throw new ArgumentException("至少需要一个值源。", nameof(sources));
            }

            _sources = sources;

            for (int i = 0; i < _sources.Count; i++)
            {
                _sources[i].ValueChanged += OnSourceValueChanged;
            }
        }

        public event EventHandler ValueChanged;

        public Type ValueType
        {
            get { return _sources[0].ValueType; }
        }

        public bool CanWrite
        {
            get
            {
                for (int i = 0; i < _sources.Count; i++)
                {
                    if (_sources[i].CanWrite)
                    {
                        return true;
                    }
                }

                return false;
            }
        }

        public bool IsMixed
        {
            get { return _isMixed; }
        }

        public object GetValue()
        {
            object value = null;
            bool hasValue = false;
            _isMixed = false;

            for (int i = 0; i < _sources.Count; i++)
            {
                object current = _sources[i].GetValue();

                if (!hasValue)
                {
                    value = current;
                    hasValue = true;
                    continue;
                }

                if (!Equals(value, current))
                {
                    _isMixed = true;
                    return null;
                }
            }

            return value;
        }

        public void SetValue(object value)
        {
            for (int i = 0; i < _sources.Count; i++)
            {
                if (_sources[i].CanWrite)
                {
                    _sources[i].SetValue(value);
                }
            }
        }

        public void Detach()
        {
            for (int i = 0; i < _sources.Count; i++)
            {
                _sources[i].ValueChanged -= OnSourceValueChanged;
                _sources[i].Detach();
            }
        }

        private void OnSourceValueChanged(object sender, EventArgs e)
        {
            EventHandler handler = ValueChanged;
            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }
    }
}
