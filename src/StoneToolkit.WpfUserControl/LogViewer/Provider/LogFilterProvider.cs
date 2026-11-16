using StoneToolkit.Common.Utilities;
using StoneToolkit.WpfUserControl.LogViewer.ConfigFile;
using StoneToolkit.WpfUserControl.LogViewer.Model;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StoneToolkit.WpfUserControl.LogViewer.Provider
{
    public class LogFilterProvider
    {
        public LogFilterProvider(string fileName)
        {
            LogRuleFilterConfigFile = new LogFilterConfigFile(fileName, true);
        }

        private static LogFilterProvider _default;

        public static LogFilterProvider Default
        {
            get
            {
                if (_default == null)
                {
                    string applictionProjectFolder = FilePathUtility.CurrentApplictionDataFolder;
                    string fileName = Path.Combine(applictionProjectFolder, "LogFilterData.xml");
                    _default = new LogFilterProvider(fileName);
                }

                return _default;
            }
        }

        public LogFilterConfigFile LogRuleFilterConfigFile { get; private set; }

        public LogLevelFilterList LoadLogLevelFilterList()
        {
            return LogRuleFilterConfigFile.LoadLogLevelFilterList();
        }

        private LogRuleFilterCollection _logRuleFilters;

        public LogRuleFilterCollection LogRuleFilters
        {
            get
            {
                if (_logRuleFilters == null)
                {
                    _logRuleFilters = LogRuleFilterConfigFile.LoadLogRuleFilters();
                }

                return _logRuleFilters;
            }
            private set
            {
                _logRuleFilters = null;
            }
        }

        public LogRuleFilterCollection CloneLogRuleFilters()
        {
            LogRuleFilterCollection logRuleFilters = new LogRuleFilterCollection();
            foreach (LogRuleFilter logRuleFilter in LogRuleFilters)
            {
                logRuleFilters.Add(logRuleFilter.Clone());
            }

            return logRuleFilters;
        }

        public LogRuleFilter GetLogRuleFilter(string name)
        {
            return LogRuleFilters.First(f => f.Name == name);
        }

        public void UpdateLogRuleFilters(LogRuleFilterCollection logRuleFilters)
        {
            LogRuleFilterConfigFile.UpdateLogRuleFilters(logRuleFilters);

            LogRuleFilters = null;
        }
    }
}
