using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Resolv.Extensions.System.Collections
{
    /// <summary>
    /// Tests two dictionaries for equality, checking both keys and values 
    /// are identical.
    /// </summary>
    /// <typeparam name="TKey"></typeparam>
    /// <typeparam name="TValue"></typeparam>
    public class DictionaryContentsEqualityComparer<TKey, TValue> :
        IEqualityComparer<Dictionary<TKey, TValue>>
    {
        private IEqualityComparer<TValue> _valueComparer;

        public DictionaryContentsEqualityComparer(IEqualityComparer<TValue> valueComparer = null)
        {
            this._valueComparer = valueComparer ?? EqualityComparer<TValue>.Default;
        }


        public bool Equals(Dictionary<TKey, TValue> a, Dictionary<TKey, TValue> b)
        {
            // STEP 1: Test for null references
                if (a == null && b == null)
                {
                    // Both Dictionary references are NULL. Dictionaries are EQUAL.
                    return true;
                }
                    
                if ((a == null) || (b == null))
                {
                    // One Dictionary reference is NULL and the other is not. Dictionaries are NOT EQUAL
                    // (both references being null has been ruled out above)
                    return false;   
                }
                    

            // STEP 2: Test for different numbers of items
                if (a.Count != b.Count)
                {
                    // Dictionaries with a different number of items are NOT EQUAL
                    return false;
                }
                    

            // STEP 3: Test for differences in keys
                if (a.Keys.Except(b.Keys).Any())
                {
                    // First Dictionary contains keys that the second does not. Dictionaries are NOT EQUAL
                    return false;
                }
                    

                if (b.Keys.Except(a.Keys).Any())
                {
                    // Seconnd Dictionary contains keys that the first does not. Dictionaries are NOT EQUAL
                    return false;
                }

            // STEP 4: Keys are identical. Proceed to test values
                foreach (KeyValuePair<TKey, TValue> pair in a)
                {
                    if (!_valueComparer.Equals(pair.Value, b[pair.Key]))
                    {
                        // An item's value differs between the two dictionaries. Dictionaries are NOT EQUAL
                        return false;
                    }

                }

            // RETURN: All keys and values identical
            return true;
        }


        public int GetHashCode(Dictionary<TKey, TValue> obj)
        {
            throw new NotImplementedException();
        }
    }

}
