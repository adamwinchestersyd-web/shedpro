using System;
using System.Collections.Generic;
using System.Reflection;
using System.IO;
using System.Collections.Specialized;
using Resolv.CMF.AccessControl;
using Resolv.CMF.Entities;
using Resolv.CMF.Storage;
using Resolv.CMF.Storage.Data;
using Resolv.Extensions.System;


namespace Resolv.CMF.Schema
{
    #region Supporting Types

    public static class ClassExtensions
    {
        public static string GetCLRAssemblyName(this Type item)
        {
            return Path.GetFileName(Assembly.GetAssembly(item).CodeBase);
        }

        public static string GetCLRClassName(this Type item)
        {
            return item.FullName;
        }
    }


    public class ClassName : CMFName
    {
        public ClassName(CMFSystem system, Guid domainId, string name)
            : base(Class.CMFType.GetCMFType(system), domainId, name)
        {
        }

        public ClassName(CMFSystem system, Class cmfClass)
            : base(Class.CMFType.GetCMFType(system), cmfClass)
        {
        }


        public override CMFName NewSiblingName(Guid domainId, string name)
        {
            return new ClassName(this.System, domainId, name);
        }
    }


    public class ClassId : NamedCMFObjectId
    {
        public ClassId(CMFSystem system, Guid eid)
            : base(Class.CMFType.GetCMFType(system), eid)
        {
        }


    }

    #endregion // Supporting Types




    /// <summary>
    /// Represents a Type of Entity - which is in turn a collection of 
    /// Schemata (where each Schema can be thought of like an "interface" 
    /// in OO programming terms).
    /// </summary>
    public class Class : NamedCMFObjectBase<Class.CMFType>, ITitledObject
    {
        #region Static Members

        // TODO: Remove this code (when references cleaned up)
        [Obsolete("Classes should be instantiated using their direct constructor, with Init Args and an Object Initialiser. This method will be removed in a future release!")]
        protected static Class NewClass(CMFSystem system, bool isVirtual, bool save, Guid id, Domain domain, string name, string title, string description, Class baseClass, string clrAssemblyName, string clrEntityTypeClassName, IEnumerable<Schema> schemata)
        {
            var args = new NamedCMFObjectInitArgs()
            {
                Id = new ClassId(system, id),
                State = (isVirtual ? ObjectInitState.Virtual : ObjectInitState.New)
            };

            var result = new Class(system.Global, args)
            {
                Domain = domain,
                Name = name,

                Title = title,
                Description = description,

                Base = baseClass,

                EntityTypeAssemblyName = clrAssemblyName,
                EntityTypeClassName = clrEntityTypeClassName
            };

            result.Schemata.Add(schemata);

            if ((!isVirtual) && save)
                result.Save();

            return result;
        }

        [Obsolete("Classes should be instantiated using their direct constructor, with Init Args and an Object Initialiser. This method will be removed in a future release!")]
        public static Class NewClass(Guid id, Domain domain, string name, string title, string description, Class baseClass, Type entityType, IEnumerable<Schema> schemata, bool saveImmediately)
        {
            string clrAssemblyName = "";
            string clrEntityTypeClassName = "";

            if (entityType != null)
            {
                clrAssemblyName = entityType.GetCLRAssemblyName();
                clrEntityTypeClassName = entityType.GetCLRClassName();
            }

            return NewClass(domain.System, false, saveImmediately, id, domain, name, title, description, baseClass, clrAssemblyName, clrEntityTypeClassName, schemata);
        }




        /// <summary>
        /// Returns a "list" of the properties that are common to every entity 
        /// in the specified collection.
        /// </summary>
        /// <param name="classes">Collection of CMF class definition objects. This collection can 
        /// be generated from a list of entities (of various types) using the 
        /// <seealso>Entity.GetUniqueClassesInCollection</seealso> method.</param>
        /// <param name="groupSettableOnly">
        /// If set to TRUE then only properties marked as "group settable" will be included. This 
        /// is useful for building lists of common properties which can be assigned a value in one 
        /// operation - as may be used in a property-sheet style control.
        /// </param>
        /// <returns></returns>
        public static Dictionary<string, Property> GetCommonProperties(IEnumerable<Class> classes, bool groupSettableOnly, bool userVisibleOnly)
        {
            // Initialise Result
            var properties = new Dictionary<string, Property>();

            // STEP 1: Abort if nothing to do (i.e. there are no classes in the source 
            //         collection)
                if (classes == null)
                    return properties;

                IEnumerator<Class> classesEnumerator = classes.GetEnumerator();
                if (!classesEnumerator.MoveNext())
                    return properties;

            // STEP 2: Initialise working variables
                // 2a) Class Count
                    int iClassCount = 0;

                // 2b) Get reference to parent system from first class
                    PropertyLibrary systemProperties = classesEnumerator.Current.Environment.Properties;

                // 2c) Initialise remaining working vars
                    Dictionary<string, int> propertyCounts = new Dictionary<string, int>();

            // STEP 3: Determine which properties (if any) are common to the 
            //         specified classes
                Domain domainPrev = null;
                Domain domain = null;
                foreach (Class cmfClass in classes)
                {
                    iClassCount++; // Increment the class counter
                    string className = cmfClass.Name;

                    // Determine which domain this class is within
                        // TODO: Refine this code to allow for classes in different domains (but ensure that all domains are in the same lineage)
                        domain = cmfClass.Domain;

                        if ((domainPrev != null) && (!domain.Equals(domainPrev)))
                            throw new ArgumentException("Cannot find common properties for classes belonging to different domains (this feature may be implemented in future versions of the CMF)", "classes");
                        else
                            domainPrev = domain;

                    // Enumerate properties in the current class
                    foreach (Property cmfProperty in cmfClass.PropertiesByName.Values)
                    {
                        string propertyName = cmfProperty.Name;
                        bool isValidResult = true;

                        // Extra processing if any "filters" are enabled
                        if (groupSettableOnly || userVisibleOnly)
                        {
                            // Get property settings from property
                            PropertySettings settings = cmfClass.GetPropertySettings(propertyName);
                            isValidResult = (settings != null);

                            // Filter out non group settable properties if requested
                            isValidResult = isValidResult && ((groupSettableOnly & settings.IsGroupSettable) || !groupSettableOnly);

                            // Filter out non user visible properties if requested
                            isValidResult = isValidResult && ((userVisibleOnly & settings.IsUserVisible) || !userVisibleOnly);
                        }

                        // Add -or- update property counts
                        if (iClassCount == 1)
                        {
                            // This is the first time we have encountered the property, and 
                            // we're still looking at the first class.
                            if (isValidResult)
                                propertyCounts.Add(propertyName, 1);
                        }
                        else if (propertyCounts.ContainsKey(propertyName))
                        {
                            // If we are already past the first class then there is no way that 
                            // this property could be common to every class and we may as well 
                            // save a bit of time and forget entirely about maintaining a count 
                            // for it (hence we check that the property was found in the first 
                            // class above)

                            if (isValidResult)
                            {
                                // Increment the occurance count
                                propertyCounts[propertyName] = propertyCounts[propertyName] + 1;
                            }
                            else
                            {
                                // We have found a variation of the property that is *not*  
                                // settable (due to filters). We should remove the property from 
                                // the result set.
                                propertyCounts.Remove(propertyName);
                            }
                        }

                    }   // Next Property
                }   // Next Class


            // STEP 4: Prepare the final "list" of properties - ensuring we only include 
            //         properties that were found in every class.
                foreach (KeyValuePair<string, int> propertyCount in propertyCounts)
                {
                    string propertyName = propertyCount.Key;

                    if (propertyCount.Value == iClassCount)
                    {
                        // Property was found in all classes. Add it to the result set
                        properties.Add(propertyName, systemProperties.GetItem(domain.Id, propertyName));
                    }
                }


            // RETURN: Collection of properties, matching specified criteria, which are 
            //         common to all entities in the specified collection
            return properties;
        }


