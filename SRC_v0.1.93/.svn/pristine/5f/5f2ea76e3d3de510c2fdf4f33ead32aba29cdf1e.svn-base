using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Media;
using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.ViewModel;
using Resolv.Extensions.System;
using Resolv.WPF;

namespace ForeSite.Designer.Drawing
{
    public class Plane : DrawingElement
    {
        protected enum PointSequenceDirection : int
        {
            UNSPECIFIED = 0,
            Clockwise = 1,
            AntiClockwise = 2
        }

        private List<PathGeometry> _holes;


        protected Geometry _planeOutline;
        protected int _planeOutlinePointCount;
        
        // Used to store a cached copy of a final geometry, complete with holes
        protected PathGeometry _plane;

        private GeometryCollection _lines;
        private List<DrawingLineStyle> _linesStyles;

        // Stores a geometry that represents an area obscured by planes in front of this one
        protected PathGeometry _obscuredGeometry;

        protected Color _fillColor;

        protected bool _obscuresPlanesBeneath;
        protected int _depth;
        protected bool _addToDrawing;
        private Rect _planeOutlineBoundingBox;
        private bool _planeOutlineIsValid;

        #region Constructors

        public Plane(DrawingController controller, Point[] points, double depth, Color fillColor, bool obscuresPlanesBeneath)
            : this(controller, points, (int)depth, fillColor, obscuresPlanesBeneath)
        {
        }

        public Plane(DrawingController controller, Point[] points, int depth, Color fillColor, bool obscuresPlanesBeneath)
            : base()
        {
            DrawingController = controller;
            _planeOutline = CreateLineGeometryFromPoints(points, true, true, PointSequenceDirection.Clockwise, out _planeOutlineIsValid);
            _planeOutlinePointCount = points.Length;
            _depth = depth;
            _fillColor = fillColor;
            _obscuresPlanesBeneath = obscuresPlanesBeneath;

            Debug.Assert(_planeOutlineIsValid, "Plane has been generated with invalid outline!");
        }

        #endregion


        #region Public Members

        public int Depth
        {
            get { return _depth; }
            set { _depth = value; }
        }


        public Color FillColor
        {
            get { return _fillColor; }
            set { _fillColor = value; }
        }


        public Color? ShadedColorEffective
        {
            get
            {
                if (this.ShadedColor != null)
                {
                    //return this.ShadedColor.Value;

                    // TEST: Ensure no alpha
                    Color shadedColor = this.ShadedColor.Value;
                    return Color.FromRgb(shadedColor.R, shadedColor.G, shadedColor.B);
                }
                    

                if (this.ShadedIntensity != null)
                {
                    Pen basePen = this.DrawingController.DrawingStyles.GetPen(this.State, DrawingLineStyle.Outline);
                    SolidColorBrush basePenBrush = basePen.Brush as SolidColorBrush;

                    // TEST: Prevent transparency
                    //byte channelValue = (byte)(255 * this.ShadedIntensity.Value);

                    //return (basePenBrush == null)
                    //    ? Color.FromArgb(channelValue, 0, 0, 0)
                    //    : Color.FromArgb(channelValue, basePenBrush.Color.R, basePenBrush.Color.G, basePenBrush.Color.B);

                    Color color = (basePenBrush == null)
                        ? Color.FromArgb(255, 0, 0, 0)
                        : Color.FromArgb(255, basePenBrush.Color.R, basePenBrush.Color.G, basePenBrush.Color.B);

                    AlphaHlsColor colorHls = color.ToAplhaHls();
                    decimal colorLightness = 1 - (decimal)this.ShadedIntensity.Value;

                    colorHls.L = colorLightness;

                    return colorHls.ToAlphaRgb();
                }

                return null;
            }
        }

        /// <summary>
        /// Specifies a colour to use for a shaded representation. Null indicates no shading
        /// </summary>
        public Color? ShadedColor
        {
            get; 
            set;
        }

        /// <summary>
        /// A value between 0 and 1 representing the percentage of grey fill.
        /// </summary>
        public double? ShadedIntensity { get; set; }

