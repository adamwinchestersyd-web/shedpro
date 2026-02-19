using System;
using System.Collections.Generic;
using System.Globalization;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema.DataTypes;
using Resolv.CMF.Storage;
using Resolv.Extensions.System;

namespace Resolv.CMF.Schema
{
    public class EnumValueSettings : ValueSettings
    {
        protected const string PROPNAME_DefaultValue = "EnumValueSettings.DefaultValue";
        protected const string PROPNAME_Values = "EnumValueSettings.Values";

        #region Field Declarations

        private int? _defaultValue;
        private EntityPropertyValueStatus _defaultValueStatus;

        private OrderedChildEntityPropertyValue _values;
        private EntityPropertyValueStatus _valuesStatus;

        #endregion // Field Declarations


        #region Constructors

        public EnumValueSettings(CMFEnvironment environment, EntityInitArgs args = null)
            : base(environment, environment.Root.Id, EntityType.CMF_CLASSNAME, args)
        {
        }

        /// <summary>
        /// Initialises a new EnumValueSettings instance, populating available options with 
        /// the items from a .Net Enum. If [Description] attributes are available for the 
        /// enum members then they will be used.
        /// </summary>
        /// <param name="environment"></param>
        /// <param name="enumType"></param>
        /// <param name="domain"></param>
        /// <param name="name"></param>
        /// <param name="id"></param>
        public EnumValueSettings(CMFEnvironment environment, Type enumType, ObjectInitState initialState = ObjectInitState.New, Domain domain = null, string name = null, Guid id = new Guid(), IList<int> excludedItems = null) 
            : base(environment, environment.Root.Id, EntityType.CMF_CLASSNAME, null)
        {
            if (initialState != ObjectInitState.New && initialState != ObjectInitState.Virtual)
            {
                throw new ArgumentOutOfRangeException("initialState", "Must specify NEW or VIRTUAL state for new EnumValueSettings object initialised from ENUM definition");
            }

            // STEP 1: Initialise this entity
                if (domain != null)
                {
                    this.Domain = domain;
                }

                if (!String.IsNullOrEmpty(name))
                {
                    this.Name = name;
                }

                if (id != Guid.Empty)
                {
                    this.Id = id;
                }

                this.InitialState = initialState;


            // STEP 2: Build a list of excluded items
                HashSet<int> excludedItemsById = (excludedItems != null) ? new HashSet<int>(excludedItems) : null;

            // STEP 3: Build a list of values and descriptions
                var enumItems = Resolv.Extensions.System.EnumExtensions.GetEnumValueDescriptions<int>(enumType);
                var valuesList = new List<NamedValue<int>>(enumItems.Length);

                foreach (EnumValueInfo<int> enumItem in enumItems)
                {
                    // Skip Excluded items
                    if (excludedItemsById != null && excludedItemsById.Contains(enumItem.Value))
                    {
                        continue;
                    }

                    // Add new item to list
                    valuesList.Add(new NamedValue<int>(enumItem.Value, enumItem.Description, ""));
                }

                this.ValuesList = valuesList;
        }


        #endregion // Constructors




        #region Public Properties

        /// <summary>
        /// Gets or sets the values available to be selected, using NamedValue objects. This 
        /// will update the Values collection automatically.
        /// </summary>
        public IList<NamedValue<int>> ValuesList
        {
            get { return GetValuesNative(); }
            set
            {
                this.Values.Clear(PropertySetArgs.SystemSpecifiedValue);

                if (value == null)
                    return;

                foreach (var item in value)
                {
                    var valueItem = new PropertySettingsNamedValue(this.Environment)
                    {
                        InitialState = ObjectInitState.New,
                        Value = item.NativeValue.ToString(CultureInfo.InvariantCulture),
                        Title = item.Label,
                        Description = item.Description
                    };

                    this.Values.AppendValue(valueItem, PropertySetArgs.SystemSpecifiedValue);
                }
            }
        }

        #endregion // Public Properties


        #region ValueSettings Implementation

        protected override ValuePolicy DoNewValuePolicy(Property targetProperty, string targetFieldKey, EntitySelection targetEntities)
        {
            return new EnumValuePolicy(targetProperty, targetFieldKey, targetEntities);
        }


        protected override void DoFillValuePolicy(ValuePolicy policy, Property property)
        {
            // STEP 1: Call on base functionality
                base.DoFillValuePolicy(policy, property);

            // STEP 2: Get reference to concrete policy class
                var policyNative = Converters.CastTo<EnumValuePolicy>(policy);       // Result is guaranteed non-null

            // STEP 3: Fill properties specific to this implementation of ValuePolicy
                policyNative.AllowedValues = this.GetValuesNative();
        }

        #endregion // ValueSettings Implementation


        
        #region CMF Properties

        public override object DefaultValue
        {
            get { return this.DefaultValueNative; }
            set { SetSimplePropertyValue(PROPNAME_DefaultValue, value, PropertySetArgs.UserSpecifiedValue); }
        }