        #endregion // Static Members



        #region Instance Members

        #region Field Declarations

        private Guid _baseId;
        private string _entityTypeAssemblyName = "";
        private string _entityTypeClassName = "";
        private EntityType _entityType;

        private bool _isAbstract;
        private EntityScope _entityScope;

        private string _title;
        private string _description;

        private readonly Dictionary<string, Property> _propertiesVirtual;

        private bool _schemataIsLoaded;
        private CMFOrderedSingleReferenceCollection<Schema, Schema.CMFType> _schemata;

        
        private bool _propertiesSettingsIsLoaded;
        private NamedCMFObjectKeyedSingleReferenceCollection<Entity, Guid, Entity.EntityType> _propertiesSettings;
        private Dictionary<string, PropertySettings> _propertiesSettingsByName;

        private List<Schema> _schemataFlattened;
        private Dictionary<Guid, Schema> _schemataFlattenedById;

        private List<Property> _propertiesFlattened;
        private Dictionary<string, Property> _propertiesFlattenedByName;
        
        private Dictionary<string, Schema> _propertiesSchema;

        #endregion


        #region Constructors

        public Class(CMFEnvironment environment)
            : base(environment)
        {
            // Initialise "Virtual Properties" collection
            _propertiesVirtual = new Dictionary<string, Property>();
        }

        public Class(CMFEnvironment environment, CMFObjectInitArgs args) 
            : this(environment)
        {
            this.Initialize(args);
        }

        #endregion


        public override string ToString()
        {
            return String.Concat(
                new string[] {
                    "{CMF Class \"", 
                    this.Name, 
                    "\": Base=\"",
                    this.Base != null ? this.Base.Name : "(NONE)",
                    "\"",
                    "}"
                }
            );
        }


        #region Public Properties

        public string Title
        {
            get { return _title; }
            set { SetValueAndFlag(ref _title, value); }
        }

        public bool TitleIsEditable
        {
            get { return true; }
        }

        public string Description
        {
            get { return _description; }
            set { SetValueAndFlag(ref _description, value); }
        }

        public bool DescriptionIsEditable
        {
            get { return true; }
        }

        /// <summary>
        /// Sets or gets the base class. All schemata used in the base class 
        /// will then be available to the derived class.
        /// </summary>
        public Class Base
        {
            get
            {
                if (Environment == null)
                {
                    // TODO: Implement custom exception class for CMFObjectNotInitialized
                    throw new InvalidOperationException("Cannot get Base class because this class is not correctly initialised with a CMFEnvironment reference");
                }

                return NamedCMFObject.GetNamedCMFObjectReference<Class>(this.Environment.Classes, _baseId);
            }
            set 
            { 
                if (SetNamedCMFObjectReferenceAndFlag<Class>(ref _baseId, value))
                {
                    this.RefreshEntityScope();
                } 
            }
        }

        /// <summary>
        /// Gets or sets the base class using a GUID Id.
        /// </summary>
        public Guid BaseId
        {
            get { return _baseId; }
            set 
            { 
                if (SetValueAndFlag<Guid>(ref _baseId, value))
                {
                    this.RefreshEntityScope();
                } 
            }
        }

        /// <summary>
        /// Ensure that entity scope of entities of this class is not less restrictive than parents
        /// </summary>
        private void RefreshEntityScope()
        {
            if (this.Base == null)
                return;

            if (this.Base.EntityScope == EntityScope.Embedded)
                this.EntityScope = EntityScope.Embedded;
        }



        /// <summary>
        /// Specifies whether entities of this class can be directly created or not. 
        /// Abstract classes cannot have entities created (and serve only as base 
        /// types for other entity classes)
        /// </summary>
        public bool IsAbstract
        {
            get { return _isAbstract; }
            set { SetValueAndFlag<bool>(ref _isAbstract, value); }
        }


        /// <summary>
        /// Specifies what scope entities of this class will exist in. Embedded entities may only be 
        /// defined as children of a global entity (which is linked as the ScopeContainer on 
        /// creation). Global entities have their ScopeContainer set to the environment.
        /// </summary>
        public EntityScope EntityScope
        {
            get { return _entityScope; }
            set { SetValueAndFlag(ref _entityScope, value); }
        }


        /// <summary>
        /// Gets all sub-classes of this class, recursing a specified maximum 
        /// number of levels. The default is -1, which will return all descendents 
        /// of this class, with no limit on the depth of the tree.
        /// </summary>
        /// <param name="levels"></param>
        /// <param name="includeThisClass">Specify TRUE to include this class in the result</param>
        /// <returns></returns>
        public List<Class> GetSubclasses(int levels = -1, bool includeThisClass = false)
        {
            var result = new Dictionary<Guid, Class>();

            // Ensure no recursion back into self
            result.Add(this.Id, this);

            // Recursively populate inheritence tree
            this.FillSubClasses(result, 1, levels);

            // Leave this class in result if requested
            if (!includeThisClass)
            {
                result.Remove(this.Id);
            }

            return new List<Class>(result.Values);
        }

        protected void FillSubClasses(Dictionary<Guid, Class> result, int levelCurrent, int levelMax)
        {
            // STEP 1: ABORT if we have reached maximum depth
                if ((levelMax != -1) && (levelCurrent > levelMax))
                    return;

            // STEP 2: Add immediate children of this class, and recurse into those children
                foreach (Class entityClass in this.Environment.Classes.GetChildClasses(this.Domain, this))
                {
                    // Prevent infinite recursion
                    if (result.ContainsKey(entityClass.Id))
                        continue;

                    // Append class to result
                    result.Add(entityClass.Id, entityClass);

                    // Recurse to get grandchildren
                    entityClass.FillSubClasses(result, levelCurrent + 1, levelMax);
                }
        }


