using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Linq;
using System.Text;

using Resolv.CMF.Schema;
using System.Collections;
using Resolv.CMF.Storage;
using Resolv.CMF.Storage.Data;
using Resolv.Extensions.System;

namespace Resolv.CMF.Entities
{
    #region Supporting Types


    public class CollectionPropertyItemRegistrationArgs : EventArgs
    {
        public CollectionPropertyItemRegistrationArgs(object key, object value)
        {
            this.Key = key;
            this.Value = value;
        }

        public object Key { get; protected set; }

        public object Value { get; protected set; }
    }


    public delegate void CollectionPropertyItemRegistrationHandler(
        CollectionPropertyValue sender, 
        CollectionPropertyItemRegistrationArgs e
    );

    public class CollectionPropertyChangedArgs : EntityPropertyChangedArgs
    {
        public CollectionPropertyChangedArgs(Entity entity, Property property, object previousKey, object newKey, object previousValue, object newValue, EntityPropertyChangeType changeType, PropertySetArgs flags)
            : base(entity, property, changeType, flags)
        {
            this.PreviousKey = previousKey;
            this.NewKey = newKey;
            this.PreviousValue = previousValue;
            this.NewValue = newValue;
        }


        public object PreviousKey { get; protected set; }

        /// <summary>
        /// String Key, or Integer index of the individual element within the collection that changed
        /// </summary>
        public object NewKey { get; protected set; }

        /// <summary>
        /// Previous value of the collection element
        /// </summary>
        public object PreviousValue { get; protected set; }

        /// <summary>
        /// New value of the collection element
        /// </summary>
        public object NewValue { get; protected set; }

    }

    public delegate void CollectionPropertyChangedEventHandler(PropertyValue sender, CollectionPropertyChangedArgs e);


    #endregion // Supporting Types


    /// <summary>
    /// Base class for Collection property values (i.e. property values that accept multiple values)
    /// </summary>
    public abstract class CollectionPropertyValue : PropertyValue, IEnumerable<KeyValuePair<object,object>>
    {
        #region Field Declarations

        private Guid _versionIdCurrent;
        private Guid _versionIdStored;

        #endregion // Field Declarations


        #region Constructors

        protected CollectionPropertyValue(EntitySelection entities, Property property)
            : base(entities, property)
        {
        }

        protected CollectionPropertyValue(Entity entity, Property property)
            : base(entity, property)
        {
        }

        #endregion // Constructors


        #region Events


        /// <summary>
        /// Event raised when a new item is added to the collection. This event can also be invoked 
        /// en-masse (for every item in the collection) on calling AddRegistrationHandlers() with 
        /// the broadcastRegisterEvent argument set to true.
        /// </summary>
        public event CollectionPropertyItemRegistrationHandler ItemRegistered;

        /// <summary>
        /// Event raised when an item is removed from the collection. This event can also be invoked 
        /// en-masse (for every item in the collection) on calling RemoveRegistrationHandlers() with 
        /// the broadcastUnregisterEvent argument set to true
        /// </summary>
        public event CollectionPropertyItemRegistrationHandler ItemUnregistered;


