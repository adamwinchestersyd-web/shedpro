using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Resolv.Extensions.System
{
    #region Supporting Types

    [Flags]
    public enum StringEnd : int
    {
        UNSPECIFIED = 0,
        Start = 1,
        End = 2,
        BothEnds = 3
    }

    #endregion Supporting Types

    public static class StringExtensions
    {
        public static MemoryStream ToMemoryStream(this string value, Encoding encoding)
        {
            // STEP 1: Validate arguments
                if (encoding == null)
                {
                    throw new ArgumentNullException(nameof(encoding), "ToMemoryStream(encoding) must be called with a valid encoding (e.g. Encoding.UTF8");
                }
                
            // STEP 2: Wrap string with MemoryStream
                return new MemoryStream(encoding.GetBytes(value ?? ""));
        }

        public static MemoryStream ToMemoryStreamUTF8(this string value)
        {
            return ToMemoryStream(value, Encoding.UTF8);
        }


        public static bool IsNumeric(this string input, int substringStartIndex, int substringLength)
        {
            return IsNumeric(input.Substring(substringStartIndex, substringLength));
        }

        public static bool IsNumeric(this string input)
        {
            double result;
            return double.TryParse(input, out result);
        }


        /// <summary>
        /// Enhanced version of .Net String.Replace() method, which accepts a StringComparison 
        /// argument that allows for - among other things - case-insensitive replacements.
        /// </summary>
        /// <param name="source">String to search for replacement text</param>
        /// <param name="oldString"></param>
        /// <param name="newString"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public static string Replace(this string source, string oldString, string newString, StringComparison comparison)
        {
            int index = source.IndexOf(oldString, comparison);

            while (index > -1)
            {
                source = source.Remove(index, oldString.Length);
                source = source.Insert(index, newString);

                index = source.IndexOf(oldString, index + newString.Length, comparison);
            }

            return source;
        }


        /// <summary>
        /// Trims whitespace from the specified end(s) of the string
        /// </summary>
        /// <param name="str"></param>
        /// <param name="end"></param>
        /// <returns></returns>
        public static string Trim(this string str, StringEnd end)
        {
            if (str == null)
            {
                return null;
            }

            switch (end)
            {
                case StringEnd.Start:
                    return str.TrimStart();

                case StringEnd.End:
                    return str.TrimEnd();

                case StringEnd.BothEnds:
                    return str.Trim();

                default:
                    throw new ArgumentOutOfRangeException(nameof(end), String.Format("Invalid value ({0}) for StringEnd", (int)end));
            }
        }


        /// <summary>
        /// Trim the specified end(s) of the string, ensuring a non-null string is returned. 
        /// <para>Coallesced values may be subjected to the Trim procedure if they come from 
        /// a non-trusted source (e.g. user input)</para>
        /// </summary>
        /// <param name="str"></param>
        /// <param name="defaultValue"></param>
        /// <param name="end"></param>
        /// <param name="coallesceEmptyString"></param>
        /// <returns></returns>
        public static string CoallesceAndTrim(this string str, string defaultValue = "", StringEnd end = StringEnd.BothEnds, bool coallesceEmptyString = false, bool trimDefaultValue = true)
        {
            // STEP 1: Validate args
                if (defaultValue == null)
                {
                    throw new ArgumentNullException(nameof(defaultValue));
                }

            // STEP 2: Apply default value to null and/or empty strings
                if (str == null || (coallesceEmptyString && (str.Length == 0)))
                {
                    // 1a) Apply default value
                        str = defaultValue;

                    // 1b) Shortcut: RETURN default value immediately if no further processing 
                    //     is to be performed
                        if (!trimDefaultValue)
                        {
                            return str;
                        }
                }

            // STEP 3: ABORT if nothing to do
                if (str.Length == 0)
                {
                    return str;
                }

            // STEP 3: Perform Trim on specified end(s)
                return str.Trim(end);
        }



        /// <summary>
        /// Removes the specified substring from the beginning of a string, if it is present. 
        /// </summary>
        /// <param name="value"></param>
        /// <param name="substring"></param>
        /// <param name="trimWhitespace"> </param>
        /// <param name="comparison"> </param>
        /// <returns></returns>
        [Obsolete("Method has been renamed to StripStart (and TryStripStart). Call one of those methods instead!")]
        public static string TrimSubstringStart(this string value, string substring, bool trimWhitespace = true, StringComparison comparison = StringComparison.OrdinalIgnoreCase)
        {
            return StripStart(value, substring, trimWhitespace, comparison);
        }



        /// <summary>
        /// Removes the specified "prefix" from the beginning of a string, if it is present. 
        /// </summary>
        /// <param name="value"></param>
        /// <param name="prefix"></param>
        /// <param name="ignoreSurroundingWhitespace"> </param>
        /// <param name="comparison"> </param>
        /// <returns></returns>
        public static string StripStart(this string value, string prefix, bool ignoreSurroundingWhitespace = true, StringComparison comparison = StringComparison.OrdinalIgnoreCase)
        {
            string resultValue;
            return TryStripStart(value, prefix, out resultValue, ignoreSurroundingWhitespace, comparison) 
                ? resultValue 
                : value;
        }


        /// <summary>
        /// Removes the specified "prefix" from the beginning of a string, if it is present. 
        /// 
        /// Returns TRUE if the prefix was matched and removed, or FALSE if the string did not 
        /// start with the specified prefix (and was not modified to produce valueResult)
        /// </summary>
        /// <param name="value"></param>
        /// <param name="prefix"></param>
        /// <param name="resultValue"></param>
        /// <param name="ignoreSurroundingWhitespace"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public static bool TryStripStart(this string value, string prefix, out string resultValue, bool ignoreSurroundingWhitespace = true, StringComparison comparison = StringComparison.OrdinalIgnoreCase)
        {
            if (string.IsNullOrEmpty(value))
            {
                resultValue = value;
                return false;
            }

            if (ignoreSurroundingWhitespace)
            {
                value = value.TrimStart();
            }

            if (string.IsNullOrEmpty(prefix) || (value.Length < prefix.Length))
            {
                // Substring is either empty, or defintely cannot be found in the target string
                resultValue = value;
                return false;
            }
            
            if (value.Substring(0, prefix.Length).Equals(prefix, comparison))
            {
                resultValue = value.Substring(prefix.Length, value.Length - prefix.Length);
                return true;
            }

            resultValue = value;
            return false;
        }




        /// <summary>
        /// Ensure that the specified string ends with a specified sequence of characters
        /// </summary>
        /// <param name="value"></param>
        /// <param name="suffix"></param>
        /// <param name="comparison"></param>
        /// <returns></returns>
        public static string EnsureEnd(this string value, string suffix, StringComparison comparison = StringComparison.OrdinalIgnoreCase)
        {
            string resultValue;
            return TrySetEnd(value, suffix, out resultValue, comparison)
                ? resultValue
                : value;
        }

        /// <summary>
        /// Attempt to set the end sequence of characters of a string. If 
        /// the string does not already end with the specified sequence 
        /// of characters, then they will be appended.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="suffix"></param>
        /// <param name="resultValue"></param>
        /// <param name="comparison"></param>
        /// <returns>TRUE if the specified sequence of characters was appended 
        /// to the string. FALSE if the string alredy ended with the characters 
        /// and it was not necessary to append anything</returns>
        public static bool TrySetEnd(this string value, string suffix, out string resultValue, StringComparison comparison = StringComparison.OrdinalIgnoreCase)
        {
            // STEP 1: Check for input strings that could not possibly already contain the suffix
                if (String.IsNullOrEmpty(suffix))
                {
                    resultValue = value;
                    return false;       // RETURN: Value not modified
                }

                
            // STEP 2: Check for suffix existing in string
                if (!String.IsNullOrEmpty(value) && (value.Length >= suffix.Length))
                {
                    // Pre-conditions for (possibly) finding substring met. Proceed 
                    // with test...
                    if (value.Right(suffix.Length).Equals(suffix, comparison))
                    {
                        // String is already suffixed with specified value. NOTHING TO DO
                        resultValue = value;
                        return false; // RETURN: Value not modified
                    }
                }

            // STEP 3: Append suffix to string that does not already end with the suffix
                resultValue = String.Concat(value, suffix);
                return true; // RETURN: Value modified
        }



        public static string StripEnd(this string value, string suffix, bool ignoreSurroundingWhitespace = true, StringComparison comparison = StringComparison.OrdinalIgnoreCase)
        {
            string resultValue;
            return TryStripEnd(value, suffix, out resultValue, ignoreSurroundingWhitespace, comparison)
                ? resultValue
                : value;
        }



        public static bool TryStripEnd(this string value, string suffix, out string resultValue, bool ignoreSurroundingWhitespace = true, StringComparison comparison = StringComparison.OrdinalIgnoreCase)
        {
            if (string.IsNullOrEmpty(value))
            {
                resultValue = value;
                return false;
            }

            if (ignoreSurroundingWhitespace)
            {
                value = value.TrimEnd();
            }

            if (string.IsNullOrEmpty(suffix) || (value.Length < suffix.Length))
            {
                // Substring is either empty, or defintely cannot be found in the target string
                resultValue = value;
                return false;
            }

            
            if (value.Right(suffix.Length).Equals(suffix, comparison))
            {
                resultValue = value.Substring(0, value.Length - suffix.Length);
                return true;
            }

            resultValue = value;
            return false;
        }



        public static string Left(this string value, int length)
        {
            if (String.IsNullOrEmpty(value) || length <= 0)
            {
                return "";
            }

            if (length > value.Length)
            {
                length = value.Length;
            }

            return value.Substring(0, length);
        }


        public static string Right(this string value, int length)
        {
            if (String.IsNullOrEmpty(value) || length <= 0)
            {
                return "";
            }

            if (length > value.Length)
            {
                length = value.Length;
            }

            return value.Substring(value.Length - length, length);
        }


        /// <summary>
        /// Truncates a string if it is longer than the specified maximum length and appends 
        /// specified "elipsis" string
        /// </summary>
        /// <param name="value"></param>
        /// <param name="maximumLength"></param>
        /// <param name="elipsis"></param>
        /// <returns></returns>
        public static string Truncate(this string value, int maximumLength, string elipsis = "...")
        {
            if (string.IsNullOrEmpty(value))
                return value;

            if (value.Length > maximumLength)
            {
                value = String.Concat(value.Substring(0, maximumLength), elipsis);
            }

            return value;
        }


        /// <summary>
        /// Alternative syntax to String.Format(string, args) 
        /// </summary>
        /// <param name="format"></param>
        /// <param name="args"></param>
        /// <returns></returns>
        public static string FormatUsing(this string format, params object[] args)
        {
            // STEP 1: Do not perform token replacement if it is not necessary
                if (String.IsNullOrWhiteSpace(format) || args == null || args.Length == 0)
                {
                    // RETURN: The original string instance
                    return format;
                }

            // STEP 2: Perform String.Format() token replacement
                // RETURN: A new string
                return String.Format(format, args);
        }

        /// <summary>
        /// Alternative syntax to String.Format(string, args) 
        /// </summary>
        /// <param name="format"></param>
        /// <param name="provider"></param>
        /// <param name="args"></param>
        /// <returns></returns>
        public static string FormatUsing(this string format, IFormatProvider provider, params object[] args)
        {
            // STEP 1: Do not perform token replacement if it is not necessary
                if (String.IsNullOrWhiteSpace(format) || args == null || args.Length == 0)
                {
                    // RETURN: The original string instance
                    return format;
                }

            // STEP 2: Perform String.Format() token replacement
                // RETURN: A new string
                return String.Format(format, provider, args);
        }


        /// <summary>
        /// Shorthand syntax for providing a default value for a string.
        /// <para>
        /// Usage:
        /// 
        /// string defaultedValue = inputString.Or("Nothing was entered", treatWhitespaceAsEmpty: true);
        /// 
        /// </para>
        /// </summary>
        /// <param name="input"></param>
        /// <param name="alternative"></param>
        /// <param name="considerWhitespaceEmpty"></param>
        /// <returns></returns>
        public static string Or(this string input, string alternative, bool treatWhitespaceAsEmpty = false)
        {
            if (treatWhitespaceAsEmpty)
            {
                if (String.IsNullOrWhiteSpace(input))
                {
                    return alternative;
                }
            }
            else if (String.IsNullOrEmpty(input))
            {
                return alternative;
            }

            return input;
        }



        public static void ThrowIfNullOrEmpty<TOwnerObject>(this string target, TOwnerObject owner, string ownerMethodOrPropertyName, string parameterName)
        {
            if (String.IsNullOrEmpty(target))
            {
                // TODO: Create an overload of ArgumentNull that accepts a string template which can more accurately describe a required string
                throw Ex.ArgumentNull<TOwnerObject>(owner, ownerMethodOrPropertyName, parameterName);
            }            
        }

        public static void ThrowIfNullOrWhiteSpace<TOwnerObject>(this string target, TOwnerObject owner, string ownerMethodOrPropertyName, string parameterName)
        {
            if (String.IsNullOrWhiteSpace(target))
            {
                // TODO: Create an overload of ArgumentNull that accepts a string template which can more accurately describe a required string
                throw Ex.ArgumentNull<TOwnerObject>(owner, ownerMethodOrPropertyName, parameterName);
            }
        }


        public static bool IsNullOrEmpty(this string str)
        {
            return String.IsNullOrEmpty(str);
        }


        public static bool IsNullOrWhiteSpace(this string str)
        {
            return String.IsNullOrWhiteSpace(str);
        }


        /// <summary>
        /// Returns TRUE if the string is not empty AND contains only whitespace 
        /// characters
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        public static bool IsWhiteSpaceOnly(this string str)
        {
            // STEP 1: If string is empty/null return FALSE
                if (str == null || str.Length == 0)
                {
                    return false;
                }

            // STEP 2: String has length, return FALSE if there are any non-whitespace 
            //         characters
                return !str.ContainsNonWhiteSpace();
        }


        /// <summary>
        /// Returns TRUE if the string contains at least one non-whitespace character
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        public static bool ContainsNonWhiteSpace(this string str)
        {
            // STEP 1: Check for null/empty strings
                if (str == null || str.Length == 0)
                {
                    return false;
                }

            // STEP 2: Test each character in string for whitespace/non-whitespace
                char[] strCharacters = str.ToCharArray();

                foreach (char c in strCharacters)
                {
                    if (!char.IsWhiteSpace(c))
                    {
                        return true;
                    }
                }

            // RETURN: String is all whitespace
            return false;
        }
    }



    /// <summary>
    /// String utility methods which do not operate directly on an instance (and are 
    /// not suitable as extension methods)
    /// </summary>
    public static class Str
    {
        /// <summary>
        /// <para>Shorthand syntax for providing a default value for a string in place without 
        /// re-assignment.</para>
        /// <para>
        /// Usage:
        /// 
        /// string inputString = GetSomeInput();    // May return null
        /// Str.ReplaceEmpty(ref inputString, "Nothing was entered", treatWhitespaceAsEmpty: true);
        /// </para>
        /// </summary>
        /// <param name="input"></param>
        /// <param name="replacementValue">A value to apply to the input string if it is empty</param>
        /// <param name="considerWhitespaceEmpty">If TRUE then input strings consisting soley of white space will be treated as empty (and be replaced with the specified value)</param>
        /// <returns>TRUE if the input string was considered "empty" and the value was applied</returns>
        public static bool ReplaceEmpty(ref string input, string replacementValue, bool treatWhitespaceAsEmpty = false)
        {
            if (treatWhitespaceAsEmpty)
            {
                if (String.IsNullOrWhiteSpace(input))
                {
                    input = replacementValue;
                    return true;
                }
            }
            else if (String.IsNullOrEmpty(input))
            {
                input = replacementValue;
                return true;
            }

            // RETURN: Input string valid. 
            return false;
        }
    }
}
