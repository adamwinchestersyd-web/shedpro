using System;
using System.Collections.Generic;
using Resolv.CMF.Entities;
using Resolv.CMF.Storage;
using Resolv.CMF.Storage.Data;
using Resolv.Extensions.System;
using ValueType = Resolv.CMF.Schema.ValueTypes.ValueType;

namespace Resolv.CMF.Schema
{
    public sealed class SimplePropertyType : PropertyType
    {
        #region Singleton code
        public static readonly SimplePropertyType Instance;

        static SimplePropertyType()
        {
            Instance = new SimplePropertyType();
        }

        /// <summary>
        /// Private constructor ensures that this class cannot be instantiated
        /// </summary>
        private SimplePropertyType()
        {
        }
        #endregion

        public override int Id
        {
            get { return 1; }
        }

        public override string Name
        {
            get { return "simple"; }
        }

        public override string Label
        {
            get { return "Simple Property"; }
        }


        protected override EntityPropertyChangedArgs DoNewPropertyChangedArgs(Entity entity, Property property, PropertyValue previousValue, PropertyValue newValue, EntityPropertyChangeType changeType, PropertySetArgs args)
        {
            const string C_TYPEERR = "Invalid PropertyValue provided to SimplePropertyType.DoNewPropertyChangedArgs. Require a {0} object, but got {1}";
            var prevValueNative = Converters.CastTo<SimplePropertyValue>(previousValue, exceptionTemplate: C_TYPEERR, ensureNonNull: false);
            var newValueNative = Converters.CastTo<SimplePropertyValue>(newValue, exceptionTemplate: C_TYPEERR, ensureNonNull: false);

            return new SimplePropertyChangedArgs(entity, property, prevValueNative, newValueNative, changeType, args);
        }

        protected override int DoComparePropertyValue(Property property, PropertyValue testValue, PropertyValue comparedValue)
        {
            var testValueNative = Converters.CastTo<SimplePropertyValue>(testValue);
            var comparedValueNative = Converters.CastTo<SimplePropertyValue>(comparedValue);

            return property.ValueType.CompareValues(property, null, testValueNative.Value, comparedValueNative.Value);
        }

        protected override bool DoTestPropertyValueContains(Property property, PropertyValue testValue, PropertyValue comparedValue)
        {
            var testValueNative = Converters.CastTo<SimplePropertyValue>(testValue);
            var comparedValueNative = Converters.CastTo<SimplePropertyValue>(comparedValue);

            var testString = (testValueNative.Value != null) ? testValueNative.ToString() : null;
            var comparedString = (comparedValueNative.Value != null) ? comparedValueNative.ToString() : null;

            if (String.IsNullOrEmpty(testString))
            {
                return true;
            }

            if (String.IsNullOrEmpty(comparedString))
            {
                return false;
            }

            return comparedString.Contains(testString);
        }


        protected override PropertyValuePolicy DoGetDefaultPropertyValuePolicy(EntitySelection entities, Property property)
        {
            return new SimplePropertyValuePolicy(property, entities)
                       {
                           ValuePolicy = property.ValueType.GetDefaultValuePolicy(property, null, entities)
                       };
        }

        protected override PropertyValue DoNewDefaultValue(EntitySelection entities, Property property, PropertyValuePolicy policy)
        {
            // STEP 1: Ensure property value policy is of the expected type
                var policyNative = Converters.CastTo<SimplePropertyValuePolicy>(
                    policy,
                    "Property Value Policy used with simple property is of an unknown type ({1}). Should be derived from {0}",
                    ensureNonNull: true
                    );

            // STEP 2: Initialise new CollectionPropertyValue of the correct type
                var result = this.NewPropertyValue(entities, property) as SimplePropertyValue;
                if (result == null)
                    throw new Exception("System Error. Call to SimplePropertyType.NewPropertyValue did not return a SimplePropertyValue-derived object");


            // STEP 3: Get field value policy from Property Value Policy
                var valuePolicy = policyNative.GetValuePolicy(null);        // null: default field
                result.Value = valuePolicy.DefaultValue;


            // RETURN: New, initialised default property value from settings
            return result;
        }

        protected override PropertyValue DoNewPropertyValue(EntitySelection entities, Property property)
        {
            return new SimplePropertyValue(entities, property);
        }


