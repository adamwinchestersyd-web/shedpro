using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using Resolv.CMF.Schema;
using System.Collections;
using Resolv.Extensions.System;

namespace Resolv.CMF.Entities
{
    public class AssociativeCollectionPropertyValue : CollectionPropertyValue, IEnumerable<KeyValuePair<string, object>>
    {
        Dictionary<string,object> _values = null;


        #region Constructors

        public AssociativeCollectionPropertyValue(EntitySelection entities, Property property)
            : base(entities, property)
        {
            _values = new Dictionary<string, object>();
        }

        public AssociativeCollectionPropertyValue(Entity entity, Property property)
            : base(entity, property)
        {
            _values = new Dictionary<string,object>();
        }

        #endregion // Constructors



        #region Public Properties

        public override IEnumerable<object> Values
        {
            get
            {
                foreach (KeyValuePair<string, object> item in _values)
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
                foreach (KeyValuePair<string, object> item in this._values)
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

        /// <summary>
        /// Sets the collection to contain exactly the specified items, removing items as necessary
        /// </summary>
        /// <typeparam name="TKey"></typeparam>
        /// <typeparam name="TValue"></typeparam>
        /// <param name="items"></param>
        /// <param name="args"></param>
        public void SynchronizeItems<TKey, TValue>(IDictionary<TKey, TValue> items, PropertySetArgs args = PropertySetArgs.SystemSpecifiedValue)
        {
            this.DoSynchronizeItems(items, removedItems: null, args: args);
        }

        /// <summary>
        /// Sets the collection to contain exactly the specified items, updating, adding 
        /// and removing existing items as necessary. This method returns a dictionary 
        /// containing any items that were removed (however, altered items are not 
        /// reported)
        /// </summary>
        /// <typeparam name="TKey"></typeparam>
        /// <typeparam name="TValue"></typeparam>
        /// <param name="items"></param>
        /// <param name="args"></param>
        /// <returns></returns>
        public Dictionary<string, object> SynchronizeItemsWithReport<TKey, TValue>(IDictionary<TKey, TValue> items, PropertySetArgs args = PropertySetArgs.SystemSpecifiedValue)
        {
            var result = new Dictionary<string, object>(this._values.Count);
            this.DoSynchronizeItems(items, removedItems: result, args: args);
            return result;
        }

        /// <summary>
        /// Sets the collection to contain exactly the specified items, removing items as necessary
        /// </summary>
        /// <typeparam name="TKey"></typeparam>
        /// <typeparam name="TValue"></typeparam>
        /// <param name="items"></param>
        /// <param name="removedItems"> </param>
        /// <returns></returns>
        private void DoSynchronizeItems<TKey, TValue>(IDictionary<TKey, TValue> items, Dictionary<string, object> removedItems = null, PropertySetArgs args = PropertySetArgs.SystemSpecifiedValue)
        {
            if (items == null)
                throw new ArgumentNullException("items", "AssociativeCollectionPropertyValue.SynchronizeItems requires a valid dictionary items argument");

            // STEP 1: Add or replace keys that exist in the collection already
                var stringKeys = new HashSet<string>();
                foreach (var item in items)
                {
                    string key = item.Key.ToString();

                    this.SetValue(key, item.Value);     // Will raise appropriate ValueChanged or ValueAdded event

                    stringKeys.Add(key);
                }

            // STEP 2: Remove items with no key in the new items collection
                // 2a) Identify items to remove
                HashSet<string> keysToRemove = null;
                foreach (var item in this._values)
                {
                    if (stringKeys.Contains(item.Key)) 
                        continue;

                    // FLAG key for removal. We cannot remove it here whilst enumerating the collection
                    if (keysToRemove == null)
                    {
                        keysToRemove = new HashSet<string>();
                    }
                    keysToRemove.Add(item.Key);
                }

                // 2b) Remove and record items
                if (keysToRemove != null)
                {
                    foreach (var key in keysToRemove)
                    {
                        object previousValue;
                        this.DeleteValue(key, args, out previousValue);

                        if (removedItems != null)
                        {
                            removedItems.Add(key, previousValue);
                        }
                    }                
                }

        }


        public Dictionary<string,object> ToDictionary()
        {
            return this.ToDictionary<string, object>();
        }

        public Dictionary<string, TValue> ToDictionary<TValue>()
        {
            return this.ToDictionary<string, TValue>();
        }

        public override bool TryGetValue(object key, out object value)
        {
            if (key == null)
                throw new ArgumentNullException("key");

            return TryGetValue(key.ToString(), out value);
        }

        public bool TryGetValue(string key, out object value)
        {
            if (key == null)
                throw new ArgumentNullException("key");

            if (_values.TryGetValue(key, out value))
            {
                this.FilterValue(key, ref value);
                return true;
            }

            return false;
        }

        public bool TryGetValueAs<T>(string key, out T value)
        {
            if (key == null)
                throw new ArgumentNullException("key");

            object wrkValue;
            if (_values.TryGetValue(key, out wrkValue))
            {
                this.FilterValue(key, ref wrkValue);
                if (!(wrkValue is T))
                {
                    throw new InvalidOperationException(String.Format("Item at location \"{0}\" in the collection is not of type {1}", key, typeof(T).Name));
                }

                value = (T) wrkValue;
                return true;
            }

            value = default(T);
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
            return SetValue(KeyToNativeKey(key), value, propertySetArgs, out previousValue);
        }

        public override OperationResult DeleteValue(object key, PropertySetArgs propertySetArgs, out object previousValue)
        {
            return this.DeleteValue(KeyToNativeKey(key), propertySetArgs, out previousValue);
        }


        public OperationResult MoveValue(string key, string newKey, PropertySetArgs propertySetArgs)
        {
            object value;

            // STEP 1: Validate arguments + get value associated with key
                // 1a) Current key argument 
                if (!this.TryGetValue(key, out value))
                    throw new ArgumentOutOfRangeException("key");

                // 1b) New key argument
                if (this.ContainsKey(newKey))
                    throw new ArgumentException(String.Format("Key \"{0}\" already exists in collection", newKey));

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
            throw new NotImplementedException();
        }


        private void FilterValue(string key, ref object value)
        {
            var property = this.Property;
            var valueType = (property != null) ? property.ValueType : null;
            if (valueType == null)
                return;

            valueType.OnGetValue(this.Entity, this.Property, key, ref value);
        }



        public object GetValue(string key)
        {
            object result = _values[key];
            this.FilterValue(key, ref result);
            return result;
        }


        public OperationResult SetValue(string key, object value, PropertySetArgs propertySetArgs, out object previousValue)
        {
            OperationResult result = OperationResult.UNINITIALIZED;

            // STEP 1: Check input
                if (String.IsNullOrEmpty(key))
                    throw new ArgumentNullException("key");

            // STEP 2: Perform assignment
                if (_values.TryGetValue(key, out previousValue)) 
                {
                    // OPTION 2a: Index is within current list. Replace current list item
                        result = OperationResult.Success;

                        if (previousValue != value)
                        {
                            _values[key] = value;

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

        public void AppendValue(string key, object value, PropertySetArgs propertySetArgs)
        {
            // STEP 1: Append value
                _values.Add(key, value);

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


        public OperationResult DeleteValue(string key, PropertySetArgs propertySetArgs = PropertySetArgs.UserSpecifiedValue)
        {
            object dummy;
            return this.DeleteValue(key, propertySetArgs, out dummy);
        }

        public OperationResult DeleteValue(string key, PropertySetArgs propertySetArgs, out object previousValue)
        {
            // STEP 1: Store a reference to the removed item
                if (!TryGetValue(key, out previousValue))
                {
                    previousValue = null;
                    return OperationResult.Failure | OperationResult.Cancelled;
                }

            // STEP 2: Remove item
                _values.Remove(key);

            // STEP 3: Raise an event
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

            // RETURN: SUCCESS
            return OperationResult.Success | OperationResult.DataChanged;
        }

        protected override CollectionPropertyValue ShallowCopyInitValue(EntitySelection targetEntities)
        {
            var result = new AssociativeCollectionPropertyValue(targetEntities, this.Property);
            result._values = new Dictionary<string, object>(this._values);

            return result;
        }

        #endregion // Public Methods



        #region CollectionPropertyValue Implementation

        protected override IEnumerator<KeyValuePair<object, object>> GetKeyValueEnumerator()
        {
            foreach (KeyValuePair<string, object> item in _values)
            {
                KeyValuePair<object, object> itemReturn = new KeyValuePair<object, object>(item.Key, item.Value);
                yield return itemReturn;
            }
        }

        public new IEnumerator<KeyValuePair<string, object>> GetEnumerator()
        {
            foreach (KeyValuePair<string, object> item in _values)
            {
                yield return item;
            }
        }

        #endregion // CollectionPropertyValue Implementation
    }
}
