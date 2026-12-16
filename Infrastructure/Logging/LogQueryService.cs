using Common.Logging;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Logging
{
    public class LogQueryService : ILogQueryService
    {
        /// <summary>
        /// 日志文件目录
        /// </summary>
        private readonly string logDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs");

        /// <summary>
        /// Log
        /// </summary>
        private readonly ILoggerManager log;

        public LogQueryService(ILoggerManager _log)
        {
            log = _log;
        }

        public async Task<string> Query(DateTime start, DateTime end)
        {
            var stringBuilder = new StringBuilder();

            // 按天遍历
            for (var day = start.Date; day <= end.Date; day = day.AddDays(1))
            {
                var path = Path.Combine(logDirectory, $"{day:yyyy-MM-dd}.log");
                if (!File.Exists(path))
                    continue;

                try
                {
                    // FileShare.ReadWrite：NLog 正在写也能读
                    await using var stream = new FileStream(
                        path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite, 4096, useAsync: true);
                    using var reader = new StreamReader(stream, Encoding.UTF8);

                    var content = await reader.ReadToEndAsync();
                    stringBuilder.Append(content);
                    if (content.Length > 0 && content[^1] != '\n')
                        stringBuilder.AppendLine();
                }
                catch (Exception ex)
                {
                    // 单文件失败不中断，记日志继续下一个日期
                    log.Error(ex, "读取日志文件失败: {Path}", path);
                }
            }

            return stringBuilder.ToString();

        }
    }
}
