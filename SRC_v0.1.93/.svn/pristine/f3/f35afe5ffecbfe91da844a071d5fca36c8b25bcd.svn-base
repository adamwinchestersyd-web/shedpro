using System;
using ForeSite.Designer.BuildingModel;
using Resolv.CMF;
using Resolv.CMF.Schema.DataTypes;
using Resolv.Extensions.System;


namespace ForeSite.Designer.ViewModel
{
    public struct ModelSpan : IComparable<ModelSpan>, IEquatable<ModelSpan>
    {
        #region Instance Members

        private double _max;
        private double _min;
        private ModelAxis _axis;

        #region Constructors

        public ModelSpan(Wall wall)
            : this(ModelAxis.Y, wall.ActualTopHeight, wall.BottomHeightCoordinate)
        {
        }

        public ModelSpan(ModelAxis axis)
            : this(axis, double.NaN, double.NaN)
        {
        }

        /// <summary>
        /// Initialise a new span from a pair of ordinals
        /// </summary>
        /// <param name="axis"></param>
        /// <param name="coordinate1"></param>
        /// <param name="coordinate2"></param>
        public ModelSpan(ModelAxis axis, double coordinate1, double coordinate2)
        {
            // STEP 1: Validate and assign axis enum
                ValidateAxis(axis);
                this._axis = axis;

            // STEP 2: Assign coordinates
                if (coordinate1 < coordinate2)
                {
                    this._max = coordinate2;
                    this._min = coordinate1;
                }
                else
                {
                    this._max = coordinate1;
                    this._min = coordinate2;
                }
        }

        #endregion // Constructors



        #region Public Properties

        public ModelAxis Axis
        {
            get { return _axis; }
            set
            {
                ValidateAxis(value);

                this._axis = value;
            }
        }

        public double Max
        {
            get { return _max; }
        }


        public double Min
        {
            get { return _min; }
        }


        /// <summary>
        /// Gets the minimum or maximum coordinate, based on the specified 
        /// direction along the span's axis.
        /// </summary>
        /// <param name="increment"></param>
        /// <returns></returns>
        public double GetBound(ModelAxisIncrement increment)
        {
            switch (increment)
            {
                case ModelAxisIncrement.Up:
                    return this.Max;
                case ModelAxisIncrement.Down:
                    return this.Min;

                default:
                    throw new ArgumentOutOfRangeException("increment");
            }
        }

        /// <summary>
        /// Gets the minimum or maximum coordinate based on a specified model axis 
        /// direction. If the specified direction does not lie along the span's 
        /// axis, then an exception will be thrown.
        /// </summary>
        /// <param name="direction"></param>
        /// <returns></returns>
        public double GetBound(ModelAxisDirection direction)
        {
            if (direction.GetAxis() != this.Axis)
                throw new ArgumentException(String.Format("Cannot return {0} bound for Model Span on the {1} axis", direction, this.Axis), "direction");

            return this.GetBound(direction.GetAxisIncrement());
        }



        /// <summary>
        /// Gets the overall length of the span (difference between the maximum 
        /// and minimum bound).
        /// </summary>
        public double Length 
        { 
            get
            {
                return (this.IsEmpty) 
                    ? 0.0 
                    : this.Max - this.Min;
            }
        }


        /// <summary>
        /// Returns TRUE if this modelspan represents a "null" span. Such spans are 
        /// sometimes returned from methods such as Intersection methods when there 
        /// is no result (e.g. the two spans do not intersect)
        /// </summary>
        public bool IsEmpty
        {
            get { return this._axis == ModelAxis.NONE || (double.IsNaN(this._min) && double.IsNaN(this._max)); }
        }

        #endregion // Public Properties



        #region Public Methods


        /// <summary>
        /// Returns TRUE if this span and the specified span overlap at any point on their lengths.
        /// </summary>
        /// <param name="span"></param>
        /// <param name="tolerance"></param>
        /// <param name="toleranceMode">Specifies how the tolerance should be applied and affects 
        /// whether two spans that "abut" (just touch each other) will be considered overlapped 
        /// or non-overlapped.</param>
        /// <returns></returns>
        public bool Overlaps(ModelSpan span, double tolerance = ModelPoint.C_EQUALITYTOLERANCE, ToleranceMode toleranceMode = ToleranceMode.Inclusive)
        {
            tolerance = tolerance * (toleranceMode == ToleranceMode.Inclusive ? 1 : -1);

            return (this.Max > span.Min - tolerance) && (this.Min < span.Max + tolerance);
        }



