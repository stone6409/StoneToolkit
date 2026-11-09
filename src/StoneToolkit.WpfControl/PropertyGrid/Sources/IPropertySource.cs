using System.Collections.Generic;
using StoneToolkit.WpfControl.PropertyGrid.Model;

namespace StoneToolkit.WpfControl.PropertyGrid.Sources
{
    /// <summary>
    /// 属性来源：负责把"某个对象（或一组对象）"投影成属性节点列表。
    /// 单对象、多对象、可展开子对象各有一种实现。
    /// </summary>
    internal interface IPropertySource
    {
        /// <summary>获取属性节点（首次调用时构建并缓存）。</summary>
        IReadOnlyList<PropertyNode> GetNodes();

        /// <summary>为可展开节点的子对象创建新的来源（延迟到展开时才真正读取）。</summary>
        IPropertySource CreateChildSource(PropertyNode node);

        /// <summary>解除对所有值源的订阅。</summary>
        void Detach();
    }
}
