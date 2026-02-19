using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Resolv.CMF.Schema;
using Resolv.Extensions.System;

namespace Resolv.CMF
{
    // TODO: Make CMFName derive from this class. This would require that the CMFIdentifier class actually contain a string "Namespace", rather than a reference to a CMFType.
    public abstract class CMFIdentifier : IEquatable<CMFIdentifier>
    {
        protected CMFIdentifier(CMFType objectType)
        {
            if (objectType == null) 
                throw new ArgumentNullException("objectType");
                
            if (objectType.System == null)
                throw new ArgumentException("objectType must contain a valid system reference", "objectType");

            this.ObjectType = objectType;
        }


        #region Public Properties

        public CMFType ObjectType
        {
            get;
            private set;
        }

        public CMFSystem System
        {
            get { return this.ObjectType.System; }
        }

        #endregion


        #region Implementation Details

        /// <summary>
        /// Test the Identifier component of this CMFIdentifier
        /// </summary>
        /// <param name="other"></param>
        /// <returns></returns>
        protected abstract bool GetIdentifierIsEqual(CMFIdentifier other);
        protected abstract int GetIdentifierHashCode();

        /// <summary>
        /// Returns TRUE if this identifier represents an empty or unknown 
        /// reference
        /// </summary>
        public abstract bool IsIndeterminate { get; }

        /// <summary>
        /// Returns the value part of this Identifier as a string representation
        /// </summary>
        /// <returns></returns>
        public abstract string ValueToString();

        #endregion



        #region Equality Testing

        public override bool Equals(object obj)
        {
            return this.Equals(obj as CMFIdentifier);
        }

        public bool Equals(CMFIdentifier other)
        {
            // STEP 1: Determine if type is equal
                // 1a) An object is not equal to a null reference
                if (other == null)
                    return false;

                // 1b) If object type is interminate then we can never know that two IDs are equal
                if ((this.ObjectType == null) || (other.ObjectType == null))
                    return false;

                // 1c) Ensure the two identifiers belong to the same "namespace"
                if (this.ObjectType.IdentifierKey != other.ObjectType.IdentifierKey)
                    return false;

                // 1c) Check the type of the two identifiers (strictly speaking, each type of 
                //     object identifier should use a different namespace - however, object classes 
                //     with multiple identifiers (e.g. ID and Name) may share a namespace)
                if (this.GetType() != other.GetType())
                    return false;

            // STEP 2: It is up to derived classes to check the "identifier" component in 
            //         their Equals override, after calling on this utility method to check the 
            //         basic equality
                return GetIdentifierIsEqual(other);
        }


        public static bool operator ==(CMFIdentifier lhs, CMFIdentifier rhs)
        {
            // If both are null, or both are same instance, return TRUE.
            if (Object.ReferenceEquals(lhs, rhs))
                return true;

            // If LHS is null, then return FALSE as we already know rhs is NOT null.
            if (((object)lhs) == null)
                return false;

            // RETURN: TRUE if native equality test returns true
            return lhs.Equals(rhs);
        }

        public static bool operator !=(CMFIdentifier lhs, CMFIdentifier rhs)
        {
            return !(lhs == rhs);
        }

        #endregion // Equality Testing


        public override int GetHashCode()
        {
            /* 
                // OPTION 1 for hashing algorythm - see C# in a nutshell, chapter 6. Works with 2 or more fields
                int result = 17;    // 17 = prime number "seed"
                result = result*31 + _domainEID.GetHashCode();      // 31 = another prime number
                result = result*31 + _name.GetHashCode();
                return result;
             */

            // OPTION 2 for hashing algorythm. Works for two fields.
                if (this.ObjectType != null)
                    return this.ObjectType.GetHashCode() * 23 + GetIdentifierHashCode();
                else
                    return GetIdentifierHashCode();
        }

        public override string ToString()
        {
            return String.Concat(
                new string[]
                {
                    "{", 

                    this.GetType().Name, 

                    (this.ObjectType == null) 
                        ? " [(INDETERMINATE-OBJECTTYPE)]" 
                        : "",

                    ": ",
                    this.ValueToString(),
                    
                    "}"
                }
            );
        }


    }




    public abstract class CMFIdentifierSimple<T> : CMFIdentifier
        where T : struct
    {
        protected CMFIdentifierSimple(CMFType objectType, T objectIdentifier)
            : base(objectType)
        {
            this.ObjectIdentifier = objectIdentifier;
        }




        /// <summary>
        /// Returns the underlying identity value for this Id
        /// </summary>
        public T ObjectIdentifier
        {
            get;
            private set;
        }



        #region CMFIdentifier Implementation

        protected override int GetIdentifierHashCode()
        {
            return this.ObjectIdentifier.GetHashCode();
        }

        protected override bool GetIdentifierIsEqual(CMFIdentifier other)
        {
            return GetIdentifierIsEqual(other as CMFIdentifierSimple<T>);
        }

        protected bool GetIdentifierIsEqual(CMFIdentifierSimple<T> other)
        {
            if (other == null)
                return false;

            return EqualityComparer<T>.Default.Equals(this.ObjectIdentifier, other.ObjectIdentifier);
        }

        /// <summary>
        /// Returns TRUE if this identifier represents an empty or indeterminate value. This 
        /// is based on an assumption that the default ("zero") value for the underlying 
        /// ObjectIdentifier type will represent an "empty" value.
        /// </summary>
        public override bool IsIndeterminate
        {
            get 
            { 
                // Default value for type is considered to represent "empty"
                var defaultValue = new T();
                return EqualityComparer<T>.Default.Equals(this.ObjectIdentifier, defaultValue);
            }
        }

        #endregion // CMFIdentifier Implementation


        public override string ValueToString()
        {
            //var objectIdFormattable = this.ObjectIdentifier as IFormattable;

            //return (objectIdFormattable != null)
            //           ? String.Format("{0:G}", objectIdFormattable)      // <-- Seems not every IFormattable object (e.g. Guids) implements G format string :/
            //           : this.ObjectIdentifier.ToString();

            return String.Format("{0}", this.ObjectIdentifier);
        }

    }
}
