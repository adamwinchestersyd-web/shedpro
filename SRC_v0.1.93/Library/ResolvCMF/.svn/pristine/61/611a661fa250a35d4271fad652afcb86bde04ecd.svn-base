using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Resolv.CMF.Storage.Data;

namespace Resolv.CMF.AccessControl
{
    public class PermissionLibrary : CMFObjectLibrary<Permission, Permission.CMFType, PermissionId>
    {
        public PermissionLibrary(CMFEnvironment environment) 
            : base(environment)
        {
            // Ensure two-way linkage to environment + perform other custom initialisation
            this.Initialize();
        }

        #region CMFObjectLibrary implementation

        protected override CMFObjectLibrary<Permission, Permission.CMFType, PermissionId> DoGetEnvironmentLibrary(CMFEnvironment environment)
        {
            return environment.Permissions;
        }

        protected override OperationResult DoLoadItems(CMFObjectReadArgs args, out IEnumerable<Permission> items)
        {
            // STEP 1: Get references to type and environment
            var environment = this.Environment;
            var cmfType = this.ItemsCMFType;

            // STEP 2: Query storage
                object returnData;
                environment.StorageDevice.Read(
                    environment,
                    cmfType, 
                    null,
                    args,
                    new ReadArgs(
                        cmfType.StorageTable,
                        cmfType.StorageTable.Fields
                    ),
                    environment.StorageDevice.ReadDataHandler_InitMultipleObjects, 
                    out returnData
                );

            // RETURN: Success + Result Data (if possible)
            var returnList = returnData as IList<CMFObject>;
            if (returnList != null)
            {
                var itemsArray = new Permission[returnList.Count];
                for (int i = 0; i < returnList.Count; i++ )
                {
                    itemsArray[i] = returnList[i] as Permission;
                }

                items = itemsArray;
                return OperationResult.Success;
            }

            // RETURN: Failure
            items = null;
            return OperationResult.Failure;

        }

        protected override void DoSetEnvironmentLibrary(CMFEnvironment environment, CMFObjectLibrary<Permission, Permission.CMFType, PermissionId> library)
        {
            environment.Permissions = this;
        }

        public override CMFObjectLibraryBehaviour LibraryBehaviour
        {
            get { return CMFObjectLibraryBehaviour.AuthorativeLibrary; }
        }


        public Permission this[PermissionIdValue id]
        {
            get { return this[id.ToPermissionId(this.System)]; }
        }


        public bool TryGetItem(PermissionIdValue id, out Permission permission)
        {
            return this.TryGetItem(id.ToPermissionId(this.System), out permission);
        }


        #endregion CMFObjectLibrary implementation
    }
}