        /// <summary>
        /// Adds a pair of registeration / unregistration event handlers, which are called every time 
        /// an item is added / removed from the collection. Additionally, an initial "broadcast" of 
        /// registration events can be invoked for each item in the collection. 
        /// 
        /// This (broadcast) is useful when a collection is joined to a new parent (i.e. when setting 
        /// a collection property's value to a new pre-populated collection object)
        /// </summary>
        /// <param name="registrationHandler"></param>
        /// <param name="unregistrationHandler"></param>
        /// <param name="broadcastRegisterEvent"></param>
        public void AddRegistrationHandlers(CollectionPropertyItemRegistrationHandler registrationHandler, CollectionPropertyItemRegistrationHandler unregistrationHandler, bool broadcastRegisterEvent = false)
        {
            // STEP 1: Add specified registration handler, ensuring it is the only copy of that 
            //         registration handler.
                if (registrationHandler != null)
                {
                    this.ItemRegistered -= registrationHandler;            // Ensure there is only *one* copy of the specified event handler linked to the collection
                    this.ItemRegistered += registrationHandler;
                }

            // STEP 2: Add specified un-registration handler, ensuring it is the only copy of that 
            //         unregistration handler.
                if (unregistrationHandler != null)
                {
                    this.ItemUnregistered -= unregistrationHandler;        // Ensure there is only *one* copy of the specified event handler linked to the collection
                    this.ItemUnregistered += unregistrationHandler;
                }

            // STEP 3: Send a "broadcast" item registration event for every item in the 
            //         collection (if possible and if requested)
                if ((this.ItemRegistered == null) || !broadcastRegisterEvent)
                    return;

                _broadcastRegistrationEvent(this.ItemRegistered);
        }

        /// <summary>
        /// Removes a pair of registeration / unregistration event handlers, which are called every time 
        /// an item is added / removed from the collection. Additionally, an initial "broadcast" of 
        /// un-registration events can be invoked for each item in the collection. 
        /// 
        /// This (broadcast) is useful when a collection is removed from a new parent (i.e. when setting 
        /// a collection property's value to a new value, thus completely replacing [this] previous collection)
        /// </summary>
        /// <param name="registrationHandler"></param>
        /// <param name="unregistrationHandler"></param>
        /// <param name="broadcastUnregisterEvent"></param>
        public void RemoveRegistrationHandlers(CollectionPropertyItemRegistrationHandler registrationHandler, CollectionPropertyItemRegistrationHandler unregistrationHandler, bool broadcastUnregisterEvent = false)
        {
            // STEP 1: Remove specified registration handler
                if (registrationHandler != null)
                    this.ItemRegistered -= registrationHandler;

            // STEP 2: Abort if nothing further to do
                if (this.ItemUnregistered == null)
                    return;

            // STEP 3: Send a "broadcast" item un-registration event for every item in the 
            //         collection (if possible and if requested)
                if (broadcastUnregisterEvent)
                {
                    _broadcastRegistrationEvent(this.ItemUnregistered);
                }
    
            // STEP 4: Remove specified un-registration handler
                if (unregistrationHandler != null)
                    this.ItemUnregistered -= unregistrationHandler;
        }


        private void _broadcastRegistrationEvent(CollectionPropertyItemRegistrationHandler handler)
        {
            if (handler == null)
                return;

            foreach (KeyValuePair<object,object> item in this)
            {
                handler(this, new CollectionPropertyItemRegistrationArgs(item.Key, item.Value));
            }
        }


        



        public event CollectionPropertyChangedEventHandler CollectionPropertyChanged;


        protected virtual void OnCollectionPropertyChanged(CollectionPropertyChangedArgs args)
        {
            // STEP 1: Handle entity reference tracking (if applicable)
                // NOTE: This is now performed within the EntityPropertyValueType class, by way of OnSetPropertyValue (below)
                //EntityReference.SetEntityReferenceSingleBackpointer(this.Entity, this.Property, args.NewValue, args.PreviousValue);

            // STEP 1: Call on ValueType to perform custom actions on property set (e.g. entity reference tracking)
                if ((args.Property != null) && (args.Property.ValueType != null))
                {
                    args.Property.ValueType.OnSetValue(args.Entity, args.Property, args.ChangeType, args.NewKey, args.NewValue, args.PreviousKey, args.PreviousValue, args.Flags);
                }

            // STEP 2: Abort further actions if the PropertyValue is "reading" data from a storage 
            //         device (i.e. it is not actually changing in a way that will constitute a 
            //         "modification")
                if (this.IsReading)
                    return;

            // STEP 3: Generate a new VID
                if ((this.VersionId == Guid.Empty) || (this.VersionId == this.VersionIdStored))
                    this.VersionId = Guid.NewGuid();

            // STEP 3: Raise events from this object
                if (args.ChangeType.HasFlag(EntityPropertyChangeType.ItemAdded) && this.ItemRegistered != null)
                    this.ItemRegistered(this, new CollectionPropertyItemRegistrationArgs(args.NewKey, args.NewValue));

                if (args.ChangeType.HasFlag(EntityPropertyChangeType.ItemRemoved) && this.ItemUnregistered != null)
                    this.ItemUnregistered(this, new CollectionPropertyItemRegistrationArgs(args.NewKey, args.PreviousValue));

                if (CollectionPropertyChanged != null)
                    CollectionPropertyChanged(this, args);

            // STEP 4: Raise property change event for the entire collection, via the owner 
            //         entity (consistent with other types of property value)
                if (Entity != null)
                    Entity.NotifyEntityPropertyValueChanged(args);
        }

