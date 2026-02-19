using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using System.Text;

using Resolv.CMF.Schema;
using System.Collections;
using Resolv.Extensions.System;

namespace Resolv.CMF.Entities
{
    //public delegate void CollectionParentChildrenChangedEventHandler(Component sender, ChildrenChangedArgs e);

    public class OrderedChildEntityPropertyValue : CollectionPropertyValue, IOrderedCollectionPropertyValue
    {
        //#region Events

        //public event CollectionParentChildrenChangedEventHandler CollectionParentChildAdded;
        //public event CollectionParentChildrenChangedEventHandler CollectionParentChildRemoved;

        //#endregion

        List<Entity> _values = null;

        string _parentPropertyName = null;
        string _indexPropertyName = null;

        string _nextSiblingPropertyName = null;
        string _previousSiblingPropertyName = null;

        bool _isLinkedPropertySyncRequired = false;
        bool _isPropertySettingsInSync = false;
        int _newIndexCounter = 0;

        
        #region Constructors

        public OrderedChildEntityPropertyValue(EntitySelection entities, Property property)
            : base(entities, property)
        {
            _values = new List<Entity>();
        }

        public OrderedChildEntityPropertyValue(Entity entity, Property property)
            : base(entity, property)
        {
            _values = new List<Entity>();
        }

        #endregion // Constructors



        #region Public Properties

        #region Public Configuration Properties

        public string ItemParentLinkedPropertyName
        {
            get
            {
                this.EnsurePropertySettings(forceSync: false);      // Ensure property settings are "cached" here in local object
                return this._parentPropertyName;
            }
        }

        public string ItemIndexLinkedPropertyName
        {
            get
            {
                this.EnsurePropertySettings(forceSync: false);      // Ensure property settings are "cached" here in local object
                return this._indexPropertyName;
            }
        }

        public string ItemNextSiblingLinkedPropertyName
        {
            get
            {
                this.EnsurePropertySettings(forceSync: false);      // Ensure property settings are "cached" here in local object
                return this._nextSiblingPropertyName;
            }
        }

        public string ItemPreviousSiblingLinkedPropertyName
        {
            get
            {
                this.EnsurePropertySettings(forceSync: false);      // Ensure property settings are "cached" here in local object
                return this._previousSiblingPropertyName;
            }
        }


        protected bool IsItemBackpointerRequired
        {
            get
            {
                this.EnsurePropertySettings(forceSync: false);      // Ensure property settings are "cached" here in local object
                return this._isLinkedPropertySyncRequired;
            }
        }

        protected void EnsurePropertySettings(bool forceSync)
        {
            if (!forceSync && this._isPropertySettingsInSync)
                return;

            // TODO: Move configuration of linked property names to a PropertySettings object for OrderedChildEntity properties.

            _parentPropertyName = Property.CollectionParentLinkedPropertyName;
            _indexPropertyName = Property.CollectionIndexLinkedPropertyName;

            _nextSiblingPropertyName = Property.CollectionItemNextSiblingLinkedPropertyName;
            _previousSiblingPropertyName = Property.CollectionItemPreviousSiblingLinkedPropertyName;

            // FLAG whether any of the backpointer linked properties are set
            _isLinkedPropertySyncRequired = !String.IsNullOrEmpty(_parentPropertyName)
                    || !String.IsNullOrEmpty(_indexPropertyName)
                    || !String.IsNullOrEmpty(_nextSiblingPropertyName)
                    || !String.IsNullOrEmpty(_previousSiblingPropertyName);

            // FLAG: Setup loaded
            _isPropertySettingsInSync = true;
        }

        #endregion // Public Configuration Properties

        
        #region Public Item Accessors

        public Entity this[int index]
        {
            get
            {
                return this.GetValue(index);
            }
            set
            {
                object prev;
                SetValue(index, value, 0, out prev);
            }
        }


        public Entity GetValue(int index)
        {
            var result = _values[index];
            this.FilterValue(index, ref result);
            return result;
        }

        public Entity GetPreviousSibling(int index)
        {
            if (index <= 0 || index > this.Count)
                return null;

            return this[index - 1];
        }

