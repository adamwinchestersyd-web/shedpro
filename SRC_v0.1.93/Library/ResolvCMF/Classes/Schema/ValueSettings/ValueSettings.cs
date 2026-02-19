using System;
using Resolv.CMF.Entities;
using Resolv.CMF.Storage;

namespace Resolv.CMF.Schema
{
    public abstract class ValueSettings : Entity
    {
        #region Static Helper Methods


        /// <summary>
        /// Syntax shorthand used to set default property value settings on a specified property
        /// </summary>
        public static void SetDefaultValueSettings(Guid domainId, string propertyName, ValueSettings settings)
        {
            if (settings == null)
                throw new ArgumentNullException("settings");

            var environment = settings.Environment;

            var property = environment.Properties.GetItem(domainId, propertyName); // Exception will be thrown if property not found

            // Delegate to another overload to do the work
            SetDefaultValueSettings(property, settings);
        }


        /// <summary>
        /// Syntax shorthand used to set default property value settings on a specified property
        /// </summary>
        public static void SetDefaultValueSettings(Guid propertyId, ValueSettings settings)
        {
            if (settings == null)
                throw new ArgumentNullException("settings");

            var environment = settings.Environment;

            var property = environment.Properties[propertyId]; // Exception will be thrown if property not found

            // Delegate to another overload to do the work
            SetDefaultValueSettings(property, settings);
        }

        /// <summary>
        /// Shorthand to assign property settings to the specified property, saving the settings and the assignment
        /// </summary>
        /// <param name="property"></param>
        /// <param name="settings"></param>
        public static void SetDefaultValueSettings(Property property, ValueSettings settings)
        {
            if (property == null)
                throw new ArgumentNullException("property");

            var propertySettings = property.Settings;
            if (propertySettings == null)
                throw new InvalidOperationException(String.Format("Cannot set Value Settings for property {0} as there are no Property Settings defined.", property.Name));

            propertySettings.SetValueSettings(settings);

            var result = propertySettings.Save(new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced });

            if (!result.IsSuccess())
            {
                throw new Exception("Internal Error: Unknown error when saving revised PropertySettings (after assigning default ValueSettings)");
            }
        }

        /// <summary>
        /// Set class-specific value settings override for a specified property. If the specified property 
        /// does not have a property settings override for the class, then the default property settings 
        /// will be duplicated.
        /// </summary>
        /// <param name="environment"></param>
        /// <param name="entityClassId"></param>
        /// <param name="propertyId"></param>
        /// <param name="settings"></param>
        public static void SetClassValueSettings(CMFEnvironment environment, Guid entityClassId, Guid propertyId, ValueSettings settings)
        {
            if (entityClassId == Guid.Empty)
                throw new ArgumentOutOfRangeException("entityClassId");

            if (propertyId == Guid.Empty)
                throw new ArgumentOutOfRangeException("propertyId");

            if (environment == null)
                throw new ArgumentNullException("environment");

            var entityClass = environment.Classes[entityClassId];
            var property = environment.Properties[propertyId];

            SetClassValueSettings(entityClass, property, settings);
        }

        /// <summary>
        /// Set class-specific value settings override for a specified property. If the specified property 
        /// does not have a property settings override for the class, then the default property settings 
        /// will be duplicated.
        /// </summary>
        /// <param name="entityClass"></param>
        /// <param name="property"></param>
        /// <param name="settings"></param>
        /// <param name="fieldKey"></param>
        public static void SetClassValueSettings(Class entityClass, Property property, ValueSettings settings, string fieldKey = null)
        {
            // STEP 1: Check arguments
            if (entityClass == null)
                throw new ArgumentNullException("entityClass");

            if (property == null)
                throw new ArgumentNullException("property");

            // STEP 2: Check to see if there are any PropertySettings overrides for the specified property, or create a new PropertySettingsOverride from the default property settings.
            Entity propertySettingsEntity;
            if (!entityClass.PropertiesSettings.TryGetValue(property.Id, out propertySettingsEntity))
            {
                // Duplicate default property settings if possible
                if (property.Settings == null)
                {
                    throw new Exception(
                        String.Format("Cannot set ValueSettings override for property {0} in class {1} because there is no existing PropertySettings override.", property.Name, entityClass.Name));                    
                }

                propertySettingsEntity = property.Settings.Duplicate();
            }

            PropertySettings propertySettings = propertySettingsEntity as PropertySettings;
            if (propertySettings == null)
            {
                throw new Exception(String.Format("Internal Error: Object returned for Property Settings override of \"{0}\" property in \"{1}\" class was not of the correct type.", property.Name, entityClass.Name));
            }

            // STEP 3: Apply the value settings
            propertySettings.SetValueSettings(settings, fieldKey);

            // STEP 4: Save modified / created objects to storage
            var result = propertySettings.Save(new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced });

