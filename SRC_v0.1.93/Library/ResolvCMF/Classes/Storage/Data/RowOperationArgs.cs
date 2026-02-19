using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Resolv.CMF.Storage.Data
{
    [Flags]
    public enum StorageOperationType : int
    {
        Create = 0x101,
        Read = 0x12,
        Update = 0x104,
        Delete = 0x108,

        IsReadOperation = 0x10,
        IsWriteOperation = 0x100
    }

    public abstract class RowOperationArgs
    {
        protected RowOperationArgs(StorageTableInfo table)
        {
            this.Table = table;
        }

        public abstract StorageOperationType OperationType { get; }

        public StorageTableInfo Table { get; private set; }



        public abstract OperationResult Execute(CMFObject sourceObject, StorageDevice storageDevice);

    }
}