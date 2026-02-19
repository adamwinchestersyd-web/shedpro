using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using Resolv.CMF.Entities;
using Resolv.CMF.Entities.Contact;

namespace Resolv.CMF.AccessControl
{
    #region Supporting Types


    public sealed class EffectivePermissionsSet
    {
        internal EffectivePermissionsSet(int[] permissionsGranted, int[] permissionsDenied, int[] permissionsEffective, IEnumerable<EffectivePermissionsKey> sources)
        {
            this.PermissionsGranted = permissionsGranted;
            this.PermissionsDenied = permissionsDenied;
            this.PermissionsEffective = permissionsEffective;

            //var permissionsDeniedCopy = new int[permissionsDenied.Length];
            //Array.Copy(permissionsDenied, permissionsDeniedCopy, permissionsDenied.Length);
            //this.PermissionsDenied = permissionsDeniedCopy;

            // Convert hashtable of unique Target/Subject/AclPath combinations to unique collection of targets
            this.Sources = new HashSet<CMFIdentifier>();
            foreach (var source in sources)
            {
                this.Sources.Add(source.TargetId);
            }
        }


        internal EffectivePermissionsSet(int[] permissionsGranted, int[] permissionsDenied, IEnumerable<EffectivePermissionsKey> sources) 
            : this(permissionsGranted, permissionsDenied, null, sources)
        {
            var permissionsEffective = new int[permissionsGranted.Length];
            Array.Copy(permissionsGranted, permissionsEffective, permissionsGranted.Length);

            Permission.MergePermissionsMasks(permissionsEffective, this.PermissionsDenied, MergePermissionsOperationType.SubtractPermissions);
            this.PermissionsEffective = permissionsEffective;
        }




        public int[] PermissionsGranted { get; private set; }
        public int[] PermissionsDenied { get; private set; }

        public int[] PermissionsEffective { get; private set; }


        public HashSet<CMFIdentifier> Sources { get; private set; }

        public bool IsStale { get; set; }


    }

    public struct EffectivePermissionsKey : IEquatable<EffectivePermissionsKey>
    {
        public EffectivePermissionsKey(ISecurableObject target, IAclSubject subject, int targetPathIdsFilter, int parentPathIdsFilter)
            : this()
        {
            if (target == null)
                throw new ArgumentNullException("target");

            if (subject == null)
                throw new ArgumentNullException("subject");

            this.Target = target;
            this.TargetId = target.Identifier;

            this.Subject = subject;
            this.SubjectId = subject.Id;

            this.TargetPathIdsFilter = targetPathIdsFilter;
            this.ParentPathIdsFilter = parentPathIdsFilter;
        }

        public ISecurableObject Target { get; private set; }
        public CMFIdentifier TargetId { get; private set; }


        public IAclSubject Subject { get; private set; }
        public Guid SubjectId { get; private set; }

        public int TargetPathIdsFilter { get; private set; }
        public int ParentPathIdsFilter { get; private set; }




        #region Implementation of IEquatable<CacheKey>

        public bool Equals(EffectivePermissionsKey other)
        {
            return 
                Equals(other.TargetId, TargetId)
                && other.SubjectId == SubjectId
                && other.TargetPathIdsFilter == TargetPathIdsFilter 
                && other.ParentPathIdsFilter == ParentPathIdsFilter;
        }


        public override bool Equals(object obj)
        {
            if (ReferenceEquals(null, obj)) return false;
            if (obj.GetType() != typeof (EffectivePermissionsKey)) return false;
            return Equals((EffectivePermissionsKey) obj);
        }

        #endregion

        public override int GetHashCode()
        {
            unchecked
            {
                int result = (TargetId != null ? TargetId.GetHashCode() : 0);
                result = (result*397) ^ SubjectId.GetHashCode();
                result = (result*397) ^ TargetPathIdsFilter;
                result = (result*397) ^ ParentPathIdsFilter;
                return result;
            }
        }
    }

    //public sealed class EffectivePermissionsCollection
    //{
    //    public EffectivePermissionsCollection(EffectivePermissionsKey targetInfo)
    //    {
    //        this.TargetInfo = targetInfo;
    //        this.InheritedPermissions = new List<EffectivePermissionsCollection>();
    //    }

    //    public int ParentLevel { get; set; }

    //    public EffectivePermissionsKey TargetInfo { get; private set; }

    //    public EffectivePermissionsSet DirectPermissions { get; set; }

    //    public EffectivePermissionsSet EffectivePermissions { get; set; }

