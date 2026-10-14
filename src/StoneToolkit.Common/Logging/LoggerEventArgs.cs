using System;
using System.Collections.Generic;

namespace StoneToolkit.Common.Logging
{
    public class LoggerEventArgs : EventArgs
    {
        public LoggerEventArgs(DateTime time, string level, string message)
            : this(time, level, message, null, null, null)
        {
        }

        public LoggerEventArgs(DateTime time, string level, string message, string category, string content, IReadOnlyDictionary<string, object> properties)
        {
            Time = time;
            Level = level;
            Message = message;
            Category = category;
            Content = content;
            Properties = properties;
        }

        public DateTime Time { get; set; }

        public string Level { get; set; }

        public string Message { get; set; }

        /// <summary>
        /// 结构化日志中的 Category 属性，非结构化日志时为 null。
        /// </summary>
        public string Category { get; set; }

        /// <summary>
        /// 结构化日志中的 Content 属性，非结构化日志时为 null。
        /// </summary>
        public string Content { get; set; }

        /// <summary>
        /// 除 SourceContext、Message、Category、Content 之外的其它结构化属性，没有时为 null。
        /// </summary>
        public IReadOnlyDictionary<string, object> Properties { get; private set; }

        public override string ToString()
        {
            return string.Format("Time: {0}, Level: {1}, Message: {2}", Time, Level, Message);
        }
    }
}
