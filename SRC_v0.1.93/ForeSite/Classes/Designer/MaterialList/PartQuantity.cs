using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using ForeSite.CMF.Entities.Inventory;
using ForeSite.CMF.Entities.Inventory.Parts;
using ForeSite.Designer.WindCode;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.DataTypes;
using Resolv.CMF.Schema.ValueTypes;
using Resolv.CMF.Storage;
using Resolv.Extensions.System;

namespace ForeSite.Designer.MaterialList
{
    public class PartQuantity : Entity, ITitledObject
    {
        #region Constants

        internal const string C_PROPNAME_Part = "MaterialList.InventoryPart";
        internal const string C_PROPNAME_Quantity = "MaterialList.Quantity";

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
        public PartQuantity(CMFEnvironment environment, EntityInitArgs args = null)
            : base(environment, environment.Root.Id, PartQuantity.EntityType.CMF_CLASSNAME, args)
        {

        }

        /// <summary>
        /// Constructor available to subclasses for instantiation using default entity class
        /// </summary>
        /// <param name="environment"></param>
        /// <param name="defaultDomainId">Default domain ID for entity and class reference</param>
        /// <param name="defaultClassName">Default class name to use. If a class is specified in the EntityInitArgs it will be used instead</param>
        /// <param name="args"></param>
        protected PartQuantity(CMFEnvironment environment, Guid defaultDomainId, string defaultClassName, EntityInitArgs args = null) 
            : base(environment, defaultDomainId, defaultClassName, args)
        {
        }

        #endregion // Constructors


        #region Properties

        public double Quantity //Convenience wrapper
        {
            get { return GetSimplePropertyValue(C_PROPNAME_Quantity, 0.0); }
            set { SetSimplePropertyValue(C_PROPNAME_Quantity, this.GetRoundedValue(value), PropertySetArgs.SystemSpecifiedValue); }
        }

