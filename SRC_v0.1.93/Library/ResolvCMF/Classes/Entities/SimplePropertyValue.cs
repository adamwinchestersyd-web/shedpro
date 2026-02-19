using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using Resolv.CMF.Schema;
using Resolv.Extensions.System;

namespace Resolv.CMF.Entities
{
    public class SimplePropertyChangedArgs : EntityPropertyChangedArgs
    {
        public static T GetPreviousValueContentsAs<T>(EntityPropertyChangedArgs e, T missingValue)
        {
            // STEP 1: Handle missing items
                SimplePropertyChangedArgs eNative  = e as SimplePropertyChangedArgs;
                if (eNative == null || eNative.PreviousValue == null)
                {
                    return missingValue;
                }

            // STEP 2: Handle null values for previous value
                Type returnType = typeof(T);
                if (eNative.PreviousValueContents == null)
                {
                    return (T)returnType.GetDefaultValue();
                }

            // RETURN: Value of correct type
            return (eNative.PreviousValueContents is T) 
                ? (T) eNative.PreviousValueContents 
                : missingValue;
        }

        public static T GetNewValueContentsAs<T>(EntityPropertyChangedArgs e, T missingValue)
        {
            // STEP 1: Handle missing items
            SimplePropertyChangedArgs eNative = e as SimplePropertyChangedArgs;
            if (eNative == null || eNative.NewValue == null)
            {
                return missingValue;
            }

            // STEP 2: Handle null values for previous value
            Type returnType = typeof(T);
            if (eNative.NewValueContents == null)
            {
                return (T)returnType.GetDefaultValue();
            }

            // RETURN: Value of correct type
            return (eNative.NewValueContents is T)
                ? (T)eNative.NewValueContents
                : missingValue;
        }



        public SimplePropertyChangedArgs(Entity entity, string propertyName, object previousValue, object newValue, EntityPropertyChangeType changeType = EntityPropertyChangeType.ItemValueChanged, PropertySetArgs flags = PropertySetArgs.SystemSpecifiedValue)
            : base(entity, entity.Class.GetProperty(propertyName), changeType, flags)
        {
            this.PreviousValue = new SimplePropertyValue(entity, this.Property, previousValue);
            this.NewValue = new SimplePropertyValue(entity, this.Property, newValue);
        }


        public SimplePropertyChangedArgs(Entity entity, Property property, SimplePropertyValue previousValue, SimplePropertyValue newValue, EntityPropertyChangeType changeType, PropertySetArgs flags)
            : base(entity, property, changeType, flags)
        {
            PreviousValue = previousValue;
            NewValue = newValue;
        }

        /// <summary>
        /// Previous value of the property
        /// </summary>
        public SimplePropertyValue PreviousValue
        {
            get;
            set;
        }

        public object PreviousValueContents
        {
            get { return (this.PreviousValue != null) ? this.PreviousValue.Value : null; }
        }

        /// <summary>
        /// New value of the property
        /// </summary>
        public SimplePropertyValue NewValue
        {
            get;
            set;
        }

        public object NewValueContents
        {
            get { return (this.NewValue != null) ? this.NewValue.Value : null; }
        }


        public double GetPreviousValueAsDouble(double defaultValue = 0.0)
        {
            return (this.PreviousValue == null) 
                ? defaultValue 
                : this.PreviousValue.GetValueAs<double>(defaultValue);
        }
        public double GetNewValueAsDouble(double defaultValue = 0.0)
        {
            return (this.NewValue == null)
                ? defaultValue
                : this.NewValue.GetValueAs<double>(defaultValue);
        }

        public int GetPreviousValueAsInt32(int defaultValue = 0)
        {
            return (this.PreviousValue == null)
                ? defaultValue
                : this.PreviousValue.GetValueAs<int>(defaultValue);
        }
        public int GetNewValueAsInt32(int defaultValue = 0)
        {
            return (this.NewValue == null)
                ? defaultValue
                : this.NewValue.GetValueAs<int>(defaultValue);
        }

