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
    public class LineTool : IDrawingTool
    {
        private PointF Start { get; set; }

        private PointF End { get; set; }

        public bool IsDrawDone
        {
            get
            {
                if (End != PointF.Empty)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
        }

        public bool CanDraw
        {
            get
            {
                if (Start != PointF.Empty && End != PointF.Empty && Start != End)
                {
                    return true;
                }

                return false;
            }
        }

        public void OnMouseDown(PointF point)
        {
            Start = point;
        }

        public void OnMouseMove(PointF point)
        {
            End = point;
        }

        public void OnMouseUp()
        {
            Start = PointF.Empty;
            End = PointF.Empty;
        }

        public IShape? TryComplete()
        {
            if(CanDraw == true)
            {
                return new LineShape(Start, End);
            }

            return null;
        }

    }
}