    //    public List<EffectivePermissionsCollection> InheritedPermissions { get; private set; }

    //}


    public sealed class PermissionsModelItem
    {
        public PermissionsModelItem(ISecurableObject target, IAclSubject subject, int parentLevel)
        {
            this.Target = target;
            this.Subject = subject;

            this.TargetAclPathsFilter = -1;
            this.InheritedAclPathsFilter = -1;

            this.ParentLevel = parentLevel;

            this.TargetAclEntries = new List<AclEntry>();
            this.InheritedPermissions = new List<PermissionsModelItem>();
        }

        /// <summary>
        /// Specifies which ACL paths were filtered out
        /// </summary>
        public int TargetAclPathsFilter { get; set; }

        public int InheritedAclPathsFilter { get; set; }

        public int ParentLevel { get; private set; }

        public ISecurableObject Target { get; private set; }

        public IAclSubject Subject { get; private set; }

        /// <summary>
        /// Gets a user-friendly title for the object
        /// </summary>
        public string TargetTitle
        {
            get 
            { 
                var titledObject = this.Target as ITitledObject;
                var namedObject = this.Target as NamedCMFObject;

                string name = (namedObject != null)
                                  ? String.Concat(namedObject.GetType().Name, " \"", namedObject.Name, "\"")
                                  : this.Target.Identifier.ToString();

                if (titledObject != null)
                    return String.Concat(new string[] { "\"", titledObject.Title, "\" (", name, ")" });

                if (namedObject != null)
                    return name;

                if (this.Target != null)
                    return String.Concat(this.Target.GetType().Name, " {", this.Target.Identifier, "}");

                return "(NONE)";
            }
        }

        public string SubjectTitle
        {
            get
            {
                var titledObject = this.Subject as ITitledObject;
                if (titledObject != null) 
                    return titledObject.Title;

                if (this.Subject != null)
                    return String.Concat("Subject ", this.Subject.Id.ToString());

                return "(NONE)";
            }
        }

        /// <summary>
        /// Acl entries applied directly to the target, which assign permissions to 
        /// the specified subject
        /// </summary>
        public IList<AclEntry> TargetAclEntries { get; private set; }


        /// <summary>
        /// SecurableObjects that the target inherits permissions from
        /// </summary>
        public List<PermissionsModelItem> InheritedPermissions { get; private set; }
    }

    #endregion // Supporting Types




    /// <summary>
    /// Caching library of effective permissions
    /// </summary>
    public sealed class EffectivePermissionsLibrary
    {
        /// <summary>
        /// Cache items by cache key (target/subject/path id filters)
        /// </summary>
        private Dictionary<EffectivePermissionsKey, EffectivePermissionsSet> _cacheItems;

        /// <summary>
        /// Groups cache items by the CMF objects whose ACLs (or chains of 
        /// inheritence) contributed to the effective permissions in the cache items.
        /// </summary>
        private Dictionary<CMFIdentifier, HashSet<EffectivePermissionsSet>> _cacheItemsBySources;


        private CMFEnvironment _environment;


        public EffectivePermissionsLibrary(CMFEnvironment environment)
        {
            this.Environment = environment;

            _cacheItems = new Dictionary<EffectivePermissionsKey, EffectivePermissionsSet>();
            _cacheItemsBySources = new Dictionary<CMFIdentifier, HashSet<EffectivePermissionsSet>>();
        }


        
        public CMFEnvironment Environment
        {
            get { return _environment; }
            set
            {
                if (_environment == value)
                    return;
                
                _environment = value;

                _environment.ObjectWrite += new CMFObjectWriteEventHandler(OnEnvironmentObjectWrite);
            }
        }




        void OnEnvironmentObjectWrite(CMFObject sender, CMFObjectWriteArgs e)
        {
            // STEP 1: Determine source that has been changed - either directly, or by 
            //         having its ACL changed
                ISecurableObject source = e.SourceObject as ISecurableObject;
                if (source == null)
                {
                    var sourceAcl = e.SourceObject as Acl;
                    if (sourceAcl == null)
                        return;

                    source = sourceAcl.Target;
                    if (source == null)
                        return;
                }

            // STEP 2: Determine whether any cache items relate to the specified source
                var sourceId = source.Identifier;
                HashSet<EffectivePermissionsSet> sourceCacheItems;
                if (!_cacheItemsBySources.TryGetValue(sourceId, out sourceCacheItems))
                    return;

            // STEP 3: Invalidate all affected cache items
                var sourceCacheItemsList = sourceCacheItems.ToArray();
                foreach (var cacheItem in sourceCacheItemsList)
                {
                    cacheItem.IsStale = true;
                }
        }


