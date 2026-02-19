using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Resolv.CMF.AccessControl
{
    public class AclLibrary : CMFObjectLibrary<Acl, Acl.CMFType, AclId>
    {
        public AclLibrary(CMFEnvironment environment) 
            : base(environment)
        {
            // Ensure two-way linkage to environment + perform other custom initialisation
            this.Initialize();
        }

        #region CMFObjectLibrary implementation

        protected override CMFObjectLibrary<Acl, Acl.CMFType, AclId> DoGetEnvironmentLibrary(CMFEnvironment environment)
        {
            return environment.Acls;
        }

        protected override OperationResult DoLoadItems(CMFObjectReadArgs args, out IEnumerable<Acl> items)
        {
            throw new NotSupportedException();
        }

        protected override void DoSetEnvironmentLibrary(CMFEnvironment environment, CMFObjectLibrary<Acl, Acl.CMFType, AclId> library)
        {
            environment.Acls = this;
        }

        public override CMFObjectLibraryBehaviour LibraryBehaviour
        {
            get { return CMFObjectLibraryBehaviour.CachingLibrary; }
        }

        #endregion CMFObjectLibrary implementation
    }
}
