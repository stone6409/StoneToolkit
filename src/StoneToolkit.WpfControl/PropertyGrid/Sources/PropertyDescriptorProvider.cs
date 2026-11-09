using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;

namespace StoneToolkit.WpfControl.PropertyGrid.Sources
{
    /// <summary>
    /// 统一的属性描述符枚举：兼容 <see cref="ICustomTypeDescriptor"/>、
    /// <c>ICustomTypeProvider</c> 与自定义 <see cref="TypeConverter"/> 三种情形。
    /// </summary>
    internal static class PropertyDescriptorProvider
    {
        internal static List<PropertyDescriptor> Get(object instance, bool hideInherited)
        {
            List<PropertyDescriptor> result = new List<PropertyDescriptor>();
            if (instance == null)
            {
                return result;
            }

            PropertyDescriptorCollection collection = ResolveCollection(instance);
            if (collection == null)
            {
                return result;
            }

            Type instanceType = instance.GetType();
            for (int i = 0; i < collection.Count; i++)
            {
                PropertyDescriptor descriptor = collection[i];
                if (descriptor == null)
                {
                    continue;
                }

                if (hideInherited && (descriptor.ComponentType != instanceType))
                {
                    continue;
                }

                result.Add(descriptor);
            }

            return result;
        }

        private static PropertyDescriptorCollection ResolveCollection(object instance)
        {
            TypeConverter converter = TypeDescriptor.GetConverter(instance);
            if ((converter != null) && converter.GetPropertiesSupported())
            {
                try
                {
                    PropertyDescriptorCollection fromConverter = converter.GetProperties(instance);
                    if (fromConverter != null)
                    {
                        return fromConverter;
                    }
                }
                catch (Exception)
                {
                    // 自定义转换器抛异常时退回反射枚举。
                }
            }

            ICustomTypeDescriptor customDescriptor = instance as ICustomTypeDescriptor;
            if (customDescriptor != null)
            {
                return customDescriptor.GetProperties();
            }

            return TypeDescriptor.GetProperties(ResolveCustomType(instance));
        }

        private static Type ResolveCustomType(object instance)
        {
            Type instanceType = instance.GetType();
            if (instanceType.GetInterface("ICustomTypeProvider", true) == null)
            {
                return instanceType;
            }

            MethodInfo method = instanceType.GetMethod("GetCustomType");
            if (method == null)
            {
                return instanceType;
            }

            Type customType = method.Invoke(instance, null) as Type;
            return (customType != null) ? customType : instanceType;
        }
    }
}
