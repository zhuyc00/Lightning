using Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Hardware.ZMotion
{
    public class ZmotionConnectionMonitorService : IHostedService
    {
        private readonly IMotionService motionService;

        private CancellationTokenSource cts;
        public ZmotionConnectionMonitorService(IMotionService _motionService)
        {
            motionService = _motionService;
        }
        public void Start()
        {
            cts = new CancellationTokenSource();
            MonitorConnection(cts.Token);
        }

        public async void MonitorConnection(CancellationToken ct)
        {
            while(ct.IsCancellationRequested == false)
            {
                if (motionService.IsConnected == false)
                {
                    bool result = motionService.Init();
                    motionService.IsConnected = result;
                }
                await Task.Delay(2000);
            }
        }

        public void Stop(CancellationToken ct)
        {
            cts.Cancel();
        }
    }
}