        #endregion


        #region Public Properties

        public virtual void Clear(PropertySetArgs propertySetArgs = PropertySetArgs.UserSpecifiedValue)
        {
            if (this.Count == 0)
                return;

            // STEP 1: Get a list of all of the keys in this collection
                var keys = this.Keys;

            // STEP 2: Remove each item in the collection by key. Iterate over keys backward, as 
            //         some collections (i.e. ordered collections) will perform much better 
            //         this way, while associative collections won't matter.
                for (int index = keys.Count - 1; index >= 0; index--)
                {
                    this.DeleteValue(keys[index], propertySetArgs);
                }
        }

        /// <summary>
        /// Deletes all values in this collection
        /// </summary>
        /// <returns></returns>
        public virtual OperationResult DeleteValues()
        {
            OperationResult result = OperationResult.Success;

            while (this.Count > 0)
            {
                result.CombineLinked(this.DeleteValue(this.LastKey));
            }

            return result;
        }


        public abstract OperationResult DeleteValue(object key, PropertySetArgs propertySetArgs, out object previousValue);

        public abstract OperationResult MoveValue(object key, object newKey, PropertySetArgs propertySetArgs);
        

        public override OperationResult SetValue(object key, object value, PropertySetArgs propertySetArgs = PropertySetArgs.UserSpecifiedValue)
        {
            object dummy;
            return this.SetValue(key, value, propertySetArgs, out dummy);
        }

        public OperationResult DeleteValue(object key, PropertySetArgs propertySetArgs = PropertySetArgs.UserSpecifiedValue)
        {
            object dummy;
            return this.DeleteValue(key, propertySetArgs, out dummy);
        }



        
        public override IList<object> Keys
        {
            get
            {
                object[] keys = new object[this.Count];
                int i = 0;

                var keyEnumerator = this.GetKeyValueEnumerator();
                while (keyEnumerator.MoveNext())
                {
                    keys[i] = keyEnumerator.Current.Key;
                    i++;
                }

                return keys;
            }
        }


        public virtual T[] ToArrayOf<T>()
        {
            var result = new T[this.Count];
            int idx = -1;
            foreach (object item in this.Values)
            {
                idx++;
                if (!(item is T)) continue;
                result[idx] = (T)item;
            }
            return result;
        }


        public abstract int Count { get; }

        /// <summary>
        /// Returns the key of the first item in the collection. May return NULL if collection is empty
        /// </summary>
        public abstract object FirstKey { get; }

        /// <summary>
        /// Returns the key of the last item in the collection. May return NULL if collection is empty
        /// </summary>
        public abstract object LastKey { get; }

        /// <summary>
        /// This will return an incrementing counter everytime it's called.
        /// </summary>
        public abstract object RequestNewKey();


        /// <summary>
        /// Returns true if the collection is not yet stored (in any revision)
        /// </summary>
        public bool IsNew
        {
            get { return (this.VersionIdStored == Guid.Empty); }
        }

