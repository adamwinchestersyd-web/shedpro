using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Resolv.Extensions.System
{
    /// <summary>
    /// Utility class for combining hash codes. Based on interface of .Net Core System.HashCode, 
    /// and from Eric Lippert's basic hashing function 
    /// (e.g. https://stackoverflow.com/questions/263400/what-is-the-best-algorithm-for-overriding-gethashcode )
    /// </summary>

    public class HashCode
    {
        private static HashCode __defaultInstance;

        private const uint C_DEFAULT_SEED = 2166136261;

        private const int C_DEFAULT_FACTOR = 16777619;

        public static int DefaultHashCode { get { unchecked { return (int)C_DEFAULT_SEED; } } }

        private uint _factor;
        private uint _seed;


        public uint Seed
        {
            get => _seed;
            private set => _seed = value;
        }
        public uint Factor
        {
            get => _factor;
            private set => _factor = value;
        }



        public HashCode(uint seed, int factor)
        {
            unchecked // Overflow is fine, just wrap
            {
                this.Seed = seed;
                this.Factor = (uint)factor;
            }
        }




        private static HashCode DefaultInstance
        {
            get
            {
                return __defaultInstance ?? (__defaultInstance = new HashCode(C_DEFAULT_SEED, C_DEFAULT_FACTOR));
            }
        }

        #region Static Utility Methods

        public static int Combine<T1, T2>(T1 value1, T2 value2)
        {
            return DefaultInstance.GetHashCode(value1, value2);
        }
        public static int Combine<T1, T2, T3>(T1 value1, T2 value2, T3 value3)
        {
            return DefaultInstance.GetHashCode(value1, value2, value3);
        }
        public static int Combine<T1, T2, T3, T4>(T1 value1, T2 value2, T3 value3, T4 value4)
        {
            return DefaultInstance.GetHashCode(value1, value2, value3, value4);
        }
        public static int Combine<T1, T2, T3, T4, T5>(T1 value1, T2 value2, T3 value3, T4 value4, T5 value5)
        {
            return DefaultInstance.GetHashCode(value1, value2, value3, value4, value5);
        }
        public static int Combine<T1, T2, T3, T4, T5, T6>(T1 value1, T2 value2, T3 value3, T4 value4, T5 value5, T6 value6)
        {
            return DefaultInstance.GetHashCode(value1, value2, value4, value5, value6);
        }
        public static int Combine<T>(T[] items)
        {
            return DefaultInstance.GetHashCode(items);
        }
        public static int Combine<T>(IList<T> items)
        {
            return DefaultInstance.GetHashCode(items);
        }
        public static int Combine<T>(IEnumerable<T> items)
        {
            return DefaultInstance.GetHashCode(items);
        }

        #endregion // Static Utility Methods




        public int GetHashCode<T1, T2>(T1 value1, T2 value2)
        {
            unchecked // Overflow is fine, just wrap
            {
                uint result = this.Seed;
                result = DoAddHashCode(result, value1);
                result = DoAddHashCode(result, value2);
                return (int)result;
            }
        }

        public int GetHashCode<T1, T2, T3>(T1 value1, T2 value2, T3 value3)
        {
            unchecked // Overflow is fine, just wrap
            {
                uint result = this.Seed;
                result = DoAddHashCode(result, value1);
                result = DoAddHashCode(result, value2);
                result = DoAddHashCode(result, value3);
                return (int)result;
            }
        }

        public int GetHashCode<T1, T2, T3, T4>(T1 value1, T2 value2, T3 value3, T4 value4)
        {
            unchecked // Overflow is fine, just wrap
            {
                uint result = this.Seed;
                result = DoAddHashCode(result, value1);
                result = DoAddHashCode(result, value2);
                result = DoAddHashCode(result, value3);
                result = DoAddHashCode(result, value4);
                return (int)result;
            }
        }

        public int GetHashCode<T1, T2, T3, T4, T5>(T1 value1, T2 value2, T3 value3, T4 value4, T5 value5)
        {
            unchecked // Overflow is fine, just wrap
            {
                uint result = this.Seed;
                result = DoAddHashCode(result, value1);
                result = DoAddHashCode(result, value2);
                result = DoAddHashCode(result, value3);
                result = DoAddHashCode(result, value4);
                result = DoAddHashCode(result, value5);
                return (int)result;
            }
        }

        public int GetHashCode<T1, T2, T3, T4, T5, T6>(T1 value1, T2 value2, T3 value3, T4 value4, T5 value5, T6 value6)
        {
            unchecked // Overflow is fine, just wrap
            {
                uint result = this.Seed;
                result = DoAddHashCode(result, value1);
                result = DoAddHashCode(result, value2);
                result = DoAddHashCode(result, value3);
                result = DoAddHashCode(result, value4);
                result = DoAddHashCode(result, value5);
                result = DoAddHashCode(result, value6);
                return (int)result;
            }
        }


        public int GetHashCode<T>(IEnumerable<T> items)
        {
            unchecked // Overflow is fine, just wrap
            {
                uint result = this.Seed;
                foreach (T item in items)
                {
                    result = DoAddHashCode(result, item);
                }
                return (int)result;
            }
        }

        public int GetHashCode<T>(IList<T> items)
        {
            unchecked // Overflow is fine, just wrap
            {
                uint result = this.Seed;
                for (int i = 0; i < items.Count; i++)
                {
                    result = DoAddHashCode(result, items[i]);
                }
                return (int)result;
            }
        }

        public int GetHashCode<T>(T[] items)
        {
            unchecked // Overflow is fine, just wrap
            {
                uint result = this.Seed;
                for (int i = 0; i < items.Length; i++)
                {
                    result = DoAddHashCode(result, items[i]);
                }
                return (int)result;
            }
        }


        //[MethodImpl(MethodImplOptions.AggressiveInlining)]    // TODO: Restore this when projects utilising this library have been updated to target .Net Framework 4.7.2 or later
        private uint DoAddHashCode<T>(uint hashCode, T value)
        {
            return (hashCode * (uint)_factor) ^ (uint)(value?.GetHashCode() ?? 0);
        }

    }
}
