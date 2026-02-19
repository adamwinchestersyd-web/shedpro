using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ForeSite.CMF.Entities.Inventory.Parts.LinearMetal;
using ForeSite.Designer.MaterialList;
using Resolv.CMF;
using Resolv.CMF.Storage;

namespace ForeSite.CMF.Storage
{
    public sealed class FSEngineeringSchemaV3 : StorageSchemaInfo
    {
        public static readonly StorageSchemaIdentifier Identifier = new StorageSchemaIdentifier(FSEngineeringSchema.SchemaName, 3, 3);

        #region Constructor

        public FSEngineeringSchemaV3(bool isActiveVersion)
            : base(Identifier, FSEngineeringSchemaV2.Identifier, isActiveVersion)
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
            // STEP 1: Update Roll-Top Ridge Cap to use 6150 mm max length
                Flashing rollTopRidgeCap = environment.GetEntityAs<Flashing>(Flashing.EntityType.ENTITYID_RC_RT);
                rollTopRidgeCap.LengthMax = 6150;
                rollTopRidgeCap.Save();

            return OperationResult.Success | OperationResult.DataChanged;
        }

        #endregion
    }
}
