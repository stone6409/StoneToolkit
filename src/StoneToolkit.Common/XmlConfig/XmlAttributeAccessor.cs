using System;
using System.Collections.Generic;
using System.Xml;

namespace StoneToolkit.Common.XmlConfig
{
    /// <summary>
    /// XML 节点属性（attribute）的强类型读写访问器。
    /// </summary>
    public static partial class XmlAttributeAccessor
    {
        #region bool property

        public static bool ReadAttribute(XmlNode xmlNode, string name, bool defaultValue)
        {
            XmlAttribute xmlAttribute = xmlNode.Attributes[name];
            if (xmlAttribute != null)
            {
                return ReadAttribute(xmlAttribute.Value, defaultValue);
            }

            return defaultValue;
        }

        public static void WriteAttribute(XmlElement xmlElement, string name, bool value, bool defaultValue = false)
        {
            if (value != defaultValue)
            {
                xmlElement.SetAttribute(name, value.ToString());
            }
        }

        public static bool ReadAttribute(string stringValue, bool defaultValue)
        {
            bool result = defaultValue;
            bool.TryParse(stringValue, out result);
            return result;
        }

        #endregion

        #region int property

        public static int ReadAttribute(XmlNode xmlNode, string name, int defaultValue)
        {
            XmlAttribute xmlAttribute = xmlNode.Attributes[name];
            if (xmlAttribute != null)
            {
                int result = defaultValue;
                int.TryParse(xmlAttribute.Value, out result);
                return result;
            }

            return defaultValue;
        }

        public static int ReadAttribute(string stringValue, int defaultValue)
        {
            int result = defaultValue;
            int.TryParse(stringValue, out result);
            return result;
        }

        public static void WriteAttribute(XmlElement xmlElement, string name, int value, int defaultValue = 0)
        {
            if (!value.Equals(defaultValue))
            {
                xmlElement.SetAttribute(name, value.ToString());
            }
        }

        #endregion

        #region float property

        public static float ReadAttribute(XmlNode xmlNode, string name, float defaultValue)
        {
            XmlAttribute xmlAttribute = xmlNode.Attributes[name];
            if (xmlAttribute != null)
            {
                float result = defaultValue;
                float.TryParse(xmlAttribute.Value, out result);
                return result;
            }

            return defaultValue;
        }

        public static float ReadAttribute(string stringValue, float defaultValue)
        {
            float result = defaultValue;
            float.TryParse(stringValue, out result);
            return result;
        }

        public static void WriteAttribute(XmlElement xmlElement, string name, float value, float defaultValue = 0)
        {
            if (!value.Equals(defaultValue))
            {
                xmlElement.SetAttribute(name, value.ToString());
            }
        }

        #endregion

        #region double property

        public static double ReadAttribute(XmlNode xmlNode, string name, double defaultValue)
        {
            XmlAttribute xmlAttribute = xmlNode.Attributes[name];
            if (xmlAttribute != null)
            {
                double result = defaultValue;
                double.TryParse(xmlAttribute.Value, out result);
                return result;
            }

            return defaultValue;
        }

        public static double ReadAttribute(string stringValue, double defaultValue)
        {
            double result = defaultValue;
            double.TryParse(stringValue, out result);
            return result;
        }

        public static void WriteAttribute(XmlElement xmlElement, string name, double value, double defaultValue = 0)
        {
            if (!value.Equals(defaultValue))
            {
                xmlElement.SetAttribute(name, value.ToString());
            }
        }

        #endregion

        #region decimal property

        public static decimal ReadAttribute(XmlNode xmlNode, string name, decimal defaultValue)
        {
            XmlAttribute xmlAttribute = xmlNode.Attributes[name];
            if (xmlAttribute != null)
            {
                decimal result = defaultValue;
                decimal.TryParse(xmlAttribute.Value, out result);
                return result;
            }

            return defaultValue;
        }

        public static decimal ReadAttribute(string stringValue, decimal defaultValue)
        {
            decimal result = defaultValue;
            decimal.TryParse(stringValue, out result);
            return result;
        }

        public static void WriteAttribute(XmlElement xmlElement, string name, decimal value, decimal defaultValue = 0)
        {
            if (!value.Equals(defaultValue))
            {
                xmlElement.SetAttribute(name, value.ToString());
            }
        }

