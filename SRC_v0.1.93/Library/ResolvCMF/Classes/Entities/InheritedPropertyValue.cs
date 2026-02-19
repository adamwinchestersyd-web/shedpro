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
    public sealed class InheritedPropertyValue : PropertyValue, ISimplePropertyValue
    {
        #region Field and Constant Declarations
        #endregion


        #region Constructors

        public InheritedPropertyValue(Entity entity, Property property) 
            : base(entity, property)
        {
        }

        public InheritedPropertyValue(Entity entity, Property property, Entity sourceEntity)
            : this(entity, property)
        {
            this.InheritedValueSource = sourceEntity;
        }

        //public InheritedPropertyValue(Entity entity, Property property, PropertySettings sourcePropertySettings)
        //    : base(entity, property)
        //{
        //    this.SourceDefault = sourcePropertySettings;
        //}

        #endregion


        public override bool IsIndeterminate
        {
            get { return true; }
        }


        #region PropertyValue Implementation

        public override bool ContainsKey(object key)
        {
            // TODO: Implement this
            throw new NotImplementedException();
        }

        public override object GetValue(object fieldKey)
        {
            // TODO: Implement this
            throw new NotImplementedException();
        }

        public override bool TryGetValue(object key, out object value)
        {
            // TODO: Implement this
            throw new NotImplementedException();
        }


        public override OperationResult SetValue(object fieldKey, object value, PropertySetArgs propertySetArgs = PropertySetArgs.UserSpecifiedValue)
        {
            // TODO: Implement this
            throw new NotImplementedException();
        }

        public override OperationResult SetValue(object fieldKey, object value, PropertySetArgs propertySetArgs, out object previousValue)
        {
            // TODO: Implement this
            throw new NotImplementedException();
        }

        public override IEnumerable<object> Values
        {
            get 
            {
                // TODO: Implement this
                throw new NotImplementedException();
            }
        }

        public override IList<object> Keys
        {
            get
            {
                // TODO: Implement this
                throw new NotImplementedException();
            }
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
            return Equals(obj as PropertyValue);
        }

        public override bool Equals(PropertyValue value)
        {
            if (value == null)
                return false;

            if (value.IsIndeterminate)
                return false;   // an indeterminate value can never be considered "equal"

            var valueNative = value as InheritedPropertyValue;
            if (valueNative != null)
                return this.Equals(valueNative);

            var valueInherited = this.GetInheritedValue(ObjectBackpointerDepth.Root);
            if (valueInherited == null)
                return false;

            return valueInherited == value;     // Return equals only for the specific entity property that this inherited property sources its value from
        }

        public bool Equals(InheritedPropertyValue value)
        {
            //return (value != null) 
            //    && (value.Property.Id == this.Property.Id) 
            //    && (this.SourceEntity == value.SourceEntity) 
            //    && (this.SourceDefault == value.SourceDefault);

            return (value != null)
                && (value.Property.Id == this.Property.Id)
                && (this.InheritedValueSource == value.InheritedValueSource);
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
