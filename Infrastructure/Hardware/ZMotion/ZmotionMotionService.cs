using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Interfaces;

namespace Infrastructure.Hardware.ZMotion
{
    public class ZmotionMotionService:IMotionService
    {
        /// <summary>
        /// 连接句柄
        /// </summary>
        private IntPtr handle = IntPtr.Zero;

        /// <summary>
        /// 网口地址
        /// </summary>
        private readonly string ip;

        /// <summary>
        /// 配置文件路径
        /// </summary>
        private readonly string configPath;

        public ZmotionMotionService(string _ip, string _configPath)
        {
            ip = _ip;
            configPath = _configPath;
        }

        public bool Init()
        {
            throw new NotImplementedException();
        }

        public bool Enable(int axisID)
        {
            throw new NotImplementedException();
        }

        public bool Disable(int axisID)
        {
            throw new NotImplementedException();
        }

        public bool SetSpeed(int axisID, double vel, double acc)
        {
            throw new NotImplementedException();
        }

        public bool MoveRel(int axisID, double distance)
        {
            throw new NotImplementedException();
        }

        public bool MoveAbs(int axisID, double pos)
        {
            throw new NotImplementedException();
        }

        public bool MoveJog(int axisID, bool direction)
        {
            throw new NotImplementedException();
        }
    }
}
