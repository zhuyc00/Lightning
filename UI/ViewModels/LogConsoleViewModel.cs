using Application.Messages;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Messaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UI.ViewModels
{
    public partial class LogConsoleViewModel:ViewModelBase, IRecipient<OperationLogMessage>
    {
        /// <summary>
        /// 日志数据
        /// </summary>
        [ObservableProperty]
        private string logsData;

        public LogConsoleViewModel(IMessenger messenger)
        {
            // 注册为消息的接收者
            IsActive = true;
        }

        public void Receive(OperationLogMessage message)
        {
            LogsData += message.Message;
        }
    }
}
