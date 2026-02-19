using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

using Resolv.CMF.Storage;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema.DataTypes;
using Resolv.CMF.Storage.Data;


namespace Resolv.CMF.Schema.ValueTypes
{
    public class NumericRangeValueType : ValueType
    {
        #region Field and Constant Declarations

        // String used as a delimiter between MIN and MAX values in string representation
        private const string C_DELIMITER = " - ";

        public const int CMF_STORAGETAG_LowerValue = 1;
        public const int CMF_STORAGETAG_LowerOperator = 2;
        public const int CMF_STORAGETAG_UpperValue = 3;
        public const int CMF_STORAGETAG_UpperOperator = 4;

        #endregion


        #region Singleton code

        public static readonly NumericRangeValueType Instance;

        /// <summary>
        /// Static constructor instantiates singleton
        /// </summary>
        static NumericRangeValueType()
        {
            Instance = new NumericRangeValueType();
        }

        /// <summary>
        /// Private constructor ensures that this class cannot be instantiated
        /// </summary>
        private NumericRangeValueType()
        {
        }

        #endregion


        public override int Id
        {
            get { return 1000; }
        }

        public override string Title
        {
            get { return "Numeric Range"; }
        }
        public override string Name
        {
            get { return "range_numeric"; }
        }

        public override Type CLRType
        {
            get { return typeof(NumericRange); }
        }

        public override PropertyValueTypeSemantics Semantics
        {
            get { return PropertyValueTypeSemantics.Value; }
        }


        public override int CompareValues(Property property, string fieldKey, object testValue, object compareValue)
        {
            var testRange = (NumericRange) testValue;
            var compareRange = (NumericRange) compareValue;

            return testRange.CompareTo(compareRange);
        }


        protected override ValuePolicy DoGetDefaultValuePolicy(Property targetProperty, string targetFieldKey, EntitySelection targetEntities)
        {
            var result = new NumericRangeValuePolicy(targetProperty, targetFieldKey, targetEntities)
            {
                IsNullable = false,
                DefaultValue = NumericRange.OpenRange,
                LowerBoundAllowedRange = NumericRange.OpenRange,
                UpperBoundAllowedRange = NumericRange.OpenRange
            };

            return result;
        }


        public override void OnSetValue(Entity entity, Property property, EntityPropertyChangeType changeType, object newFieldKey, object newValue, object previousFieldKey, object previousValue, PropertySetArgs args)
        {
            // Nothing to do here
        }


        #region Storage Schema Metadata

        public override PropertyStorageInfo GetStorageInfo(CMFSystem system, Schema schema, Property property, StorageTableInfo masterTable)
        {
            // STEP 1: Initialise result
                var result = new PropertyStorageInfo(1, 0, masterTable, schema, property);

            // STEP 2: Generate entry for value field
                string fieldName_LowerValue = SchemaStorageInfo.FilterStorageObjectName(String.Concat(property.Name, "_LowerValue"));
                string fieldName_LowerOperator = SchemaStorageInfo.FilterStorageObjectName(String.Concat(property.Name, "_LowerOperator"));
                string fieldName_UpperValue = SchemaStorageInfo.FilterStorageObjectName(String.Concat(property.Name, "_UpperValue"));
                string fieldName_UpperOperator = SchemaStorageInfo.FilterStorageObjectName(String.Concat(property.Name, "_UpperOperator"));

                // TODO: Check property settings for whether item is nullable and indexed etc
                result.AddField(
                    CMF_STORAGETAG_LowerOperator,
                    new StorageFieldInfo(fieldName_LowerOperator, StorageFieldType.NumberInteger, 4, true, false, false, StorageCollationType.SYSTEMDEFAULT),
                    null
                );
                result.AddField(
                    CMF_STORAGETAG_LowerValue,
                    new StorageFieldInfo(fieldName_LowerValue, StorageFieldType.NumberFloating, 8, true, false, false, StorageCollationType.SYSTEMDEFAULT),
                    null
                );

                result.AddField(
                    CMF_STORAGETAG_UpperOperator,
                    new StorageFieldInfo(fieldName_UpperOperator, StorageFieldType.NumberInteger, 4, true, false, false, StorageCollationType.SYSTEMDEFAULT),
                    null
                );
                result.AddField(
                    CMF_STORAGETAG_UpperValue,
                    new StorageFieldInfo(fieldName_UpperValue, StorageFieldType.NumberFloating, 8, true, false, false, StorageCollationType.SYSTEMDEFAULT),
                    null
                );

            // RETURN: Information about fields and indexes used by this value
            return result;
        }

