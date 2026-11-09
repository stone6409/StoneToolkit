using System.Collections.Generic;
using StoneToolkit.WpfControl.PropertyGrid.Model;

namespace StoneToolkit.WpfControl.PropertyGrid.Sources
{
    /// <summary>
    /// 可展开属性的子对象来源：惰性读取父节点的值并投影为子节点。
    /// 带最大深度与环引用检测，避免自引用对象无限展开。
    /// </summary>
    internal sealed class NestedPropertySource : IPropertySource
    {
        private const int MaxDepth = 8;

        private static readonly PropertyNode[] EmptyNodes = new PropertyNode[0];

        private readonly PropertyNode _node;
        private readonly bool _isCategorized;

        private ObjectPropertySource _inner;
        private object _innerOwner;

        internal NestedPropertySource(PropertyNode node, bool isCategorized)
        {
            _node = node;
            _isCategorized = isCategorized;
        }

        public IReadOnlyList<PropertyNode> GetNodes()
        {
            EnsureInner();
            return (_inner != null) ? _inner.GetNodes() : EmptyNodes;
        }

        public IPropertySource CreateChildSource(PropertyNode node)
        {
            return new NestedPropertySource(node, _isCategorized);
        }

        public void Detach()
        {
            if (_inner != null)
            {
                _inner.Detach();
                _inner = null;
                _innerOwner = null;
            }
        }

        private void EnsureInner()
        {
            if (_node.Depth >= MaxDepth)
            {
                return;
            }

            object owner = _node.Value;
            if (owner == null)
            {
                _inner = null;
                _innerOwner = null;
                return;
            }

            if ((_inner != null) && ReferenceEquals(owner, _innerOwner))
            {
                return;
            }

            if (_node.IsCyclicOwner(owner))
            {
                _inner = null;
                _innerOwner = null;
                return;
            }

            _inner = new ObjectPropertySource(owner, _isCategorized, _node);
            _innerOwner = owner;
        }
    }
}
