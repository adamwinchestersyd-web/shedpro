using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ForeSite.CMF.Entities.Inventory.Parts;
using ForeSite.CMF.Entities.Inventory.Parts.Hardware;
using ForeSite.CMF.Entities.Inventory.Parts.LinearMetal;
using ForeSite.CMF.Entities.Inventory.Parts.SheetMetal;
using ForeSite.Designer.MaterialList;
using ForeSite.Designer.WindCode;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.DataTypes;
using Resolv.CMF.Storage;

namespace ForeSite.CMF.Storage
{
    /// <summary>
    /// Changeover from Lysaght to Stramit Parts
    /// </summary>
    public sealed class FSEngineeringSchemaV7 : StorageSchemaInfo
    {
        public static readonly StorageSchemaIdentifier Identifier = new StorageSchemaIdentifier(FSEngineeringSchema.SchemaName, 7, 7);

        #region Constructor

        public FSEngineeringSchemaV7(bool isActiveVersion)
            : base(Identifier, FSEngineeringSchemaV6.Identifier, isActiveVersion)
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
            // STEP 1: Create Parts for Cyclonic Roof Screws
                


            return OperationResult.Success | OperationResult.DataChanged;
        }

        #endregion
    }
}
