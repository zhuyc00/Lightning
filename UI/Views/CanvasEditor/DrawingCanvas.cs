using Domain.Models.Drawing;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using UI.Enums;
using UI.Views.CanvasEditor.Tools;

namespace UI.Views
{
    public class DrawingCanvas: Canvas
    {

        public static readonly DependencyProperty ToolProperty = DependencyProperty.Register(
            nameof(Tool), typeof(CanvasTool), typeof(DrawingCanvas), new PropertyMetadata(CanvasTool.Line));

        private IDrawingTool drawingtool;

        public CanvasTool Tool
        {
            get { return (CanvasTool)GetValue(ToolProperty); }
            set { SetValue(ToolProperty, value); }
        }

        private const double MinScale = 0.1;
        private const double MaxScale = 20;
        private double scale = 1;
        private double offsetX;
        private double offsetY;

        // 框选
        private bool isSelecting;
        private PointF selectionStartWorld;
        private PointF selectionEndWorld;

        // 颜色
        private static readonly Brush BackgroundBrush = Brushes.Gray;
        private static readonly Pen StaticPen = new(Brushes.Blue, 1);
        private static readonly Pen SelectedPen = new(Brushes.Red, 1);
        private static readonly Pen PreviewPen = new(Brushes.LimeGreen, 1) { DashStyle = DashStyles.Dash };
        private static readonly Pen SelectRectPen = new(Brushes.DodgerBlue, 1) { DashStyle = DashStyles.Dash };

        public List<IShape> CompletedShapes { get; set; } = new List<IShape>();

        // 图形完成
        public event EventHandler<IShape> ShapeCompleted;

        static DrawingCanvas()
        {
            StaticPen.Freeze();
            SelectedPen.Freeze();
            PreviewPen.Freeze();
            SelectRectPen.Freeze();
        }

        public DrawingCanvas()
        {

        }

        protected override void OnMouseDown(MouseButtonEventArgs e)
        {
            base.OnMouseDown(e);
            Focus();
            if (e.ChangedButton != MouseButton.Left) return;

            var screen = new PointF((float)e.GetPosition(this).X, (float)e.GetPosition(this).Y);
            var world = ToWorld(screen);

            if (Tool == CanvasTool.Select)
            {
                isSelecting = true;
                selectionStartWorld = world;
                selectionEndWorld = world;
            }
            else
            {
                if(drawingtool == null || drawingtool.IsDrawDone)
                {
                    drawingtool = DrawingToolFactory.Create(Tool);
                }
                drawingtool.OnMouseDown(world);
            }

            InvalidateVisual();
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);

            var screen = new PointF((float)e.GetPosition(this).X, (float)e.GetPosition(this).Y);
            var world = ToWorld(screen);

            if(Tool == CanvasTool.Select && isSelecting == true)
            {
                selectionEndWorld = world;
            }
            else if(drawingtool != null)
            {
                drawingtool.OnMouseMove(world);
            }

            InvalidateVisual();
        }

        protected override void OnMouseUp(MouseButtonEventArgs e)
        {
            base.OnMouseUp(e);

            if (e.ChangedButton != MouseButton.Left) return;

            var screen = new PointF((float)e.GetPosition(this).X, (float)e.GetPosition(this).Y);
            var world = ToWorld(screen);

            if (Tool == CanvasTool.Select)
            {
                CompleteSelection();
                isSelecting = false;
                InvalidateVisual();
                return;
            }
            else if(drawingtool != null)
            {
                var item = drawingtool.TryComplete();
                //if (item != null)
                //{
                //    ShapeCompleted.Invoke(this, drawingtool.TryComplete());
                //}
                CompletedShapes.Add(item);
                drawingtool.OnMouseUp();
            }

            InvalidateVisual();
        }

        protected override void OnMouseWheel(MouseWheelEventArgs e)
        {
            base.OnMouseWheel(e);

            var screen = new PointF((float)e.GetPosition(this).X, (float)e.GetPosition(this).Y);
            var worldBefore = ToWorld(screen);
            var factor = e.Delta > 0 ? 1.1 : 0.9;
            var newScale = scale * factor;

            // 限制缩放范围
            if (newScale < MinScale || newScale > MaxScale) return;

            scale = newScale;
            offsetX = screen.X - worldBefore.X * scale;
            offsetY = screen.Y - worldBefore.Y * scale;

            InvalidateVisual();
        }

        protected override void OnRender(DrawingContext dc)
        {
            base.OnRender(dc);

            // 世界坐标 -> 屏幕：用矩阵，不修改模型
            var matrix = new Matrix(scale, 0, 0, scale, offsetX, offsetY);
            dc.PushTransform(new MatrixTransform(matrix));

            foreach (var shape in CompletedShapes)
            {
                DrawSingle(dc, shape, StaticPen);
            }


            // 当前工具预览
            if (drawingtool != null && drawingtool.CanDraw == true)
            {
                var shape = drawingtool.TryComplete();
                var previewPen = new Pen(PreviewPen.Brush, 1.0 / scale)
                {
                    DashStyle = DashStyles.Dash
                };
                previewPen.Freeze();
                DrawSingle(dc, shape, previewPen);
            }

            dc.Pop();

            
        }

        /// <summary>
        /// 框选
        /// </summary>
        private void CompleteSelection()
        {
            //var worldRect = NormalizeRect(_selectionStartWorld, _selectionCurrentWorld);

            //if (!Keyboard.Modifiers.HasFlag(ModifierKeys.Control))
            //    _selected.Clear();

            //if (Items is null) return;

            //foreach (var item in Items)
            //{
            //    if (worldRect.Contains(item.GetBounds()))
            //        _selected.Add(item);
            //}
        }

        private static void DrawSingle(DrawingContext dc, IShape shape, Pen pen)
        {
            switch (shape)
            {
                case LineShape line:
                    dc.DrawLine(pen,
                        new System.Windows.Point(line.Start.X, line.Start.Y),
                        new System.Windows.Point(line.End.X, line.End.Y));
                    break;
                    // 其他图元同理
            }
        }

        /// <summary>
        /// 屏幕坐标 -> 世界坐标
        /// </summary>
        /// <param name="screen"></param>
        /// <returns></returns>
        private PointF ToWorld(PointF screen)
        {
            return new PointF(
                (float)((screen.X - offsetX) / scale),
                (float)((screen.Y - offsetY) / scale)
            );
        }

        /// <summary>
        /// 世界坐标 -> 屏幕坐标
        /// </summary>
        /// <param name="world"></param>
        /// <returns></returns>
        private PointF ToScreen(PointF world)
        {
            return new PointF(
                (float)(world.X * scale + offsetX),
                (float)(world.Y * scale + offsetY)
            );
        }
    }
}
