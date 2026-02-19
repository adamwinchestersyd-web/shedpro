using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using ForeSite.Designer.ViewModel;
using Resolv.CMF.Entities;
using Resolv.Extensions.System;

namespace ForeSite.Designer.BuildingModel
{
    /// <summary>
    /// A wall section represents a quadrilateral (trapezoid) section of wall. The 
    /// "left" and "right" edges must be vertical, but the top and bottom edges 
    /// may slope. A wall span is made up of any number of wall sections, which 
    /// - when combined - may form complex shapes.
    /// </summary>
    public class WallSection : IComparable<WallSection>
    {
        #region Constructors

        public WallSection(WallSection source) 
            : this(source.Axis, source.End1AxisCoordinate, source.End1LowerYCoordinate, source.End1UpperYCoordinate, source.End2AxisCoordinate, source.End2LowerYCoordinate, source.End2UpperYCoordinate)
        {
            this.End1Break = source.End1Break;
            this.End2Break = source.End2Break;

            this.SheetingFinish = source.SheetingFinish;
            this.SheetingProfile = source.SheetingProfile;

            this.Component = source.Component;
        }

        public WallSection(ModelAxis axis, /*double? planeCoordinate,*/ double end1AxisCoordinate, double end1LowerYCoordinate, double end1UpperYCoordinate, double end2AxisCoordinate, double end2LowerYCoordinate, double end2UpperYCoordinate)
        {
            this.Axis = axis;
            /*this.PlaneCoordinate = planeCoordinate;*/

            if (end2AxisCoordinate < end1AxisCoordinate)
                throw new ArgumentException("Wall section end 2 axis coordinate must be higher than end 1");

            this.End1AxisCoordinate = end1AxisCoordinate;
            this.End1LowerYCoordinate = end1LowerYCoordinate;
            this.End1UpperYCoordinate = end1UpperYCoordinate;

            this.End2AxisCoordinate = end2AxisCoordinate;
            this.End2LowerYCoordinate = end2LowerYCoordinate;
            this.End2UpperYCoordinate = end2UpperYCoordinate;

            //Set default value
            this.End1Break = false;
            this.End2Break = false;
        }

        #endregion

        #region Field and Constant Declarations
        #endregion


        #region Public Properties

        public ModelAxis Axis { get; set; }

        /// <summary>
        /// Gets/Sets the coordinate along the axis at 90 degrees to this wall section's "Axis" (e.g. if 
        /// the Axis is X then this is the Z coordinate).
        /// </summary>
        /*public double? PlaneCoordinate { get; set; }*/

        public double End1AxisCoordinate { get; protected set; }
        public double End1LowerYCoordinate { get; protected set; }
        public double End1UpperYCoordinate { get; protected set; }

        public double End2AxisCoordinate { get; protected set; }
        public double End2LowerYCoordinate { get; protected set; }
        public double End2UpperYCoordinate { get; protected set; }

        public bool End1Break { get; set; }
        public bool End2Break { get; set; }

        public Entity SheetingFinish { get; set; }
        public Entity SheetingProfile { get; set; }

        public Component Component { get; set; }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="direction">Top or Bottom, according to which profile line is desired</param>
        /// <returns></returns>
        public WallSectionLine GetLine(ModelAxisDirection direction)
        {
            if (direction == ModelAxisDirection.Top)
                return this.TopLine;
            
            if (direction == ModelAxisDirection.Bottom)
                return this.BottomLine;

            throw new ArgumentOutOfRangeException("direction");
        }

        public WallSectionLine TopLine
        {
            get
            {
                return new WallSectionLine(
                    new WallSectionPoint(this.End1AxisCoordinate, this.End1UpperYCoordinate, this.End1Break), 
                    new WallSectionPoint(this.End2AxisCoordinate, this.End2UpperYCoordinate, this.End2Break),
                    this.Component
                );
            }
        }

