using System;

namespace StoneToolkit.WpfControl.PropertyGrid.ValueAccess
{
    /// <summary>
    /// 属性值访问器：把"读取/写入某个属性值"抽象出来，
    /// 单对象与多对象（公共属性）走同一套接口，不再依赖 WPF 绑定与多值转换器。
    /// </summary>
    internal interface IValueAccessor
    {
        /// <summary>属性类型。</summary>
        Type ValueType { get; }

        /// <summary>是否可写。</summary>
        bool CanWrite { get; }

        /// <summary>多个源的值是否不一致。</summary>
        bool IsMixed { get; }

        /// <summary>读取当前值；多源不一致时返回 <c>null</c>。</summary>
        object GetValue();

        /// <summary>写入值；多源时广播到所有可写的源。</summary>
        void SetValue(object value);

        /// <summary>底层数据源发生变化。</summary>
        event EventHandler ValueChanged;

        /// <summary>解除对数据源的订阅。</summary>
        void Detach();
    }
}