        public T GetPreviousValueAs<T>(T defaultValue)
        {
            return (this.PreviousValue == null)
                ? defaultValue
                : this.PreviousValue.GetValueAs<T>(defaultValue);
        }
        public T GetNewValueAs<T>(T defaultValue)
        {
            return (this.NewValue == null)
                ? defaultValue
                : this.NewValue.GetValueAs<T>(defaultValue);
        }


    }




    public sealed class SimplePropertyValue : PropertyValue, ISimplePropertyValue
    {
        private object _value;


        #region Constructors

        public SimplePropertyValue(EntitySelection entities, Property property)
            : base(entities, property)
        {
            // Initialise property value
            if ((property != null) && (property.ValueType != null))
            {
                this.AssignValue(property.GetDefaultPropertyValuePolicy(entities).GetValuePolicy(null).DefaultValue);
            } 
        }

        public SimplePropertyValue(EntitySelection entities, Property property, object value)
            : base(entities, property)
        {
            this.AssignValue(value);
        }


        public SimplePropertyValue(Entity entity, Property property, object value)
            : base(entity, property)
        {
            this.AssignValue(value);
        }

        public SimplePropertyValue(Entity entity, Property property)
            : base(entity, property)
        {
            // Initialise property value
            if ((property != null) && (property.ValueType != null))
            {
                this.AssignValue(property.GetDefaultPropertyValuePolicy(entity.ToEntitySelection()).GetValuePolicy(null).DefaultValue);
            }

            //// Initialise property
            //var policy = (property != null) ? this.Property.GetDefaultPropertyValuePolicy() : null;
            //if (policy != null)
            //{
            //    this.Value = policy.GetValuePolicy().DefaultValue;    
            //}            
        }

        #endregion // Constructors


        /// <summary>
        /// Builds a filter expression for the specified property which will match any of the specified values
        /// </summary>
        /// <typeparam name="TValue"></typeparam>
        /// <param name="property"></param>
        /// <param name="values"></param>
        /// <returns></returns>
        public static IEntityFilterExpression GetFilterExpression<TValue>(Property property, IList<TValue> values)
        {
            if (values == null || values.Count == 0)
                return null;


            if (values.Count == 1)
            {
                return GetFilterCondition(property, values[0]);
            }

            var result = new EntityFilterExpression(FilterConditionsCombinationOperator.Or);
            for (int i = 0; i < values.Count; i++)
            {
                result.Add(GetFilterCondition(property, values[i]));
            }
            return result;
        }


        public static EntityPropertyValueFilterCondition GetFilterCondition<TValue>(Property property, TValue value)
        {
            var propertyValue = new SimplePropertyValue(new EntitySelection(property.Domain), property, value);

            return new EntityPropertyValueFilterCondition(property, propertyValue);
        }







        public object Value
        {
            get { return _value; }
            set { this.UpdateValue(value); }
        }

        private bool UpdateValue(object value)
        {
            if (_value == value)
                return false;

            var previousValue = _value;

            this.AssignValue(value);

            if (this.Property != null && this.Property.ValueType != null && this.Entity != null)
            {
                this.Property.ValueType.OnSetValue(this.Entity, this.Property, EntityPropertyChangeType.ItemValueChanged, null, _value, null, previousValue, (PropertySetArgs)0);
            }

            return true;
        }

        private void AssignValue(object value)
        {
            this._value = value;
            FilterValue(ref _value);
        }

        private void FilterValue(ref object value)
        {
            var property = this.Property;
            var valueType = (property != null) ? property.ValueType : null;
            if (valueType == null)
                return;

            valueType.OnGetValue(this.Entity, this.Property, null, ref value);
        }


