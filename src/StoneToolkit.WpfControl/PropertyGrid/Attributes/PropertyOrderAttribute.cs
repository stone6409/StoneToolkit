using System;

namespace StoneToolkit.WpfControl.PropertyGrid.Attributes
{
    /// <summary>
    /// 指定属性在 PropertyGrid 中的显示顺序；可分别针对分类模式与字母模式生效。
    /// </summary>
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = true, Inherited = true)]
    public sealed class PropertyOrderAttribute : Attribute
    {
        public PropertyOrderAttribute(int order)
            : this(order, UsageContextEnum.Both)
        {
        }

        public PropertyOrderAttribute(int order, UsageContextEnum usageContext)
        {
            Order = order;
            UsageContext = usageContext;
        }

        /// <summary>顺序值，越小越靠前。</summary>
        public int Order { get; set; }

        /// <summary>该顺序值适用的展示模式。</summary>
        public UsageContextEnum UsageContext { get; set; }

        /// <summary>允许同一属性标注多条；用自身作为类型标识以便特性去重。</summary>
        public override object TypeId
        {
            get { return this; }
        }
    }
}
