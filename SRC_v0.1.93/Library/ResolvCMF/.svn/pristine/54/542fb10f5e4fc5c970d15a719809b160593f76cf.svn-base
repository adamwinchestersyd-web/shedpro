using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using Resolv.CMF.Storage;
using Resolv.CMF.Storage.Data;


namespace Resolv.CMF
{
    //public delegate void CollectionChangedEventHandler(IList sender, CollectionChangedArgs e);

    //public class CollectionPropertyChangedArgs : PropertyChangedArgs
    //{
    //    public CollectionPropertyChangedArgs(Entity entity, Property property, object previousKey, object newKey, object previousValue, object newValue, PropertyChangeType changeType, PropertySetArgs flags)
    //        : base(entity, property, changeType, flags)
    //    {
    //        this.PreviousKey = previousKey;
    //        this.NewKey = newKey;
    //        this.PreviousValue = previousValue;
    //        this.NewValue = newValue;
    //    }


    //    public object PreviousKey { get; protected set; }

    //    /// <summary>
    //    /// String Key, or Integer index of the individual element within the collection that changed
    //    /// </summary>
    //    public object NewKey { get; protected set; }

    //    /// <summary>
    //    /// Previous value of the collection element
    //    /// </summary>
    //    public object PreviousValue { get; protected set; }

    //    /// <summary>
    //    /// New value of the collection element
    //    /// </summary>
    //    public object NewValue { get; protected set; }

    //}


    /// <summary>
    /// Provides a persistable collection of references to CMF objects, which can be arranged into a custom order. A single CMF 
    /// object may only be referenced once in the collection.
    /// </summary>
    /// <typeparam name="T">NamedCMFObject derived type for collection items</typeparam>
    /// <typeparam name="TF">NamedCMFObject.CMFType derived type for collection item factory</typeparam>
    public class CMFOrderedSingleReferenceCollection<T, TF> : IList<T>
        where T : NamedCMFObject 
        where TF : NamedCMFObject.CMFType
    {
        protected StorageTableInfo Table;
        protected StorageFieldInfo Field_ParentObjectId;
        protected StorageFieldInfo Field_ReferencedObjectId;
        protected StorageFieldInfo Field_Order;
        protected StorageFieldInfo Field_RowId;

        protected NamedCMFObjectLibrary<T, TF> Library;

        private readonly List<T> _itemsByOrder;
        private readonly Dictionary<CMFName, int> _itemsByName;
        private readonly Dictionary<Guid, int> _itemsById;

        #region Constructors

        public CMFOrderedSingleReferenceCollection(NamedCMFObject parent, NamedCMFObjectLibrary<T, TF> library, StorageTableInfo storageTable, StorageFieldInfo parentObjectIdField, StorageFieldInfo referencedObjectIdField, StorageFieldInfo orderField, StorageFieldInfo rowIdField ) 
            : this(parent, library)
        {
            this.Table = storageTable;

            this.Field_ParentObjectId = parentObjectIdField;
            this.Field_ReferencedObjectId = referencedObjectIdField;
            this.Field_Order = orderField;
            this.Field_RowId = rowIdField;
        }


        public CMFOrderedSingleReferenceCollection(NamedCMFObject parent, NamedCMFObjectLibrary<T, TF> library, StorageTableInfo storageTable, string parentObjectIdFieldName, string referencedObjectIdFieldName, string orderFieldName, string rowIdFieldName)
            : this(parent, library)
        {
            this.Table = storageTable;

            this.Field_ParentObjectId = storageTable.GetField(parentObjectIdFieldName);
            this.Field_ReferencedObjectId = storageTable.GetField(referencedObjectIdFieldName);
            this.Field_Order = storageTable.GetField(orderFieldName);
            this.Field_RowId = storageTable.GetField(rowIdFieldName);
        }



        protected CMFOrderedSingleReferenceCollection(NamedCMFObject parent, NamedCMFObjectLibrary<T, TF> library)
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
            this._itemsByOrder = new List<T>();
            this._itemsByName = new Dictionary<CMFName, int>();
            this._itemsById = new Dictionary<Guid, int>();
        }

        #endregion




        #region Events

        public event NotifyCollectionChangedEventHandler CollectionChanged;

