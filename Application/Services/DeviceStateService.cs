using Application.Interfaces;
using Application.Messages;
using CommunityToolkit.Mvvm.Messaging;
using Domain.Interfaces;
using Domain.Models.Io;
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

        private readonly List<IoInfo> ioInfos;

        private readonly IMotionService motionService;

        private readonly IIoLookupService ioLookupService;

        private CancellationTokenSource cts;

        private PeriodicTimer timer;

        private DeviceSnapshot current = null;

        public DeviceSnapshot Current => current;

        private IMessenger messenger;

        public DeviceStateService(IMessenger _messenger, IMotionService _motionService, IIoLookupService _ioLookupService)
        {
            messenger = _messenger;
            motionService = _motionService;
            ioLookupService = _ioLookupService;
            ioInfos = ioLookupService.GetAll().ToList();
            axiss = new List<int>()
            {
                0,
                1,
                2,
                3
            };
        }

        public void Start()
        {
            cts = new CancellationTokenSource();
            PollLoop(cts.Token);
        }

        public async void PollLoop(CancellationToken ct)
        {
            timer = new PeriodicTimer(TimeSpan.FromMilliseconds(1000));
            while(await timer.WaitForNextTickAsync(ct))
            {
                current = GetDeviceSnapshot();
                messenger.Send(new RefreshDeviceStateMessage());
            }
        }

        public DeviceSnapshot GetDeviceSnapshot()
        {
            var axes = new Dictionary<int, AxisSnapshot>();
            Random rand = new Random();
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

            var states = new List<IoState>(ioInfos.Count);
            foreach(var ioInfo in ioInfos)
            {
                uint ioStatu;
                if (ioInfo.Type == IoType.Input)
                {
                    motionService.GetIn(ioInfo.Number, out ioStatu);
                }
                else
                {
                    motionService.GetOut(ioInfo.Number, out ioStatu);
                }

                bool isOn = ioStatu == 1 ? true : false;
                states.Add(new IoState(ioInfo.Number, ioInfo.Name, ioInfo.Type, isOn));
            }

            var io = new IoSnapshot(states);
            return new DeviceSnapshot(true, axes, io, DateTime.Now);
        }
    }
}
