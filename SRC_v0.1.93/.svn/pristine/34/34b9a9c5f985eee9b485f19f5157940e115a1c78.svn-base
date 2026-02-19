using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Resolv.Extensions.System;

namespace ForeSite.Designer.ViewModel
{

    public static class Coordinate
    {
        /// <summary>
        /// Returns true if the pair of coordinates are "approximately equal" - based on the 
        /// ModelPoint tolerance for equality (ModelPoint.Tolerance)
        /// </summary>
        /// <param name="coordinate1"></param>
        /// <param name="coordinate2"></param>
        /// <param name="tolerance">Specifies the maximum "gap" between two coordinates in order for them to be considered "equal"</param>
        /// <returns></returns>
        public static bool AreEqual(double coordinate1, double coordinate2, double tolerance = ModelPoint.C_PRECISION)
        {
            return Math.Abs(coordinate1 - coordinate2) < tolerance;
        }


        public static int CompareToModelDimension(this double coordinate, double otherCoordinate, double tolerance = ModelPoint.C_PRECISION)
        {
            return (Math.Abs(coordinate - otherCoordinate) < tolerance) ? 
                0 : 
                coordinate.CompareTo(otherCoordinate);
        }


        ///// <summary>
        ///// Returns true if the specified coordinate is within the two values. It does not 
        ///// matter which of the test values is greater than the other.
        ///// </summary>
        ///// <param name="coordinate"></param>
        ///// <param name="testValue1"></param>
        ///// <param name="testValue2"></param>
        ///// <param name="tolerance">Specifies the maximum "gap" between two coordinates in order for them to be considered "equal"</param>
        ///// <param name="toleranceMode">
        ///// Specifies whether the tolerance will make this test more "inclusive" (allowing values 
        ///// slightly outside of the specified range to be considered "within") - or whether the 
        ///// tolerance will make the test less inclusive, excluding values slightly before they 
        ///// pass out of range
        ///// </param>
        ///// <returns></returns>
        //public static bool IsWithinCoordinates(this double coordinate, double testValue1, double testValue2, double tolerance = ModelPoint.C_TOLERANCE, ToleranceMode toleranceMode = ToleranceMode.Inclusive)
        //{
        //    var lowerBound = Math.Min(testValue1, testValue2);
        //    var upperBound = Math.Max(testValue1, testValue2);

        //    return IsBetweenCoordinates(coordinate, lowerBound, upperBound, toleranceMode);
        //}

        /// <summary>
        /// Returns true if the specified coordinate is within the specified bounds.
        /// </summary>
        /// <param name="coordinate"></param>
        /// <param name="lowerBound"></param>
        /// <param name="upperBound"></param>
        /// <param name="toleranceMode">
        /// Specifies whether the tolerance will make this test more "inclusive" (allowing values 
        /// slightly outside of the specified range to be considered "within") - or whether the 
        /// tolerance will make the test less inclusive, excluding values slightly before they 
        /// pass out of range
        /// </param>
        /// <returns></returns>
        public static bool IsBetweenModelDimension(this double coordinate, double lowerBound, double upperBound, ToleranceMode toleranceMode = ToleranceMode.Inclusive)
        {
            return coordinate.IsBetween(lowerBound, upperBound, ModelPoint.EqualityTolerance, toleranceMode);
        }


        public static bool IsLTModelDimension(this double coordinate, double coordinateToCompare)
        {
            return coordinate.IsLT(coordinateToCompare, ModelPoint.EqualityTolerance);
        }

        public static bool IsLTEModelDimension(this double coordinate, double coordinateToCompare)
        {
            return coordinate.IsLTE(coordinateToCompare, ModelPoint.EqualityTolerance);
        }

        public static bool IsGTModelDimension(this double coordinate, double coordinateToCompare)
        {
            return coordinate.IsGT(coordinateToCompare, ModelPoint.EqualityTolerance);
        }

        public static bool IsGTEModelDimension(this double coordinate, double coordinateToCompare)
        {
            return coordinate.IsGTE(coordinateToCompare, ModelPoint.EqualityTolerance);
        }

        /// <summary>
        /// Returns true if the value is within a range of the specified value (plus or minus a second value)
        /// </summary>
        /// <param name="coordinate"></param>
        /// <param name="comparissonValue"></param>
        /// <returns></returns>
        public static bool IsEqualToModelDimension(this double coordinate, double comparissonValue)
        {
            return coordinate.IsEQ(comparissonValue, ModelPoint.EqualityTolerance);
        }


        /// <summary>
        /// Returns TRUE if the specified value is a valid value for a Coordinate (i.e. not 
        /// infinite and not a NaN value)
        /// </summary>
        /// <param name="coordinate"></param>
        /// <returns></returns>
        public static bool IsValidCoordinate(this double coordinate)
        {
            return (
                !double.IsNaN(coordinate) 
                && !double.IsInfinity(coordinate) 
                && coordinate > double.MinValue + ModelPoint.EqualityTolerance
                && coordinate < double.MaxValue - ModelPoint.EqualityTolerance
            );
        }


        /// <summary>
        /// Throws an exception if the specified coordinate value is not valid
        /// </summary>
        /// <param name="coordinate"></param>
        /// <param name="argumentName">(Optional) Specifies the name of the coordinate argument (from the calling method) for the purposes of constructing an Exception</param>
        public static void ValidateCoordinate(double coordinate, string argumentName = "UNKNOWN")
        {
            if (IsValidCoordinate(coordinate)) return;

            throw new ArgumentException(String.Format("Coordinate \"{0}\" does not contain a valid value. Coordinates cannot be infinity or NaN", argumentName), argumentName);
        }

    }
}
