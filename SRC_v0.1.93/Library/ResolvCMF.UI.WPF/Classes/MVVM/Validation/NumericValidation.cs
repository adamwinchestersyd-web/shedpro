using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using Resolv.CMF.Schema.DataTypes;
using Resolv.Extensions.System;
using Resolv.WPF.MVVM;

namespace Resolv.CMF.MVVM.Validation
{
    public static class NumericValidation
    {

        public static readonly string ErrorCode_NoValueAllowed = "NoValueAllowed";

        public static bool Validate(ViewModelErrorCollection errors, string propertyName, object value, NumericRange validValues = new NumericRange(), bool emptyIsAllowed = false, bool fractionIsAllowed = false, CultureInfo cultureInfo = null)
        {
            // STEP 1: Perform base tests
                if (!Resolv.WPF.MVVM.Validation.NumericValidation.Validate(errors, propertyName, value, emptyIsAllowed, fractionIsAllowed, double.NaN, double.NaN, cultureInfo))
                    return false;

            // STEP 2: Ensure we have an errors collection for the specified property 
            //         (and have thus FLAGged that the property has begun validation)
                var propertyErrors = errors.GetOrCreateErrors(propertyName);
                propertyErrors.Clear();

            // STEP 3: Ensure number is in range
                if (!validValues.IsOpenRange)
                {
                    if (validValues.IsNullRange)
                    {
                        propertyErrors.Add(ErrorCode_NoValueAllowed, "This field will not allow any value. You must leave it blank");
                        return false;
                    }

                    MessageCollection messages = null;
                    var valueNative = Converters.ToDouble(value);
                    if (!validValues.Contains(valueNative, ref messages))
                    {
                        propertyErrors.Add(messages);
                        return false;
                    }
                }

            // RETURN: TRUE if no tests failed
            return true;
        }



        public static bool Validate(ViewModelErrorCollection errors, string propertyName, object value, IEnumerable<NumericRange> validValues, bool emptyIsAllowed = false, bool fractionIsAllowed = false, CultureInfo cultureInfo = null)
        {
            // STEP 1: Perform base tests
                if (!Resolv.WPF.MVVM.Validation.NumericValidation.Validate(errors, propertyName, value, emptyIsAllowed, fractionIsAllowed, double.NaN, double.NaN, cultureInfo))
                {
                    return false;
                }

            // STEP 2: Ensure we have an errors collection for the specified property 
            //         (and have thus FLAGged that the property has begun validation)
                var propertyErrors = errors.GetOrCreateErrors(propertyName);
                propertyErrors.Clear();

            // STEP 3: Ensure number is in range
                int validRanges = 0;
                if (validValues != null)
                {
                    foreach (var validValueRange in validValues)
                    {
                        if (validValueRange.IsOpenRange || validValueRange.IsNullRange)
                            continue;

                        validRanges++;

                        var valueNative = Converters.ToDouble(value);
                        if (validValueRange.Contains(valueNative))
                        {
                            return true;
                        }
                    }
                }


            if (validRanges == 0)
            {
                propertyErrors.Add(ErrorCode_NoValueAllowed, "This field will not allow any value. You must leave it blank");
            }
            else
            {
                propertyErrors.Add(Resolv.WPF.MVVM.Validation.NumericValidation.ErrorCode_OutOfRange, "Please enter a valid value.");
            }

            // RETURN: TRUE if no tests failed
            return false;
        }




        private static void Add(this ViewModelPropertyErrors viewModelPropertyErrors, MessageCollection messages)
        {
            if (messages == null)
                return;

            foreach (var message in messages)
            {
                if (message.Type == MessageType.Information)
                    continue;

                string description = (!String.IsNullOrEmpty(message.Title)) 
                    ? message.Title 
                    : message.Description;

                if (String.IsNullOrEmpty(description))
                    continue;

                viewModelPropertyErrors.Add(message.Code, description);
            }
        }
    }
}
