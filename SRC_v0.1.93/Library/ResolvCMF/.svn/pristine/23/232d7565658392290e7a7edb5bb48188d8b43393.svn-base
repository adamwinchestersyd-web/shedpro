using System;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema.DataTypes;
using Resolv.CMF.Storage;
using Resolv.Extensions.System;

namespace Resolv.CMF.Schema
{
    public class NumericRangeValueSettings : ValueSettings
    {
        protected const string C_PROPNAME_DefaultValue = "NumericRangeValueSettings.DefaultValue";
        internal const string C_PROPNAME_LowerBoundAllowedRanges = "NumericRangeValueSettings.LowerBoundAllowedRanges";
        internal const string C_PROPNAME_UpperBoundAllowedRanges = "NumericRangeValueSettings.UpperBoundAllowedRanges";


        #region Field Declarations

        private NumericRange _defaultValue;
        private EntityPropertyValueStatus _defaultValueStatus;

        private OrderedCollectionPropertyValue _lowerBoundAllowedRanges;
        private EntityPropertyValueStatus _lowerBoundAllowedRangesStatus;

        private OrderedCollectionPropertyValue _upperBoundAllowedRanges;
        private EntityPropertyValueStatus _upperBoundAllowedRangesStatus;

        #endregion // Field Declarations


        #region Constructors

        public NumericRangeValueSettings(CMFEnvironment environment, EntityInitArgs args = null)
            : base(environment, environment.Root.Id, EntityType.CMF_CLASSNAME, args)
        {
        }

        #endregion // Constructors


        #region ValueSettings Implementation


        protected override ValuePolicy DoNewValuePolicy(Property targetProperty, string targetFieldKey, EntitySelection targetEntities)
        {
            return new NumericRangeValuePolicy(targetProperty, targetFieldKey, targetEntities);
        }

        protected override void DoFillValuePolicy(ValuePolicy policy, Property property)
        {
            // STEP 1: Call on base functionality
                base.DoFillValuePolicy(policy, property);

            // STEP 2: Get reference to concrete policy class
                var policyNative = Converters.CastTo<NumericRangeValuePolicy>(policy);       // Result is guaranteed non-null

            // STEP 3: Fill properties specific to this implementation of ValuePolicy
                foreach (var item in this.LowerBoundAllowedRanges.GetValuesAs<NumericRange>())
                {
                    policyNative.AddLowerBoundAllowedRange(item);
                }

                foreach (var item in this.UpperBoundAllowedRanges.GetValuesAs<NumericRange>())
                {
                    policyNative.AddUpperBoundAllowedRange(item);
                }
        }

        #endregion // ValueSettings Implementation


        #region CMF Properties

        public override object DefaultValue
        {
            get { return GetValue(C_PROPNAME_DefaultValue, _defaultValueStatus, ref _defaultValue); }
            set { SetSimplePropertyValue(C_PROPNAME_DefaultValue, value, PropertySetArgs.UserSpecifiedValue); }
        }

        public NumericRange DefaultValueNative
        {
            get { return GetValue(C_PROPNAME_DefaultValue, _defaultValueStatus, ref _defaultValue); }
            set { SetSimplePropertyValue(C_PROPNAME_DefaultValue, value, PropertySetArgs.UserSpecifiedValue); }
        }

        /// <summary>
        /// A set-only property used to specify a single value range only
        /// </summary>
        public NumericRange LowerBoundAllowedRange
        {
            set
            {
                this.LowerBoundAllowedRanges.Clear(PropertySetArgs.SystemSpecifiedValue);
                this.LowerBoundAllowedRanges.AppendValue(value, PropertySetArgs.SystemSpecifiedValue);
            }
        }


        /// <summary>
        /// Gets a collection of allowable numeric ranges for the value
        /// </summary>
        public OrderedCollectionPropertyValue LowerBoundAllowedRanges
        {
            get { return GetValue(EntityType.PROPNAME_LowerBoundAllowedRanges, _lowerBoundAllowedRangesStatus, ref _lowerBoundAllowedRanges); }
            set { SetSimplePropertyValue(EntityType.PROPNAME_LowerBoundAllowedRanges, value, PropertySetArgs.UserSpecifiedValue); }
        }

        /// <summary>
        /// Convenience property for setting contents of AllowedRanges collection 
        /// in declarative code.
        /// </summary>
        public NumericRange[] LowerBoundAllowedRangesList
        {
            get { return this.LowerBoundAllowedRanges.ToArray<NumericRange>(); }
            set
            {
                SetAllowedRanges(this.LowerBoundAllowedRanges, value);
            }
        }


