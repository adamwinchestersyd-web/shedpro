using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;

using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Input;

using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.Commanding;
using ForeSite.Designer.ViewModel;
using ForeSite.Designer.Tools;

using Resolv.CMF;
using Resolv.CMF.Commanding;


namespace ForeSite.Designer.Drawing
{
    public class GridlineGrapple : GridDimensionBase
    {
        #region Field Declarations

        private const double DRAG_HANDLE_WIDTH = 15;
        private const double DRAG_HANDLE_HEIGHT = 15;

        private Point _ptEnd1Curr;  //In screenCoord
        private Point _ptEnd2Curr;
        bool _end1PtSet = false;
        bool _end2PtSet = false;

        protected Rect _rectDragHandleEnd1;
        protected Rect _rectDragHandleEnd2;

        private Point _draggingHandlePos;
        private bool _draggingHandle;
        private DimensionEnd _draggingEnd;
        private Point _ptEnd1DragHandle;
        private Point _ptEnd2DragHandle;

        private SortedList<double, object> _lengthStops2D = new SortedList<double, object>();
        private double _snappingTolerance = 300; 
        private DrawingAxisSnapOffsets _snapOffsets = new DrawingAxisSnapOffsets();
        private object _snappedGridline = null;
        private bool _snapped = false;

        private DrawingMouseBoundary _mouseBoundaryEnd1;
        private DrawingMouseBoundary _mouseBoundaryEnd2;
        private DrawingControllerViewInfo _drawingControllerViewInfo;

        protected RotateTransform _dragHandleTransform;
        
        #endregion



        #region Constructor and helpers

        public GridlineGrapple(Gridline gridline, DimensionEndType endType, string name, Component component)
            : this(gridline, gridline, endType, endType, gridline.Axis, name, component)
        {
        }

        public GridlineGrapple(Gridline end1Gridline, Gridline end2Gridline, DimensionEndType end1Type, DimensionEndType end2Type, ModelAxis direction, string name, Component component)
            : base(direction, end1Gridline, end2Gridline, end1Type, end2Type, name)
        {
            // Create relationship with component. (Store reference to the component 
            // and unique dimension "id").
            this.LinkedComponent = component;

            //Temp code - until we decide if grapple is lockable
            DrawingRegions &= ~DimensionRegion.DimensionLockIcon;
            InteractiveRegions &= ~DimensionRegion.DimensionLockIcon;
            if(end1Type == DimensionEndType.Fixed)
            {
                DrawingRegions &= ~DimensionRegion.DimensionDragHandleEnd1;
                InteractiveRegions &= ~DimensionRegion.DimensionDragHandleEnd1;
            }               
            if (end2Type == DimensionEndType.Fixed)
            {
                DrawingRegions &= ~DimensionRegion.DimensionDragHandleEnd2;
                InteractiveRegions &= ~DimensionRegion.DimensionDragHandleEnd2;
            }
        }

        #endregion



        #region Public Properties

        public double SnappingTolerance
        {
            get { return _snappingTolerance; }
            set { _snappingTolerance = value; }
        }

        public override DimensionSizingMode SizingMode
        {
            get { return _sizingMode; }
            set 
            { 
                _sizingMode = value;
                if (_sizingMode == DimensionSizingMode.NONE)
                {
                    DrawingRegions = DimensionRegion.NONE;
                    InteractiveRegions = DimensionRegion.NONE;
                }
                else if ((_sizingMode & DimensionSizingMode.GridlineStopsOnly) == DimensionSizingMode.GridlineStopsOnly)
                {
                    DrawingRegions &= ~DimensionRegion.DimensionText;
                    InteractiveRegions &= ~DimensionRegion.DimensionText;
                }
                else
                {
                    DrawingRegions |= DimensionRegion.DimensionText;
                    InteractiveRegions |= DimensionRegion.DimensionText;
                }
            }
        }

        public override List<int> LengthStopsDisplayList
        {
            get
            {
                List<int> lengthStopsDisplay = new List<int>();
                foreach (double coord in _lengthStops2D.Keys)
                    lengthStopsDisplay.Add(GetLengthStepForDisplay(this.DrawingController.ToModelCoordinate(coord, DrawingAxis)));

                return lengthStopsDisplay;
            }
        }

        public override bool IsDimensionLockedImplicitly
        {
            get
            {
                // TODO: Implement this
                return false;
            }
        }

        public override bool IsLockIconVisible
        {
            get { return base.IsLockIconVisible && !this._draggingHandle; }
        }

        #endregion



        #region Helper Methods