        protected virtual void OnCollectionChanged(NotifyCollectionChangedEventArgs e)
        {
            NotifyCollectionChangedEventHandler handler = CollectionChanged;
            if (handler != null) handler(this, e);
        }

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


        public NamedCMFObject Parent
        {
            get; 
            protected set; 
        }


        public NamedCMFObject.CMFType CMFType
        {
            get { return this.Library.ItemsCMFType; }
        }


        public NamedCMFObject GetValue(Guid id)
        {
            int idx = this._itemsById[id];  // Throws an exception if not found
            return this._itemsByOrder[idx];
        }

        public bool TryGetValue(Guid id, out NamedCMFObject item)
        {
            int idx;
            bool result = this._itemsById.TryGetValue(id, out idx);
            item = result ? _itemsByOrder[idx] : null;
            return result;
        }

        public NamedCMFObject GetValue(CMFName name)
        {
            int idx = this._itemsByName[name];  // Throws an exception if not found
            return this._itemsByOrder[idx];
        }

        public bool TryGetValue(CMFName name, out NamedCMFObject item)
        {
            int idx;
            bool result = this._itemsByName.TryGetValue(name, out idx);
            item = result ? _itemsByOrder[idx] : null;
            return result;
        }


        public NamedCMFObject GetValue(int index)
        {
            return this._itemsByOrder[index];
        }


        public OperationResult Write(WriteOperationType operationType)
        {
            if (this.Parent == null)
                return OperationResult.Success | OperationResult.Cancelled;

            if (this.System == null)
                throw new Exception("Cannot save reference collection. Parent object is not correctly configured with a CMFSystem reference");

            StorageDevice device = this.Environment.StorageDevice;
            OperationResult result = OperationResult.Success;

            // STEP 1: Delete the collection if updating or deleting
                // TODO: Deleting and then re-creating for update operations is not particularly efficient. This could be changed to lock table, read current saved contents and only write the "changes"
                if (operationType != WriteOperationType.Create)
                    result = result.CombineLinked( this.PerformDelete(device) );

            // STEP 2: Create the collection (if not deleting)
                if (operationType != WriteOperationType.Delete)
                     result = result.CombineLinked( this.DoCreate(device) );

            return result;
        }


        protected void DoInitExisting(StorageTableData data)
        {
            // STEP 1: Flush Collection
                if (this._itemsByOrder.Count > 0)
                    this.Clear();

            // STEP 2: Re-populate collection
                int idxItemId = data.GetFieldIndex(this.Field_ReferencedObjectId);
                while (data.MoveNext())
                {
                    Guid itemId = (Guid)data.GetValue(idxItemId);
                    T item;
                    if (Library.TryGetItem(itemId, out item))
                    {
                        Add(item);
                    }
                }
        }



        #endregion // Public Members




        #region Protected Members


        protected void Reindex(int startingIndex)
        {
            for (int idx = startingIndex; idx < _itemsByOrder.Count; idx++)
            {
                NamedCMFObject item = _itemsByOrder[idx];
                _itemsByName[this.CMFType.NewCMFName(item.DomainId, item.Name)] = idx;
                _itemsById[item.Id] = idx;
            }
        }


