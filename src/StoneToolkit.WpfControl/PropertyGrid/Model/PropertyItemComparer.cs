using System;
using System.Collections.Generic;

namespace StoneToolkit.WpfControl.PropertyGrid.Model
{
    /// <summary>
    /// 属性项排序比较器。提供两种口径：
    /// <list type="bullet">
    /// <item><see cref="DeclarationOrder"/>：显示顺序（<c>DisplayAttribute.Order</c> → <c>PropertyOrderAttribute</c>）→ 显示名。</item>
    /// <item><see cref="Alphabetical"/>：仅按显示名（当前区域性，中文即拼音），忽略显式顺序。</item>
    /// </list>
    /// 分类不参与比较——分类的先后由 <see cref="PropertyGroupBuilder"/> 决定。
    /// </summary>
    internal sealed class PropertyItemComparer : IComparer<PropertyItem>
    {
        /// <summary>按显示顺序：Order → 显示名。用于分类模式的组内排序与嵌套层。</summary>
        internal static readonly PropertyItemComparer DeclarationOrder = new PropertyItemComparer(true);

        /// <summary>仅按显示名排序。用于字母模式。</summary>
        internal static readonly PropertyItemComparer Alphabetical = new PropertyItemComparer(false);

        private readonly bool _useExplicitOrder;

        private PropertyItemComparer(bool useExplicitOrder)
        {
            _useExplicitOrder = useExplicitOrder;
        }

        public int Compare(PropertyItem x, PropertyItem y)
        {
            if (ReferenceEquals(x, y))
            {
                return 0;
            }

            if (x == null)
            {
                return -1;
            }

            if (y == null)
            {
                return 1;
            }

            if (_useExplicitOrder)
            {
                int order = x.PropertyOrder.CompareTo(y.PropertyOrder);
                if (order != 0)
                {
                    return order;
                }
            }

            return string.Compare(x.DisplayName, y.DisplayName, StringComparison.CurrentCultureIgnoreCase);
        }
    }
}