        public int? DefaultValueNative
        {
            get
            {
                return GetValue(PROPNAME_DefaultValue, _defaultValueStatus, ref _defaultValue);
            }
            set { SetSimplePropertyValue(PROPNAME_DefaultValue, value, PropertySetArgs.UserSpecifiedValue); }            
        }

        /// <summary>
        /// Specifies the values available to be selected
        /// </summary>
        public OrderedChildEntityPropertyValue Values
        {
            get { return GetValue(PROPNAME_Values, _valuesStatus, ref _values); }
            set { SetSimplePropertyValue(PROPNAME_Values, value, PropertySetArgs.UserSpecifiedValue); }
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

                case EnumValueSettings.PROPNAME_Values:
                    return this._values;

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

                case EnumValueSettings.PROPNAME_Values:
                    return SetCollectionValue(ref this._values, property, propertyValue, previousPropertyValue);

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

                case EnumValueSettings.PROPNAME_Values:
                    return this._valuesStatus;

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

                case EnumValueSettings.PROPNAME_Values:
                    this._valuesStatus = status;
                    return true;

                default:
                    return base.DoSetCustomPropertyValueStatus(property, status);
            }
        }

        // --------------------------------------------------------------------------------
        #endregion



        #region Protected Methods

        /// <summary>
        /// Converts the Values collection to a list of NamedValue values, which can 
        /// be used with an EnumValuePolicy object
        /// </summary>
        /// <returns></returns>
        protected IList<NamedValue<int>> GetValuesNative()
        {
            var result = new List<NamedValue<int>>(this.Values.Count);
            for (int idx = 0; idx < this.Values.Count; idx++)
            {
                // Get reference to Named Value from Settings object
                var value = this.Values.GetValueAs<PropertySettingsNamedValue>(idx);
                if (value == null)
                    continue;

                // Add NamedValue to result
                result.Add(
                    new NamedValue<int>(
                        value: Int32.Parse(value.Value), 
                        label: value.Title, 
                        description: value.Description
                    )                    
                );
            }

            // RETURN: Collection of NamedValue objects initialised with values 
            //         from (this) ValueSettings object
            return result;
        } 

        #endregion


        // ================================================================================
        #region Entity Type Definition

        public new class EntityType : EntityTypeBase
        {
            #region CMF Constants

            public static readonly Guid CMF_SCHEMAID_EnumValueSettings = new Guid("F37D7C50-CDF7-4400-A16D-23FB41D6EA6E");

            public static readonly Guid CMF_CLASSID = new Guid("F1D24B4F-8E11-41EA-9403-DDCBBBCD66CC");
            public static readonly string CMF_CLASSNAME = "EnumValueSettings";

            public static readonly string PROPNAME_DefaultValue = EnumValueSettings.PROPNAME_DefaultValue;
            public static readonly Guid PROPID_DefaultValue = new Guid("56DA2512-B291-4416-8C93-F287BDE23880");

            public static readonly string PROPNAME_Values = EnumValueSettings.PROPNAME_Values;
            public static readonly Guid PROPID_Values = new Guid("FD0C685D-3491-43EF-94C9-8C8E7D99197D");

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
                return new EnumValueSettings(environment, args);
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
                        ValueType = RSCMFV1.ValueTypes.Enum,
                        StorageType = PropertyStorageType.CustomStorage,
                    }.Save();

                    new Property(environment)
                    {
                        Id = PROPID_Values,
                        Domain = environment.Root,
                        Name = PROPNAME_Values,
                        InitialState = ObjectInitState.New,

                        Type = OrderedChildEntityPropertyType.Instance,
                        ValueType = RSCMFV1.ValueTypes.EntityChild,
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
                        Id = CMF_SCHEMAID_EnumValueSettings,
                        Domain = environment.Root,
                        Name = CMF_CLASSNAME,
                        InitialState = ObjectInitState.New,

                        Title = "Enum Value Settings",
                        Description = "Settings to define behaviour of enumerated (multiple-choice) values used in CMF properties",

                        PropertiesList = new[] 
                                {
                                    environment.Properties[PROPID_Values],
                                    environment.Properties[PROPID_DefaultValue],
                                }
                    }.Save();

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageClasses(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                    var entityValueSettingsSchema = environment.Schemata[CMF_SCHEMAID_EnumValueSettings];

                // STEP 2: Create new objects
                    new Class(environment)
                    {
                        Id = CMF_CLASSID,
                        Domain = environment.Root,
                        Name = CMF_CLASSNAME,
                        InitialState = ObjectInitState.New,

                        BaseId = ValueSettings.EntityType.CMF_CLASSID,
                        Title = "Enum Value Settings",
                        Description = "Provides configurable settings for Enum (Multiple-Choice) Value Types",
                        EntityTypeClass = typeof(EnumValueSettings.EntityType),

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
                    var valuesProperty = environment.Properties[PROPID_Values];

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

                    valuesProperty.Settings = new CollectionPropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Available Values",
                        Description = "Specifies a list of available values (and associated labels) that can be selected by users as values for this property",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsReadOnly = false,
                        IsGroupSettable = false,
                        DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                    };
                    valuesProperty.Save();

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
