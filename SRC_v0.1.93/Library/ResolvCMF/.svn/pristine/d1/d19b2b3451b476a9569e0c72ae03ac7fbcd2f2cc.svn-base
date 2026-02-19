using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using Resolv.CMF.Schema;
using System.Collections;
using Resolv.Extensions.System;

namespace Resolv.CMF.Entities
{
    // TODO: Refactor OrderedCollectionPropertyValue and OrderedChildEntityCollectionPropertyValue to use a common generic base class OrderedCollectionPropertyValueBase<TItem>

    public class OrderedCollectionPropertyValue : CollectionPropertyValue, IOrderedCollectionPropertyValue
    {
        List<object> _values = null;
        int _newIndexCounter = 0;

        #region Constructors

        public OrderedCollectionPropertyValue(EntitySelection entities, Property property)
            : base(entities, property)
        {
            _values = new List<object>();
        }

        public OrderedCollectionPropertyValue(Entity entity, Property property)
            : base(entity, property)
        {
            _values = new List<object>();
        }

        #endregion // Constructors
        
        
        
        
        /// <summary>
        /// Builds a filter expression for the specified property which will match a collection containing any of the specified values
        /// </summary>
        /// <typeparam name="TValue"></typeparam>
        /// <param name="property"></param>
        /// <param name="items"></param>
        /// <returns></returns>
        public static IEntityFilterExpression GetFilterExpressionContainingAnyOf<TValue>(Property property, IList<TValue> items)
        {
            if (items == null || items.Count == 0)
                return null;


            if (items.Count == 1)
            {
                return GetFilterConditionContainingItem(property, items[0]);
            }

            var result = new EntityFilterExpression(FilterConditionsCombinationOperator.Or);
            for (int i = 0; i < items.Count; i++)
            {
                result.Add(GetFilterConditionContainingItem(property, items[i]));
            }
            return result;
        }


        public static EntityPropertyValueFilterCondition GetFilterConditionContainingItem<TValue>(Property property, TValue item)
        {
            var propertyValue = new OrderedCollectionPropertyValue(new EntitySelection(property.Domain), property);
            propertyValue.AppendValue(item, PropertySetArgs.SystemSpecifiedValue);

            return new EntityPropertyValueFilterCondition(property, FilterTestType.Contains, propertyValue);
        }







        public override IEnumerable<object> Values
        {
            get 
            {
                foreach (object item in _values)
                {
                    yield return item;
                }
            }
        }

        
        public override bool TryGetValueAs<T>(int index, out T item)
        {
            // TODO: Refactor this code (and much of the rest of this class) into a common base class that can be shared between OrderedCollections and OrderedChildEntity properties
            if (index >= 0 && index < this.Count)
            {
                var wrkItem = this.GetValue(index);
                if (!(wrkItem is T))
                    throw new InvalidOperationException(String.Format("Item at index {0} is not an object of type {1}", index, typeof(T).Name));

                item = (T)wrkItem;

                return true;
            }

            // Not found
            item = default(T);
            return false;
        }

        public override object GetValue(object key)
        {
            return GetValue(KeyToNativeKey(key));
        }

        public override OperationResult SetValue(object key, object value, PropertySetArgs propertySetArgs, out object previousValue)
        {
            return SetValue(KeyToNativeKey(key), value, propertySetArgs, out previousValue);
        }

        public override OperationResult DeleteValue(object key, PropertySetArgs propertySetArgs, out object previousValue)
        {
            return this.DeleteValue(KeyToNativeKey(key), propertySetArgs, out previousValue);
        }


        public int IndexOf(object value)
        {
            return _values.IndexOf(value);
        }


        private int KeyToNativeKey(object key)
        {
            if (key == null)
                throw new ArgumentNullException("key");

            int index;
            if (key is int)
                index = (int)key;
            else if (!int.TryParse(key.ToString(), out index))
                throw new ArgumentException("Type Mismatch: Key must be an integer for Ordered Collections", "key");

            return index;
        }


        public override int Count
        {
            get { return _values.Count; }
        }

        public override object FirstKey
        {
            get { return _values.Count > 0 ? (object)this.FirstIndex : null; }
        }

        public int FirstIndex
        {
            get { return 0; }
        }

        public override object LastKey
        {
            get { return _values.Count > 0 ? (object)this.LastIndex : null; }
        }

        public int LastIndex
        {
            get { return _values.Count - 1; }
        }


        public override bool ContainsKey(object key)
        {
            return ContainsKey(KeyToNativeKey(key));
        }
        public bool ContainsKey(int index)
        {
            return (index >= 0) && (index < _values.Count);
        }


        public override bool TryGetValue(object key, out object value)
        {
            return TryGetValue(KeyToNativeKey(key), out value);
        }
        public bool TryGetValue(int index, out object value)
        {
            if (this.ContainsKey(index))
            {
                value = _values[index];
                FilterValue(index, ref value);
                return true;
            }

            // RETURN: FALSE (Value not found)
            value = null;
            return false;
        }





