using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;


using Resolv.CMF.Schema;
using Resolv.CMF.UI;


namespace Resolv.CMF.Entities
{
    public abstract class PropertyValue : IComparable<PropertyValue>
    {
        #region Instance Members

        #region Field Declarations

        private Property _property;

        private PropertySettings _propertySettings;
        private bool _propertySettingsIsOverride;

        private PropertyValuePolicy _propertyValuePolicy;
        private bool _propertyValuePolicyIsOverride;

        private bool _isReading;

        #endregion // Field Declarations


        #region Constructors


        protected PropertyValue(Entity entity, Property property)
        {
            // These properties are virtual so that derived classes can define 
            // their own behaviour on setting
            if (entity == null)
            {
                throw new ArgumentNullException("entity", "Cannot instantiate new Property Value with NULL Entity reference");
            }
            this.Entities = entity.ToEntitySelection();

            if (property != null)   // Allow property values to be instantiated with no property definition. Property setter does not allow Null to be assigned however
                this.Property = property;
        }

        protected PropertyValue(EntitySelection entities, Property property) {
            // These properties are virtual so that derived classes can define 
            // their own behaviour on setting
            if (entities == null)
            {
                throw new ArgumentNullException("entities", "Cannot instantiate new Property Value with NULL EntitySelection");
            }
            this.Entities = entities;

            if (property != null)   // Allow property values to be instantiated with no property definition. Property setter does not allow Null to be assigned however
                this.Property = property;
        }

        #endregion // Constructors



        #region Property Value Access


        public EntitySelection Entities
        {
            get { return this._entities; }
            internal set
            {
                if (value == null)
                    throw new ArgumentNullException("value", "PropertyValue must be associated with a valid EntitySelection");

                this._entities = value;

                if (!_propertyValuePolicyIsOverride)
                {
                    this._propertyValuePolicy = null;
                }

                OnEntitySelectionSet();
            }
        }
        private EntitySelection _entities;



        /// <summary>
        /// If this PropertyValue is associated with a single entity, this property will return the owner entity. 
        /// 
        /// If the property value is a representation of an aggregate property value (applying to multiple entities), 
        /// then this property will return NULL.
        /// </summary>
        public Entity Entity
        {
            get
            {
                if (this.Entities == null)
                    return null;

                return (this.Entities.Count == 1) 
                    ? this.Entities[0] 
                    : null;

            }
        }


        //public Entity Entity
        //{
        //    get { return _entity; }
        //    internal set 
        //    { 
        //        if (_entity != null)
        //            throw new ReadOnlyException("Property Value Entity cannot be changed once assigned");

        //        _entity = value;

        //        if (!_propertyValuePolicyIsOverride)
        //        {
        //            this._propertyValuePolicy = null;
        //        }

        //        OnEntitySet();
        //    }
        //}


        public Property Property
        {
            get { return _property; }
            protected set 
            {
                if (_property != null)
                    throw new ReadOnlyException("Property Value Property definition cannot be changed once assigned");

                if (value == null)
                    throw new ArgumentNullException("property", "Property values must have a property definition assigned to them at initialisation!");

                _property = value;

                if (!_propertyValuePolicyIsOverride)
                {
                    this._propertyValuePolicy = null;
                }

                OnPropertySet();
            }
        }

        /// <summary>
        /// Gets or sets property settings associated with this property
        /// </summary>
        public PropertySettings PropertySettings
        {
            get
            {
                if ((_propertySettings == null) && (this.Property != null))
                {
                    if (this.Entity != null)
                        _propertySettings = this.Entity.GetPropertySettings(this.Property);
                    else if (this.Property != null)
                        _propertySettings = this.Property.Settings;
                }

                return _propertySettings;
            }
            set
            {
                _propertySettings = value;
                _propertySettingsIsOverride = (_propertySettings != null);
            }
        }

