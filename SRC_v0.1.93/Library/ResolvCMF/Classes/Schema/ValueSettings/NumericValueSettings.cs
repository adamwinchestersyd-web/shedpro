using System;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema.DataTypes;
using Resolv.CMF.Storage;
using Resolv.Extensions.System;

namespace Resolv.CMF.Schema
{
    public class NumericValueSettings : ValueSettings
    {
        protected const string PROPNAME_DefaultValue = "NumericValueSettings.DefaultValue";
        public const string PROPNAME_AllowedRanges = "NumericValueSettings.AllowedRanges";


        #region Field Declarations

        private double? _defaultValue;
        private EntityPropertyValueStatus _defaultValueStatus;

        private OrderedCollectionPropertyValue _allowedRanges;
        private EntityPropertyValueStatus _allowedRangesStatus;

        #endregion // Field Declarations


        #region Constructors

        public NumericValueSettings(CMFEnvironment environment, EntityInitArgs args = null)
            : base(environment, environment.Root.Id, EntityType.CMF_CLASSNAME, args)
        {
        }

        #endregion // Constructors


        #region ValueSettings Implementation


        protected override ValuePolicy DoNewValuePolicy(Property targetProperty, string targetFieldKey, EntitySelection targetEntities)
        {
            return new NumericValuePolicy(targetProperty, targetFieldKey, targetEntities);
        }

        protected override void DoFillValuePolicy(ValuePolicy policy, Property property)
        {
            // STEP 1: Call on base functionality
                base.DoFillValuePolicy(policy, property);

            // STEP 2: Get reference to concrete policy class
                var policyNative = Converters.CastTo<NumericValuePolicy>(policy);       // Result is guaranteed non-null

            // STEP 3: Fill properties specific to this implementation of ValuePolicy
                foreach (var item in this.AllowedRanges.GetValuesAs<NumericRange>())
                {
                    policyNative.AddAllowedRange(item);
                }
        }

        #endregion // ValueSettings Implementation


        #region CMF Properties

        public override object DefaultValue
        {
            get { return GetValue(PROPNAME_DefaultValue, _defaultValueStatus, ref _defaultValue); }
            set { SetSimplePropertyValue(PROPNAME_DefaultValue, value, PropertySetArgs.UserSpecifiedValue); }
        }

        public double? DefaultValueNative
        {
            get { return GetValue(PROPNAME_DefaultValue, _defaultValueStatus, ref _defaultValue); }
            set { SetSimplePropertyValue(PROPNAME_DefaultValue, value, PropertySetArgs.UserSpecifiedValue); }
        }

        /// <summary>
        /// A set-only property used to specify a single value range only
        /// </summary>
        public NumericRange AllowedRange
        {
            set
            {
                this.AllowedRanges.Clear(PropertySetArgs.SystemSpecifiedValue);
                this.AllowedRanges.AppendValue(value, PropertySetArgs.SystemSpecifiedValue);
            }
        }


        /// <summary>
        /// Gets a collection of allowable numeric ranges for the value
        /// </summary>
        public OrderedCollectionPropertyValue AllowedRanges
        {
            get { return GetValue(EntityType.PROPNAME_AllowedRanges, _allowedRangesStatus, ref _allowedRanges); }
            set { SetSimplePropertyValue(EntityType.PROPNAME_AllowedRanges, value, PropertySetArgs.UserSpecifiedValue); }
        }