        /// <summary>
        /// Returns TRUE if this span and the specified span collection overlap at any point on their lengths.
        /// </summary>
        /// <param name="spanCollection"></param>
        /// <param name="tolerance"></param>
        /// <param name="toleranceMode">Specifies how the tolerance should be applied and affects 
        /// whether two spans that "abut" (just touch each other) will be considered overlapped 
        /// or non-overlapped.</param>
        /// <returns></returns>
        public bool Overlaps(ModelSpanCollection spanCollection, double tolerance = ModelPoint.C_EQUALITYTOLERANCE, ToleranceMode toleranceMode = ToleranceMode.Inclusive)
        {
            ModelSpan dummy;
            return this.Overlaps(spanCollection, out dummy, tolerance, toleranceMode);
        }

        /// <summary>
        /// Returns TRUE if this span and the specified span collection overlap at any point on their lengths.
        /// </summary>
        /// <param name="spanCollection"></param>
        /// <param name="overlappedSpan"> </param>
        /// <param name="tolerance"></param>
        /// <param name="toleranceMode">Specifies how the tolerance should be applied and affects 
        /// whether two spans that "abut" (just touch each other) will be considered overlapped 
        /// or non-overlapped.</param>
        /// <returns></returns>
        public bool Overlaps(ModelSpanCollection spanCollection, out ModelSpan overlappedSpan, double tolerance = ModelPoint.C_EQUALITYTOLERANCE, ToleranceMode toleranceMode = ToleranceMode.Inclusive)
        {
            tolerance = tolerance * (toleranceMode == ToleranceMode.Inclusive ? 1 : -1);

            foreach (ModelSpan span in spanCollection)
            {
                if ((this.Max > span.Min - tolerance) && (this.Min < span.Max + tolerance))
                {
                    overlappedSpan = span;
                    return true;
                }
            }

            overlappedSpan = new ModelSpan();
            return false;
        }


        /// <summary>
        /// Returns TRUE if this span completely encloses the specified span
        /// </summary>
        /// <param name="span"></param>
        /// <param name="tolerance"></param>
        /// <param name="toleranceMode"></param>
        /// <returns></returns>
        public bool Encloses(ModelSpan span, double tolerance = ModelPoint.C_EQUALITYTOLERANCE, ToleranceMode toleranceMode = ToleranceMode.Inclusive)
        {
            tolerance = tolerance * (toleranceMode == ToleranceMode.Inclusive ? 1 : -1);    

            return ((this.Max >= span.Max + tolerance) && (this.Min <= span.Min - tolerance));
                
            // D.Scott: Unsure why this part of the test was in place! (it is testing whether the second span encloses this one - which is wrong for all use cases!!!)
            // || ((span.Max >= this.Max + tolerance) && (span.Min <= this.Min - tolerance)));
        }

        public bool Encloses(ModelSpanCollection spanCollection, double tolerance = ModelPoint.C_EQUALITYTOLERANCE, ToleranceMode toleranceMode = ToleranceMode.Inclusive)
        {
            tolerance = tolerance * (toleranceMode == ToleranceMode.Inclusive ? 1 : -1);

            return ((this.Max >= spanCollection.Max + tolerance) && (this.Min <= spanCollection.Min - tolerance));
        }



        /// <summary>
        /// Returns TRUE if this span contains the specified point
        /// </summary>
        /// <param name="coordinate"></param>
        /// <param name="tolerance"></param>
        /// <param name="toleranceMode"></param>
        /// <returns></returns>
        public bool Contains(double coordinate, double tolerance = ModelPoint.C_EQUALITYTOLERANCE, ToleranceMode toleranceMode = ToleranceMode.Inclusive)
        {
            tolerance = tolerance * (toleranceMode == ToleranceMode.Inclusive ? 1 : -1);

            return (this.Max + tolerance >= coordinate) && (this.Min - tolerance <= coordinate);
        }