        /// <summary>
        /// Gets or sets the property value policy associated with this property value. In order 
        /// of preference it will return: A policy explicitly set on this value instance (e.g. 
        /// generated for a multiple entity selection), a policy specific to the entity that owns 
        /// this value, a policy from the entity's class, a default policy for the property 
        /// instance (based on configurable property settings) or a system defaul policy for 
        /// the property type.
        /// </summary>
        public PropertyValuePolicy PropertyValuePolicy
        {
            get
            {
                if ((_propertyValuePolicy == null) && (this.Property != null))
                {
                    if (this.Entity != null)
                    {
                        _propertyValuePolicy = this.Entity.GetPropertyValuePolicy(this.Property);
                    }
                    else if (this.PropertySettings != null)
                    {
                        _propertyValuePolicy = this.PropertySettings.ToPropertyValuePolicy(this.Property, this.Entities);
                    }
                        
                    else
                        _propertyValuePolicy = this.Property.GetDefaultPropertyValuePolicy(this.Entities);
                }
                
                return _propertyValuePolicy;
            }
            set
            {
                _propertyValuePolicy = value;
                _propertyValuePolicyIsOverride = (_propertyValuePolicy != null);
            }
        }

        public abstract IList<object> Keys { get; }

        public abstract bool ContainsKey(object key);

        public abstract bool TryGetValue(object key, out object value);

        public abstract object GetValue(object fieldKey);


        public abstract OperationResult SetValue(object fieldKey, object value, PropertySetArgs propertySetArgs, out object previousValue);

        public abstract OperationResult SetValue(object fieldKey, object value, PropertySetArgs propertySetArgs = PropertySetArgs.UserSpecifiedValue);


        public bool TryGetValueAs<T>(object key, out T item)
        {
            object wrkItem;
            if (TryGetValue(key, out wrkItem))
            {
                if (!(wrkItem is T))
                    throw new InvalidOperationException(String.Format("Specified item {0} is not an object of type {1}", key, typeof(T).Name));

                item = (T)wrkItem;
                return true;
            }

            item = default(T);
            return false;
        }

        public T GetValueAs<T>(object key)
        {
            var wrkItem = GetValue(key);

            if (!(wrkItem is T))
                throw new InvalidOperationException(String.Format("Specified item {0} is not an object of type {1}", key, typeof(T).Name));

            return (T)wrkItem;
        }

        public IEnumerable<T> GetValuesAs<T>()
        {
            foreach (var item in this.Values)
            {
                if (!(item is T)) continue;
                yield return (T)item;
            }
        }

        public abstract IEnumerable<object> Values { get; }

        #endregion // Property Value Access


        /// <summary>
        /// Gets or sets the entity from which this property value will inherit its contents
        /// </summary>
        public Entity InheritedValueSource { get; set; }

        ///// <summary>
        ///// Gets or sets the property settings that define the default (inheritable) value
        ///// </summary>
        //public PropertySettings SourceDefault { get; set; }


        

        /// <summary>
        /// Returns TRUE if this property value is actually inherited from 
        /// a remote source.
        /// </summary>
        public bool IsInheritedValue 
        {
            get { return this.InheritedValueSource != null; }
        }

        /// <summary>
        /// <para>
        /// Gets or sets a value that specifies whether the property value represents an 
        /// indeterminate value (such as an uninitialised value, or a value that represents 
        /// several (differing) values from different entities). 
        /// </para>
        /// <para>
        /// The latter case is useful for UI controls that display (equal) property values 
        /// for multiple entity selections.
        /// </para>
        /// </summary>
        public abstract bool IsIndeterminate { get; }

        /// <summary>
        /// Gets a value that specifies whether this property is in the process of being "filled" with data from the storage device
        /// </summary>
        public bool IsReading
        {
            get { return _isReading; }
            protected set { _isReading = value; }
        }


        


        protected virtual void OnEntitySelectionSet()
        {
            // Do nothing
        }

        protected virtual void OnPropertySet()
        {
            // Do nothing
        }



        #region Duplication

        /// <summary>
        /// Determines which entities (if any) referenced by this property value should be considered 
        /// "children" and duplicated as part of an object graph. This method is called before Duplicate. 
        /// The result is fed into the duplicate method.
        /// </summary>
        /// <param name="context"></param>
        public abstract void FillDuplicationContext(Entity.DuplicationContext context);