        public bool ObscuresPlanesBeneath
        {
            get { return _obscuresPlanesBeneath; }
            set { _obscuresPlanesBeneath = value; }
        }

        public bool AddToDrawing
        {
            get { return _addToDrawing; }
            set { _addToDrawing = value; }
        }

        /// <summary>
        /// Adds a geometric "hole" in the plane
        /// </summary>
        /// <param name="points"></param>
        public void AddHole(Point[] points)
        {
            if ((points == null) || (points.Length < 1))
                return;

            // STEP 1: Adjust hole points if the hole is right on the edge of the plane
            var pointsWorking = ProcessHolePoints(points);

            // STEP 2: Create geometry for hole and add it to the Holes collection
            Holes.Add(CreatePathGeometryFromPoints(pointsWorking, true, true, true, PointSequenceDirection.AntiClockwise));

            // STEP 3: Invalidate cached data
            InvalidateGeometry();
        }



        private Point[] ProcessHolePoints(Point[] points)
        {
            // STEP 1: Validate arguments
            if ((points == null) || (points.Length < 1))
                throw new ArgumentNullException("points");

            // STEP 2: Establish width of outline
            Pen outlinePen = ((this.DrawingController != null) && (this.GetLineCount() > 0))
                ? this.DrawingController.DrawingStyles.GetPen(DrawingElementState.Active, this.GetLineStyle(0))
                : null;

            double lineThickness = (outlinePen != null) ? outlinePen.Thickness : 1.0;

            // STEP 3: Initialise working variables
            var result = new Point[points.Length];
            Rect bounds = this.PlaneOutlineBoundingBox;

            // STEP 4: Copy points to result array, adjusting any near the edge of bounds
            for (int i = 0; i < points.Length; i++)
            {
                double x = points[i].X;
                double y = points[i].Y;

                if (x.IsEQ(bounds.Left, lineThickness))
                    x = bounds.Left - lineThickness;
                else if (x.IsEQ(bounds.Right, lineThickness))
                    x = bounds.Right + lineThickness;

                if (y.IsEQ(bounds.Bottom, lineThickness))
                    y = bounds.Bottom + lineThickness;
                else if (y.IsEQ(bounds.Top, lineThickness))
                    y = bounds.Top - lineThickness;

                result[i] = new Point(x,y);
            }

            return result;
        }



        public int GetHoleCount()
        {
            return (_holes == null) ? 
                0 : 
                _holes.Count;
        }

        public PathGeometry GetHoleGeometry(int Index)
        {
            return Holes[Index];
        }

        protected List<PathGeometry> Holes
        {
            get { return _holes ?? (_holes = new List<PathGeometry>()); }
        }



        /// <summary>
        /// Adds a multi-segment line, based on the specified points.
        /// the figure).
        /// </summary>
        /// <param name="points">A collection of points that form the vertices of the multi-segment line</param>
        /// <param name="lineStyle">A lineStyle value, specifying the type of line to draw (e.g. solid, dashed, centreline etc)</param>
        /// <param name="closePath">Specifies whether to close the path. For example, if three points are given, a closed path will draw a triangle, whereas an open path would produce two lines</param>
        public void AddLine(Point[] points, DrawingLineStyle lineStyle, bool closePath = false)
        {
            // STEP 1: Turn points into geometry and ABORT if points are not all valid
            bool lineGeometryIsValid;
            var lineGeometry = CreateLineGeometryFromPoints(points, false, closePath, PointSequenceDirection.UNSPECIFIED, out lineGeometryIsValid);
            if (!lineGeometryIsValid)
                return;

            // STEP 2: Add geometry and line style entries
            Lines.Add(lineGeometry);
            LinesStyles.Add(lineStyle);
        }

        public int GetLineCount()
        {
            return (_lines == null) ? 
                0 : 
                _lines.Count;
        }

        public Geometry GetLineGeometry(int Index)
        {
            return Lines[Index];
        }
        public DrawingLineStyle GetLineStyle(int Index)
        {
            return LinesStyles[Index];
        }


