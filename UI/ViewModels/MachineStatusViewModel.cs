using CommunityToolkit.Mvvm.ComponentModel;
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

        public MachineStatusViewModel()
        {
            posX = 1;
            posY = 2;
            posZL = 3;
            posZR = 4;
        }
    }
}
