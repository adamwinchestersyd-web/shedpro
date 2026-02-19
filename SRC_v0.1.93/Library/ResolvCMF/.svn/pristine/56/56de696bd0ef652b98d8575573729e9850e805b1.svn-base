using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Text;
using Resolv.CMF.Schema;
using Resolv.CMF.Entities;
using Resolv.CMF.Storage;
using Resolv.CMF.Storage.Data;
using Resolv.Extensions.System;

namespace Resolv.CMF.AccessControl
{
    #region Supporting Types

    /// <summary>
    /// Key for use with permission objects
    /// </summary>
    public sealed class AclEntryId : CMFIdentifier
    {
        public AclEntryId(CMFSystem system, Guid aclId, Guid subjectEid, int pathIds)
            : base(Permission.CMFType.GetCMFType(system))
        {
            this.AclId = aclId;
            this.SubjectEid = subjectEid;
            this.PathIds = pathIds;
        }


        public Guid AclId
        {
            get;
            private set;
        }


        public Guid SubjectEid
        {
            get;
            private set;
        }

        public int PathIds
        {
            get;
            private set;
        }



        #region CMFIdentifier Implementation

        protected override int GetIdentifierHashCode()
        {
            /* 
                // OPTION 1 for hashing algorythm - see C# in a nutshell, chapter 6. Works with 2 or more fields
                int result = 23;    // 23 = prime number "seed"
                result = result*53 + _domainEID.GetHashCode();      // 31 = another prime number
                result = result*53 + _name.GetHashCode();
                return result;
             */

            int result = 23;
            result = result * 53 + this.AclId.GetHashCode();
            result = result * 53 + this.SubjectEid.GetHashCode();
            result = result * 53 + this.PathIds.GetHashCode();

            return result;
        }

        protected override bool GetIdentifierIsEqual(CMFIdentifier other)
        {
            return GetIdentifierIsEqual(other as AclEntryId);
        }

        private bool GetIdentifierIsEqual(AclEntryId other)
        {
            if (other == null)
                return false;

            return (this.AclId == other.AclId) && (this.SubjectEid == other.SubjectEid) && (this.PathIds == other.PathIds);
        }

        public override bool IsIndeterminate
        {
            get { return this.AclId == Guid.Empty || this.SubjectEid == Guid.Empty || this.PathIds == 0; }
        }

        #endregion // CMFIdentifier Implementation


        public override string ValueToString()
        {
            return String.Concat(
                new string[] 
                {
                    "AclId=", 
                    this.AclId.ToString(),
                    ", SubjectEID=",
                    this.SubjectEid.ToString(),
                    ", Paths=",
                    this.PathIds.ToString(CultureInfo.InvariantCulture)
                }
            );
        }

    }

    /// <summary>
    /// Type Safe Initialisation args for Permission
    /// </summary>
    public class AclEntryInitArgs : CMFObjectInitArgs
    {
        #region Field Declarations

        #endregion // Field Declarations



        #region Constructors

        public AclEntryInitArgs()
            : base()
        {
        }

        public AclEntryInitArgs(ObjectInitState state)
            : base(state)
        {
        }

        #endregion // Constructors


        public override CMFIdentifier Identifier
        {
            get { return base.Identifier; }
            set
            {
                // STEP 1: ABORT if nothing to do
                    if (value == this.Identifier)
                        return;

                // STEP 2: Ensure Idenfitier is of the correct type
                    var id = value as AclEntryId;
                    if ((id == null) && (value != null))
                        throw new ArgumentException("Identifier for an ACL Entry must be a AclEntryId");

                // STEP 3: Store identifier
                base.Identifier = value;
            }
        }

        public AclEntryId AclEntryIdentifier
        {
            get { return this.Identifier as AclEntryId; }
            set { this.Identifier = value; }
        }


        ///// <summary>
        ///// Gets or sets the name of the object. If Id is also set then the Id will be used as 
        ///// the primary identifier to query the storage device with.
        ///// </summary>
        //public int? FieldIndex
        //{
        //    get
        //    {
        //        var id = this.PermissionIdentifier;
        //        return (id != null) ? id.FieldIndex : (int?)null;
        //    }
        //    set
        //    {
        //        var id = this.PermissionIdentifier;
        //        if (id != null && id.FieldIndex == value) return;

        //        if (this.PermissionIdentifier == null)
        //            this.PermissionIdentifier = new PermissionIdentifier(); // Need a System Reference!
        //    }
        //}

        ///// <summary>
        ///// Gets or sets the (globally unique) identifier for the object. If a Name is also set 
        ///// it will be ignored for the purpose of finding an existing object.
        ///// </summary>
        //public int BitIndex
        //{
        //    get { return this._id; }
        //    set
        //    {
        //        if (_id == value) return;