        private void RegisterCacheItem(EffectivePermissionsKey key, EffectivePermissionsSet item)
        {
            // STEP 1: Determine whether cache item is existing
                EffectivePermissionsSet itemExisting;
                if (this._cacheItems.TryGetValue(key, out itemExisting))
                {
                    // Cache item is existing. Determine if any sources referred to 
                    // from the existing cache item no longer apply
                    itemExisting.Sources.ExceptWith(item.Sources);
                    foreach (var source in itemExisting.Sources)
                    {
                        HashSet<EffectivePermissionsSet> sourceCacheItems;
                        if (this._cacheItemsBySources.TryGetValue(source, out sourceCacheItems))
                        {
                            sourceCacheItems.Remove(itemExisting);
                        }
                    }
                }


            // STEP 2: Add / replace item in cache
                this._cacheItems[key] = item;

            // STEP 3: Update _cacheItemsBySources index
                foreach (var source in item.Sources)
                {
                    HashSet<EffectivePermissionsSet> sourceCacheItems;
                    if (!this._cacheItemsBySources.TryGetValue(source, out sourceCacheItems))
                    {
                        sourceCacheItems = new HashSet<EffectivePermissionsSet>();
                        this._cacheItemsBySources.Add(source, sourceCacheItems);
                    }

                    sourceCacheItems.Add(item);
                }

        }






        #region Combined Permissions Calculation


        // Not required since System User permissions are populated dynamically based on applicable permissions
        //private PermissionSet _fullPermissions;
        //private PermissionSet FullPermissions
        //{
        //    get {
        //        return  _fullPermissions 
        //                ?? 
        //                (_fullPermissions = new PermissionSet(this.Environment, this.Environment.Permissions.Items, freeze:true));
        //    }
        //}



        /// <summary>
        /// Returns the effective permissions on the specified target for the specified subject (user/role/group). 
        /// Note that these are *only* permissions that pertain to the specified target - not permissions that 
        /// may be inherited from the target by other objects.
        /// </summary>
        /// <param name="target"></param>
        /// <param name="subject"></param>
        /// <param name="forceRefresh">If set to TRUE then the cache will not be read. Any results calculated will be added to the cache however</param>
        /// <returns></returns>
        public PermissionSet GetEffectivePermissions(ISecurableObject target, IAclSubject subject, bool forceRefresh = false)
        {
            // ABORT if target is null
                if (target == null || subject == null)
                    return new PermissionSet(this.Environment) { IsFrozen = true };

            // STEP 1: Determine path filters for "effective" permissions
                int parentPathIdsFilter = AclPath.GetPathIds(target.AclParentPathTypesEffective);   // Ignore parent paths that do not provide permissions for the target
                int targetPathIdsFilter = AclPath.GetPathIds(target.AclDirectPathTypesEffective);   // Ignore paths that only provide permissions for children

            // STEP 2: Delegate to implementation method
                return DoGetCombinedPermissions(target, subject, targetPathIdsFilter, parentPathIdsFilter);
        }




        /// <summary>
        /// Returns the combined permissions on the specified target for the specified subject (user/role/group). 
        /// These are permissions that are available either to the specified target, or to be inherited from the 
        /// specified target via the paths indicated.
        /// </summary>
        /// <param name="target"></param>
        /// <param name="subject"></param>
        /// <param name="originPathIdsFilter">Master Path IDs filter. Use this to limit the paths queried from the origin (target) all the way up the chain(s) of inheritance</param>
        /// <param name="forceRefresh">If set to TRUE then the cache will not be read. Any results calculated will be added to the cache however</param>
        /// <returns></returns>
        public PermissionSet GetCombinedPermissions(ISecurableObject target, IAclSubject subject, int originPathIdsFilter = -1, bool forceRefresh = false)
        {
            // ABORT if target is null
                if (target == null || subject == null)
                    return new PermissionSet(this.Environment) { IsFrozen = true };

            // STEP 1: Delegate to implementation method
                return DoGetCombinedPermissions(target, subject, originPathIdsFilter, originPathIdsFilter, forceRefresh);
        }


