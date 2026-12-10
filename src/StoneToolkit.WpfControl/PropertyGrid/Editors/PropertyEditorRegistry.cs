using System;
using System.Collections.Generic;
using System.ComponentModel;
using StoneToolkit.WpfControl.PropertyGrid.Model;

namespace StoneToolkit.WpfControl.PropertyGrid.Editors
{
    /// <summary>
    /// 属性级编辑器注册表：按「属性所属类型 + 属性名」提供编辑器工厂。
    /// <para>
    /// 用于「同一类型的不同属性需要不同编辑器」的场景，且避免模型层引用编辑器所在程序集：
    /// 由宿主程序在启动时注册，<see cref="EditorRegistry"/> 解析时按
    /// 特性 → 注册表 → 类型表 → 类型转换器 的顺序查找。
    /// </para>
    /// <para>
    /// 查找沿 <see cref="Type.BaseType"/> 链向上回溯，因此注册基类（如 <c>Element</c>）
    /// 即可覆盖其所有派生类；同一属性被派生类重复注册时以派生类为准。
    /// </para>
    /// </summary>
    public static class PropertyEditorRegistry
    {
        private static readonly object SyncRoot = new object();

        private static readonly Dictionary<Type, Dictionary<string, Func<PropertyEditorBase>>> Factories =
            new Dictionary<Type, Dictionary<string, Func<PropertyEditorBase>>>();

        private static readonly Dictionary<Type, Func<PropertyEditorBase>> ValueTypeFactories =
            new Dictionary<Type, Func<PropertyEditorBase>>();

        /// <summary>为指定类型的指定属性注册编辑器工厂；同键重复注册时后者覆盖前者。</summary>
        public static void Register(Type ownerType, string propertyName, Func<PropertyEditorBase> factory)
        {
            if (ownerType == null)
            {
                throw new ArgumentNullException("ownerType");
            }

            if (string.IsNullOrEmpty(propertyName))
            {
                throw new ArgumentException("属性名不能为空。", "propertyName");
            }

            if (factory == null)
            {
                throw new ArgumentNullException("factory");
            }

            lock (SyncRoot)
            {
                Dictionary<string, Func<PropertyEditorBase>> properties;
                if (!Factories.TryGetValue(ownerType, out properties))
                {
                    properties = new Dictionary<string, Func<PropertyEditorBase>>(StringComparer.Ordinal);
                    Factories.Add(ownerType, properties);
                }

                properties[propertyName] = factory;
            }
        }

        /// <summary>泛型重载：为 <typeparamref name="TOwner"/> 的指定属性注册编辑器工厂。</summary>
        public static void Register<TOwner>(string propertyName, Func<PropertyEditorBase> factory)
        {
            Register(typeof(TOwner), propertyName, factory);
        }

        /// <summary>移除注册；返回是否确实存在该注册项。</summary>
        public static bool Unregister(Type ownerType, string propertyName)
        {
            if ((ownerType == null) || string.IsNullOrEmpty(propertyName))
            {
                return false;
            }

            lock (SyncRoot)
            {
                Dictionary<string, Func<PropertyEditorBase>> properties;
                if (!Factories.TryGetValue(ownerType, out properties))
                {
                    return false;
                }

                bool removed = properties.Remove(propertyName);

                if (properties.Count == 0)
                {
                    Factories.Remove(ownerType);
                }

                return removed;
            }
        }

        /// <summary>
        /// 按「属性值类型」注册编辑器工厂：所有该类型（含派生类）的属性共用同一编辑器，
        /// 无需逐个属性登记。同类型重复注册时后者覆盖前者。
        /// </summary>
        public static void RegisterValueType(Type valueType, Func<PropertyEditorBase> factory)
        {
            if (valueType == null)
            {
                throw new ArgumentNullException("valueType");
            }

            if (factory == null)
            {
                throw new ArgumentNullException("factory");
            }

            lock (SyncRoot)
            {
                ValueTypeFactories[valueType] = factory;
            }
        }

        /// <summary>移除按值类型的注册；返回是否确实存在该注册项。</summary>
        public static bool UnregisterValueType(Type valueType)
        {
            if (valueType == null)
            {
                return false;
            }

            lock (SyncRoot)
            {
                return ValueTypeFactories.Remove(valueType);
            }
        }

        /// <summary>按节点声明的值类型解析编辑器（沿基类链回溯）；未注册时返回 <c>null</c>。</summary>
        internal static PropertyEditorBase ResolveByValueType(PropertyNode node)
        {
            if (node == null)
            {
                return null;
            }

            Type valueType = node.ValueType;
            if (valueType == null)
            {
                return null;
            }

            lock (SyncRoot)
            {
                for (Type type = valueType; type != null; type = type.BaseType)
                {
                    Func<PropertyEditorBase> factory;
                    if (ValueTypeFactories.TryGetValue(type, out factory))
                    {
                        return factory();
                    }
                }
            }

            return null;
        }

        /// <summary>按节点解析已注册的编辑器；未注册时返回 <c>null</c>。</summary>
        internal static PropertyEditorBase Resolve(PropertyNode node)
        {
            if (node == null)
            {
                return null;
            }

            PropertyDescriptor descriptor = node.Metadata.Descriptor;
            if (descriptor == null)
            {
                return null;
            }

            string propertyName = node.Name;
            if (string.IsNullOrEmpty(propertyName))
            {
                return null;
            }

            Func<PropertyEditorBase> factory = FindFactory(descriptor.ComponentType, propertyName);

            return (factory != null) ? factory() : null;
        }

        private static Func<PropertyEditorBase> FindFactory(Type ownerType, string propertyName)
        {
            if (ownerType == null)
            {
                return null;
            }

            lock (SyncRoot)
            {
                for (Type type = ownerType; type != null; type = type.BaseType)
                {
                    Dictionary<string, Func<PropertyEditorBase>> properties;
                    if (!Factories.TryGetValue(type, out properties))
                    {
                        continue;
                    }

                    Func<PropertyEditorBase> factory;
                    if (properties.TryGetValue(propertyName, out factory))
                    {
                        return factory;
                    }
                }
            }

            return null;
        }
    }
}
