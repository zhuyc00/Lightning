using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models.Motion
{
    public record AxisSnapshot
    {
        public int AxisID;
        public bool IsEnabled;
        public double Position;
        public bool IsFsLimit;
        public bool IsRsLimit;

        public AxisSnapshot(int axis, double pos, bool isEnable, bool fsLimit, bool rsLimit)
        {
            AxisID = axis;
            IsEnabled = isEnable;
            Position = pos;
            IsFsLimit = fsLimit;
            IsRsLimit = rsLimit;
        }
    }

    public record IoSnapshot
    {
        // 左吹气IO状态
        bool BlowL;
        // 右吹气IO状态
        bool BlowR;
        // 抽尘IO状态
        bool Pump;
        // 真空IO状态
        bool Vacuum;

        public IoSnapshot(uint blowL, uint blowR, uint pump, uint vacuum)
        {
            BlowL = blowL == 1 ? true : false;
            BlowR = blowR == 1 ? true : false;
            Pump = pump == 1 ? true : false;
            Vacuum = vacuum == 1 ? true : false;
        }
    }

    public record DeviceSnapshot
    {
        public bool IsConnected;
        public Dictionary<int, AxisSnapshot> AxisStatus;
        public IoSnapshot Io;
        public DateTime Timestamp;

        public DeviceSnapshot(bool isConnected, Dictionary<int, AxisSnapshot> axisStatus, IoSnapshot io, DateTime timestamp)
        {
            IsConnected = isConnected;
            AxisStatus = axisStatus;
            Io = io;
            Timestamp = timestamp;
        }
    }
}