        /// <summary>
        /// Names the associated .Net Common Language Runtime assembly in which 
        /// the associated .Net CLR class can be found. This is typically an 
        /// .exe or .dll file
        /// </summary>
        public string EntityTypeAssemblyName
        {
            get { return _entityTypeAssemblyName; }
            set
            {
                if (_entityTypeAssemblyName == value)
                    return;

                _entityType = null;     // Invalidate cached data
                _entityTypeAssemblyName = value;
            }
        }


        /// <summary>
        /// Names the associated .Net Type used to provide metadata and 
        /// factory methods for entities of this class
        /// </summary>
        public string EntityTypeClassName
        {
            get { return _entityTypeClassName; } 
            set
            {
                if (_entityTypeClassName == value)
                    return;

                _entityType = null;    // Invalidate cached data
                _entityTypeClassName = value;
            }
        }


        /// <summary>
        /// Returns the EntityType (Type info / factory) used to instantiate Entity 
        /// objects of this class.
        /// </summary>
        public bool TryGetEntityType(out EntityType entityType, bool directEntityTypeOnly = false)
        {
            // STEP 1: Initialise result
                entityType = null;

            // STEP 2: ABORT if nothing to do
                if (String.IsNullOrEmpty(this.EntityTypeClassName) && directEntityTypeOnly)
                {
                    return false;
                }

            // STEP 3: Instantiate CLR Entity Type if need be
                if (!String.IsNullOrEmpty(this.EntityTypeClassName))
                {
                    // TODO: Attempt to get a reference from the System CMFTypes collection before instantiating a new object

                    // 3a) Establish which assembly the CLR Type is defined in
                        Assembly assembly = null;
                        try 
                        {
                            assembly = String.IsNullOrEmpty(this.EntityTypeAssemblyName) ? 
                                Assembly.GetExecutingAssembly() : 
                                Assembly.LoadFrom(this.EntityTypeAssemblyName);
                        } 
                        catch {}

                        if (assembly == null)
                            throw new ArgumentException(String.Format("Could not load specified assembly \"{0}\" for entity class \"{1}\".", this.EntityTypeAssemblyName, this.Name));

                    // 3b) Attempt to instantiate the EntityType using reflection
                        Type clrType = assembly.GetType(this.EntityTypeClassName, true);     // Will throw a TypeLoadException if "throw error" argument is provided and set true

                    // 3c) Instantiate Entity Type, first attempting to instantiate the entity type with a single 
                    //     parameter constructor, then trying a two-parameter constructor that includes class name
                        if ((clrType != null) && !clrType.IsAbstract)
                        {
                                // Try single-parameter constructor
                                ConstructorInfo clrConstruct = clrType.GetConstructor(new Type[] { typeof(CMFSystem) });
                                if (clrConstruct != null)
                                {
                                    entityType = clrConstruct.Invoke(new object[] { this.System }) as EntityType;
                                }
                                else
                                {
                                    // Try two-parameter constructor
                                    clrConstruct = clrType.GetConstructor(new Type[] { typeof(CMFSystem), typeof(string) });
                                    if (clrConstruct != null)
                                        entityType = clrConstruct.Invoke(new object[] { this.System, this.Name }) as EntityType;
                                }
                        }
                }

            // STEP 4: Recurse into parent class if allowed/required
                if (entityType == null && !directEntityTypeOnly)
                {
                    if (this.Base != null)
                    {
                        return this.Base.TryGetEntityType(out entityType);
                    }
                }

            // RETURN: TRUE if an entity type could be found
            return (entityType != null);
        }

        /// <summary>
        /// Returns the EntityType (Type info / factory) used to instantiate Entity 
        /// objects of this class.
        /// </summary>
        public EntityType EntityType
        {
            get
            {
                // STEP 1: Get entity type
                    if (this._entityType == null)
                    {
                        if (!this.TryGetEntityType(out this._entityType, directEntityTypeOnly: false))
                        {
                            throw new InvalidOperationException(String.Format("Could not get a CMF Entity Type for Class {0}", this.Name));    
                        }
                        
                    }
                    
                // RETURN stored CLR Entity Type reference
                return _entityType;
            }
        }

        /// <summary>
        /// Gets or sets the ClassName / AssemblyName properties using a CLR Type object
        /// </summary>
        public Type EntityTypeClass
        {
            get { return this.EntityType.GetType(); }
            set
            {
                if (value != null)
                {
                    this.EntityTypeAssemblyName = value.GetCLRAssemblyName();
                    this.EntityTypeClassName = value.GetCLRClassName();
                }
                else
                {
                    this.EntityTypeAssemblyName = "";
                    this.EntityTypeClassName = "";
                }
            }
        }

        /// <summary>
        /// Collection of Schema objects, defining properties of the class and 
        /// their storage mechanisms
        /// </summary>
        public CMFOrderedSingleReferenceCollection<Schema, Schema.CMFType> Schemata
        {
            get
            {
                // STEP 1: Load values if required
                    this.SchemataLoad(forceLoad: false);

                // RETURN: Schemata collection
                return _schemata;
            }
        }
        private bool SchemataLoad(bool forceLoad)
        {
            // STEP 1: Lazy Initialise "Schemata" collection
                if (_schemata == null)
                {
                    var tblSchemata = System.StorageSchema_RSCMFV1.Table_ClassesSchemata;

                    _schemata = new CMFOrderedSingleReferenceCollection<Schema, Schema.CMFType>(
                        this,
                        this.Environment.Schemata,
                        tblSchemata,
                        tblSchemata.GetField(CMFType.StorageFieldName_Schemata_CID),            // Parent Object (Class)
                        tblSchemata.GetField(CMFType.StorageFieldName_Schemata_SID),            // Referenced Object (Schema)
                        tblSchemata.GetField(CMFType.StorageFieldName_Schemata_Order),          // Reference Item Order in Collection
                        tblSchemata.GetField(CMFType.StorageFieldName_Schemata_RowID)           // Row Primary Key
                    );

                    _schemata.CollectionChanged += new NotifyCollectionChangedEventHandler(_schemata_CollectionChanged);
                }

            // STEP 2: Load data if required or requested
                if (!forceLoad && (!this.IsExisting || this._schemataIsLoaded)) 
                    return false;

                this._schemata.Read(this.Environment.StorageDevice, new CMFObjectReadArgs(ObjectDetailLevel.ALL));
                this._schemataIsLoaded = true;

            // STEP 3: Refresh object Detail property
                RefreshDetail();

            return true;
        }



