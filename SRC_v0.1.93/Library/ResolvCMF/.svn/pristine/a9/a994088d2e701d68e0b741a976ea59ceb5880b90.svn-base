using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using Resolv.CMF.AccessControl;
using Resolv.CMF.Entities;
using Resolv.CMF.Storage;
using Resolv.CMF.Storage.Data;
using ValueType = Resolv.CMF.Schema.ValueTypes.ValueType;


namespace Resolv.CMF.Schema
{
    #region Supporting Types

    public class PropertyName : CMFName
    {
        public PropertyName(CMFSystem system, Guid domainEID, string name)
            : base(Property.CMFType.GetCMFType(system), domainEID, name)
        {
        }

        public override CMFName NewSiblingName(Guid domainId, string name)
        {
            return new PropertyName(this.System, domainId, name);
        }
    }

    public class PropertyId : NamedCMFObjectId
    {
        public PropertyId(CMFSystem system, Guid id) 
            : base(Property.CMFType.GetCMFType(system), id)
        {
        }
    }

    #endregion



    public class Property : NamedCMFObjectBase<Property.CMFType>, ITitledObject
    {
        #region Static Helper Methods

        // TODO: Remove this code when no longer referenced
        [Obsolete("Classes should be instantiated using their direct constructor, with Init Args and an Object Initialiser. This method will be removed in a future release!")]
        protected static Property NewProperty(CMFEnvironment environment, bool isVirtual, bool save, Guid id, Domain domain, string name, PropertyType propertyType, ValueType propertyValueType, PropertyScope propertyClassifier, PropertyStorageType propertyStorageType, string propertyCLRname, PropertySettings propertySettings, bool? isPersistable = null)
        {
            //var args = new CMFObjectInitArgs(
            //    new PropertyId(environment.System, id),
            //    (isVirtual ? ObjectInitState.Virtual : ObjectInitState.New)
            //);

            var args = new NamedCMFObjectInitArgs
            {
                State = (isVirtual ? ObjectInitState.Virtual : ObjectInitState.New),
                Identifier = new PropertyId(environment.System, id)
            };

            var result = new Property(environment, args) {
                Domain = domain,
                Name = name,

                Type = propertyType,
                ValueType = propertyValueType,
                Scope = propertyClassifier,

                StorageType = propertyStorageType,
                ClrPropertyName = propertyCLRname,
                
                Settings = propertySettings
            };

            if (isPersistable != null)
            {
                result.IsPersistable = isPersistable.Value;
            }


            if ((!isVirtual) && save)
                result.Save();

            return result;
        }

        // TODO: Remove this code when no longer referenced
        [Obsolete]
        public static Property NewProperty(CMFEnvironment environment, Guid id, Domain domain, string name, PropertyType propertyType, ValueType propertyValueType, PropertyScope propertyClassifier, PropertyStorageType propertyStorageType, string propertyCLRname, PropertySettings propertySettings, bool saveImmediately)
        {
            return NewProperty(environment, false, saveImmediately, id, domain, name, propertyType, propertyValueType, propertyClassifier, propertyStorageType, propertyCLRname, propertySettings);
        }

        // TODO: Remove this code when no longer referenced
        [Obsolete]
        public static Property NewVirtualProperty(CMFEnvironment environment, Domain domain, string name, PropertyType propertyType, ValueType propertyValueType, PropertyScope propertyClassifier, PropertyStorageType propertyStorageType, string propertyCLRname, bool? isPersistable = null)
        {
            return NewProperty(environment, true, false, Guid.Empty, domain, name, propertyType, propertyValueType, propertyClassifier, propertyStorageType, propertyCLRname, null, isPersistable);
        }

        // TODO: Remove this code when no longer referenced
        [Obsolete]
        public static Property NewVirtualProperty(CMFEnvironment environment, Guid id, Domain domain, string name, PropertyType propertyType, ValueType propertyValueType, PropertyScope propertyClassifier, PropertyStorageType propertyStorageType, string propertyCLRname, bool? isPersistable = null)
        {
            return NewProperty(environment, true, false, id, domain, name, propertyType, propertyValueType, propertyClassifier, propertyStorageType, propertyCLRname, null, isPersistable);
        }

        #endregion // Static Helper Methods




        #region Instance Members

