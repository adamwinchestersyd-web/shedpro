using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Resolv.Extensions.System.Collections
{
    public static class DictionaryEqualityExtensions
    {
        /// <summary>
        /// Compares the dictionary against a second dictionary, checking that all keys and their associated values match.
        /// </summary>
        /// <typeparam name="TKey"></typeparam>
        /// <typeparam name="TValue"></typeparam>
        /// <param name="dictionary"></param>
        /// <param name="compareToDictionary"></param>
        /// <param name="valueComparer">Optional IEqualityComparer that will be used to test values for equality. If omitted, then the default comparer will be used</param>
        /// <returns></returns>
        public static bool EqualsByContent<TKey, TValue>(this Dictionary<TKey, TValue> dictionary, Dictionary<TKey, TValue> compareToDictionary, IEqualityComparer<TValue> valueComparer = null)
        {
            var dictionaryComparer = new DictionaryContentsEqualityComparer<TKey, TValue>(valueComparer);
            return dictionaryComparer.Equals(dictionary, compareToDictionary);
        }
    }
}
