using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Text;
using Resolv.Extensions.System;
using System.Diagnostics;
using Resolv.CMF.Schema.ValueTypes;

namespace Resolv.CMF.Schema.DataTypes
{
    #region Supporting Types


    [Flags]
    public enum NumericRangeType : int
    {
        [Description("Range is the product of trying to intersect two non-overlapping ranges")]
        NullRange = 0x1,

        [Description("Both bounds contain a finite number")]
        BoundedRange = 0x2,

        [Description("One or both bounds are 'open'")]
        UnboundedRange = 0x4,       // See OpenRange for both bounds open


        [Description("Lower bound is 'open'")]
        OpenLowerRange = 0x4 + 0x10,

        [Description("Upper bound is 'open'")]
        OpenUpperRange = 0x4 + 0x20,

        [Description("Both bounds are 'open'")]
        OpenRange = 0x4 + 0x30,
    }


    /// <summary>
    /// A pair of numeric range values, for use as minimum and maximum values (consider each end of the range to be 
    /// implicitly Greater-than-or-equal and Less-than-or-equal).
    /// </summary>
    public struct NumericBounds : IComparable<NumericBounds>, IEquatable<NumericBounds>
    {
        #region Constructors

        public NumericBounds(double lowerValue, double upperValue, double precision) 
            : this()
        {
            bool isNullRange = double.IsNaN(upperValue) && double.IsNaN(lowerValue);
            bool isZeroRange = lowerValue.IsEQ(upperValue, precision);


            // STEP 1: Validate arguments. NaN is only acceptable if BOTH arguments are NaN (which represents a Null range)
                // 1a) Validatate bounds
                    if (double.IsNaN(upperValue) && !isNullRange)
                    {
                        throw new ArgumentException("upperValue");
                    }
                    if (double.IsNaN(lowerValue) && !isNullRange)
                    {
                        throw new ArgumentException("lowerValue");
                    }

                    if (lowerValue.IsGT(upperValue, precision))
                    {
                        throw new ArgumentException("NumericBounds Upper Value must be greater than or equal to lower Value");
                    }

                    // 1b) Make bounds exactly match if within precision
                    // ReSharper disable once CompareOfFloatsByEqualityOperator
                    if (isZeroRange && upperValue != lowerValue)
                    {
                        Debug.Print("NumericBounds: Got Zero Range with slightly unmateched bounds. Normalising to lower bound ...");
                        upperValue = lowerValue;
                    }

                // 1c) Validate precision is close enough to upper value
                    upperValue.ValidatePrecision(precision);

            // STEP 2: Store arguments
                this.Precision = precision;
                this.LowerValue = lowerValue;
                this.UpperValue = upperValue;
        }

        #endregion // Constructors


        #region Properties

        public double LowerValue { get; private set; }
        public double UpperValue { get; private set; }

        public double Precision { get; private set; }

        #endregion // Properties


        #region Derived Properties

        public bool LowerValueIsOpen
        {
            get { return double.IsNegativeInfinity(this.LowerValue); }
        }
        public bool UpperValueIsOpen
        {
            get { return double.IsPositiveInfinity(this.LowerValue); }
        }


        public double Tolerance
        {
            get { return this.Precision/4.0; }
        }

        /// <summary>
        /// Returns TRUE if BOTH ends of the range are unbounded
        /// </summary>
        public bool IsOpenRange
        {
            get { return this.LowerValueIsOpen && this.UpperValueIsOpen; }
        }

        /// <summary>
        /// Returns TRUE if one or both ends of the range are unbounded
        /// </summary>
        public bool IsUnboundedRange
        {
            get { return this.LowerValueIsOpen || this.UpperValueIsOpen; }
        }


        /// <summary>
        /// Returns TRUE if the range represents a single, specific number
        /// </summary>
        public bool IsZeroRange
        {
            get 
            {
                if (this.IsNullRange || this.IsUnboundedRange)
                    return false;

                // ReSharper disable once CompareOfFloatsByEqualityOperator
                // NOTE: UpperBound will be explicyly set to the same value as LowerBound 
                //       in the constructor, whenever arguments are passed in that are 
                //       within the "precision" passed to the constructor. Therefore, this 
                //       equality test is safe.
                return this.LowerValue == this.UpperValue;
            }
        }


        /// <summary>
        /// Returns TRUE if this range is a finite range (i.e. both bounds 
        /// are finite numbers). It may be a zero range (a "point"), or a 
        /// finite range between two bounds.
        /// </summary>
        public bool IsFiniteRange
        {
            get { return !this.IsNullRange && (this.IsZeroRange || !this.IsUnboundedRange); }
        }



        /// <summary>
        /// Returns TRUE if the range represents a null or empty range. Null ranges can only come about as 
        /// the result of an attept to intersect two non-intersecting ranges
        /// </summary>
        public bool IsNullRange
        {
            get
            {
                return (double.IsNaN(this.LowerValue) && double.IsNaN(this.UpperValue));
            }
        }


        public double Range
        {
            get { return this.UpperValue - this.LowerValue; }
        }



        public double GetLowerValueConstrained(double constraint = double.NegativeInfinity)
        {
            double result = this.LowerValue;
            return (double.IsNaN(result)) ? result : Math.Max(constraint, result);
        }

        public double GetUpperValueConstrained(double constraint = double.PositiveInfinity)
        {
            double result = this.UpperValue;
            return (double.IsNaN(result)) ? result : Math.Min(constraint, result);
        }

        public double GetRange(double lowerConstraint = double.NegativeInfinity, double upperConstraint = double.PositiveInfinity)
        {
            return this.GetUpperValueConstrained(upperConstraint) - this.GetLowerValueConstrained(lowerConstraint);
        }

        #endregion // Derived Properties






        //public double GetRangeEffective(double lowerValueConstraint = double.NegativeInfinity, double upperValueConstraint = double.PositiveInfinity)
        //{
        //    // STEP 1: Handle "point" ranges
        //        if (this.IsZeroRange)
        //            return 0.0;

        //    // STEP 2: Handle infinite ranges
        //        if (!this.IsFiniteRange && double.IsNegativeInfinity(lowerValueConstraint) && double.IsPositiveInfinity(upperValueConstraint))
        //            return double.PositiveInfinity;

        //    // STEP 3: Get upper and lower effective values
        //        return this.GetUpperValueEffective(upperValueConstraint) - this.GetLowerValueEffective(lowerValueConstraint);
        //}

        //public double GetUpperValueEffective(double constraint)
        //{
        //    if (double.IsPositiveInfinity(constraint))
        //    {
        //        constraint = double.MaxValue;
        //    }
        //    return Math.Min(constraint, this.UpperValueEffective);
        //}

        //public double GetLowerValueEffective(double constraint)
        //{
        //    if (double.IsNegativeInfinity(constraint))
        //    {
        //        constraint = double.MinValue;
        //    }
        //    return Math.Max(constraint, this.LowerValueEffective);
        //}