        public WallSectionLine BottomLine
        {
            get
            {
                return new WallSectionLine(
                    new WallSectionPoint(this.End1AxisCoordinate, this.End1LowerYCoordinate, this.End1Break),
                    new WallSectionPoint(this.End2AxisCoordinate, this.End2LowerYCoordinate, this.End2Break),
                    this.Component
                );
            }
        }

        #endregion


        public double Width
        {
            get { return this.End2AxisCoordinate - this.End1AxisCoordinate; }
        }


        public bool ContainsH(double h, ToleranceMode toleranceMode = ToleranceMode.Inclusive)
        {
            return h.IsBetweenModelDimension(this.End1AxisCoordinate, this.End2AxisCoordinate, toleranceMode);
        }

   
        public ModelSpan GetYSpanAt(double h, double bottomOffset = 0.0, double topOffset = 0.0)
        {
            // STEP 1: Ensure the H coordinate is within the section bounds 
            //         (within tolerances)
                if (!this.ContainsH(h, ToleranceMode.Inclusive))
                    return new ModelSpan(ModelAxis.Y);  // RETURN: Empty result

            // STEP 2: Smooth out small double floating point rounding errors by setting 
            //         h value to end coordinate if it is "tolerably" outside of the wall's 
            //         bounds. (the conditions below will only be true if h is not grossly 
            //         outside of our range, since Step 1 eliminates those)
                if (h < this.End1AxisCoordinate)
                    h = this.End1AxisCoordinate;

                if (h > this.End2AxisCoordinate)
                    h = this.End2AxisCoordinate;

            // STEP 3: Calculate horizontal offset and width
                var hOffset = h - this.End1AxisCoordinate;
                var width = this.Width;

            // STEP 4: Calculate Y coordinates at specified location using gradient and 
            //         distance along horizontal axis from first end 
                double topY = this.End1UpperYCoordinate + topOffset + ((this.End2UpperYCoordinate - this.End1UpperYCoordinate) / width * hOffset);
                double bottomY = this.End1LowerYCoordinate + bottomOffset + ((this.End2LowerYCoordinate - this.End1LowerYCoordinate) / width * hOffset);

            // RETURN: ModelYSpan "vertical cross section" at the specified H position    
            return new ModelSpan(ModelAxis.Y, bottomY, topY);
        }

