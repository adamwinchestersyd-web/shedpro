using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Resolv.CMF.AccessControl
{
    public interface IAclSubject
    {
        /// <summary>
        /// Returns a list of the immediate parents of the ACL subject. Note 
        /// that this does not recurse up the chain of parents.
        /// </summary>
        IList<IAclSubject> AclSubjectParents { get; }

        /// <summary>
        /// Acl Subjects must be Entities, so they should expose the Entity Id property
        /// </summary>
        Guid Id { get; }

        //CMFIdentifier Identifier { get; }
    }
}
