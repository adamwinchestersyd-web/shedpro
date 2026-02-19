using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using ForeSite.Designer.WindCode;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.DataTypes;
using Resolv.CMF.Schema.RSCMFV1;
using Resolv.CMF.Schema.ValueTypes;
using Resolv.CMF.Storage;
using Resolv.Extensions.System;

namespace ForeSite.CMF.Entities.Inventory.SupplierParts
{
    public class SupplierPartsCatalogLink : Entity, ITitledObject
    {
        #region Constants

        internal const string C_PROPNAME_AccountNumber = "SupplierPartsCatalogLink.AccountNumber";
        internal const string C_PROPNAME_Catalog = "SupplierPartsCatalogLink.Catalog";
        internal const string C_PROPNAME_PriceAdjustmentPercent = "SupplierPartsCatalogLink.PriceAdjustmentPercent";


        //private const string PROPNAME_Price = "Part.Price";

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
        public SupplierPartsCatalogLink(CMFEnvironment environment, EntityInitArgs args = null)
            : base(environment, environment.Root.Id, EntityType.CMF_CLASSNAME, args)
        {

        }

        /// <summary>
        /// Constructor available to subclasses for instantiation using default entity class
        /// </summary>
        /// <param name="environment"></param>
        /// <param name="defaultDomainId">Default domain ID for entity and class reference</param>
        /// <param name="defaultClassName">Default class name to use. If a class is specified in the EntityInitArgs it will be used instead</param>
        /// <param name="args"></param>
        protected SupplierPartsCatalogLink(CMFEnvironment environment, Guid defaultDomainId, string defaultClassName, EntityInitArgs args = null)
            : base(environment, defaultDomainId, defaultClassName, args)
        {
        }

        #endregion // Constructors


        #region Properties

