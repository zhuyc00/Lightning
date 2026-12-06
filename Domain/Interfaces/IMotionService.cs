using Domain.Models.Motion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces
{
    public interface IMotionService
    {
        /// <summary>
        /// 是否链接控制器
        /// </summary>
        public bool IsConnected { get; set; }

        public Dictionary<AxisId, int> AxisMap { get; set; }
        /// 初始化
        /// </summary>
        /// <returns></returns>
        public bool Init();

        /// <summary>
        /// 轴使能
        /// </summary>
        /// <param name="axisID">轴ID</param>
        /// <param name="enable">使能状态</param>
        /// <returns></returns>
        public bool Enable(AxisId axisID, int enable);

        /// <summary>
        /// 轴断使能
        /// </summary>
        /// <param name="axisID">轴ID</param>
        /// <returns></returns>
        public bool Disable(int axisID);

        /// <summary>
        /// 获取轴使能状态
        /// </summary>
        /// <param name="axisID">轴ID</param>
        /// <param name="isEnable">使能状态</param>
        /// <returns></returns>
        public bool IsEnable(int axisID, out bool isEnable);

        /// <summary>
        /// 设置轴移动速度
        /// </summary>
        /// <param name="axisID">轴ID</param>
        /// <param name="vel">速度</param>
        /// <param name="acc">加速度</param>
        /// <returns></returns>
        public bool SetSpeed(int axisID, double vel);

        /// <summary>
        /// 设置轴起始速度
        /// </summary>
        /// <param name="axisID">轴ID</param>
        /// <param name="vel">起始速度</param>
        /// <returns></returns>
        public bool SetLspeed(AxisId axisID, double vel);

        /// <summary>
        /// 设置轴加速度
        /// </summary>
        /// <param name="axisID">轴ID</param>
        /// <param name="vel">加速度</param>
        /// <returns></returns>
        public bool SetAccel(int axisID, double vel);

        /// <summary>
        /// 设置轴减速度
        /// </summary>
        /// <param name="axisID">轴ID</param>
        /// <param name="vel">减速度</param>
        /// <returns></returns>
        public bool SetDecel(int axisID, double vel);

        /// <summary>
        /// 相对运动
        /// </summary>
        /// <param name="axisId">轴ID</param>
        /// <param name="distance">运动距离</param>
        /// <returns></returns>
        public bool MoveRel(AxisId axisID, double distance);

        /// <summary>
        /// 绝对运动
        /// </summary>
        /// <param name="axisID">轴ID</param>
        /// <param name="pos">指定位置</param>
        /// <returns></returns>
        public bool MoveAbs(int axisID, double pos);

        /// <summary>
        /// Jog运动
        /// </summary>
        /// <param name="axisId">轴ID</param>
        /// <param name="direction">运动方向 1正向 -1负向</param>
        /// <returns></returns>
        public bool MoveJog(AxisId axisID, int direction);

        /// <summary>
        /// 回零
        /// </summary>
        /// <param name="axisID">轴ID</param>
        /// <returns></returns>
        public bool GoHome(AxisId axisID);

        /// <summary>
        /// 停止轴的动作
        /// </summary>
        /// <param name="axisID">轴ID</param>
        /// <returns></returns>
        public bool StopMove(AxisId axisID);

        /// <summary>
        /// 获取轴实际位置
        /// </summary>
        /// <param name="axisID">轴ID</param>
        /// <param name="pValue">位置</param>
        /// <returns></returns>
        public bool GetPos(int axisID, out double pValue);


        /// <summary>
        /// 设置正向软限位
        /// </summary>
        /// <param name="axisID">轴ID</param>
        /// <param name="fvalue">限位设定值</param>
        /// <returns></returns>
        public bool SetSoftFsLimit(int axisID, float fvalue);

        /// <summary>
        /// 设置负向软限位
        /// </summary>
        /// <param name="axisID">轴ID</param>
        /// <param name="fvalue">限位设定值</param>
        /// <returns></returns>
        public bool SetSoftRsLimit(int axisID, float fvalue);

        /// <summary>
        /// 获取正向软限位
        /// </summary>
        /// <param name="axisID">轴ID</param>
        /// <param name="pValue"></param>
        /// <returns></returns>
        public bool GetSoftFsLimit(int axisID, out double pValue);

        /// <summary>
        /// 获取负向软限位
        /// </summary>
        /// <param name="axisID"></param>
        /// <param name="pValue"></param>
        /// <returns></returns>
        public bool GetSoftRsLimit(int axisID, out double pValue);

        /// <summary>
        /// 是否超正限位
        /// </summary>
        /// <param name="axisID">轴ID</param>
        /// <param name="isRightLimit"></param>
        /// <returns></returns>
        public bool IsFsLimit(int axisID, out bool isFsLimit);

        /// <summary>
        /// 是否超负限位
        /// </summary>
        /// <param name="axisID">轴ID</param>
        /// <param name="isLeftLimit"></param>
        /// <returns></returns>
        public bool IsRsLimit(int axisID,  out bool isRsLimit);

        /// <summary>
        /// 读取IO输入口状态
        /// </summary>
        /// <param name="inPort">输入口</param>
        /// <param name="value">状态</param>
        /// <returns></returns>
        public bool GetIn(int inPort, out uint value);

        /// <summary>
        /// 设置IO输出口状态
        /// </summary>
        /// <param name="outPort">输出口</param>
        /// <param name="value">状态</param>
        /// <returns></returns>
        public bool SetOut(int outPort, uint value);

        /// <summary>
        /// 读取IO输出口状态
        /// </summary>
        /// <param name="inPort">输出口</param>
        /// <param name="value">状态</param>
        /// <returns></returns>
        public bool GetOut(int outPort, out uint value);

        
    }
}
