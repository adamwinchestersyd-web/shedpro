using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Resolv.CMF.Storage.Data
{
    public class ReadArgs
    {
        #region Constructors

        public ReadArgs()
        {
            _init(5, 10, 3, 5, 3);
        }


        public ReadArgs(StorageTableInfo table, IList<StorageFieldInfo> fields)
        {
            _init(
                1,
                (fields != null) ? fields.Count : 5,
                3,
                0,
                3
            );

            this.Tables.Add(table);
            this.Fields.AddRange(fields);
        }

        public ReadArgs(StorageTableInfo table, IList<StorageFieldInfo> fields, IList<FieldValue> key)
        {
            _init(
                1, 
                (fields != null) ? fields.Count : 5, 
                (key != null) ? 1 : 5, 
                0,
                3
            );

            this.Tables.Add(table);
            this.Fields.AddRange(fields);
            this.Criteria.Add(new FieldValueCollection(key));
        }

        public ReadArgs(StorageTableInfo table, IList<StorageFieldInfo> fields, ICollection<FieldValueCollection> criteria)
        {
            _init(
                1,
                (fields != null) ? fields.Count : 0,
                (criteria != null) ? criteria.Count : 5,
                0,
                3
            );

            this.Tables.Add(table);
            this.Fields.AddRange(fields);
            this.Criteria.AddRange(criteria);
        }


        public ReadArgs(IList<StorageTableInfo> tables, IList<StorageFieldInfo> fields, IList<FieldValue> key, IList<StorageTableRelationship> relationships, IList<FieldValue> sort)
        {
            _init(
                (tables != null) ? tables.Count : 5,
                (fields != null) ? fields.Count : 10, 
                (key != null) ? 1 : 5,
                (relationships != null) ? relationships.Count : 5,
                (sort != null) ? sort.Count : 3
            );

            this.Tables.AddRange(tables);
            this.Fields.AddRange(fields);
            this.Criteria.Add(new FieldValueCollection(key));
            this.Sort.AddRange(sort);
        }

        public ReadArgs(IList<StorageTableInfo> tables, IList<StorageFieldInfo> fields, ICollection<FieldValueCollection> criteria, IList<StorageTableRelationship> relationships, IList<FieldValue> sort)
        {
            _init(
                (tables != null) ? tables.Count : 5,
                (fields != null) ? fields.Count : 10,
                (criteria != null) ? criteria.Count : 5,
                (relationships != null) ? relationships.Count : 5,
                (sort != null) ? sort.Count : 3
            );

            this.Tables.AddRange(tables);
            this.Fields.AddRange(fields);
            this.Criteria.AddRange(criteria);
            this.Sort.AddRange(sort);
        }

        #endregion // Constructors



        #region Public Properties


        public StorageTableInfoCollection Tables { get; protected set; }
        public StorageFieldInfoCollection Fields { get; protected set; }

        //public FieldValueCollection Key { get; protected set; }
        public FieldValueCriteria Criteria { get; protected set; }

        public StorageTableRelationshipCollection Relationships { get; protected set; }

        public FieldValueCollection Sort { get; protected set; }

        #endregion // Public Properties



        #region Private Methods

        private void _init(int tablesCapacity, int fieldsCapacity, int keyCapacity, int relationshipsCapacity, int sortCapacity)
        {
            // TODO: Implement performance enhancements, such as lazy instantiation of relationships (since they won't be needed most of the time)

            this.Tables = new StorageTableInfoCollection(tablesCapacity);
            this.Fields = new StorageFieldInfoCollection(fieldsCapacity);                     

            //this.Key = new FieldValueCollection(keyCapacity);
            this.Criteria = new FieldValueCriteria(keyCapacity);

            this.Relationships = new StorageTableRelationshipCollection(relationshipsCapacity);

            this.Sort = new FieldValueCollection(sortCapacity);                     
        }

        #endregion // Private Methods
    }
}