        /// <summary>
        /// Accessor and convenience setter for Schemata collection (accepting 
        /// generic IEnumerable values)
        /// </summary>
        public IEnumerable<Schema> SchemataList
        {
            get
            {
                foreach (Schema item in this.Schemata)
                {
                    yield return item;
                }
            }
            set
            {
                this.Schemata.Clear();

                if (value == null)
                    return;

                foreach (Schema item in value)
                {
                    this.Schemata.Add(item);
                }
            }
        }


        /// <summary>
        /// Gets the schema that included the specified property in this class
        /// </summary>
        /// <param name="property"></param>
        /// <returns></returns>
        public Schema GetSchemaFor(Property property)
        {
            if (property == null)
                throw new ArgumentNullException("property");

            return GetSchemaFor(property.Name);
        }


        /// <summary>
        /// Gets the schema that included the specified property in this class
        /// </summary>
        /// <param name="propertyName"></param>
        /// <returns></returns>
        public Schema GetSchemaFor(string propertyName)
        {
            if (_propertiesSchema == null)
                RefreshCachedData();

            Schema result;
            if (_propertiesSchema == null || !_propertiesSchema.TryGetValue(propertyName, out result))
                result = null;

            return result;
        }


        /// <summary>
        /// Returns TRUE if the specified schema is included (either by being directly added to this 
        /// class, or inherited from one of the parent classes).
        /// </summary>
        /// <param name="schema"></param>
        /// <returns></returns>
        public bool IsSchemaIncluded(Schema schema)
        {
            if (_schemataFlattenedById == null)
                RefreshCachedData();

            return _schemataFlattenedById.ContainsKey(schema.Id);
        }


        /// <summary>
        /// Returns a list of all schemata referenced by the class. This is automatically generated and 
        /// includes schemata referenced by this class and all base classes.
        /// </summary>
        public IList<Schema> PropertiesSchemata
        {
            get
            {
                if (_schemataFlattened == null)
                    RefreshCachedData();

                return _schemataFlattened.AsReadOnly();
            }
        }

        /// <summary>
        /// Returns a list of all properties available in the class. This is automatically generated and 
        /// includes properties linked to this class via referenced schemas, all properties (persistent 
        /// and virtual) from the base class and any virtual properties added to this class.
        /// </summary>
        public IList<Property> Properties
        {
            get
            {
                if (this._propertiesFlattened == null)
                    RefreshCachedData();

                return this._propertiesFlattened.AsReadOnly();
            }
        }

        /// <summary>
        /// Flattened collection of all properties available in the Class, indexed by property name. This 
        /// is automatically generated and includes properties linked to this class via referenced 
        /// schemas, all properties (persistent and virtual) from the base class and any virtual 
        /// properties added to this class.
        /// </summary>
        protected Dictionary<string, Property> PropertiesByName
        {
            get
            {
                if (_propertiesFlattenedByName == null)
                    RefreshCachedData();

                return _propertiesFlattenedByName;
            }
        }


        /// <summary>
        /// Gets a property definition matching the specified name
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public Property GetProperty(string name)
        {
            return this.PropertiesByName[name];
        }


        /// <summary>
        /// Attempts to retrieve a property definition included in this class, which matches the specified 
        /// name. Returns TRUE if found, or FALSE if not.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="property"></param>
        /// <returns></returns>
        public bool TryGetProperty(string name, out Property property)
        {
            return this.PropertiesByName.TryGetValue(name, out property);
        }


        /// <summary>
        /// Returns TRUE if the class contains the specified property
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public bool ContainsProperty(string name)
        {
            return this.PropertiesByName.ContainsKey(name);
        }


        /// <summary>
        /// Flattened collection of all property settings overrides for this class, and 
        /// any parent classes.
        /// </summary>
        internal Dictionary<string, PropertySettings> PropertiesSettingsByName 
        {
            get
            {
                if (_propertiesSettingsByName == null)
                    RefreshPropertiesSettingsByName();
                
                return _propertiesSettingsByName;
            }
        }




        /// <summary>
        /// Collection of Schema objects, defining properties of the class and 
        /// their storage mechanisms
        /// </summary>
        public NamedCMFObjectKeyedSingleReferenceCollection<Entity, Guid, Entity.EntityType> PropertiesSettings
        {
            get
            {
                // STEP 1: Ensure loaded
                    PropertiesSettingsLoad(forceLoad: false);

                // RETURN: Schemata collection
                return _propertiesSettings;
            }
        }
        private bool PropertiesSettingsLoad(bool forceLoad)
        {
            // STEP 1: Lazy Initialise "Property Settings" collection
                if (this._propertiesSettings == null)
                {
                    var tblPropertiesSettings = System.StorageSchema_RSCMFV1.Table_ClassesPropertiesSettings;

                    _propertiesSettings = new NamedCMFObjectKeyedSingleReferenceCollection<Entity, Guid, Entity.EntityType>(
                        parent: this,
                        library: this.Environment.Entities,
                        storageTable: tblPropertiesSettings,

                        parentObjectIdField: tblPropertiesSettings.GetField(CMFType.StorageFieldName_Schemata_CID), // Parent Object (Class)
                        keyField: tblPropertiesSettings.GetField(CMFType.StorageFieldName_PropertiesSettings_PID), // Reference Item Order in Collection
                        referencedObjectIdField: tblPropertiesSettings.GetField(CMFType.StorageFieldName_PropertiesSettings_SettingsEID), // Referenced Object (Schema)
                        rowIdField: tblPropertiesSettings.GetField(CMFType.StorageFieldName_Schemata_RowID) // Row Primary Key
                        )
                    {
                        DefaultInitArgs = new EntityInitArgs(ObjectInitState.Existing)
                        {
                            Detail = ObjectDetailLevel.Summary,
                        }
                    };

                    _propertiesSettings.UnorderedCollectionChanged += _propertiesSettings_UnorderedCollectionChanged;
                }

            // STEP 2: Read in data if required or requested
                if (!forceLoad && (!this.IsExisting || this._propertiesSettingsIsLoaded))
                    return false;

                this._propertiesSettings.Read(this.Environment.StorageDevice, new CMFObjectReadArgs(ObjectDetailLevel.Summary));
                this._propertiesSettingsIsLoaded = true;

            // STEP 3: Refresh object Detail property
                RefreshDetail();

            return true;
        }

