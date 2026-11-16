using Application.Interfaces;
using Application.Messages;
using CommunityToolkit.Mvvm.Messaging;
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

        private PeriodicTimer timer;

        private DeviceSnapshot current = null;

        public DeviceSnapshot Current => current;

        private IMessenger messenger;

        public DeviceStateService(IMessenger _messenger)
        {
            messenger = _messenger;
        }

        public void Start()
        {
            cts = new CancellationTokenSource();
            PollLoop(cts.Token);
        }

        public async void PollLoop(CancellationToken ct)
        {
            timer = new PeriodicTimer(TimeSpan.FromMilliseconds(200));
            while(await timer.WaitForNextTickAsync(ct))
            {
                current = GetDeviceSnapshot();
                messenger.Send(new RefreshDeviceStateMessage());
            }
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
