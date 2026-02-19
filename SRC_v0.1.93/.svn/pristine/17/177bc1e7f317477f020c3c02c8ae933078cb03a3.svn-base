using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ForeSite.Designer.ViewModel;

namespace ForeSite.Designer.BuildingModel
{
    /// <summary>
    /// Represents the top or bottom edge of a single wall section
    /// </summary>
    public struct WallSectionLine
    {
        private const double C_TOLERANCE_PARALLEL_GRADIENT = 0.001;

        public WallSectionLine(double h1, double y1, double h2, double y2, Component component) 
            : this(new WallSectionPoint(h1, y1, false), new WallSectionPoint(h2, y2, false), component )
        {
        }

        public WallSectionLine(WallSectionPoint end1, WallSectionPoint end2, Component component)
            : this()
        {
            // STEP 1: Validate arguments
            if (Math.Abs(end1.H - end2.H) < ModelPoint.Precision)
                throw new ArgumentException("end2", "WallSectionLines may not be vertical! End1 and End2 must be separated by some distance");

            // STEP 2: Store line ends in ascending order
            if (end1.H < end2.H)
            {
                this.End1 = end1;
                this.End2 = end2;
            }
            else
            {
                this.End2 = end1;
                this.End1 = end2;
            }

            // STEP 3: Store optional component reference
            this.Component = component;
        }


        /// <summary>
        /// Component that "owns" the wall section to the "left" of this point. This will be carried 
        /// through to the resulting model plane(s) and affect which component is highlighted/selected 
        /// when a user mouses-over/clicks the plane.
        /// </summary>
        public Component Component { get; set; }


        public WallSectionPoint End1 { get; private set; }

        public WallSectionPoint End2 { get; private set; }


        /// <summary>
        /// Returns TRUE if the specified line overlaps this line on the horizontal axis. Lines that 
        /// "touch" on the H axis are not considered overlapped.
        /// </summary>
        /// <param name="line"></param>
        /// <returns></returns>
        public bool IsOverlappedHWith(WallSectionLine line, double tolerance = ModelPoint.C_PRECISION)
        {
            return (
                (this.End1.H < (line.End2.H - (tolerance / 2))) &&
                (this.End2.H > (line.End1.H + (tolerance / 2)))
            );
        }

        /// <summary>
        /// Returns TRUE if the specified line overlaps this line on the Y axis. Lines that "touch" 
        /// on the Y axis are not considered overlapped.
        /// </summary>
        /// <param name="line"></param>
        /// <returns></returns>
        public bool IsOverlappedYWith(WallSectionLine line, double tolerance = ModelPoint.C_PRECISION)
        {
            return (
                (this.YMin < (line.YMax - (tolerance / 2))) &&
                (this.YMax > (line.YMin + (tolerance / 2)))
            );
        }

        /// <summary>
        /// Returns TRUE if the specified 
        /// </summary>
        /// <param name="h"></param>
        /// <param name="tolerance"></param>
        /// <returns></returns>
        public bool ContainsHCoordinate(double h, double tolerance = ModelPoint.C_PRECISION)
        {
            return (h >= (this.End1.H - (tolerance / 2))) &&
                   (h <= (this.End2.H + (tolerance / 2)));
        }


        public double YMin
        {
            get { return Math.Min(this.End1.Y, this.End2.Y); }
        }

        public double YMax
        {
            get { return Math.Max(this.End1.Y, this.End2.Y); }
        }


        /// <summary>
        /// Gets the Y coordinate ("height") at the specified axis coordinate
        /// </summary>
        /// <param name="h"></param>
        /// <param name="baseCoordinate"></param>
        /// <param name="tolerance"></param>
        /// <returns></returns>
        public double GetYAt(double h, double baseCoordinate = double.NaN, double tolerance = ModelPoint.C_PRECISION)
        {
            // STEP 1: Determine whether the specified coordinate is within the bounds
            if (!this.ContainsHCoordinate(h, tolerance))
                return baseCoordinate;      // Coordinate out of bounds. Return specified "base" height.

            // RETURN: Height at the specified coordinate
            return this.End1.Y + ((h - this.End1.H) * this.Gradient);
        }


        public bool IsBreakAt(double h, double tolerance = ModelPoint.C_PRECISION)
        {
            WallSectionPoint? end = GetEndAt(h, tolerance);

            return (end != null) && end.Value.IsBreak;
        }

        public WallSectionPoint GetEnd(int index)
        {
            switch (index)
            {
                case 0:
                    return this.End1;
                case 1:
                    return this.End2;
                default:
                    throw new ArgumentOutOfRangeException("index");
            }

        }

        public WallSectionPoint? GetEndAt(double h, double tolerance = ModelPoint.C_PRECISION)
        {
            int iEnd = GetEndNumberAt(h, tolerance);
            return iEnd == -1 ? (WallSectionPoint?)null : GetEnd(iEnd);
        }

        public int GetEndNumberAt(double h, double tolerance = ModelPoint.C_PRECISION)
        {
            // Test for End 1
            if (Math.Abs(this.End1.H - h) < tolerance)
                return 0;

            // Test for End 2
            if (Math.Abs(this.End2.H - h) < tolerance)
                return 1;

            // We are not at an end
            return -1;
        }

