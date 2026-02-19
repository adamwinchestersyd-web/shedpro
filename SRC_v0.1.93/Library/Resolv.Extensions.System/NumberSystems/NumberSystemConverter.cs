using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Resolv.Extensions.System.NumberSystems
{
    public static class NumberSystemConverter
    {
        private static Random _random;
        private static Random Random
        {
            get { return _random ?? (_random = new Random()); }
        } 

        /// <summary>
        /// Generate a random photo number (using the available photonumber "digits") 
        /// to the specified length.
        /// </summary>
        /// <param name="length"></param>
        /// <returns></returns>
        public static string GetRandomNumber(char[] numberSystemDigits, int length)
        {
            string result = new string(Enumerable.Repeat(numberSystemDigits, length)
                                                  .Select(s => s[Random.Next(s.Length)])
                                                  .ToArray()
                                        );
            return result;
        }


        /// <summary>
        /// Encode the given number into a Base36 string
        /// </summary>
        /// <param name="numberSystemDigits">Character array of all possible digits (in ascending order)</param>
        /// <param name="input"></param>
        /// <returns></returns>
        public static String Encode(char[] numberSystemDigits, long input)
        {
            if (input < 0)
                throw new ArgumentOutOfRangeException("input", input, "input cannot be negative");

            int numberBase = numberSystemDigits.Length;

            if (input == 0)
            {
                return new string(numberSystemDigits[input], 1);
            }

            var result = new Stack<char>();
            while (input != 0)
            {
                result.Push(numberSystemDigits[input % numberBase]);
                input /= numberBase;
            }
            return new string(result.ToArray());
        }

        /// <summary>
        /// Decode the Base36 Encoded string into a number
        /// </summary>
        /// <param name="numberSystemDigits">Character array of all possible digits (in ascending order)</param>
        /// <param name="input"></param>
        /// <returns></returns>
        public static Int64 Decode(char[] numberSystemDigits, string input)
        {
            var reversed = input.ToUpper().Reverse();
            int numberBase = numberSystemDigits.Length;
            long result = 0;
            int pos = 0;
            foreach (char c in reversed)
            {
                result += Array.IndexOf(numberSystemDigits, c) * (long)Math.Pow(numberBase, pos);
                pos++;
            }
            return result;
        }
    }
}
