using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Storage.Exporters;

namespace Resolv.CMF.Storage
{

    public struct CsvColumn : IEquatable<CsvColumn>
    {
        public int Index { get; private set; }

        public string ColumnHeading { get; private set; }


        public CsvColumn(int index, string columnHeading) 
            : this()
        {
            this.Index = index;
            this.ColumnHeading = columnHeading;
        }


        public override bool Equals(Object obj)
        {
            if (!(obj is CsvColumn))
            {
                return false;

            }

            return this.Equals((CsvColumn)obj);
        }

        public bool Equals(CsvColumn other)
        {
            return (other.Index == this.Index) &&
                   String.Equals(other.ColumnHeading, this.ColumnHeading, StringComparison.OrdinalIgnoreCase);
        }


        public override int GetHashCode()
        {
            return ShiftAndWrap(this.Index.GetHashCode(), 2) ^ this.ColumnHeading.GetHashCode();
        }

        private int ShiftAndWrap(int value, int positions)
        {
            positions = positions & 0x1F;

            // Save the existing bit pattern, but interpret it as an unsigned integer.
            uint number = BitConverter.ToUInt32(BitConverter.GetBytes(value), 0);

            // Preserve the bits to be discarded.
            uint wrapped = number >> (32 - positions);

            // Shift and wrap the discarded bits.
            return BitConverter.ToInt32(BitConverter.GetBytes((number << positions) | wrapped), 0);
        }

    }


    public struct CsvPropertyColumn : IEquatable<CsvPropertyColumn>
    {
        public int Index { get; private set; }

        public string Heading { get; private set; }

        public Property Property { get; private set; }


        public CsvPropertyColumn(int index, string heading, Property property) 
            : this()
        {
            this.Index = index;
            this.Heading = heading;
            this.Property = property;
        }


        public override bool Equals(Object obj)
        {
            if (!(obj is CsvPropertyColumn))
            {
                return false;

            }

            return this.Equals((CsvPropertyColumn)obj);
        }

        public bool Equals(CsvPropertyColumn other)
        {
            return 
                (other.Index == this.Index) 
                && String.Equals(other.Heading, this.Heading, StringComparison.OrdinalIgnoreCase)
                && (other.Property == this.Property);
        }
    }


    /// <summary>
    /// Provides forward and reverse mapping between CSV fields (with optional column names) and CMF properties
    /// </summary>
    public class CsvPropertyMap : IList<CsvPropertyColumn>
    {
        private List<CsvPropertyColumn> _contents;

        // TODO: Implement Lookup functionality
        private Dictionary<string, Property> _mapColumnNamesToProperties;
        private Dictionary<Property, CsvColumn> _mapPropertiesToColumns;




        private void EnsureContentsInitialized(int initialCapacity = 10)
        {
            if (this._contents == null)
            {
                this.DoInitializeContents(initialCapacity);
            }
        }


        private void DoInitializeContents(int initialCapacity = 10)
        {
            this._contents = new List<CsvPropertyColumn>(initialCapacity);
            this._mapColumnNamesToProperties = null;
            this._mapPropertiesToColumns = null;
        }




        public static int GetClassesPropertyCount(IList<Class> cmfClasses)
        {
            int result = 0;
            if (cmfClasses != null && cmfClasses.Count > 0)
            {
                foreach (Class cmfClass in cmfClasses)
                {
                    result += cmfClass.Properties.Count;
                }
            }

            return result;
        }


        public void AppendPropertyMappings(Domain domain, IList<Class> cmfClasses, CsvConfiguration configuration)
        {
            // STEP 1: Validate Arguments
                if (cmfClasses == null)
                {
                    throw new ArgumentNullException("cmfClasses");
                }

                this.EnsureContentsInitialized(GetClassesPropertyCount(cmfClasses));

            // STEP 2: Append class properties, one class at a time
            foreach (Class cmfClass in cmfClasses)
            {
                this.AppendPropertyMappings(domain, cmfClass, configuration);
            }
        }

