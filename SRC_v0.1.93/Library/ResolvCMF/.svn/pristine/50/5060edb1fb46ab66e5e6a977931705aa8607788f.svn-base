using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema.DataTypes;
using Resolv.Extensions.System;

namespace Resolv.CMF.Schema
{
    public class NumericValuePolicy : ValuePolicy, IValueOptionsList
    {
        private List<NumericRange> _allowedRanges;
        private bool _allowedRangesSorted;
        private bool? _isLimitedToValueList;

        public NumericValuePolicy(Property targetProperty, string targetFieldKey, EntitySelection targetEntities)
            : base(targetProperty, targetFieldKey, targetEntities)
        {
            _allowedRanges = new List<NumericRange>();
        }


        private void InvalidateAllowedRangesCache()
        {
            _allowedRangesSorted = false;
            _isLimitedToValueList = null;
        }

        public IList<NumericRange> AllowedRanges
        {
            get
            {
                if (!_allowedRangesSorted)
                    _allowedRanges.Sort();
                
                return _allowedRanges.AsReadOnly();
            }
            set
            {
                InvalidateAllowedRangesCache();
                _allowedRanges = new List<NumericRange>(value);
            }
        }

        public IEnumerable<NumericRange> AllowedRangesSequence
        {
            set
            {
                InvalidateAllowedRangesCache();
                _allowedRanges = new List<NumericRange>(value);
            }
        }


        public void ClearAllowedRanges()
        {
            this._allowedRanges.Clear();
            InvalidateAllowedRangesCache();
        }

        public void AddAllowedRange(NumericRange range)
        {
            _allowedRanges.Add(range);
            InvalidateAllowedRangesCache();
        }
        public void RemoveAllowedRange(NumericRange range)
        {
            _allowedRanges.Remove(range);
        }


        /// <summary>
        /// Set-only property for specifying a single allowed range in object initialisers
        /// </summary>
        public NumericRange AllowedRange
        {
            set
            {
                this._allowedRanges.Clear();
                this._allowedRanges.Add(value);
            }
        }



        public override bool IsValueValid(PropertyValue propertyValue, object value, ref MessageCollection messages)
        {
            //if (this.AllowedRanges.Count == 0)
            //{
            //    MessageCollection.Append(ref messages, MessageType.ValidationError, "This field is not configured to allow any value. It must be left blank");
            //    return false;
            //}

            if (value == null)
            {
                if (this.IsNullable)
                    return true;

                MessageCollection.Append(ref messages, MessageType.ValidationError, "You must enter a valid number in this field");
                return false;
            }

            var dblValue = Converters.ToDouble(value);

            if (this.AllowedRanges.Count == 0)
            {
                // Open range
                return true;
            }


            foreach (NumericRange range in this.AllowedRanges)
            {
                if (range.Contains(dblValue))
                    return true;
            }

            // Value is not valid
            string description;
            if (this.AllowedRanges.Count > 10)
            {
                description = String.Format("{0} is not within any of the allowed ranges of valid values for this field.", dblValue);
            }
            else
            {
                StringBuilder descriptionMsg = new StringBuilder("Please enter a number ");
                bool previousRangeZero = false;
                for (int i = 0; i < this.AllowedRanges.Count; i++)
                {
                    if (i > 0)
                        descriptionMsg.Append(", or ");

                    NumericRange range = this.AllowedRanges[i];
                    if (range.IsZeroRange)
                    {
                        // Range is a specific number
                        if (!previousRangeZero)
                        {
                            descriptionMsg.Append("equal to ");
                        }

                        descriptionMsg.Append(range.LowerBoundValue);

                        previousRangeZero = true;
                    }
                    else
                    {
                        // Range is a range of numbers
                        descriptionMsg.Append(range.LowerBound);
                        descriptionMsg.Append(" and ");
                        descriptionMsg.Append(range.UpperBound);

                        previousRangeZero = false;
                    }
                }

                description = descriptionMsg.ToString();
            }

            MessageCollection.Append(ref messages, MessageType.ValidationError, description, null, "OUTOFRANGE");    
            

            return false;
        }