        /// <summary>
        /// Returns true if the collection has been modified since the last "save"
        /// </summary>
        public bool IsModified
        {
            get
            {
                if ((this.VersionId == Guid.Empty) || (this.VersionId == this.VersionIdStored))
                    return false;
                else
                    return true;
            }
        }

        /// <summary>
        /// Gets an identifier used for the current (in memory) "snapshot" of the collection contents
        /// </summary>
        public Guid VersionId
        {
            get { return _versionIdCurrent; }
            set
            {
                _versionIdCurrent = value;
            }
        }

        /// <summary>
        /// Gets the identifier used with the currently stored (saved) "snapshot" of the collection contents.
        /// </summary>
        public Guid VersionIdStored
        {
            get { return _versionIdStored; }
            set { _versionIdStored = value; }
        }


        /// <summary>
        /// Populates the collection with data "loaded" from the storage device.
        /// </summary>
        /// <param name="propertyStorageInfo"></param>
        /// <param name="valueStorageInfo"></param>
        /// <param name="data"></param>
        /// <param name="args"> </param>
        /// <returns></returns>
        public virtual OperationResult Fill(PropertyStorageInfo propertyStorageInfo, PropertyStorageInfo valueStorageInfo, StorageTableData data, EntityReadArgs args)
        {
            this.IsReading = true;
            this.Clear(PropertySetArgs.SystemSpecifiedValue);

            var valueType = propertyStorageInfo.Property.ValueType;

            var fldVid = propertyStorageInfo.GetFieldByTag(CollectionPropertyType.CMF_STORAGETAG_VID);
            var idxVid = data.GetFieldIndex(fldVid);

            var fldKey = propertyStorageInfo.GetFieldByTag(CollectionPropertyType.CMF_STORAGETAG_Key);
            var idxKey = data.GetFieldIndex(fldKey);

            object valuePrev;
            int itemCount = 0;
            while (data.MoveNext())
            {
                if (itemCount == 0)
                {
                    // Set VersionID / VersionIDStored
                    var versionId = data.GetValue<Guid>(idxVid, Guid.Empty);
                    if (versionId == Guid.Empty)
                        throw new InvalidOperationException("Internal Error: Collection VersionID in stored data was empty.");

                    this.VersionIdStored = versionId;
                    this.VersionId = versionId;
                }

                // Get Key value for item in collection
                object key = data.GetValue(idxKey);

                // Delegate to Value Type to read actual value from Table Data
                object value;
                OperationResult valueProcessResult = valueType.DoReadValueProcessData(this.Entity, valueStorageInfo, data, out value, args);

                // Append item to collection
                if (valueProcessResult.IsSuccess())
                {
                    this.SetValue(key, value, PropertySetArgs.BypassValidation | PropertySetArgs.SystemSpecifiedValue, out valuePrev);
                    itemCount++;
                }
                else
                {
                    Debug.Print(
                        "FAILURE in CollectionPropertyValue.Fill. Item \"{0}\" for property \"{1}\" in Entity \"{2}\" could not be processed", 
                            key, 
                            propertyStorageInfo.Property.Name, 
                            this.Entity.GetTitleOrNameOrIdentity()
                    );
                }

            }

            // FLAG: Not reading
            this.IsReading = false;

            // RETURN: Success!
            return OperationResult.Success;
        }


        public override bool IsIndeterminate
        {
            get { return false; }
        }


        public override PropertyValue ShallowCopy(EntitySelection targetEntities)
        {
            var result = ShallowCopyInitValue(targetEntities);

            result.VersionId = this.VersionId;
            result.VersionIdStored = this.VersionIdStored;

            return result;
        }

        /// <summary>
        /// This method must be overridden by subclasses. It must initialise a new PropertyValue 
        /// of the appropriate type, and shallow copy all of the items data. Core properties 
        /// (such as VersionId are copied by the CollectionPropertyValue implementation of 
        /// ShallowCopy).
        /// </summary>
        /// <returns></returns>
        protected abstract CollectionPropertyValue ShallowCopyInitValue(EntitySelection targetEntities);



