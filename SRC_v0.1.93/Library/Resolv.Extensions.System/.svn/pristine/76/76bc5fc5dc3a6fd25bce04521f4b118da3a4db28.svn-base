using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace Resolv.Extensions.System
{
    /// <summary>
    /// Contains methods, and extension methods for converting types
    /// </summary>
    public static class Converters
    {
        #region Double Precision Numbers

        /// <summary>
        /// Attempts to convert a value to a double, returning TRUE if successful. A variety of 
        /// conversions will be attempted, beginning with a direct cast and finally a conversion 
        /// via the input object's string representation. For string parsing, thousands 
        /// separators and decimal points are allowed.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="result">Outputs either: the value converted to a double - or double.NaN</param>
        /// <param name="culture">Specifies the culture to use if it is necessary to parse the input value. If ommitted the application's current culture is used</param>
        /// <returns></returns>
        public static bool TryToDouble(object value, out double result, CultureInfo culture = null)
        {
            result = double.NaN;

            // STEP 1: Abort if input is null
                if (value == null)
                    return false;

            // STEP 2: Attempt a cast if possible
                if (value is double)
                {
                    result = (double)value;
                    return true;
                }

            // STEP 3: Attempt to parse the input value
                if (culture == null)
                    culture = CultureInfo.CurrentCulture;

                string valueString = value.ToString().Trim();

                return double.TryParse(
                    valueString,
                    NumberStyles.AllowThousands | NumberStyles.Float,
                    culture,
                    out result
                );
        }


        /// <summary>
        /// Attempts to cast, or parse the specified value as a double. Will silently 
        /// return the specified "failure default" value on failure, or the specified 
        /// "null default" value if the source value is null.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="nullValue"> </param>
        /// <param name="failureValue"></param>
        /// <returns></returns>
        public static double ToDouble(object value, double nullValue, double failureValue)
        {
            // STEP 1: Validate input
                if (value == null)
                    return nullValue;

            // STEP 2: Attempt cast
                double result;
                if (TryToDouble(value, out result))
                    return result;

            // Failure
            return failureValue;
        }


        /// <summary>
        /// Attempts to cast, or parse the specified value as a double. Throws an exception on failure.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static double ToDouble(object value)
        {
            if (value == null)
                throw new ArgumentNullException("value", "Cannot convert Null to double");

            double result;
            if (TryToDouble(value, out result))
                return result;

            throw new ArgumentException("Type Mismatch: Specified value could not be converted to Double");
        }

        #endregion // Double Precision Numbers


        #region 32 Bit Integers

        /// <summary>
        /// Attempts to convert a value to a 32bit integer, returning TRUE if successful. This method is 
        /// tolerant of decimal places and +/- signs.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="result"></param>
        /// <param name="culture"></param>
        /// <returns></returns>
        public static bool TryToInt32(object value, out int result, CultureInfo culture = null)
        {
            // Initialise result
            result = 0;

            // STEP 1: Abort if input is null
                if (value == null)
                    return false;

            // STEP 2: Attempt a cast if possible
                if (value is Int32 || value is Enum)
                {
                    result = (Int32)value;
                    return true;
                }

            // STEP 3: Attempt to parse the input value
                if (culture == null)
                    culture = CultureInfo.CurrentCulture;

                string valueString = value.ToString().Trim();

                return Int32.TryParse(
                    valueString, 
                    NumberStyles.AllowThousands | NumberStyles.Float, 
                    culture,
                    out result
                );
        }


        /// <summary>
        /// Attempts to cast, or parse the specified value as an Integer. Throws an exception on failure.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="culture">Optional CultureInfo. The system current culture will be used if this argument is ommited</param>
        /// <returns></returns>
        public static int ToInt32(object value, CultureInfo culture = null)
        {
            if (value == null)
                throw new ArgumentNullException("value", "Cannot convert Null to int32");

            int result;
            if (TryToInt32(value, out result))
                return result;

            throw new ArgumentException("Type Mismatch: Specified value could not be converted to Int32");
        }


        /// <summary>
        /// Attempts to cast, or parse the specified value as a 32bit integer. Will silently 
        /// return the specified "failure default" value on failure, or the specified 
        /// "null default" value if the source value is null.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="nullValue"> </param>
        /// <param name="failureValue"></param>
        /// <returns></returns>
        public static int ToInt32(object value, int nullValue, int failureValue)
        {
            // STEP 1: Validate input
                if (value == null)
                    return nullValue;

            // STEP 2: Attempt cast
                int result;
                if (TryToInt32(value, out result))
                    return result;

            // Failure
            return failureValue;
        }

        #endregion // 32 Bit Integers


        #region Guids

        /// <summary>
        /// Attempts to convert a value to a Guid, returning TRUE if successful.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="result"></param>
        /// <param name="nullValue"> </param>
        /// <param name="failureValue"></param>
        /// <returns></returns>
        public static bool TryToGuid(object value, out Guid result, Guid nullValue = new Guid(), Guid failureValue = new Guid())
        {
            // STEP 1: Abort if input is null
                if (value == null)
                {
                    result = nullValue;
                    return false;
                }

            // STEP 2: Attempt a cast if possible
                if (value is Guid)
                {
                    result = (Guid)value;
                    return true;
                }

            // STEP 3: Attempt to parse the input value
                string valueString = value.ToString().Trim();

                if (Guid.TryParse(valueString, out result))
                    return true;

            // RETURN: FAILURE
            result = failureValue;
            return false;                    
        }


        /// <summary>
        /// Attempts to cast, or parse the specified value as a Guid. Throws an exception on failure.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static Guid ToGuid(object value)
        {
            if (value == null)
                throw new ArgumentNullException("value", "Cannot convert Null to Guid");

            Guid result;
            if (TryToGuid(value, out result))
                return result;

            throw new ArgumentException("Type Mismatch: Specified value could not be converted to Guid");
        }


        /// <summary>
        /// Attempts to cast, or parse the specified value as a Guid. Will silently 
        /// return the "null default" value if the source value is null. Throws an 
        /// exception on a non-null illegal value.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="nullValue"> </param>
        /// <returns></returns>
        public static Guid ToGuid(object value, Guid nullValue)
        {
            // STEP 1: Validate input
                if (value == null)
                    return nullValue;

            // STEP 2: Attempt cast
                Guid result;
                if (TryToGuid(value, out result))
                    return result;

            // Failure
            throw new ArgumentException("Type Mismatch: Specified value could not be converted to Guid");
        }


        /// <summary>
        /// Attempts to cast, or parse the specified value as a Guid. Will silently 
        /// return the specified "failure default" value on failure, or the specified 
        /// "null default" value if the source value is null.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="nullValue"> </param>
        /// <param name="failureValue"></param>
        /// <returns></returns>
        public static Guid ToGuid(object value, Guid nullValue, Guid failureValue)
        {
            // Delegate top TryToGuid method
            Guid result;
            TryToGuid(value, out result, nullValue, failureValue);
            return result;
        }

        #endregion // Guids


        #region Boolean

        public static bool TryToBool(object value, out bool result)
        {
            // Initialise result
            result = false;

            // STEP 1: Validate input
                if (value == null)
                {
                    return false;
                }

            // STEP 2: Attempt cast
                if (value is bool)
                {
                    result = (bool)value;
                    return true;
                }

            // STEP 3: Attempt to convert by parsing
                string valueString = value.ToString();

                // 3a) Use .Net boolean parsing (convert "True" and "False" case-insensitive to bool)
                if (bool.TryParse(valueString, out result))
                    return true;

                // 3b) Consider 1 = true and 0 = false
                int resultInt;
                if (int.TryParse(valueString, out resultInt))
                {
                    switch (resultInt)
                    {
                        case 1:
                            result = true;
                            return true;
                        case 0:
                            result = false;
                            return true;
                    }
                }

            // STEP 4: All conversion methods failed. Throw exception
            return false;
        }


        /// <summary>
        /// Attempts to cast, or parse the specified value as a boolean. Throws an exception on failure.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static bool ToBool(object value)
        {
            // STEP 1: Validate input
                if (value == null)
                    throw new ArgumentNullException("value", "Cannot convert null to bool");

            // STEP 2: Delegate to conversion method
                bool result;
                if (TryToBool(value, out result))
                    return result;

            // STEP 4: All conversion methods failed. Throw exception
                throw new ArgumentException("Type Mismatch: Specified value could not be converted to Boolean");

        }

        /// <summary>
        /// Attempts to cast, or parse the specified value as a double. Will silently 
        /// return the specified "failure default" value on failure, or the specified 
        /// "null default" value if the source value is null.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="nullValue"> </param>
        /// <param name="failureValue"></param>
        /// <returns></returns>
        public static bool ToBool(object value, bool nullValue, bool failureValue)
        {
            // STEP 1: Validate input
                if (value == null)
                    return nullValue;

            // STEP 2: Attempt cast
                bool result;
                if (TryToBool(value, out result))
                    return result;

            // Failure
            return failureValue;
        }


        public static bool? ToNullableBool(object value, bool? failureValue = null)
        {
            if (value == null)
                return null;

            var valueNative = value as bool?;
            if (valueNative != null)
                return valueNative;

            bool resultBool;
            if (!TryToBool(value, out resultBool))
            {
                return failureValue;
            }

            return resultBool;
        }

        #endregion // Boolean




        #region Generic Cast Method

        /// <summary>
        /// Attempts to cast the specified object to a particular type, throwing 
        /// a descriptive error if the cast fails.
        /// </summary>
        /// <typeparam name="T">The type of object to cast to</typeparam>
        /// <param name="source">The source object</param>
        /// <param name="ensureNonNull">If set to TRUE then a non-null result is guaranteed. 
        /// If the source object is null then an exception will be thrown. If set to FALSE a 
        /// null source will yield a null result.</param>
        /// <returns></returns>
        public static T CastTo<T>(object source, bool ensureNonNull = true)
            where T : class
        {
            return DoCastTo<T>(
                source,
                null,
                ensureNonNull
            );
        }


        /// <summary>
        /// Attempts to cast the specified object to a particular type, throwing 
        /// a descriptive error (using the specified message template) if the cast fails.
        /// </summary>
        /// <typeparam name="T">The type of object to cast to</typeparam>
        /// <param name="source">The source object</param>
        /// <param name="exceptionTemplate">An error message to use in the thrown exception if the value cannot be converted, or is null (and nulls are not allowed). The error message can contain format tokens {0} = Expected Type Name and {1} = Type name encountered (or "NULL")</param>
        /// <param name="ensureNonNull">If set to TRUE then a non-null result is guaranteed. 
        /// If the source object is null then an exception will be thrown. If set to FALSE a 
        /// null source will yield a null result.</param>
        /// <returns></returns>
        public static T CastTo<T>(object source, string exceptionTemplate, bool ensureNonNull = true)
            where T : class
        {
            return DoCastTo<T>(
                source,
                exceptionTemplate,
                ensureNonNull
            );
        }



        private static T DoCastTo<T>(object source, string exceptionTemplate, bool ensureNonNull)
            where T : class
        {
            // STEP 1: RETURN NULL if input is NULL and null result is allowed
                if ((source == null) && (!ensureNonNull))
                        return null;

            // STEP 2: Attempt cast and RETURN result if non-null
                var result = source as T;
                if (result != null)
                    return result;

            // STEP 3: Prepare null input, or type mismatch exception
                // 3a) Default exception template
                if (String.IsNullOrEmpty(exceptionTemplate))
                    exceptionTemplate = "Unexpected object type received. Was expecting an object derived from \"{0}\" but got \"{1}\"";

                // 3b) THROW exception for type mismatch
                    if (source != null)
                        throw new Exception(String.Format(exceptionTemplate, typeof(T).Name, source.GetType().Name));

                // 3c) THROW null exception
                    throw new ArgumentNullException(String.Format(exceptionTemplate, typeof(T).Name, "NULL"));
        }

        #endregion // Generic Cast Method









    }
}
