using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using Resolv.Extensions.System.Collections;

namespace Resolv.Extensions.System
{
    #region Supporting Types

    public class ObjectDumperOptions
    {
        public ObjectDumperOptions()
        {
            this.IndentSize = 4;
            this.PropertyNameFormat = "{0}";
            this.PropertySimpleValueFormat = "{0}";
            this.ListObjectDetailMultipleTimes = false;
            this.UseClassShortNames = false;
            this.MaxiumumDepth = 16;
        }

        public int IndentSize { get; set; }

        public string PropertyNameFormat { get; set; }

        public string PropertySimpleValueFormat { get; set; }

        public bool ListObjectDetailMultipleTimes { get; set; }

        /// <summary>
        /// If TRUE then type names shown for objects will use only the 
        /// short name for the class, not the fully qualified name (with namespace)
        /// </summary>
        public bool UseClassShortNames { get; set; }

        /// <summary>
        /// Set the maximum number of recursion levels. Use -1 for no limit
        /// </summary>
        public int MaxiumumDepth { get; set; }
    }


    public class ObjectDumperPropertyReference
    {
        #region Instance Members

        public ObjectDumperPropertyReference(Type type, string propertyName)
        {
            type.ThrowIfNull(this, nameof(type));
            if (String.IsNullOrEmpty(propertyName))
            {
                throw new ArgumentException("ObjectDumperPropertyReference.PropertyName must not be empty", nameof(propertyName));
            }

            this.Type = type;
        }


        public Type Type { get; private set; }

        public string PropertyName { get; private set; }

        #endregion // Instance Members


        #region Static Helper Methods

        public static Dictionary<Type, HashSet<string>> GetPropertyReferencesIndex(IEnumerable<ObjectDumperPropertyReference> propertyReferences)
        {
            Dictionary<Type, HashSet<string>> result = new Dictionary<Type, HashSet<string>>();

            foreach (ObjectDumperPropertyReference propertyRef in propertyReferences)
            {
                HashSet<string> typePropertyNames;
                if (!result.TryGetValue(propertyRef.Type, out typePropertyNames))
                {
                    typePropertyNames = new HashSet<string>();
                    result.Add(propertyRef.Type, typePropertyNames);
                }

                typePropertyNames.Add(propertyRef.PropertyName);
            }


            return result;
        }

        #endregion // Static Helper Methods
    }

    // TODO: Implement this attribute and support for it

    //[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Interface | AttributeTargets.Property, AllowMultiple = false)]
    //public class ObjectDumperIgnoreAttribute 
    //    : Attribute
    //{
    //    public ObjectDumperIgnoreAttribute()
    //    {
    //    }
    //}

    #endregion // Supporting Types

    public class ObjectDumper
    {
        // Refer to: http://stackoverflow.com/questions/852181/c-printing-all-properties-of-an-object
        // Answer: http://stackoverflow.com/a/10478008/949129


        #region Instance Members

        #region Field Declarations

        //private int _level;

        private ObjectDumperOptions _options;

        private StringBuilder _output;
        private List<int> _foundElementHashes;

        private HashSet<Type> _ignoredTypes;
        private Dictionary<Type, bool> _ignoredTypesDerivedIndex;

        // Explicitly specified type/property combinations
        private Dictionary<Type, HashSet<string>> _ignoredProperties;

        // Expanded index of ignored type/property combinations into derived types
        private Dictionary<Type, Dictionary<string, bool>> _ignoredPropertiesDerivedIndex;

        #endregion // Field Declarations


        #region Constructors

        private ObjectDumper(ObjectDumperOptions options, IEnumerable<Type> ignoredTypes, IEnumerable<ObjectDumperPropertyReference> ignoredProperties)
        {
            this._options = options ?? new ObjectDumperOptions();

            if (ignoredTypes != null)
            {
                this.InitializeIgnoredTypes(ignoredTypes);
            }

            if (ignoredProperties != null)
            {
                this.InitializeIgnoredProperties(ignoredProperties);
            }
        }

        #endregion // Constructors



        #region Ignored Elements Tracking

        private void InitializeIgnoredTypes(IEnumerable<Type> ignoredTypes)
        {
            if (ignoredTypes != null)
            {
                // Create new authorative "list" of ignored types
                this._ignoredTypes = new HashSet<Type>(ignoredTypes);

                // Pre-Populate combined "ignored/allowed" dictionary with Ignored values
                this._ignoredTypesDerivedIndex = this._ignoredTypes.ToDictionary(value: true);
            }
            else
            {
                this._ignoredTypes = null;
                this._ignoredTypesDerivedIndex = null;
            }
        }


