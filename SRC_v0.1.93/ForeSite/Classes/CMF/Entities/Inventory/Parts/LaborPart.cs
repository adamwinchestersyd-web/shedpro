using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using ForeSite.CMF.Entities.Inventory.SupplierParts;
using ForeSite.Designer.MaterialList;
using Resolv.CMF;
using Resolv.CMF.AccessControl;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.DataTypes;
using Resolv.CMF.Schema.RSCMFV1;
using Resolv.CMF.Storage;

namespace ForeSite.CMF.Entities.Inventory.Parts
{
    public class LaborPart : Part
    {
        #region Constructors

        /// <summary>
        /// Instantiate a new C-Section Part, using the default Entity class (if no other class 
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
        public LaborPart(CMFEnvironment environment, EntityInitArgs args = null)
            : base(environment, environment.Root.Id, EntityType.CMF_ClassName, args)
        {
        }

        protected LaborPart(CMFEnvironment environment, Guid domainId, string className, EntityInitArgs args = null)
            : base(environment, domainId, className, args)
        {
        }

        #endregion // Constructors


        #region Part Implementation

        public override string CategoryName
        {
            get { return "Labour"; }
        }

        /// <summary>
        /// Gets the supplier part classes which may override this one. This is used by the 
        /// UI to instantiate the correct type of supplier part/part variations for parts 
        /// of this type.
        /// </summary>
        public override IList<Class> SupplierPartClasses
        {
            get { return new Class[] { this.Environment.Classes[GenericSupplierPart.EntityType.CMF_CLASSID] }; }
        }

        /// <summary>
        /// Gets the relationship between this part definition and supplier part implementations.
        /// </summary>
        public override SupplierPartRelationship SupplierPartRelationship
        {
            get { return SupplierPartRelationship.OneToOne; }
        }

        protected override Designer.MaterialList.PartUsage DoNewPartUsage(CMFEnvironment environment)
        {
            return new GenericPartUsage(environment);
        }

        protected override Class DoGetSupplierPartClass(CMFEnvironment environment)
        {
            return environment.Classes[GenericSupplierPart.EntityType.CMF_CLASSID];
        }

        #endregion // Part Implementation



        //protected void RefreshTitle()
        //{
        //    // Get Depth to nearest 50 mm
        //    int depth = 50 * (int)Math.Round(this.ProfileDepth / 50.0);
        //    int thickness = (int)Math.Truncate(this.Thickness * 10.0);

        //    this.Title = string.Format("C{0:000}{1:00}", depth, thickness);

        //    this.Description = String.Format(
        //        "C-Section steel: {0}mm (D) x {1}mm (B), {2:0.0}mm thick steel.", 
        //        this.ProfileDepth, 
        //        this.ProfileBreadth, 
        //        this.Thickness
        //    );
        //}


        #region Entity Type Declaration

        public new class EntityType : Entity.EntityTypeBase
        {
            #region CMF Constants

            public const string CMF_ClassName = "ForeSite.Inventory.LaborPart";

            public static readonly Guid CMF_ClassId = new Guid("3D1C7ABD-5778-45F8-8E32-26B4955F996F");


            #endregion


            #region EntityType Implementation

            public EntityType(CMFSystem system)
                : base(system)
            {
            }

            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                return new LaborPart(environment, args);
            }

            protected override string DoGetDefaultClassName()
            {
                return CMF_ClassName;
            }


            #region Entity Storage Initialisation

            protected override OperationResult DoInitializeStorageProperties(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // RETURN: SUCCESS
                return OperationResult.Success;
            }

            protected override OperationResult DoInitializeStorageSchemata(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                // STEP 2: Create new objects

                // RETURN: SUCCESS
                return OperationResult.Success;
            }

            protected override OperationResult DoInitializeStorageClasses(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                //var schema = environment.Schemata[CMF_SchemaId];

                // STEP 2: Get reference to base class
                //var baseClass = environment.Classes[LinearMetal.EntityType.CMF_CLASSID];

                // STEP 2: Create new objects
                new Class(environment)
                {
                    Id = CMF_ClassId,
                    Domain = environment.Root,
                    Name = CMF_ClassName,
                    InitialState = ObjectInitState.New,

                    BaseId = Part.EntityType.CMF_CLASSID,

                    Title = "Labour",
                    Description = "Allows set up of a labour rate to be applied to a certain task. Labour rates can use any of the pricing models used by physical parts (per metre, per square metre, per cubic metre, per unit etc)",
                    EntityTypeClass = typeof(EntityType),

                }.Save(new CMFObjectSaveArgs { Depth = ObjectTreeDepth.AllReferenced });

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStoragePropertySettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // RETURN: SUCCESS
                return OperationResult.Success;
            }

            protected override OperationResult DoInitializeStorageValueSettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {

                // RETURN: SUCCESS
                return OperationResult.Success;
            }