        #region Field Declarations

        private bool _isLazyLoadable;
        private Guid _settingsEid;
        private PropertySettings _settings;
        private bool _isPersistable;

        private PropertyValuePolicy _propertyValuePolicy;

        #endregion


        #region Constructors

        public Property(CMFEnvironment environment, CMFObjectInitArgs args = null) 
            : base(environment)
        {
            // TEMP CODE: Initialise Non-Property value IsLazyLoadable
            this._isLazyLoadable = true;

            this.Initialize(args, true);
        }


        //// TODO: Retire this
        //public Property(CMFSystem system, Guid id, string name, Domain domain, PropertyType propertyType, PropertyValueType propertyValueType, PropertyClassifier propertyClassifier, PropertyStorageType storageType)
        //    : this(system)
        //{
        //    Id = id;
        //    Name = name;
        //    Domain = domain;

        //    Classifier = propertyClassifier;
        //    Type = propertyType;
        //    ValueType = propertyValueType;
        //    StorageType = storageType;
        //}

        //// TODO: Retire this
        //public Property(CMFSystem system, Guid id, string name, Domain domain, PropertyType propertyType, PropertyValueType propertyValueType, PropertyClassifier propertyClassifier, PropertyStorageType storageType, string clrPropertyName)
        //    : this(system, id, name, domain, propertyType, propertyValueType, propertyClassifier, storageType)
        //{
        //    CLRPropertyName = clrPropertyName;
        //}

        #endregion // Constructors



        #region Public Methods

        /// <summary>
        /// Gets a reference to the associated CMF Type, returning its concrete interface
        /// </summary>
        public Property.CMFType CMFType_Property
        {
            get { return this.GetCMFType() as CMFType;  }
        }


        /// <summary>
        /// Returns the default ("global") value policy for this property, caching it if necessary
        /// </summary>
        /// <returns></returns>
        public PropertyValuePolicy GetDefaultPropertyValuePolicy(EntitySelection entities)
        {
            if (this._propertyValuePolicy == null)
            {
                this._propertyValuePolicy = (this.Settings != null)
                    ? this.Settings.ToPropertyValuePolicy(this, entities)
                    : this.Type.GetDefaultPropertyValuePolicy(this, entities);
            }

            return _propertyValuePolicy;
        }

        #endregion // Public Methods



        #region Public Properties (Data)

        // TODO: Implement proper setters / getters here (with thread safe locking and call to SetValue ... functions)

        /// <summary>
        /// Gets or sets a value that specifies whether values for the property are persistable 
        /// or are "virtual" and exist only in memory. Property definitions that are themselves 
        /// virtual can't normally have persistable values (however, some virtual properties 
        /// that map to built-in properties can be flagged as persistable)
        /// </summary>
        public bool IsPersistable
        {
            get
            {
                // STEP 1: RETURN false if storage type is not recognised
                if (this.StorageType != PropertyStorageType.CMFStorage
                    && this.StorageType != PropertyStorageType.CustomStorage
                    && this.StorageType != PropertyStorageType.CLRStorage)
                {
                    return false;
                }

                // RETURN: TRUE if not a virtual property -or- True/False depending on 
                //         IsPersistable property for recognised storage types
                return (!this.IsVirtual) || this._isPersistable;
            }
            set { this._isPersistable = value; }
        }

        /// <summary>
        /// Gets or sets a value that specifies whether the property values for the property can 
        /// be lazy loaded. Lazy loading is not supported for properties using CLR storage
        /// </summary>
        public bool IsLazyLoadable
        {
            get
            {
                return 
                    this.IsPersistable 
                    && _isLazyLoadable  
                    && (this.StorageType == PropertyStorageType.CMFStorage || this.StorageType == PropertyStorageType.CustomStorage);
            }
            set
            {
                _isLazyLoadable = value;
            }
        }


        /// <summary>
        /// Property class (used to implement single value "simple" properties, or ordered collections, or dictionary collections etc)
        /// </summary>
        public PropertyType Type
        {
            get;
            set;
        }

        /// <summary>
        /// Specifies the type of value stored (e.g. Integer, String, Entity Reference etc)
        /// </summary>
        public ValueType ValueType
        {
            get;
            set;
        }

