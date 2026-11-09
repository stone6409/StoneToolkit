namespace StoneToolkit.WpfControl.PropertyGrid.Model
{
    /// <summary>
    /// 属性项的分组与排序模式。
    /// </summary>
    internal enum PropertyGroupMode
    {
        /// <summary>
        /// 不分组，组内按显示顺序（<c>DisplayAttribute.Order</c> → <c>PropertyOrderAttribute</c> → 显示名）。
        /// 用于可展开项的子属性（嵌套层）。
        /// </summary>
        Flat,

        /// <summary>
        /// 按分类分组：分类按 <c>PropertyGrid.CategoryOrder</c> → 首次出现顺序排列，
        /// 组内按显示顺序排列。
        /// </summary>
        Categorized,

        /// <summary>
        /// 不分组，组内仅按显示名排序（当前区域性，中文即拼音）。忽略显式顺序。
        /// </summary>
        Alphabetical
    }
}