            if (!result.IsSuccess())
            {
                throw new Exception("Internal Error: Unknown error when saving revised Property (after assigning default PropertySettings)");
            }
        }


        #endregion // Static Helper Methods



        #region constants

        protected const string PROPNAME_IsOptional = "ValueSettings.IsOptional";
        protected const string PROPNAME_EmptyLabel = "ValueSettings.EmptyLabel";

        #endregion

        #region Field Declarations

        private bool _isOptional;
        private EntityPropertyValueStatus _isOptionalStatus;

        private string _emptyLabel;
        private EntityPropertyValueStatus _emptyLabelStatus;

        #endregion // Field Declarations


        #region Constructors

        protected ValueSettings(CMFEnvironment environment, Guid domainId, string className, EntityInitArgs args)
            : base(environment, domainId, className, args)
        {
        }

        #endregion // Constructors


        #region Public Methods

        /// <summary>
        /// Returns a ValuePolicy object from these value settings
        /// </summary>
        /// <param name="property"></param>
        /// <param name="targetEntities"> </param>
        /// <param name="targetFieldKey"> </param>
        /// <returns></returns>
        public ValuePolicy ToValuePolicy(Property property, EntitySelection targetEntities, string targetFieldKey = null)
        {
            // STEP 1: Check arguments
                if (property == null)
                    throw new ArgumentNullException("property");

            // STEP 2: Instantiate new value policy
                var result = this.DoNewValuePolicy(property, targetFieldKey, targetEntities);

            // STEP 3: Perform initialisation of value policy properties
                this.DoFillValuePolicy(result, property);

            // RETURN: Value policy object, initialised with details from this Settings object
            return result;
        }

        #endregion // Public Methods


        #region Entity Properties

        /// <summary>
        /// Specifies whether an empty/null value is allowed. Note that this is different to whether an 
        /// empty string, or "false" or zero value is allowed.
        /// </summary>
        public virtual bool IsOptional
        {
            get { return GetValue(EntityType.PROPNAME_IsOptional, _isOptionalStatus, ref _isOptional); }
            set { SetSimplePropertyValue(EntityType.PROPNAME_IsOptional, value, PropertySetArgs.UserSpecifiedValue); }
        }

        /// <summary>
        /// Specifies a default (text) representation to be used in place of empty (null) values
        /// </summary>
        public virtual string EmptyLabel
        {
            get { return GetValue(EntityType.PROPNAME_EmptyLabel, _emptyLabelStatus, ref _emptyLabel); }
            set { SetSimplePropertyValue(EntityType.PROPNAME_EmptyLabel, value, PropertySetArgs.UserSpecifiedValue); }
        }

        /// <summary>
        /// Gets or sets the default value for the field
        /// </summary>
        public abstract object DefaultValue { get; set; }

        #endregion // Entity Properties


        #region ValueSettings Implementation

        /// <summary>
        /// Instantiates a new value policy of the appropriate type for this type of value settings. 
        /// Initialisation of the value policy should be done separately in DoFillValuePolicy. 
        /// Overrides of this method should not call base implementations.
        /// </summary>
        /// <param name="targetProperty"> </param>
        /// <param name="targetFieldKey"> </param>
        /// <param name="targetEntities"> </param>
        /// <returns></returns>
        protected abstract ValuePolicy DoNewValuePolicy(Property targetProperty, string targetFieldKey, EntitySelection targetEntities);

        /// <summary>
        /// Initialises properties of the specified value policy using these settings. When 
        /// overriding this method the base implementation should be called.
        /// </summary>
        /// <param name="policy"></param>
        /// <param name="property"></param>
        protected virtual void DoFillValuePolicy(ValuePolicy policy, Property property)
        {
            policy.IsNullable = this.IsOptional;
            policy.DefaultValue = this.DefaultValue;
            policy.NullLabel = this.EmptyLabel;
        }

        #endregion // ValueSettings Implementation


        // ================================================================================
        #region Entity Implementation


        protected override PropertyValue DoGetCustomPropertyValue(Property property)
        {
            switch (property.Name)
            {
                case PROPNAME_IsOptional:
                    return new SimplePropertyValue(this, property, this._isOptional);

                case PROPNAME_EmptyLabel:
                    return new SimplePropertyValue(this, property, this._emptyLabel);

                default:
                    return base.DoGetCustomPropertyValue(property);
            }


        }

        protected override PropertySetResult DoSetCustomPropertyValue(Property property, PropertyValue propertyValue, PropertyValue previousPropertyValue, PropertySetArgs args, PropertyAssignmentType assignmentType)
        {
            switch (property.Name)
            {
                case PROPNAME_IsOptional:
                    return SetSimpleValue(ref this._isOptional, property, propertyValue, previousPropertyValue, false);

                case PROPNAME_EmptyLabel:
                    return SetSimpleValue(ref this._emptyLabel, property, propertyValue, previousPropertyValue, "");

                default:
                    return base.DoSetCustomPropertyValue(property, propertyValue, previousPropertyValue, args, assignmentType);
            }
        }

        protected override EntityPropertyValueStatus DoGetCustomPropertyValueStatus(Property property)
        {
            switch (property.Name)
            {
                case PROPNAME_IsOptional:
                    return this._isOptionalStatus;

                case PROPNAME_EmptyLabel:
                    return this._emptyLabelStatus;

                default:
                    return base.DoGetCustomPropertyValueStatus(property);
            }

        }

        protected override bool DoSetCustomPropertyValueStatus(Property property, EntityPropertyValueStatus status)
        {
            switch (property.Name)
            {
                case PROPNAME_IsOptional:
                    this._isOptionalStatus = status;
                    return true;

                case PROPNAME_EmptyLabel:
                    this._emptyLabelStatus = status;
                    return true;

                default:
                    return base.DoSetCustomPropertyValueStatus(property, status);
            }
        }


        #endregion // Entity Implementation
        // ================================================================================




        #region Factory / Initialiser Methods
        #endregion // Factory / Initialiser Methods


        #region Entity Type Definition

        public new class EntityType : EntityTypeBase
        {
            #region CMF Constants

            public static readonly Guid CMF_SCHEMAID_ValueSettings = new Guid("0BA7B6C6-3E0E-406B-B695-B2BAA408D3BE");

            public static readonly Guid CMF_CLASSID = new Guid("32151AC8-61EA-4118-B3A6-362F1B6CE833");
            public const string CMF_CLASSNAME = "ValueSettings";

            public static readonly Guid PROPID_IsOptional = new Guid("1DEF70C2-7752-45E8-B659-F36CA1F02FC0");
            public const string PROPNAME_IsOptional = ValueSettings.PROPNAME_IsOptional;

            public static readonly Guid PROPID_EmptyLabel = new Guid("3B291DB9-1850-4241-BF82-CAFC20542EB5");
            public const string PROPNAME_EmptyLabel = ValueSettings.PROPNAME_EmptyLabel;

            #endregion //CMF Constants



            public EntityType(CMFSystem system)
                : base(system)
            {
            }



            #region CMFType Implementation


            protected override OperationResult DoInitializeStorageProperties(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies

                // STEP 2: Create new objects
                    new Property(environment)
                    {
                        Id = PROPID_IsOptional,
                        Domain = environment.Root,
                        Name = PROPNAME_IsOptional,
                        InitialState = ObjectInitState.New,

                        Type = SimplePropertyType.Instance,
                        ValueType = RSCMFV1.ValueTypes.Boolean,
                        StorageType = PropertyStorageType.CustomStorage,
                    }.Save();

                    new Property(environment)
                    {
                        Id = PROPID_EmptyLabel,
                        Domain = environment.Root,
                        Name = PROPNAME_EmptyLabel,
                        InitialState = ObjectInitState.New,

                        Type = SimplePropertyType.Instance,
                        ValueType = RSCMFV1.ValueTypes.String,
                        StorageType = PropertyStorageType.CustomStorage,
                    }.Save();


                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageSchemata(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                // STEP 2: Create new objects
                    new Schema(environment)
                    {
                        Id = CMF_SCHEMAID_ValueSettings,
                        Domain = environment.Root,
                        Name = CMF_CLASSNAME,
                        InitialState = ObjectInitState.New,

                        Title = "Value Settings",
                        Description = "Base schema for all ValueSettings classes.",

                        PropertiesList = new[] 
                                {
                                    environment.Properties[PROPID_IsOptional],
                                    environment.Properties[PROPID_EmptyLabel]
                                }
                    }.Save();

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageClasses(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                    var valueSettingsSchema = environment.Schemata[CMF_SCHEMAID_ValueSettings];

                // STEP 2: Create new objects
                    new Class(environment)
                    {
                        Id = CMF_CLASSID,
                        Domain = environment.Root,
                        Name = CMF_CLASSNAME,
                        InitialState = ObjectInitState.New,

                        Title = valueSettingsSchema.Title,
                        Description = valueSettingsSchema.Description,
                        EntityTypeClass = typeof(ValueSettings.EntityType),

                        SchemataList = new[]
                        {
                            valueSettingsSchema
                        }

                    }.Save(new CMFObjectSaveArgs { Depth = ObjectTreeDepth.AllReferenced });

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStoragePropertySettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                    var isOptionalProperty = environment.Properties[PROPID_IsOptional];

                // STEP 2: Create new objects
                    isOptionalProperty.Settings = new SimplePropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Is Optional?",
                        Description = "Specifies whether value is optional, or must be provided",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        DisplaySuggestion = PropertyDisplaySuggestion.Checkbox,
                    };
                    isOptionalProperty.Save();

                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_EmptyLabel,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Empty Label",
                            Description = "Specifies a label to be used to represent an empty (null) value",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                            DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                        }
                    );

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageValueSettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies

                // STEP 2: Create new objects

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }


            #endregion // CMFType Implementation

            protected override string DoGetDefaultClassName()
            {
                return CMF_CLASSNAME;
            }

            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                string className = (args != null && args.Class != null) ? args.Class.Name : CMF_CLASSNAME;
                throw new InvalidOperationException(String.Format("Cannot create a new entity of the type \"{0}\", because the class is abstract or its EntityType does not correctly implement DoNewEntity()!", className));
            }


        }

        #endregion // Entity Type Definition

    }
}