        /// <summary>
        /// Specifies whether the property is a "class level" property, or can have a value 
        /// specified for each entity. (i.e. the difference between "static" and "instance" 
        /// properties in programming-speak).
        /// </summary>
        public PropertyScope Scope
        {
            get;
            set;
        }

        /// <summary>
        /// Specifies where the in-memory copy of a property will be held.
        /// </summary>
        public PropertyStorageType StorageType
        {
            get;
            set;
        }

        /// <summary>
        /// Specifies the corresponding CLR property, for properties that are stored/mapped 
        /// to a CLR property.
        /// </summary>
        public string ClrPropertyName
        {
            get;
            set;
        }


        /// <summary>
        /// Gets or sets the name of a property in the collection members which acts as a record 
        /// of the item's index in the collection. This can be used as a backpointer. This can be 
        /// left empty if there should be no linked index property
        /// 
        /// TODO: Delete this (move to appropriate PropertySettings subclass)
        /// </summary>
        public string CollectionIndexLinkedPropertyName
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the name of a property in the collection members which acts as a record 
        /// of the item's relationship to the parent. This can be left empty
        /// 
        /// TODO: Delete this (move to appropriate PropertySettings subclass)
        /// </summary>
        public string CollectionParentLinkedPropertyName
        {
            get;
            set;
        }

        /// <summary>
        /// TODO: Delete this (move to appropriate PropertySettings subclass for OrderedChildCollection properties)
        /// </summary>
        public string CollectionItemNextSiblingLinkedPropertyName
        {
            get;
            set;
        }

        /// <summary>
        /// TODO: Delete this (move to appropriate PropertySettings subclass for OrderedChildCollection properties)
        /// </summary>
        public string CollectionItemPreviousSiblingLinkedPropertyName
        {
            get;
            set;
        }


        /// <summary>
        /// Contains a PropertySettings object, with additional settings relating to the behaviour and 
        /// display of the property. At its most basic, it will specify whether a property is read-only, 
        /// or user visible/editable. Custom PropertySettings objects may include additional instructions 
        /// to UI controls to specify how the property should be rendered.
        /// </summary>
        /// <summary>
        /// Domain that the property definition applies to.
        /// </summary>
        public virtual PropertySettings Settings
        {
            get 
            {
                return Entity.GetCachedEntityReference<PropertySettings>(this.Environment, _settingsEid, ref _settings);

                // TODO: This is temporary code. The TargetProperty property should either be removed, or a proper two-way relationship established.
                //var settings = GetCachedEntityReference<PropertySettings>(_settingsEid, ref _settings);
                //if ((settings != null) && (settings.TargetProperty == null))
                //{
                //    settings.TargetProperty = this;
                //}
                //return settings;

            }
            set
            {
                if (SetCachedNamedCMFObjectReferenceAndFlag<PropertySettings>(ref _settingsEid, value, ref _settings))
                {
                    // FLUSH: Cached Data
                    this._propertyValuePolicy = null;

                    // Property has changed. Perform some validation / automatic fixes
                    if ((_settings != null) && String.IsNullOrEmpty(_settings.Name))
                    {
                        _settings.Name = this.Name + ".Default";
                    }
                }
            }
        }

        public virtual Guid SettingsEID
        {
            get { return _settingsEid; }
            set 
            {
                Guid valuePrev = _settingsEid;
                if (SetCachedNamedCMFObjectReferenceAndFlag<PropertySettings>(ref _settingsEid, value, ref _settings))
                {
                    // FLUSH: Cached Data
                    this._propertyValuePolicy = null;

                    // Property has changed. Perform some validation / automatic fixes
                    if ((_settings != null) && String.IsNullOrEmpty(_settings.Name))
                    {
                        _settings.Name = this.Name + ".Default";
                    }
                }
            }
        }


        #endregion // Public Properties (Data)


        #region Public Properties (Derived)

        public string Title
        {
            get
            {
                return (this.Settings != null)
                           ? this.Settings.Title
                           : this.Name;
            }
            set
            {
                throw new ReadOnlyException();
            }
        }
        public bool TitleIsEditable { get { return false; } }

        public string Description
        {
            get
            {
                return (this.Settings != null)
                           ? this.Settings.Description
                           : "";
            }
            set
            {
                throw new ReadOnlyException();
            }            
        }
        public bool DescriptionIsEditable { get { return false; } }

