using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace StoneToolkit.WpfControl.PropertyGrid.ValueAccess
{
    /// <summary>
    /// 按目标对象数量选择访问器实现：单对象用 <see cref="SingleValueAccessor"/>，
    /// 多对象用 <see cref="CompositeValueAccessor"/>。
    /// </summary>
    internal static class ValueAccessorFactory
    {
        internal static IValueAccessor Create(object target, PropertyDescriptor descriptor)
        {
            return new SingleValueAccessor(target, descriptor);
        }

        internal static IValueAccessor Create(IReadOnlyList<object> targets, IReadOnlyList<PropertyDescriptor> descriptors)
        {
            if (targets == null)
            {
                throw new ArgumentNullException(nameof(targets));
            }

            if (descriptors == null)
            {
                throw new ArgumentNullException(nameof(descriptors));
            }

            if (targets.Count != descriptors.Count)
            {
                throw new ArgumentException("目标对象数量与属性描述符数量不一致。", nameof(descriptors));
            }

            if (targets.Count == 1)
            {
                return new SingleValueAccessor(targets[0], descriptors[0]);
            }

            List<IValueAccessor> sources = new List<IValueAccessor>(targets.Count);
            for (int i = 0; i < targets.Count; i++)
            {
                sources.Add(new SingleValueAccessor(targets[i], descriptors[i]));
            }

            return new CompositeValueAccessor(sources);
        }
    }
}
