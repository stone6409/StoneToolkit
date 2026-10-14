using Serilog;
using Serilog.Events;
using System;
using System.Collections.Concurrent;
using System.IO;

namespace StoneToolkit.Common.Logging
{
    public sealed class LoggerProvider : IDisposable
    {
        internal const string SourceContextPropertyName = "SourceContext";
        internal const string CategoryPropertyName = "Category";
        internal const string ContentPropertyName = "Content";

        private const string OutputTemplate = "{Timestamp:yyyy-MM-dd HH:mm:ss.fff} {Level:u} {Message:lj}{NewLine}{Exception}";

        private const string ExceptionOutputTemplate = "{Timestamp:yyyy-MM-dd HH:mm:ss.fff} {Level:u} {Message:lj}{NewLine}logger: {SourceContext}{NewLine}exception: {Exception}{NewLine}==============================={NewLine}";

        private const string LogFileName = "log.log";
        private const string ExceptionLogFileName = "exception.log";

        private readonly ConcurrentDictionary<string, Logger> _loggers = new ConcurrentDictionary<string, Logger>(StringComparer.OrdinalIgnoreCase);

        public LoggerProvider()
        {
        }

        private static LoggerProvider _current;

        public static LoggerProvider Current
        {
            get
            {
                if (_current == null)
                {
                    _current = new LoggerProvider();
                }

                return _current;
            }
        }

        public Logger CreateLogger(string name)
        {
            Logger logger;

            if (!_loggers.TryGetValue(name, out logger))
            {
                logger = CreateLoggerInternal(name);
                _loggers.TryAdd(name, logger);
            }

            return logger;
        }

        private Logger CreateLoggerInternal(string name)
        {
            Logger logger = new Logger();

            logger.SerilogLogger = new LoggerConfiguration()
                .MinimumLevel.Verbose()
                .Enrich.WithProperty(SourceContextPropertyName, name)
                .WriteTo.Sink(new LoggedEventSink(logger), LogEventLevel.Verbose)
                .CreateLogger();

            return logger;
        }

        public Logger CreateLogger(string name, string logsFolder, bool onlyEventSink = false)
        {
            Logger logger;

            if (!_loggers.TryGetValue(name, out logger))
            {
                logger = CreateLoggerInternal(name, logsFolder, onlyEventSink);
                _loggers.TryAdd(name, logger);
            }

            return logger;
        }

        private Logger CreateLoggerInternal(string name, string logsFolder, bool onlyEventSink = false)
        {
            if (string.IsNullOrEmpty(logsFolder))
            {
                return CreateLoggerInternal(name);
            }

            Directory.CreateDirectory(logsFolder);

            Logger logger = new Logger();
            logger.LogsFolder = logsFolder;

            LoggerConfiguration configuration = new LoggerConfiguration()
                .MinimumLevel.Verbose()
                .Enrich.WithProperty(SourceContextPropertyName, name);

            if (!onlyEventSink)
            {
                configuration = configuration
                    .WriteTo.Console(outputTemplate: OutputTemplate, restrictedToMinimumLevel: LogEventLevel.Verbose)
                    .WriteTo.File(
                        Path.Combine(logsFolder, LogFileName),
                        restrictedToMinimumLevel: LogEventLevel.Verbose,
                        outputTemplate: OutputTemplate,
                        rollingInterval: RollingInterval.Day,
                        shared: true)
                    .WriteTo.File(
                        Path.Combine(logsFolder, ExceptionLogFileName),
                        restrictedToMinimumLevel: LogEventLevel.Error,
                        outputTemplate: ExceptionOutputTemplate,
                        rollingInterval: RollingInterval.Day,
                        shared: true);
            }

            configuration = configuration.WriteTo.Sink(new LoggedEventSink(logger), LogEventLevel.Verbose);

            logger.SerilogLogger = configuration.CreateLogger();

            return logger;
        }

        public void Dispose()
        {
            foreach (Logger logger in _loggers.Values)
            {
                logger.Dispose();
            }

            _loggers.Clear();
        }

        internal static void Shutdown()
        {
            LoggerProvider provider = _current;
            _current = null;

            if (provider != null)
            {
                provider.Dispose();
            }
        }
    }
}
