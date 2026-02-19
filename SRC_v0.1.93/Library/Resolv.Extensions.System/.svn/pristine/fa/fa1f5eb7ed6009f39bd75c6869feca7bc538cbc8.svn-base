using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Resolv.Extensions.System.NumberSystems
{
    public static class Base36NumbersFirst
    {
        private readonly static char[] CharArray = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ".ToCharArray();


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