        /// <summary>
        /// If we want to set a grapple's "length" via a text or combo box input, the grapple in question MUST
        /// be only open on one end (Movable on one end, Fixed on the other), they can't both be
        /// Fixed or both be Movable, and Linked also does not apply here.
        /// </summary>
        /// <returns></returns>
        public DimensionEnd GetOpenEndForSettingViaTextInput()
        {
            if (End1Type == DimensionEndType.Fixed && End2Type == DimensionEndType.Movable)
                return DimensionEnd.End2;
            else if (End1Type == DimensionEndType.Movable && End2Type == DimensionEndType.Fixed)
                return DimensionEnd.End1;
            else
                throw new Exception("Invalid end types onthis grapple for setting length via text input");
        }

        public override double GetLengthSigned()
        {
            // STEP 1: If we are dragging, then get current length from screen coordinates
                if (_draggingHandle && _end1PtSet && _end2PtSet)
                {
                    if (DrawingAxis == DrawingAxis.X)
                        return DrawingController.ToModelCoordinate(_ptEnd2Curr.X, DrawingAxis) - DrawingController.ToModelCoordinate(_ptEnd1Curr.X, DrawingAxis);

                    if (DrawingAxis == DrawingAxis.Y)
                        return DrawingController.ToModelCoordinate(_ptEnd2Curr.Y, DrawingAxis) - DrawingController.ToModelCoordinate(_ptEnd1Curr.Y, DrawingAxis);

                    throw new Exception("Invalid DrawingDirection");
                }


            // STEP 2: Get current length from gridlines
                return Math.Abs(this.End1DisplayCoordinate - this.End2DisplayCoordinate);
        }

        protected override int GetLengthStepForDisplay(double lengthStep)
        {
            if (End1Type == DimensionEndType.Fixed && End2Type == DimensionEndType.Movable)
                return (int)(Math.Round(Math.Abs(lengthStep - End1Gridline.Coordinate +(End2Offset - End1Offset))));
            else if (End1Type == DimensionEndType.Movable && End2Type == DimensionEndType.Fixed)
                return (int)(Math.Round(Math.Abs(End2Gridline.Coordinate - lengthStep + (End2Offset - End1Offset))));
            else
                throw new Exception("Unhandled situation, one end must be fixed and the other must be movable");
        }

        public double GetOpenEndCoordinateFromLength(double length)
        {
            if (End1Gridline.Index > End2Gridline.Index)
                length = -length;

            if (End1Type == DimensionEndType.Fixed && End2Type == DimensionEndType.Movable)
                return End1Gridline.Coordinate + length - (End2Offset - End1Offset);
            else if (End1Type == DimensionEndType.Movable && End2Type == DimensionEndType.Fixed)
                return End2Gridline.Coordinate + length - (End2Offset - End1Offset);
            else
                throw new Exception("Unhandled situation, one end must be fixed and the other must be movable");
        }

        private void SetTierNeighbourDimensionsOpacity(double opacity)
        {
            DimensionTier tier = this.Tier;
            if (tier == null)
                return;

            foreach (DimensionBase dim in tier.Dimensions)
            {
                if (dim != this)
                    dim.DimensionOpacity = opacity;
            }
        }

        protected override DimensionRegion GetDimensionRegion(Point mousePosition)
        {
            if (_rectDragHandleEnd1.Contains(mousePosition) && this.IsDraggable)
                return DimensionRegion.DimensionDragHandleEnd1;
            else if (_rectDragHandleEnd2.Contains(mousePosition) && this.IsDraggable)
                return DimensionRegion.DimensionDragHandleEnd2;
            else
                return base.GetDimensionRegion(mousePosition);
        }

        #endregion



        #region Drawing Methods

        protected override Point GetEnd1Point(DrawingController drawingController)
        {
            if (!_end1PtSet)
            {
                _ptEnd1Curr = this.GetDrawingPoint(_end1Gridline.Coordinate, Axis);
                _end1PtSet = true;
            }

            return _ptEnd1Curr;
        }

        protected override Point GetEnd2Point(DrawingController drawingController)
        {
            if (!_end2PtSet)
            {
                _ptEnd2Curr = this.GetDrawingPoint(_end2Gridline.Coordinate, Axis);
                _end2PtSet = true;
            }

            return _ptEnd2Curr;
        }