        //        _id = value;

        //        this.Identifier = value;
        //    }
        //}



        public override bool IsValid
        {
            get
            {
                if (!base.IsValid)
                    return false;

                // Id's will NOT be automatically assigned for new or virtual 
                // objects - therefore a valid ID is a *required* property for 
                // objects in all states
                if (this.Identifier == null && this.State != ObjectInitState.UNINITIALIZED)
                    return false;

                return true;
            }
        }
    }


    /// <summary>
    /// Collection of ACL Entries for a given ACL
    /// </summary>
    public sealed class AclEntryCollection :
        CMFObjectChildCollection<AclEntry, AclEntry.CMFType, AclEntryId, Acl>
    {
        public AclEntryCollection(Acl parent)
            : base(parent)
        {
        }

        protected override Acl DoGetParent(AclEntry item)
        {
            return item.Acl;
        }

        protected override void DoSetParent(AclEntry item, Acl value)
        {
            item.Acl = value;
        }

        protected override void OnItemRemoved(AclEntry item)
        {
            // Perform standard actions
                base.OnItemRemoved(item);

            // Schedule item for deletion
                if (item != null)
                    item.Delete(false);
        }

        protected override FieldValueCollection DoGetParentIdentityFields()
        {
            if (this.Parent == null)
                throw new InvalidOperationException("Cannot get parent of AclEntryCollection");

            if (this.Parent.Id == Guid.Empty)
                throw new InvalidOperationException("Cannot get parent Id of AclEntryCollection");

            // RETURN: Criteria to select entries based on AclId only
            return new FieldValueCollection()
            {
                {this.ItemCMFType.StorageField_AclId, this.Parent.Id}
            };
        }

        protected override CMFObjectChildCollection<AclEntry, AclEntry.CMFType, AclEntryId, Acl> DoNewCopyInstance(ICMFCopyable parent, Extensions.System.CopyDepth depth)
        {
            return new AclEntryCollection(Converters.CastTo<Acl>(parent));
        }

        public override ItemReplaceAction ItemReplaceAction
        {
            get { return ItemReplaceAction.NotAllowed; }
        }


        /// <summary>
        /// Get Acl Entries that match the specified conditions (for a specified subject and path(s)).
        /// </summary>
        /// <param name="subject"></param>
        /// <param name="pathFilter"></param>
        /// <returns></returns>
        public IList<AclEntry> GetItems(IAclSubject subject, int pathFilter = -1)
        {
            List<AclEntry> result = new List<AclEntry>();

            foreach (AclEntry entry in this)
            {
                if (entry.SubjectEid != subject.Id)
                    continue;       // The entry is not for the specified subject. Skip

                if ((entry.PathIds & pathFilter) == 0)
                    continue;       // None of the paths in the path filter were matched in the entry. Skip
                
                result.Add(entry);
            }

            return result;
        }
    }

    #endregion


    /// <summary>
    /// Represents a set of permissions assigned to a user, role, group or security concept.
    /// </summary>
    public sealed class AclEntry : CMFObjectBase<AclEntry.CMFType>
    {
        #region Static Helper Methods

        /// <summary>
        /// Converts a set of PermissionsFields into a list of Permission objects from the specified environment
        /// </summary>
        /// <param name="environment"></param>
        /// <param name="permissionsFields"></param>
        /// <returns></returns>
        public static IList<Permission> GetPermissionsList(CMFEnvironment environment, int[] permissionsFields)
        {
            List<Permission> result = new List<Permission>();

            foreach (Permission perm in environment.Permissions.ItemsLoaded)
            {
                int fieldIndex = perm.FieldIndex;
                if (fieldIndex > permissionsFields.GetUpperBound(0))
                    continue;

                if ((permissionsFields[fieldIndex] & perm.FieldBitValue) == perm.FieldBitValue)
                    result.Add(perm);
            }

            return result;
        }

        #endregion // Static Helper Methods


        #region Constants

        private const string PROPERTYNAME_PermissionsGranted = "PermissionsGranted";
        private const string PROPERTYNAME_PermissionsDenied = "PermissionsDenied";


        private const int C_PERMISSION_FIELD_COUNT = 4;

        private const string C_STORAGEFIELDNAME_AclId = "AID";
        private const string C_STORAGEFIELDNAME_SubjectEid = "SubjectEID";
        private const string C_STORAGEFIELDNAME_PathIds = "PathIDs";

