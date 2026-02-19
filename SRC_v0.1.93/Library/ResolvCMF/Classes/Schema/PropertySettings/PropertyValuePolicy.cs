using System;
using System.Collections.Generic;
using Resolv.CMF.Entities;
using Resolv.Extensions.System;

namespace Resolv.CMF.Schema
{
    #region Supporting Types

    #endregion // Supporting Types


    /// <summary>
    /// Base class for Property Value Policy objects. A Property Value Policy specifies 
    /// conditions that must be met in order for a property value to be considered 
    /// valid. Generally this means providing a list of acceptable values, or a 
    /// value range. Developers are free to implement their own Property Value policies.
    /// </summary>
    public abstract class PropertyValuePolicy : IntersectableObject<PropertyValuePolicy>
    {
        #region Field Declarations

        private Property _targetProperty;
        private EntitySelection _targetEntities;

        #endregion


        #region Constructors

        protected PropertyValuePolicy(Property targetProperty, EntitySelection targetEntities)
        {
            // STEP 1: Check input
                if (targetProperty == null)
                    throw new NullReferenceException("TargetProperty of a PropertyValuePolicy cannot be null");

            // STEP 2: Initialise properties
                this.TargetProperty = targetProperty;
                this.TargetEntities = targetEntities;
        }

        #endregion

        
        public EntitySelection TargetEntities
        {
            get { return _targetEntities; }
            set
            {
                if (value == null)
                    throw new ArgumentNullException("value", "New Property Value Policies must specify a valid EntitySelection, containing - at a minimum - valid domain and environment references");

                _targetEntities = value;
            }
        }

        public Property TargetProperty
        {
            get { return _targetProperty; }
            set
            {
                if (value == null)
                    throw new ArgumentNullException("value", "New Property Value Policies must specify a valid Property");

                this._targetProperty = value;
            }
        }

        protected override bool DoValidateIntersectionObject(PropertyValuePolicy objectB)
        {
            // Ensure that policies relate to the same property
            if (!Equals(objectB.TargetProperty, this.TargetProperty))
                throw new InvalidOperationException("Cannot intersect value policies for different properties");

            // RETURN: OK
            return true;
        }


        public bool IsValueValid(PropertyValue value)
        {
            MessageCollection messages = null;
            return IsValueValid(value, ref messages);
        }

        public abstract bool IsValueValid(PropertyValue value, ref MessageCollection messages);



        public override bool Equals(object obj)
        {
            return Equals(obj as PropertyValuePolicy);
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

            int result = 7;    // 7 = prime number "seed"

            // Consider type of PropertyValuePolicy
            result = result * 17 + this.GetType().GetHashCode();      // 17 = another prime number

            // Consider target property
            if (this.TargetProperty != null && this.TargetProperty.Identifier != null)
            {
                result = result * 17 + this.TargetProperty.Identifier.GetHashCode();    
            }

            return result;
        }

        public virtual bool Equals(PropertyValuePolicy policy)
        {
            if (policy == null)
                return false;

            if (policy.GetType() != this.GetType())
                return false;

            // DISREGARD The Target Class
            //if (!policy.TargetClass.Equals(this.TargetClass))
            //    return false;

            if (!policy.TargetProperty.Equals(this.TargetProperty))
                return false;

            // RETURN: FALSE if TargetEntity references are not equal. Two null references are considered equal
            // DISREGARD The Target Entity
            //if (!((policy.TargetEntity == null) && (this.TargetEntity == null))
            //    && !(policy.TargetEntity.Equals(this.TargetEntity)))
            //    return false;

            // PropertyValuePolicies are equal.
            return true;
        }

        /// <summary>
        /// <para>
        /// Tests two property value policies for equality (based on their contents). Either 
        /// value may be a null reference and two null references are considered equal.
        /// </para>
        /// <para>
        /// NOTE: the instance .Equals() method in each PropertyValuePolicy-derived class is 
        /// responsible for ensuring that when comparing two instances where one is 
        /// derived from the other, that the most specific class's Equals method is 
        /// employed (thereby ensuring that if A=B that B=A also).
        /// </para>
        /// </summary>
        /// <param name="valueA"></param>
        /// <param name="valueB"></param>
        /// <returns></returns>
        public static bool ValueEquals(PropertyValuePolicy valueA, PropertyValuePolicy valueB)
        {
            if (valueA == null)
            {
                // RETURN: TRUE if both values are null
                return (valueB == null);
            }

            if (valueB == null)
            {
                // RETURN: FALSE (ValueA != null / ValueB == null)
                return false;
            }

            // RETURN: Result of value-equality test.
            return valueA.Equals(valueB);
        }



        /// <summary>
        /// Gets a value policy for the item at the specified index/key in the collection. To get 
        /// the default value policy, pass a null key.
        /// </summary>
        /// <param name="targetFieldKey"></param>
        public ValuePolicy GetValuePolicy(string targetFieldKey = null)
        {
            ValuePolicy result = null;
            if (!String.IsNullOrEmpty(targetFieldKey) && this.DoTryGetValuePolicy(targetFieldKey, out result, raiseExceptions: false))
            {
                return result;
            }

            if (this.DoTryGetDefaultValuePolicy(out result, raiseExceptions:true))
            {
                return result;
            }

            // Fall back to default value policy from value type
            var targetProperty = this.TargetProperty;
            if (targetProperty != null)
            {
                result = targetProperty.ValueType.GetDefaultValuePolicy(targetProperty, null, this.TargetEntities);
            }

            return result;
        }


        protected abstract bool DoTryGetDefaultValuePolicy(out ValuePolicy policy, bool raiseExceptions);

        protected abstract bool DoTryGetValuePolicy(string targetFieldKey, out ValuePolicy policy, bool raiseExceptions);

        /// <summary>
        /// Sets a value policy for the item at the specified index/key in the collection. To set 
        /// a default policy, which will be returned for any key not in the "by key" ValuePolicy 
        /// collection, pass a null key.
        /// </summary>
        /// <param name="policy"></param>
        /// <param name="targetFieldKey"></param>
        public abstract void SetValuePolicy(ValuePolicy policy, string targetFieldKey = null);


        /// <summary>
        /// Gets a list of all defined item value policy field keys
        /// </summary>
        /// <returns></returns>
        public abstract IList<string> GetValuePolicyFieldKeys();




        #region Static Helper Methods

        public static bool TryGetValuePolicy<TValuePolicy>(PropertyValuePolicy propertyValuePolicy, string targetFieldKey, out TValuePolicy valuePolicy) 
            where TValuePolicy : ValuePolicy
        {
            if (propertyValuePolicy != null)
            {
                var valuePolicyGeneric = propertyValuePolicy.GetValuePolicy(targetFieldKey);
                if (valuePolicyGeneric != null)
                {
                    valuePolicy = valuePolicyGeneric as TValuePolicy;
                    return valuePolicy != null;
                }
            }

            valuePolicy = null;
            return false;
        }


        #endregion // Static Helper Methods
    }
}