        private void PrepareDragHandle()
        {
            switch (this.DrawingAxis)
            {
                case DrawingAxis.X:
                    _end1Point.Y = _tier.OffsetCoordinate;
                    _end2Point.Y = _end1Point.Y;

                    // Offset along the dimension line
                    _ptEnd1DragHandle.X = _end1Point.X - (DRAG_HANDLE_WIDTH / 2);
                    _ptEnd2DragHandle.X = _end2Point.X - (DRAG_HANDLE_WIDTH / 2);
                    // Offset "out" from the dimension line
                    _ptEnd1DragHandle.Y = _end1Point.Y - (DRAG_HANDLE_HEIGHT * 1.5);
                    _ptEnd2DragHandle.Y = _end2Point.Y - (DRAG_HANDLE_HEIGHT * 1.5);

                    _rectDragHandleEnd1 = new Rect(_ptEnd1DragHandle.X, _ptEnd1DragHandle.Y, DRAG_HANDLE_WIDTH, DRAG_HANDLE_HEIGHT);
                    _rectDragHandleEnd2 = new Rect(_ptEnd2DragHandle.X, _ptEnd2DragHandle.Y, DRAG_HANDLE_WIDTH, DRAG_HANDLE_HEIGHT);
                    break;

                case DrawingAxis.Y:
                    _end1Point.X = _tier.OffsetCoordinate;
                    _end2Point.X = _end1Point.X;

                    // Offset along the dimension length
                    _ptEnd1DragHandle.Y = _ptEnd2DragHandle.Y = _end1Point.Y + (DRAG_HANDLE_WIDTH / 2);
                    // Offset "out" from the dimension line
                    _ptEnd1DragHandle.X = _ptEnd2DragHandle.X = _end1Point.X - (DRAG_HANDLE_HEIGHT * 1.5);

                    _rectDragHandleEnd1 = new Rect(_ptEnd1DragHandle.X, _ptEnd1DragHandle.Y - DRAG_HANDLE_WIDTH, DRAG_HANDLE_WIDTH, DRAG_HANDLE_HEIGHT);
                    _rectDragHandleEnd2 = new Rect(_ptEnd2DragHandle.X, _ptEnd2DragHandle.Y - DRAG_HANDLE_WIDTH, DRAG_HANDLE_WIDTH, DRAG_HANDLE_HEIGHT);
                    break;
            }
        }

        protected override double DoGetThickness(DrawingController drawingController)
        {
            //return (_text.Height/2) + (2*DIM_END_BTM_OFFSET) + (DRAG_HANDLE_HEIGHT * 1.5);
            return (_text.Height / 2) + (2 * this.EndCapOverhang) + DRAG_HANDLE_HEIGHT;
        }

        protected void DrawHandles(DrawingContext dc, DrawingElementState renderState, FormattedText text, Pen pnStroke, Pen pnDisabled)
        {
            if (
                this.IsInteractive &&
                renderState != DrawingElementState.Inactive &&
                DrawingController.DrawingOutputMode == DrawingOutputMode.OutputModeInteractive &&
                this.IsDraggable
                )
            {
                if ((DrawingRegions & DimensionRegion.DimensionDragHandleEnd1) == DimensionRegion.DimensionDragHandleEnd1)
                {
                    if (this.DrawingAxis == DrawingAxis.Y)
                    {
                        _dragHandleTransform = new RotateTransform(-90);
                        _dragHandleTransform.CenterX = _ptEnd1DragHandle.X;
                        _dragHandleTransform.CenterY = _ptEnd1DragHandle.Y;
                    }

                    DrawDragHandle(DimensionEnd.End1, dc, _ptEnd1DragHandle, _dragHandleTransform, pnStroke, pnDisabled, Brushes.White);
                }

                if ((DrawingRegions & DimensionRegion.DimensionDragHandleEnd2) == DimensionRegion.DimensionDragHandleEnd2)
                {                
                    if (this.DrawingAxis == DrawingAxis.Y)
                    {
                        _dragHandleTransform = new RotateTransform(-90);
                        _dragHandleTransform.CenterX = _ptEnd2DragHandle.X;
                        _dragHandleTransform.CenterY = _ptEnd2DragHandle.Y;
                    }
                    DrawDragHandle(DimensionEnd.End2, dc, _ptEnd2DragHandle, _dragHandleTransform, pnStroke, pnDisabled, Brushes.White);
                }
            }
        }

        public override void Draw(DrawingController drawingController)
        {
            if (!IsPositionDataCurrent(drawingController))
            {
                // Invalidate layout
                InvalidatePosition();

                if (GridlineStops != null && GridlineStops.Count > 0)
                    SetupSnapOffsets(this.DrawingAxis);

                SetupClampRegions(this.DrawingAxis);

                EnsurePosition(drawingController);
            }
            PrepareDragHandle();

            DrawingContext dc = RenderOpen();
            if (_opacity != 1.0)
                dc.PushOpacity(_opacity);

            DrawCommonElements(dc);

            DrawHandles(dc, this.RenderState, _text, _pnStroke, _pnDisabled);

            if (_opacity != 1.0)
                dc.Pop();

            if (dc != null)
                dc.Close();
        }

