using System;
using Resolv.CMF.Entities;
using Resolv.CMF.Storage;
using Resolv.Extensions.System;

namespace Resolv.CMF.Schema
{
    public class BooleanValueSettings : ValueSettings
    {
        #region CMF Property Names

        protected const string PROPNAME_DefaultValue = "BooleanValueSettings.DefaultValue";

        protected const string PROPNAME_FalseValueLabel = "BooleanValueSettings.FalseValueLabel";
        protected const string PROPNAME_FalseValueDescription = "BooleanValueSettings.FalseValueDescription";
        protected const string PROPNAME_FalseValueIsAllowed = "BooleanValueSettings.FalseValueIsAllowed";

        protected const string PROPNAME_TrueValueLabel = "BooleanValueSettings.TrueValueLabel";
        protected const string PROPNAME_TrueValueDescription = "BooleanValueSettings.TrueValueDescription";
        protected const string PROPNAME_TrueValueIsAllowed = "BooleanValueSettings.TrueValueIsAllowed";

        protected const string PROPNAME_NullValueLabel = "BooleanValueSettings.NullValueLabel";
        protected const string PROPNAME_NullValueDescription = "BooleanValueSettings.NullValueDescription";
        protected const string PROPNAME_NullValueIsAllowed = "BooleanValueSettings.NullValueIsAllowed";

        #endregion // CMF Property Names


        #region Field Declarations

        private bool? _defaultValue;
        private EntityPropertyValueStatus _defaultValueStatus;

        private string _falseValueLabel;
        private EntityPropertyValueStatus _falseValueLabelStatus;

        private string _trueValueLabel;
        private EntityPropertyValueStatus _trueValueLabelStatus;

        private string _nullValueLabel;
        private EntityPropertyValueStatus _nullValueLabelStatus;


        private string _falseValueDescription;
        private EntityPropertyValueStatus _falseValueDescriptionStatus;

        private string _trueValueDescription;
        private EntityPropertyValueStatus _trueValueDescriptionStatus;

        private string _nullValueDescription;
        private EntityPropertyValueStatus _nullValueDescriptionStatus;


        private bool _falseValueIsAllowed = true;
        private EntityPropertyValueStatus _falseValueIsAllowedStatus;

        private bool _trueValueIsAllowed = true;
        private EntityPropertyValueStatus _trueValueIsAllowedStatus;

        private bool _nullValueIsAllowed = true;
        private EntityPropertyValueStatus _nullValueIsAllowedStatus;



        #endregion // Field Declarations


        #region Constructors


        /// <summary>
        /// Initialises a new BooleanValueSettings instance using the BooleanValueSettings CMF class, or 
        /// a derived CMF class definition
        /// </summary>
        /// <param name="environment"></param>
        /// <param name="args"></param>
        public BooleanValueSettings(CMFEnvironment environment, EntityInitArgs args = null)
            : base(environment, environment.Root.Id, EntityType.CMF_CLASSNAME, args)
        {
        }

        #endregion // Constructors




        #region Public Properties


