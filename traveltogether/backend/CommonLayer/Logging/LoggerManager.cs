using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Serilog;
namespace CommonLayer.Logging
{

    public class LoggerManager : ILoggerManager
    {
        public void Info(string source, string message)
        {
            Log.Information("{Source} | {Message}", source, message);
        }

        public void Warn(string source, string message)
        {
            Log.Warning("{Source} | {Message}", source, message);
        }

        public void Debug(string source, string message)
        {
            Log.Debug("{Source} | {Message}", source, message);
        }

        public void Error(string source, string message, Exception ex = null)
        {
            if (ex != null)
                Log.Error(ex, "{Source} | {Message}", source, message);
            else
                Log.Error("{Source} | {Message}", source, message);
        }

        public void Critical(string source, string message, Exception ex = null)
        {
            if (ex != null)
                Log.Fatal(ex, "{Source} | {Message}", source, message);
            else
                Log.Fatal("{Source} | {Message}", source, message);
        }
    }
}