        void _propertiesSettings_UnorderedCollectionChanged(object sender, Extensions.System.UnorderedCollectionChangedEventArgs e)
        {
            // STEP 1: Validate state
                if (e == null)
                    throw new InvalidOperationException("UnorderedCollectionChanged event raised without event arguments!");

            // STEP 2: FLAG that object has changed
                this.FlagChanged();

            // STEP 3: Get reference to "key" value (from key ID in collection), with 
            //         additional information about the key (e.g. it's human-friendly name)
                Property keyProperty = GetProperty(e.Key);

            // STEP 4: Update PropertiesByName collection (or flush it if widespread changes 
            //         have occurred in the source collection)
                switch (e.Action)
                {
                    case NotifyCollectionChangedAction.Add:
                    case NotifyCollectionChangedAction.Replace:
                        if (keyProperty != null)
                        {
                            var valueNative = e.Value as PropertySettings;
                            if ((valueNative != null) && (this._propertiesSettingsByName != null))
                                this._propertiesSettingsByName[keyProperty.CMFName.Name] = valueNative;
                        }
                        break;

                    case NotifyCollectionChangedAction.Remove:
                        if ((keyProperty != null) && (this._propertiesSettingsByName != null))
                            this._propertiesSettingsByName.Remove(keyProperty.CMFName.Name);

                        break;

                    case NotifyCollectionChangedAction.Reset:
                        // Invalidate entire collection. Will be rebuilt on next access
                        this._propertiesSettingsByName = null;
                        break;
                }
        }

        private void RefreshPropertiesSettingsByName()
        {
            if (this._propertiesSettingsByName == null)
                this._propertiesSettingsByName = new Dictionary<string, PropertySettings>();

            foreach (var item in this.PropertiesSettings)
            {
                var property = this.Environment.Properties[item.Key];
                var propertySettings = item.Value as PropertySettings;

                if (propertySettings == null)
                    throw new InvalidOperationException("Invalid entity has been added to Class.PropertySettings collection. Items must be derived from PropertySettings.");

                this._propertiesSettingsByName[property.CMFName.Name] = propertySettings;
            }
        }



        private Property GetProperty(object propertyId)
        {
            if (propertyId == null)
                return null;

            Guid key = (Guid) propertyId;

            return (key != Guid.Empty) 
                ? this.Environment.Properties[key] 
                : null;
        }






        /// <summary>
        /// Gets a reference to the associated CMF Type, returning its concrete interface
        /// </summary>
        public Class.CMFType CMFType_Class
        {
            get { return this.GetCMFType() as Class.CMFType; }
        }


        /// <summary>
        /// Returns true if this class inherits from the specified base class
        /// </summary>
        /// <param name="baseClass"></param>
        /// <returns></returns>
        public bool InheritsFrom(Class baseClass)
        {
            foreach (var classItem in this.GetBaseClasses(true))
            {
                if (classItem == baseClass)
                    return true;                
            }
            return false;
        }


        public bool InheritsFrom(string baseClassName)
        {
            Class baseClass = this.Environment.Classes.GetItem(this.DomainId, baseClassName);
            if (baseClass == null)
                throw new ArgumentException("Base Class Name not Found");

            return this.InheritsFrom(baseClass);
        }



        public IEnumerable<Class> GetBaseClasses(bool includeThisClass = false)
        {
            Class currentClass = (includeThisClass) ? this : this.Base;

            while (currentClass != null)
            {
                yield return currentClass;

                currentClass = currentClass.Base;
            }
        }


        /// <summary>
        /// Returns a new, uninitialised, entity of this class.
        /// </summary>
        /// <returns></returns>
        public Entity NewEntity()
        {
            return this.EntityType.NewEntity(this.Environment, new EntityInitArgs { State = ObjectInitState.UNINITIALIZED, Class = this });
        }


        #endregion // Public Properties



        #region Public Methods

        /// <summary>
        /// Adds a property to the properties collection
        /// </summary>
        /// <param name="property"></param>
        /// <returns>A reference to the property added (syntax sugar useful for method chaining)</returns>
        public Property RegisterVirtualProperty(Property property)
        {
            if (property.State == ObjectState.UNINITIALIZED)
                property.Initialize(new CMFObjectInitArgs(ObjectInitState.Virtual));
            
            if (!property.IsVirtual)
                throw new ArgumentException("Cannot add a property from storage. Virtual property definitions must be constructed in code");

            // STEP 1: Register property with this class
                this._propertiesVirtual[property.Name] = property;

            // STEP 2: Invalidate cached "flat list" of properties
                this.InvalidateCachedData();

            // STEP 3: Register virtual property with the system
                // TODO: Build better "collision" detection into CMFObjectLibrary class
                Property propExisting;
                if (!this.Environment.Properties.TryGetItem(property.Id, out propExisting))
                    this.Environment.Properties.RegisterItem(property);

            // RETURN: Reference to specified property, for method chaining
            return property;
        }


        /// <summary>
        /// Adds, or removes a custom set of settings for a specified property for 
        /// this class, and any derived classes. To remove custom settings, pass 
        /// in a null settings argument.
        /// </summary>
        /// <param name="property"></param>
        /// <param name="settings">A PropertySettings object, or NULL to remove existing custom settings</param>
        public void RegisterPropertySettings(Property property, PropertySettings settings)
        {
            // STEP 1: Check Input
                if (property == null)
                    throw new ArgumentException("Property must contain a reference to a valid property object", "property");

            // STEP 2: Add, or remove settings from overrides
                if (!this.PropertiesByName.ContainsKey(property.Name))
                {
                    throw new ArgumentException(String.Format("Cannot add custom settings for property {0} in class {1} because the class does not contain the property.", property.Name, this.Name), "property");
                }

            // STEP 3: Add or remove custom settings
                if (settings != null)
                {
                    // OPTION 2a: Add custom settings
                    this.PropertiesSettings[property.Id] = settings;
                }
                else if (_propertiesSettings.ContainsKey(property.Id))
                {
                    // OPTION 2b: Remove current settings
                    this.PropertiesSettings.Remove(property.Id);
                }

            // TODO: Raise an event to say that property settings have been changed. 
            //       This should be caught by the classCollection for the current System 
            //       and then propagated to any derived classes that are sharing the settings.
        }



        /// <summary>
        /// Returns the PropertySettings that are effective for the specified property 
        /// in this class. If there are any class specific property settings, those will 
        /// be returned. Otherwise, the global ("default") settings for the property 
        /// will be returned.
        /// </summary>
        /// <param name="propertyName"></param>
        /// <returns></returns>
        public PropertySettings GetPropertySettings(string propertyName)
        {
            // STEP 1: Look for custom settings for this class (this "flattened" collection 
            //         also includes any property settings that are linked to super-classes 
            //         from which this class inherits properties/settings)
                PropertySettings propertySettings;
                if (TryGetPropertySettingsClassOverride(propertyName, out propertySettings))
                {
                    return propertySettings;
                }

            // STEP 2: Get default settings for the property
                // 2a) Check that property is defined for this class
                if (!this.PropertiesByName.ContainsKey(propertyName))
                {
                    throw new ArgumentException(
                        String.Format("Property \"{0}\" not found in class \"{1}\". Cannot get property settings", propertyName, this.Name),
                        "propertyName"
                    );                                    
                }

                // 2b) RETURN default settings
                return this.PropertiesByName[propertyName].Settings;

        }

