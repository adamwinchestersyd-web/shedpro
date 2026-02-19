using System;
using Resolv.CMF.Entities;
using Resolv.Extensions.System;

namespace Resolv.CMF.Schema
{
    /// <summary>
    /// A Value Policy specifies valid ranges of values for an individual "value" within a 
    /// property. Values can be thought of as fields - with a Collection Property having 0 
    /// or more values, and a simple property having a single value.
    /// </summary>
    public abstract class ValuePolicy : IntersectableObject<ValuePolicy>, IEquatable<ValuePolicy>
    {
        #region Field Declarations

        private Property _targetProperty;
        private string _targetFieldKey;
        private EntitySelection _targetEntities;

        private bool _isNullable;
        private string _nullLabel;
        private object _defaultValue;

        #endregion


        #region Constructors

        /// <summary>
        /// Base constructor for a ValuePolicy. targetFieldKey may be null if not applicable
        /// </summary>
        /// <param name="targetProperty"></param>
        /// <param name="targetFieldKey">String identifier for property value field that this value policy relates to. This is optional and may be null or zero length if not applicable.</param>
        /// <param name="targetEntities">Collection of zero or more target entities. At a minimum the targetEntities collection must contain an Environment and Domain reference</param>
        protected ValuePolicy(Property targetProperty, string targetFieldKey, EntitySelection targetEntities)
        {
            // STEP 1: Check input
                if (targetProperty == null)
                    throw new NullReferenceException("TargetProperty of a PropertyValuePolicy cannot be null");

            // STEP 2: Initialise properties
                this.TargetProperty = targetProperty;
                _targetFieldKey = targetFieldKey;
                this.TargetEntities = targetEntities;
        }

        #endregion


        #region Public Interface

        



        /// <summary>
        /// Returns the Environment that this ValuePolicy exists within.
        /// </summary>
        public CMFEnvironment Environment
        {
            get { return this._targetProperty.Environment; }
        }

        public Property TargetProperty
        {
            get { return _targetProperty; }
            set
            {
                if (value == null)
                    throw new ArgumentNullException("value", "ValuePolicy cannot be initialised with a Null TargetProperty");

                this._targetProperty = value;
            }
        }


        /// <summary>
        /// <para>Contains a "tag" that specifies which "field" within a property value this 
        /// value policy relates to. For a collection this will be the item's key 
        /// For a simple property value this will always be blank.</para>
        /// <para>For a multi-field property this property may have a different meaning.</para>
        /// </summary>
        public string TargetFieldKey
        {
            get { return _targetFieldKey; }
            set { _targetFieldKey = value; }
        }

        public EntitySelection TargetEntities
        {
            get { return _targetEntities; }
            private set
            {
                if (value == null)
                    throw new ArgumentNullException("value", "ValuePolicy cannot be initialised with a Null TargetEntities collection");

                _targetEntities = value;
            }
        }


        public bool IsValueValid(PropertyValue propertyValue, object value)
        {
            MessageCollection messages = null;
            return IsValueValid(propertyValue, value, ref messages);
        }

        /// <summary>
        /// Validates a specified value, returning TRUE if it is valid. May optionally fill 
        /// the supplied messages collection with one or more messages
        /// </summary>
        /// <param name="propertyValue">Property value that contains the value</param>
        /// <param name="value"></param>
        /// <param name="messages"></param>
        /// <returns></returns>
        public abstract bool IsValueValid(PropertyValue propertyValue, object value, ref MessageCollection messages);

        /// <summary>
        /// Specifies whether an "empty" value is allowed
        /// </summary>
        public virtual bool IsNullable
        {
            get { return _isNullable; }
            set { _isNullable = value; }
        }

        /// <summary>
        /// Specifies a text label to use when an empty (null) value is encountered
        /// </summary>
        public virtual string NullLabel
        {
            get { return _nullLabel; }
            set { _nullLabel = value; }
        }

        ///// <summary>
        ///// Returns the default value specified in this ValuePolicy, or the appropriate 
        ///// system default for instances of the field that this ValuePolicy relates to 
        ///// (i.e. taking into consideration whether or not the field is Nullable)
        ///// </summary>
        ///// <returns></returns>
        //public abstract object GetDefaultValue();

        /// <summary>
        /// Gets or sets the Default Value for the field that this ValuePolicy relates to
        /// </summary>
        public virtual object DefaultValue
        {
            get { return _defaultValue; }
            set { _defaultValue = value; }
        }

        #endregion // Public Interface


        #region String Formatting of Values

        /// <summary>
        /// Specifies a Custom Format Provider for converting values to string representations
        /// </summary>
        public IFormatProvider TextLabelFormatProvider { get; set; }

        /// <summary>
        /// Specifies a Format string for converting values to string representations
        /// </summary>
        public string TextLabelFormatString { get; set; }

        #endregion // String Formatting of Values


        #region Equality Testing

        public override bool Equals(object obj)
        {
            return Equals(obj as ValuePolicy);
        }

