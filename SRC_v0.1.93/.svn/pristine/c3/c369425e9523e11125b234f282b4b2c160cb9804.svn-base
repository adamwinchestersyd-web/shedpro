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
    public sealed class WindowPart : FixedOpeningPart
    {
        public static readonly Guid S0606Id = new Guid("07311A10-4235-4816-84DD-D16149F69C05");
        public static readonly Guid S0609Id = new Guid("2F867940-9DDD-4087-9C5C-FECA71667AF3");
        public static readonly Guid S0612Id = new Guid("143730A8-A646-4DAC-950B-7F9ACC335C3E");
        public static readonly Guid S0615Id = new Guid("9DAD3AC9-3F4B-4458-BDE4-4D90CFC0DA74");
        public static readonly Guid S0618Id = new Guid("4FC54B70-8733-4730-AB54-EF258F0D4586");

        public static readonly Guid S0906Id = new Guid("AA6E7267-7645-49EE-968F-995511F9EAD2");
        public static readonly Guid S0909Id = new Guid("5CB707BF-CC47-4044-B43E-F0DC3D90B50D");
        public static readonly Guid S0912Id = new Guid("ABDEABC7-A0BB-440B-A624-5F3DA371780B");
        public static readonly Guid S0915Id = new Guid("37DDFEC5-4566-49DF-A0C0-C5E1C855D339");
        public static readonly Guid S0918Id = new Guid("0DDA74A4-C32F-4A7E-B744-F1D734FE057D");
        public static readonly Guid S1209Id = new Guid("5C251B70-0305-4D79-8885-5DF173D50F38");
        public static readonly Guid S1212Id = new Guid("487F70A1-90BC-48B1-AA79-2CDFA9FC0B85");
        public static readonly Guid S1215Id = new Guid("89C1C00F-6D7C-41A4-9B74-DC9AB4B9839B");
        public static readonly Guid S1218Id = new Guid("0195307A-2A79-42B9-A3C5-B918E228BA13");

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
        public WindowPart(CMFEnvironment environment, EntityInitArgs args = null)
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

        #endregion


        #region Part Implementation

        /// <summary>
        /// Gets the supplier part classes which may override this one. This is used by the 
        /// UI to instantiate the correct type of supplier part/part variations for parts 
        /// of this type.
        /// </summary>
        public override IList<Class> SupplierPartClasses
        {
            get { return new Class[] { this.Environment.Classes[WindowSupplierPart.EntityType.CMF_CLASSID] }; }
        }

        /// <summary>
        /// Gets the relationship between this part definition and supplier part implementations.
        /// </summary>
        public override SupplierPartRelationship SupplierPartRelationship
        {
            get { return SupplierPartRelationship.OneToMany; }
        }

        protected override Designer.MaterialList.PartUsage DoNewPartUsage(CMFEnvironment environment)
        {
            return new OpeningPartUsage(environment);
        }

        protected override Class DoGetSupplierPartClass(CMFEnvironment environment)
        {
            return environment.Classes[WindowSupplierPart.EntityType.CMF_CLASSID];
        }

        #endregion // Part Implementation



        #region Entity Type Declaration

        public new class EntityType : Entity.EntityTypeBase
        {
            #region CMF Constants

            public const string CMF_ClassName = "ForeSite.Inventory.WindowPart";

            public static readonly Guid CMF_ClassId = new Guid("7242F2E2-9998-48CB-BC1F-E665AABD567C");

            #endregion


            #region EntityType Implementation

            public EntityType(CMFSystem system)
                : base(system)
            {
            }

            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                return new WindowPart(environment, args);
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

                    Title = "Window (Master Definition)",
                    Description = "Windows are fixed sized openings, as offered in standard sizes by a supplier. The master part definition links similar sizes offered by different suppliers.",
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

                WindowPart windowDef;

                windowDef = new WindowPart(environment)
                {
                    Id = S0606Id,
                    InitialState = ObjectInitState.New,
                    Width = 600.0,
                    Height = 600.0,
                    PartNumber = "S0606",
                    PartTitle = "Sliding Glass Window: 600h x 600w",
                    PricingModel = PricingModel.Count
                };
                windowDef.Save(recursiveSaveArgs);

                windowDef = new WindowPart(environment)
                {
                    Id = S0609Id,
                    InitialState = ObjectInitState.New,
                    Width = 900.0,
                    Height = 600.0,
                    PartNumber = "S0609",
                    PartTitle = "Sliding Glass Window: 600h x 900w",
                    PricingModel = PricingModel.Count
                };
                windowDef.Save(recursiveSaveArgs);

                windowDef = new WindowPart(environment)
                {
                    Id = S0612Id,
                    InitialState = ObjectInitState.New,
                    Width = 1200.0,
                    Height = 600.0,
                    PartNumber = "S0612",
                    PartTitle = "Sliding Glass Window: 600h x 1200w",
                    PricingModel = PricingModel.Count
                };
                windowDef.Save(recursiveSaveArgs);

                windowDef = new WindowPart(environment)
                {
                    Id = S0615Id,
                    InitialState = ObjectInitState.New,
                    Width = 1500.0,
                    Height = 600.0,
                    PartNumber = "S0615",
                    PartTitle = "Sliding Glass Window: 600h x 1500w",
                    PricingModel = PricingModel.Count
                };
                windowDef.Save(recursiveSaveArgs);

                windowDef = new WindowPart(environment)
                {
                    Id = S0618Id,
                    InitialState = ObjectInitState.New,
                    Width = 1800.0,
                    Height = 600.0,
                    PartNumber = "S0618",
                    PartTitle = "Sliding Glass Window: 600h x 1800w",
                    PricingModel = PricingModel.Count
                };
                windowDef.Save(recursiveSaveArgs);


                windowDef = new WindowPart(environment)
                {
                    Id = S0906Id,
                    InitialState = ObjectInitState.New,
                    Width = 600.0,
                    Height = 900.0,
                    PartNumber = "S0906",
                    PartTitle = "Sliding Glass Window: 900h x 600w",
                    PricingModel = PricingModel.Count
                };
                windowDef.Save(recursiveSaveArgs);

                windowDef = new WindowPart(environment)
                {
                    Id = S0909Id,
                    InitialState = ObjectInitState.New,
                    Width = 900.0,
                    Height = 900.0,
                    PartNumber = "S0909",
                    PartTitle = "Sliding Glass Window: 900h x 900w",
                    PricingModel = PricingModel.Count
                };
                windowDef.Save(recursiveSaveArgs);

                windowDef = new WindowPart(environment)
                {
                    Id = S0912Id,
                    InitialState = ObjectInitState.New,
                    Width = 1200.0,
                    Height = 900.0,
                    PartNumber = "S0912",
                    PartTitle = "Sliding Glass Window: 900h x 1200w",
                    PricingModel = PricingModel.Count
                };
                windowDef.Save(recursiveSaveArgs);

                windowDef = new WindowPart(environment)
                {
                    Id = S0915Id,
                    InitialState = ObjectInitState.New,
                    Width = 1500.0,
                    Height = 900.0,
                    PartNumber = "S0915",
                    PartTitle = "Sliding Glass Window: 900h x 1500w",
                    PricingModel = PricingModel.Count
                };
                windowDef.Save(recursiveSaveArgs);

                windowDef = new WindowPart(environment)
                {
                    Id = S0918Id,
                    InitialState = ObjectInitState.New,
                    Width = 1800.0,
                    Height = 900.0,
                    PartNumber = "S0918",
                    PartTitle = "Sliding Glass Window: 900h x 1800w",
                    PricingModel = PricingModel.Count
                };
                windowDef.Save(recursiveSaveArgs);


                windowDef = new WindowPart(environment)
                {
                    Id = S1209Id,
                    InitialState = ObjectInitState.New,
                    Width = 900.0,
                    Height = 1200.0,
                    PartNumber = "S1209",
                    PartTitle = "Sliding Glass Window: 1200h x 900w",
                    PricingModel = PricingModel.Count
                };
                windowDef.Save(recursiveSaveArgs);

                windowDef = new WindowPart(environment)
                {
                    Id = S1212Id,
                    InitialState = ObjectInitState.New,
                    Width = 1200.0,
                    Height = 1200.0,
                    PartNumber = "S1212",
                    PartTitle = "Sliding Glass Window: 1200h x 1200w",
                    PricingModel = PricingModel.Count
                };
                windowDef.Save(recursiveSaveArgs);

                windowDef = new WindowPart(environment)
                {
                    Id = S1215Id,
                    InitialState = ObjectInitState.New,
                    Width = 1500.0,
                    Height = 1200.0,
                    PartNumber = "S1215",
                    PartTitle = "Sliding Glass Window: 1200h x 1500w",
                    PricingModel = PricingModel.Count
                };
                windowDef.Save(recursiveSaveArgs);

                windowDef = new WindowPart(environment)
                {
                    Id = S1218Id,
                    InitialState = ObjectInitState.New,
                    Width = 1800.0,
                    Height = 1200.0,
                    PartNumber = "S1218",
                    PartTitle = "Sliding Glass Window: 1200h x 1800w",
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