        private const string C_STORAGEFIELDNAMEBASE_PermissionsAllowed = "PermissionsAllowed";
        private const string C_STORAGEFIELDNAMEBASE_PermissionsDenied = "PermissionsDenied";

        private const string C_STORAGEFIELDNAME_ModifiedDate = "ModifiedDate";
        private const string C_STORAGEFIELDNAME_ModifiedUID = "ModifiedUID";

        #endregion // Constants


        #region Private Member Declarations

        private Guid _aclId;
        private Acl _acl;

        private Guid _subjectEid;
        private int _pathId;

        private Entity _subject;

        /// <summary>
        /// Collection of permission fields, each containing a bitmasked int32 value that 
        /// indicates on/off status of allowed permissions.
        /// </summary>
        private int[] _permissionsGranted = new int[C_PERMISSION_FIELD_COUNT];

        /// <summary>
        /// Collection of permission fields, each containing a bitmasked int32 value that 
        /// indicates on/off status of denied permissions.
        /// </summary>
        private int[] _permissionsDenied = new int[C_PERMISSION_FIELD_COUNT];       

        #endregion //Private Member Declarations


        #region Constructors

        public AclEntry(CMFEnvironment environment, AclEntryInitArgs args = null)
            : base(environment)
        {
            this.Initialize(args, argsAreOptional:true);
        }

        #endregion // Constructors


        #region Public Properties / Methods

        /// <summary>
        /// Gets or sets the ID of the ACL that this entry belongs to. Cannot be 
        /// set after initialisation
        /// </summary>
        public Guid AclId
        {
            get { return _aclId; }
            set {
                if (this.IsInitialized)
                    throw new Exception("Cannot set ACL ID after object is initialised");

                var oldIdentifier = this.Identifier;
                if (SetCachedCMFObjectReferenceAndFlag(ref _aclId, ref _acl, value))
                {
                    OnPropertyChanged("AclId");
                    OnPropertyChanged("Acl");

                    OnIdentifierChanged(new CMFObjectIdentifierChangeEventArgs(oldIdentifier, this.Identifier));
                }
            }
        }

        /// <summary>
        /// Gets or sets the ACL that this entry belongs to
        /// </summary>
        public Acl Acl
        {
            get { return CMFObject.GetCachedCMFObjectReference(this.Environment.Acls, new AclId(this.System, this._aclId), ref _acl); }
            set
            {
                var oldIdentifier = this.Identifier;
                if (SetCachedCMFObjectReferenceAndFlag(ref _aclId, ref _acl, value))
                {
                    OnPropertyChanged("AclId");
                    OnPropertyChanged("Acl");

                    OnIdentifierChanged(new CMFObjectIdentifierChangeEventArgs(oldIdentifier, this.Identifier));
                }
            }
        }


        /// <summary>
        /// Sets the ID of the entity to which permissions are granted. This may be a user, group or role
        /// </summary>
        public Guid SubjectEid
        {
            get { return _subjectEid; }
            set
            {
                if (this.IsInitialized)
                    throw new Exception("Cannot set Subject Entity ID after object is initialised");

                var oldIdentifier = this.Identifier;
                if (SetCachedNamedCMFObjectReferenceAndFlag(ref _subjectEid, value, ref _subject))
                {
                    OnPropertyChanged("SubjectEid");
                    OnPropertyChanged("Subject");
                    OnPropertyChanged("SubjectLabel");

                    OnIdentifierChanged(new CMFObjectIdentifierChangeEventArgs(oldIdentifier, this.Identifier));
                }
            }
        }


        /// <summary>
        /// Gets or sets the Subject (Entity) to which permissions are granted. This may be a user, group or role
        /// </summary>
        public Entity Subject
        {
            get { return Entity.GetCachedEntityReference(this.Environment, this._subjectEid, ref this._subject); }
            set
            {
                var oldIdentifier = this.Identifier;
                if (SetCachedNamedCMFObjectReferenceAndFlag(ref _subjectEid, value, ref _subject))
                {
                    OnPropertyChanged("SubjectEid");
                    OnPropertyChanged("Subject");
                    OnPropertyChanged("SubjectLabel");

                    OnIdentifierChanged(new CMFObjectIdentifierChangeEventArgs(oldIdentifier, this.Identifier));
                }
            }
        }


        /// <summary>
        /// Gets the Name or Title of the subject (Entity) to which permissions are 
        /// granted. This may be a user, group or role.
        /// </summary>
        public string SubjectLabel
        {
            get
            {
                if (this.Subject == null)
                    return "(NONE)";

                return this.Subject.GetTitleOrName();
            }
        }


