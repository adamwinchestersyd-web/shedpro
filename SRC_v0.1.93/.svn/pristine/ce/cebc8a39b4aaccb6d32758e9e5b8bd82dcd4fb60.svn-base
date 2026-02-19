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
using Resolv.CMF.Schema.RSCMFV1;
using Resolv.CMF.Storage;

namespace ForeSite.CMF.Entities.Inventory.Parts.LinearMetal
{
    public class Flashing : LinearMetal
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
        public Flashing(CMFEnvironment environment, EntityInitArgs args = null)
            : base(environment, environment.Root.Id, EntityType.CMF_ClassName, args)
        {
        }


        protected Flashing(CMFEnvironment environment, Guid domainId, string className, EntityInitArgs args = null)
            : base(environment, domainId, className, args)
        {
        }

        #endregion // Constructors



        public double ProfileDepth
        {
            get { return GetSimplePropertyValue(LinearMetal.EntityType.PROPNAME_ProfileDepth, 0.0); }
            set { SetSimplePropertyValue(LinearMetal.EntityType.PROPNAME_ProfileDepth, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public double ProfileBreadth
        {
            get { return GetSimplePropertyValue(LinearMetal.EntityType.PROPNAME_ProfileBreadth, 0.0); }
            set { SetSimplePropertyValue(LinearMetal.EntityType.PROPNAME_ProfileBreadth, value, PropertySetArgs.SystemSpecifiedValue); }
        }


        protected override PartUsage DoNewPartUsage(CMFEnvironment environment)
        {
            return new FlashingPartUsage(environment);
        }

        protected override Class DoGetSupplierPartClass(CMFEnvironment environment)
        {
            return environment.Classes[GenericSupplierPart.EntityType.CMF_CLASSID];
        }


        #region Entity Type Declaration

        public new class EntityType : Entity.EntityTypeBase
        {
            #region CMF Constants

            public const string CMF_ClassName = "ForeSite.Inventory.Flashing";

            public static readonly Guid CMF_ClassId = new Guid("346C1594-09C8-4CD6-8CFE-E93C5FCD8D87");
            public static readonly Guid CMF_SchemaId = new Guid("90DCAE4D-6329-41A0-8DA7-F153E4425D78");

            public static readonly Guid ENTITYID_RC_RT = new Guid("92B798C1-B4C8-4B76-B32D-88128BDB21AC");
            public static readonly Guid ENTITYID_RC_TB = new Guid("BFB3DAC1-0247-4C47-9ADF-1A94A5DB4F3D");

            public static readonly Guid ENTITYID_QuadHiEndStop = new Guid("6429500D-6C20-4872-BB4A-015D0D72C402");
            public static readonly Guid ENTITYID_QuadLoEndStop_Unused = new Guid("DFCDC192-C8DA-4331-AD50-77F4E80699AA");
            public static readonly Guid ENTITYID_TrimlineEndStop = new Guid("763D0BC2-0FDF-43F3-A055-A856147C6A46");

            public static readonly Guid ENTITYID_GutterPop100x75 = new Guid("91192BED-2FD5-428B-8193-444244F9C9EC");

            #endregion


            #region EntityType Implementation

            public EntityType(CMFSystem system)
                : base(system)
            {
            }

            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                return new Flashing(environment, args);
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
                var profileBreadthProperty = environment.Properties[LinearMetal.EntityType.PROPID_ProfileBreadth];
                var profileDepthProperty = environment.Properties[LinearMetal.EntityType.PROPID_ProfileDepth];

                // STEP 2: Create new objects
                new Resolv.CMF.Schema.Schema(environment)
                {
                    Id = CMF_SchemaId,
                    Domain = environment.Root,
                    Name = CMF_ClassName,
                    InitialState = ObjectInitState.New,

                    Title = "Flashing",
                    Description = "Commmon properties relating to all flashings",

                    PropertiesList = new[] 
                            {
                                profileBreadthProperty,
                                profileDepthProperty,
                            }
                }.Save();

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageClasses(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                var schema = environment.Schemata[CMF_SchemaId];

                // STEP 2: Get reference to base class
                //var baseClass = environment.Classes[LinearMetal.EntityType.CMF_CLASSID];

                // STEP 2: Create new objects
                new Class(environment)
                {
                    Id = CMF_ClassId,
                    Domain = environment.Root,
                    Name = CMF_ClassName,
                    InitialState = ObjectInitState.New,

                    BaseId = LinearMetal.EntityType.CMF_CLASSID,

                    Title = "Flashing",
                    Description = "Base class for describing flashing profiles",
                    EntityTypeClass = typeof(EntityType),
                    IsAbstract = true,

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
                // RETURN: SUCCESS
                return OperationResult.Success;
            }

            protected override OperationResult DoInitializeStorageValueSettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // RETURN: SUCCESS
                return OperationResult.Success;
            }


            protected override OperationResult DoInitializeEntities(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {

                #region Ridge Cap Flashing
                new Flashing(environment)
                {
                    Id = ENTITYID_RC_RT,
                    InitialState = ObjectInitState.New,

                    PartNumber = "FLASHING-RC-RT",
                    PartTitle = "Ridge Cap - Roll Top",
                    Description = "Ridge cap to suit custom orb sheeting",

                    LengthMax = 8000.0,
                    ProfileDepth = 60.0,
                    ProfileBreadth = 250.0,
                    Thickness = 0.55

                }.Save();

                new Flashing(environment)
                {
                    Id = ENTITYID_RC_TB,
                    InitialState = ObjectInitState.New,

                    PartNumber = "FLASHING-RC-TB",
                    PartTitle = "Ridge Cap - Three Break",
                    Description = "Ridge cap to suit trimdek sheeting",

                    LengthMax = 6150.0,     // Difficult flashing to handle - lower max length
                    ProfileDepth = 60.0,
                    ProfileBreadth = 250.0,
                    Thickness = 0.55
                }.Save();


                new Flashing(environment)
                {
                    Id = ENTITYID_QuadHiEndStop,
                    InitialState = ObjectInitState.New,

                    PartNumber = "ENDSTOP-QH",
                    PartTitle = "Gutter End Stop - Quad Hi-Front",
                    Description = "Gutter end-stop to suit quad hi-front gutter",

                    LengthMax = 1.0,
                    ProfileDepth = 90.0,
                    ProfileBreadth = 115.0,
                    Thickness = 0.55,

                    PricingModel = PricingModel.Count
                }.Save();

                new Flashing(environment)
                {
                    Id = ENTITYID_QuadLoEndStop_Unused,
                    InitialState = ObjectInitState.New,

                    PartNumber = "ENDSTOP-QL",
                    PartTitle = "Gutter End Stop - Quad Lo-Front",
                    Description = "Gutter end-stop to suit quad lo-front gutter",

                    LengthMax = 1.0,
                    ProfileDepth = 70.0,
                    ProfileBreadth = 115.0,
                    Thickness = 0.55,

                    PricingModel = PricingModel.Count
                }.Save();

                new Flashing(environment)
                {
                    Id = ENTITYID_TrimlineEndStop,
                    InitialState = ObjectInitState.New,

                    PartNumber = "ENDSTOP-TL",
                    PartTitle = "Gutter End Stop - Trimline",
                    Description = "Gutter end-stop to suit trimline gutter",

                    LengthMax = 1.0,
                    ProfileDepth = 117.0,
                    ProfileBreadth = 124.0,
                    Thickness = 0.55,

                    PricingModel = PricingModel.Count
                }.Save();


                new Flashing(environment)
                {
                    Id = ENTITYID_GutterPop100x75,
                    InitialState = ObjectInitState.New,

                    PartNumber = "POP-100x75",
                    PartTitle = "Downpipe Nozzle (Pop): 100x75",
                    Description = "Gutter to downpipe nozzle (pop) to suit 100x75 rectangular downpipe",

                    LengthMax = 1.0,
                    ProfileDepth = 75,
                    ProfileBreadth = 100.0,
                    Thickness = 0.55,

                    PricingModel = PricingModel.Count
                }.Save();

                #endregion // Ridge Cap Flashing


                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            #endregion // Entity Storage Initialisation

            #endregion EntityType Implementation


        }
           

        #endregion
    }
}   