        #endregion



        #region Public Methods

        /// <summary>
        /// All implementations of CollectionPropertyValue support by index and by 
        /// key access - even if the key is the index.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="index"></param>
        /// <returns></returns>
        public virtual T GetValueAs<T>(int index)
        {
            T item;
            if (!TryGetValueAs(index, out item))
                throw new ArgumentOutOfRangeException("index", String.Format("Item not found at index {0}", index));

            return item;
        }

        public virtual bool TryGetValueAs<T>(int index, out T item)
        {
            // DEFAULT IMPLEMENTATION

            // TODO: Make Keys method cache its result (and provide structure of virtual methods that will ensure such cached data is reset when items are moved / added etc)
            var keyEnumerator = this.GetKeyValueEnumerator();
            int idx = 0;
            while (keyEnumerator.MoveNext())
            {
                if (idx == index)
                {
                    item = this.GetValueAs<T>(keyEnumerator.Current.Key);
                    return true;
                }

                idx++;
            }

            // Not found
            item = default(T);
            return false;
        }



        /// <summary>
        /// Returns a separate copy of the values in this collection property as 
        /// an array.
        /// </summary>
        /// <typeparam name="TValue"></typeparam>
        /// <returns></returns>
        public TValue[] ToArray<TValue>()
        {
            var result = new TValue[this.Count];

            int idx = 0;
            foreach (KeyValuePair<object, object> item in this)
            {
                result[idx] = (TValue)item.Value;
                idx++;
            }

            return result;
        }

        /// <summary>
        /// Returns a separate copy of the items in this collection property value as 
        /// a dictionary of the specified type
        /// </summary>
        /// <typeparam name="TKey"></typeparam>
        /// <typeparam name="TValue"></typeparam>
        /// <returns></returns>
        public Dictionary<TKey,TValue> ToDictionary<TKey, TValue>()
        {
            var result = new Dictionary<TKey, TValue>(this.Count);

            foreach (KeyValuePair<object, object> item in this)
            {
                var key = (TKey)item.Key;
                var value = (TValue) item.Value;

                result.Add(key, value);
            }

            return result;
        }


        public bool TryGetPropertyValuePolicy(out CollectionPropertyValuePolicy result)
        {
            return CollectionPropertyType.TryGetPropertyValuePolicy(this.Entity, this, out result);
        }

        public bool TryGetItemValuePolicy(object key, out ValuePolicy result)
        {
            return CollectionPropertyType.TryGetItemValuePolicy(this.Entity, this, key.ToString(), out result);
        }


        #endregion





        #region Equality Test Overrides

        public override bool Equals(object obj)
        {
            return Equals(obj as CollectionPropertyValue);
        }

        public override bool Equals(PropertyValue value)
        {
            return Equals(value as CollectionPropertyValue);
        }

        public bool Equals(CollectionPropertyValue value)
        {
            // STEP 1: Check to see if RHS is null
                if (value == null)
                    return false;

            // STEP 2: Check that counts match
                if (this.Count != value.Count)
                    return false;

            // STEP 3: Check Items
                // TODO: Provide override for Ordered collections that uses more efficient enumeration and doesn't check corresponding keys
                foreach (KeyValuePair<object,object> lhsItem in this)
                {
                    object rhsItemValue;
                    if (!value.TryGetValue(lhsItem.Key, out rhsItemValue))
                        return false;

                    if (!object.Equals(lhsItem.Value, rhsItemValue))
                        return false;
                }

            // RETURN: EQUAL
            return true;
        }


