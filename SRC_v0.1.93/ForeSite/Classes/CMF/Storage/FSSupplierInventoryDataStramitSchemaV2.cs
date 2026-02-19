using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Windows;
using ForeSite.CMF.Entities;
using ForeSite.CMF.Entities.Inventory.Attributes;
using ForeSite.CMF.Entities.Inventory.Parts;
using ForeSite.CMF.Entities.Inventory.Parts.Floors;
using ForeSite.CMF.Entities.Inventory.Parts.Hardware;
using ForeSite.CMF.Entities.Inventory.Parts.LinearMetal;
using ForeSite.CMF.Entities.Inventory.Parts.Openings;
using ForeSite.CMF.Entities.Inventory.SupplierParts;
using ForeSite.CMF.Operations;
using ForeSite.Designer.BuildingModel.Conditions;
using ForeSite.Designer.MaterialList.PartUsageQuantities;
using ForeSite.Designer.WindCode;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Entities.Location;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.DataTypes;
using Resolv.CMF.Storage;
using Resolv.Extensions.System;
using Condition = Resolv.CMF.Entities.Conditions.Condition;

namespace ForeSite.CMF.Storage
{
    public class FSSupplierInventoryDataStramitSchemaV2 : FSSupplierInventoryDataSchemaBase
    {
        public static readonly StorageSchemaIdentifier Identifier = new StorageSchemaIdentifier("FSSupplierInventoryDataStramit", 2, 2);

        #region Constructor

        public FSSupplierInventoryDataStramitSchemaV2(bool isActiveVersion)
            : base(id: Identifier, previousVersionId: FSSupplierInventoryDataStramitSchemaV1.Identifier, isActiveVersion: isActiveVersion)
        {

        }

        #endregion


        protected override OperationResult DoInitializeMetadata()
        {
            // This schema does not use any additional tables
            return OperationResult.Success;
        }


        #region StorageSchemaInfo Implementation

        protected override OperationResult DoInitializeBaseData(CMFEnvironment environment, StorageSchemaStatusInfo status)
        {
            // Nothing to do
            return OperationResult.Success;
        }

        protected override OperationResult DoInitializeSuppliers(CMFEnvironment environment, StorageSchemaStatusInfo status)
        {
            // Nothing to do
            return OperationResult.Success;
        }


        protected override OperationResult DoInitializeSupplierPartsCatalogs(CMFEnvironment environment, StorageSchemaStatusInfo status)
        {
            // Initialise Variables
                OperationResult result = OperationResult.Success;

            // STEP 1: Supplier Data
                Supplier stramitSupplier = environment.GetEntityAs<Supplier>(Supplier.StramitSupplierId);
                SupplierPartsCatalog stramitCatalog = environment.GetEntityAs<SupplierPartsCatalog>(SupplierPartsCatalog.StramitCatalogId, ObjectDetailLevel.ALL);

                DoUpdatePADoors(stramitCatalog);

            // RETURN: SUCCESS (if all steps succeeded)
            return result;
        }

        protected override OperationResult DoInitializeDomainPartsCatalogs(CMFEnvironment environment, StorageSchemaStatusInfo status)
        {
            // Nothing to do
            return OperationResult.Success;
        }



        private static OperationResult DoUpdatePADoors(SupplierPartsCatalog catalog)
        {
            // Initialise Variables + Validate Arguments
                OperationResult result = OperationResult.Success;

                if (catalog == null)
                {
                    throw new ArgumentNullException("catalog");
                }

            // STEP 1: Blank existing Supplier Parts
                //catalog.Content.DeleteValues();
                //result = result.CombineLinked(catalog.Save(CMFObjectSaveArgs.SaveAllChildren));

            // STEP 2: Add new supplier parts with mappings to master parts
                CMFEnvironment environment = catalog.Environment;
                Part paDoor = environment.GetEntityByNameAs<Part>(environment.Root.Id, "Part/PADOOR-STD");
                SupplierPart paDoorSupplierPart = catalog.AddSupplierPartWithFinishVariations(paDoor, "PAD2040820ZA", 277.00, "PAD2040820X---", 231.23);
                paDoorSupplierPart.PartNumber = "PAD2040820...";
                paDoorSupplierPart.PartTitle = "Personal Access Door: Standard (820mm)";

            // STEP 3: Update catalogue basic properties
                // catalog.Title = "Allview Windows and Doors: Windows and Sliding Doors (Feb 2018)";

            // STEP 4: Save Updated Catalogue
                result = result.CombineLinked(catalog.Save(CMFObjectSaveArgs.SaveAllChildren));

            // RETURN: SUCCESS, if all measurable steps were successful
            return result;
        }


        #endregion
    }
}