using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Messages
{
    /// <summary>
    /// 操作日志消息
    /// </summary>
    /// <param name="Timestamp">时间</param>
    /// <param name="Level"></param>
    /// <param name="Message"></param>
    public record OperationLogMessage(string Message);
}
