using Application.Interfaces;
using Domain.Interfaces;
using Domain.Models.Io;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public class IoLookupService : IIoLookupService
    {
        private readonly IReadOnlyList<IoInfo> all;
        private readonly Dictionary<int, IoInfo> byNumber;
        private readonly Dictionary<string, IoInfo> byName;

        public IoLookupService(IJsonConfigService jsonConfigService)
        {
            var path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Configs", "SystemFile", "IoConfig.json");

            all = jsonConfigService.Read<List<IoInfo>>(path);
            byNumber = all.ToDictionary(x => x.Number);
            byName = all.ToDictionary(x => x.Name);
        }


        public IReadOnlyList<IoInfo> GetAll()
        {
            return all;
        }

        public IoInfo GetByName(string name)
        {
            return byName[name];
        }

        public IoInfo GetByNumber(int number)
        {
            return byNumber[number];
        }
    }
}