        /// <summary>
        /// Gets or sets a bitmask of path Ids, which specifies how the granted permissions 
        /// apply. 1 = This Object, 2 = Instances of this Class, 4 = Values of this Property ... etc
        /// </summary>
        public int PathIds
        {
            get { return _pathId; }
            set
            {
                var oldIdentifier = this.Identifier;
                if (SetValueAndFlagWithEvent("PathIds", ref _pathId, value))
                {
                    OnIdentifierChanged(new CMFObjectIdentifierChangeEventArgs(oldIdentifier, this.Identifier));
                }
            }
        }


        /// <summary>
        /// Gets or sets the paths that this entry applies to
        /// </summary>
        public List<AclPath> Paths
        {
            get 
            { 
                int pathIds = this.PathIds;

                return this.Acl.ChildPathsSupported.Where(
                    path => ((pathIds & path.Id) == path.Id)
                ).ToList();
            }
            set
            {
                int pathIds = 0;

                if (value != null)
                {
                    foreach (AclPath path in value)
                    {
                        pathIds |= path.Id;
                    }
                }

                this.PathIds = pathIds;
            }
        }

        /// <summary>
        /// Returns a list of ACL Paths available to this entry
        /// </summary>
        public IList<AclPath> PathsAvailable
        {
            get
            {
                return (this.Acl != null)
                           ? this.Acl.EntryPathsSupported
                           : new AclPath[0];
            }
        }


        public string PathLabels
        {
            get
            {
                var pathIds = this.PathIds;

                StringBuilder result = new StringBuilder();

                int itemsCount = 0;

                foreach (AclPath path in this.Acl.ChildPathsSupported)
                {
                    if ((pathIds & path.Id) != path.Id)
                        continue;


                    if (itemsCount > 0)
                        result.Append(", ");

                    result.Append(path.LabelDown);

                    itemsCount++;
                }

                return result.ToString();
            }
        }


        /// <summary>
        /// Revokes the specified permissions
        /// </summary>
        /// <param name="permissionIds">Array of PermissionId identifiers</param>
        public void UnGrantPermissions(PermissionId[] permissionIds)
        {
            UnGrantPermissions(this.Environment.Permissions.GetItems(permissionIds));
        }

        /// <summary>
        /// Revokes the specified permissions
        /// </summary>
        /// <param name="permissions"></param>
        public void UnGrantPermissions(Permission[] permissions)
        {
            SetPermissionFields(PROPERTYNAME_PermissionsGranted, ref _permissionsGranted, permissions, false);
        }



        /// <summary>
        /// Grants the specified permissions
        /// </summary>
        /// <param name="permissionIds">Array of PermissionId identifiers</param>
        public void GrantPermissions(PermissionId[] permissionIds)
        {
            GrantPermissions(this.Environment.Permissions.GetItems(permissionIds));
        }

        /// <summary>
        /// Grants the specified permissions
        /// </summary>
        /// <param name="permissions"></param>
        public void GrantPermissions(Permission[] permissions)
        {
            SetPermissionFields(PROPERTYNAME_PermissionsGranted, ref _permissionsGranted, permissions, true);
        }

        /// <summary>
        /// Adds the specified permissions to the Denied list, which blocks those 
        /// permissions even if they are applied at a higher level.
        /// </summary>
        /// <param name="permissionIds">Array of PermissionId identifiers</param>
        public void DenyPermissions(PermissionId[] permissionIds)
        {
            DenyPermissions(this.Environment.Permissions.GetItems(permissionIds));
        }

        /// <summary>
        /// Adds the specified permissions to the Denied list, which blocks those 
        /// permissions even if they are applied at a higher level.
        /// </summary>
        /// <param name="permissions"></param>
        public void DenyPermissions(Permission[] permissions)
        {
            SetPermissionFields(PROPERTYNAME_PermissionsDenied, ref _permissionsDenied, permissions, true);
        }


        /// <summary>
        /// Adds the specified permissions to the Denied list, which blocks those 
        /// permissions even if they are applied at a higher level.
        /// </summary>
        /// <param name="permissionIds">Array of PermissionId identifiers</param>
        public void UnDenyPermissions(PermissionId[] permissionIds)
        {
            UnDenyPermissions(this.Environment.Permissions.GetItems(permissionIds));
        }

        /// <summary>
        /// Adds the specified permissions to the Denied list, which blocks those 
        /// permissions even if they are applied at a higher level.
        /// </summary>
        /// <param name="permissions"></param>
        public void UnDenyPermissions(Permission[] permissions)
        {
            SetPermissionFields(PROPERTYNAME_PermissionsDenied, ref _permissionsDenied, permissions, false);
        }


