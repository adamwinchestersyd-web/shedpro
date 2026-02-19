using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;

namespace Resolv.CMF.Storage
{
    public sealed class StorageTableInfoCollection : StorageInfoCollection<StorageTableInfo>
    {
        #region Constructors

        public StorageTableInfoCollection() { }

        public StorageTableInfoCollection(int capacity) 
            : base(capacity)
        {
        }

        #endregion // Constructors



        #region Collection Implementation Overrides

        protected override void InsertItem(int index, StorageTableInfo item)
        {
            base.InsertItem(index, item);
            this._itemsByName.Add(item.Name, item);
        }

        protected override void SetItem(int index, StorageTableInfo item)
        {
            base.SetItem(index, item);
            this._itemsByName[item.Name] = item;
        }

        protected override void RemoveItem(int index)
        {
            StorageTableInfo item = this[index];
            base.RemoveItem(index);
            this._itemsByName.Remove(item.Name);
        }

        protected override void ClearItems()
        {
            base.ClearItems();
            this._itemsByName.Clear();
        }

        #endregion // Collection Implementation Overrides

    }
}