        public double GetLowerValueEffective(double constraint, double nullRangeDefaultValue = double.NaN)
        {
            if (this.IsNullRange)
            {
                return nullRangeDefaultValue;
            }

            return Math.Max(this.LowerValue, constraint);
        }

        public double GetUpperValueEffective(double constraint, double nullRangeDefaultValue = double.NaN)
        {
            if (this.IsNullRange)
            {
                return nullRangeDefaultValue;
            }

            return Math.Min(this.UpperValue, constraint);
        }


        /// <summary>
        /// Returns TRUE if this NumericBounds completely encloses the specified NumericBounds
        /// </summary>
        /// <param name="other"></param>
        /// <param name="tolerance"></param>
        /// <param name="toleranceMode">Exclusive tolerance requires that this NumericBounds is larger than the other bounds (either end occuring at the same point as the other NumericBounds end will be considered a non-match). Inclusive will return TRUE even if this NumericBounds is identical to the other bounds (touching at both ends)</param>
        /// <returns></returns>
        public bool Encloses(NumericBounds other, double tolerance = double.NaN, ToleranceMode toleranceMode = ToleranceMode.Inclusive)
        {
            // STEP 1: Handle special cases
                if (this.IsNullRange || other.IsNullRange)
                {
                    // Null ranges are not comparable
                    return false;
                }
                if (this.IsOpenRange && other.IsOpenRange)
                {
                    return (toleranceMode == ToleranceMode.Inclusive);      // Infinite range can only be considered to "enclose" another infinite range in "inclusive" mode
                }
                if (this.IsOpenRange && other.IsFiniteRange)
                {
                    return true;
                }


            // STEP 2: Choose appropriate tolerance (if not supplied as an argument)
                if (double.IsNaN(tolerance))
                {
                    tolerance = Math.Min(this.Tolerance, other.Tolerance);
                }

            // STEP 3: Test bounds
                if (!(toleranceMode == ToleranceMode.Exclusive)
                    ? this.UpperValue.IsGT(other.UpperValue, tolerance)
                    : this.UpperValue.IsGTE(other.UpperValue, tolerance))
                {
                    return false;
                }

                if (!(toleranceMode == ToleranceMode.Exclusive)
                    ? this.LowerValue.IsLT(other.LowerValue, tolerance)
                    : this.LowerValue.IsLTE(other.LowerValue, tolerance))
                {
                    return false;
                }

            return true;
        }





        public NumericBounds Intersect(NumericBounds otherBounds)
        {
            // STEP 1: Determine "innermost" lower and upper bounds
                var uBound = Math.Min(this.UpperValue, otherBounds.UpperValue);
                var lBound = Math.Max(this.LowerValue, otherBounds.LowerValue);

            // STEP 2: Get smallest precision
                double precision = Math.Min(this.Precision, otherBounds.Precision);

            // STEP 3: RETURN Null Bounds if ranges do not intersect
                if (uBound.CompareTo(lBound) >= 0)
                {
                    return new NumericBounds(double.NaN, double.NaN, precision);
                }

            // STEP 3: Adjust bounds according to precision
                uBound = uBound.ToPrecisionOf(precision);
                lBound = lBound.ToPrecisionOf(precision);

            return new NumericBounds(lBound, uBound, precision);      // Ranges intersect. RETURN the intersection
        }



        /// <summary>
        /// Returns a modified copy of this NumericBounds, where each end of the bounds may be modified separately (possibly changing the range of the result)
        /// </summary>
        /// <param name="lowerBoundAdjustment"></param>
        /// <param name="upperBoundAdjustment"></param>
        /// <param name="precision">Optional: If omitted, the precision of this NumericBounds is used for the result</param>
        /// <returns></returns>
        public NumericBounds Translate(double lowerBoundAdjustment = 0.0, double upperBoundAdjustment = 0.0, double precision = double.NaN)
        {
            if (this.IsNullRange)
            {
                return this;    // Returns a copy, as this is a struct
            }

            if (double.IsNaN(precision))
            {
                precision = this.Precision;
            }

            double lowerBound = (this.LowerValue + lowerBoundAdjustment).ToPrecisionOf(precision);
            double upperBound = (this.UpperValue + upperBoundAdjustment).ToPrecisionOf(precision);

            return new NumericBounds(lowerBound, upperBound, precision);
        }


        /// <summary>
        /// Enlarge, or shrink, the NumericBounds by the amount specified. The split specifies what proportion of 
        /// the grow/shrink will occur at the lower bound, with the complementary adjustment occurring at the upper bound. 
        /// e.g. to move only the lower bound specify 1.0. To move only the upper bound specify 0.0.
        /// </summary>
        /// <param name="adjustment"></param>
        /// <param name="adjustmentSplitRatio"></param>
        /// <param name="precision"></param>
        /// <returns></returns>
        public NumericBounds Grow(double adjustment, double adjustmentSplitRatio = 0.5, double precision = double.NaN)
        {
            double lowerAdjustment = -adjustment * adjustmentSplitRatio;
            double upperAdjustment = adjustment * (1.0 - adjustmentSplitRatio);

            return Translate(lowerAdjustment, upperAdjustment, precision);
        }


        /// <summary>
        /// Returns TRUE if the specified value falls between the two bounds, or 
        /// is AT one of the two bounds.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public bool Contains(double value)
        {
            if (this.IsNullRange)
                return false;

            return (this.LowerValue <= value) && (this.UpperValue >= value);
        }

        public bool Contains(double value, double tolerance = double.NaN, ToleranceMode toleranceMode = ToleranceMode.Inclusive)
        {
            // STEP 1: Handle special cases
                if (this.IsNullRange || double.IsNaN(value))
                {
                    // Null ranges cannot contain anything
                    return false;
                }

            // STEP 2: Choose appropriate tolerance (if not supplied as an argument)
                if (double.IsNaN(tolerance))
                {
                    tolerance = this.Tolerance;
                }

            // STEP 3: RETURN: Result of value "between" test
            return value.IsBetween(this.LowerValue, this.UpperValue, tolerance, toleranceMode);
        }


        /// <summary>
        /// Returns TRUE if the specified second value pair overlaps this one
        /// </summary>
        /// <param name="range"></param>
        /// <returns></returns>
        public bool Overlaps(NumericBounds range)
        {
            return (this.UpperValue - this.Tolerance > range.LowerValue) && (this.LowerValue + this.Tolerance < range.UpperValue);
        }

        /// <summary>
        /// Returns TRUE if the specified second value pair overlaps this one, or touches it
        /// </summary>
        /// <param name="range"></param>
        /// <returns></returns>
        public bool OverlapsOrAbuts(NumericBounds range)
        {
            return (this.UpperValue + this.Tolerance >= range.LowerValue) && (this.LowerValue - this.Tolerance <= range.UpperValue);
        }

