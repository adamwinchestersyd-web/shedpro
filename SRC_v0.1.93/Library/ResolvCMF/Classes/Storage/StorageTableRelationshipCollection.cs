using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;

namespace Resolv.CMF.Storage
{
    public sealed class StorageTableRelationshipCollection : StorageInfoCollection<StorageTableRelationship>
    {
        #region Constructors

        public StorageTableRelationshipCollection() { }

        public StorageTableRelationshipCollection(int capacity) 
            : base(capacity)
        {
        }

        #endregion // Constructors



        #region Collection Implementation Overrides

        protected override void InsertItem(int index, StorageTableRelationship item)
        {
            base.InsertItem(index, item);
            this._itemsByName.Add(item.TargetTable.Name, item);
        }

        protected override void SetItem(int index, StorageTableRelationship item)
        {
            base.SetItem(index, item);
            this._itemsByName[item.TargetTable.Name] = item;
        }

        protected override void RemoveItem(int index)
        {
            StorageTableRelationship item = this[index];
            base.RemoveItem(index);
            this._itemsByName.Remove(item.TargetTable.Name);
        }

        protected override void ClearItems()
        {
            base.ClearItems();
            this._itemsByName.Clear();
        }

        #endregion // Collection Implementation Overrides


    }
}