        public override int GetHashCode()
        {
            // STEP 1: Return default hash code for empty collection
                if (this.Count == 0)
                {
                    return HashCode.DefaultHashCode;
                }

            // STEP 2: Compile key,value,key,value... array of objects for hashing
                object[] keysAndItems = new object[this.Count * 2];
                int idx = 0;
                foreach (KeyValuePair<object, object> item in this)
                {
                    keysAndItems[idx] = item.Key;
                    keysAndItems[idx + 1] = item.Value;
                    idx += 2;
                }

            // STEP 3: Use utility class to generate compound hash for all keys/values
            return HashCode.Combine(keysAndItems);
        }

        #endregion





        #region Entity Duplication

        public override void FillDuplicationContext(Entity.DuplicationContext context)
        {
            // STEP 1: Check Input
                if (context == null)
                    throw new ArgumentNullException("context");

            // STEP 2: Determine whether items in this collection are entities that should be duplicated.
                // 2a) Does this collection contain entities?
                if (!this.Property.ValueType.Semantics.HasFlag(PropertyValueTypeSemantics.EntityReference))
                    return;

                // 2b) Are the entities in this collection "child" references?
                if (!this.Property.ValueType.Semantics.HasFlag(PropertyValueTypeSemantics.ReferenceIsChild))
                    return;

            // STEP 3: Examine each child entity in the collection and add it to the duplication context
                foreach (object item in this.Values)
                {
                    var itemEntity = item as Entity;
                    if (itemEntity != null)
                    {
                        context.RegisterEntity(itemEntity);
                    }
                }
        }

        public override PropertyValue Duplicate(Entity target, Entity.DuplicationContext context)
        {
            // STEP 1: Shallow copy this value
                CollectionPropertyValue result = (CollectionPropertyValue)this.ShallowCopy(target.ToEntitySelection());     // if ShallowCopy doesn't return a CollectionPropertyValue then something is *very* wrong and an exception should be thrown

            // STEP 2: Modify the shallow copy to make it a "duplicate" (and not a clone) of the
            //         original. We un-link it from the the original by assigning a new version 
            //         ID and clearing the "stored version ID" (since the new duplicate is currently 
            //         unsaved)
                result.VersionIdStored = Guid.Empty;
                result.VersionId = Guid.NewGuid();

            // STEP 3: Abort if it will not be necessary to further manipulate the values of the 
            //         result (i.e. if this property does not contain entities)
                if (!this.Property.ValueType.Semantics.HasFlag(PropertyValueTypeSemantics.EntityReference))
                    return result;

            // STEP 4: Additional processing for collections containing entity references: Replace 
            //         any non-null values with duplicate entities (where appropriate).
                foreach (KeyValuePair<object, object> item in this)
                {
                    // 4a) Get value of current item from source Collection and check to see 
                    //     if it is an entity
                        var itemValue = item.Value as Entity;
                        if (itemValue == null)
                            continue;

                    // 4b) Duplicate the target entity if necessary
                        var itemValueTarget = context.GetEntityTarget(itemValue);

                    // 4c) If the target should refer to the duplicate of the original value, then 
                    //     update the collection item in our duplicate (result) collection.
                        if (itemValue != itemValueTarget)
                        {
                            // TODO: May need to flag IsReading in the target entity (itemValue) before performing this assignment
                            object dummy;
                            result.SetValue(item.Key, itemValueTarget, PropertySetArgs.SystemSpecifiedValue | PropertySetArgs.SuppressChangeNotifications | PropertySetArgs.BypassValidation, out dummy);

                            //Debug.Print(target.ToString() + "->" + this.Property.Name + " = {" + itemValue.ToString() + " >> " + itemValueTarget.ToString() + "}");
                        } 
                        //else
                        //{
                        //    // TEST CODE
                        //    Debug.Print(target.ToString() + "->" + this.Property.Name + " = {" + itemValue.ToString() + "}");
                        //}

                }

            // RETURN: A new, unsaved collection property value, containing duplicates of the original 
            //         collection's items.
                return result;
        }

        #endregion // Entity Duplication





        #region IEnumerable Members

        public IEnumerator GetEnumerator()
        {
            return GetKeyValueEnumerator();
        }

