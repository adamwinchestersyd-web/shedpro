using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ForeSite.CMF.Entities.Inventory.Parts.LinearMetal;
using ForeSite.Designer.MaterialList;
using ForeSite.Designer.WindCode;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.DataTypes;
using Resolv.CMF.Storage;

namespace ForeSite.CMF.Storage
{
    public sealed class FSEngineeringSchemaV5 : StorageSchemaInfo
    {
        public static readonly StorageSchemaIdentifier Identifier = new StorageSchemaIdentifier(FSEngineeringSchema.SchemaName, 5, 3);

        #region Constructor

        public FSEngineeringSchemaV5(bool isActiveVersion)
            : base(Identifier, FSEngineeringSchemaV4.Identifier, isActiveVersion)
        {
        }

        #endregion



        #region StorageSchemaInfo Implementation

        protected override StorageSchemaStatusInfo DoGetStatus(CMFEnvironment environment)
        {
            StorageSchemaStatusInfo result = base.DoGetStatus(environment);
            return FSEngineeringSchema.GetSchemaStatus(environment, result);        // Further process loaded status information to deduce versions prior to version 3
        }

        protected override OperationResult DoInitializeMetadata()
        {
            // This schema does not use any additional tables
            return OperationResult.Success;
        }

        protected override OperationResult DoInitialize(CMFEnvironment environment, StorageSchemaStatusInfo status)
        {
            // STEP 1: Update maximum shed height in all wind codes
                Class settingsClass = environment.Classes[WindCodeSettings.EntityType.CMF_CLASSID];
                IList<WindCodeSettings> windCodes = environment.Entities.GetEntitiesAs<WindCodeSettings>(environment.Root, settingsClass);

                foreach (WindCodeSettings windCode in windCodes)
                {
                    windCode.MainBuildingHeightConstraints = new NumericRange(ComparisonOperator.GTE, 1000.0, ComparisonOperator.LTE, 6000.0);
                    windCode.Save();
                }

            return OperationResult.Success | OperationResult.DataChanged;
        }

        #endregion
    }
}
