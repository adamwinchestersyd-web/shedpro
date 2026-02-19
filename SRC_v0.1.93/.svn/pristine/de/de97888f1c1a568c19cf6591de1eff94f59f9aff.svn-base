using System;
using System.Collections.Generic;
using ForeSite.Designer.BuildingModel;
using Resolv.Extensions.System;

namespace ForeSite.Designer.ViewModel
{
    public sealed class ModelVerticalRectHorizontalComparer : IComparer<ModelVerticalRect>
    {
        private static ModelVerticalRectHorizontalComparer _instance;
        public static ModelVerticalRectHorizontalComparer Instance
        {
            get { return _instance ?? (_instance = new ModelVerticalRectHorizontalComparer()); }
        }

        private ModelVerticalRectHorizontalComparer()
        {
        }

        public int Compare(ModelVerticalRect x, ModelVerticalRect y)
        {
            // STEP 1: Validate arguments
                if (x.HAxis != y.HAxis)
                    throw new ArgumentException("Cannot compare bounds on different axes");

                if ((x.HAxis == ModelAxis.NONE) || (y.HAxis == ModelAxis.NONE))
                    throw new ArgumentException("One of the bounds being compared has no axis. Cannot compare bounds on different axes.");

            // STEP 2: Handle "approximate" equality
                if (x.HMin.IsEQ(y.HMin, ModelPoint.Precision))
                {
                    // Bounds have equal minimum coordinate. Check for near-equality in 
                    // maximuim coordinate
                    return x.HMax.IsEQ(y.HMax, ModelPoint.Precision) ? 
                        0 : // Lower and Upper bound are both close enough to equal for the two objects to be considered equal
                        x.HMax.CompareTo(y.HMax);   // sort order will depend on which bound "ends" first
                }

            // STEP 3: Lower bounds are different. Sort order will depend on lower 
            // bound (which bound "starts first" along the H axis)
                return x.HMin.CompareTo(y.HMin);
        }
    }


    public sealed class ModelVerticalRectVerticalComparer : IComparer<ModelVerticalRect>
    {
        private static ModelVerticalRectVerticalComparer _instance;
        public static ModelVerticalRectVerticalComparer Instance
        {
            get { return _instance ?? (_instance = new ModelVerticalRectVerticalComparer()); }
        }

        private ModelVerticalRectVerticalComparer()
        {
        }

        public int Compare(ModelVerticalRect x, ModelVerticalRect y)
        {
            // STEP 1: Validate arguments
                if ((x.HAxis == ModelAxis.NONE) || (y.HAxis == ModelAxis.NONE))
                    throw new ArgumentException("One of the bounds being compared has no axis. Cannot compare bounds on different axes.");

            // STEP 2: Handle "approximate" equality
                if (x.YMin.IsEQ(y.YMin, ModelPoint.Precision))
                {
                    // Bounds have equal minimum coordinate. Check for near-equality in 
                    // maximuim coordinate
                    return x.YMax.IsEQ(y.YMax, ModelPoint.Precision) ?
                        0 : // Lower and Upper bound are both close enough to equal for the two objects to be considered equal
                        x.YMax.CompareTo(y.YMax);   // sort order will depend on which bound "ends" first
                }

            // STEP 3: Lower bounds are different. Sort order will depend on lower 
            // bound (which bound "starts first" along the Y axis)
            return x.YMin.CompareTo(y.YMin);
        }
    }


    /// <summary>
    /// Represents a vertical rectangle
    /// </summary>
    public struct ModelVerticalRect
    {
        public static ModelVerticalRect Union(ModelVerticalRect rect1, ModelVerticalRect rect2)
        {
            // STEP 1: Handle empty rects
                if (rect1.IsEmpty && rect2.IsEmpty)
                {
                    return new ModelVerticalRect();
                }
                if (rect1.IsEmpty)
                {
                    return rect2;
                }
                if (rect2.IsEmpty)
                {
                    return rect1;
                }

            // STEP 2: Create union of two rectangles
            if (rect1.HAxis != rect2.HAxis)
            {
                throw new ArgumentException("ModelVerticalRect.Union requires both rectangles to be on the same horizontal axis");
            }

            double yMin = Math.Min(rect1.YMin, rect2.YMin);
            double yMax = Math.Max(rect1.YMax, rect2.YMax);

            double hMin= Math.Min(rect1.HMin, rect2.HMin);
            double hMax = Math.Max(rect1.HMax, rect2.HMax);

            return new ModelVerticalRect(hMin, hMax, yMin, yMax, rect1.HAxis);
        }


