using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Resolv.Extensions.System.NumberSystems
{
    public static class Base26
    {
        private readonly static char[] CharArray = "ABCDEFGHIJKLMNOPQRSTUVWXYZ".ToCharArray();


        #region Extension Methods

        public static string ToBase26(this int input)
        {
            return NumberSystemConverter.Encode(CharArray, input);
        }

        #endregion // Extension Methods


        /// <summary>
        /// Encode the given number into a Base26 string
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public static String Encode(int input)
        {
            return NumberSystemConverter.Encode(CharArray, input);
        }


        /// <summary>
        /// Encode the given number into a Base26 string
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public static String Encode(long input)
        {
            return NumberSystemConverter.Encode(CharArray, input);
        }

        /// <summary>
        /// Decode the Base26 Encoded string into a number
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public static Int64 Decode(string input)
        {
            return NumberSystemConverter.Decode(CharArray, input);
        }
    }
}