            #endregion // Entity Storage Initialisation

            #endregion EntityType Implementation



            #region Base Data

            public static readonly Guid ENTITYID_BuildingErectMinimum = new Guid("D22629C3-0DFA-45E3-8429-90423474CFA6");
            public static readonly Guid ENTITYID_BuildingErectTier1 = new Guid("4555B00D-7D4A-4A37-A6E3-D144CBF939A0");
            public static readonly Guid ENTITYID_BuildingErectTier2 = new Guid("D587020C-353E-437D-9C63-BE68A6FEDE97");
            public static readonly Guid ENTITYID_BuildingErectTier3 = new Guid("A0306E05-6875-4C56-BB5B-3EA222C3E6C6");
            public static readonly Guid ENTITYID_BuildingErectTier4 = new Guid("A943BF7C-963B-4F57-B1C4-316FE4F631D2");
            public static readonly Guid ENTITYID_BuildingErectTier5 = new Guid("287DE87A-D0A1-4A10-95E9-90249FC36309");

            public static readonly Guid ENTITYID_HighRoofPitchErect = new Guid("09FC2917-E1AF-4C6E-9812-833D1974709C");

            public static readonly Guid ENTITYID_AwningErectTier1 = new Guid("D313B074-AE1B-4A74-86A4-F039A2649B6A");
            public static readonly Guid ENTITYID_AwningErectTier2 = new Guid("0093685C-B353-4A1F-A130-DA2D9CDF56FF");
            public static readonly Guid ENTITYID_AwningErectTier3 = new Guid("0C5000A2-8F7C-4430-8162-62177C055EDF");
            public static readonly Guid ENTITYID_AwningErectTier4 = new Guid("ECAF656C-B10C-4209-A145-61400541EE59");
            public static readonly Guid ENTITYID_AwningErectTier5 = new Guid("A39C8C66-BB2B-4173-AD59-B4D3CFC66630");


            public static readonly Guid ENTITYID_WallErect = new Guid("905D1911-BF15-43CE-AD20-4FA670D4E868");

            public static readonly Guid ENTITYID_RADErectTier1 = new Guid("FBCB610E-6A7B-4D84-B052-2B2ECDB71BC5");
            public static readonly Guid ENTITYID_RADErectTier2 = new Guid("70B48371-4856-449B-BF06-644036BBF16C");

            public static readonly Guid ENTITYID_PADoorErect = new Guid("B79F3A5E-FB95-4042-AF03-D2CA59ACBE48");

            public static readonly Guid ENTITYID_WindowErect = new Guid("D6C41DB9-F388-4537-AB85-368E92E80AB5");


            public static readonly Guid ENTITYID_RakingBeamErect = new Guid("CFF0A55B-BBAB-4730-B43E-DC27684E3573");



            //public static readonly Guid ENTITYID_XXX = new Guid();

