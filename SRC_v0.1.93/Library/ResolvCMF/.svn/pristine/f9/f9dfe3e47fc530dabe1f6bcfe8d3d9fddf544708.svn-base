using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using Resolv.CMF.Schema;
using System.Collections;
using Resolv.Extensions.System;

namespace Resolv.CMF.Entities
{
    public class AssociativeChildEntityPropertyValue : CollectionPropertyValue, IEnumerable<KeyValuePair<string, Entity>>
    {
        // TODO: Refactor this and AssociativeCollectionPropertyValue to use a common (generic) base (i.e. AssociativeChildEntityPropertyValueBase<TValue>)

        Dictionary<string,Entity> _values = null;
        bool _isPropertySettingsInSync = false;
        string _parentPropertyName = null;

        #region Constructors

        public AssociativeChildEntityPropertyValue(EntitySelection entities, Property property)
            : base(entities, property)
        {
            _values = new Dictionary<string, Entity>();
        }


        public AssociativeChildEntityPropertyValue(Entity entity, Property property)
            : base(entity, property)
        {
            _values = new Dictionary<string, Entity>();
        }

        #endregion // Constructors



        #region Public Properties

        public override IEnumerable<object> Values
        {
            get
            {
                foreach (KeyValuePair<string, Entity> item in _values)
                {
                    yield return item.Value;
                }
            }
        }

        public IEnumerable<Entity> ValuesEntities
        {
            get
            {
                foreach (KeyValuePair<string, Entity> item in _values)
                {
                    yield return item.Value;
                }
            }
        }

        public IList<string> KeysNative
        {
            get
            {
                string[] names = new string[this._values.Count];
                int i = 0;
                foreach (KeyValuePair<string, Entity> item in this._values)
                {
                    names[i] = item.Key;
                    i++;
                }

                return names;
            }
        }


        public override int Count
        {
            get { return _values.Count; }
        }


        public override object FirstKey
        {
            get
            {
                if (_values.Count == 0)
                    return null;

                return _values.Keys.ToArray<string>()[0];
            }
        }


        public override object LastKey
        {
            get
            {
                if (_values.Count == 0)
                    return null;

                var keys = _values.Keys.ToArray<string>();
                return keys[keys.Length - 1];
            }
        }


        public object this[string key]
        {
            get
            {
                return _values[key];
            }
            set
            {
                object prev;
                SetValue(key, value, 0, out prev);
            }
        }

        #endregion Public Properties



        #region Public Methods

        public override bool TryGetValue(object key, out object value)
        {
            if (key == null)
                throw new ArgumentNullException("key");

            Entity entityVal = null;
            bool result = TryGetValue(key.ToString(), out entityVal);
            value = entityVal;

            return result;
        }

        public bool TryGetValue(string key, out Entity value)
        {
            if (key == null)
                throw new ArgumentNullException("key");

            if (_values.TryGetValue(key, out value))
            {
                FilterValue(key, ref value);
                return true;
            }

            return false;
        }

        public override bool ContainsKey(object key)
        {
            if (key == null)
                throw new ArgumentNullException("key");

            return ContainsKey(key.ToString());
        }

        public bool ContainsKey(string key)
        {
            return _values.ContainsKey(key);
        }



        public override object GetValue(object key)
        {
            return GetValue(KeyToNativeKey(key));
        }


        public override OperationResult MoveValue(object key, object newKey, PropertySetArgs propertySetArgs)
        {
            return this.MoveValue(KeyToNativeKey(key), KeyToNativeKey(newKey), propertySetArgs);
        }

        public override OperationResult SetValue(object key, object value, PropertySetArgs propertySetArgs, out object previousValue)
        {
            Entity previousValueNative;

            var result = SetValue(KeyToNativeKey(key), value as Entity, propertySetArgs, out previousValueNative);
            
            previousValue = previousValueNative;
            return result;
        }

        public override OperationResult DeleteValue(object key, PropertySetArgs propertySetArgs, out object previousValue)
        {
            Entity previousValueNative;

            var result = this.DeleteValue(KeyToNativeKey(key), propertySetArgs, out previousValueNative);

            previousValue = previousValueNative;
            return result;
        }


        private string KeyToNativeKey(object key)
        {
            if (key == null)
                throw new ArgumentNullException("key");

            return key.ToString();
        }


        public override object RequestNewKey()
        {
            return RequestNewKeyNative();
        }

        /// <summary>
        /// This will return an incrementing counter everytime it's called.
        /// </summary>
        public string RequestNewKeyNative()
        {
            // TODO: Create an algorythm for generating new keys
            return Guid.NewGuid().ToString();
            //throw new NotImplementedException();
        }


        private void FilterValue(string key, ref Entity value)
        {
            var property = this.Property;
            var valueType = (property != null) ? property.ValueType : null;
            if (valueType == null) 
                return;

            object resultObject = value;
            valueType.OnGetValue(this.Entity, this.Property, key, ref resultObject);
            value = Converters.CastTo<Entity>(resultObject, ensureNonNull: false);
        }

