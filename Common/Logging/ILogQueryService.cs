using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.Logging
{
    public interface ILogQueryService
    {
        /// <summary>
        /// 查询[start, end]时间范围内的日志
        /// </summary>
        /// <param name="start">起始日期</param>
        /// <param name="end">结束日期</param>
        /// <returns></returns>
        public Task<string> Query(DateTime start, DateTime end);
    }
}
