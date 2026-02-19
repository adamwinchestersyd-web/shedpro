using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Resolv.CMF.AccessControl;
using Resolv.CMF.Entities;
using Resolv.CMF.Storage;
using Resolv.CMF.Storage.Data;
using Resolv.Extensions.System;

namespace Resolv.CMF
{
    /// <summary>
    /// Base class for securable objects
    /// </summary>
    public abstract class CMFObjectSecurableBase<TCMFType> : CMFObjectBase<TCMFType>, ISecurableObject
        where TCMFType : CMFObject.CMFTypeBase
    {
        // ACL ID (if supported)
        private Guid _aclId;
        private Acl _acl;

        private bool _aclLinkIsChanged;
        private object _syncRoot = new object();

        protected CMFObjectSecurableBase(CMFEnvironment environment)
            : base(environment)
        {
        }


        public virtual Guid AclId
        {
            get { return _aclId; }
            set 
            { 
                if (SetCachedCMFObjectReferenceAndFlag(ref _aclId, ref _acl, value))
                {
                    FlagAclLinkChanged();
                }
            }
        }

        public virtual string AclTargetTitle
        {
            get
            {
                var titledObject = this as ITitledObject;
                return (titledObject != null) 
                    ? String.Concat(this.GetCMFType().Title, ": ", titledObject.Title)
                    : this.Identifier.ToString();
            }
        }

        /// <summary>
        /// Gets or sets the ACL that this entry belongs to
        /// </summary>
        public virtual Acl Acl
        {
            get
            {
                var result = CMFObject.GetCachedCMFObjectReference(this.Environment.Acls, new AclId(this.System, this._aclId), ref _acl);

                // Ensure that our ACL's Backpointer is populated before returning ACL instance
                if ((result != null) && (result.Target == null))
                    result.Target = this;

                return result;
            }
            set
            {
                if (SetCachedCMFObjectReferenceAndFlag(ref _aclId, ref _acl, value))
                {
                    FlagAclLinkChanged();
                }

                // Ensure that our ACL's Backpointer is populated
                if (value != null)
                    value.Target = this;
            }
        }


        public virtual bool AclIsAttachable
        {
            get
            {
                // Default implementation, check associated CMF type
                var cmfType = this.GetCMFType<CMFTypeSecurableBase>();
                return (cmfType.StorageField_AclId != null);
            }
        }

        public bool AclLinkIsSynchonized
        {
            get { lock (_syncRoot) { return !this._aclLinkIsChanged; } }
        }

        public OperationResult AclLinkSave()
        {
            // Do not save ACL Link if the object is not yet in storage
            if (!this.IsExisting || this.AclLinkIsSynchonized)
                return OperationResult.Success | OperationResult.Cancelled;

            var storageDevice = this.Environment.StorageDevice;
            var result = DoUpdateAclLink(storageDevice);

            if (result.IsSuccess())
                FlagAclLinkSynchronized();

            return result;
        }

        private Guid _ownerId;
        private Subject _owner;

        /// <summary>
        /// Gets or sets the owner of the object (by Id)
        /// </summary>
        public virtual Guid OwnerId
        {
            get { return _ownerId; }
            set { SetCachedNamedCMFObjectReferenceAndFlag(ref _ownerId, value, ref _owner); }
        }

        /// <summary>
        /// Gets or sets the owner of the object
        /// </summary>
        public Subject Owner
        {
            get
            {
                return Entity.GetCachedEntityReference(this.Environment, this._ownerId, ref _owner, ObjectDetailLevel.ALL);
            }
            set { SetCachedNamedCMFObjectReferenceAndFlag(ref this._ownerId, value, ref this._owner); }
        }




        protected virtual void FlagAclLinkChanged()
        {
            lock (_syncRoot)
            {
                this._aclLinkIsChanged = true;    
            }
        }

        protected virtual void FlagAclLinkSynchronized()
        {
            lock (_syncRoot)
            {
                this._aclLinkIsChanged = false;    
            }
        }

        protected override void FlagSynchronized()
        {
            base.FlagSynchronized();
            this.FlagAclLinkSynchronized();
        }

        public override bool IsSynchronized
        {
            get
            {
                return this.AclLinkIsSynchonized && base.IsSynchronized;
            }
        }


        protected virtual OperationResult DoUpdateAclLink(StorageDevice storageDevice)
        {
            var cmfType = this.GetCMFType<CMFObjectSecurableBase<TCMFType>.CMFTypeSecurableBase>();

            return storageDevice.Update(
                this,
                new RowUpdateArgs(
                    cmfType.StorageField_AclId.Table,
                    new FieldValueCollection()
                    {
                        { cmfType.StorageField_AclId, this.AclId }
                    }, 
                    DoGetIdentityFieldValues()
                )
            );
        }

        /// <summary>
        /// Gets a list of permissions available for a particular path
        /// </summary>
        /// <param name="path">Specifies which path available permissions should be returned for. 
        /// Path types are numeric flags representing concepts such as Entities of this Type", "Property Values", 
        /// "Children", or "Property Settings"</param>
        /// <returns></returns>
        public IList<Permission> GetAclPermissionsAvailable(AclPath path)
        {
            List<Permission> result = new List<Permission>();
            this.DoFillAclPermissionsAvailable(result, path);
            return result;
        }

        /// <summary>
        /// Gets all available links back to ACL parents, along with information about which path type(s) they support.
        /// </summary>
        /// <param name="path">Specifies which path parent links should be returned for. 
        /// Path types are numeric flags representing concepts such as Entities of this Type", "Property Values", 
        /// "Children", or "Property Settings". The value for pathTypeId is a bitmask of interesting values. Thus -1 
        /// will return ALL Parent ACL links.</param>
        /// <returns></returns>
        public IList<AclParentLink> GetAclParentLinks(AclPath path)
        {
            List<AclParentLink> result = new List<AclParentLink>();
            this.DoFillAclParentLinks(result, path);
            return result;
        }

        /// <summary>
        /// Returns a list of paths that can be inherited from
        /// </summary>
        public IList<AclPath> AclParentPathTypes { 
            get
            {
                List<AclPath> result = new List<AclPath>();
                AclPath.CMFType cmfType = this.System.CMFTypeOf<AclPath.CMFType>();

                this.DoFillAclParentPaths(result, cmfType);

                // RETURN: A list of ACL Paths supported
                return result;
            } 
        }


        /// <summary>
        /// Returns a list of paths from which permissions will be inherited for 
        /// *this* object (as opposed to inherited on behalf of child/related 
        /// objects)
        /// </summary>
        public IList<AclPath> AclParentPathTypesEffective
        {
            get
            {
                List<AclPath> result = new List<AclPath>();
                AclPath.CMFType cmfType = this.System.CMFTypeOf<AclPath.CMFType>();

                this.DoFillAclParentPathsEffective(result, cmfType);

                // RETURN: A list of ACL Paths supported
                return result;
            }
        }


        /// <summary>
        /// Returns a list of paths that can have permissions assigned to and can 
        /// be inherited by objects that are children (for permission inheritance) 
        /// of this object
        /// </summary>
        public IList<AclPath> AclDirectPathTypesEffective
        {
            get
            {
                List<AclPath> result = new List<AclPath>();
                AclPath.CMFType cmfType = this.System.CMFTypeOf<AclPath.CMFType>();

                this.DoFillAclDirectPaths(result, cmfType);

                // RETURN: A list of ACL Paths supported
                return result;
            }
        }


        /// <summary>
        /// Returns a list of paths that can have permissions assigned to and can 
        /// be inherited by objects that are children (for permission inheritance) 
        /// of this object
        /// </summary>
        public IList<AclPath> AclChildPathTypes
        {
            get
            {
                List<AclPath> result = new List<AclPath>();
                AclPath.CMFType cmfType = this.System.CMFTypeOf<AclPath.CMFType>();

                this.DoFillAclChildPaths(result, cmfType);

                // RETURN: A list of ACL Paths supported
                return result;
            }
        }


        //private IList<AclPath> GetAclPaths(IList<int> aclPathIds)
        //{
        //    // STEP 1: Init vars
        //        var environment = this.Environment;
        //        var result = new AclPath[aclPathIds.Count];

        //    // STEP 2: Load specified Acl Paths (from storage if needed)
        //        for (int i = 0; i < aclPathIds.Count; i++)
        //        {
        //            result[i] = environment.AclPaths[new AclPathId(environment.System, aclPathIds[i])];
        //        }

        //    // RETURN: A list of ACL Paths instances
        //    return result;
        //}

        /// <summary>
        /// Appends items to the collection of available permissions for this object (for the specifed Child ACL Path)
        /// </summary>
        /// <param name="result">Working result (append items to this collection)</param>
        /// <param name="aclPath"></param>
        protected virtual void DoFillAclPermissionsAvailable(List<Permission> result, AclPath aclPath)
        {
            // Common permissions for all objects
            result.Add(this.Environment.Permissions[CMFPermissions.Traverse]);
            result.Add(this.Environment.Permissions[CMFPermissions.Read]);
            result.Add(this.Environment.Permissions[CMFPermissions.Write]);
            result.Add(this.Environment.Permissions[CMFPermissions.Delete]);
            result.Add(this.Environment.Permissions[CMFPermissions.TakeOwnership]);
            result.Add(this.Environment.Permissions[CMFPermissions.Delegate]);
        }

        /// <summary>
        /// Appends items to the collection of links to parents along the specified path. 
        /// </summary>
        /// <param name="result">Working result (append items to this collection)</param>
        /// <param name="aclPath"></param>
        protected virtual void DoFillAclParentLinks(List<AclParentLink> result, AclPath aclPath)
        {
            // DEFAULT IMPLEMENTATION: No Parent Links
        }

        /// <summary>
        /// Appends items to the collection of AclChildPaths supported.
        /// </summary>
        /// <param name="result">Working result (append items to this collection)</param>
        /// <param name="aclPathCMFType">Instance of the AclPath CMF Type for the System that this object instance belongs to. Can be used to access System level "Constants"</param>
        protected virtual void DoFillAclChildPaths(List<AclPath> result, AclPath.CMFType aclPathCMFType)
        {
            // Default implementation. Nothing inheritable
        }

        /// <summary>
        /// Appends items to the collection of AclParentPaths effective on this object (i.e. 
        /// paths that assign permissions applicable to this object, rather than paths that 
        /// pass "through" this object in order to assign permissions that are effective 
        /// on related/child objects)
        /// </summary>
        /// <param name="result">Working result (append items to this collection)</param>
        /// <param name="aclPathCMFType">Instance of the AclPath CMF Type for the System that this object instance belongs to. Can be used to access System level "Constants"</param>
        protected virtual void DoFillAclDirectPaths(List<AclPath> result, AclPath.CMFType aclPathCMFType)
        {
            // Default implementation. All SecurableObjects will use permissions that are assigned directly to them
            result.Add(this.Environment.AclPaths[aclPathCMFType.AclPathId_Object]);
        }
        

        /// <summary>
        /// Appends items to the collection of AclParentPaths supported (i.e. paths that can 
        /// be inherited). 
        /// </summary>
        /// <param name="result">Working result (append items to this collection)</param>
        /// <param name="aclPathCMFType">Instance of the AclPath CMF Type for the System that this object instance belongs to. Can be used to access System level "Constants"</param>
        protected virtual void DoFillAclParentPaths(List<AclPath> result, AclPath.CMFType aclPathCMFType)
        {
            // Default implementation. Nothing inheritable
        }

        /// <summary>
        /// Appends items to the collection of AclParentPaths effective on this object (i.e. 
        /// paths that assign permissions applicable to this object, rather than paths that 
        /// pass "through" thi0s object in order to assign permissions that are effective 
        /// on related/child objects)
        /// </summary>
        /// <param name="result">Working result (append items to this collection)</param>
        /// <param name="aclPathCMFType">Instance of the AclPath CMF Type for the System that this object instance belongs to. Can be used to access System level "Constants"</param>
        protected virtual void DoFillAclParentPathsEffective(List<AclPath> result, AclPath.CMFType aclPathCMFType)
        {
            // Default implementation. Nothing inheritable
        }







        #region CMFObject Implementation

        protected override FieldValueCollection DoGetFieldValues()
        {
            // STEP 1: Call on base method to create FieldValueCollection 
            //         and fill with core properties
                var values = base.DoGetFieldValues();

            // STEP 2: Get reference to this object's CMFType
                var cmfType = this.GetCMFType<CMFTypeSecurableBase>();

            // STEP 3: Add field values specific to this CMF type
                // FIELD: ACL ID
                if (cmfType.StorageField_AclId != null)
                {
                    values.Add(cmfType.StorageField_AclId, this.AclId);    
                }

                // FIELD: Owner ID
                if (cmfType.StorageField_OwnerId != null)
                {
                    values.Add(cmfType.StorageField_OwnerId, this.OwnerId);
                }

            return values;
        }

        protected override OperationResult DoReadProcessData(StorageTableData data, CMFObjectReadArgs args)
        {
            // STEP 1: Read in core fields (ID, Name, Domain, Modified Date)
                OperationResult result = base.DoReadProcessData(data, args);
                if (result.HasFlag(OperationResult.Failure))
                    return result;  

            // STEP 2: Read in values
                var cmfType = this.GetCMFType<CMFTypeSecurableBase>();

                // FIELD: ACL ID 
                if (cmfType.StorageField_AclId != null)
                {
                    this.AclId = data.GetValue(cmfType.StorageField_AclId, Guid.Empty);
                }

                // FIELD: Owner UID
                if (cmfType.StorageField_OwnerId != null)
                {
                    NamedCMFObject.SetCachedNamedCMFObjectReference(
                        ref this._ownerId,
                        Converters.ToGuid(data.GetValue(cmfType.StorageField_OwnerId), User.SystemUserId),
                        ref this._owner
                    );                    
                }

            return OperationResult.Success;
        }

        protected override void DoFillReferencedObjectsInfo(List<CMFObjectReference> referencedObjects, ReferenceInfo filter)
        {
            // STEP 1: Get any objects referenced by base class (and initialise result)
                //base.DoFillReferencedObjectsInfo(referencedObjects); // No implementation in base (abstract) class

            // STEP 2: Add reference to ACL
                var aclReferenceInfo = ReferenceInfo.TargetIsChild | ReferenceInfo.TargetIsSourceDependency;
                if ((aclReferenceInfo & filter) != ReferenceInfo.UNDEFINED)
                {
                    if (this.Acl != null)
                    {
                        referencedObjects.Add(new CMFObjectReference(this, this.Acl, aclReferenceInfo));
                    }
                }
        }

        protected override OperationResult DoInitializeNew(CMFObjectInitArgs args)
        {
            // STEP 1: Delegate to base functionality
                var result = base.DoInitializeNew(args);
                if (!result.IsSuccess())
                    return result;

            // STEP 2: Get reference to this object's CMFType
                var cmfType = this.GetCMFType<CMFTypeSecurableBase>();

            // STEP 3: Initialise Property Values
                if (cmfType.StorageField_OwnerId != null)
                {
                    this._ownerId = this.Environment.CurrentUserId;    
                }

            // RETURN: SUCCESS, or Failure if last step failed
            return result;
        }

        #endregion




        #region CMF Type Base Implementation

        /// <summary>
        /// Abstract class for CMFObjectSecurableBase-derived CMFType 
        /// implementations to inherit from.
        /// Subclasses should inherit from this class to gain access to 
        /// protected members of the CMFObjectSecurableBase class they 
        /// support.
        /// </summary>
        public abstract class CMFTypeSecurableBase : CMFObject.CMFTypeBase
        {
            protected CMFTypeSecurableBase(CMFSystem system)
                : base(system)
            {
                
            }


            /// <summary>
            /// Returns information about the Storage Field used for containing the Id of 
            /// the ACL attached directly to the object instance. May return NULL if the 
            /// class does not support ACLs
            /// </summary>
            public abstract StorageFieldInfo StorageField_AclId { get; }

            /// <summary>
            /// Returns information about the Storage Field used for containing the Id of 
            /// the Object Owner. May return NULL if the class does not support an owner
            /// </summary>
            public abstract StorageFieldInfo StorageField_OwnerId { get; }
        }


        #endregion CMF Type Base Implementation



        #region ICMFCopyable<CMFObject> Support

        protected override void DoFillCopyInstance(CMFObject target, CMFEnvironment targetEnvironment, Extensions.System.CopyDepth depth)
        {
            // STEP 1: Call on base functionality
                base.DoFillCopyInstance(target, targetEnvironment, depth);

            // STEP 2: Get reference to native interface of target
                // An exception will be raised if supplied target is null or of wrong type
                var targetNative = GetFillCopyInstanceAs<CMFObjectSecurableBase<TCMFType>>(target);

            // STEP 3: Copy Properties
                targetNative._aclId = this._aclId;
                
            // STEP 4: Copy references
                targetNative._acl = Converters.CastTo<Acl>(targetEnvironment.GetLocalObjectReference(this._acl), ensureNonNull:false);

        }

        #endregion // ICMFCopyable<CMFObject> Support
    }
}