        /// <summary>
        /// Returns TRUE if the specified value falls between the two bounds. If the specified value is equal to one of the bounds 
        /// then FALSE will be returned for ToleranceMode = Exclusive. ToleranceMode.Inclusive will return TRUE where the value 
        /// falls on (or +/- the tolerance within) one of the two bounds.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public bool Encloses(double value, ToleranceMode toleranceMode = ToleranceMode.Exclusive)
        {
            return value.IsBetween(this.LowerValue, this.UpperValue, this.Tolerance, toleranceMode);
        }




        public NumericRange ToNumericRange()
        {
            if (this.IsNullRange)
                return NumericRange.NullRange;

            if (this.IsOpenRange)
                return new NumericRange(ComparisonOperator.NONE, 0.0, ComparisonOperator.NONE, 0.0, this.Precision);

            if (this.LowerValueIsOpen)
                return new NumericRange(ComparisonOperator.NONE, 0.0, ComparisonOperator.LTE, this.UpperValue, this.Precision);

            if (this.UpperValueIsOpen)
                return new NumericRange(ComparisonOperator.GTE, this.LowerValue, ComparisonOperator.NONE, 0.0, this.Precision);

            return new NumericRange(ComparisonOperator.GTE, this.LowerValue, ComparisonOperator.LTE, this.UpperValue, this.Precision);
        }


        #region Interface Implementations

        public bool Equals(NumericBounds other)
        {
            if (other.LowerValueIsOpen == this.LowerValueIsOpen && other.UpperValueIsOpen == this.UpperValueIsOpen)
                return true;

            double tolerance = Math.Min(this.Tolerance, other.Tolerance);

            return (other.LowerValue.IsEQ(this.LowerValue, tolerance) && other.UpperValue.IsEQ(this.UpperValue, tolerance));
        }

        public int CompareTo(NumericBounds other)
        {
            int result = this.LowerValue.CompareTo(other.LowerValue);
            if (result != 0)
                return result;

            return this.UpperValue.CompareTo(other.UpperValue);
        }

        #endregion // Interface Implementations
    }

    public enum NumericRangeBoundType : int
    {
        UNDEFINED = 0,

        LowerBound = 1,
        UpperBound = 2,
        None = 3,    // Numeric Comparison is not part of a range and so it should not be considered in any "upper bound condition" or "lower bound condition" context
    }

    public struct NumericComparison : IComparable<NumericComparison>, IEquatable<NumericComparison>
    {
        private double _value;
        private ComparisonOperator _comparison;
        private double _precision;

        //private const double C_TOLERANCE = 0.0000001;

        public NumericComparison(ComparisonOperator comparison, double value, double precision) 
            : this()
        {
            // STEP 1: Validate arguments
                value.ValidatePrecision(precision, zeroPrecisionIsAllowed:false); // Ensure that precision is not too small for the value being passed in
                comparison.Validate(nameof(comparison));

            // STEP 2: Assign 
            this.Operator = comparison;
            this.Value = value;
            this.Precision = precision;
        }

        public ComparisonOperator Operator
        {
            get { return _comparison; }
            private set { _comparison = value; }
        }

        public double Value
        {
            get { return _value; }
            private set
            {
                if (double.IsNaN(value) && (this.Operator != ComparisonOperator.NONE))
                {
                    throw new ArgumentException("Numeric Comparisons do not accept 'Not a Number' values with an operator", "boundValue");
                }

                _value = value;
            }
        }

        public double Precision
        {
            get { return _precision;  }
            private set
            {
                this._precision = value;
            }
        }

        public double Tolerance
        {
            get { return this.Precision / 4.0; }
        }


        /// <summary>
        /// Tests a value and returns TRUE if the condition of the bound is satisfied
        /// </summary>
        /// <param name="value"></param>
        /// <param name="tolerance"></param>
        /// <returns></returns>
        public bool Evaluate(double value, double tolerance = double.NaN)
        {
            if (double.IsNaN(tolerance))
            {
                tolerance = this.Tolerance;
            }

            switch (this.Operator)
            {
                case ComparisonOperator.EQ:
                    return Math.Abs(value - this.Value) <= tolerance;

                case ComparisonOperator.GT:
                    return (value > this.Value + tolerance);

                case ComparisonOperator.GTE:
                    return (value >= this.Value - tolerance);

                case ComparisonOperator.LT:
                    return (value < this.Value - tolerance);

                case ComparisonOperator.LTE:
                    return (value <= this.Value + tolerance);

                case ComparisonOperator.NONE:
                    return true;

                default:
                    throw new InvalidOperationException(String.Format("Cannot perform a test with the \"{0}\" operator", this.Operator.ToString()));
            }
        }


    
        public int CompareTo(NumericComparison other)
        {
            return this.CompareTo(other, this.Tolerance, false);
        }


        /// <summary>
        /// Returns the direction that the operator "faces". GT/GTE return 1 (test value 
        /// must be higher than our value), while LT/LTE retun -1 (test value must be 
        /// less than our value). Operators of NONE or EQ return 0.
        /// </summary>
        public int OperatorDirection
        {
            get
            {
                if ((this.Operator == ComparisonOperator.NONE) || (this.Operator == ComparisonOperator.EQ))
                    return 0;

                return (((int) this.Operator) < ((int) ComparisonOperator.EQ)) ? 1 : -1;
            }
        }


        public int CompareTo(NumericComparison other, double tolerance, bool returnError)
        {
            // STEP 1: Handle common errors
                // 1a) If either of the bounds has a NONE operator then treat it as the minimum, or 
                //     maximum bound value possible (depending on direction)
                if (this.Operator == ComparisonOperator.NONE)
                {
                    if (other.Operator == ComparisonOperator.NONE)
                        return 0;

                    // If the other operator is LT/LTE then a NONE operator will represent MinValue 
                    // (and therefore be less than the other operator). Conversely, if the other 
                    // operator is GT/GTE then a NONE operator will be considered MaxValue.
                    return (other.OperatorDirection > 0) ? -1 : 1;
                }

                if (other.Operator == ComparisonOperator.NONE)
                {
                    // If this operator is LT/LTE then a NONE operator will represent MinValue 
                    // (and therefore be less than this operator). Conversely, if the other 
                    // operator is GT/GTE then a NONE operator will be considered MaxValue.
                    return (this.OperatorDirection > 0) ? 1 : -1;
                }


 	        // STEP 2: Determine which value is greater or less, and handle "Equal" values
                int valueResult = 0;     // Initialise result to "Equal"

                if (this.Value.IsEQ(other.Value, tolerance))
                {
                    if (this.Operator == other.Operator) 
                        return 0;
                } 
                else
                {
                    valueResult = this.Value < other.Value ? -1 : 1;
                }

            // STEP 3: Take operator into account
                int operatorResult = CompareOperators(this.Operator, other.Operator, returnError);
                if (operatorResult == -2)
                {
                    if ((valueResult == 0) || !returnError)
                    {
                        // If values are the same, then we can use operator comparisson from "opposite sides of equals" 
                        // to determine which bound is greater or less. We will also do this if we have been instructed 
                        // not to return errors.
                        return CompareOperators(this.Operator, other.Operator, false);
                    } 
                    
                    // Operators cannot be compared and we have been instructed to return errors
                    return -2;
                }

            // STEP 4: If values are the same, then use operator result to determine "order"
                if (valueResult == 0)
                    return operatorResult;

            // STEP 5: Values are different and operators are both on the "same side of equals" 
            //         (i.e are both GT/GTE/EQ or both LT/LTE/EQ). We can return operator "value" as order here.
                return valueResult;

        }