        /// <summary>
        /// Clears the specified permissions from the ACL. This will cancel Denied entries 
        /// and Allowed entries.
        /// </summary>
        /// <param name="permissions"></param>
        public void ClearPermissions(Permission[] permissions)
        {
            SetPermissionFields(PROPERTYNAME_PermissionsDenied, ref _permissionsDenied, permissions, false);
            SetPermissionFields(PROPERTYNAME_PermissionsGranted, ref _permissionsGranted, permissions, false);
        }


        public static int[] InitializePermissionsMask()
        {
            return new int[C_PERMISSION_FIELD_COUNT];
        }

        public void MergePermissionsGrantedMask(int[] result)
        {
            MergePermissionsMask(result, this._permissionsGranted);
        }

        public void MergePermissionsDeniedMask(int[] result)
        {
            MergePermissionsMask(result, this._permissionsDenied);
        }

        private static void MergePermissionsMask(int[] result, int[] permissionFields)
        {
            if (result.Length < C_PERMISSION_FIELD_COUNT)
                throw new ArgumentException("Permission Mask does not contain enough elements");

            Permission.MergePermissionsMasks(result, permissionFields, MergePermissionsOperationType.AddPermissions);
        }


        public IList<Permission> PermissionsGranted
        {
            get { return GetPermissionsList(this.Environment, this._permissionsGranted); }
        }

        public string PermissionsGrantedLabel
        {
            get { return PermissionMaskToString(this._permissionsGranted); }
        }


        public IList<Permission> PermissionsDenied
        {
            get { return GetPermissionsList(this.Environment, this._permissionsDenied); }
        }

        public string PermissionsDeniedLabel
        {
            get { return PermissionMaskToString(this._permissionsDenied); }
        }




        public override string ToString()
        {
            if (this.Environment == null)
                return "ACL Entry (No Environment)";

            StringBuilder result = new StringBuilder();
            result.AppendFormat(
                "ACL Entry: Granted To:{0}:{1} in ACL:{2} for Paths:{3}\r\n",
                new object[]
                    {
                        (this.Subject != null && this.Subject.Class != null) ? this.Subject.Class.Title : "(NULL)",
                        (this.Subject != null) ? this.Subject.Name : "(NULL)",
                        (this.AclId != Guid.Empty) ? this.AclId.ToString() : "(NONE)",
                        this.PathIds.ToString(CultureInfo.CurrentCulture)
                    }
                );

            result.AppendLine("Permissions Granted:");
            result.Append(PermissionMaskToString(this._permissionsGranted));

            result.AppendLine("Permissions Denied:");
            result.Append(PermissionMaskToString(this._permissionsDenied));

            return result.ToString();
        }

        #endregion // Public Properties / Methods


        #region Protected Methods


        //private void SetPermissionsGranted(int fieldIndex, int value)
        //{
        //    IsFieldIndexValid(fieldIndex, raiseErrors: true);

        //    SetValueAndFlag(ref _permissionsGranted[fieldIndex], value);
        //}

        //private void SetPermissionsDenied(int fieldIndex, int value)
        //{
        //    IsFieldIndexValid(fieldIndex, raiseErrors: true);

        //    SetValueAndFlag(ref _permissionsDenied[fieldIndex], value);
        //}

        public bool IsFieldIndexValid(int fieldIndex, bool raiseErrors = false)
        {
            if (fieldIndex < 0 || fieldIndex > (C_PERMISSION_FIELD_COUNT - 1))
            {
                if (raiseErrors)
                    throw new ArgumentOutOfRangeException("fieldIndex", String.Format("Invalid Field Index. Field Indexes from {0} to {1} are allowed.", 0, C_PERMISSION_FIELD_COUNT - 1));

                return false;
            }

            return true;
        }

        private bool SetPermissionFields(string propertyName, ref int[] permissionFields, Permission[] permissions, bool value)
        {
            // STEP 1: Validate arguments / ABORT if nothing to do
                if (permissions == null)
                    return false;

            // STEP 2: Set/Unset every specified permission + FLAG if any changes are made
                bool changed = false;
                foreach (var permission in permissions)
                {
                    if (SetPermissionFields_SetPermission(ref permissionFields, permission, value))
                        changed = true;
                }

            // STEP 3: If data has changed, then FLAG AclEntry modified and RAISE property 
            //         change event
                if (changed)
                {
                    FlagChanged();
                    OnPropertyChanged(propertyName);
                }

            // RETURN: TRUE if changed
            return changed;
        }

