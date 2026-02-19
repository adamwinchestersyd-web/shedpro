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
    public class FSSupplierInventoryDataStramitSchemaV4 : FSSupplierInventoryDataSchemaBase
    {
        public static readonly StorageSchemaIdentifier Identifier = new StorageSchemaIdentifier("FSSupplierInventoryDataStramit", 4, 4);

        #region Constructor

        public FSSupplierInventoryDataStramitSchemaV4(bool isActiveVersion)
            : base(id: Identifier, previousVersionId: FSSupplierInventoryDataStramitSchemaV3.Identifier, isActiveVersion: isActiveVersion)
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
                //Supplier stramitSupplier = environment.GetEntityAs<Supplier>(Supplier.StramitSupplierId);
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

            // STEP 2: Add/modify supplier parts with mappings to master parts
                CMFEnvironment environment = catalog.Environment;

                // 2a) Modify previous 820mm PA door parts and replace with "Special order" part, using Dave's pricing
                {

                    Part paDoor = environment.GetEntityByNameAs<Part>(environment.Root.Id, "Part/PADOOR-STD");

                    //catalog.DeleteSupplierParts(paDoor, true);
                    //SupplierPart paDoorSupplierPart = catalog.AddSupplierPartWithFinishVariations(paDoor, "SPO-PADOOR-820-ZA", 200.0, "SPO-PADOOR-820-X---", 250.0);

                    var paDoorSupplierPart = catalog.GetSupplierPartAs<PADoorSupplierPart>(paDoor);
                    paDoorSupplierPart.PartNumber = "SPO-PADOOR-820...";    // Special Order Part No
                    paDoorSupplierPart.PartTitle = "Standard PA Door: 820mm (Special Order)";

                    foreach (SupplierPartVariation variation in paDoorSupplierPart.VariationsList)
                    {
                        switch (variation.PartNumber.ToUpper())
                        {
                            case "PAD2040820ZA":
                                variation.UnitPrice = 200;
                                variation.PartNumber = "SPO-PADOOR-820-ZA";
                                break;

                            case "PAD2040820X---":
                                variation.UnitPrice = 250;
                                variation.PartNumber = "SPO-PADOOR-820-X---";
                                break;
                        }
                    }

                    paDoorSupplierPart.Save(CMFObjectSaveArgs.SaveAllChildren);
                }

                // 2b) Add 900mm PA door part
                {
                    PADoorPart paDoor = environment.GetEntityAs<PADoorPart>(PADoorPart.WidePADoorId);
                    SupplierPart paDoorSupplierPart = catalog.AddSupplierPartWithFinishVariations(paDoor, "SPO-PADOOR-900-ZA", 200.0, "SPO-PADOOR-900-X---", 250.0);
                    paDoorSupplierPart.PartNumber = "SPO-PADOOR-900...";
                    paDoorSupplierPart.PartTitle = "Wide PA Door: 900mm (Special Order)";
                }

                // 2c) Add 1000mm PA door part
                //{
                //    PADoorPart paDoor = environment.GetEntityAs<PADoorPart>(PADoorPart.AccessiblePADoorId);
                //    SupplierPart paDoorSupplierPart = catalog.AddSupplierPartWithFinishVariations(paDoor, "SPO-PADOOR-1000-ZA", 200.0, "SPO-PADOOR-1000-X---", 250.0);
                //    paDoorSupplierPart.PartNumber = "SPO-PADOOR-1000...";
                //    paDoorSupplierPart.PartTitle = "Disabled Access PA Door: 1000mm (Special Order)";
                //}

            // STEP 4: Save Updated Catalogue
                result = result.CombineLinked(catalog.Save(CMFObjectSaveArgs.SaveAllChildren));

            // RETURN: SUCCESS, if all measurable steps were successful
            return result;
        }


        #endregion
    }
}