        public static int CompareOperators(ComparisonOperator operator1, ComparisonOperator operator2, bool returnError)
        {
            const int C_UBOUND = (int) ComparisonOperator.GT;
            const int C_LBOUND = (int) ComparisonOperator.NONE;
            const int C_VALUE_EQ = (int) ComparisonOperator.EQ;

            // STEP 1: Validate input
                var op1Value = (int) operator1;
                var op2Value = (int) operator2;

                if (op1Value < C_LBOUND || op1Value > C_UBOUND)
                    throw new ArgumentOutOfRangeException("operator1");
                if (op2Value < C_LBOUND || op2Value > C_UBOUND)
                    throw new ArgumentOutOfRangeException("operator2");

            // STEP 2: Handle equality
                if (operator1 == operator2)
                    return 0;

            // STEP 3: Handle error situations (can't compare GT with LT, or operators in "different directions")
                // 3a) Cannot always compare LT/LTE with GT/GTE. If forced to decide one way or the other we will say LTE/LT are less than GT/GTE
                if ((op1Value < C_VALUE_EQ) && (op2Value > C_VALUE_EQ))
                {
                    return (returnError) ? -2 : -1;
                }

                // 3b) Cannot always compare LT/LTE with GT/GTE. If forced to decide one way or the other we will say GT/GTE are more than LTE/LT
                if ((op1Value > C_VALUE_EQ) && (op2Value < C_VALUE_EQ))
                {
                    return (returnError) ? -2 : 1;
                }

            // STEP 4: Operators are both on the "same side" of equals. Integer values have been arranged in 
            //         order of "operator value" so simply do a < test on these values.
                return (op1Value > op2Value) ? 1 : -1;
        }


        public bool Equals(NumericComparison other)
        {
            return this.Equals(other, this.Tolerance);
        }

        public bool Equals(NumericComparison other, double tolerance)
        {
 	        if (!this.Value.IsEQ(other.Value, tolerance))
 	            return false;

            if (this.Operator != other.Operator)
                return false;

            return true;
        }

        public double ValueEffective(int direction)
        {
            if (direction == 0)
                throw new ArgumentOutOfRangeException("direction");

            if (this.Operator == ComparisonOperator.NONE)
                return (direction > 0) ? double.MaxValue : double.MinValue;

            return this.Value;
        }


        private static void DoValidateNumericRangeBoundType(NumericRangeBoundType boundType)
        {
            if (boundType != NumericRangeBoundType.LowerBound && boundType != NumericRangeBoundType.UpperBound && boundType != NumericRangeBoundType.None)
            {
                throw new ArgumentOutOfRangeException(nameof(boundType));
            }
        }

        /// <summary>
        /// Returns a value that represents the (smallest or largest) value that this bound 
        /// refers to. Where either of the operators are Greater-than or less-than a 
        /// maximum value at a specified precision will be returned. For example, if the 
        /// lower bound specifies "greater than 1.5" and a precision of 1.0 is used, then 
        /// the lower value returned will be 2.5 (the next number up at an increment of 1.0).
        /// </summary>
        /// <returns></returns>
        internal double GetBoundValue(NumericRangeBoundType boundType, double precision, double constraint)
        {
            // STEP 1: Validate arguments
                DoValidateNumericRangeBoundType(boundType);

                if (precision <= 0.0)
                {
                    throw new ArgumentOutOfRangeException(nameof(precision));
                }

            // STEP 3: Calculate effective value based on context for the condition + contents and precision
                double result;
                switch (this.Operator)
                {
                    case ComparisonOperator.NONE:
                        switch (boundType)
                        {
                            case NumericRangeBoundType.LowerBound:
                                result = double.NegativeInfinity;
                                break;

                            case NumericRangeBoundType.UpperBound:
                                result = double.PositiveInfinity;
                                break;

                            default:
                                result = double.NaN;
                                break;
                        }
                        break;

                    case ComparisonOperator.LT:
                        result = (this.Value - precision).ToPrecisionOf(precision);
                        break;

                    case ComparisonOperator.GT:
                        result = (this.Value + precision).ToPrecisionOf(precision);
                        break;

                    case ComparisonOperator.LTE:
                    case ComparisonOperator.GTE:
                    case ComparisonOperator.EQ:
                        result = this.Value.ToPrecisionOf(precision);
                        break;

                    default:
                        throw new InvalidOperationException("Unrecognised operator in NumericComparison");
                }

            // STEP 4: Constrain result
                if (!double.IsNaN(constraint))
                {
                    // Adjust constraint for specified precision
                        if (!double.IsInfinity(constraint) && precision > 0.0)
                        {
                            constraint = constraint.ToPrecisionOf(precision);
                        }

                    // Apply constraint if possible
                    switch (boundType)
                    {
                        case NumericRangeBoundType.LowerBound:
                            return Math.Max(result, constraint);

                        case NumericRangeBoundType.UpperBound:
                            return Math.Min(result, constraint);
                    }
                }

            // RETURN: Constrained Result
            return result;
        }


        /// <summary>
        /// Returns the greater of two bounds. a NONE bound is considered infinite (and 
        /// therefore greater than a finite bound)
        /// </summary>
        /// <param name="bound1"></param>
        /// <param name="bound2"></param>
        /// <returns></returns>
        public static NumericComparison Max(NumericComparison bound1, NumericComparison bound2)
        {
            return MinMax(bound1, bound2, 1);
        }

        /// <summary>
        /// Returns the smaller of two bounds. a NONE bound is considered infinite (in 
        /// the negative direction) and therefore smaller than a finite bound.
        /// </summary>
        /// <param name="bound1"></param>
        /// <param name="bound2"></param>
        /// <returns></returns>
        public static NumericComparison Min(NumericComparison bound1, NumericComparison bound2)
        {
            return MinMax(bound1, bound2, -1);
        }