        private bool SetPermissionFields_SetPermission(ref int[] permissionFields, Permission permission, bool value)
        {
            // STEP 1: Validate arguments / ABORT if nothing to do
                if (permission == null)
                    throw new ArgumentNullException("permission");

                IsFieldIndexValid(permission.FieldIndex, raiseErrors: true);

            // STEP 2: Calculate new permission field value
                int permissionFieldValue = value
                    ? permissionFields[permission.FieldIndex] | permission.FieldBitValue
                    : permissionFields[permission.FieldIndex] & ~(permission.FieldBitValue);

            // STEP 3: FLAG if field will change
                bool changed = permissionFieldValue != permissionFields[permission.FieldIndex];

            // STEP 4: Update field
                permissionFields[permission.FieldIndex] = permissionFieldValue;

            // RETURN: TRUE if changed
            return changed;
        }

        private string PermissionMaskToString(IEnumerable<int> permissionFields)
        {
            StringBuilder result = new StringBuilder();
            int count = 0;
            foreach (int field in permissionFields)
            {
                if (count > 0)
                    result.Append("/");

                result.Append(Convert.ToString(field, 2).PadLeft(32, '0'));
                count++;
            }

            return result.ToString();
        }

        #endregion // Protected Methods


        #region CMFObject Implementation


        public override CMFIdentifier Identifier
        {
            get
            {
                return new AclEntryId(
                    this.System,
                    this.AclId,
                    this.SubjectEid,
                    this.PathIds
                );
            }
        }


        public override Type CMFTypeInfo
        {
            get { return typeof(AclEntry.CMFType); }
        }

        protected override void DoFillReferencedObjectsInfo(List<CMFObjectReference> referencedObjects, ReferenceInfo filter)
        {
            // Subject (User/Group/Role etc)
                if (filter.HasFlag(ReferenceInfo.TargetIsSourceDependency))
                {
                    if (this.SubjectEid != Guid.Empty)
                    {
                        referencedObjects.Add(new CMFObjectReference(this, this.Subject, ReferenceInfo.TargetIsSourceDependency));
                    }
                }

            // Parent ACL
                var aclReferenceInfo = ReferenceInfo.TargetIsBackpointer | ReferenceInfo.TargetIsParent | ReferenceInfo.TargetIsSourceDependency;
                if ((filter & aclReferenceInfo) != ReferenceInfo.UNDEFINED)
                {
                    if (this.Acl != null)
                    {
                        referencedObjects.Add(new CMFObjectReference(this, this.Acl, aclReferenceInfo));
                    }
                }
        }


        #region CRUD Operations
        // Code for loading/saving object to DB


        protected override FieldValueCollection DoGetIdentityFieldValues()
        {
            var cmfType = this.GetCMFType();
            var id = (AclEntryId)this.IdentifierStored;

            return new FieldValueCollection()
            {
                {cmfType.StorageField_AclId, id.AclId},
                {cmfType.StorageField_SubjectEid, id.SubjectEid},
                {cmfType.StorageField_PathIds, id.PathIds},
            };
        }

        protected override FieldValueCollection DoGetFieldValues()
        {
            // STEP 1: Call on base method to create FieldValueCollection 
            //         and fill with core properties
                var values = base.DoGetFieldValues();

            // STEP 2: Get reference to this object's CMFType
                var cmfType = this.GetCMFType();

            // STEP 3: Add field values specific to this CMF type
                // FIELD: Acl Id
                values.Add(cmfType.StorageField_AclId, this.AclId);

                // FIELD: Subject EID
                values.Add(cmfType.StorageField_SubjectEid, this.SubjectEid);

                // FIELD: Path IDs
                values.Add(cmfType.StorageField_PathIds, this.PathIds);

                // FIELDS: Permissions Allowed (0...3) + Permissions Denied (0...3)
                for (int i = 0; i < 4; i++)
                {
                    values.Add(cmfType.GetStorageField_PermissionsAllowed(i), this._permissionsGranted[i]);
                    values.Add(cmfType.GetStorageField_PermissionsDenied(i), this._permissionsDenied[i]);
                }

            // RETURN: FieldValueCollection containing all field values relevant to the 
            //         primary storage record
            return values;
        }