        private void DrawDragHandle(DimensionEnd end, DrawingContext dc, Point origin, Transform transform, Pen normalStroke, Pen disabledStroke, Brush backgroundBrush)
        {
            // STEP 1: Push active transformation (e.g. rotate 90 degrees) onto the stack
                if (transform != null)
                    dc.PushTransform(transform);

            // STEP 2: Draw drag handle mouse target
                dc.DrawRectangle(backgroundBrush, null, new Rect(origin.X, origin.Y, DRAG_HANDLE_WIDTH, DRAG_HANDLE_HEIGHT));

            // STEP 3: Calculate geometry for < and > drag direction indicators
                Point topPrev = new Point(origin.X + (DRAG_HANDLE_WIDTH / 2) - 1, origin.Y);
                Point bottomPrev = new Point(origin.X + (DRAG_HANDLE_WIDTH / 2) - 1, origin.Y + DRAG_HANDLE_HEIGHT);
                Point topNext = new Point(origin.X + (DRAG_HANDLE_WIDTH / 2) + 1, origin.Y);
                Point bottomNext = new Point(origin.X + (DRAG_HANDLE_WIDTH / 2) + 1, origin.Y + DRAG_HANDLE_HEIGHT);
                Point left = new Point(origin.X, origin.Y + (DRAG_HANDLE_HEIGHT / 2));
                Point right = new Point(origin.X + DRAG_HANDLE_WIDTH, origin.Y + (DRAG_HANDLE_HEIGHT / 2));
            
                PathSegmentCollection handleSegments = new PathSegmentCollection();
                handleSegments.Add(new LineSegment(left, true));
                handleSegments.Add(new LineSegment(topPrev, true));
                handleSegments.Add(new LineSegment(bottomPrev, true));
                PathFigure handlePrev = new PathFigure(left, handleSegments, true);

                handleSegments = new PathSegmentCollection();
                handleSegments.Add(new LineSegment(right, true));
                handleSegments.Add(new LineSegment(topNext, true));
                handleSegments.Add(new LineSegment(bottomNext, true));
                PathFigure handleNext = new PathFigure(right, handleSegments, true);

            // STEP 4: Determine the enabled / disabled status for each of the drag direction indicators
                // Default to disabled
                Pen strokePrev = disabledStroke;
                Pen strokeNext = disabledStroke;

                // Show drag handles as enabled if we are not dragging, and end parameter is valid
                if (
                    (end == _draggingEnd || !_draggingHandle) && 
                    (end == DimensionEnd.End1 || end == DimensionEnd.End2)
                )
                {
                    Rect mouseBounds = (end == DimensionEnd.End1) ? _mouseBoundaryEnd1.BoundingBox : _mouseBoundaryEnd2.BoundingBox ;
                    Point endPoint = (end == DimensionEnd.End1) ? _end1Point : _end2Point;
                    double min = 0;
                    double max = 0;
                    double coord = 0;

                    switch (DrawingAxis)
                    {
                        case DrawingAxis.X:
                            min = mouseBounds.Left;
                            max = mouseBounds.Right;
                            coord = _draggingHandle ? _draggingHandlePos.X : endPoint.X;
                            break;
                        case DrawingAxis.Y:
                            max = mouseBounds.Top;
                            min = mouseBounds.Bottom;
                            coord = _draggingHandle ? _draggingHandlePos.Y : endPoint.Y;
                            break;
                    }

                    if (Math.Round(coord, 2) != Math.Round(min, 2))
                        strokePrev = normalStroke;

                    if (Math.Round(coord, 2) != Math.Round(max, 2))
                        strokeNext = normalStroke;
                }

            // STEP 5: Draw previous and next ( < | > ) drag direction indicators
                dc.DrawGeometry(backgroundBrush, strokePrev, new PathGeometry(new PathFigure[] { handlePrev }));
                dc.DrawGeometry(backgroundBrush, strokeNext, new PathGeometry(new PathFigure[] { handleNext }));

            // STEP 6: Cancel active transformation (e.g. rotate 90 degrees) if we enabled at the 
            //         beginning of this method
                if (transform != null)
                    dc.Pop();
        }

        #endregion



        #region Snapping and clamping