        #endregion



        #region CMFObject Implementation

        protected override OperationResult DoReadProcessData(StorageTableData data, CMFObjectReadArgs args)
        {
            // STEP 1: Read in core fields (ID, Name, Domain, Modified Date)
                OperationResult result = base.DoReadProcessData(data, args);
                if ((result & OperationResult.Failure) == OperationResult.Failure)
                    return result;  

            // STEP 2: Read in fields specific to this class
                var cmfType = this.GetCMFType<Property.CMFType>();

                // FIELD: Scope
                this.Scope = (PropertyScope)data.GetValue(cmfType.StorageField_Scope, 0);

                // FIELD: Storage Type
                this.StorageType = (PropertyStorageType)data.GetValue(cmfType.StorageField_StorageType, 0);

                // FIELD: CLR Property Name
                this.ClrPropertyName = data.GetValueAsString(cmfType.StorageField_CLRPropertyName, null);

                // FIELD: IsPersistable
                this.IsPersistable = data.GetValue(cmfType.StorageField_IsPersistable, true);

                // FIELD: Property Type
                PropertyType type;
                int propertyTypeId = (int)data.GetValue(cmfType.StorageField_PropertyTypeID);
                if (System.PropertyTypes.TryGetValue(propertyTypeId, out type))
                    this.Type = type;
                else
                    throw new IndexOutOfRangeException(String.Format("Property Type ID:{0} is not defined in the System", propertyTypeId));

                // FIELD: Value Type
                ValueType valueType;
                int valueTypeId = (int)data.GetValue(cmfType.StorageField_ValueTypeID);
                if (System.PropertyValueTypes.TryGetValue(valueTypeId, out valueType))
                    this.ValueType = valueType;
                else
                    throw new IndexOutOfRangeException(String.Format("Value Type ID:{0} is not defined in the System", valueTypeId));

                // FIELD: SettingsEID
                this.SettingsEID = data.GetValue<Guid>(cmfType.StorageField_SettingsEID, Guid.Empty);


            // RETURN: Success
            return OperationResult.Success | OperationResult.DataChanged;
        }


        protected override void DoFillReferencedObjectsInfo(List<CMFObjectReference> referencedObjects, ReferenceInfo filter)
        {
            // STEP 1: Get any properties defined by parent class(es)
                base.DoFillReferencedObjectsInfo(referencedObjects, filter);

            // STEP 2: PropertySettings field
                if (_settingsEid != Guid.Empty)
                    referencedObjects.Add(new CMFObjectReference(this, this.Settings, ReferenceInfo.TargetIsChild | ReferenceInfo.TargetIsSourceDependency));
        }


        protected override OperationResult DoInitializeNew(CMFObjectInitArgs args)
        {
            // STEP 1: Call on base functionality
                var result = base.DoInitializeNew(args);
                if (!result.IsSuccess()) return result;

            // STEP 2: Initialise properties
                this.IsPersistable = true;      // Default to Persistable for New properties

            // RETURN: Success
            return result.CombineLinked(OperationResult.Success);
        }

        #endregion // CMFObject Implementation


        #region Equality Testing

        public override CMFIdentifier Identifier
        {
            get { return new PropertyId(this.System, this.Id); }
        }

        #endregion


        #region NamedCMFObject Implementation


        protected override FieldValueCollection DoGetFieldValues()
        {
            // STEP 1: Begin with core field values (ID, Domain, Name + Modified Date, Modified UID)
                var values = base.DoGetFieldValues();

            // STEP 2: Append field values specific to this class
                var cmfType = this.CMFType_Property;

                // FIELD: IsPersistable
                values.Add(cmfType.StorageField_IsPersistable, this.IsPersistable);

                // FIELD: Scope
                values.Add(cmfType.StorageField_Scope, (int)this.Scope);

                // FIELD: Storage Type
                values.Add(cmfType.StorageField_StorageType, (int)this.StorageType);

                // FIELD: CLR Property Name
                values.Add(cmfType.StorageField_CLRPropertyName, this.ClrPropertyName);


                // FIELD: Property Type
                values.Add(cmfType.StorageField_PropertyTypeID, this.Type.Id);

                // FIELD: Value Type
                values.Add(cmfType.StorageField_ValueTypeID, this.ValueType.Id);

                // FIELD: SettingsEID
                values.Add(cmfType.StorageField_SettingsEID, this.SettingsEID);


                // FIELD: Modified Date
                //values.Add(cmfType.StorageField_ModifiedDate, DateTime.UtcNow);

                // FIELD: Modified UID
                //values.Add(cmfType.StorageField_ModifiedUID, Guid.Empty);

            // RETURN: Populated list of fields
            return values;
        }


