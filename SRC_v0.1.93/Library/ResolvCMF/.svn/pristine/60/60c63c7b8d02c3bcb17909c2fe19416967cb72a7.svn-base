using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Resolv.CMF.Storage
{
    public enum StorageFieldType : int 
    {
        UNSPECIFIED = 0,
        StringAscii = 1,
        StringUnicode = 2,
        NumberInteger = 3,
        NumberFloating = 4,
        Boolean = 5,
        Guid = 6,
        DateTime = 7,
        Blob = 8
    }

    public enum StorageCollationType : int 
    {
        SYSTEMDEFAULT = 0,
        Binary = 1,
        CaseInsensitive = 2
    }



    public class StorageFieldInfo
    {
        #region Constructors

        public StorageFieldInfo()
        {
        }

        public StorageFieldInfo(string name, StorageFieldType type, int size) 
            : this()
        {
            this.Name = name;
            this.Type = type;
            this.Size = size;
        }

        public StorageFieldInfo(string name, StorageFieldType type, int size, bool isNullable, bool isInPrimaryKey, StorageCollationType collationType)
            : this(name, type, size)
        {
            this.IsInPrimaryKey = isInPrimaryKey;
            this.IsNullable = isNullable;
            this.CollationType = collationType;
        }

        public StorageFieldInfo(string name, StorageFieldType type, int size, bool isNullable, bool isInPrimaryKey, bool isAutoIncrement, StorageCollationType collationType) 
            : this(name, type, size, isNullable, isInPrimaryKey, collationType)
        {
            this.IsAutoIncrement = isAutoIncrement;
        }


        #endregion // Constructors



        ///// <summary>
        ///// Provides a value to be used by the storage algorythm for property types to 
        ///// identify the purpose of this field - rather than having to somehow determine it from 
        ///// the name (which will vary from property to property)
        ///// </summary>
        //public string PropertyTypeTag
        //{
        //    get; 
        //    set;
        //}

        ///// <summary>
        ///// Provides a value that can be used by the storage algorythm
        ///// </summary>
        //public string ValueTypeTag
        //{
        //    get; 
        //    set;            
        //}



        /// <summary>
        /// Gets the "fully qualified" name (including the table name) of the field
        /// </summary>
        public string FullName
        {
            get
            {
                if (this.Table != null)
                {
                    StringBuilder sbResult = new StringBuilder();
                    sbResult.Append(this.Table.Name);
                    sbResult.Append('.');
                    sbResult.Append(this.Name);
                    return sbResult.ToString();                
                }
                else
                {
                    return this.Name;
                }
            }
        }


        public string Name
        {
            get;
            set;
        }


        /// <summary>
        /// Reference to the parent table (if applicable)
        /// </summary>
        public StorageTableInfo Table { get; set; }


        public StorageFieldType Type
        {
            get;
            set;
        }


        /// <summary>
        /// Size (in characters, or bytes) of the field
        /// </summary>
        public int Size
        {
            get;
            set;
        }

        public StorageCollationType CollationType
        {
            get;
            set;
        }


        public bool IsInPrimaryKey
        {
            get;
            set;
        }

        public bool IsNullable
        {
            get;
            set;
        }

        public bool IsAutoIncrement
        {
            get; 
            set;
        }

        /*
        public string ExtraInfo
        {
            get;
            set;
        }
        */
    }
}
