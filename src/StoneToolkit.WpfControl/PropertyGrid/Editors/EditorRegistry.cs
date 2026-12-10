using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Media;
using StoneToolkit.WpfControl.PropertyGrid.Model;

namespace StoneToolkit.WpfControl.PropertyGrid.Editors
{
    /// <summary>
    /// 编辑器解析表：特性优先，其次按属性注册表，再次按类型注册表，最后按类型转换能力兜底。
    /// </summary>
    internal static class EditorRegistry
    {
        private static readonly Dictionary<Type, Func<PropertyEditorBase>> Factories = CreateFactories();

        internal static PropertyEditorBase Resolve(PropertyNode node)
        {
            if (node == null)
            {
                throw new ArgumentNullException(nameof(node));
            }

            PropertyEditorBase fromAttribute = ResolveFromAttribute(node);
            if (fromAttribute != null)
            {
                return fromAttribute;
            }

            PropertyEditorBase fromRegistry = PropertyEditorRegistry.Resolve(node);
            if (fromRegistry != null)
            {
                return fromRegistry;
            }

            PropertyEditorBase fromValueType = PropertyEditorRegistry.ResolveByValueType(node);
            if (fromValueType != null)
            {
                return fromValueType;
            }

            Type valueType = node.ValueType;

            Func<PropertyEditorBase> factory;
            if ((valueType != null) && Factories.TryGetValue(valueType, out factory))
            {
                return factory();
            }

            if ((valueType != null) && valueType.IsEnum)
            {
                return new EnumPropertyEditor();
            }

            TypeConverter converter = node.Metadata.Descriptor.Converter;
            if ((converter != null) && converter.CanConvertFrom(typeof(string)))
            {
                return new PlainTextPropertyEditor();
            }

            return new ReadOnlyTextPropertyEditor();
        }

        private static Dictionary<Type, Func<PropertyEditorBase>> CreateFactories()
        {
            Dictionary<Type, Func<PropertyEditorBase>> factories = new Dictionary<Type, Func<PropertyEditorBase>>();
            factories.Add(typeof(bool), () => new BoolPropertyEditor());
            factories.Add(typeof(string), () => new PlainTextPropertyEditor());
            factories.Add(typeof(Color), () => new ColorPropertyEditor());
            return factories;
        }

        private static PropertyEditorBase ResolveFromAttribute(PropertyNode node)
        {
            EditorAttribute attribute = FindAttribute<EditorAttribute>(node.Metadata.Descriptor);
            if (attribute == null)
            {
                return null;
            }

            string editorTypeName = attribute.EditorTypeName;
            if (string.IsNullOrEmpty(editorTypeName))
            {
                return null;
            }

            Type editorType = Type.GetType(editorTypeName);
            if (editorType == null)
            {
                return null;
            }

            return Activator.CreateInstance(editorType) as PropertyEditorBase;
        }

        private static T FindAttribute<T>(PropertyDescriptor descriptor) where T : Attribute
        {
            if (descriptor == null)
            {
                return null;
            }

            AttributeCollection attributes = descriptor.Attributes;
            for (int i = 0; i < attributes.Count; i++)
            {
                T match = attributes[i] as T;
                if (match != null)
                {
                    return match;
                }
            }

            return null;
        }
    }
}
