using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Runtime;
using System.Text;
using Resolv.CMF.Storage.Data;
using Resolv.Extensions.System;

namespace Resolv.CMF
{

    #region Supporting Types


    /// <summary>
    /// Specifies the action to be taken when replacing an item in the collection (i.e. a new object with the same Identifier as an existing object)
    /// </summary>
    public enum ItemReplaceAction : int
    {
        NotAllowed = 1,
        Unlink = 2,
        Delete = 3
    }


    public class CMFObjectChildPropertyChangedEventArgs : EventArgs
    {
        public CMFObjectChildPropertyChangedEventArgs(CMFObject source, string propertyName)
        {
            this.Source = source;
            this.PropertyName = propertyName;
        }


        public CMFObject Source { get; protected set; }

        public string PropertyName { get; protected set; }
    }

    public delegate void CMFObjectChildPropertyChangedEventHandler(object source, CMFObjectChildPropertyChangedEventArgs e);

    #endregion // Supporting Types


    /// <summary>
    /// Provides an unordered collection of unique children and manages a parent / child relationship.
    /// </summary>
    public abstract class CMFObjectChildCollection<T, TF, TIdentifier, TParent>
        : ICollection<T>, ICMFCopyableChild, INotifyUnorderedCollectionChanged

        where T : CMFObject 
        where TF : CMFObject.CMFTypeBase
        where TIdentifier : CMFIdentifier
        where TParent : CMFObject
    {
        private Dictionary<TIdentifier, T> _items;
        private readonly List<T> _itemsRemovedPendingSave;
        private TParent _parent;



        protected CMFObjectChildCollection(TParent parent)
        {
            this.Parent = parent;

            this._items = new Dictionary<TIdentifier, T>();
            this._itemsRemovedPendingSave = new List<T>();
        }


        #region Events

        public event CMFObjectChildPropertyChangedEventHandler ChildPropertyChanged;

        protected virtual void OnChildPropertyChanged(CMFObjectChildPropertyChangedEventArgs e)
        {
            CMFObjectChildPropertyChangedEventHandler handler = ChildPropertyChanged;
            if (handler != null) handler(this, e);
        }

        protected virtual void OnChildPropertyChanged(T item, PropertyChangedEventArgs ePropertyChanged)
        {
            this.OnChildPropertyChanged(new CMFObjectChildPropertyChangedEventArgs(item, ePropertyChanged.PropertyName));
        }

        #endregion


        #region Public Properties

        public TParent Parent
        {
            get { return _parent; }
            private set
            {
                if (value == null)
                    throw new ArgumentNullException("parent");

                if (value.Environment == null)
                    throw new ArgumentException("Parent object is not correctly initialised. There is no CMF Environment reference!");

                if (value.System == null)
                    throw new ArgumentException("Parent object is not correctly initialised. There is no CMF System reference!");

                _parent = value;
            }
        }

        public CMFEnvironment Environment
        {
            get
            {
                return this.Parent.Environment;
            }
        }


        public CMFSystem System
        {
            get { return this.Parent.Environment.System; }
        }

        /// <summary>
        /// Gets the CMFType instance used to instantiate new item instances for the collection.
        /// </summary>
        protected TF ItemCMFType
        {
            get
            {
                var cmfType = this.System.CMFTypeOf<TF>();
                if (cmfType == null)
                    throw new Exception("Internal Error: Could not get reference to CMF Type from CMFObjectChildCollection");

                return cmfType;
            }
        }

        /// <summary>
        /// List of removed items pending save. These may be deleted items, or items that 
        /// have been unlinked from the collection.
        /// </summary>
        public IList<T> ItemsRemovedPendingSave
        {
            get { return this._itemsRemovedPendingSave.AsReadOnly(); }
        } 


        #endregion // Public Properties


        #region Public Methods

        public int LoadItems(CMFObjectReadArgs args = null)
        {
            // STEP 1: Validate State
                var cmfType = this.ItemCMFType;
                var environment = this.Environment;

            // STEP 2: Validate arguments / Populate default args
                if (args == null)
                {
                    // Populate read args with default arguments from type factory
                    args = cmfType.NewObjectInitArgs(environment, ObjectInitState.Existing).GetReadArgs();
                }

            // STEP 3: Clear collection
                this.Clear();   // TODO: Write code to reconcile collection - instead of clearing and re-populating

            // STEP 4: Load objects from storage
                var items = this.DoLoadItems(cmfType, environment, args);

            // STEP 5: Fill Collection
                if (items != null)
                {
                    foreach (T item in items)
                    {
                        this.Add(item);
                    }
                }

            // RETURN: Count of collection
            return this.Count;
        }

        public OperationResult SaveItems(CMFObjectSaveArgs args = null)
        {
            // STEP 1: Validate State
                var cmfType = this.ItemCMFType;
                var environment = this.Environment;

            // STEP 2: Validate arguments / Populate default args
                OperationResult result = OperationResult.Success;

            // STEP 3: Save all removed items and clean up. Remove 
            //         items from the end of the collection (working back towards index 0) 
            //         for better performance
                while (this._itemsRemovedPendingSave.Count > 0)
                {
                    var item = this._itemsRemovedPendingSave[this._itemsRemovedPendingSave.Count - 1];
                    result = (args != null)
                        ? result.CombineLinked(item.Save(args))
                        : result.CombineLinked(item.Save());

                    this._itemsRemovedPendingSave.RemoveAt(this._itemsRemovedPendingSave.Count - 1);
                }

            // STEP 4: Save all items
                foreach (var item in this._items.Values)
                {
                    result = (args != null) 
                        ? result.CombineLinked(item.Save(args))
                        : result.CombineLinked(item.Save());
                }

            // RETURN: Success if all steps succeeded
            return result;
        }

        public bool ContainsKey(TIdentifier identifier)
        {
            return this._items.ContainsKey(identifier);
        }

        public bool TryGetItem(TIdentifier identifier, out T item)
        {
            return this._items.TryGetValue(identifier, out item);
        }

        /// <summary>
        /// Fills the specified collection with information about the CMF objects referenced in the collection
        /// </summary>
        /// <param name="source">The object to use as a source for the object references.</param>
        /// <param name="referencedObjects"></param>
        /// <param name="itemReferenceInfo">The reference info to apply to every item reference </param>
        public void GetReferencedObjectsInfo(CMFObject source, List<CMFObjectReference> referencedObjects, ReferenceInfo itemReferenceInfo)
        {
            // STEP 1: Validate arguments
                if (referencedObjects == null)
                    throw new ArgumentNullException("referencedObjects");

            // STEP 2: Fill specified collection
                foreach (var item in this.ItemsRemovedPendingSave)
                {
                    referencedObjects.Add(new CMFObjectReference(
                        source,
                        item,
                        itemReferenceInfo
                        ));                    
                }

                foreach (var item in this._items.Values)
                {
                    referencedObjects.Add(new CMFObjectReference(
                        source,
                        item,
                        itemReferenceInfo
                        ));
                }
        }

        #endregion // Public Methods




        #region CMFObjectChildCollection Implementation

        /// <summary>
        /// Returns TRUE if items are allowed to be replaced
        /// </summary>
        public abstract ItemReplaceAction ItemReplaceAction { get; }




        protected virtual void OnItemDeleted(CMFObject sender, EventArgs e)
        {
            // STEP 1: Attempt to get Identifier for sender item. Silently 
            //         abort on failure.
                var senderNative = sender as T;

                var senderIdentifier = this.GetItemIdentifier(senderNative, allowNull: true);
                if (senderIdentifier == null)
                    return;

            // STEP 2: Remove item
                this.RemoveItem(senderIdentifier, senderNative);
        }


        protected virtual IEnumerable<CMFObject> DoLoadItems(TF cmfType, CMFEnvironment environment, CMFObjectReadArgs args)
        {
            object returnData;
            environment.StorageDevice.Read(
                environment,
                cmfType,
                null,
                args,
                new ReadArgs(
                    cmfType.StorageTable,
                    cmfType.StorageTable.Fields,
                    this.DoGetParentIdentityFields()
                ),
                environment.StorageDevice.ReadDataHandler_InitMultipleObjects,
                out returnData
            );

            return returnData as IEnumerable<CMFObject>;
        }

        /// <summary>
        /// Returns a FieldValueCollection of field/value pairs describing the relationship 
        /// with the parent. This is used to query the storage device for a list of all 
        /// items that are "joined" to the parent.
        /// </summary>
        /// <returns></returns>
        protected abstract FieldValueCollection DoGetParentIdentityFields();


        protected abstract TParent DoGetParent(T item);


        protected abstract void DoSetParent(T item, TParent value);

        #endregion // CMFObjectChildCollection Implementation


        #region Implementation of IEnumerable

        public IEnumerator<T> GetEnumerator()
        {
            return this._items.Values.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        #endregion


        #region Implementation of ICollection<T>

        public void Add(T item)
        {
            // STEP 1: Attempt to get Identifier for item. Throw exception on error
                var id = this.GetItemIdentifier(item, allowNull: false);

            // STEP 2: Add item to the collection
                this.AddItem(id, item);
        }

        public void Clear()
        {
            // STEP 1: Copy current collection contents to separate list
                var items = this._items.ToArray();

            // STEP 2: Remove all items one at a time, silencing individual events
                foreach (var item in items)
                {
                    // Remove items and unsubscribe to events
                    this.RemoveItem(item.Key, item.Value, raiseEvents:false);
                }

            // STEP 3: RAISE reset event
            OnUnorderedCollectionChanged(new UnorderedCollectionChangedEventArgs(this, NotifyCollectionChangedAction.Reset, null, null));
        }

        public bool Contains(T item)
        {
            var identifier = GetItemIdentifier(item, true);
            return (identifier != null) && this._items.ContainsKey(identifier);
        }

        public void CopyTo(T[] array, int arrayIndex)
        {
            this._items.Values.CopyTo(array, arrayIndex);
        }

        /// <summary>
        /// Remove the item from the collection. NOTE this does not delete the item.
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        public bool Remove(T item)
        {
            // STEP 1: Attempt to get Identifier for item. Fail gracefully (return False 
            //         for "not found") if the identifier cannot be identified.
                var identifier = GetItemIdentifier(item, true);
                if (identifier == null)
                    return false;

            return this.RemoveItem(identifier, item);
        }

        public int Count
        {
            get { return this._items.Count; }
        }

        public bool IsReadOnly
        {
            get { return false; }
        }

        #endregion


        #region Private / Protected Methods

        [TargetedPatchingOptOut("Performance critical to inline across NGen image boundaries")]
        protected TIdentifier GetItemIdentifier(T item, bool allowNull = true)
        {
            // STEP 1: Handle null items
                if (item == null)
                {
                    if (allowNull)
                        return null;

                    throw new ArgumentNullException("item");
                }

            // STEP 2: Ensure that item identifier is not null ans is of the correct type
                TIdentifier result = item.Identifier as TIdentifier;
                if (result == null)
                {
                    throw new ArgumentException(
                        String.Format(
                            "Cannot include {0} \"{1}\" in the Child Collection as it does not return an identifier of type {2}",
                            item.GetType().Name,
                            item.Identifier,
                            typeof(TIdentifier).Name
                            ),
                        "item"
                    );
                }

            // RETURN: Item identifier, cast to specified type
            return result;
        }


        protected void AddItem(TIdentifier identifier, T item)
        {
            // STEP 1: Determine whether item is already in collection
                T itemOld;
                bool isAdded = !this._items.TryGetValue(identifier, out itemOld);

            // STEP 2: Determine whether to ABORT, or how to handle a duplicate addition
                if (!isAdded)
                {
                    if (itemOld == item)
                        return; // nothing to do.

                    switch (this.ItemReplaceAction)
                    {
                        case ItemReplaceAction.NotAllowed:
                            throw new Exception(String.Format("An item with the key {0} already exists.", identifier));

                        case ItemReplaceAction.Unlink:
                        case ItemReplaceAction.Delete:
                            this._itemsRemovedPendingSave.Add(itemOld);
                            this.DoSetParent(itemOld, null);

                            // Run custom actions for old/removed item + unsubscribe to events
                            OnItemRemoved(itemOld);

                            // Handle delete-specific actions
                            if (this.ItemReplaceAction == ItemReplaceAction.Delete)
                            {
                                itemOld.Delete(false);
                            }
                            
                            break;
                    }                    
                }


            // STEP 2: Set parent backpointer
                this.DoSetParent(item, this.Parent);

            // STEP 3: Add / Replace item in collection
                this._items[identifier] = item;

            // STEP 4: If the item was added, check that it is not in our collection of "removed pending save" items. If so, remove it.
                int i = 0;
                while (i < this._itemsRemovedPendingSave.Count)
                {
                    if (this._itemsRemovedPendingSave[i] == item)
                    {
                        this._itemsRemovedPendingSave.RemoveAt(i);
                        continue;
                    }

                    i++;
                }

            // STEP 5: NOTIFY Listeners of change
                UnorderedCollectionChangedEventArgs e = (isAdded)
                        ? new UnorderedCollectionChangedEventArgs(this, NotifyCollectionChangedAction.Add, identifier, item)
                        : new UnorderedCollectionChangedEventArgs(this, NotifyCollectionChangedAction.Replace, identifier, item, identifier, itemOld);

                OnUnorderedCollectionChanged(e);

            // STEP 6: Run Custom actions for new item + subscribe to events
                OnItemAdded(item);
        }

        protected virtual void OnItemAdded(T item)
        {
            // Handle item addition.
            if (item == null)
                return;

            item.IdentifierChanged += new CMFObjectIdentifierChangeEventHandler(OnItemIdentifierChanged);
            item.Deleted += OnItemDeleted;
            item.PropertyChanged += new PropertyChangedEventHandler(OnItemPropertyChanged);
        }


        void OnItemIdentifierChanged(CMFObject sender, CMFObjectIdentifierChangeEventArgs e)
        {
            var item = sender as T;
            if (item == null)
                return;

            var oldIdentifer = e.OldIdentifier as TIdentifier;
            var newIdentifer = e.NewIdentifier as TIdentifier;
            if (oldIdentifer == null || newIdentifer == null)
                throw new Exception("Error on Identifier change. Could not get old or new Identifier in native form");

            // Move item in collection (if current)
                this._items.Remove(oldIdentifer);
                this._items.Add(newIdentifer, item);

            // RAISE: Collection changed event (item moved)
                this.OnUnorderedCollectionChanged(new UnorderedCollectionChangedEventArgs(this, NotifyCollectionChangedAction.Move, newIdentifer, item, oldIdentifer, item));
        }


        /// <summary>
        /// Called when a property in one of the collection items is changed. Bubbles 
        /// the event by raising our own ChildPropertyChanged event
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected virtual void OnItemPropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            var item = sender as T;
            if (item == null)
                return;

            // Ignore PropertyChange events due to refreshes, or property changes in state 
            // properties (State, ModifiedDate, SynchronizedDate etc)
            if (item.IsSynchronized)
                return;

            // Bubble event
            OnChildPropertyChanged(item, e);
        }



        protected bool RemoveItem(TIdentifier identifier)
        {
            // STEP 1: Establish whether item is in the collection
                T item;
                if (!this.TryGetItem(identifier, out item))
                    return false;

            // STEP 2: Delegate to two-parameter method
                return RemoveItem(identifier, item);
        }

        protected bool RemoveItem(TIdentifier identifier, T item, bool raiseEvents = true)
        {
            // STEP 1: Remove from collection
                if (!this._items.Remove(identifier))
                    return false;   // RETURN: FAILURE

            // STEP 2: Add the item to the list of removed items
                this._itemsRemovedPendingSave.Add(item);

            // STEP 2: Handle item removal (unsubscribe from events etc)
                this.OnItemRemoved(item);

            // STEP 3: If item was removed successfully, then clear parent backpointer
                var parent = this.DoGetParent(item);
                if (parent == this.Parent)
                    this.DoSetParent(item, null);

            // STEP 4: NOTIFY Listeners of change
                OnUnorderedCollectionChanged(new UnorderedCollectionChangedEventArgs(this, NotifyCollectionChangedAction.Remove, identifier, null, identifier, item));

            // RETURN: SUCCESS
            return true;
        }

        protected virtual void OnItemRemoved(T item)
        {
            if (item == null)
                return;

            item.IdentifierChanged -= new CMFObjectIdentifierChangeEventHandler(OnItemIdentifierChanged);
            item.Deleted -= OnItemDeleted;
            item.PropertyChanged -= new PropertyChangedEventHandler(OnItemPropertyChanged);
        }




        #endregion // Private / Protected Methods


        #region Implementation of ICMFCopyableChild

        public ICMFCopyableChild Copy(ICMFCopyable parent, CopyDepth depth)
        {
            return this.CopyAs<CMFObjectChildCollection<T, TF, TIdentifier, TParent>>(this.Parent, depth);
        }

        public TResult CopyAs<TResult>(ICMFCopyable parent, CopyDepth depth)
            where TResult : class, ICMFCopyableChild
        {
            // STEP 1: Check args
                if (parent == null)
                    throw new ArgumentNullException("parent");
            
            // STEP 2: Override depth for inter-environment copies
                // TODO: Consider improving this and calling on Environment functionality to fetch existing cached child instances if possible when depth == shallow
                if (parent.Environment != this.Environment && depth != CopyDepth.Instance)
                    depth = CopyDepth.InstanceAndPropertiesAndChildren;

            // STEP 3: Initialise new copy instance
                var resultWorking = this.DoNewCopyInstance(parent, depth);
                if (resultWorking == null)
                    throw new Exception("Error during CMFObject Copy. DoNewCopyInstance() implementation returned null");

            // STEP 4: Ensure new copy instance is of correct type
                var result = Converters.CastTo<TResult>(
                    resultWorking,
                    "Error during CMFObjectChildCollection CopyAs<>. DoNewCopyInstance() returned object of an unexpected type. An object derived from \"{0}\" was requested but copy intialiser returned \"{1}\"", 
                    ensureNonNull:true
                );

            // STEP 5: Fill new copy instance
                foreach (var item in this._items)
                {
                    resultWorking.Add(item.Value.CopyAs<T>(result.Environment, depth));
                }

            return result;
        }

        protected abstract CMFObjectChildCollection<T, TF, TIdentifier, TParent> DoNewCopyInstance(ICMFCopyable parent, CopyDepth depth);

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
