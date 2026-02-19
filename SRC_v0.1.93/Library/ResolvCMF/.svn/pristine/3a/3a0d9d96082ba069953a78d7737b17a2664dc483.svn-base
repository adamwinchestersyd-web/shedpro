using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema.DataTypes;
using Resolv.Extensions.System;

namespace Resolv.CMF.Schema
{
    public class StringValuePolicy : ValuePolicy, IValueOptionsList
    {
        // TODO: Create a NamedValues collection that provides a dictionary for lookups and fast enumeration of all values, with sorting
        private List<NamedValue<string>> _allowedValues;
        private bool _allowedValuesSorted;

        public StringValuePolicy(Property targetProperty, string targetFieldKey, EntitySelection targetEntities)
            : base(targetProperty, targetFieldKey, targetEntities)
        {
            this.IsNullable = true;
        }



        #region Fixed Values Options

        private void FlagValuesNeedSorting()
        {
            _allowedValuesSorted = false;
        }

        public IList<NamedValue<string>> AllowedValues
        {
            get
            {
                if (_allowedValues == null)
                    return new NamedValue<string>[0];

                if (!_allowedValuesSorted)
                    _allowedValues.Sort();

                return _allowedValues.AsReadOnly();
            }
            set
            {
                FlagValuesNeedSorting();
                _allowedValues = new List<NamedValue<string>>(value);
            }
        }

        protected List<NamedValue<string>> AllowedValuesList
        {
            get
            {
                if (this._allowedValues == null)
                {
                    this._allowedValues = new List<NamedValue<string>>();
                }

                return this._allowedValues;
            }
        }

        public void AddValue(NamedValue<string> value)
        {
            this.AllowedValuesList.Add(value);
            FlagValuesNeedSorting();
        }

        public void AddValue(string value, string label, string description = null)
        {
            AddValue(new NamedValue<string>(value, label, description));
        }
        public void RemoveValue(string value)
        {
            int idx = 0;
            while (idx < this.AllowedValuesList.Count)
            {
                if (this.AllowedValuesList[idx].NativeValue == value)
                {
                    this._allowedValues.RemoveAt(idx);
                    continue;   // Keep index at current "slot"
                }

                idx++;  // Skip to next item
            }
        }

        /// <summary>
        /// Attempts to get the String value (label/description etc) associated with the 
        /// specified underlying string  "value"
        /// </summary>
        /// <param name="value"></param>
        /// <param name="result"></param>
        /// <returns></returns>
        public bool TryGetValue(string value, out NamedValue<string> result)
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

            // RETURN: FALSE to indicate value is not in the list
            result = new NamedValue<string>();
            return false;
        }

        #endregion // Fixed Values Options



        #region Policy Constraints

        private string _valuePattern;
        private Regex _valuePatternRegEx;

        public string ValuePattern
        {
            get { return _valuePattern; }
            set
            {
                if (_valuePattern == value)
                    return;

                _valuePattern = value;
                _valuePatternRegEx = null;
            }
        }

        public bool AcceptsReturn { get; set; }

        private int _minimumLength;
        public int MinimumLength
        {
            get { return _minimumLength; }
            set
            {
                _minimumLength = value;

                if (_minimumLength > 0)
                    this.IsNullable = false;
            }
        }

        public int MaximumLength { get; set; }

        // TODO: Implement mechanism for property value policies to filter input values
        public bool TrimLeadingWhitespace { get; set; }
        public bool TrimTrailingWhitespace { get; set; }


        protected Regex ValuePatternRegEx
        {
            get
            {
                if (this._valuePatternRegEx == null && !String.IsNullOrEmpty(_valuePattern))
                {
                    this._valuePatternRegEx = new Regex(this._valuePattern);
                }

                return this._valuePatternRegEx;
            }
        }


        #endregion // Policy Constraints



        public override bool IsValueValid(PropertyValue propertyValue, object value, ref MessageCollection messages)
        {
            string valueNative = (value != null) ? value.ToString() : null;

            // STEP 1: Enforce fixed values
                if (this.ValueOptionsCount > 0)
                {
                    foreach (var item in this.AllowedValuesList)
                    {
                        if (item.NativeValue == valueNative)
                            return true;
                    }

                    MessageCollection.Append(ref messages, MessageType.ValidationError, String.Format("\"{0}\" does not match valid values for this field.", valueNative), null, "OUTOFRANGE");
                    return false;
                }

            // STEP 2: Enforce pattern
                if (this.ValuePatternRegEx != null)
                {
                    var match = this.ValuePatternRegEx.Match(valueNative);
                    if (match.Success)
                        return true;

                    MessageCollection.Append(ref messages, MessageType.ValidationError, String.Format("\"{0}\" is not a valid value for this field. It does not match the required format.", valueNative), null, "INVALIDCONTENT");
                    return false;
                }

            // STEP 3: Ensure that carriage return is not included if not allowed
                if (!this.AcceptsReturn && valueNative != null && (valueNative.Contains("\r") || valueNative.Contains("\n")))
                {
                    MessageCollection.Append(ref messages, MessageType.ValidationError, "You many not include carriage returns in this field", null, "INVALIDCONTENT");
                    return false;
                }

            // RETURN: VALID
            return true;
        }

        protected override void DoFillIntersectInstance(ValuePolicy target, ValuePolicy policy)
        {
            // STEP 1: Call on base functionality
                base.DoFillIntersectInstance(target, policy);

            // STEP 2: Get other policy as native policy 
                var policyNative = Converters.CastTo<StringValuePolicy>(policy);

            // STEP 3: Instantiate new policy for result
                var targetNative = Converters.CastTo<StringValuePolicy>(target);

            // STEP 4: Intersect allowed ranges
                targetNative.AllowedValues = NamedValue<string>.Intersect(this._allowedValues, policyNative._allowedValues, ignoreLabels: true);
        }

        #region CopyableObject Implementation

        protected override ValuePolicy DoNewCopyInstance(CopyDepth depth)
        {
            return new StringValuePolicy(this.TargetProperty, this.TargetFieldKey, this.TargetEntities);
        }

        protected override void DoFillCopyInstance(ValuePolicy target, CopyDepth depth)
        {
            // STEP 1: Copy base properties
                base.DoFillCopyInstance(target, depth);

            // STEP 2: Get reference to target using this interface
                var targetNative = Converters.CastTo<StringValuePolicy>(target);   // Exception will be thrown if value cannot be cast. Guaranteed non-null

            // STEP 3: Copy implementation-specific properties
                targetNative.AllowedValues = this._allowedValues;       // AllowedRanges setter performs copy
        }


        #endregion CopyableObject Implementation


        #region Equality Testing

        protected override bool DoGetContentsAreEqual(ValuePolicy policy)
        {
            var policyNative = (StringValuePolicy)policy;       // Caller has already ensured other policy is not null and of correct type

            // STEP 1: Test contents of allowed values
            return this.AllowedValues.SequenceEqual(policyNative.AllowedValues);
        }

        #endregion


        #region IValueOptionsList Implementation

        public int ValueOptionsCount
        {
            get
            {
                return (this._allowedValues != null)
                           ? this._allowedValues.Count
                           : 0;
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
                return (this._allowedValues != null);
            }
        }

        #endregion // IValueOptionsList Implementation
    }
}