        /// <summary>
        /// Duplicates the property value, duplicating any child entity or object references
        /// </summary>
        /// <param name="target"></param>
        /// <param name="context"></param>
        /// <returns></returns>
        public abstract PropertyValue Duplicate(Entity target, Entity.DuplicationContext context);

        #endregion // Duplication


        #region Cloning

        /// <summary>
        /// Returns a shallow copy of this property value, also linked to the same 
        /// source entity
        /// </summary>
        /// <returns></returns>
        public PropertyValue ShallowCopy()
        {
            return this.ShallowCopy(this.Entities);
        }


        /// <summary>
        /// Returns a shallow copy of the specified property value, linked to a specified 
        /// source entity or Entities
        /// </summary>
        /// <param name="targetEntities"> </param>
        /// <returns></returns>
        public abstract PropertyValue ShallowCopy(EntitySelection targetEntities);

        #endregion // Cloning


        #region Equality Testing

        public abstract bool Equals(PropertyValue value);

        #endregion // Equality Testing


        #region String Conversion / Parsing

        public string ToStringDiagnostic(int recurseLevel, int recurseLevelMax, Dictionary<Guid, Entity> entitiesListed)
        {
            return ToStringDiagnostic(this.PropertyValuePolicy, recurseLevel, recurseLevelMax, entitiesListed);
        }

        public virtual string ToStringDiagnostic(PropertyValuePolicy propertyValuePolicy, int recurseLevel, int recurseLevelMax, Dictionary<Guid, Entity> entitiesListed)
        {
            if ((this.Property == null))
                throw new InvalidOperationException("Property Value is not properly intialised. Property reference must be set");

            if ((this.Property.Type == null))
                throw new InvalidOperationException("Associated Property is mis-configured. Property Type must be set");

            // Delegate to property value type
            return this.Property.Type.PropertyValueToStringDiagnostic(this, propertyValuePolicy, recurseLevel, recurseLevelMax, entitiesListed);
        }


        /// <summary>
        /// Compares the current object with another object of the same type.
        /// </summary>
        /// <returns>
        /// A value that indicates the relative order of the objects being compared. The return value has the following meanings: 
        /// Value Meaning Less than zero This object is less than the <paramref name="other"/> parameter.
        /// Zero This object is equal to <paramref name="other"/>. 
        /// Greater than zero This object is greater than <paramref name="other"/>. 
        /// </returns>
        /// <param name="other">An object to compare with this object.</param>
        public int CompareTo(PropertyValue other)
        {
            if (this.Property == null || other.Property == null)
                throw new InvalidOperationException("Cannot compare property values where no property is specified");

            return this.Property.Type.ComparePropertyValue(this.Property, this, other);
        }

        public override string ToString()
        {
            return (this.PropertySettings == null) 
                ? "" 
                : ToString(this.PropertySettings.ToPropertyValuePolicy(this.Property, this.Entities));
        }

        /// <summary>
        /// Returns a string representation of this property value, (possibly) based on the 
        /// options specified in the supplied PropertySettings object.
        /// </summary>
        /// <param name="propertyValuePolicy">A value policy (usually taken from the property's settings object) that may determine how the string representation is constructed</param>
        /// <returns>A string representation of the property value</returns>
        public virtual string ToString(PropertyValuePolicy propertyValuePolicy)
        {
            if ((this.Property == null))
                throw new InvalidOperationException("Property Value is not properly intialised. Property reference must be set");

            if ((this.Property.Type == null))
                throw new InvalidOperationException("Associated Property is mis-configured. Property Type must be set");

            // Delegate to property value type
            return this.Property.Type.PropertyValueToString(this, propertyValuePolicy);
        }

