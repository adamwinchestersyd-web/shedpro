using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.Drawing;


namespace ForeSite.Designer.Drawing
{
    /// <summary>
    /// "Rubber-Band" box for multiple selection of drawing elements
    /// </summary>
    /// 

    public class SelectionRectangle : MarkingRectangle
    {
        public SelectionRectangle(DrawingController controller)
            : base(controller, DrawingElementState.Selected, true)
        {
            
        }
    }

   /* public class SelectionRectangle : DrawingVisual
    {
        #region Field Declarations

        protected Point _corner1;
        protected Point _corner2;

        protected DrawingController _drawingController;

        #endregion


        public DrawingController DrawingController
        {
            get { return _drawingController; }
            set
            {
                if (_drawingController != value)
                {
                    _drawingController = value;
                    Draw();
                }
            }
        }


        public Point Corner1
        {
            get { return _corner1; }
            set
            {
                if (!_corner1.Equals(value))
                {
                    _corner1 = value;
                    Draw();
                }
            }
        }

        public Point Corner2
        {
            get { return _corner2; }
            set
            {
                if (!_corner2.Equals(value))
                {
                    _corner2 = value;
                    Draw();
                }
            }
        }

        public Rect Rectangle
        {
            get
            {
                return new Rect(this._corner1, this._corner2);
            }
        }


        public SelectionRectangle(DrawingController controller)
            : base()
        {
            _drawingController = controller;
            controller.AddPersistentElement(this);
        }


        public void Draw()
        {
            // STEP 1: Check State
                if (_drawingController == null)
                    return;

            // STEP 2: Initialise Variables
                Brush brush = _drawingController.DrawingStyles.GetBrush(DrawingElementState.Selected);
                Pen outline = _drawingController.DrawingStyles.GetPen(DrawingElementState.Selected, DrawingLineStyle.Outline);

                DrawingContext dc = this.RenderOpen();

            // STEP 3: Draw Rectangle
                Rect rectangle = this.Rectangle;

                // Initialise guides to ensure that rectangle aligns with device pixels
                GuidelineSet guides = new GuidelineSet();
                guides.GuidelinesX.Add(Math.Truncate(rectangle.Left) - (outline.Thickness / 2));
                guides.GuidelinesX.Add(Math.Truncate(rectangle.Right) + (outline.Thickness / 2));

                guides.GuidelinesY.Add(Math.Truncate(rectangle.Top) + (outline.Thickness / 2));
                guides.GuidelinesY.Add(Math.Truncate(rectangle.Bottom) - (outline.Thickness / 2));
                    
                // Apply guides
                dc.PushGuidelineSet(guides);

                // Draw translucent rectangle
                    dc.PushOpacity(0.1);
                    dc.DrawRectangle(brush, null, rectangle);
                    dc.Pop();

                // Draw solid border
                    dc.DrawRectangle(null, outline, rectangle);

                // Pop Guides off stack
                dc.Pop();

            // STEP 4: Finish Drawing Operation
                dc.Close();

        }


    }*/
}
