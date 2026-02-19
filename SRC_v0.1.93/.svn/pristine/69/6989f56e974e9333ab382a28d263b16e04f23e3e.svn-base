using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using System.Diagnostics;

using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Input;
using System.Windows.Shapes;

using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.ViewModel;
using ForeSite.Designer.Tools;

using Resolv.CMF;


namespace ForeSite.Designer.Drawing
{
    public class RemovalCircle : ActionPoint
    {
        #region Field Declarations

        public const double ICON_SIZE = 16;
        public const double ICON_HALFSIZE = ICON_SIZE / 2.0;

        #endregion


        #region Constructors

        public RemovalCircle(ModelPoint pointOrigin, ModelAxisDirection orientation, Component component)
            : base(pointOrigin, orientation, component)
        {
        }

        #endregion



        #region Drawing Methods

        /// <summary>
        /// Draw a visual representation of this dimension
        /// </summary>
        /// <param name="drawingController"></param>
        public override void Draw(DrawingController drawingController)
        {
            RotateTransform rotTransform = null;

            // STEP 1: Map model points to on-canvas points
                var originPoint = this.GetPointOrigin2D(drawingController);

            // STEP 2: Set up Pen and Brush
                // 2a) Determine colour to render lines and text in
                    DrawingElementState renderState = State;
                    if (drawingController.DrawingOutputMode == DrawingOutputMode.OutputModePrinting)
                        renderState = DrawingElementState.Active;   // We are in "print" mode, so there should be no distinction between inactive, active and selected items

            // STEP 3: Sort out the direction
                    switch (_orientation)
                    {
                        case ModelAxisDirection.Front:
                            _iconRect = new Rect(originPoint.X - ICON_HALFSIZE * _zoomFactor, originPoint.Y - ICON_SIZE * _zoomFactor, ICON_SIZE * _zoomFactor, ICON_SIZE * _zoomFactor);
                            rotTransform = new RotateTransform(180, originPoint.X, originPoint.Y);
                            break;

                        case ModelAxisDirection.Rear:
                            _iconRect = new Rect(originPoint.X - ICON_HALFSIZE * _zoomFactor, originPoint.Y, ICON_SIZE * _zoomFactor, ICON_SIZE * _zoomFactor);
                            
                            break;

                        case ModelAxisDirection.Left:
                            _iconRect = new Rect(originPoint.X - ICON_HALFSIZE * _zoomFactor, originPoint.Y - ICON_SIZE * _zoomFactor, ICON_SIZE * _zoomFactor, ICON_SIZE * _zoomFactor);
                            rotTransform = new RotateTransform(90, originPoint.X, originPoint.Y);
                            break;

                        case ModelAxisDirection.Right:
                            _iconRect = new Rect(originPoint.X - ICON_HALFSIZE * _zoomFactor, originPoint.Y - ICON_SIZE * _zoomFactor, ICON_SIZE * _zoomFactor, ICON_SIZE * _zoomFactor);
                            rotTransform = new RotateTransform(270, originPoint.X, originPoint.Y);
                            break;

                        case ModelAxisDirection.ALL:
                            _iconRect = new Rect(originPoint.X - ICON_HALFSIZE * _zoomFactor, originPoint.Y - ICON_HALFSIZE * _zoomFactor, ICON_SIZE * _zoomFactor, ICON_SIZE * _zoomFactor);
                            break;


                        default:
                            throw new Exception("RemovalPoint does not support the direction" + _orientation);
                    }

            // STEP 4: Render
                DrawingContext dc = RenderOpen();
                DrawRemovalCircle(dc, originPoint, rotTransform);
                if (dc != null)
                        dc.Close();
        }

        #endregion



        #region Helper Methods

        public void DrawRemovalCircle(DrawingContext dc, Point origin, Transform transform)
        {
            if (_orientation == ModelAxisDirection.Front || _orientation == ModelAxisDirection.Rear)
                origin.Y += ICON_HALFSIZE * _zoomFactor;

            if (transform != null)
                dc.PushTransform(transform);

            SolidColorBrush redBrush = new SolidColorBrush(Color.FromRgb(0xFF, 0x00, 0x00));
            SolidColorBrush whiteStroke = new SolidColorBrush(Color.FromRgb(0xFF, 0xFF, 0xFF));
            Pen whitePen = new Pen(whiteStroke, 2);
            whitePen.MiterLimit = 1;
            whitePen.Freeze();

            Point start0 = new Point(origin.X - ICON_HALFSIZE, origin.Y - ICON_HALFSIZE);
            Point end0 = new Point(origin.X + ICON_HALFSIZE, origin.Y + ICON_HALFSIZE);
            Point start1 = new Point(origin.X - ICON_HALFSIZE, origin.Y + ICON_HALFSIZE);
            Point end1 = new Point(origin.X + ICON_HALFSIZE, origin.Y - ICON_HALFSIZE);

            dc.DrawEllipse(redBrush, null, origin, ICON_HALFSIZE * _zoomFactor, ICON_HALFSIZE * _zoomFactor);
            dc.DrawLine(whitePen, start0, end0);
            dc.DrawLine(whitePen, start1, end1);

            if (transform != null)
                dc.Pop();
        }

        #endregion


       
        /*public DrawingCanvas GetDrawingCanvas()
        {
            if (_drawingController == null)
                return null;
            else
                return _drawingController.DrawingCanvas;
        }*/


        #region IInterativeElement Members

        public override void OnMouseLeave(MouseEventArgs e, Tool tool, ref bool handled)
        {
            _zoomFactor = 1.0;
            Draw(DrawingController);
        }

        public override void OnMouseEnter(MouseEventArgs e, Tool tool, ref bool handled)
        {
            _zoomFactor = 1.5;
            Draw(DrawingController);
        }

        #endregion
    }
}
