using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Globalization;
using System.Linq;
using System.Text;
using Resolv.CMF.Schema;
using Resolv.CMF.Storage;
using Resolv.CMF.Storage.Data;

namespace Resolv.CMF.AccessControl
{
    public enum MergePermissionsOperationType : int
    {
        AddPermissions = 1,
        SubtractPermissions = 2
    }


    public static class CMFPermissions
    {
        private const int PermissionIndex_Traverse = 0;
        private const int PermissionIndex_Read = 1;
        private const int PermissionIndex_Write = 2;
        private const int PermissionIndex_Delete = 3;



        // The following permissions are used primarily with class and property 
        // objects, to assign permissions against instances of the prototype. 
        // The exception is Create, which may apply to children of an object 
        // as well.

        private const int PermissionIndex_CreateInstance = 10;         // Create an instance, or a child object (relative to the SecurableObject the permission is granted against).

        //private const int PermissionId_ReadInstance = 11;           // Read an instance of the schema object (used with classes and permissions)
        //private const int PermissionId_WriteInstance = 12;          // Create an instance, or a child object (relative to the SecurableObject the permission is granted against)
        //private const int PermissionId_DeleteInstance = 13;         // Create an instance, or a child object (relative to the SecurableObject the permission is granted against)

        private const int PermissionIndex_Delegate = 30;               // Allows user to modify security, delegating only those permissions they themselves posess.
        //private const int PermissionId_DelegateInstance = 29;       // Allows user to modify security, delegating only those permissions they themselves posess.

        private const int PermissionIndex_TakeOwnership = 31;              // Highest privilege. Allows user to assign any permissions
        //private const int PermissionId_TakeOwnershipOnInstance = 31;    // Highest privilege. Allows user to assign any permissions (to every instance of a prototype)




        public static readonly PermissionIdValue Traverse = new PermissionIdValue(0, PermissionIndex_Traverse);

        public static readonly PermissionIdValue Read = new PermissionIdValue(0, PermissionIndex_Read);

        public static readonly PermissionIdValue Write = new PermissionIdValue(0, PermissionIndex_Write);

        public static readonly PermissionIdValue Delete = new PermissionIdValue(0, PermissionIndex_Delete);

        
        public static readonly PermissionIdValue CreateInstance = new PermissionIdValue(0, PermissionIndex_CreateInstance);


        public static readonly PermissionIdValue Delegate = new PermissionIdValue(0, PermissionIndex_Delegate);

        public static readonly PermissionIdValue TakeOwnership = new PermissionIdValue(0, PermissionIndex_TakeOwnership);

    }



    #region Supporting Types

    public struct PermissionIdValue
    {
        public PermissionIdValue(int fieldIndex, int bitIndex)
            : this()
        {
            this.FieldIndex = fieldIndex;
            this.BitIndex = bitIndex;
        }


        public int FieldIndex
        {
            get;
            private set;
        }

        public int BitIndex
        {
            get;
            private set;
        }


        [Pure]
        public PermissionId ToPermissionId(CMFSystem system)
        {
            return new PermissionId(system, this);
        }

        [Pure]
        public PermissionInitArgs ToPermissionInitArgs(CMFSystem system, ObjectInitState state)
        {
            return new PermissionInitArgs(state)
                       {
                           PermissionIdentifier = this.ToPermissionId(system)
                       };
        }


        public static PermissionId[] ToPermissionIds(CMFSystem system, PermissionIdValue[] idValues)
        {
            if (idValues == null)
                return null;

            var result = new PermissionId[idValues.Length];
            for (int i = 0; i< result.Length; i++)
            {
                result[i] = idValues[i].ToPermissionId(system);
            }

            return result;
        }
    }


    /// <summary>
    /// Key for use with permission objects
    /// </summary>
    public sealed class PermissionId : CMFIdentifier
    {
        public PermissionId(CMFSystem system, int fieldIndex, int bitIndex)
            : base(Permission.CMFType.GetCMFType(system))
        {
            this.Value = new PermissionIdValue(fieldIndex, bitIndex);
        }

