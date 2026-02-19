using System;
using System.Collections.Generic;
using System.Text;
using Resolv.CMF.Entities;
using Resolv.CMF.Storage;
using Resolv.CMF.Storage.Data;
using Resolv.Extensions.System;
using ValueType = Resolv.CMF.Schema.ValueTypes.ValueType;

namespace Resolv.CMF.Schema
{
    /// <summary>
    /// Base class for collection property type definitions. A Collection property is one that accepts 
    /// any number of values (zero or more). Collection properties use values that derive from 
    /// CollectionPropertyValue.
    /// </summary>
    public abstract class CollectionPropertyType : PropertyType
    {
        // TODO: Incorporate entity reference tracking in this class (see SimplePropertyValueType as a guide)
        #region CMF Constants


        /// <summary>
        /// Foreign Key to Version Id (stored in master table)
        /// </summary>
        public const int CMF_STORAGETAG_VID_FK = 1;


        public const int CMF_STORAGETAG_ValueTable = 2;

        /// <summary>
        /// Version Id ("Collection Id")
        /// </summary>
        public const int CMF_STORAGETAG_VID = 3;

        /// <summary>
        /// "Key" within the collection (i.e. index)
        /// </summary>
        public const int CMF_STORAGETAG_Key = 4;

        /// <summary>
        /// Primary Key
        /// </summary>
        public const int CMF_STORAGETAG_RowId = 5;

        #endregion



        protected override EntityPropertyChangedArgs DoNewPropertyChangedArgs(Entity entity, Property property, PropertyValue previousValue, PropertyValue newValue, EntityPropertyChangeType changeType, PropertySetArgs args)
        {
            return new CollectionPropertyChangedArgs(entity, property, null, null, previousValue, newValue, changeType, args);
        }

        protected override int DoComparePropertyValue(Property property, PropertyValue testValue, PropertyValue comparedValue)
        {
            throw new NotImplementedException("Cannot sort on collection properties");
        }


        protected override bool DoTestPropertyValueContains(Property property, PropertyValue testValue, PropertyValue comparedValue)
        {
            var testValueNative = Converters.CastTo<CollectionPropertyValue>(testValue);
            var comparedValueNative = Converters.CastTo<CollectionPropertyValue>(comparedValue);

            if (testValueNative.Count == 0)
                return true;

            if (comparedValueNative.Count == 0)
                return false;

            
            foreach (KeyValuePair<object,object> item in testValueNative)
            {
                bool found = false;
                foreach (KeyValuePair<object,object> comparedItem in comparedValueNative)
                {
                    if (Equals(item.Value, comparedItem.Value))
                    {
                        found = true;
                        break;
                    }
                }

                if (!found)
                    return false;
            }

            return true;
        }




        protected override PropertyValuePolicy DoGetDefaultPropertyValuePolicy(EntitySelection entities, Property property)
        {
            return new CollectionPropertyValuePolicy(property, entities);
        }


        protected override PropertyValue DoNewDefaultValue(EntitySelection entities, Property property, PropertyValuePolicy policy)
        {
            // STEP 1: Ensure property value policy is of the expected type
                var policyNative = Converters.CastTo<CollectionPropertyValuePolicy>(
                    policy,
                    String.Concat("Property Value Policy used with collection in property \"",property.Name, "\" is of an unknown type ({1}). Should be derived from {0}"),
                    ensureNonNull:true
                    );

            // STEP 2: Initialise new CollectionPropertyValue of the correct type
                var result = this.NewPropertyValue(entities, property) as CollectionPropertyValue;
                if (result == null)
                    throw new Exception("System Error. Call to CollectionPropertyType.NewPropertyValue did not return a CollectionPropertyValue-derived object");

            // TODO: Place code to iterate over DefaultItems property of settings and place values into the new collection object


            // RETURN: New, initialised default property value from settings
            return result;
        }


        protected override string DoPropertyValueToString(PropertyValue source, Property property, ValueType valueType, PropertyValuePolicy propertyValuePolicy)
        {
            // STEP 1: Check input
                var sourceCollection = source as CollectionPropertyValue;
                if (sourceCollection == null)
                {
                    return "(internal error: not a collection)";
                }

                var propertyValuePolicyNative = propertyValuePolicy as CollectionPropertyValuePolicy;
                

            // STEP 2: Initialise Vars
                var sb = new StringBuilder();
                bool isNotFirst = false;

            // STEP 3: Iterate over collection, building a comma separated list of values
                foreach (KeyValuePair<object, object> item in sourceCollection)
                {
                    string keyString = (item.Key != null) ? item.Key.ToString() : null;

                    if (isNotFirst)
                        sb.Append(", ");
                    else
                        isNotFirst = true;

                    var valuePolicyNative = (propertyValuePolicyNative != null) 
                        ? propertyValuePolicyNative.GetValuePolicy(keyString) 
                        : null;


                    sb.Append(valueType.ValueToString(item.Value, valuePolicyNative));
                }

            // RETURN: String representation of collection contents
            return sb.ToString();
        }


