using Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public class ManualOperationAppService : IManualOperationAppService
    {
        public bool JogMove(int axisID, double direction)
        {
            throw new NotImplementedException();
        }

        public bool RelMove(int axisID, double distance)
        {
            throw new NotImplementedException();
        }

        public bool MoveToNamedPosition()
        {
            throw new NotImplementedException();
        }

        public bool StopAll()
        {
            throw new NotImplementedException();
        }

        public bool HomeAxis(int axisID)
        {
            throw new NotImplementedException();
        }
    }
}
