using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Resolv.CMF;
using Resolv.CMF.AccessControl;
using Resolv.CMF.Schema;
using Resolv.CMF.Storage;

namespace ForeSite.CMF.AccessControl
{
    public class AclPaths : IStorageInitializer
    {
        public static readonly int OrganizationUsersAclPathIdValue = 0x1000;


        #region Implementation of IStorageInitializer

        public OperationResult InitializeStorage(StorageSchemaIdentifier version, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment, StorageSchemaInitializeArgs args = StorageSchemaInitializeArgs.ALL)
        {
            // STEP 1: ABORT if nothing to do
                if (!args.HasFlag(StorageSchemaInitializeArgs.Instances))
                    return OperationResult.Success;

            // STEP 2: Initialise Object Instances
                var recursiveSaveArgs = new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced };


                new AclPath(environment)
                {
                    Id = OrganizationUsersAclPathIdValue,
                    InitialState = ObjectInitState.New,

                    LabelUp = "User Permissions from Parent Organisation",
                    LabelDown = "User Accounts in this Organisation",
                    Description = "Permissions relating to user accounts in the organisation.",
                }.Save(recursiveSaveArgs);

            // RETURN: SUCCESS + Data Changed
            return OperationResult.Success | OperationResult.DataChanged;
        }

        #endregion
    }
}
