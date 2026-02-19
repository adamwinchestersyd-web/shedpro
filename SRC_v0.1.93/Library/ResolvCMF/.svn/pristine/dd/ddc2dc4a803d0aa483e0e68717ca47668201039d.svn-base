using System;
using System.Collections.Generic;

namespace Resolv.CMF.Storage
{
    #region Supporting Types

    public enum StorageIndexDirection
    {
        Ascending = 1,
        Descending = 2
    }


    public sealed class StorageIndexFieldInfo
    {
        public StorageIndexFieldInfo(StorageFieldInfo field, StorageIndexDirection direction)
        {
            this.Field = field;
            this.Direction = direction;
        }

        public StorageFieldInfo Field { get; private set; }
        public StorageIndexDirection Direction { get; private set; }
    }


    #endregion


    public class StorageIndexInfo
    {
        #region Constructors

        public StorageIndexInfo()
        {
            this.Fields = new List<StorageIndexFieldInfo>();
        }

        public StorageIndexInfo(StorageTableInfo table, IEnumerable<StorageIndexFieldInfo> fields, bool isUnique, bool isClustered = false)
        {
            this.Fields = new List<StorageIndexFieldInfo>(fields);
            this.Table = table;

            this.IsUnique = isUnique;
            this.IsClustered = isClustered;
        }

        #endregion Constructors


        public IList<StorageIndexFieldInfo> Fields { get; private set; }
        public StorageTableInfo Table { get; set; }
        public bool IsUnique { get; set; }
        public bool IsClustered { get; set; }




    }








}
