using Domain.Models.Drawing;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace UI.Views.CanvasEditor.Tools
{
    public interface IDrawingTool
    {
        /// <summary>
        /// 图元能否绘制
        /// </summary>
        /// <returns></returns>
        bool CanDraw { get; }

        /// <summary>
        /// 是否绘制完毕
        /// </summary>
        bool IsDrawDone { get; }

        /// <summary>
        /// 鼠标按下
        /// </summary>
        void OnMouseDown(PointF point);

        /// <summary>
        /// 鼠标移动
        /// </summary>
        void OnMouseMove(PointF point);

        /// <summary>
        /// 鼠标抬起
        /// </summary>
        void OnMouseUp();

        /// <summary>
        /// 完成时返回最终图元
        /// </summary>
        /// <returns></returns>
        IShape? TryComplete();

        
    }
}