        /// <summary>
        /// Updates the property value with a value from a specified string. The string is parsed / converted by the 
        /// associated property type / property value type.
        /// </summary>
        /// <param name="input"></param>
        /// <param name="propertyValuePolicy"> </param>
        /// <param name="messages"></param>
        /// <returns>OperationResult Failure (and other flags) if unsuccessful -or- OperationResult Success (and other flags) if successful</returns>
        public OperationResult TrySetParsedValue(string input, PropertyValuePolicy propertyValuePolicy, MessageCollection messages)
        {
            if ((this.Property == null))
                throw new InvalidOperationException("Property Value is not properly intialised. Property reference must be set");

            if ((this.Property.Type == null))
                throw new InvalidOperationException("Associated Property is mis-configured. Property Type must be set");


            return this.Property.Type.TryParsePropertyValue(input, this, propertyValuePolicy, messages);
        }

        #endregion // String Conversion / Parsing

        #endregion // Instance Members


        #region Static Helper Methods

        /// <summary>
        /// Gets the property value from which this property value inherits its value. If 
        /// specifying depth=Parent an InheritedPropertyValue instance may be handed back 
        /// in cases where there is a chain of inheritance.
        /// </summary>
        /// <param name="depth"></param>
        /// <returns></returns>
        public PropertyValue GetInheritedValue(ObjectBackpointerDepth depth = ObjectBackpointerDepth.Root)
        {
            if (depth != ObjectBackpointerDepth.Parent && depth != ObjectBackpointerDepth.Root)
                throw new ArgumentOutOfRangeException("depth", "Only Parent or Root are acceptable values for the depth parameter");

            if (this.InheritedValueSource == null)
                return null;

            if (this.Property == null)
                throw new InvalidOperationException("Cannot resolve inherited property value for an inherited property value with no Property specified.");

            return GetInheritedValue(
                property: this.Property,
                inheritedValueSource: this.InheritedValueSource,
                depth: depth);
        }


        private static PropertyValue GetInheritedValue(Property property, Entity inheritedValueSource, ObjectBackpointerDepth depth, int recurseCount = 0)
        {
            // STEP 1: Check Args
                if (recurseCount > 64)
                    throw new Exception(String.Format("Recursed too many times in search of inherited value for property \"{0}\"", property.Name));

            // STEP 2: Get property value from inherit source entity
                var value = inheritedValueSource.GetPropertyValue(
                    property: property, 
                    loadUnloaded:true, 
                    resolveInheritedValues:false
                ); // result is guaranteed. Exception will be thrown if value can't be found

            // STEP 3: Return if we are only allowed to recurse a single level of inheritance - or 
            //         if we have found a non-inherited property value (the final "source").
                var inheritedValue = value as InheritedPropertyValue;
                if ((inheritedValue  == null) || depth == ObjectBackpointerDepth.Parent)
                    return value;

            // STEP 4: Value is an inheritedpropertyvalue. Follow the link to the inherited value
                // 4a) Ensure we have the information we need
                if (inheritedValue.InheritedValueSource == null)
                    throw new Exception(String.Format("Error in inherited property value for property \"{0}\". No source entity specified", property.Name));

                // 4b) Recurse
                return GetInheritedValue(property, inheritedValue.InheritedValueSource, depth, recurseCount + 1);

        }


        /// <summary>
        /// <para>
        /// Tests two property values for equality (based on their value contents). Either 
        /// value may be a null reference and two null references are considered equal.
        /// </para>
        /// <para>
        /// NOTE: instance .Equals() method in each PropertyValue-derived class is responsible 
        /// for ensuring that when comparing two instances where one is derived from the other, 
        /// that the most specific class's Equals method is employed (thereby ensuring that 
        /// if A=B that B=A also).
        /// </para>
        /// </summary>
        /// <param name="valueA"></param>
        /// <param name="valueB"></param>
        /// <returns></returns>
        public static bool ValueEquals(PropertyValue valueA, PropertyValue valueB)
        {
            if (valueA == null)
            {
                // RETURN: TRUE if both values are null
                return (valueB == null);
            }
            
            if (valueB == null)
            {
                // RETURN: FALSE (ValueA != null / ValueB == null)
                return false;
            }

            // RETURN: Result of value-equality test.
            return valueA.Equals(valueB);
        }

        #endregion // Static Helper Methods
    }
}