        private double GetNewEndCoord(double newLength)
        {
            if (End1Type == DimensionEndType.Fixed && End2Type == DimensionEndType.Movable)
            {
                if (End1Gridline.Index < End2Gridline.Index)
                    return End1Gridline.Coordinate + newLength;
                else
                    return End1Gridline.Coordinate - newLength;
            }
            else if (End1Type == DimensionEndType.Movable && End2Type == DimensionEndType.Fixed)
            {
                if (End1Gridline.Index < End2Gridline.Index)
                    return End2Gridline.Coordinate - newLength;
                else
                    return End2Gridline.Coordinate + newLength;
            }
            else
                throw new Exception("Invalid end types on this grapple for setting length via text input");
        }


        private void SetupSnapOffsets(DrawingAxis drawingAxis)
        {
            if (GridlineStops.Count == 0)
                return;

            _lengthStops2D = new SortedList<double, object>();

            ModelAxis modelAxis = End1Gridline.Axis;
            foreach (Gridline gridline in GridlineStops)
            {
                double stop2D = this.DrawingController.ToDrawingCoordinate(gridline.Coordinate, modelAxis, DrawingAxis);
                if (!_lengthStops2D.Keys.Contains(stop2D))
                {
                    _lengthStops2D.Add(stop2D, gridline);
                }
            }

            //Also add the "minimum" and "maximum"
            if (LengthMinimumSet)
            {
                double min2D;
                if(End1Gridline == End2Gridline)
                    min2D = this.DrawingController.ToDrawingCoordinate(End1Gridline.Coordinate - LengthMinimum, modelAxis, DrawingAxis);
                else
                    min2D = this.DrawingController.ToDrawingCoordinate(GetNewEndCoord(LengthMinimum), modelAxis, DrawingAxis);

                if (!_lengthStops2D.Keys.Contains(min2D))
                {
                    _lengthStops2D.Add(min2D, null);
                }
            }
            if (LengthMaximumSet)
            {
                double max2D    ;
                if(End1Gridline == End2Gridline)
                    max2D = this.DrawingController.ToDrawingCoordinate(End1Gridline.Coordinate + LengthMaximum, modelAxis, DrawingAxis);
                else
                    max2D = this.DrawingController.ToDrawingCoordinate(GetNewEndCoord(LengthMaximum), modelAxis, DrawingAxis);
                if (!_lengthStops2D.Keys.Contains(max2D))
                {
                    _lengthStops2D.Add(max2D, null);
                }
            }

            if ((this.SizingMode & DimensionSizingMode.GridlineStopsOnly) == DimensionSizingMode.GridlineStopsOnly)
                _snapOffsets.GenerateSnappingPoints(_lengthStops2D, SnappingTolerance, this.DrawingController, SnappingMode.CenterlinePriority);
            else
                _snapOffsets.GenerateSnappingPoints(_lengthStops2D, SnappingTolerance, this.DrawingController, SnappingMode.TolerancePriority);
        }