        public override void OnSetValue(Entity entity, Property property, EntityPropertyChangeType changeType, object newFieldKey, object newFieldValue, PropertyValue newPropertyValue, object previousFieldKey, object previousFieldValue, PropertyValue previousPropertyValue, PropertySetArgs args)
        {
            // Delegate to Property Value Type
                var valueType = property.ValueType;
                if (valueType == null)
                    return;

            // Get old and new values
                var prevValueNative = previousPropertyValue as SimplePropertyValue;
                object prevValueData = (prevValueNative != null) ? prevValueNative.Value : null;

                var newValueNative = newPropertyValue as SimplePropertyValue;
                object newValueData = (newValueNative != null) ? newValueNative.Value : null;

            // Call on Property Value Type OnSetPropertyValue hook
                valueType.OnSetValue(entity, property, EntityPropertyChangeType.ItemValueChanged, null, newValueData, null, prevValueData, args);

        }


        protected override PropertySetResult DoSetClrPropertyValue(Entity entity, Property property, PropertyValue value, PropertyValue valuePrevious)
        {
            // TEST CODE
            //System.Diagnostics.Debug.Print("Setting CMF Property {0} (via CLR Property {1}) to \"{2}\"", property.Name, property.CLRPropertyName, ((SimplePropertyValue)value).Value.ToString());

            // STEP 1: Check input
                if (value == null)
                    throw new ArgumentException("value must be a valid SimplePropertyValue", "value");

                var valueSimple = value as SimplePropertyValue;
                if (valueSimple == null)
                    throw new ArgumentException("Type Mismatch: PropertyValue object passed for Simple Property assignment must be a SimplePropertyValue");

            // STEP 2: Set value in CLR
                entity.Class.EntityType.SetClrPropertyValue(entity, property, valueSimple.Value);

            // RETURN Success
            return new PropertySetResult((OperationResult.Success | OperationResult.DataChanged), valuePrevious);
        }


        protected override PropertyValue DoGetClrPropertyValue(Entity entity, Property property)
        {
            //System.Diagnostics.Debug.Print("Getting Simple CMF Property {0} value from CLR Property {1}", property.Name, property.CLRPropertyName);
            
            // STEP 1: Get raw value from entity CLR property accessor
                object clrValue = entity.Class.EntityType.GetClrPropertyValue(entity, property);

            // STEP 2: Initialise a new PropertyValue object
                SimplePropertyValue value = Converters.CastTo<SimplePropertyValue>(NewPropertyValue(entity.ToEntitySelection(), property));

            // STEP 3: Set value of result PropertyValue object
                value.Value = clrValue;

            // RETURN: A PropertyValue object, containing the property's value
            return value;
        }


        protected override OperationResult DoValidateProperty(Property property)
        {
            return OperationResult.Success;
        }




        #region Storage Schema Metadata

        protected override void DoFillStorageInfo(CMFSystem system, Schema schema, Property property, StorageTableInfo masterTable, out PropertyStorageInfo propertyStorageInfo, out PropertyStorageInfo valueStorageInfo)
        {
            // STEP 1: Get information about fields required (in schema table) for storage of single value
                valueStorageInfo = property.ValueType.GetStorageInfo(system, schema, property, masterTable);

            // STEP 2: Simple Properties don't require any additional tables, or any property-type specific fields (they consist only of the fields / tables used by the value type)
                propertyStorageInfo = new PropertyStorageInfo(0, 0, masterTable, schema, property);
        }

        #endregion Storage Schema Metadata



        #region Entity Property Storage Implementation

        protected override void DoFillReferencedObjectsInfo(PropertyValue value, List<CMFObjectReference> referencedObjects)
        {
            // STEP 1: Check that property value is compatible with this method + get a reference 
            //         to the collection value "interface"
                var valueNative = value as SimplePropertyValue;
                if (valueNative == null)
                    return;

            // STEP 2: Ensure that property value was property initialised + get references to 
            //         required data
                Entity entity = valueNative.Entity;
                if (entity == null)
                    throw new ArgumentException("PropertyValue passed to GetReferencedObjectsInfo was not property initialised with an Entity reference for the value being stored", "value");

                Property property = valueNative.Property;
                if (property == null)
                    throw new ArgumentException("PropertyValue passed to GetReferencedObjectsInfo was not properly initialised with a Property reference", "value");

                ValueType valueType = property.ValueType;
                if (valueType == null)
                    throw new ArgumentException("The PropertyValue passed to GetReferencedObjectsInfo contained a reference to a property that was not properly initialised with a Value type", "value");

            // STEP 3: Append reference information from each individual value in the 
            //         specified collection
                valueType.GetReferencedObjectsInfo(entity, valueNative.Value, referencedObjects);
        }


