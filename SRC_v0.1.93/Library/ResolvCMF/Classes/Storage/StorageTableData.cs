using System;
using System.Collections;
using System.Collections.ObjectModel;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using Resolv.CMF.Storage.Data;
using Resolv.Extensions.System;


namespace Resolv.CMF.Storage
{


    public class StorageTableData : IList<Row>
    {
        private List<object[]> _data;
        private int _rowIndex;

        // Lookup in list (using IndexOf, or foreach) is only faster than a dictionary 
        // for three or less items - so we'll include dictionaries for By-Name and 
        // By-Ref lookups.
        private IList<StorageFieldInfo> _fields;
        private Dictionary<StorageFieldInfo, int> _fieldsByRef;
        private Dictionary<string, int> _fieldsByName;
        



        public StorageTableData(IEnumerable<StorageFieldInfo> fields)
        {
            SetFields(fields);

            _data = new List<object[]>();
            _rowIndex = -1;
        }



        public IEnumerable<StorageFieldInfo> Fields
        {
            get { return _fields; }
        }

        protected void SetFields(IEnumerable<StorageFieldInfo> fields)
        {
            // STEP 1: Record a reference to the specified ordered list of fields
                _fields = new List<StorageFieldInfo>(fields);

            // STEP 2: Build a dictionary (by name) of the specified fields
                _fieldsByName = new Dictionary<string, int>(_fields.Count);
                _fieldsByRef = new Dictionary<StorageFieldInfo, int>(_fields.Count);
                int idx = 0;
                foreach(StorageFieldInfo field in _fields)
                {
                    _fieldsByName.Add(field.FullName, idx);
                    _fieldsByRef.Add(field, idx);

                    idx++;
                }
        }


        public bool HasRows
        {
            get
            {
                return (_data.Count > 0);
            }
        }

        public int RowIndex
        {
            get { return _rowIndex; }
            set
            {
                if (
                    ((_data.Count == 0) && (value != -1))
                    ||
                    ((value < 0) || (value >= _data.Count))
                    )
                    throw new IndexOutOfRangeException();

                _rowIndex = value;
            }
        }


        /// <summary>
        /// Moves the pointer "before" the first row, allowing while (data.MoveNext()) {} constructs for iteration.
        /// </summary>
        public void RowIndexReset()
        {
            this._rowIndex = -1;
        }


        public bool MoveFirst()
        {
            if (_data.Count > 0)
            {
                RowIndex = 0;
                return true;
            }

            return false;
        }

        public bool MoveNext()
        {
            if (RowIndex < (_data.Count - 1))
            {
                RowIndex++;
                return true;
            } 

            return false;
        }

        public bool MoveLast()
        {
            if (_data.Count > 0)
            {
                RowIndex = (_data.Count - 1);
                return true;
            }

            return false;
        }

        public void AddRow()
        {
            if ((_fields == null) || (_fields.Count == 0))
                throw new InvalidOperationException("There are no fields defined. Cannot add rows until at least one field is added");

            // Add new row
            _data.Add(new object[_fields.Count]);

            // Move pointer to last (new) row
            MoveLast();
        }


        public void SetValue(StorageFieldInfo field, object value)
        {
            SetValue(GetFieldIndex(field), value);
        }

        public object GetValue(StorageFieldInfo field)
        {
            // TEMP (variable assigment) code for debugging
            object result = GetValue(GetFieldIndex(field));
            return result;
        }




        public object GetValue(string fieldName)
        {
            return GetValue(GetFieldIndex(fieldName));
        }

        public void SetValue(string fieldName, object value)
        {
            SetValue(GetFieldIndex(fieldName), value);
        }


        public void SetValue(int fieldIndex, object value)
        {
            _data[_rowIndex][fieldIndex] = value;
        }

        public object GetValue(int fieldIndex)
        {
            return _data[_rowIndex][fieldIndex];
        }


        // TODO: Figure out how to make this work with null Guids from SQLite
        /*
        public T GetValue<T>(int fieldIndex, T nullValue) 
            where T : struct
        {
            object value = GetValue(fieldIndex);

            if (value == null)
                return nullValue;

            if (value is T?)
            {
                T? valueNative = (T?)value;
                return valueNative.HasValue ? valueNative.Value : nullValue;
            } 
            else if (value is T)
            {
                return (T)value;
            }

            throw new InvalidOperationException(
                String.Format("Could not get value for field index [{0}] as the value was of an unexpected type", fieldIndex)
            );
        }
        */

        public T GetValue<T>(StorageFieldInfo field, T nullValue)
            where T : struct
        {
            return GetValue<T>(GetFieldIndex(field), nullValue);
        }


        public T GetValue<T>(string fieldName, T nullValue)
            where T : struct
        {
            return GetValue<T>(GetFieldIndex(fieldName), nullValue);
        }


