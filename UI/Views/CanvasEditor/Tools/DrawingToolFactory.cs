using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UI.Enums;

namespace UI.Views.CanvasEditor.Tools
{
    public class DrawingToolFactory
    {
        public static IDrawingTool Create(CanvasTool tool)
        {
            switch (tool)
            {
                case CanvasTool.Line:
                    return new LineTool();
                case CanvasTool.Rect:
                    return new RectTool();
                case CanvasTool.Circle:
                    return new CircleTool();
                case CanvasTool.Arc:
                    return new ArcTool();
                default:
                    return null;
            }
        }
    }
}
