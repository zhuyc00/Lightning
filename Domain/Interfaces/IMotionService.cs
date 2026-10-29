using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces
{
    public interface IMotionService
    {
        public bool Init();

        /// <summary>
        /// 轴使能
        /// </summary>
        /// <param name="axisID">轴ID</param>
        /// <returns></returns>
        public bool Enable(int axisID);

        /// <summary>
        /// 轴断使能
        /// </summary>
        /// <param name="axisID">轴ID</param>
        /// <returns></returns>
        public bool Disable(int axisID);

        /// <summary>
        /// 设置轴速度
        /// </summary>
        /// <param name="axisID">轴ID</param>
        /// <param name="vel">速度</param>
        /// <param name="acc">加速度</param>
        /// <returns></returns>
        public bool SetSpeed(int axisID, double vel, double acc);

        /// <summary>
        /// 相对运动
        /// </summary>
        /// <param name="axisId">轴ID</param>
        /// <param name="distance">运动距离</param>
        /// <returns></returns>
        public bool MoveRel(int axisID, double distance);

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
        /// <param name="direction">运动距离</param>
        /// <returns></returns>
        public bool MoveJog(int axisID, bool direction);

        
    }
}
