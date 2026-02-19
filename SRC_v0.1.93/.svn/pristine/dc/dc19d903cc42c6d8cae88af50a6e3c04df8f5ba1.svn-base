using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Text;
using ForeSite.CMF.Entities.Inventory.SupplierParts;
using ForeSite.Designer.MaterialList;
using ForeSite.Designer.WindCode;
using ForeSite.Designer.BuildingModel;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.DataTypes;
using Resolv.CMF.Schema.RSCMFV1;
using Resolv.CMF.Storage;
using Resolv.Extensions.System;
using Component = ForeSite.Designer.BuildingModel.Component;

namespace ForeSite.CMF.Entities.Inventory.Parts
{

    #region Supporting Types

    public enum PricingModel : int
    {
        UNSPECIFIED = 0,
        Length = 1,
        Area = 2,
        Volume = 3,
        FluidVolume = 4,
        Count = 5
    }

    public enum SupplierPartRelationship : int
    {
        UNSPECIFIED = 0,
        OneToOne = 1,
        OneToMany = 2
    }

    #endregion



    public abstract class Part : Entity, IPartDefinition
    {
        public static readonly string CategoryDefault = "Other";

        public static string GetCategoryName(IPartDefinition part)
        {
            if (part == null)
                return CategoryDefault;

            Part partNative = part as Part 
                ?? SupplierPart.GetPart(part as SupplierPart);

            return GetCategoryName(partNative);
        }

        public static string GetCategoryName(Part part)
        {
            string result = null;

            if (part != null)
            {
                result = part.CategoryName;
            }

            if (String.IsNullOrEmpty(result))
            {
                result = CategoryDefault;
            }

            return result;
        }


        /// <summary>
        /// Set UnitPriceQuantity and UnitIncrement to appropriate defaults, if they have not already been 
        /// assigned, based on the pricing model used by the part. 
        /// 
        /// This is to provide backward 
        /// compatibility with old part initialisation code (in SupplierPartsCatalog), and will ensure 
        /// that pricing that is intended to be per-metre is now per 1000mm.
        /// </summary>
        /// <param name="part"></param>
        /// <returns></returns>
        public static bool SetUnitDefaults(IPart part)
        {
            // STEP 1: ABORT if we cannot continue
                if (part == null || part.PricingModel == PricingModel.UNSPECIFIED)
                {
                    return false;
                }
                
            // STEP 2: Get existing unit values
                UnitOptions? unitOptions = part.UnitOptions;
                double? unitPriceQuantity = part.UnitPriceQuantity;
                double? unitIncrement = part.UnitIncrement;
                double? minimumQuantity = part.MinimumQuantity;

            // STEP 3: Get recommended unit values. GetUnitDefaults will return TRUE if 
            //         recommended values are different to current values
                if (GetUnitDefaults(part.PricingModel, ref unitOptions, ref unitIncrement, ref unitPriceQuantity, ref minimumQuantity))
                {
                    part.UnitOptions = unitOptions;
                    part.UnitIncrement = unitIncrement;
                    part.UnitPriceQuantity = unitPriceQuantity;
                    part.MinimumQuantity = minimumQuantity;

                    // RETURN: Modifications made
                    return true;
                }

            // RETURN: No modifications made
            return false;

        }


