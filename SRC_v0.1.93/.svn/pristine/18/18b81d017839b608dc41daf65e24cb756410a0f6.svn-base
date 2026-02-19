using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using ForeSite.CMF.Entities.Inventory.Parts.LinearMetal;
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
    public sealed class GenericPart : Part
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
        public GenericPart(CMFEnvironment environment, EntityInitArgs args = null)
            : base(environment, environment.Root.Id, EntityType.CMF_ClassName, args)
        {
        }


        #endregion // Constructors


        #region Part Implementation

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

            public const string CMF_ClassName = "ForeSite.Inventory.GenericPart";

            public static readonly Guid CMF_ClassId = new Guid("D24BD388-318D-4872-ADDA-CE2164309190");

            public static readonly Guid ENTITYID_PADoorLockset = new Guid("DF4E36E2-2DB9-45BA-BD61-EF1A966FC1C3");
            public static readonly Guid ENTITYID_Other = new Guid("82697953-A342-4F2D-A3A8-492FF0AB7E9F");
            public static readonly Guid ENTITYID_RADRemoteControl = new Guid("77F408F4-86CD-4194-A652-EDC04F84E207");

            #endregion


            #region EntityType Implementation

            public EntityType(CMFSystem system)
                : base(system)
            {
            }

            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                return new GenericPart(environment, args);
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

                    Title = "Generic Part",
                    Description = "Allows set up of generic parts, which do not fit any of the other classes of part such as labour, or flashings etc",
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

            protected override OperationResult DoInitializeEntities(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
               new GenericPart(environment)
                    {
                        Id = ENTITYID_PADoorLockset,
                        InitialState = ObjectInitState.New,

                        PartNumber = "PADOORLOCK",
                        PartTitle = "PA Door Lockset",
                        Description = "Standard lock-set to suit personal access door", 
                        
                        PricingModel = PricingModel.Count
                    }.Save();

               new GenericPart(environment)
               {
                   Id = ENTITYID_Other,
                   InitialState = ObjectInitState.New,

                   PartNumber = "OTHER",
                   PartTitle = "OTHER",
                   Description = "Custom part or note.",

                   PricingModel = PricingModel.Count
               }.Save();

                // RETURN: Success
                return OperationResult.Success | OperationResult.DataChanged;
            }


            #endregion // Entity Storage Initialisation

            #endregion EntityType Implementation
        }


        #endregion
    }
}
