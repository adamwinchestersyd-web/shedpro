using System;
using System.Collections.Generic;
using Resolv.CMF.Entities;
using Resolv.Extensions.System;

namespace Resolv.CMF.Schema
{
    public class SimplePropertyValuePolicy : PropertyValuePolicy    //, IValueOptionsList
    {
        private ValuePolicy _valuePolicy;

        public SimplePropertyValuePolicy(Property targetProperty, EntitySelection targetEntities)
            : base(targetProperty, targetEntities)
        {
        }


        #region PropertyValuePolicy Implementation

        public override bool IsValueValid(PropertyValue value, ref MessageCollection messages)
        {
            // STEP 1: Ensure PropertyValue is of the expected type
                var valueNative = value as SimplePropertyValue;
                if (valueNative == null)
                {
                    MessageCollection.Append(ref messages, MessageType.ValidationError, "Property value is of the wrong type. This is likely due to a misconfiguration in the software.", "", "TYPEMISMATCH");
                    return false;
                }

            // STEP 2: If there is no value policy then any value is considered valid
                if (this._valuePolicy == null)
                    return true;

            // STEP 3: Delegate to ValuePolicy to ensure that value is valid
                return this._valuePolicy.IsValueValid(value, valueNative.Value, ref messages);

        }

        public override bool Equals(PropertyValuePolicy policy)
        {
            return Equals(policy as SimplePropertyValuePolicy);
        }

        public virtual bool Equals(SimplePropertyValuePolicy policy)
        {
            // STEP 1: Determine if core elements of property value policy pass equality test
                if (!base.Equals((PropertyValuePolicy)policy))
                    return false;

            // STEP 2: Determine if SimpleValuePolicy-specific items pass 
            //         equality test
                if (!Equals(this._valuePolicy, policy._valuePolicy))
                    return false;

            // RETURN: TRUE to indicate equality - as we have not failed any tests
            return true;
        }


        //public virtual bool Equals(SimplePropertyValuePolicy policy)
        //{
        //    // STEP 1: Determine if core elements of property value policy pass equality test
        //    if (!base.Equals((PropertyValuePolicy)policy))
        //        return false;

        //    // STEP 2: Determine if SimpleValuePolicy-specific items pass 
        //    //         equality test
        //    if (!Equals(this._valuePolicy, policy._valuePolicy))
        //        return false;

        //    //if (policy.IsOptional != this.IsOptional)
        //    //    return false;

        //    //if (!DisallowedValuesEqual(policy.DisallowedValues))
        //    //    return false;

        //    //if (!AllowedValuesEqual(policy.AllowedValues))
        //    //    return false;

        //    // RETURN: TRUE to indicate equality - as we have not failed any tests
        //    return true;
        //}

        //protected bool DisallowedValuesEqual(List<object> disallowedValues)
        //{
        //    if (disallowedValues == null)
        //    {
        //        // If this.Disallowed values is null, then collections are equal - otherwise they are not
        //        return (this.DisallowedValues == null);
        //    }
        //    else
        //    {
        //        return disallowedValues.SequenceEqual<object>(this.DisallowedValues);
        //    }
        //}

        //protected bool AllowedValuesEqual(List<INamedValue> allowedValues)
        //{
        //    if (allowedValues == null)
        //    {
        //        // If this.Aallowed values is null, then collections are equal - otherwise they are not
        //        return (this.AllowedValues == null);
        //    }
        //    else
        //    {
        //        return allowedValues.SequenceEqual<INamedValue>(this.AllowedValues);
        //    }
        //}

        //protected override PropertyValuePolicy DoIntersect(PropertyValuePolicy policy)
        //{
        //    // STEP 1: Convert Input (the Intersect method, which calls this method, will have 
        //    //         already ensureed that policy can be cast to this type)
        //    var policyNative = (SimplePropertyValuePolicy)policy;

        //    // STEP 2: Initialise Result
        //    var result = GetNewCopyInstanceAs<SimplePropertyValuePolicy>();

        //    // STEP 3: Intersect properties
        //    result._valuePolicy = ValuePolicy.Intersect(this._valuePolicy, policyNative._valuePolicy);

        //    //// 2a) IsOptional
        //    //result.IsOptional = (this.IsOptional && policyNative.IsOptional);

        //    //// 2b) DisallowedValues: Intersection includes all disallowed values from both policies
        //    //result.DisallowedValues = ListExtensions.Union(this.DisallowedValues, policyNative.DisallowedValues);

        //    //// 2c) AllowedValues: Intersection includes only common allowed values
        //    //result.AllowedValues = ListExtensions.Intersect(this.AllowedValues, policyNative.AllowedValues);

        //    // RETURN: Result of intersection of two property value policies
        //    return result;

        //}



        protected override void DoFillIntersectInstance(PropertyValuePolicy target, PropertyValuePolicy policy)
        {
            // STEP 1: Convert Input (the Intersect method, which calls this method, will have 
            //         already ensureed that policy can be cast to this type)
                var policyNative = (SimplePropertyValuePolicy)policy;

            // STEP 2: Initialise Result
                var targetNative = Converters.CastTo<SimplePropertyValuePolicy>(target);

            // STEP 3: Intersect properties
                targetNative._valuePolicy = ValuePolicy.Intersect(this._valuePolicy, policyNative._valuePolicy);

        }



        //protected override PropertyValuePolicy DoNewPolicy(Property targetProperty, Class targetClass, Entity targetEntity)
        //{
        //    return new SimplePropertyValuePolicy(targetProperty, targetClass, targetEntity);
        //}