        public Entity GetNextSibling(int index)
        {
            if (index >= this.Count - 1)
                return null;

            return this[index + 1];
        }


        public bool ContainsKey(int index)
        {
            return (index >= 0) && (index < _values.Count);
        }

        public bool TryGetValue(int index, out Entity value)
        {
            if (this.ContainsKey(index))
            {
                value = _values[index];
                this.FilterValue(index, ref value);
                return true;
            }

            // RETURN: FALSE (Value not found)
            value = null;
            return false;
        }


        public bool Contains(Entity item)
        {
            return _values.Contains(item);
        }

        public int IndexOf(Entity item)
        {
            return _values.IndexOf(item);
        }

        public int IndexOf(Guid itemId)
        {
            for (int i = 0; i < _values.Count; i++)
            {
                var item = _values[i];
                if (item.Id == itemId)
                    return i;
            }

            return -1;
        }

        /// <summary>
        /// Enumerates values in the collection using their native type
        /// </summary>
        public IEnumerable<Entity> ValuesEntities
        {
            get
            {
                foreach (Entity item in _values)
                {
                    yield return item;
                }
            }
        }

        public IEnumerable<T> GetValuesEntitiesAs<T>() 
            where T : Entity
        {
            foreach (var item in _values)
            {
                var itemNative = item as T;

                if (itemNative != null)
                    yield return itemNative;
            }
        }

        public IDictionary<Guid, T>  GetValuesEntitiesIndexByIdAs<T>() 
            where T : Entity
        {
            var result = new Dictionary<Guid, T>(this.Count);
            foreach (var entity in _values)
            {
                var entityNative = entity as T;
                if (entityNative != null)
                {
                    result.Add(entityNative.Id, entityNative);    
                }
            }

            return result;
        }

        #endregion // Public Item Accessors


        #region Public Index Range Properties

        public int FirstIndex
        {
            get { return 0; }
        }

        public int LastIndex
        {
            get { return _values.Count - 1; }
        }

        #endregion // Public Index Range Properties


        #region Public Item Modifiers

        /// <summary>
        /// Set the item at the specified index to the specified value.
        /// </summary>
        /// <param name="index"></param>
        /// <param name="value"></param>
        /// <param name="propertySetArgs"></param>
        /// <returns>
        /// A reference to the previous value at the specified index if it was replaced 
        /// with the new value. This allows calling code to properly destroy removed 
        /// items that are no longer required</returns>
        public OperationResult SetValue(int index, Entity value, PropertySetArgs propertySetArgs, out Entity previousValue)
        {
            OperationResult result = OperationResult.UNINITIALIZED;

            // STEP 1: Check input
                if (index < 0)
                    throw new IndexOutOfRangeException("Index must be greater than or equal to 0");

            // STEP 2: Perform assignment
                if (index < _values.Count)
                {
                    // OPTION 2a: Index is within current list
                    result = OperationResult.Success;
                    previousValue = _values[index];

                    if (!Entity.EntityReferencesAreEqual(previousValue, value))
                    {
                        _values[index] = value;

                        this.UnsubscribeToItemEvents(previousValue, index);
                        this.RemoveItemBackpointers(previousValue, index, itemIsNotReplaced:false, propertySetArgs: propertySetArgs);

                        this.SetItemBackpointers(value, index, propertySetArgs);
                        this.SubscribeToItemEvents(value, index);

                        // Raise an event
                        OnCollectionPropertyChanged(
                            new CollectionPropertyChangedArgs(
                                Entity,
                                Property,
                                index,
                                index,
                                previousValue,
                                value,
                                EntityPropertyChangeType.ItemValueChanged,
                                propertySetArgs
                            )
                        );

                        // RETURN: DataChanged to indicate (along with Success) that the collection was changed
                        result |= OperationResult.DataChanged;
                    }
                }
                else if (index == _values.Count)
                {
                    // OPTION 2b: Index is at the end of current list
                    AppendValue(value, propertySetArgs);
                
                    previousValue = null;
                    result = OperationResult.Success | OperationResult.DataChanged;
                }
                else
                {
                    // OPTION 2c: Index is past end of current list
                    throw new IndexOutOfRangeException("Index past end of collection");
                }

            // RETURN: Success + Flags
            return result;
        }