        protected override string DoPropertyValueToStringDiagnostic(PropertyValue source, Property property, ValueType valueType, PropertyValuePolicy propertyValuePolicy, int recurseLevel, int recurseLevelMax, Dictionary<Guid, Entity> entitiesListed)
        {
            // STEP 1: Check input
                var sourceCollection = source as CollectionPropertyValue;
                if (sourceCollection == null)
                {
                    return "(internal error: not a collection)";
                }

                var propertyValuePolicyNative = propertyValuePolicy as CollectionPropertyValuePolicy;
                //var valuePolicy = (propertyValuePolicyNative != null) ? propertyValuePolicyNative.GetItemValuePolicy() : null;

            // STEP 2: Initialise Vars
                var result = new StringBuilder("Collection (");
                string indent = new String(' ', (recurseLevel + 1) * 6);  // 6-character indent

            // STEP 3: Iterate over collection, building a comma separated list of values
                result.Append(sourceCollection.Count);
                result.Append((sourceCollection.Count == 1) ? " item)" : " items)");

                foreach (KeyValuePair<object, object> item in sourceCollection)
                {
                    string keyString = (item.Key != null) ? item.Key.ToString() : null;

                    var valuePolicyNative = (propertyValuePolicyNative != null)
                                            ? propertyValuePolicyNative.GetValuePolicy(keyString)
                                            : null;

                    result.Append("\r\n");
                    result.Append(indent);

                    result.Append("[");
                    result.Append(keyString ?? "(NULL)");
                    result.Append("] = ");

                    result.Append(valueType.ValueToStringDiagnostic(item.Value, valuePolicyNative, recurseLevel, recurseLevelMax, entitiesListed));
                }

            // RETURN: String representation of collection contents
            return result.ToString();  
        }


        public override void OnSetValue(Entity entity, Property property, EntityPropertyChangeType changeType, object newFieldKey, object newFieldValue, PropertyValue newPropertyValue, object previousFieldKey, object previousFieldValue, PropertyValue previousPropertyValue, PropertySetArgs args)
        {
            // TODO: Improve performance here. It could be possible to identify common elements in new and old 
            //       property values and *not* call OnSetPropertyValue for each of the individual "data type" 
            //       values. Then again, this method is not used very often to "replace" an entire collection 
            //       (more often on initialisation where the current method will perform just fine)

            ValueType valueType = property.ValueType;
            if (valueType == null)
                return;

            switch (changeType)
            {
                case EntityPropertyChangeType.ValueChanged:
                    // A wholesale change has happened in the collection
                    {
                        // "Unset" old property values
                        var prevValueNative = previousPropertyValue as CollectionPropertyValue;
                        if (prevValueNative != null)
                        {
                            foreach (var key in prevValueNative.Keys)
                            {
                                var value = prevValueNative.GetValue(key);
                                valueType.OnSetValue(entity, property, EntityPropertyChangeType.ItemRemoved, null, null, key, value, args);
                            }
                        }

                        // "Set" new property values
                        var newValueNative = newPropertyValue as CollectionPropertyValue;
                        if (newValueNative != null)
                        {
                            foreach (var key in newValueNative.Keys)
                            {
                                var value = newValueNative.GetValue(key);
                                valueType.OnSetValue(entity, property, EntityPropertyChangeType.ItemAdded, key, value, null, null, args);
                            }
                        }
                    }
                    break;

                case EntityPropertyChangeType.ItemAdded:
                    valueType.OnSetValue(entity, property, EntityPropertyChangeType.ItemAdded, newFieldKey, newFieldValue, null, null, args);
                    break;

                case EntityPropertyChangeType.ItemRemoved:
                    valueType.OnSetValue(entity, property, EntityPropertyChangeType.ItemAdded, null, null, previousFieldKey, previousFieldValue, args);
                    break;

                case EntityPropertyChangeType.ItemKeyChanged:
                case EntityPropertyChangeType.ItemValueChanged:
                    valueType.OnSetValue(entity, property, EntityPropertyChangeType.ItemAdded, newFieldKey, newFieldValue, previousFieldKey, previousFieldValue, args);
                    break;

            }


        }



        #region Storage Schema Metadata

