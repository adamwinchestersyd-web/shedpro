using System;
using System.Collections.Generic;
using Resolv.CMF.Schema;

namespace Resolv.CMF.Storage
{
    /// <summary>
    /// This class is used to contain details about the fields and additional tables used to 
    /// store property values. Fields and tables may be "tagged" with known keys, used by 
    /// property storage algorythms.
    /// </summary>
    public class PropertyStorageInfo
    {
        private Dictionary<int, StorageFieldInfo> _fieldsByTag;
        private Dictionary<int, StorageTableInfo> _tablesByTag;
        private Dictionary<string, StorageTableInfo> _tablesByName;

        private List<StorageIndexInfo> _masterTableCoreIndexes;
        private List<StorageIndexInfo> _masterTableFilterIndexes;
        private List<StorageFieldInfo> _masterTableFields;



        #region Constructor

        public PropertyStorageInfo(int fieldCapacity, int additionalTableCapacity, StorageTableInfo masterTable, Schema.Schema schema, Property property)
        {
            // Field Information
            this._masterTableFields = new List<StorageFieldInfo>(); // Collection of table fields in order they were defined
            this._fieldsByTag = new Dictionary<int, StorageFieldInfo>(fieldCapacity);  // All fields (both in child tables and master table)

            // table Information
            this._tablesByTag = new Dictionary<int, StorageTableInfo>(additionalTableCapacity);
            this._tablesByName = new Dictionary<string, StorageTableInfo>(additionalTableCapacity);

            // Index Information
            this._masterTableCoreIndexes = new List<StorageIndexInfo>();
            this._masterTableFilterIndexes = new List<StorageIndexInfo>();

            this.MasterTableName = masterTable.Name;
            this.Property = property;
            this.Schema = schema;
        }


        #endregion // Constructor


        #region Public Properties

        public Property Property
        {
            get; 
            set;
        }

        public Schema.Schema Schema
        {
            get; 
            set;
        }

        public string MasterTableName
        {
            get; set; 
        }

        public IEnumerable<StorageIndexInfo> MasterTableCoreIndexes
        {
            get { return _masterTableCoreIndexes; }
        }

        public IEnumerable<StorageIndexInfo> MasterTableFilterIndexes
        {
            get { return _masterTableFilterIndexes; }
        }

        public IEnumerable<StorageFieldInfo> MasterTableFields
        {
            get { return _masterTableFields; }
        }

        public IEnumerable<StorageTableInfo> ChildTables
        {
            get { return _tablesByName.Values; }
        }

        #endregion //Public Properties



        #region Public Methods

        public void AddTable(int tag, StorageTableInfo childTable)
        {
            if (childTable == null)
                throw new ArgumentNullException("childTable");

            _tablesByTag[tag] = childTable;
            _tablesByName[childTable.Name] = childTable;
        }

        public void AddField(int tag, StorageFieldInfo field, StorageTableInfo childTable)
        {
            // STEP 1: Store field by tag
                if (tag != 0)
                    _fieldsByTag.Add(tag, field);

            // STEP 2: Determine whether the field is being added to the master table (either specified 
            //         child table is null, or specified child table *is* the master table)
                bool isAddToMasterTable = ((childTable == null) || (String.Compare(this.MasterTableName, childTable.Name, true) == 0));

            // STEP 2: Store field in list of Master Table fields if we were asked to add the field to 
            //         the collection of master table fields
                if (isAddToMasterTable)
                {
                    this._masterTableFields.Add(field);                
                }

            // STEP 3: If field belongs to a child table, then ensure that the table contains the field 
            //         and that the child table is stored in this object
                else
                {
                    // 3a) Ensure that the child table is registered with this object
                        StorageTableInfo childTableWorking;

                        // If we already have a reference to a different instance of the same child table 
                        // (i.e. same name) then use our existing reference from now on
                        if (!_tablesByName.TryGetValue(childTable.Name, out childTableWorking))     
                        {
                            // Child table does not already exist in local collection. Add it.
                            childTableWorking = childTable;
                            _tablesByName.Add(childTableWorking.Name, childTableWorking);
                        }

                    // 3b) Add field to child table if it is not already there
                        StorageFieldInfo dummy;
                        if (!childTableWorking.TryGetField(field.Name, out dummy))
                        {
                            childTableWorking.AddField(field);
                        }
                }
        }

        public StorageFieldInfo GetFieldByTag(int tag)
        {
            return _fieldsByTag[tag];
        }

        public bool TryGetFieldByTag(int tag, out StorageFieldInfo field)
        {
            return _fieldsByTag.TryGetValue(tag, out field);
        }


        public StorageTableInfo GetTableByTag(int tag)
        {
            return _tablesByTag[tag];
        }

        public bool TryGetTableByTag(int tag, out StorageTableInfo table)
        {
            return _tablesByTag.TryGetValue(tag, out table);
        }


        public StorageTableInfo GetTableByName(string name)
        {
            return _tablesByName[name];
        }

        public bool TryGetTableByName(string name, out StorageTableInfo table)
        {
            return _tablesByName.TryGetValue(name, out table);
        }

        #endregion // Public Methods



    }
}