        private void SetupClampRegions(DrawingAxis drawingAxis/*, DimensionEnd end*/)
        {
            double minClampEnd1 = 0;
            double maxClampEnd1 = 0;
            double minClampEnd2 = 0;
            double maxClampEnd2 = 0;

            try
            {
                // TODO: Ensure there are no unintended consequences of crashing through errors here

                if ((this.SizingMode & DimensionSizingMode.GridlineStopsOnly) == DimensionSizingMode.GridlineStopsOnly)
                {
                    if (End1Gridline == End2Gridline) //refactor...
                    {
                        if (_lengthStops2D.Count <= 0)
                            throw new Exception("Not enough entries in _lengthStops2D to set up clamp region");

                        if (_lengthStops2D.Count == 1)
                        {
                            minClampEnd1 = minClampEnd2 = maxClampEnd1 = maxClampEnd2 = _lengthStops2D.Keys[0];
                        }
                        else
                        {
                            if (((Gridline)_lengthStops2D.Values[0]).Index < ((Gridline)_lengthStops2D.Values[1]).Index)
                            {
                                minClampEnd1 = minClampEnd2 = _lengthStops2D.Keys[0];
                                maxClampEnd1 = maxClampEnd2 = _lengthStops2D.Keys[_lengthStops2D.Count - 1];

                                if (maxClampEnd1 < minClampEnd1)
                                    throw new Exception("Clamp Max < Clamp Min!");
                                if (maxClampEnd2 < minClampEnd2)
                                    throw new Exception("Clamp Max < Clamp Min!");
                            }
                            else
                            {
                                minClampEnd1 = minClampEnd2 = _lengthStops2D.Keys[_lengthStops2D.Count - 1];
                                maxClampEnd1 = maxClampEnd2 = _lengthStops2D.Keys[0];

                                if (maxClampEnd1 > minClampEnd1)
                                    throw new Exception("Clamp Max < Clamp Min!");
                                if (maxClampEnd2 > minClampEnd2)
                                    throw new Exception("Clamp Max < Clamp Min!");
                            }
                        }

                    }
                    else
                    {
                        if (_lengthStops2D.Count <= 1)
                            throw new Exception("Not enough entries in _lengthStops2D to set up clamp region");

                        if ((_lengthStops2D.Values[0] as Gridline).Index < (_lengthStops2D.Values[1] as Gridline).Index)
                        {
                            minClampEnd1 = _lengthStops2D.Keys[0];
                            maxClampEnd1 = _lengthStops2D.Keys[_lengthStops2D.IndexOfValue(this.End2Gridline) - 1];
                            if (maxClampEnd1 < minClampEnd1)
                                throw new Exception("Clamp Max < Clamp Min!");

                            minClampEnd2 = _lengthStops2D.Keys[_lengthStops2D.IndexOfValue(this.End1Gridline) + 1];
                            maxClampEnd2 = _lengthStops2D.Keys[_lengthStops2D.Count - 1];
                            if (maxClampEnd2 < minClampEnd2)
                                throw new Exception("Clamp Max < Clamp Min!");
                        }
                        else
                        {
                            minClampEnd1 = _lengthStops2D.Keys[_lengthStops2D.IndexOfValue(this.End2Gridline) + 1];
                            maxClampEnd1 = _lengthStops2D.Keys[_lengthStops2D.Count - 1];
                            if (maxClampEnd1 < minClampEnd1)
                                throw new Exception("Clamp Max < Clamp Min!");

                            minClampEnd2 = _lengthStops2D.Keys[0];
                            maxClampEnd2 = _lengthStops2D.Keys[_lengthStops2D.IndexOfValue(this.End1Gridline) - 1];
                            if (maxClampEnd2 < minClampEnd2)
                                throw new Exception("Clamp Max < Clamp Min!");
                        }
                    }
                }
                else if ((this.SizingMode & DimensionSizingMode.FullyFlexible) == DimensionSizingMode.FullyFlexible)
                {
                    double lengthMin = LengthMinimum;
                    double lengthMax = LengthMaximum;

                    if (End1Gridline.Coordinate > End2Gridline.Coordinate)
                    {
                        lengthMin = -lengthMin;
                        lengthMax = -lengthMax;
                    }

                    double minEnd1;
                    double maxEnd1;
                    double minEnd2;
                    double maxEnd2;
                    if (End1Gridline == End2Gridline)
                    {
                        minEnd1 = minEnd2 = End1Gridline.Coordinate - lengthMin;
                        maxEnd1 = maxEnd2 = End1Gridline.Coordinate + lengthMax;
                    }
                    else
                    {

                        minEnd1 = End2Gridline.Coordinate - lengthMin;
                        maxEnd1 = End2Gridline.Coordinate - lengthMax;
                        minEnd2 = End1Gridline.Coordinate + lengthMin;
                        maxEnd2 = End1Gridline.Coordinate + lengthMax;
                    }

                    ModelAxis modelAxis = End1Gridline.Axis;
                    minClampEnd1 = this.DrawingController.ToDrawingCoordinate(minEnd1, modelAxis, DrawingAxis);
                    maxClampEnd1 = this.DrawingController.ToDrawingCoordinate(maxEnd1, modelAxis, DrawingAxis);
                    minClampEnd2 = this.DrawingController.ToDrawingCoordinate(minEnd2, modelAxis, DrawingAxis);
                    maxClampEnd2 = this.DrawingController.ToDrawingCoordinate(maxEnd2, modelAxis, DrawingAxis);
                }
            }
            catch {}


            _mouseBoundaryEnd1 = new DrawingMouseBoundary();
            _mouseBoundaryEnd2 = new DrawingMouseBoundary();
            switch (drawingAxis)
            {
                case DrawingAxis.X:
                    _mouseBoundaryEnd1.AddBoundaryRect(new Rect(new Point(minClampEnd1, 0), new Point(maxClampEnd1, 0)));
                    _mouseBoundaryEnd2.AddBoundaryRect(new Rect(new Point(minClampEnd2, 0), new Point(maxClampEnd2, 0)));
                    break;

                case DrawingAxis.Y:
                    _mouseBoundaryEnd1.AddBoundaryRect(new Rect(new Point(0, minClampEnd1), new Point(0, maxClampEnd1)));
                    _mouseBoundaryEnd2.AddBoundaryRect(new Rect(new Point(0, minClampEnd2), new Point(0, maxClampEnd2)));
                    break;
            }
        }

