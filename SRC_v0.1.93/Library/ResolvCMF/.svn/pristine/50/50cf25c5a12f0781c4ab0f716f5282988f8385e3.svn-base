using System;
using System.Collections.Generic;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema.DataTypes;
using Resolv.CMF.Schema.ValueTypes;
using Resolv.CMF.Storage;
using Resolv.Extensions.System;

namespace Resolv.CMF.Schema
{
    public class CollectionPropertySettings : PropertySettings
    {
        #region Field and Constant Declarations

        //private PropertyValueStatus _itemValueSettingsStatus;
        //private ValueSettings _itemValueSettings;

        //private PropertyValueStatus _minimumItemsStatus;
        //private int _minimumItems;

        //private PropertyValueStatus _maximumItemsStatus;
        //private int _maximumItems;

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
        public CollectionPropertySettings(CMFEnvironment environment, EntityInitArgs args = null)
            : base(environment, environment.Root.Id, EntityType.CMF_CLASSNAME, args)
        {
        }

        #endregion // Constructors

        [Obsolete("IsOptional will be a read only property, derived from ValueSettings or other properties (such as MinimumValues)")]
        public override bool IsOptional
        {
            get { return (this.MinimumItems == 0); }
            set
            {
                if ((this.MinimumItems > 0) && value)
                    this.MinimumItems = 0;
                else if ((this.MinimumItems == 0) && !value)
                    this.MinimumItems = 1;
            }
        }



        #region CMF Properties

        /// <summary>
        /// TRUE or FALSE value that specifies whether each value in the collection must be unique.
        /// </summary>
        public ValueSettings ItemValueIsUnique
        {
            get { return GetSimplePropertyValue<ValueSettings>(EntityType.PROPNAME_ItemValueIsUnique, null); }
            set { SetSimplePropertyValue(EntityType.PROPNAME_ItemValueIsUnique, value, PropertySetArgs.UserSpecifiedValue); }
        }

        /// <summary>
        /// Settings specific to an individual item within the property
        /// </summary>
        public ValueSettings ItemValueSettings
        {
            get { return GetSimplePropertyValue<ValueSettings>(EntityType.PROPNAME_ItemValueSettings, null); }
            set { SetSimplePropertyValue(EntityType.PROPNAME_ItemValueSettings, value, PropertySetArgs.UserSpecifiedValue); }
        }

        /// Gets or sets the minimum number of items allowed in the collection. A value of zero 
        /// indicates that the collection property is "optional"
        public Int32 MinimumItems
        {
            get { return GetSimplePropertyValue<Int32>(EntityType.PROPNAME_MinimumItems, 0); }
            set { SetSimplePropertyValue(EntityType.PROPNAME_MinimumItems, value, PropertySetArgs.UserSpecifiedValue); }
        }

        /// <summary>
        /// Gets or sets the maximum number of items allowed in the collection. -1 means no limit.
        /// </summary>
        public Int32 MaximumItems
        {
            get { return GetSimplePropertyValue<Int32>(EntityType.PROPNAME_MaximumItems, -1); }
            set { SetSimplePropertyValue(EntityType.PROPNAME_MaximumItems, value, PropertySetArgs.UserSpecifiedValue); }
        }


        #endregion // CMF Properties


        #region Entity Implementation

        // TODO: Implement custom storage for CMF properties of this class

        #endregion // Entity Implementation



        #region PropertySettings Implementation

        public override void SetValueSettings(ValueSettings settings, string fieldKey = null)
        {
            if (String.IsNullOrEmpty(fieldKey))
            {
                this.ItemValueSettings = settings;
            }
            else
            {
                throw new NotImplementedException("Per-field (collection item) ValueSettings not yet implemented for collections");
            }
        }

        public override ValueSettings GetValueSettings(string fieldKey = null)
        {
            if (String.IsNullOrEmpty(fieldKey))
            {
                return this.ItemValueSettings;
            }

            throw new NotImplementedException("Per-field (collection item) ValueSettings not yet implemented for collections");
        }


        public override IList<string> GetValueSettingsFieldKeys()
        {
            return (this.ItemValueSettings != null)
                ? new string[] { null }
                : new string[0];

            // TODO: Implement value settings per item
        }



        protected override PropertyValuePolicy DoNewPropertyValuePolicy(Property property, EntitySelection entities)
        {
            return new CollectionPropertyValuePolicy(property, entities);
        }