        public void AppendValue(Entity value, PropertySetArgs propertySetArgs)
        {
            // STEP 1: Determine index where item will be appended
                int index = _values.Count;

            // STEP 2: Append value
                this._values.Add(value);

            // STEP 3: Set value backpointers
                this.SetItemBackpointers(value, index, propertySetArgs);
                    
            // STEP 4: Subscribe to events
                this.SubscribeToItemEvents(value, index);

            // STEP 5: Re-sync _newIndexCounter
                this._newIndexCounter = Count;

            // STEP 6: Raise an event
                this.OnCollectionPropertyChanged(
                    new CollectionPropertyChangedArgs(
                        Entity,
                        Property,
                        null,
                        index,
                        null,
                        value,
                        EntityPropertyChangeType.ItemAdded,
                        propertySetArgs
                    )
                );
        }


        public void InsertValue(int index, Entity value, PropertySetArgs propertySetArgs)
        {
            // STEP 1: Make room for new item
                this._values.Insert(index, null);

            // STEP 2: Update index properties for shifted items if required
                string indexPropertyName = Property.CollectionIndexLinkedPropertyName;
                if (!string.IsNullOrEmpty(indexPropertyName))
                {
                    for (int i = _values.Count - 1; i > index; i--)
                    {
                        this._values[i].SetSimplePropertyValue(indexPropertyName, i, PropertySetArgs.SystemSpecifiedValue | PropertySetArgs.BypassValidation);
                    }
                }

            // STEP 3: Add new item at specified position
                this._values[index] = value;
                this.SetItemBackpointers(value, index, propertySetArgs);
                this.SubscribeToItemEvents(value, index);

            // STEP 4: Re-sync _newIndexCounter
                this._newIndexCounter = Count;

            // STEP 5: Raise an event
                this.OnCollectionPropertyChanged(
                    new CollectionPropertyChangedArgs(
                        Entity,
                        Property,
                        null,
                        index,
                        null,
                        value,
                        EntityPropertyChangeType.ItemAdded,
                        propertySetArgs
                    )
                );
        }


        /// <summary>
        /// Sets complete contents of collection in one operation - based 
        /// on an enumerable set of entities.
        /// </summary>
        /// <param name="values">A reference to an enumerable collection of entities</param>
        public void SetValues(IEnumerable<Entity> values)
        {
            SetValues(values, PropertySetArgs.SystemSpecifiedValue);
        }

        /// <summary>
        /// Sets complete contents of collection in one operation - based 
        /// on an enumerable set of entities.
        /// </summary>
        /// <param name="values">A reference to an enumerable collection of entities</param>
        /// <param name="propertySetArgs">Additional information about the source of the value assignment</param>
        public void SetValues(IEnumerable<Entity> values, PropertySetArgs propertySetArgs) 
        {
            // STEP 1: Unsubscribe to previous item events
                // TODO: Include code to determine whether there are existing items and if so, 
                //       raise the necessary change events / record items to be removed from DB

                if (_values != null)
                {
                    for (int i = 0; i < _values.Count; i++)
                    {
                        UnsubscribeToItemEvents(_values[i], i);
                    }
                }

            // STEP 2: Copy specified entity references to internal collection (replacing 
            //         entire contents)
                _values = new List<Entity>(values);

            // STEP 3: RAISE change events
                // TODO: This is not property "observablecollection-style" behaviour. We have 
                //       completely ignored the fact that there may have been existing items and 
                //       that some (or all) of the ItemAdded events might actually be 
                //       ItemUpdated events.
                for (int i = 0; i < _values.Count; i++)
                {
                    OnCollectionPropertyChanged(
                        new CollectionPropertyChangedArgs(
                            Entity,
                            Property,
                            null,
                            i,
                            null,
                            _values[i],
                            EntityPropertyChangeType.ItemAdded,
                            PropertySetArgs.SystemSpecifiedValue
                        )
                    );
                }

            // STEP 3: Set item backpointers (index / parent) on new items
                if (this.IsItemBackpointerRequired)
                {
                    for (int i = 0; i < _values.Count; i++)
                    {
                        var item = _values[i];
                        this.SetItemBackpointers(item, i, propertySetArgs);
                        this.SubscribeToItemEvents(item, i);
                    }
                }
        }


