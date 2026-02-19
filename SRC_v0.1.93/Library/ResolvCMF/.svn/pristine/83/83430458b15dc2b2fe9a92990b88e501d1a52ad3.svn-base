using System;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema.DataTypes;
using Resolv.CMF.Schema.ValueTypes;
using Resolv.CMF.Storage;
using Resolv.Extensions.System;

namespace Resolv.CMF.Schema
{
    public class StringValueSettings : ValueSettings
    {
        protected const string PROPNAME_DefaultValue = "StringValueSettings.DefaultValue";

        protected const string PROPNAME_ValuePattern = "StringValueSettings.ValuePattern";
        protected const string PROPNAME_AcceptsReturn = "StringValueSettings.AcceptsReturn";
        protected const string PROPNAME_MinimumLength = "StringValueSettings.MinimumLength";
        protected const string PROPNAME_MaximumLength = "StringValueSettings.MaximumLength";


        protected const string PROPNAME_TrimLeadingWhitespace = "StringValueSettings.TrimLeadingWhitespace";
        protected const string PROPNAME_TrimTrailingWhitespace = "StringValueSettings.TrimTrailingWhitespace";





        #region Field Declarations


        private string _defaultValue;
        private EntityPropertyValueStatus _defaultValueStatus;

        private string _valuePattern;
        private EntityPropertyValueStatus _valuePatternStatus;

        private bool _acceptsReturn;
        private EntityPropertyValueStatus _acceptsReturnStatus;

        private int _minimumLength;
        private EntityPropertyValueStatus _minimumLengthStatus;

        private int _maximumLength;
        private EntityPropertyValueStatus _maximumLengthStatus;


        private bool _trimLeadingWhitespace;
        private EntityPropertyValueStatus _trimLeadingWhitespaceStatus;

        private bool _trimTrailingWhitespace;
        private EntityPropertyValueStatus _trimTrailingWhitespaceStatus;





        #endregion // Field Declarations


        #region Constructors


        /// <summary>
        /// Initialises a new StringValueSettings instance using the StringValues CMF class, or 
        /// a derived CMF class definition
        /// </summary>
        /// <param name="environment"></param>
        /// <param name="args"></param>
        public StringValueSettings(CMFEnvironment environment, EntityInitArgs args = null)
            : base(environment, environment.Root.Id, EntityType.CMF_CLASSNAME, args)
        {
        }

        #endregion // Constructors




        #region Public Properties


        #endregion // Public Properties


        #region ValueSettings Implementation

        protected override ValuePolicy DoNewValuePolicy(Property targetProperty, string targetFieldKey, EntitySelection targetEntities)
        {
            return new StringValuePolicy(targetProperty, targetFieldKey, targetEntities);
        }


        protected override void DoFillValuePolicy(ValuePolicy policy, Property property)
        {
            // STEP 1: Call on base functionality
                base.DoFillValuePolicy(policy, property);

            // STEP 2: Get reference to concrete policy class
                var policyNative = Converters.CastTo<StringValuePolicy>(policy);       // Result is guaranteed non-null

            // STEP 3: Fill properties specific to this implementation of ValuePolicy
                policyNative.ValuePattern = this.ValuePattern;
                policyNative.MinimumLength = this.MinimumLength;
                policyNative.MaximumLength = this.MaximumLength;
                policyNative.AcceptsReturn = this.AcceptsReturn;

                policyNative.TrimLeadingWhitespace = this.TrimLeadingWhitespace;
                policyNative.TrimTrailingWhitespace = this.TrimTrailingWhitespace;
        }

        #endregion // ValueSettings Implementation


        
        #region CMF Properties

