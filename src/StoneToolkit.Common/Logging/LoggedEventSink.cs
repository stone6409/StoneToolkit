using Serilog.Core;
using Serilog.Events;
using System;
using System.Collections.Generic;

namespace StoneToolkit.Common.Logging
{
    /// <summary>
    /// 将 Serilog 日志事件转发到 <see cref="Logger.Logged"/> 的 Sink。
    /// </summary>
    internal sealed class LoggedEventSink : ILogEventSink
    {
        private const string MessagePropertyName = "Message";

        private readonly Logger _owner;

        public LoggedEventSink(Logger owner)
        {
            if (owner == null)
            {
                throw new ArgumentNullException(nameof(owner));
            }

            _owner = owner;
        }

        public void Emit(LogEvent logEvent)
        {
            if (logEvent == null)
            {
                return;
            }

            string category;
            string content;
            IReadOnlyDictionary<string, object> properties = ExtractProperties(logEvent, out category, out content);

            _owner.RaiseLogged(
                logEvent.Timestamp.LocalDateTime,
                ToLevelName(logEvent.Level),
                logEvent.RenderMessage(null),
                category,
                content,
                properties);
        }

        private static IReadOnlyDictionary<string, object> ExtractProperties(LogEvent logEvent, out string category, out string content)
        {
            category = null;
            content = null;

            Dictionary<string, object> properties = null;

            foreach (KeyValuePair<string, LogEventPropertyValue> pair in logEvent.Properties)
            {
                if (string.Equals(pair.Key, LoggerProvider.SourceContextPropertyName, StringComparison.Ordinal) ||
                    string.Equals(pair.Key, MessagePropertyName, StringComparison.Ordinal))
                {
                    continue;
                }

                object value = ToObject(pair.Value);

                if (string.Equals(pair.Key, LoggerProvider.CategoryPropertyName, StringComparison.Ordinal))
                {
                    category = value == null ? null : value.ToString();
                    continue;
                }

                if (string.Equals(pair.Key, LoggerProvider.ContentPropertyName, StringComparison.Ordinal))
                {
                    content = value == null ? null : value.ToString();
                    continue;
                }

                if (properties == null)
                {
                    properties = new Dictionary<string, object>(StringComparer.Ordinal);
                }

                properties[pair.Key] = value;
            }

            return properties;
        }

        private static object ToObject(LogEventPropertyValue value)
        {
            ScalarValue scalarValue = value as ScalarValue;

            if (scalarValue != null)
            {
                return scalarValue.Value;
            }

            SequenceValue sequenceValue = value as SequenceValue;

            if (sequenceValue != null)
            {
                List<object> elements = new List<object>(sequenceValue.Elements.Count);

                foreach (LogEventPropertyValue element in sequenceValue.Elements)
                {
                    elements.Add(ToObject(element));
                }

                return elements;
            }

            return value.ToString();
        }

        private static string ToLevelName(LogEventLevel level)
        {
            switch (level)
            {
                case LogEventLevel.Verbose:
                    return "Trace";
                case LogEventLevel.Debug:
                    return "Debug";
                case LogEventLevel.Information:
                    return "Info";
                case LogEventLevel.Warning:
                    return "Warn";
                case LogEventLevel.Error:
                    return "Error";
                case LogEventLevel.Fatal:
                    return "Fatal";
                default:
                    return level.ToString();
            }
        }
    }
}