        protected override void DoFillStorageInfo(CMFSystem system, Schema schema, Property property, StorageTableInfo masterTable, out PropertyStorageInfo propertyStorageInfo, out PropertyStorageInfo valueStorageInfo)
        {
            // STEP 1: Build information for master table
                string fieldName_versionIdFk = SchemaStorageInfo.FilterStorageObjectName(String.Concat(property.Name, "_VID"));
                var fieldVersionIdFk = new StorageFieldInfo(
                    fieldName_versionIdFk,
                    StorageFieldType.Guid,
                    0,
                    true,
                    false,
                    false,
                    StorageCollationType.SYSTEMDEFAULT
                );

            // STEP 2: Build information for property value table
                var valueStorageTable = new StorageTableInfo(GetStorageTableName(property));
                var fieldRowId = new StorageFieldInfo(
                    "RowID",
                    StorageFieldType.NumberInteger,
                    8,
                    false,
                    true,
                    true,
                    StorageCollationType.SYSTEMDEFAULT
                );
                var fieldVersionId = new StorageFieldInfo(
                    "VID",
                    StorageFieldType.Guid,
                    0,
                    false,
                    false,
                    false,
                    StorageCollationType.SYSTEMDEFAULT
                );

            // STEP 3: Add fields for master table, and for child "values" table
                propertyStorageInfo = new PropertyStorageInfo(4, 1, masterTable, schema, property);
                propertyStorageInfo.AddField(CMF_STORAGETAG_VID_FK, fieldVersionIdFk, masterTable);

                propertyStorageInfo.AddTable(CMF_STORAGETAG_ValueTable, valueStorageTable);
                propertyStorageInfo.AddField(CMF_STORAGETAG_RowId, fieldRowId, valueStorageTable);
                propertyStorageInfo.AddField(CMF_STORAGETAG_VID, fieldVersionId, valueStorageTable);

                // Append field(s) for key
                GetStorageInfo_KeyFields(system, propertyStorageInfo, valueStorageTable);

                // Get information about fields required (in value table) for storage of single value
                valueStorageInfo = property.ValueType.GetStorageInfo(system, schema, property, valueStorageTable);

        }

        protected abstract void GetStorageInfo_KeyFields(CMFSystem system, PropertyStorageInfo propertyStorageInfo, StorageTableInfo valueStorageTable);


        #endregion Storage Schema Metadata




        #region Entity Property Storage Implementation


        protected override void DoFillReferencedObjectsInfo(PropertyValue value, List<CMFObjectReference> referencedObjects)
        {
            // STEP 1: Check that property value is compatible with this method + get a reference 
            //         to the collection value "interface"
                CollectionPropertyValue valueNative = value as CollectionPropertyValue;
                if (valueNative == null)
                    return;

            // STEP 2: Ensure that property value was property initialised + get references to 
            //         required data
                Entity entity = valueNative.Entity;
                if (entity == null)
                    throw new ArgumentException("value", "PropertyValue passed to GetReferencedObjectsInfo was not property initialised with an Entity reference for the value being stored");

                Property property = valueNative.Property;
                if (property == null)
                    throw new ArgumentException("value", "PropertyValue passed to GetReferencedObjectsInfo was not properly initialised with a Property reference");

                ValueType valueType = property.ValueType;
                if (valueType == null)
                    throw new ArgumentException("value.Property", "The PropertyValue passed to GetReferencedObjectsInfo contained a reference to a property that was not properly initialised with a Value type");

            // STEP 3: Append reference information from each individual value in the 
            //         specified collection
                foreach (KeyValuePair<object,object> valueItem in valueNative)
                {
                    valueType.GetReferencedObjectsInfo(entity, valueItem.Value, referencedObjects);
                }
        }


        protected virtual CollectionPropertyValue GetPropertyValue(Entity entity, Property property)
        {
            PropertyValue value = entity.GetPropertyValue(property, true);  // PropertyValue result is guaranteed (or an exception will be thrown)

            var valueNative = value as CollectionPropertyValue;
            if (valueNative == null)
                throw new InvalidOperationException("System Misconfiguration. Expected CollectionPropertyValue, but GetPropertyValue returned a different Property Value Type");

            return valueNative;
        }