        /// <summary>
        /// Fills the specified result array with all permissions available
        /// </summary>
        /// <param name="target"></param>
        /// <param name="pathIdsFilter"></param>
        /// <param name="result"></param>
        private void DoFillPermissionsAvailable(ISecurableObject target, int pathIdsFilter, int[] result)
        {
            foreach (AclPath path in this.Environment.AclPaths.GetItems(pathIdsFilter))
            {
                foreach (var permission in target.GetAclPermissionsAvailable(path))
                {
                    permission.SetInPermissionMask(result, true);
                }
            }
        }        




        public PermissionsModelItem GetPermissionsModel(ISecurableObject target, IAclSubject subject, int originPathIdsFilter = -1)
        {
            if (target == null)
                throw new ArgumentNullException("target");

            int parentPathIdsFilter = AclPath.GetPathIds(target.AclParentPathTypesEffective) & originPathIdsFilter;   // Ignore parent paths that do not provide permissions for the target
            int targetPathIdsFilter = AclPath.GetPathIds(target.AclDirectPathTypesEffective) & originPathIdsFilter;   // Ignore paths that only provide permissions for children

            var modelItem = new PermissionsModelItem(target, subject, 0)
                                {
                                    TargetAclPathsFilter = targetPathIdsFilter,
                                    InheritedAclPathsFilter = parentPathIdsFilter
                                };

            var effectivePermissions = DoGetCombinedPermissions(target, subject, targetPathIdsFilter, parentPathIdsFilter, forceRefresh: true, targetPermissionsModel: modelItem);

            return modelItem;
        }



        /// <summary>
        /// Returns the effective permissions on the specified target for the specified 
        /// paths. Specify -1 to get permissions for all paths.
        /// </summary>
        /// <param name="target"></param>
        /// <param name="subject"></param>
        /// <param name="targetPathIdsFilter">Specifies which paths permissions applied directly to the target will be taken from</param>
        /// <param name="parentPathIdsFilter">Specifies which paths permissions inherited from parents will be taken from</param>
        /// <param name="forceRefresh">If set to TRUE then the cache will not be read. Any results calculated will be added to the cache however</param>
        /// <returns></returns>
        private PermissionSet DoGetCombinedPermissions(ISecurableObject target, IAclSubject subject, int targetPathIdsFilter, int parentPathIdsFilter, bool forceRefresh = false, PermissionsModelItem targetPermissionsModel = null)
        {
            // STEP 1: ABORT if target or subjects are null
                if (target == null || subject == null)
                    return new PermissionSet(this.Environment) { IsFrozen = true };

            // STEP 2: Initialise working variables
                // 2a) Result permissions array (to be converted to PermissionSet in final step)
                int[] result;

                // 2b) If we are documenting the whole hierarchy of permissions 
                //     (modelling) then we will calculate all permissions from scratch.
                if (targetPermissionsModel != null)
                {
                    forceRefresh = true;
                }


            // STEP 3: Fill collection of granted permissions
                if (subject.Id == User.SystemUserId)
                {
                    // OPTION 3a: Handling of built-in System account
                    result = AclEntry.InitializePermissionsMask();
                    DoFillPermissionsAvailable(target, targetPathIdsFilter, result);
                }
                else
                {
                    // OPTION 3b: Default Handling
                    var cacheKey = new EffectivePermissionsKey(target, subject, targetPathIdsFilter, parentPathIdsFilter);
                    EffectivePermissionsSet cacheItem = DoGetCombinedPermissions(cacheKey, targetsProcessed: null, subjectHierarchy: null, forceRefresh: forceRefresh, targetPermissionsModel: targetPermissionsModel);
                    result = cacheItem.PermissionsEffective;
                }

            // RETURN: Result converted to dictionary of permissions
            return new PermissionSet(target.Environment, result);
        }


