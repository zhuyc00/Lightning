using Domain.Models.Drawing;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UI.Views.CanvasEditor.Tools
{
    public class CircleTool : IDrawingTool
    {
        public bool CanDraw => throw new NotImplementedException();

        public bool IsDrawDone => throw new NotImplementedException();

        public void OnMouseDown(Point point)
        {
            
        }

        public void OnMouseDown(PointF point)
        {
            throw new NotImplementedException();
        }

        public void OnMouseMove(Point point)
        {
            
        }

        public void OnMouseMove(PointF point)
        {
            throw new NotImplementedException();
        }

        public void OnMouseUp()
        {
            
        }

        public IShape? TryComplete()
        {
            throw new NotImplementedException();
        }
    }
}
