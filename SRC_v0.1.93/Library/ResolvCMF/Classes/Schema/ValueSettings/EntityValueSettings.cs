using System;
using System.Collections.Generic;
using Resolv.CMF.Entities;
using Resolv.CMF.Storage;
using Resolv.Extensions.System;

namespace Resolv.CMF.Schema
{
    public class EntityValueSettings : ValueSettings
    {
        #region CMF Property Names

        private const string PROPNAME_DefaultValue = "EntityValueSettings.DefaultValue";

        private const string PROPNAME_AllowedClassNames = "EntityValueSettings.AllowedClassNames";

        private const string PROPNAME_AllowedEntities = "EntityValueSettings.AllowedEntities";

        #endregion // CMF Property Names

        


        #region Field Declarations

        private Entity _defaultValue;
        private EntityPropertyValueStatus _defaultValueStatus;

        private OrderedCollectionPropertyValue _allowedClassNames;
        private EntityPropertyValueStatus _allowedClassNamesStatus;

        private OrderedCollectionPropertyValue _allowedEntities;
        private EntityPropertyValueStatus _allowedEntitiesStatus;

        #endregion // Field Declarations


        #region Constructors

        public EntityValueSettings(CMFEnvironment environment, EntityInitArgs args = null)
            : base(environment, environment.Root.Id, EntityType.CMF_CLASSNAME, args)
        {
        }

        #endregion // Constructors


        #region ValueSettings Implementation


        protected override ValuePolicy DoNewValuePolicy(Property targetProperty, string targetFieldKey, EntitySelection targetEntities)
        {
            return new EntityValuePolicy(targetProperty, targetFieldKey, targetEntities);
        }


        protected override void DoFillValuePolicy(ValuePolicy policy, Property property)
        {
            // STEP 1: Call on base functionality
                base.DoFillValuePolicy(policy, property);

            // STEP 2: Get reference to concrete policy class
                var policyNative = Converters.CastTo<EntityValuePolicy>(policy);       // Result is guaranteed non-null

            // STEP 3: Fill properties specific to this implementation of ValuePolicy
                // 3a) Allowed Classes
                var allowedClassNames = new List<string>(this.AllowedClassNames.GetValuesAs<string>());
                policyNative.AllowedClassNames = allowedClassNames;

                // 3b) Allowed Entities
                var allowedEntities = new List<Entity>(this.AllowedEntities.GetValuesAs<Entity>());
                policyNative.AllowedEntities = allowedEntities;
        }

        #endregion // ValueSettings Implementation


        #region Public Properties and Methods

        /// <summary>
        /// Set-Only property, assigning a single allowed class.
        /// </summary>
        public string AllowedClassName
        {
            set
            {
                this.AllowedClassNames.Clear(PropertySetArgs.SystemSpecifiedValue);
                this.AllowedClassNames.AppendValue(value, PropertySetArgs.SystemSpecifiedValue);
            }
        }

        public string[] AllowedClassNamesList
        {
            get { return this.AllowedClassNames.ToArray<string>(); }
            set
            {
                this.AllowedClassNames.Clear(PropertySetArgs.SystemSpecifiedValue);

                if (value == null)
                    return;

                foreach (string item in value)
                {
                    this.AllowedClassNames.AppendValue(item, PropertySetArgs.SystemSpecifiedValue);
                }
            }
        }

        public Entity[] AllowedEntitiesList
        {
            get { return this.AllowedEntities.ToArray<Entity>(); }
            set
            {
                this.AllowedEntities.Clear(PropertySetArgs.SystemSpecifiedValue);

                if (value == null)
                    return;

                foreach (Entity item in value)
                {
                    this.AllowedEntities.AppendValue(item, PropertySetArgs.SystemSpecifiedValue);
                }
            }
        }

        #endregion // Public Properties and Methods



        #region CMF Properties

