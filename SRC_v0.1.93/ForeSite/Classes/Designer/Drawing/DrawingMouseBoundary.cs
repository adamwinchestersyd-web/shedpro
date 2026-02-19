using System;
using System.Collections.Generic;

using System.Windows;
using ForeSite.Designer.ViewModel;
using Resolv.Extensions.System;

namespace ForeSite.Designer.Drawing
{
    class DrawingMouseBoundary
    {
        private List<Rect> _boundaryRectangles;       
        private Rect _overallBoundaryRect; //This marks the left, right, top and bottom most boundary of all boundary rects combined.

        private const double C_TOLERANCE = 0.125;
        private const int ROUNDING_DIGITS = 2;


        public void AddBoundaryRect(Rect boundary)
        {
            //YingZ: To prevent floating point math rounding errors, which can raise havoc for
            //our compare and calculation, I pre-round the passed in Rect.
            double left = Math.Round(boundary.Left, ROUNDING_DIGITS);
            double right = Math.Round(boundary.Right, ROUNDING_DIGITS);
            double top = Math.Round(boundary.Top, ROUNDING_DIGITS);
            double bottom = Math.Round(boundary.Bottom, ROUNDING_DIGITS);
            Rect preRoundedRect = new Rect(new Point(left, top), new Point(right, bottom));

            if (_boundaryRectangles == null)
            {
                _boundaryRectangles = new List<Rect>();
                _overallBoundaryRect = preRoundedRect;
            }
            else
            {
                bool touching = false;
                foreach (Rect rect in _boundaryRectangles)
                {
                    if (_areRectanglesOverlapped(rect, preRoundedRect) == true)
                        throw new Exception("Multiple boundary rectangles must NOT intersect with each other.");

                    if (!touching)
                    {
                        if (Math.Round(rect.Left, ROUNDING_DIGITS) == Math.Round(preRoundedRect.Right, ROUNDING_DIGITS) || 
                            Math.Round(rect.Right, ROUNDING_DIGITS) == Math.Round(preRoundedRect.Left, ROUNDING_DIGITS) ||
                            Math.Round(rect.Top, ROUNDING_DIGITS) == Math.Round(preRoundedRect.Bottom, ROUNDING_DIGITS) ||
                            Math.Round(rect.Bottom, ROUNDING_DIGITS) == Math.Round(preRoundedRect.Top, ROUNDING_DIGITS))
                        {
                            touching = true;
                        }
                    }
                }
                if (!touching)
                    throw new Exception("The new boundary rectangle must touch at least oneside of an exsisting boundary.");

                _overallBoundaryRect.Union(preRoundedRect);
            }

            _boundaryRectangles.Add(preRoundedRect);
        }


        public Point GetBoundaryPointLeftFrom(Point point)
        {
            return GetBoundaryPointFrom(point, DrawingAxis.X, -1);
        }

        public Point GetBoundaryPointRightFrom(Point point)
        {
            return GetBoundaryPointFrom(point, DrawingAxis.X, 1);
        }

        public Point GetBoundaryPointUpFrom(Point point)
        {
            return GetBoundaryPointFrom(point, DrawingAxis.Y, -1);
        }

        public Point GetBoundaryPointDownFrom(Point point)
        {
            return GetBoundaryPointFrom(point, DrawingAxis.Y, 1);
        }

        /// <summary>
        /// Finds 
        /// </summary>
        /// <param name="point">Point to begin searching from. This point must be inside the 
        /// boundary. Points outside the boundary will cause an exception.</param>
        /// <param name="axis"></param>
        /// <param name="direction">Direction to move along the specified axis. A value less than zero 
        /// moves to smaller coordinates (i.e. left along X axis, or up along Y axis), while a value 
        /// greater than zero searches in the opposite direction.</param>
        /// <returns></returns>
        public Point GetBoundaryPointFrom(Point point, DrawingAxis axis, int direction)
        {
            // STEP 1: Ensure that specified point is inside the boundary
                if (!this.Contains(point))
                    throw new ArgumentOutOfRangeException("point");

            // STEP 2: Find boundary left from specified point (without crossing any "gaps")
                return _getBoundaryInDirectionFromPoint(axis, direction, point);
        }