        private static NumericComparison MinMax(NumericComparison bound1, NumericComparison bound2, int direction)
        {
            if (direction == 0)
                throw new ArgumentOutOfRangeException("direction");

            // STEP 1: a NONE is considered infinite in whatever direction was specified.  
            //         Thus a NONE item will always be the min or max.
                if (bound1.Operator == ComparisonOperator.NONE)
                    return bound1;

                if (bound2.Operator == ComparisonOperator.NONE)
                    return bound2;

            // STEP 2: Compare bounds
                if (bound1.CompareTo(bound2) > 0)
                {
                    // Bound1 is greater than bound 2. Return Bound1 if we wanted 
                    // the maximumm, or bound2 if we wanted the minimum
                    return (direction > 0) ? bound1 : bound2;
                }

            // STEP 3: Bound1 is less than, or equal to, bound 2
            return (direction > 0) ? bound2 : bound1;
        }


        public override string ToString()
        {
            return string.Format("{0} {1:#,##0.##}", this.Operator.ToStringOperatorSymbol(), this.Value);
        }


        public string ToStringDescriptive(string format = "G", string numberFormat = "G", IFormatProvider formatProvider = null)
        {
            const string C_FORMAT_GENERAL = "G";
            const string C_FORMAT_VALIDATION = "V";

            if (formatProvider == null)
            {
                formatProvider = CultureInfo.CurrentUICulture;
            }

            switch (this.Operator)
            {
                case ComparisonOperator.NONE:
                    return "any number";

                case ComparisonOperator.LTE:
                    return string.Format(formatProvider, String.Concat("{0:", numberFormat, "} or less"), this.Value);
                    break;

                case ComparisonOperator.LT:
                    return string.Format(formatProvider, String.Concat("less than {0:", numberFormat, "}"), this.Value);
                    break;

                case ComparisonOperator.GTE:
                    return string.Format(formatProvider, String.Concat("{0:", numberFormat, "} or more"), this.Value);
                    break;

                case ComparisonOperator.GT:
                    return string.Format(formatProvider, String.Concat("more than {0:", numberFormat, "}"), this.Value);
                    break;

                default:
                    throw new InvalidOperationException("Numeric range bound contains invalid operator");

            }
        }
    }

    #endregion Supporting Types


    /// <summary>
    /// A Numeric range represents a pair of numbers and associated conditions 
    /// (GT/GTE or LT/LTE), with an optional label
    /// </summary>
    public struct NumericRange : INamedValue, IComparable<NumericRange>
    {
        #region Static Constants and Factory Methods

        private static NumericRange _nullRange = new NumericRange("Null");
        private static NumericRange _openRange = new NumericRange(ComparisonOperator.NONE, 0.0, ComparisonOperator.NONE, 0.0, FloatValueType.Instance.PrecisionDefault);

        public static NumericRange NullRange
        {
            get
            {
                return _nullRange;
            }
        }

        public static NumericRange OpenRange
        {
            get
            {
                return _openRange;
            }
        }


        public static NumericRange GetNullRange(string label)
        {
            return new NumericRange(label);
        }


        #endregion



        //private const double C_TOLERANCE = 0.0000001;

        #region Instance Members

        #region Field Declarations

        private NumericComparison _lowerBound;
        private NumericComparison _upperBound;

        private string _label;
        private string _description;

        private bool _isValid;
        private ComparisonOperator gT;
        private int v1;
        private ComparisonOperator nONE;
        private int v2;

        #endregion




        #region Constructors

        #region Internal Constructors

        private NumericRange(NumericComparison bound1, NumericComparison bound2, string label, bool validateProperties) 
            : this()
        {
            // STEP 1: Ensure bounds are in the correct order
                DoSanitizeBounds(ref bound1, ref bound2);

            // STEP 2: Assign properties
                _lowerBound = bound1;
                _upperBound = bound2;
                _label = label;

            // STEP 3: Validate properties
                if (validateProperties)
                {
                    DoValidateProperties();
                }                    
        }

        /// <summary>
        /// Constructs a new "Null-Range", which will not match any values
        /// </summary>
        /// <param name="label"></param>
        /// <param name="validateProperties"></param>
        private NumericRange(string label) 
            : this(
                  bound1: new NumericComparison(ComparisonOperator.NONE, double.NaN, FloatValueType.Instance.PrecisionDefault),
                  bound2: new NumericComparison(ComparisonOperator.NONE, double.NaN, FloatValueType.Instance.PrecisionDefault), 
                  label: label, 
                  validateProperties: false
                )
        {
        }

        #endregion

        #region Public Constructors


        /// <summary>
        /// Creates a new NumericRange using the default precision for the application (defined by FloatValueType's PrecisionDefault property).
        /// </summary>
        /// <param name="lowerBoundOperator"></param>
        /// <param name="lowerBound"></param>
        /// <param name="upperBoundOperator"></param>
        /// <param name="upperBound"></param>
        /// <param name="label"></param>
        public NumericRange(ComparisonOperator lowerBoundOperator, double lowerBound, ComparisonOperator upperBoundOperator, double upperBound, string label = "")
            : this(
                  bound1: new NumericComparison(lowerBoundOperator, lowerBound, FloatValueType.Instance.PrecisionDefault),
                  bound2: new NumericComparison(upperBoundOperator, upperBound, FloatValueType.Instance.PrecisionDefault),
                  label: label, 
                  validateProperties: true
                  )
        {
        }


        /// <summary>
        /// Constructs a range between one or two bounds, or an open range if both bounds are "NONE" operators
        /// </summary>
        /// <param name="lowerBoundOperator"></param>
        /// <param name="lowerBound"></param>
        /// <param name="upperBoundOperator"></param>
        /// <param name="upperBound"></param>
        /// <param name="precision"></param>
        /// <param name="label"></param>
        public NumericRange(ComparisonOperator lowerBoundOperator, double lowerBound, ComparisonOperator upperBoundOperator, double upperBound, double precision, string label = "")
            : this(bound1: new NumericComparison(lowerBoundOperator, lowerBound, precision),
                  bound2: new NumericComparison(upperBoundOperator, upperBound, precision),
                  label: label,
                  validateProperties: true
                  )
        {
        }

        /// <summary>
        /// Constructs a new "Zero" range that represents one specific value
        /// </summary>
        /// <param name="value"></param>
        /// <param name="label"></param>
        public NumericRange(double value, double precision, string label = "") 
            : this(ComparisonOperator.GTE, value, ComparisonOperator.LTE, value, precision, label)
        {
        }

        /// <summary>
        /// Constructs a range from two range bounds
        /// </summary>
        /// <param name="bound1"></param>
        /// <param name="bound2"></param>
        /// <param name="label"></param>
        public NumericRange(NumericComparison bound1, NumericComparison bound2, string label = "") 
            : this(bound1, bound2, label, true)
        {
        }



        #endregion // Public Constructors

        #endregion






