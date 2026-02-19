using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Resolv.CMF.Storage
{
    public abstract class StorageInfoCollection<T> : Collection<T>
    {
        protected readonly Dictionary<string, T> _itemsByName;

        #region Constructors

        protected StorageInfoCollection() 
        {
            this._itemsByName = new Dictionary<string, T>();
        }

        protected StorageInfoCollection(int capacity)
            : base(new List<T>(capacity))
        {
            this._itemsByName = new Dictionary<string, T>(capacity);
        }

        #endregion // Constructors



        #region Public Methods

        public T GetItemByName(string name)
        {
            return this._itemsByName[name];
        }

        public bool TryGetItemByName(string name, out T item)
        {
            return this._itemsByName.TryGetValue(name, out item);
        }

        public void AddRange(IEnumerable<T> items)
        {
            if (items == null)
                return;

            foreach (T item in items)
            {
                this.InsertItem(this.Count, item);
            }
        }

        #endregion
    }
}
