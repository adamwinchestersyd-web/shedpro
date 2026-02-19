using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Resolv.Extensions.System
{
    public static class IntegerExtensions
    {
        /// <summary>
        /// Returns true if the integer is within the two values. It does not 
        /// matter which of the test values is greater than the other.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="bound1"></param>
        /// <param name="bound2"></param>
        /// <param name="toleranceMode">
        /// Specifies whether the tolerance will make this test more "inclusive" (returning TRUE 
        /// if the value being tested is between, or equal to, either of the bounds) or whether 
        /// it is more "Exclusive" (returning TRUE only if the value being tested is between, but 
        /// NOT equal to, either of the bounds).
        /// </param>
        /// <returns></returns>
        public static bool IsWithin(this int value, int bound1, int bound2, ToleranceMode toleranceMode = ToleranceMode.Inclusive)
        {
            int lowerBound;
            int upperBound;
            if (bound1 > bound2)
            {
                upperBound = bound1;
                lowerBound = bound2;
            }
            else
            {
                upperBound = bound2;
                lowerBound = bound1;                
            }

            return IsBetween(value, lowerBound, upperBound, toleranceMode, false);
        }


        /// <summary>
        /// Returns true if the integer is within the lower and upper bounds. Note that for 
        /// the test to work, the lower bound MUST be equal to or less than the upper bound.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="lowerBound"></param>
        /// <param name="upperBound"></param>
        /// <param name="toleranceMode">
        /// Specifies whether the tolerance will make this test more "inclusive" (returning TRUE 
        /// if the value being tested is between, or equal to, either of the bounds) or whether 
        /// it is more "Exclusive" (returning TRUE only if the value being tested is between, but 
        /// NOT equal to, either of the bounds).
        /// </param>
        /// <returns></returns>
        public static bool IsBetween(this int value, int lowerBound, int upperBound, ToleranceMode toleranceMode = ToleranceMode.Inclusive, bool throwExceptionOnInvalidBounds = false)
        {
            if (throwExceptionOnInvalidBounds && (lowerBound > upperBound))
            {
                throw new ArgumentException("upperBound must be greater than or equal to lowerBound", "upperBound");
            }

            switch (toleranceMode)
            {
                case ToleranceMode.Inclusive:
                    return (value >= lowerBound) && (value <= upperBound);

                case ToleranceMode.Exclusive:
                    return (value > lowerBound) && (value < upperBound);

                default:
                    throw new ArgumentOutOfRangeException("toleranceMode");
            }
            
        }
    }
}
