using Domain.Models.Io;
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
        public List<IoState> States;

        public IoSnapshot(List<IoState> states)
        {
            States = states;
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

    public record IoState
    {
        public int Number;
        public string Name;
        public IoType Type;
        public bool IsOn;
        

        public IoState(int number, string name, IoType type, bool isOn)
        {
            Number = number;
            Name = name;
            Type = type;
            IsOn = isOn;
        }
    }
}
