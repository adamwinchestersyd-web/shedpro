using System;
using System.Collections.Generic;
using System.Linq;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema.DataTypes;
using Resolv.Extensions.System;

namespace Resolv.CMF.Schema
{
    public class EnumValuePolicy : ValuePolicy, IValueOptionsList
    {
        private List<NamedValue<int>> _allowedValues;
        private bool _allowedValuesSorted;

        public EnumValuePolicy(Property targetProperty, string targetFieldKey, EntitySelection targetEntities)
            : base(targetProperty, targetFieldKey, targetEntities)
        {
            _allowedValues = new List<NamedValue<int>>();
        }


        private void FlagValuesNeedSorting()
        {
            _allowedValuesSorted = false;
        }

        public IList<NamedValue<int>> AllowedValues
        {
            get
            {
                if (!_allowedValuesSorted)
                    _allowedValues.Sort();

                return _allowedValues.AsReadOnly();
            }
            set
            {
                FlagValuesNeedSorting();
                _allowedValues = new List<NamedValue<int>>(value);
            }
        }

        public void AddValue(NamedValue<int> value)
        {
            _allowedValues.Add(value);
            FlagValuesNeedSorting();
        }

        public void AddValue(int value, string label, string description = null)
        {
            AddValue(new NamedValue<int>(value, label, description));
        }
        public void RemoveValue(int value)
        {
            int idx = 0;
            while (idx < this._allowedValues.Count)
            {
                if (this._allowedValues[idx].NativeValue == value)
                {
                    this._allowedValues.RemoveAt(idx);
                    continue;   // Keep index at current "slot"
                }

                idx++;  // Skip to next item
            }
        }

        /// <summary>
        /// Attempts to get the Enum value (label/description etc) associated with the 
        /// specified underlying integer "value"
        /// </summary>
        /// <param name="value"></param>
        /// <param name="result"></param>
        /// <returns></returns>
        public bool TryGetValue(int value, out NamedValue<int> result)
        {
            if (_allowedValues != null)
            {
                foreach (var item in _allowedValues)
                {
                    if (item.NativeValue == value)
                    {
                        result = item;
                        return true;
                    }
                }
            }

            result = new NamedValue<int>();
            return false;
        }


        public override bool IsValueValid(PropertyValue propertyValue, object value, ref MessageCollection messages)
        {
            //if (this._allowedValues.Count == 0)
            //{
            //    MessageCollection.Append(ref messages, MessageType.ValidationError, "This field is not configured to allow any value. It must be left blank");
            //    return false;
            //}

            if (value == null)
            {
                if (this.IsNullable)
                    return true;

                MessageCollection.Append(ref messages, MessageType.ValidationError, "You must select an option for this field");
                return false;
            }


            var valueInt = Converters.ToInt32(value);

            if (this._allowedValues.Count == 0)
            {
                // Allow any numeric value
                return true;
            }

            foreach (var item in this._allowedValues)
            {
                if (item.NativeValue == valueInt)
                    return true;
            }

            // Value is not valid
            MessageCollection.Append(ref messages, MessageType.ValidationError, String.Format("\"{0}\" is not within any of the allowed ranges of valid values for this field.", valueInt), null, "OUTOFRANGE");

            return false;
        }

        protected override void DoFillIntersectInstance(ValuePolicy target, ValuePolicy policy)
        {
            // STEP 1: Call on base functionality
                base.DoFillIntersectInstance(target, policy);

            // STEP 2: Get other policy as native policy 
                var policyNative = Converters.CastTo<EnumValuePolicy>(policy);

            // STEP 3: Instantiate new policy for result
                var targetNative = Converters.CastTo<EnumValuePolicy>(target);

            // STEP 4: Intersect allowed ranges
                targetNative.AllowedValues = NamedValue<int>.Intersect(this._allowedValues, policyNative._allowedValues, ignoreLabels: true);
        }

        #region CopyableObject Implementation

        protected override ValuePolicy DoNewCopyInstance(CopyDepth depth)
        {
            return new EnumValuePolicy(this.TargetProperty, this.TargetFieldKey, this.TargetEntities);
        }

        protected override void DoFillCopyInstance(ValuePolicy target, CopyDepth depth)
        {
            // STEP 1: Copy base properties
                base.DoFillCopyInstance(target, depth);

            // STEP 2: Get reference to target using this interface
                var targetNative = Converters.CastTo<EnumValuePolicy>(target);   // Exception will be thrown if value cannot be cast. Guaranteed non-null

            // STEP 3: Copy implementation-specific properties
                targetNative.AllowedValues = this._allowedValues;       // AllowedRanges setter performs copy
        }


        #endregion CopyableObject Implementation


        #region Equality Testing

        protected override bool DoGetContentsAreEqual(ValuePolicy policy)
        {
            var policyNative = (EnumValuePolicy)policy;       // Caller has already ensured other policy is not null and of correct type

            // STEP 1: Test contents of allowed values
                return this.AllowedValues.SequenceEqual(policyNative.AllowedValues);
        }

        #endregion


        #region IValueOptionsList Implementation

        public int ValueOptionsCount
        {
            get
            {
                return this.AllowedValues.Count;
            }
        }

        public IList<INamedValue> ValueOptions
        {
            get
            {
                INamedValue[] result = new INamedValue[this._allowedValues.Count];
                for (int idx = 0; idx < this._allowedValues.Count; idx++)
                {
                    result[idx] = this._allowedValues[idx];
                }

                return result;
            }
        }

        public bool IsLimitedToList
        {
            get
            {
                // Enum values are always limited to a list
                return true;
            }
        }

        #endregion // IValueOptionsList Implementation
    }
}
