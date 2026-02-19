using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Resolv.CMF.Storage
{
    public class StorageTableInfo
    {
        private List<string> _fieldNames;
        private List<StorageIndexInfo> _indexes;

        private Dictionary<string, StorageFieldInfo> _fields;
        private StorageFieldInfo[] _fieldsOrdered;



        #region Constructors

        public StorageTableInfo(string name)
        {
            this.Name = name;

            ClearFields();      // Initialise fields collection
            ClearIndexes();     // Initialise indexes collection
        }

        public StorageTableInfo(string name, IEnumerable<StorageFieldInfo> fields) 
            : this(name)
        {
            this.SetFields(fields);
        }

        #endregion // Constructors



        #region Public Properties

        public string Name
        {
            get;
            set;
        }

        #endregion // Public Properties



        #region Fields Collection

        public void ClearFields() {
            this._fieldNames = new List<string>();
            this._fields = new Dictionary<string, StorageFieldInfo>();
            this._fieldsOrdered = null;
        }

        public void SetFields(IEnumerable<StorageFieldInfo> fields)
        {
            ClearFields();

            if (fields != null)
            {
                foreach (StorageFieldInfo field in fields)
                {
                    this.AddField(field);
                }
            }
        }

        public StorageFieldInfo GetField(string name)
        {
            return _fields[name];
        }

        public bool TryGetField(string name, out StorageFieldInfo field)
        {
            return this._fields.TryGetValue(name, out field);
        }

        public bool FieldIsDefined(string name)
        {
            return this._fields.ContainsKey(name);
        }


        // TODO: Change this to an IEnumerable
        public IList<StorageFieldInfo> Fields
        {
            get 
            {
                if (_fieldsOrdered == null)
                {
                    _fieldsOrdered = new StorageFieldInfo[_fieldNames.Count];

                    int idx = 0;
                    foreach (string key in _fieldNames)
                    {
                        _fieldsOrdered[idx] = _fields[key];
                        idx++;
                    }
                }

                return _fieldsOrdered.ToArray();
            }
        }


        public void AddField(StorageFieldInfo field)
        {
            this._fields.Add(field.Name, field);
            this._fieldNames.Add(field.Name);

            this._fieldsOrdered = null;     // Flush cached ordered collection of fields

            field.Table = this;
        }

        public StorageFieldInfo RemoveField(string name)
        {
            StorageFieldInfo removedItem = null;

            if (this._fields.TryGetValue(name, out removedItem))
            {
                this._fields.Remove(name);
                this._fieldNames.Remove(name);

                this._fieldsOrdered = null;     // Flush cached ordered collection of fields

                if (removedItem.Table == this)
                    removedItem.Table = null;
            }

            return removedItem;
        }

        #endregion // Fields Collection



        #region Indexes Collection

        public void ClearIndexes()
        {
            this._indexes = new List<StorageIndexInfo>();
        }


        public IEnumerable<StorageIndexInfo> Indexes
        {
            get { return this._indexes; }
        }

        public int IndexesCount
        {
            get { return this._indexes.Count; }
        }

        public void AddIndex(StorageIndexInfo index)
        {
            if (index == null)
                throw new ArgumentNullException("index");

            if (index.Table != this)
                throw new ArgumentException("Index must belong to this table", "index");

            // TODO: Put some form of check in place to ensure indexes aren't duplicated
            this._indexes.Add(index);
        }

        public void AddIndex(IEnumerable<StorageIndexFieldInfo> fields, bool isUnique = false, bool isClustered = false)
        {
            AddIndex(new StorageIndexInfo(this, fields, isUnique, isClustered));
        }


        #endregion // Indexes Collection



        #region Public Methods

        public OperationResult Create(StorageDevice device)
        {
            return device.DoDbTableCreate(this.Name, this.Fields);
        }

        #endregion // Public Methods

    }
}