        public Entity GetValue(string key)
        {
            var result = _values[key];
            this.FilterValue(key, ref result);
            return result;
        }

        protected bool _isItemBackpointerRequired()
        {
            // STEP 1: Ensure property settings are "cached" here in local object
            if (!_isPropertySettingsInSync)
                _getPropertySettings();

            // STEP 2: Check to see if either of the backpointer linked properties 
            //         are set and return TRUE if at least one is
            return (String.IsNullOrEmpty(_parentPropertyName)) ? false : true;
        }

        protected void _getPropertySettings()
        {
            _parentPropertyName = Property.CollectionParentLinkedPropertyName;
            _isPropertySettingsInSync = true;
        }

        public OperationResult SetValue(string key, Entity value, PropertySetArgs propertySetArgs, out Entity previousValue)
        {
            OperationResult result;

            // STEP 1: Check input
                if (String.IsNullOrEmpty(key))
                    throw new ArgumentNullException("key");

            // STEP 2: Perform assignment
                if (_values.TryGetValue(key, out previousValue)) 
                {
                    // OPTION 2a: Key is within current list. Replace current key item
                        result = OperationResult.Success;

                        if (previousValue != value)
                        {
                            _values[key] = value;

                            _unsubscribeToEvents(previousValue, key);
                            _removeParentBackpointer(previousValue, propertySetArgs);

                            _setItemBackpointers(value, propertySetArgs);
                            _subscribeToEvents(value, key);

                            // Raise an event
                            OnCollectionPropertyChanged(
                                new CollectionPropertyChangedArgs(
                                    Entity,
                                    Property,
                                    key,
                                    key,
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
                else
                {
                    // OPTION 2b: Item is a "new" item
                        AppendValue(key, value, propertySetArgs);

                        previousValue = null;
                        result = OperationResult.Success | OperationResult.DataChanged;
                }

            // RETURN: Success + Flags
            return result;
        }

        public void AppendValue(string key, Entity value, PropertySetArgs propertySetArgs)
        {
            // STEP 1: Append value
                _values.Add(key, value);
                _setItemBackpointers(value, propertySetArgs);

            // STEP 2: Subscrive to events
                _subscribeToEvents(value, key);

            // STEP 2: Raise an event
                OnCollectionPropertyChanged(
                    new CollectionPropertyChangedArgs(
                        Entity,
                        Property,
                        null,
                        key,
                        null,
                        value,
                        EntityPropertyChangeType.ItemAdded,
                        propertySetArgs
                    )
                );
        }



        /// <summary>
        /// Searches the collection for the specified entity and returns 
        /// the key of the first instance found
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public string KeyOf(Entity value)
        {
            string key = null;
            foreach (var item in this._values)
            {
                if (item.Value != value)
                    continue;

                key = item.Key;
                break;
            }

            return key;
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
            string key = this.KeyOf(value);

            if (key == null)
                return OperationResult.Failure | OperationResult.Cancelled;

            return RemoveValue(key, propertySetArgs);
        }

        public OperationResult RemoveValue(string key, PropertySetArgs propertySetArgs)
        {
            Entity dummy;
            return RemoveValue(key, propertySetArgs, true, out dummy);
        }

        public OperationResult RemoveValue(string key, PropertySetArgs propertySetArgs, bool removeParentBackPointer)
        {
            Entity dummy;
            return RemoveValue(key, propertySetArgs, removeParentBackPointer, out dummy);
        }

        public OperationResult RemoveValue(string key, PropertySetArgs propertySetArgs, out Entity previousValue)
        {
            return RemoveValue(key, propertySetArgs, true, out previousValue);
        }

        public OperationResult RemoveValue(string key, PropertySetArgs propertySetArgs, bool removeParentBackPointer, out Entity previousValue)
        {
            return RemoveValue(key, propertySetArgs, removeParentBackPointer, false, out previousValue);
        }



        /// <summary>
        /// Deletes the child value (flagging the entity itself for deletion)
        /// </summary>
        /// <param name="value"></param>
        /// <param name="propertySetArgs"></param>
        /// <returns></returns>
        public OperationResult DeleteValue(Entity value, PropertySetArgs propertySetArgs)
        {
            string key = this.KeyOf(value);

            if (key == null)
                return OperationResult.Failure | OperationResult.Cancelled;

            return DeleteValue(key, propertySetArgs);
        }

        public OperationResult DeleteValue(string key, PropertySetArgs propertySetArgs)
        {
            Entity dummy;
            return DeleteValue(key, propertySetArgs, true, out dummy);
        }

        public OperationResult DeleteValue(string key, PropertySetArgs propertySetArgs, bool removeParentBackPointer)
        {
            Entity dummy;
            return DeleteValue(key, propertySetArgs, removeParentBackPointer, out dummy);
        }

        public OperationResult DeleteValue(string key, PropertySetArgs propertySetArgs, out Entity previousValue)
        {
            return DeleteValue(key, propertySetArgs, true, out previousValue);
        }

        public OperationResult DeleteValue(string key, PropertySetArgs propertySetArgs, bool removeParentBackPointer, out Entity previousValue)
        {
            return RemoveValue(key, propertySetArgs, removeParentBackPointer, true, out previousValue);
        }




        private OperationResult RemoveValue(string key, PropertySetArgs propertySetArgs, bool removeParentBackPointer, bool deleteValue, out Entity previousValue)
        {
            // STEP 1: Store a reference to the removed item
                if (!this.TryGetValue(key, out previousValue))
                {
                    previousValue = null;
                    return OperationResult.Failure | OperationResult.Cancelled;
                }

            // STEP 2: Remove item
                // 2a) Un-set backpointer
                if (removeParentBackPointer)
                {
                    _removeParentBackpointer(previousValue, propertySetArgs);
                }

                // 2b) Unsubscribe from events
                _unsubscribeToEvents(previousValue, key);

                // 2c) Remove item from collection
                _values.Remove(key);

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
                        key,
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



        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <param name="newKey"></param>
        /// <param name="propertySetArgs"></param>
        /// <returns></returns>
        public OperationResult MoveValue(string key, string newKey, PropertySetArgs propertySetArgs)
        {
            Entity value;

            // STEP 1: Validate arguments + get value associated with key
                // 1a) Current key argument 
            if (!this.TryGetValue(key, out value))
                return OperationResult.Failure | OperationResult.Cancelled;
                    //throw new ArgumentOutOfRangeException("key");

                // 1b) New key argument
                if (this.ContainsKey(newKey))
                    return OperationResult.Failure | OperationResult.Cancelled;
                    //throw new ArgumentException(String.Format("Key \"{0}\" already exists in collection", newKey));

            // STEP 2: Remove previous item from internal dictionary
                this._values.Remove(key);

            // STEP 3: Add existing value with new key to internal dictionary
                this._values.Add(newKey, value);

            // STEP 4: RAISE an item key change event
                this.OnCollectionPropertyChanged(
                    new CollectionPropertyChangedArgs(
                        this.Entity, 
                        this.Property, 
                        key, 
                        newKey, 
                        value, 
                        value, 
                        EntityPropertyChangeType.ItemKeyChanged, 
                        propertySetArgs
                    )
                );

            // RETURN: SUCCESS
            return OperationResult.Success | OperationResult.DataChanged;
        }


        protected void _setItemBackpointers(Entity value, PropertySetArgs propertySetArgs)
        {
            // STEP 1: Check whether we have anything to do
            if (!_isItemBackpointerRequired())
                return;

            // STEP 2: Ensure that the property assignments are flagged as a system specified value
            PropertySetArgs args = (propertySetArgs | PropertySetArgs.SystemSpecifiedValue) & (~PropertySetArgs.UserSpecifiedValue);

            // STEP 3: Set Parent Backpointer (if configured)
            if (!String.IsNullOrEmpty(_parentPropertyName) && (value != null))
            {
                // Perform assignment
                value.SetSimplePropertyValue(_parentPropertyName, this.Entity, PropertySetArgs.SystemSpecifiedValue | PropertySetArgs.BypassValidation);
            }
        }

        protected void _removeParentBackpointer(Entity value, PropertySetArgs propertySetArgs)
        {
            string parentPropertyName = Property.CollectionParentLinkedPropertyName;

            // Ensure that the property assignments are flagged as a system specified value
            PropertySetArgs args = (propertySetArgs | PropertySetArgs.SystemSpecifiedValue) & (~PropertySetArgs.UserSpecifiedValue);

            // Remove Parent Backpointer (if configured)
            if (!string.IsNullOrEmpty(parentPropertyName) && (value != null))
            {
                Entity dummyVal = null;
                value.SetSimplePropertyValue(parentPropertyName, dummyVal, PropertySetArgs.SystemSpecifiedValue | PropertySetArgs.BypassValidation);
            }
        }


        protected void _subscribeToEvents(Entity value, string key)
        {
            if (value != null)
            {
                value.Deleted += new CMFObjectEventHandler(OnItemDeleted);
            }
        }

        protected void _unsubscribeToEvents(Entity value, string key)
        {
            if (value != null)
            {
                value.Deleted -= new CMFObjectEventHandler(OnItemDeleted);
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
            _unsubscribeToEvents(senderEntity, null);
        }



        protected override CollectionPropertyValue ShallowCopyInitValue(EntitySelection targetEntities)
        {
            var result = new AssociativeChildEntityPropertyValue(targetEntities, this.Property);
            result._values = new Dictionary<string, Entity>(this._values);

            return result;
        }



        #endregion // Public Methods


        

        protected override IEnumerator<KeyValuePair<object, object>> GetKeyValueEnumerator()
        {
            foreach (var item in _values)
            {
                KeyValuePair<object, object> itemReturn = new KeyValuePair<object, object>(item.Key, item.Value);
                yield return itemReturn;
            }
        }

        public new IEnumerator<KeyValuePair<string, Entity>> GetEnumerator()
        {
            foreach (var item in _values)
            {
                yield return item;
            }
        }
    }
}