        #endregion // NamedCMFObject Implementation



        #region ISecurableObject Implementation

        public override Guid OwnerId
        {
            get { return User.SystemUserId; }
            set { throw new NotSupportedException("Cannot set Owner on CMF Property"); }
        }


        // TODO: Require somewhere to be able to assign "default" permissions for thie CMF type (perhaps a Container entity)
        //protected override void DoFillAclParentPaths(List<AclPath> result, AclPath.CMFType aclPathCMFType)
        //{
        //    // STEP 1: Append paths supported by base class(es)
        //        base.DoFillAclParentPaths(result, aclPathCMFType);

        //    // STEP 2: Append "Parent" relationship
        //        //result.Add(this.Environment.AclPaths[aclPathCMFType.AclPathId_EntityClassInstances]);
        //        //result.Add(this.Environment.AclPaths[aclPathCMFType.AclPathId_ObjectChildren]);
        //}

        protected override void DoFillAclChildPaths(List<AclPath> result, AclPath.CMFType aclPathCMFType)
        {
            // STEP 1: Append paths supported by base class(es)
                base.DoFillAclChildPaths(result, aclPathCMFType);

            // STEP 2: Append "Instances" relationship
                result.Add(this.Environment.AclPaths[aclPathCMFType.AclPathId_PropertyValues]);
        }

        #endregion



        #region String Conversion

        /// <summary>
        /// Attempts to parse a string value and generate a new PropertyValue for the specified property/entity combination
        /// </summary>
        /// <param name="input"></param>
        /// <param name="propertyValuePolicy"></param>
        /// <param name="entities">Optional reference to an entity that will be made the "subject" of the new PropertyValue</param>
        /// <param name="output"></param>
        /// <param name="messages"></param>
        /// <returns></returns>
        public OperationResult TryParseValue(string input, PropertyValuePolicy propertyValuePolicy, out PropertyValue output, MessageCollection messages)
        {
            // STEP 1: Check Input
                if (this.Type == null)
                    throw new InvalidOperationException("Property not initialised correctly. The Type is not set");

            // STEP 2: Create new PropertyValue
                PropertyValue value = this.Type.NewPropertyValue(propertyValuePolicy.TargetEntities, this);

            // STEP 3: Delegate to other overload of this method
                OperationResult result = TryParseValue(input, value, propertyValuePolicy, messages);

            // RETURN: New PropertyValue + operation result
            output = value;
            return result;
        }


        /// <summary>
        /// Attempts to update an existing PropertyValue object with the value from a specified string (performing type 
        /// and value-type specific conversion/parsing)
        /// </summary>
        /// <param name="input"></param>
        /// <param name="target"></param>
        /// <param name="propertyValuePolicy"></param>
        /// <param name="messages"></param>
        /// <returns></returns>
        public OperationResult TryParseValue(string input, PropertyValue target, PropertyValuePolicy propertyValuePolicy, MessageCollection messages)
        {
            // STEP 1: Check Input
                if (this.Type == null)
                    throw new InvalidOperationException("Property not initialised correctly. The Type is not set");

                if (!this.Equals(target.Property))
                    throw new InvalidOperationException(String.Format("Target Property Value is not a value for the {0} property", this.Name));

            // STEP 2: Delegate to Property Type parsing procedure
                return this.Type.TryParsePropertyValue(input, target, propertyValuePolicy, messages);
        }

        #endregion // String Conversion



        public override string ToString()
        {
            return String.Concat(
                new string[] {
                    "{CMF Property \"", 
                    this.Name, 
                    ": Type=",
                    this.Type != null ? this.Type.Name : "(NULL)",
                    ", Value Type=",
                    this.ValueType != null ? this.ValueType.Name : "(NULL)",
                    ", Storage=",
                    this.StorageType.ToString(),
                    "\"}"
                }
            );
        }