        /// <summary>
        /// Returns the intersection of this wall section and the specified rectangle (where the rectangle's X 
        /// axis is interpreted as the H axis of the wall section)
        /// </summary>
        /// <param name="constraint"></param>
        /// <param name="topProfileOffset"></param>
        /// <returns></returns>
        public IList<WallSection> Intersect(ModelVerticalRect constraint, double topProfileOffset)
        {
            //Return null if the current section lies completely outside the constraint rect
                if (constraint.HMin.IsGTEModelDimension(this.End2AxisCoordinate) || constraint.HMax.IsLTEModelDimension(this.End1AxisCoordinate))
                    return null;

            //STEP 1: Determine end1 coordinate
                double resultHMin = constraint.HMin.IsGTModelDimension(this.End1AxisCoordinate) 
                    ? constraint.HMin 
                    : this.End1AxisCoordinate;
            
            //STEP 2: Determine end2 coordinate
                double resultHMax = constraint.HMax.IsLTModelDimension(this.End2AxisCoordinate) 
                    ? constraint.HMax 
                    : this.End2AxisCoordinate;

            //STEP 3: Determine lower coordinate
                //We presume the bottom of the wallsection is parallel to the ground - ie, End1LowerYCoordinate should
                //equal End2LowerYCoordinate, if this proves to be inadquet for building layout in the future, a 
                //similar logic to the 'top' side, by using trignormitry can be applied.
                if (!this.End1LowerYCoordinate.IsEqualToModelDimension(this.End2LowerYCoordinate))
                    throw new Exception("Wallsection buttom not parallel not group - implement new logic");

                //Return null if the current section lies completely outside the constraint rect
                if (this.End1LowerYCoordinate.IsGTModelDimension(constraint.YMax))
                    return null;

                double resultBottomCoord = (constraint.YMin.IsGTModelDimension(this.End1LowerYCoordinate))
                    ? constraint.YMin 
                    : this.End1LowerYCoordinate;

            //STEP 4: determnine upper coordinates
                //4a: Find the actual upper coord at end1 and end2 axis coord (because we might have "shrank" the 
                //    section in step 1 and 2)
                    ModelSpan end1YSpan = this.GetYSpanAt(resultHMin, 0.0, -topProfileOffset);
                    ModelSpan end2YSpan = this.GetYSpanAt(resultHMax, 0.0, -topProfileOffset);

                //4b: Apply the top profile offset
                    if ((end1YSpan.Max < this.End1LowerYCoordinate) || (end2YSpan.Max < this.End2LowerYCoordinate))
                    {
                        throw new ArgumentOutOfRangeException("topProfileOffset");
                    }
                        
                //4c: Return null if the current section lies completely outside the constraint rect
                    if (end1YSpan.Max.IsLTEModelDimension(constraint.YMin) && end2YSpan.Max.IsLTEModelDimension(constraint.YMin))
                    {
                        return null;
                    }
                        


            // STEP 5: Determine whether sloping top crosses either top or bottom edge of constraint rectangle
                    bool topEdgeIntersectsConstraintTop  = (
                        (end1YSpan.Max.IsGTModelDimension(constraint.YMax) && end2YSpan.Max.IsLTModelDimension(constraint.YMax))
                        || (end2YSpan.Max.IsGTModelDimension(constraint.YMax) && end1YSpan.Max.IsLTModelDimension(constraint.YMax))
                        );
                    bool topEdgeIntersectsConstraintBottom = (
                        (end1YSpan.Max.IsGTModelDimension(constraint.YMin) && end2YSpan.Max.IsLTModelDimension(constraint.YMin))
                        || (end2YSpan.Max.IsGTModelDimension(constraint.YMin) && end1YSpan.Max.IsLTModelDimension(constraint.YMin))
                        );


            // STEP 6: BUILD return wallsections

                if (topEdgeIntersectsConstraintTop || topEdgeIntersectsConstraintBottom)
                {
                    // The sloped top-line intersects one (top or bottom) edge of the constraint rectangle
                    double bottomSplitH = double.NaN;
                    double topSplitH = double.NaN;

                    var topLine = new WallSectionLine(resultHMin, end1YSpan.Max, resultHMax, end2YSpan.Max, this.Component);
                    if (topEdgeIntersectsConstraintTop)
                    {
                        var constraintTopLine = new WallSectionLine(resultHMin, constraint.YMax, resultHMax, constraint.YMax, this.Component);
                        topSplitH = constraintTopLine.GetIntersectionPoint(topLine).H;
                    }
                    if (topEdgeIntersectsConstraintBottom)
                    {
                        var constraintBottomLine = new WallSectionLine(resultHMin, constraint.YMin, resultHMax, constraint.YMin, this.Component);
                        bottomSplitH = constraintBottomLine.GetIntersectionPoint(topLine).H;
                    }

                    // Determine slope direction (upwards left to right, or downwards left to right)
                    double slopeDelta = end2YSpan.Max - end1YSpan.Max;

                    // Determine number of segments. We will only have two segments if the top line 
                    // crosses the top of the constraint rectangle as this will result in a sloped 
                    // segment followed by a flat, or vice-versa). When the top line crosses the 
                    // bottom of the constraint rectangle, a triangle is formed.
                    int segmentCount = (!double.IsNaN(topSplitH) && !topSplitH.IsEqualToModelDimension(resultHMin) && !topSplitH.IsEqualToModelDimension(resultHMax)) ? 2 : 1;

                    WallSectionPoint[] topPoints = new WallSectionPoint[segmentCount + 1];
                    
                    // Build top Left Point
                    int pointIdx = 0;
                    if ((slopeDelta > 0) && topEdgeIntersectsConstraintBottom)
                    {
                        // We have a top line starting below the constraint rect and crossing its bottom edge 
                        // between the HMin/HMax (we begin with a triangular wall section)
                        topPoints[pointIdx] = new WallSectionPoint(bottomSplitH, constraint.YMin, false);
                    } else
                    {
                        topPoints[pointIdx] = new WallSectionPoint(resultHMin, Math.Min(constraint.YMax, Math.Max(constraint.YMin, end1YSpan.Max)), false);
                    }
                    pointIdx++;

                    // Build Middle Point if we have a stepped intersection
                    if (topEdgeIntersectsConstraintTop)
                    {
                        topPoints[pointIdx] = new WallSectionPoint(topSplitH, constraint.YMax, false);
                        pointIdx++;
                    }

                    // Build bottom Right point
                    if ((slopeDelta < 0) && topEdgeIntersectsConstraintBottom)
                    {
                        // We have a top line starting above the constraint rect and crossing its bottom edge 
                        // between the HMin/HMax (we end with a triangular wall section)
                        topPoints[pointIdx] = new WallSectionPoint(bottomSplitH, constraint.YMin, false);
                    }
                    else
                    {
                        topPoints[pointIdx] = new WallSectionPoint(resultHMax, Math.Min(constraint.YMax, Math.Max(constraint.YMin, end2YSpan.Max)), false);
                    }


                    var result = new WallSection[segmentCount];
                    for (int i = 0; i < segmentCount; i++)
                    {
                        result[i] = new WallSection(this.Axis,
                                                    topPoints[i].H,
                                                    resultBottomCoord,
                                                    topPoints[i].Y,

                                                    topPoints[i + 1].H,
                                                    resultBottomCoord,
                                                    topPoints[i + 1].Y
                        );
                    }
                    return result;

                }
                else
                {
                    // The sloped top-line does not intersect either (top or bottom) edge of the constraint rectangle
                    return new WallSection[]
                           {
                               new WallSection(this.Axis,
                                               resultHMin,
                                               resultBottomCoord,
                                               Math.Min(end1YSpan.Max, constraint.YMax),

                                               resultHMax,
                                               resultBottomCoord,
                                               Math.Min(end2YSpan.Max, constraint.YMax)
                                               )
                           };
                }
        }