        private void InitializeIgnoredProperties(IEnumerable<ObjectDumperPropertyReference> ignoredProperties)
        {
            if (ignoredProperties != null)
            {
                // Create new authorative "list" of ignored properties
                this._ignoredProperties = ObjectDumperPropertyReference.GetPropertyReferencesIndex(ignoredProperties);
                
                // Pre-Populate combined "ignored/allowed" dictionary with Ignored values
                this._ignoredPropertiesDerivedIndex = new Dictionary<Type, Dictionary<string, bool>>();
                foreach (KeyValuePair<Type, HashSet<string>> ignoredPropertiesEntry in this._ignoredProperties)
                {
                    // Convert Hashset to Dictionary containing "true" (i.e. Property Ignored) values
                    Dictionary<string, bool> indexEntryValue = ignoredPropertiesEntry.Value.ToDictionary(value: true);

                    // Append new Dictionary to result
                    this._ignoredPropertiesDerivedIndex.Add(ignoredPropertiesEntry.Key, indexEntryValue);
                }
            }
            else
            {
                this._ignoredProperties = null;
                this._ignoredPropertiesDerivedIndex = null;
            }
        }



        private void FlagIsTouched(object value)
        {
            _foundElementHashes.Add(value.GetHashCode());
        }

        private bool IsTouched(object value)
        {
            if (value == null)
                return false;

            int hash = value.GetHashCode();
            for (var i = 0; i < _foundElementHashes.Count; i++)
            {
                if (_foundElementHashes[i] == hash)
                    return true;
            }
            return false;
        }

        private bool IsInElementPath(List<object> elementPath, object element)
        {
            return elementPath.Contains(element);
        }


        private bool IsIgnoredObject(object element)
        {
            if (element == null)
            {
                return false;
            }

            return this.IsIgnoredType(element.GetType());
        }

        private bool IsIgnoredType(Type elementType)
        {
            bool isIgnored = false;

            // STEP 1: ABORT if nothing to do
                if (this._ignoredTypes == null)
                {
                    // There are no ignored types specified
                    return false;
                }


            // STEP 2: Check index for previously calculated ignore/allow option
                if (this._ignoredTypesDerivedIndex != null && this._ignoredTypesDerivedIndex.TryGetValue(elementType, out isIgnored))
                {
                    return isIgnored;
                }


            // STEP 3: Calculate whether or not the element type is an ignored type 
                isIgnored = false;
                foreach (Type ignoredType in this._ignoredTypes)
                {
                    if (ignoredType.IsAssignableFrom(elementType))
                    {
                        isIgnored = true;
                        break;
                    }   
                }

            // STEP 4: Cache result of previous step
                this._ignoredTypesDerivedIndex.Add(elementType, isIgnored);

            // RETURN: Result of step 3
            return isIgnored;
        }

        // TODO: Implement this. First, change index order to PropertyName and then dictionary of types
        //private bool IsIgnoredProperty(Type elementType, string propertyName)
        //{
        //    // STEP 1: Perform Quick Search
        //        if ()


        //    // STEP 2: 
        //}

        #endregion // Ignored Elements Tracking






        /// <summary>
        /// Main entry point for ObjectDumper output
        /// </summary>
        /// <param name="element"></param>
        /// <returns></returns>
        private string Dump(object element)
        {
            // STEP 1: Initialise tracking members
                this._output = new StringBuilder();
                this._foundElementHashes = new List<int>();

                int elementPathCapacity = Math.Max(25, Math.Min(this._options.MaxiumumDepth, 255));
                var elementPath = new List<object>(elementPathCapacity);

            // STEP 2: Begin recursion
                this.DumpElement(0, element, elementPath);

            // RETURN: Contents of Output StringBuilder
            return _output.ToString();
        }


