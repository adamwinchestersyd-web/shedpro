using System;
using System.Collections.Generic;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema.DataTypes;
using Resolv.Extensions.System;

namespace Resolv.CMF.Schema
{
    public class NumericRangeValuePolicy : ValuePolicy
    {
        private NumericValuePolicy _lowerBoundPolicy;
        private NumericValuePolicy _upperBoundPolicy;


        #region Constructors

        public NumericRangeValuePolicy(Property targetProperty, string targetFieldKey, EntitySelection targetEntities)
            : base(targetProperty, targetFieldKey, targetEntities)
        {
            if (String.IsNullOrEmpty(targetFieldKey))
            {
                targetFieldKey = "DEFAULT";
            }

            _lowerBoundPolicy = new NumericValuePolicy(targetProperty, String.Concat(targetFieldKey, "LowerBound"), targetEntities);
            _upperBoundPolicy = new NumericValuePolicy(targetProperty, String.Concat(targetFieldKey, "UpperBound"), targetEntities);
        }

        #endregion // Constructors


        #region Public Methods and Properties


        public IList<NumericRange> LowerBoundAllowedRanges
        {
            get { return GetBoundValuePolicy(ref _lowerBoundPolicy, NumericRangeBoundType.LowerBound).AllowedRanges; }
            set { GetBoundValuePolicy(ref _lowerBoundPolicy, NumericRangeBoundType.LowerBound).AllowedRanges = value; }
        }

        public void AddLowerBoundAllowedRange(NumericRange range)
        {
            GetBoundValuePolicy(ref _lowerBoundPolicy, NumericRangeBoundType.LowerBound).AddAllowedRange(range);
        }
        public void RemoveLowerBoundAllowedRange(NumericRange range)
        {
            GetBoundValuePolicy(ref _lowerBoundPolicy, NumericRangeBoundType.LowerBound).RemoveAllowedRange(range);
        }
        public void SetLowerBoundAllowedRanges(IEnumerable<NumericRange> ranges)
        {
            GetBoundValuePolicy(ref _lowerBoundPolicy, NumericRangeBoundType.LowerBound).AllowedRangesSequence = ranges;
        }
        public NumericRange LowerBoundAllowedRange
        {
            set
            {
                GetBoundValuePolicy(ref _lowerBoundPolicy, NumericRangeBoundType.LowerBound).AllowedRange = value;    
            }
        }


        public IList<NumericRange> UpperBoundAllowedRanges
        {
            get { return GetBoundValuePolicy(ref _upperBoundPolicy, NumericRangeBoundType.UpperBound).AllowedRanges; }
            set { GetBoundValuePolicy(ref _upperBoundPolicy, NumericRangeBoundType.UpperBound).AllowedRanges = value; }
        }

        public void AddUpperBoundAllowedRange(NumericRange range)
        {
            GetBoundValuePolicy(ref _upperBoundPolicy, NumericRangeBoundType.UpperBound).AddAllowedRange(range);
        }
        public void RemoveUpperBoundAllowedRange(NumericRange range)
        {
            GetBoundValuePolicy(ref _upperBoundPolicy, NumericRangeBoundType.UpperBound).RemoveAllowedRange(range);
        }
        public void SetUpperBoundAllowedRanges(IEnumerable<NumericRange> ranges)
        {
            GetBoundValuePolicy(ref _upperBoundPolicy, NumericRangeBoundType.UpperBound).AllowedRangesSequence = ranges;
        }
        public NumericRange UpperBoundAllowedRange
        {
            set
            {
                GetBoundValuePolicy(ref _upperBoundPolicy, NumericRangeBoundType.UpperBound).AllowedRange = value;
            }
        }

        #endregion // Public Methods and Properties






