using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Resolv.CMF.Entities;
using Resolv.WPF.MVVM;

namespace Resolv.CMF.MVVM.Validation
{
    /// <summary>
    /// Provides methods to validate an Entity value and return error/warning messages 
    /// to a ViewModelErrorCollection
    /// </summary>
    public static class EntityValidation
    {
        public static readonly string ErrorCode_IsEmpty = "IsEmpty";
        public static readonly string ErrorCode_NonEntity = "NonEntity";

        public static bool Validate(ViewModelErrorCollection errors, string propertyName, object value, bool emptyIsAllowed = false)
        {
            bool isValid = true;

            // STEP 1: Ensure we have an errors collection for the specified property 
            //         (and have thus FLAGged that the property has begun validation)
                var propertyErrors = errors.GetOrCreateErrors(propertyName);
                propertyErrors.Clear();

            // STEP 2: Perform tests on value provided
                // TEST 1: Ensure value is provided
                if (value == null)
                {
                    if (emptyIsAllowed)
                        return true;

                    propertyErrors.Add(ErrorCode_IsEmpty, "This field is required. You must select an option");
                    return false;
                }

                // TEST 2: Ensure the value is an entity
                if (!(value is Entity))
                {
                    propertyErrors.Add(ErrorCode_NonEntity, "Internal Error: The selected value is not an Entity!");
                    return false;
                }

            // RETURN: TRUE if no tests failed
            return isValid;
        }
    }
}
