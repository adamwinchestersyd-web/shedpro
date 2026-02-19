using System;
using System.Collections.Generic;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema.DataTypes;
using Resolv.Extensions.System;

namespace Resolv.CMF.Schema
{
    public class BooleanValuePolicy : ValuePolicy, IValueOptionsList
    {
        private string _falseValueLabel;
        private string _trueValueLabel;
        private string _nullValueLabel;

        private string _falseValueDescription;
        private string _trueValueDescription;
        private string _nullValueDescription;

        private bool _falseValueIsAllowed = true;
        private bool _trueValueIsAllowed = true;
        private bool _nullValueIsAllowed;

        public BooleanValuePolicy(Property targetProperty, string targetFieldKey, EntitySelection targetEntities)
            : base(targetProperty, targetFieldKey, targetEntities)
        {
        }



        #region Public Properties

        public bool FalseValueIsAllowed
        {
            get { return _falseValueIsAllowed; }
            set { _falseValueIsAllowed = value; }
        }

        public bool TrueValueIsAllowed
        {
            get { return _trueValueIsAllowed; }
            set { _trueValueIsAllowed = value; }
        }

        public bool NullValueIsAllowed
        {
            get { return _nullValueIsAllowed; }
            set { _nullValueIsAllowed = value; }
        }




        public string FalseValueLabel
        {
            get { return _falseValueLabel ?? "No"; }
            set { _falseValueLabel = value; }
        }

        
        public string TrueValueLabel
        {
            get { return _trueValueLabel ?? "Yes"; }
            set { _trueValueLabel = value; }
        }

        
        public string NullValueLabel
        {
            get { return _nullValueLabel ?? "(Not Specified)"; }
            set { _nullValueLabel = value; }
        }


        public string FalseValueDescription
        {
            get { return _falseValueDescription ?? ""; }
            set { _falseValueDescription = value; }
        }


        public string TrueValueDescription
        {
            get { return _trueValueDescription ?? ""; }
            set { _trueValueDescription = value; }
        }


        public string NullValueDescription
        {
            get { return _nullValueDescription ?? ""; }
            set { _nullValueDescription = value; }
        }

        #endregion



        #region 

        public override bool IsNullable
        {
            get { return this._nullValueIsAllowed; }
            set { this._nullValueIsAllowed = value; }
        }

        #endregion 










        #region ValuePolicy Implementation

        public override bool IsValueValid(PropertyValue propertyValue, object value, ref MessageCollection messages)
        {
            // STEP 1: Check null values
                if (value == null)
                {
                    if (this.NullValueIsAllowed)
                        return true;

                    MessageCollection.Append(ref messages, MessageType.ValidationError, "This field cannot be left empty, You must select an option.");
                    return false;
                }

            // STEP 2: Attempt to get boolean value
                bool valueNative;
                if (!Converters.TryToBool(value, out valueNative))
                {
                    MessageCollection.Append(ref messages, MessageType.ValidationError, String.Format("Value \"{0}\" could not be converted to a boolean (yes/no) value.", value));
                    return false;
                }

            // STEP 3: Ensure boolean falls within allowed range of values
                if (!FalseValueIsAllowed && !valueNative)
                {
                    MessageCollection.Append(ref messages, MessageType.ValidationError, String.Format("\"{0}\" is not a valid selection for this field.", this.FalseValueLabel));
                }
                if (!TrueValueIsAllowed && !valueNative)
                {
                    MessageCollection.Append(ref messages, MessageType.ValidationError, String.Format("\"{0}\" is not a valid selection for this field.", this.TrueValueLabel));
                }

            // RETURN: VALID
            return true;
        }

        #endregion // ValuePolicy Implementation


        #region IValueOptionsList Implementation

        public int ValueOptionsCount
        {
            get
            {
                int count = 0;

                if (this.NullValueIsAllowed)
                    count++;

                if (this.TrueValueIsAllowed)
                    count++;

                if (this.FalseValueIsAllowed)
                    count++;

                return count;
            }
        }

        public IList<INamedValue> ValueOptions
        {
            get
            {
                INamedValue[] result = new INamedValue[this.ValueOptionsCount];
                int index = 0;

                if (this.NullValueIsAllowed)
                {
                    result[index] = new NamedValue<bool?>(null, this.NullValueLabel, this.NullValueDescription);
                    index++;        
                }

                if (this.FalseValueIsAllowed)
                {
                    result[index] = new NamedValue<bool?>(false, this.FalseValueLabel, this.FalseValueDescription);
                    index++;
                }

                if (this.TrueValueIsAllowed)
                {
                    result[index] = new NamedValue<bool?>(true, this.TrueValueLabel, this.TrueValueDescription);
                }

                return result;
            }
        }

        public bool IsLimitedToList
        {
            get
            {
                // Boolean values are always limited to a list
                return true;
            }
        }

        #endregion // IValueOptionsList Implementation


        #region CopyableObject<ValuePolicy> Implementation

        protected override ValuePolicy DoNewCopyInstance(CopyDepth depth)
        {
            return new BooleanValuePolicy(this.TargetProperty, this.TargetFieldKey, this.TargetEntities);
        }

        protected override void DoFillCopyInstance(ValuePolicy target, CopyDepth depth)
        {
            // STEP 1: Copy base properties
                base.DoFillCopyInstance(target, depth);

            // STEP 2: Get reference to target using this interface
                var targetNative = Converters.CastTo<BooleanValuePolicy>(target);   // Exception will be thrown if value cannot be cast. Guaranteed non-null

            // STEP 3: Copy implementation-specific properties
                targetNative._falseValueIsAllowed = this._falseValueIsAllowed;
                targetNative._falseValueLabel = this._falseValueLabel;
                targetNative._falseValueDescription = this._falseValueDescription;

                targetNative._nullValueIsAllowed = this._nullValueIsAllowed;
                targetNative._nullValueLabel = this._nullValueLabel;
                targetNative._nullValueDescription = this._nullValueDescription;

                targetNative._trueValueIsAllowed = this._trueValueIsAllowed;
                targetNative._trueValueLabel = this._trueValueLabel;
                targetNative._trueValueDescription = this._trueValueDescription;
        }

        #endregion // CopyableObject<ValuePolicy> Implementation


        #region Equality Testing

        protected override bool DoGetContentsAreEqual(ValuePolicy policy)
        {
            var policyNative = Converters.CastTo<BooleanValuePolicy>(policy);

            if (policyNative._falseValueLabel != this._falseValueLabel)
                return false;

            if (policyNative._trueValueLabel != this._trueValueLabel)
                return false;

            if (policyNative._nullValueLabel != this._nullValueLabel)
                return false;

            if (policyNative._falseValueIsAllowed != this._falseValueIsAllowed)
                return false;

            if (policyNative._trueValueIsAllowed != this._trueValueIsAllowed)
                return false;

            if (policyNative._nullValueIsAllowed != this._nullValueIsAllowed)
                return false;

            // RETURN: EQUAL
            return true;
        }

        #endregion // Equality Testing
    }
}
