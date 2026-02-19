using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Resolv.Extensions.System.Collections;

namespace Resolv.CMF.Schema.DataTypes
{
    /// <summary>
    /// Performs equality testing based on value only
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class NamedValueEqualityComparerValueOnly<T> : IEqualityComparer<NamedValue<T>>
    {
        private static NamedValueEqualityComparerValueOnly<T> _instance;

        public static NamedValueEqualityComparerValueOnly<T> Instance
        {
            get { return _instance ?? (_instance = new NamedValueEqualityComparerValueOnly<T>()); }
        }
       


        private EqualityComparer<T> _nativeValueComparer;

        public NamedValueEqualityComparerValueOnly()
        {
            _nativeValueComparer = EqualityComparer<T>.Default;
        }

        #region Implementation of IEqualityComparer<in NamedValue<T>>

        public bool Equals(NamedValue<T> x, NamedValue<T> y)
        {
            // Delegate too default equality comparison for native value
            return _nativeValueComparer.Equals(x.NativeValue, y.NativeValue);
        }

        public int GetHashCode(NamedValue<T> obj)
        {
            return obj.NativeValue.GetHashCode();
        }

        #endregion
    }


    /// <summary>
    /// Used to store a value along with an associated label and (optional) description. 
    /// See the description of the INamedValue interface for more information.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public struct NamedValue<T> : INamedValue, IEquatable<NamedValue<T>>, IComparable<NamedValue<T>>
    {
        private string _label;
        private string _description;
        private T _value;

        private static Comparer<T> _valueComparer; 
        private static Comparer<T> ValueComparer
        {
            get
            {
                return _valueComparer ?? (_valueComparer = Comparer<T>.Default);    
            }
        } 


        public NamedValue(T value, string label, string description) : this() 
        {
            _value = value;
            _label = label;
            _description = description;
        }


        public T NativeValue
        {
            get { return _value; }
            set { _value = value; }
        }



        #region INamedValue Members

        public string Label
        {
            get { return _label;  }
            set { _label = value; } 
        }

        public string Description
        {
            get { return _description; }
            set { _description = value; } 
        }

        public object Value
        {
            get { return _value; }
        }

        public Type ValueType
        {
            get { return typeof(T); }
        }

        #endregion

        public static IList<NamedValue<T>> Intersect(IEnumerable<NamedValue<T>> set1, IEnumerable<NamedValue<T>> set2, bool ignoreLabels = true)
        {
            return (ignoreLabels) 
                ? ListExtensions.Intersect(set1, set2, NamedValueEqualityComparerValueOnly<T>.Instance) 
                : ListExtensions.Intersect(set1, set2);
        }

        #region Implementation of IEquatable<NamedValue<T>>

        public bool Equals(NamedValue<T> other)
        {
            if (other.Value != this.Value)
                return false;

            if (other.Label != this.Label)
                return false;

            if (other.Description != this.Description)
                return false;

            return true;
        }

        public int CompareTo(NamedValue<T> other)
        {
            // STEP 1: Sort on values
                int valueCompareResult = ValueComparer.Compare(this.NativeValue, other.NativeValue);
                if (valueCompareResult != 0)
                    return valueCompareResult;

            // STEP 2: Sort on label (using current culture)
                int labelCompareResult = this.Label.CompareTo(other.Label);
                if (labelCompareResult != 0)
                    return labelCompareResult;

            // STEP 3: Sort on description
                return this.Description.CompareTo(other.Description);
        }

        public override bool Equals(object obj)
        {
            if (!(obj is NamedValue<T>))
                return false;

            return this.Equals((NamedValue<T>)obj);
        }

        public override int GetHashCode()
        {
            /* 
                // OPTION 1 for hashing algorythm - see C# in a nutshell, chapter 6. Works with 2 or more fields
                int result = 17;    // 17 = prime number "seed"
                result = result*31 + _domainEID.GetHashCode();      // 31 = another prime number
                result = result*31 + _name.GetHashCode();
                return result;
             */

            int result = 17;    // 17 = prime number "seed"

            result = result * 31 + this.NativeValue.GetHashCode();      // 31 = another prime number
            result = result * 31 + this.Label.GetHashCode();
            result = result * 31 + this.Description.GetHashCode();

            return result;
        }

        #endregion
    }
}
