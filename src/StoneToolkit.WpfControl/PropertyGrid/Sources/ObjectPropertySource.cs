using System.Collections.Generic;
using System.ComponentModel;
using StoneToolkit.WpfControl.PropertyGrid.Model;
using StoneToolkit.WpfControl.PropertyGrid.ValueAccess;

namespace StoneToolkit.WpfControl.PropertyGrid.Sources
{
    /// <summary>
    /// 单对象的属性来源。
    /// </summary>
    internal sealed class ObjectPropertySource : IPropertySource
    {
        private readonly object _target;
        private readonly bool _isCategorized;
        private readonly PropertyNode _parent;

        private List<PropertyNode> _nodes;

        internal ObjectPropertySource(object target, bool isCategorized, PropertyNode parent)
        {
            _target = target;
            _isCategorized = isCategorized;
            _parent = parent;
        }

        public IReadOnlyList<PropertyNode> GetNodes()
        {
            if (_nodes == null)
            {
                _nodes = BuildNodes();
            }

            return _nodes;
        }

        public IPropertySource CreateChildSource(PropertyNode node)
        {
            return new NestedPropertySource(node, _isCategorized);
        }

        public void Detach()
        {
            if (_nodes == null)
            {
                return;
            }

            for (int i = 0; i < _nodes.Count; i++)
            {
                _nodes[i].Detach();
            }
        }

        private List<PropertyNode> BuildNodes()
        {
            List<PropertyNode> nodes = new List<PropertyNode>();
            if (_target == null)
            {
                return nodes;
            }

            List<PropertyDescriptor> descriptors = PropertyDescriptorProvider.Get(_target, false);
            for (int i = 0; i < descriptors.Count; i++)
            {
                PropertyDescriptor descriptor = descriptors[i];
                if (!descriptor.IsBrowsable)
                {
                    continue;
                }

                IValueAccessor accessor = ValueAccessorFactory.Create(_target, descriptor);
                object value = accessor.GetValue();
                PropertyDescriptorMetadata metadata = PropertyMetadataResolver.Resolve(descriptor, value, _isCategorized);

                nodes.Add(new PropertyNode(metadata, accessor, _target, _parent));
            }

            return nodes;
        }
    }
}