        /// <summary>
        /// Search up the hierarchy of classes, looking for class-specific property settings
        /// </summary>
        /// <param name="propertyName"></param>
        /// <param name="result"></param>
        /// <returns></returns>
        private bool TryGetPropertySettingsClassOverride(string propertyName, out PropertySettings result)
        {
            // STEP 1: Look in this class
                if (this.PropertiesSettingsByName.TryGetValue(propertyName, out result))
                {
                    return true;
                }

            // STEP 2: Recurse into parent if possible
                if (this.Base != null && this.BaseId != this.Id)
                {
                    // TODO: Consider caching data for better performance
                    return this.Base.TryGetPropertySettingsClassOverride(propertyName, out result);
                }

            // RETURN: Not found
            return false;
        }


        /// <summary>
        /// Gets a property value policy for the specified property. This takes into account any 
        /// property settings overrides for this class, or any parent classes.
        /// </summary>
        /// <param name="propertyName"></param>
        /// <returns></returns>
        public PropertyValuePolicy GetClassValuePolicy(string propertyName)
        {
            // STEP 1: Get reference to specified property
                Property property = this.PropertiesByName[propertyName];

            // STEP 2: Get active property settings object for the specified property
                PropertySettings settings = GetPropertySettings(propertyName);

            // RETURN: NULL (if no property settings) - or - property settings object active 
            //         for the specified property in this class
            if (settings == null)
                return null;

            // RETURN: Property Value Policy for class-specific settings
            return settings.ToPropertyValuePolicy(property, new EntitySelection(this.Domain));
        }


        internal void InvalidateCachedData()
        {
            this._schemataFlattened = null;
            this._schemataFlattenedById = null;

            this._propertiesFlattened = null;
            this._propertiesFlattenedByName = null;
            this._propertiesSettingsByName = null;

            this._propertiesSchema = null;
        }


        protected void RefreshDetail()
        {
            if (this._propertiesSettingsIsLoaded && this._schemataIsLoaded)
                this.Detail = ObjectDetailLevel.AllProperties;
            else
                this.Detail = ObjectDetailLevel.SelectedProperties;
        }

        /// <summary>
        /// Refreshes the flattened list of properties
        /// </summary>
        internal void RefreshCachedData()
        {
            // STEP 1: Initialise collections
                // 1a-OLD) Only bother to perform "existing item" tracking if there is an existing collection
                    //Dictionary<string, Property> propertiesCurrent = (this._properties == null) ? null : new Dictionary<string, Property>();                

                // 1a) Ensure that Schema collection is initialised *before* re-initialising 
                //     cached data (as initialising Schema collection may reset the cached collections)
                    var schemata = this.Schemata;

                // 1b) Lazy-initialise properties collection
                    if (this._propertiesFlattened == null)
                        this._propertiesFlattened = new List<Property>();

                    if (this._propertiesFlattenedByName == null)
                        this._propertiesFlattenedByName = new Dictionary<string, Property>();

                // 1c) Clear schemata "flattened" collection
                    this._schemataFlattened = new List<Schema>();
                    this._schemataFlattenedById = new Dictionary<Guid, Schema>();

                // 1d) Clear property --> schema mapping
                    this._propertiesSchema = new Dictionary<string, Schema>();


            // STEP 2: Refresh Parent Properties (if applicable) and import properties / schemata 
            //         from parent
                if (this.Base != null)
                {
                    foreach (Property prop in this.Base.Properties)
                    {
                        this._propertiesFlattened.Add(prop);
                        this._propertiesFlattenedByName[prop.Name] = prop;

                        var schema = this.Base.GetSchemaFor(prop);

                        // Store Property --> Schema mapping
                        this._propertiesSchema.Add(prop.Name, schema);
                    }

                    foreach (Schema schema in this.Base.PropertiesSchemata)
                    {
                        this._schemataFlattened.Add(schema);
                        this._schemataFlattenedById[schema.Id] = schema;
                    }
                }

            // STEP 3: Include virtual properties
                foreach (Property prop in this._propertiesVirtual.Values)
                {
                    this._propertiesFlattened.Add(prop);
                    this._propertiesFlattenedByName[prop.Name] = prop;
                }

            // STEP 4: Include properties from schemata that are linked to *this* class
                foreach (Schema schema in schemata)
                {
                    foreach (Property prop in schema.Properties)
                    {
                        this._propertiesFlattened.Add(prop);
                        this._propertiesFlattenedByName[prop.Name] = prop;

                        // Store Property --> Schema mapping
                        this._propertiesSchema.Add(prop.Name, schema);
                    }

                    this._schemataFlattened.Add(schema);
                    this._schemataFlattenedById[schema.Id] = schema;
                }



        }

        #endregion // Public Methods



        #region CMFObject Implementation


        protected override OperationResult OnWrite(CMFObjectWriteArgs args)
        {
            // STEP 1: Delegate to base functionality
                OperationResult result = base.OnWrite(args);

            // STEP 2: Write schemata collection
                result = result.CombineLinked(this.Schemata.Write(args.OperationType));

            // STEP 3: Write Property Settings Overrides
                result = result.CombineLinked(this.PropertiesSettings.Write(args.OperationType));

            return result;
        }


        protected override OperationResult DoInitializeNew(CMFObjectInitArgs args)
        {
            // STEP 1: Delegate to base functionality
                var result = base.DoInitializeNew(args);
                if (!result.IsSuccess())
                    return result;

            // STEP 2: Initialise Property Values
                this.EntityScope = EntityScope.Global;

            // RETURN: SUCCESS, or Failure if last step failed
            return result;
        }


        protected override OperationResult DoReadProcessData(StorageTableData data, CMFObjectReadArgs args)
        {
            // STEP 1: Read in core fields (ID, Name, Domain, Modified Date)
                OperationResult resultBase = base.DoReadProcessData(data, args);
                if (!resultBase.IsSuccess())
                    return resultBase;

            // STEP 2: Read in fields specific to this class
                var cmfType = this.CMFType_Class;

                // FIELD: Title
                this.Title = data.GetValue(cmfType.StorageField_Title).ToString();

                // FIELD: Description
                this.Description = data.GetValue(cmfType.StorageField_Description).ToString();

                // FIELD: Entity Scope
                this.EntityScope = data.GetValue<EntityScope>(cmfType.StorageField_EntityScope, EntityScope.UNDEFINED);

                // FIELD: Is Abstract
                this.IsAbstract = data.GetValue<bool>(cmfType.StorageField_IsAbstract, false);

                // FIELD: Base Class ID
                this.BaseId = data.GetValue<Guid>(cmfType.StorageField_BaseCID, Guid.Empty);

                // FIELD: CLR Assembly Name
                this.EntityTypeAssemblyName = data.GetValue(cmfType.StorageField_CLRAssemblyName).ToString();

                // FIELD: CLR EntityType Class Name
                this.EntityTypeClassName = data.GetValue(cmfType.StorageField_CLREntityTypeClassName).ToString();

            // STEP 3: Read (by querying database) custom collections
                if (args.LoadDetail.HasFlag(ObjectDetailLevel.FlagPropertiesAll))
                {
                    // 3a) Schemata
                        SchemataLoad(forceLoad: true);

                    // 3b) Property Settings overrides
                        PropertiesSettingsLoad(forceLoad: true);
                }

            // RETURN: Success
            return OperationResult.Success | OperationResult.DataChanged;
        }