        public double YMin { get { return Math.Min(End1LowerYCoordinate, End2LowerYCoordinate); } }

        public double YMax { get { return Math.Max(End1UpperYCoordinate, End2UpperYCoordinate); } }


        /// <summary>
        /// Compares the current object with another object of the same type.
        /// </summary>
        /// <returns>
        /// A value that indicates the relative order of the objects being compared. The return value has the following meanings: Value Meaning Less than zero This object is less than the <paramref name="other"/> parameter.Zero This object is equal to <paramref name="other"/>. Greater than zero This object is greater than <paramref name="other"/>. 
        /// </returns>
        /// <param name="other">An object to compare with this object.</param>
        public int CompareTo(WallSection other)
        {
            // STEP 1: Handle "approximate" equality
            if (this.End1AxisCoordinate.IsEQ(other.End1AxisCoordinate, ModelPoint.Precision))
            {
                // Sections have equal minimum coordinate. Check for near-equality in 
                // maximuim coordinate
                return this.End2AxisCoordinate.IsEQ(other.End2AxisCoordinate, ModelPoint.Precision) ?
                    0 : // Lower and Upper bound are both close enough to equal for the two objects to be considered equal
                    this.End2AxisCoordinate.CompareTo(other.End2AxisCoordinate);   // sort order will depend on which section "ends" first
            }

            // STEP 2: Lower coordinates are different. Sort order will depend on lower 
            //         coordinate (which section "starts first")
            return this.End1AxisCoordinate.CompareTo(other.End1AxisCoordinate);
        }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder("{WallSection:");
            sb.Append(String.Format(" h{0},y{1}+y{2} ", this.End1AxisCoordinate, this.End1LowerYCoordinate, this.End1UpperYCoordinate));
            sb.Append("...");
            sb.Append(String.Format(" H{0},y{1}+y{2} ", this.End2AxisCoordinate, this.End2LowerYCoordinate, this.End2UpperYCoordinate));
            sb.Append("}");

