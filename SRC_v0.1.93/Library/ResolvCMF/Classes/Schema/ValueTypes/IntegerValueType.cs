using Resolv.CMF.Entities;
using Resolv.CMF.Schema.DataTypes;
using Resolv.CMF.Storage;
using System;
using System.Numerics;

namespace Resolv.CMF.Schema.ValueTypes
{
    public class IntegerValueType : ValueValueType<int>
    {
        #region CMF Constants

        // Inherited
        //public const int CMF_STORAGETAG_Value = 1;

        #endregion



        #region Singleton code

        public static readonly IntegerValueType Instance;

        /// <summary>
        /// Static constructor instantiates singleton
        /// </summary>
        static IntegerValueType()
        {
            Instance = new IntegerValueType();
        }

        /// <summary>
        /// Private constructor ensures that this class cannot be instantiated
        /// </summary>
        protected IntegerValueType()
        {
        }

        #endregion


        public override int Id
        {
            get { return 20; }
        }

        public override string Title
        {
            get { return "Integer Number"; }
        }
        public override string Name
        {
            get { return "int"; }
        }

        public override Type CLRType
        {
            get { return typeof(int); }
        }

        public override PropertyValueTypeSemantics Semantics
        {
            get { return PropertyValueTypeSemantics.Value; }
        }


        public override int CompareValues(Property property, string fieldKey, object testValue, object compareValue)
        {
            var testValueNative = (int)testValue;
            var compareValueNative = (int)compareValue;

            return testValueNative.CompareTo(compareValueNative);
        }


        protected override ValuePolicy DoGetDefaultValuePolicy(Property targetProperty, string targetFieldKey, EntitySelection targetEntities)
        {
            return new NumericValuePolicy(targetProperty, targetFieldKey, targetEntities)
            {
                AllowedRange = NumericRange.OpenRange,
                IsNullable = false,
                DefaultValue = 0
            };
        }


        public override OperationResult DoReadValueProcessData(Entities.Entity entity, PropertyStorageInfo valueStorageInfo, StorageTableData data, out object value, EntityReadArgs args)
        {
            object rawvalue = data.GetValue(valueStorageInfo.GetFieldByTag(CMF_STORAGETAG_Value));
            int nativevalue;

            if (rawvalue == null)
                value = null;
            else if (rawvalue is int)
                value = (int)rawvalue;
            else if (int.TryParse(rawvalue.ToString(), out nativevalue))
                value = nativevalue;
            else
                value = null;

            return (OperationResult.Success | OperationResult.DataChanged);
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
                    new StorageFieldInfo(fieldName_value, StorageFieldType.NumberInteger, 8, true, false, false, StorageCollationType.SYSTEMDEFAULT),
                    null
                );

            // RETURN: Information about fields and indexes used by this value
            return result;
        }

        #endregion Storage Schema Metadata



        #region String Conversion

        public override OperationResult TryParse(string input, ValuePolicy policy, out object result, MessageCollection messages)
        {
            int iOutput = 0;

            // STEP 1: Delegare to the BigInteger.TryParse() method and ensure input string 
            //         is an integer number
            if (!BigInteger.TryParse(input, out var bigInt))
            {
                messages.Add(
                    MessageType.ValidationError,
                    "Please enter a whole number",
                    "",
                    ERRCODE_ParseError
                    );

                result = null;
                return OperationResult.Failure | OperationResult.ValidationError;
            }

            if (bigInt > int.MaxValue || bigInt < int.MinValue)
            {
                messages.Add(
                    MessageType.ValidationError,
                    "Number outside computational range, please remove digits",
                    "",
                    ERRCODE_ParseError
                    );

                result = null;
                return OperationResult.Failure | OperationResult.ValidationError;
            }

            iOutput = (int)bigInt;

            // RETURN: Parsed Result
            result = iOutput;

            // RETURN: SUCCESS
            return OperationResult.Success;
        }


        protected override string DoValueToString(object input, ValuePolicy policy)
        {
            double dblData = 0;

            if (input == null || (input is string && String.IsNullOrEmpty((string)input)))
            {
                return null;
            }
            
            if (input is int)
            {
                int data = (int)input;
                return data.ToString();
            }
            
            if (double.TryParse(input.ToString(), out dblData))
            {
                return Math.Truncate(dblData).ToString();
            }

            throw new ArgumentException("Value is of wrong type. Must be numeric (integer)");
        }

        #endregion // String Conversion
    }
}