        #region Public Properties

        /// <summary>
        /// Returns TRUE if the range represents an open range (encompassing all possible values).
        /// </summary>
        public bool IsOpenRange
        {
            get
            {
                if (this.IsNullRange)
                {
                    return false;
                }

                return (this.LowerBoundOperator == ComparisonOperator.NONE &&
                        this.UpperBoundOperator == ComparisonOperator.NONE);
            }
        }

        /// <summary>
        /// Returns TRUE if the range represents a null or empty range. Null ranges can only come about as 
        /// the result of an attept to intersect two non-intersecting ranges
        /// </summary>
        public bool IsNullRange
        {
            // TODO: Check to see if the only place where Null ranges are created is within Intersect - if so, consider a static "constant" value via a private constructor (e.g. NumericRange.Null)
            get { return (double.IsNaN(this.LowerBound.Value) && double.IsNaN(this.UpperBound.Value)); }
        }


        /// <summary>
        /// Returns TRUE if this range represents a single number (i.e. the "Range" is zero)
        /// </summary>
        public bool IsZeroRange
        {
            get
            {
                return (this.LowerBoundOperator == ComparisonOperator.GTE
                        && this.UpperBoundOperator == ComparisonOperator.LTE
                        && (Math.Abs(this.UpperBoundValue - this.LowerBoundValue) < this.LowerBound.Precision));
            }
        }

        /// <summary>
        /// Returns TRUE if the range is a valid range. This does not take any value policies into 
        /// account, but merely checks that the "syntax" of the range is correct (i.e. lower bound 
        /// is less than upper bound and operators for lower/upper bound are correct).
        /// </summary>
        public bool IsValid
        {
            get { return this._isValid; }
        }

        /// <summary>
        /// <para>
        /// Specifies how a valud should be compared to the lower bound. Set to NONE in order to use 
        /// only the lower bound.
        /// </para>
        /// <para>
        /// To define a range that specifies a single number set this operator to EQ and 
        /// set the upper bound operator to NONE.
        /// </para>
        /// </summary>
        public ComparisonOperator LowerBoundOperator
        {
            get { return _lowerBound.Operator; }
            //set 
            //{
            //    _lowerBound.Operator = value;
            //    DoValidateProperties();
            //}
        }


        /// <summary>
        /// Specifies the lower bound or the range. In the case of a range that names a single 
        /// value this property specifies the (one) value to test equality with.
        /// </summary>
        public double LowerBoundValue
        {
            get { return _lowerBound.Value; }
            //set
            //{
            //    _lowerBound.Value = value;
            //    DoValidateProperties();
            //}
        }

        public NumericComparison LowerBound
        {
            get { return this._lowerBound; }
            //set
            //{
            //    _lowerBound = value;
            //    DoValidateProperties();
            //}
        }



        /// <summary>
        /// Specifies how a value should be compared to the upper bound. Set to NONE in order to use only the lower bound
        /// </summary>
        public ComparisonOperator UpperBoundOperator
        {
            get { return _upperBound.Operator; }
            //set 
            //{
            //    _upperBound.Operator = value;
            //    DoValidateProperties();
            //}
        }


        /// <summary>
        /// Specifies the upper bound of the range
        /// </summary>
        public double UpperBoundValue
        {
            get { return _upperBound.Value; }
            //set
            //{
            //    _upperBound.Value = value;
            //    DoValidateProperties();
            //}
        }

        public NumericComparison UpperBound
        {
            get { return this._upperBound; }
            //set
            //{
            //    _upperBound = value;
            //    DoValidateProperties();
            //}
        }

        public double Precision
        {
            get { return this.LowerBound.Precision; }
        }


        public double Tolerance
        {
            get { return this.LowerBound.Tolerance; }
        }




        /// <summary>
        /// Returns a pair of numeric bounds that represent the minimum and maximum values 
        /// in the range. Where either of the operators are Greater-than or less-than a 
        /// maximum value at a specified precision will be returned. For example, if the 
        /// lower bound specifies "greater than 1.5" and a precision of 1.0 is used, then 
        /// the lower value returned will be 2.5 (the next number up at an increment of 1.0).
        /// </summary>
        /// <returns></returns>
        public NumericBounds ToNumericBounds(double precision = double.NaN, double lowerConstraint = double.NegativeInfinity, double upperConstraint = double.PositiveInfinity)
        {
            if (double.IsNaN(precision))
            {
                precision = this.Precision;
            }

            return new NumericBounds(
                lowerValue: this.LowerBound.GetBoundValue(NumericRangeBoundType.LowerBound, precision, lowerConstraint), 
                upperValue: this.UpperBound.GetBoundValue(NumericRangeBoundType.UpperBound, precision, upperConstraint), 
                precision: precision
            );
        }


        /// <summary>
        /// Gets the difference between upper and lower bound (without regard to whether operators in use are LT, or LTE / GT or GTE
        /// </summary>
        public double GetRange(double precision = double.NaN, double lowerConstraint = double.NegativeInfinity, double upperConstraint = double.PositiveInfinity)
        {
            var bounds = this.ToNumericBounds(precision, lowerConstraint, upperConstraint);
            return bounds.Range;          
        }




        /// <summary>
        /// Returns TRUE if this range contains the specified value. Will optionally populate 
        /// the specified messages collection with descriptive errors if it is initialised 
        /// (i.e. not null)
        /// </summary>
        /// <param name="value"></param>
        /// <param name="tolerance">Optional: A tolerance in equality and comparison operations, used to account for 
        /// rounding errors in double precision numbers.</param>
        /// <param name="messages"> </param>
        /// <returns></returns>
        public bool Contains(double value, double tolerance = double.NaN, MessageCollection messages = null)
        {
            return this.DoContains(value, ref messages, false, tolerance);
        }


        /// <summary>
        /// Returns TRUE if this range contains the specified value. Will ALWAYS populate 
        /// the specified messages collection with descriptive errors even if it is not 
        /// yet initialised (i.e. is null).
        /// </summary>
        /// <param name="value"></param>
        /// <param name="tolerance">Optional: A tolerance in equality and comparison operations, used to account for 
        /// rounding errors in double precision numbers.</param>
        /// <param name="messages"> </param>
        /// <returns></returns>
        public bool Contains(double value, ref MessageCollection messages, double tolerance = double.NaN)
        {
            return this.DoContains(value, ref messages, true, tolerance);
        }


        // Implementation
        private bool DoContains(double value, ref MessageCollection messages, bool autoCreateMessages, double tolerance)
        {
            // Open Range
            if (this.IsOpenRange)
            {
                return true;
            }

            if (!this.LowerBound.Evaluate(value, tolerance) || !this.UpperBound.Evaluate(value, tolerance))
            {
                if (autoCreateMessages && messages == null)
                    messages = new MessageCollection();

                if (messages != null)
                {
                    messages.Add(MessageType.ValidationError, String.Concat("You must enter a value ", this.ToStringDescriptive(format: "V")), "", "ERR.OutOfRange");
                }

                return false;
            }


            return true;
        }