        /// <summary>
        /// Convenience property for setting contents of AllowedRanges collection 
        /// in declarative code.
        /// </summary>
        public NumericRange[] AllowedRangesList
        {
            get { return this.AllowedRanges.ToArray<NumericRange>(); }
            set
            {
                this.AllowedRanges.Clear(PropertySetArgs.SystemSpecifiedValue);

                if (value == null)
                    return;

                foreach (NumericRange item in value)
                {
                    this.AllowedRanges.AppendValue(item, PropertySetArgs.SystemSpecifiedValue);
                }
            }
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

                case PROPNAME_AllowedRanges:
                    return this._allowedRanges;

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

                case PROPNAME_AllowedRanges:
                    return SetCollectionValue(ref this._allowedRanges, property, propertyValue, previousPropertyValue);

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

                case PROPNAME_AllowedRanges:
                    return this._allowedRangesStatus;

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

                case PROPNAME_AllowedRanges:
                    this._allowedRangesStatus = status;
                    return true;

                default:
                    return base.DoSetCustomPropertyValueStatus(property, status);
            }
        }

        // --------------------------------------------------------------------------------
        #endregion



        // ================================================================================
        #region Entity Type Definition

        public new class EntityType : EntityTypeBase
        {
            #region CMF Constants

            public static readonly Guid CMF_SCHEMAID_NumericValueSettings = new Guid("1D14F448-A7FF-4169-B50C-87DE148DB8BF");

            public static readonly Guid CMF_CLASSID = new Guid("6CE8C371-A5DF-4FF5-9591-3C5BB20337BF");
            public const string CMF_CLASSNAME = "NumericValueSettings";

            public static readonly string PROPNAME_AllowedRanges = "NumericValueSettings.AllowedRanges";
            public static readonly Guid PROPID_AllowedRanges = new Guid("BB022A8D-7C24-4183-9D8F-1AB7459D87F9");

            public static readonly string PROPNAME_DefaultValue = "NumericValueSettings.DefaultValue";
            public static readonly Guid PROPID_DefaultValue = new Guid("8B812508-281B-423E-ABCA-BD26CE3574DB");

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
                return new NumericValueSettings(environment, args);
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
                        ValueType = RSCMFV1.ValueTypes.Float,
                        StorageType = PropertyStorageType.CustomStorage,
                    }.Save();

                    new Property(environment)
                    {
                        Id = PROPID_AllowedRanges,
                        Domain = environment.Root,
                        Name = PROPNAME_AllowedRanges,
                        InitialState = ObjectInitState.New,

                        Type = RSCMFV1.PropertyTypes.OrderedCollection,
                        ValueType = RSCMFV1.ValueTypes.NumericRange,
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
                        Id = CMF_SCHEMAID_NumericValueSettings,
                        Domain = environment.Root,
                        Name = CMF_CLASSNAME,
                        InitialState = ObjectInitState.New,

                        Title = "Value Settings",
                        Description = "Properties common to all Value Settings entities",

                        PropertiesList = new[] 
                            {
                                environment.Properties[PROPID_AllowedRanges],
                                environment.Properties[PROPID_DefaultValue]
                            }
                    }.Save();

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageClasses(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                    var numericValueSettingsSchema = environment.Schemata[CMF_SCHEMAID_NumericValueSettings];

                // STEP 2: Create new objects
                    new Class(environment)
                    {
                        Id = CMF_CLASSID,
                        Domain = environment.Root,
                        Name = CMF_CLASSNAME,
                        InitialState = ObjectInitState.New,

                        BaseId = ValueSettings.EntityType.CMF_CLASSID,
                        Title = "Numeric Value Settings",
                        Description = "Provides configurable settings for Numeric Value Types (both Integer and Floating Point values)",
                        EntityTypeClass = typeof(NumericValueSettings.EntityType),

                        SchemataList = new[] 
                        {
                            numericValueSettingsSchema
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
                        PROPID_AllowedRanges,
                        new CollectionPropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Allowed Ranges",
                            Description = "Specifies any number of numeric ranges that are considered valid values for the number property being configured",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                            DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                        }
                    );

                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_DefaultValue,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Default Value",
                            Description = "Specifies the default value for the property and field to which these settings apply",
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
                // STEP 2: Create new objects
                    ValueSettings.SetDefaultValueSettings(
                        PROPID_DefaultValue,
                        new NumericValueSettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            IsOptional = true,
                        }                        
                    );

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
