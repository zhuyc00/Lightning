using cszmcaux;
using Domain.Interfaces;
using Domain.Models.Motion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Infrastructure.Hardware.ZMotion
{
    public class ZmotionMotionService:IMotionService
    {
        /// <summary>
        /// 连接句柄
        /// </summary>
        private IntPtr handle = IntPtr.Zero;

        /// <summary>
        /// 与控制器连接方式
        /// </summary>
        private readonly int connectType = 2;

        /// <summary>
        /// 网口地址
        /// </summary>
        private readonly string ip;

        private readonly uint uims = 100;

        /// <summary>
        /// 配置文件路径
        /// </summary>
        private readonly string configPath;

        /// <summary>
        /// 是否初始化
        /// </summary>
        public bool IsInitialized { get; private set; }

        public ZmotionMotionService()
        {

        }

        public ZmotionMotionService(string _ip, string _configPath):this()
        {
            ip = _ip;
            configPath = _configPath;
        }

        public bool Init()
        {
            if(IsInitialized == true)
            {
                return true;
            }

            // 与控制器建立链接失败
            if(OpenConnect(connectType, ip, uims) == false)
            {
                return false;
            }

            var configs = GetConfigs();

            for(int i = 0; i < configs.Count; i++)
            {
                var axis = configs[i];
                SetSpeed(axis.AxisNum, axis.MoveSpeed);
                SetAccel(axis.AxisNum, axis.AccSpeed);
                SetDecel(axis.AxisNum, axis.AccSpeed);
                SetSoftFsLimit(axis.AxisNum, (float)axis.MaxDistance);
                SetSoftRsLimit(axis.AxisNum, -(float)axis.MaxDistance);
                Enable(axis.AxisNum);
            }
            
            return true;
        }

        public List<AxisParameter> GetConfigs()
        {
            return null;
        }

        public bool SaveConfigs()
        {
            return true;
        }

        public bool OpenConnect(int connectType, string connectString, uint uims)
        {
            return zmcaux.ZAux_FastOpen(connectType, connectString, uims, out handle) == 0;
        }

        public bool Enable(int axisID)
        {
            return zmcaux.ZAux_Direct_SetAxisEnable(handle, axisID, 1) == 0;
        }

        public bool Disable(int axisID)
        {
            throw new NotImplementedException();
        }

        public bool SetSpeed(int axisID, double vel)
        {
            return zmcaux.ZAux_Direct_SetAccel(handle, axisID, (float)vel) == 0;
        }

        public bool SetLspeed(int axisID, double vel)
        {
            return zmcaux.ZAux_Direct_SetLspeed(handle, axisID, (float)vel) == 0;
        }

        public bool SetAccel(int axisID, double vel)
        {
            return zmcaux.ZAux_Direct_SetAccel(handle, axisID, (float)vel) == 0;
        }

        public bool SetDecel(int axisID, double vel)
        {
            return zmcaux.ZAux_Direct_SetDecel(handle, axisID, (float)vel) == 0;
        }

        public bool MoveRel(int axisID, double distance)
        {
            int ret = zmcaux.ZAux_Direct_Single_Move(handle, axisID, (float)distance);
            if (ret != 0) // todo: 记录错误码
            {
                return false;
            }
            return true;
        }

        public bool MoveAbs(int axisID, double pos)
        {
            int ret = zmcaux.ZAux_Direct_Single_MoveAbs(handle, axisID, (float)pos);
            if (ret != 0) // todo: 记录错误码
            {
                return false;
            }
            return true;
        }

        public bool MoveJog(int axisID, int direction)
        {
            int ret = zmcaux.ZAux_Direct_Single_Vmove(handle, axisID, direction);
            if (ret != 0) // todo: 记录错误码
            {
                return false;
            }
            return true;
        }

        public bool GoHome(int axisID)
        {
            int ret = zmcaux.ZAux_BusCmd_Datum(handle, Convert.ToUInt32((int)axisID), homemode: 33);
            if (ret != 0) // todo: 记录错误码
            {
                return false;
            }
            return true;
        }

        public bool StopMove(int axisID)
        {
            int ret = zmcaux.ZAux_Direct_Single_Cancel(handle, axisID, imode:3);
            if(ret != 0) // todo：记录错误码
            {
                return false;
            }
            return true;
        }

        public bool SetSoftFsLimit(int axisID, float fValue)
        {
            int ret = zmcaux.ZAux_Direct_SetFsLimit(handle, axisID, fValue);
            if (ret != 0) // todo：记录错误码
            {
                return false;
            }
            return true;
        }

        public bool SetSoftRsLimit(int axisID, float fValue)
        {
            int ret = zmcaux.ZAux_Direct_SetRsLimit(handle, axisID, fValue);
            if (ret != 0) // todo：记录错误码
            {
                return false;
            }
            return true;
        }

        public bool GetIn(int inPort, out uint value)
        {
            value = 0;
            int ret = zmcaux.ZAux_Direct_GetIn(handle, inPort, ref value);
            if (ret != 0) // todo: 记录错误码
            {
                return false;
            }
            return true;
        }

        public bool SetOut(int outPort, uint value)
        {
            value = 0;
            int ret = zmcaux.ZAux_Direct_SetOp(handle, outPort, value);
            if (ret != 0) // todo: 记录错误码
            {
                return false;
            }
            return true;
        }

        public bool GetOut(int outPort, out uint value)
        {
            value = 0;
            int ret = zmcaux.ZAux_Direct_GetOp(handle, outPort, ref value);
            if (ret != 0) // todo: 记录错误码
            {
                return false;
            }
            return true;
        }

        
    }
}