        #endregion

        #region string property

        public static string ReadAttribute(XmlNode xmlNode, string name, string defaultValue)
        {
            XmlAttribute xmlAttribute = xmlNode.Attributes[name];
            if (xmlAttribute != null)
            {
                return xmlAttribute.Value;
            }

            return defaultValue;
        }

        public static void WriteAttribute(XmlElement xmlElement, string name, string value, string defaultValue = null)
        {
            if (value == defaultValue)
            {
                return;
            }

            // 空值不写入内容，直接移除属性，避免 NullReferenceException
            if (value == null)
            {
                xmlElement.RemoveAttribute(name);
                return;
            }

            xmlElement.SetAttribute(name, value);
        }

        #endregion

        #region DateTime property

        /// <summary>
        /// 时间属性统一使用的写入格式，精确到毫秒，避免序列化后丢失毫秒精度。
        /// </summary>
        public const string DateTimeFormat = "yyyy-MM-dd HH:mm:ss.fff";

        public static DateTime ReadAttribute(XmlNode xmlNode, string name, DateTime defaultValue)
        {
            XmlAttribute xmlAttribute = xmlNode.Attributes[name];
            if (xmlAttribute != null)
            {
                return ParseDateTime(xmlAttribute.Value, defaultValue);
            }

            return defaultValue;
        }

        public static DateTime ReadAttribute(string stringValue, DateTime defaultValue)
        {
            return ParseDateTime(stringValue, defaultValue);
        }

        public static void WriteAttribute(XmlElement xmlElement, string name, DateTime value, DateTime defaultValue = default(DateTime))
        {
            if (value != defaultValue)
            {
                xmlElement.SetAttribute(name, value.ToString(DateTimeFormat));
            }
        }

        /// <summary>
        /// 解析时间文本：优先使用包含毫秒的精确格式，失败后退回通用解析。
        /// </summary>
        private static DateTime ParseDateTime(string text, DateTime defaultValue)
        {
            if (string.IsNullOrEmpty(text))
            {
                return defaultValue;
            }

            DateTime result;

            // 优先尝试使用包含毫秒的精确格式
            if (DateTime.TryParseExact(text,
                new string[]
                {
                    "yyyy-MM-dd HH:mm:ss.fff",
                    "yyyy-MM-ddTHH:mm:ss.fff",
                    "yyyy/MM/dd HH:mm:ss.fff",
                    "yyyy/MM/ddTHH:mm:ss.fff"
                },
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None,
                out result))
            {
                return result;
            }

            // 精确格式失败，退回通用解析
            if (DateTime.TryParse(text, out result))
            {
                return result;
            }

            return defaultValue;
        }

        #endregion

        #region Enum property

        public static TEnum ReadAttribute<TEnum>(XmlNode xmlNode, string name, TEnum defaultValue) where TEnum : struct, Enum
        {
            XmlAttribute xmlAttribute = xmlNode.Attributes[name];
            if (xmlAttribute != null)
            {
                TEnum result = defaultValue;
                Enum.TryParse<TEnum>(xmlAttribute.Value, true, out result);
                return result;
            }

            return defaultValue;
        }

        public static TEnum ReadAttribute<TEnum>(string stringValue, TEnum defaultValue) where TEnum : struct, Enum
        {
            TEnum result = defaultValue;
            Enum.TryParse<TEnum>(stringValue, true, out result);
            return result;
        }

        public static void WriteAttribute<TEnum>(XmlElement xmlElement, string name, TEnum value, TEnum defaultValue) where TEnum : struct, Enum
        {
            if (!EqualityComparer<TEnum>.Default.Equals(value, defaultValue))
            {
                xmlElement.SetAttribute(name, value.ToString());
            }
        }

        #endregion

        /// <summary>
        /// 获取指定名称的子元素；不存在则创建，存在则清空其全部内容。
        /// </summary>
        public static XmlElement GetOrCreateEmptyElement(XmlNode parentNode, string name)
        {
            XmlElement xmlElement = parentNode[name];
            if (xmlElement == null)
            {
                xmlElement = parentNode.OwnerDocument.CreateElement(name);
                parentNode.AppendChild(xmlElement);
            }
            else
            {
                xmlElement.RemoveAll();
            }

            return xmlElement;
        }
    }
}
