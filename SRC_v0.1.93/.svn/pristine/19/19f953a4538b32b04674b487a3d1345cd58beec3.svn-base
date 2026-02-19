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
    public class WallCornerVisualElement : DrawingElement
    {
        #region Field Declarations

        public const double RECT_SIZE = 10;
        public const double RECT_HALFSIZE = RECT_SIZE / 2.0;

        protected ModelPoint _pointOrigin;
        protected Point _pointOrigin2D;
        //protected Rect _visualRect;

        #endregion


        #region Constructors

        public WallCornerVisualElement(ModelPoint pointOrigin, Component component)
        {
            _pointOrigin = pointOrigin;
            this.LinkedComponent = component;
        }

        #endregion



        #region Public Properties

        /// <summary>
        /// ModelPoint representing the "fixed" end of the dimension
        /// </summary>
        public ModelPoint PointOrigin
        {
            get { return _pointOrigin; }
            set
            {
                if (!_pointOrigin.Equals(value))
                {
                    _pointOrigin = value;
                }
            }
        }

        /*public Point PointOrigin2D
        {
            get { return _pointOrigin2D; }

        }*/

        #endregion




        public override void OnStateChange(DrawingElementState previousState, ref bool bCancelRedraw)
        {
            //Not implemented yet!
        }

        #region Drawing Methods

        /// <summary>
        /// Draw a visual representation of this dimension
        /// </summary>
        /// <param name="drawingController"></param>
        public override void Draw(DrawingController drawingController)
        {
            // STEP 1: Map model points to on-canvas points
                _pointOrigin2D = drawingController.ToDrawingPoint(_pointOrigin);                

            // STEP 2: Set up Pen and Brush
                // 2a) Determine colour to render lines and text in
                    DrawingElementState renderState = State;
                    if (drawingController.DrawingOutputMode == DrawingOutputMode.OutputModePrinting)
                        renderState = DrawingElementState.Active;   // We are in "print" mode, so there should be no distinction between inactive, active and selected items

                    //_visualRect = new Rect(_pointOrigin2D.X - RECT_HALFSIZE, _pointOrigin2D.Y - RECT_HALFSIZE, RECT_SIZE, RECT_SIZE);


            // STEP 4: Render
                DrawingContext dc = RenderOpen();
                DrawWallCornerVisual(dc, _pointOrigin2D);
                if (dc != null)
                        dc.Close();
        }

        #endregion



        #region Helper Methods

        public void DrawWallCornerVisual(DrawingContext dc, Point origin)
        {
            SolidColorBrush brush = null;
            SolidColorBrush stroke = null;
            Pen pen = null;
            
            switch (State)
            {
                case DrawingElementState.Active:
                    brush = new SolidColorBrush(Color.FromArgb(0x80, 0xFF, 0x66, 0x00));
                    stroke = new SolidColorBrush(Color.FromArgb(0x80, 0xFF, 0x66, 0x00));
                    pen = new Pen(stroke, 2);
                    break;

                case DrawingElementState.MouseOver:
                    brush = new SolidColorBrush(Color.FromArgb(0x80, 0x00, 0xAA, 0xFF));
                    stroke = new SolidColorBrush(Color.FromArgb(0x80, 0x00, 0xAA, 0xFF));
                    pen = new Pen(stroke, 2);
                    break;

                case DrawingElementState.Selected:
                    brush = new SolidColorBrush(Color.FromArgb(0x80, 0x00, 0x33, 0xFF));
                    stroke = new SolidColorBrush(Color.FromArgb(0x80, 0x00, 0x33, 0xFF));
                    pen = new Pen(stroke, 2);
                    break;

                default:
                    //Nothing to do unless we decide to change the visual
                    return;
            }

            pen.MiterLimit = 1;
            pen.Freeze();

            Rect visualRect = new Rect(origin.X - RECT_HALFSIZE, origin.Y - RECT_HALFSIZE, RECT_SIZE, RECT_SIZE);
            dc.DrawRectangle(brush, pen, visualRect);
            //Add border strokes?
        }

        #endregion



        #region IInterativeElement Members

        public Cursor GetCursor(Point mousePosition, Tool tool)
        {
            return Cursors.Hand;
        }

        #endregion
    }
}
