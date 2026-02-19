using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema.DataTypes;
using Resolv.CMF.Storage;
using Resolv.CMF.Storage.Data;

namespace Resolv.CMF.Schema.ValueTypes
{
    public class FloatValueType : ValueValueType<double>
    {
        #region Constants

        #endregion // Constants

        #region Singleton code

        public static readonly FloatValueType Instance;

        /// <summary>
        /// Static constructor instantiates singleton
        /// </summary>
        static FloatValueType()
        {
            Instance = new FloatValueType();
            Instance.PrecisionDefault = 0.000005;
        }

        /// <summary>
        /// Private constructor ensures that this class cannot be instantiated
        /// </summary>
        private FloatValueType()
        {
        }

        #endregion



        public override int Id
        {
            get { return 25; }
        }

        public override string Title
        {
            get { return "Floating Point Number"; }
        }
        public override string Name
        {
            get { return "float"; }
        }

        public override Type CLRType
        {
            get { return typeof(double); }
        }

        public override PropertyValueTypeSemantics Semantics
        {
            get { return PropertyValueTypeSemantics.Value; }
        }


        public double PrecisionDefault
        {
            get;
            set;
        }


        public override int CompareValues(Property property, string fieldKey, object testValue, object compareValue)
        {
            var testValueNative = (double)testValue;
            var compareValueNative = (double)compareValue;

            return testValueNative.CompareTo(compareValueNative);
        }


        protected override ValuePolicy DoGetDefaultValuePolicy(Property targetProperty, string targetFieldKey, EntitySelection targetEntities)
        {
            return new NumericValuePolicy(targetProperty, targetFieldKey, targetEntities)
            {
                AllowedRange = NumericRange.OpenRange,
                IsNullable = false,
                DefaultValue = 0.0
            };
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
                    new StorageFieldInfo(fieldName_value, StorageFieldType.NumberFloating, 8, true, false, false, StorageCollationType.SYSTEMDEFAULT),
                    null
                );

            // RETURN: Information about fields, additional tables, and indexes used by this value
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

            // STEP 2: Delegare to the Double.TryParse() method and ensure input string 
            //         is an integer number
                double dblOutput = 0;
                if (!double.TryParse(input, out dblOutput))
                {
                    messages.Add(
                        MessageType.ValidationError,
                        "Please enter a number",
                        "",
                        ERRCODE_ParseError
                        );

                    result = null;
                    return OperationResult.Failure | OperationResult.ValidationError;
                }

            // RETURN: Parsed Result
            result = dblOutput;

            // RETURN: SUCCESS
            return OperationResult.Success;
        }



        protected override string DoValueToString(object input, ValuePolicy policy)
        {
            double numericData = 0;

            if (input == null)
            {
                return "";
            }
            else if ((input is double) || (input is Single) || (input is int))
            {
                return Convert.ToDouble(input).ToString();
            }
            else if (double.TryParse(input.ToString(), out numericData))
            {
                return numericData.ToString();
            }
            else
            {
                throw new ArgumentException("Value is of wrong type. Must be numeric (fractions allowed)");
            }
        }

        #endregion // String Conversion
    }
}
