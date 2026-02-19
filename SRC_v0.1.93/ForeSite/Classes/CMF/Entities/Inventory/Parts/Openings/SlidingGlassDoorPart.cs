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
    public sealed class SlidingGlassDoorPart : FixedOpeningPart
    {
        public static readonly Guid SD2115Id = new Guid("C48B9847-B5D9-4910-B9D0-BCFB57EE76A5");
        public static readonly Guid SD2118Id = new Guid("A5574202-51E0-4F6B-AB4D-1C49BDD90BB2");
        public static readonly Guid SD2121Id = new Guid("3AC85F3E-E9D3-4ECD-937F-BC77446B4845");
        public static readonly Guid SD2124Id = new Guid("22E0F911-1F6F-4944-8744-07D53394CFD8");


        /// <summary>
        /// Instantiate a entity of this type, using the default Entity class (if no other class 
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
        public SlidingGlassDoorPart(CMFEnvironment environment, EntityInitArgs args = null)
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
            return environment.Classes[SlidingGlassDoorSupplierPart.EntityType.CMF_CLASSID];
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
            get { return new Class[] { this.Environment.Classes[SlidingGlassDoorSupplierPart.EntityType.CMF_CLASSID] }; }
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

            public const string CMF_ClassName = "ForeSite.Inventory.SlidingGlassDoorPart";

            public static readonly Guid CMF_ClassId = new Guid("7666336D-5796-4FD3-9085-7C7F88F11498");

            #endregion


            #region EntityType Implementation

            public EntityType(CMFSystem system)
                : base(system)
            {
            }

            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                return new SlidingGlassDoorPart(environment, args);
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

                    Title = "Sliding Glass Door (Master Definition)",
                    Description = "Sliding Glass Doors are fixed sized aluminium framed doors as offered in standard sizes by a supplier. The master part definition links similar sizes offered by different suppliers.",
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

                SlidingGlassDoorPart windowDef;

                windowDef = new SlidingGlassDoorPart(environment)
                {
                    Id = SD2115Id,
                    InitialState = ObjectInitState.New,
                    Width = 1500.0,
                    Height = 2100.0,
                    PartNumber = "SD2115",
                    PartTitle = "Sliding Glass Door: 2100h x 1500w",
                    PricingModel = PricingModel.Count
                };
                windowDef.Save(recursiveSaveArgs);

                windowDef = new SlidingGlassDoorPart(environment)
                {
                    Id = SD2118Id,
                    InitialState = ObjectInitState.New,
                    Width = 1800.0,
                    Height = 2100.0,
                    PartNumber = "SD2118",
                    PartTitle = "Sliding Glass Door: 2100h x 1800w",
                    PricingModel = PricingModel.Count
                };
                windowDef.Save(recursiveSaveArgs);

                windowDef = new SlidingGlassDoorPart(environment)
                {
                    Id = SD2121Id,
                    InitialState = ObjectInitState.New,
                    Width = 2100.0,
                    Height = 2100.0,
                    PartNumber = "SD2121",
                    PartTitle = "Sliding Glass Door: 2100h x 2100w",
                    PricingModel = PricingModel.Count
                };
                windowDef.Save(recursiveSaveArgs);

                windowDef = new SlidingGlassDoorPart(environment)
                {
                    Id = SD2124Id,
                    InitialState = ObjectInitState.New,
                    Width = 2400.0,
                    Height = 2100.0,
                    PartNumber = "SD2124",
                    PartTitle = "Sliding Glass Door: 2100h x 2400w",
                    PricingModel = PricingModel.Count
                };
                windowDef.Save(recursiveSaveArgs);


                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }


            #endregion // Base Data


            #endregion EntityType Implementation




        }

        #endregion // Entity Type Declaration


    }
}