        #endregion // CMFObject Implementation


        #region Equality Testing

        public override CMFIdentifier Identifier
        {
            get { return new ClassId(this.System, this.Id); }
        }

        #endregion


        #region NamedCMFObject Implementation


        protected override FieldValueCollection DoGetFieldValues()
        {
            // STEP 1: Begin with core field values (ID, Domain, Name)
                var values = base.DoGetFieldValues();

            // STEP 2: Append field values specific to this class
                var cmfType = this.CMFType_Class;

                // FIELD: Title
                values.Add(cmfType.StorageField_Title, this.Title);

                // FIELD: Description
                values.Add(cmfType.StorageField_Description, this.Description);


                // FIELD: CLR Assembly Name
                values.Add(cmfType.StorageField_CLRAssemblyName, this.EntityTypeAssemblyName);

                // FIELD: CLR EntityType Class Name
                values.Add(cmfType.StorageField_CLREntityTypeClassName, this.EntityTypeClassName);

                // FIELD: Base Class ID
                values.Add(cmfType.StorageField_BaseCID, this.BaseId);

                // FIELD: Is Abstract
                values.Add(cmfType.StorageField_IsAbstract, this.IsAbstract);

                // FIELD: Is Abstract
                values.Add(cmfType.StorageField_EntityScope, this.EntityScope);


            // RETURN: Populated list of fields
            return values;
        }


        protected override void DoFillReferencedObjectsInfo(List<CMFObjectReference> referencedObjects, ReferenceInfo filter)
        {
            // STEP 1: Delegate to base method(s)
                base.DoFillReferencedObjectsInfo(referencedObjects, filter);

            // STEP 2: Add Base class reference
                var baseClassReferenceInfo = ReferenceInfo.TargetIsSourceDependency | ReferenceInfo.TargetIsParent;
                if ((filter & baseClassReferenceInfo) != ReferenceInfo.UNDEFINED)
                {
                    if (this.Base != null)
                    {
                        referencedObjects.Add(new CMFObjectReference(this, this.Base, baseClassReferenceInfo));
                    }                    
                }

            // STEP 3: Add reference info for every schema referenced. Properties are in turn a 
            //         dependency of Schemata, so there is no need to include property reference info
                var schemataReferenceInfo = ReferenceInfo.TargetIsSourceDependency;
                if ((filter & schemataReferenceInfo) != ReferenceInfo.UNDEFINED)
                {
                    foreach (var schemaItem in this.Schemata)
                    {
                        if (schemaItem == null) continue;
                        referencedObjects.Add(new CMFObjectReference(this, schemaItem, schemataReferenceInfo));
                    }
                }

            // STEP 4: Add reference info for every class-specific PropertySettings object referenced
                var psReferenceInfo = ReferenceInfo.TargetIsSourceDependency | ReferenceInfo.TargetIsChild;
                if ((filter & psReferenceInfo) != ReferenceInfo.UNDEFINED)
                {
                    foreach (var settingsItem in this.PropertiesSettings.Values)
                    {
                        if (settingsItem == null) continue;
                        referencedObjects.Add(new CMFObjectReference(this, settingsItem, psReferenceInfo));
                    }
                }
        }

        #endregion // NamedCMFObject Implementation



        #region ISecurableObject Implementation

        public override Guid OwnerId
        {
            get { return User.SystemUserId; }
            set { throw new NotSupportedException("Cannot set Owner on CMF Class"); }
        }

        protected override void DoFillAclParentLinks(List<AclParentLink> result, AclPath aclPath)
        {
            // STEP 1: Append parents known about by base class(es)
                base.DoFillAclParentLinks(result, aclPath);

            // STEP 2: Append entity-specific parents
                // OPTION 2a: Parent Object
                if (aclPath.Id == AclPath.CMFType.AclPathIdValue_ObjectChildren)
                {
                    if (this.Base != null)
                    {
                        result.Add(new AclParentLink(this.Base, AclPath.CMFType.AclPathIdValue_ObjectChildren));
                    }
                }

                // OPTION 2a: Parent Class
                if (aclPath.Id == AclPath.CMFType.AclPathIdValue_EntityClassInstances)
                {
                    if (this.Base != null)
                    {
                        result.Add(new AclParentLink(this.Base, AclPath.CMFType.AclPathIdValue_EntityClassInstances));
                    }
                }
        }

        protected override void DoFillAclParentPaths(List<AclPath> result, AclPath.CMFType aclPathCMFType)
        {
            // STEP 1: Append paths supported by base class(es)
                base.DoFillAclParentPaths(result, aclPathCMFType);

            // STEP 2: Append "Parent" relationship
                result.Add(DoCustomizeAclPath(this.Environment.AclPaths[aclPathCMFType.AclPathId_ObjectChildren]));

            // STEP 3: Append "Instances" relationship
                result.Add(DoCustomizeAclPath(this.Environment.AclPaths[aclPathCMFType.AclPathId_EntityClassInstances]));
        }


        protected override void DoFillAclChildPaths(List<AclPath> result, AclPath.CMFType aclPathCMFType)
        {
            // STEP 1: Append paths supported by base class(es)
                base.DoFillAclChildPaths(result, aclPathCMFType);

            // STEP 2: Append "Parent" relationship
                result.Add(DoCustomizeAclPath(this.Environment.AclPaths[aclPathCMFType.AclPathId_ObjectChildren]));

            // STEP 3: Append "Instances" relationship
                result.Add(DoCustomizeAclPath(this.Environment.AclPaths[aclPathCMFType.AclPathId_EntityClassInstances]));
        }

        protected virtual AclPath DoCustomizeAclPath(AclPath path)
        {
            if (path.Id == AclPath.CMFType.AclPathIdValue_ObjectChildren)
            {
                path = path.CopyAs<AclPath>(this.Environment, CopyDepth.InstanceAndProperties);
                path.LabelUp = "Parent class, for this class";
                path.LabelDown = "Derived classes";
            }

            if (path.Id == AclPath.CMFType.AclPathIdValue_EntityClassInstances)
            {
                path = path.CopyAs<AclPath>(this.Environment, CopyDepth.InstanceAndProperties);
                path.LabelUp = "Parent class, for entities of this class";
                path.LabelDown = "Entities of this class";
            }

            return path;
        }