        public PermissionId(CMFSystem system, PermissionIdValue id)
            : base(Permission.CMFType.GetCMFType(system))
        {
            this.Value = id;
        }


        public int FieldIndex
        {
            get { return this.Value.FieldIndex; }
        }

        public int BitIndex
        {
            get { return this.Value.BitIndex; }
        }

        public PermissionIdValue Value { get; private set; }



        #region CMFIdentifier Implementation

        protected override int GetIdentifierHashCode()
        {
            // OPTION 2 for hashing algorythm - see C# in a nutshell, chapter 6. Works with 2 fields
            return this.FieldIndex.GetHashCode() * 53 + this.BitIndex.GetHashCode();    // 53 = Some Prime Number
        }

        protected override bool GetIdentifierIsEqual(CMFIdentifier other)
        {
            return GetIdentifierIsEqual(other as PermissionId);
        }

        private bool GetIdentifierIsEqual(PermissionId other)
        {
            if (other == null)
                return false;

            return (this.FieldIndex == other.FieldIndex) && (this.BitIndex == other.BitIndex);
        }

        #endregion // CMFIdentifier Implementation


        public override string ValueToString()
        {
            return String.Concat(
                new string[] 
                {
                    "FieldIndex=", 
                    this.FieldIndex.ToString(CultureInfo.InvariantCulture),
                    ", BitIndex=",
                    this.BitIndex.ToString(CultureInfo.InvariantCulture)
                } 
            );
        }

        public static bool IsValid(int fieldIndex, int bitIndex)
        {
            return IsValidFieldIndex(fieldIndex) && IsValidBitIndex(bitIndex);
        }

        public static bool IsValidFieldIndex(int fieldIndex)
        {
            return fieldIndex >= 0 && fieldIndex < 4;
        }

        public static bool IsValidBitIndex(int bitIndex)
        {
            return bitIndex >= 0 && bitIndex < 32;
        }

        public override bool IsIndeterminate
        {
            get { return !(IsValidBitIndex(this.BitIndex) && IsValidFieldIndex(this.FieldIndex)); }
        }

    }

    /// <summary>
    /// Type Safe Initialisation args for Permission
    /// </summary>
    public class PermissionInitArgs : CMFObjectInitArgs
    {
        #region Field Declarations

        #endregion // Field Declarations



        #region Constructors

        public PermissionInitArgs()
            : base()
        {
        }

        public PermissionInitArgs(ObjectInitState state)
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
                var id = value as PermissionId;
                if ((id == null) && (value != null))
                    throw new ArgumentException("Identifier for a Permission must be a PermissionIdentifier");

