using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Resolv.Extensions.System.NumberSystems
{
    public static class Base36
    {
        private readonly static char[] CharArray = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789".ToCharArray();


        #region Extension Methods

        public static string ToBase36(this int input)
        {
            return NumberSystemConverter.Encode(CharArray, input);
        }

        #endregion // Extension Methods


        /// <summary>
        /// Encode the given number into a Base36 string
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public static String Encode(int input)
        {
            return NumberSystemConverter.Encode(CharArray, input);
        }


        /// <summary>
        /// Encode the given number into a Base36 string
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public static String Encode(long input)
        {
            return NumberSystemConverter.Encode(CharArray, input);
        }

        /// <summary>
        /// Decode the Base36 Encoded string into a number
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public static Int64 Decode(string input)
        {
            return NumberSystemConverter.Decode(CharArray, input);
        }
    }
}