        public override object DefaultValue
        {
            get { return GetValue(PROPNAME_DefaultValue, this._defaultValueStatus, ref this._defaultValue); }
            set { SetSimplePropertyValue(PROPNAME_DefaultValue, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public Entity DefaultValueNative
        {
            get { return GetValue(PROPNAME_DefaultValue, this._defaultValueStatus, ref this._defaultValue); }
            set { SetSimplePropertyValue(PROPNAME_DefaultValue, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        /// <summary>
        /// Controls what classes of entity can be referenced in the value this settings object controls.
        /// </summary>
        public OrderedCollectionPropertyValue AllowedClassNames
        {
            get { return GetValue(EntityType.PROPNAME_AllowedClassNames, _allowedClassNamesStatus, ref _allowedClassNames); }
            set { SetSimplePropertyValue(EntityType.PROPNAME_AllowedClassNames, value, PropertySetArgs.UserSpecifiedValue); }
        }

        /// <summary>
        /// Limits the value (that this settings object controls) to specific entities only.
        /// </summary>
        public OrderedCollectionPropertyValue AllowedEntities
        {
            get { return GetValue(EntityType.PROPNAME_AllowedEntities, _allowedEntitiesStatus, ref _allowedEntities); }
            set { SetSimplePropertyValue(EntityType.PROPNAME_AllowedEntities, value, PropertySetArgs.UserSpecifiedValue); }
        }


        #endregion // CMF Properties


        #region CMF Methods
        // --------------------------------------------------------------------------------

        protected override PropertyValue DoGetCustomPropertyValue(Property property)
        {
            switch (property.Name)
            {
                case PROPNAME_DefaultValue:
                    return new SimplePropertyValue(this, property, this._defaultValue);

                case PROPNAME_AllowedClassNames:
                    return this._allowedClassNames;

                case PROPNAME_AllowedEntities:
                    return this._allowedEntities;

                default:
                    return base.DoGetCustomPropertyValue(property);
            }


        }

        protected override PropertySetResult DoSetCustomPropertyValue(Property property, PropertyValue propertyValue, PropertyValue previousPropertyValue, PropertySetArgs args, PropertyAssignmentType assignmentType)
        {
            switch (property.Name)
            {
                case PROPNAME_DefaultValue:
                    return SetSimpleValue(ref this._defaultValue, property, propertyValue, previousPropertyValue);

                case PROPNAME_AllowedClassNames:
                    return SetCollectionValueWithEvents(
                        field:ref this._allowedClassNames, 
                        property:property, 
                        propertyValue:propertyValue, 
                        previousPropertyValue:previousPropertyValue,
                        changeHandler:null, 
                        registrationHandler:OnAllowedClassNameAdd, 
                        deregistrationHandler:null
                    );

                case PROPNAME_AllowedEntities:
                    return SetCollectionValue(ref this._allowedEntities, property, propertyValue, previousPropertyValue);


                default:
                    return base.DoSetCustomPropertyValue(property, propertyValue, previousPropertyValue, args, assignmentType);
            }
        }


        protected override EntityPropertyValueStatus DoGetCustomPropertyValueStatus(Property property)
        {
            switch (property.Name)
            {
                case PROPNAME_DefaultValue:
                    return this._defaultValueStatus;

                case PROPNAME_AllowedClassNames:
                    return this._allowedClassNamesStatus;

                case PROPNAME_AllowedEntities:
                    return this._allowedEntitiesStatus;

                default:
                    return base.DoGetCustomPropertyValueStatus(property);
            }

        }

        protected override bool DoSetCustomPropertyValueStatus(Property property, EntityPropertyValueStatus status)
        {
            switch (property.Name)
            {
                case PROPNAME_DefaultValue:
                    this._defaultValueStatus = status;
                    return true;

                case PROPNAME_AllowedClassNames:
                    this._allowedClassNamesStatus = status;
                    return true;

                case PROPNAME_AllowedEntities:
                    this._allowedEntitiesStatus = status;
                    return true;

                default:
                    return base.DoSetCustomPropertyValueStatus(property, status);
            }
        }

        // --------------------------------------------------------------------------------
        #endregion


        #region Event Handlers

        private void OnAllowedClassNameAdd(CollectionPropertyValue sender, CollectionPropertyItemRegistrationArgs e)
        {
            // STEP 1: Validate class name is provided
                string className = (e.Value != null) ? e.Value.ToString() : null;
                if (String.IsNullOrEmpty(className))
                    throw new ArgumentNullException("value", "Allowed Class Name must not be null!");

            // STEP 2: Validate class name exists
                Class entityClass;
                if (!this.Environment.Classes.TryGetItem(this.DomainId, className, out entityClass))
                    throw new ArgumentException(String.Format("Entity Class \"{0}\" does not exist", className));

                // TODO: Consider adding an ItemRegistering and ItemDeregistering event to CollectionPropertyValue to catch errors like this before they are committed.

            // Everything is ok, nothing to do

        }

        #endregion


        // ================================================================================
        #region Entity Type Definition

        public new class EntityType : EntityTypeBase
        {
            #region CMF Constants

            public static readonly Guid CMF_SCHEMAID_EntityValueSettings = new Guid("4DC6ACF6-FB4C-432D-9D86-26016B50A0D6");

            public static readonly Guid CMF_CLASSID = new Guid("68E80C0A-9330-4244-8426-8FF388B3F36E");
            public static readonly string CMF_CLASSNAME = "EntityValueSettings";

            public static readonly string PROPNAME_DefaultValue = EntityValueSettings.PROPNAME_DefaultValue;
            public static readonly Guid PROPID_DefaultValue = new Guid("DE579C46-BB1C-468C-B860-0E8227C02D5A");

            public static readonly string PROPNAME_AllowedClassNames = EntityValueSettings.PROPNAME_AllowedClassNames;
            public static readonly Guid PROPID_AllowedClassNames = new Guid("5313B4E3-0430-4DC3-97CE-831E30BC013B");

            public static readonly string PROPNAME_AllowedEntities = EntityValueSettings.PROPNAME_AllowedEntities;
            public static readonly Guid PROPID_AllowedEntities = new Guid("95524DBA-A8B6-4DDF-AA7F-FA6DB3B4530C");



            #endregion //CMF Constants


            #region Constructors

            public EntityType(CMFSystem system)
                : base(system)
            {
            }

            #endregion // Constructors


            #region EntityType Implementation

            protected override string DoGetDefaultClassName()
            {
                return CMF_CLASSNAME;
            }

            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                return new EntityValueSettings(environment, args);
            }

            #region Entity Storage Initialisation

            protected override OperationResult DoInitializeStorageProperties(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies

                // STEP 2: Create new objects
                    new Property(environment)
                    {
                        Id = PROPID_DefaultValue,
                        Domain = environment.Root,
                        Name = PROPNAME_DefaultValue,
                        InitialState = ObjectInitState.New,

                        Type = RSCMFV1.PropertyTypes.Simple,
                        ValueType = RSCMFV1.ValueTypes.EntityLink,
                        StorageType = PropertyStorageType.CustomStorage,
                    }.Save();

                    new Property(environment)
                    {
                        Id = PROPID_AllowedClassNames,
                        Domain = environment.Root,
                        Name = PROPNAME_AllowedClassNames,
                        InitialState = ObjectInitState.New,

                        Type = OrderedCollectionPropertyType.Instance,
                        ValueType = RSCMFV1.ValueTypes.String,
                        StorageType = PropertyStorageType.CustomStorage,
                    }.Save();

                    new Property(environment)
                    {
                        Id = PROPID_AllowedEntities,
                        Domain = environment.Root,
                        Name = PROPNAME_AllowedEntities,
                        InitialState = ObjectInitState.New,

                        Type = OrderedCollectionPropertyType.Instance,
                        ValueType = RSCMFV1.ValueTypes.EntityLink,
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
                        Id = CMF_SCHEMAID_EntityValueSettings,
                        Domain = environment.Root,
                        Name = CMF_CLASSNAME,
                        InitialState = ObjectInitState.New,

                        Title = "Entity Value Settings",
                        Description = "Settings to define behaviour of entity values used in CMF properties",

                        PropertiesList = new[] 
                        {
                            environment.Properties[PROPID_AllowedClassNames],
                            environment.Properties[PROPID_AllowedEntities],

                            environment.Properties[PROPID_DefaultValue],
                        }
                    }.Save();

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageClasses(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                var entityValueSettingsSchema = environment.Schemata[CMF_SCHEMAID_EntityValueSettings];

                // STEP 2: Create new objects
                new Class(environment)
                {
                    Id = CMF_CLASSID,
                    Domain = environment.Root,
                    Name = CMF_CLASSNAME,
                    InitialState = ObjectInitState.New,

                    BaseId = ValueSettings.EntityType.CMF_CLASSID,
                    Title = "Entity Value Settings",
                    Description = "Provides configurable settings for Entity Value Types",
                    EntityTypeClass = typeof(EntityValueSettings.EntityType),

                    SchemataList = new[] 
                        {
                            entityValueSettingsSchema
                        }
                }.Save(new CMFObjectSaveArgs { Depth = ObjectTreeDepth.AllReferenced });

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStoragePropertySettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                // STEP 2: Create new objects
                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_DefaultValue,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Default Value",
                            Description = "Specifies the default value used for this field",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                            DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                        }
                    );

                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_AllowedClassNames,
                        new CollectionPropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Allowed Class Names",
                            Description = "Specifies classes of entity that are valid as values for this property",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                            DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                        }
                    );

                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_AllowedEntities,
                        new CollectionPropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Allowed Entities",
                            Description = "Limits the range of valid values to a number of specific entity instances",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                            DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                        }
                    );

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageValueSettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                //var allowedRangesPropertySettings = environment.Properties[PROPID_AllowedRanges].Settings as CollectionPropertySettings;

                // STEP 2: Create new objects
                // TODO: Implement this

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            #endregion // Entity Storage Initialisation


            #endregion // EntityType Implementation
        }

        #endregion // Entity Type Definition
        // ================================================================================
    }
}