        protected override void DoFillPropertyValuePolicy(PropertyValuePolicy policy, Property property)
        {
            // STEP 1: Check arguments / get native reference to target policy
                var policyNative = Converters.CastTo<CollectionPropertyValuePolicy>(policy);       // Result is guaranteed non-null

            // STEP 2: Transfer settings properties to target policy
                // 2a) Min / Max Item Counts
                    policyNative.MinimumItems = this.MinimumItems;
                    policyNative.MaximumItems = this.MaximumItems;

                // 2b) Default Item Value Policy. Do not load unloaded property (to prevent 
                //     endless loops when ToString(PropertyValuePolicy) is called during a 
                //     load - e.g. for debugging.
                    ValueSettings itemValueSettings = this.GetSimplePropertyValue(
                        propertyName: EntityType.PROPNAME_ItemValueSettings, 
                        nullValue: (ValueSettings) null, 
                        loadUnloaded: false, 
                        resolveInheritedValues: true
                    );

                    ValuePolicy itemValuePolicy = (itemValueSettings != null) 
                        ? itemValueSettings.ToValuePolicy(property, policyNative.TargetEntities, targetFieldKey:null) 
                        : null;
    
                    policyNative.SetValuePolicy(itemValuePolicy, targetFieldKey:null);

        }

        #endregion  // PropertySettings Implementation



        #region Entity Type Definition

        public new class EntityType : EntityTypeBase
        {
            #region CMF Constants

            public static readonly Guid CMF_SCHEMAID_CollectionPropertySettings = new Guid("F76254F2-8F4A-45B3-9145-90BE3112F7F3");

            public static readonly Guid CMF_CLASSID = new Guid("44FC97F5-3674-44C7-BF19-7818E77A44BF");
            public const string CMF_CLASSNAME = "PropertySettings.CollectionPropertySettings";

            public static readonly Guid PROPID_MinimumItems = new Guid("0427CD50-0C8D-4447-A6D0-8472FFEE1F04");
            public const string PROPNAME_MinimumItems = "CollectionPropertySettings.MinimumItems";

            public static readonly Guid PROPID_MaximumItems = new Guid("4FD646CD-E67D-4F4B-90ED-E7D71B839B91");
            public const string PROPNAME_MaximumItems = "CollectionPropertySettings.MaximumItems";

            public const string PROPNAME_ItemValueSettings = "CollectionPropertySettings.ItemValueSettings";
            public static readonly Guid PROPID_ItemValueSettings = new Guid("739A8493-06B0-49AC-8C8E-054534500470");

            public const string PROPNAME_ItemValueIsUnique = "CollectionPropertySettings.ItemValueIsUnique";
            public static readonly Guid PROPID_ItemValueIsUnique = new Guid("8A9AA881-CEFC-4A47-9E86-C52661308C7E");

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
                return new CollectionPropertySettings(environment, args);
            }


            #region Entity Storage Initialisation

