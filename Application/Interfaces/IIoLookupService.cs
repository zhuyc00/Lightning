using Domain.Models.Io;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IIoLookupService
    {
        public IoInfo GetByNumber(int number);
        public IoInfo GetByName(string name);

        public IReadOnlyList<IoInfo> GetAll();
    }
}