        protected override OperationResult DoReadProcessData(StorageTableData data, CMFObjectReadArgs args)
        {
            // STEP 1: Read in core fields (ID, Name, Domain, Modified Date)
                OperationResult result = base.DoReadProcessData(data, args);
                if (result.HasFlag(OperationResult.Failure))
                    return result;

            // STEP 2: Read in values
                var cmfType = this.GetCMFType();

                // FIELD: ACL ID 
                this._aclId = (Guid)data.GetValue(cmfType.StorageField_AclId);                // This value should never be DBNull. Big trouble if it is!

                // FIELD: Subject EID
                this._subjectEid = (Guid)data.GetValue(cmfType.StorageField_SubjectEid);                // This value should never be DBNull. Big trouble if it is!

                // FIELD: Path IDs
                this._pathId = data.GetValue(cmfType.StorageField_PathIds, -1);                // This value should never be DBNull. Big trouble if it is!

                _permissionsGranted = new int[C_PERMISSION_FIELD_COUNT];
                _permissionsDenied = new int[C_PERMISSION_FIELD_COUNT];
                for (int i = 0; i < 4; i++)
                {
                    _permissionsGranted[i] = data.GetValue(cmfType.GetStorageField_PermissionsAllowed(i), 0);
                    _permissionsDenied[i] = data.GetValue(cmfType.GetStorageField_PermissionsDenied(i), 0);
                }

            // RETURN: SUCCESS
            return OperationResult.Success;
        }

        /// <summary>
        /// Ensures that the various properties making up this object's ID are 
        /// filled (if not already) by the specified args. An exception will 
        /// be thrown if the IDs are still invalid after processing.
        /// </summary>
        /// <param name="args"></param>
        protected override void DoFillIdentifiers(CMFObjectInitArgs args)
        {
            // STEP 1: Get native Identifier from args
                AclEntryId argsIdentifier = args.Identifier != null ? args.Identifier as AclEntryId : null;

            // STEP 2: Ensure ID is initialised
                // 2a) Apply ACL ID from args (always takes precedence)
                if (argsIdentifier != null && argsIdentifier.AclId != Guid.Empty)
                    this.AclId = argsIdentifier.AclId;

                // 2b) Apply SubjectEid from args
                if (argsIdentifier != null && argsIdentifier.SubjectEid != Guid.Empty)
                    this.SubjectEid = argsIdentifier.SubjectEid;

                // 2b) Apply SubjectEid from args
                if (argsIdentifier != null && argsIdentifier.PathIds > 0)
                    this.PathIds = argsIdentifier.PathIds;

            // STEP 3: THROW an Exception if Identity fields are not valid
                if (this.AclId == Guid.Empty || this.SubjectEid == Guid.Empty || this.PathIds == 0)
                    throw new ArgumentException("Invalid Init Args for ACL Entry. An identifier was not specified, and none has been provided directly.");
        }

        #endregion // CRUD Operations


        #region ICMFCopyable<CMFObject> Support

        protected override void DoFillCopyInstance(CMFObject target, CMFEnvironment targetEnvironment, CopyDepth depth)
        {
            // STEP 1: Call on base implementation
                base.DoFillCopyInstance(target, targetEnvironment, depth);

            // STEP 2: Get reference to native interface of the target
                var targetNative = GetFillCopyInstanceAs<AclEntry>(target);

            // STEP 3: Copy properties
                targetNative._aclId = this._aclId;
                targetNative._pathId = this._pathId;
                targetNative._subjectEid = this._subjectEid;

            // STEP 4: Copy Extended propertyes
                if (depth.HasFlag(CopyDepth.InstanceAndProperties))
                {
                    for (int i = 0; i < C_PERMISSION_FIELD_COUNT; i++)
                    {
                        targetNative._permissionsDenied[i] = this._permissionsDenied[i];
                        targetNative._permissionsGranted[i] = this._permissionsGranted[i];
                    }
                }
        }

        #endregion // ICMFCopyable<CMFObject> Support


        #endregion // CMFObject Implementation



        #region CMFType Definition

        public class CMFType : CMFTypeBase
        {
            #region CMF Constants

            public static readonly string StorageFieldName_AclId = C_STORAGEFIELDNAME_AclId;
            public static readonly string StorageFieldName_SubjectEid = C_STORAGEFIELDNAME_SubjectEid;
            public static readonly string StorageFieldName_PathIds = C_STORAGEFIELDNAME_PathIds;

            public static readonly string StorageFieldName_ModifiedDate = C_STORAGEFIELDNAME_ModifiedDate;
            public static readonly string StorageFieldName_ModifiedUID = C_STORAGEFIELDNAME_ModifiedUID;

            public static string GetStorageFieldName_PermissionsAllowed(int fieldIndex)
            {
                if (!PermissionId.IsValidFieldIndex(fieldIndex))
                    throw new ArgumentOutOfRangeException("fieldIndex");

                return String.Concat(C_STORAGEFIELDNAMEBASE_PermissionsAllowed, fieldIndex.ToString(CultureInfo.InvariantCulture));
            }