        public override object DefaultValue
        {
            get { return GetValue(PROPNAME_DefaultValue, this._defaultValueStatus, ref this._defaultValue); }
            set { SetSimplePropertyValue(PROPNAME_DefaultValue, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public bool? DefaultValueNative
        {
            get { return GetValue(PROPNAME_DefaultValue, this._defaultValueStatus, ref this._defaultValue); }
            set { SetSimplePropertyValue(PROPNAME_DefaultValue, value, PropertySetArgs.SystemSpecifiedValue); }
        }


        public bool NullValueIsAllowed
        {
            get { return GetValue(PROPNAME_NullValueIsAllowed, this._nullValueIsAllowedStatus, ref this._nullValueIsAllowed); }
            set { SetSimplePropertyValue(PROPNAME_NullValueIsAllowed, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public string NullValueLabel
        {
            get { return GetValue(PROPNAME_NullValueLabel, this._nullValueLabelStatus, ref this._nullValueLabel); }
            set { SetSimplePropertyValue(PROPNAME_NullValueLabel, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public string NullValueDescription
        {
            get { return GetValue(PROPNAME_NullValueDescription, this._nullValueDescriptionStatus, ref this._nullValueDescription); }
            set { SetSimplePropertyValue(PROPNAME_NullValueDescription, value, PropertySetArgs.SystemSpecifiedValue); }
        }


        public bool FalseValueIsAllowed
        {
            get { return GetValue(PROPNAME_FalseValueIsAllowed, this._falseValueIsAllowedStatus, ref this._falseValueIsAllowed); }
            set { SetSimplePropertyValue(PROPNAME_FalseValueIsAllowed, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public string FalseValueLabel
        {
            get { return GetValue(PROPNAME_FalseValueLabel, this._falseValueLabelStatus, ref this._falseValueLabel); }
            set { SetSimplePropertyValue(PROPNAME_FalseValueLabel, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public string FalseValueDescription
        {
            get { return GetValue(PROPNAME_FalseValueDescription, this._falseValueDescriptionStatus, ref this._falseValueDescription); }
            set { SetSimplePropertyValue(PROPNAME_FalseValueDescription, value, PropertySetArgs.SystemSpecifiedValue); }
        }


        public bool TrueValueIsAllowed
        {
            get { return GetValue(PROPNAME_TrueValueIsAllowed, this._trueValueIsAllowedStatus, ref this._trueValueIsAllowed); }
            set { SetSimplePropertyValue(PROPNAME_TrueValueIsAllowed, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public string TrueValueLabel
        {
            get { return GetValue(PROPNAME_TrueValueLabel, this._trueValueLabelStatus, ref this._trueValueLabel); }
            set { SetSimplePropertyValue(PROPNAME_TrueValueLabel, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public string TrueValueDescription
        {
            get { return GetValue(PROPNAME_TrueValueDescription, this._trueValueDescriptionStatus, ref this._trueValueDescription); }
            set { SetSimplePropertyValue(PROPNAME_TrueValueDescription, value, PropertySetArgs.SystemSpecifiedValue); }
        }



        #endregion // Public Properties


        #region ValueSettings Implementation

        protected override ValuePolicy DoNewValuePolicy(Property targetProperty, string targetFieldKey, EntitySelection targetEntities)
        {
            return new BooleanValuePolicy(targetProperty, targetFieldKey, targetEntities);
        }


        protected override void DoFillValuePolicy(ValuePolicy policy, Property property)
        {
            // STEP 1: Call on base functionality
                base.DoFillValuePolicy(policy, property);

            // STEP 2: Get reference to concrete policy class
                var policyNative = Converters.CastTo<BooleanValuePolicy>(policy);       // Result is guaranteed non-null

            // STEP 3: Fill properties specific to this implementation of ValuePolicy
                policyNative.NullValueIsAllowed = this.NullValueIsAllowed;
                policyNative.NullValueLabel = this.NullValueLabel;
                policyNative.NullValueDescription = this.NullValueDescription;

                policyNative.FalseValueIsAllowed = this.FalseValueIsAllowed;
                policyNative.FalseValueLabel = this.FalseValueLabel;
                policyNative.FalseValueDescription = this.FalseValueDescription;

                policyNative.TrueValueIsAllowed = this.TrueValueIsAllowed;
                policyNative.TrueValueLabel = this.TrueValueLabel;
                policyNative.TrueValueDescription = this.TrueValueDescription;
        }

        #endregion // ValueSettings Implementation



        #region CMF Properties



        #endregion // CMF Properties



        #region CMF Methods
        // --------------------------------------------------------------------------------

        protected override PropertyValue DoGetCustomPropertyValue(Property property)
        {
            switch (property.Name)
            {
                case PROPNAME_DefaultValue:
                    return new SimplePropertyValue(this, property, this._defaultValue);


                case PROPNAME_NullValueIsAllowed:
                    return new SimplePropertyValue(this, property, this._nullValueIsAllowed);

                case PROPNAME_NullValueLabel:
                    return new SimplePropertyValue(this, property, this._nullValueLabel);

                case PROPNAME_NullValueDescription:
                    return new SimplePropertyValue(this, property, this._nullValueDescription);


                case PROPNAME_TrueValueIsAllowed:
                    return new SimplePropertyValue(this, property, this._trueValueIsAllowed);

                case PROPNAME_TrueValueLabel:
                    return new SimplePropertyValue(this, property, this._trueValueLabel);

                case PROPNAME_TrueValueDescription:
                    return new SimplePropertyValue(this, property, this._trueValueDescription);


                case PROPNAME_FalseValueIsAllowed:
                    return new SimplePropertyValue(this, property, this._falseValueIsAllowed);

                case PROPNAME_FalseValueLabel:
                    return new SimplePropertyValue(this, property, this._falseValueLabel);

                case PROPNAME_FalseValueDescription:
                    return new SimplePropertyValue(this, property, this._falseValueDescription);


                default:
                    return base.DoGetCustomPropertyValue(property);
            }


        }

        protected override PropertySetResult DoSetCustomPropertyValue(Property property, PropertyValue propertyValue, PropertyValue previousPropertyValue, PropertySetArgs args, PropertyAssignmentType assignmentType)
        {
            switch (property.Name)
            {
                case PROPNAME_DefaultValue:
                    return SetSimpleValue(ref this._defaultValue, property, propertyValue, previousPropertyValue, null);


                case PROPNAME_NullValueIsAllowed:
                    return SetSimpleValue(ref this._nullValueIsAllowed, property, propertyValue, previousPropertyValue, false);

                case PROPNAME_NullValueLabel:
                    return SetSimpleValue(ref this._nullValueLabel, property, propertyValue, previousPropertyValue, null);

                case PROPNAME_NullValueDescription:
                    return SetSimpleValue(ref this._nullValueDescription, property, propertyValue, previousPropertyValue, null);


                case PROPNAME_FalseValueIsAllowed:
                    return SetSimpleValue(ref this._falseValueIsAllowed, property, propertyValue, previousPropertyValue, false);

                case PROPNAME_FalseValueLabel:
                    return SetSimpleValue(ref this._falseValueLabel, property, propertyValue, previousPropertyValue, null);

                case PROPNAME_FalseValueDescription:
                    return SetSimpleValue(ref this._falseValueDescription, property, propertyValue, previousPropertyValue, null);


                case PROPNAME_TrueValueIsAllowed:
                    return SetSimpleValue(ref this._trueValueIsAllowed, property, propertyValue, previousPropertyValue, false);

                case PROPNAME_TrueValueLabel:
                    return SetSimpleValue(ref this._trueValueLabel, property, propertyValue, previousPropertyValue, null);

                case PROPNAME_TrueValueDescription:
                    return SetSimpleValue(ref this._trueValueDescription, property, propertyValue, previousPropertyValue, null);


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


                case PROPNAME_NullValueIsAllowed:
                    return this._nullValueIsAllowedStatus;

                case PROPNAME_NullValueLabel:
                    return this._nullValueLabelStatus;

                case PROPNAME_NullValueDescription:
                    return this._nullValueDescriptionStatus;


                case PROPNAME_FalseValueIsAllowed:
                    return this._falseValueIsAllowedStatus;

                case PROPNAME_FalseValueLabel:
                    return this._falseValueLabelStatus;

                case PROPNAME_FalseValueDescription:
                    return this._falseValueDescriptionStatus;


                case PROPNAME_TrueValueIsAllowed:
                    return this._trueValueIsAllowedStatus;

                case PROPNAME_TrueValueLabel:
                    return this._trueValueLabelStatus;

                case PROPNAME_TrueValueDescription:
                    return this._trueValueDescriptionStatus;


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


                case PROPNAME_NullValueIsAllowed:
                    this._nullValueIsAllowedStatus = status;
                    return true;

                case PROPNAME_NullValueLabel:
                    this._nullValueLabelStatus = status;
                    return true;

                case PROPNAME_NullValueDescription:
                    this._nullValueDescriptionStatus = status;
                    return true;


                case PROPNAME_FalseValueIsAllowed:
                    this._falseValueIsAllowedStatus = status;
                    return true;

                case PROPNAME_FalseValueLabel:
                    this._falseValueLabelStatus = status;
                    return true;

                case PROPNAME_FalseValueDescription:
                    this._falseValueDescriptionStatus = status;
                    return true;


                case PROPNAME_TrueValueIsAllowed:
                    this._trueValueIsAllowedStatus = status;
                    return true;

                case PROPNAME_TrueValueLabel:
                    this._trueValueLabelStatus = status;
                    return true;

                case PROPNAME_TrueValueDescription:
                    this._trueValueDescriptionStatus = status;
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

            public static readonly Guid CMF_SCHEMAID = new Guid("B93B7D25-DB75-4680-8CDD-9AA8B9E01588");

            public static readonly Guid CMF_CLASSID = new Guid("256115E9-1CCC-4955-AC03-C2BAFB7AF6E3");
            public static readonly string CMF_CLASSNAME = "BooleanValueSettings";

            public static readonly string PROPNAME_DefaultValue = BooleanValueSettings.PROPNAME_DefaultValue;
            public static readonly Guid PROPID_DefaultValue = new Guid("F4033C6D-0D6C-49CF-AD93-6A61CE4EF623");


            public static readonly string PROPNAME_NullValueIsAllowed = BooleanValueSettings.PROPNAME_NullValueIsAllowed;
            public static readonly Guid PROPID_NullValueIsAllowed = new Guid("13EE9D35-F9D2-4779-A420-BD80C6CD2B38");

            public static readonly string PROPNAME_NullValueLabel = BooleanValueSettings.PROPNAME_NullValueLabel;
            public static readonly Guid PROPID_NullValueLabel = new Guid("43605624-170F-44CC-B586-A7D9A59A0786");

            public static readonly string PROPNAME_NullValueDescription = BooleanValueSettings.PROPNAME_NullValueDescription;
            public static readonly Guid PROPID_NullValueDescription = new Guid("0FBC43E7-7836-4996-B36D-322ED1BA6B6E");


            public static readonly string PROPNAME_FalseValueIsAllowed = BooleanValueSettings.PROPNAME_FalseValueIsAllowed;
            public static readonly Guid PROPID_FalseValueIsAllowed = new Guid("07193E73-71ED-4F6D-85B7-3DDC12369CA0");

            public static readonly string PROPNAME_FalseValueLabel = BooleanValueSettings.PROPNAME_FalseValueLabel;
            public static readonly Guid PROPID_FalseValueLabel = new Guid("DFAE967E-95C1-42C6-9EEA-5BCCE75F14AB");

            public static readonly string PROPNAME_FalseValueDescription = BooleanValueSettings.PROPNAME_FalseValueDescription;
            public static readonly Guid PROPID_FalseValueDescription = new Guid("4622EDBD-789D-4AD2-9373-771AAE8B5D93");


            public static readonly string PROPNAME_TrueValueIsAllowed = BooleanValueSettings.PROPNAME_TrueValueIsAllowed;
            public static readonly Guid PROPID_TrueValueIsAllowed = new Guid("C331A90F-4FB1-4497-A6AE-C4DFC106F045");

            public static readonly string PROPNAME_TrueValueLabel = BooleanValueSettings.PROPNAME_TrueValueLabel;
            public static readonly Guid PROPID_TrueValueLabel = new Guid("5B09F9AD-2F1C-4986-85CB-C3F825AB50CE");

            public static readonly string PROPNAME_TrueValueDescription = BooleanValueSettings.PROPNAME_TrueValueDescription;
            public static readonly Guid PROPID_TrueValueDescription = new Guid("D706DE23-0CED-4D2D-968B-A4CD5452AB43");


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
                return new BooleanValueSettings(environment, args);
            }

            #region Entity Storage Initialisation

            protected override OperationResult DoInitializeStorageProperties(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies

                // STEP 2: Create new objects
                    // 2a) Default Value Property
                        new Property(environment)
                    {
                        Id = PROPID_DefaultValue,
                        Domain = environment.Root,
                        Name = PROPNAME_DefaultValue,
                        InitialState = ObjectInitState.New,

                        Type = RSCMFV1.PropertyTypes.Simple,
                        ValueType = RSCMFV1.ValueTypes.Boolean,
                        StorageType = PropertyStorageType.CustomStorage,
                    }.Save();


                    // 2b) Null Value Allowed/Label/Description properties
                    new Property(environment)
                    {
                        Id = PROPID_NullValueIsAllowed,
                        Domain = environment.Root,
                        Name = PROPNAME_NullValueIsAllowed,
                        InitialState = ObjectInitState.New,

                        Type = RSCMFV1.PropertyTypes.Simple,
                        ValueType = RSCMFV1.ValueTypes.Boolean,
                        StorageType = PropertyStorageType.CustomStorage,
                    }.Save();

                    new Property(environment)
                    {
                        Id = PROPID_NullValueLabel,
                        Domain = environment.Root,
                        Name = PROPNAME_NullValueLabel,
                        InitialState = ObjectInitState.New,

                        Type = RSCMFV1.PropertyTypes.Simple,
                        ValueType = RSCMFV1.ValueTypes.String,
                        StorageType = PropertyStorageType.CustomStorage,
                    }.Save();

                    new Property(environment)
                    {
                        Id = PROPID_NullValueDescription,
                        Domain = environment.Root,
                        Name = PROPNAME_NullValueDescription,
                        InitialState = ObjectInitState.New,

                        Type = RSCMFV1.PropertyTypes.Simple,
                        ValueType = RSCMFV1.ValueTypes.String,
                        StorageType = PropertyStorageType.CustomStorage,
                    }.Save();


                    // 2c) False Value Allowed/Label/Description properties
                    new Property(environment)
                    {
                        Id = PROPID_FalseValueIsAllowed,
                        Domain = environment.Root,
                        Name = PROPNAME_FalseValueIsAllowed,
                        InitialState = ObjectInitState.New,

                        Type = RSCMFV1.PropertyTypes.Simple,
                        ValueType = RSCMFV1.ValueTypes.Boolean,
                        StorageType = PropertyStorageType.CustomStorage,
                    }.Save();

                    new Property(environment)
                    {
                        Id = PROPID_FalseValueLabel,
                        Domain = environment.Root,
                        Name = PROPNAME_FalseValueLabel,
                        InitialState = ObjectInitState.New,

                        Type = RSCMFV1.PropertyTypes.Simple,
                        ValueType = RSCMFV1.ValueTypes.String,
                        StorageType = PropertyStorageType.CustomStorage,
                    }.Save();

                    new Property(environment)
                    {
                        Id = PROPID_FalseValueDescription,
                        Domain = environment.Root,
                        Name = PROPNAME_FalseValueDescription,
                        InitialState = ObjectInitState.New,

                        Type = RSCMFV1.PropertyTypes.Simple,
                        ValueType = RSCMFV1.ValueTypes.String,
                        StorageType = PropertyStorageType.CustomStorage,
                    }.Save();


                    // 2d) True Value Allowed/Label/Description properties
                    new Property(environment)
                    {
                        Id = PROPID_TrueValueIsAllowed,
                        Domain = environment.Root,
                        Name = PROPNAME_TrueValueIsAllowed,
                        InitialState = ObjectInitState.New,

                        Type = RSCMFV1.PropertyTypes.Simple,
                        ValueType = RSCMFV1.ValueTypes.Boolean,
                        StorageType = PropertyStorageType.CustomStorage,
                    }.Save();

                    new Property(environment)
                    {
                        Id = PROPID_TrueValueLabel,
                        Domain = environment.Root,
                        Name = PROPNAME_TrueValueLabel,
                        InitialState = ObjectInitState.New,

                        Type = RSCMFV1.PropertyTypes.Simple,
                        ValueType = RSCMFV1.ValueTypes.String,
                        StorageType = PropertyStorageType.CustomStorage,
                    }.Save();

                    new Property(environment)
                    {
                        Id = PROPID_TrueValueDescription,
                        Domain = environment.Root,
                        Name = PROPNAME_TrueValueDescription,
                        InitialState = ObjectInitState.New,

                        Type = RSCMFV1.PropertyTypes.Simple,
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
                    Id = CMF_SCHEMAID,
                    Domain = environment.Root,
                    Name = CMF_CLASSNAME,
                    InitialState = ObjectInitState.New,

                    Title = "Boolean Value Settings",
                    Description = "Settings to define behaviour of boolean (yes/no) values used in CMF properties",

                    PropertiesList = new[] 
                    {
                        environment.Properties[PROPID_NullValueIsAllowed],
                        environment.Properties[PROPID_NullValueLabel],
                        environment.Properties[PROPID_NullValueDescription],

                        environment.Properties[PROPID_FalseValueIsAllowed],
                        environment.Properties[PROPID_FalseValueLabel],
                        environment.Properties[PROPID_FalseValueDescription],

                        environment.Properties[PROPID_TrueValueIsAllowed],
                        environment.Properties[PROPID_TrueValueLabel],
                        environment.Properties[PROPID_TrueValueDescription],

                        environment.Properties[PROPID_DefaultValue],
                    }
                }.Save();

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageClasses(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                // STEP 2: Create new objects
                    new Class(environment)
                    {
                        Id = CMF_CLASSID,
                        Domain = environment.Root,
                        Name = CMF_CLASSNAME,
                        InitialState = ObjectInitState.New,

                        BaseId = ValueSettings.EntityType.CMF_CLASSID,
                        Title = "Boolean Value Settings",
                        Description = "Provides configurable settings for string values",
                        EntityTypeClass = typeof(EntityType),

                        SchemataList = new[] 
                        {
                            environment.Schemata[CMF_SCHEMAID]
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
                    PROPID_NullValueIsAllowed,
                    new SimplePropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Null Value Is Allowed?",
                        Description = "To allow this field to contain an empty (null) value that is neither Yes or No - set this to Yes",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                    }
                );

                PropertySettings.SetDefaultPropertySettings(
                    PROPID_NullValueLabel,
                    new SimplePropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Null Value Label",
                        Description = "The label to be displayed for null values. If you leave this blank then null values will display as \"(Not Specified)\" by default",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                    }
                );

                PropertySettings.SetDefaultPropertySettings(
                    PROPID_NullValueDescription,
                    new SimplePropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Null Value Description",
                        Description = "An optional description to be displayed with null values. By default this is empty.",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                    }
                );



                PropertySettings.SetDefaultPropertySettings(
                    PROPID_FalseValueIsAllowed,
                    new SimplePropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "False Value Is Allowed?",
                        Description = "Set this to Yes in order to allow users to select False (i.e. \"No\") for this field",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                    }
                );

                PropertySettings.SetDefaultPropertySettings(
                    PROPID_FalseValueLabel,
                    new SimplePropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "False Value Label",
                        Description = "The label to be displayed for false values. If you leave this blank then false values will display as \"No\" by default",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                    }
                );

                PropertySettings.SetDefaultPropertySettings(
                    PROPID_FalseValueDescription,
                    new SimplePropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "False Value Description",
                        Description = "An optional description to be displayed with false values. By default this is empty.",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                    }
                );




                PropertySettings.SetDefaultPropertySettings(
                    PROPID_TrueValueIsAllowed,
                    new SimplePropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "True Value Is Allowed?",
                        Description = "Set this to Yes in order to allow users to select True (i.e. \"Yes\") for this field.",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                    }
                );

                PropertySettings.SetDefaultPropertySettings(
                    PROPID_TrueValueLabel,
                    new SimplePropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "True Value Label",
                        Description = "The label to be displayed for true values. If you leave this blank then true values will display as \"Yes\" by default",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                    }
                );

                PropertySettings.SetDefaultPropertySettings(
                    PROPID_TrueValueDescription,
                    new SimplePropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "True Value Description",
                        Description = "An optional description to be displayed with true values. By default this is empty.",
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
                //var allowedRangesPropertySettings = environment.Properties[PROPID_AllowedRanges].Settings as CollectionPropertySettings;

                // STEP 2: Create new objects
                    // Look at having PropertyValuePolicy linked in from the one 
                    // generated from *this* value settings object
                    ValueSettings.SetDefaultValueSettings(
                        PROPID_DefaultValue,
                        new BooleanValueSettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            NullValueIsAllowed = true,
                            FalseValueIsAllowed = true,
                            TrueValueIsAllowed = true,

                            DefaultValue = false,
                        }
                    );


                ValueSettings.SetDefaultValueSettings(
                    PROPID_NullValueIsAllowed,
                    new BooleanValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        NullValueIsAllowed = false,
                        TrueValueIsAllowed = true,
                        TrueValueDescription = "The field may contain an empty value",
                        FalseValueIsAllowed = true,
                        FalseValueDescription = "The field must not be empty",
                        DefaultValue = false,
                    }
                );


                ValueSettings.SetDefaultValueSettings(
                    PROPID_TrueValueIsAllowed,
                    new BooleanValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        NullValueIsAllowed = false,
                        TrueValueIsAllowed = true,
                        TrueValueDescription = "The field may be set to \"true\"",
                        FalseValueIsAllowed = true,
                        FalseValueDescription = "A value of \"true\" will not be allowed",
                        DefaultValue = true,
                    }
                );

                ValueSettings.SetDefaultValueSettings(
                    PROPID_FalseValueIsAllowed,
                    new BooleanValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        NullValueIsAllowed = false,
                        TrueValueIsAllowed = true,
                        TrueValueDescription = "The field may be set to \"false\"",
                        FalseValueIsAllowed = true,
                        FalseValueDescription = "A value of \"false\" will not be allowed",
                        DefaultValue = true,
                    }
                );


                ValueSettings.SetDefaultValueSettings(
                    PROPID_NullValueLabel,
                    new StringValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        MinimumLength = 0,
                        MaximumLength = 255,
                        AcceptsReturn = false
                    }
                );


                ValueSettings.SetDefaultValueSettings(
                    PROPID_TrueValueLabel,
                    new StringValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        MinimumLength = 0,
                        MaximumLength = 255,
                        AcceptsReturn = false
                    }
                );

                ValueSettings.SetDefaultValueSettings(
                    PROPID_FalseValueLabel,
                    new StringValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        MinimumLength = 0,
                        MaximumLength = 255,
                        AcceptsReturn = false
                    }
                );


                ValueSettings.SetDefaultValueSettings(
                    PROPID_NullValueDescription,
                    new StringValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        MinimumLength = 0,
                        MaximumLength = -1,
                        AcceptsReturn = true
                    }
                );


                ValueSettings.SetDefaultValueSettings(
                    PROPID_TrueValueDescription,
                    new StringValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        MinimumLength = 0,
                        MaximumLength = -1,
                        AcceptsReturn = true
                    }
                );

                ValueSettings.SetDefaultValueSettings(
                    PROPID_FalseValueDescription,
                    new StringValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        MinimumLength = 0,
                        MaximumLength = -1,
                        AcceptsReturn = true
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
