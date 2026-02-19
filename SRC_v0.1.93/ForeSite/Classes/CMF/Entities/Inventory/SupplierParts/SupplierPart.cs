using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Text;
using ForeSite.CMF.Entities.Inventory.Attributes;
using ForeSite.Designer.MaterialList;
using ForeSite.Designer.WindCode;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.DataTypes;
using Resolv.CMF.Schema.RSCMFV1;
using Resolv.CMF.Storage;
using ForeSite.CMF.Entities.Inventory.Parts;
using ForeSite.Designer.BuildingModel.Conditions;
using Resolv.CMF.Entities.Conditions;
using Resolv.Extensions.System;

namespace ForeSite.CMF.Entities.Inventory.SupplierParts
{

    #region Supporting Types

    public enum UnitOptions : int
    {
        UNSPECIFIED = 0,

        /// <summary>
        /// Specifies that length, volume and area priced parts can have a custom quantity ordered 
        /// (in increments of the specified amount), and that the minimum quantity is the minimum 
        /// quantity for the entire order
        /// </summary>
        [Description("Custom Quantity / Per-Order Minimum")]
        CustomQuantityAndPerOrderMinimum = 1,

        /// <summary>
        /// Specifies that length, volume and area priced parts can have a custom quantity ordered 
        /// (in increments of the specified amount), and that the minimum quantity is the minimum 
        /// quantity that can be specified for a single item (e.g. 300mm is the shortest length 
        /// of steel that can be cut)
        /// </summary>
        [Description("Custom Quantity / Per-Item Minimum")]
        CustomQuantityAndPerItemMinimum = 2,

        /// <summary>
        /// Individual quantities must be in multiples of the "increment", meaning that the part 
        /// is not a "cut to order" part (e.g. downpipes sold in 2.4m lengths only). Minimum 
        /// quantity is a per-order minimum
        /// </summary>
        [Description("Fixed Quantity / Per-Order Minimum")]
        FixedQuantityAndPerOrderMinimum = 3
    }

    #endregion

    public abstract class SupplierPart : Entity, IPart, ISupplierPartsCatalogEntry
    {
        #region Constants

        internal const string C_PROPNAME_Part = "ForeSite.Part";
        internal const string C_PROPNAME_SupplierCatalog = "ForeSite.SupplierCatalog";

        internal const string C_PROPNAME_SupplierPartNumber = "ForeSite.SupplierPart.SupplierPartNumber";

        internal const string C_PROPNAME_MinimumQuantity = "ForeSite.SupplierPart.MinimumQuantity";

        internal const string C_PROPNAME_UnitOptions = "ForeSite.SupplierPart.UnitOptions";

        internal const string C_PROPNAME_UnitIncrement = "ForeSite.SupplierPart.UnitIncrement";

        internal const string C_PROPNAME_UnitPrice = "ForeSite.SupplierPart.UnitPrice";
        internal const string C_PROPNAME_UnitPriceQuantity = "ForeSite.SupplierPart.UnitPriceQuantity";

        internal const string C_PROPNAME_Variations = "ForeSite.SupplierPart.Variations";

        #endregion


        #region Static Helper Methods


        public static Part GetPart(SupplierPart supplierPart)
        {
            if (supplierPart == null)
                return null;

            return supplierPart.Part;            
        }

        public static SupplierPartsCatalog GetSupplierCatalog(IPart supplierPart)
        {
            if (supplierPart == null)
                return null;

            return supplierPart.SupplierCatalog;
        }

        public static Supplier GetSupplier(IPart supplierPart)
        {
            SupplierPartsCatalog catalog = GetSupplierCatalog(supplierPart);
            if (catalog == null)
                return null;

            return catalog.Supplier;
        }


        public static SupplierPart NewFinishedPart(CMFEnvironment environment, Guid masterPartId, string zincalumePartNumber, double zincalumePrice, string colorbondPartNumber, double colorbondPrice, double? zincalumeUnitPriceQuantity = null, double? colorbondUnitPriceQuantity = null, double? zincalumeUnitIncrement = null, double? colorbondUnitIncrement = null, double? zincalumeMinimumQuantity = null, double? colorbondMinimumQuantity = null, UnitOptions? zincalumeUnitOptions = null, UnitOptions? colorbondUnitOptions = null)
        {
            // STEP 1: Get reference to master part
                Part masterPart = environment.GetEntityAs<Part>(masterPartId);

            // RETURN: Results of  overload of this method
            return NewFinishedPart(masterPart, zincalumePartNumber, zincalumePrice, colorbondPartNumber, colorbondPrice, zincalumeUnitPriceQuantity, colorbondUnitPriceQuantity, zincalumeUnitIncrement, colorbondUnitIncrement, zincalumeMinimumQuantity, colorbondMinimumQuantity, zincalumeUnitOptions, colorbondUnitOptions);
        }

