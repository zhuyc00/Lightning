using Common.Logging;
using NLog;
using NLog.Config;
using NLog.Targets;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Logging
{
    public class NLogLoggerManager:ILoggerManager
    {
        private readonly Logger logger;

        public NLogLoggerManager()
        {
            var configPath = Path.Combine(AppContext.BaseDirectory, "Logging", "nlog.config");
            if (File.Exists(configPath))
            {
                NLog.LogManager.Setup().LoadConfigurationFromFile(configPath);
            }

            logger = NLog.LogManager.GetCurrentClassLogger();
        }

        public void Info(string message, params object[] args)
        {
            logger.Info(message, args);
        }

        public void Error(Exception ex, string message, params object[] args)
        {
            logger.Error(ex, message, args);
        }

        public void Dispose()
        {
            NLog.LogManager.Flush();
            NLog.LogManager.Shutdown();
        }
    }
}