            protected override OperationResult DoInitializeEntities(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                #region Base Building Erect Charges

                new LaborPart(environment)
                {
                    Id = ENTITYID_BuildingErectMinimum,
                    InitialState = ObjectInitState.New,

                    PartNumber = "LBR-BLD-MIN",
                    PartTitle = "Base Building Erect Charge, Minimum (Buildings up to 96m3)",

                    PricingModel = PricingModel.Count,
                }.Save();

                new LaborPart(environment)
                {
                    Id = ENTITYID_BuildingErectTier1,
                    InitialState = ObjectInitState.New,

                    PartNumber = "LBR-BLD-T1",
                    PartTitle = "Base Building Erect Charge, Tier 1 (Buildings 96m3 - 120m3)",

                    PricingModel = PricingModel.Volume,
                }.Save();

                new LaborPart(environment)
                {
                    Id = ENTITYID_BuildingErectTier2,
                    InitialState = ObjectInitState.New,

                    PartNumber = "LBR-BLD-T2",
                    PartTitle = "Base Building Erect Charge, Tier 2 (Buildings 120m3 - 200m3)",

                    PricingModel = PricingModel.Volume,
                }.Save();

                new LaborPart(environment)
                {
                    Id = ENTITYID_BuildingErectTier3,
                    InitialState = ObjectInitState.New,

                    PartNumber = "LBR-BLD-T3",
                    PartTitle = "Base Building Erect Charge, Tier 3 (Buildings 200m3 - 280m3)",

                    PricingModel = PricingModel.Volume,
                }.Save();

                new LaborPart(environment)
                {
                    Id = ENTITYID_BuildingErectTier4,
                    InitialState = ObjectInitState.New,

                    PartNumber = "LBR-BLD-T4",
                    PartTitle = "Base Building Erect Charge, Tier 4 (Buildings 280m3 - 450m3)",

                    PricingModel = PricingModel.Volume,
                }.Save();

                new LaborPart(environment)
                {
                    Id = ENTITYID_BuildingErectTier5,
                    InitialState = ObjectInitState.New,

                    PartNumber = "LBR-BLD-T5",
                    PartTitle = "Base Building Erect Charge, Tier 5 (Buildings over 450m3)",

                    PricingModel = PricingModel.Volume,
                }.Save();


                new LaborPart(environment)
                {
                    Id = ENTITYID_HighRoofPitchErect,
                    InitialState = ObjectInitState.New,

                    PartNumber = "LBR-BLD-HRP",
                    PartTitle = "Additional Building Erect Charge: Steep Roof Pitch",

                    PricingModel = PricingModel.Area,
                }.Save();

                

                #endregion // Base Building Erect Charges



                #region Awning Erect Charges

                new LaborPart(environment)
                {
                    Id = ENTITYID_AwningErectTier1,
                    InitialState = ObjectInitState.New,

                    PartNumber = "LBR-AWN-T1",
                    PartTitle = "Awning Erect Charge, Tier 1 (Awnings up to 3000 wide)",

                    PricingModel = PricingModel.Length,
                }.Save();

                new LaborPart(environment)
                {
                    Id = ENTITYID_AwningErectTier2,
                    InitialState = ObjectInitState.New,

                    PartNumber = "LBR-AWN-T2",
                    PartTitle = "Awning Erect Charge, Tier 2 (Awnings from 3000 to 4500 wide)",

                    PricingModel = PricingModel.Length,
                }.Save();

                new LaborPart(environment)
                {
                    Id = ENTITYID_AwningErectTier3,
                    InitialState = ObjectInitState.New,

                    PartNumber = "LBR-AWN-T3",
                    PartTitle = "Awning Erect Charge, Tier 3 (Awnings from 4500 to 6000 wide)",

                    PricingModel = PricingModel.Length,
                }.Save();

                new LaborPart(environment)
                {
                    Id = ENTITYID_AwningErectTier4,
                    InitialState = ObjectInitState.New,

                    PartNumber = "LBR-AWN-T4",
                    PartTitle = "Awning Erect Charge, Tier 4 (Awnings from 6000 to 7500 wide)",

                    PricingModel = PricingModel.Length,
                }.Save();

                new LaborPart(environment)
                {
                    Id = ENTITYID_AwningErectTier5,
                    InitialState = ObjectInitState.New,

                    PartNumber = "LBR-AWN-T5",
                    PartTitle = "Awning Erect Charge, Tier 5 (Awnings more than 7500 wide)",

                    PricingModel = PricingModel.Length,
                }.Save();

                #endregion // Awning Erect Charges


                #region Raking Beam Erect Charges

                new LaborPart(environment)
                {
                    Id = ENTITYID_RakingBeamErect,
                    InitialState = ObjectInitState.New,

                    PartNumber = "LBR-RKB",
                    PartTitle = "Raking Beam Erect Charge",

                    PricingModel = PricingModel.Length,
                }.Save();

                #endregion


                #region Wall and Wall Opening Erect Charges

                new LaborPart(environment)
                {
                    Id = ENTITYID_WallErect,
                    InitialState = ObjectInitState.New,

                    PartNumber = "LBR-WALL",
                    PartTitle = "Wall Erect Charge",

                    PricingModel = PricingModel.Area,
                }.Save();

                new LaborPart(environment)
                {
                    Id = ENTITYID_RADErectTier1,
                    InitialState = ObjectInitState.New,

                    PartNumber = "LBR-RAD-T1",
                    PartTitle = "Roll-a-Door Install Charge: Doors up to 3000 high",
                    Description = "Per-door install fee applied for doors up to and including 3000mm in height",

                    PricingModel = PricingModel.Count,
                }.Save();
                new LaborPart(environment)
                {
                    Id = ENTITYID_RADErectTier2,
                    InitialState = ObjectInitState.New,

                    PartNumber = "LBR-RAD-T2",
                    PartTitle = "Roll-a-Door Install Charge: Doors over 3000 high",
                    Description = "Per-door install fee applied for series 2 doors over 3000mm in height",

                    PricingModel = PricingModel.Count,
                }.Save();


                new LaborPart(environment)
                {
                    Id = ENTITYID_WindowErect,
                    InitialState = ObjectInitState.New,

                    PartNumber = "LBR-WDW",
                    PartTitle = "Window Install Charge",

                    PricingModel = PricingModel.Count,
                }.Save();

                new LaborPart(environment)
                {
                    Id = ENTITYID_PADoorErect,
                    InitialState = ObjectInitState.New,

                    PartNumber = "LBR-PADOOR",
                    PartTitle = "PA Door Install Charge",

                    PricingModel = PricingModel.Count,
                }.Save();

                #endregion // Wall and Wall Opening Erect Charges

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            #endregion Base Data

        }


        #endregion
    }
}