        public SupplierPartsCatalog Catalog //Convenience wrapper
        {
            get { return GetSimplePropertyValue(C_PROPNAME_Catalog, (SupplierPartsCatalog)null, loadUnloaded: true, resolveInheritedValues: true); }
            set { SetSimplePropertyValue(C_PROPNAME_Catalog, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public string AccountNumber //Convenience wrapper
        {
            get { return GetSimplePropertyValue(C_PROPNAME_AccountNumber, (string)null, loadUnloaded: true, resolveInheritedValues: true); }
            set { SetSimplePropertyValue(C_PROPNAME_AccountNumber, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public double PriceAdjustmentPercent //Convenience wrapper
        {
            get { return GetSimplePropertyValue(C_PROPNAME_PriceAdjustmentPercent, 0.0, loadUnloaded: true, resolveInheritedValues: true); }
            set { SetSimplePropertyValue(C_PROPNAME_PriceAdjustmentPercent, value, PropertySetArgs.SystemSpecifiedValue); }
        }




        public string Title
        {
            get
            {
                // RETURN: Empty Title
                if (this.Catalog == null)
                    return "(No Catalogue)";

                // STEP 1: Get account number
                    string accountNumber = this.AccountNumber;
                    if (!string.IsNullOrEmpty(accountNumber))
                    {
                        accountNumber = String.Concat(" [Acct:", accountNumber, "]");
                    }

                // STEP 2: Get price adjustment
                    double priceAdjustmentPc = this.PriceAdjustmentPercent;
                    string priceAdjustment = (priceAdjustmentPc.IsEQ(0.0, FloatValueType.Instance.PrecisionDefault))
                        ? ""
                        : (priceAdjustmentPc > 0.0)
                            ? String.Concat(" +", priceAdjustmentPc.ToString(CultureInfo.InvariantCulture), "%")
                            : String.Concat(" ", priceAdjustmentPc.ToString(CultureInfo.InvariantCulture), "%");

                // RETURN: Title including catalogue name, adjustment and account number
                return String.Concat(this.Catalog.Title, priceAdjustment, accountNumber);
            }

            set
            {
                throw new ReadOnlyException("Title cannot be set");
            }
        }

        public bool TitleIsEditable
        {
            get { return false; }
        }

        public string Description
        {
            get
            {
                // RETURN: Empty Description
                if (this.Catalog == null)
                    return "";

                return String.Concat("Link to ", this.Catalog.Title, " catalogue.");
            }

            set
            {
                throw new ReadOnlyException("Description cannot be set");
            }
        }

        public bool DescriptionIsEditable
        {
            get
            {
                return false;
            }
        }

        #endregion




        #region Entity Type Definition

        public new class EntityType : Entity.EntityTypeBase
        {
            #region CMF Constants

            public static readonly Guid CMF_SCHEMAID = new Guid("D5D8DAB5-643A-4B54-9CAF-EEB63C87E192");

            public static readonly Guid CMF_CLASSID = new Guid("B1AC56D5-B908-4B7A-BD39-DA674B7A35FB");
            public static readonly string CMF_CLASSNAME = "ForeSite.Inventory.SupplierPartsCatalogLink";


            public static readonly string PROPNAME_Catalog = C_PROPNAME_Catalog;
            public static readonly Guid PROPID_Catalog = new Guid("37470E3F-DD24-4ACA-9E3F-AA7AC60FF401");

            public static readonly string PROPNAME_AccountNumber = C_PROPNAME_AccountNumber;
            public static readonly Guid PROPID_AccountNumber = new Guid("CCDF6A9E-3080-4176-8B7D-2301E6E93D26");

            public static readonly string PROPNAME_PriceAdjustmentPercent = C_PROPNAME_PriceAdjustmentPercent;
            public static readonly Guid PROPID_PriceAdjustmentPercent = new Guid("18A6A95C-EC74-41BE-A0BA-9286C61887BD");


            #endregion // CMF Constants


            public EntityType(CMFSystem system)
                : base(system)
            {
            }

            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                return new SupplierPartsCatalogLink(environment, args);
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
                    Id = PROPID_Catalog,
                    Domain = environment.Root,
                    Name = PROPNAME_Catalog,
                    InitialState = ObjectInitState.New,

                    Type = PropertyTypes.Simple,
                    ValueType = ValueTypes.EntityLink,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();

                new Property(environment)
                {
                    Id = PROPID_AccountNumber,
                    Domain = environment.Root,
                    Name = PROPNAME_AccountNumber,
                    InitialState = ObjectInitState.New,

                    Type = PropertyTypes.Simple,
                    ValueType = ValueTypes.String,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();


                new Property(environment)
                {
                    Id = PROPID_PriceAdjustmentPercent,
                    Domain = environment.Root,
                    Name = PROPNAME_PriceAdjustmentPercent,
                    InitialState = ObjectInitState.New,

                    Type = PropertyTypes.Simple,
                    ValueType = ValueTypes.Float,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();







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

                    Title = "Supplier Parts Catalogue Link",
                    Description = "Imports a supplier parts catalogue into a domain parts catalogue, allowing an overall adjustment to pricing in the supplier catalogue",

                    PropertiesList = new[] 
                        {
                            environment.Properties[PROPID_Catalog],
                            environment.Properties[PROPID_AccountNumber],

                            environment.Properties[PROPID_PriceAdjustmentPercent],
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
                    EntityTypeClass = typeof(EntityType),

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
                //var pricingModelProperty = environment.Properties[PROPID_PricingModel];

                // STEP 2: Create new objects
                PropertySettings.SetDefaultPropertySettings(
                    PROPID_Catalog,
                    new SimplePropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Supplier Catalogue",
                        Description = "Specifies a supplier parts catalogue to include in the domain parts catalogue.",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsReadOnly = false,
                        IsGroupSettable = false,
                        DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                        //DefaultValue = null,
                    }
                );


                PropertySettings.SetDefaultPropertySettings(
                    PROPID_AccountNumber,
                    new SimplePropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Account Number",
                        Description = "The account number that this organisation uses to order parts from the supplier.",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                        //DefaultValue = null,
                    }
                );


                PropertySettings.SetDefaultPropertySettings(
                    PROPID_PriceAdjustmentPercent,
                    new SimplePropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Price Adjustment Percentage",
                        Description = "Specifies a proportional adjustment to make to the base supplier cost pricing (before a markup is applied). This can be used to capture regional differences in prices. To leave pricing unchanged, enter 0 into this field. To decrease pricing by 10 percent, enter -10. To increase pricing by 25%, enter 25 into the field.",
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

                // STEP 2: Create new objects
                ValueSettings.SetDefaultValueSettings(
                    PROPID_AccountNumber,
                    new StringValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        MinimumLength = 0,
                        MaximumLength = 32,
                        IsOptional = true, 
                        AcceptsReturn = false
                    }
                );


                ValueSettings.SetDefaultValueSettings(
                    PROPID_PriceAdjustmentPercent,
                    new NumericValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        AllowedRange = new NumericRange(ComparisonOperator.GTE, -100.0, ComparisonOperator.LTE, 1000.0),
                        IsOptional = false,
                        DefaultValueNative = 0.0,
                    }
                );


                ValueSettings.SetDefaultValueSettings(
                    PROPID_Catalog,
                    new EntityValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        AllowedClassName = SupplierPartsCatalog.EntityType.CMF_CLASSNAME,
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