        protected GeometryCollection Lines
        {
            get { return _lines ?? (_lines = new GeometryCollection()); }
        }
        protected List<DrawingLineStyle> LinesStyles
        {
            get { return _linesStyles ?? (_linesStyles = new List<DrawingLineStyle>()); }
        }


        public Rect PlaneOutlineBoundingBox
        {
            get
            {
                if (this._planeOutlineBoundingBox.Width == 0.0)
                    this._planeOutlineBoundingBox = (_planeOutline != null) ? _planeOutline.Bounds : Rect.Empty;

                return this._planeOutlineBoundingBox;
            }
        }

        public Geometry PlaneOutlineGeometry
        {
            get { return this._planeOutline; }
        }

        public bool PlaneOutlineIsValid
        {
            get { return _planeOutlineIsValid; }
        }

        /// <summary>
        /// Returns a WPF PathGeometry object that represents the shape of the plane and any holes within it.
        /// </summary>
        /// <returns>A PathGeometry object representing the plane and any holes within it</returns>
        public PathGeometry PlaneGeometry
        {
            get { return _plane ?? (_plane = GetPlaneGeometry(forClipping: false)); }
        }


        private PathGeometry GetPlaneGeometry(bool forClipping)
        {
            Pen outlinePen = ((this.DrawingController != null) && (this.GetLineCount() > 0))
                ? this.DrawingController.DrawingStyles.GetPen(DrawingElementState.Active, this.GetLineStyle(0))
                : null;

            double halfLineThickness = (outlinePen == null) ?
                0.0 :
                outlinePen.Thickness / 2.0;

            var result = new PathGeometry() { FillRule = FillRule.EvenOdd };

            //_plane = new PathGeometry() { FillRule = FillRule.Nonzero };
            result.AddGeometry(_planeOutline);
            
            if (forClipping && (halfLineThickness > 0.0))
                result = GetParallelGeometry(result, halfLineThickness);

            // Append Holes to the working Geometry if there are any. The even/odd fill 
            // rule ensures that any geometry within the bounds of the plane outline is 
            // treated as a hole.

            for (int idx = 0; idx < GetHoleCount(); idx++)
            {
                var hole = Holes[idx];

                if (forClipping && (halfLineThickness > 0.0))
                    hole = GetParallelGeometry(hole, halfLineThickness);

                //_plane.AddGeometry(hole);
                result = Geometry.Combine(result, hole, GeometryCombineMode.Exclude, null);
            }

            result.Freeze();

            return result;
        }


        /// <summary>
        /// Returns a geometry that is a combination of this plane and any planes forward of this plane
        /// </summary>
        public PathGeometry PlaneAndObscuredGeometry
        {
            get 
            {
                if (PlaneGeometry == null)
                    return null;

                if (ObscuredGeometry != null)
                {
                    // Combine (union) the outline of this plane and any planes forward of it to 
                    // generate a combined "shadow" or "z-buffer" geometry.
                    PathGeometry g = Geometry.Combine(ObscuredGeometry, PlaneGeometry, GeometryCombineMode.Union, null);
                    g.Freeze();

                    return g;
                }

                // There are no planes forward of this one. Simply return this plane's outline.
                return PlaneGeometry;
            }
        }

        /// <summary>
        /// Gets or Sets a geometry that represents an area that is obscured by planes in front of this plane
        /// </summary>
        public PathGeometry ObscuredGeometry
        {
            get { return _obscuredGeometry; }
            set {
                _obscuredGeometry = value;
            }
        }



        /// <summary>
        /// Draws this plane and any lines it contains
        /// </summary>
        /// <param name="drawingController"></param>
        public override void Draw(DrawingController drawingController)
        {
            // STEP 1: Abort if it is not possible to draw the plane
            if (!this.PlaneOutlineIsValid) 
                return;

            // STEP 2: Delegate to drawing controller for visual representation of this plane
            drawingController.DrawPlane(this);
        }

        #endregion


        #region Protected Members

