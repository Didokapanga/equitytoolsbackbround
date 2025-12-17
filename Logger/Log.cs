using System;
using System.IO;
using System.Reflection;
using System.Xml;
using log4net;

namespace EquityToolsBackground.Logger { 
    public static class Log
    {
        private static readonly string LOG_CONFIG_FILE = @"log4net.config";

        private static readonly log4net.ILog _log = GetLogger(typeof(Log));

        public static ILog GetLogger(Type type)
        {
            return LogManager.GetLogger(type);
        }

        public static void Debug(object message)
        {
            _log.Debug(message);
        }

        public static void Error(object message)
        {
            _log.Error(message);
        }

        public static void Info(object message)
        {
            _log.Info(message);
        }

        public static void SetLog4NetConfiguration()
        {
            XmlDocument log4netConfig = new XmlDocument();
            log4netConfig.Load(File.OpenRead(LOG_CONFIG_FILE));
            var repo = LogManager.CreateRepository(
              Assembly.GetEntryAssembly(), typeof(log4net.Repository.Hierarchy.Hierarchy));
            log4net.Config.XmlConfigurator.Configure(repo, log4netConfig["log4net"]);
        }

    }

}