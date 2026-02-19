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

namespace ForeSite.CMF.Storage
{
    public class FSSupplierInventorySchemaV5 : StorageSchemaInfo
    {
        public static readonly StorageSchemaIdentifier Identifier = new StorageSchemaIdentifier("FSSupplierInventory", 5, 1);

        #region Constructor

        public FSSupplierInventorySchemaV5(bool isActiveVersion)
            : base(id: Identifier, previousVersionId: FSSupplierInventorySchemaV4.Identifier, isActiveVersion: isActiveVersion)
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
                OperationResult resultBase = base.DoInitialize(environment, status);
                if (!resultBase.IsSuccess())
                    return resultBase;

            // STEP 2: ...
                // Nothing to do. All changes were Lysaght-specific and have been moved to Lysaght schema

            // RETURN: SUCCESS
            return OperationResult.Success | OperationResult.DataChanged;
        }

        #endregion
    }
}