        protected void CollectionDelete(CollectionPropertyValue value, PropertyStorageInfo propertyStorageInfo, PropertyStorageInfo valueStorageInfo, IList<RowOperationArgs> operations)
        {
            if ((value == null) || (value.VersionIdStored == Guid.Empty))
                return;

            // STEP 1: Initialise variables
                StorageTableInfo valueTable = propertyStorageInfo.GetTableByTag(CMF_STORAGETAG_ValueTable);
                StorageFieldInfo fldVID = propertyStorageInfo.GetFieldByTag(CMF_STORAGETAG_VID);

                Guid vid = value.VersionIdStored;

            // STEP 2: Enqueue delete operation for all rows matching collection's VID
                operations.Add(
                    new RowDeleteArgs(
                        valueTable,
                        new FieldValueCollection() {
                            { fldVID, vid }
                        }
                    )
                );

            // STEP 3: Update VersionId / VersionId stored flags
                // TODO: Need to provide a hook for successful save of collection and only update this *then*. For now this will do however.
                value.VersionIdStored = Guid.Empty;

                if (value.Count == 0)
                    value.VersionId = Guid.Empty;

        }


        protected void CollectionCreate(CollectionPropertyValue value, PropertyStorageInfo propertyStorageInfo, PropertyStorageInfo valueStorageInfo, IList<RowOperationArgs> operations)
        {
            StorageTableInfo valueTable = propertyStorageInfo.GetTableByTag(CMF_STORAGETAG_ValueTable);
            //StorageFieldInfo fldRowId = propertyStorageInfo.GetFieldByTag(CMF_STORAGETAG_RowId);
            StorageFieldInfo fldKey = propertyStorageInfo.GetFieldByTag(CMF_STORAGETAG_Key);
            StorageFieldInfo fldVID = propertyStorageInfo.GetFieldByTag(CMF_STORAGETAG_VID);

            Guid vid = value.VersionId;
            Property property = propertyStorageInfo.Property;
            ValueType valueType = property.ValueType;


            foreach (KeyValuePair<object, object> item in value)
            {
                RowCreateArgs itemRow = new RowCreateArgs(
                    valueTable,
                    new FieldValueCollection() {
                        { fldVID, vid },
                        { fldKey, item.Key }
                    });

                operations.Add(itemRow);
                valueType.DoCreateValue(item.Value, valueStorageInfo, operations, itemRow);
            }

            // TODO: Need to provide a hook for successful save of collection and only update 
            //       this *then*. For now this will do however.
            value.VersionIdStored = value.VersionId;
        }




        protected override OperationResult DoReadValue(Entity entity, PropertyStorageInfo propertyStorageInfo, PropertyStorageInfo valueStorageInfo, IList<ReadArgs> operations, ReadArgs masterTableOperation, EntityReadArgs args)
        {
            // STEP 1: Add fields to master table required by property type
                // TODO: Perform more checks that the masterTableOperation relates to the table we expect to be the "master" table
                foreach (StorageFieldInfo field in propertyStorageInfo.MasterTableFields)
                {
                    masterTableOperation.Fields.Add(field);
                }

            return OperationResult.Success;
        }

        protected override OperationResult DoReadValueProcessData(Entity entity, PropertyStorageInfo propertyStorageInfo, PropertyStorageInfo valueStorageInfo, StorageTableData data, out PropertyValue value, EntityReadArgs args)
        {
            // Initialise field and table references
                var valueTable = propertyStorageInfo.GetTableByTag(CMF_STORAGETAG_ValueTable);

                var fldVidFk = propertyStorageInfo.GetFieldByTag(CMF_STORAGETAG_VID_FK);
                var fldVid = propertyStorageInfo.GetFieldByTag(CMF_STORAGETAG_VID);
                var fldKey = propertyStorageInfo.GetFieldByTag(CMF_STORAGETAG_Key);

                var property = propertyStorageInfo.Property;

            // STEP 1: Get "VersionID" of current collection contents
                Guid versionId = data.GetValue<Guid>(fldVidFk, Guid.Empty);

            // STEP 2: Initialise new CollectionPropertyValue-derived Property Value (dependent on NewPropertyValue override 
            //         in concrete CollectionPropertyType class)
                value = NewPropertyValue(entity.ToEntitySelection(), property);
                CollectionPropertyValue valueNative = value as CollectionPropertyValue;
                if (valueNative == null)
                    throw new InvalidOperationException("Type Mismatch: Expected property value derived from CollectionPropertyValue, but NewPropertyValue returned a different property type");

            // STEP 3: Get data for collection
                ReadArgs collectionReadArgs = new ReadArgs(
                        valueTable,
                        valueTable.Fields,
                        new FieldValueCollection()
                        {
                            { fldVid, versionId }
                        }
                    );
                collectionReadArgs.Sort.Add(fldKey, 1);  // Sort Ascending by key

                // TODO: Implement native DBReader method for extracting collection data, rather than this double-handling. Or better yet, a 
                //       wrapper class for native data, that exposes a custom iterator / access mechanism
                StorageTableData collectionData;
                property.Environment.StorageDevice.Read(entity.Environment, collectionReadArgs, out collectionData);

            // STEP 4: Fill collection + Update Version Id / Version Id Stored
                valueNative.Fill(propertyStorageInfo, valueStorageInfo, collectionData, args);

            return OperationResult.Success;
        }