        public static SupplierPart NewFinishedPart(Part masterPart, string zincalumePartNumber, double zincalumePrice, string colorbondPartNumber, double colorbondPrice, double? zincalumeUnitPriceQuantity = null, double? colorbondUnitPriceQuantity = null, double? zincalumeUnitIncrement = null, double? colorbondUnitIncrement = null, double? zincalumeMinimumQuantity = null, double? colorbondMinimumQuantity = null, UnitOptions? zincalumeUnitOptions = null, UnitOptions? colorbondUnitOptions = null)
        {
            // STEP 1: Initialise variables / validate arguments
                if (masterPart == null)
                {
                    throw new ArgumentNullException("masterPart");
                }
                CMFEnvironment environment = masterPart.Environment;

            // STEP 2: Establish values for UnitPriceQuantity and Increment if no explicit values have been provided
                Part.GetUnitDefaults(masterPart.PricingModel, ref zincalumeUnitOptions, ref zincalumeUnitIncrement, ref zincalumeUnitPriceQuantity, ref zincalumeMinimumQuantity);
                Part.GetUnitDefaults(masterPart.PricingModel, ref colorbondUnitOptions, ref colorbondUnitIncrement, ref colorbondUnitPriceQuantity, ref colorbondMinimumQuantity);

            // STEP 3: Initialise new supplier part 
                SupplierPart result = masterPart.ToNewSupplierPart(masterPart.Environment, masterPart.Domain);
                result.InitialState = ObjectInitState.New;

            // STEP 4: Initalise variations based on finish type
                result.VariationsList = new SupplierPartVariation[]
                {
                    new GenericSupplierPartVariation(environment)
                    {
                        InitialState = ObjectInitState.New,
                        PartTitle = String.Concat(masterPart.PartTitle, " (Zincalume)"),
                        PartNumber = zincalumePartNumber,

                        UnitOptions = zincalumeUnitOptions,
                        MinimumQuantity = zincalumeMinimumQuantity,
                        UnitIncrement = zincalumeUnitIncrement,

                        UnitPrice = zincalumePrice,
                        UnitPriceQuantity = zincalumeUnitPriceQuantity,

                        ConditionsList = new Condition[]
                        {
                            new MetalFinishTypeCondition(environment)
                            {
                                InitialState = ObjectInitState.New,
                                Condition = environment.GetEntity(MetalFinishType.ZincAlumeId, ObjectDetailLevel.Summary)
                            }
                        }
                    },
                    new GenericSupplierPartVariation(environment)
                    {
                        InitialState = ObjectInitState.New,
                        PartTitle = String.Concat(masterPart.PartTitle, " (Colorbond)"),
                        PartNumber = colorbondPartNumber,

                        UnitOptions = colorbondUnitOptions,
                        MinimumQuantity = colorbondMinimumQuantity,
                        UnitIncrement = colorbondUnitIncrement,

                        UnitPrice = colorbondPrice,
                        UnitPriceQuantity = colorbondUnitPriceQuantity,

                        ConditionsList = new Condition[]
                        {
                            new MetalFinishTypeCondition(environment)
                            {
                                InitialState = ObjectInitState.New,
                                Condition = environment.GetEntity(MetalFinishType.ColorbondId, ObjectDetailLevel.Summary)
                            }
                        }
                    }
                };

            // RETURN: Reference to new supplier part
            return result;
        }

        #endregion // Static Helper Methods



        #region Field Declarations

        private EntityPropertyValueStatus _partTitleStatus;
        private string _partTitle;

        private EntityPropertyValueStatus _partNumberStatus;
        private string _partNumber;

        private EntityPropertyValueStatus _descriptionStatus;
        private string _description;

        #endregion // Field Declarations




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
        public SupplierPart(CMFEnvironment environment, EntityInitArgs args = null)
            : base(environment, environment.Root.Id, SupplierPart.EntityType.CMF_CLASSNAME, args)
        {

        } 