        #region INamedValue Members

        /// <summary>
        /// Gets or sets a textual label that can be used to describe the range. Some user interface 
        /// controls will use these values
        /// </summary>
        public string Label
        {
            get { return _label; }
            set
            {
                _label = value;
                DoValidateProperties();
            }
        }


        /// <summary>
        /// Gets or sets a textual description that can be used to further describe the 
        /// range (beyond what is offered in the short label). Some user interface 
        /// controls will use these values as tooltips or help-text in some form.
        /// </summary>
        public string Description
        {
            get { return _description; }
            set
            {
                _description = value;
            }
        }

        public object Value
        {
            get { return this; }
        }

        public Type ValueType
        {
            get { return typeof(NumericRange); }
        }

        #endregion // INamedValue Members

        #endregion // Public Properties



        #region Public Methods

        public bool Equals(NumericRange other)
        {
            return this.Equals(other, this.Tolerance);
        }

        public bool Equals(NumericRange other, double tolerance)
        {
            if (!this.LowerBound.Equals(other.LowerBound))
                return false;

            if (!this.UpperBound.Equals(other.UpperBound))
                return false;

            return true;
        }


        public int CompareTo(NumericRange other)
        {
            var lowerBoundComparison = this.LowerBound.CompareTo(other.LowerBound);

            if (lowerBoundComparison != 0)
                return lowerBoundComparison;

            var upperBoundComparison = this.UpperBound.CompareTo(other.UpperBound);
            if (upperBoundComparison != 0)
                return upperBoundComparison;

            return 0;
        }

