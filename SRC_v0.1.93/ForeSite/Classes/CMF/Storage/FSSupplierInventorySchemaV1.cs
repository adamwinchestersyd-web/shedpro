using System.Collections.Generic;
using System.Linq;
using System.Text;
using ForeSite.CMF.Entities.Inventory.Attributes;
using ForeSite.CMF.Entities.Inventory.Parts;
using ForeSite.CMF.Entities.Inventory.Parts.Floors;
using ForeSite.CMF.Entities.Inventory.Parts.Hardware;
using ForeSite.CMF.Entities.Inventory.Parts.LinearMetal;
using ForeSite.CMF.Entities.Inventory.Parts.Openings;
using ForeSite.CMF.Entities.Inventory.Parts.SheetMetal;
using ForeSite.CMF.Entities.Inventory.SupplierParts;
using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.BuildingModel.Conditions;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.ValueTypes;
using Resolv.CMF.Storage;
using Attribute = System.Attribute;

// Disable Obselete Warnings - this file is full of obsolute method usages for schema initialisation
// (612: Obsolete without message, 618: Obsolete with message)
#pragma warning disable 612, 618

namespace ForeSite.CMF.Storage
{
    public sealed class FSSupplierInventorySchemaV1 : StorageSchemaInfo
    {
        public static readonly StorageSchemaIdentifier Identifier = new StorageSchemaIdentifier("FSSupplierInventory", 1, 1);

        #region Constructor

        public FSSupplierInventorySchemaV1(bool isActiveVersion)
            : base(Identifier, StorageSchemaIdentifier.Empty, isActiveVersion)
        {

        }

        #endregion


        #region StorageSchemaInfo Implementation

        protected override OperationResult DoInitializeMetadata()
        {
            // This schema does not use any additional tables
            return OperationResult.Success;
        }


