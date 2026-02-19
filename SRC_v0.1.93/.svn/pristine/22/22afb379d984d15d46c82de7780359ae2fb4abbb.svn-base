using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.Drawing;


namespace ForeSite.Designer.Drawing
{
    //TODO: Add property to shade the rect in different colours
    //This is currently a DIRECT copy of SelectionRectangle - consolidate the classes
    /// <summary>
    /// shaded rectangle to present various marked areas
    /// </summary>
    /// 

    public class MarkingRectangle : DrawingVisual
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

        public DrawingElementState Style
        {
            get;
            set;
        }

        public bool AlignWithDevicePixel
        {
            get;
            set;
        }

        public MarkingRectangle(DrawingController controller, DrawingElementState style, bool alignWithDevicePixel)
            : base()
        {
            _drawingController = controller;
            Style = style;
            AlignWithDevicePixel = alignWithDevicePixel;
            controller.AddPersistentElement(this);
        }


        public void Draw()
        {
            // STEP 1: Check State
                if (_drawingController == null)
                    return;

            // STEP 2: Initialise Variables
                Brush brush = _drawingController.DrawingStyles.GetBrush(Style);
                Pen outline = _drawingController.DrawingStyles.GetPen(Style, DrawingLineStyle.Outline);

                DrawingContext dc = this.RenderOpen();

            // STEP 3: Draw Rectangle
                Rect rectangle = this.Rectangle;

                if (AlignWithDevicePixel)
                {
                    // Initialise guides to ensure that rectangle aligns with device pixels
                    GuidelineSet guides = new GuidelineSet();
                    guides.GuidelinesX.Add(Math.Truncate(rectangle.Left) - (outline.Thickness / 2));
                    guides.GuidelinesX.Add(Math.Truncate(rectangle.Right) + (outline.Thickness / 2));

                    guides.GuidelinesY.Add(Math.Truncate(rectangle.Top) + (outline.Thickness / 2));
                    guides.GuidelinesY.Add(Math.Truncate(rectangle.Bottom) - (outline.Thickness / 2));

                    // Apply guides
                    dc.PushGuidelineSet(guides);
                }

                // Draw translucent rectangle
                    dc.PushOpacity(0.1);
                    dc.DrawRectangle(brush, null, rectangle);
                    dc.Pop();

                // Draw solid border
                    dc.DrawRectangle(null, outline, rectangle);

                if (AlignWithDevicePixel)
                {
                    // Pop Guides off stack
                    dc.Pop();
                }

            // STEP 4: Finish Drawing Operation
                dc.Close();

        }


    }
}