        public Part Part //Convenience wrapper   
        {
            get { return GetSimplePropertyValue(C_PROPNAME_Part, (Part)null); }
            set { SetSimplePropertyValue(C_PROPNAME_Part, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public virtual string QuantityFormatted
        {
            get { return this.GetQuantityFormatted(this.Part, this.Quantity, "S"); }
        }

        public virtual double? QuantityEffective
        {
            get
            {
                return this.Quantity; // Nothing to do in this class, use raw quantity
            }
        }

        public virtual string QuantityEffectiveFormatted
        {
            get
            {
                return this.QuantityEffective != null 
                    ? this.GetQuantityFormatted(this.Part, this.QuantityEffective.Value, "S") 
                    : "";
            }
        }

        #endregion


        /// <summary>
        /// Gets the part definition associated with this usage. This will 
        /// either be the supplier part (if one has been specified or could 
        /// be determined automatically) - or the master part.
        /// </summary>
        public virtual IPartDefinition PartDefinition
        {
            get
            {
                return this.Part;
            }
        }

        public PricingModel PartDefinitionPricingModel
        {
            get
            {
                if (this.PartDefinition == null)
                    return PricingModel.UNSPECIFIED;

                return this.PartDefinition.PricingModel;
            }
        }

        public double GetRoundedValue(double value)
        {
            var pricingModel = this.PartDefinitionPricingModel;
            if (pricingModel == PricingModel.UNSPECIFIED)
                return value;

            switch (pricingModel)
            {
                case PricingModel.Area:
                case PricingModel.Volume:
                case PricingModel.FluidVolume:
                    return Math.Round(value * 1000.0) / 1000.0;

                case PricingModel.Length:
                case PricingModel.Count:
                    return Math.Round(value);

                default:
                    throw new InvalidOperationException(string.Format("Part in PartUsage is incorrectly configured. Pricing model {0} is not valid", pricingModel));
            }
        }



        #region Implementation of ITitledObject

        public virtual string Title
        {
            get { return this.GetTitle(this.Part); }
            set { throw new ReadOnlyException(); }
        }

        protected virtual string GetPartTitle(IPartDefinition part)
        {
            return NamedCMFObject.GetTitleOrName(part as Entity, "(No Part Selected)");
        }

        protected virtual string GetTitle(IPartDefinition part)
        {
            string partTitle = this.GetPartTitle(part);
            string quantityTitle = GetQuantityFormatted(
                part: part,
                quantity: (this.QuantityEffective != null) ? this.QuantityEffective.Value : 0.0,
                format: "L"
            );

            return String.Concat(partTitle, " x ", quantityTitle);
        }

        public string GetQuantitySuffix(string format)
        {
            return GetQuantitySuffix(this.PartDefinition, format);
        }

        protected static string GetQuantitySuffix(IPartDefinition part, string format)
        {
            bool isShortFormat = String.Equals("S", format, StringComparison.InvariantCulture);
            bool isMediumFormat = String.Equals("M", format, StringComparison.InvariantCulture);

            string unit = "";
            if (part != null)
            {
                if (isShortFormat || isMediumFormat)
                {
                    switch (part.PricingModel)
                    {
                        case PricingModel.Length:
                            unit = "mm";
                            break;

                        case PricingModel.Area:
                            unit = "m2";
                            break;

                        case PricingModel.Volume:
                            unit = "m3";
                            break;

                        case PricingModel.FluidVolume:
                            unit = "L";
                            break;

                        case PricingModel.Count:
                            unit = (isShortFormat) ? "" : "items";
                            break;

                        default:
                            unit = "?";
                            break;
                    }
                }
                else
                {
                    switch (part.PricingModel)
                    {
                        case PricingModel.Length:
                            unit = "millimetres";
                            break;

                        case PricingModel.Area:
                            unit = "square metres";
                            break;

                        case PricingModel.Volume:
                            unit = "cubic metres";
                            break;

                        case PricingModel.FluidVolume:
                            unit = "litres";
                            break;

                        case PricingModel.Count:
                            unit = "items";
                            break;

                        default:
                            unit = "?";
                            break;
                    }
                }
            }

            return unit;
        }


        protected string GetQuantityFormatted(IPartDefinition part, double quantity, string format)
        {
            // STEP 1: Format quantity to appropriate number of decimal places
                string resultQuantity = null;
                if (part != null)
                {
                    switch (part.PricingModel)
                    {
                        case PricingModel.Length:
                            resultQuantity = quantity.ToString("N0", CultureInfo.CurrentUICulture);
                            break;

                        case PricingModel.Area:
                            resultQuantity = quantity.ToString("N1", CultureInfo.CurrentUICulture);
                            break;

                        case PricingModel.Volume:
                            resultQuantity = quantity.ToString("N1", CultureInfo.CurrentUICulture);
                            break;

                        case PricingModel.FluidVolume:
                            resultQuantity = quantity.ToString("N3", CultureInfo.CurrentUICulture);
                            break;

                        case PricingModel.Count:
                            resultQuantity = quantity.ToString("N0", CultureInfo.CurrentUICulture);
                            break;
                    }
                }

                if (String.IsNullOrEmpty(resultQuantity))
                {
                    resultQuantity = quantity.ToString(CultureInfo.CurrentUICulture);
                }


            // STEP 2: Determine quantity suffix 
                string resultUnit = GetQuantitySuffix(part, format);


            // STEP 3: Combine quantity and suffix if possible
                if (!String.IsNullOrEmpty(resultUnit))
                {
                    bool isShortFormat = String.Equals("S", format, StringComparison.InvariantCulture);

                    // RETURN: Decorated quantity (e.g. 2 metres)
                    return String.Concat(
                        resultQuantity,
                        (isShortFormat) ? "" : " ",
                        resultUnit
                    );
                }

            // RETURN: Default quantity
            return resultQuantity;
        }


        public bool TitleIsEditable
        {
            get { return false; }
        }

        public string Description
        {
            get { return ""; }
            set { throw new ReadOnlyException(); }
        }

        public bool DescriptionIsEditable
        {
            get { return false; }
        }

        #endregion



        #region CMF Events


        protected override OperationResult DoValidatePropertyValue(PropertyValue value, ref PropertyValuePolicy policy, ref MessageCollection validationMessages)
        {
            // STEP 1: Call on base validation and ABORT on failure
                var result = base.DoValidatePropertyValue(value, ref policy, ref validationMessages);
                if (!result.IsSuccess())
                {
                    return result;
                }

            // STEP 2: Perform custom validation
                var simplePropertyValue = value as SimplePropertyValue;
                switch (value.Property.Name)
                {
                    case C_PROPNAME_Quantity:
                        if (simplePropertyValue == null)
                        {
                            MessageCollection.Append(
                                ref validationMessages,
                                MessageType.ValidationError,
                                String.Format("{0} Property Expects a SimplePropertyValue", value.Property)
                            );
                            return OperationResult.Failure | OperationResult.SystemError;
                        }
                        double quantity;

                        if (double.TryParse((simplePropertyValue.Value != null) ? simplePropertyValue.Value.ToString() : "0.0", out quantity))
                        {
                            if (quantity.IsEQ(0.0, FloatValueType.Instance.PrecisionDefault))
                            {
                                MessageCollection.Append(
                                    ref validationMessages,
                                    MessageType.ValidationError,
                                    "Quantity cannot be zero",
                                    "You must specify a non-zero quantity for this part. Parts that are sold per length, area or volume may have fractional quantities. Parts sold per-item must have whole number quantities.",
                                    "ERR_COUNT-IS-ZERO"
                                );
                                return OperationResult.Failure | OperationResult.ValidationError;
                            }

                            Message error;
                            if (!IsQuantityValidForPart(this.PartDefinition, quantity, out error))
                            {
                                MessageCollection.Append(
                                    ref validationMessages,
                                    error
                                );
                                return OperationResult.Failure | OperationResult.ValidationError;
                            }
                        }
                        break;

                    case C_PROPNAME_Part:
                        return DoValidatePropertyValue_PartDefinition(value.Property.Name, simplePropertyValue, ref validationMessages);

                }

            // RETURN: SUCCESS (All tests passed)
            return OperationResult.Success;
        }

        protected virtual OperationResult DoValidatePropertyValue_PartDefinition(string propertyName, SimplePropertyValue value, ref MessageCollection validationMessages)
        {
            if (value == null)
            {
                MessageCollection.Append(
                    ref validationMessages,
                    MessageType.ValidationError,
                    String.Format("{0} property Expects a SimplePropertyValue", propertyName)
                );
                return OperationResult.Failure | OperationResult.SystemError;
            }

            var part = value.Value as IPartDefinition;
            Message error;
            if (part != null && !IsQuantityValidForPart(part, this.Quantity, out error))        // Validate raw quantity
            {
                MessageCollection.Append(
                    ref validationMessages,
                    error
                );
                return OperationResult.Failure | OperationResult.ValidationError;
            }

            return OperationResult.Success;
        }

        public static bool IsQuantityValidForPart(IPartDefinition part, double quantity, out Message errorMessage)
        {
            if (part != null && part.PricingModel == PricingModel.Count)
            {
                if (!Math.Truncate(quantity).IsEQ(quantity, FloatValueType.Instance.PrecisionDefault))
                {
                    // By-Count parts must have whole number quantities only
                    errorMessage = new Message(
                                    MessageType.ValidationError,
                                    String.Format("{0} parts must have whole-number quantites", part.PartTitle),
                                    "This part uses a 'per item' pricing model and cannot accept fractional quantities. You must specify a whole-number quantity.",
                                    "ERR_COUNT-PART-NO-FRACTIONAL-QUANTITY"
                                );
                    return false;
                }
            }

            errorMessage = null;
            return true;
        }


        protected override void OnEntityPropertyChanged(EntityPropertyChangedArgs e)
        {
            // STEP 1: Call on inherited functionality
                base.OnEntityPropertyChanged(e);

            // STEP 2: RAISE PropertyChanged events for properties with CLR wrappers
                switch (e.Property.Name)
                {
                    case C_PROPNAME_Part:
                    case C_PROPNAME_Quantity:
                        OnPropertyChanged("Title");
                        break;
                }
        }

        #endregion



        /// <summary>
        /// Returns a part usage of the appropriate type
        /// </summary>
        /// <param name="displayComponent"></param>
        /// <param name="contextComponent"></param>
        /// <returns></returns>
        public virtual PartUsage ToPartUsage(BuildingModel.Component displayComponent, BuildingModel.Component contextComponent, string note)
        {
            // TODO: Instantiate the correct type of part usage

            PartUsage result;

            if (this.PartDefinitionPricingModel == PricingModel.Count)
            {
                result = new GenericPartUsage(this.Environment)
                {
                    InitialState = ObjectInitState.New,
                    ContextComponent = contextComponent,
                    DisplayComponent = displayComponent,
                    Part = this.Part,
                    Multiplier = (int)this.Quantity,        // Use Raw Quantity, not QuantityFiltered
                    Quantity = 1.0,
                    Note = note
                };                
            }
            else
            {
                result = new GenericPartUsage(this.Environment)
                {
                    InitialState = ObjectInitState.New,
                    ContextComponent = contextComponent,
                    DisplayComponent = displayComponent,
                    Part = this.Part,
                    Multiplier = 1,
                    Quantity = this.Quantity,               // Use Raw Quantity, not QuantityFiltered
                    Note = note
                };
            }


            return result;
        }




        #region Entity Type Definition

        public new class EntityType : EntityTypeBase
        {
            #region CMF Constants

            public static readonly Guid CMF_SCHEMAID = new Guid("1257D04E-6551-4206-A272-F6A01AC233F8");

            public static readonly Guid CMF_CLASSID = new Guid("442BA95A-00C0-46C0-93E3-5963B534C545");
            public static readonly string CMF_CLASSNAME = "ForeSite.Designer.MaterialList.PartQuantity";

            public static readonly Guid PROPID_Part = new Guid("E242B244-BE64-4E96-A5AD-C45AD5338F6C");
            public static readonly string PROPNAME_Part = PartQuantity.C_PROPNAME_Part;

            public static readonly Guid PROPID_Quantity = new Guid("A6F6256C-9F4C-4B6A-8848-C84D1611E52B");
            public static readonly string PROPNAME_Quantity = PartQuantity.C_PROPNAME_Quantity;


            #endregion // CMF Constants


            public EntityType(CMFSystem system)
                : base(system)
            {
            }

            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                return new PartQuantity(environment, args);
            }

            protected override string DoGetDefaultClassName()
            {
                return CMF_CLASSNAME;
            }

            #region Storage Initialisation

            protected override OperationResult DoInitializeStorageProperties(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                new Property(environment)
                {
                    Id = PROPID_Part,
                    Domain = environment.Root,
                    Name = PROPNAME_Part,
                    InitialState = ObjectInitState.New,

                    Type = SimplePropertyType.Instance,
                    ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.EntityLink,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();

                new Property(environment)
                {
                    Id = PROPID_Quantity,
                    Domain = environment.Root,
                    Name = PROPNAME_Quantity,
                    InitialState = ObjectInitState.New,

                    Type = SimplePropertyType.Instance,
                    ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.Float,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();

                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageSchemata(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                    var partProperty = environment.Properties[PROPID_Part];
                    var quantityProperty = environment.Properties[PROPID_Quantity];

                // STEP 2: Create new objects
                    new Schema(environment)
                    {
                        Id = CMF_SCHEMAID,
                        Domain = environment.Root,
                        Name = CMF_CLASSNAME,
                        InitialState = ObjectInitState.New,

                        Title = "Material List Part Entry",
                        Description = "Specifies a part and quantity for inclusion in a material list",

                        PropertiesList = new[] 
                        {
                            partProperty,
                            quantityProperty
                        }
                    }.Save();


                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageClasses(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                    var schema = environment.Schemata[CMF_SCHEMAID];

                // STEP 2: Create new objects
                    new Class(environment)
                    {
                        Id = CMF_CLASSID,
                        Domain = environment.Root,
                        Name = CMF_CLASSNAME,
                        InitialState = ObjectInitState.New,

                        BaseId = Entity.EntityType.CMF_CLASSID,

                        Title = schema.Title,
                        Description = schema.Description,

                        EntityTypeClass = typeof(PartQuantity.EntityType),

                        SchemataList = new[]
                        {
                            schema,
                        }
                    }.Save(new CMFObjectSaveArgs { Depth = ObjectTreeDepth.AllReferenced });


                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStoragePropertySettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                    var partProperty = environment.Properties[PROPID_Part];
                    var quantityProperty = environment.Properties[PROPID_Quantity];

                // STEP 2: Create new objects
                    partProperty.Settings = new SimplePropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Part",
                        Description = "Specifies the part that will be included in the Material List",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                        //DefaultValue = null,
                    };
                    partProperty.Save();

                    quantityProperty.Settings = new SimplePropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Quantity",
                        Description = "Quantity of the part to include. What this number represents depends on the pricing model of the part (e.g. the quantity may be in linear metres, square metres, a count of parts, litres etc).",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                        //DefaultValue = null,
                    };
                    quantityProperty.Save();


                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageValueSettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                // STEP 2: Create new objects
                    ValueSettings.SetDefaultValueSettings(
                        PROPID_Part,
                        new EntityValueSettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            IsOptional = false,
                            AllowedClassName = Part.EntityType.CMF_CLASSNAME
                        }
                    );

                    ValueSettings.SetDefaultValueSettings(
                        PROPID_Quantity,
                        new NumericValueSettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            AllowedRange = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.NONE, 0.0) 
                        }
                    );

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            #endregion // Storage Initialisation

        }

        #endregion // Entity Type Implementation

    }
}