        /// <summary>
        /// Get default values for UnitPriceQuantity and UnitIncrement to, if they have not already been 
        /// assigned, based a specified pricing model. 
        /// 
        /// This is to provide backward 
        /// compatibility with old part initialisation code (in SupplierPartsCatalog), and will ensure 
        /// that pricing that is intended to be per-metre is now per 1000mm.
        /// </summary>
        /// <param name="pricingModel"></param>
        /// <param name="unitIncrement"></param>
        /// <param name="unitPriceQuantity"></param>
        /// <returns></returns>
        public static bool GetUnitDefaults(PricingModel pricingModel, ref UnitOptions? unitOptions, ref double? unitIncrement, ref double? unitPriceQuantity, ref double? minimumQuantity)
        {
            bool isModified = false;

            switch (pricingModel)
            {
                case PricingModel.Area:
                case PricingModel.FluidVolume:
                case PricingModel.Volume:
                    if (unitIncrement == null)
                    {
                        unitIncrement = 0.5;            // .5 M2, .5 M3, or 500mL
                        isModified = true;
                    }
                    if (unitPriceQuantity == null)
                    {
                        unitPriceQuantity = 1.0;       // Cubic Metres, Square Metres, or Litres
                        isModified = true;
                    }
                    if (unitOptions == null || unitOptions.Value == UnitOptions.UNSPECIFIED)
                    {
                        unitOptions = UnitOptions.CustomQuantityAndPerOrderMinimum;
                        isModified = true;
                    }
                    break;

                case PricingModel.Count:
                    if (unitIncrement == null)
                    {
                        unitIncrement = 1.0;
                        isModified = true;
                    }
                    if (unitPriceQuantity == null)
                    {
                        unitPriceQuantity = 1.0;
                        isModified = true;
                    }
                    if (unitOptions == null || unitOptions.Value == UnitOptions.UNSPECIFIED)
                    {
                        unitOptions = UnitOptions.FixedQuantityAndPerOrderMinimum;
                        isModified = true;
                    }
                    break;

                case PricingModel.Length:
                    if (unitIncrement == null)
                    {
                        unitIncrement = 1.0;
                        isModified = true;
                    }
                    if (unitPriceQuantity == null)
                    {
                        // Per metre pricing
                        unitPriceQuantity = 1000.0;
                        isModified = true;
                    }
                    if (unitOptions == null || unitOptions.Value == UnitOptions.UNSPECIFIED)
                    {
                        unitOptions = UnitOptions.CustomQuantityAndPerItemMinimum;
                        isModified = true;
                    }
                    break;
            }

            // RETURN: TRUE if any of the properties require modification
            return isModified;
        }





        #region Constants

        internal const string PROPNAME_PricingModel = "Part.PricingModel";
        internal const string PROPNAME_PartNumber = "Part.PartNumber";
        internal const string PROPNAME_PartTitle = "Part.PartTitle";
        //private const string PROPNAME_Price = "Part.Price";
        //internal const string PROPNAME_SupplierPartsRelationship = "Part.SupplierPartsRelationship";

        #endregion

        #region Field Declarations

        private EntityPropertyValueStatus _partTitleStatus;
        private string _partTitle;

        private EntityPropertyValueStatus _partNumberStatus;
        private string _partNumber;

        private EntityPropertyValueStatus _pricingModelStatus;
        private PricingModel _pricingModel;

        private EntityPropertyValueStatus _descriptionStatus;
        private string _description;

        #endregion // Field Declarations


        #region Constructors

        ///// <summary>
        ///// Instantiate a new instance of this Entity type, using the default Entity class (if no other class 
        ///// is specified within the args argument)
        ///// </summary>
        ///// <param name="environment">
        ///// Reference to the environment that will contain the entity instance
        ///// </param>
        ///// <param name="args">
        ///// Optional entity initialisation args. This can be used to initialise an 
        ///// existing object from storage, or specify whether a new object should be virtual. The 
        ///// CMF class associated with the entity can also be overriden using the .Class property.
        ///// </param>
        //public Part(CMFEnvironment environment, EntityInitArgs args = null)
        //    : base(environment, environment.Root.Id, Part.EntityType.CMF_CLASSNAME, args)
        //{

        //}

        /// <summary>
        /// Constructor available to subclasses for instantiation using default entity class
        /// </summary>
        /// <param name="environment"></param>
        /// <param name="defaultDomainId">Default domain ID for entity and class reference</param>
        /// <param name="defaultClassName">Default class name to use. If a class is specified in the EntityInitArgs it will be used instead</param>
        /// <param name="args"></param>
        protected Part(CMFEnvironment environment, Guid defaultDomainId, string defaultClassName, EntityInitArgs args = null) 
            : base(environment, defaultDomainId, defaultClassName, args)
        {
        }

