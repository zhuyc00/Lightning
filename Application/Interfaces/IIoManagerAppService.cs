using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IIoManagerAppService
    {
        public bool WriteOutput(int ioNumber, uint state);
    }
}
