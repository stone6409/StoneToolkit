using Serilog.Events;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace StoneToolkit.Common.Logging
{
    public class Logger : IDisposable
    {
        private Serilog.ILogger _logger;

        public event EventHandler<LoggerEventArgs> Logged;

        public Logger()
        {
        }

        public Logger(Serilog.ILogger logger)
        {
            _logger = logger;
        }

        public Serilog.ILogger SerilogLogger
        {
            get
            {
                return _logger;
            }
            internal set
            {
                _logger = value;
            }
        }

        public string LogsFolder { get; internal set; }

        public bool IsEnabled(LogEventLevel level)
        {
            return _logger != null && _logger.IsEnabled(level);
        }

        public void Trace(string message)
        {
            Write(LogEventLevel.Verbose, message);
        }

        public void Trace(string format, params object[] args)
        {
            Write(LogEventLevel.Verbose, Format(format, args));
        }

        public void Debug(string message)
        {
            Write(LogEventLevel.Debug, message);
        }

        public void Debug(string format, params object[] args)
        {
            Write(LogEventLevel.Debug, Format(format, args));
        }

        public void Info(string message)
        {
            Write(LogEventLevel.Information, message);
        }

        public void Info(string format, params object[] args)
        {
            Write(LogEventLevel.Information, Format(format, args));
        }

        public void Warn(string message)
        {
            Write(LogEventLevel.Warning, message);
        }

        public void Error(string message)
        {
            Write(LogEventLevel.Error, message);
        }

        public void Error(string message, Exception exception)
        {
            Write(LogEventLevel.Error, message, exception);
        }

        public void Fatal(string message)
        {
            Write(LogEventLevel.Fatal, message);
        }

        public void Fatal(string message, Exception exception)
        {
            Write(LogEventLevel.Fatal, message, exception);
        }

        public void Write(LogEventLevel level, string message)
        {
            Write(level, message, null, null);
        }

        public void Write(LogEventLevel level, string message, Exception exception)
        {
            Write(level, message, exception, null);
        }

        public void Write(LogEventLevel level, string message, IEnumerable<KeyValuePair<string, object>> properties)
        {
            Write(level, message, null, properties);
        }

        public void Write(LogEventLevel level, string message, Exception exception, IEnumerable<KeyValuePair<string, object>> properties)
        {
            Serilog.ILogger logger = _logger;

            if (logger == null || !logger.IsEnabled(level))
            {
                return;
            }

            if (properties != null)
            {
                foreach (KeyValuePair<string, object> property in properties)
                {
                    logger = logger.ForContext(property.Key, property.Value, false);
                }
            }

            // 以字面量方式写入消息体，避免调用方内容中的 { } 被当作消息模板解析
            logger.Write(level, exception, "{Message:l}", message);
        }

        /// <summary>
        /// 由日志 Sink 调用，向 <see cref="Logged"/> 订阅者推送一条日志。
        /// </summary>
        internal void RaiseLogged(DateTime time, string level, string message, string category, string content, IReadOnlyDictionary<string, object> properties)
        {
            EventHandler<LoggerEventArgs> handler = Logged;

            if (handler == null)
            {
                return;
            }

            try
            {
                handler(this, new LoggerEventArgs(time, level, message, category, content, properties));
            }
            catch
            {
                // 日志事件订阅者的异常不应影响日志写入方
            }
        }

        public void Dispose()
        {
            IDisposable disposable = _logger as IDisposable;

            if (disposable != null)
            {
                disposable.Dispose();
            }

            _logger = null;
        }

        private static string Format(string format, object[] args)
        {
            if (args == null || args.Length == 0)
            {
                return format;
            }

            return string.Format(CultureInfo.CurrentCulture, format, args);
        }
    }
}