        /// <summary>
        /// Gets combined permissions matching the parameters in the specified CacheKey - 
        /// fetching from the cache if possible/allowed.
        /// </summary>
        /// <param name="targetInfo"></param>
        /// <param name="targetsProcessed"></param>
        /// <param name="subjectHierarchy"></param>
        /// <param name="forceRefresh"></param>
        /// <returns></returns>
        private EffectivePermissionsSet DoGetCombinedPermissions(EffectivePermissionsKey targetInfo, HashSet<EffectivePermissionsKey> targetsProcessed, IList<IAclSubject> subjectHierarchy, bool forceRefresh, PermissionsModelItem targetPermissionsModel = null)
        {
            // DEBUG CODE:
            //if (targetInfo.SubjectId == Role.CreatorOwnerRoleId)
            //{
            //    Debug.Print("Creator/Owner Check");
            //}

            //if (targetInfo.Target is Resolv.CMF.Schema.Class)
            //{
            //    Debug.Print("Class Permissions");
            //}


            // STEP 1: ABORT if nothing to do
                // Perform recursion tracking
                if (targetsProcessed == null)
                {
                    targetsProcessed = new HashSet<EffectivePermissionsKey>();
                } 
                else if (targetsProcessed.Contains(targetInfo))
                {
                    return null;
                }
                targetsProcessed.Add(targetInfo);




            // STEP 2: Initialise result and working variables
                // 2a) Result
                EffectivePermissionsSet cacheItem;

                // 2b) If we are documenting the whole hierarchy of permissions 
                //     (modelling) then we will calculate all permissions from 
                //     scratch 
                if (targetPermissionsModel != null)
                {
                    forceRefresh = true;
                }

            // STEP 3: Fetch result from cache if allowed, or re-calculate from scratch
                if (forceRefresh || !this._cacheItems.TryGetValue(targetInfo, out cacheItem) || cacheItem.IsStale)
                {
                    // Result is not cached (or is stale). Calculate it fromn scratch
                    cacheItem = DoCalculateCombinedPermissions(targetInfo, targetsProcessed, subjectHierarchy, forceRefresh: forceRefresh, targetPermissionsModel:targetPermissionsModel);

                    // Cache the result for next time
                    RegisterCacheItem(targetInfo, cacheItem);     
                }

            // RETURN: Cache item populated with permissions allowed/denied/effective
            return cacheItem;
        }


