using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Resolv.CMF.Storage.Data;

namespace Resolv.CMF.AccessControl
{
    public class AclPathLibrary : CMFObjectLibrary<AclPath, AclPath.CMFType, AclPathId>
    {
        public AclPathLibrary(CMFEnvironment environment)
            : base(environment)
        {
            // Ensure two-way linkage to environment + perform other custom initialisation
            this.Initialize();
        }

        #region CMFObjectLibrary implementation

        protected override CMFObjectLibrary<AclPath, AclPath.CMFType, AclPathId> DoGetEnvironmentLibrary(CMFEnvironment environment)
        {
            return environment.AclPaths;
        }

        protected override OperationResult DoLoadItems(CMFObjectReadArgs args, out IEnumerable<AclPath> items)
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
                    var itemsArray = new AclPath[returnList.Count];
                    for (int i = 0; i < returnList.Count; i++)
                    {
                        itemsArray[i] = returnList[i] as AclPath;
                    }

                    items = itemsArray;
                    return OperationResult.Success;
                }

            // RETURN: Failure
            items = null;
            return OperationResult.Failure;

        }

        protected override void DoSetEnvironmentLibrary(CMFEnvironment environment, CMFObjectLibrary<AclPath, AclPath.CMFType, AclPathId> library)
        {
            environment.AclPaths = this;
        }

        public override CMFObjectLibraryBehaviour LibraryBehaviour
        {
            get { return CMFObjectLibraryBehaviour.AuthorativeLibrary; }
        }


        /// <summary>
        /// Returns a list of all of the specified paths
        /// </summary>
        /// <param name="aclPathIds"></param>
        /// <returns></returns>
        public IList<AclPath> GetItems(int aclPathIds)
        {
            List<AclPath> result = new List<AclPath>();

            foreach (AclPath path in this.ItemsLoaded)
            {
                if ((path.Id & aclPathIds) == path.Id)
                    result.Add(path);
            }

            return result;
        }

        #endregion CMFObjectLibrary implementation
    }
}
