using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces
{
    public interface IHostedService
    {
        public void Start();

        public void MonitorConnection(CancellationToken ct);

        public void Stop(CancellationToken ct);
    }
}
