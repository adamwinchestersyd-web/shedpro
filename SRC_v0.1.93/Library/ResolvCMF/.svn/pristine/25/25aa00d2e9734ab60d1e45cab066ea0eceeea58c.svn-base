using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using Resolv.CMF.Storage;
using Resolv.CMF.Storage.Data;
using Resolv.Extensions.System;


namespace Resolv.CMF
{
    /// <summary>
    /// Provides a persistable collection of references to CMF objects, which can be arranged into a custom order. A single CMF 
    /// object may only be referenced once in the collection.
    /// </summary>
    /// <typeparam name="T">NamedCMFObject derived type for collection items</typeparam>
    /// <typeparam name="TKey">Type of Key</typeparam>
    /// <typeparam name="TF">NamedCMFObject.CMFType derived type for collection item factory</typeparam>
    public class NamedCMFObjectKeyedSingleReferenceCollection<T, TKey, TF> : IDictionary<TKey, T>, INotifyUnorderedCollectionChanged
        where T : NamedCMFObject
        where TF : NamedCMFObject.CMFType
        where TKey : struct
    {
        protected StorageTableInfo Table;
        protected StorageFieldInfo Field_ParentObjectId;
        protected StorageFieldInfo Field_ReferencedObjectId;
        protected StorageFieldInfo Field_Key;
        protected StorageFieldInfo Field_RowId;

        protected NamedCMFObjectLibrary<T, TF> Library;

        private readonly Dictionary<TKey, T> _items;
        private readonly Dictionary<CMFName, TKey> _itemsByName;
        private readonly Dictionary<Guid, TKey> _itemsById;

        #region Constructors

        public NamedCMFObjectKeyedSingleReferenceCollection(NamedCMFObject parent, NamedCMFObjectLibrary<T, TF> library, StorageTableInfo storageTable, StorageFieldInfo parentObjectIdField, StorageFieldInfo keyField, StorageFieldInfo referencedObjectIdField, StorageFieldInfo rowIdField)
            : this(parent, library)
        {
            this.Table = storageTable;

            this.Field_ParentObjectId = parentObjectIdField;
            this.Field_ReferencedObjectId = referencedObjectIdField;
            this.Field_Key = keyField;
            this.Field_RowId = rowIdField;
        }


        public NamedCMFObjectKeyedSingleReferenceCollection(NamedCMFObject parent, NamedCMFObjectLibrary<T, TF> library, StorageTableInfo storageTable, string parentObjectIdFieldName, string keyFieldName, string referencedObjectIdFieldName, string rowIdFieldName)
            : this(parent, library)
        {
            this.Table = storageTable;

            this.Field_ParentObjectId = storageTable.GetField(parentObjectIdFieldName);
            this.Field_ReferencedObjectId = storageTable.GetField(referencedObjectIdFieldName);
            this.Field_Key = storageTable.GetField(keyFieldName);
            this.Field_RowId = storageTable.GetField(rowIdFieldName);
        }



        protected NamedCMFObjectKeyedSingleReferenceCollection(NamedCMFObject parent, NamedCMFObjectLibrary<T, TF> library)
        {
            // STEP 1: Validate arguments
                if (parent == null)
                    throw new ArgumentNullException("parent");

                if (library == null)
                    throw new ArgumentNullException("library");

            // Configuration
                this.Library = library;

            // Data
                this.Parent = parent;

            // Collections
                this._items = new Dictionary<TKey, T>();
                this._itemsByName = new Dictionary<CMFName, TKey>();
                this._itemsById = new Dictionary<Guid, TKey>();
        }

        #endregion




        #region Events

        //public event NotifyCollectionChangedEventHandler CollectionChanged;

        //protected virtual void OnCollectionChanged(NotifyCollectionChangedEventArgs e)
        //{
        //    NotifyCollectionChangedEventHandler handler = CollectionChanged;
        //    if (handler != null) handler(this, e);
        //}

        #endregion




        #region Public Members

        public CMFSystem System
        {
            get { return this.Parent.System; }
        }

        public CMFEnvironment Environment
        {
            get { return this.Parent.Environment; }
        }


        public NamedCMFObjectInitArgs DefaultInitArgs { get; set; }


        public NamedCMFObject Parent
        {
            get;
            protected set;
        }


        public NamedCMFObject.CMFType CMFType
        {
            get { return this.Library.ItemsCMFType; }
        }


        public NamedCMFObject GetValueById(Guid id)
        {
            TKey key = this._itemsById[id];  // Throws an exception if not found
            return this._items[key];
        }

        public bool TryGetValueById(Guid id, out NamedCMFObject item)
        {
            TKey key;
            bool result = this._itemsById.TryGetValue(id, out key);
            item = result ? _items[key] : null;
            return result;
        }

        public NamedCMFObject GetValueByName(CMFName name)
        {
            TKey key = this._itemsByName[name];  // Throws an exception if not found
            return this._items[key];
        }

        public bool TryGetValueByName(CMFName name, out NamedCMFObject item)
        {
            TKey key;
            bool result = this._itemsByName.TryGetValue(name, out key);
            item = result ? _items[key] : null;
            return result;
        }


        public NamedCMFObject GetValue(TKey key)
        {
            return this._items[key];
        }


        public OperationResult Read(StorageDevice storageDevice)
        {
            return this.Read(storageDevice, CMFObjectReadArgs.All);
        }

        public OperationResult Read(StorageDevice storageDevice, CMFObjectReadArgs args)
        {
            // STEP 1: Query Database
                StorageTableData data;
                OperationResult resultProps = storageDevice.Read(
                    this.Environment,
                    new ReadArgs(
                        this.Table,
                        this.Table.Fields,
                        new FieldValueCollection(
                            new StorageFieldInfo[] { this.Field_ParentObjectId },
                            new object[] { this.Parent.Id }
                        )
                    ),
                    out data
                );

            // STEP 2: Check that query was successful - abort if not
                if ((resultProps & OperationResult.Failure) == OperationResult.Failure)
                    return resultProps;

            // STEP 3: Load results of query into collection
                DoInitExisting(data);

            // RETURN: Success
            return OperationResult.Success | OperationResult.DataChanged;
        }


        public OperationResult Write(WriteOperationType operationType)
        {
            // STEP 1: Validate state
                if (this.Parent == null)
                    return OperationResult.Success | OperationResult.Cancelled;

                if (this.System == null)
                    throw new Exception("Cannot save reference collection. Parent object is not correctly configured with a CMFSystem reference");

                StorageDevice device = this.Environment.StorageDevice;
                OperationResult result = OperationResult.Success;

            // STEP 2: Delete the collection if updating or deleting
                // TODO: Deleting and then re-creating for update operations is not particularly efficient. This could be changed to lock table, read current saved contents and only write the "changes"
                if (operationType != WriteOperationType.Create)
                    result = result.CombineLinked(this.DoDelete(device));

            // STEP 3: Create the collection (if not deleting)
                if (operationType != WriteOperationType.Delete)
                    result = result.CombineLinked(this.DoCreate(device));

            return result;
        }






        #endregion // Public Members




        #region Protected Members

        protected void DoInitExisting(StorageTableData data)
        {
            // STEP 1: Flush Collection
                if (this._items.Count > 0)
                    this.Clear();

            // STEP 2: Re-populate collection
                int idxKeyId = data.GetFieldIndex(this.Field_Key);
                int idxItemId = data.GetFieldIndex(this.Field_ReferencedObjectId);
                while (data.MoveNext())
                {
                    Guid itemId = (Guid)data.GetValue(idxItemId);
                    TKey key = (TKey)data.GetValue(idxKeyId);

                    NamedCMFObjectInitArgs initArgs = null;
                    if (this.DefaultInitArgs != null)
                    {
                        // TODO: Need to Implement ICMFCopyable
                        initArgs = this.DefaultInitArgs;
                    }

                    T item;
                    if (Library.TryGetItem(itemId, out item, initArgs))
                    {
                        Add(key, item);
                    }
                }
        }


        protected OperationResult DoCreate(StorageDevice storageDevice)
        {
            OperationResult result = OperationResult.Success;

            // STEP 1: Prepare field information for inserts
                StorageFieldInfo[] fields = new StorageFieldInfo[]
                        {
                            this.Field_ParentObjectId,
                            this.Field_Key,
                            this.Field_ReferencedObjectId
                        };

            // STEP 2: Insert a row for each property
                var thisId = this.Parent.Id;   // Local copy of variable to avoid having to use lock repeatedly
                foreach (var item in this._items)
                {
                    var values = new object[] { thisId, item.Key, item.Value.Id };

                    OperationResult insertResult = storageDevice.Create(null, new RowCreateArgs(this.Table, fields, values));
                    result &= (insertResult | OperationResult.Failure);  // Will unset success flag if any individual step fails, will maintain failure flag if set
                    result |= (insertResult & (OperationResult.Failure | OperationResult.DataChanged));  // Sets failure flag and DataChanged flag if set
                }

            // RETURN: Success if all inserts were successful
            return result;
        }

        protected OperationResult DoDelete(StorageDevice storageDevice)
        {
            OperationResult result = storageDevice.Delete(
                null,
                new RowDeleteArgs(this.Table, new FieldValueCollection(1) { { this.Field_ParentObjectId, this.Parent.Id } })
            );

            return result;
        }


        #endregion Protected Members




        #region IDictionary<TKey, T> Interface Implementation

        //public int IndexOf(T item)
        //{
        //    return _itemsById[item.Id];
        //}


        //public void Add(T item)
        //{
        //    Insert(_items.Count, item);
        //    OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Add, item, _items.Count - 1));
        //}


        //public void Insert(int index, T item)
        //{
        //    // STEP 1: Check Input / Delegate to Add method if we are appending an item to the collection
        //    if ((index > _itemsById.Count) || (index < 0))
        //    {
        //        throw new ArgumentOutOfRangeException("index");
        //    }

        //    // STEP 2: Insert item at specified index and re-index from thereon in
        //    _items.Insert(index, item);
        //    _itemsByName.Add(this.CMFType.NewCMFName(item.DomainId, item.Name), index);
        //    _itemsById.Add(item.Id, index);

        //    if (index < (_items.Count - 1))
        //        Reindex(index + 1);

        //    // STEP 3: RAISE change events
        //    // 3a) Change event to indicate that existing items (at and to the "right" of the specified index) have been moved up one
        //    OnCollectionChanged(
        //        new NotifyCollectionChangedEventArgs(
        //            NotifyCollectionChangedAction.Move,
        //            _items.GetRange(index, _items.Count - index - 1),
        //            index,
        //            index + 1
        //        )
        //    );

        //    // 3b) Change event to indicate that a new item has been inserted
        //    OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Add, index));
        //}

        //public void RemoveAt(int index)
        //{
        //    throw new NotImplementedException();
        //}

        //public T this[int index]
        //{
        //    get { return _items[index]; }
        //    set
        //    {
        //        // TODO: Implement this
        //        // For now we'll take the easy way out and leave this un-implemented
        //        throw new InvalidOperationException("Cannot set CMFOrderedSingleReferenceCollection members with indexer. Use Insert / Add methods instead");
        //    }
        //}



        //public void Add(IEnumerable<T> items)
        //{
        //    // TODO: Make this thread-safe

        //    if (items == null)
        //        return;

        //    int idx = _items.Count;
        //    int idxStart = idx;

        //    foreach (T item in items)
        //    {
        //        _items.Add(item);
        //        _itemsByName.Add(this.CMFType.NewCMFName(item.DomainId, item.Name), idx);
        //        _itemsById.Add(item.Id, idx);

        //        idx++;
        //    }

        //    OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Add, _items.GetRange(idxStart, _items.Count - idxStart)));
        //}


        #region ICollection<KeyValuePair<TKey, T>> Implementation

        bool ICollection<KeyValuePair<TKey, T>>.Contains(KeyValuePair<TKey, T> item)
        {
            return ((ICollection<KeyValuePair<TKey, T>>)this._items).Contains(item);
        }

        void ICollection<KeyValuePair<TKey, T>>.CopyTo(KeyValuePair<TKey, T>[] array, int arrayIndex)
        {
            ((ICollection<KeyValuePair<TKey, T>>)this._items).CopyTo(array, arrayIndex);
        }

        void ICollection<KeyValuePair<TKey, T>>.Add(KeyValuePair<TKey, T> item)
        {
            this.Add(item.Key, item.Value);
        }

        bool ICollection<KeyValuePair<TKey, T>>.Remove(KeyValuePair<TKey, T> item)
        {
            T collectionItem;
            if (!this.TryGetValue(item.Key, out collectionItem))
                return false;

            if (collectionItem != item.Value)
                return false;

            return this.Remove(item.Key);
        }

        #endregion // ICollection<KeyValuePair<TKey, T>> Implementation



        public void Clear()
        {
            this._itemsById.Clear();
            this._itemsByName.Clear();
            this._items.Clear();

            OnUnorderedCollectionChanged(new UnorderedCollectionChangedEventArgs(this, NotifyCollectionChangedAction.Reset, null, null));
        }


        public bool Contains(T item)
        {
            if (item == null)
                throw new ArgumentNullException("item");

            return this._itemsById.ContainsKey(item.Id);
        }

        public bool Contains(Guid id)
        {
            return this._itemsById.ContainsKey(id);
        }

        public bool Contains(CMFName name)
        {
            return this._itemsByName.ContainsKey(name);
        }




        public int Count
        {
            get { return _items.Count; }
        }

        public bool IsReadOnly
        {
            get { return false; }
        }

        //public bool Remove(T item)
        //{
        //    if (item == null)
        //        throw new ArgumentNullException("item");

        //    TKey key = _itemsById[item.Id];

        //    this._itemsById.Remove(item.Id);
        //    this._itemsByName.Remove(item.CMFName);
        //    this._items.Remove(key);

        //    //Reindex(idx);

        //    OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Remove, idx));

        //    return true;
        //}

        IEnumerator<KeyValuePair<TKey, T>> IEnumerable<KeyValuePair<TKey, T>>.GetEnumerator()
        {
            return this._items.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return this._items.GetEnumerator();
        }

        #endregion // IList<NamedCMFObject> Interface Implementation




        #region Implementation of IDictionary<TKey,T>

        public bool ContainsKey(TKey key)
        {
            return this._items.ContainsKey(key);
        }

        public void Add(TKey key, T value)
        {
            this._items.Add(key, value);

            if (!value.CMFName.IsIndeterminate)
            {
                this._itemsByName.Add(value.CMFName, key);
            }

            this._itemsById.Add(value.Id, key);

            OnUnorderedCollectionChanged(new UnorderedCollectionChangedEventArgs(this, NotifyCollectionChangedAction.Add, key, value));
        }

        public bool Remove(TKey key)
        {
            T item;
            if (!this.TryGetValue(key, out item))
                return false;

            this._itemsById.Remove(item.Id);

            if (!item.CMFName.IsIndeterminate)
            {
                this._itemsByName.Remove(item.CMFName);    
            }

            this._items.Remove(key);

            OnUnorderedCollectionChanged(new UnorderedCollectionChangedEventArgs(this, NotifyCollectionChangedAction.Remove, key, null, key, item));

            return true;
        }

        public bool TryGetValue(TKey key, out T value)
        {
            return this._items.TryGetValue(key, out value);
        }

        public T this[TKey key]
        {
            get { return this._items[key]; }
            set
            {
                T valueExisting;
                if (this.TryGetValue(key, out valueExisting))
                {
                    if (valueExisting == value)
                        return;     // Nothing to do

                    this._itemsById.Remove(valueExisting.Id);
                    if (!valueExisting.CMFName.IsIndeterminate)
                    {
                        this._itemsByName.Remove(valueExisting.CMFName);    
                    }
                    
                    this._items[key] = value;

                    this._itemsById.Add(value.Id, key);
                    if (!value.CMFName.IsIndeterminate)
                    {
                        this._itemsByName.Add(value.CMFName, key);
                    }

                    OnUnorderedCollectionChanged(new UnorderedCollectionChangedEventArgs(this, NotifyCollectionChangedAction.Replace, key, value, key, valueExisting));
                }
                else
                {
                    this.Add(key, value);
                }
            }
        }

        public ICollection<TKey> Keys
        {
            get { return this._items.Keys; }
        }

        public ICollection<T> Values
        {
            get { return this._items.Values; }
        }

        #endregion

        #region Implementation of INotifyUnorderedCollectionChanged

        public event UnorderedCollectionChangedEventHandler UnorderedCollectionChanged;

        public void OnUnorderedCollectionChanged(UnorderedCollectionChangedEventArgs e)
        {
            UnorderedCollectionChangedEventHandler handler = UnorderedCollectionChanged;
            if (handler != null) 
                handler(this, e);
        }

        #endregion
    }
}