        public bool IsAtEnd1(double h, double tolerance = ModelPoint.C_PRECISION)
        {
            return (this.GetEndNumberAt(h, tolerance) == 0);
        }

        public bool IsAtEnd2(double h, double tolerance = ModelPoint.C_PRECISION)
        {
            return (this.GetEndNumberAt(h, tolerance) == 1);
        }


        public double DeltaY
        {
            get { return this.End2.Y - this.End1.Y; }
        }

        public double DeltaH
        {
            get { return this.End2.H - this.End1.H; }
        }

        public double Gradient
        {
            get { return Math.Round(this.DeltaY, 6) / Math.Round(this.DeltaH, 6); }
        }



        /// <summary>
        /// Returns TRUE if this line is an extension (inline) of the specified line (and vice-versa). 
        /// This requires that the two lines are parallel, in alignment and overlap / abutted.
        /// </summary>
        /// <param name="line"></param>
        /// <returns></returns>
        public bool IsInlineWith(WallSectionLine line, double tolerance = ModelPoint.C_PRECISION)
        {
            if (!this.IsParallelWith(line))
                return false;

            // Determine at which point each line passes through 0 on the H axis
            var thisY0 = (this.End1.Y - this.End1.H * this.Gradient);
            var lineY0 = (line.End1.Y - line.End1.H * line.Gradient);

            // If the lines pass through different points on the Y axis at H=0 then they are not inline!
            if (Math.Abs(lineY0 - thisY0) > tolerance)
                return false;

            // Finally, check that the lines abut, or overlap on the H axis
            if (
                !this.IsOverlappedHWith(line, tolerance) &&
                Math.Abs(this.End1.H - line.End2.H) > tolerance &&
                Math.Abs(this.End2.H - line.End1.H) > tolerance
                )
                return false;


            // If all tests were passed, then the lines are "inline"
            return true;
        }


        public bool IsParallelWith(WallSectionLine line)
        {
            return Math.Abs(this.Gradient - line.Gradient) < C_TOLERANCE_PARALLEL_GRADIENT;
        }


        /// <summary>
        /// Returns the point at which this line intersects with another line. Point returned 
        /// will have double.NaN values for H and Y if the lines do not intersect.
        /// </summary>
        /// <param name="line"></param>
        /// <returns></returns>
        public WallSectionPoint GetIntersectionPoint(WallSectionLine line)
        {
            // NOTE: Ready to use algorythm discussed at: http://stackoverflow.com/questions/4543506/algorithm-for-intersection-of-2-lines
            // Background information discussed at: http://community.topcoder.com/tc?module=Static&d1=tutorials&d2=geometry2
            // Further example: http://stackoverflow.com/questions/4543506/algorithm-for-intersection-of-2-lines

            // STEP 1: Determine whether the lines intersect
                // Turn coordinate pairs into a line equation in the form Ax + By = C
                double a1 = this.DeltaY;
                double b1 = -this.DeltaH;
                double c1 = (a1 * this.End1.H) + (b1 * this.End1.Y);

                double a2 = line.DeltaY;
                double b2 = -line.DeltaH;
                double c2 = (a2 * line.End1.H) + (b2 * line.End1.Y);

            // STEP 2: Determine difference in gradients
                double det = a1 * b2 - a2 * b1;
                if (Math.Abs(det) < C_TOLERANCE_PARALLEL_GRADIENT)
                {
                    // Lines are parallel - they do not intersect
                    return new WallSectionPoint(double.NaN, double.NaN, false);
                }

            // STEP 3: Determine point at which lines (if extended) would intersect
                var result = new WallSectionPoint(
                    (b2 * c1 - b1 * c2) / det,
                    (a1 * c2 - a2 * c1) / det,
                    false
                );

            // STEP 4: Check to see whether the point falls within the line's actual bounds
                if (!this.ContainsHCoordinate(result.H, ModelPoint.C_PRECISION) || !line.ContainsHCoordinate(result.H, ModelPoint.C_PRECISION))
                    return new WallSectionPoint(double.NaN, double.NaN, false);

            // RETURN: Point of intersection
            return result;
        }


        public override string ToString()
        {
            StringBuilder sb = new StringBuilder("{WallSectionLine:");
            sb.Append(String.Format(" h{0},y{1} ", this.End1.H, this.End1.Y));
            sb.Append("...");
            sb.Append(String.Format(" h{0},y{1} ", this.End2.H, this.End2.Y));
            sb.Append("}");

            return sb.ToString();
        }



        public static double GetYMax(IList<WallSectionLine> lines)
        {
            if (lines == null)
                throw new ArgumentNullException("lines");

            double result = double.MinValue;
            for (int i = 0; i < lines.Count; i++)
            {
                var line = lines[i];
                result = Math.Max(line.End1.Y, result);
                result = Math.Max(line.End2.Y, result);
            }

            return result;
        }

        public static double GetYMin(IList<WallSectionLine> lines)
        {
            if (lines == null)
                throw new ArgumentNullException("lines");

            double result = double.MaxValue;
            for (int i = 0; i < lines.Count; i++)
            {
                var line = lines[i];
                result = Math.Min(line.End1.Y, result);
                result = Math.Min(line.End2.Y, result);
            }

            return result;
        }


    }
}
