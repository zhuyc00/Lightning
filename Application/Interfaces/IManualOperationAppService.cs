using Domain.Models.Motion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IManualOperationAppService
    {
        /// <summary>
        /// 相对运动
        /// </summary>
        /// <param name="axisID">轴ID</param>
        /// <param name="distance">运动距离</param>
        /// <returns></returns>
        public bool RelMove(AxisId axisID, double distance);

        /// <summary>
        /// Jog运动
        /// </summary>
        /// <param name="axisID">轴ID</param>
        /// <param name="direction">运动方向 1正向 -1负向</param>
        /// <returns></returns>
        public bool JogMove(AxisId axisID, int direction);

        /// <summary>
        /// 运动到指定位置(上料位、下料位、左平台相机焦点...)
        /// </summary>
        /// <returns></returns>
        public bool MoveToNamedPosition();

        /// <summary>
        /// 停止所有轴的动作
        /// </summary>
        /// <returns></returns>
        public bool StopAll();

        /// <summary>
        /// 回零
        /// </summary>
        /// <param name="axisID">轴ID</param>
        /// <returns></returns>
        public Task<bool> HomeAxis(AxisId axisID);

        /// <summary>
        /// 一切回零
        /// </summary>
        /// <returns></returns>
        public bool AllHome();

        /// <summary>
        /// 切换真空状态
        /// </summary>
        /// <param name="status">状态</param>
        /// <returns></returns>
        public bool SwitchVacuum(uint status);

        /// <summary>
        /// 切换抽尘状态
        /// </summary>
        /// <param name="status">状态</param>
        /// <returns></returns>
        public bool SwitchPump(uint status);

        /// <summary>
        /// 切换R吹气状态
        /// </summary>
        /// <param name="status">状态</param>
        /// <returns></returns>
        public bool SwitchBlowR(uint status);

        /// <summary>
        /// 切换L吹气状态
        /// </summary>
        /// <param name="status">状态</param>
        /// <returns></returns>
        public bool SwitchBlowL(uint status);

        /// <summary>
        /// 轴使能
        /// </summary>
        /// <param name="axisID">轴ID</param>
        /// <param name="enable">使能状态</param>
        /// <returns></returns>
        public bool Enalbe(AxisId axisID, int enable);
    }
}
