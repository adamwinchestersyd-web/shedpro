using System;
using ForeSite.Designer.BuildingModel.Conditions;
using ForeSite.Designer.MaterialList;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.RSCMFV1;
using Resolv.CMF.Storage;

namespace ForeSite.CMF.Entities.Inventory.SupplierParts
{
    public sealed class GenericSupplierPartVariation : SupplierPartVariation
    {
        #region Constants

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
        public GenericSupplierPartVariation(CMFEnvironment environment, EntityInitArgs args = null)
            : base(environment, environment.Root.Id, EntityType.CMF_CLASSNAME, args)
        {

        }

        #endregion // Constructors


        #region Properties

        #endregion







        #region Entity Type Definition

        public new class EntityType : EntityTypeBase
        {
            #region CMF Constants

            public static readonly Guid CMF_CLASSID = new Guid("1634071C-45C3-4930-B991-EA89EE19A70F");
            public static readonly string CMF_CLASSNAME = "ForeSite.Inventory.GenericSupplierPartVariation";

            #endregion // CMF Constants


            public EntityType(CMFSystem system)
                : base(system)
            {
            }

            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                return new GenericSupplierPartVariation(environment, args);
            }

            protected override string DoGetDefaultClassName()
            {
                return CMF_CLASSNAME;
            }

            #region Storage Initialisation

            protected override OperationResult DoInitializeStorageProperties(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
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
                // STEP 2: Create new objects
                new Class(environment)
                {
                    Id = CMF_CLASSID,
                    Domain = environment.Root,
                    Name = CMF_CLASSNAME,
                    InitialState = ObjectInitState.New,

                    BaseId = SupplierPartVariation.EntityType.CMF_CLASSID,

                    Title = "Generic Part Variation",
                    Description = "Supplier-specific part variation",

                    EntityTypeClass = typeof(EntityType),

                }.Save(new CMFObjectSaveArgs { Depth = ObjectTreeDepth.AllReferenced });


                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStoragePropertySettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                var propertySettings = environment.Properties[SupplierPartVariation.EntityType.PROPID_Conditions].Settings;

                PropertySettings.SetClassPropertySettings(
                    environment,
                    CMF_CLASSID,
                    SupplierPartVariation.EntityType.PROPID_Conditions,
                    propertySettings.Duplicate() as PropertySettings
                );


                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageValueSettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                // STEP 2: Create new objects
                ValueSettings.SetClassValueSettings(
                    environment,
                    CMF_CLASSID,
                    SupplierPartVariation.EntityType.PROPID_Conditions,
                    new EntityValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        IsOptional = false,
                        AllowedClassNamesList = new[]
                        {
                            MetalFinishTypeCondition.EntityType.CMF_CLASSNAME,
                            MetalFinishCondition.EntityType.CMF_CLASSNAME,
                        }
                    }
                );

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            #endregion // Storage Initialisation
        }

        #endregion // Entity Type Implementation

    }
}
