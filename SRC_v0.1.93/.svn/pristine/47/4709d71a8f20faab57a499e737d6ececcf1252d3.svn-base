using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Media;
using ForeSite.Designer;
using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.Drawing;
using ForeSite.Designer.ViewModel;
using Resolv.Extensions.System;

namespace ForeSite.Designer.ViewModel
{
    public struct ModelRect
    {
        #region Instance Members

        private bool _isNonEmpty;


        /// <summary>
        /// Instantiate a new, empty, ModelRect. Empty rectangles are 
        /// returned by the Intersect method when the two specified rectangles 
        /// do not intersect.
        /// </summary>
        public ModelRect(ModelPoint point1, ModelPoint point2)
            : this()
        {
            // STEP 1: Sort coordinates into lowest bounds and highest bounds
                double xMin;
                double yMin;
                double zMin;

                double xMax;
                double yMax;
                double zMax;


                if (point1.X < point2.X)
                {
                    xMin = point1.X;
                    xMax = point2.X;
                } else
                {
                    xMin = point2.X;
                    xMax = point1.X;
                }

                if (point1.Y < point2.Y)
                {
                    yMin = point1.Y;
                    yMax = point2.Y;
                }
                else
                {
                    yMin = point2.Y;
                    yMax = point1.Y;
                }

                if (point1.Z < point2.Z)
                {
                    zMin = point1.Z;
                    zMax = point2.Z;
                }
                else
                {
                    zMin = point2.Z;
                    zMax = point1.Z;
                }

            // STEP 2: Determine face axis and whether the rectangle represents a 
            //         plane on one of the axes
                bool axis1ZeroSize;
                bool axis2ZeroSize;
                if (zMin.IsEqualToModelDimension(zMax))
                {
                    this.FaceAxis = ModelAxis.Z;
                    axis1ZeroSize = xMin.IsEqualToModelDimension(xMax);
                    axis2ZeroSize = yMin.IsEqualToModelDimension(yMax);
                }
                else if (xMin.IsEqualToModelDimension(xMax))
                {
                    this.FaceAxis = ModelAxis.X;
                    axis1ZeroSize = zMin.IsEqualToModelDimension(zMax);
                    axis2ZeroSize = yMin.IsEqualToModelDimension(yMax);
                }
                else if (yMin.IsEqualToModelDimension(yMax))
                {
                    this.FaceAxis = ModelAxis.Y;
                    axis1ZeroSize = xMin.IsEqualToModelDimension(xMax);
                    axis2ZeroSize = zMin.IsEqualToModelDimension(zMax);
                }
                else
                {
                    throw new ArgumentException("Points for rectange must be on the same 2D plane. One set of (X, Y or Z) axis coordinates must be identical for the two points.");
                }

            // STEP 3: Set properties
                this.IsZeroArea = (axis1ZeroSize || axis2ZeroSize);
                this.IsPoint = (axis1ZeroSize && axis2ZeroSize);

                this._isNonEmpty = !(this.IsPoint && xMin.IsEqualToModelDimension(0.0) && yMin.IsEqualToModelDimension(0.0) && zMin.IsEqualToModelDimension(0.0));

                this.LowerPoint = new ModelPoint(xMin, yMin, zMin);
                this.UpperPoint = new ModelPoint(xMax, yMax, zMax);
        }



        #region Public Properties

        public bool IsEmpty { get { return !this._isNonEmpty; } }

        public bool IsZeroArea { get; private set; }
        public bool IsPoint { get; private set; }

        public ModelAxis FaceAxis { get; private set; }


        /// <summary>
        /// Lower bound point (Rear/Left/Bottom)
        /// </summary>
        public ModelPoint LowerPoint { get; private set; }

        /// <summary>
        /// Upper bound point (Front/Right/Top)
        /// </summary>
        public ModelPoint UpperPoint { get; private set; }



        public double Width
        {
            get { return this.UpperPoint.Z - this.LowerPoint.Z; }
        }

