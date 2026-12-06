using cszmcaux;
using Domain.Interfaces;
using Domain.Models.Motion;
using Infrastructure.Configuration.Ini;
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

        private readonly IIniConfigService iniConfigService;

        /// <summary>
        /// 是否初始化
        /// </summary>
        public bool IsInitialized { get; private set; }

        private bool isConnected;
        public bool IsConnected
        {
            get 
            { 
                return isConnected;
            }
            set 
            { 
                isConnected = value; 
            }
        }

        private Dictionary<AxisId, int> axisMap = new Dictionary<AxisId, int>();
        public Dictionary<AxisId, int> AxisMap
        {
            get
            {
                return axisMap;
            }
            set
            {
                axisMap = value;
            }
        }

        public ZmotionMotionService(string _ip, string _configPath, IIniConfigService _iniConfigService)
        {
            ip = _ip;
            configPath = _configPath;
            iniConfigService = _iniConfigService;
        }

        public bool Init()
        {
            if(IsInitialized == true)
            {
                return true;
            }

            // 与控制器建立链接失败
            if (OpenConnect(connectType, ip, uims) == false)
            {
                return false;
            }

            iniConfigService.SetPath(configPath);

            var axisNames = iniConfigService.GetSections();

            for (int i = 0; i < axisNames.Count; i++)
            {
                string axisName = axisNames[i]; 
                AxisParameter pr = new AxisParameter();
                AxisId axisId = Enum.Parse<AxisId>(axisName, ignoreCase: true);
                
                pr.AxisNum = Convert.ToInt32(iniConfigService.Read(axisNames[i], "AxisNum", 0));
                pr.MoveSpeed = Convert.ToInt32(iniConfigService.Read(axisNames[i], "MoveSpeed", 0));
                pr.JogSpeed = Convert.ToInt32(iniConfigService.Read(axisNames[i], "JogSpeed", 0));
                pr.HomeSpeed = Convert.ToInt32(iniConfigService.Read(axisNames[i], "HomeSpeed", 0));
                pr.AccSpeed = Convert.ToInt32(iniConfigService.Read(axisNames[i], "AccSpeed", 0));
                pr.Pulse = Convert.ToDouble(iniConfigService.Read(axisNames[i], "Pulse", 0));
                pr.HomeMode = Convert.ToInt32(iniConfigService.Read(axisNames[i], "HomeMode", 0));
                pr.ToHomeBuffer = Convert.ToInt32(iniConfigService.Read(axisNames[i], "ToHomeBuffer", 1));
                pr.Buffer = Convert.ToInt32(iniConfigService.Read(axisNames[i], "Buffer", 0));
                pr.EnableCompensation = Convert.ToBoolean(iniConfigService.Read(axisNames[i], "EnableCompensation", false));
                pr.MaxDistance = Convert.ToDouble(iniConfigService.Read(axisNames[i], "MaxDistance", 0));
                pr.FallbackDistance = Convert.ToDouble(iniConfigService.Read(axisNames[i], "FallbackDistance", 0));

                // 建立axisId -> 轴号的映射
                AxisMap[axisId] = pr.AxisNum;

                //zmcaux.ZAux_Direct_SetAtype(handle, pr.AxisNum, 1);
                //zmcaux.ZAux_Direct_SetUnits(handle, pr.AxisNum, 1);
                SetSpeed(pr.AxisNum, pr.MoveSpeed);
                SetAccel(pr.AxisNum, pr.AccSpeed);
                SetDecel(pr.AxisNum, pr.AccSpeed);

                // 轴回原点信号
                zmcaux.ZAux_Direct_SetDatumIn(handle, pr.AxisNum, pr.AxisNum);
                zmcaux.ZAux_Direct_SetInvertIn(handle, pr.AxisNum, 1);
                // 正向硬限位输入Io信号
                zmcaux.ZAux_Direct_SetFwdIn(handle, pr.AxisNum, pr.AxisNum + 10);
                zmcaux.ZAux_Direct_SetInvertIn(handle, pr.AxisNum + 10, 1);
                // 负向硬限位输入Io信号
                zmcaux.ZAux_Direct_SetRevIn(handle, pr.AxisNum, pr.AxisNum + 20);
                zmcaux.ZAux_Direct_SetInvertIn(handle, pr.AxisNum + 20, 1);
                // 回零爬行速度
                zmcaux.ZAux_Direct_SetCreep(handle, pr.AxisNum, 1);

                SetSoftFsLimit(pr.AxisNum, (float)pr.MaxDistance);
                SetSoftRsLimit(pr.AxisNum, -(float)pr.MaxDistance);
                Enable(axisId, 0);
            }

            IsInitialized = true;
            return true;
        }

        

        public bool OpenConnect(int connectType, string connectString, uint uims)
        {
            return zmcaux.ZAux_FastOpen(connectType, connectString, uims, out handle) == 0;
        }

        public bool Enable(AxisId axisID, int enable)
        {
            int axisNum = axisMap[axisID];
            return zmcaux.ZAux_Direct_SetAxisEnable(handle, axisNum, enable) == 0;
        }

        public bool Disable(int axisID)
        {
            throw new NotImplementedException();
        }

        public bool IsEnable(int axisID, out bool isEnable)
        {
            int homeIn = 0;
            int piValue = 0;
            int iIdle = 0;
            int bHomestatus = 0;
            int busEnableStatus = 0;

            isEnable = false;

            int ret = zmcaux.ZAux_Direct_GetAxisStatus2(handle, axisID, homeIn, ref piValue, ref iIdle, ref bHomestatus, ref busEnableStatus);
            if(busEnableStatus == 1)
            {
                isEnable = true;
            }
            if(ret != 0) // todo: 记录错误码
            {
                return false;
            }
            return true;
        }

        public bool SetSpeed(int axisID, double vel)
        {
            return zmcaux.ZAux_Direct_SetSpeed(handle, axisID, (float)vel) == 0;
        }

        public bool SetLspeed(AxisId axisID, double vel)
        {
            int axisNum = axisMap[axisID];
            return zmcaux.ZAux_Direct_SetLspeed(handle, axisNum, (float)vel) == 0;
        }

        public bool SetAccel(int axisID, double vel)
        {
            return zmcaux.ZAux_Direct_SetAccel(handle, axisID, (float)vel) == 0;
        }

        public bool SetDecel(int axisID, double vel)
        {
            return zmcaux.ZAux_Direct_SetDecel(handle, axisID, (float)vel) == 0;
        }

        public bool MoveRel(AxisId axisID, double distance)
        {
            int axisNum = axisMap[axisID];
            int ret = zmcaux.ZAux_Direct_Single_Move(handle, axisNum, (float)distance);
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

        public bool MoveJog(AxisId axisID, int direction)
        {
            int axisNum = axisMap[axisID];
            int ret = zmcaux.ZAux_Direct_Single_Vmove(handle, axisNum, direction);
            if (ret != 0) // todo: 记录错误码
            {
                return false;
            }
            return true;
        }

        public bool GoHome(AxisId axisID)
        {
            int axisNum = axisMap[axisID];
            int ret = zmcaux.ZAux_Direct_Single_Datum(handle, axisNum, imode: 13);
            if (ret != 0) // todo: 记录错误码
            {
                return false;
            }
            return true;
        }

        public bool StopMove(AxisId axisID)
        {
            int axisNum = axisMap[axisID];
            int ret = zmcaux.ZAux_Direct_Single_Cancel(handle, axisNum, imode:3);
            if(ret != 0) // todo：记录错误码
            {
                return false;
            }
            return true;
        }

        public bool GetPos(int axisID, out double pValue)
        {
            pValue = 0;
            float pfValue = 0;
            int ret = zmcaux.ZAux_Direct_GetMpos(handle, axisID, ref pfValue);
            pValue = pfValue;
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

        public bool GetSoftFsLimit(int axisID, out double pValue)
        {
            pValue = 0;
            float pfValue = 0;
            int ret = zmcaux.ZAux_Direct_GetFsLimit(handle, axisID, ref pfValue);
            pValue = pfValue;
            if (ret != 0) // todo：记录错误码
            {
                return false;
            }
            return true;

        }

        public bool GetSoftRsLimit(int axisID, out double pValue)
        {
            pValue = 0;
            float pfValue = 0;
            int ret = zmcaux.ZAux_Direct_GetRsLimit(handle, axisID, ref pfValue);
            pValue = pfValue;
            if (ret != 0) // todo：记录错误码
            {
                return false;
            }
            return true;
        }

        public bool IsFsLimit(int axisID, out bool isFsLimit)
        {
            bool ret = true;
            isFsLimit = false;
            ret |= GetPos(axisID, out double posValue);
            ret |= GetSoftFsLimit(axisID, out double limitValue);
            if(Math.Abs(posValue) >= Math.Abs(limitValue))
            {
                isFsLimit = true;
            }
            return  ret;
        }

        public bool IsRsLimit(int axisID, out bool isRsLimit)
        {
            bool ret = true;
            isRsLimit = false;
            ret |= GetPos(axisID, out double posValue);
            ret |= GetSoftFsLimit(axisID, out double limitValue);
            if (Math.Abs(posValue) >= Math.Abs(limitValue))
            {
                isRsLimit = true;
            }
            return ret;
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
