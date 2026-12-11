using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.Logging
{
    public interface ILoggerManager
    {
        void Info(string message, params object[] args);

        void Error(Exception ex, string message, params object[] args);
    }
}
