using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using StoneToolkit.WpfControl.PropertyGrid.Attributes;

namespace StoneToolkit.WpfControl.PropertyGrid.Model
{
    /// <summary>
    /// 把 <see cref="PropertyDescriptor"/> 上的特性翻译成 <see cref="PropertyDescriptorMetadata"/>。
    /// 所有解析链都在这里集中，避免散落在控件与容器中。
    /// </summary>
    internal static class PropertyMetadataResolver
    {
        /// <summary>未标注 <see cref="CategoryAttribute"/> 时的分类名。</summary>
        internal const string UncategorizedName = "杂项";

        internal static PropertyDescriptorMetadata Resolve(PropertyDescriptor descriptor, object value, bool isCategorized)
        {
            if (descriptor == null)
            {
                throw new ArgumentNullException(nameof(descriptor));
            }

            return new PropertyDescriptorMetadata(
                descriptor,
                ResolveDisplayName(descriptor),
                ResolveCategory(descriptor),
                ResolveDescription(descriptor),
                ResolveOrder(descriptor, isCategorized),
                ResolveDefaultValue(descriptor),
                descriptor.IsReadOnly,
                ResolveIsExpandable(descriptor, value));
        }

        private static string ResolveDisplayName(PropertyDescriptor descriptor)
        {
            DisplayAttribute display = FindAttribute<DisplayAttribute>(descriptor);
            string displayName = (display != null) ? display.GetName() : null;

            if (string.IsNullOrEmpty(displayName))
            {
                displayName = descriptor.DisplayName;
            }

            if (string.IsNullOrEmpty(displayName))
            {
                displayName = descriptor.Name;
            }

            ParenthesizePropertyNameAttribute parenthesize = FindAttribute<ParenthesizePropertyNameAttribute>(descriptor);
            if ((parenthesize != null) && parenthesize.NeedParenthesis)
            {
                displayName = "(" + displayName + ")";
            }

            return displayName;
        }

        private static string ResolveCategory(PropertyDescriptor descriptor)
        {
            CategoryAttribute category = FindAttribute<CategoryAttribute>(descriptor);
            if ((category != null) && !string.IsNullOrEmpty(category.Category))
            {
                return category.Category;
            }

            return UncategorizedName;
        }

        private static string ResolveDescription(PropertyDescriptor descriptor)
        {
            DisplayAttribute display = FindAttribute<DisplayAttribute>(descriptor);
            if (display != null)
            {
                string description = display.GetDescription();
                if (!string.IsNullOrEmpty(description))
                {
                    return description;
                }
            }

            DescriptionAttribute attribute = FindAttribute<DescriptionAttribute>(descriptor);
            if ((attribute != null) && !string.IsNullOrEmpty(attribute.Description))
            {
                return attribute.Description;
            }

            return descriptor.Description;
        }

        private static int ResolveOrder(PropertyDescriptor descriptor, bool isCategorized)
        {
            DisplayAttribute display = FindAttribute<DisplayAttribute>(descriptor);
            if (display != null)
            {
                int? order = display.GetOrder();
                if (order.HasValue)
                {
                    return order.Value;
                }
            }

            UsageContextEnum expected = isCategorized ? UsageContextEnum.Categorized : UsageContextEnum.Alphabetical;
            PropertyOrderAttribute[] attributes = FindAttributes<PropertyOrderAttribute>(descriptor);
            for (int i = 0; i < attributes.Length; i++)
            {
                UsageContextEnum context = attributes[i].UsageContext;
                if ((context == expected) || (context == UsageContextEnum.Both))
                {
                    return attributes[i].Order;
                }
            }

            return int.MaxValue;
        }

        private static object ResolveDefaultValue(PropertyDescriptor descriptor)
        {
            DefaultValueAttribute attribute = FindAttribute<DefaultValueAttribute>(descriptor);
            return (attribute != null) ? attribute.Value : null;
        }

        private static bool ResolveIsExpandable(PropertyDescriptor descriptor, object value)
        {
            if (descriptor.Converter is ExpandableObjectConverter)
            {
                return true;
            }

            if (value == null)
            {
                return false;
            }

            Type valueType = value.GetType();
            if (IsSimpleType(valueType))
            {
                return false;
            }

            TypeConverter converter = TypeDescriptor.GetConverter(valueType);
            return (converter != null) && converter.GetPropertiesSupported();
        }

        private static bool IsSimpleType(Type type)
        {
            return type.IsPrimitive
                || type.IsEnum
                || (type == typeof(string))
                || (type == typeof(decimal))
                || (type == typeof(DateTime))
                || (type == typeof(DateTimeOffset))
                || (type == typeof(TimeSpan))
                || (type == typeof(Guid));
        }

        private static T FindAttribute<T>(PropertyDescriptor descriptor) where T : Attribute
        {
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

        private static T[] FindAttributes<T>(PropertyDescriptor descriptor) where T : Attribute
        {
            List<T> matches = new List<T>();
            AttributeCollection attributes = descriptor.Attributes;
            for (int i = 0; i < attributes.Count; i++)
            {
                T match = attributes[i] as T;
                if (match != null)
                {
                    matches.Add(match);
                }
            }

            return matches.ToArray();
        }
    }
}
