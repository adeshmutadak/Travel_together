using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommonLayer.Logging
{
    public interface ILoggerManager
    {
        void Info(string source, string message);
        void Warn(string source, string message);
        void Debug(string source, string message);
        void Error(string source, string message, Exception ex = null);
        void Critical(string source, string message, Exception ex = null);
    }

}