        /// <summary>
        /// A set-only property used to specify a single value range only
        /// </summary>
        public NumericRange UpperBoundAllowedRange
        {
            set
            {
                this.UpperBoundAllowedRanges.Clear(PropertySetArgs.SystemSpecifiedValue);
                this.UpperBoundAllowedRanges.AppendValue(value, PropertySetArgs.SystemSpecifiedValue);
            }
        }


        /// <summary>
        /// Gets a collection of allowable numeric ranges for the value
        /// </summary>
        public OrderedCollectionPropertyValue UpperBoundAllowedRanges
        {
            get { return GetValue(EntityType.PROPNAME_LowerBoundAllowedRanges, _upperBoundAllowedRangesStatus, ref _upperBoundAllowedRanges); }
            set { SetSimplePropertyValue(EntityType.PROPNAME_LowerBoundAllowedRanges, value, PropertySetArgs.UserSpecifiedValue); }
        }


        /// <summary>
        /// Convenience property for setting contents of AllowedRanges collection 
        /// in declarative code.
        /// </summary>
        public NumericRange[] UpperBoundAllowedRangesList
        {
            get { return this.UpperBoundAllowedRanges.ToArray<NumericRange>(); }
            set
            {
                SetAllowedRanges(this.UpperBoundAllowedRanges, value);
            }
        }



        private void SetAllowedRanges(OrderedCollectionPropertyValue field, NumericRange[] items)
        {
            field.Clear(PropertySetArgs.SystemSpecifiedValue);

            if (items == null)
                return;

            foreach (NumericRange item in items)
            {
                field.AppendValue(item, PropertySetArgs.SystemSpecifiedValue);
            }
        }


        #endregion // CMF Properties


        
        #region CMF Methods
        // --------------------------------------------------------------------------------

        protected override PropertyValue DoGetCustomPropertyValue(Property property)
        {
            switch (property.Name)
            {
                case C_PROPNAME_DefaultValue:
                    return new SimplePropertyValue(this, property, this._defaultValue);

                case C_PROPNAME_LowerBoundAllowedRanges:
                    return this._lowerBoundAllowedRanges;

                case C_PROPNAME_UpperBoundAllowedRanges:
                    return this._upperBoundAllowedRanges;

                default:
                    return base.DoGetCustomPropertyValue(property);
            }


        }

        protected override PropertySetResult DoSetCustomPropertyValue(Property property, PropertyValue propertyValue, PropertyValue previousPropertyValue, PropertySetArgs args, PropertyAssignmentType assignmentType)
        {
            switch (property.Name)
            {
                case C_PROPNAME_DefaultValue:
                    return SetSimpleValue(ref this._defaultValue, property, propertyValue, previousPropertyValue, NumericRange.OpenRange);

                case C_PROPNAME_LowerBoundAllowedRanges:
                    return SetCollectionValue(ref this._lowerBoundAllowedRanges, property, propertyValue, previousPropertyValue);

                case C_PROPNAME_UpperBoundAllowedRanges:
                    return SetCollectionValue(ref this._upperBoundAllowedRanges, property, propertyValue, previousPropertyValue);

                default:
                    return base.DoSetCustomPropertyValue(property, propertyValue, previousPropertyValue, args, assignmentType);
            }
        }

        protected override EntityPropertyValueStatus DoGetCustomPropertyValueStatus(Property property)
        {
            switch (property.Name)
            {
                case C_PROPNAME_DefaultValue:
                    return this._defaultValueStatus;

                case C_PROPNAME_LowerBoundAllowedRanges:
                    return this._lowerBoundAllowedRangesStatus;

                case C_PROPNAME_UpperBoundAllowedRanges:
                    return this._upperBoundAllowedRangesStatus;

                default:
                    return base.DoGetCustomPropertyValueStatus(property);
            }

        }