        /// <summary>
        /// Sets the clipping geometry for this plane, based on the "obscured area" 
        /// geometry.
        /// </summary>
        internal void ApplyClippingGeometry(DrawingController drawingController)
        {
            // STEP 1: Create a bounding path slightly larger than the plane
            Pen outlinePen = (this.GetLineCount() > 0)
                ? drawingController.DrawingStyles.GetPen(DrawingElementState.Active, this.GetLineStyle(0))
                : null;

            double halfLineThickness = outlinePen == null ? 0.0 : outlinePen.Thickness / 2.0;

            // STEP 2: Create bounds large enough to contain the plane and half of the line used 
            //         to "outline" the plane. If plane is not outlined then we can use the plane 
            //         outline as the bound.
            Geometry bounds = null;
            var boundingBox = PlaneOutlineGeometry.Bounds;
            if (_planeOutlinePointCount <= 2 || (boundingBox.Height <= 2.0) || (boundingBox.Width < 2.0))
            {
                // "Plane" is likely a horizontal or vertical line, or it's so narrow as to be 
                // almost a 2d line. Any holes will be too small to see, and attempts to generate 
                // "parallel" geometry will likely yield undesirable results. Use a simple bounding 
                // box for clipping geometry.
                if (!boundingBox.IsEmpty)
                    boundingBox.Inflate(halfLineThickness * 2.0, halfLineThickness * 2.0);

                if (!boundingBox.IsEmpty)
                    bounds = new RectangleGeometry(boundingBox);
                        
            }
            else if (_planeOutlinePointCount > 2)
            {
                bounds = GetPlaneGeometry(forClipping: true);
            }
            


            // STEP 3: If there are planes in front of this plane, then we will subtract their 
            //         geometry from our bounds, to produce a mask that will hide some of this plane.
            if (ObscuredGeometry != null)
            {
                // Subtract the obscured region from the bounding box to 
                // create a mask for the plane

                var clipGeometry = (bounds != null) ?
                    Geometry.Combine(
                        bounds,
                        ObscuredGeometry,
                        GeometryCombineMode.Exclude,
                        null
                    )
                    : ObscuredGeometry.Clone();

                // DEBUG CODE:
                //if (this.LinkedComponent is WallSpan)
                //{
                //    // Do some debugging here
                //    Debug.Print("WallSpan Plane: " + clipGeometry.ToString());
                //}

                this.Clip = clipGeometry;
            }

            // STEP 4: If there are no planes in front of this plane then we will simply apply our 
            //         own bounds as clipping (ensuring no lines are drawn outside the plane)
            else if ((_planeOutlinePointCount > 2) && (this.GetHoleCount() > 0))
            {
                // Either this is a null plane, or there are no planes above it 
                // obscuring any part.
                this.Clip = bounds;
            }

            else
            {
                this.Clip = null;
            }
        }

        protected void InvalidateGeometry()
        {
            _plane = null;
        }


        #endregion

        protected static PathGeometry CreatePathGeometryFromPoints(Point[] points, bool isFilled, bool closePath, bool isStroked = true, PointSequenceDirection direction = PointSequenceDirection.UNSPECIFIED)
        {
            // STEP 1: Initialise result
            var geometry = new PathGeometry() { FillRule = FillRule.EvenOdd };

            // STEP 2: Ensure points run in a clockwise, or an anticlockwise direction (as specified, if specified)
            if ((direction != PointSequenceDirection.UNSPECIFIED) && (points != null) && points.Length > 2)
            {
                if (IsPointSequenceClockwise(points))
                {
                    if (direction == PointSequenceDirection.AntiClockwise)
                        Array.Reverse(points);
                }
                else
                {
                    if (direction == PointSequenceDirection.Clockwise)
                        Array.Reverse(points);
                }
            }

            // STEP 3: Fill result with line segments (if enough points are available)
            if ((points != null) && (points.Length > 1))
            {
                var fig = new PathFigure
                {
                    StartPoint = points[0], 
                    IsFilled = isFilled, 
                    IsClosed = closePath
                };

                for (int idx = 1; idx < points.Length; idx++)
                {
                    fig.Segments.Add(new LineSegment(points[idx], isStroked) { IsSmoothJoin = false });
                }

                geometry.Figures.Add(fig);
            }

            // STEP 4: Finalise result and RETURN initialised Geometry
            geometry.Freeze();
            return geometry;
        }