        /// <summary>
        /// Constructor available to subclasses for instantiation using default entity class
        /// </summary>
        /// <param name="environment"></param>
        /// <param name="defaultDomainId">Default domain ID for entity and class reference</param>
        /// <param name="defaultClassName">Default class name to use. If a class is specified in the EntityInitArgs it will be used instead</param>
        /// <param name="args"></param>
        protected SupplierPart(CMFEnvironment environment, Guid defaultDomainId, string defaultClassName, EntityInitArgs args = null)
            : base(environment, defaultDomainId, defaultClassName, args)
        {
        }

        #endregion // Constructors



        #region ISupplierPartsCatalogEntry Implementation

        /// <summary>
        /// Returns the specified supplier part
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        public SupplierPart this[int index]
        {
            get 
            { 
                if (index != 0)
                    throw new ArgumentOutOfRangeException("index");

                return this;
            }
        }

        public int SupplierPartsCount
        {
            get { return 1; }
        }

        #endregion // ISupplierPartsCatalogEntry Implementation



        #region Properties


        public string PartNumber
        {
            get { return GetValue(Part.PROPNAME_PartNumber, _partNumberStatus, ref _partNumber); }
            set { SetSimplePropertyValue(Part.PROPNAME_PartNumber, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public string PartTitle
        {
            get { return GetValue(Part.PROPNAME_PartNumber, _partTitleStatus, ref _partTitle); }
            set { SetSimplePropertyValue(Part.PROPNAME_PartTitle, value, PropertySetArgs.SystemSpecifiedValue); }
        }


        public SupplierPartsCatalog SupplierCatalog
        {
            get { return GetSimplePropertyValue(EntityType.PROPNAME_SupplierCatalog, (SupplierPartsCatalog)null, loadUnloaded: true, resolveInheritedValues: true); }
            set { SetSimplePropertyValue(EntityType.PROPNAME_SupplierCatalog, value, PropertySetArgs.SystemSpecifiedValue); }
        }



        public Part Part
        {
            get { return GetSimplePropertyValue(EntityType.PROPNAME_Part, (Part)null, loadUnloaded: true, resolveInheritedValues: true); }
            set { SetSimplePropertyValue(EntityType.PROPNAME_Part, value, PropertySetArgs.SystemSpecifiedValue); }
        }


        public UnitOptions? UnitOptions
        {
            get { return GetSimplePropertyValue(SupplierPart.EntityType.PROPNAME_UnitOptions, (UnitOptions?)null, loadUnloaded: true, resolveInheritedValues: true); }
            set { SetSimplePropertyValue(SupplierPart.EntityType.PROPNAME_UnitOptions, value, PropertySetArgs.SystemSpecifiedValue); }
        }


        public double? MinimumQuantity
        {
            get { return GetSimplePropertyValue(SupplierPart.EntityType.PROPNAME_MinimumQuantity, (double?)null, loadUnloaded: true, resolveInheritedValues: true); }
            set { SetSimplePropertyValue(SupplierPart.EntityType.PROPNAME_MinimumQuantity, value, PropertySetArgs.SystemSpecifiedValue); }
        }


        public double? UnitIncrement
        {
            get { return GetSimplePropertyValue(SupplierPart.EntityType.PROPNAME_UnitIncrement, (double?)null, loadUnloaded: true, resolveInheritedValues: true); }
            set { SetSimplePropertyValue(SupplierPart.EntityType.PROPNAME_UnitIncrement, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public double? UnitPrice
        {
            get { return GetSimplePropertyValue(SupplierPart.EntityType.PROPNAME_UnitPrice, (double?)null, loadUnloaded: true, resolveInheritedValues: true); }
            set { SetSimplePropertyValue(SupplierPart.EntityType.PROPNAME_UnitPrice, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public double? UnitPriceQuantity
        {
            get { return GetSimplePropertyValue(SupplierPart.EntityType.PROPNAME_UnitPriceQuantity, (double?)null, loadUnloaded: true, resolveInheritedValues: true); }
            set { SetSimplePropertyValue(SupplierPart.EntityType.PROPNAME_UnitPriceQuantity, value, PropertySetArgs.SystemSpecifiedValue); }
        }




        public OrderedChildEntityPropertyValue Variations
        {
            get { return Converters.CastTo<OrderedChildEntityPropertyValue>(GetPropertyValue(EntityType.PROPNAME_Variations, loadUnloaded: true, resolveInheritedValues: true)); }
            set { SetPropertyValue(EntityType.PROPNAME_Variations, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public SupplierPartVariation[] VariationsList
        {
            get { return this.Variations.ToArray<SupplierPartVariation>(); }
            set { this.Variations.SetValues(value, PropertySetArgs.SystemSpecifiedValue); }
        }







        public PricingModel PricingModel
        {
            get
            {
                var part = this.Part;
                return (part != null) ? part.PricingModel : PricingModel.UNSPECIFIED;
            }
        }

        public virtual bool IsGroupedByQuantity
        {
            get
            {
                var part = this.Part;
                return (part != null) 
                    ? part.IsGroupedByQuantity 
                    : true;                
            }
        }


        #endregion



        #region Derived Properties

        /// <summary>
        /// Returns TRUE if the part is a "customer supplied" part
        /// </summary>
        public bool IsCustomerSupplied
        {
            get
            {
                if (this.SupplierCatalog == null)
                    return false;

                if (this.SupplierCatalog.Supplier == null)
                    return false;

                return this.SupplierCatalog.Supplier.Id == Supplier.CustomerSupplierId;
            }
        }

        #endregion // Derived Properties



        #region Implementation of ITitledObject

        public string Title
        {
            get
            {
                if (this.IsReading)
                    return "{Title Not Yet Loaded}";

                var masterPart = this.Part;
                var localPartNumber = this.PartNumber;

                if ((masterPart != null) && (masterPart.IsReading))
                    return "{Title Dependencies Not Yet Loaded}";
                
                var partTitle = this.PartTitle;
                if (String.IsNullOrWhiteSpace(partTitle))
                {
                    partTitle = (masterPart != null) ? masterPart.PartTitle : "";
                }

                string masterPartNumber = ((masterPart != null) && (!String.IsNullOrEmpty(masterPart.PartNumber)))
                                               ? String.Concat(" (", masterPart.PartNumber, ")")
                                               : "";

                string titleDivider = (String.IsNullOrWhiteSpace(localPartNumber) || String.IsNullOrWhiteSpace(partTitle)) ? "" : ": ";
                string result = String.Concat(localPartNumber, titleDivider, partTitle, masterPartNumber);
                
                return (!string.IsNullOrEmpty(result))
                           ? result
                           : "(Untitled Supplier Part)";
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



        #region CMF Methods

        protected override PropertyValuePolicy DoGetEntityPropertyValuePolicy(Property property, PropertySettings settings)
        {
            // STEP 1: Call on base functionality
                var result = base.DoGetEntityPropertyValuePolicy(property, settings);

            // STEP 2: Special case handling for certain properties
                switch (property.Name)
                {
                    case C_PROPNAME_Variations:
                    {
                        var valuePolicy = result.GetValuePolicy(null);
                        valuePolicy.TextLabelFormatProvider = new SupplierPartVariationFormatProvider();
                        break;
                    }
                }

            // RETURN: Property Value Policy
            return result;
        }

        protected override void OnEntityPropertyChanged(EntityPropertyChangedArgs e)
        {
            // STEP 1: Delegate to base
                base.OnEntityPropertyChanged(e);

            // STEP 2: Handle specific property changes
                switch (e.Property.Name)
                {
                    case C_PROPNAME_Part:
                        // Assign defaults for increment and unit quantity on assignment of master part
                        Part.SetUnitDefaults(this);
                        break;

                    case C_PROPNAME_UnitOptions:
                        // Copy assigned unit increment/quantity to child variations (if 
                        // variations do not already have specific overrides set)
                        this.PropagatePropertyToVariations<UnitOptions>(e.Property.Name);
                        break;

                    case C_PROPNAME_MinimumQuantity:
                    case C_PROPNAME_UnitIncrement:
                    case C_PROPNAME_UnitPriceQuantity:
                        // Copy assigned unit increment/quantity to child variations (if 
                        // variations do not already have specific overrides set)
                        this.PropagatePropertyToVariations<double>(e.Property.Name);
                        break;
                }
        }

        private void PropagatePropertyToVariations<T>(string propertyName) where T : struct
        {
            T? value = this.GetSimplePropertyValue(propertyName, (T?) null);
            if (value == null)
                return;

            foreach (SupplierPartVariation variation in this.Variations.GetValuesEntitiesAs<SupplierPartVariation>())
            {
                T? valueExisting = variation.GetSimplePropertyValue(propertyName, (T?) null);
                if (valueExisting == null)
                {
                    variation.SetSimplePropertyValue(propertyName, value, PropertySetArgs.SystemSpecifiedValue);
                }
            }
        }


        #region Custom Properties

        protected override PropertySetResult DoSetCustomPropertyValue(Property property, PropertyValue propertyValue, PropertyValue previousPropertyValue, PropertySetArgs args, PropertyAssignmentType assignmentType)
        {
            // Properties from this assembly
            switch (property.Name)
            {
                case Part.PROPNAME_PartNumber:
                    return SetSimpleValue(ref this._partNumber, property, propertyValue, previousPropertyValue, null);

                case Part.PROPNAME_PartTitle:
                    return SetSimpleValue(ref this._partTitle, property, propertyValue, previousPropertyValue, null);

            }

            // Properties declared in other assemblies
            if (property.Name == TitledEntity.EntityType.PROPNAME_Description)
            {
                return SetSimpleValue(ref this._description, property, propertyValue, previousPropertyValue, null);
            }

            // DEFAULT
            return base.DoSetCustomPropertyValue(property, propertyValue, previousPropertyValue, args, assignmentType);
        }

        protected override PropertyValue DoGetCustomPropertyValue(Property property)
        {
            // Properties from this assembly
            switch (property.Name)
            {
                case Part.PROPNAME_PartNumber:
                    return new SimplePropertyValue(this, property, this._partNumber);

                case Part.PROPNAME_PartTitle:
                    return new SimplePropertyValue(this, property, this._partTitle);

            }

            // Properties declared in other assemblies
            if (property.Name == TitledEntity.EntityType.PROPNAME_Description)
            {
                return new SimplePropertyValue(this, property, this._description);
            }

            // DEFAULT
            return base.DoGetCustomPropertyValue(property);
        }


        protected override EntityPropertyValueStatus DoGetCustomPropertyValueStatus(Property property)
        {
            // Properties from this assembly
            switch (property.Name)
            {
                case Part.PROPNAME_PartNumber:
                    return _partNumberStatus;

                case Part.PROPNAME_PartTitle:
                    return _partTitleStatus;

            }

            // Properties declared in other assemblies
            if (property.Name == TitledEntity.EntityType.PROPNAME_Description)
            {
                return _descriptionStatus;
            }

            // DEFAULT
            return base.DoGetCustomPropertyValueStatus(property);
        }

        protected override bool DoSetCustomPropertyValueStatus(Property property, EntityPropertyValueStatus status)
        {
            // Properties from this assembly
            switch (property.Name)
            {
                case Part.PROPNAME_PartNumber:
                    _partNumberStatus = status;
                    return true;

                case Part.PROPNAME_PartTitle:
                    _partTitleStatus = status;
                    return true;

            }

            // Properties declared in other assemblies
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





        #region Entity Type Definition

        public new class EntityType : Entity.EntityTypeBase
        {
            #region CMF Constants

            //public static readonly Guid CMF_SCHEMAID_SupplierPartDescription = new Guid("8D689C4F-DB7B-448B-A569-FAF3ABEE449F");
            //public static readonly string CMF_SCHEMANAME_SupplierPartDescription = "ForeSite.Inventory.SupplierPartDescription";

            public static readonly Guid CMF_SCHEMAID = new Guid("B6417B7C-4AA1-4127-A370-6322CB06B7B8");

            public static readonly Guid CMF_CLASSID = new Guid("B1AFC9F0-E47C-4FB3-ACE8-8E5E2A6B1F0D");
            public static readonly string CMF_CLASSNAME = "ForeSite.Inventory.SupplierPart";

            //public static readonly string PROPNAME_TitleOverride = SupplierPart.C_PROPNAME_TitleOverride;
            //public static readonly Guid PROPID_TitleOverride = new Guid("CAC01416-28ED-4ED6-97AB-2913A6FF42F1");

            public static readonly string PROPNAME_Part = SupplierPart.C_PROPNAME_Part;
            public static readonly Guid PROPID_Part = new Guid("014D192F-5E36-4E0B-A98B-D0BC889F89DB");

            //public static readonly string PROPNAME_PartNumber = SupplierPart.C_PROPNAME_PartNumber;
            //public static readonly Guid PROPID_PartNumber = new Guid("21B27C51-DF9F-40C1-B241-A632DCE98715");

            public static readonly string PROPNAME_SupplierCatalog = SupplierPart.C_PROPNAME_SupplierCatalog;
            public static readonly Guid PROPID_SupplierCatalog = new Guid("724FACCA-20E8-4ECF-AD38-B108B0BC07FE");

            public static readonly string PROPNAME_UnitPrice = SupplierPart.C_PROPNAME_UnitPrice;
            public static readonly Guid PROPID_UnitPrice = new Guid("DE101C4A-81CD-425A-8F27-9A1C103E625C");

            public static readonly string PROPNAME_UnitPriceQuantity = SupplierPart.C_PROPNAME_UnitPriceQuantity;
            public static readonly Guid PROPID_UnitPriceQuantity = new Guid("787C2E39-DB08-4F45-901C-DFBA40FFEB28");

            public static readonly string PROPNAME_UnitIncrement = SupplierPart.C_PROPNAME_UnitIncrement;
            public static readonly Guid PROPID_UnitIncrement = new Guid("B61B7244-F5A2-4EEA-9742-2E21EA05011D");

            public static readonly string PROPNAME_MinimumQuantity = SupplierPart.C_PROPNAME_MinimumQuantity;
            public static readonly Guid PROPID_MinimumQuantity = new Guid("E3907690-13A5-45E1-99FF-3F9C2B97AF73");

            public static readonly string PROPNAME_UnitOptions = SupplierPart.C_PROPNAME_UnitOptions;
            public static readonly Guid PROPID_UnitOptions = new Guid("FB4B39F5-3ECE-413D-97CD-93958D5F6461");


            public static readonly string PROPNAME_Variations = SupplierPart.C_PROPNAME_Variations;
            public static readonly Guid PROPID_Variations = new Guid("3131B6B6-8609-432B-8EC7-CA721A611466");

            //public static readonly string PROPNAME_SupplierPartNumber = SupplierPart.C_PROPNAME_SupplierPartNumber;
            //public static readonly Guid PROPID_SupplierPartNumber = new Guid("7EB2DEE8-41CB-44B3-9712-4565E1D6FCC7");

            #endregion // CMF Constants


            public EntityType(CMFSystem system)
                : base(system)
            {
            }

            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                throw new InvalidOperationException("Cannot create instance of abstract entity class");
            }

            protected override string DoGetDefaultClassName()
            {
                return CMF_CLASSNAME;
            }

            protected override void DoRegisterVirtualPropertiesSettings(Class entityClass)
            {
                // TODO: Remove these when CollectionPropertySettings has these properties!
                Property variationsProp = entityClass.Environment.Properties[PROPID_Variations];
                variationsProp.CollectionParentLinkedPropertyName = SupplierPartVariation.EntityType.PROPNAME_ParentSupplierPart;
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
                    ValueType = ValueTypes.EntityLink,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();

                //new Property(environment)
                //{
                //    Id = PROPID_SupplierPartNumber,
                //    Domain = environment.Root,
                //    Name = PROPNAME_SupplierPartNumber,
                //    InitialState = ObjectInitState.New,

                //    Type = SimplePropertyType.Instance,
                //    ValueType = ValueTypes.String,
                //    StorageType = PropertyStorageType.CMFStorage,
                //}.Save();

                //new Property(environment)
                //{
                //    Id = PROPID_TitleOverride,
                //    Domain = environment.Root,
                //    Name = PROPNAME_TitleOverride,
                //    InitialState = ObjectInitState.New,

                //    Type = PropertyTypes.Simple,
                //    ValueType = ValueTypes.String,
                //    StorageType = PropertyStorageType.CMFStorage,
                //}.Save();

                new Property(environment)
                {
                    Id = PROPID_SupplierCatalog,
                    Domain = environment.Root,
                    Name = PROPNAME_SupplierCatalog,
                    InitialState = ObjectInitState.New,

                    Type = SimplePropertyType.Instance,
                    ValueType = ValueTypes.EntityBackpointer,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();



                new Property(environment)
                {
                    Id = PROPID_UnitOptions,
                    Domain = environment.Root,
                    Name = PROPNAME_UnitOptions,
                    InitialState = ObjectInitState.New,

                    Type = SimplePropertyType.Instance,
                    ValueType = ValueTypes.Enum,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();


                new Property(environment)
                {
                    Id = PROPID_UnitIncrement,
                    Domain = environment.Root,
                    Name = PROPNAME_UnitIncrement,
                    InitialState = ObjectInitState.New,

                    Type = SimplePropertyType.Instance,
                    ValueType = ValueTypes.Float,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();


                new Property(environment)
                {
                    Id = PROPID_UnitPrice,
                    Domain = environment.Root,
                    Name = PROPNAME_UnitPrice,
                    InitialState = ObjectInitState.New,

                    Type = SimplePropertyType.Instance,
                    ValueType = ValueTypes.Float,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();

                new Property(environment)
                {
                    Id = PROPID_UnitPriceQuantity,
                    Domain = environment.Root,
                    Name = PROPNAME_UnitPriceQuantity,
                    InitialState = ObjectInitState.New,

                    Type = SimplePropertyType.Instance,
                    ValueType = ValueTypes.Float,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();

                

                new Property(environment)
                {
                    Id = PROPID_MinimumQuantity,
                    Domain = environment.Root,
                    Name = PROPNAME_MinimumQuantity,
                    InitialState = ObjectInitState.New,

                    Type = SimplePropertyType.Instance,
                    ValueType = ValueTypes.Float,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();





                new Property(environment)
                {
                    Id = PROPID_Variations,
                    Domain = environment.Root,
                    Name = PROPNAME_Variations,
                    InitialState = ObjectInitState.New,

                    Type = OrderedChildEntityPropertyType.Instance,
                    ValueType = ValueTypes.EntityChild,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();


                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageSchemata(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                // STEP 2: Create new objects
                    //new Schema(environment)
                    //{
                    //    Id = CMF_SCHEMAID_SupplierPartDescription,
                    //    Domain = environment.Root,
                    //    Name = CMF_SCHEMANAME_SupplierPartDescription,
                    //    InitialState = ObjectInitState.New,

                    //    Title = "Supplier Part Description",
                    //    Description = "Part numbers and ",

                    //    PropertiesList = new[] 
                    //            {
                    //                environment.Properties[PROPID_Part],
                    //                environment.Properties[PROPID_SupplierCatalog],

                    //                environment.Properties[PROPID_SupplierPartNumber],

                    //                environment.Properties[PROPID_UnitPrice],
                    //                environment.Properties[PROPID_UnitQuantity],

                    //                environment.Properties[PROPID_Variations],
                    //            }
                    //}.Save();


                    new Schema(environment)
                    {
                        Id = CMF_SCHEMAID,
                        Domain = environment.Root,
                        Name = CMF_CLASSNAME,
                        InitialState = ObjectInitState.New,

                        Title = "Supplier Part",
                        Description = "Basic supplier part definition, containing all common properties",

                        PropertiesList = new[] 
                            {
                                environment.Properties[PROPID_Part],
                                environment.Properties[PROPID_SupplierCatalog],

                                //environment.Properties[PROPID_SupplierPartNumber],


                                environment.Properties[PROPID_UnitOptions],
                                environment.Properties[PROPID_UnitIncrement],
                                environment.Properties[PROPID_MinimumQuantity],

                                environment.Properties[PROPID_UnitPrice],
                                environment.Properties[PROPID_UnitPriceQuantity],

                                

                                environment.Properties[PROPID_Variations],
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

                        Title = "Supplier Part",
                        Description = "Defines a part, with pricing information, which can be added to a building material list. A supplier part must be the equivalent of a valid master part",
                        EntityTypeClass = typeof(SupplierPart.EntityType),

                        IsAbstract = true,

                        SchemataList = new[]
                            {
                                environment.Schemata[CMF_SCHEMAID],
                                environment.Schemata[Part.EntityType.CMF_SCHEMAID_PartDescription]
                            }
                    }.Save(new CMFObjectSaveArgs { Depth = ObjectTreeDepth.AllReferenced });


                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStoragePropertySettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                // STEP 2: Create new objects
                    PropertySettings.SetClassPropertySettings(
                        environment,
                        CMF_CLASSID,
                        Part.EntityType.PROPID_PartTitle,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Part Title Override",
                            Description = "Overrides the title (short description) from the master part deinition, if required",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = false,
                            DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                            //DefaultValue = null,
                        }
                    );

                    PropertySettings.SetClassPropertySettings(
                        environment,
                        CMF_CLASSID,
                        Part.EntityType.PROPID_PartNumber,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Supplier Part Number",
                            Description = "Specifies the supplier's part number for this part",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = false,
                            DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                            //DefaultValue = null,
                        }
                    );


                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_Part,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Master Part Definition",
                            Description = "Specifies what part this supplier-part corresponds to",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = false,
                            DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                            //DefaultValue = null,
                        }
                    );



                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_SupplierCatalog,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Supplier Catalogue",
                            Description = "Links this supplier part to a particular catalogue (price list) - this in turn specifies the supplier of this part",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                            DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                            //DefaultValue = null,
                        }
                    );


                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_UnitOptions,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Unit Options",
                            Description = "Set options for how this part will be supplied, and how the minimum quantity will apply",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                            DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                                //DefaultValue = null,
                            }
                    );



                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_UnitIncrement,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Unit Increment / Pack Size",
                            Description = "Specifies the minimum quantity of this part that can be ordered. For per-item parts that are sold in sets a quantity may be entered (e.g. if roofing screws are priced and supplied in boxes of 500, then enter 500 in this field). For length based parts, this increment represents the smallest unit that may be purchased (e.g. fixed length downpipes at 2400mm per length, or C-section available cut to the nearest millimeter using an increment of 1). ",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                            DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                            //DefaultValue = null,
                        }
                    );

                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_MinimumQuantity,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Minimum Quantity",
                            Description = "Specifies the minimum overall quantity that can be ordered, or the smallest individual piece that can be supplied",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                            DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                                //DefaultValue = null,
                            }
                    );



                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_UnitPrice,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Unit Price",
                            Description = "Specifies the price per (x) units for this part",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                            DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                            //DefaultValue = null,
                        }
                    );

                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_UnitPriceQuantity,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Unit Price Per (Quantity)",
                            Description = "Specifies the number of units that the unit price buys.",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                            DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                            //DefaultValue = null,
                        }
                    );



                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_Variations,
                        new CollectionPropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Variations",
                            Description = "Specifies conditional variations in the part. This allows for different pricing for different finishes, or different part numbers based on various criteria.",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                            DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                            //DefaultValue = null,
                        }
                    );

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageValueSettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                    //var pricingModelPropertySettings = (SimplePropertySettings)environment.Properties[PROPID_PricingModel].Settings;

                // STEP 2: Create new objects
                    ValueSettings.SetClassValueSettings(
                        environment,
                        CMF_CLASSID,
                        Part.EntityType.PROPID_PartTitle,
                        new StringValueSettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            IsOptional = true,
                            AcceptsReturn = false,
                        }
                    );

                    ValueSettings.SetClassValueSettings(
                        environment,
                        CMF_CLASSID,
                        Part.EntityType.PROPID_PartNumber,
                        new StringValueSettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            IsOptional = false,
                            AcceptsReturn = false,
                        }
                    );

                    ValueSettings.SetDefaultValueSettings(
                        PROPID_Part,
                        new EntityValueSettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            AllowedClassName = Parts.Part.EntityType.CMF_CLASSNAME,
                            IsOptional = false,
                        }
                    );



                    ValueSettings.SetDefaultValueSettings(
                        PROPID_SupplierCatalog,
                        new EntityValueSettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            AllowedClassName = SupplierPartsCatalog.EntityType.CMF_CLASSNAME,
                            IsOptional = false,
                        }
                    );



                    ValueSettings.SetDefaultValueSettings(
                        PROPID_UnitOptions,
                        new EnumValueSettings(environment: environment, enumType: typeof(UnitOptions), excludedItems: new[] { 0 })
                        {
                            IsOptional = true,
                            DefaultValueNative = null
                        }
                    );

                    ValueSettings.SetDefaultValueSettings(
                        PROPID_MinimumQuantity,
                        new NumericValueSettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            AllowedRange = new NumericRange(ComparisonOperator.GTE, 0, ComparisonOperator.NONE, double.NaN),
                            IsOptional = true,
                            DefaultValueNative = null
                        }
                    );


                    ValueSettings.SetDefaultValueSettings(
                        PROPID_UnitIncrement,
                        new NumericValueSettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            AllowedRange = new NumericRange(ComparisonOperator.GTE, 0, ComparisonOperator.NONE, double.NaN),
                            IsOptional = true,
                            DefaultValueNative = null
                        }
                    );

                    ValueSettings.SetDefaultValueSettings(
                        PROPID_UnitPrice,
                        new NumericValueSettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            AllowedRange = new NumericRange(ComparisonOperator.GTE, 0, ComparisonOperator.NONE, double.NaN),
                            IsOptional = true,
                            DefaultValueNative = null
                        }
                    );

                    ValueSettings.SetDefaultValueSettings(
                        PROPID_UnitPriceQuantity,
                        new NumericValueSettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            AllowedRange = new NumericRange(ComparisonOperator.GTE, 0, ComparisonOperator.NONE, double.NaN),
                            IsOptional = true,
                            DefaultValueNative = null,
                        }
                    );

                    ValueSettings.SetDefaultValueSettings(
                        PROPID_Variations,
                        new EntityValueSettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            AllowedClassNamesList = new[]
                                                        {
                                                            GenericSupplierPartVariation.EntityType.CMF_CLASSNAME,                                
                                                            OpeningSupplierPartVariation.EntityType.CMF_CLASSNAME,
                                                            RadSupplierPartVariation.EntityType.CMF_CLASSNAME
                                                        },
                            IsOptional = false,
                        }
                    );


                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            #endregion // Storage Initialisation

        }

        #endregion // Entity Type Definition

    }
}
