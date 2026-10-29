using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models.Motion
{
    /// <summary>
    /// 轴相关参数
    /// </summary>
    public class AxisParameter
    {
        /// <summary>
        /// 轴号
        /// </summary>
        public int AxisNum;
        /// <summary>
        /// 移动速度 
        /// </summary>
        public int MoveSpeed;
        /// <summary>
        /// jog速度 
        /// </summary>
        public int JogSpeed;
        /// <summary>
        /// 回零速度 
        /// </summary>
        public int HomeSpeed;
        /// <summary>
        /// 加速度 
        /// </summary>
        public int AccSpeed;
        /// <summary>
        /// 脉冲当量 
        /// </summary>
        public double Pulse;
        /// <summary>
        /// 回零模式 
        /// </summary>
        public int HomeMode;
        /// <summary>
        /// 回零buffer
        /// </summary>
        public int ToHomeBuffer;
        /// <summary>
        /// 补偿buffer
        /// </summary>
        public int Buffer;
        /// <summary>
        /// 启用补偿
        /// </summary>
        public bool EnableCompensation;
        /// <summary>
        /// 最大行程 
        /// </summary>
        public double MaxDistance;
        /// <summary>
        /// 回零回退距离
        /// </summary>
        public double FallbackDistance;
    }
}
