using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace Resolv.WPF.MVVM.Validation
{
    public static class NumericValidation
    {
        public static readonly string ErrorCode_OutOfRange = "OutOfRange";
        public static readonly string ErrorCode_NumberContainsFraction = "NumberContainsFraction";
        public static readonly string ErrorCode_NotANumber = "NotANumber";
        public static readonly string ErrorCode_IsEmpty = "IsEmpty";


        public static bool Validate(ViewModelErrorCollection errors, string propertyName, object value, bool emptyIsAllowed = false, bool fractionIsAllowed = false, double minimumValue = double.NaN, double maximumValue = double.NaN, CultureInfo cultureInfo = null)
        {
            bool isValid = true;

            // STEP 1: Ensure we have an errors collection for the specified property 
            //         (and have thus FLAGged that the property has begun validation)
                var propertyErrors = errors.GetOrCreateErrors(propertyName);
                propertyErrors.Clear();

            // STEP 2: Perform validation tests on the value provided
                // TEST 1: Ensure value is provided
                if (value == null || value.ToString().Length == 0)
                {
                    if (emptyIsAllowed)
                        return true;

                    propertyErrors.Add(ErrorCode_IsEmpty, "This field is required. You must enter a number");
                    return false;
                }

                // TEST 2: Ensure value is a valid number
                double d;
                if (!Double.TryParse(value.ToString(), out d))
                {
                    propertyErrors.Add(ErrorCode_NotANumber, "You must enter a valid number");
                    return false;
                }

                // TEST 3: Ensure value is a whole number
                if (!fractionIsAllowed && ((d % 1) > 0.0000001))
                {
                    propertyErrors.Add(ErrorCode_NumberContainsFraction, "You must enter whole numbers only. Fractions are not allowed.");
                    isValid = false;
                }

                // TEST 4: Ensure number is in range
                if ((!double.IsNaN(maximumValue) && d > maximumValue) || (!double.IsNaN(minimumValue) && d < minimumValue))
                {
                    propertyErrors.Add(Validate_GetOutOfRangeError(d, minimumValue, maximumValue, emptyIsAllowed, fractionIsAllowed, cultureInfo));
                    isValid = false;
                }

            // RETURN: TRUE if no tests failed
            return isValid;
        }

        private static ViewModelPropertyError Validate_GetOutOfRangeError(double value, double minimumValue, double maximumValue, bool emptyIsAllowed, bool fractionIsAllowed, CultureInfo cultureInfo)
        {
            if (double.IsNaN(maximumValue) && double.IsNaN(minimumValue))
                throw new InvalidOperationException("Cannot build an Out of Range validation message. There are no minimum or maximum values set for the Validation Rule");

            if (double.IsNaN(minimumValue))
                return new ViewModelPropertyError(ErrorCode_OutOfRange, String.Format("You must enter a number less than {0}", Validate_GetFormattedNumber(maximumValue, fractionIsAllowed, cultureInfo)));

            if (double.IsNaN(maximumValue))
                return new ViewModelPropertyError(ErrorCode_OutOfRange, String.Format("You must enter a number greater than {0}", Validate_GetFormattedNumber(minimumValue, fractionIsAllowed, cultureInfo)));

            return new ViewModelPropertyError(ErrorCode_OutOfRange, String.Format("You must enter a number between {0} and {1}", Validate_GetFormattedNumber(minimumValue, fractionIsAllowed, cultureInfo), Validate_GetFormattedNumber(maximumValue, fractionIsAllowed, cultureInfo)));
        }

        private static string Validate_GetFormattedNumber(double value, bool fractionIsAllowed, CultureInfo cultureInfo)
        {
            return (fractionIsAllowed) ?
                value.ToString("N", cultureInfo) :
                value.ToString("N0", cultureInfo);
        }
    }
}
