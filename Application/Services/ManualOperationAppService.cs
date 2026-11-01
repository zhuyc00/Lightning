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

        public bool JogMove(int axisID, double direction)
        {
            return true;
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
    }
}
