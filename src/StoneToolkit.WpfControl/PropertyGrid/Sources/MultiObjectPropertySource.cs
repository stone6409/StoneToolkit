using System;
using System.Collections.Generic;
using System.ComponentModel;
using StoneToolkit.WpfControl.PropertyGrid.Model;
using StoneToolkit.WpfControl.PropertyGrid.ValueAccess;

namespace StoneToolkit.WpfControl.PropertyGrid.Sources
{
    /// <summary>
    /// 多对象的属性来源：只保留所有对象共有的属性。
    /// 求交用 (名称, 类型) 哈希集，复杂度 O(n+m)；顺序沿用第一个对象的属性顺序。
    /// </summary>
    internal sealed class MultiObjectPropertySource : IPropertySource
    {
        private readonly IReadOnlyList<object> _targets;
        private readonly bool _isCategorized;

        private List<PropertyNode> _nodes;

        internal MultiObjectPropertySource(IReadOnlyList<object> targets, bool isCategorized)
        {
            if (targets == null)
            {
                throw new ArgumentNullException(nameof(targets));
            }

            _targets = targets;
            _isCategorized = isCategorized;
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
            // 公共属性不参与展开，正常情况下不会被调用。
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
            if ((_targets == null) || (_targets.Count == 0))
            {
                return nodes;
            }

            List<List<PropertyDescriptor>> descriptorsPerTarget = new List<List<PropertyDescriptor>>(_targets.Count);
            for (int i = 0; i < _targets.Count; i++)
            {
                descriptorsPerTarget.Add(PropertyDescriptorProvider.Get(_targets[i], false));
            }

            // 除第一个对象外，其余对象按 (名称|类型) 建索引，避免逐条线性查找。
            List<Dictionary<string, PropertyDescriptor>> indexes = new List<Dictionary<string, PropertyDescriptor>>(descriptorsPerTarget.Count - 1);
            for (int i = 1; i < descriptorsPerTarget.Count; i++)
            {
                indexes.Add(BuildIndex(descriptorsPerTarget[i]));
            }

            List<PropertyDescriptor> firstDescriptors = descriptorsPerTarget[0];
            for (int i = 0; i < firstDescriptors.Count; i++)
            {
                PropertyDescriptor candidate = firstDescriptors[i];
                if (!candidate.IsBrowsable)
                {
                    continue;
                }

                string key = BuildKey(candidate);
                List<PropertyDescriptor> matches = new List<PropertyDescriptor>(_targets.Count);
                matches.Add(candidate);

                bool isCommon = true;
                for (int index = 0; index < indexes.Count; index++)
                {
                    PropertyDescriptor match;
                    if (!indexes[index].TryGetValue(key, out match))
                    {
                        isCommon = false;
                        break;
                    }

                    matches.Add(match);
                }

                if (!isCommon)
                {
                    continue;
                }

                IValueAccessor accessor = ValueAccessorFactory.Create(_targets, matches);
                object value = accessor.GetValue();
                PropertyDescriptorMetadata metadata = PropertyMetadataResolver.Resolve(candidate, value, _isCategorized);

                nodes.Add(new PropertyNode(metadata, accessor, null, null));
            }

            return nodes;
        }

        private static Dictionary<string, PropertyDescriptor> BuildIndex(List<PropertyDescriptor> descriptors)
        {
            Dictionary<string, PropertyDescriptor> index = new Dictionary<string, PropertyDescriptor>(descriptors.Count);
            for (int i = 0; i < descriptors.Count; i++)
            {
                PropertyDescriptor descriptor = descriptors[i];
                if (descriptor == null)
                {
                    continue;
                }

                string key = BuildKey(descriptor);
                if (!index.ContainsKey(key))
                {
                    index.Add(key, descriptor);
                }
            }

            return index;
        }

        private static string BuildKey(PropertyDescriptor descriptor)
        {
            Type propertyType = descriptor.PropertyType;
            string typeName = (propertyType != null) ? propertyType.AssemblyQualifiedName : string.Empty;
            return descriptor.Name + "|" + typeName;
        }
    }
}