        private void AppendPropertyMappings(Domain domain, Class cmfClass, CsvConfiguration configuration)
        {
            // STEP 1: Validate arguments + state / ABORT if nothing to do
                if (cmfClass == null)
                {
                    throw new ArgumentNullException("cmfClass");
                }

                if (configuration.IncludeMappedPropertiesOnly)
                {
                    // ABORT if we have been told to only include explicitly mapped properties
                    return;
                }

                this.EnsureContentsInitialized(GetClassesPropertyCount(new Class[] { cmfClass }));

            // STEP 2: Get list of all matching properties for class
                bool includeHidden = configuration.IncludeHiddenProperties;
                bool includeVirtual = configuration.IncludeVirtualProperties;
                bool includeReadOnly = configuration.IncludeReadOnlyProperties;

                List<string> propertyNames = new List<string>(cmfClass.Properties.Count);
                List<string> columnNames = new List<string>(cmfClass.Properties.Count);
                foreach (Property property in cmfClass.Properties)
                {
                    // Skip Virtual Properties if filtered
                    if (!includeVirtual && property.IsVirtual)
                        continue;

                    // Skip non-user visible properties if filtered
                    if (!includeHidden || !includeReadOnly)
                    {
                        PropertySettings settings = cmfClass.GetPropertySettings(property.Name);
                        if (settings != null)
                        {
                            if (!includeHidden && !settings.IsUserVisible)
                                continue;

                            if (!includeReadOnly && !settings.IsReadOnly)
                                continue;
                        }
                    }

                    propertyNames.Add(property.Name);
                    columnNames.Add(null);      // Ensure default column name is used
                }

            // STEP 3: Append mappings for matching properties
                this.DoAppendPropertyMappings(domain, columnNames, propertyNames, configuration);
        }



