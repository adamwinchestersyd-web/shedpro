using System;
using System.Collections;
using System.Collections.Generic;

namespace Resolv.CMF.Schema.ValueTypes
{
    public class PropertyValueTypeCollection : IDictionary<int, ValueType>
    {
        private Dictionary<int, ValueType> _items;
        private CMFSystem _system;

        #region Constructors

        internal PropertyValueTypeCollection(CMFSystem system)
            : base()
        {
            _system = system;
            _items = new Dictionary<int, ValueType>();
        }

        #endregion  // Constructors



        #region Public Properties

        public CMFSystem System
        {
            get { return _system; }
        }

        #endregion // Public Properties



        #region Public Methods

        public void Add(ValueType item)
        {
            if (item == null)
                throw new ArgumentNullException("item");

            this.Add(item.Id, item);
        }


        #endregion Public Methods


        #region IDictionary<string,PropertyValueType> Members

        public void Add(int key, ValueType value)
        {
            _items.Add(key, value);
        }

        public bool ContainsKey(int key)
        {
            return _items.ContainsKey(key);
        }

        public ICollection<int> Keys
        {
            get { return _items.Keys; }
        }

        public bool Remove(int key)
        {
            return _items.Remove(key);
        }

        public bool TryGetValue(int key, out ValueType value)
        {
            return _items.TryGetValue(key, out value);
        }

        public ICollection<ValueType> Values
        {
            get { return _items.Values; }
        }

        public ValueType this[int key]
        {
            get { return _items[key]; }
            set { _items[key] = value; }
        }


        #endregion



        #region ICollection<KeyValuePair<string,PropertyValueType>> Members

        public void Add(KeyValuePair<int, ValueType> item)
        {
            ((ICollection<KeyValuePair<int, ValueType>>)_items).Add(item);
        }

        public void Clear()
        {
            ((ICollection<KeyValuePair<int, ValueType>>)_items).Clear();
        }

        public bool Contains(KeyValuePair<int, ValueType> item)
        {
            return _items.ContainsKey(item.Key);
        }

        public void CopyTo(KeyValuePair<int, ValueType>[] array, int arrayIndex)
        {
            ((ICollection<KeyValuePair<int, ValueType>>)_items).CopyTo(array, arrayIndex);
        }

        public int Count
        {
            get { return ((ICollection<KeyValuePair<int, ValueType>>)_items).Count; }
        }

        public bool IsReadOnly
        {
            get { return ((ICollection<KeyValuePair<int, ValueType>>)_items).IsReadOnly; }
        }

        public bool Remove(KeyValuePair<int, ValueType> item)
        {
            return ((ICollection<KeyValuePair<int, ValueType>>)_items).Remove(item);
        }

        #endregion



        #region IEnumerable<KeyValuePair<int,PropertyValueType>> Members

        public IEnumerator<KeyValuePair<int, ValueType>> GetEnumerator()
        {
            return ((IEnumerable<KeyValuePair<int, ValueType>>)_items).GetEnumerator();
        }

        #endregion



        #region IEnumerable Members

        IEnumerator IEnumerable.GetEnumerator()
        {
            return _items.GetEnumerator();
        }

        #endregion


    }
}