        protected static Geometry CreateLineGeometryFromPoints(Point[] points, bool isFilled, bool closePath, PointSequenceDirection direction, out bool isValid)
        {
            // STEP 1: Initialise result
            isValid = (points != null) && (points.Length > 1);
            var geometry = new StreamGeometry {FillRule = FillRule.EvenOdd};

            // STEP 2: Ensure points run in a clockwise, or an anticlockwise direction (as specified, if specified)
            if ((direction != PointSequenceDirection.UNSPECIFIED) && (points != null) && points.Length > 2)
            {
                if (IsPointSequenceClockwise(points))
                {
                    if (direction == PointSequenceDirection.AntiClockwise)
                        Array.Reverse(points);
                }
                else
                {
                    if (direction == PointSequenceDirection.Clockwise)
                        Array.Reverse(points);
                }
            }
            
            // STEP 3: Fill result with line segments (if enough points are available). Check each point for 
            //         validity as we go.
            if ((points != null) && (points.Length > 1))
            {
                using (StreamGeometryContext ctx = geometry.Open())
                {
                    ctx.BeginFigure(points[0], isFilled, closePath);

                    if (isValid && !IsPointValid(points[0])) 
                        isValid = false;

                    for (int idx = 1; idx < points.Length; idx++)
                    {
                        ctx.LineTo(points[idx], true, false);
                        if (isValid && !IsPointValid(points[idx]))
                            isValid = false;
                    }
                }
            }

            // STEP 4: Finalise result and RETURN initialised Geometry
            geometry.Freeze();
            return geometry;
        }

        protected static bool IsPointValid(Point point)
        {
            if (double.IsNaN(point.X)) return false;
            if (double.IsInfinity(point.X)) return false;

            if (double.IsNaN(point.Y)) return false;
            if (double.IsInfinity(point.Y)) return false;

            return true;
        }


        /// <summary>
        /// Taken from suggested mathemetical technique suggested in 
        /// accepted answer at http://stackoverflow.com/questions/1165647/how-to-determine-if-a-list-of-polygon-points-are-in-clockwise-order
        /// </summary>
        /// <param name="points"></param>
        private static bool IsPointSequenceClockwise(Point[] points)
        {
            // Here's a simple clockwise test that will work with non-convex polygons (it'll even work with a 
            // self-intersecting polygon like a figure-eight, telling you whether it's mostly clockwise).

            // Sum over the edges, (x2-x1)(y2+y1). If the result is positive the curve is clockwise, if 
            // it's negative the curve is counter-clockwise. (The result is twice the enclosed area, 
            // with a +/- convention.)

            // point[0] = (5,0)   edge[0]: (6-5)(4+0) =   4
            // point[1] = (6,4)   edge[1]: (4-6)(5+4) = -18
            // point[2] = (4,5)   edge[2]: (1-4)(5+5) = -30
            // point[3] = (1,5)   edge[3]: (1-1)(0+5) =   0
            // point[4] = (1,0)   edge[4]: (5-1)(0+0) =   0
            //                                          ---
            //                                          -44  counter-clockwise   

            // It's calculus applied to a simple case. The area under a line segment equals its average 
            // height (y2+y1)/2 times its horizontal length (x2-x1). Notice the sign convention in x. 
            // Try this with some triangles and you'll soon see how it works

            if (points == null)
                throw new ArgumentNullException("points");

            if (points.Length <= 2)
                throw new ArgumentException("Points collection must contain more than two points", "points");

            double area2x = 0.0;

            // Determine whether last point and first point are the same
            int max = IsPointSequenceClosed(points) ? points.Length - 1 : points.Length;

            // Iterate over "edges" (pairs of points), calculating 2 x area under each line segment 
            // with a signed (+/-) component.
            for (int i = 1; i <= max; i++)
            {
                Point pt1, pt2;
                if (i < points.Length)
                {
                    pt1 = points[i - 1];
                    pt2 = points[i];
                } 
                else
                {
                    // Wrap back to first point in un-closed point sequence (index max will be one past the last index)
                    pt1 = points[i - 1];
                    pt2 = points[0];
                }

                area2x += (pt2.Y + pt1.Y) * (pt2.X - pt1.X);
            }

            // Point sequence is clockwise if our double-area is positive
            return area2x > 0.0;
        }

