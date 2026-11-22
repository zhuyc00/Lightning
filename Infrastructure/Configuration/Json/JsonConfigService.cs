using Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Infrastructure.Configuration.Json
{
    public class JsonConfigService : IJsonConfigService
    {

        private readonly JsonSerializerOptions options = new()
        {
            Converters = { new JsonStringEnumConverter() }
        };

        public T Read<T>(string filePath) where T : class
        {
            var json = File.ReadAllText(filePath);
            return JsonSerializer.Deserialize<T>(json, options);
        }
    }
}