        protected override OperationResult DoInitialize(CMFEnvironment environment, StorageSchemaStatusInfo status)
        {
            // STEP 1: Call on default initialiser (to initialise tables / indexes etc)
                OperationResult resultBase = base.DoInitialize(environment, status);
                if (!resultBase.IsSuccess())
                    return resultBase;

            // STEP 2: Initialise Inventory Parts Classes
                InitializeEntityType<Supplier.EntityType>(status, environment, StorageSchemaInitializeArgs.SchemaObjects);
                InitializeEntityType<SupplierPartsCatalog.EntityType>(status, environment, StorageSchemaInitializeArgs.SchemaObjects);
                InitializeEntityType<SupplierPart.EntityType>(status, environment, StorageSchemaInitializeArgs.SchemaObjects);
                InitializeEntityType<SupplierPartVariation.EntityType>(status, environment, StorageSchemaInitializeArgs.SchemaObjects);

                InitializeEntityType<SupplierPartsCollection.EntityType>(status, environment, StorageSchemaInitializeArgs.SchemaObjects);

                    // Supplier Part Implementations
                    InitializeEntityType<GenericSupplierPart.EntityType>(status, environment, StorageSchemaInitializeArgs.SchemaObjects);
                    InitializeEntityType<RadDriveSupplierPart.EntityType>(status, environment, StorageSchemaInitializeArgs.SchemaObjects);
                    InitializeEntityType<OpeningSupplierPart.EntityType>(status, environment, StorageSchemaInitializeArgs.SchemaObjects);
                        InitializeEntityType<RadSupplierPart.EntityType>(status, environment, StorageSchemaInitializeArgs.SchemaObjects);
                        InitializeEntityType<FixedOpeningSupplierPart.EntityType>(status, environment, StorageSchemaInitializeArgs.SchemaObjects);
                            InitializeEntityType<PADoorSupplierPart.EntityType>(status, environment, StorageSchemaInitializeArgs.SchemaObjects);
                            InitializeEntityType<WindowSupplierPart.EntityType>(status, environment, StorageSchemaInitializeArgs.SchemaObjects);
                            InitializeEntityType<SlidingGlassDoorSupplierPart.EntityType>(status, environment, StorageSchemaInitializeArgs.SchemaObjects);

                    InitializeEntityType<FloorSupplierPart.EntityType>(status, environment, StorageSchemaInitializeArgs.SchemaObjects);
                        InitializeEntityType<SlabFloorSupplierPart.EntityType>(status, environment, StorageSchemaInitializeArgs.SchemaObjects);
                        InitializeEntityType<FootingsFloorSupplierPart.EntityType>(status, environment, StorageSchemaInitializeArgs.SchemaObjects);

                    // Supplier Part Variation Implementations
                    InitializeEntityType<GenericSupplierPartVariation.EntityType>(status, environment, StorageSchemaInitializeArgs.SchemaObjects);
                    InitializeEntityType<OpeningSupplierPartVariation.EntityType>(status, environment, StorageSchemaInitializeArgs.SchemaObjects);
                    InitializeEntityType<RadSupplierPartVariation.EntityType>(status, environment, StorageSchemaInitializeArgs.SchemaObjects);

                InitializeEntityType<Supplier.EntityType>(status, environment, StorageSchemaInitializeArgs.PropertySettings | StorageSchemaInitializeArgs.ValueSettings);
                InitializeEntityType<SupplierPartsCatalog.EntityType>(status, environment, StorageSchemaInitializeArgs.PropertySettings | StorageSchemaInitializeArgs.ValueSettings);
                InitializeEntityType<SupplierPart.EntityType>(status, environment, StorageSchemaInitializeArgs.PropertySettings | StorageSchemaInitializeArgs.ValueSettings);
                InitializeEntityType<SupplierPartVariation.EntityType>(status, environment, StorageSchemaInitializeArgs.PropertySettings | StorageSchemaInitializeArgs.ValueSettings);

                InitializeEntityType<SupplierPartsCollection.EntityType>(status, environment, StorageSchemaInitializeArgs.PropertySettings | StorageSchemaInitializeArgs.ValueSettings);

                InitializeEntityType<SupplierPartsCatalogLink.EntityType>(status, environment);
                InitializeEntityType<DomainPartsCatalog.EntityType>(status, environment, StorageSchemaInitializeArgs.ALL &~ StorageSchemaInitializeArgs.Instances);

                // Supplier Part Implementations
                InitializeEntityType<GenericSupplierPart.EntityType>(status, environment, StorageSchemaInitializeArgs.PropertySettings | StorageSchemaInitializeArgs.ValueSettings);
                InitializeEntityType<RadDriveSupplierPart.EntityType>(status, environment, StorageSchemaInitializeArgs.PropertySettings | StorageSchemaInitializeArgs.ValueSettings);
                InitializeEntityType<OpeningSupplierPart.EntityType>(status, environment, StorageSchemaInitializeArgs.PropertySettings | StorageSchemaInitializeArgs.ValueSettings);
                    InitializeEntityType<RadSupplierPart.EntityType>(status, environment, StorageSchemaInitializeArgs.PropertySettings | StorageSchemaInitializeArgs.ValueSettings);
                    InitializeEntityType<FixedOpeningSupplierPart.EntityType>(status, environment, StorageSchemaInitializeArgs.PropertySettings | StorageSchemaInitializeArgs.ValueSettings);
                        InitializeEntityType<PADoorSupplierPart.EntityType>(status, environment, StorageSchemaInitializeArgs.PropertySettings | StorageSchemaInitializeArgs.ValueSettings);
                        InitializeEntityType<WindowSupplierPart.EntityType>(status, environment, StorageSchemaInitializeArgs.PropertySettings | StorageSchemaInitializeArgs.ValueSettings);
                        InitializeEntityType<SlidingGlassDoorSupplierPart.EntityType>(status, environment, StorageSchemaInitializeArgs.PropertySettings | StorageSchemaInitializeArgs.ValueSettings);

                InitializeEntityType<FloorSupplierPart.EntityType>(status, environment, StorageSchemaInitializeArgs.PropertySettings | StorageSchemaInitializeArgs.ValueSettings);
                    InitializeEntityType<SlabFloorSupplierPart.EntityType>(status, environment, StorageSchemaInitializeArgs.PropertySettings | StorageSchemaInitializeArgs.ValueSettings);
                    InitializeEntityType<FootingsFloorSupplierPart.EntityType>(status, environment, StorageSchemaInitializeArgs.PropertySettings | StorageSchemaInitializeArgs.ValueSettings);

                // Supplier Part Variation Implementations
                InitializeEntityType<GenericSupplierPartVariation.EntityType>(status, environment, StorageSchemaInitializeArgs.PropertySettings | StorageSchemaInitializeArgs.ValueSettings);
                InitializeEntityType<OpeningSupplierPartVariation.EntityType>(status, environment, StorageSchemaInitializeArgs.PropertySettings | StorageSchemaInitializeArgs.ValueSettings);
                InitializeEntityType<RadSupplierPartVariation.EntityType>(status, environment, StorageSchemaInitializeArgs.PropertySettings | StorageSchemaInitializeArgs.ValueSettings);


                // CREATE BASE DATA
                InitializeEntityType<SupplierPartsCatalog.EntityType>(status, environment, StorageSchemaInitializeArgs.Instances);
                InitializeEntityType<DomainPartsCatalog.EntityType>(status, environment, StorageSchemaInitializeArgs.Instances);




            // RETURN: SUCCESS
            return OperationResult.Success | OperationResult.DataChanged;
        }

        #endregion
    }
}

// Restore Obsolete Warnings
// (612: Obsolete without message, 618: Obsolete with message)
#pragma warning restore 612, 618 