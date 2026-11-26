using Application.Interfaces;
using Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public class IoManagerAppService:IIoManagerAppService
    {
        private readonly IMotionService motionService;
        public IoManagerAppService(IMotionService _motionService)
        {
            motionService = _motionService;
        }

        public bool WriteOutput(int ioNumber, uint state)
        {
            return motionService.SetOut(ioNumber, state);
        }
    }
}
