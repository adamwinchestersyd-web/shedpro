using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;

namespace Resolv.CMF.Storage.Data
{
    /// <summary>
    /// Contains any number of alternative sets of criteria. Each FieldValueCollection in 
    /// the FieldValueCriteria is a set of conditions that must all be met. If one of 
    /// the condition sets is met then the criteria are met.
    /// <para>For example, if the collection looks like 
    /// {   0: 
    ///     { 
    ///         0: FieldA = 1, 
    ///         1: FieldB = apple 
    ///     }, 
    ///     1: 
    ///     { 
    ///         0: FieldA = 2, 
    ///         1: FieldB = apple 
    ///     } 
    /// } 
    /// then the criteria will be met if FieldA is either (1, or 2) AND 
    /// FieldB is apple </para>
    /// </summary>
    public class FieldValueCriteria : Collection<FieldValueCollection>
    {
        #region Constructors

        public FieldValueCriteria() { }

        public FieldValueCriteria(int capacity)
            : base(new List<FieldValueCollection>(capacity))
        {
        }

        public FieldValueCriteria(IList<StorageFieldInfo> fields, IList<object> values) 
            : this(1)
        {
            var item = new FieldValueCollection(fields, values);
            this.Add(item);
        }

        public FieldValueCriteria(IList<FieldValue> values) 
            : this(1)
        {
            var item = new FieldValueCollection(values);
            this.Add(item);
        }

        public FieldValueCriteria(ICollection<FieldValueCollection> valueSets) 
            : this(valueSets.Count)
        {
            this.AddRange(valueSets);
        }

        #endregion // Constructors


        public void AddRange(IEnumerable<FieldValueCollection> valueSets)
        {
            foreach (var valueSet in valueSets)
            {
                this.Add(valueSet);
            }
        }


        /// <summary>
        /// Returns the total number of fields referenced in all criteria
        /// </summary>
        public int FieldCount
        {
            get
            {
                int result = 0;
                foreach (var criteriaSet in this)
                {
                    if (criteriaSet == null)
                        continue;

                    result += criteriaSet.Count;
                }

                return result;
            }
        }

        /// <summary>
        /// Overwrites any alternative criteria with a single set of field values that 
        /// must all be matched
        /// </summary>
        /// <param name="key"></param>
        public void SetKey(FieldValueCollection key)
        {
            this[0] = key;
            _prune();
        }

        /// <summary>
        /// Overwrites any alternative criteria with a single set of field values that 
        /// must all be matched
        /// </summary>
        /// <param name="fieldValues"></param>
        public void SetKeyFields(ICollection<FieldValue> fieldValues)
        {
            if (this.Count == 0)
                this.Add(new FieldValueCollection(fieldValues));
            else
                this[0] = new FieldValueCollection(fieldValues);

            _prune();
        }


        /// <summary>
        /// Appends the specified field values to the key criteria, and removes any 
        /// alternative criteria that may already be defined.
        /// </summary>
        /// <param name="fieldValues"></param>
        public void AppendKeyFields(IEnumerable<FieldValue> fieldValues)
        {
            if (this.Count == 0)
                this.Add(new FieldValueCollection(fieldValues));
            else if (this[0] == null)
                this[0] = new FieldValueCollection(fieldValues);
            else
                this[0].AddRange(fieldValues);

            _prune();
        }

        public void AppendKeyField(StorageFieldInfo field, object value)
        {
            if (this.Count == 0)
                this.Add(new FieldValueCollection());
            else if (this[0] == null)
                this[0] = new FieldValueCollection();

            this[0].Add(field, value);

            _prune();
        }


        #region Private Methods

        private void _prune()
        {
            int i = 1;
            while (i < this.Count)
            {
                this.RemoveAt(1);
            }
        }

        #endregion
    }
}