        protected override OperationResult DoCreateValue(Entity entity, PropertyStorageInfo propertyStorageInfo, PropertyStorageInfo valueStorageInfo, IList<RowOperationArgs> operations, RowCreateArgs masterTableOperation)
        {
            // STEP 1: Get property value
                var propValue = GetPropertyValue(entity, propertyStorageInfo.Property);

            // STEP 2: Abort if there are no items to write (leaving VID foreign Key field NULL)
                if ((propValue == null) || (propValue.Count == 0))
                {
                    if (propValue != null)
                    {
                        propValue.VersionId = Guid.Empty;
                        propValue.VersionIdStored = Guid.Empty;
                    }

                    return OperationResult.Success | OperationResult.Cancelled;
                }

            // STEP 3: Add VersionID to master table
                var fldVidFk = propertyStorageInfo.GetFieldByTag(CMF_STORAGETAG_VID_FK);
                masterTableOperation.Row.Values.Add(fldVidFk, propValue.VersionId);

            // STEP 4: Add operations for creation of rows in collection table
                CollectionCreate(propValue, propertyStorageInfo, valueStorageInfo, operations);

            return OperationResult.Success | OperationResult.DataChanged;
        }



        protected override OperationResult DoUpdateValue(Entity entity, PropertyStorageInfo propertyStorageInfo, PropertyStorageInfo valueStorageInfo, IList<RowOperationArgs> operations, RowUpdateArgs masterTableOperation)
        {
            // STEP 1: Get property value
                var propValue = GetPropertyValue(entity, propertyStorageInfo.Property);

            // Add VersionID to master table
                var fldVidFk = propertyStorageInfo.GetFieldByTag(CMF_STORAGETAG_VID_FK);
                if ((propValue == null) || (propValue.Count == 0))
                    masterTableOperation.Row.Values.Add(fldVidFk, null);
                else
                    masterTableOperation.Row.Values.Add(fldVidFk, propValue.VersionId);
                
            // Add operations for delete / re-creation of rows in collection table
                CollectionDelete(propValue, propertyStorageInfo, valueStorageInfo, operations);

            // Add operations to re-create rows in collection table + update StoredVersionID
                if ((propValue != null) && (propValue.Count > 0))
                    CollectionCreate(propValue, propertyStorageInfo, valueStorageInfo, operations);

            return OperationResult.Success | OperationResult.DataChanged;
        }



        protected override OperationResult DoDeleteValue(Entity entity, PropertyStorageInfo propertyStorageInfo, PropertyStorageInfo valueStorageInfo, IList<RowOperationArgs> operations, RowDeleteArgs masterTableOperation)
        {
            // TODO: Implement deletion of collection data when deleting all revision history

            return OperationResult.Success;
        }

        #endregion // Entity Property Storage Implementation



        #region Static Helper Methods

        /// <summary>
        /// Gets the name of the "master" table used to store data for this schema
        /// </summary>
        /// <returns></returns>
        protected string GetStorageTableName(Property property)
        {
            return property.Environment.StorageDevice.GetFilteredStorageTableName(
                String.Concat(
                    new string[]
                        {
                            "RSCMF_PropertyData__", 
                            property.Domain.Name, 
                            "__", 
                            property.Name
                        }
                )
            );
        }

        // TODO: Eliminate this if possible. Could be made a single method in base PropertyValue class (as that is the only place from which this is called)
        public static bool TryGetPropertyValuePolicy(Entity entity, CollectionPropertyValue propertyValue, out CollectionPropertyValuePolicy result)
        {
            if (entity != null && propertyValue != null && propertyValue.Property != null)
            {
                result = entity.GetPropertyValuePolicy(propertyValue.Property) as CollectionPropertyValuePolicy;
                return result != null;
            }

            result = null;
            return false;
        }

        // TODO: Eliminate this if possible. Could be made a single method in base PropertyValue class (as that is the only place from which this is called)
        public static bool TryGetItemValuePolicy(Entity entity, CollectionPropertyValue propertyValue, string itemKey, out ValuePolicy result)
        {
            CollectionPropertyValuePolicy propertyValuePolicy;
            if (TryGetPropertyValuePolicy(entity, propertyValue, out propertyValuePolicy))
            {
                result = propertyValuePolicy.GetValuePolicy(itemKey);
                return (result != null);
            }

            result = null;
            return false;
        }

        #endregion

    }
}