        #endregion Storage Schema Metadata





        #region Entity Property Value Storage Implementation


        public override void GetReferencedObjectsInfo(Entity entity, object value, List<CMFObjectReference> referencedObjects)
        {
            // Nothing to do here
        }

        public override OperationResult DoReadValueProcessData(Entity entity, PropertyStorageInfo valueStorageInfo, StorageTableData data, out object value, EntityReadArgs args)
        {
            var lowerBoundOp = data.GetValue(valueStorageInfo.GetFieldByTag(CMF_STORAGETAG_LowerOperator), (int)ComparisonOperator.NONE);
            var upperBoundOp = data.GetValue(valueStorageInfo.GetFieldByTag(CMF_STORAGETAG_UpperOperator), (int)ComparisonOperator.NONE);

            value = new NumericRange( 
                lowerBoundOperator: (ComparisonOperator)lowerBoundOp, 
                lowerBound: data.GetValue(valueStorageInfo.GetFieldByTag(CMF_STORAGETAG_LowerValue), double.NaN),
                upperBoundOperator: (ComparisonOperator)upperBoundOp,
                upperBound: data.GetValue(valueStorageInfo.GetFieldByTag(CMF_STORAGETAG_UpperValue), double.NaN),
                precision: FloatValueType.Instance.PrecisionDefault
            );

            return (OperationResult.Success | OperationResult.DataChanged);
        }

        public override OperationResult DoUpdateValue(object value, PropertyStorageInfo valueStorageInfo, IList<RowOperationArgs> operations, RowUpdateArgs masterTableOperation)
        {
            return DoCreateOrUpdateValue(value, valueStorageInfo, operations, masterTableOperation);
        }

        public override OperationResult DoCreateValue(object value, PropertyStorageInfo valueStorageInfo, IList<RowOperationArgs> operations, RowCreateArgs masterTableOperation)
        {
            return DoCreateOrUpdateValue(value, valueStorageInfo, operations, masterTableOperation);
        }

        public override OperationResult DoDeleteValue(object value, PropertyStorageInfo valueStorageInfo, IList<RowOperationArgs> operations, RowDeleteArgs masterTableOperation)
        {
            // Nothing to do for delete operation
            return (OperationResult.Success | OperationResult.DataChanged);
        }



        private OperationResult DoCreateOrUpdateValue(object value, PropertyStorageInfo valueStorageInfo, IList<RowOperationArgs> operations, RowOperationArgs masterTableOperation)
        {
            // STEP 1: Initialise source data
                NumericRange valueNative = (value is NumericRange) 
                    ? (NumericRange) value 
                    : NumericRange.NullRange;

            // STEP 2: Fetch reference to row (to update or create)
                Row row;
                if (masterTableOperation is RowCreateArgs)
                    row = ((RowCreateArgs) masterTableOperation).Row;
                else if (masterTableOperation is RowUpdateArgs)
                    row = ((RowUpdateArgs) masterTableOperation).Row;
                else
                    throw new ArgumentException("Invalid masterTableOperation argument type. Expected RowUpdateArgs or RowCreateArgs");

            // STEP 3: Populate row with individual fields
                row.Values.Add(valueStorageInfo.GetFieldByTag(CMF_STORAGETAG_LowerOperator), (int)valueNative.LowerBoundOperator);
                row.Values.Add(valueStorageInfo.GetFieldByTag(CMF_STORAGETAG_LowerValue), valueNative.LowerBoundValue);

                row.Values.Add(valueStorageInfo.GetFieldByTag(CMF_STORAGETAG_UpperOperator), (int)valueNative.UpperBoundOperator);
                row.Values.Add(valueStorageInfo.GetFieldByTag(CMF_STORAGETAG_UpperValue), valueNative.UpperBoundValue);

            // RETURN: SUCCESS
            return OperationResult.Success | OperationResult.DataChanged;
        }

