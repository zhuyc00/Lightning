using Common.Logging;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UI.ViewModels
{
    public partial class LogManagerViewModel: ViewModelBase
    {
        /// <summary>
        /// 开始日期
        /// </summary>
        [ObservableProperty]
        private DateTime startDate;

        /// <summary>
        /// 结束日期
        /// </summary>
        [ObservableProperty]
        private DateTime endDate;

        /// <summary>
        /// 日志数据
        /// </summary>
        [ObservableProperty]
        private string logsData;

        private ILogQueryService logQueryService;
        
        public LogManagerViewModel(ILogQueryService _logQueryService)
        {
            logQueryService = _logQueryService;

            // 默认当月第一天
            StartDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            // 默认当月最后一天
            int daysInMonth = DateTime.DaysInMonth(DateTime.Now.Year, DateTime.Now.Month);
            EndDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, daysInMonth);


        }

        /// <summary>
        /// 查询日志
        /// </summary>
        [RelayCommand]
        private async Task QueryLogs()
        {
            LogsData = await logQueryService.Query(StartDate, endDate);
        }

        /// <summary>
        /// 查找日志
        /// </summary>
        [RelayCommand]
        private void SearchLogs()
        {

        }
    }
}
