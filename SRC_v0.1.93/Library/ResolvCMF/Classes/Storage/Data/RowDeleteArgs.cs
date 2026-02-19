using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Resolv.CMF.Storage.Data
{
    public class RowDeleteArgs : RowOperationArgs
    {
        #region Constructors

        public RowDeleteArgs(StorageTableInfo table, IList<FieldValue> key) 
            : base(table)
        {
            this.Criteria = new FieldValueCriteria((key != null) ? 1 : 5);
            this.Criteria.SetKeyFields(key);
        }

        public RowDeleteArgs(StorageTableInfo table, ICollection<FieldValueCollection> criteria)
            : base(table)
        {
            this.Criteria = ((criteria == null) || (criteria.Count == 0))
                                ? new FieldValueCriteria()
                                : new FieldValueCriteria(criteria);
        }

        #endregion // Constructors


        public override OperationResult Execute(CMFObject sourceObject, StorageDevice storageDevice)
        {
            return storageDevice.Delete(sourceObject, this);
        }


        #region Public Properties

        //public FieldValueCollection Key { get; private set; }
        public FieldValueCriteria Criteria { get; private set; }

        public override StorageOperationType OperationType
        {
            get { return StorageOperationType.Delete; }
        }

        #endregion // Public Properties
    }
}