        /// <summary>
        /// Remove the child entity only, without calling for it to be deleted. Removed 
        /// entities can then be re-assigned to a different collection, or left 
        /// stand-alone/parentless.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="propertySetArgs"></param>
        /// <returns></returns>
        public OperationResult RemoveValue(Entity value, PropertySetArgs propertySetArgs)
        {
            int idx = this.IndexOf(value);
            if (idx == -1)
                return OperationResult.Failure | OperationResult.Cancelled;

            return RemoveValue(idx, propertySetArgs);
        }

        public OperationResult RemoveValue(int index, PropertySetArgs propertySetArgs)
        {
            Entity dummy;
            return RemoveValue(index, propertySetArgs, true, out dummy);
        }

        public OperationResult RemoveValue(int index, PropertySetArgs propertySetArgs, bool removeParentBackPointer)
        {
            Entity dummy;
            return RemoveValue(index, propertySetArgs, removeParentBackPointer, out dummy);
        }

        public OperationResult RemoveValue(int index, PropertySetArgs propertySetArgs, out Entity previousValue)
        {
            return RemoveValue(index, propertySetArgs, true, out previousValue);
        }

        public OperationResult RemoveValue(int index, PropertySetArgs propertySetArgs, bool removeParentBackPointer, out Entity previousValue)
        {
            return DoRemoveValue(index, propertySetArgs, removeParentBackPointer, false, out previousValue);
        }




        public OperationResult DeleteValue(Entity value, PropertySetArgs propertySetArgs)
        {
            int idx = this.IndexOf(value);
            if (idx == -1)
                return OperationResult.Failure | OperationResult.Cancelled;

            return DeleteValue(idx, propertySetArgs);
        }

        public OperationResult DeleteValue(int index, PropertySetArgs propertySetArgs)
        {
            Entity dummy;
            return DeleteValue(index, propertySetArgs, true, out dummy);
        }

        public OperationResult DeleteValue(int index, PropertySetArgs propertySetArgs, bool removeParentBackPointer)
        {
            Entity dummy;
            return DeleteValue(index, propertySetArgs, removeParentBackPointer, out dummy);
        }

        public OperationResult DeleteValue(int index, PropertySetArgs propertySetArgs, out Entity previousValue)
        {
            return DeleteValue(index, propertySetArgs, true, out previousValue);
        }

        public OperationResult DeleteValue(int index, PropertySetArgs propertySetArgs, bool removeParentBackPointer, out Entity previousValue)
        {
            return DoRemoveValue(index, propertySetArgs, removeParentBackPointer, true, out previousValue);
        }

        #endregion // Public Item Modifiers

        #endregion // Public Properties and Methods




        #region CollectionPropertyValue Implementation

        public override bool TryGetValueAs<T>(int index, out T item)
        {
            // TODO: Refactor this code (and much of the rest of this class) into a common base class that can be shared between OrderedCollections and OrderedChildEntity properties
            if (index >= 0 && index < this.Count)
            {
                object wrkItem = this.GetValue(index);
                if (!(wrkItem is T))
                    throw new InvalidOperationException(String.Format("Item at index {0} is not an object of type {1}", index, typeof(T).Name));

                item = (T)wrkItem;

                return true;
            }

            // Not found
            item = default(T);
            return false;
        }


        public override IEnumerable<object> Values
        {
            get
            {
                foreach (Entity item in _values)
                {
                    yield return item;
                }
            }
        }

        public override object GetValue(object key)
        {
            return GetValue(KeyToNativeKey(key));
        }

        public override OperationResult MoveValue(object key, object newKey, PropertySetArgs propertySetArgs)
        {
            throw new NotImplementedException();
        }

