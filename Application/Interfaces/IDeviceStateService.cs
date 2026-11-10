using Domain.Models.Motion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IDeviceStateService
    {
        /// <summary>
        /// 轮询设备状态
        /// </summary>
        public void Start();

        /// <summary>
        /// 监控控制器连接状态
        /// </summary>
        public void MonitorConnection();

        /// <summary>
        /// 获取设备状态
        /// </summary>
        /// <returns></returns>
        public DeviceSnapshot GetDeviceSnapshot();
    }
}