        #endregion // Constructors


        #region Properties

        public virtual string CategoryName
        {
            get { return "Parts"; }
        }

        public string PartNumber
        {
            get { return GetValue(PROPNAME_PartNumber, _partNumberStatus, ref _partNumber); }
            set { SetSimplePropertyValue(PROPNAME_PartNumber, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public string PartTitle
        {
            get { return GetValue(PROPNAME_PartNumber, _partTitleStatus, ref _partTitle); }
            set { SetSimplePropertyValue(PROPNAME_PartTitle, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public PricingModel PricingModel //Convenience wrapper
        {
            get { return GetValue(PROPNAME_PartNumber, _pricingModelStatus, ref _pricingModel); }
            set { SetSimplePropertyValue(PROPNAME_PricingModel, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public virtual bool IsGroupedByQuantity
        {
            get
            {
                switch (this.PricingModel)
                {
                    case PricingModel.Length:
                        return true;

                    //case PricingModel.FluidVolume:
                    //case PricingModel.Area:
                    //case PricingModel.Volume:
                    //case PricingModel.Count:
                    default:
                        return false;
                }
            }
        }



        public SupplierPart ToNewSupplierPart(CMFEnvironment environment = null, Domain domain = null)
        {
            if (environment == null)
            {
                environment = this.Environment;
            }

            if (domain == null)
            {
                domain = this.Domain;
            }

            if (domain.Environment != environment)
            {
                domain = Converters.CastTo<Domain>(environment.GetLocalObjectReference(domain), ensureNonNull:true);
            }

            return this.DoNewSupplierPart(environment, domain);
        }

        public Class GetSupplierPartClass()
        {
            return this.DoGetSupplierPartClass(this.Environment);
        }


        public PartUsage ToPartUsage(int multiplier = 1, double quantity = 1.0, SupplierPart supplierPart = null, Component displayComponent = null, string note = null, ObjectInitState initState = ObjectInitState.New, Component contextComponent = null)
        {
            return this.ToPartUsage<PartUsage>(multiplier, quantity, supplierPart, displayComponent, note, initState, contextComponent);
        }

        public TPartUsage ToPartUsage<TPartUsage>(int multiplier = 1, double quantity = 1.0, SupplierPart supplierPart = null, Component displayComponent = null, string note = null, ObjectInitState initState = ObjectInitState.New, Component contextComponent = null) 
            where TPartUsage : PartUsage
        {
            if ((this.PricingModel == PricingModel.Count) && (quantity != 1.0))
            {
                Message errorMessage;
                if (!PartQuantity.IsQuantityValidForPart(this, quantity, out errorMessage))
                {
                    throw new ArgumentException(errorMessage.ToString(includeType: false, includeCode: false, includeDescription: true));
                }

                multiplier *= ((int)quantity);
                quantity = 1.0;
            }

            TPartUsage result = Converters.CastTo<TPartUsage>(this.DoNewPartUsage(this.Environment), "Invalid part usage type returned when converting master part to part usage. Expecting usage of type {0}, but got {1}");
            result.Initialize(new EntityInitArgs(initState));

            if (contextComponent != null)
            {
                result.Domain = contextComponent.Domain;
                result.ContextComponent = contextComponent;
            }

            if (displayComponent != null)
            {
                if (contextComponent == null)
                {
                    result.Domain = displayComponent.Domain;    
                }
                
                result.DisplayComponent = displayComponent;
            }


            result.Part = this;
            result.SupplierPart = supplierPart;
            result.Quantity = quantity;
            result.Multiplier = multiplier;

            if (note != null)
            {
                result.Note = note;
            }

            return result;
        }

        #endregion


        #region Implementation of ITitledObject

        public string Title
        {
            get
            {
                string partTitle = this.PartTitle;
                if (!String.IsNullOrEmpty(partTitle))
                    return partTitle;

                string partNumber = this.PartNumber;
                if (!String.IsNullOrEmpty(partNumber))
                    return partNumber;

                return "(Untitled Part)";

                //string partNumber = this.PartNumber;
                //string partTitle = this.PartTitle;
                //string divider = (String.IsNullOrWhiteSpace(partNumber) || String.IsNullOrWhiteSpace(partTitle)) ? "" : ": ";

                //return string.Concat(partNumber, divider, partTitle);
            }
            set { this.PartTitle = value; }
        }

        public bool TitleIsEditable
        {
            get { return true; }
        }

        public string Description
        {
            get { return GetValue(TitledEntity.EntityType.PROPNAME_Description, _descriptionStatus, ref _description); }
            set { SetSimplePropertyValue(TitledEntity.EntityType.PROPNAME_Description, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public bool DescriptionIsEditable
        {
            get { return true; }
        }

        #endregion


        /// <summary>
        /// Gets the supplier part classes which may override this one. This is used by the 
        /// UI to instantiate the correct type of supplier part/part variations for parts 
        /// of this type.
        /// </summary>
        public abstract IList<Class> SupplierPartClasses
        {
            get;
            //{
                //return new Class[] { this.Environment.Classes[GenericSupplierPart.EntityType.CMF_CLASSID] };
            //}
        }

        /// <summary>
        /// Gets the relationship between this part definition and supplier part implementations.
        /// </summary>
        public abstract SupplierPartRelationship SupplierPartRelationship { get; }



        protected abstract PartUsage DoNewPartUsage(CMFEnvironment environment);


        protected virtual SupplierPart DoNewSupplierPart(CMFEnvironment environment, Domain domain)
        {
            Class newPartClass = this.DoGetSupplierPartClass(environment);
            SupplierPart result = Converters.CastTo<SupplierPart>(newPartClass.NewEntity());

            return result;
        }

        protected abstract Class DoGetSupplierPartClass(CMFEnvironment environment);

        #region CMF Methods

        protected override void OnEntityPropertyChanged(EntityPropertyChangedArgs e)
        {
            // STEP 1: Delegate to base
                base.OnEntityPropertyChanged(e);

            // STEP 2: Handle specific property changes
                // 2a) Properties defined in this assembly
                switch (e.Property.Name)
                {
                    case PROPNAME_PartNumber:
                        OnPropertyChanged("Title");
                        this.Name = PartNumberToName(this.PartNumber);
                        break;

                    case PROPNAME_PartTitle:
                        OnPropertyChanged("Title");
                        break;

                        //case Resolv.CMF.Entities.EntityType.PROPNAME_Name:
                        //    this.PartNumber = NameToPartNumber(this.Name);
                        //    break;
                }

                // 2b) Properties defined in other assemblies
                if (e.Property.Name == TitledEntity.EntityType.PROPNAME_Description)
                {
                    OnPropertyChanged("Description");
                }
        }


        #region Custom Properties

        protected override PropertySetResult DoSetCustomPropertyValue(Property property, PropertyValue propertyValue, PropertyValue previousPropertyValue, PropertySetArgs args, PropertyAssignmentType assignmentType)
        {
            // Properties from this class
            switch (property.Name)
            {
                case PROPNAME_PartNumber:
                    return SetSimpleValue(ref this._partNumber, property, propertyValue, previousPropertyValue, null);

                case PROPNAME_PartTitle:
                    return SetSimpleValue(ref this._partTitle, property, propertyValue, previousPropertyValue, null);

                case PROPNAME_PricingModel:
                    return SetSimpleValue(ref this._pricingModel, property, propertyValue, previousPropertyValue, PricingModel.UNSPECIFIED);
            }

            // Properties declared in other classes
            if (property.Name == TitledEntity.EntityType.PROPNAME_Description)
            {
                return SetSimpleValue(ref this._description, property, propertyValue, previousPropertyValue, null);
            }

            // DEFAULT
            return base.DoSetCustomPropertyValue(property, propertyValue, previousPropertyValue, args, assignmentType);
        }

        protected override PropertyValue DoGetCustomPropertyValue(Property property)
        {
            // Properties from this class
            switch (property.Name)
            {
                case PROPNAME_PartNumber:
                    return new SimplePropertyValue(this, property, this._partNumber);

                case PROPNAME_PartTitle:
                    return new SimplePropertyValue(this, property, this._partTitle);

                case PROPNAME_PricingModel:
                    return new SimplePropertyValue(this, property, this._pricingModel);

            }

            // Properties declared in other classes
            if (property.Name == TitledEntity.EntityType.PROPNAME_Description)
            {
                return new SimplePropertyValue(this, property, this._description);
            }

            // DEFAULT
            return base.DoGetCustomPropertyValue(property);
        }


        protected override EntityPropertyValueStatus DoGetCustomPropertyValueStatus(Property property)
        {
            // Properties from this class
            switch (property.Name)
            {
                case PROPNAME_PartNumber:
                    return _partNumberStatus;

                case PROPNAME_PartTitle:
                    return _partTitleStatus;

                case PROPNAME_PricingModel:
                    return _pricingModelStatus;
            }

            // Properties declared in other classes
            if (property.Name == TitledEntity.EntityType.PROPNAME_Description)
            {
                return _descriptionStatus;
            }

            // DEFAULT
            return base.DoGetCustomPropertyValueStatus(property);
        }

        protected override bool DoSetCustomPropertyValueStatus(Property property, EntityPropertyValueStatus status)
        {
            // Properties from this class
            switch (property.Name)
            {
                case PROPNAME_PartNumber:
                    _partNumberStatus = status;
                    return true;

                case PROPNAME_PartTitle:
                    _partTitleStatus = status;
                    return true;


                case PROPNAME_PricingModel:
                    _pricingModelStatus = status;
                    return true;
            }

            // Properties declared in other classes
            if (property.Name == TitledEntity.EntityType.PROPNAME_Description)
            {
                _descriptionStatus = status;
                return true;
            }

            // DEFAULT
            return base.DoSetCustomPropertyValueStatus(property, status);
        }


        #endregion

        #endregion



        #region Part Number to Name Conversion

        private const string C_NAME_PREFIX = "Part/";

        //private EntityPropertyValueStatus GetPartNumberStatus()
        //{
        //    return this.Detail.HasFlag(ObjectDetailLevel.FlagSummary)
        //        ? EntityPropertyValueStatus.Loaded
        //        : EntityPropertyValueStatus.Unloaded;
        //}

        //private string GetPartNumber()
        //{
        //    return NameToPartNumber(this.Name);
        //}


        public static string PartNumberToName(string partNumber)
        {
            return String.IsNullOrEmpty(partNumber)
                            ? ""
                            : String.Concat(C_NAME_PREFIX, partNumber);
        }

        public static string NameToPartNumber(string name)
        {
            if (String.IsNullOrEmpty(name) || name.Length < C_NAME_PREFIX.Length)
                return "";

            return (name.Substring(C_NAME_PREFIX.Length));
        }

        #endregion // Part Number to Name Conversion



        #region Entity Type Definition

        public new class EntityType : Entity.EntityTypeBase
        {
            #region CMF Constants

            public static readonly Guid CMF_SCHEMAID_Part = new Guid("1B9CA6B0-4F21-46DA-B98A-9E724F798934");
            public static readonly string CMF_SCHEMANAME_Part = "ForeSite.Inventory.Part";

            public static readonly Guid CMF_SCHEMAID_PartDescription = new Guid("D225E45C-93A6-4DF6-B3BA-7698BE1312DA");
            public static readonly string CMF_SCHEMANAME_PartDescription = "ForeSite.Inventory.PartDescription";

            public static readonly Guid CMF_SCHEMAID_PartDefinition = new Guid("5CFC838B-8FCC-47DE-A070-F4927BC81998");
            public static readonly string CMF_SCHEMANAME_PartDefinition = "ForeSite.Inventory.PartDefinition";

            public static readonly Guid CMF_CLASSID = new Guid("24CBFD0F-0AD0-4043-B1F1-F9AD5F8D6E2A");
            public static readonly string CMF_CLASSNAME = "ForeSite.Inventory.Part";

            public static readonly string PROPNAME_PartNumber = Part.PROPNAME_PartNumber;
            public static readonly Guid PROPID_PartNumber = new Guid("21AE95E2-6D39-4EBA-84FD-89F812711B9F");

            public static readonly string PROPNAME_PartTitle = Part.PROPNAME_PartTitle;
            public static readonly Guid PROPID_PartTitle = new Guid("7E28E27D-D11C-4354-B790-7C4BD58FAFEE");

            public static readonly string PROPNAME_PricingModel = Part.PROPNAME_PricingModel;
            public static readonly Guid PROPID_PricingModel = new Guid("1E0E4643-D3D3-4114-81E1-7BF59A53E4B3");

            //public static readonly string PROPNAME_SupplierPartsRelationship = Part.PROPNAME_SupplierPartsRelationship;
            //public static readonly Guid PROPID_SupplierPartsRelationship = new Guid("AF6F0007-0FB4-4C62-83AD-E18C03D770F6");


            #endregion // CMF Constants


            public EntityType(CMFSystem system)
                : base(system)
            {
            }

            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                //return new Part(environment, args);
                throw new InvalidOperationException(String.Format("Cannot create instance of abstract entity class {0}", CMF_CLASSNAME));
            }

            protected override string DoGetDefaultClassName()
            {
                return CMF_CLASSNAME;
            }



            //protected override void DoRegisterVirtualProperties(Class entityClass)
            //{
            //    var environment = entityClass.Environment;

            //    entityClass.RegisterVirtualProperty(
            //        new Property(environment)
            //        {
            //            Id = PROPID_PartNumber,
            //            Domain = environment.Root,
            //            Name = PROPNAME_PartNumber,
            //            InitialState = ObjectInitState.Virtual,

            //            Type = SimplePropertyType.Instance,
            //            ValueType = ValueTypes.String,
            //            StorageType = PropertyStorageType.CustomStorage
            //        }
            //    );


            //}

            //protected override void DoRegisterVirtualPropertiesSettings(Class entityClass)
            //{
            //    var environment = entityClass.Environment;

            //    entityClass.GetProperty(PROPNAME_PartNumber).Settings =
            //        new SimplePropertySettings(environment)
            //        {
            //            InitialState = ObjectInitState.Virtual,
            //            Title = "Part Number",
            //            Description = "Unique alpha-numeric code to identify this part",
            //            IsUserVisible = true,
            //            IsUserEditable = true,
            //            IsReadOnly = false,
            //            IsGroupSettable = false,
            //            DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
            //        };


            //}



            #region Storage Initialisation

            protected override OperationResult DoInitializeStorageProperties(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                new Property(environment)
                {
                    Id = PROPID_PricingModel,
                    Domain = environment.Root,
                    Name = PROPNAME_PricingModel,
                    InitialState = ObjectInitState.New,

                    Type = PropertyTypes.Simple,
                    ValueType = ValueTypes.Enum,
                    StorageType = PropertyStorageType.CustomStorage,
                }.Save();

                new Property(environment)
                {
                    Id = PROPID_PartNumber,
                    Domain = environment.Root,
                    Name = PROPNAME_PartNumber,
                    InitialState = ObjectInitState.New,

                    Type = PropertyTypes.Simple,
                    ValueType = ValueTypes.String,
                    StorageType = PropertyStorageType.CustomStorage,
                }.Save();

                new Property(environment)
                {
                    Id = PROPID_PartTitle,
                    Domain = environment.Root,
                    Name = PROPNAME_PartTitle,
                    InitialState = ObjectInitState.New,

                    Type = PropertyTypes.Simple,
                    ValueType = ValueTypes.String,
                    StorageType = PropertyStorageType.CustomStorage,
                }.Save();


                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageSchemata(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                // STEP 2: Create new objects
                    new Schema(environment)
                    {
                        Id = CMF_SCHEMAID_PartDescription,
                        Domain = environment.Root,
                        Name = CMF_SCHEMANAME_PartDescription,
                        InitialState = ObjectInitState.New,

                        Title = "Part Description",
                        Description = "Basic properties of part description (part number, title, and descriptive note)",

                        PropertiesList = new[] 
                        {
                            environment.Properties[PROPID_PartNumber],
                            environment.Properties[PROPID_PartTitle],
                            environment.Properties[TitledEntity.EntityType.PROPID_Description],
                        }
                    }.Save();


                    new Schema(environment)
                    {
                        Id = CMF_SCHEMAID_PartDefinition,
                        Domain = environment.Root,
                        Name = CMF_SCHEMANAME_PartDefinition,
                        InitialState = ObjectInitState.New,

                        Title = "Part Definition",
                        Description = "Basic properties of part definition",

                        PropertiesList = new[] 
                        {
                            environment.Properties[PROPID_PricingModel],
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

                        BaseId = Entity.EntityType.CMF_CLASSID,

                        Title = "Part",
                        Description = "Defines a part that can be added to a building material list",
                        EntityTypeClass = typeof(Part.EntityType),

                        IsAbstract = true,

                        SchemataList = new[]
                        {
                            environment.Schemata[CMF_SCHEMAID_PartDescription],
                            environment.Schemata[CMF_SCHEMAID_PartDefinition],
                        }
                    }.Save(new CMFObjectSaveArgs { Depth = ObjectTreeDepth.AllReferenced });


                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStoragePropertySettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                var pricingModelProperty = environment.Properties[PROPID_PricingModel];

                // STEP 2: Create new objects
                pricingModelProperty.Settings = new SimplePropertySettings(environment)
                                                    {
                                                        InitialState = ObjectInitState.New,
                                                        Title = "Pricing Model",
                                                        Description = "Defines how pricing is calculated for this part",
                                                        IsUserVisible = true,
                                                        IsUserEditable = true,
                                                        IsReadOnly = false,
                                                        IsGroupSettable = true,
                                                        DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                                                        //DefaultValue = null,
                                                    };
                pricingModelProperty.Save();


                PropertySettings.SetDefaultPropertySettings(
                    PROPID_PartNumber, 
                    new SimplePropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Part Number",
                        Description = "Unique alpha-numeric code to identify this part",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsReadOnly = false,
                        IsGroupSettable = false,
                        DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                    }
                );

                PropertySettings.SetDefaultPropertySettings(
                    PROPID_PartTitle,
                    new SimplePropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Part Title",
                        Description = "A brief, descriptive name for the part",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                        //DefaultValue = null,
                    }
                );

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageValueSettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                    var pricingModelPropertySettings = (SimplePropertySettings)environment.Properties[PROPID_PricingModel].Settings;

                // STEP 2: Create new objects
                pricingModelPropertySettings.ValueSettings = new EnumValueSettings(environment)
                                                                 {
                                                                     InitialState = ObjectInitState.New,
                                                                     ValuesList = new[]
                                                                        {
                                                                            new NamedValue<int>((int)PricingModel.Length, "By Length (linear metres)", ""), 
                                                                            new NamedValue<int>((int)PricingModel.Area, "By Area (square metres)", ""), 
                                                                            new NamedValue<int>((int)PricingModel.Volume, "By Volume (cubic metres)", ""), 
                                                                            new NamedValue<int>((int)PricingModel.FluidVolume, "By Fluid Volume (litres)", ""), 
                                                                            new NamedValue<int>((int)PricingModel.Count, "By Count (per part)", ""), 
                                                                        }
                                                                 };
                pricingModelPropertySettings.Save(new CMFObjectSaveArgs() {Depth = ObjectTreeDepth.AllReferenced});

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            #endregion // Storage Initialisation

        }

        #endregion // Entity Type Definition


    }
}
