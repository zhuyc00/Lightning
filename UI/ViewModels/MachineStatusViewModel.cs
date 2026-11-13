using Application.Interfaces;
using CommunityToolkit.Mvvm.ComponentModel;
using Domain.Models.Motion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UI.ViewModels
{
    public partial class MachineStatusViewModel:ViewModelBase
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

        public MachineStatusViewModel(IDeviceStateService _deviceStateService)
        {
            posX = 1;
            posY = 2;
            posZL = 3;
            posZR = 4;
            deviceStateService = _deviceStateService;
            deviceStateService.SnapshotUpdated += UpdateState;
        }

        /// <summary>
        /// 更新状态
        /// </summary>
        public void UpdateState(Object sender, DeviceSnapshot deviceSnapshot)
        {
            foreach(KeyValuePair<int, AxisSnapshot> kvp in deviceSnapshot.AxisStatus)
            {
                switch (kvp.Key)
                {
                    case 0:
                        posX = kvp.Value.Position;
                        break;
                    case 1:
                        posY = kvp.Value.Position;
                        break;
                    case 2:
                        posZL = kvp.Value.Position;
                        break;
                    case 3:
                        posZR = kvp.Value.Position;
                        break;
                }
            }
        }
    }
}
