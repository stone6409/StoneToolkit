using System;
using System.ComponentModel;

namespace StoneToolkit.WpfControl.PropertyGrid.Model
{
    /// <summary>
    /// 单个属性的静态元数据，只描述"如何显示"，不持有任何运行时值。
    /// </summary>
    internal sealed class PropertyDescriptorMetadata
    {
        internal PropertyDescriptorMetadata(
            PropertyDescriptor descriptor,
            string displayName,
            string category,
            string description,
            int order,
            object defaultValue,
            bool isReadOnly,
            bool isExpandable)
        {
            Descriptor = descriptor;
            Name = descriptor.Name;
            ValueType = descriptor.PropertyType;
            DisplayName = displayName;
            Category = category;
            Description = description;
            Order = order;
            DefaultValue = defaultValue;
            IsReadOnly = isReadOnly;
            IsExpandable = isExpandable;
        }

        /// <summary>属性描述符（用于解析编辑器特性）。</summary>
        internal PropertyDescriptor Descriptor { get; private set; }

        internal string Name { get; private set; }

        internal Type ValueType { get; private set; }

        internal string DisplayName { get; private set; }

        internal string Category { get; private set; }

        internal string Description { get; private set; }

        /// <summary>显示顺序，始终为具体数值（未指定时为 <see cref="int.MaxValue"/>）。</summary>
        internal int Order { get; private set; }

        internal object DefaultValue { get; private set; }

        internal bool IsReadOnly { get; private set; }

        internal bool IsExpandable { get; private set; }
    }
}
