using System;
using System.Collections;
using System.Collections.Generic;

namespace Resolv.CMF.Schema
{
    public class PropertyTypeCollection : IDictionary<int, PropertyType>
    {
        private Dictionary<int, PropertyType> _items;
        private CMFSystem _system;

        #region Constructors

        internal PropertyTypeCollection(CMFSystem system)
            : base()
        {
            _system = system;
            _items = new Dictionary<int, PropertyType>();
        }

        #endregion  // Constructors



        #region Public Properties

        public CMFSystem System
        {
            get { return _system; }
        }

        #endregion // Public Properties



        #region Public Methods

        public void Add(PropertyType item)
        {
            if (item == null)
                throw new ArgumentNullException("item");

            this.Add(item.Id, item);
        }


        #endregion Public Methods



        #region IDictionary<string,PropertyType> Members

        public void Add(int key, PropertyType value)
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

        public bool TryGetValue(int key, out PropertyType value)
        {
            return _items.TryGetValue(key, out value);
        }

        public ICollection<PropertyType> Values
        {
            get { return _items.Values; }
        }

        public PropertyType this[int key]
        {
            get { return _items[key]; }
            set { _items[key] = value; }
        }


        #endregion



        #region ICollection<KeyValuePair<string,PropertyType>> Members

        public void Add(KeyValuePair<int, PropertyType> item)
        {
            ((ICollection<KeyValuePair<int, PropertyType>>)_items).Add(item);
        }

        public void Clear()
        {
            ((ICollection<KeyValuePair<int, PropertyType>>)_items).Clear();
        }

        public bool Contains(KeyValuePair<int, PropertyType> item)
        {
            return _items.ContainsKey(item.Key);
        }

        public void CopyTo(KeyValuePair<int, PropertyType>[] array, int arrayIndex)
        {
            ((ICollection<KeyValuePair<int, PropertyType>>)_items).CopyTo(array, arrayIndex);
        }

        public int Count
        {
            get { return ((ICollection<KeyValuePair<int, PropertyType>>)_items).Count; }
        }

        public bool IsReadOnly
        {
            get { return ((ICollection<KeyValuePair<int, PropertyType>>)_items).IsReadOnly; }
        }

        public bool Remove(KeyValuePair<int, PropertyType> item)
        {
            return ((ICollection<KeyValuePair<int, PropertyType>>)_items).Remove(item);
        }

        #endregion



        #region IEnumerable<KeyValuePair<int,PropertyType>> Members

        public IEnumerator<KeyValuePair<int, PropertyType>> GetEnumerator()
        {
            return ((IEnumerable<KeyValuePair<int, PropertyType>>)_items).GetEnumerator();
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