        private Point _getBoundaryInDirectionFromPoint(DrawingAxis axis, int direction, Point startPoint, int recurseCount = 0)
        {
            // STEP 1: Validate Arguments
                if ((axis != DrawingAxis.X) && (axis != DrawingAxis.Y))
                    throw new ArgumentOutOfRangeException("axis");

                if (direction == 0)
                    throw new ArgumentOutOfRangeException("direction", "Direction must be greater than, or less than, zero.");

                if (recurseCount > 255)
                    throw new Exception("Recursed too many times");

            // STEP 2: All rectangle coordinates for boundaries are rounded before being stored (to work around 
            //         small imprecisions in double floating point numbers). Begin by rounding our input
                Point resultPoint = startPoint = new Point(
                    Math.Round(startPoint.X, ROUNDING_DIGITS),
                    Math.Round(startPoint.Y, ROUNDING_DIGITS)
                );

            // STEP 3: Get furthest coordinate in specified direction that can be reached via any rectangle 
            //         that the reference point falls within
                foreach (Rect rect in this._boundaryRectangles)
                {
                    // Ensure that the refernce coordinate is actually within the rectangle being inspected.
                    if (!rect.Contains(startPoint))
                        continue;

                    // If the reference coordinate is within the current rectangle, take the appropriate 
                    // rectangle edge for our result - provided that another rectangle which the reference 
                    // point also falls within - doesn't extend further!
                    if (axis == DrawingAxis.X)
                    {
                        resultPoint.X = (direction > 0) ? 
                            Math.Max(rect.Right, resultPoint.X) : 
                            Math.Min(rect.Left, resultPoint.X);
                    } else
                    {
                        resultPoint.Y = (direction > 0) ? 
                            Math.Max(rect.Bottom, resultPoint.Y) : 
                            Math.Min(rect.Top, resultPoint.Y);
                    }
                }

            // STEP 4: If a coordinate more left|right|up|down was found beyond our start point, then 
            //         recurse and attempt to find another, further, point. In this way a 
            //         chain of connected rectangles can be followed until a gap is encountered.
                if (!PointsAreWithinTolerance(startPoint, resultPoint))
                {
                    resultPoint = _getBoundaryInDirectionFromPoint(axis, direction, resultPoint, recurseCount + 1);
                }

            // RETURN: The left|right|upper|lower most coordinate reachable in an un-broken chain of 
            //         rectangles from the starting position.
                return resultPoint;

        }

        public static bool PointsAreWithinTolerance(Point point1, Point point2, double tolerance = 0.01)
        {
            if (Math.Abs(point1.X - point2.X) > tolerance)
                return false;

            if (Math.Abs(point1.Y - point2.Y) > tolerance)
                return false;

            return true;
        }


        /// <summary>
        /// Returns TRUE if the specified point is within the boundary area defined by this DrawingMouseBoundary
        /// </summary>
        /// <param name="point"></param>
        /// <returns></returns>
        public bool Contains(Point point)
        {
            // STEP 1: If boundary is not initialised then specified point is not contained
                if (_boundaryRectangles == null || _boundaryRectangles.Count <= 0)
                    return false;

            // STEP 2: Test whether the specified point fits within any of the boundary's 
            //         rectangles.
                foreach (Rect boundary in _boundaryRectangles)
                {
                    if (RectContains(boundary, point))
                        return true;
                }

            // RETURN: Not contained
                return false;
        }

        
        /// <summary>
        /// Returns TRUE if the specified rectangle contains the specified point, within a given 
        /// tolerance. This method works around rounding/loss of precision issues in double 
        /// floating point numbers.
        /// </summary>
        /// <param name="rect"></param>
        /// <param name="point"></param>
        /// <param name="tolerance"></param>
        /// <param name="toleranceMode">
        /// Specify "inclusive" to make the tolerance act in favour of including points near the 
        /// boundary of the rectangle, or exclusive to act in favour of excluding those points 
        /// (and thereby returning false)
        /// </param>
        /// <returns></returns>
        public static bool RectContains(Rect rect, Point point, double tolerance = C_TOLERANCE, ToleranceMode toleranceMode = ToleranceMode.Inclusive)
        {
            if (rect.Width <= 0 || rect.Height <= 0 || rect.IsEmpty)
                return false;

            return 
                point.X.IsBetween(rect.Left, rect.Right, tolerance, toleranceMode) && 
                point.Y.IsBetween(rect.Top, rect.Bottom, tolerance, toleranceMode);
        }

        /// <summary>
        /// Gets a rectangle that encloses the entire mouse boundary - even if it is an irregular shape
        /// </summary>
        public Rect BoundingBox
        {
            get
            {
                // STEP 1: If there is only a single rectange we can save 
                //         some time by returning it
                    if (_boundaryRectangles.Count ==1)
                        return _boundaryRectangles[0];      // Rect is a struct, so safe to return in this way

                // STEP 2: If there are multiple rectangles in the boundary, calculate a bounding box 
                //         that encompasses them all.
                    double x1 = double.MaxValue;
                    double y1 = double.MaxValue;
                    double x2 = double.MinValue;
                    double y2 = double.MaxValue;

                    foreach (Rect rect in _boundaryRectangles)
                    {
                        x1 = Math.Min(x1, rect.Left);
                        y1 = Math.Min(y1, rect.Top);

                        x2 = Math.Max(x2, rect.Right);
                        y2 = Math.Max(y2, rect.Bottom);
                    }

                    return new Rect(x1, y1, (x2 - x1), (y2 - y1));
            }
        }