        private static object GetPropertyValueData(Entity entity, Property property)
        {
            PropertyValue value = entity.GetPropertyValue(property, true);  // PropertyValue is guaranteed (or exception thrown)

            var valueNative = value as SimplePropertyValue;
            if (valueNative == null) 
                throw new InvalidOperationException("System Misconfiguration. Expected SimplePropertyValue, but GetPropertyValue returned a different Property Value Type");

            return valueNative.Value;
        }


        protected override OperationResult DoCreateValue(Entity entity, PropertyStorageInfo propertyStorageInfo, PropertyStorageInfo valueStorageInfo, IList<RowOperationArgs> operations, RowCreateArgs masterTableOperation)
        {
            Property prop = propertyStorageInfo.Property;
            ValueType valueType = prop.ValueType;

            return valueType.DoCreateValue(
                GetPropertyValueData(entity, prop), 
                valueStorageInfo, 
                operations, 
                masterTableOperation
            );
        }


        protected override OperationResult DoReadValue(Entity entity, PropertyStorageInfo propertyStorageInfo, PropertyStorageInfo valueStorageInfo, IList<ReadArgs> operations, ReadArgs masterTableOperation, EntityReadArgs args)
        {
            // STEP 1: Add fields to master table required by property type
                // TODO: Perform more checks that the masterTableOperation relates to the table we expect to be the "master" table
                foreach (StorageFieldInfo field in propertyStorageInfo.MasterTableFields)
                {
                    masterTableOperation.Fields.Add(field);
                }

                
            // STEP 2: Call on ValueType to append fields for read
                return OperationResult.Success.CombineLinked(
                    propertyStorageInfo.Property.ValueType.DoReadValue(entity, valueStorageInfo, operations, masterTableOperation, args)
                );
        }

        protected override OperationResult DoReadValueProcessData(Entity entity, PropertyStorageInfo propertyStorageInfo, PropertyStorageInfo valueStorageInfo, StorageTableData data, out PropertyValue value, EntityReadArgs args)
        {
            Property prop = propertyStorageInfo.Property;
            ValueType valueType = prop.ValueType;

            // STEP 1: Get raw value
                object valueField;
                if (!valueType.DoReadValueProcessData(entity, valueStorageInfo, data, out valueField, args).IsSuccess())
                {
                    // ERROR: RETURN Failure
                    value = new IndeterminatePropertyValue(entity.ToEntitySelection(), prop, "Error Reading Value");
                    return OperationResult.Failure | OperationResult.SystemError;
                }

            // STEP 2: Wrap value in PropertyValue
                value = new SimplePropertyValue(entity, prop, valueField);

            // RETURN: Success
            return OperationResult.Success;
        }


        protected override OperationResult DoUpdateValue(Entity entity, PropertyStorageInfo propertyStorageInfo, PropertyStorageInfo valueStorageInfo, IList<RowOperationArgs> operations, RowUpdateArgs masterTableOperation)
        {
            Property prop = propertyStorageInfo.Property;
            ValueType valueType = prop.ValueType;

            return valueType.DoUpdateValue(
                GetPropertyValueData(entity, prop),
                valueStorageInfo,
                operations,
                masterTableOperation
            );
        }

        protected override OperationResult DoDeleteValue(Entity entity, PropertyStorageInfo propertyStorageInfo, PropertyStorageInfo valueStorageInfo, IList<RowOperationArgs> operations, RowDeleteArgs masterTableOperation)
        {
            Property prop = propertyStorageInfo.Property;
            ValueType valueType = prop.ValueType;

            return valueType.DoDeleteValue(
                GetPropertyValueData(entity, prop),
                valueStorageInfo,
                operations,
                masterTableOperation
            );
        }