        public double Height
        {
            get { return this.UpperPoint.Y - this.LowerPoint.Y; }
        }

        public double Length
        {
            get { return this.UpperPoint.X - this.LowerPoint.X; }
        }

        public double Area
        {
            get
            {
                if (this.IsEmpty || this.IsPoint || this.IsZeroArea)
                    return 0.0;

                switch (this.FaceAxis)
                {
                    case ModelAxis.Y:
                        return this.Length * this.Width;

                    case ModelAxis.X:
                        return this.Height*this.Width;

                    case ModelAxis.Z:
                        return this.Height*this.Length;

                    default:
                        throw new InvalidOperationException("Cannot determine area of ModelRect. The rectangle is not properly initialised.");
                }
            }
        }


        public double FaceCoordinate
        {
            get { return this.GetCoordinate(this.FaceAxis.GetDirection(ModelAxisIncrement.Up)); }
        }


        #endregion // Public Properties




        public double GetCoordinate(ModelAxisDirection direction)
        {
            switch (direction)
            {
                case ModelAxisDirection.Rear:
                    return this.LowerPoint.Z;
                case ModelAxisDirection.Front:
                    return this.UpperPoint.Z;

                case ModelAxisDirection.Left:
                    return this.LowerPoint.X;
                case ModelAxisDirection.Right:
                    return this.UpperPoint.X;

                case ModelAxisDirection.Bottom:
                    return this.LowerPoint.Y;
                case ModelAxisDirection.Top:
                    return this.UpperPoint.Y;
                
                default:
                    throw new ArgumentOutOfRangeException("direction");
            }
        }


        public ModelSpan GetSpan(ModelAxis axis)
        {
            switch (axis)
            {
                case ModelAxis.X:
                    return new ModelSpan(ModelAxis.X, this.LowerPoint.X, this.UpperPoint.X);
                case ModelAxis.Y:
                    return new ModelSpan(ModelAxis.Y, this.LowerPoint.Y, this.UpperPoint.Y);
                case ModelAxis.Z:
                    return new ModelSpan(ModelAxis.Z, this.LowerPoint.Z, this.UpperPoint.Z);
                default:
                    throw new ArgumentOutOfRangeException("axis");
            }
        }


        public bool ContainsPoint(ModelPoint point, ToleranceMode toleranceMode = ToleranceMode.Inclusive)
        {
            if (!point.X.IsBetween(this.LowerPoint.X, this.UpperPoint.X, ModelPoint.Precision, this.FaceAxis == ModelAxis.X ? ToleranceMode.Inclusive : toleranceMode))
                return false;

            if (!point.Z.IsBetween(this.LowerPoint.Z, this.UpperPoint.Z, ModelPoint.Precision, this.FaceAxis == ModelAxis.Z ? ToleranceMode.Inclusive : toleranceMode))
                return false;

            if (!point.Y.IsBetween(this.LowerPoint.Y, this.UpperPoint.Y, ModelPoint.Precision, this.FaceAxis == ModelAxis.Y ? ToleranceMode.Inclusive : toleranceMode))
                return false;

            return true;
        }

        public bool ContainsCoordinate(double coordinate, ModelAxis axis, ToleranceMode toleranceMode = ToleranceMode.Inclusive)
        {
            double lowerCoordinate = this.GetCoordinate(axis.GetDirection(ModelAxisIncrement.Down));
            double upperCoordinate = this.GetCoordinate(axis.GetDirection(ModelAxisIncrement.Up));

            return coordinate.IsBetween(lowerCoordinate, upperCoordinate, ModelPoint.Precision, toleranceMode);
        }





        public bool Overlaps(ModelRect rect, ModelAxis axis, double tolerance = ModelPoint.C_PRECISION, ToleranceMode toleranceMode = ToleranceMode.Exclusive)
        {
            var thisSpan = this.GetSpan(axis);
            var rectSpan = this.GetSpan(axis);

            return thisSpan.Overlaps(rectSpan, tolerance, toleranceMode);
        }

