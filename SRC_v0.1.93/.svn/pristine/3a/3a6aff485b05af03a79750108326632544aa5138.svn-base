using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Windows;
using ForeSite.CMF.Entities.Inventory.Attributes;
using ForeSite.CMF.Entities.Inventory.Parts;
using ForeSite.CMF.Entities.Inventory.Parts.Hardware;
using ForeSite.CMF.Entities.Inventory.Parts.LinearMetal;
using ForeSite.CMF.Entities.Inventory.Parts.Openings;
using ForeSite.CMF.Entities.Inventory.SupplierParts;
using ForeSite.CMF.Operations;
using ForeSite.Designer.BuildingModel.Conditions;
using ForeSite.Designer.MaterialList.PartUsageQuantities;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Storage;
using Resolv.Extensions.System;
using Condition = Resolv.CMF.Entities.Conditions.Condition;

//namespace ForeSite.CMF.Storage
//{
//    public class FSSupplierInventorySchemaV6 : StorageSchemaInfo
//    {
//        public static readonly StorageSchemaIdentifier Identifier = new StorageSchemaIdentifier("FSSupplierInventory", 6, 1);

//        #region Constructor

//        public FSSupplierInventorySchemaV6(bool isActiveVersion)
//            : base(id: Identifier, previousVersionId: FSSupplierInventorySchemaV5.Identifier, isActiveVersion: isActiveVersion)
//        {

//        }

//        #endregion

//        protected override OperationResult DoInitializeMetadata()
//        {
//            // This schema does not use any additional tables
//            return OperationResult.Success;
//        }



//        #region StorageSchemaInfo Implementation

//        protected override OperationResult DoInitialize(CMFEnvironment environment, StorageSchemaStatusInfo status)
//        {
//            // STEP 1: Call on default initialiser (to initialise tables / indexes etc)
//                OperationResult resultBase = base.DoInitialize(environment, status);
//                if (!resultBase.IsSuccess())
//                    return resultBase;

//            // STEP 2: Update/create supplier parts

//            // RETURN: SUCCESS
//            return OperationResult.Success | OperationResult.DataChanged;
//        }


//        private void DoInitialize_SetLysaghtPricing(CMFEnvironment environment, Guid catalogId, string csvData, string title = null)
//        {
//            // STEP 1: Get reference to catalog (throws exception if not found)
//                SupplierPartsCatalog catalog = environment.GetEntityAs<SupplierPartsCatalog>(catalogId, ObjectDetailLevel.ALL);

//            // STEP 2: Update catalog title
//                if (title != null)
//                {
//                    catalog.Title = title;
//                }

//            // STEP 3: Instantiate and perform operation
//                var operation = new SupplierPricingImportOperation(catalog);
//                operation.CSVContents = csvData;
//                operation.Import(forceImport: false);
//                operation.Apply(saveCatalog: true);
//        }


//        private Entity[] DeletePartAndSupplierParts(SupplierPartsCatalog catalog, Guid masterPartId, bool commitImmediately)
//        {
//            // STEP 1: Validate Args
//                if (catalog == null)
//                {
//                    throw new ArgumentNullException(nameof(catalog));
//                }
                
//            // STEP 2: Get master part
//                Part masterPart = catalog.Environment.GetEntityAs<Part>(masterPartId);

//            // STEP 3: Delete supplier parts and catalog entry
//                Entity[] result = catalog.DeleteSupplierParts(masterPart, commitImmediately);

//            // STEP 4: Delete master part
//                masterPart.Delete(commitImmediately);

//            return result;

//        }

//        #endregion
//    }
//}