        /// <summary>
        /// Calculates combined permissions matching the parameters in the specified CacheKey.
        /// </summary>
        /// <param name="targetInfo">Arguments for the target and paths to inspect </param>
        /// <param name="targetsProcessed"></param>
        /// <param name="subjectHierarchy">Populated automatically if not provided. Flattened list of all subjects (including the source subject)</param>
        /// <param name="forceRefresh">Set to TRUE to recalculate all parent permissions inherited (avoiding use of the cache)</param>
        private EffectivePermissionsSet DoCalculateCombinedPermissions(EffectivePermissionsKey targetInfo, HashSet<EffectivePermissionsKey> targetsProcessed = null, IList<IAclSubject> subjectHierarchy = null, bool forceRefresh = false, PermissionsModelItem targetPermissionsModel = null)
        {
            ISecurableObject target = targetInfo.Target;
            IAclSubject subject = targetInfo.Subject;
                
            // STEP 1: Initialise working variables
                var permissionsGranted = AclEntry.InitializePermissionsMask();
                var permissionsDenied = AclEntry.InitializePermissionsMask();
                var acl = target.Acl;

            // STEP 2: Resolve subject into list of subjects (if not performed in a previous 
            //         recursive call) by  following the chain of membership from the 
            //         specified subject. 
                if (subjectHierarchy == null)
                {
                    subjectHierarchy = Subject.GetAclSubjectParents(subject, parentLevels: -1, includeStartingSubject: true);
                }

            // STEP 3: Determine which AclPaths we can inherit from
                // 3a) Begin with the paths allowed by the CMF type
                int parentPathIdsInheritable = targetInfo.ParentPathIdsFilter & AclPath.GetPathIds(target.AclParentPathTypes);

                // 3b) If there is an ACL, block any paths deselected from the Acl
                if (acl != null)
                {
                    parentPathIdsInheritable &= acl.InheritedPathIds;
                }


            // STEP 4: Update working permissions model with paths (do this before recursing)
                if (targetPermissionsModel != null)
                {
                    targetPermissionsModel.TargetAclPathsFilter = targetInfo.TargetPathIdsFilter;
                    targetPermissionsModel.InheritedAclPathsFilter = parentPathIdsInheritable;
                }


            // STEP 4: Inherit permissions assigned to the subject and its parents
                if (parentPathIdsInheritable != 0)
                {
                    // Process each path independently to ensure we don't end up with 
                    // permissions "jumping" between paths
                    foreach (int parentPathId in AclPath.GetAclPathsIdValues(parentPathIdsInheritable))
                    {
                        // Recursively follow chain of parents starting at each parent
                        foreach (var parent in Acl.GetParents(target, parentPathId))
                        {
                            // NOTE: From the first recursion onward, parent and current path IDs filter will be identical
                            var parentKey = new EffectivePermissionsKey(parent, subject, parentPathId, parentPathId);

                            // MODELLING: Include parent items
                            PermissionsModelItem parentPermissionsModel = (targetPermissionsModel != null) 
                                ? new PermissionsModelItem(parent, subject, targetPermissionsModel.ParentLevel + 1) 
                                : null;

                            // RECURSE: Get permissions from parent
                            var parentPermissions = DoGetCombinedPermissions(parentKey, targetsProcessed, subjectHierarchy, forceRefresh, parentPermissionsModel);
                            if (parentPermissions != null)
                            {
                                // To avoid infinite recursion, DoGetCombinedPermissions may return NULL

                                // MODELLING: Append parent items to tree
                                if (targetPermissionsModel != null)
                                {
                                    targetPermissionsModel.InheritedPermissions.Add(parentPermissionsModel);
                                }

                                // Merge resulting permissions from parent(s)
                                Permission.MergePermissionsMasks(permissionsGranted, parentPermissions.PermissionsGranted, MergePermissionsOperationType.AddPermissions);
                                Permission.MergePermissionsMasks(permissionsDenied, parentPermissions.PermissionsDenied, MergePermissionsOperationType.AddPermissions);
                            }
                        }
                    }
                }

            // STEP 5: Inherit permissions assigned to object OWNER if the subject is the owner + Include 
            //         permissions and other details direct from target's ACL, if present
                var ownerRole = this.Environment.GetEntityAs<Role>(Role.CreatorOwnerRoleId);
                foreach (IAclSubject aclSubject in subjectHierarchy)
                {
                    // 5a) Inherit permissions assigned to object OWNER if the subject is the owner
                        if (target.OwnerId == aclSubject.Id)
                        {
                            // Branch out into a recursive search of permissions assigned to special "CreatorOwner" role
                            EffectivePermissionsKey ownerPermissionsKey = new EffectivePermissionsKey(target, ownerRole, targetInfo.TargetPathIdsFilter, targetInfo.ParentPathIdsFilter);

                            // Begin new recursive string of calls to find owner/creator permissions (starting with current target)
                            EffectivePermissionsSet ownerPermissions = DoGetCombinedPermissions(ownerPermissionsKey, null, null, forceRefresh, targetPermissionsModel);
                            if (ownerPermissions != null)
                            {
                                // To avoid infinite recursion, DoGetCombinedPermissions may return NULL
                                Permission.MergePermissionsMasks(permissionsGranted, ownerPermissions.PermissionsGranted, MergePermissionsOperationType.AddPermissions);
                                Permission.MergePermissionsMasks(permissionsDenied, ownerPermissions.PermissionsDenied, MergePermissionsOperationType.AddPermissions);                            
                            }
                        }

                    // 5b) Include permissions and other details direct from target's ACL, if present
                        if (acl != null)
                        {
                            foreach (AclEntry aclEntry in acl.Entries.GetItems(aclSubject, targetInfo.TargetPathIdsFilter))
                            {
                                // MODELLING: Record which ACL Entries were used in compiling permissions
                                if (targetPermissionsModel != null)
                                {
                                    targetPermissionsModel.TargetAclEntries.Add(aclEntry);
                                }

                                aclEntry.MergePermissionsGrantedMask(permissionsGranted);
                                aclEntry.MergePermissionsDeniedMask(permissionsDenied);
                            }                        
                        }
                }


            // RETURN: Cache item containing granted/denied/effective permissions
            return new EffectivePermissionsSet(permissionsGranted, permissionsDenied, targetsProcessed);
        }


        ///// <summary>
        ///// Fill dictionary with permissions from a single ISecurableObject
        ///// </summary>
        ///// <param name="acl"></param>
        ///// <param name="subjects"></param>
        ///// <param name="result"></param>
        ///// <param name="permissionIdsBlocked">Permissions blocked by lower level. Do not append these permissions if found in the target</param>
        ///// <param name="pathIdsFilter"></param>
        //private void DoFillCombinedPermissions(Acl acl, IList<IAclSubject> subjects, int pathIdsFilter, int[] permissionsGranted, int[] permissionsDenied)
        //{
        //    // STEP 1: ABORT if nothing to do
        //        if (acl == null)
        //            return;

        //    // STEP 2: Merge permissions for all applicable subjects together
        //        // 2b) Get granted permissions from this Acl
        //        foreach (IAclSubject subject in subjects)
        //        {
        //            foreach (AclEntry entry in acl.Entries.GetItems(subject, pathIdsFilter))
        //            {
        //                entry.MergePermissionsGrantedMask(permissionsGranted);
        //                entry.MergePermissionsDeniedMask(permissionsDenied);
        //            }
        //        }
        //}


        #endregion // Combined Permissions Calculation
    }
}