        private double GetSnappedLengthStop(double coord)
        {
            return _snapOffsets.GetSnappedCoord(coord, out _snappedGridline, out _snapped);
        }

        #endregion



        #region IInterativeElement Members

        public override void OnMouseMove(MouseEventArgs e, Tool tool, ref bool handled)
        {
            // STEP 1: Get a reference to the drawing canvas that this dimension 
            //         is hosted by
            DrawingCanvas canvas = GetDrawingCanvas();
            if (canvas == null) return;

            // STEP 2: Handle dragging of handles
                if (!_draggingHandle)
                {
                    _draggingEnd = DimensionEnd.NONE;
                    if (
                        (_mouseDownTargetRegion == DimensionRegion.DimensionDragHandleEnd1 && InteractiveRegions.HasFlag(DimensionRegion.DimensionDragHandleEnd1)) ||
                        (_mouseDownTargetRegion == DimensionRegion.DimensionDragHandleEnd2 && InteractiveRegions.HasFlag(DimensionRegion.DimensionDragHandleEnd2))
                        )
                    {
                        _draggingEnd = (_mouseDownTargetRegion == DimensionRegion.DimensionDragHandleEnd1)
                                           ? DimensionEnd.End1
                                           : DimensionEnd.End2;

                        _draggingHandle = true;

                        tool.SetInputCapture(this);

                        // Set opacity of neighbour dimensions
                        SetTierNeighbourDimensionsOpacity(0.2);
                    }                    
                }

            // STEP 3: If dragging, resize dimension based on user mouse movements
                if (_draggingHandle)
                {
                    // 3a) Establish the position of the mouse (in Canvas coordinates)
                    _draggingHandlePos = e.GetPosition(canvas);

                    // 3b) Handle snapping to fixed dimension lengths
                        if ((this.SizingMode & DimensionSizingMode.Draggable) == DimensionSizingMode.Draggable)
                        {
                            if (_drawingControllerViewInfo == null || !_drawingControllerViewInfo.IsCurrent)
                            {
                                if (GridlineStops != null && GridlineStops.Count > 0)
                                    SetupSnapOffsets(this.DrawingAxis);

                                SetupClampRegions(this.DrawingAxis);
                                _drawingControllerViewInfo = new DrawingControllerViewInfo(this.DrawingController);
                            }

                            if (_mouseDownTargetRegion == DimensionRegion.DimensionDragHandleEnd1)
                                _draggingHandlePos = _mouseBoundaryEnd1.GetContainedPoint(_draggingHandlePos);
                            else if (_mouseDownTargetRegion == DimensionRegion.DimensionDragHandleEnd2)
                                _draggingHandlePos = _mouseBoundaryEnd2.GetContainedPoint(_draggingHandlePos);

                            if (_snapOffsets != null)
                            {
                                switch (this.DrawingAxis)
                                {
                                    case DrawingAxis.X:
                                        _draggingHandlePos.X = GetSnappedLengthStop(_draggingHandlePos.X);
                                        //Debug.Print("DragHandlePos = " + _dragHandlePos.X);
                                        break;

                                    case DrawingAxis.Y:
                                        _draggingHandlePos.Y = GetSnappedLengthStop(_draggingHandlePos.Y);
                                        break;
                                }
                            }
                        }

                    // 3c) Calculate working length for dimension
                        if (_mouseDownTargetRegion == DimensionRegion.DimensionDragHandleEnd1)
                            _ptEnd1Curr = _draggingHandlePos;
                        else if (_mouseDownTargetRegion == DimensionRegion.DimensionDragHandleEnd2)
                            _ptEnd2Curr = _draggingHandlePos;

                    // 3d) Redraw self
                        this.InvalidatePosition();
                        this.Draw(this.DrawingController);

                    // 3e) Disable default tool behaviour for this event
                        handled = true;
                }
        }

        public override void OnMouseUp(MouseButtonEventArgs e, Tool tool, ref bool handled)
        {
            // DEBUG CODE:
            //Debug.Print("Grapple.OnMouseUp() Name={0}", this.Name);

            // STEP 1: Reset the tool's clamped drawing element
            tool.ReleaseInputCapture(this);

            // STEP 2: Store local copy and then clear region flag
            DimensionRegion mouseDownRegion = _mouseDownTargetRegion;
            _mouseDownTargetRegion = DimensionRegion.NONE;

            // STEP 3: Get a reference to the drawing canvas that this dimension 
            //         is hosted by
            DrawingCanvas canvas = GetDrawingCanvas();
            if (canvas == null) 
                return;

            // STEP 4: ABORT if we did not received a real click (i.e. mouse button pressed 
            //         and released in same region)
            if (((mouseDownRegion != GetDimensionRegion(e.GetPosition(canvas))) && !_draggingHandle))
                return;

            // STEP 5: Respond to click
            ProcessDimensionRegionOnMouseUp(mouseDownRegion, tool, ref handled);            
        }