        #endregion // Entity Property Value Storage Implementation




        #region String Conversion

        /// <summary>
        /// Numeric Range expects to see values in min - max format
        /// </summary>
        /// <param name="input"></param>
        /// <param name="policy"> </param>
        /// <param name="result"></param>
        /// <param name="messages"></param>
        /// <returns></returns>
        public override OperationResult TryParse(string input, ValuePolicy policy, out object result, MessageCollection messages)
        {
            // NOT YET IMPLEMENTED
            messages.Add(
                MessageType.SystemError,
                "Parsing for Numeric Ranges not yet implemented",
                "",
                "ERR_NOTIMPLEMENTED"
            );

            result = null;
            return OperationResult.Failure | OperationResult.SystemError;

            // TODO: Implement this!
            /*
            // STEP 1: Attempt to determine the location 
                int iSplitPos = input.IndexOf(C_DELIMITER);

                if (iSplitPos == -1)
                {
                    if (messages != null)
                        messages.Add(
                            MessageType.ValidationError, 
                            String.Format("\"{0}\" is not a valid numeric range", input), 
                            "You must enter numeric ranges in the form \"min - max\". E.g. \"5 - 10.6\" and \"-4 - -2\" are both valid numeric ranges",
                            ERRCODE_ParseError
                        );

                    return OperationResult.Failure | OperationResult.ValidationError;
                }


            // STEP 2: Get sub strings
                string min = input.Substring(0, iSplitPos);
                string max = input.Substring(iSplitPos + C_DELIMITER.Length);

            // STEP 3: Attempt to parse each number
            */
        }


        protected override string DoValueToString(object input, ValuePolicy policy)
        {
            if (input == null)
            {
                return null;
            }
            
            if (input is NumericRange)
            {
                var data = (NumericRange)input;
                return data.ToStringDescriptive(format: "G", numberFormat: "G", formatProvider: CultureInfo.CurrentUICulture);

                //if (data.LowerBoundOperator == ComparisonOperator.GTE 
                //    && data.UpperBoundOperator == ComparisonOperator.LTE 
                //    && (Math.Abs(data.UpperBoundValue - data.LowerBoundValue) < 0.0000001))
                //{
                //    return String.Concat(data.LowerBoundValue, " exactly");
                //}

                //if (data.LowerBoundOperator != ComparisonOperator.NONE && data.UpperBoundOperator != ComparisonOperator.NONE)
                //{
                //    return String.Concat(data.LowerBoundValue.ToString(CultureInfo.CurrentCulture), C_DELIMITER, data.UpperBoundValue.ToString(CultureInfo.CurrentCulture));    
                //}

                //if (data.LowerBoundOperator != ComparisonOperator.NONE)
                //{
                //    return data.LowerBound.ToStringDescriptive();
                //}

                //if (data.UpperBoundOperator != ComparisonOperator.NONE)
                //{
                //    return data.LowerBound.ToStringDescriptive();
                //}

                //return "Any Number";
            }

            throw new ArgumentException("Value is of wrong type. Must be NumericRange");
        }


        public override string ValueToStringDiagnostic(object value, ValuePolicy policy, int recurseLevel, int recurseLevelMax, Dictionary<Guid, Entity> entitiesListed)
        {
            // Numeric-Range types will not recurse, so we can simply use the display-formatted version
            return ValueToString(value, policy);
        }

        #endregion // String Conversion
    }
}