        /// <summary>
        /// Converts this span to a pair of model points in 3d space. Coordinates 
        /// for the "missing" two axes will be taken from the reference coordinates.
        /// </summary>
        /// <param name="x">X coordinate to use for points. This value is ignored for a span on the X axis.</param>
        /// <param name="y">Y coordinate to use for points. This value is ignored for a span on the Y axis.</param>
        /// <param name="z">Z coordinate to use for points. This value is ignored for a span on the Z axis.</param>
        /// <returns></returns>
        public ModelPoint[] ToModelPoints(double x, double y, double z)
        {
            switch (this.Axis)
            {
                case ModelAxis.X:
                    return new ModelPoint[]
                        {
                            new ModelPoint(this.Min, y, z),
                            new ModelPoint(this.Max, y, z)
                        };
                case ModelAxis.Y:
                    return new ModelPoint[]
                        {
                            new ModelPoint(x, this.Min, z),
                            new ModelPoint(x, this.Max, z)
                        };

                case ModelAxis.Z:
                    return new ModelPoint[]
                        {
                            new ModelPoint(x, y, this.Min),
                            new ModelPoint(x, y, this.Max)
                        };

                default:
                    throw new InvalidOperationException("Cannot convert ModelSpan to ModelPoints because the ModelSpan is not correctly initialised with an Axis");
            }


        }


        /// <summary>
        /// Returns the remainder(s) of this span when the specified span is "subtracted"
        /// </summary>
        /// <param name="span">The span to be subtracted from this span</param>
        /// <returns></returns>
        public ModelSpan[] Subtract(ModelSpan span)
        {
            // STEP 1: Abort if there is nothing to do
                if (this.Axis != span.Axis)
                    throw new ArgumentException("Cannot subtract ModelSpans on different axes");

                if (!this.Overlaps(span))
                    return new ModelSpan[] { this };

            // STEP 2: Calculate remaining fragments at top and bottom
                bool hasTopFragment = (span.Max < (this.Max - (ModelPoint.Precision / 2)));
                var topFragment = (hasTopFragment)
                                                ? new ModelSpan(this.Axis, this.Max, span.Max)
                                                : new ModelSpan(this.Axis);


                bool hasBottomFragment = (span.Min > (this.Min + (ModelPoint.Precision / 2)));
                var bottomFragment = (hasBottomFragment)
                                                ? new ModelSpan(this.Axis, this.Min, span.Min)
                                                : new ModelSpan(this.Axis);

            // RETURN a result of subtraction
            if (hasTopFragment && hasBottomFragment)
                return new ModelSpan[] { bottomFragment, topFragment };   // The span being subtracted has left two "fragments" above/below it

            if (hasTopFragment)
                return new ModelSpan[] { topFragment };            // The span being subtracted has left a single smaller span

            if (hasBottomFragment)
                return new ModelSpan[] { bottomFragment };         // The span being subtracted has left a single smaller span

            return null;                                            // Nothing is left (the span being subtracted totally encloses this span )
        }


        /// <summary>
        /// Returns the common span between this YSpan and the 
        /// specified YSpan
        /// </summary>
        /// <param name="span"></param>
        /// <param name="tolerance"> </param>
        /// <param name="toleranceMode"> </param>
        /// <returns></returns>
        public ModelSpan Intersect(ModelSpan span, double tolerance = ModelPoint.C_EQUALITYTOLERANCE, ToleranceMode toleranceMode = ToleranceMode.Inclusive)
        {
            // STEP 1: Abort if there is nothing to do
                // 1a) Check arguments
                if (this.Axis != span.Axis)
                    throw new ArgumentException("Cannot subtract ModelSpans on different axes");

                // 1b) Abort if nothing to do
                if (!this.Overlaps(span, tolerance, toleranceMode))
                    return new ModelSpan(this.Axis);   // Spans do NOT intersect. RETURN NULL result

            // STEP 2: Perform intersection
            return new ModelSpan(
                this.Axis,
                Math.Max(this.Min, span.Min),
                Math.Min(this.Max, span.Max)
                );
        }

        /// <summary>
        /// Returns the union span between this span and specified Span
        /// </summary>
        /// <param name="span"></param>
        /// <param name="tolerance"></param>
        /// <param name="toleranceMode"></param>
        /// <returns></returns>
        public ModelSpan Union(ModelSpan span, double tolerance = ModelPoint.C_EQUALITYTOLERANCE, ToleranceMode toleranceMode = ToleranceMode.Inclusive)
        {
            // STEP 1: Abort if there is nothing to do
                // 1a) Check arguments
                if (this.Axis != span.Axis)
                    throw new ArgumentException("Cannot subtract ModelSpans on different axes");

                // 1b) Abort if nothing to do
                // TODO: Consider whether to ignore this check and allow merging of spans that may have a gap between them (not intersect)
                if (!this.Overlaps(span, tolerance, toleranceMode))
                    return new ModelSpan(this.Axis);   // Spans do NOT intersect. RETURN NULL result

            // STEP 2: Perform union
                return new ModelSpan(
                    this.Axis,
                    Math.Max(this.Max, span.Max),
                    Math.Min(this.Min, span.Min)
                    );
        }

