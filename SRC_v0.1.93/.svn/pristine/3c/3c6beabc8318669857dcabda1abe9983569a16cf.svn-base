using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using Resolv.CMF;
using Resolv.CMF.AccessControl;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.DataTypes;
using Resolv.CMF.Schema.RSCMFV1;
using Resolv.CMF.Storage;

namespace ForeSite.CMF.Entities.Inventory.Parts.LinearMetal
{
    public class LFlashing : Flashing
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
        public LFlashing(CMFEnvironment environment, EntityInitArgs args = null)
            : base(environment, environment.Root.Id, EntityType.CMF_ClassName, args)
        {
        }

        protected LFlashing(CMFEnvironment environment, Guid domainId, string className, EntityInitArgs args = null)
            : base(environment, domainId, className, args)
        {
        }

        #endregion // Constructors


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

            public const string CMF_ClassName = "ForeSite.Inventory.LFlashing";

            public static readonly Guid CMF_ClassId = new Guid("6910F21D-5A1D-482F-A7E9-B8685EAFCA9A");


            #endregion


            #region EntityType Implementation

            public EntityType(CMFSystem system)
                : base(system)
            {
            }

            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                return new LFlashing(environment, args);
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

                        BaseId = Flashing.EntityType.CMF_ClassId,

                        Title = "L-Flashing",
                        Description = "Represents any L-shaped flashing with equal or unequal \"sides\". Provides a visual representation for drawings.",
                        EntityTypeClass = typeof (EntityType),

                    }.Save(new CMFObjectSaveArgs {Depth = ObjectTreeDepth.AllReferenced});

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

            public static readonly Guid ENTITYID_PADoorJamb = new Guid("FD896B5E-7DE1-44C5-BFD9-D304CEDFCF00");

            public static readonly Guid ENTITYID_TrimAngle = new Guid("167623D0-6C25-470A-AFC7-CD7B70567F80");

            public static readonly Guid ENTITYID_YLSM_COH = new Guid("6E36A870-156B-4229-99DE-3EE61929DB88");
            public static readonly Guid ENTITYID_YLSM_COL = new Guid("102FB3A1-2FFF-43D5-89EA-5C9A75B5CF36");
            public static readonly Guid ENTITYID_YLSM_COC = new Guid("1B0A2023-0F11-4177-81FC-B2280D0D4CE4");

            public static readonly Guid ENTITYID_YLSM_RSH = new Guid("7A296FA8-9476-4AF2-86BB-E544ACA74BF7");
            public static readonly Guid ENTITYID_YLSM_RSL = new Guid("C1F9708F-F62D-4EFA-A006-0F74F7C54DCE");
            public static readonly Guid ENTITYID_YLSM_RSC = new Guid("296F6E2E-2898-4B4D-8C40-DD0D8980C305");

            public static readonly Guid ENTITYID_YLSM_WOH = new Guid("8C62FDA9-0770-42C4-B568-7B9FF8AB2182");
            public static readonly Guid ENTITYID_YLSM_WOL = new Guid("43D97BDF-DC68-4EF3-8C2A-6B85B4E65068");
            public static readonly Guid ENTITYID_YLSM_WOC = new Guid("3933DA40-0190-4BD9-A683-3EEF6074C640");

            public static readonly Guid ENTITYID_YLSM_DS = new Guid("7676C5A9-2473-4381-BE01-1D5804CEDE98");
            public static readonly Guid ENTITYID_YLSM_BC = new Guid("47DDD74C-8488-4942-8D8E-F199A6EF2465");
            public static readonly Guid ENTITYID_YLSM_WE = new Guid("32C8DC49-E1AC-4B8D-AB63-255CAADB1ECC");

            public static readonly Guid ENTITYID_YLSM_APH = new Guid("7387F273-E56E-4038-B666-6CDF69DD52A2");
            public static readonly Guid ENTITYID_YLSM_APC = new Guid("DA87A0AD-71D5-46AC-AA35-7537004A197B");


            //public static readonly Guid ENTITYID_XXX = new Guid();

            public static void CreateBaseData(StorageSchemaStatusInfo status, CMFEnvironment environment)
            {

                #region PA Door Jamb
                new LFlashing(environment)
                {
                    Id = ENTITYID_PADoorJamb,
                    InitialState = ObjectInitState.New,

                    PartNumber = "DJ-ZL",
                    PartTitle = "PA Door Jamb (ZincAlume): 50mm x 63mm, Thickness: 1mm",

                    LengthMax = 8000.0,
                    ProfileBreadth = 50.0,
                    ProfileDepth = 63.0,
                    Thickness = 1.0

                }.Save();
                #endregion // PA Door Jamb

                #region Trim Angle
                new LFlashing(environment)
                {
                    Id = ENTITYID_TrimAngle,
                    InitialState = ObjectInitState.New,

                    PartNumber = "TA-ZL",
                    PartTitle = "Trim Angle Flashing (ZincAlume): 40mm x 40mm, Thickness: 1mm",

                    LengthMax = 5000.0,
                    ProfileBreadth = 40.0,
                    ProfileDepth = 40.0,
                    Thickness = 1.0

                }.Save();
                #endregion // Trim Angle

                #region Corner Flashing

                new LFlashing(environment)
                {
                    Id = ENTITYID_YLSM_COH,
                    InitialState = ObjectInitState.New,

                    PartNumber = "YLSM-CO/H",
                    PartTitle = "Corner Flashing: High Rib Profile",

                    LengthMax = 8000.0,
                    ProfileDepth = 120.0,
                    ProfileBreadth = 70.0,
                    Thickness = 0.55

                }.Save();
                new LFlashing(environment)
                {
                    Id = ENTITYID_YLSM_COL,
                    InitialState = ObjectInitState.New,

                    PartNumber = "YLSM-CO/L",
                    PartTitle = "Corner Flashing: Low Rib Profile",

                    LengthMax = 8000.0,
                    ProfileDepth = 120.0,
                    ProfileBreadth = 70.0,
                    Thickness = 0.55

                }.Save();
                new LFlashing(environment)
                {
                    Id = ENTITYID_YLSM_COC,
                    InitialState = ObjectInitState.New,

                    PartNumber = "YLSM-CO/C",
                    PartTitle = "Corner Flashing: Corrugated Profile",

                    LengthMax = 8000.0,
                    ProfileDepth = 130.0,
                    ProfileBreadth = 90.0,
                    Thickness = 0.55

                }.Save();

                #endregion // Corner Flashing


                #region RAD Side Flashing

                new LFlashing(environment)
                {
                    Id = ENTITYID_YLSM_RSH,
                    InitialState = ObjectInitState.New,

                    PartNumber = "YLSM-RS/H",
                    PartTitle = "RAD Side Flashing: High Rib Profile",

                    LengthMax = 8000.0,
                    ProfileDepth = 93.0,
                    ProfileBreadth = 50.0,
                    Thickness = 0.55

                }.Save();
                new LFlashing(environment)
                {
                    Id = ENTITYID_YLSM_RSL,
                    InitialState = ObjectInitState.New,

                    PartNumber = "YLSM-RS/L",
                    PartTitle = "RAD Side Flashing: Low Rib Profile",

                    LengthMax = 8000.0,
                    ProfileDepth = 73.0,
                    ProfileBreadth = 50.0,
                    Thickness = 0.55

                }.Save();
                new LFlashing(environment)
                {
                    Id = ENTITYID_YLSM_RSC,
                    InitialState = ObjectInitState.New,

                    PartNumber = "YLSM-RS/C",
                    PartTitle = "RAD Side Flashing: Corrugated Profile",

                    LengthMax = 8000.0,
                    ProfileDepth = 83.0,
                    ProfileBreadth = 50.0,
                    Thickness = 0.55

                }.Save();

                #endregion // RAD Side Flashing


                #region Wall Opening Flashing (i.e. Wall End)

                new LFlashing(environment)
                {
                    Id = ENTITYID_YLSM_WOH,
                    InitialState = ObjectInitState.New,

                    PartNumber = "YLSM-WO/H",
                    PartTitle = "Wall Opening Cap Flashing: High Rib Profile",

                    LengthMax = 8000.0,
                    ProfileDepth = 93.0,
                    ProfileBreadth = 60.0,
                    Thickness = 0.55

                }.Save();
                new LFlashing(environment)
                {
                    Id = ENTITYID_YLSM_WOL,
                    InitialState = ObjectInitState.New,

                    PartNumber = "YLSM-WO/L",
                    PartTitle = "Wall Opening Cap Flashing: Low Rib Profile",

                    LengthMax = 8000.0,
                    ProfileDepth = 73.0,
                    ProfileBreadth = 60.0,
                    Thickness = 0.55

                }.Save();
                new LFlashing(environment)
                {
                    Id = ENTITYID_YLSM_WOC,
                    InitialState = ObjectInitState.New,

                    PartNumber = "YLSM-WO/C",
                    PartTitle = "Wall Opening Cap Flashing: Corrugated Profile",

                    LengthMax = 8000.0,
                    ProfileDepth = 83.0,
                    ProfileBreadth = 60.0,
                    Thickness = 0.55

                }.Save();

                #endregion // Wall Opening Flashing


                #region Window Edge Flashing
                new LFlashing(environment)
                {
                    Id = ENTITYID_YLSM_WE,
                    InitialState = ObjectInitState.New,

                    PartNumber = "FLASHING-WE",
                    PartTitle = "Window Edge Flashing",

                    LengthMax = 8000.0,
                    ProfileDepth = 20.0,
                    ProfileBreadth = 10.0,
                    Thickness = 0.55

                }.Save();
                #endregion // Window Edge Flashing


                #region Door Side Flashing
                new LFlashing(environment)
                {
                    Id = ENTITYID_YLSM_DS,
                    InitialState = ObjectInitState.New,

                    PartNumber = "FLASHING-DS",
                    PartTitle = "PA Door Side Flashing",

                    LengthMax = 8000.0,
                    ProfileDepth = 20.0,
                    ProfileBreadth = 15.0,
                    Thickness = 0.55

                }.Save();
                #endregion // Window Edge Flashing


                #region Barge Cap Flashing
                new LFlashing(environment)
                {
                    Id = ENTITYID_YLSM_BC,
                    InitialState = ObjectInitState.New,

                    PartNumber = "FLASHING-BC",
                    PartTitle = "Barge Cap Flashing",

                    LengthMax = 8000.0,
                    ProfileDepth = 120.0,
                    ProfileBreadth = 150.0,
                    Thickness = 0.55

                }.Save();
                #endregion // Barge Cap Flashing

                #region Apron Flashing
                new LFlashing(environment)
                {
                    Id = ENTITYID_YLSM_APC,
                    InitialState = ObjectInitState.New,

                    PartNumber = "YLSM-APC",
                    PartTitle = "Apron Flashing: Custom-Orb",

                    LengthMax = 8000.0,
                    ProfileDepth = 100.0,
                    ProfileBreadth = 190.0,
                    Thickness = 0.55

                }.Save();
                new LFlashing(environment)
                {
                    Id = ENTITYID_YLSM_APH,
                    InitialState = ObjectInitState.New,

                    PartNumber = "YLSM-APH",
                    PartTitle = "Apron Flashing: High Rib",

                    LengthMax = 8000.0,
                    ProfileDepth = 100.0,
                    ProfileBreadth = 170.0,
                    Thickness = 0.55

                }.Save();
                #endregion // Apron Flashing


            }

            #endregion Base Data

        }


        #endregion
    }
}
