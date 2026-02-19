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
    public class BooleanValueType : ValueValueType<bool>
    {
        #region CMF Constants

        // Inherited
        //public const int CMF_STORAGETAG_Value = 1;

        #endregion



        #region Singleton code

        public static readonly BooleanValueType Instance;

        /// <summary>
        /// Static constructor instantiates singleton
        /// </summary>
        static BooleanValueType()
        {
            Instance = new BooleanValueType();
        }

        /// <summary>
        /// Private constructor ensures that this class cannot be instantiated
        /// </summary>
        protected BooleanValueType()
        {
        }

        #endregion


        public override int Id
        {
            get { return 30; }
        }

        public override string Title
        {
            get { return "Yes/No"; }
        }
        public override string Name
        {
            get { return "boolean"; }
        }

        public override Type CLRType
        {
            get { return typeof(bool); }
        }

        public override PropertyValueTypeSemantics Semantics
        {
            get { return PropertyValueTypeSemantics.Value; }
        }

        public override int CompareValues(Property property, string fieldKey, object testValue, object compareValue)
        {
            var testValueNative = (bool?)testValue;
            var compareValueNative = (bool?)compareValue;

            if (testValueNative == null && compareValueNative == null)
                return 0;

            if (testValueNative == null) // && compareValueNative != null
                return -1;

            if (compareValueNative == null) // testValueNative != null
                return 1;
            
            return testValueNative.Value.CompareTo(compareValueNative.Value);
        }


        protected override ValuePolicy DoGetDefaultValuePolicy(Property targetProperty, string targetFieldKey, EntitySelection targetEntities)
        {
            return new BooleanValuePolicy(targetProperty, targetFieldKey, targetEntities)
                       {
                           IsNullable = false, 
                           DefaultValue = false
                       };
        }


        #region Storage Schema Metadata

        public override PropertyStorageInfo GetStorageInfo(CMFSystem system, Schema schema, Property property, StorageTableInfo masterTable)
        {
            // STEP 1: Initialise result
                var result = new PropertyStorageInfo(1, 0, masterTable, schema, property);

            // STEP 2: Generate entry for value field
                string fieldName_value = SchemaStorageInfo.FilterStorageObjectName(String.Concat(property.Name, "_Value"));

                // TODO: Check property settings for whether item is nullable and indexed etc
                result.AddField(
                    CMF_STORAGETAG_Value,
                    new StorageFieldInfo(fieldName_value, StorageFieldType.Boolean, 0, true, false, false, StorageCollationType.SYSTEMDEFAULT),
                    null
                );

            // RETURN: Information about fields and indexes used by this value
            return result;
        }

        #endregion Storage Schema Metadata




        #region String Conversion

        public override OperationResult TryParse(string input, ValuePolicy policy, out object result, MessageCollection messages)
        {
            // STEP 1: Allow empty string if value is optional
                if (policy != null && policy.IsNullable && String.IsNullOrWhiteSpace(input))
                {
                    // RETURN: NULL
                    result = null;
                    return OperationResult.Success;
                }


            // STEP 2: Check for Yes / No values
                // Initialise Vars
                bool bResult = false;
                bool bResultValid = false;
                input = input.ToUpper();

                // TODO: Perhaps use settings to allow for multi-lingual alternatives
                switch (input) {
                    case "YES":
                        bResult = true;
                        bResultValid = true;
                        break;
                    case "NO":
                        bResult = false;
                        bResultValid = true;
                        break;
                }

            // STEP 3: Delegare to the bool.TryParse() method to test for TRUE / FALSE 
            //         (and possibly 0 / 1?)
                if (!bResultValid)
                {
                    bResultValid = bool.TryParse(input, out bResult);
                }

            // STEP 4: RETURN FAILURE if we could not parse
                if (!bResultValid)
                {
                    messages.Add(
                        MessageType.ValidationError,
                        "Please enter one of: Yes, No, True, False, 0 or 1",
                        "",
                        ERRCODE_ParseError
                        );

                    result = null;
                    return OperationResult.Failure | OperationResult.ValidationError;
                }


            // RETURN: Parsed Result + SUCCESS
            result = bResult;
            return OperationResult.Success;
        }


        protected override string DoValueToString(object input, ValuePolicy policy)
        {
            bool booleanData;

            if (input == null)
            {
                return null;
            }

            if (input is bool)
            {
                return (((bool) input) == false) ? "No" : "Yes";
            }

            if (input is int)
            {
                return (((int) input) == 0) ? "No" : "Yes";
            }

            if (bool.TryParse(input.ToString(), out booleanData))
            {
                return (booleanData == false) ? "No" : "Yes";
            }

            throw new ArgumentException("Value is of wrong type. Must be boolean");
        }

        #endregion // String Conversion


    }
}