        /// <summary>
        /// Returns TRUE if the sequence of points starts and ends at the same point
        /// </summary>
        /// <param name="points"></param>
        /// <returns></returns>
        private static bool IsPointSequenceClosed(Point[] points)
        {
            if (points == null)
                return false;

            if (points.Length < 1)
                return false;

            return (PointsEqual(points[0], points[points.Length - 1]));
        }


        //private static void EnsureClockwiseSequence(Point[] points)
        //{
        //    if (points == null || points.Length <= 2)
        //        return;

        //    int leftIdx = GetLeftmostPointIndex(points);
        //    double leftCoord = points[leftIdx].X;

        //    // STEP 1: Scan forwards to check next change in horizontal direction
        //        for (int idx = leftIdx + 1; idx < points.Length; idx++)
        //        {
        //            if (CoordinatesEqual(points[idx].X, leftCoord))
        //                continue;

        //            // Coordinate of this point and left point are different
        //                if (points[idx].X > leftCoord)
        //                    return;         // Sequence is "clockwise" as next point after 
        //        }
        //}


        //private static int GetLeftmostPointIndex(Point[] points)
        //{
        //    double left = double.MaxValue;
        //    int result = 0;

        //    for (int idx = 0; idx < points.Length; idx++)
        //    {
        //        if (points[idx].X < left)
        //        {
        //            result = idx;
        //        }
        //    }

        //    return result;
        //}


        private static PathGeometry GetParallelGeometry(PathGeometry source, double offset)
        {
            if (source == null)
                return null;

            var result = new PathGeometry();

            foreach (PathFigure figSrc in source.Figures)
            {
                var points = PathFigureToPoints(figSrc);

                // Get destination objects
                var figDst = new PathFigure();
                var polySegDst = new PolyLineSegment();
                figDst.IsClosed = figSrc.IsClosed;

                // Loop through points collection
                Point ptPrev = points[0];
                bool startPointSet = false;
                for (int index = 0; index < points.Count; index++)
                {
                    Point ptNew = GetParallelPoint(points, index, offset, figSrc.IsClosed);
                    if (double.IsNaN(ptNew.X) || double.IsNaN(ptNew.Y))
                        continue;

                    if (startPointSet)
                    {
                        polySegDst.Points.Add(ptNew);
                        continue;
                    }

                    figDst.StartPoint = ptNew;
                    startPointSet = true;
                }

                figDst.Segments.Add(polySegDst);
                result.Figures.Add(figDst);
            }

            return result;
        }

        private static Point GetParallelPoint(List<Point> points, int index, double offset, bool isClosed)
        {
            Point ptNew;

            //if (index != 0)
            //    ptBefore = points[index - 1];
            //else if (isClosed)
            //    ptBefore = points[points.Count - 1];

            int idxBefore = GetNextUniquePointIndex(points, index, -1, isClosed);
            if (idxBefore == -1)
                throw new Exception("Could not find unique previous point in path points");
            var ptBefore = points[idxBefore];

            var pt = points[index];

            int idxAfter = GetNextUniquePointIndex(points, index, 1, isClosed);
            if (idxAfter == -1)
                throw new Exception("Could not find unique next point in path points");
            var ptAfter = points[idxAfter];

            //if (index < points.Count - 1)
            //    ptAfter = points[index + 1];

            //else if (isClosed)
            //    ptAfter = points[0];

            Vector v1 = pt - ptBefore;
            v1.Normalize();
            Vector v1Rotated = new Vector(-v1.Y, v1.X);     // 90 degrees

            Vector v2 = ptAfter - pt;
            v2.Normalize();
            Vector v2Rotated = new Vector(-v2.Y, v2.X);      // 90 degrees

            if (index == 0 && !isClosed)
            {
                ptNew = pt + offset * v2Rotated;
            }

            else if (index == points.Count - 1 && !isClosed)
            {
                ptNew = pt + offset * v1Rotated;
            }

            else // if (i < points.Count - 1 || isClosed)
            {
                var line1 = new Line2D(pt, ptBefore);
                var line2 = new Line2D(pt, ptAfter);

                var line1Shifted = line1 + offset * v1Rotated;
                var line2Shifted = line2 + offset * v2Rotated;
                ptNew = line1Shifted * line2Shifted;    // Intersection
            }
            return ptNew;
        }


