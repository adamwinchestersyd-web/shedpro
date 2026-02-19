using System;
using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Resolv.CMF.Schema;

namespace Resolv.CMF.Storage
{
    public class SchemaStorageInfo
    {
        private Dictionary<string, StorageTableInfo> _tablesByName;
        private StorageTableInfo _masterTable;


        public SchemaStorageInfo(Schema.Schema schema)
        {
            this._tablesByName = new Dictionary<string, StorageTableInfo>();

            this.PropertiesStorageInfo = new PropertyStorageInfoCollection(this, schema);
            this.ValuesStorageInfo = new PropertyStorageInfoCollection(this, schema);
        }
        




        #region Public Properties

        public StorageTableInfo MasterTable
        {
            get { return _masterTable; } 
            set
            {
                // STEP 1: Ensure that specified master table is in the (complete) "tables" collection
                    if (_masterTable != value)
                    {
                        _tablesByName[value.Name] = value;
                    }

                // STEP 2: Keep a reference to the table designated as "master"
                _masterTable = value;
            }
        }

        public PropertyStorageInfoCollection PropertiesStorageInfo { get; private set; }
        public PropertyStorageInfoCollection ValuesStorageInfo { get; private set; }

        #endregion // Public Properties




        #region Public Methods

        public IEnumerable<StorageTableInfo> Tables
        {
            get { return _tablesByName.Values; }
        }

        public void AddTable(StorageTableInfo table)
        {
            _tablesByName.Add(table.Name, table);
        }

        public void RemoveTable(StorageFieldInfo table)
        {
            _tablesByName.Remove(table.Name);
        }

        public StorageTableInfo GetTableByName(string name)
        {
            return _tablesByName[name];
        }

        public bool TryGetTableByName(string name, out StorageTableInfo table)
        {
            return _tablesByName.TryGetValue(name, out table);
        }






        protected void MergePropertyStorageInfo(PropertyStorageInfo info)
        {
            // STEP 1: Get reference to master table
                StorageTableInfo masterTable;
                //if ((this.MasterTable != null) && (String.Compare(info.MasterTableName, this.MasterTable.Name, true) == 0))
                //{
                //    masterTable = this.MasterTable;
                //}
                //else 
                if (!this.TryGetTableByName(info.MasterTableName, out masterTable))
                {
                    // The master table could not be found. If there are master table fields, then we have a problem!
                    foreach (StorageFieldInfo field in info.MasterTableFields)
                    {
                        // ERROR: There is at least one master table field described, but no matching master table defined
                        throw new Exception("Error while compiling Schema Storage Structure. Merged PropertyStorageInfo references an unknown master table");
                    }
                }
                // else (PropertyStorageInfo's master table was found in our child tables collection - proceed)

            // STEP 2: Append master table fields
                foreach (StorageFieldInfo field in info.MasterTableFields)
                {
                    masterTable.AddField(field);
                }

            // STEP 3: Append child tables
                foreach (StorageTableInfo table in info.ChildTables)
                {
                    AddTable(table);
                }

            // TODO: Include indexes
        }

        #endregion // Public Methods



        public class PropertyStorageInfoCollection : IEnumerable<PropertyStorageInfo>
        {

            private Dictionary<Guid, PropertyStorageInfo> _items;

            internal PropertyStorageInfoCollection(SchemaStorageInfo parent, Schema.Schema schema)
            {
                this.Parent = parent;
                this._items = new Dictionary<Guid, PropertyStorageInfo>(schema.Properties.Count);
            }


            public SchemaStorageInfo Parent
            {
                get; 
                protected set; 
            }


            public void Add(PropertyStorageInfo item)
            {
                if (item == null)
                    throw new ArgumentNullException("item");

                if (item.Property == null)
                    throw new ArgumentException("Property Storage Info not correctly initialised with a valid Property reference", "item");

                _items.Add(item.Property.Id, item);

                this.Parent.MergePropertyStorageInfo(item);
            }

            public PropertyStorageInfo this[Guid propertyId]
            {
                get { return _items[propertyId]; }
                set { _items[propertyId] = value; }
            }


            public PropertyStorageInfo GetItem(Guid propertyId)
            {
                return this[propertyId];
            }
            public bool TryGetItem(Guid propertyId, out PropertyStorageInfo item)
            {
                return _items.TryGetValue(propertyId, out item);
            }


            public PropertyStorageInfo GetItem(Property property)
            {
                if (property == null)
                    throw new ArgumentNullException("property");

                return this[property.Id];
            }
            public bool TryGetItem(Property property, out PropertyStorageInfo item)
            {
                if (property == null)
                    throw new ArgumentNullException("property");

                return _items.TryGetValue(property.Id, out item);
            }




            #region Implementation of IEnumerable

            public IEnumerator<PropertyStorageInfo> GetEnumerator()
            {
                return _items.Values.GetEnumerator();
            }

            IEnumerator IEnumerable.GetEnumerator()
            {
                return GetEnumerator();
            }

            #endregion
        }




        public static string FilterStorageObjectName(string name)
        {
            return Regex.Replace(name, @"[^a-zA-Z0-9]", "_");
        }

    }


    
}
