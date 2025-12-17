using EquityToolsBackground.Logger;
using System;

namespace ETUserManagement.Logger
{
    public class LoggerException : Exception
    {
        public LoggerException() { }

        public LoggerException(string message) : base(message)
        {
            Log.Error(message);
        }

        public LoggerException(string message, Exception inner) : base(message, inner)
        {
            Log.Error(message + $"- {inner.ToString()}");
        }

        protected LoggerException(
          System.Runtime.Serialization.SerializationInfo info,
          System.Runtime.Serialization.StreamingContext context) : base(info, context)
        {
            Log.Error(info?.ToString() ?? "");
        }

    }
}