                // STEP 3: Store identifier
                base.Identifier = value;
            }
        }

        public PermissionId PermissionIdentifier
        {
            get { return this.Identifier as PermissionId; }
            set { this.Identifier = value; }
        }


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


    #endregion

    /// <summary>
    /// Represents an assignable access right
    /// </summary>
    public class Permission : CMFObjectBase<Permission.CMFType>, ITitledObject
    {

        #region Static Helper Methods

        public static int BitIndexToBitValue(int bitIndex)
        {
            // Move 1 bit "left" by specified power (equivalent to "2^y" if ^ were an 
            // exponent operator - which it's not in c#)
            return 1 << bitIndex;
        }

        public static bool IsSetInPermissionMask(int[] permissionMask, int permissionFieldIndex, int permissionBitIndex)
        {
            if (permissionMask == null || permissionMask.Length <= permissionFieldIndex)
                return false;

            int bitValue = BitIndexToBitValue(permissionBitIndex);

            return ((permissionMask[permissionFieldIndex] & bitValue) == bitValue);
        }


        /// <summary>
        /// Converts a permissions mask to a dictionary of permissions
        /// </summary>
        /// <param name="environment"></param>
        /// <param name="permissionsMask"></param>
        /// <returns></returns>
        public static Dictionary<PermissionId, Permission> PermissionsMaskToPermissionsDictionary(CMFEnvironment environment, int[] permissionsMask)
        {
            // STEP 1: ABORT if nothing to do
                if (permissionsMask == null)
                    return new Dictionary<PermissionId, Permission>();

            // STEP 2: Initialise working variables
                Dictionary<PermissionId, Permission> result = new Dictionary<PermissionId, Permission>();

            // STEP 3: Add permissions to dictionary
                foreach (var permission in environment.Permissions.Items)
                {
                    if (!permission.IsSetInPermissionMask(permissionsMask))
                        continue;

                    result.Add((PermissionId)permission.Identifier, permission);
                }

            // RETURN: Dictionary of selected permissions
            return result;
        }




        /// <summary>
        /// Merges the specified permissions into the target permissions. The "permissions" value 
        /// is not modified - changes are made to the targetPermissions value.
        /// </summary>
        /// <param name="targetPermissions"></param>
        /// <param name="permissions"></param>
        /// <param name="operation"> </param>
        public static void MergePermissionsMasks(int[] targetPermissions, int[] permissions, MergePermissionsOperationType operation)
        {
            if (permissions == null)
                return;

            if (permissions.Length != targetPermissions.Length)
                throw new InvalidOperationException("Permissions Flags do not have the same number of fields!");

            // STEP 3: Merge permissions - either additatively or subtractively
            switch (operation)
            {
                case MergePermissionsOperationType.AddPermissions:
                    for (int i = 0; i < targetPermissions.Length; i++)
                    {
                        targetPermissions[i] |= permissions[i];
                    }
                    break;
                case MergePermissionsOperationType.SubtractPermissions:
                    for (int i = 0; i < targetPermissions.Length; i++)
                    {
                        targetPermissions[i] &= (~permissions[i]);
                    }

                    break;
                default:
                    throw new ArgumentOutOfRangeException("operation");
            }

        }



        #endregion 

        #region Constants

        private const string StorageFieldName_FieldIndex = "FieldIndex";
        private const string StorageFieldName_BitIndex = "BitIndex";
        private const string StorageFieldName_Title = "Title";
        private const string StorageFieldName_Description = "Description";

        private const string StorageFieldName_ModifiedDate = "ModifiedDate";
        private const string StorageFieldName_ModifiedUID = "ModifiedUID";


        

        #endregion Constants


        #region Field Declarations

        private int _fieldIndex = -1;
        private int _bitIndex = -1;

        private string _title;
        private string _description;


        #endregion // Field Declarations


        public Permission(CMFEnvironment environment) 
            : base(environment)
        {
            
        }

        public Permission(CMFEnvironment environment, CMFObjectInitArgs args) 
            : this(environment)
        {
            this.Initialize(args);
        }


        /// <summary>
        /// Gets or sets the 32 bit "field" where this permission will store its value. There 
        /// are four fields provided (FieldIndex 0...3), allowing for a maximum of 128 possible 
        /// permissions.
        /// </summary>
        public int FieldIndex
        {
            get { return _fieldIndex; }
            set { SetValueAndFlag(ref _fieldIndex, value); }
        }

        /// <summary>
        /// Gets the value (within the specified 32-bit field used by this permission) of the 
        /// permission bit.
        /// </summary>
        public int FieldBitValue
        {
            get
            {
                return BitIndexToBitValue(this.BitIndex);
            }
        }


        /// <summary>
        /// Gets or sets the bitflag position (within the specified field) 
        /// that will be used to flag this permission.
        /// </summary>
        public int BitIndex
        {
            get { return _bitIndex; }
            set { SetValueAndFlag(ref _bitIndex, value); }
        }



        /// <summary>
        /// Gets or sets the title that will be shown to users wherever this 
        /// permission is referenced
        /// </summary>
        public string Title
        {
            get { return _title; }
            set { SetValueAndFlag(ref _title, value); }
        }
        public bool TitleIsEditable { get { return true; } }

        /// <summary>
        /// Gets or sets a description (1 - 2 sentances) that will be shown to users 
        /// in certain UI designs.
        /// </summary>
        public string Description
        {
            get { return _description; }
            set { SetValueAndFlag(ref _description, value); }
        }
        public bool DescriptionIsEditable { get { return true; } }


        /// <summary>
        /// Returns TRUE if this permission is set in the specified mask of permission Ids
        /// </summary>
        /// <param name="permissionMask"></param>
        /// <returns></returns>
        public bool IsSetInPermissionMask(int[] permissionMask)
        {
            return IsSetInPermissionMask(permissionMask, this.FieldIndex, this.BitIndex);
        }


        /// <summary>
        /// Sets this permission ON or OFF in the specified permission mask
        /// </summary>
        /// <param name="permissionFields"></param>
        /// <param name="isSet">TRUE to flag the permission ON in the permission fields, FALSE to clear the permission from the permission fields</param>
        public void SetInPermissionMask(int[] permissionFields, bool isSet)
        {
            if (isSet)
            {
                permissionFields[this.FieldIndex] |= BitIndexToBitValue(this.BitIndex);
            }
            else
            {
                permissionFields[this.FieldIndex] &= ~BitIndexToBitValue(this.BitIndex);
            }
        }


        #region CMFObject Implementation

        public override CMFIdentifier Identifier
        {
            get { return new PermissionId(this.System, this.FieldIndex, this.BitIndex); }
        }


        protected override void DoFillReferencedObjectsInfo(List<CMFObjectReference> referencedObjects, ReferenceInfo filter)
        {
            // DO NOTHING: No Referenced Objects
        }


        protected override void DoFillIdentifiers(CMFObjectInitArgs args)
        {
            // STEP 1: Get args as native
                var argsNative = args as PermissionInitArgs;
                if (argsNative == null)
                    throw new ArgumentException("Invalid Init Args for Permission Object. Permission constructors expect args derived from PermissionInitArgs", "args");

            // STEP 2: Ensure ID is initialised
                // 2a) Field Index
                if (this.FieldIndex == -1)
                {
                    if (argsNative.PermissionIdentifier != null && PermissionId.IsValidFieldIndex(argsNative.PermissionIdentifier.FieldIndex))
                    {
                        this.FieldIndex = argsNative.PermissionIdentifier.FieldIndex;
                    }
                }

                // 2b) Field Index
                if (this.BitIndex == -1)
                {
                    if (argsNative.PermissionIdentifier != null && PermissionId.IsValidBitIndex(argsNative.PermissionIdentifier.BitIndex))
                    {
                        this.BitIndex = argsNative.PermissionIdentifier.BitIndex;
                    }
                }

            // STEP 3: THROW an Exception if Field and Bit indicies are not valid
                if (!PermissionId.IsValid(this.FieldIndex, this.BitIndex))
                    throw new InvalidOperationException(String.Format("Invalid Field ({0}) and/or Bit ({1}) Index for Permission under initialisation!", this.FieldIndex, this.BitIndex));
        }


        protected override FieldValueCollection DoGetIdentityFieldValues()
        {
            // STEP 1: Get native CMFTYpe
                var cmfType = this.GetCMFType();
                var id = (PermissionId) this.IdentifierStored;

            // STEP 2: Validate current identity field values
                if (!PermissionId.IsValid(id.FieldIndex, id.BitIndex))
                    throw new InvalidOperationException(String.Format("Invalid call to DoGetIdentityFieldValues. {0} object must have a value set for ID or Domain/Name before calling InitExisting()", this.GetType().Name));

            // RETURN FieldValueCollection containing ID
            return new FieldValueCollection()
            {
                {cmfType.StorageField_FieldIndex, id.FieldIndex},
                {cmfType.StorageField_BitIndex, id.BitIndex}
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
                values.Add(cmfType.StorageField_FieldIndex, this.FieldIndex);
                values.Add(cmfType.StorageField_BitIndex, this.BitIndex);
                values.Add(cmfType.StorageField_Title, this.Title);
                values.Add(cmfType.StorageField_Description, this.Description);

            // RETURN: FieldValueCollection containing all field values relevant to the 
            //         primary storage record
            return values;
        }


        #region CRUD Operations

        protected override OperationResult DoReadProcessData(StorageTableData data, CMFObjectReadArgs args)
        {
            // STEP 1: Read in core fields (ID, Name, Domain, Modified Date)
                OperationResult result = base.DoReadProcessData(data, args);
                if (result.HasFlag(OperationResult.Failure))
                    return result;  

            // STEP 2: Read in values
                var cmfType = this.GetCMFType();

                // FIELD: FieldIndex
                this._fieldIndex = data.GetValueAsInt32(cmfType.StorageField_FieldIndex);

                // FIELD: FieldIndex
                this._bitIndex = data.GetValueAsInt32(cmfType.StorageField_BitIndex);                

                // FIELD: Title
                this._title = data.GetValueAsString(cmfType.StorageField_Title, null);

                // FIELD: Description
                this._description = data.GetValueAsString(cmfType.StorageField_Description, null);

            // RETURN: SUCCESS
            return OperationResult.Success;
        }


        ///// <summary>
        ///// Ensures that the various properties making up this object's ID are 
        ///// filled (if not already) by the specified args. An exception will 
        ///// be thrown if the IDs are still invalid after processing.
        ///// </summary>
        ///// <param name="args"></param>
        //protected void FillIdentifiers(CMFObjectInitArgs args)
        //{


        //}

        #endregion // Instance Initialisation Operations

        #endregion // CMFObject Implementation






        #region Permission CMFType

        public class CMFType : CMFTypeBase
        {
            #region Constructors

            public CMFType(CMFSystem system)
                : base(system)
            {
            }

            #endregion // Constructors


            #region Public Methods

            /// <summary>
            /// Loads all defined objects of this type
            /// </summary>
            /// <param name="environment"> </param>
            /// <param name="args"> </param>
            /// <param name="result"> </param>
            /// <returns></returns>
            public OperationResult ReadAll(CMFEnvironment environment, CMFObjectReadArgs args, out IEnumerable<CMFObject> result)
            {
                object returnData;
                environment.StorageDevice.Read(
                    environment,
                    this,
                    null,
                    args,
                    new ReadArgs(
                        StorageTable,
                        StorageTable.Fields
                    ),
                    environment.StorageDevice.ReadDataHandler_InitMultipleObjects,
                    out returnData
                );

                if (returnData is IEnumerable<CMFObject>)
                {
                    result = returnData as IEnumerable<CMFObject>;
                    return OperationResult.Success;
                }

                result = null;
                return OperationResult.Failure;

            }

            #endregion // Public Methods


            #region CMFType Implementation


            protected override string DoGetTitle()
            {
                return "Permission";
            }
            protected override string DoGetDescription()
            {
                return "A permission defines a single type of access right that a user may have to an object.";
            }



            public override IList<ICMFObjectLibrary> GetLibraries(CMFEnvironment environment)
            {
                return new ICMFObjectLibrary[] { environment.Permissions };
            }

            public override CMFObjectInitArgs NewObjectInitArgs(CMFEnvironment environment, ObjectInitState state)
            {
                return new PermissionInitArgs(state);
            }

            public override CMFObject NewObject(CMFEnvironment environment)
            {
                return new Permission(environment);
            }

            protected override OperationResult DoInitializeStorage(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment, StorageSchemaInitializeArgs args)
            {
                var permType = Permission.CMFType.GetCMFType(environment.System);

                new Permission(
                    environment,
                    CMFPermissions.Traverse.ToPermissionInitArgs(this.System, ObjectInitState.New)
                )
                {
                    Title = "Traverse",
                    Description = "Access children of the object, even if the object itself cannot be read",
                }.Save();

                new Permission(
                    environment,
                    CMFPermissions.Read.ToPermissionInitArgs(this.System, ObjectInitState.New)
                )
                {
                    Title = "Read",
                    Description = "View contents of the object",
                }.Save();

                new Permission(
                    environment,
                    CMFPermissions.Write.ToPermissionInitArgs(this.System, ObjectInitState.New)
                )
                {
                    Title = "Write",
                    Description = "Modify the object",
                }.Save();

                new Permission(
                    environment,
                    CMFPermissions.Delete.ToPermissionInitArgs(this.System, ObjectInitState.New)
                )
                {
                    Title = "Delete",
                    Description = "Delete the object",
                }.Save();

                new Permission(
                    environment,
                    CMFPermissions.CreateInstance.ToPermissionInitArgs(this.System, ObjectInitState.New)
                )
                {
                    Title = "Create",
                    Description = "Create a new instance of the object, or a child within the object. This applies only to instances of certain types of object (e.g. classes and properties), or to children of container objects",
                }.Save();

                new Permission(
                    environment,
                    CMFPermissions.Delegate.ToPermissionInitArgs(this.System, ObjectInitState.New)
                )
                {
                    Title = "Delegate",
                    Description = "Assign permissions that the user already posesses to other users",
                }.Save();

                new Permission(
                    environment,
                    CMFPermissions.TakeOwnership.ToPermissionInitArgs(this.System, ObjectInitState.New)
                )
                {
                    Title = "Take Ownership / Manage Security",
                    Description = "Assign any permission to any user. Full control of security for the object.",
                }.Save();

                return OperationResult.Success | OperationResult.DataChanged;
            }


            public override StorageTableInfo StorageTable
            {
                get { return this.System.StorageSchema_RSCMFV1.Table_Permissions; }
            }

            public override StorageFieldInfo StorageField_ModifiedDate
            {
                get { return StorageTable.GetField(StorageFieldName_ModifiedDate); }
            }

            public override StorageFieldInfo StorageField_ModifiedUID
            {
                get { return StorageTable.GetField(StorageFieldName_ModifiedUID); }
            }


            #endregion // CMFType Implementation


            #region Public Properties

            public StorageFieldInfo StorageField_FieldIndex
            {
                get { return StorageTable.GetField(StorageFieldName_FieldIndex); }
            }

            public StorageFieldInfo StorageField_BitIndex
            {
                get { return StorageTable.GetField(StorageFieldName_BitIndex); }
            }

            public StorageFieldInfo StorageField_Title
            {
                get { return StorageTable.GetField(StorageFieldName_Title); }
            }

            public StorageFieldInfo StorageField_Description
            {
                get { return StorageTable.GetField(StorageFieldName_Description); }
            }




            

            #endregion


            #region Static Helper Methods

            /// <summary>
            /// Returns the single instance of this type defined within the specified CMFSystem. Each instance may be 
            /// configured differently with per-system options.
            /// </summary>
            /// <param name="system"></param>
            /// <returns></returns>
            public static Permission.CMFType GetCMFType(CMFSystem system)
            {
                return system.Types[GetKey(typeof(Permission.CMFType))] as Permission.CMFType;
            }

            #endregion // Static Helper Methods
        }

        #endregion // END: NamedCMFObject.CMFType
    }
}

// OLD CODE: Single integer Index --> Field/Bit indicies conversion

///// <summary>
///// Specifies which 32-bit field the permission is stored in
///// </summary>
//public int IndexField
//{
//    get
//    {
//        return (_index / 32);
//    }
//    set
//    {
//        throw new NotImplementedException();
//    }
//}

///// <summary>
///// Specifies which bit (0-31) the permission represents
///// </summary>
//public int IndexBit
//{
//    get
//    {
//        return (_index % 32);   // Returns 0 - 31
//    }
//    set
//    {
//        throw new NotImplementedException();
//    }
//}

//public int Index
//{
//    get { return _index; }

//}