        /// <summary>
        /// Returns a "sanitised" version of the specified point, which is inside the boundary. 
        /// <para>If the specified point is outside the boundary then the closest point inside the 
        /// boundary will be returned. If the point specified is inside the boundary then no adjustment 
        /// will be made.</para>
        /// </summary>
        /// <param name="point">A point to test. Usually this is the current mouse location.</param>
        /// <returns></returns>
        public Point GetContainedPoint(Point point)
        {
            // STEP 1: Coordinates stored in boundary rectangles have all been rounded to a 
            //         sensible level of precision in order to remove tiny floating point 
            //         errors. Begin by treating our input to the same transformation.
                var resultPoint = point = new Point(
                    Math.Round(point.X, ROUNDING_DIGITS),
                    Math.Round(point.Y, ROUNDING_DIGITS)
                );

            // STEP 2: If the point is within the boundary then no further 
            //         adjustment is necessary
                if (this.Contains(point))
                    return resultPoint;

            // STEP 3: Determine the closest "inside" point to the (outside) point specified. 
            //         Do this by casting "rays" from the original point to each corner of the rectangles, and also 
            //         directly along the x and y axis (sides)
                Vector refVect = new Vector(double.MaxValue, double.MaxValue);
                foreach (Rect rect in _boundaryRectangles)
                {
                    //First the corners
                        _getBoundaryLimitedPoint_ShortestDistance(point, rect.TopLeft, ref refVect, ref resultPoint);
                        _getBoundaryLimitedPoint_ShortestDistance(point, rect.TopRight, ref refVect, ref resultPoint);
                        _getBoundaryLimitedPoint_ShortestDistance(point, rect.BottomLeft, ref refVect, ref resultPoint);
                        _getBoundaryLimitedPoint_ShortestDistance(point, rect.BottomRight, ref refVect, ref resultPoint);

                    //Then the sides ...

                        //Top and Bottom ...
                        if (rect.Left <= point.X && rect.Right >= point.X)
                        {
                            Point topPt = new Point(point.X, rect.Top);
                            _getBoundaryLimitedPoint_ShortestDistance(point, topPt, ref refVect, ref resultPoint);
                        
                            Point bottomPt = new Point(point.X, rect.Bottom);
                            _getBoundaryLimitedPoint_ShortestDistance(point, bottomPt, ref refVect, ref resultPoint);
                        }

                        //Left and Right ...
                        if (rect.Top <= point.Y && rect.Bottom >= point.Y)
                        {
                            Point leftPt = new Point(rect.Left, point.Y);
                            _getBoundaryLimitedPoint_ShortestDistance(point, leftPt, ref refVect, ref resultPoint);
                        
                            Point rightPt = new Point(rect.Right, point.Y);
                            _getBoundaryLimitedPoint_ShortestDistance(point, rightPt, ref refVect, ref resultPoint);
                        }
                }

            // RETURN: The point (inside the boundary) which is closest to the 
            //         external point specified.
            return resultPoint;
        }


        private static void _getBoundaryLimitedPoint_ShortestDistance(Point point, Point targetPoint, ref Vector refVector, ref Point limitedPoint)
        {
            double xOffset = targetPoint.X - point.X;
            double yOffset = targetPoint.Y - point.Y;

            Vector vect = new Vector(xOffset, yOffset);
            if (vect.Length < refVector.Length)
            {
                refVector = vect;
                limitedPoint = targetPoint;
            }
        }


        /// <summary>
        /// Tests whether two rectangles are overlapped. Rectangles that "touch" (have sides at exactly the 
        /// same coordinate) are not considered overlapped (unlike Rect.IntersectsWith).
        /// </summary>
        /// <param name="rectA"></param>
        /// <param name="rectB"></param>
        /// <returns></returns>
        private static bool _areRectanglesOverlapped(Rect rectA, Rect rectB)
        {
            //Y.Zhang: I have to write this rect intersect method because the Rect.IntersectsWith 
            //         method counts 2 rectangles that touches with each other (ie, 2 sides share 
            //         the same co-ord) as intersected, which we DON'T want!
            if (Math.Round(rectA.Right, ROUNDING_DIGITS) <= Math.Round(rectB.Left, ROUNDING_DIGITS))
                return false;

            if (Math.Round(rectA.Left, ROUNDING_DIGITS) >= Math.Round(rectB.Right, ROUNDING_DIGITS))
                return false;

            if (Math.Round(rectA.Bottom, ROUNDING_DIGITS) <= Math.Round(rectB.Top, ROUNDING_DIGITS))
                return false;

            if (Math.Round(rectA.Top, ROUNDING_DIGITS) >= Math.Round(rectB.Bottom, ROUNDING_DIGITS))
                return false;

            return true;
        }
    }
}