        public ModelSpan Intersect(ModelSpan span, double tolerance = ModelPoint.C_PRECISION, ToleranceMode toleranceMode = ToleranceMode.Exclusive)
        {
            var thisSpan = this.GetSpan(span.Axis);
            return thisSpan.Intersect(span, tolerance, toleranceMode);
        }


        public ModelRect Intersect(ModelRect rect, double tolerance = ModelPoint.C_PRECISION, ToleranceMode toleranceMode = ToleranceMode.Exclusive, bool ignoreFaceCoordinates = false)
        {
            // STEP 1: Ensure rectangles face the same way
                if (this.FaceAxis != rect.FaceAxis)
                {
                    throw new ArgumentException("Cannot intersect rectangles on different axis planes.");
                }

            // STEP 2: Check face coordinates are the same
                if (!ignoreFaceCoordinates && (!this.FaceCoordinate.IsEQ(rect.FaceCoordinate, tolerance)))
                {
                    // Return EMPTY model rect
                    return new ModelRect();
                }

            // STEP 3: Perform 2D intersect
                var faceCoordinate = this.FaceCoordinate;
                switch (this.FaceAxis)
                {
                    case ModelAxis.X:
                        {
                            var zSpan = this.Intersect(rect.GetSpan(ModelAxis.Z), tolerance, toleranceMode);
                            var ySpan = this.Intersect(rect.GetSpan(ModelAxis.Y), tolerance, toleranceMode);
                            return new ModelRect(new ModelPoint(faceCoordinate, ySpan.Min, zSpan.Min), new ModelPoint(faceCoordinate, ySpan.Max, zSpan.Max));
                        }
                    case ModelAxis.Y:
                        {
                            var zSpan = this.Intersect(rect.GetSpan(ModelAxis.Z), tolerance, toleranceMode);
                            var xSpan = this.Intersect(rect.GetSpan(ModelAxis.X), tolerance, toleranceMode);
                            return new ModelRect(new ModelPoint(xSpan.Min, faceCoordinate, zSpan.Min), new ModelPoint(xSpan.Max, faceCoordinate, zSpan.Max));
                        }
                    case ModelAxis.Z:
                        {
                            var ySpan = this.Intersect(rect.GetSpan(ModelAxis.Y), tolerance, toleranceMode);
                            var xSpan = this.Intersect(rect.GetSpan(ModelAxis.X), tolerance, toleranceMode);
                            return new ModelRect(new ModelPoint(xSpan.Min, ySpan.Min, faceCoordinate), new ModelPoint(xSpan.Max, ySpan.Max, faceCoordinate));
                        }

                    default:
                        throw new ArgumentException("rect is not a valid rectangle on a valid model axis");
                }
        }


        /// <summary>
        /// Returns a model plane using the geometry of the ModelRect
        /// </summary>
        /// <param name="component"></param>
        /// <param name="layer"></param>
        /// <param name="faceDirection"></param>
        /// <param name="visibility"></param>
        /// <param name="obscuresPlanesBehind"></param>
        /// <param name="fillColor"></param>
        /// <param name="outlineStyle"></param>
        /// <returns></returns>
        public ModelPlane GetModelPlane(Component component, DrawingLayer layer, ModelAxisIncrement faceDirection = ModelAxisIncrement.UNKNOWN, ModelPlaneVisibility visibility = ModelPlaneVisibility.DoubleSided, bool obscuresPlanesBehind = true, Color? fillColor = null, DrawingLineStyle outlineStyle = DrawingLineStyle.Outline)
        {
            // STEP 1: Determine face direction
                ModelAxisDirection faceDirectionEffective;
                switch (faceDirection)
                {
                    case ModelAxisIncrement.Up:
                    case ModelAxisIncrement.Down:
                        faceDirectionEffective = this.FaceAxis.GetDirection(faceDirection);
                        break;

                    case ModelAxisIncrement.UNKNOWN:
                        faceDirectionEffective = this.FaceAxis.GetDirection(ModelAxisIncrement.Up);
                        break;

                    default:
                        throw new ArgumentOutOfRangeException("faceDirection");
                }

            // STEP 2: Determine fill colour
                var fillColorEffective = fillColor ?? Colors.Transparent;

            // RETURN: New model plane
                return new ModelPlane(
                    this.GetModelPoints(), faceDirectionEffective, visibility, 
                    component, layer, 
                    obscuresPlanesBehind, fillColorEffective, outlineStyle
                );

        }

