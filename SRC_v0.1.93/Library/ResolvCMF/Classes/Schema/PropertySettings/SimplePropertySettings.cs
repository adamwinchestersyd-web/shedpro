using System;
using System.Collections.Generic;
using Resolv.CMF.Entities;
using Resolv.CMF.Storage;
using Resolv.Extensions.System;

namespace Resolv.CMF.Schema
{
    public class SimplePropertySettings : PropertySettings
    {
        #region Field and Constant Declarations

        private EntityPropertyValueStatus _valueSettingsStatus;
        private ValueSettings _valueSettings;

        #endregion



        #region Constructors

        /// <summary>
        /// Instantiate a new instance of this Entity type, using the default Entity class (if no other class 
        /// is specified within the args argument)
        /// </summary>
        /// <param name="environment">
        /// Reference to the environment that will contain the entity instance
        /// </param>
        /// <param name="args">
        /// Optional entity initialisation args. This can be used to initialise an 
        /// existing object from storage, or specify whether a new object should be virtual. The 
        /// CMF class associated with the entity can also be overriden using the .Class property.
        /// </param>
        public SimplePropertySettings(CMFEnvironment environment, EntityInitArgs args = null) 
            : base(environment, environment.Root.Id, EntityType.CMF_CLASSNAME, args)
        {
        }

        #endregion // Constructors

        [Obsolete("IsOptional will be a read only property, derived from ValueSettings or other properties (such as MinimumValues)")]
        public override bool IsOptional
        {
            get
            {
                var settings = this.ValueSettings;
                return (settings != null) && settings.IsOptional;
            }
            set
            {
                var settings = this.ValueSettings;
                if (settings != null)
                    settings.IsOptional = value;
            }
        }



        #region CMF Properties

        /// <summary>
        /// Settings specific to an individual value for the property
        /// </summary>
        public ValueSettings ValueSettings
        {
            get { return GetValue(EntityType.PROPNAME_ValueSettings, _valueSettingsStatus, ref _valueSettings); }
            set { SetSimplePropertyValue(EntityType.PROPNAME_ValueSettings, value, PropertySetArgs.UserSpecifiedValue); }
        }

        #endregion // CMF Properties



        #region CMF Methods

        protected override PropertyValue DoGetCustomPropertyValue(Property property)
        {
            switch (property.Name)
            {
                case EntityType.PROPNAME_ValueSettings:
                    return new SimplePropertyValue(this, property, this._valueSettings);

                default:
                    return base.DoGetCustomPropertyValue(property);
            }


        }


        protected override PropertySetResult DoSetCustomPropertyValue(Property property, PropertyValue propertyValue, PropertyValue previousPropertyValue, PropertySetArgs args, PropertyAssignmentType assignmentType)
        {
            switch (property.Name)
            {
                case EntityType.PROPNAME_ValueSettings:
                    return SetSimpleValue(ref this._valueSettings, property, propertyValue, previousPropertyValue, null);

                default:
                    return base.DoSetCustomPropertyValue(property, propertyValue, previousPropertyValue, args, assignmentType);
            }
        }


        protected override EntityPropertyValueStatus DoGetCustomPropertyValueStatus(Property property)
        {
            switch (property.Name)
            {
                case EntityType.PROPNAME_ValueSettings:
                    return this._valueSettingsStatus;

                default:
                    return base.DoGetCustomPropertyValueStatus(property);
            }

        }

        protected override bool DoSetCustomPropertyValueStatus(Property property, EntityPropertyValueStatus status)
        {
            switch (property.Name)
            {
                case EntityType.PROPNAME_ValueSettings:
                    this._valueSettingsStatus = status;
                    return true;

                default:
                    return base.DoSetCustomPropertyValueStatus(property, status);
            }
        }

        #endregion



        #region PropertySettings Implementation

        public override void SetValueSettings(ValueSettings settings, string fieldKey = null)
        {
            if (String.IsNullOrEmpty(fieldKey))
            {
                this.ValueSettings = settings;
            }
            else
            {
                throw new NotSupportedException("Per-field (collection item) ValueSettings not supported in Simple Properties");
            }
        }

        public override ValueSettings GetValueSettings(string fieldKey = null)
        {
            if (String.IsNullOrEmpty(fieldKey))
            {
                return this.ValueSettings;
            }

            throw new NotSupportedException("Per-field (collection item) ValueSettings not supported in Simple Properties");
        }


        public override IList<string> GetValueSettingsFieldKeys()
        {
            return (this.ValueSettings != null)
                ? new string[] { null }
                : new string[0];
        }