        protected override bool DoSetCustomPropertyValueStatus(Property property, EntityPropertyValueStatus status)
        {
            switch (property.Name)
            {
                case C_PROPNAME_DefaultValue:
                    this._defaultValueStatus = status;
                    return true;

                case C_PROPNAME_LowerBoundAllowedRanges:
                    this._lowerBoundAllowedRangesStatus = status;
                    return true;

                case C_PROPNAME_UpperBoundAllowedRanges:
                    this._upperBoundAllowedRangesStatus = status;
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

            public static readonly Guid CMF_SCHEMAID_NumericRangeValueSettings = new Guid("E3AD7F89-66C9-4AFA-B142-ED89C728794F");

            public static readonly Guid CMF_CLASSID = new Guid("42CC7131-CB75-4A76-A9E6-1DC4D0DE291C");
            public const string CMF_CLASSNAME = "NumericRangeValueSettings";

            public static readonly string PROPNAME_LowerBoundAllowedRanges = C_PROPNAME_LowerBoundAllowedRanges;
            public static readonly Guid PROPID_LowerBoundAllowedRanges = new Guid("47DAED96-B297-4E88-BDBF-B90B74AACC3A");

            public static readonly string PROPNAME_UpperBoundAllowedRanges = C_PROPNAME_UpperBoundAllowedRanges;
            public static readonly Guid PROPID_UpperBoundAllowedRanges = new Guid("B6B1B67F-F224-4481-BD4A-32B11286EE3F");

            public static readonly string PROPNAME_DefaultValue = C_PROPNAME_DefaultValue;
            public static readonly Guid PROPID_DefaultValue = new Guid("51CA3CF4-26F5-4F32-8A7E-B057D396CEEE");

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
                return new NumericRangeValueSettings(environment, args);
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
                        ValueType = RSCMFV1.ValueTypes.NumericRange,
                        StorageType = PropertyStorageType.CustomStorage,
                    }.Save();

                    new Property(environment)
                    {
                        Id = PROPID_LowerBoundAllowedRanges,
                        Domain = environment.Root,
                        Name = PROPNAME_LowerBoundAllowedRanges,
                        InitialState = ObjectInitState.New,

                        Type = RSCMFV1.PropertyTypes.OrderedCollection,
                        ValueType = RSCMFV1.ValueTypes.NumericRange,
                        StorageType = PropertyStorageType.CustomStorage,
                    }.Save();

                    new Property(environment)
                    {
                        Id = PROPID_UpperBoundAllowedRanges,
                        Domain = environment.Root,
                        Name = PROPNAME_UpperBoundAllowedRanges,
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
                        Id = CMF_SCHEMAID_NumericRangeValueSettings,
                        Domain = environment.Root,
                        Name = CMF_CLASSNAME,
                        InitialState = ObjectInitState.New,

                        Title = "Value Settings",
                        Description = "Properties common to all Value Settings entities",

                        PropertiesList = new[] 
                            {
                                environment.Properties[PROPID_LowerBoundAllowedRanges],
                                environment.Properties[PROPID_UpperBoundAllowedRanges],
                                environment.Properties[PROPID_DefaultValue]
                            }
                    }.Save();

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageClasses(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                    var NumericRangeValueSettingsSchema = environment.Schemata[CMF_SCHEMAID_NumericRangeValueSettings];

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
                        EntityTypeClass = typeof(NumericRangeValueSettings.EntityType),

                        SchemataList = new[] 
                        {
                            NumericRangeValueSettingsSchema
                        }
                    }.Save(new CMFObjectSaveArgs { Depth = ObjectTreeDepth.AllReferenced });

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStoragePropertySettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                    var allowedRangesProperty = environment.Properties[PROPID_LowerBoundAllowedRanges];

                // STEP 2: Create new objects
                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_DefaultValue,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Default Value",
                            Description = "Specifies the default value for this property",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                            DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                        }
                    );


                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_LowerBoundAllowedRanges,
                        new CollectionPropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Lower Bound Allowed Ranges",
                            Description = "Specifies any number of numeric ranges that are considered valid values for the lower bound of the range property being configured",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                            DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                        }
                    );

                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_UpperBoundAllowedRanges,
                        new CollectionPropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Upper Bound Allowed Ranges",
                            Description = "Specifies any number of numeric ranges that are considered valid values for the upper bound of the range property being configured",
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
                    //var allowedRangesPropertySettings = environment.Properties[PROPID_LowerBoundAllowedRanges].Settings as CollectionPropertySettings;

                // STEP 2: Create new objects

                // RETURN: SUCCESS
                //return OperationResult.Success | OperationResult.DataChanged;

                // Nothing to do (we will use global defaults)
                return OperationResult.Success;
            }

            #endregion // Entity Storage Initialisation


            #endregion // EntityType Implementation
        }

        #endregion // Entity Type Definition
        // ================================================================================
    }
}