        #endregion // Public Methods



        /// <summary>
        /// Validates the specified axis value and throws exceptions if it is not valid
        /// </summary>
        /// <param name="value"></param>
        /// <exception cref="ArgumentException">Axis is not supplied</exception>
        /// <exception cref="ArgumentOutOfRangeException">Axis contains multiple flag values</exception>
        internal static void ValidateAxis(ModelAxis value)
        {
            if (value == ModelAxis.NONE)
                throw new ArgumentException("ModelSpan.Axis cannot be set to NONE", "value");

            if (!value.IsSingleAxis())
                throw new ArgumentOutOfRangeException("value", "ModelSpan.Axis must refer to a single axis only");
        }


        #region IComparable<ModelYSpan> Interface

        public int CompareTo(ModelSpan other)
        {
            // STEP 1: Handle "approximate" equality
            if (this.Min.IsEQ(other.Min, ModelPoint.Precision))
            {
                // Spans have equal minimum coordinate. Check for near-equality in 
                // maximuim coordinate
                return this.Max.IsEQ(other.Max, ModelPoint.Precision) ?
                    0 : // Lower and Upper bound are both close enough to equal for the two objects to be considered equal
                    this.Max.CompareTo(other.Max);   // sort order will depend on which span "ends" first
            }

            // STEP 2: Lower coordinates are different. Sort order will depend on lower 
            //         coordinate (which span "starts first")
            return this.Min.CompareTo(other.Min);
        }

        #endregion // IComparable<ModelYSpan> Interface


        #region Equality Overrides

        public override int GetHashCode()
        {
            unchecked
            {
                return (_max.GetHashCode() * 397) ^ _min.GetHashCode();
            }
        }

        public bool Equals(ModelSpan other)
        {
            return Coordinate.AreEqual(this.Max, other.Max, ModelPoint.C_PRECISION) &&
                   Coordinate.AreEqual(this.Min, other.Min, ModelPoint.C_PRECISION);
        }

        /// <summary>
        /// Returns a numeric range, representing this span's bounds.
        /// </summary>
        /// <returns></returns>
        public NumericBounds ToNumericBounds()
        {
            return new NumericBounds(this.Min, this.Max, ModelPoint.Precision);
        }

        public override bool Equals(object obj)
        {
            if (ReferenceEquals(null, obj)) return false;
            if (obj.GetType() != typeof(ModelSpan)) return false;
            return Equals((ModelSpan)obj);
        }

        #endregion Equality Overrides

        #endregion // Instance Members


        #region Static Helper Methods

        public static ModelSpan MoveSpanIntoBounds(ModelSpan bounds, ModelSpan span)
        {
            if (bounds.Axis != span.Axis)
                throw new ArgumentException("bounds and span must be on the same axis", "span");


            if (bounds.Encloses(span))
                return span;

            double offset;

            if (span.Max > bounds.Max && span.Min < bounds.Min)
            {
                // Move span to center of bounds for best fit (even though it won't fit
                offset = ((bounds.Max + bounds.Min) / 2.0) - ((span.Max + span.Min) / 2.0);
            }
            else if (span.Max > bounds.Max)
            {
                var offsetAlternative = bounds.Min - span.Min;  // Offset from lower point of span to lower bound
                offset = bounds.Max - span.Max;

                // We don't want to push the Span.Min side outside of the bounds, so 
                // we choose the smallest movement (which is the greater number, since 
                // the offsets will both be negative numbers)
                offset = Math.Max(offset, offsetAlternative);
            }
            else // span.Min < bounds.Min (since we have already checked for bounds enclosing span
            {
                var offsetAlternative = bounds.Max - span.Max;
                offset = bounds.Min - span.Min;

                // We don't want to push the Span.Max side outside of the bounds, so 
                // we choose the smallest movement
                offset = Math.Min(offset, offsetAlternative);
            }

            // RETURN: Adjusted span
            return new ModelSpan(span.Axis, span.Min + offset, span.Max + offset);
        }

        #endregion // Static Helper Methods
    }
}