        /// <summary>
        /// Recursive Element Dumper
        /// </summary>
        /// <param name="level"></param>
        /// <param name="element"></param>
        private void DumpElement(int level, object element, List<object> elementPath)
        {
            // STEP 1: Include element in Path to current element
                elementPath.Add(element);

            // STEP 2: Prevent infinite recursion
                if ((this._options.MaxiumumDepth > 0) && (level > this._options.MaxiumumDepth))
                {
                    this.Write(level, "... (Maximum Recursion Depth Reached)");
                    goto PROC_RETURN;
                }

            // STEP 2: Handle Simple elements
                if (element == null || element is ValueType || element is string)
                {
                    this.Write(level, FormatValue(element));
                    goto PROC_RETURN;
                }

            //// STEP 3: Handle skipped elements (show object summary only)
            //    if (!this._options.ListObjectDetailMultipleTimes && IsTouched(element))
            //    {
            //        Write(
            //            level,
            //            String.Format(
            //                "{{{0}: \"{1}\"}} (object detail previously listed)",
            //                FormatTypeName(element),
            //                element.ToString()
            //            )
            //        );
            //        return;
            //    }

            // STEP 4: FLAG object as touched
                this.FlagIsTouched(element);

            // STEP 5: Handle ignored elements (show object summary only)
                Type elementType = element.GetType();
                if (this.IsIgnoredType(elementType))
                {
                    this.Write(
                        level,
                        FormatValue(element, showObjectAsSummary: true)
                    );
                    goto PROC_RETURN;
                }

            // STEP 6: DUMP Collections
                // OPTION 6a: Dump Keyed Collection
                    IDictionary dictionaryElement = element as IDictionary;
                    if (dictionaryElement != null)
                    {
                        this.DumpElementAsDictionary(level, dictionaryElement, elementPath);
                        goto PROC_RETURN;
                    }

                // OPTION 6b: Dump List/Enumerable Collection
                    IEnumerable enumerableElement = element as IEnumerable;
                    if (enumerableElement != null)
                    {
                        this.DumpElementAsCollection(level, enumerableElement, elementPath);
                        goto PROC_RETURN;
                    }

            // STEP 7: Dump Objects
                // 7a) Handle Top Level Object (output type name)
                    if (level == 0)
                    {
                        this.Write(level, this.FormatValue(element, showObjectAsSummary:false));      // Outputs type name with ...
                        level++;
                    }

                // 7b) Dump Object Properties as Name/Value pairs
                    this.DumpElementAsObject(level, element, elementPath);
                    goto PROC_RETURN;


            // STEP 8: Remove current object from path and RETURN
            PROC_RETURN:
                elementPath.Remove(elementPath.Count - 1);
                return;
        }


        #region Specialised Object Dumping: Collections

        private void DumpElementAsCollection(int level, IEnumerable enumerableElement, List<object> elementPath)
        {
            int i = 0;
            foreach (object item in enumerableElement)
            {
                string itemName = string.Format("[{0}]", i);

                DumpNameValuePair(level, itemName, item, elementPath);
                i++;
            }
        }

        private void DumpElementAsDictionary(int level, IDictionary dictionaryElement, List<object> elementPath)
        {
            foreach (object key in dictionaryElement.Keys)
            {
                string keyDisplay = key.ToString();
                object item = dictionaryElement[key];

                string itemName = string.Format("[\"{0}\"]", keyDisplay);

                DumpNameValuePair(level, itemName, item, elementPath);
            }
        }


        #endregion // Specialised Object Dumping: Collections



        #region Basic Object Dumping