        public override OperationResult SetValue(object key, object value, PropertySetArgs propertySetArgs, out object previousValue)
        {
            Entity previousValueNative;
            OperationResult result = this.SetValue(KeyToNativeKey(key), ValueToNativeValue(value), propertySetArgs, out previousValueNative);
            
            
            previousValue = previousValueNative;
            return result;
        }

        public override OperationResult DeleteValue(object key, PropertySetArgs propertySetArgs, out object previousValue)
        {
            Entity previousValueNative;
            OperationResult result = this.DeleteValue(KeyToNativeKey(key), propertySetArgs, out previousValueNative);

            previousValue = previousValueNative;
            return result;            
        }



        public override int Count
        {
            get { return _values.Count; }
        }

        public override object FirstKey
        {
            get { return this.Count > 0 ? (object)this.FirstIndex : null; }
        }

        public override object LastKey
        {
            get { return this.Count > 0 ? (object)this.LastIndex : null; }
        }


        public override bool ContainsKey(object key)
        {
            return ContainsKey(KeyToNativeKey(key));
        }


        public override bool TryGetValue(object key, out object value)
        {
            Entity valueNative;
            var result = TryGetValue(KeyToNativeKey(key), out valueNative);

            value = valueNative;
            return result;
        }


        public override object RequestNewKey()
        {
            return RequestNewIndex();
        }

        #endregion CollectionPropertyValue Implementation




        #region Protected Methods and Implementation


        private void FilterValue(int index, ref Entity value)
        {
            var property = this.Property;
            var valueType = (property != null) ? property.ValueType : null;
            if (valueType == null)
                return;

            object resultObject = value;
            valueType.OnGetValue(this.Entity, this.Property, index, ref resultObject);
            value = Converters.CastTo<Entity>(resultObject, ensureNonNull: false);
        }

        
        public static Entity ValueToNativeValue(object value)
        {
            if (value == null)
                return null;

            var valueToNativeValue = value as Entity;
            if (valueToNativeValue != null)
                return valueToNativeValue;

            throw new ArgumentException("Type Mismatch: Value is not an Entity reference", "value");
        }

        public static int KeyToNativeKey(object key)
        {
            if (key == null)
                throw new ArgumentNullException("key");

            int index;
            if (key is int)
            {
                index = (int)key;
            }
            else if (!int.TryParse(key.ToString(), out index))
            {
                throw new ArgumentException("Type Mismatch: Key must be an integer for Ordered Collections", "key");
            }

            return index;
        }


        private OperationResult DoRemoveValue(int index, PropertySetArgs propertySetArgs, bool removeParentBackPointer, bool deleteValue, out Entity previousValue)
        {
            // STEP 1: Store a reference to the removed item
                if (!this.TryGetValue(index, out previousValue))
                {
                    previousValue = null;
                    return OperationResult.Failure | OperationResult.Cancelled;
                }

            // STEP 2: Remove item
                // 2a) Unsubscribe from events
                UnsubscribeToItemEvents(previousValue, index);

                // 2b) Remove item from collection
                _values.RemoveAt(index);

                // 2c) Un-set backpointer
                // NOTE: This has recently moved (15-Oct-2015). It used to be step 2a
                if (removeParentBackPointer)
                {
                    RemoveItemBackpointers(itemRemoved:previousValue, index:index, itemIsNotReplaced:true, propertySetArgs:propertySetArgs);
                }

            // STEP 3: Update index properties for shifted items if required.
                var indexPropertyName = this.ItemIndexLinkedPropertyName;
                if (!string.IsNullOrEmpty(indexPropertyName))
                {
                    for (int i = index; i < _values.Count; i++)
                    {
                        _values[i].SetSimplePropertyValue(indexPropertyName, i, propertySetArgs);
                    }
                }

            // STEP 4: Re-sync _newIndexCounter
                _newIndexCounter = Count;

            // STEP 5: DELETE child entity
                // TODO: Implement a means to save all queued-deleted entities in an environment (i.e. delete from storage)
                if (deleteValue && previousValue != null)
                {
                    previousValue.Delete(false);    
                }

            // STEP 5: Raise an event
                //if (removeParentBackPointer)
                OnCollectionPropertyChanged(
                    new CollectionPropertyChangedArgs(
                        Entity,
                        Property,
                        index,
                        null,
                        previousValue,
                        null,
                        EntityPropertyChangeType.ItemRemoved,
                        propertySetArgs
                    )
                );

            // RETURN: A reference to the removed item so that calling code 
            //         may property destroy it
            return OperationResult.Success | OperationResult.DataChanged;
        }


