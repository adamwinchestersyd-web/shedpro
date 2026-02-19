using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;

namespace Resolv.CMF.Schema
{
    public class CMFTypeCollection : IDictionary<string, CMFType>
    {
        private Dictionary<string, CMFType> _items;
        private CMFSystem _system;

        #region Constructors

        internal CMFTypeCollection(CMFSystem system)
            : base()
        {
            _system = system;
            _items = new Dictionary<string, CMFType>();
        }

        #endregion  // Constructors



        #region Public Properties

        public CMFSystem System
        {
            get { return _system; }
        }

        #endregion // Public Properties


        #region Public Methods

        public void Add(CMFType item)
        {
            if (item == null)
                throw new ArgumentNullException("item");

            this.Add(item.Key, item);
        }


        #endregion Public Methods



        #region IDictionary<string,CMFType> Members

        public void Add(string key, CMFType value)
        {
            if (value == null)
                throw new ArgumentNullException("value");

            _items.Add(key, value);
        }

        public bool ContainsKey(string key)
        {
            if (_items.ContainsKey(key))
            {
                return true;
            }
            else
            {
                // Attempt to "lazy-load" the specified type
                CMFType item = InstantiateItem(key);
                this.Add(item);

                return true;
            }
        }



        private CMFType InstantiateItem(string key)
        {
            // STEP 1: Parse Key
                Type clrType = CMFType.ParseKey(key);
                    
            // STEP 2: Get a reference to the single parameter constructor exposed by the 
            //         CLR type matching the CMF type key
                // 2a) Ensure class is not abstract
                if (clrType.IsAbstract)
                    throw new InvalidOperationException(String.Format("Cannot create instance of abstract CMFType {0}", clrType.Name));

                // 2b) Attempt to get a reference to the single-parameter constructor
                CMFType result = null;
                ConstructorInfo clrConstruct = clrType.GetConstructor(new Type[] { typeof(CMFSystem) });
                if (clrConstruct == null)
                    throw new InvalidOperationException(String.Format("Unable to instantiate CMFType {0} using single parameter constructor", clrType.Name));

            // STEP 3: Attempt to create an instance of the CMFType via reflection
                result = clrConstruct.Invoke(new object[] { this.System }) as CMFType;
                if (result == null)
                    throw new InvalidOperationException(String.Format("Attempt to instantiate CMFType {0} using single parameter constructor failed", clrType.Name));    

            // RETURN: An instance of the specified CMF Type
            return result;
        }




        public ICollection<string> Keys
        {
            get { return _items.Keys; }
        }

        public ICollection<CMFType> Values
        {
            get { return _items.Values; }
        }



        public bool Remove(string key)
        {
            return _items.Remove(key);
        }


        public bool TryGetValue(Type type, out CMFType value)
        {
            string key = CMFType.GetKey(type);      // will throw ArgumentNullException

            return TryGetValue(key, out value);
        }


        public bool TryGetValue(string key, out CMFType value)
        {
            if (this.ContainsKey(key))          // This will "lazy-load" items that are not in the collection already
            {
                value = this[key];
                return true;
            } 
            else
            {
                value = null;
                return false;
            }
        }

        public CMFType this[string key]
        {
            get
            {
                if (this.ContainsKey(key))      // This will "lazy-load" items that are not in the collection already   
                    return _items[key];
                else
                {
                    throw new KeyNotFoundException(String.Format("CMF Type {0} was not found, and could not be instantiated", key));
                }
            }
            set { _items[key] = value; }
        }

        public CMFType this[System.Type type]
        {
            get { return this[CMFType.GetKey(type)]; }
            set { this[CMFType.GetKey(type)] = value; }
        }


        #endregion



        #region ICollection<KeyValuePair<string,CMFType>> Members

        public void Add(KeyValuePair<string, CMFType> item)
        {
            /*
             * string key = item.Value.Key;

            if (item.Key != key)
                item = new KeyValuePair<string, CMFType>(key, item.Value);
             */

            ((ICollection<KeyValuePair<string, CMFType>>)_items).Add(item);
        }

        public void Clear()
        {
            ((ICollection<KeyValuePair<string, CMFType>>)_items).Clear();
        }

        public bool Contains(KeyValuePair<string, CMFType> item)
        {
            return _items.ContainsKey(item.Key);
        }

        public void CopyTo(KeyValuePair<string, CMFType>[] array, int arrayIndex)
        {
            ((ICollection<KeyValuePair<string, CMFType>>)_items).CopyTo(array, arrayIndex);
        }

        public int Count
        {
            get { return ((ICollection<KeyValuePair<string, CMFType>>)_items).Count; }
        }

        public bool IsReadOnly
        {
            get { return ((ICollection<KeyValuePair<string, CMFType>>)_items).IsReadOnly; }
        }

        public bool Remove(KeyValuePair<string, CMFType> item)
        {
            return ((ICollection<KeyValuePair<string, CMFType>>)_items).Remove(item);
        }

        #endregion



        #region IEnumerable<KeyValuePair<string,CMFType>> Members

        public IEnumerator<KeyValuePair<string, CMFType>> GetEnumerator()
        {
            return ((IEnumerable<KeyValuePair<string, CMFType>>)_items).GetEnumerator();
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
