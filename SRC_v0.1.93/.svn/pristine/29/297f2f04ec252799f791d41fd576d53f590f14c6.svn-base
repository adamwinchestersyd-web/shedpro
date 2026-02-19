using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ForeSite.CMF.Entities.Inventory.Parts.LinearMetal;
using ForeSite.Designer.MaterialList;
using ForeSite.Designer.WindCode;
using Resolv.CMF;
using Resolv.CMF.Schema;
using Resolv.CMF.Storage;

namespace ForeSite.CMF.Storage
{
    public sealed class FSEngineeringSchemaV4 : StorageSchemaInfo
    {
        public static readonly StorageSchemaIdentifier Identifier = new StorageSchemaIdentifier(FSEngineeringSchema.SchemaName, 4, 3);

        #region Constructor

        public FSEngineeringSchemaV4(bool isActiveVersion)
            : base(Identifier, FSEngineeringSchemaV3.Identifier, isActiveVersion)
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
            // STEP 1: Update WindCodeSettings
                this.InitializeEntityType<WindCodeSettings.EntityType>(status, environment, StorageSchemaInitializeArgs.ALL);

            return OperationResult.Success | OperationResult.DataChanged;
        }

        #endregion
    }
}
