using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Resolv.CMF.Storage.Data
{
    public sealed class Row
    {
        #region Constructors

        public Row(StorageTableInfo table)
        {
            this.Table = table;
            this.Values = new FieldValueCollection(table.Fields.Count);
        }

        public Row(StorageTableInfo table, IList<FieldValue> values )
        {
            this.Table = table;

            this.Values = new FieldValueCollection((values != null) ? values.Count : 10);
            this.Values.AddRange(values);
        }

        public Row(StorageTableInfo table, IList<StorageFieldInfo> fields, IList<object> values )
        {
            this.Table = table;
            this.Values = new FieldValueCollection(fields, values);
        }

        #endregion Constructors



        #region Public Properties

        public StorageTableInfo Table { get; private set; }
        public FieldValueCollection Values { get; private set; }

        #endregion // Public Properties
    }
}