        public object this[int index]
        {
            get
            {
                return _values[index];
            }
            set
            {
                object prev;
                SetValue(index, value, 0, out prev);
            }
        }


        public override object RequestNewKey()
        {
            return RequestNewIndex();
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

        private void FilterValue(int index, ref object value)
        {
            var property = this.Property;
            var valueType = (property != null) ? property.ValueType : null;
            if (valueType == null)
                return;

            valueType.OnGetValue(this.Entity, this.Property, index, ref value);
        }


        public object GetValue(int index)
        {
            object result = _values[index];

            FilterValue(index, ref result);

            return result;
        }

        public override OperationResult MoveValue(object key, object newKey, PropertySetArgs propertySetArgs)
        {
            throw new NotImplementedException();
        }

        public OperationResult SetValue(int index, object value, PropertySetArgs propertySetArgs, out object previousValue)
        {
            OperationResult result = OperationResult.UNINITIALIZED;

            // STEP 1: Check input
                if (index < 0)
                    throw new IndexOutOfRangeException("Index must be greater than or equal to 0");

            // STEP 2: Perform assignment
                if (index < _values.Count)
                {
                    // OPTION 2a: Index is within current list. Replace current list item
                    result = OperationResult.Success;
                    previousValue = _values[index];

                    if (previousValue != value)
                    {
                        _values[index] = value;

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

        public void AppendValue(object value, PropertySetArgs propertySetArgs)
        {
            // STEP 1: Determine index where item will be appended
                int index = _values.Count;

            // STEP 2: Append value
                _values.Add(value);

            // STEP 3: Re-sync _newIndexCounter
                _newIndexCounter = Count;

            // STEP 4: Raise an event
                OnCollectionPropertyChanged(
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

        public void AppendValues<T>(IList<T> values, PropertySetArgs propertySetArgs)
        {
            foreach (var item in values)
            {
                this.AppendValue(item, propertySetArgs);
            }
        }



        public void InsertValue(int index, object value, PropertySetArgs propertySetArgs)
        {
            // STEP 1: Insert new item at specified position
                _values.Insert(index, value);

            // STEP 2: Re-sync _newIndexCounter
                _newIndexCounter = Count;

            // STEP 3: Raise an event
                OnCollectionPropertyChanged(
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


        public OperationResult DeleteValue(int index, PropertySetArgs propertySetArgs, out object previousValue)
        {
            // STEP 1: Store a reference to the removed item
                if (!TryGetValue(index, out previousValue))
                {
                    previousValue = null;
                    return OperationResult.Failure | OperationResult.Cancelled;
                }

            // STEP 2: Remove item
                _values.RemoveAt(index);

            // STEP 3: Re-sync _newIndexCounter
                _newIndexCounter = Count;

            // STEP 4: Raise an event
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

            // RETURN: SUCCESS!
            return OperationResult.Success | OperationResult.DataChanged;
        }


        public void SetValues(IEnumerable<object> values, PropertySetArgs args = PropertySetArgs.SystemSpecifiedValue) 
        {
            // STEP 1: ABORT if values is null
                if (values == null)
                {
                    _values = new List<object>();
                    return;
                }
                
            // STEP 2: Replace collection values
                _values = new List<object>(values);
            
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
                            args
                        )
                    );
                }
        }

        public void SetValues(IEnumerable<string> values, PropertySetArgs args = PropertySetArgs.SystemSpecifiedValue)
        {
            // STEP 1: Replace collection values
                _values = new List<object>();

            // TODO: Place some sort of check that bound property is a string type, or 
            //       that each value can be converted to the collection's value type 
            //       (e.g. int).

            // STEP 2: ABORT if values is null
                if (values == null)
                    return;

            // STEP 3: RAISE change events
                foreach (string value in values)
                {
                    // TODO: This is not property "observablecollection-style" behaviour. We have 
                    //       completely ignored the fact that there may have been existing items and 
                    //       that some (or all) of the ItemAdded events might actually be 
                    //       ItemUpdated events.
                    AppendValue(value, args);
                }
        }

        protected override CollectionPropertyValue ShallowCopyInitValue(EntitySelection targetEntities)
        {
            var result = new OrderedCollectionPropertyValue(targetEntities, this.Property);
            result._values = new List<object>(this._values);
            result._newIndexCounter = this._newIndexCounter;

            return result;
        }


        /*
        #region IEnumerable<object> Members



        #endregion

        #region IEnumerable Members

        IEnumerator IEnumerable.GetEnumerator()
        {
            return _values.GetEnumerator();
        }


        #endregion
         * 
         *          * */

        //IEnumerator<object> IEnumerable<object>.GetEnumerator()
        //{
        //    return _values.GetEnumerator();
        //}


        //public override IEnumerator GetEnumerator()
        //{
        //    return _values.GetEnumerator();
        //}

        protected override IEnumerator<KeyValuePair<object, object>> GetKeyValueEnumerator()
        {
            for (int i = 0; i < _values.Count; i++)
            {
                yield return new KeyValuePair<object, object>(i, _values[i]);
            }
        }
    }
}