        public override object DefaultValue
        {
            get { return this.DefaultValueNative; }
            set { SetSimplePropertyValue(PROPNAME_DefaultValue, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public string DefaultValueNative
        {
            get { return GetValue(PROPNAME_DefaultValue, this._defaultValueStatus, ref this._defaultValue); }
            set { SetSimplePropertyValue(PROPNAME_DefaultValue, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        /// <summary>
        /// Regular Expression that determines valid value
        /// </summary>
        public string ValuePattern
        {
            get { return GetValue(PROPNAME_ValuePattern, this._valuePatternStatus, ref this._valuePattern); }
            set { SetSimplePropertyValue(PROPNAME_ValuePattern, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public int MinimumLength
        {
            get { return GetValue(PROPNAME_MinimumLength, this._minimumLengthStatus, ref this._minimumLength); }
            set { SetSimplePropertyValue(PROPNAME_MinimumLength, value, PropertySetArgs.SystemSpecifiedValue); }
        }



        /// <summary>
        /// Value can be -1 for unlimited length
        /// </summary>
        public int MaximumLength
        {
            get { return GetValue(PROPNAME_MaximumLength, this._minimumLengthStatus, ref this._minimumLength); }
            set { SetSimplePropertyValue(PROPNAME_MaximumLength, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        

        /// <summary>
        /// TRUE if the value will allow carriage returns (and default to using multi-line text entry fields)
        /// </summary>
        public bool AcceptsReturn
        {
            get { return GetValue(PROPNAME_AcceptsReturn, this._acceptsReturnStatus, ref this._acceptsReturn); }
            set { SetSimplePropertyValue(PROPNAME_AcceptsReturn, value, PropertySetArgs.SystemSpecifiedValue); }
        }


        public bool TrimLeadingWhitespace
        {
            get { return GetValue(PROPNAME_TrimLeadingWhitespace, this._trimLeadingWhitespaceStatus, ref this._trimLeadingWhitespace); }
            set { SetSimplePropertyValue(PROPNAME_TrimLeadingWhitespace, value, PropertySetArgs.SystemSpecifiedValue); }
        }


        public bool TrimTrailingWhitespace
        {
            get { return GetValue(PROPNAME_TrimTrailingWhitespace, this._trimTrailingWhitespaceStatus, ref this._trimTrailingWhitespace); }
            set { SetSimplePropertyValue(PROPNAME_TrimTrailingWhitespace, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        #endregion // CMF Properties



        #region CMF Methods
        // --------------------------------------------------------------------------------

        //protected override OperationResult DoInitializeNew(CMFObjectInitArgs args)
        //{
        //    // STEP 1: Delegate to base functionality
        //        var result = base.DoInitializeNew(args);
        //        if (!result.IsSuccess())
        //            return result;

        //    // STEP 2: Initialise Property Values
        //        result = result.CombineLinked(this.InitializePropertyValuesToDefault((EntityInitArgs)args));

        //    // RETURN: SUCCESS, or Failure if last step failed
        //    return result;
        //}


        protected override PropertyValue DoGetCustomPropertyValue(Property property)
        {
            switch (property.Name)
            {
                case PROPNAME_DefaultValue:
                    return new SimplePropertyValue(this, property, this._defaultValue);

                case PROPNAME_MinimumLength:
                    return new SimplePropertyValue(this, property, this._minimumLength);

                case PROPNAME_MaximumLength:
                    return new SimplePropertyValue(this, property, this._maximumLength);

                case PROPNAME_AcceptsReturn:
                    return new SimplePropertyValue(this, property, this._acceptsReturn);

                case PROPNAME_ValuePattern:
                    return new SimplePropertyValue(this, property, this._valuePattern);

                case PROPNAME_TrimLeadingWhitespace:
                    return new SimplePropertyValue(this, property, this._trimLeadingWhitespace);

                case PROPNAME_TrimTrailingWhitespace:
                    return new SimplePropertyValue(this, property, this._trimTrailingWhitespace);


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

                case PROPNAME_MinimumLength:
                    return SetSimpleValue(ref this._minimumLength, property, propertyValue, previousPropertyValue, 0);

                case PROPNAME_MaximumLength:
                    return SetSimpleValue(ref this._maximumLength, property, propertyValue, previousPropertyValue, 0);

                case PROPNAME_AcceptsReturn:
                    return SetSimpleValue(ref this._acceptsReturn, property, propertyValue, previousPropertyValue, false);

                case PROPNAME_ValuePattern:
                    return SetSimpleValue(ref this._valuePattern, property, propertyValue, previousPropertyValue, "");

                case PROPNAME_TrimLeadingWhitespace:
                    return SetSimpleValue(ref this._trimLeadingWhitespace, property, propertyValue, previousPropertyValue, false);

                case PROPNAME_TrimTrailingWhitespace:
                    return SetSimpleValue(ref this._trimTrailingWhitespace, property, propertyValue, previousPropertyValue, false);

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

                case PROPNAME_MinimumLength:
                    return this._minimumLengthStatus;

                case PROPNAME_MaximumLength:
                    return this._maximumLengthStatus;

                case PROPNAME_AcceptsReturn:
                    return this._acceptsReturnStatus;

                case PROPNAME_ValuePattern:
                    return this._valuePatternStatus;

                case PROPNAME_TrimLeadingWhitespace:
                    return this._trimLeadingWhitespaceStatus;

                case PROPNAME_TrimTrailingWhitespace:
                    return this._trimTrailingWhitespaceStatus;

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

                case PROPNAME_MinimumLength:
                    this._minimumLengthStatus = status;
                    return true;

                case PROPNAME_MaximumLength:
                    this._maximumLengthStatus = status;
                    return true;

                case PROPNAME_AcceptsReturn:
                    this._acceptsReturnStatus = status;
                    return true;

                case PROPNAME_ValuePattern:
                    this._valuePatternStatus = status;
                    return true;

                case PROPNAME_TrimLeadingWhitespace:
                    this._trimLeadingWhitespaceStatus = status;
                    return true;

                case PROPNAME_TrimTrailingWhitespace:
                    this._trimTrailingWhitespaceStatus = status;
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

            public static readonly Guid CMF_SCHEMAID = new Guid("8192C341-0459-4C66-8DD9-51F3F6B8B5B1");

            public static readonly Guid CMF_CLASSID = new Guid("DAD060E4-DD49-4DBC-BEE5-86F80116C5C4");
            public static readonly string CMF_CLASSNAME = "StringValueSettings";

            public static readonly string PROPNAME_DefaultValue = StringValueSettings.PROPNAME_DefaultValue;
            public static readonly Guid PROPID_DefaultValue = new Guid("99315297-3C86-4AD0-84F0-CB49C82EFC38");

            public static readonly string PROPNAME_ValuePattern = StringValueSettings.PROPNAME_ValuePattern;
            public static readonly Guid PROPID_ValuePattern = new Guid("1778A15A-9D48-41AB-BC76-39E5B1695C7A");

            public static readonly string PROPNAME_AcceptsReturn = StringValueSettings.PROPNAME_AcceptsReturn;
            public static readonly Guid PROPID_AcceptsReturn = new Guid("C228A90E-AD1C-42BD-8208-E6744CD2F80F");

            public static readonly string PROPNAME_MinimumLength = StringValueSettings.PROPNAME_MinimumLength;
            public static readonly Guid PROPID_MinimumLength = new Guid("85FD62C8-787B-4DC8-95C9-7DF7ACE801D1");

            public static readonly string PROPNAME_MaximumLength = StringValueSettings.PROPNAME_MaximumLength;
            public static readonly Guid PROPID_MaximumLength = new Guid("53B697D5-9D23-4C28-950F-1D14DC739DF2");


            public static readonly string PROPNAME_TrimLeadingWhitespace = StringValueSettings.PROPNAME_TrimLeadingWhitespace;
            public static readonly Guid PROPID_TrimLeadingWhitespace = new Guid("C5787223-EA62-406E-A155-FD41615D28F4");

            public static readonly string PROPNAME_TrimTrailingWhitespace = StringValueSettings.PROPNAME_TrimTrailingWhitespace;
            public static readonly Guid PROPID_TrimTrailingWhitespace = new Guid("C9093B80-9504-4DA0-97AD-72F80B51AE6F");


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
                return new StringValueSettings(environment, args);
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
                        ValueType = RSCMFV1.ValueTypes.String,
                        StorageType = PropertyStorageType.CustomStorage,
                    }.Save();

                    new Property(environment)
                    {
                        Id = PROPID_ValuePattern,
                        Domain = environment.Root,
                        Name = PROPNAME_ValuePattern,
                        InitialState = ObjectInitState.New,

                        Type = RSCMFV1.PropertyTypes.Simple,
                        ValueType = RSCMFV1.ValueTypes.String,
                        StorageType = PropertyStorageType.CustomStorage,
                    }.Save();

                    new Property(environment)
                    {
                        Id = PROPID_AcceptsReturn,
                        Domain = environment.Root,
                        Name = PROPNAME_AcceptsReturn,
                        InitialState = ObjectInitState.New,

                        Type = RSCMFV1.PropertyTypes.Simple,
                        ValueType = RSCMFV1.ValueTypes.Boolean,
                        StorageType = PropertyStorageType.CustomStorage,
                    }.Save();

                    new Property(environment)
                    {
                        Id = PROPID_MinimumLength,
                        Domain = environment.Root,
                        Name = PROPNAME_MinimumLength,
                        InitialState = ObjectInitState.New,

                        Type = RSCMFV1.PropertyTypes.Simple,
                        ValueType = RSCMFV1.ValueTypes.Integer,
                        StorageType = PropertyStorageType.CustomStorage,
                    }.Save();

                    new Property(environment)
                    {
                        Id = PROPID_MaximumLength,
                        Domain = environment.Root,
                        Name = PROPNAME_MaximumLength,
                        InitialState = ObjectInitState.New,

                        Type = RSCMFV1.PropertyTypes.Simple,
                        ValueType = RSCMFV1.ValueTypes.Integer,
                        StorageType = PropertyStorageType.CustomStorage,
                    }.Save();

                    new Property(environment)
                    {
                        Id = PROPID_TrimLeadingWhitespace,
                        Domain = environment.Root,
                        Name = PROPNAME_TrimLeadingWhitespace,
                        InitialState = ObjectInitState.New,

                        Type = RSCMFV1.PropertyTypes.Simple,
                        ValueType = RSCMFV1.ValueTypes.Boolean,
                        StorageType = PropertyStorageType.CustomStorage,
                    }.Save();

                    new Property(environment)
                    {
                        Id = PROPID_TrimTrailingWhitespace,
                        Domain = environment.Root,
                        Name = PROPNAME_TrimTrailingWhitespace,
                        InitialState = ObjectInitState.New,

                        Type = RSCMFV1.PropertyTypes.Simple,
                        ValueType = RSCMFV1.ValueTypes.Boolean,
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

                        Title = "String Value Settings",
                        Description = "Settings to define behaviour of string values used in CMF properties",

                        PropertiesList = new[] 
                        {
                            environment.Properties[PROPID_DefaultValue],

                            environment.Properties[PROPID_ValuePattern],
                            environment.Properties[PROPID_AcceptsReturn],
                            environment.Properties[PROPID_MinimumLength],
                            environment.Properties[PROPID_MaximumLength],

                            environment.Properties[PROPID_TrimLeadingWhitespace],
                            environment.Properties[PROPID_TrimTrailingWhitespace],
                        }
                    }.Save();

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageClasses(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                    var entityValueSettingsSchema = environment.Schemata[CMF_SCHEMAID];

                // STEP 2: Create new objects
                    new Class(environment)
                    {
                        Id = CMF_CLASSID,
                        Domain = environment.Root,
                        Name = CMF_CLASSNAME,
                        InitialState = ObjectInitState.New,

                        BaseId = ValueSettings.EntityType.CMF_CLASSID,
                        Title = "String Value Settings",
                        Description = "Provides configurable settings for string values",
                        EntityTypeClass = typeof(EntityType),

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
                        PROPID_ValuePattern,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Validation Pattern",
                            Description = "A regular expression that must be matched in order for the value to be considered valid.",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                            DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                        }
                    );

                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_AcceptsReturn,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Accepts Return?",
                            Description = "To create a multi-line text field that accepts carriage returns, set this property to TRUE.",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                            DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                        }
                    );

                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_MinimumLength,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Minimum Length",
                            Description = "The minimum number of characters that a valid value must contain. The default is zero.",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                            DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                        }
                    );

                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_MaximumLength,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Maximum Length",
                            Description = "The maximum number of characters that a valid value may contain. To specify no-limit enter -1. A value of 0 will reject all non-empty values.",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                            DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                        }
                    );


                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_TrimLeadingWhitespace,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Trim Leading White Space?",
                            Description = "Set this to \"Yes\" to automatically remove any spaces, tabs and other \"white-space\" from in front of the value",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                            DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                        }
                    );

                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_TrimTrailingWhitespace,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Trim Trailing White Space?",
                            Description = "Set this to \"Yes\" to automatically remove any spaces, tabs and other \"white-space\" from after the value",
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
                    ValueSettings.SetDefaultValueSettings(
                        PROPID_ValuePattern,
                        new StringValueSettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            AcceptsReturn = false,
                            MinimumLength = 0,
                            MaximumLength = 0
                        }
                    );

                    ValueSettings.SetDefaultValueSettings(
                        PROPID_AcceptsReturn,
                        new BooleanValueSettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            NullValueIsAllowed = false,
                            TrueValueIsAllowed = true,
                            FalseValueIsAllowed = true,
                        }
                    );


                    ValueSettings.SetDefaultValueSettings(
                        PROPID_MinimumLength,
                        new NumericValueSettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            AllowedRange =
                                new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.NONE, 0.0, FloatValueType.Instance.PrecisionDefault)
                        }
                    );

                    ValueSettings.SetDefaultValueSettings(
                        PROPID_MaximumLength,
                        new NumericValueSettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            AllowedRange = new NumericRange(ComparisonOperator.GTE, -1.0, ComparisonOperator.NONE, 0.0, FloatValueType.Instance.PrecisionDefault)
                        }
                    );

                    ValueSettings.SetDefaultValueSettings(
                        PROPID_TrimLeadingWhitespace,
                        new BooleanValueSettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            NullValueIsAllowed = false,
                            TrueValueIsAllowed = true,
                            FalseValueIsAllowed = true,
                            DefaultValue = true     // testing
                        }
                    );

                    ValueSettings.SetDefaultValueSettings(
                        PROPID_TrimTrailingWhitespace,
                        new BooleanValueSettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            NullValueIsAllowed = false,
                            TrueValueIsAllowed = true,
                            FalseValueIsAllowed = true,
                            DefaultValue = true     // testing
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