        public override string ToString()
        {
            var result = new StringBuilder();
            if (this.LowerBoundOperator != ComparisonOperator.NONE)
            {
                result.Append(this.LowerBound.ToString());
            }

            if (this.UpperBoundOperator != ComparisonOperator.NONE)
            {
                if (result.Length > 0)
                    result.Append(" ... ");

                result.Append(this.UpperBound.ToString());
            }

            return result.ToString();
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="format">G: General format, V: Validation format (produce string representation suitable for numeric ranges being used to validate numbers)</param>
        /// <param name="numberFormat"></param>
        /// <returns></returns>
        public string ToStringDescriptive(string format = "G", string numberFormat = "G", IFormatProvider formatProvider = null)
        {
            const string C_FORMAT_GENERAL = "G";
            const string C_FORMAT_VALIDATION = "V";

            if (formatProvider == null)
            {
                formatProvider = CultureInfo.CurrentUICulture;
            }


            // OPTION 1: Range is open (matches any number)
                if (this.IsOpenRange)
                    return "any number";

            // OPTION 2: Range is zero (refers to one specific value)
                if (this.IsZeroRange)
                {
                    switch (format)
                    {
                        case C_FORMAT_VALIDATION:
                            return string.Format(formatProvider, String.Concat("equal to {0:", numberFormat, "}"), this.LowerBoundValue);

                        default:
                            return string.Format(formatProvider, String.Concat("{0:", numberFormat, "} exactly"), this.LowerBoundValue);
                    }
                }

            // OPTION 3: Range has upper and lower bounds
                if (this.LowerBoundOperator != ComparisonOperator.NONE && this.UpperBoundOperator != ComparisonOperator.NONE)
                {
                    return string.Concat(
                        "between ",
                        this.LowerBound.ToStringDescriptive(format, numberFormat, formatProvider),
                        " and ",
                        this.UpperBound.ToStringDescriptive(format, numberFormat, formatProvider)
                        );
                }

            // OPTION 4: Range has lower bound only
                if (this.LowerBoundOperator != ComparisonOperator.NONE)
                {
                    return this.LowerBound.ToStringDescriptive(format, numberFormat, formatProvider);
                }

            // OPTION 5: Range has upper bound only
                if (this.UpperBoundOperator != ComparisonOperator.NONE)
                {
                    return this.UpperBound.ToStringDescriptive(format, numberFormat, formatProvider);
                }

            throw new InvalidOperationException("NumericRange in invalid state. Cannot convert to descriptive string representation");
        }



        public NumericRange Intersect(NumericRange range)
        {
            // STEP 1: Determine "innermost" lower and upper bounds
                var uBound = NumericComparison.Min(this.UpperBound, range.UpperBound);
                var lBound = NumericComparison.Max(this.LowerBound, range.LowerBound);

            // STEP 2: RETURN: Either the intersection of the two ranges, or a non-range if the ranges do not intersect
            return (uBound.CompareTo(lBound) >= 0)
                ? new NumericRange(lBound, uBound)      // Ranges intersect. RETURN the intersection
                : NumericRange.NullRange                // Ranges do not intersect. RETURN a Null range
            ;
        }





        



        #endregion // Public Methods


        #region Private Methods

        private void DoValidateProperties()
        {
            this._isValid = ValidateProperties(_lowerBound.Operator, _lowerBound.Value, _upperBound.Operator, _upperBound.Value, _label, null);
        }


        public static bool ValidateProperties(NumericRange range, ref MessageCollection messages)
        {
            int count = 0;
            while (count < 2)
            {
                // Validate properties
                if (ValidateProperties(range.LowerBoundOperator, range.LowerBoundValue, range.UpperBoundOperator, range.UpperBoundValue, "", messages, throwExceptions: false))
                    return true;

                // Validation failed, and we have descriptive messages to return to the UI
                if (messages != null)
                    return false;

                // Validation failed, and we have no messages to return. Instantiate a new 
                // message collection and call validation one more time to fill messages with descriptive errors.
                messages = new MessageCollection();
                count++;
            }

            throw new Exception("Error during Numeric Range validation. Validation returned FALSE, and failed to create MessagesCollection with descriptive errors");
        }

        private static bool ValidateProperties(ComparisonOperator lowerBoundOperator, double lowerBound, ComparisonOperator upperBoundOperator, double upperBound, string label = "", MessageCollection messages = null, bool throwExceptions = false)
        {
            bool result = true;

            if (lowerBoundOperator != ComparisonOperator.NONE && upperBoundOperator != ComparisonOperator.NONE)
            {
                if ((lowerBound.CompareTo(upperBound) > 0) || (lowerBound.CompareTo(upperBound) == 0 && lowerBoundOperator != ComparisonOperator.GTE && upperBoundOperator != ComparisonOperator.LTE))
                {
                    const string C_ERR_DESCRIPTION =
                        "The upper bound of a range must be greater than, or equal to, the lower bound";

                    result = false;
                    if (throwExceptions)
                        throw new ArgumentException(C_ERR_DESCRIPTION, "upperBound");

                    if (messages != null)
                        messages.Add(MessageType.ValidationError, "Invalid Bounds", C_ERR_DESCRIPTION, "ERR_BOUNDSMISMATCH");
                }
            }


            if ((lowerBoundOperator != ComparisonOperator.GT) && (lowerBoundOperator != ComparisonOperator.GTE) && (lowerBoundOperator != ComparisonOperator.NONE))
            {
                const string C_ERR_DESCRIPTION = "The comparison operator for the lower bound can only be Greater-Than (>), Greater-Than-or-Equal (>=)  or NONE.";

                result = false;

                if (throwExceptions)
                    throw new ArgumentException(C_ERR_DESCRIPTION, "lowerBoundOperator");

                if (messages != null)
                    messages.Add(MessageType.ValidationError, "Invalid Lower Bound Operator", C_ERR_DESCRIPTION, "ERR_LOWERBOUNDOPERATOR_INVALID");
            }

            if ((upperBoundOperator != ComparisonOperator.LT) && (upperBoundOperator != ComparisonOperator.LTE) && (upperBoundOperator != ComparisonOperator.NONE))
            {
                const string C_ERR_DESCRIPTION =
                    "The comparison operator for the upper bound can only be Less-Than (<), Less-Than-or-Equal (<=) or NONE.";

                result = false;

                if (throwExceptions)
                    throw new ArgumentException(C_ERR_DESCRIPTION, "upperBoundOperator");

                if (messages != null)
                    messages.Add(MessageType.ValidationError, "Invalid Upper Bound Operator", C_ERR_DESCRIPTION, "ERR_UPPERBOUNDOPERATOR_INVALID");
            }

            //if ((_lowerBound.Operator == ComparisonOperator.NONE) && (_upperBound.Operator == ComparisonOperator.NONE))
            //    throw new Exception("Internal error. Both bounds are NONE");

            if ((lowerBoundOperator == ComparisonOperator.EQ) || (upperBoundOperator == ComparisonOperator.EQ))
            {
                const string C_ERR_DESCRIPTION = "Neither bound can use the equals operator (=)";

                result = false;

                if (throwExceptions)
                    throw new ArgumentException(C_ERR_DESCRIPTION);

                if (messages != null)
                    messages.Add(MessageType.ValidationError, "Invalid Bound Operator", C_ERR_DESCRIPTION, "ERR_BOUNDOPERATOR_INVALID");
            }

            // RETURN: TRUE if all properties passed validation
            return result;
        }


        private void DoSanitizeBounds(ref NumericComparison lowerBound, ref NumericComparison upperBound)
        {
            // STEP 1: Validate bounds and ensure upper and lower bounds are in correct order
                if (lowerBound.CompareTo(upperBound, upperBound.Tolerance, false) > 0)
                {
                    if ((lowerBound.OperatorDirection >= 0) && (upperBound.OperatorDirection <= 0))
                    {
                        // Swap bounds (user has put them around the wrong way, but they will be valid if swapped)
                        var temp = upperBound;
                        upperBound = lowerBound;
                        lowerBound = temp;
                    }
                }

            // STEP 2: If an "open range" has been declared then construct upper and lower bounds to take in all possible values
                // D.S: Pretty sure this is commented out to prevent GUI controls "bouncing around" and 
                //      losing values when operator is set to "none"

                //if ((lowerBound.Operator == ComparisonOperator.NONE) && (upperBound.Operator == ComparisonOperator.NONE))
                //{
                //    lowerBound = new NumericComparison(ComparisonOperator.GTE, double.MinValue);
                //    upperBound = new NumericComparison(ComparisonOperator.GTE, double.MaxValue);
                //}
        }



        #endregion // Private Methods

        #endregion // Instance Members

        #region Static Members


        /// <summary>
        /// Returns a list of numeric ranges that represent the intersection (common ranges) from two 
        /// collections of ranges.
        /// </summary>
        /// <param name="set1"></param>
        /// <param name="set2"></param>
        /// <returns></returns>
        public static List<NumericRange> Intersect(IEnumerable<NumericRange> set1, IEnumerable<NumericRange> set2)
        {
            if (set1 == null || set2 == null)
                return new List<NumericRange>(0);

            var result = new List<NumericRange>();

            foreach(var item1 in set1)
            {
                foreach (var item2 in set2)
                {
                    var resultItem = item1.Intersect(item2);
                    if (!resultItem.IsNullRange)
                        result.Add(resultItem);
                }
            }

            return result;
        }


        public static bool TryParse(ComparisonOperator lowerBoundOperator, double lowerBound, ComparisonOperator upperBoundOperator, double upperBound, double precision, out NumericRange result, string label = "", MessageCollection messages = null)
        {
            bool returnValue = ValidateProperties(lowerBoundOperator, lowerBound, upperBoundOperator, upperBound, "", messages, false);

            result = (returnValue) 
                ? new NumericRange(lowerBoundOperator, lowerBound, upperBoundOperator, upperBound, precision, label) 
                : new NumericRange();

            return returnValue;
        }

        #endregion // Static Members

        #region DISCARDS



        //public NumericComparison GetBound(NumericRangeBoundType boundType)
        //{
        //    switch (boundType)
        //    {
        //        case NumericRangeBoundType.LowerBound:
        //            return this.LowerBound;
        //        case NumericRangeBoundType.UpperBound:
        //            return this.UpperBound;
        //        default:
        //            throw new ArgumentOutOfRangeException("boundType");
        //    }
        //}



        // Previous validation method called on Comparable implementation of "NumericComparison" objects. This has been replaced with a 
        // NumericRange-specific validation implementation

        //private void _validateProperties()
        //{
        //    if (_lowerBound.CompareTo(_upperBound, C_TOLERANCE, false) > 0)
        //        throw new ArgumentException("The upper bound of a range must be greater than, or equal to, the lower bound.");

        //    if ((_lowerBound.Operator != ComparisonOperator.GT) && (_lowerBound.Operator != ComparisonOperator.GTE))
        //        throw new ArgumentOutOfRangeException("lowerBoundOperator", "Lower Bound Operator must be either: GT or GTE");

        //    if ((_upperBound.Operator != ComparisonOperator.LT) && (_upperBound.Operator != ComparisonOperator.LTE))
        //        throw new ArgumentOutOfRangeException("upperBoundOperator", "Upper Bound Operator must be either: LT or LTE");

        //    //if ((_lowerBound.Operator == ComparisonOperator.NONE) && (_upperBound.Operator == ComparisonOperator.NONE))
        //    //    throw new Exception("Internal error. Both bounds are NONE");

        //    if ((_lowerBound.Operator == ComparisonOperator.EQ) || (_upperBound.Operator == ComparisonOperator.EQ))
        //        throw new Exception("Internal error. Bounds cannot use Equals operator");
        //}

        #endregion // DISCARDS
    }
}