        #endregion // Instance Members



        #region INotifyPropertyChanged

        public event PropertyChangedEventHandler PropertyChanged;


        protected void OnPropertyChanged(string propertyName)
        {
            this.OnPropertyChanged(new PropertyChangedEventArgs(propertyName));
        }
        protected void OnPropertyChanged(PropertyChangedEventArgs e)
        {
            var handler = this.PropertyChanged;
            if (handler != null)
                handler(this, e);
        }

        #endregion INotifyPropertyChanged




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
                return system.Types[GetKey(typeof(Property.CMFType))];
            }

            #endregion // Static Helper Methods


            #region Constants

            public static readonly string StorageFieldName_PID = "PID";
            public static readonly string StorageFieldName_DomainEID = "DomainEID";
            public static readonly string StorageFieldName_Name = "Name";

            public static readonly string StorageFieldName_IsPersistable = "IsPersistable";
            public static readonly string StorageFieldName_Scope = "Scope";
            public static readonly string StorageFieldName_StorageType = "StorageType";
            public static readonly string StorageFieldName_CLRPropertyName = "CLRPropertyName";

            public static readonly string StorageFieldName_PropertyTypeID = "PropertyTypeID";
            public static readonly string StorageFieldName_ValueTypeID = "ValueTypeID";

            public static readonly string StorageFieldName_SettingsEID = "SettingsEID";
            public static readonly string StorageFieldName_ModifiedDate = "ModifiedDate";
            public static readonly string StorageFieldName_ModifiedUID = "ModifiedUID";

            public static readonly string StorageFieldName_AclId = "ACLID";

            #endregion Constants



            #region Public Properties

            public StorageFieldInfo StorageField_IsPersistable
            {
                get { return StorageTable.GetField(StorageFieldName_IsPersistable); }
            }

            public StorageFieldInfo StorageField_Scope
            {
                get { return StorageTable.GetField(StorageFieldName_Scope); }
            }

            public StorageFieldInfo StorageField_StorageType
            {
                get { return StorageTable.GetField(StorageFieldName_StorageType); }
            }

            public StorageFieldInfo StorageField_CLRPropertyName
            {
                get { return StorageTable.GetField(StorageFieldName_CLRPropertyName); }
            }

            public StorageFieldInfo StorageField_PropertyTypeID
            {
                get { return StorageTable.GetField(StorageFieldName_PropertyTypeID); }
            }

            public StorageFieldInfo StorageField_ValueTypeID
            {
                get { return StorageTable.GetField(StorageFieldName_ValueTypeID); }
            }

            public StorageFieldInfo StorageField_SettingsEID
            {
                get { return StorageTable.GetField(StorageFieldName_SettingsEID); }
            }

            #endregion



            #region CMFType Implementation

            public CMFType(CMFSystem system)
                : base(system)
            {
            }


            protected override string DoGetTitle()
            {
                return "Property Definition";
            }
            protected override string DoGetDescription()
            {
                return "A property definition specifies the type, name and other parameters of a \"field\" that can be attached to an entity type.";
            }



            public override IList<ICMFObjectLibrary> GetLibraries(CMFEnvironment environment)
            {
                return new ICMFObjectLibrary[] { environment.Properties };
            }

            public override CMFObject NewObject(CMFEnvironment environment)
            {
                return new Property(environment);
            }

            protected override OperationResult DoInitializeStorage(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment, StorageSchemaInitializeArgs args)
            {
                throw new NotImplementedException();
            }

            #endregion



            #region NamedCMFObject.CMFType Implementation

            public override bool NameIsOptional
            {
                get { return false; }
            }

            public override CMFIdentifier NewCMFId(Guid id)
            {
                return new PropertyId(this.System, id);
            }

            public override CMFName NewCMFName(Guid domainEID, string name)
            {
                return new PropertyName(this.System, domainEID, name);
            }

            public override StorageTableInfo StorageTable
            {
                get { return System.StorageSchema_RSCMFV1.Table_Properties; }
            }

            public override StorageFieldInfo StorageField_ID {
                get { return StorageTable.GetField(StorageFieldName_PID); }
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


        }

        #endregion  // CMF Type
    }




}