        public T GetValueAs<T>(T nullValue)
        {
            // STEP 1: Try direct cast
                if (_value is T)
                    return (T) _value;

            // STEP 2: Handle NULL values
                if (_value == null)
                    return nullValue;

            // STEP 3: Try conversions for known common types
                // Alternative: Add "where T:IConvertible" to method signature and convert as follows:
                //return (T)Convert.ChangeType(_value, typeof(T));

                Type targetType = typeof(T);
                string valueString = _value.ToString();

                // 3a) Strings
                    if (targetType == typeof(string))
                    {
                        return (T)(valueString as object);
                    }

                // 3b) Integers
                    if (targetType == typeof(Int32))
                    {
                        Int32 result;
                        if (Int32.TryParse(valueString, out result))
                            return (T)((object) result);
                    }

                // 3c) Floating point numbers
                    if (targetType == typeof(Double))
                    {
                        Double result;
                        if (Double.TryParse(valueString, out result))
                            return (T)((object)result);
                    }

                // 3c) Boolean values
                    if (targetType == typeof(Boolean))
                    {
                        Boolean result;
                        if (Boolean.TryParse(valueString, out result))
                            return (T)((object)result);
                    }

            // STEP 4: THROW ERROR
                throw new InvalidOperationException(String.Format("Could not convert value {0} to type specified ({1})", _value, typeof(T).Name));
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

            value = this.Value;
            return true;
        }


        public override OperationResult SetValue(object fieldKey, object value, PropertySetArgs propertySetArgs = PropertySetArgs.UserSpecifiedValue)
        {
            if (!this.ContainsKey(fieldKey))
            {
                return OperationResult.Failure | OperationResult.Cancelled;    
            }

            bool changed = this.UpdateValue(value);

            var result = OperationResult.Success;
            if (changed) result |= OperationResult.DataChanged;

            return result;
        }

        public override OperationResult SetValue(object fieldKey, object value, PropertySetArgs propertySetArgs, out object previousValue)
        {
            if (!this.ContainsKey(fieldKey))
            {
                previousValue = null;
                return OperationResult.Failure | OperationResult.Cancelled;
            }

            previousValue = this.Value;
            bool changed = this.UpdateValue(value);

            var result = OperationResult.Success;
            if (changed) result |= OperationResult.DataChanged;

            return result;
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




        #region Entity Duplication

        public override void FillDuplicationContext(Entity.DuplicationContext context)
        {
            if ((this.Property.ValueType.Semantics & PropertyValueTypeSemantics.EntityReference) != PropertyValueTypeSemantics.EntityReference)
                return;

            if ((this.Property.ValueType.Semantics & PropertyValueTypeSemantics.ReferenceIsChild) != PropertyValueTypeSemantics.ReferenceIsChild)
                return;

            if (context == null)
                throw new ArgumentNullException("context");

            var itemEntity = this.Value as Entity;
            if (itemEntity != null)
                context.RegisterEntity(itemEntity);
        }


        public override PropertyValue Duplicate(Entity target, Entity.DuplicationContext context)
        {
            // STEP 1: Initialise value for duplicate PropertyValue
                var value = this.Value;

            // STEP 2: Ensure that Entity values are duplicated if necessary
                var valueEntity = value as Entity;
                if (valueEntity != null)
                {
                    value = context.GetEntityTarget(valueEntity);
                }

            // RETURN: Duplicate Property Value
            return new SimplePropertyValue(target, this.Property, value);
        }


        #endregion



        public override bool IsIndeterminate
        {
            get { return false; }
        }


        public override PropertyValue ShallowCopy(EntitySelection targetEntities)
        {
            return new SimplePropertyValue(targetEntities, this.Property, this.Value);
        }

        public override bool Equals(object obj)
        {
            return Equals(obj as SimplePropertyValue);
        }

        public override int GetHashCode()
        {
            return (this.Value != null) 
                ? this.Value.GetHashCode() 
                : 0;
        }

        public override bool Equals(PropertyValue value)
        {
            return Equals(value as SimplePropertyValue);
        }

        public bool Equals(SimplePropertyValue value)
        {
            if (value == null)
                return false;
            
            if (value.Value == null)
            {
                return (this.Value == null);
            }

            return value.Value.Equals(this.Value);
        }


        public bool TryGetPropertyValuePolicy(out SimplePropertyValuePolicy result)
        {
            return SimplePropertyType.TryGetPropertyValuePolicy(this.Entity, this, out result);
        }

        public bool TryGetValuePolicy(out ValuePolicy result)
        {
            return SimplePropertyType.TryGetValuePolicy(this.Entity, this, out result);
        }

    }
}
