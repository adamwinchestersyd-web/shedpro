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
using Resolv.CMF.Storage;
using Resolv.Extensions.System;
using Condition = Resolv.CMF.Entities.Conditions.Condition;

namespace ForeSite.CMF.Storage
{
    public class FSSupplierInventorySchemaV4 : StorageSchemaInfo
    {
        public static readonly StorageSchemaIdentifier Identifier = new StorageSchemaIdentifier("FSSupplierInventory", 4, 1);

        #region Constructor

        public FSSupplierInventorySchemaV4(bool isActiveVersion)
            : base(id: Identifier, previousVersionId: FSSupplierInventorySchemaV3.Identifier, isActiveVersion: isActiveVersion)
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

            // STEP 2: Update/create supplier parts
                DoInitialize_FixPartQuantityClasses(environment);

            // RETURN: SUCCESS
            return OperationResult.Success | OperationResult.DataChanged;
        }

        private void DoInitialize_FixPartQuantityClasses(CMFEnvironment environment)
        {
            var rakingBeamLengthClass = environment.Classes.GetItem(RakingBeamLengthQuantity.EntityType.CMF_CLASSID);
            rakingBeamLengthClass.Title = RakingBeamLengthQuantity.C_CLASS_TITLE;
            rakingBeamLengthClass.Save();

            var awningLengthClass = environment.Classes.GetItem(AwningLengthQuantity.EntityType.CMF_CLASSID);
            awningLengthClass.Title = AwningLengthQuantity.C_CLASS_TITLE;
            awningLengthClass.Save();

            var buildingAreaClass = environment.Classes.GetItem(BuildingAreaQuantity.EntityType.CMF_CLASSID);
            buildingAreaClass.Title = BuildingAreaQuantity.C_CLASS_TITLE;
            buildingAreaClass.Save();

            var buildingVolumeClass = environment.Classes.GetItem(BuildingVolumeQuantity.EntityType.CMF_CLASSID);
            buildingVolumeClass.Title = BuildingVolumeQuantity.C_CLASS_TITLE;
            buildingVolumeClass.Save();

            var wallSpanAreaClass = environment.Classes.GetItem(WallSpanAreaQuantity.EntityType.CMF_CLASSID);
            wallSpanAreaClass.Title = WallSpanAreaQuantity.C_CLASS_TITLE;
            wallSpanAreaClass.Save();
        }




        #endregion
    }
}