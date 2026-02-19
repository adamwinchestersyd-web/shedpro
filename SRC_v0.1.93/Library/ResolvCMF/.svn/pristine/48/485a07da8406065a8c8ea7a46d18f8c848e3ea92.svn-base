using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema.ValueTypes;
using Resolv.CMF.Storage;
using Resolv.CMF.Storage.Data;

namespace Resolv.CMF.Schema.ValueTypes
{
    public class StringValueType : ValueValueType<string>
    {
        #region Singleton code

        public static readonly StringValueType Instance;

        /// <summary>
        /// Static constructor instantiates singleton
        /// </summary>
        static StringValueType()
        {
            Instance = new StringValueType();
        }

        /// <summary>
        /// Private constructor ensures that this class cannot be instantiated
        /// </summary>
        protected StringValueType()
        {
        }

        #endregion

        public override int Id
        {
            get { return 10; }
        }

        public override string Title
        {
            get { return "String"; }
        }
        public override string Name
        {
            get { return "string"; }
        }

        public override Type CLRType
        {
            get { return typeof(string); }
        }

        public override PropertyValueTypeSemantics Semantics
        {
            get { return PropertyValueTypeSemantics.Value; }
        }


        protected override ValuePolicy DoGetDefaultValuePolicy(Property targetProperty, string targetFieldKey, EntitySelection targetEntities)
        {
            return new StringValuePolicy(targetProperty, targetFieldKey, targetEntities)
            {
                IsNullable = true,
                DefaultValue = null
            };
        }

        public override int CompareValues(Property property, string fieldKey, object testValue, object compareValue)
        {
            string testString = testValue != null ? testValue.ToString() : null;
            string compareString = compareValue != null ? compareValue.ToString() : null;

            // TODO: Allow property settings to specify ordinal
            return String.CompareOrdinal(testString, compareString);
        }


        #region Storage Schema Metadata

        public override PropertyStorageInfo GetStorageInfo(CMFSystem system, Schema schema, Property property, StorageTableInfo masterTable)
        {
            // STEP 1: Initialise result
                var result = new PropertyStorageInfo(1, 0, masterTable, schema, property);

            // STEP 2: Generate entry for value field
                string fieldName_value = SchemaStorageInfo.FilterStorageObjectName(String.Concat(property.Name, "_Value"));

                result.AddField(
                    CMF_STORAGETAG_Value,
                    new StorageFieldInfo(fieldName_value, StorageFieldType.StringUnicode, 255, true, false, false, StorageCollationType.CaseInsensitive),
                    null
                );

            // RETURN: Information about fields and indexes used by this value
            return result;
        }

        #endregion Storage Schema Metadata



        



        #region String Conversion


        public override OperationResult TryParse(string input, ValuePolicy policy, out object result, MessageCollection messages)
        {
            // No need to do any conversions
            result = input;

            // RETURN: SUCCESS
            return OperationResult.Success;
        }


        protected override string DoValueToString(object input, ValuePolicy policy)
        {
            if (input != null)
                return input.ToString();
            else
                return null;
        }


        #endregion // String Conversion
    }
}