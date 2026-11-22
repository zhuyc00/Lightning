using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces
{
    public interface IJsonConfigService
    {
        public T Read<T>(string filePath) where T : class;
    }
}
