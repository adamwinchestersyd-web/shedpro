using System;
using System.Collections.Generic;
using ForeSite.CMF.Entities.Inventory.SupplierParts;
using ForeSite.CMF.Storage;
using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.Drawing;
using ForeSite.Designer.MaterialList;
using ForeSite.Designer.ViewModel;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Storage;

namespace ForeSite.CMF.Entities.Inventory.Parts.Openings
{
    public sealed class PADoorPart : FixedOpeningPart
    {
        #region Entity Ids

        public static readonly Guid StandardPADoorId = new Guid("9B20DEEA-92AD-4D9A-BD7A-95E460A7607A");
        public static readonly Guid WidePADoorId = new Guid("82B74F77-9730-461B-9392-388EB74372E4");
        public static readonly Guid AccessiblePADoorId = new Guid("E4C29257-B20C-455E-A445-FE9131E002C8");

        #endregion // Entity Ids


        /// <summary>
        /// Instantiate a new Rad Part, using the default Entity class (if no other class 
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
        public PADoorPart(CMFEnvironment environment, EntityInitArgs args = null)
            : base(environment, environment.Root.Id, EntityType.CMF_ClassName, args)
        {
        }


        #region OpeningPart Implementation

        public override ModelPlane[] GetModelPlanesForOrtho(Opening opening, DrawingLayer layer, DrawingController drawingController)
        {
            return null;
        }

        public override ModelPlane[] GetModelPlanesForPlan(Opening opening, DrawingLayer layer, DrawingController drawingController)
        {
            return null;
        }

        protected override Designer.MaterialList.PartUsage DoNewPartUsage(CMFEnvironment environment)
        {
            return new OpeningPartUsage(environment);
        }

        protected override Class DoGetSupplierPartClass(CMFEnvironment environment)
        {
            return environment.Classes[PADoorSupplierPart.EntityType.CMF_CLASSID];
        }

        #endregion



        #region Part Implementation

        /// <summary>
        /// Gets the supplier part classes which may override this one. This is used by the 
        /// UI to instantiate the correct type of supplier part/part variations for parts 
        /// of this type.
        /// </summary>
        public override IList<Class> SupplierPartClasses
        {
            get { return new Class[] { this.Environment.Classes[PADoorSupplierPart.EntityType.CMF_CLASSID] }; }
        }

        /// <summary>
        /// Gets the relationship between this part definition and supplier part implementations.
        /// </summary>
        public override SupplierPartRelationship SupplierPartRelationship
        {
            get { return SupplierPartRelationship.OneToMany; }
        }

        #endregion // Part Implementation



        #region Entity Type Declaration

        public new class EntityType : Entity.EntityTypeBase
        {
            #region CMF Constants

            public const string CMF_ClassName = "ForeSite.Inventory.PADoorPart";

            public static readonly Guid CMF_ClassId = new Guid("E3FA5F70-BD0D-4466-A582-6B394F1CB14F");

            #endregion


            #region EntityType Implementation

            public EntityType(CMFSystem system)
                : base(system)
            {
            }

            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                return new PADoorPart(environment, args);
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
                // RETURN: SUCCESS
                return OperationResult.Success;
            }

            protected override OperationResult DoInitializeStorageClasses(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies

                // STEP 2: Get reference to base class
                //var baseClass = environment.Classes[LinearMetal.EntityType.CMF_CLASSID];

                // STEP 2: Create new objects
                new Class(environment)
                {
                    Id = CMF_ClassId,
                    Domain = environment.Root,
                    Name = CMF_ClassName,
                    InitialState = ObjectInitState.New,

                    BaseId = FixedOpeningPart.EntityType.CMF_CLASSID,

                    Title = "PA Door (Master Definition)",
                    Description = "Personal Access doors are hinged doors for access by personnel. The master part definition links similar sizes offered by different suppliers.",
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




            #region Base Data


            protected override OperationResult DoInitializeEntities(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                if (schemaVersion.Equals(FSInventorySchemaV1.Identifier))
                {
                    return DoInitializeEntitiesV1(schemaVersion, schemaStatus, environment);
                }

                if (schemaVersion.Equals(FSInventorySchemaV4.Identifier))
                {
                    return DoInitializeEntitiesV4(schemaVersion, schemaStatus, environment);
                }

                return OperationResult.Success;
            }


            private OperationResult DoInitializeEntitiesV1(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                PADoorPart doorDef;

                // STEP 1: Create "Standard" Door Definition
                    doorDef = new PADoorPart(environment)
                    {
                        Id = StandardPADoorId,
                        InitialState = ObjectInitState.New,
                        Width = 830.0,      // Door is 820mm wide, this includes 5mm clearance either side (to inside of jambs)
                        Height = 2100.0,
                        PartNumber = "PADOOR-STD",
                        PartTitle = "Standard PA Door, 820mm Wide",
                        PricingModel = PricingModel.Count
                    };
                    doorDef.Save(CMFObjectSaveArgs.SaveAllChildren);

                // STEP 2: Create "Wide" Door Definition
                    // NOTE: Originally this GUID and PartNumber were allocated to a "disabled access" 1000mm PA door. 
                    //       That door was overridden in the original lysaght supplier catalogue and modified (incorrectly) to 
                    //       900mm. This setup is now corrected in V4 of this schema (see update method). Existing sheds 
                    //       using the previous (incorrect) "disabled" door at 900mm (as a "wide" door), will now correctly 
                    //       reflect use of a 900mm wide door, and a new 1000mm door part has been added.
                    doorDef = new PADoorPart(environment)
                    {
                        Id = WidePADoorId,
                        InitialState = ObjectInitState.New,
                        Width = 1010.0,     // Door is 1000mm wide, this includes 5mm clearance either side (to inside of jambs)
                        Height = 2100.0,
                        PartNumber = "PADOOR-WIDE",
                        PartTitle = "Disabled Access PA Door. 1000mm wide",
                        PricingModel = PricingModel.Count
                    };
                    doorDef.Save(CMFObjectSaveArgs.SaveAllChildren);

                return OperationResult.Success | OperationResult.DataChanged;
            }


            private OperationResult DoInitializeEntitiesV4(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                PADoorPart doorDef;

                // STEP 1: Update "Wide" Door definition to 900mm
                    doorDef = environment.GetEntityAs<PADoorPart>(WidePADoorId, ObjectDetailLevel.ALL);
                    doorDef.PartTitle = "Wide PA Door. 900mm wide";
                    doorDef.Width = 910; // Door is 900mm wide, this includes 5mm clearance either side (to inside of jambs)
                    doorDef.Save(CMFObjectSaveArgs.SaveAllChildren);

                // STEP 2: Add new "Disabled Access" door definition at 1000mm wide
                    doorDef = new PADoorPart(environment)
                    {
                        Id = AccessiblePADoorId,
                        InitialState = ObjectInitState.New,
                        Width = 1010.0,
                        Height = 2100.0,
                        PartNumber = "PADOOR-ACCESSIBLE",
                        PartTitle = "Disabled Access PA Door. 1000mm wide",
                        PricingModel = PricingModel.Count
                    };
                    // Door is 1000mm wide, this includes 5mm clearance either side (to inside of jambs)
                    doorDef.Save(CMFObjectSaveArgs.SaveAllChildren);

                return OperationResult.Success | OperationResult.DataChanged;
            }


            #endregion // Base Data


            #endregion EntityType Implementation




        }

        #endregion // Entity Type Declaration


    }
}
