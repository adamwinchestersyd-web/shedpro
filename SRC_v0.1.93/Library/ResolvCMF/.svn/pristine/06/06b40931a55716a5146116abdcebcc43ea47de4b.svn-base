using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Resolv.CMF.Storage.Data
{
    public class RowUpdateArgs : RowOperationArgs
    {
        #region Constructors


        public RowUpdateArgs(StorageTableInfo table) 
            : base(table)
        {
            this.Row = new Row(table);
            this.Criteria = new FieldValueCriteria();   
        }


        public RowUpdateArgs(StorageTableInfo table, IList<FieldValue> values, ICollection<FieldValue> key) 
            : base(table)
        {
            this.Row = new Row(table, values);

            this.Criteria = new FieldValueCriteria((key != null) ? 1 : 5);
            this.Criteria.SetKeyFields(key);

        }

        public RowUpdateArgs(StorageTableInfo table, IList<FieldValue> values, ICollection<FieldValueCollection> criteria)
            : base(table)
        {
            this.Row = new Row(table, values);

            this.Criteria = ((criteria == null) || (criteria.Count == 0))
                                ? new FieldValueCriteria()
                                : new FieldValueCriteria(criteria);
        }


        #endregion // Constructors


        public override OperationResult Execute(CMFObject sourceObject, StorageDevice storageDevice)
        {
            return storageDevice.Update(sourceObject, this);
        }


        #region Public Properties

        public Row Row { get; set; }

        //public FieldValueCollection Key { get; private set; }

        public FieldValueCriteria Criteria { get; private set; }

        public override StorageOperationType OperationType
        {
            get { return StorageOperationType.Delete; }
        }

        #endregion // Public Properties
    }
}