        protected override void DoFillIntersectInstance(ValuePolicy target, ValuePolicy policy)
        {
            // STEP 1: Call on base functionality
                base.DoFillIntersectInstance(target, policy);

            // STEP 2: Get other policy as native policy 
                var policyNative = (NumericValuePolicy)policy;

            // STEP 3: Instantiate new policy for result
                var targetNative = Converters.CastTo<NumericValuePolicy>(target);

            // STEP 4: Intersect allowed ranges
                // TODO: Consider making the NumericRange.Intersect method more efficient
                targetNative.AllowedRanges = NumericRange.Intersect(this.AllowedRanges, policyNative.AllowedRanges);
        }


        #region CopyableObject Implementation

        protected override ValuePolicy DoNewCopyInstance(CopyDepth depth)
        {
            return new NumericValuePolicy(this.TargetProperty, this.TargetFieldKey, this.TargetEntities);
        }

        protected override void DoFillCopyInstance(ValuePolicy target, CopyDepth depth)
        {
            // STEP 1: Copy base properties
                base.DoFillCopyInstance(target, depth);

            // STEP 2: Get reference to target using this interface
                var targetNative = Converters.CastTo<NumericValuePolicy>(target);   // Exception will be thrown if value cannot be cast. Guaranteed non-null

            // STEP 3: Copy implementation-specific properties
                targetNative.AllowedRanges = this._allowedRanges;       // AllowedRanges setter performs clone
        }


        #endregion CopyableObject Implementation


        #region Equality Testing

        protected override bool DoGetContentsAreEqual(ValuePolicy policy)
        {
            var policyNative = (NumericValuePolicy)policy;       // Caller has already ensured other policy is not null and of correct type

            // STEP 1: Test contents of allowed class names
                return this.AllowedRanges.SequenceEqual(policyNative.AllowedRanges);
        }

        #endregion


        #region IValueOptionsList Implementation

        public int ValueOptionsCount
        {
            get 
            {
                if (!this.IsLimitedToList)
                    throw new InvalidOperationException("Cannot get a count of available values, because this numeric value policy allows one or more value ranges.");

                return this.AllowedRanges.Count;
            }
        }

        public IList<INamedValue> ValueOptions
        {
            get 
            { 
                if (!this.IsLimitedToList)
                    throw new InvalidOperationException("Cannot return fixed list of available values, because this numeric value policy allows one or more value ranges.");
            
                INamedValue[] result = new INamedValue[this.AllowedRanges.Count];
                for (int idx = 0; idx < this.AllowedRanges.Count; idx++)
                {
                    double itemValue = this.AllowedRanges[idx].LowerBoundValue;
                    string itemLabel = this.AllowedRanges[idx].Label;
                    if (string.IsNullOrEmpty(itemLabel))
                        itemLabel = itemValue.ToString(CultureInfo.CurrentUICulture);

                    result[idx] = new NamedValue<double>(itemValue, itemLabel, null);
                }

                return result;
            }
        }

        public bool IsLimitedToList
        {
            get 
            { 
                // Return cached result if available
                if (_isLimitedToValueList.HasValue)
                    return _isLimitedToValueList.Value;

                // Check each allowed range, looking for valid values
                foreach (var item in this.AllowedRanges)
                {
                    if (item.GetRange() > 0.0)
                    {
                        _isLimitedToValueList = false;  // Cache result
                        return false;
                    }
                }

                // There are either no allowed ranges, or all allowed "ranges" are single 
                // values (not ranges), comprising a fixed value list.
                _isLimitedToValueList = (this.AllowedRanges != null && this.AllowedRanges.Count > 0);       // Cache result
                return true;
            }
        }

        #endregion // IValueOptionsList Implementation
    }
}