        #endregion // Protected Methods and Implementation

        


        protected void SubscribeToItemEvents(Entity item, int index)
        {
            if (item != null)
            {
                item.Deleted += new CMFObjectEventHandler(OnItemDeleted);
            }
        }

        protected void UnsubscribeToItemEvents(Entity item, int index)
        {
            if (item != null)
            {
                item.Deleted -= new CMFObjectEventHandler(OnItemDeleted);
            }
        }


        protected void OnItemDeleted(CMFObject sender, EventArgs e)
        {
            var senderEntity = sender as Entity;
            if (senderEntity == null) 
                return;

            if (this.RemoveValue(senderEntity, PropertySetArgs.SystemSpecifiedValue).IsSuccess()) 
                return;

            // This may happen if item was deleted by calling DeleteValue on this collection. 
            // Ensuring we are unsubscribed is no harm. It will also prevent any chance of 
            // stray event listeners.
            UnsubscribeToItemEvents(senderEntity, -1);
        }


        protected void SetItemBackpointers(Entity value, int index, PropertySetArgs propertySetArgs) 
        {
            // STEP 1: Check whether we have anything to do
                if (!this.IsItemBackpointerRequired)
                    return;

                if (this.Entity.IsReading)
                    return;

                if (value == null)
                    return;

            // STEP 2: Ensure that the property assignments are flagged as a system specified value
                PropertySetArgs args = (propertySetArgs | PropertySetArgs.SystemSpecifiedValue | PropertySetArgs.BypassValidation) & (~PropertySetArgs.UserSpecifiedValue);

            // STEP 3: Set Index Backpointer (if configured)
                var indexPropertyName = this.ItemIndexLinkedPropertyName;
                if (!String.IsNullOrEmpty(indexPropertyName))
                {
                    // Perform assignment
                    value.SetSimplePropertyValue(indexPropertyName, index, PropertySetArgs.SystemSpecifiedValue | PropertySetArgs.BypassValidation);
                }   

            // STEP 4: Set Next and previous sibling properties (if configured)
                var nextSiblingPropertyName = this.ItemNextSiblingLinkedPropertyName;
                if (!String.IsNullOrEmpty(nextSiblingPropertyName))
                {
                    this.SetItemNextSiblingProperty(index, args);
                    this.SetItemNextSiblingProperty(index - 1, args);
                }
                var previousSiblingPropertyName = this.ItemPreviousSiblingLinkedPropertyName;
                if (!String.IsNullOrEmpty(previousSiblingPropertyName))
                {
                    this.SetItemPreviousSiblingProperty(index, args);
                    this.SetItemPreviousSiblingProperty(index + 1, args);
                }

            // STEP 4: Set Parent Backpointer (if configured)
                var parentPropertyName = this.ItemParentLinkedPropertyName;
                if (!String.IsNullOrEmpty(parentPropertyName))
                {
                    // Perform assignment
                    value.SetSimplePropertyValue(parentPropertyName, this.Entity, PropertySetArgs.SystemSpecifiedValue | PropertySetArgs.BypassValidation);
                }
        }


