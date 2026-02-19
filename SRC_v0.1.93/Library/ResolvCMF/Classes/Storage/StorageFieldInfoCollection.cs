using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;

namespace Resolv.CMF.Storage
{
    public sealed class StorageFieldInfoCollection : StorageInfoCollection<StorageFieldInfo>
    {
        #region Constructors

        public StorageFieldInfoCollection() { }

        public StorageFieldInfoCollection(int capacity) 
            : base(capacity)
        {
        }

        #endregion // Constructors


        #region Collection Implementation Overrides

        protected override void InsertItem(int index, StorageFieldInfo item)
        {
            base.InsertItem(index, item);
            this._itemsByName.Add(item.FullName, item);
        }

        protected override void SetItem(int index, StorageFieldInfo item)
        {
            base.SetItem(index, item);
            this._itemsByName[item.FullName] = item;
        }

        protected override void RemoveItem(int index)
        {
            StorageFieldInfo item = this[index];
            base.RemoveItem(index);
            this._itemsByName.Remove(item.FullName);
        }

        protected override void ClearItems()
        {
            base.ClearItems();
            this._itemsByName.Clear();
        }








        #endregion // Collection Implementation Overrides

    }
}