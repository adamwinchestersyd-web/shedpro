using System;
using System.Collections.Generic;
using ForeSite.CMF.Entities.Inventory.SupplierParts;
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
    public sealed class RadPart : OpeningPart
    {
        public static readonly Guid DomesticRadId = new Guid("286B28E9-15B8-4831-BC7B-D01F7A284745");
        public static readonly Guid DomesticMaxiRadId = new Guid("A0FCF639-EB04-469C-AEBD-8FD9A82BA886");
        public static readonly Guid CommercialRadId = new Guid("5F6FAB81-8350-4BB9-9A15-25F6D7DB9E28");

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
        public RadPart(CMFEnvironment environment, EntityInitArgs args = null)
            : base(environment, environment.Root.Id, EntityType.CMF_ClassName, args)
        {
        }



        #region OpeningPart Implementation

        public override bool IsFixedSize
        {
            get { return false; }
        }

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
            return new RadPartUsage(environment);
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
            get { return new Class[] { this.Environment.Classes[RadSupplierPart.EntityType.CMF_CLASSID] }; }
        }

        /// <summary>
        /// Gets the relationship between this part definition and supplier part implementations.
        /// </summary>
        public override SupplierPartRelationship SupplierPartRelationship
        {
            get { return SupplierPartRelationship.OneToMany; }
        }

        protected override Class DoGetSupplierPartClass(CMFEnvironment environment)
        {
            return environment.Classes[RadSupplierPart.EntityType.CMF_CLASSID];
        }

        #endregion // Part Implementation



        #region Entity Type Declaration

        public new class EntityType : EntityTypeBase
        {
            #region CMF Constants

            public const string CMF_ClassName = "ForeSite.Inventory.RadPart";

            public static readonly Guid CMF_ClassId = new Guid("61C29C0B-6A23-4A61-99F9-02AA77100F99");

            #endregion


            #region EntityType Implementation

            public EntityType(CMFSystem system)
                : base(system)
            {
            }

            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                return new RadPart(environment, args);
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

                    BaseId = OpeningPart.EntityType.CMF_CLASSID,

                    Title = "Roller Door (Master Definition)",
                    Description = "Roller Doors are used for large openings in shed walls - typically for vehicle access.",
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
                CMFObjectSaveArgs recursiveSaveArgs = new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllChildren };

                new RadPart(environment)
                {
                    Id = DomesticRadId,
                    InitialState = ObjectInitState.New,
                    PartNumber = "RAD-DOMESTIC",
                    PartTitle = "Roller Door: Domestic Series",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);

                new RadPart(environment)
                {
                    Id = DomesticMaxiRadId,
                    InitialState = ObjectInitState.New,
                    PartNumber = "RAD-MAXI",
                    PartTitle = "Roller Door: Domestic \"Maxi or AA\" Series",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);

                new RadPart(environment)
                {
                    Id = CommercialRadId,
                    InitialState = ObjectInitState.New,
                    PartNumber = "RAD-COMMERCIAL",
                    PartTitle = "Roller Door: Commercial Series",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);

                return OperationResult.Success | OperationResult.DataChanged;
            }


            #endregion // Base Data


            #endregion EntityType Implementation




        }

        #endregion // Entity Type Declaration
    }
}