        /// <summary>
        /// 
        /// </summary>
        /// <param name="level"></param>
        /// <param name="element"></param>
        private void DumpElementAsObject(int level, object element, List<object> elementPath)
        {
            // STEP 1: Get list of public fields and properties
                MemberInfo[] members = element.GetType().GetMembers(BindingFlags.Public | BindingFlags.Instance);

            // STEP 2: Output each Field / Property
                foreach (MemberInfo memberInfo in members)
                {
                    DumpProperty(level, element, memberInfo, elementPath);
                }
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="level"></param>
        /// <param name="element"></param>
        /// <param name="memberInfo"></param>
        private void DumpProperty(int level, object element, MemberInfo memberInfo, List<object> elementPath)
        {
            // STEP 1: Get details of member as field, or as property
                FieldInfo fieldInfo = memberInfo as FieldInfo;
                PropertyInfo propertyInfo = memberInfo as PropertyInfo;

                if (fieldInfo == null && propertyInfo == null)
                {
                    // ABORT if we could not get info
                    return;
                }


            // STEP 2: SKIP ignored properties
                
    
            // STEP 3: Get information about data type of field/property
                Type memberType = (fieldInfo != null)
                    ? fieldInfo.FieldType
                    : propertyInfo.PropertyType;


            // STEP 4: Get value of field/property from object being dumped
                object memberValue = (fieldInfo != null)
                                   ? fieldInfo.GetValue(element)
                                   : propertyInfo.GetValue(element, null);


            // STEP 4: Dump value using appropriate handling
                this.DumpNameValuePair(level, memberInfo.Name, memberValue, elementPath);    

                //if (!this._options.ListObjectDetailMultipleTimes && AlreadyTouched(value))
                //{
                //    Write(
                //        level,
                //        "{0}: {1} (object detail previously listed)",

                //        FormatPropertyName(memberInfo.Name),
                //        FormatValue(value, true)
                //    );  
                //} 
                //else
                //{
                //    DumpNameValuePair(level, memberInfo.Name, value);    
                //}
        }


        /// <summary>
        /// Output 
        /// </summary>
        /// <param name="level"></param>
        /// <param name="name"></param>
        /// <param name="value"></param>
        private void DumpNameValuePair(int level, string name, object value, List<object> elementPath)
        {
            // STEP 1: Get basic information about value
                Type type = (value == null) ? null : value.GetType();
                //bool isEnumerable = (type != null) && typeof(IEnumerable).IsAssignableFrom(type);

            // STEP 2: Output simple values and ignored types without recursion
                bool recurse = true;
                string note = "";

                if (value == null || type.IsValueType || type == typeof(string))
                {
                    recurse = false;
                }
                else if (this.IsIgnoredType(type))
                {
                    recurse = false;
                }
                else if (!this._options.ListObjectDetailMultipleTimes && this.IsTouched(value))
                {
                    recurse = false;
                    note = " (object detail previously listed)";
                }
                else if (this.IsInElementPath(elementPath, value))
                {
                    recurse = false;
                    note = " (backpointer)";
                }

            // STEP 4: Output Value
                this.Write(
                    level: level,
                    format: "{0}: {1}{2}",

                    FormatPropertyName(name),
                    FormatValue(valueObject: value, showObjectAsSummary: !recurse),       // When recurse is false, FormatValue will show object as a summary
                    note        // Reason for summary may be appended to line
                );    

            // STEP 5: Recurse into additional levels
                if (recurse)
                {
                    this.DumpElement(level + 1, value, elementPath); 
                }
        }

        #endregion // Basic Object Dumping



        #region Output Formatting

        /// <summary>
        /// Indent output
        /// </summary>
        /// <param name="level"></param>
        /// <param name="format"></param>
        /// <param name="args"></param>
        private void Write(int level, string format, params object[] args)
        {
            // STEP 1: Prepare leading indent
                string space = new string(' ', level * this._options.IndentSize);

            // STEP 2: Perform token replacement
                if (args != null && args.Length > 0)
                {
                    format = string.Format(format, args);
                }

            // STEP 3: Append to output
                this._output.AppendLine(space + format);
        }


        /// <summary>
        /// Format type names
        /// </summary>
        /// <param name="o"></param>
        /// <returns></returns>
        private string FormatTypeName(object o)
        {
            return (this._options.UseClassShortNames) 
                ? TypeExtensions.GetGenericTypeName(o.GetType()) 
                : o.GetType().FullName;
        }


        /// <summary>
        /// Format property values
        /// </summary>
        /// <param name="valueObject"></param>
        /// <param name="showObjectAsSummary"></param>
        /// <returns></returns>
        private string FormatValue(object valueObject, bool showObjectAsSummary = false)
        {
            // STEP 1: Prepare string representation of value
                string value;
                if (valueObject == null)
                {
                    value = ("null");
                }
                else if (valueObject is DateTime)
                {
                    value = (((DateTime)valueObject).ToShortDateString());
                }
                else if (valueObject is string)
                {
                    value = string.Format("\"{0}\"", valueObject);
                }
                else if (valueObject is char && (char)valueObject == '\0')
                {
                    value = string.Empty;
                }
                else if (valueObject is ValueType)
                {
                    value = (valueObject.ToString());
                }
                else if (valueObject is IEnumerable)
                {
                    value = String.Concat("{", FormatTypeName(valueObject), "[]}...");
                }
                else if (showObjectAsSummary)
                {
                    // Output object type with string summary
                    value = String.Concat("{", FormatTypeName(valueObject), ": \"", valueObject.ToString() , "\"}");
                }
                else
                {
                    // Output Complex Object Header (object type only with elipsis)
                    value = String.Concat("{", FormatTypeName(valueObject), "}...");
                }

            // STEP 2: Insert string representation of value into display template
                string result = String.Format(this._options.PropertySimpleValueFormat, value);

            // RETURN: Fully-formatted value output
            return result;
        }


        /// <summary>
        /// Format property names
        /// </summary>
        /// <param name="propertyName"></param>
        /// <returns></returns>
        private string FormatPropertyName(string propertyName)
        {
            return String.Format(this._options.PropertyNameFormat, propertyName);
        }

        #endregion // Output Formatting

        #endregion // Instance Members



        #region Static Helper Methods

        /// <summary>
        /// Dump an object's contents as a string
        /// </summary>
        /// <param name="element"></param>
        /// <param name="options"></param>
        /// <param name="ignoredTypes"></param>
        /// <param name="ignoredProperties"></param>
        /// <returns></returns>
        public static string Dump(
                object element, 
                ObjectDumperOptions options = null, 
                IEnumerable<Type> ignoredTypes = null, 
                IEnumerable<ObjectDumperPropertyReference> ignoredProperties = null
            )
        {
            var instance = new ObjectDumper(options, ignoredTypes, ignoredProperties);
            return instance.Dump(element);
        }


        #endregion // Static Helper Methods





        

    }
}