        #endregion // Entity Property Storage Implementation



        #region String Conversion

        protected override string DoPropertyValueToStringDiagnostic(PropertyValue source, Property property, ValueType valueType, PropertyValuePolicy propertyValuePolicy, int recurseLevel, int recurseLevelMax, Dictionary<Guid, Entity> entitiesListed)
        {
            // STEP 1: Check Input
                if (source == null)
                    return "(NULL: No Property Value Defined)";

                var propertyValuePolicyNative = propertyValuePolicy as SimplePropertyValuePolicy;
                var valueSettings = (propertyValuePolicyNative != null) ? propertyValuePolicyNative.ValuePolicy : null;

            // STEP 2: Ensure that property value can be handled as a simple property
                var sourceSimpleValue = source as ISimplePropertyValue;
                if (sourceSimpleValue == null)
                {
                    return "(Internal Error: Supplied value was not a SimplePropertyValue)";
                }

            // RETURN: Result of Value Type ToString operation
            return valueType.ValueToStringDiagnostic(sourceSimpleValue.Value, valueSettings, recurseLevel, recurseLevelMax, entitiesListed);
        }


        protected override string DoPropertyValueToString(PropertyValue source, Property property, ValueType valueType, PropertyValuePolicy propertyValuePolicy)
        {
            // STEP 1: Check Input
                if (source == null)
                    return "(NULL)";

                var propertyValuePolicyNative = propertyValuePolicy as SimplePropertyValuePolicy;
                var valueSettings = (propertyValuePolicyNative != null) ? propertyValuePolicyNative.ValuePolicy : null;

            // STEP 2: Ensure that property value can be handled as a simple property
                var sourceSimpleValue = source as ISimplePropertyValue;
                if (sourceSimpleValue == null)
                {
                    return "(Internal Error: Not a simple property value)";
                }

            // RETURN: Result of Value Type ToString operation
            return valueType.ValueToString(sourceSimpleValue.Value, valueSettings);
        }


        protected override OperationResult DoTryParsePropertyValue(string input, PropertyValue target, Property property, ValueType valueType, PropertyValuePolicy propertyValuePolicy, MessageCollection messages)
        {
            // STEP 1: Check Input
                SimplePropertyValue targetSimpleValue = target as SimplePropertyValue;
                if (targetSimpleValue == null)
                    throw new ArgumentException("Target property value must be a SimplePropertyValue", "target");

                var propertyValuePolicyNative = propertyValuePolicy as SimplePropertyValuePolicy;
                var valueSettings = (propertyValuePolicyNative != null) ? propertyValuePolicyNative.ValuePolicy : null;

            // STEP 2: Attempt to parse input string using logic in Property Value Type
                object value;
                OperationResult result = valueType.TryParse(input, valueSettings, out value, messages);

            // RETURN: Appropriate result / Update value if necessary
            if (result.IsSuccess())
            {
                // Update stored value
                if (!object.Equals(targetSimpleValue.Value, value))
                {
                    targetSimpleValue.Value = value;
                    result |= OperationResult.DataChanged;
                }

                // RETURN: Success
                return result;
            }
            
            if (result.IsValidResult())
            {
                // RETURN: Failure
                return result;
            }

            throw new Exception(String.Format("Internal Error in SimplePropertyType: ValueType TryParse() operation returned an invalid result for property {0}", property.Name));
        }

        #endregion // String Conversion



        #region Static Helper Methods

        public static bool TryGetPropertyValuePolicy(Entity entity, SimplePropertyValue propertyValue, out SimplePropertyValuePolicy result)
        {
            if (entity != null && propertyValue != null && propertyValue.Property != null)
            {
                result = entity.GetPropertyValuePolicy(propertyValue.Property) as SimplePropertyValuePolicy;
                return result != null;
            }

            result = null;
            return false;
        }

        public static bool TryGetValuePolicy(Entity entity, SimplePropertyValue propertyValue, out ValuePolicy result)
        {
            SimplePropertyValuePolicy propertyValuePolicy;
            if (TryGetPropertyValuePolicy(entity, propertyValue, out propertyValuePolicy))
            {
                result = propertyValuePolicy.ValuePolicy;
                return (result != null);
            }

            result = null;
            return false;
        }

        #endregion
    }
}