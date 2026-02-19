using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Resolv.CMF.Storage.Data
{
    public class RowCreateArgs : RowOperationArgs
    {
        #region Constructors

        public RowCreateArgs(StorageTableInfo table) 
            : base(table)
        {
            this.Row = new Row(table);
        }

        public RowCreateArgs(StorageTableInfo table, IList<FieldValue> values) 
            : base(table)
        {
            this.Row = new Row(table, values);
        }

        public RowCreateArgs(StorageTableInfo table, IList<StorageFieldInfo> fields, IList<object> values )
            : base(table)
        {
            this.Row = new Row(table, fields, values);
        }

        #endregion // Constructors



        #region Public Properties

        public Row Row { get; set; }

        public override StorageOperationType OperationType
        {
            get { return StorageOperationType.Create; }
        }

        #endregion // Public Properties


        public override OperationResult Execute(CMFObject sourceObject, StorageDevice storageDevice)
        {
            return storageDevice.Create(sourceObject, this);
        }
    }
}
