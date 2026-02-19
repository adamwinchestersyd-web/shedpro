using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Resolv.CMF.AccessControl
{
    /// <summary>
    /// Describes a link from an ACL back to the "ACL Parents" of the 
    /// ISecurableObject it secures. A Path type ID accompanies each reference
    /// </summary>
    public class AclParentLink
    {
        /// <summary>
        /// Constructor for non-null parent links.
        /// </summary>
        /// <param name="target">A non-null target</param>
        /// <param name="aclPathTypeId"></param>
        public AclParentLink(ISecurableObject target, int aclPathTypeId) 
            : this(target.Environment, target, aclPathTypeId)
        {
            
        }

        /// <summary>
        /// Constructor for all types of parent links (null and non-null)
        /// </summary>
        /// <param name="environment"></param>
        /// <param name="target"></param>
        /// <param name="aclPathTypeId"></param>
        public AclParentLink(CMFEnvironment environment, ISecurableObject target, int aclPathId)
        {
            this.Environment = environment;
            this.Target = target;
            this.AclPathId = aclPathId;
        }

        public CMFEnvironment Environment { get; protected set; }

        public ISecurableObject Target { get; protected set; }

        public int AclPathId { get; protected set; }

        public AclPath AclPath
        {
            get { return this.Environment.AclPaths[new AclPathId(this.Environment.System, this.AclPathId)]; }
        }

    }
}
