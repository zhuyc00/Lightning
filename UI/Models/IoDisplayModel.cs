using CommunityToolkit.Mvvm.ComponentModel;
using Domain.Models.Io;
using Domain.Models.Motion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UI.Models
{
    public partial class IoDisplayModel:ObservableObject
    {
        /// <summary>
        /// IO编号
        /// </summary>
        [ObservableProperty]
        private int number;

        /// <summary>
        /// Io名称
        /// </summary>
        [ObservableProperty]
        private string name;

        /// <summary>
        /// 是否开启
        /// </summary>
        [ObservableProperty]
        private bool isOn;

        public IoDisplayModel(IoState ioState)
        {
            Number = ioState.Number;
            Name = ioState.Name;
            IsOn = ioState.IsOn;
        }
    }
}