        protected OperationResult DoCreate(StorageDevice storageDevice)
        {
            OperationResult result = OperationResult.Success;

            // STEP 1: Prepare field information for inserts
                StorageFieldInfo[] fields = new StorageFieldInfo[]
                    {
                        this.Field_ParentObjectId,
                        this.Field_ReferencedObjectId,
                        this.Field_Order
                    };

            // STEP 2: Insert a row for each property
                var thisId = this.Parent.Id;   // Local copy of variable to avoid having to use lock repeatedly
                int iOrder = 0;
                foreach (T item in this._itemsByOrder)
                {
                    object[] values = new object[] {thisId, item.Id, iOrder};

                    OperationResult insertResult = storageDevice.Create(null, new RowCreateArgs(this.Table, fields, values));
                    result &= (insertResult | OperationResult.Failure);  // Will unset success flag if any individual step fails, will maintain failure flag if set
                    result |= (insertResult & (OperationResult.Failure | OperationResult.DataChanged));  // Sets failure flag and DataChanged flag if set

                    iOrder++;
                }

            // RETURN: Success if all inserts were successful
            return result;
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



        protected OperationResult PerformDelete(StorageDevice storageDevice)
        {
            OperationResult result = storageDevice.Delete(
                null,
                new RowDeleteArgs( this.Table, new FieldValueCollection(1) { { this.Field_ParentObjectId, this.Parent.Id } } )
            );

            return result;
        }



        #endregion Protected Members




        #region IList<NamedCMFObject> Interface Implementation

        public int IndexOf(T item)
        {
            return _itemsById[item.Id];
        }


        public void Add(T item)
        {
            Insert(_itemsByOrder.Count, item);
            OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Add, item, _itemsByOrder.Count - 1));
        }


        public void Insert(int index, T item)
        {
            // STEP 1: Check Input / Delegate to Add method if we are appending an item to the collection
                if ((index > _itemsById.Count) || (index < 0))
                {
                    throw new ArgumentOutOfRangeException("index");
                }
                
            // STEP 2: Insert item at specified index and re-index from thereon in
                _itemsByOrder.Insert(index, item);
                _itemsByName.Add(this.CMFType.NewCMFName(item.DomainId, item.Name), index);
                _itemsById.Add(item.Id, index);

                if (index < (_itemsByOrder.Count - 1))
                    Reindex(index + 1);

            // STEP 3: RAISE change events
                // 3a) Change event to indicate that existing items (at and to the "right" of the specified index) have been moved up one
                OnCollectionChanged(
                    new NotifyCollectionChangedEventArgs(
                        NotifyCollectionChangedAction.Move, 
                        _itemsByOrder.GetRange(index, _itemsByOrder.Count - index - 1),
                        index, 
                        index + 1
                    )
                );

                // 3b) Change event to indicate that a new item has been inserted
                OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Add, index));
        }

        public void RemoveAt(int index)
        {
            throw new NotImplementedException();
        }

        public T this[int index]
        {
            get { return _itemsByOrder[index]; }
            set
            {
                // TODO: Implement this
                // For now we'll take the easy way out and leave this un-implemented
                throw new InvalidOperationException("Cannot set CMFOrderedSingleReferenceCollection members with indexer. Use Insert / Add methods instead");
            }
        }



        public void Add(IEnumerable<T> items)
        {
            // TODO: Make this thread-safe

            if (items == null)
                return;

            int idx = _itemsByOrder.Count;
            int idxStart = idx;

            foreach (T item in items)
            {
                _itemsByOrder.Add(item);
                _itemsByName.Add(this.CMFType.NewCMFName(item.DomainId, item.Name), idx);
                _itemsById.Add(item.Id, idx);

                idx++;
            }

            OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Add, _itemsByOrder.GetRange(idxStart, _itemsByOrder.Count - idxStart)));
        }


        public void Clear()
        {
            this._itemsById.Clear();
            this._itemsByName.Clear();
            this._itemsByOrder.Clear();

            OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset));
        }

        public bool Contains(T item)
        {
            if (item == null)
                throw new ArgumentNullException("item");

            return this._itemsById.ContainsKey(item.Id);
        }

        public bool ContainsKey(Guid id)
        {
            return this._itemsById.ContainsKey(id);
        }

        public bool ContainsKey(CMFName name)
        {
            return this._itemsByName.ContainsKey(name);
        }


        public void CopyTo(T[] array, int arrayIndex)
        {
            _itemsByOrder.CopyTo(array, arrayIndex);
        }

        public int Count
        {
            get { return _itemsByOrder.Count; }
        }

        public bool IsReadOnly
        {
            get { return false; }
        }

        public bool Remove(T item)
        {
            if (item == null)
                throw new ArgumentNullException("item");

            int idx = _itemsById[item.Id];

            this._itemsById.Remove(item.Id);
            this._itemsByName.Remove(item.CMFName);
            this._itemsByOrder.RemoveAt(idx);

            Reindex(idx);

            OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Remove, idx));

            return true;
        }

        public IEnumerator<T> GetEnumerator()
        {
            return _itemsByOrder.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return _itemsByOrder.GetEnumerator();
        }

        #endregion // IList<NamedCMFObject> Interface Implementation

    }
}