            return sb.ToString();
        }

        /// <summary>
        /// Returns the horizontal coordinate where the left or right edge intersects a particular 
        /// "height" (i.e. a horizontal line at the specified Y position). Will return NaN if the Y 
        /// position is outside the vertical bounds of the wall section entirely.
        /// </summary>
        /// <param name="yPos"></param>
        /// <param name="edge">Left, or Right depending on which edge is desired</param>
        /// <returns></returns>
        public double GetEdgeHCoordAtY(double yPos, ModelAxisDirection edge)
        {
            if(edge != ModelAxisDirection.Left && edge != ModelAxisDirection.Right)
                throw new ArgumentOutOfRangeException("direction");

            // STEP 1: Determine whether the specified y position is even within the vertical 
            //         bounds of this wall section
                if (!Coordinate.IsBetweenModelDimension(yPos, YMin, YMax))
                    return double.NaN;

            // STEP 2: Determine whether the specified Y position will intersect the 
            //         closest vertical "edge". If so, then return that edge's horizontal 
            //         coordinate.
                double edgeYMin, edgeYMax, edgeH;
                if (edge == ModelAxisDirection.Left)
                {
                    edgeYMin = this.End1LowerYCoordinate;
                    edgeYMax = this.End1UpperYCoordinate;
                    edgeH = this.End1AxisCoordinate;
                } 
                else
                {
                    edgeYMin = this.End2LowerYCoordinate;
                    edgeYMax = this.End2UpperYCoordinate;
                    edgeH = this.End2AxisCoordinate;
                }
                if (Coordinate.IsBetweenModelDimension(yPos, edgeYMin, edgeYMax))
                    return edgeH;


            // STEP 3: If we have reached this step then either the top, or the 
            //         bottom is not "horizontal" and the y position must intersect 
            //         the (sloped) top or bottom edge
                // Construct an intersecting horizontal line
                var intersectingLine = new WallSectionLine(
                    new WallSectionPoint(End1AxisCoordinate - ModelPoint.Precision, yPos, false),
                    new WallSectionPoint(End2AxisCoordinate + ModelPoint.Precision, yPos, false), 
                    null
                );

                // Attempt to intersect the line with the top or bottom profile (depending 
                // on which side of the closest "edge" the intersecting line passes around:
                // top or bottom).
                ModelAxisDirection topOrBottom = (yPos > edgeYMax) ? ModelAxisDirection.Top : ModelAxisDirection.Bottom;
                WallSectionPoint ptIntersect = this.GetLine(topOrBottom).GetIntersectionPoint(intersectingLine);

                // Test that the intersection point was found (it should be, if not something has gone *very* wrong)
                if (double.IsNaN(ptIntersect.H) || double.IsNaN(ptIntersect.Y))
                    throw new Exception("Expected intersection point on top or bottom edge of WallSection was not found!");

                return ptIntersect.H;
        }

        public double SurfaceArea
        {
            get
            {
                double result = 0.0;

                // Top Triangle
                    double yTopMax = Math.Max(this.End1UpperYCoordinate, this.End2UpperYCoordinate);
                    double yTopMin = Math.Min(this.End1UpperYCoordinate, this.End2UpperYCoordinate);
                    result += Math.Abs(yTopMax - yTopMin) * this.Width / 2.0;

                // Bottom Triangle
                    double yBotMax = Math.Max(this.End1LowerYCoordinate, this.End2LowerYCoordinate);
                    double yBotMin = Math.Min(this.End1LowerYCoordinate, this.End2LowerYCoordinate);
                    result += Math.Abs(yBotMax - yBotMin) * this.Width / 2.0;

                // Middle Rect
                    result += Math.Abs(yTopMin - yBotMax) * this.Width;

                return result;
            }
        }
    }
}
