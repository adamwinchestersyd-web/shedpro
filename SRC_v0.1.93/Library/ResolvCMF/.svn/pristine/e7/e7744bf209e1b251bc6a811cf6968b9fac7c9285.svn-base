using System;
using System.Collections.Generic;
using Resolv.CMF.Entities;
using Resolv.CMF.Storage;
using Resolv.CMF.Storage.Data;

namespace Resolv.CMF.Schema.ValueTypes
{
    /// <summary>
    /// Base class for defining value types and how they are converted to database values
    /// </summary>
    public abstract class ValueType
    {
        public static readonly string ERRCODE_ParseError = "PARSEERROR";


        // Prevent direct instantiation
        protected ValueType()
        {
        }


        public abstract int CompareValues(Property property, string fieldKey, object testValue, object compareValue);


        /// <summary>
        /// Returns information about the field(s) and indexes used to store data for the value type.
        /// </summary>
        /// <param name="system"></param>
        /// <param name="schema"></param>
        /// <param name="property"></param>
        /// <returns></returns>
        public abstract PropertyStorageInfo GetStorageInfo(CMFSystem system, Schema schema, Property property, StorageTableInfo masterTable);


        /// <summary>
        /// Fills the specified list with information about CMFObjects referenced by this property value
        /// </summary>
        /// <param name="entity"> </param>
        /// <param name="value">data to inspect</param>
        /// <param name="referencedObjects">List to fill with return information</param>
        public abstract void GetReferencedObjectsInfo(Entity entity, object value, List<CMFObjectReference> referencedObjects);


        /// <summary>
        /// Returns a default value policy for a value of this type associated with the 
        /// specified field within the specified property.
        /// </summary>
        /// <param name="targetProperty"></param>
        /// <param name="targetFieldKey"></param>
        /// <returns></returns>
        public ValuePolicy GetDefaultValuePolicy(Property targetProperty, string targetFieldKey, EntitySelection targetEntities)
        {
            if (targetProperty == null)
                throw new ArgumentNullException();

            return DoGetDefaultValuePolicy(targetProperty, targetFieldKey, targetEntities);
        }


        /// <summary>
        /// Returns a default value policy for a value of this type associated with the 
        /// specified field within the specified property.
        /// </summary>
        /// <param name="targetProperty"> </param>
        /// <param name="targetFieldKey"> </param>
        /// <param name="targetEntities"> </param>
        /// <returns></returns>
        protected abstract ValuePolicy DoGetDefaultValuePolicy(Property targetProperty, string targetFieldKey, EntitySelection targetEntities);


        /// <summary>
        /// Method called to process data returned from read operation and assign it to 
        /// in-memory data members.
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="valueStorageInfo"></param>
        /// <param name="data"></param>
        /// <param name="value"></param>
        /// <param name="args"></param>
        /// <returns></returns>
        public abstract OperationResult DoReadValueProcessData(Entity entity, PropertyStorageInfo valueStorageInfo, StorageTableData data, out object value, EntityReadArgs args);


        /// <summary>
        /// Method called to modify base table read operation and optionally join 
        /// additional tables/data into base read operation.
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="valueStorageInfo"></param>
        /// <param name="operations"></param>
        /// <param name="masterTableOperation"></param>
        /// <param name="args"></param>
        /// <returns></returns>
        public virtual OperationResult DoReadValue(Entity entity, PropertyStorageInfo valueStorageInfo, IList<ReadArgs> operations, ReadArgs masterTableOperation, EntityReadArgs args)
        {
            // STEP 1: Add fields to master table required by value type
                StorageTableInfo table;
                if (masterTableOperation.Tables.TryGetItemByName(valueStorageInfo.MasterTableName, out table))
                {
                    foreach (StorageFieldInfo field in valueStorageInfo.MasterTableFields)
                    {
                        masterTableOperation.Fields.Add(field);
                    }                    
                }
            // RETURN: Success
            return OperationResult.Success;
        }

        /// <summary>
        /// Method called to prepare a write operation for a new entity property value
        /// </summary>
        /// <param name="value"></param>
        /// <param name="valueStorageInfo"></param>
        /// <param name="operations"></param>
        /// <param name="masterTableOperation"></param>
        /// <returns></returns>
        public abstract OperationResult DoCreateValue(object value, PropertyStorageInfo valueStorageInfo, IList<RowOperationArgs> operations, RowCreateArgs masterTableOperation);