        protected override PropertyValuePolicy DoNewPropertyValuePolicy(Property property, EntitySelection entities)
        {
            return new SimplePropertyValuePolicy(property, entities);
        }


        protected override void DoFillPropertyValuePolicy(PropertyValuePolicy policy, Property property)
        {
            var policyNative = Converters.CastTo<SimplePropertyValuePolicy>(policy);

            //"Property Value Policy received by SimplePropertySettings.DoInitializePropertyValuePolicy is not of the expected type"
            policyNative.ValuePolicy = (this.ValueSettings != null)
                                            ? this.ValueSettings.ToValuePolicy(property, policyNative.TargetEntities)
                                            : property.ValueType.GetDefaultValuePolicy(property, null, policyNative.TargetEntities);
        }

        #endregion  // PropertySettings Implementation



        #region Entity Type Definition

        public new class EntityType : EntityTypeBase
        {
            #region CMF Constants

            public static readonly Guid CMF_SCHEMAID_SimplePropertySettings = new Guid("214268CA-50BF-48A8-A12B-B6149DFDF9F4");

            public static readonly Guid CMF_CLASSID = new Guid("512BB6C8-4A8D-41E5-A4C0-B620FABC9920");
            public const string CMF_CLASSNAME = "PropertySettings.SimplePropertySettings";

            public const string PROPNAME_ValueSettings = "SimplePropertySettings.ValueSettings";
            public static readonly Guid PROPID_ValueSettings = new Guid("35A00B16-EA57-4FCF-8893-95A9F30C3062");

            #endregion // CMF Constants


            public EntityType(CMFSystem system)
                : base(system)
            {
            }

            protected override string DoGetDefaultClassName()
            {
                return CMF_CLASSNAME;
            }

            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                return new SimplePropertySettings(environment, args);
            }


            #region Storage Initialisation

            protected override OperationResult DoInitializeStorageProperties(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies

                // STEP 2: Create new objects
                    new Property(environment)
                    {
                        Id = PROPID_ValueSettings,
                        Domain = environment.Root,
                        Name = PROPNAME_ValueSettings,
                        InitialState = ObjectInitState.New,

                        Type = SimplePropertyType.Instance,
                        ValueType = RSCMFV1.ValueTypes.EntityChild,
                        StorageType = PropertyStorageType.CustomStorage,
                    }.Save();

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageSchemata(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                    var valueSettingsProperty = environment.Properties[PROPID_ValueSettings];

                // STEP 2: Create new objects
                    new Schema(environment)
                    {
                        Id = CMF_SCHEMAID_SimplePropertySettings,
                        Domain = environment.Root,
                        Name = CMF_CLASSNAME,
                        InitialState = ObjectInitState.New,

                        Title = "Simple Property Settings",
                        Description = "Configuration options common to all simple properties",

                        PropertiesList = new[] 
                                {
                                    valueSettingsProperty
                                }
                    }.Save();

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageClasses(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                    var schema = environment.Schemata[CMF_SCHEMAID_SimplePropertySettings];

                // STEP 2: Create new objects
                    new Class(environment)
                    {
                        Id = CMF_CLASSID,
                        Domain = environment.Root,
                        Name = CMF_CLASSNAME,
                        InitialState = ObjectInitState.New,

                        BaseId = PropertySettings.EntityType.CMF_CLASSID,

                        Title = schema.Title,
                        Description = "Configuration options for simple (single value) properties",
                        EntityTypeClass = typeof(SimplePropertySettings.EntityType),

                        SchemataList = new[] 
                        {
                            schema
                        }
                    }.Save(new CMFObjectSaveArgs { Depth = ObjectTreeDepth.AllReferenced });  

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStoragePropertySettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                    var valueSettingsProperty= environment.Properties[PROPID_ValueSettings];

                // STEP 2: Create new objects
                    valueSettingsProperty.Settings = new SimplePropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Value Settings",
                        Description = "Specifies options and constraints for the value wrapped by this simple property",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                        //DefaultValue = null,
                    };
                    valueSettingsProperty.Save();


                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageValueSettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                    var valueSettingsPropertySettings = Converters.CastTo<SimplePropertySettings>(environment.Properties[PROPID_ValueSettings].Settings);

                // STEP 2: Create new objects
                    valueSettingsPropertySettings.ValueSettings = new EntityValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        AllowedClassNamesList = new[]
                        {
                            ValueSettings.EntityType.CMF_CLASSNAME
                        }
                    };
                    valueSettingsPropertySettings.Save(new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced });

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            #endregion // Storage Initialisation


        }

        #endregion // Entity Type Definition
    }
}
