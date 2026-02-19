using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;

namespace Resolv.CMF.Storage.Data
{
    public sealed class FieldValueCollection : StorageInfoCollection<FieldValue>
    {
        #region Constructors

        public FieldValueCollection() { }

        public FieldValueCollection(int capacity) 
            : base(capacity)
        {
        }

        public FieldValueCollection(IList<StorageFieldInfo> fields, IList<object> values ) 
            : base(fields.Count)
        {
            if (values == null)
                throw new ArgumentNullException("values");

            if (fields.Count != values.Count)
                throw new ArgumentException("Mismatch in number of fields and values", "values");

            for (int i = 0; i < fields.Count; i++ )
            {
                this.Add(new FieldValue(fields[i], values[i]));
            }
        }

        public FieldValueCollection(ICollection<FieldValue> values) 
            : base(values.Count)
        {
            if (values == null)
                throw new ArgumentNullException("values");

            this.AddRange(values);          
        }

        public FieldValueCollection(IEnumerable<FieldValue> values)
        {
            if (values == null)
                throw new ArgumentNullException("values");

            this.AddRange(values);
        }


        #endregion // Constructors


        #region Public Methods

        public void Add(StorageFieldInfo field, object value)
        {
            this.InsertItem(this.Count, new FieldValue(field, value));
        }

        #endregion // Public Methods


        #region Collection Implementation

        protected override void InsertItem(int index, FieldValue item)
        {
            base.InsertItem(index, item);
            this._itemsByName.Add(item.Field.Name, item);
        }

        protected override void SetItem(int index, FieldValue item)
        {
            base.SetItem(index, item);
            this._itemsByName[item.Field.Name] = item;
        }

        protected override void RemoveItem(int index)
        {
            FieldValue item = this[index];
            base.RemoveItem(index);
            this._itemsByName.Remove(item.Field.Name);
        }

        protected override void ClearItems()
        {
            base.ClearItems();
            this._itemsByName.Clear();
        }

        #endregion // Collection Implementation




    }
}