        IEnumerator<KeyValuePair<object, object>> IEnumerable<KeyValuePair<object, object>>.GetEnumerator()
        {
            return GetKeyValueEnumerator();
        }

        protected abstract IEnumerator<KeyValuePair<object, object>> GetKeyValueEnumerator();

        #endregion





        #region Static Helper Methods


        /// <summary>
        /// Assigns a CollectionPropertyValue reference, while maintaining a connection between the 
        /// currently active CollectionPropertyValue and a number of event listeners.
        /// </summary>
        /// <typeparam name="TCollection"></typeparam>
        /// <param name="field"></param>
        /// <param name="value"></param>
        /// <param name="changeHandler">(optional) A CollectionPropertyChangedEventHandler that will be fired on changes from value</param>
        /// <param name="registrationHandler">(optional) A CollectionPropertyItemRegistrationHandler that will be fired every time a new item is added to value</param>
        /// <param name="unregistrationHandler">(optional) A CollectionPropertyItemRegistrationHandler that will be fired every time an item is removed from value</param>
        /// <param name="broadcastEventsOnCollectionChange">Set to TRUE in order to fire an unregistration event for every item in the previous collection, and a registration event for every item in the new collection</param>
        /// <returns></returns>
        public static bool AssignCollectionPropertyValueWithEvents<TCollection>(ref TCollection field, TCollection value, CollectionPropertyChangedEventHandler changeHandler = null, CollectionPropertyItemRegistrationHandler registrationHandler = null, CollectionPropertyItemRegistrationHandler unregistrationHandler = null, bool broadcastEventsOnCollectionChange = false ) 
            where TCollection: CollectionPropertyValue
        {
            // STEP 1: Abort if nothing to do and RETURN "No Change"
                if (field == value) 
                    return false;

            // STEP 2: Unsubscribe from events
                DetachCollectionPropertyEvents(field, changeHandler, registrationHandler, unregistrationHandler, broadcastEventsOnCollectionChange);

            // STEP 3: Assign collection property value reference
                field = value;

            // STEP 4: Subscribe to events from new collection property value
                AttachCollectionPropertyEvents(field, changeHandler, registrationHandler, unregistrationHandler, broadcastEventsOnCollectionChange);

            // RETURN: TRUE to indicate value has changed
            return true;
        }

        public static bool AttachCollectionPropertyEvents<TCollection>(TCollection collection, CollectionPropertyChangedEventHandler changeHandler = null, CollectionPropertyItemRegistrationHandler registrationHandler = null, CollectionPropertyItemRegistrationHandler unregistrationHandler = null, bool broadcastEventsOnCollectionChange = false )
            where TCollection : CollectionPropertyValue
        {
            if (collection == null)
                return false;

            collection.AddRegistrationHandlers(
                registrationHandler,
                unregistrationHandler,
                broadcastRegisterEvent: broadcastEventsOnCollectionChange
            );

            if (changeHandler != null)
            {
                collection.CollectionPropertyChanged -= changeHandler;
                collection.CollectionPropertyChanged += changeHandler;
            }

            return true;
        }

        public static bool DetachCollectionPropertyEvents<TCollection>(TCollection collection, CollectionPropertyChangedEventHandler changeHandler = null, CollectionPropertyItemRegistrationHandler registrationHandler = null, CollectionPropertyItemRegistrationHandler unregistrationHandler = null, bool broadcastEventsOnCollectionChange = false)
            where TCollection : CollectionPropertyValue
        {
            if (collection == null)
                return false;

            collection.RemoveRegistrationHandlers(
                registrationHandler,
                unregistrationHandler,
                broadcastUnregisterEvent: broadcastEventsOnCollectionChange
            );

            if (changeHandler != null)
            {
                collection.CollectionPropertyChanged -= changeHandler;
            }

            return true;
        }



        #endregion // Static helper methods

    }
}