            public static string GetStorageFieldName_PermissionsDenied(int fieldIndex)
            {
                if (!PermissionId.IsValidFieldIndex(fieldIndex))
                    throw new ArgumentOutOfRangeException("fieldIndex");

                return String.Concat(C_STORAGEFIELDNAMEBASE_PermissionsDenied, fieldIndex.ToString(CultureInfo.InvariantCulture));
            }


            #endregion CMF Constants


            #region Constructors

            public CMFType(CMFSystem system)
                : base(system)
            {
            }

            #endregion


            #region Public Properties

            public StorageFieldInfo StorageField_AclId
            {
                get { return StorageTable.GetField(C_STORAGEFIELDNAME_AclId); }
            }

            public StorageFieldInfo StorageField_SubjectEid
            {
                get { return StorageTable.GetField(C_STORAGEFIELDNAME_SubjectEid); }
            }

            public StorageFieldInfo StorageField_PathIds
            {
                get { return StorageTable.GetField(C_STORAGEFIELDNAME_PathIds); }
            }

            public StorageFieldInfo GetStorageField_PermissionsAllowed(int fieldIndex)
            {
                return StorageTable.GetField(GetStorageFieldName_PermissionsAllowed(fieldIndex));
            }

            public StorageFieldInfo GetStorageField_PermissionsDenied(int fieldIndex)
            {
                return StorageTable.GetField(GetStorageFieldName_PermissionsDenied(fieldIndex));
            }

            #endregion


            #region Public Methods


            /// <summary>
            /// Get all AclEntry objects belonging to a particular ACL
            /// </summary>
            /// <param name="environment"></param>
            /// <param name="parent"></param>
            /// <param name="result"></param>
            /// <param name="args"></param>
            /// <returns></returns>
            protected OperationResult ReadMultiple(CMFEnvironment environment, Acl parent, out IEnumerable<CMFObject> result, CMFObjectReadArgs args = null)
            {
                // STEP 1: Check arguments
                    if (parent == null)
                    {
                        result = null;
                        return OperationResult.Success | OperationResult.Cancelled;
                    }

                // STEP 2: Prepare criteria for query
                    var criteria = new FieldValueCollection()
                    {
                        {StorageField_AclId, parent.Id}
                    };

                // STEP 3: Query storage device and RETURN a result
                return base.ReadMultiple(environment, criteria, out result, args);
            }


            ///// <summary>
            ///// Get all AclEntry objects (in any ACL) associated with a particular Security Subject (User, Group or Role)
            ///// </summary>
            ///// <param name="environment"></param>
            ///// <param name="subject"></param>
            ///// <param name="result"></param>
            ///// <param name="args"></param>
            ///// <returns></returns>
            //protected OperationResult ReadMultiple(CMFEnvironment environment, IAclSubject subject, out IEnumerable<CMFObject> result, CMFObjectReadArgs args = null)
            //{
            //    // STEP 1: Check arguments
            //        if (subject == null)
            //        {
            //            result = null;
            //            return OperationResult.Success | OperationResult.Cancelled;
            //        }

            //    // STEP 2: Prepare criteria for query
            //        var criteria = new FieldValueCollection()
            //            {
            //                {StorageField_SubjectEid, subject.Id}
            //            };

            //    // STEP 3: Query storage device and RETURN a result
            //    return base.ReadMultiple(environment, criteria, out result, args);
            //}



            #endregion // Public Methods

            #region CMFType Implementation

            protected override string DoGetTitle()
            {
                return "ACL Entry";
            }
            protected override string DoGetDescription()
            {
                return "A single ACL (Access Control List) entry assigns a list of allowed and denied permissions (for an object) to a single user or group.";
            }


            public override IList<ICMFObjectLibrary> GetLibraries(CMFEnvironment environment)
            {
                return null;
            }

            public override CMFObject NewObject(CMFEnvironment environment)
            {
                return new AclEntry(environment);
            }

            public override CMFObjectInitArgs NewObjectInitArgs(CMFEnvironment environment, ObjectInitState state)
            {
                return new AclEntryInitArgs(state);
            }

            protected override OperationResult DoInitializeStorage(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment, StorageSchemaInitializeArgs args)
            {
                throw new NotImplementedException();
            }

            public override StorageTableInfo StorageTable
            {
                get { return this.System.StorageSchema_RSCMFV1.Table_ACLEntries; }
            }

            public override StorageFieldInfo StorageField_ModifiedDate
            {
                get { return StorageTable.GetField(C_STORAGEFIELDNAME_ModifiedDate); }
            }

            public override StorageFieldInfo StorageField_ModifiedUID
            {
                get { return StorageTable.GetField(C_STORAGEFIELDNAME_ModifiedUID); }
            }

            #endregion

        }

        #endregion // CMFType Definition
    }
}