        private double _yMin;
        private double _hMin;
        private double _width;
        private double _height;

        private ModelAxis _hAxis;

        
        /// <summary>
        /// Instantiate a new, empty, ModelVerticalRect. Empty rectangles are 
        /// returned by the Intersect method when the two specified rectangles 
        /// do not intersect.
        /// </summary>
        /// <param name="hAxis"></param>
        public ModelVerticalRect(ModelAxis hAxis) 
            : this()
        {
            this.YMin = double.NaN;
            this.HMin = double.NaN;
            this.Height = 0.0;
            this.Width = 0.0;

            this.HAxis = hAxis;
        }

        public ModelVerticalRect(ModelAxis hAxis, double hMin, double yMin, double width, double height)
        {
            _yMin = yMin;
            _hMin = hMin;
            _width = width;
            _height = height;

            _hAxis = hAxis;
        }

        public ModelVerticalRect(double hMin, double hMax, double yMin, double yMax, ModelAxis hAxis)
        {
            _yMin = yMin;
            _hMin = hMin;
            _width = hMax - hMin;
            _height = yMax - yMin;

            _hAxis = hAxis;
        }

        public bool IsEmpty
        {
            get
            {
                return 
                    this._hAxis == ModelAxis.NONE
                    ||
                    (
                        double.IsNaN(this._yMin) && 
                        double.IsNaN(this._hMin) && 
                        (this.Width < ModelPoint.EqualityTolerance) && 
                        (this.Height < ModelPoint.EqualityTolerance)
                    );
            }
        }

        public ModelAxis HAxis
        {
            get { return _hAxis; }
            set
            {
                if (value != ModelAxis.X && value != ModelAxis.Z)
                    throw new ArgumentOutOfRangeException("value", "H(orizontal) Axis can only be Z or X axis");
                _hAxis = value;
            }
        }

        public double YMax
        {
            get { return this._yMin + this._height; }
            set { this._height = value - this._yMin; }
        }

        public double YMin
        {
            get { return _yMin; }
            set { _yMin = value; }
        }

        
        public double HMin
        {
            get { return _hMin; }
            set { _hMin = value; }
        }

        public double HMax
        {
            get { return this._hMin + this._width; }
            set { this._width = value - this._hMin; }
        }


        public double Width
        {
            get { return _width; }
            set { _width = value; }
        }

        
        public double Height
        {
            get { return _height; }
            set { _height = value; }
        }


        public ModelSpan GetYSpanAt(double h, double tolerance = ModelPoint.C_PRECISION)
        {
            if (!h.IsBetween(this.HMin, this.HMax, tolerance, ToleranceMode.Inclusive))
            {
                return new ModelSpan(ModelAxis.Y);
            }

            return this.YRange;
        }


        public double GetH(ModelAxisDirection direction)
        {
            if (!direction.IsSingleHorizontalDirection())
                throw new ArgumentOutOfRangeException("direction", "direction must be a single horizontal direction only");

            if (direction.GetAxis() != this.HAxis)
                throw new ArgumentOutOfRangeException("direction", "direction is not on the horizontal same axis as this vertical rectangle");

            return this.GetH(direction.GetAxisIncrement());
        }


        public double GetH(ModelAxisIncrement direction)
        {
            switch (direction)
            {
                case ModelAxisIncrement.Up:
                    return this.HMin;

                case ModelAxisIncrement.Down:
                    return this.HMax;

                default:
                    throw new ArgumentOutOfRangeException("direction");
            }
        }

        public double GetH(WallEnd end)
        {
            switch (end)
            {
                case WallEnd.End1:
                    return this.HMin;

                case WallEnd.End2:
                    return this.HMax;

                default:
                    throw new ArgumentOutOfRangeException("end");
            }
        }

        public bool ContainsHCoordinate(double hCoordinate, double padding, ToleranceMode toleranceMode = ToleranceMode.Inclusive)
        {
            double hMin = this.HMin + padding;
            double hMax = this.HMax - padding;

            return hCoordinate.IsBetween(hMin, hMax, ModelPoint.Precision, toleranceMode);
        }


        public bool ContainsHCoordinate(double hCoordinate, ToleranceMode toleranceMode = ToleranceMode.Inclusive)
        {
            return hCoordinate.IsBetween(this.HMin, this.HMax, ModelPoint.Precision, toleranceMode);
        }