        private static int GetNextUniquePointIndex(List<Point> points, int index, int direction, bool wrap = true, int startIndex = -1)
        {
            if (direction != -1 && direction != 1)
                throw new ArgumentOutOfRangeException("direction");

            Point pt = points[index];
            if (startIndex == -1)
                startIndex = index + direction;

            for (int idx = startIndex; (direction > 0) ? idx < points.Count : idx >= 0; idx += direction)
            {
                if (points[idx] != points[index])
                    return idx;
            }

            if (!wrap)
                return -1;      // Could not find unique point in specified direction

            // Recurse once into a "closed" path
            return GetNextUniquePointIndex(points, index, direction, false, (direction > 0) ? 0 : points.Count - 1);
        }



        private static List<Point> PathFigureToPoints(PathFigure source)
        {
            if ((source == null) || (source.Segments.Count == 0))
                return new List<Point>();


            var points = new List<Point>(source.Segments.Count * 2);
            points.Add(source.StartPoint);

            foreach (PathSegment seg in source.Segments)
            {
                if (seg is LineSegment)
                {
                    points.Add((seg as LineSegment).Point);
                }
                else if (seg is PolyLineSegment)
                {
                    for (int i = 0; i < (seg as PolyLineSegment).Points.Count; i++)
                    {
                        if (!PointsEqual((seg as PolyLineSegment).Points[i], points[points.Count - 1]))
                            points.Add((seg as PolyLineSegment).Points[i]);                        
                    }
                }
            }

            if (source.IsClosed && PointsEqual(points[points.Count - 1], points[0]))
                points.RemoveAt(points.Count - 1);


            return points;
        }

        // Hack because point comparison in previous method wasn't working due
        //  to a difference of 1E-14.
        private static bool PointsEqual(Point pt1, Point pt2)
        {
            return (Math.Abs(pt1.X - pt2.X) < 1E-10 &&
                    Math.Abs(pt1.Y - pt2.Y) < 1E-10);

        }

        private static bool CoordinatesEqual(double coord1, double coord2)
        {
            return Math.Abs(coord1 - coord2) < 1E-10;
        }


    }

// Represents Line as Ax + By + C = 0.
    public struct Line2D
    {
        double a, b, c;

        public double A
        {
            get { return a; }
            set { a = value; }
        }

        public double B
        {
            get { return b; }
            set { b = value; }
        }

        public double C
        {
            get { return c; }
            set { c = value; }
        }

        public Line2D(double a, double b, double c)
        {
            this.a = this.b = this.c = 0;

            A = a;
            B = b;
            C = c;
        }

        public Line2D(Point pt1, Point pt2)
        {
            this.a = this.b = this.c = 0;

            A = pt1.Y - pt2.Y;
            B = pt2.X - pt1.X;
            C = pt1.X * pt2.Y - pt2.X * pt1.Y;
        }

        // Shifts line in direction of vector
        public static Line2D operator +(Line2D line, Vector vect)
        {
            return new Line2D(line.A, line.B,
                line.C - line.A * vect.X - line.B * vect.Y);
        }

        // Finds intersection of two lines
        public static Point operator *(Line2D line1, Line2D line2)
        {
            double den = line1.A * line2.B - line2.A * line1.B;

            return new Point((line1.B * line2.C - line2.B * line1.C) / den,
                (line2.A * line1.C - line1.A * line2.C) / den);
        }

        public override string ToString()
        {
            return String.Format("{0}x + {1}y + {2}", A, B, C);
        }
    }
}