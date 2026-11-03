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
            return true;
        }

        public bool HomeAxis(int axisID)
        {
            return true;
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
    }
}
