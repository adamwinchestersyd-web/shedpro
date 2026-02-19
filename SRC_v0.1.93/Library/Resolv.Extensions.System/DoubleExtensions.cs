using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Resolv.Extensions.System
{
    public enum ToleranceMode
    {
        /// <summary>
        /// Tolerance will be used in such a way as to favour "including" values 
        /// (returning true for tests) where there is doubt
        /// </summary>
        Inclusive = 1,

        /// <summary>
        /// Tolerance will be used in such a way as to favour "excluding" values 
        /// (returning false for tests) where there is doubt
        /// </summary>
        Exclusive = 2
    }

    public static class ToleranceModeExtensions
    {
        public static ToleranceMode Inverse(this ToleranceMode toleranceMode)
        {
            switch (toleranceMode)
            {
                case ToleranceMode.Inclusive:
                    return ToleranceMode.Exclusive;
                case ToleranceMode.Exclusive:
                    return ToleranceMode.Inclusive;
                default:
                    throw new ArgumentOutOfRangeException("toleranceMode", "Invalid tolerance mode. Cannot get inverse!");
            }
        }

        public static bool IsValid(this ToleranceMode toleranceMode)
        {
            return (toleranceMode == ToleranceMode.Inclusive || toleranceMode == ToleranceMode.Exclusive);
        }
    }





    public static class DoubleExtensions
    {
        public static bool AreEQ(double? number1, double? number2, double tolerancePlusMinus, bool treatNullsAsEqual = true)
        {
            if (number1 == null && number2 == null)
            {
                return treatNullsAsEqual;
            }
            if (number1 == null || number2 == null)
            {
                return false;
            }

            return number1.Value.IsEQ(number2.Value, tolerancePlusMinus);
        }


        /// <summary>
        /// "Snaps" a double floating point number to a specified incremental "precision", always moving it towards a smaller number 
        /// (e.g. precision of 1.0 used on -0.2 will yield -1.0, or used on +0.2 will yield 0.0).
        /// </summary>
        /// <param name="value"></param>
        /// <param name="precision">A power of two is recommended for this value</param>
        /// <returns></returns>
        public static double ToPrecisionOf(this double value, double precision)
        {
            // Validate Precision (can it be expressed within 15 significant digts 
            // of the value being "snapped" to that precision).
            ValidatePrecision(value, precision);

            return Math.Floor(value / precision) * precision;
        }



        /// <summary>
        /// Returns TRUE if the (double) value can be expressed to the specified precision. This depends on 
        /// whether the precision and the value being expressed can be expressed within the same 
        /// 15 significant (decimal) digits.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="precision"></param>
        /// <param name="zeroPrecisionIsAllowed">If set to FALSE then a precision of zero will be treated as invalid</param>
        /// <returns></returns>
        public static bool IsValidPrecision(this double value, double precision, bool zeroPrecisionIsAllowed = true)
        {
            // STEP 1: Allow for "disabled precision" of exactly zero, if the caller considers this allowable
                if (precision.Equals(0.0))
                {
                    return zeroPrecisionIsAllowed;
                }

            // STEP 2: Handle special-case values
                if (precision < 0.0)
                {
                    return false;
                }

                if (double.IsInfinity(value) || double.IsNaN(value) || value == double.MaxValue || value == double.MinValue || Math.Abs(value - double.MaxValue) <= precision || Math.Abs(value - double.MinValue) <= precision)
                {
                    return true;
                }

            // Validate Precision (can it be expressed within 15 significant digts 
            // of the value being "snapped" to that precision).
            return Math.Abs(value * Math.Pow(10, -15)) < precision;    // double floating point numbers allow for 15 significant base-10 digits.
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <param name="precision"></param>
        /// <param name="zeroPrecisionIsAllowed"></param>
        public static void ValidatePrecision(this double value, double precision, bool zeroPrecisionIsAllowed = true)
        {
            // STEP 1: Throw meaningful error messages for certain conditions
                if (precision == 0.0 && !zeroPrecisionIsAllowed)
                {
                    throw new ArgumentOutOfRangeException(nameof(precision), String.Format("A non-zero precision is required for the floating point test on the number {0:N}!", value));
                }


            // STEP 2: Validate Precision (can it be expressed within 15 significant digts 
            //         of the value being "snapped" to that precision).
                if (!IsValidPrecision(value, precision, zeroPrecisionIsAllowed))    // double floating point numbers allow for 15 significant base-10 digits.
                {
                        throw new ArgumentOutOfRangeException(nameof(precision), String.Format("Specified precision ({0:N}) is too small (precise) to be used with the (signficantly larger) value being rounded ({1:N})!", precision, value));
                }

            // Precision is valid. Return without raising an exception
        }



        ///// <summary>
        ///// Returns true if the pair of coordinates are "approximately equal" - based on the 
        ///// ModelPoint tolerance for equality (ModelPoint.Tolerance)
        ///// </summary>
        ///// <param name="thisValue"></param>
        ///// <param name="value"></param>
        ///// <param name="tolerance">Specifies the maximum "gap" between two coordinates in order for them to be considered "equal"</param>
        ///// <returns></returns>
        //public static bool IsEqual(this double thisValue, double value, double tolerance)
        //{
        //    return Math.Abs(thisValue - value) < tolerance;
        //}

        /// <summary>
        /// Returns true if the specified coordinate is within the two values. It does not 
        /// matter which of the test values is greater than the other.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="bound1"></param>
        /// <param name="bound2"></param>
        /// <param name="tolerance">Specifies the maximum variance (plus or minus) between the value and either of the two 
        /// bounds in order for them to be considered "equal"</param>
        /// <param name="toleranceMode">"Inclusive" will perform the equivalent of a "value LTE upper AND value GTE upper" comparison, whereas 
        /// "Exclusive" will not include the "plusminus" range around each of the bounds (performing a "value 
        /// LT upper AND value GT lower" comparison)
        /// </param>
        /// <returns></returns>
        public static bool IsWithin(this double value, double bound1, double bound2, double tolerance, ToleranceMode toleranceMode = ToleranceMode.Inclusive)
        {
            var lowerBound = Math.Min(bound1, bound2);
            var upperBound = Math.Max(bound1, bound2);

            return IsBetween(value, lowerBound, upperBound, tolerance, toleranceMode);
        }

        /// <summary>
        /// Returns true if the specified coordinate is within the specified bounds.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="lowerBound"></param>
        /// <param name="upperBound"></param>
        /// <param name="tolerance">Specifies the maximum "gap" between two coordinates in order for them to be considered "equal"</param>
        /// <param name="toleranceMode">"Inclusive" will perform the equivalent of a "value LTE upper AND value GTE upper" comparison, whereas 
        /// "Exclusive" will not include the "plusminus" range around each of the bounds (performing a "value LT upper AND value GT lower" 
        /// comparison)
        /// </param>
        /// <returns></returns>
        public static bool IsBetween(this double value, double lowerBound, double upperBound, double tolerance, ToleranceMode toleranceMode = ToleranceMode.Inclusive)
        {
            switch (toleranceMode)
            {
                case ToleranceMode.Inclusive:
                    return
                        value >= (lowerBound - tolerance)
                        && value <= (upperBound + tolerance);

                case ToleranceMode.Exclusive:
                    return
                        value > lowerBound + tolerance
                        && value < upperBound - tolerance;

                default:
                    throw new ArgumentOutOfRangeException(nameof(toleranceMode));
            }
        }



        /// <summary>
        /// Returns true if the value is "equal" to a second double-precision floating point value - within an 
        /// allowable tolerance between the two values. 
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparisonValue"></param>
        /// <param name="tolerancePlusMinus">The tolerance runs both ways, so - for example - with a tolerance of 1.0, a test value of 2 would be considered "equal" to any value between (and including) 1 and 3.</param>
        /// <returns></returns>
        public static bool IsEQ(this double value, double comparisonValue, double tolerancePlusMinus)
        {
            // STEP 1: Handle case where values are Infinities (then epsilon check does not work).
                // ReSharper disable once CompareOfFloatsByEqualityOperator
                if (value == comparisonValue) return true;

                // NOTE: The Equality operator considers two NaN values to be unequal to one another.

            // STEP 2: 
                return Math.Abs(value - comparisonValue) <= tolerancePlusMinus;
                // Same as return (value >= comparisonValue - tolerancePlusMinus) && (value <= comparisonValue + tolerancePlusMinus);


            // NOTE: Fixed tolerances (or epsilons) can fail when comparing two very large numbers, or a large number 
            //       with a small number. Here is an example of a scaling "epsilon" from Silverlgiht control kit:
            //// This computes (|value1-value2| / (|value1| + |value2| + 10.0)) < DBL_EPSILON
            //double eps = (Math.Abs(value1) + Math.Abs(value2) + 10.0) * DBL_EPSILON;
            //double delta = value1 - value2;
            //return (-eps < delta) && (eps > delta);
        }

        public static bool IsLTE(this double value, double comparisonValue, double tolerancePlusMinus)   // Default was ToleranceMode toleranceMode = ToleranceMode.Inclusive
        {
            return value <= comparisonValue + tolerancePlusMinus;
        }

        public static bool IsLT(this double value, double comparisonValue, double tolerancePlusMinus)
        {
            return value < comparisonValue - tolerancePlusMinus;
        }




        public static bool IsGTE(this double value, double comparisonValue, double tolerancePlusMinus)
        {
            return value >= comparisonValue - tolerancePlusMinus;
        }

        public static bool IsGT(this double value, double comparisonValue, double tolerancePlusMinus)
        {
            return value > comparisonValue + tolerancePlusMinus;
        }


        /// <summary>
        /// Compares the double value to a range of values, returning 0 if the value is within the range, or 
        /// -1 or +1 if it is entirely below, or above the range respecitively. 
        /// 
        /// The toleranceMode is with respect to matching values *inside* the range (i.e. a toleranceMode of 
        /// Inclusive will favour matching values inside the range and return 0 ahead of -1 or +1 when the 
        /// value iswithin the tolerance amount of one range endpoints)
        /// </summary>
        /// <param name="value"></param>
        /// <param name="rangeMinimum"></param>
        /// <param name="rangeMaximum"></param>
        /// <param name="tolerance"></param>
        /// <param name="toleranceMode"></param>
        /// <returns></returns>
        public static int CompareToRange(this double value, double rangeMinimum, double rangeMaximum, double tolerance, ToleranceMode toleranceMode = ToleranceMode.Inclusive)
        {
            switch (toleranceMode)
            {
                case ToleranceMode.Inclusive:
                    {
                        // Test whether value is below minimum, wholly outside of the range
                        if (value.IsLT(rangeMinimum, tolerance))
                            return -1;

                        // Test whether value is above maxium, wholly outside of the range
                        if (value.IsGT(rangeMaximum, tolerance))
                            return 1;

                        // Value is within range, including the endpoints
                        return 0;
                    }

                case ToleranceMode.Exclusive:
                    {
                        // Test whether value is below minimum, or "at" the minimum
                        if (value.IsLTE(rangeMinimum, tolerance))
                            return -1;

                        // Test whether value is above maxium, or "at" the maximum
                        if (value.IsGTE(rangeMaximum, tolerance))
                            return 1;

                        // Value is within range, inside the endpoints
                        return 0;
                    }

                default:
                    throw new ArgumentOutOfRangeException(nameof(toleranceMode));
            }
        }

        /// <summary>
        /// Returns a value closest to this value which is inside the specified range
        /// </summary>
        /// <param name="value"></param>
        /// <param name="minimumValue"></param>
        /// <param name="maximumValue"></param>
        /// <returns></returns>
        public static double ConstrainTo(this double value, double minimumValue, double maximumValue)
        {
            if (!double.IsNaN(minimumValue) && value < minimumValue)
                return minimumValue;

            if (!double.IsNaN(maximumValue) && value > maximumValue)
                return maximumValue;

            return value;
        }

    }
}
