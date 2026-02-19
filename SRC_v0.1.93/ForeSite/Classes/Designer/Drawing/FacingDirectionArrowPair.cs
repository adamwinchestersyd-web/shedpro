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

    /// <summary>
    /// This represents a pair of arrows for picking/ indicating facing directions
    /// </summary>
    /// 
    public class FacingDirectionArrowPair : DrawingElement, IInterativeElement
    {
        #region Field Declarations

        public const double ICON_WIDTH = 16;
        public const double ICON_HALFWIDTH = ICON_WIDTH / 2.0;

        protected double _axisOffset2D;
        protected ModelPoint _pointOrigin;
        protected DrawingAxis _orientationAxis;
        protected Point _pointOrigin2D;
        protected Rect _iconRect1; //The "Left" or "Rear" Arrow icon
        protected Rect _iconRect2; //The "Right" or "Front" Arrow icon
        protected double _arrow1ZoomFactor;
        protected double _arrow2ZoomFactor;

        protected bool _arrow1Highlighted;
        protected bool _arrow2Highlighted;
        #endregion


        #region Constructors

        public FacingDirectionArrowPair(ModelPoint pointOrigin, DrawingAxis orientationAxis /*Component component*/)
        {
            _pointOrigin = pointOrigin;
            _orientationAxis = orientationAxis;
            _arrow1ZoomFactor = 1.0;
            _arrow2ZoomFactor = 1.0;
        }

        #endregion


        #region Public Properties

        public bool Arrow1Highlighted
        {
            get { return _arrow1Highlighted; }
            set
            {
                if (!_arrow1Highlighted.Equals(value))
                {
                    _arrow1Highlighted = value;
                    _arrow2Highlighted = !_arrow1Highlighted;
                }
            }
        }

        public bool Arrow2Highlighted
        {
            get { return _arrow2Highlighted; }
            set
            {
                if (!_arrow2Highlighted.Equals(value))
                {
                    _arrow2Highlighted = value;
                    _arrow1Highlighted = !_arrow2Highlighted;
                }
            }
        }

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

        public DrawingAxis OrientationAxis
        {
            get { return _orientationAxis; }
            set
            {
                if (_orientationAxis != value)
                {
                    _orientationAxis = value;
                }
            }
        }

        //YingZ: Note I'm having the tools to calculate and store this value
        //(whenever the drawing controller zooms in/ out) in order to cut down the number of times
        //we need to call drawingController.MapToPoint2D().
        public Point PointOrigin2D
        {
            get { return _pointOrigin2D; }
            set
            {
                if (!_pointOrigin2D.Equals(value))
                {
                    _pointOrigin2D = value;
                }
            }
        }

        /*public bool Active
        {
            get { return _active; }
            set
            {
                if (!_active.Equals(value))
                {
                    _active = value;
                }
            }
        }*/

        /*public override void SetBuildingComponent(Component component)
        {
            if (_buildingComponent != component)
            {
                base.SetBuildingComponent(component);
            }
        }*/

        public double Arrow1ZoomFactor
        {
            get { return _arrow1ZoomFactor; }
            set
            {
                if (!_arrow1ZoomFactor.Equals(value))
                {
                    _arrow1ZoomFactor = value;
                }
            }
        }

        public double Arrow2ZoomFactor
        {
            get { return _arrow2ZoomFactor; }
            set
            {
                if (!_arrow2ZoomFactor.Equals(value))
                {
                    _arrow2ZoomFactor = value;
                }
            }
        }

        public double AxisOffset2D
        {
            get { return _axisOffset2D; }
            set
            {
                if (!_axisOffset2D.Equals(value))
                {
                    _axisOffset2D = value;
                }
            }
        }

        #endregion



        public override void OnStateChange(DrawingElementState previousState, ref bool bCancelRedraw)
        {
            //Not implemented yet!
        }

        /*public DrawingCanvas GetDrawingCanvas()
        {
            if (_drawingController == null)
                return null;
            else
                return _drawingController.DrawingCanvas;
        }*/

        public bool IsUnderMousePointer(Point mousePosition)
        {
            if (_iconRect1.Contains(mousePosition) || _iconRect2.Contains(mousePosition))
                return true;
            else
                return false;
        }



        #region IInterativeElement Members

        public virtual Cursor GetCursor(Point mousePosition, Tool tool)
        {
            return Cursors.Hand;
        }

        public virtual void OnMouseDown(MouseButtonEventArgs e, Tool tool, ref bool handled)
        {
            //DO NOTHING
        }

        public virtual void OnMouseMove(MouseEventArgs e, Tool tool, ref bool handled)
        {
            Point mousePos = e.GetPosition(GetDrawingCanvas());

            _arrow1ZoomFactor = 1.0;
            _arrow2ZoomFactor = 1.0;

            if (_iconRect1.Contains(mousePos))
                _arrow1ZoomFactor = 1.5;

            if (_iconRect2.Contains(mousePos))
                _arrow2ZoomFactor = 1.5;

            Draw(DrawingController);
        }

        public virtual void OnMouseUp(MouseButtonEventArgs e, Tool tool, ref bool handled)
        {
            if (e.ChangedButton == MouseButton.Left)
            {
                Point mousePos = e.GetPosition(GetDrawingCanvas());
                if (_iconRect1.Contains(mousePos))
                    Arrow1Highlighted = true;
                else if (_iconRect2.Contains(mousePos))
                    Arrow2Highlighted = true;
                //else 
                //    throw new Exception("Non valid arrow selection?!");
            }
            Draw(DrawingController);
        }

        public virtual void OnMouseLeave(MouseEventArgs e, Tool tool, ref bool handled)
        {
            _arrow1ZoomFactor = 1.0;
            _arrow2ZoomFactor = 1.0;

            Draw(DrawingController);
        }

        public virtual void OnMouseEnter(MouseEventArgs e, Tool tool, ref bool handled)
        {
            //_zoomFactor = 1.5;
            //Draw(_drawingController);
        }

        public virtual void OnKeyDown(KeyEventArgs e, Tool tool, ref bool handled)
        {
            //DO NOTHING
        }

        public virtual void OnKeyUp(KeyEventArgs e, Tool tool, ref bool handled)
        {
            //DO NOTHING
        }

        public virtual void OnGotFocus(Tool tool)
        {
            //DO NOTHING
        }

        public virtual void OnLostFocus(Tool tool)
        {
            //DO NOTHING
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
                _pointOrigin2D = drawingController.ToDrawingPoint(_pointOrigin);                

            // STEP 2: Set up Pen and Brush
                // 2a) Determine colour to render lines and text in
                    DrawingElementState renderState = State;
                    if (drawingController.DrawingOutputMode == DrawingOutputMode.OutputModePrinting)
                        renderState = DrawingElementState.Active;   // We are in "print" mode, so there should be no distinction between inactive, active and selected items

            // STEP 3: Sort out the direction
                    switch (_orientationAxis)
                    {
                        case DrawingAxis.X:
                            _iconRect1 = new Rect(_pointOrigin2D.X - ICON_HALFWIDTH,
                                                  _pointOrigin2D.Y - ICON_HALFWIDTH * _arrow1ZoomFactor - _axisOffset2D, 
                                                  ICON_WIDTH * _arrow1ZoomFactor, 
                                                  ICON_WIDTH * _arrow1ZoomFactor);

                            _iconRect2 = new Rect(_pointOrigin2D.X - ICON_HALFWIDTH, 
                                                  _pointOrigin2D.Y - ICON_HALFWIDTH * _arrow2ZoomFactor + _axisOffset2D, 
                                                  ICON_WIDTH * _arrow2ZoomFactor, 
                                                  ICON_WIDTH * _arrow2ZoomFactor);

                            rotTransform = new RotateTransform(180, _pointOrigin2D.X, _pointOrigin2D.Y);
                            break;

                        case DrawingAxis.Y:
                            _iconRect1 = new Rect(_pointOrigin2D.X - ICON_HALFWIDTH * _arrow1ZoomFactor - _axisOffset2D, 
                                                  _pointOrigin2D.Y - ICON_HALFWIDTH, 
                                                  ICON_WIDTH * _arrow1ZoomFactor, 
                                                  ICON_WIDTH * _arrow1ZoomFactor);

                            _iconRect2 = new Rect(_pointOrigin2D.X - ICON_HALFWIDTH * _arrow2ZoomFactor + _axisOffset2D, 
                                                  _pointOrigin2D.Y - ICON_HALFWIDTH, 
                                                  ICON_WIDTH * _arrow2ZoomFactor, 
                                                  ICON_WIDTH * _arrow2ZoomFactor);
                            break;
                    }

            // STEP 4: Render
                DrawingContext dc = RenderOpen();
                DrawArrowPair(dc);
                if (dc != null)
                        dc.Close();
        }

        #endregion



        #region Helper Methods

        private PathGeometry SetupArrowGeometry(Point startingPt, Point end1Pt, Point end2Pt)
        {
            LineSegment firstLine;
            LineSegment secondLine;
            PathFigure figure;

            firstLine = new LineSegment(end1Pt, false);
            firstLine.Freeze();
            secondLine = new LineSegment(end2Pt, false);
            secondLine.Freeze();

            figure = new PathFigure() { StartPoint = startingPt };
            figure.Segments.Add(firstLine);
            figure.Segments.Add(secondLine);
            figure.Freeze();

            PathGeometry triangle = new PathGeometry();
            triangle.Figures.Add(figure);
            triangle.Freeze();

            return triangle;
        }

        public void DrawArrowPair(DrawingContext dc)
        {
            SolidColorBrush redBrush = new SolidColorBrush(Color.FromRgb(0xFF, 0x00, 0x00));            
            SolidColorBrush blueBrush = new SolidColorBrush(Color.FromRgb(0x00, 0x00, 0xFF));
            SolidColorBrush whiteBrush = new SolidColorBrush(Color.FromArgb(0x30, 0xFF, 0xFF, 0xFF));

            Pen blueOutlinePen = new Pen(blueBrush, 2);
            blueOutlinePen.MiterLimit = 1;
            blueOutlinePen.Freeze();

            //if(_arrow1Highlighted)
            //    dc.DrawRectangle(redBrush, null, _iconRect1);
            //if(_arrow2Highlighted)
            //    dc.DrawRectangle(redBrush, null, _iconRect2);

            PathGeometry triangle;
            double startX;
            double startY;
            double end1X;
            double end1Y;
            double end2X;
            double end2Y;
            Point startPt;
            Point end1Pt;
            Point end2Pt;
            
            
            switch (_orientationAxis)
            {
                case DrawingAxis.Y:
                    startX = _iconRect1.Left;
                    startY = _iconRect1.Top + ICON_HALFWIDTH;
                    end1X = startX + ICON_WIDTH * _arrow1ZoomFactor;
                    end1Y = startY - ICON_HALFWIDTH * _arrow1ZoomFactor;
                    end2X = startX + ICON_WIDTH * _arrow1ZoomFactor;
                    end2Y = startY + ICON_HALFWIDTH * _arrow1ZoomFactor;
                    startPt = new Point(startX, startY);
                    end1Pt = new Point(end1X, end1Y);
                    end2Pt = new Point(end2X, end2Y);

                    triangle = SetupArrowGeometry(startPt, end1Pt, end2Pt);

                    if (_arrow1Highlighted)
                        dc.DrawGeometry(blueBrush, null, triangle);
                    else
                    {
                        dc.DrawGeometry(whiteBrush, null, triangle);
                        dc.DrawLine(blueOutlinePen, startPt, end1Pt);
                        dc.DrawLine(blueOutlinePen, startPt, end2Pt);
                        dc.DrawLine(blueOutlinePen, end1Pt, end2Pt);
                    }


                    startX = _iconRect2.Right;
                    startY = _iconRect2.Top + ICON_HALFWIDTH;
                    end1X = startX - ICON_WIDTH * _arrow2ZoomFactor;
                    end1Y = startY - ICON_HALFWIDTH * _arrow2ZoomFactor;
                    end2X = startX - ICON_WIDTH * _arrow2ZoomFactor;
                    end2Y = startY + ICON_HALFWIDTH * _arrow2ZoomFactor;
                    startPt = new Point(startX, startY);
                    end1Pt = new Point(end1X, end1Y);
                    end2Pt = new Point(end2X, end2Y);

                    triangle = SetupArrowGeometry(startPt, end1Pt, end2Pt);

                    if (_arrow2Highlighted)
                        dc.DrawGeometry(blueBrush, null, triangle);
                    else
                    {
                        dc.DrawGeometry(whiteBrush, null, triangle);
                        dc.DrawLine(blueOutlinePen, startPt, end1Pt);
                        dc.DrawLine(blueOutlinePen, startPt, end2Pt);
                        dc.DrawLine(blueOutlinePen, end1Pt, end2Pt);
                    }
                    break;

                case DrawingAxis.X:
                    startX = _iconRect1.Left + ICON_HALFWIDTH; ;
                    startY = _iconRect1.Top;
                    end1X = startX - ICON_HALFWIDTH * _arrow1ZoomFactor;
                    end1Y = startY + ICON_WIDTH * _arrow1ZoomFactor;
                    end2X = startX + ICON_HALFWIDTH * _arrow1ZoomFactor;
                    end2Y = startY + ICON_WIDTH * _arrow1ZoomFactor;
                    startPt = new Point(startX, startY);
                    end1Pt = new Point(end1X, end1Y);
                    end2Pt = new Point(end2X, end2Y);

                    triangle = SetupArrowGeometry(startPt, end1Pt, end2Pt);

                    if (_arrow1Highlighted)
                        dc.DrawGeometry(blueBrush, null, triangle);
                    else
                    {
                        dc.DrawGeometry(whiteBrush, null, triangle);
                        dc.DrawLine(blueOutlinePen, startPt, end1Pt);
                        dc.DrawLine(blueOutlinePen, startPt, end2Pt);
                        dc.DrawLine(blueOutlinePen, end1Pt, end2Pt);
                    }


                    startX = _iconRect2.Left + ICON_HALFWIDTH;
                    startY = _iconRect2.Bottom;
                    end1X = startX - ICON_HALFWIDTH * _arrow2ZoomFactor;
                    end1Y = startY - ICON_WIDTH * _arrow2ZoomFactor;
                    end2X = startX + ICON_HALFWIDTH * _arrow2ZoomFactor;
                    end2Y = startY - ICON_WIDTH * _arrow2ZoomFactor;
                    startPt = new Point(startX, startY);
                    end1Pt = new Point(end1X, end1Y);
                    end2Pt = new Point(end2X, end2Y);

                    triangle = SetupArrowGeometry(startPt, end1Pt, end2Pt);

                    if (_arrow2Highlighted)
                        dc.DrawGeometry(blueBrush, null, triangle);
                    else
                    {
                        dc.DrawGeometry(whiteBrush, null, triangle);
                        dc.DrawLine(blueOutlinePen, startPt, end1Pt);
                        dc.DrawLine(blueOutlinePen, startPt, end2Pt);
                        dc.DrawLine(blueOutlinePen, end1Pt, end2Pt);
                    }
                    break;
            }
        }

        #endregion

    }
}
