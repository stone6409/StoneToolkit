using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace StoneToolkit.WpfControl.PropertyGrid.Model
{
    /// <summary>
    /// 枚举选项解析：显示名按 <see cref="DisplayAttribute"/> → <see cref="DescriptionAttribute"/> → 字段名 回退。
    /// </summary>
    internal static class EnumOptionProvider
    {
        internal static Dictionary<string, object> GetDisplayNameAndValues(Type enumType)
        {
            if (enumType == null)
            {
                throw new ArgumentNullException(nameof(enumType));
            }

            if (!enumType.IsEnum)
            {
                throw new ArgumentException("类型必须是枚举类型。", nameof(enumType));
            }

            Dictionary<string, object> options = new Dictionary<string, object>();
            FieldInfo[] fields = enumType.GetFields(BindingFlags.Public | BindingFlags.Static);

            for (int i = 0; i < fields.Length; i++)
            {
                object value = fields[i].GetValue(null);
                string displayName = ResolveDisplayName(fields[i], value);

                string uniqueName = displayName;
                int suffix = 1;
                while (options.ContainsKey(uniqueName))
                {
                    uniqueName = displayName + "(" + suffix + ")";
                    suffix++;
                }

                options.Add(uniqueName, value);
            }

            return options;
        }

        private static string ResolveDisplayName(FieldInfo field, object value)
        {
            DisplayAttribute display = field.GetCustomAttribute<DisplayAttribute>();
            if (display != null)
            {
                string name = display.GetName();
                if (!string.IsNullOrEmpty(name))
                {
                    return name;
                }
            }

            DescriptionAttribute description = field.GetCustomAttribute<DescriptionAttribute>();
            if ((description != null) && !string.IsNullOrEmpty(description.Description))
            {
                return description.Description;
            }

            return (value != null) ? value.ToString() : string.Empty;
        }
    }
}
