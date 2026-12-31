using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media.Media3D;

namespace Domain.Models.Drawing
{
    public class LineShape : IShape
    {
        /// <summary>
        /// 起点
        /// </summary>
        public PointF Start;

        /// <summary>
        /// 终点
        /// </summary>
        public PointF End;

        public LineShape(PointF start, PointF end)
        {
            Start = start;
            End = end;
        }

        public override Rect GetBounds()
        {
            var x = Math.Min(Start.X, End.X);
            var y = Math.Min(Start.Y, End.Y);
            return new Rect(x, y, Math.Abs(End.X - Start.X), Math.Abs(End.Y - Start.Y));
        }
    }
}