        public bool ContainsYCoordinate(double yCoordinate, ToleranceMode toleranceMode = ToleranceMode.Inclusive)
        {
            return yCoordinate.IsBetween(this.YMin, this.YMax, ModelPoint.Precision, toleranceMode);
        }


        public ModelVerticalRect Intersect(ModelVerticalRect rect)
        {
            ToleranceMode toleranceMode = ToleranceMode.Exclusive;
            double tolerance = (toleranceMode == ToleranceMode.Exclusive) ? ModelPoint.Precision : -ModelPoint.Precision;

            if (this.HAxis != rect.HAxis)
                throw new ArgumentException("Cannot intersect ModelVerticalRects on different axes.");

            double destHMin = Math.Max(this.HMin, rect.HMin);
            double destWidth = Math.Min(this.HMax, rect.HMax) - destHMin;
            if (destWidth <= tolerance)
                return new ModelVerticalRect(this.HAxis);

            double destYMin = Math.Max(this.YMin, rect.YMin);
            double destHeight = Math.Min(this.YMax, rect.YMax) - destYMin;
            if (destHeight <= tolerance)
                return new ModelVerticalRect(this.HAxis);

            return new ModelVerticalRect(this.HAxis, destHMin, destYMin, destWidth, destHeight );
        }

        public ModelPoint[] GetModelPoints(double planeCoordinate)
        {
            switch (this.HAxis)
            {
                case ModelAxis.X:
                    return new ModelPoint[]
                    {
                        new ModelPoint(this.HMin, this.YMin, planeCoordinate),
                        new ModelPoint(this.HMax, this.YMin, planeCoordinate),
                        new ModelPoint(this.HMax, this.YMax, planeCoordinate),
                        new ModelPoint(this.HMin, this.YMax, planeCoordinate),
                        new ModelPoint(this.HMin, this.YMin, planeCoordinate)
                    };

                case ModelAxis.Z:
                    return new ModelPoint[]
                    {
                        new ModelPoint(planeCoordinate, this.YMin, this.HMin),
                        new ModelPoint(planeCoordinate, this.YMin, this.HMax),
                        new ModelPoint(planeCoordinate, this.YMax, this.HMax),
                        new ModelPoint(planeCoordinate, this.YMax, this.HMin),
                        new ModelPoint(planeCoordinate, this.YMin, this.HMin)
                    };
                default:
                    throw new InvalidOperationException("Cannot generate model points. This ModelVerticalRect does not lie on the X or Z axis!");
            }
        }




        public ModelPoint GetBottomLeftPoint(double planeCoordinate)
        {
            ValidateAxis();
            return (this._hAxis == ModelAxis.X)
                ? new ModelPoint(this.HMin, this.YMin, planeCoordinate)
                : new ModelPoint(planeCoordinate, this.YMin, this.HMin);
        }

        public ModelPoint GetBottomRightPoint(double planeCoordinate)
        {
            ValidateAxis();
            return (this._hAxis == ModelAxis.X)
                ? new ModelPoint(this.HMax, this.YMin, planeCoordinate)
                : new ModelPoint(planeCoordinate, this.YMin, this.HMax);
        }

        public ModelPoint GetTopLeftPoint(double planeCoordinate)
        {
            ValidateAxis();
            return (this._hAxis == ModelAxis.X)
                ? new ModelPoint(this.HMin, this.YMax, planeCoordinate)
                : new ModelPoint(planeCoordinate, this.YMax, this.HMin);
        }

        public ModelPoint GetTopRightPoint(double planeCoordinate)
        {
            ValidateAxis();
            return (this._hAxis == ModelAxis.X)
                ? new ModelPoint(this.HMax, this.YMax, planeCoordinate)
                : new ModelPoint(planeCoordinate, this.YMax, this.HMax);
        }



        private void ValidateAxis()
        {
            if ((this._hAxis != ModelAxis.X) && (this._hAxis != ModelAxis.Z))
                throw new InvalidOperationException("Cannot generate model points. This ModelVerticalRect does not lie on the X or Z axis!");
        }


        /// <summary>
        /// Returns the horizontal range as a model span
        /// </summary>
        public ModelSpan HRange 
        { 
            get
            {
                return new ModelSpan(this.HAxis, this.HMin, this.HMax);
            } 
        }


        /// <summary>
        /// Returns the vertical range as a model span
        /// </summary>
        public ModelSpan YRange
        {
            get
            {
                return new ModelSpan(ModelAxis.Y, this.YMin, this.YMax);
            }
        }
    }
}