        public void SetPropertyMappings(Domain domain, IList<string> columnHeaderNames, IList<string> propertyNames, CsvConfiguration configuration = null)
        {
            // STEP 1: Validate Arguments
            this.DoValidatePropertyMappingArgs(domain, columnHeaderNames, propertyNames);

            // STEP 2: Initialise Properties Map
                this.DoInitializeContents(propertyNames.Count);

            // STEP 3: Append Properties Map
            this.DoAppendPropertyMappings(domain, columnHeaderNames, propertyNames, configuration);
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="domain"></param>
        /// <param name="columnHeaderNames">A list of column names. Blank names may be included in order to create/describe columns with no header</param>
        /// <param name="propertyNames"></param>
        public void AppendPropertyMappings(Domain domain, IList<string> columnHeaderNames, IList<string> propertyNames, CsvConfiguration configuration = null)
        {
            // STEP 1: Validate Arguments
                this.DoValidatePropertyMappingArgs(domain, columnHeaderNames, propertyNames);

            // STEP 2: Append Properties Map
                this.DoAppendPropertyMappings(domain, columnHeaderNames, propertyNames, configuration);
        }


        private void DoAppendPropertyMappings(Domain domain, IList<string> columnHeaderNames, IList<string> propertyNames, CsvConfiguration configuration)
        {
            // STEP 1: Validate arguments + state / ABORT if nothing to do
                if (configuration == null)
                {
                    configuration = CsvConfiguration.Default;
                }

                this.EnsureContentsInitialized(columnHeaderNames.Count);

            // STEP 2: Append property mappings
                CMFEnvironment env = domain.Environment;
                for (int i = 0; i < propertyNames.Count; i++)
                {
                    var property = env.Properties.GetItem(domain.Id, propertyNames[i]);
                    if (property == null)
                    {
                        throw new ArgumentException("Invalid property passed to constructor of CsvPropertyMap", "propertyNames");
                    }

                    string columnHeaderName = columnHeaderNames[i];
                    if (columnHeaderName == null)
                    {
                        columnHeaderName = GetDefaultColumnName(property, configuration);
                    }

                    this.Add(new CsvPropertyColumn(-1, columnHeaderName, property));
                }
        }

        private void DoValidatePropertyMappingArgs(Domain domain, IList<string> columnHeaderNames, IList<string> propertyNames)
        {
            // STEP 1: Validate Arguments
            if (domain == null)
                throw new ArgumentNullException("domain");

            if (columnHeaderNames == null)
                throw new ArgumentNullException("columnHeaderNames");

            if (propertyNames == null)
                throw new ArgumentNullException("propertyNames");

            if (propertyNames.Count != columnHeaderNames.Count)
                throw new ArgumentException("Number of property names and input column names does not match. Be sure to specify a CMF property name for each column named in the souce", "propertyNames");
        }



        public static string GetDefaultColumnName(Property property, CsvConfiguration configuration = null, Class cmfClass = null)
        {
            if (property == null)
            {
                throw new ArgumentNullException("property");
            }

            if (configuration == null)
            {
                configuration = CsvConfiguration.Default;
            }


            // STEP 1: Handle internal name and "none" options
                // 1a) Empty Column Names for Non-Mapped properties
                if (configuration.ColumnHeaderDefaultName == CsvColumnHeaderDefaultName.None)
                {
                    return "";
                }

                // 1b) Default to "Name", even with invalid values
                if (configuration.ColumnHeaderDefaultName != CsvColumnHeaderDefaultName.Title)
                {
                    return property.Name;
                }

            // STEP 2: Resolve label if possible
                PropertySettings propertySettings = (cmfClass != null)
                    ? cmfClass.GetPropertySettings(property.Name)
                    : property.Settings;

                string result = (propertySettings != null) ? propertySettings.Title : "";
                if (string.IsNullOrEmpty(result))
                {
                    result = property.Name;
                }

                return result;
        }



        #region IList Interface

        public IEnumerator<CsvPropertyColumn> GetEnumerator()
        {
            return this.DoGetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return this.DoGetEnumerator();
        }

        private IEnumerator<CsvPropertyColumn> DoGetEnumerator()
        {
            if (this._contents == null)
            {
                yield break;
            }

            for (int i = 0; i < this._contents.Count; i++)
            {
                // Use index function to return "translated" items, with index values set at "fetch time"
                yield return this[i];
            }
        }


        public void Add(CsvPropertyColumn item)
        {
            this.EnsureContentsInitialized();
            // TODO: Check to see if a duplicate property or column name is being added (by using mapping dictionaries)
            _contents.Add(item);
        }

        public void Clear()
        {
            this.EnsureContentsInitialized();
            _contents.Clear();
        }

        public bool Contains(CsvPropertyColumn item)
        {
            this.EnsureContentsInitialized();
            return _contents.Contains(item);
        }

        public void CopyTo(CsvPropertyColumn[] array, int arrayIndex)
        {
            this.EnsureContentsInitialized();
            _contents.CopyTo(array, arrayIndex);
        }

        public bool Remove(CsvPropertyColumn item)
        {
            this.EnsureContentsInitialized();
            // TODO: Update Mappings (when implemented)
            return _contents.Remove(item);
        }

        public int Count
        {
            get { return (_contents != null) ? _contents.Count : 0; }
        }

        public bool IsReadOnly
        {
            get { return false; }
        }

        public int IndexOf(CsvPropertyColumn item)
        {
            if (_contents == null)
            {
                return -1;
            }

            // Prepare "translated" item for comparison
            var testItem = new CsvPropertyColumn(-1, item.Heading, item.Property);

            return _contents.IndexOf(testItem);
        }

        public void Insert(int index, CsvPropertyColumn item)
        {
            this.EnsureContentsInitialized();

            // TODO: Update Mappings (when implemented)
            _contents.Insert(index, item);
        }

        public void RemoveAt(int index)
        {
            this.EnsureContentsInitialized();

            // TODO: Update Mappings (when implemented)
            _contents.RemoveAt(index);
        }

        public CsvPropertyColumn this[int index]
        {
            get
            {
                this.EnsureContentsInitialized();

                // Get heading and property. The index of all internal items is -1
                CsvPropertyColumn csvColumn = this._contents[index];

                // Apply actual index on fetch
                return new CsvPropertyColumn(index, csvColumn.Heading, csvColumn.Property);
            }
            set
            {
                this.EnsureContentsInitialized();

                // TODO: Update Mappings (when implemented)
                _contents[index] = value;
            }
        }

        #endregion // IList Interface



        //private void SetPropertyIncluded(Guid propertyId, bool isIncluded)
        //{
        //    if (isIncluded)
        //    {
        //        this.EnsurePropertyIncluded(propertyId);
        //    }
        //    else
        //    {
        //        this.RemoveProperty(propertyId);
        //    }
        //}


        //private bool EnsurePropertyIncluded(Guid propertyId, int index = -1)
        //{
        //    if (this.PropertiesMap == null)
        //    {
        //        throw new InvalidOperationException("Properties Map not Initialised");
        //    }

        //    // STEP 1: Attempt to get a reference to the specified property. THROW exception if it does not exist
        //    Property property = this.GetProperty(propertyId);

        //    // STEP 2: Check to see if item exists in the map
        //    if (this.PropertiesMap.Contains(property))
        //    {
        //        // RETURN: Item already in the map
        //        return false;
        //    }

        //    // STEP 3: Output 
        //    string columnName = GetDefaultColumnName(property);
        //    if (index > -1)
        //    {
        //        this.PropertiesMap.Insert(index, property, columnName);
        //    }
        //    else
        //    {
        //        this.PropertiesMap.Add(property, columnName);
        //    }

        //    // RETURN: Item added to collection
        //    return true;
        //}

        //private void RemoveProperty(Guid propertyId)
        //{
        //    if (this.PropertiesMap == null)
        //    {
        //        throw new InvalidOperationException("Properties Map not Initialised");
        //    }

        //    // STEP 1: Attempt to get reference to property
        //    Property property;
        //    if (!TryGetProperty(propertyId, out property))
        //    {
        //        // Property does not exist, therefore it is definitely not included
        //        return;
        //    }

        //    // STEP 2: Remove property if it exists in the map
        //    this.PropertiesMap.Remove(property);
        //}


        //private Property GetProperty(Guid propertyId)
        //{
        //    if (this.Environment == null)
        //    {
        //        throw new InvalidOperationException("Cannot get property reference until CSVExporter.Domain and Environment are set");
        //    }

        //    return this.Environment.Properties.GetItem(propertyId);
        //}


        //private bool TryGetProperty(Guid propertyId, out Property property)
        //{
        //    if (this.Environment == null)
        //    {
        //        throw new InvalidOperationException("Cannot get property reference until CSVExporter.Domain and Environment are set");
        //    }

        //    return this.Environment.Properties.TryGetItem(propertyId, out property);
        //}



        //private void SetPropertiesMap(IList<Property> properties, IList<string> columnHeaderNames, Class cmfClass)
        //{
        //    // STEP 1: Validate Arguments
        //        if (properties == null)
        //        {
        //            throw new ArgumentNullException("properties");
        //        }

        //    // STEP 2: Initialise Properties Map
        //        this.PropertiesMap = new OrderedDictionary(properties.Count);

        //    // STEP 3: Append properties
        //        AppendPropertiesMap(properties, columnHeaderNames, cmfClass);
        //}


        //private void AppendPropertiesMap(IList<Property> properties, IList<string> columnHeaderNames, Class cmfClass)
        //{
        //    // STEP 1: Validate Arguments
        //        if (properties == null)
        //        {
        //            throw new ArgumentNullException("properties");
        //        }

        //        bool columnHeaderNamesSpecified = columnHeaderNames != null && columnHeaderNames.Count > 0;
        //        if (columnHeaderNamesSpecified && properties.Count != columnHeaderNames.Count)
        //        {
        //            throw new ArgumentException("Number of properties and export column names does not match. Be sure to specify an export column name for each property in the export - or pass a null or empty collection of column names", "columnHeaderNames");
        //        }

        //    // STEP 3: Populate Properties Map
        //        for (int i = 0; i < properties.Count; i++)
        //        {
        //            Property property = properties[i];
        //            if (property == null)
        //            {
        //                throw new ArgumentException("Invalid property passed to constructor of CSVExporter", "properties");
        //            }

        //            string columnHeaderName = null;
        //            if (columnHeaderNamesSpecified)
        //            {
        //                columnHeaderName = columnHeaderNames[i];
        //            }

        //            if (string.IsNullOrEmpty(columnHeaderName))
        //            {
        //                columnHeaderName = GetDefaultColumnName(property, cmfClass);
        //            }

        //            this.PropertiesMap.Add( property, columnHeaderName);
        //        }
        //}
    }
}