        public T GetValue<T>(int fieldIndex, T nullValue)
            where T : struct
        {
            // STEP 1: Get value from table data
                object value = GetValue(fieldIndex);

            // STEP 2: If value is NULL then return specified null 
            //         value (to coallesce to)
                if (value == null)
                    return nullValue;

            // STEP 3: Attempt to convert the fetched value to the specified 
            //         return type
                // 3a) Try a direct cast
                    if (value is T) 
                    {
                        return (T)value;
                    }

                // 3b) Try to use the Converter returned by the type 
                //     descriptor for the working value
                    var destinationType = typeof(T);

                    var converter = TypeDescriptor.GetConverter(value.GetType());
                    if (converter.CanConvertTo(destinationType))
                    {
                        object valueConverted = converter.ConvertTo(value, destinationType);
                        if (valueConverted != null)
                            return (T)valueConverted;
                    }

                // 3c) Attempt to convert via the string representation 
                //     of the value (LAST RESORT!)
                    converter = TypeDescriptor.GetConverter(destinationType);
                    {
                        object valueConverted = converter.ConvertFromString(value.ToString());
                        if (valueConverted is T)
                            return (T)valueConverted;
                    }

            // THROW: Exception (Cannot convert!)
            throw new InvalidOperationException(
                String.Format
                (
                    "Could not Field value {0} (at Field Index {1}) to {2}", 
                    value,
                    fieldIndex,
                    destinationType.Name
                )
            );
        }


        public string GetValueAsString(StorageFieldInfo field, string nullValue)
        {
            return GetValueAsString(GetFieldIndex(field), nullValue);
        }

        public string GetValueAsString(int fieldIndex, string nullValue)
        {
            object value = GetValue(fieldIndex);

            if (value == null)
                return nullValue;
            
            return value.ToString();
        }


        public Guid GetValueAsGuid(StorageFieldInfo field, Guid nullValue)
        {
            return GetValueAsGuid(GetFieldIndex(field), nullValue);
        }

        public Guid GetValueAsGuid(int fieldIndex, Guid nullValue)
        {
            return Converters.ToGuid(GetValue(fieldIndex), nullValue);
        }



        public DateTime GetValueAsDate(StorageFieldInfo field, DateTime nullValue)
        {
            return GetValueAsDate(GetFieldIndex(field), nullValue);
        }

        public DateTime GetValueAsDate(int fieldIndex, DateTime nullValue)
        {
            object value = GetValue(fieldIndex);

            if (value == null)
                return nullValue;

            if (value is DateTime)
                return ((DateTime) value).ToUniversalTime();

            // Attempt to parse date
            string val = value.ToString();
            if (String.IsNullOrEmpty(val))
                return nullValue;
                
            return DateTime.Parse(val, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal);
                
        }


        public Int32 GetValueAsInt32(StorageFieldInfo field, Int32 nullValue = 0)
        {
            return GetValueAsInt32(GetFieldIndex(field), nullValue);
        }

        public Int32 GetValueAsInt32(Int32 fieldIndex, Int32 nullValue = 0)
        {
            object value = GetValue(fieldIndex);

            if (value == null)
                return nullValue;

            if (value is Int32)
                return (Int32)value;

            if ((value is Byte) || (value is Int16) || (value is Int64) || (value is UInt16) || (value is UInt32) || (value is UInt64))
                return Convert.ToInt32(value);

            string val = value.ToString();
            return String.IsNullOrEmpty(val) ? nullValue : Int32.Parse(val);
        }






        public int GetFieldIndex(StorageFieldInfo field)
        {
            return _fieldsByRef[field];
        }

        public int GetFieldIndex(string fieldName)
        {
            return _fieldsByName[fieldName];
        }






        #region IList<StorageFieldInfo> Interface

        public int IndexOf(Row item)
        {
            throw new NotImplementedException();
        }

        public void Insert(int index, Row item)
        {
            throw new NotImplementedException();
        }

        public void RemoveAt(int index)
        {
            throw new NotImplementedException();
        }

        public Row this[int index]
        {
            get
            {
                throw new NotImplementedException();
            }
            set
            {
                throw new NotImplementedException();
            }
        }

        public void Add(Row item)
        {
            throw new NotImplementedException();
        }

        public void Clear()
        {
            throw new NotImplementedException();
        }

        public bool Contains(Row item)
        {
            throw new NotImplementedException();
        }

        public void CopyTo(Row[] array, int arrayIndex)
        {
            throw new NotImplementedException();
        }

        public int Count
        {
            get { return _data.Count; }
        }

        public bool IsReadOnly
        {
            get { return false; }
        }

        public bool Remove(Row item)
        {
            throw new NotImplementedException();
        }

        public IEnumerator<Row> GetEnumerator()
        {
            throw new NotImplementedException();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            throw new NotImplementedException();
        }

        #endregion // IList<StorageFieldInfo> Interface
    }

}