        /// <summary>
        /// Method called to prepare an update operation that will overwrite an existing 
        /// revision of an entity property value
        /// </summary>
        /// <param name="value"></param>
        /// <param name="valueStorageInfo"></param>
        /// <param name="operations"></param>
        /// <param name="masterTableOperation"></param>
        /// <returns></returns>
        public abstract OperationResult DoUpdateValue(object value, PropertyStorageInfo valueStorageInfo, IList<RowOperationArgs> operations, RowUpdateArgs masterTableOperation);

        /// <summary>
        /// Method called to prepare a delete operation that will delete an existing 
        /// entity property value. This is generally achieved by specifying any additional 
        /// tables / delete operations to flow on from the master table/revision delete 
        /// operation.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="valueStorageInfo"></param>
        /// <param name="operations"></param>
        /// <param name="masterTableOperation"></param>
        /// <returns></returns>
        public abstract OperationResult DoDeleteValue(object value, PropertyStorageInfo valueStorageInfo, IList<RowOperationArgs> operations, RowDeleteArgs masterTableOperation);

        /// <summary>
        /// Method called when in-memory entity property value changes. Custom behaviour 
        /// that should occur on a change of value can be attached here.
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="property"></param>
        /// <param name="changeType"> </param>
        /// <param name="newFieldKey"> </param>
        /// <param name="newValue"></param>
        /// <param name="previousFieldKey"> </param>
        /// <param name="previousValue"></param>
        /// <param name="args"></param>
        public abstract void OnSetValue(Entity entity, Property property, EntityPropertyChangeType changeType, object newFieldKey, object newValue, object previousFieldKey, object previousValue, PropertySetArgs args);


        /// <summary>
        /// Provides an opportunity to filter/convert a return value
        /// </summary>
        /// <param name="entity"> </param>
        /// <param name="property"></param>
        /// <param name="fieldKey">Property value sub-field key. For collections this is the index/key of the item holding the value</param>
        /// <param name="value"></param>
        /// <returns></returns>
        public virtual void OnGetValue(Entity entity, Property property, object fieldKey, ref object value)
        {
            // Default implementation: do nothing
        }


        /*
        /// <summary>
        /// Returns information about the index(es) used to provide quick access to values
        /// </summary>
        /// <param name="property"></param>
        /// <param name="storageDevice"></param>
        /// <param name="table">Reference to the table that will be used to store data of this value type</param>
        /// <param name="fields"></param>
        /// <param name="isUniqueRequirement"></param>
        /// <param name="isClusterValue"></param>
        /// <param name="requiredIndexes">Required indexes</param>
        /// <param name="searchIndexes">Optional indexes only required if property is going to be "filterable"</param>
        public abstract void GetFieldIndexInfo(Property property, StorageDevice storageDevice, StorageTableInfo table, IList<StorageFieldInfo> fields, bool isUniqueRequirement, bool isClusterValue, out IEnumerable<StorageIndexInfo> requiredIndexes, out IEnumerable<StorageIndexInfo> searchIndexes);
        // TODO: Consider a method that could specify additional tables for searching. At present however there is not enough flexibility in the PropertyValueType interface to allow for radically different indexing schemes
        */


        /// <summary>
        /// Unique, descriptive string identifier for value type
        /// </summary>
        public abstract string Name
        {
            get;
        }

        /// <summary>
        /// User-friendly title for the value type. This will be shown in the User Interface
        /// </summary>
        public abstract string Title
        {
            get;
        }

        /// <summary>
        /// Numeric PropertyType ID. This value will be stored in the database with any property 
        /// definition that uses the type (e.g. integer / float / string / entityReference / classReference ).
        /// </summary>
        public abstract int Id
        {
            get;
        }

        /// <summary>
        /// Returns the .NET CLR type (e.g. Int32, String, Entity) that corresponds with the CMF value type
        /// </summary>
        public abstract Type CLRType
        {
            get;
        }

        /// <summary>
        /// Returns a bitmask enum containing information about the behaviour of the value (i.e. is it a 
        /// value, or a reference to an entity or object - and for references, is the reference considered 
        /// a reference to a child object, or merely a link)
        /// </summary>
        public abstract PropertyValueTypeSemantics Semantics
        {
            get;
        }