        public override bool IsValueValid(PropertyValue propertyValue, object value, ref MessageCollection messages)
        {
            // STEP 1: Ensure value is of the correct type
                if (!(value is NumericRange))
                {
                    MessageCollection.Append(ref messages, MessageType.ValidationError, "Unsupported value type for a numeric range");
                    return false;
                }
                var valueNative = (NumericRange) value;

            // STEP 2: Check that numeric range validates basic requirements of a numeric range
                bool result = NumericRange.ValidateProperties(valueNative, ref messages);

            // STEP 3: Check lower bound constraints
                if (valueNative.LowerBoundOperator != ComparisonOperator.NONE)
                {
                    if (!this._lowerBoundPolicy.IsValueValid(propertyValue, valueNative.LowerBoundValue, ref messages))
                        result = false;
                }

            // STEP 4: Check upper bound constraints
                if (valueNative.UpperBoundOperator != ComparisonOperator.NONE)
                {
                    if (!this._upperBoundPolicy.IsValueValid(propertyValue, valueNative.UpperBoundValue, ref messages))
                        result = false;
                }

            return result;
        }

        protected override void DoFillIntersectInstance(ValuePolicy target, ValuePolicy policy)
        {
            // STEP 1: Call on base functionality
                base.DoFillIntersectInstance(target, policy);

            // STEP 2: Get other policy as native policy 
                var policyNative = Converters.CastTo<NumericRangeValuePolicy>(policy);

            // STEP 3: Instantiate new policy for result
                var targetNative = Converters.CastTo<NumericRangeValuePolicy>(target);

            // STEP 4: Intersect allowed ranges
                targetNative._lowerBoundPolicy.Intersect(policyNative._lowerBoundPolicy);
                targetNative._upperBoundPolicy.Intersect(policyNative._upperBoundPolicy);
        }


        #region CopyableObject Implementation

        protected override ValuePolicy DoNewCopyInstance(CopyDepth depth)
        {
            return new NumericRangeValuePolicy(this.TargetProperty, this.TargetFieldKey, this.TargetEntities);
        }

        protected override void DoFillCopyInstance(ValuePolicy target, CopyDepth depth)
        {
            // STEP 1: Copy base properties
                base.DoFillCopyInstance(target, depth);

            // STEP 2: Get reference to target using this interface
                var targetNative = Converters.CastTo<NumericRangeValuePolicy>(target);   // Exception will be thrown if value cannot be cast. Guaranteed non-null

            // STEP 3: Copy implementation-specific properties
                targetNative._lowerBoundPolicy = this._lowerBoundPolicy.CopyAs<NumericValuePolicy>(CopyDepth.InstanceAndPropertiesAndChildren);       // AllowedRanges setter performs copy
                targetNative._upperBoundPolicy = this._upperBoundPolicy.CopyAs<NumericValuePolicy>(CopyDepth.InstanceAndPropertiesAndChildren);       // AllowedRanges setter performs copy
        }


        #endregion CopyableObject Implementation


        #region Equality Testing

        protected override bool DoGetContentsAreEqual(ValuePolicy policy)
        {
            var policyNative = (NumericRangeValuePolicy)policy;       // Caller has already ensured other policy is not null and of correct type

            // STEP 1: Test contents of contained NumericValuePolicies for lower and upper bounds
                if (!object.Equals(this._lowerBoundPolicy, policyNative._lowerBoundPolicy))
                    return false;

                if (!object.Equals(this._upperBoundPolicy, policyNative._upperBoundPolicy))
                    return false;

            // All tests passed
                return true;
        }

        #endregion


        #region Private Methods

        private NumericValuePolicy GetBoundValuePolicy(ref NumericValuePolicy policy, NumericRangeBoundType boundType)
        {
            if (policy == null)
            {
                string targetFieldKey = String.IsNullOrEmpty(this.TargetFieldKey) ? "DEFAULT" : this.TargetFieldKey;
                string subFieldIndex = (boundType == NumericRangeBoundType.LowerBound) ? "LowerBound" : "UpperBound";

                policy = new NumericValuePolicy(this.TargetProperty, String.Concat(targetFieldKey, ".", subFieldIndex), this.TargetEntities);
            }

            return policy;
        }

        protected NumericValuePolicy LowerBoundPolicy
        {
            get { return GetBoundValuePolicy(ref _lowerBoundPolicy, NumericRangeBoundType.LowerBound); }
        }

        protected NumericValuePolicy UpperBoundPolicy
        {
            get { return GetBoundValuePolicy(ref _upperBoundPolicy, NumericRangeBoundType.UpperBound); }
        }

        #endregion // Private Methods
    }
}
