using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Entities.Contact;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.DataTypes;
using Resolv.CMF.Storage;

namespace ForeSite.CMF.Entities.Inventory.SupplierParts
{
    public class Supplier : Contact
    {
        #region Constants

        /// <summary>
        /// EntityId for the "Customer to Supply" supplier
        /// </summary>
        public static readonly Guid CustomerSupplierId = new Guid("27B2E61E-9036-4CF7-B738-8ACD766BAEB7");

        public static readonly Guid LaborSupplierId = new Guid("50EEEA81-917D-4843-BB0E-467AD7B7A1AF");
        public static readonly Guid ConcreteSupplierId = new Guid("A4B4002B-D043-493E-9B17-D7B5DBFD1C63");

        public static readonly Guid AllviewSupplierId = new Guid("7D2D525B-E3DD-49AF-A1FE-DEC02AD2B2D0");
        public static readonly Guid BDFirmadoorSupplierId = new Guid("9C296552-CBA7-467A-951A-5DEC524B883B");
        public static readonly Guid LysaghtSupplierId = new Guid("B21CB33F-0C42-4C2A-907D-0475FD81C560");
        public static readonly Guid StramitSupplierId = new Guid("959EBD55-B116-4297-A5DD-97D685371052");

        //private const string PROPNAME_PricingModel = "Part.PricingModel";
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
        public Supplier(CMFEnvironment environment, EntityInitArgs args = null)
            : base(environment, environment.Root.Id, Supplier.EntityType.CMF_CLASSNAME, args)
        {

        }

        /// <summary>
        /// Constructor available to subclasses for instantiation using default entity class
        /// </summary>
        /// <param name="environment"></param>
        /// <param name="defaultDomainId">Default domain ID for entity and class reference</param>
        /// <param name="defaultClassName">Default class name to use. If a class is specified in the EntityInitArgs it will be used instead</param>
        /// <param name="args"></param>
        protected Supplier(CMFEnvironment environment, Guid defaultDomainId, string defaultClassName, EntityInitArgs args = null) 
            : base(environment, defaultDomainId, defaultClassName, args)
        {
        }

        #endregion // Constructors


        #region Properties



        #endregion




        #region Entity Type Definition

        public new class EntityType : Entity.EntityTypeBase
        {
            #region CMF Constants

            //public static readonly Guid CMF_SCHEMAID = new Guid("315AB387-6E81-4024-988E-A6F07289865D");

            public static readonly Guid CMF_CLASSID = new Guid("0F08B9FD-D6E6-432E-B640-63CD0588E413");
            public static readonly string CMF_CLASSNAME = "ForeSite.Supplier";

            //public static readonly string PROPNAME_PricingModel = Part.PROPNAME_PricingModel;
            //public static readonly Guid PROPID_PricingModel = new Guid("1E0E4643-D3D3-4114-81E1-7BF59A53E4B3");


            #endregion // CMF Constants


            public EntityType(CMFSystem system)
                : base(system)
            {
            }

            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                return new Supplier(environment, args);
            }

            protected override string DoGetDefaultClassName()
            {
                return CMF_CLASSNAME;
            }

            #region Storage Initialisation

            protected override OperationResult DoInitializeStorageProperties(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                //new Property(environment)
                //{
                //    Id = PROPID_PricingModel,
                //    Domain = environment.Root,
                //    Name = PROPNAME_PricingModel,
                //    InitialState = ObjectInitState.New,

                //    Type = SimplePropertyType.Instance,
                //    ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.Enum,
                //    StorageType = PropertyStorageType.CMFStorage,
                //}.Save();


                //return OperationResult.Success | OperationResult.DataChanged;

                return OperationResult.Success;
            }

            protected override OperationResult DoInitializeStorageSchemata(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                //// STEP 1: Get references to dependencies
                //    var pricingModelProperty = environment.Properties[PROPID_PricingModel];

                //// STEP 2: Create new objects
                //    new Schema(environment)
                //    {
                //        Id = CMF_SCHEMAID,
                //        Domain = environment.Root,
                //        Name = CMF_CLASSNAME,
                //        InitialState = ObjectInitState.New,

                //        Title = "Part",
                //        Description = "Basic part definition, containing all common properties",

                //        PropertiesList = new[] 
                //        {
                //            pricingModelProperty,
                //        }
                //    }.Save();


                // RETURN: SUCCESS
                //return OperationResult.Success | OperationResult.DataChanged;
                return OperationResult.Success;
            }

            protected override OperationResult DoInitializeStorageClasses(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                    //var schema = environment.Schemata[CMF_SCHEMAID];

                // STEP 2: Create new objects
                    new Class(environment)
                    {
                        Id = CMF_CLASSID,
                        Domain = environment.Root,
                        Name = CMF_CLASSNAME,
                        InitialState = ObjectInitState.New,

                        BaseId = Contact.EntityType.CMF_CLASSID,

                        Title = "Supplier",
                        Description = "Defines a supplier of parts",
                        EntityTypeClass = typeof(Supplier.EntityType),

                        //SchemataList = new[]
                        //{
                        //    schema,
                        //}
                    }.Save(new CMFObjectSaveArgs { Depth = ObjectTreeDepth.AllReferenced });


                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStoragePropertySettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                //// STEP 1: Get references to dependencies
                //    var pricingModelProperty = environment.Properties[PROPID_PricingModel];

                //// STEP 2: Create new objects
                //    pricingModelProperty.Settings = new SimplePropertySettings(environment)
                //    {
                //        InitialState = ObjectInitState.New,
                //        Title = "Pricing Model",
                //        Description = "Defines how pricing is calculated for this part",
                //        IsUserVisible = true,
                //        IsUserEditable = true,
                //        IsReadOnly = false,
                //        IsGroupSettable = true,
                //        DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                //        //DefaultValue = null,
                //    };
                //    pricingModelProperty.Save();


                // RETURN: SUCCESS
                //return OperationResult.Success | OperationResult.DataChanged;
                return OperationResult.Success;
            }

            protected override OperationResult DoInitializeStorageValueSettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                //// STEP 1: Get references to dependencies
                //    var pricingModelPropertySettings = (SimplePropertySettings)environment.Properties[PROPID_PricingModel].Settings;

                //// STEP 2: Create new objects
                //pricingModelPropertySettings.ValueSettings = new EnumValueSettings(environment)
                //                                                 {
                //                                                     InitialState = ObjectInitState.New,
                //                                                     ValuesList = new[]
                //                                                                      {
                //                                                                          new NamedValue<int>((int)PricingModel.Length, "By Length (linear metres)", ""), 
                //                                                                          new NamedValue<int>((int)PricingModel.Area, "By Area (square metres)", ""), 
                //                                                                          new NamedValue<int>((int)PricingModel.Volume, "By Volume (cubic metres)", ""), 
                //                                                                          new NamedValue<int>((int)PricingModel.FluidVolume, "By Fluid Volume (litres)", ""), 
                //                                                                          new NamedValue<int>((int)PricingModel.Count, "By Count (per part)", ""), 
                //                                                                      }
                //                                                 };
                //pricingModelPropertySettings.Save(new CMFObjectSaveArgs() {Depth = ObjectTreeDepth.AllReferenced});

                //// RETURN: SUCCESS
                //return OperationResult.Success | OperationResult.DataChanged;

                return OperationResult.Success;
            }

            #endregion // Storage Initialisation

        }

        #endregion // Entity Type Definition
    }
}
