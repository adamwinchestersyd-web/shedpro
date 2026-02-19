using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Resolv.CMF.Entities;
using Resolv.CMF.Storage;
using Resolv.CMF.Storage.Data;

namespace Resolv.CMF.Schema.ValueTypes
{
    public abstract class ValueValueType<T> : ValueType
    {
        #region CMF Constants

        public const int CMF_STORAGETAG_Value = 1;

        #endregion

        /// <summary>
        /// Private constructor ensures that this class cannot be instantiated
        /// </summary>
        protected ValueValueType()
            : base()
        {
            
        }


        #region Entity Property Value Storage Implementation

        public override void GetReferencedObjectsInfo(Entity entity, object value, List<CMFObjectReference> referencedObjects)
        {
            // Nothing to do here
        }

        public override OperationResult DoCreateValue(object value, PropertyStorageInfo valueStorageInfo, IList<RowOperationArgs> operations, RowCreateArgs masterTableOperation)
        {
            masterTableOperation.Row.Values.Add(valueStorageInfo.GetFieldByTag(CMF_STORAGETAG_Value), value);
            return (OperationResult.Success | OperationResult.DataChanged);
        }

        public override OperationResult DoReadValueProcessData(Entity entity, PropertyStorageInfo valueStorageInfo, StorageTableData data, out object value, EntityReadArgs args)
        {
            value = data.GetValue(valueStorageInfo.GetFieldByTag(CMF_STORAGETAG_Value));
            return (OperationResult.Success | OperationResult.DataChanged);
        }

        public override OperationResult DoUpdateValue(object value, PropertyStorageInfo valueStorageInfo, IList<RowOperationArgs> operations, RowUpdateArgs masterTableOperation)
        {
            masterTableOperation.Row.Values.Add(valueStorageInfo.GetFieldByTag(CMF_STORAGETAG_Value), value);
            return (OperationResult.Success | OperationResult.DataChanged);
        }

        public override OperationResult DoDeleteValue(object value, PropertyStorageInfo valueStorageInfo, IList<RowOperationArgs> operations, RowDeleteArgs masterTableOperation)
        {
            // Nothing to do for delete operation
            return (OperationResult.Success | OperationResult.DataChanged);
        }

        #endregion // Entity Property Value Storage Implementation



        public override void OnSetValue(Entity entity, Property property, EntityPropertyChangeType changeType, object newFieldKey, object newValue, object previousFieldKey, object previousValue, PropertySetArgs args)
        {
            // Nothing to do here
        }


        public override string ValueToStringDiagnostic(object value, ValuePolicy policy, int recurseLevel, int recurseLevelMax, Dictionary<Guid, Entity> entitiesListed)
        {
            // Value types will not recurse, so we can simply use the display-formatted version
            return ValueToString(value, policy);
        }

    }
}
