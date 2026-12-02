using Application.Interfaces;
using Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public class ManualOperationAppService : IManualOperationAppService
    {
        private readonly IMotionService motionService;
        public ManualOperationAppService(IMotionService _motionService)
        {
            motionService = _motionService;
        }

        public bool JogMove(int axisID, int direction)
        {
            return motionService.MoveJog(axisID, direction);
        }

        public bool RelMove(int axisID, double distance)
        {
            return motionService.MoveRel(axisID, distance);
        }

        public bool MoveToNamedPosition()
        {
            return true;
        }

        public bool StopAll()
        {
            if(motionService.StopMove(0) == false)
            {
                return false;
            }
            if(motionService.StopMove(1) == false)
            {
                return false;
            }
            if(motionService.StopMove(2) == false)
            {
                return false;
            }
            return true;
        }

        public Task<bool> HomeAxis(int axisID)
        {
            return Task.Run(async () =>
            {
                return motionService.GoHome(axisID);
            });
        }

        public bool AllHome()
        {
            // X轴
            Task<bool> taskX = HomeAxis(0);
            // Y轴
            Task<bool> taskY = HomeAxis(1);
            // Z轴
            Task<bool> taskZ = HomeAxis(2);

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

        public bool Enalbe(int axisID, int enable)
        {
            return motionService.Enable(axisID, enable);
        }
    }
}
