using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Resolv.Extensions.System.Collections
{
    public static class KeyedCollectionExtensions
    {
        /// <summary>
        /// Converts a HashSet to a Dictionary containing a specified value for every key
        /// </summary>
        /// <typeparam name="TKey"></typeparam>
        /// <typeparam name="TValue"></typeparam>
        /// <param name=""></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public static Dictionary<TKey, TValue> ToDictionary<TKey, TValue>(this HashSet<TKey> sourceHashSet, TValue value, int initialCapacity = 0)
        {
            // STEP 1: Declare delegate to return fixed value
                // Func<TKey, TValue> itemValueDelegate = delegate(TKey k) { return value; };
                Func<TKey, TValue> itemValueDelegate = (key) => { return value; };
                

            // RETURN: Result of delegate-based overload of this method
            return ToDictionary(sourceHashSet, itemValueDelegate, initialCapacity);
        }



        /// <summary>
        /// Converts a HashSet to a Dictionary, with a value calculated for each key by 
        /// a function delegate
        /// </summary>
        /// <typeparam name="TKey"></typeparam>
        /// <typeparam name="TValue"></typeparam>
        /// <param name="sourceHashSet"></param>
        /// <param name="itemValueDelegate"></param>
        /// <returns></returns>
        public static Dictionary<TKey, TValue> ToDictionary<TKey, TValue>(this HashSet<TKey> sourceHashSet, Func<TKey, TValue> itemValueDelegate, int initialCapacity = 0)
        {
            // STEP 1: Validate Arguments
                itemValueDelegate.ThrowIfNull(typeof(KeyedCollectionExtensions), nameof(ToDictionary), nameof(itemValueDelegate));

            // STEP 2: ABORT if nothing to do
                if (sourceHashSet == null)
                {
                    return new Dictionary<TKey, TValue>();
                }

            // STEP 3: Copy all keys, with calculated values to a new Dictionary
                Dictionary<TKey, TValue> result = (initialCapacity > 0)
                    ? new Dictionary<TKey, TValue>(sourceHashSet.Count)
                    : new Dictionary<TKey, TValue>(initialCapacity);

                foreach (TKey key in sourceHashSet)
                {
                    // Calculate value
                    TValue value = itemValueDelegate(key);

                    result.Add(key, value);
                }

            // RETURN: Dictionary containing the same keys as the source HashSet, 
            //         with individually calculated values added
            return result;
        }

    }
}
