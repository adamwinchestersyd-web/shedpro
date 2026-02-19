using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using Resolv.CMF.Schema;

namespace Resolv.CMF.Entities
{
    /// <summary>
    /// Represents a property value that has not yet been loaded - due to being set to 
    /// "lazy load" on first use. This sort of property value should not be returned by 
    /// GetPropertyValue as that method should replace any property value of this type with 
    /// the real property value loaded from storage on request.
    /// </summary>
    public sealed class UnloadedPropertyValue : PropertyValue, ISimplePropertyValue
    {
        #region Field and Constant Declarations
        #endregion


        #region Constructors

        public UnloadedPropertyValue(EntitySelection entities, Property property)
            : base(entities, property)
        {
        }

        public UnloadedPropertyValue(Entity entity, Property property)
            : base(entity, property)
        {
        }

        #endregion



        #region PropertyValue Implementation

        public override bool IsIndeterminate
        {
            get { return true; }
        }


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
            return new UnloadedPropertyValue(targetEntities, this.Property);
        }


        public override string ToString(PropertyValuePolicy propertyValuePolicy)
        {
            return "(Property Value Not Loaded)";
        }

        public override string ToStringDiagnostic(PropertyValuePolicy propertyValuePolicy, int recurseLevel, int recurseLevelMax, Dictionary<Guid, Entity> entitiesListed)
        {
            // Delegate to property value type
            return this.ToString(propertyValuePolicy);
        }


        public override string ToString()
        {
            return ToString(this.PropertyValuePolicy);
        }





        public override void FillDuplicationContext(Entity.DuplicationContext context)
        {
            // Do nothing
        }

        public override PropertyValue Duplicate(Entity target, Entity.DuplicationContext context)
        {
            return new UnloadedPropertyValue(target, this.Property);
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

        public bool Equals(UnloadedPropertyValue value)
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
