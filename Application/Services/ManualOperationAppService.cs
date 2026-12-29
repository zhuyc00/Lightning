using Application.Interfaces;
using Application.Messages;
using Common.Logging;
using CommunityToolkit.Mvvm.Messaging;
using Domain.Interfaces;
using Domain.Models.Motion;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public class ManualOperationAppService : IManualOperationAppService
    {
        private readonly IMotionService motionService;

        private readonly ILoggerManager log;

        private IMessenger messenger;
        public ManualOperationAppService(IMotionService _motionService, ILoggerManager _log, IMessenger _messenger)
        {
            motionService = _motionService;
            log = _log;
            messenger = _messenger;
        }

        public bool JogMove(AxisId axisID, int direction)
        {
            return motionService.MoveJog(axisID, direction);
        }

        public bool RelMove(AxisId axisID, double distance)
        {
            log.Info($"轴{axisID}相对运动{distance}");
            bool result = motionService.MoveRel(axisID, distance);
            if(result == true)
            {
                log.Info($"轴{axisID}相对运动执行成功");
                string message = DateTime.Now + $" 轴{axisID}相对运动执行成功\n";
                messenger.Send(new OperationLogMessage(message));
            }
            else
            {
                log.Info($"轴{axisID}相对运动执行失败");
                string message = DateTime.Now + $"轴{axisID}相对运动执行失败\n";
                messenger.Send(new OperationLogMessage(message));
            }

            return result;
        }

        public bool MoveToNamedPosition()
        {
            return true;
        }

        public bool StopAll()
        {
            if(motionService.StopMove(AxisId.X) == false)
            {
                return false;
            }
            if(motionService.StopMove(AxisId.Y) == false)
            {
                return false;
            }
            if(motionService.StopMove(AxisId.ZL) == false)
            {
                return false;
            }
            return true;
        }

        public Task<bool> HomeAxis(AxisId axisID)
        {
            return Task.Run(async () =>
            {
                return motionService.GoHome(axisID);
            });
        }

        public bool AllHome()
        {
            // X轴
            Task<bool> taskX = HomeAxis(AxisId.X);
            // Y轴
            Task<bool> taskY = HomeAxis(AxisId.Y);
            // Z轴
            Task<bool> taskZ = HomeAxis(AxisId.ZL);

            Task.WaitAll(taskX, taskY, taskZ);
            if(taskX.Result == true && taskY.Result == true && taskZ.Result == true)
            {
                return true;
            }
            return false;
        }

        public bool SwitchVacuum(uint status)
        {
            return motionService.SetOut(0, status);
        }

        public bool SwitchPump(uint status)
        {
            return motionService.SetOut(1, status);
        }

        public bool SwitchBlowR(uint status)
        {
            return motionService.SetOut(2, status);
        }

        public bool SwitchBlowL(uint status)
        {
            return motionService.SetOut(3, status);
        }

        public bool Enalbe(AxisId axisID, int enable)
        {
            return motionService.Enable(axisID, enable);
        }
    }
}