        //protected override PropertyValuePolicy DoNewPolicyDeepCopy()
        //{
        //    // STEP 1: Initialise a new PropertyValuePolicy of this type (or a derived type)
        //    SimplePropertyValuePolicy result = (SimplePropertyValuePolicy)DoNewPolicy(this.TargetProperty, this.TargetClass, this.TargetEntity);

        //    // STEP 2: Perform memberwise copy
        //    result._allowedValues = new List<INamedValue>(this._allowedValues);
        //    result._disallowedValues = new List<object>(this._disallowedValues);
        //    result._isOptional = this._isOptional;

        //    // RETURN: A deep copy of the value policy
        //    return result;
        //}


        #endregion // PropertyValuePolicy Implementation



        #region CopyableObject Implementation

        protected override PropertyValuePolicy DoNewCopyInstance(CopyDepth depth)
        {
            return new SimplePropertyValuePolicy(this.TargetProperty, this.TargetEntities);
        }

        protected override void DoFillCopyInstance(PropertyValuePolicy target, CopyDepth depth)
        {
            var targetNative = Converters.CastTo<SimplePropertyValuePolicy>(target);
        }

        #endregion // CopyableObject Implementation



        /// <summary>
        /// Gets or sets the ValuePolicy associated with the "Value" field inside the 
        /// SimplePropertyValue
        /// </summary>
        public ValuePolicy ValuePolicy
        {
            get { return _valuePolicy; }
            set { _valuePolicy = value; }
        }



        protected override bool DoTryGetValuePolicy(string targetFieldKey, out ValuePolicy policy, bool raiseExceptions)
        {
            if (raiseExceptions)
            {
                throw new ArgumentOutOfRangeException("targetFieldKey", String.Format("Invalid target field key ({0}) for SimpleProperty", targetFieldKey));
            }
                
            policy = null;
            return false;
        }
        protected override bool DoTryGetDefaultValuePolicy(out ValuePolicy policy, bool raiseExceptions)
        {
            policy = this.ValuePolicy;
            return (policy != null);
        }


        /// <summary>
        /// Sets a value policy for the item at the specified index/key in the collection. To set 
        /// a default policy, which will be returned for any key not in the "by key" ValuePolicy 
        /// collection, pass a null key. To clear a value policy for a specific field, pass a null policy.
        /// </summary>
        /// <param name="policy"></param>
        /// <param name="targetFieldKey"></param>
        public override void SetValuePolicy(ValuePolicy policy, string targetFieldKey = null)
        {
            // STEP 1: Validate arguments
                if (!String.IsNullOrEmpty(targetFieldKey))
                    throw new ArgumentOutOfRangeException("targetFieldKey", String.Format("Invalid target field key ({0}) for SimpleProperty", targetFieldKey));

            // STEP 2: Assign value policy
                this.ValuePolicy = policy;
        }


        public override IList<string> GetValuePolicyFieldKeys()
        {
            // RETURN: single "default" key
                return (this.ValuePolicy != null)
                           ? new string[] { null }
                           : new string[0];

        }


        ///// <summary>
        ///// Gets or sets a list of (fixed) allowed values. This may be set to NULL to 
        ///// indicate that no values are disallowed (subject to the contents of the 
        ///// AllowedValues list).
        ///// 
        ///// NOTE: This must be set to NULL if AllowedValues is to be set (it is not 
        ///// possible to use both allowed and disallowed value collections)
        ///// </summary>
        //public List<object> DisallowedValues
        //{
        //    get { return _disallowedValues; }
        //    set {
        //        if ((value != null) && (_allowedValues != null))
        //            throw new InvalidOperationException("Cannot set DisallowedValues when AllowedValues is set");

        //        _disallowedValues = value; 
        //    }
        //}


        ///// <summary>
        ///// Gets or sets a list of (fixed) allowed values and associated labels/descriptions. 
        ///// This may be set to NULL to indicate that any value is allowed. If set, then any value 
        ///// not in the list will be considered Invalid for the property.
        ///// </summary>
        //public List<INamedValue> AllowedValues
        //{
        //    get { return _allowedValues; }
        //    set { _allowedValues = value; }
        //}


        ///// <summary>
        ///// Gets or Sets a value that indicates whether a value (other than null/empty) 
        ///// must be supplied for the property. TRUE indicates that the property may 
        ///// contain a null/empty value. FALSE indicates that the property is "required".
        ///// </summary>
        //public bool IsOptional
        //{
        //    get { return _isOptional; }
        //    set { _isOptional = value; }
        //}


        #region IValueOptionsList Members

        //[Obsolete("Use ValueOptions from ValuePolicy instead")]
        //public IList<INamedValue> ValueOptions
        //{
        //    get
        //    {
        //        var valuePolicyOptionsList = this._valuePolicy as IValueOptionsList;
        //        return (valuePolicyOptionsList != null) ? valuePolicyOptionsList.ValueOptions : null;
        //    } 
        //}

        //[Obsolete("Use ValueOptionsCount from ValuePolicy instead")]
        //public int ValueOptionsCount 
        //{
        //    get 
        //    {
        //        var valuePolicyOptionsList = this._valuePolicy as IValueOptionsList;
        //        return (valuePolicyOptionsList != null) ? valuePolicyOptionsList.ValueOptionsCount : 0;
        //    }
        //}

        //[Obsolete("Use ValueOptionsCount from ValuePolicy instead")]
        //public bool IsLimitedToList
        //{
        //    get
        //    {
        //        var valuePolicyOptionsList = this._valuePolicy as IValueOptionsList;
        //        return (valuePolicyOptionsList != null) && valuePolicyOptionsList.IsLimitedToList;
        //    }
        //} 

        #endregion // IValueOptionsList Members
    }
}
