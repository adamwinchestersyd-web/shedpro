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
    public abstract class FSSupplierInventoryDataSchemaBase : StorageSchemaInfo
    {

        #region Constructor

        protected FSSupplierInventoryDataSchemaBase(StorageSchemaIdentifier id, StorageSchemaIdentifier previousVersionId, bool isActiveVersion)
            : base(id, previousVersionId, isActiveVersion)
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

            // STEP 2: Update/Create Base Data (if needed)
                result = result.CombineLinked(DoInitializeBaseData(environment, status));

            // STEP 3: Update/Create Suppliers
                result = result.CombineLinked(DoInitializeSuppliers(environment, status));

            // STEP 4: Update/Create Parts Catalogs
                result = result.CombineLinked(DoInitializeSupplierPartsCatalogs(environment, status));

            // STEP 5: Update/Create Parts Catalogs
                result = result.CombineLinked(DoInitializeDomainPartsCatalogs(environment, status));

            // RETURN: SUCCESS (if all steps succeeded)
            return result;
        }


        protected abstract OperationResult DoInitializeBaseData(CMFEnvironment environment, StorageSchemaStatusInfo status);


        protected abstract OperationResult DoInitializeSuppliers(CMFEnvironment environment, StorageSchemaStatusInfo status);


        protected abstract OperationResult DoInitializeSupplierPartsCatalogs(CMFEnvironment environment, StorageSchemaStatusInfo status);


        protected abstract OperationResult DoInitializeDomainPartsCatalogs(CMFEnvironment environment, StorageSchemaStatusInfo status);


        #endregion
    }
}