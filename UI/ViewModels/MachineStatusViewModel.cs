using Application.Interfaces;
using Application.Messages;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Messaging;
using Domain.Models.Motion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UI.ViewModels
{
    public partial class MachineStatusViewModel:ViewModelBase,IRecipient<RefreshDeviceStateMessage>
    {
        [ObservableProperty]
        private double posX;

        [ObservableProperty]
        private double posY;

        [ObservableProperty]
        private double posZL;

        [ObservableProperty]
        private double posZR;

        private readonly IDeviceStateService deviceStateService;

        public MachineStatusViewModel(IMessenger messenger, IDeviceStateService _deviceStateService)
        {
            // 注册为消息的接收者
            IsActive = true;

            PosX = 1;
            PosY = 2;
            PosZL = 3;
            PosZR = 4;
            deviceStateService = _deviceStateService;
        }

        /// <summary>
        /// 更新状态
        /// </summary>
        public void UpdateState(DeviceSnapshot deviceSnapshot)
        {
            foreach(KeyValuePair<int, AxisSnapshot> kvp in deviceSnapshot.AxisStatus)
            {
                switch (kvp.Key)
                {
                    case 0:
                        PosX = kvp.Value.Position;
                        break;
                    case 1:
                        PosY = kvp.Value.Position;
                        break;
                    case 2:
                        PosZL = kvp.Value.Position;
                        break;
                    case 3:
                        PosZR = kvp.Value.Position;
                        break;
                }
            }
        }

        public void Receive(RefreshDeviceStateMessage message)
        {
            UpdateState(deviceStateService.Current);
        }
    }
}
