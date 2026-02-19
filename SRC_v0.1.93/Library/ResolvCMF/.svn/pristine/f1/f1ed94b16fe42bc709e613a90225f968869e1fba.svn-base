using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Resolv.CMF.AccessControl
{
    public interface ISecurableObject : ICMFObject
    {
        /// <summary>
        /// Returns a user-friendly title for display to users when referring 
        /// to the object as a target for assigning permissions. Typically 
        /// this will return the Title property of the object (if it has one), 
        /// but it may be assembled from other properties in implementing classes.
        /// </summary>
        string AclTargetTitle { get; }

        /// <summary>
        /// Gets a list of permissions available for a particular path
        /// </summary>
        /// <param name="path">Specifies which path available permissions should be returned for. 
        /// Path types are numeric flags representing concepts such as Entities of this Type", "Property Values", 
        /// "Children", or "Property Settings"</param>
        /// <returns></returns>
        IList<Permission> GetAclPermissionsAvailable(AclPath path);

        /// <summary>
        /// Gets all available links back to ACL parents, along with information about which path type(s) they support.
        /// </summary>
        /// <param name="path">Specifies which path parent links should be returned for. 
        /// Path types are numeric flags representing concepts such as Entities of this Type", "Property Values", 
        /// "Children", or "Property Settings". The value for pathTypeId is a bitmask of interesting values. Thus -1 
        /// will return ALL Parent ACL links.</param>
        /// <returns></returns>
        IList<AclParentLink> GetAclParentLinks(AclPath path);

        /// <summary>
        /// Gets a bitmask value of all ACL path type IDs available in an 
        /// "upward" direction (i.e. to be inherited by the ACL associated 
        /// with this ISecurableObject). Some of these parent path types may 
        /// not actually provide permissions for *this* object -- they may 
        /// exist only to be inherited by children of this object.
        /// </summary>
        IList<AclPath> AclParentPathTypes { get; }


        /// <summary>
        /// Gets a bitmask value of all ACL path type IDs available in a "downward" 
        /// direction (permissions applied to the ISecurable object that can be 
        /// "inherited" by other objects along the specified paths).
        /// </summary>
        IList<AclPath> AclChildPathTypes { get; }


        /// <summary>
        /// Gets a bitmask value of all parent ACL path type IDs that can be inherited 
        /// to provide permissions for *this* object (rather than paths that may provide 
        /// permissions to other objects *via* this object). 
        /// 
        /// For example, an Entity Class receives permissions from its parent class via the 
        /// "Children of this Object" path, but not from the "Entities of this type" path. 
        /// The Entities of this type path is used by subclasses to inherit a default set 
        /// of permissions to be applied to entity instances using that (sub) class. 
        /// </summary>
        IList<AclPath> AclParentPathTypesEffective { get; }

        /// <summary>
        /// Gets a bitmask value of all ACL path type IDs that provide permissions 
        /// for *this* object, assigned directly to the object's ACL. Along with the 
        /// AclParentPathTypesEffective, this determines the source of permissions 
        /// effective on the object.
        /// </summary>
        IList<AclPath> AclDirectPathTypesEffective { get; }



        /// <summary>
        /// Gets the ACL associated with this object (if any)
        /// </summary>
        Acl Acl { get; set; }

        /// <summary>
        /// Returns TRUE if an ACL can be attached directly to this object
        /// </summary>
        bool AclIsAttachable { get; }

        /// <summary>
        /// Returns TRUE if the link to the ACL is synchronised (saved). FALSE indicates 
        /// that the SecurableObject's AclID field (however it is stored) must be 
        /// saved to storage.
        /// </summary>
        bool AclLinkIsSynchonized { get; }

        /// <summary>
        /// Saves the ACL link. Note that the object must be saved already for 
        /// this method to be called.
        /// </summary>
        /// <returns></returns>
        OperationResult AclLinkSave();

        /// <summary>
        /// Gets or sets the Entity Id EID of the object's owner (a user/role or other Subject-derived entity)
        /// </summary>
        Guid OwnerId { get; set; }

        /// <summary>
        /// Gets or sets a reference to the object's owner (a user/role or other Subject-derived entity)
        /// </summary>
        Subject Owner { get; set; }
    }
}
