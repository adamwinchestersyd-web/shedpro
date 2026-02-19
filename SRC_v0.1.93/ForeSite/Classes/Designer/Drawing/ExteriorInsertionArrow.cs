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


using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.ViewModel;
using ForeSite.Designer.Tools;

using Resolv.CMF;


namespace ForeSite.Designer.Drawing
{
    //This type of insertion point is drawn on the outside of the building and pointing "inwards".
    //Currently orange in color - we can expand and add drawing colour options if required.
    public class ExteriorInsertionArrow : ActionPoint
    {
        #region Field Declarations

        public const double ICON_WIDTH = 16;
        public const double ICON_HALFWIDTH = ICON_WIDTH / 2.0;
        public const double ICON_HEIGHT = 16;

        #endregion


        #region Constructors

        public ExteriorInsertionArrow(ModelPoint pointOrigin, ModelAxisDirection orientation, Component component)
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
            this.DrawingController = drawingController;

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
                            _iconRect = new Rect(originPoint.X - ICON_HALFWIDTH * _zoomFactor, originPoint.Y, ICON_WIDTH * _zoomFactor, ICON_HEIGHT * _zoomFactor);
                            
                            break;

                        case ModelAxisDirection.Rear:
                            _iconRect = new Rect(originPoint.X - ICON_HALFWIDTH * _zoomFactor, originPoint.Y - ICON_HEIGHT * _zoomFactor, ICON_WIDTH * _zoomFactor, ICON_HEIGHT * _zoomFactor);
                            rotTransform = new RotateTransform(180, originPoint.X, originPoint.Y);                            
                            break;

                        default:
                            throw new Exception("ExteriorInsertionPoint does not support the direction" + _orientation);
                    }

            // STEP 4: Render
                DrawingContext dc = RenderOpen();
                DrawInsertionArrow(dc, originPoint, rotTransform);
                if (dc != null)
                        dc.Close();
        }

        #endregion



        #region Helper Methods

        public void DrawInsertionArrow(DrawingContext dc, Point origin, Transform transform)
        {
            if (transform != null)
                dc.PushTransform(transform);

            SolidColorBrush blueBrush = new SolidColorBrush(Color.FromRgb(0xFF, 0x80, 0x00));

            //Draw the arrow shape - this can be easily substituted with a vector based Image if we want something fancy
            PathGeometry triangle;

            var firstLine = new LineSegment(new Point(origin.X - ICON_HALFWIDTH * _zoomFactor, origin.Y + ICON_HEIGHT * _zoomFactor), false);
            firstLine.Freeze();
            var secondLine = new LineSegment(new Point(origin.X + ICON_HALFWIDTH * _zoomFactor, origin.Y + ICON_HEIGHT * _zoomFactor), false);
            secondLine.Freeze();

            var figure = new PathFigure() { StartPoint = new Point(origin.X, origin.Y) };
            figure.Segments.Add(firstLine);
            figure.Segments.Add(secondLine);
            figure.Freeze();

            triangle = new PathGeometry();
            triangle.Figures.Add(figure);
            triangle.Freeze();

            dc.DrawGeometry(blueBrush, null, triangle);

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
