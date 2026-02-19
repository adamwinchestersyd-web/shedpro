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
using Resolv.Extensions.System;

namespace ForeSite.CMF.Entities.Inventory.Parts.Hardware
{
    public class RadDrivePart : Part
    {
        #region Entity Instance Ids

        public static readonly Guid NoDriveId = new Guid("B52033D4-8237-45F2-B7FD-E84AEF31AFFC");
        public static readonly Guid ChainDriveId = new Guid("4B7B015D-6894-4401-9BA4-6F56BDDC0009");
        public static readonly Guid MotorDriveId = new Guid("B1C9D551-8B84-4FDF-9EE4-98F429960211");

        public static readonly string NoDriveName = "RadDrivePart.NoDrive";
        public static readonly string ChainDriveName = "RadDrivePart.ChainDrive";
        public static readonly string MotorDriveName = "RadDrivePart.MotorDrive";

        #endregion // Entity Instance Ids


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
        public RadDrivePart(CMFEnvironment environment, EntityInitArgs args = null)
            : base(environment, environment.Root.Id, EntityType.CMF_ClassName, args)
        {
        }


        #region Overrides of Part

        /// <summary>
        /// Gets the supplier part classes which may override this one. This is used by the 
        /// UI to instantiate the correct type of supplier part/part variations for parts 
        /// of this type.
        /// </summary>
        public override IList<Class> SupplierPartClasses
        {
            get { return new Class[] { this.Environment.Classes[GenericSupplierPart.EntityType.CMF_CLASSID]}; }
        }

        /// <summary>
        /// Gets the relationship between this part definition and supplier part implementations.
        /// </summary>
        public override SupplierPartRelationship SupplierPartRelationship
        {
            get { return SupplierPartRelationship.OneToMany; }
        }


        protected override PartUsage DoNewPartUsage(CMFEnvironment environment)
        {
            return new GenericPartUsage(environment);
        }

        protected override Class DoGetSupplierPartClass(CMFEnvironment environment)
        {
            return environment.Classes[RadDriveSupplierPart.EntityType.CMF_CLASSID];
        }

        #endregion


        #region Entity Type Declaration

        public new class EntityType : Entity.EntityTypeBase
        {
            #region CMF Constants

            public const string CMF_ClassName = "ForeSite.Inventory.RadDrivePart";

            public static readonly Guid CMF_ClassId = new Guid("BBC108C6-0489-42C6-8AAA-188E370B681C");

            #endregion


            #region EntityType Implementation

            public EntityType(CMFSystem system)
                : base(system)
            {
            }

            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                return new RadDrivePart(environment, args);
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

                    BaseId = Part.EntityType.CMF_CLASSID,

                    Title = "RAD Drive",
                    Description = "A Roll-a-Door drive is used to assist in raising and lowering the door. Examples include geared chain-drives and motor drives. A drive is required on doors above a certain size and/or weight",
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


            #region Entity Instances



            #endregion // Entity Instances

            protected override OperationResult DoInitializeEntities(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                new RadDrivePart(environment)
                    {
                        Id = RadDrivePart.NoDriveId,
                        Name = RadDrivePart.NoDriveName,
                        InitialState = ObjectInitState.New,
                        PartNumber = "DRIVE-NOT-FITTED",
                        PartTitle = "No Drive",
                        Description = "The Roll-a-Door will not be fitted with any assisted drive mechanism for raising and lowering",
                        PricingModel = PricingModel.Count
                    }.Save();

                new RadDrivePart(environment)
                {
                    Id = RadDrivePart.ChainDriveId,
                    Name = RadDrivePart.ChainDriveName,
                    InitialState = ObjectInitState.New,
                    PartNumber = "DRIVE-CHAIN",
                    PartTitle = "Chain Drive",
                    Description = "The Roll-a-Door will be fitted with a hand-operated geared chain drive, allowing tall and/or heavy doors to be raised and lowered",
                    PricingModel = PricingModel.Count
                }.Save();

                new RadDrivePart(environment)
                {
                    Id = RadDrivePart.MotorDriveId,
                    Name = RadDrivePart.MotorDriveName,
                    InitialState = ObjectInitState.New,
                    PartNumber = "DRIVE-MOTOR",
                    PartTitle = "Motor Drive",
                    Description = "The Roll-a-Door will be fitted with a remote controlled electric motor drive",
                    PricingModel = PricingModel.Count
                }.Save();

                return OperationResult.Success | OperationResult.DataChanged;
            }


            #endregion // Entity Storage Initialisation



            #endregion EntityType Implementation




        }

        #endregion // Entity Type Declaration


        #region Static Helper Methods

        /// <summary>
        /// Gets the RadDrivePart (master part) from a DriveType reference pointing to 
        /// either: a RadDrivePart or a RadDriveSupplierPart.
        /// </summary>
        /// <param name="driveType"></param>
        /// <returns></returns>
        public static RadDrivePart GetRadDrivePartFromDriveType(Entity driveType)
        {
            if (driveType == null)
                return null;

            var driveSupplierPart = driveType as RadDriveSupplierPart;
            if (driveSupplierPart != null)
            {
                return Converters.CastTo<RadDrivePart>(
                    driveSupplierPart.Part,
                    "GetRadDrivePartFromDriveType: Cannot get RadDrivePart. DriveSupplierPart.Part should link to a RadDrivePart, but links to {1}"
                );
            }

            return Converters.CastTo<RadDrivePart>(
                driveType,
                "GetRadDrivePartFromDriveType: Invalid DriveType reference. Expected RadDriveSupplierPart or RadDrivePart but got {1}"
            );
        }

        #endregion // Static Helper Methods

    }
}