        public ModelPoint[] GetModelPoints()
        {
            switch (this.FaceAxis)
            {
                case ModelAxis.X:
                    return new ModelPoint[]
                    {
                        this.LowerPoint,
                        new ModelPoint(this.LowerPoint.X, this.LowerPoint.Y, this.UpperPoint.Z),
                        this.UpperPoint,
                        new ModelPoint(this.LowerPoint.X, this.UpperPoint.Y, this.LowerPoint.Z),
                        this.LowerPoint,
                    };

                case ModelAxis.Z:
                    return new ModelPoint[]
                    {
                        this.LowerPoint,
                        new ModelPoint(this.UpperPoint.X, this.LowerPoint.Y, this.LowerPoint.Z),
                        this.UpperPoint,
                        new ModelPoint(this.LowerPoint.X, this.UpperPoint.Y, this.LowerPoint.Z),
                        this.LowerPoint,
                    };

                case ModelAxis.Y:
                    return new ModelPoint[]
                    {
                        this.LowerPoint,
                        new ModelPoint(this.UpperPoint.X, this.LowerPoint.Y, this.LowerPoint.Z),
                        this.UpperPoint,
                        new ModelPoint(this.LowerPoint.X, this.LowerPoint.Y, this.UpperPoint.Z),
                        this.LowerPoint,
                    };

                default:
                    throw new InvalidOperationException("Cannot generate model points. This ModelVerticalRect does not lie on the X or Z axis!");
            }
        }

        #endregion // Instance Members

        #region Static Helper Methods

        /// <summary>
        /// Moves the child rect (maintaining width and height) to the closest 
        /// possible position inside the specified bounds
        /// </summary>
        /// <param name="bounds"></param>
        /// <param name="rect"></param>
        /// <param name="moveOnAxes"></param>
        /// <returns></returns>
        public static ModelRect MoveRectIntoBounds(ModelRect bounds, ModelRect rect, ModelAxis moveOnAxes = ModelAxis.X | ModelAxis.Z | ModelAxis.Y)
        {
            if (bounds.FaceAxis != rect.FaceAxis)
                throw new ArgumentException("bounds and rect are not on the same axes", "rect");

            // Remove face axis from mask of allowed movement axes (leaving a maximum of two axes)
                moveOnAxes = moveOnAxes & (~rect.FaceAxis);

            // Process bounds on each axis
                ModelSpan xSpan = rect.GetSpan(ModelAxis.X);
                if (moveOnAxes.HasFlag(ModelAxis.X))
                {
                    xSpan = ModelSpan.MoveSpanIntoBounds(bounds.GetSpan(ModelAxis.X), xSpan);
                }

                ModelSpan ySpan = rect.GetSpan(ModelAxis.Y);
                if (moveOnAxes.HasFlag(ModelAxis.Y))
                {
                    ySpan = ModelSpan.MoveSpanIntoBounds(bounds.GetSpan(ModelAxis.Y), ySpan);
                }

                ModelSpan zSpan = rect.GetSpan(ModelAxis.Z);
                if (moveOnAxes.HasFlag(ModelAxis.Z))
                {
                    zSpan = ModelSpan.MoveSpanIntoBounds(bounds.GetSpan(ModelAxis.Z), zSpan);
                }

            // Build result rect
            return new ModelRect(
                new ModelPoint(xSpan.Min, ySpan.Min, zSpan.Min), 
                new ModelPoint(xSpan.Max, ySpan.Max, zSpan.Max)
            );
        }

        #endregion // Static Helper Methods
    }
}