        public virtual bool Equals(ValuePolicy policy)
        {
            // STEP 1: Handle comparison to null reference
                if (policy == null)
                    return false;

            // STEP 2: Handle comparison with unlike type
                if (policy.GetType() != this.GetType())
                    return false;

            // STEP 3: Check Targets
                // 3a) Target Property
                if (!policy.TargetProperty.Equals(this.TargetProperty))
                    return false;

                // 3b) Target Field key (field within property value)
                if (policy.TargetFieldKey != this.TargetFieldKey)
                    return false;

                // DISREGARD The Target Class
                //if (!policy.TargetClass.Equals(this.TargetClass))
                //    return false;

                // RETURN: FALSE if TargetEntity references are not equal. Two null references are considered equal
                // DISREGARD The Target Entity
                //if (!((policy.TargetEntity == null) && (this.TargetEntity == null))
                //    && !(policy.TargetEntity.Equals(this.TargetEntity)))
                //    return false;

            // STEP 5: Check (common) contents of policy
                if (policy.IsNullable != this.IsNullable)
                    return false;

            // STEP 6: Check implementation-specific contents of policy
            return DoGetContentsAreEqual(policy);
        }

        /// <summary>
        /// Test whether the contents of this value policy and the specified 
        /// policy are equal.
        /// </summary>
        /// <param name="policy"></param>
        /// <returns></returns>
        protected abstract bool DoGetContentsAreEqual(ValuePolicy policy);

        #endregion // Equality Testing


        #region Operations

        /// <summary>
        /// Merges this value policy and another value policy and returns a new value 
        /// policy that contains only elements common to both policies
        /// </summary>
        /// <param name="policy"></param>
        /// <returns></returns>
        //public ValuePolicy Intersect(ValuePolicy policy)
        //{
        //    // STEP 1: If policy to intersect is null, simply return a copy of this policy
        //        if (policy == null)
        //            return this.Copy<ValuePolicy>(CopyDepth.FullyRecursive);

        //    // STEP 2: Ensure that policies relate to the same property
        //        if (!Equals(policy.TargetProperty, this.TargetProperty))
        //            throw new InvalidOperationException("Cannot intersect value policies for different properties");

        //    // STEP 3: Perform intersection, using most appropriate implementation of 
        //    //         DoIntersect
        //        // 3a) Determine whether this policy, and other policy are type 
        //        //     compatible
        //            Type thisType = this.GetType();
        //            Type policyType = policy.GetType();

        //        // 3b) Use this policy's DoFillIntersect implementation if this is a 
        //        //     subclass, or the same class, as the other policy
        //            if ((thisType == policyType) || thisType.IsSubclassOf(policyType))
        //            {
        //                // Use the Merge method in the more specific class
        //                var result = this.DoNewCopyInstance(CopyDepth.FullyRecursive) as ValuePolicy;
        //                this.DoFillIntersectInstance(result, policy);
        //                return result;
        //            }

        //        // 3c) Use the other policy's DoFillIntersect implementation if it 
        //        //     is derived from this class.
        //            if (policyType.IsSubclassOf(thisType))
        //            {
        //                // Use the Merge method in the more specific class
        //                var result = policy.DoNewCopyInstance(CopyDepth.FullyRecursive) as ValuePolicy;
        //                policy.DoFillIntersectInstance(result, this);
        //                return result;
        //            }

        //    // STEP 4: THROW exception if this policy and the specified policy cannot be intersected
        //        throw new ArgumentException(
        //            String.Format(
        //                "Cannot intersect PropertyValuePolicies that are not related through inheritence. {0} is not a {1} (or vice-versa).",
        //                thisType.Name,
        //                policyType.Name
        //                )
        //            , "policy"
        //            );
        //}

        //public static ValuePolicy Intersect(ValuePolicy policy1, ValuePolicy policy2)
        //{
        //    if (policy2 != null)
        //        return policy2.Intersect(policy1);

        //    if (policy1 != null)
        //        return policy1.Intersect(null);

        //    return null;
        //}


        protected override void DoFillCopyInstance(ValuePolicy target, CopyDepth depth)
        {
            target.IsNullable = this.IsNullable;
        }

        /// <summary>
        /// Provides class specific implementation of intersect - whereby another value 
        /// policy is combined with this value policy and only the common properties 
        /// remain. The result should be a separate copy (clone) of this property value 
        /// policy.
        /// </summary>
        /// <param name="target">The target (result) object, whose properties we are to assign.</param>
        /// <param name="policy">The policy to intersect with this policy</param>
        /// <returns></returns>
        protected override void DoFillIntersectInstance(ValuePolicy target, ValuePolicy policy)
        {
            // STEP 1: Intersect IsNullable
                target.IsNullable = this.IsNullable && policy.IsNullable;
        }

        protected override bool DoValidateIntersectionObject(ValuePolicy objectB)
        {
            // Nothing to check
            return true;
        }

        #endregion // Operations
    }
}
