using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

using Resolv.CMF.Schema;

namespace Resolv.CMF.Entities
{
    public sealed class IndeterminatePropertyValue : PropertyValue, ISimplePropertyValue
    {
        #region Field and Constant Declarations
        
        private const string C_LABEL_DEFAULT = "(Multiple Values)";
        private string _label = null;

        #endregion


        #region Constructors

        public IndeterminatePropertyValue(EntitySelection entities, Property property)
            : base(entities, property)
        {
        }

        public IndeterminatePropertyValue(EntitySelection entities, Property property, string label)
            : base(entities, property)
        {
            this.Label = label;
        }

        #endregion


        #region Public Properties

        /// <summary>
        /// Gets or sets a string value that can be used to represent the indeterminate 
        /// value to users. This is typically something descriptive such as 
        /// "Multiple Values"
        /// </summary>
        public string Label
        {
            get
            {
                if (_label == null)
                    return C_LABEL_DEFAULT;     // Save a little memory by not storing default labels
                else
                    return _label;
            }
            set
            {
                _label = value;
            }
        }

        #endregion



        public override bool IsIndeterminate
        {
            get { return true; }
        }


        #region PropertyValue Implementation


        public override bool ContainsKey(object key)
        {
            return (key == null);
        }

        public override object GetValue(object fieldKey)
        {
            object result;
            if (!this.TryGetValue(fieldKey, out result))
            {
                throw new ArgumentOutOfRangeException("fieldKey", String.Format("Error, could not get value for field \"{0}\"", fieldKey));
            }

            return result;
        }

        public override bool TryGetValue(object key, out object value)
        {
            if (key != null)
            {
                value = null;
                return false;
            }

            value = this.ToString(this.PropertyValuePolicy);
            return true;
        }


        public override OperationResult SetValue(object fieldKey, object value, PropertySetArgs propertySetArgs = PropertySetArgs.UserSpecifiedValue)
        {
            return OperationResult.Failure | OperationResult.Cancelled;
        }

        public override OperationResult SetValue(object fieldKey, object value, PropertySetArgs propertySetArgs, out object previousValue)
        {
            previousValue = this.Value;
            return OperationResult.Failure | OperationResult.Cancelled;
        }

        public override IEnumerable<object> Values
        {
            get { yield return this.Value; }
        }

        public override IList<object> Keys
        {
            get { return new object[] { null }; }
        }

        #endregion // PropertyValue Implementation


        public override PropertyValue ShallowCopy(EntitySelection targetEntities)
        {
            return new IndeterminatePropertyValue(targetEntities, this.Property, this.Label);
        }


        public override string ToString()
        {
            if (this.PropertySettings != null)
                return this.ToString(this.PropertySettings.ToPropertyValuePolicy(this.Property, this.Entities));

            if (!String.IsNullOrEmpty(this.Label))
                return this.Label;

            return "(Unknown)";
        }

        public override string ToString(PropertyValuePolicy propertyValuePolicy)
        {
            if ((this.Property != null) && (this.Property.Type != null))
                return this.Property.Type.PropertyValueToString(this, propertyValuePolicy);
            else if (!String.IsNullOrEmpty(this.Label))
                return this.Label;
            else
                return "(Unknown)";
        }


        public override void FillDuplicationContext(Entity.DuplicationContext context)
        {
            // Do nothing
        }

        public override PropertyValue Duplicate(Entity target, Entity.DuplicationContext context)
        {
            return new IndeterminatePropertyValue(target.ToEntitySelection(), this.Property, this.Label);
        }


        #region Equality Tests

        public override bool Equals(object obj)
        {
            // Two indeterminate values can never be considered "equal"
            return false;
        }

        public override bool Equals(PropertyValue value)
        {
            // Two indeterminate values can never be considered "equal"
            return false;
        }

        public bool Equals(IndeterminatePropertyValue value)
        {
            // Two indeterminate values can never be considered "equal"
            return false;
        }

        #endregion



        #region ISimplePropertyValue Members

        public object Value
        {
            get { return this.ToString(); }
            set { throw new ReadOnlyException("Cannot set the value of an indeterminate property value"); }
        }

        public T GetValueAs<T>(T nullValue)
        {
            return (T)(this.ToString() as object);
        }

        #endregion // ISimplePropertyValue Members
    }
}
