using Application.Interfaces;
using Domain.Interfaces;
using Domain.Models.Motion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public class DeviceStateService : IDeviceStateService
    {
        private readonly List<int> axiss;

        private readonly IMotionService motionService;

        private CancellationTokenSource cts;
        

        public void Start()
        {
            


        }

        public void MonitorConnection()
        {

        }

        public DeviceSnapshot GetDeviceSnapshot()
        {
            var axes = new Dictionary<int, AxisSnapshot>();
            foreach (var axis in axiss)
            {
                motionService.GetPos(axis, out double pos);
                motionService.IsEnable(axis, out bool isEnable);
                motionService.IsFsLimit(axis, out bool fsLimit);
                motionService.IsRsLimit(axis, out bool rsLimit);
                axes[axis] = new AxisSnapshot(
                    axis,
                    pos,
                    isEnable,
                    fsLimit,
                    rsLimit);
            }

            motionService.GetOut(0, out uint blowL);
            motionService.GetOut(1, out uint blowR);
            motionService.GetOut(2, out uint pump);
            motionService.GetOut(3, out uint vacuum);

            var io = new IoSnapshot(
                blowL,
                blowR,
                pump,
                vacuum);

            return new DeviceSnapshot(true, axes, io, DateTime.Now);
        }

        
    }
}