        protected void RemoveItemBackpointers(Entity itemRemoved, int index, bool itemIsNotReplaced, PropertySetArgs propertySetArgs)
        {
            // STEP 1: Ensure that the property assignments are flagged as a system specified value
                PropertySetArgs args = (propertySetArgs | PropertySetArgs.SystemSpecifiedValue | PropertySetArgs.BypassValidation) & (~PropertySetArgs.UserSpecifiedValue);

            // STEP 2: Remove Parent Backpointer (if configured)
                string parentPropertyName = this.ItemParentLinkedPropertyName;
                if (!string.IsNullOrEmpty(parentPropertyName) && (itemRemoved != null))
                {
                    //value.SetSimplePropertyValue(parentPropertyName, dummyVal, PropertySetArgs.SystemSpecifiedValue);
                    itemRemoved.SetSimplePropertyValue(parentPropertyName, null, args);
                }

            // STEP 3: Set Next and previous sibling properties (if configured)
                if (itemIsNotReplaced)
                {
                    var nextSiblingPropertyName = this.ItemNextSiblingLinkedPropertyName;
                    if (!String.IsNullOrEmpty(nextSiblingPropertyName))
                    {
                        this.SetItemNextSiblingProperty(index - 1, args);
                    }
                    var previousSiblingPropertyName = this.ItemPreviousSiblingLinkedPropertyName;
                    if (!String.IsNullOrEmpty(previousSiblingPropertyName))
                    {
                        this.SetItemPreviousSiblingProperty(index, args);
                    }
                }

        }



        protected void SetItemNextSiblingProperty(int index, PropertySetArgs propertySetArgs)
        {
            if (index < 0 || index >= this.Count)
                return;

            var nextSiblingPropertyName = this.ItemNextSiblingLinkedPropertyName;
            if (String.IsNullOrEmpty(nextSiblingPropertyName))
                return;

            var item = this[index];
            item.SetSimplePropertyValue(nextSiblingPropertyName, this.GetNextSibling(index), propertySetArgs);
        }

        protected void SetItemPreviousSiblingProperty(int index, PropertySetArgs propertySetArgs)
        {
            if (index < 0 || index >= this.Count)
                return;

            var prevSiblingPropertyName = this.ItemPreviousSiblingLinkedPropertyName;
            if (String.IsNullOrEmpty(prevSiblingPropertyName))
                return;

            var item = this[index];
            item.SetSimplePropertyValue(prevSiblingPropertyName, this.GetPreviousSibling(index), propertySetArgs);
        }







        protected override CollectionPropertyValue ShallowCopyInitValue(EntitySelection targetEntities)
        {
            var result = new OrderedChildEntityPropertyValue(targetEntities, this.Property);
            result._values = new List<Entity>(this._values);
            result._newIndexCounter = this._newIndexCounter;

            return result;
        }



        protected override IEnumerator<KeyValuePair<object, object>> GetKeyValueEnumerator()
        {
            for (int i = 0; i < _values.Count; i++)
            {
                yield return new KeyValuePair<object, object>(i, _values[i]);
            }
        }






        /// <summary>
        /// This will return an incrementing counter everytime it's called.
        /// </summary>
        public int RequestNewIndex()
        {
            int idx = _newIndexCounter;
            _newIndexCounter++;
            return idx;
        }


        bool IOrderedCollectionPropertyValue.TryGetValue(int index, out object value)
        {
            Entity resultItem;
            bool result = this.TryGetValue(index, out resultItem);
            value = resultItem;
            return result;
        }

        object IOrderedCollectionPropertyValue.GetValue(int index)
        {
            return this.GetValue(index);
        }

        void IOrderedCollectionPropertyValue.InsertValue(int index, object value, PropertySetArgs propertySetArgs)
        {
            this.InsertValue(index, value as Entity, propertySetArgs);
        }

        OperationResult IOrderedCollectionPropertyValue.SetValue(int index, object value, PropertySetArgs propertySetArgs, out object previousValue)
        {
            Entity previousEntity;
            OperationResult result = this.SetValue(index, value as Entity, propertySetArgs, out previousEntity);
            previousValue = previousEntity;
            return result;
        }

        OperationResult IOrderedCollectionPropertyValue.DeleteValue(int index, PropertySetArgs propertySetArgs, out object previousValue)
        {
            return this.DeleteValue(index, propertySetArgs, out previousValue);
        }

        //T IOrderedCollectionPropertyValue.GetValueByIndexAs<T>(int index)
        //{
        //    return this.GetValueByIndexAs<T>(index);
        //}

        //bool IOrderedCollectionPropertyValue.TryGetValueByIndexAs<T>(int index, out T item)
        //{
        //    return this.TryGetValueByIndexAs<T>(index, out item);
        //}
    }
}