        //TODO: A better name?
        /// <summary>
        /// Set a new end Gridline - this would be either a snapped existing gridline or a created new one 
        /// </summary>
        /// <param name="length"></param>
        private void setGridlineWithCommand(DimensionRegion region)
        {
            DimensionEnd end = DimensionEnd.NONE;
            Gridline currEndGridline = null;
            //double newLength = (double)GetLength();
            double newCoord = 0;

            double end1Coord2D = 0;
            double end2Coord2D = 0;
            switch (this.DrawingAxis)
            {
                case DrawingAxis.X:
                    end1Coord2D = _ptEnd1Curr.X;
                    end2Coord2D = _ptEnd2Curr.X;
                    break;

                case DrawingAxis.Y:
                    end1Coord2D = _ptEnd1Curr.Y;
                    end2Coord2D = _ptEnd2Curr.Y;
                    break;
            }

            var drawingController = this.DrawingController;

            if (region == DimensionRegion.DimensionDragHandleEnd1)
            {
                end = DimensionEnd.End1;
                currEndGridline = End1Gridline;
                newCoord = drawingController.ToModelCoordinate(end1Coord2D, this.DrawingAxis);
            }
            else if (region == DimensionRegion.DimensionDragHandleEnd2)
            {
                end = DimensionEnd.End2;
                currEndGridline = End2Gridline;
                newCoord = drawingController.ToModelCoordinate(end2Coord2D, this.DrawingAxis);
            }
            else
                throw new Exception("Invalid DimensionRegion");

            CommandQueue queue = ((drawingController != null) && (drawingController.Environment != null)) ? drawingController.Environment.CommandQueue : null;
            Command command;
            if (_snapped && _snappedGridline != null)
            {
                if (currEndGridline == _snappedGridline) // Nothing to do
                    return;

                command = new GridlineGrappleSetCommand(
                    String.Format("Set {0} {1} grapple", new string[] { LinkedComponent.Name, this.Name }),
                    "",
                    this,
                    end,
                    _snappedGridline as Gridline,
                    PropertySetArgs.UserSpecifiedValue,

                    drawingController.Environment,
                    true
                );
            }
            else
            {
                command = new GridlineGrappleSetCommand(
                    String.Format("Set {0} {1} grapple", new string[] { LinkedComponent.Name, this.Name }),
                    "",
                    this,
                    end,
                    newCoord,
                    PropertySetArgs.UserSpecifiedValue,

                    drawingController.Environment, 
                    true
                );
            }

            command.Execute();

            // If the command is successful, add it to the undo/redo queue
            if ((command.Result & OperationResult.Success) == OperationResult.Success)
            {
                // The command was successful. Add it to the undo/redo queue if available
                if (queue != null)
                    queue.AddCommand(command);
            }
            else if (command.ResultMessagesCount > 0)
            {
                // The command failed. Report the failure(s) to the user
                foreach (Message resultMessage in command.ResultMessages)
                {
                    MessageBox.Show(resultMessage.Title + "\n" + resultMessage.Description, "Error", MessageBoxButton.OK, MessageBoxImage.Exclamation);
                }
            }
        }

        protected override void ProcessDimensionRegionOnMouseUp(DimensionRegion region, Tool tool, ref bool handled)
        {
            switch (region)
            {
                case DimensionRegion.DimensionDragHandleEnd1:
                case DimensionRegion.DimensionDragHandleEnd2:
                    if ((InteractiveRegions & DimensionRegion.DimensionDragHandleEnd1) == DimensionRegion.DimensionDragHandleEnd1 ||
                        (InteractiveRegions & DimensionRegion.DimensionDragHandleEnd2) == DimensionRegion.DimensionDragHandleEnd2)
                    {
                        if (_draggingHandle)
                        {
                            setGridlineWithCommand(region);
                            _draggingHandle = false;
                            _end1PtSet = false;
                            _end2PtSet = false;
                        }
                    }

                    // Return opacity of neighbour dimensions to fully opaque (100%)
                    SetTierNeighbourDimensionsOpacity(1.0);

                    // Instruct tool that we have handled the event, and not to 
                    // perform normal behaviour on mouse up.
                    handled = true;
                    break;

                default:
                    base.ProcessDimensionRegionOnMouseUp(region, tool, ref handled);
                    break;

            }
        }

        #endregion

    }
}