            protected override OperationResult DoInitializeStorageProperties(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies

                // STEP 2: Create new objects
                    new Property(environment)
                    {
                        Id = PROPID_MinimumItems,
                        Domain = environment.Root,
                        Name = PROPNAME_MinimumItems,
                        InitialState = ObjectInitState.New,

                        Type = SimplePropertyType.Instance,
                        ValueType = RSCMFV1.ValueTypes.Integer,
                        StorageType = PropertyStorageType.CMFStorage,
                    }.Save();

                    new Property(environment)
                    {
                        Id = PROPID_MaximumItems,
                        Domain = environment.Root,
                        Name = PROPNAME_MaximumItems,
                        InitialState = ObjectInitState.New,

                        Type = SimplePropertyType.Instance,
                        ValueType = RSCMFV1.ValueTypes.Integer,
                        StorageType = PropertyStorageType.CMFStorage,
                    }.Save();

                    new Property(environment)
                    {
                        Id = PROPID_ItemValueIsUnique,
                        Domain = environment.Root,
                        Name = PROPNAME_ItemValueIsUnique,
                        InitialState = ObjectInitState.New,

                        Type = SimplePropertyType.Instance,
                        ValueType = RSCMFV1.ValueTypes.Boolean,
                        StorageType = PropertyStorageType.CMFStorage,
                    }.Save();

                    new Property(environment)
                    {
                        Id = PROPID_ItemValueSettings,
                        Domain = environment.Root,
                        Name = PROPNAME_ItemValueSettings,
                        InitialState = ObjectInitState.New,

                        Type = SimplePropertyType.Instance,
                        ValueType = RSCMFV1.ValueTypes.EntityChild,
                        StorageType = PropertyStorageType.CMFStorage,
                    }.Save();

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageSchemata(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                    var minimumItemsProperty = environment.Properties[PROPID_MinimumItems];
                    var maximumItemsProperty = environment.Properties[PROPID_MaximumItems];
                    var itemValueIsUniqueProperty = environment.Properties[PROPID_ItemValueIsUnique];
                    var itemValueSettingsProperty = environment.Properties[PROPID_ItemValueSettings];

                // STEP 2: Create new objects
                    new Schema(environment)
                    {
                        Id = CMF_SCHEMAID_CollectionPropertySettings,
                        Domain = environment.Root,
                        Name = CMF_CLASSNAME,
                        InitialState = ObjectInitState.New,

                        Title = "Collection Property Settings",
                        Description = "Configuration options common to all collection properties",

                        PropertiesList = new[] 
                                {
                                    minimumItemsProperty,
                                    maximumItemsProperty,
                                    itemValueIsUniqueProperty,
                                    itemValueSettingsProperty
                                }
                    }.Save();

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageClasses(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                    var collectionPropertySettingsSchema = environment.Schemata[CMF_SCHEMAID_CollectionPropertySettings];
                    var baseClass = environment.Classes[PropertySettings.EntityType.CMF_CLASSID];

                // STEP 2: Create new objects
                    new Class(environment)
                    {
                        Id = CMF_CLASSID,
                        Domain = environment.Root,
                        Name = CMF_CLASSNAME,
                        InitialState = ObjectInitState.New,

                        Base = baseClass,

                        Title = "Collection Property Settings",
                        Description = "Configuration options common to all collection properties",
                        EntityTypeClass = typeof(EntityType),

                        SchemataList = new[] {
                                    collectionPropertySettingsSchema
                                }
                    }.Save(new CMFObjectSaveArgs { Depth = ObjectTreeDepth.AllReferenced });  

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStoragePropertySettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                    var minimumItemsProperty = environment.Properties[PROPID_MinimumItems];
                    var maximumItemsProperty = environment.Properties[PROPID_MaximumItems];
                    var itemValueIsUniqueProperty = environment.Properties[PROPID_ItemValueIsUnique];
                    var itemValueSettingsProperty = environment.Properties[PROPID_ItemValueSettings];

                // STEP 2: Create new objects
                    minimumItemsProperty.Settings = new SimplePropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Minimum Number of Items",
                        Description = "Specifies the minimum number of items that must be provided for the collection property value. A setting of 0 (zero) creates an optional property.",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                        //DefaultValue = null,
                    };
                    minimumItemsProperty.Save();

                    maximumItemsProperty.Settings = new SimplePropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Maximum Number of Items",
                        Description = "Specifies the maximum number of items that must be provided for the collection property value. A setting of -1 means that there is no upper limit on the number of items that can be added to the collection.",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                        //DefaultValue = null,
                    };
                    maximumItemsProperty.Save();

                    itemValueIsUniqueProperty.Settings = new SimplePropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Item Value Must be Unique",
                        Description = "If set to Yes then items in the collection must have unique values, meaning the same value cannot occur twice in the collection",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                        //DefaultValue = null,
                    };
                    itemValueIsUniqueProperty.Save();

                    itemValueSettingsProperty.Settings = new SimplePropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Item Value Settings",
                        Description = "Specifies options and constraints for an item in the collection",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                        //DefaultValue = null,
                    };
                    itemValueSettingsProperty.Save();

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageValueSettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                    //var firstPropertySettings = environment.Properties[PROPID_First].Settings as SimplePropertySettings;
                    //var secondPropertySettings = environment.Properties[PROPID_Second].Settings as CollectionPropertySettings;

                // STEP 2: Create new objects
                    ValueSettings.SetDefaultValueSettings(
                        PROPID_MinimumItems,
                        new NumericValueSettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            AllowedRange = new NumericRange(ComparisonOperator.GTE, 0, ComparisonOperator.NONE, 0, FloatValueType.Instance.PrecisionDefault),
                            DefaultValueNative = 0
                        }
                    );

                    ValueSettings.SetDefaultValueSettings(
                        PROPID_MaximumItems, 
                        new NumericValueSettings(environment)
                            {
                                InitialState = ObjectInitState.New, 
                                AllowedRange = new NumericRange(ComparisonOperator.GTE, -1, ComparisonOperator.NONE, 0, FloatValueType.Instance.PrecisionDefault),
                                DefaultValueNative = -1
                            }
                    );

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            #endregion // Entity Storage Initialisation


        }

        #endregion // Entity Type Definition
    }
}