        protected override void DoFillAclParentPathsEffective(List<AclPath> result, AclPath.CMFType aclPathCMFType)
        {
            // STEP 1: Append paths used by base class(es)
                base.DoFillAclParentPathsEffective(result, aclPathCMFType);

            // STEP 2: Use permissions inherited from parent/child path
                result.Add(this.Environment.AclPaths[aclPathCMFType.AclPathId_ObjectChildren]);                
        }

        #endregion



        #region Private Methods
        #endregion



        #region Event Handlers

        private void _schemata_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            this.InvalidateCachedData();
            this.FlagChanged();
        }

        #endregion



        #endregion // Instance Members



        #region CMF Type Class


        new public class CMFType : NamedCMFObject.CMFType
        {
            #region Static Helper Methods

            /// <summary>
            /// Returns the single instance of this type defined within the specified CMFSystem. Each instance may be 
            /// configured differently with per-system options.
            /// </summary>
            /// <param name="system"></param>
            /// <returns></returns>
            public static CMF.Schema.CMFType GetCMFType(CMFSystem system)
            {
                return system.Types[GetKey(typeof(Class.CMFType))];
            }

            #endregion // Static Helper Methods



            #region Constants

            public static readonly string StorageFieldName_CID = "CID";
            public static readonly string StorageFieldName_DomainEID = "DomainEID";
            public static readonly string StorageFieldName_Name = "Name";

            public static readonly string StorageFieldName_BaseCID = "BaseCID";
            public static readonly string StorageFieldName_EntityTypeAssemblyName = "EntityTypeAssemblyName";
            public static readonly string StorageFieldName_EntityTypeClassName = "EntityTypeClassName";

            public static readonly string StorageFieldName_Title = "Title";
            public static readonly string StorageFieldName_Description = "Description";

            public static readonly string StorageFieldName_EntityScope = "EntityScope";
            public static readonly string StorageFieldName_IsAbstract = "IsAbstract";

            public static readonly string StorageFieldName_ModifiedDate = "ModifiedDate";
            public static readonly string StorageFieldName_ModifiedUID = "ModifiedUID";

            public static readonly string StorageFieldName_AclId = "ACLID";

            public static readonly string StorageFieldName_Schemata_RowID = "RowID";
            public static readonly string StorageFieldName_Schemata_SID = "SID";
            public static readonly string StorageFieldName_Schemata_CID = "CID";
            public static readonly string StorageFieldName_Schemata_Order = "Order";

            public static readonly string StorageFieldName_PropertiesSettings_RowID = "RowID";
            public static readonly string StorageFieldName_PropertiesSettings_CID = "CID";
            public static readonly string StorageFieldName_PropertiesSettings_PID = "PID";
            public static readonly string StorageFieldName_PropertiesSettings_SettingsEID = "SettingsEID";

            #endregion Constants


            #region Public Properties

            public StorageFieldInfo StorageField_Title
            {
                get { return StorageTable.GetField(StorageFieldName_Title); }
            }

            public StorageFieldInfo StorageField_Description
            {
                get { return StorageTable.GetField(StorageFieldName_Description); }
            }

            public StorageFieldInfo StorageField_BaseCID
            {
                get { return StorageTable.GetField(StorageFieldName_BaseCID); }
            }

            public StorageFieldInfo StorageField_CLRAssemblyName
            {
                get { return StorageTable.GetField(StorageFieldName_EntityTypeAssemblyName); }
            }

            public StorageFieldInfo StorageField_CLREntityTypeClassName
            {
                get { return StorageTable.GetField(StorageFieldName_EntityTypeClassName); }
            }

            public StorageFieldInfo StorageField_IsAbstract
            {
                get { return StorageTable.GetField(StorageFieldName_IsAbstract); }
            }

            public StorageFieldInfo StorageField_EntityScope
            {
                get { return StorageTable.GetField(StorageFieldName_EntityScope); }
            }

            #endregion



            #region Public Methods



            #endregion // Public Methods



            #region CMFType Implementation

            public CMFType(CMFSystem system)
                : base(system)
            {

            }

            protected override string DoGetTitle()
            {
                return "Entity Class";
            }
            protected override string DoGetDescription()
            {
                return "An entity class defines a type of entity by specifying behaviour as well as which property definitions will make up entities of the type.";
            }


            public override CMFObject NewObject(CMFEnvironment environment)
            {
                return new Class(environment);
            }

            protected override OperationResult DoInitializeStorage(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment, StorageSchemaInitializeArgs args)
            {
                throw new NotImplementedException();
            }

            public override IList<ICMFObjectLibrary> GetLibraries(CMFEnvironment environment)
            {
                return new ICMFObjectLibrary[] { environment.Classes };
            }

            #endregion



            #region NamedCMFObject.CMFType Implementation

            public override CMFObjectInitArgs NewObjectInitArgs(CMFEnvironment environment, ObjectInitState state)
            {
                // NOTE: Using default load detail of ALL results in stack overflows 
                //       when populating core classes / property settings. The delayed 
                //       loading of PropertySettings in classes is CRITICAL!
                return new NamedCMFObjectInitArgs(state) { Detail = ObjectDetailLevel.Key | ObjectDetailLevel.Summary };
            }

            public override bool NameIsOptional
            {
                get { return false; }
            }

            public override CMFIdentifier NewCMFId(Guid id)
            {
                return new ClassId(this.System, id);
            }

            public override CMFName NewCMFName(Guid domainEID, string name)
            {
                return new ClassName(this.System, domainEID, name);
            }

            public override StorageTableInfo StorageTable
            {
                get { return System.StorageSchema_RSCMFV1.Table_Classes; }
            }

            public override StorageFieldInfo StorageField_ID
            {
                get { return StorageTable.GetField(StorageFieldName_CID); }
            }

            public override StorageFieldInfo StorageField_Name
            {
                get { return StorageTable.GetField(StorageFieldName_Name); }
            }

            public override StorageFieldInfo StorageField_DomainEID
            {
                get { return StorageTable.GetField(StorageFieldName_DomainEID); }
            }

            public override StorageFieldInfo StorageField_ModifiedDate
            {
                get { return StorageTable.GetField(StorageFieldName_ModifiedDate); }
            }

            public override StorageFieldInfo StorageField_ModifiedUID
            {
                get { return StorageTable.GetField(StorageFieldName_ModifiedUID); }
            }

            public override StorageFieldInfo StorageField_AclId
            {
                get { return StorageTable.GetField(StorageFieldName_AclId); }
            }

            public override StorageFieldInfo StorageField_OwnerId
            {
                get { return null; }
            }

            #endregion // NamedCMFObject.CMFType Implementation


            public StorageTableInfo StorageTable_Schemata
            {
                get { return System.StorageSchema_RSCMFV1.Table_ClassesSchemata; }
            }

        }

        #endregion // CMF Type Class

    }

}
