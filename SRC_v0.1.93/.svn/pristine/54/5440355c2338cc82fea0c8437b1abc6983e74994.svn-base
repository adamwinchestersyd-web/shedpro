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
using ForeSite.CMF.Entities.Inventory.SupplierParts;
using ForeSite.CMF.Operations;
using ForeSite.Designer.BuildingModel.Conditions;
using Resolv.CMF;
using Resolv.CMF.Storage;
using Condition = Resolv.CMF.Entities.Conditions.Condition;

namespace ForeSite.CMF.Storage
{
    public class FSSupplierInventorySchemaV2 : StorageSchemaInfo
    {
        public static readonly StorageSchemaIdentifier Identifier = new StorageSchemaIdentifier("FSSupplierInventory", 2, 1);

        #region Constructor

        public FSSupplierInventorySchemaV2(bool isActiveVersion)
            : base(Identifier, FSSupplierInventorySchemaV1.Identifier, isActiveVersion)
        {

        }

        #endregion

        protected override OperationResult DoInitializeMetadata()
        {
            // This schema does not use any additional tables
            return OperationResult.Success;
        }

        #region StorageSchemaInfo Implementation

        protected override OperationResult DoInitialize(CMFEnvironment environment, StorageSchemaStatusInfo status)
        {
            // STEP 1: Call on default initialiser (to initialise tables / indexes etc)
                OperationResult result = base.DoInitialize(environment, status);
                if (!result.IsSuccess())
                    return result;

            // STEP 2: Update/create supplier parts
                // NOTHING TO DO: This contained only Lysaght-related changes, now moved to Lysaght schema

            // RETURN: SUCCESS
            return result;
        }


        #endregion
    }
}