        /// <summary>
        /// Returns the default "empty" value for this value type as it should be prepared for 
        /// the specified property (based on how it is configured to accept null values and 
        /// other options)
        /// </summary>
        /// <returns></returns>
        public object GetDefaultValue(Property property, Domain domain)
        {
            return this.GetDefaultValuePolicy(property, null, new EntitySelection(domain)).DefaultValue;
        }

        ///// <summary>
        ///// Returns the default "empty" value for this value type
        ///// </summary>
        ///// <param name="isNullable"> </param>
        //public abstract object GetDefaultValue(bool isNullable);


        /// <summary>
        /// Attempts to parse the specified input string (likely fed directly from user input) and return it 
        /// as the correct CLR Type for this CMF value type.
        /// </summary>
        /// <param name="input"></param>
        /// <param name="policy"> </param>
        /// <param name="result">Converted value (if possible)</param>
        /// <param name="messages">Messages intended for the user (if any). This is typically used to explain conversion failures</param>
        /// <returns>An OperationResult value indicating whether the conversion was successful or not. Additional information may be returned about the nature of the failure.</returns>
        public abstract OperationResult TryParse(string input, ValuePolicy policy, out object result, MessageCollection messages);


        /// <summary>
        /// Generates a string from the specified property value. This is the "mirror" function to TryParse()
        /// </summary>
        /// <param name="value">Value data, from within PropertyValue</param>
        /// <param name="policy"> </param>
        /// <returns></returns>
        public string ValueToString(object value, ValuePolicy policy)
        {
            // STEP 1: Try custom formatter
                string result;
                if (DoTryValueToStringCustomFormatter(value, policy, out result))
                {
                    return result;
                }

            // STEP 2: Call on ValueToString implementation for Value Type
                return DoValueToString(value, policy);
        }

        /// <summary>
        /// Generates a string from the specified property value. This is the "mirror" function to TryParse()
        /// </summary>
        /// <param name="value">Value data, from within PropertyValue</param>
        /// <param name="policy"> </param>
        /// <returns></returns>
        protected abstract string DoValueToString(object value, ValuePolicy policy);

        /// <summary>
        /// Calls on specified custom string formatter specified in value policy (if provided)
        /// </summary>
        /// <param name="value"></param>
        /// <param name="policy"></param>
        /// <param name="result"></param>
        /// <returns></returns>
        protected virtual bool DoTryValueToStringCustomFormatter(object value, ValuePolicy policy, out string result)
        {
            if (policy == null || policy.TextLabelFormatProvider == null)
            {
                result = null;
                return false;
            }

            result = string.Format(
                policy.TextLabelFormatProvider,
                String.IsNullOrEmpty(policy.TextLabelFormatString)
                    ? "{0:g}"
                    : String.Concat("{0:", policy.TextLabelFormatString, "}"),
                new[] { value }
                );

            return true;
        }

        /// <summary>
        /// Generates a string from the specified property value for use in debug output.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="policy"> </param>
        /// <param name="recurseLevel"></param>
        /// <param name="recurseLevelMax"></param>
        /// <param name="entitiesListed"> </param>
        /// <returns></returns>
        public abstract string ValueToStringDiagnostic(object value, ValuePolicy policy, int recurseLevel, int recurseLevelMax, Dictionary<Guid, Entity> entitiesListed);


        public bool ValueReferenceMatchesFilter(ReferenceInfo filter)
        {
            var semantics = this.Semantics;

            // Exclude ALL non-reference semantics
            if ((semantics & (PropertyValueTypeSemantics.EntityReference | PropertyValueTypeSemantics.ObjectReference)) == PropertyValueTypeSemantics.UNDEFINED)
                return false;

            // All reference targets are dependencies of their source - if TargetIsSourceDependency 
            // has been requested then we MUST match regardless of finer semantics.
            if (filter.HasFlag(ReferenceInfo.TargetIsSourceDependency))
                return true;

            // Match child references
            if (filter.HasFlag(ReferenceInfo.TargetIsChild) && semantics.HasFlag(PropertyValueTypeSemantics.ReferenceIsChild))
                return true;

            // Match backpointer references
            if (filter.HasFlag(ReferenceInfo.TargetIsBackpointer) && semantics.HasFlag(PropertyValueTypeSemantics.ReferenceIsBackpointer))
                return true;

            // Reference doesn't match the criteria
            return false;
        }


    }
}