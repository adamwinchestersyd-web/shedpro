using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using Resolv.CMF.Schema;
using Resolv.CMF.Storage;
using Resolv.CMF.Storage.Data;
using Resolv.Extensions.System;

namespace Resolv.CMF.AccessControl
{
    #region Supporting Types

    /// <summary>
    /// Key for use with ACL Path objects
    /// </summary>
    public sealed class AclPathId : CMFIdentifierSimple<int>
    {
        public AclPathId(CMFSystem system, int id)
            : base(AclPath.CMFType.GetCMFType(system), id)
        {
            if (!AclPath.ObjectIdentifierIsValid(id) && !this.IsIndeterminate)
            {
                throw new InvalidOperationException(String.Format("Invalid Object Identifier ({0}) in new AclPathId!", id));
            }
        }

    }

    /// <summary>
    /// Type Safe Initialisation args for ACL Path
    /// </summary>
    public class AclPathInitArgs : CMFObjectInitArgs
    {
        #region Field Declarations

        #endregion // Field Declarations



        #region Constructors

        public AclPathInitArgs()
            : base()
        {
        }

        public AclPathInitArgs(ObjectInitState state)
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
                    var id = value as AclPathId;
                    if ((id == null) && (value != null))
                        throw new ArgumentException("Identifier for an ACL Path must be an AclPathIdentifier");

                // STEP 3: Store identifier
                    base.Identifier = value;
            }
        }

        public AclPathId AclPathId
        {
            get { return this.Identifier as AclPathId; }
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

                // RETURN: Valid
                return true;
            }
        }
    }


    #endregion


    /// <summary>
    /// ACL Path describes an inheritance path usable by Securable Objects
    /// </summary>
    public sealed class AclPath : CMFObjectBase<AclPath.CMFType>
    {
        #region Constants

        internal const string StorageFieldName_Id = "Id";
        internal const string StorageFieldName_LabelUp = "LabelUp";
        internal const string StorageFieldName_LabelDown = "LabelDown";
        internal const string StorageFieldName_Description = "Description";

        internal const string StorageFieldName_ModifiedDate = "ModifiedDate";
        internal const string StorageFieldName_ModifiedUID = "ModifiedUID";

        #endregion Constants


        #region Static Helper Methods

        public static bool ObjectIdentifierIsValid(int id)
        {
            return (id > 0) || (id == (1 << 31));
        }

        public static int BitIndexToBitValue(int bitIndex)
        {
            // Move 1 bit "left" by specified power (equivalent to "2^y" if ^ were an 
            // exponent operator - which it's not in c#)
            return 1 << bitIndex;
        }

        /// <summary>
        /// Returns a mask of Acl Path Ids that are assignable: either directly to the 
        /// specified target, or against the specified target for its children.
        /// </summary>
        /// <param name="target"></param>
        /// <param name="pathsSelected">Restrict the result mask to only the specified path ids</param>
        /// <returns></returns>
        public static int GetAssignablePathIds(ISecurableObject target, int pathsSelected = -1)
        {
            return (AclPath.GetPathIds(target.AclChildPathTypes) | AclPath.GetPathIds(target.AclDirectPathTypesEffective)) & pathsSelected;
        }

        /// <summary>
        /// Returns a combined mask of Path Ids from the specified list of Acl Paths
        /// </summary>
        /// <param name="paths"></param>
        /// <returns></returns>
        public static int GetPathIds(IEnumerable<AclPath> paths)
        {
            int result = 0;
            foreach (AclPath path in paths)
            {
                result |= path.Id;
            }

            return result;
        }

        /// <summary>
        /// Returns a list of Acl Path definitions, from the combined mask of path Ids specified
        /// </summary>
        /// <param name="environment"></param>
        /// <param name="pathIds"></param>
        /// <returns></returns>
        public static IList<AclPath> GetAclPaths(CMFEnvironment environment, int pathIds)
        {
            List<AclPath> result = new List<AclPath>(32);

            for (int i = 0; i < 32; i++)
            {
                int id = BitIndexToBitValue(i);
                if ((id & pathIds) != id)
                    continue;

                AclPath path;
                if (environment.AclPaths.TryGetItem(new AclPathId(environment.System, id), out path))
                {
                    result.Add(path);
                }
            }

            return result;
        }

        /// <summary>
        /// Returns a list of AclPath Id values, from the combined mask of path Ids specified
        /// </summary>
        /// <param name="pathIds"></param>
        /// <returns></returns>
        public static IList<int> GetAclPathsIdValues(int pathIds, bool ensurePathsExist = false, CMFEnvironment environment = null)
        {
            if (ensurePathsExist && environment == null)
            {
                throw new ArgumentNullException("environment", "If calling AclPath.GetAclPathsIdValues() with ensurePathsExist=TRUE an environment must be supplied");
            }

            List<int> result = new List<int>(32);

            for (int i = 0; i < 32; i++)
            {
                int id = BitIndexToBitValue(i);
                if ((id & pathIds) != id)
                    continue;

                if (ensurePathsExist)
                {
                    AclPath path;
                    if (!environment.AclPaths.TryGetItem(new AclPathId(environment.System, id), out path))
                        continue;
                }

                result.Add(id);
            }

            return result;
        }


        //public static int GetFilteredPathIds(IEnumerable<AclPath> pathsAvailable, int pathsSelected)
        //{
        //    int pathsFilter = GetPathIds(pathsAvailable);
        //    return pathsSelected & pathsFilter;
        //}





        #endregion


        #region Field Declarations

        private int _id;
        private string _labelUp;
        private string _labelDown;
        private string _description;

        #endregion  // Field Declarations


        public AclPath(CMFEnvironment environment) 
            : base(environment)
        {
            
        }

        public AclPath(CMFEnvironment environment, CMFObjectInitArgs args) 
            : this(environment)
        {
            this.Initialize(args);
        }

        public AclPath(CMFEnvironment environment, int id, string labelUp, string labelDown, ObjectInitState state = ObjectInitState.Virtual) 
            : this(environment)
        {
            this.Id = id;
            this.LabelUp = labelUp;
            this.LabelDown = labelDown;

            this.Initialize(new CMFObjectInitArgs(state));
        }

        /// <summary>
        /// Unique Identifier
        /// </summary>
        public int Id
        {
            get { return _id; }
            set { SetValueAndFlag(ref _id, value); }
        }

        /// <summary>
        /// Gets or sets the label that will be shown to users wherever this 
        /// permission is referenced as a chain of inheritance (i.e. "up" the path)
        /// </summary>
        public string LabelUp
        {
            get { return _labelUp; }
            set { SetValueAndFlag(ref _labelUp, value); }
        }

        /// <summary>
        /// Gets or sets the label that will be shown to users wherever this 
        /// permission is referenced as an assignable target (i.e. "down" the path)
        /// </summary>
        public string LabelDown
        {
            get { return _labelDown; }
            set { SetValueAndFlag(ref _labelDown, value); }
        }

        /// <summary>
        /// Gets or sets a description (1 - 2 sentances) that will be shown to users 
        /// in certain UI designs.
        /// </summary>
        public string Description
        {
            get { return _description; }
            set { SetValueAndFlag(ref _description, value); }
        }

        
        /// <summary>
        /// Returns True if this path is flagged in the specified bitmask
        /// </summary>
        /// <param name="pathIdMask"></param>
        /// <returns></returns>
        public bool IsSetInMask(int pathIdMask)
        {
            return ((this.Id & pathIdMask) == this.Id);
        }


        public int SetInMask(int pathIdMask)
        {
            return pathIdMask | this.Id;
        }

        public int UnsetInMask(int pathIdMask)
        {
            return pathIdMask & (~this.Id);
        }


        #region CMFObject Implementation

        public override CMFIdentifier Identifier
        {
            get { return new AclPathId(this.System, this.Id); }
        }


        protected override void DoFillReferencedObjectsInfo(List<CMFObjectReference> referencedObjects, ReferenceInfo filter)
        {
            // DO NOTHING: No Referenced Objects
        }


        protected override void DoFillIdentifiers(CMFObjectInitArgs args)
        {
            // STEP 1: Get args as native
                var argsNative = args as AclPathInitArgs;
                if (argsNative == null)
                    throw new ArgumentException("Invalid Init Args for ACL Path Object. Permission constructors expect args derived from AclPathInitArgs", "args");

            // STEP 2: Ensure ID is initialised
                // 2a) Field Index
                if (this.Id == 0)
                {
                    if (argsNative.AclPathId != null)
                    {
                        this.Id = argsNative.AclPathId.ObjectIdentifier;
                    }
                }

            // STEP 3: THROW an Exception if Field and Bit indicies are not valid
            if (!ObjectIdentifierIsValid(this.Id))
                throw new InvalidOperationException(String.Format("Invalid Id ({0}) for Acl Path under initialisation!", this.Id));
        }


        protected override FieldValueCollection DoGetIdentityFieldValues()
        {
            // STEP 1: Get native CMFType
                var cmfType = this.GetCMFType();
                var id = (AclPathId)this.IdentifierStored;

            // STEP 2: Validate ID fields
                if (!ObjectIdentifierIsValid(id.ObjectIdentifier))
                    throw new InvalidOperationException(String.Format("Invalid call to DoGetIdentityFieldValues. {0} object must have a value set for ID before calling InitExisting()", this.GetType().Name));

            // RETURN FieldValueCollection containing ID
            return new FieldValueCollection()
            {
                {cmfType.StorageField_Id, id.ObjectIdentifier},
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
                values.Add(cmfType.StorageField_Id, this.Id);
                values.Add(cmfType.StorageField_LabelUp, this.LabelUp);
                values.Add(cmfType.StorageField_LabelDown, this.LabelDown);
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
                this._id = data.GetValueAsInt32(cmfType.StorageField_Id);

            // FIELD: Labels
                this._labelUp = data.GetValueAsString(cmfType.StorageField_LabelUp, null);
                this._labelDown = data.GetValueAsString(cmfType.StorageField_LabelDown, null);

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



        #region ICMFCopyable<CMFObject> Support

        protected override void DoFillCopyInstance(CMFObject target, CMFEnvironment targetEnvironment, Extensions.System.CopyDepth depth)
        {
            // STEP 1: Call on base functionality
                base.DoFillCopyInstance(target, targetEnvironment, depth);

            // STEP 2: Get reference to native interface of target
                // An exception will be raised if supplied target is null or of wrong type
                var targetNative = GetFillCopyInstanceAs<AclPath>(target);

            // STEP 3: Copy Properties
                targetNative._labelDown = this._labelDown;
                targetNative._labelUp = this._labelUp;
                targetNative._description = this._description;
                targetNative._id = this._id;
        }

        #endregion // ICMFCopyable<CMFObject> Support



        #region AclPath CMFType

        public class CMFType : CMFTypeBase
        {
            /// <summary>
            /// Permissions assigned directly to TargetObject of ACL
            /// </summary>
            public static int AclPathIdValue_Object = 0x1;

            /// <summary>
            /// Permissions inheritable by children of object (for objects that have 
            /// a primary parent)
            /// </summary>
            public static int AclPathIdValue_ObjectChildren = 0x2;


            /// <summary>
            /// Permissions inheritable by entity instances (from their parent classes)
            /// </summary>
            public static int AclPathIdValue_EntityClassInstances = 0x10;


            /// <summary>
            /// Permissions inheritable by property values (from their parent property definition)
            /// </summary>
            public static int AclPathIdValue_PropertyValues = 0x20;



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
                return "ACL Path";
            }
            protected override string DoGetDescription()
            {
                return "An ACL (Access Control) path defines a type of inheritance relationship that users may inherit permissions to an object via. For example, permissions may be assigned to an entity class that are inherited by all entities of that type (using the Entity Class path).";
            }


            public override IList<ICMFObjectLibrary> GetLibraries(CMFEnvironment environment)
            {
                return new ICMFObjectLibrary[] { environment.AclPaths };
            }

            public override CMFObjectInitArgs NewObjectInitArgs(CMFEnvironment environment, ObjectInitState state)
            {
                return new AclPathInitArgs(state);
            }

            public override CMFObject NewObject(CMFEnvironment environment)
            {
                return new AclPath(environment);
            }

            protected override OperationResult DoInitializeStorage(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment, StorageSchemaInitializeArgs args)
            {
                var aclPathType = AclPath.CMFType.GetCMFType(environment.System);


                new AclPath(
                    environment,
                    new AclPathInitArgs(ObjectInitState.New) { AclPathId = aclPathType.AclPathId_Object }
                )
                {
                    LabelUp = "This object",
                    LabelDown = "This object",
                    Description = "Permissions directly applicable to the target object",
                }.Save();

                new AclPath(
                    environment,
                    new AclPathInitArgs(ObjectInitState.New) { AclPathId = aclPathType.AclPathId_ObjectChildren }
                )
                {
                    LabelUp = "Parent(s) of this object",
                    LabelDown = "Children of this object",
                    Description = "Permissions inheritable by children of this object",
                }.Save();

                new AclPath(
                    environment,
                    new AclPathInitArgs(ObjectInitState.New) { AclPathId = aclPathType.AclPathId_EntityClassInstances }
                )
                {
                    LabelUp = "This entity's class definition",
                    LabelDown = "Entities of this class",
                    Description = "Permissions inheritable by instances of this entity class",
                }.Save();

                new AclPath(
                    environment,
                    new AclPathInitArgs(ObjectInitState.New) { AclPathId = aclPathType.AclPathId_PropertyValues }
                )
                {
                    LabelUp = "This property's definition",
                    LabelDown = "This property's values",
                    Description = "Permissions inheritable by property values using this property definition",
                }.Save();


                return OperationResult.Success | OperationResult.DataChanged;
            }


            public override StorageTableInfo StorageTable
            {
                get { return this.System.StorageSchema_RSCMFV1.Table_ACLPaths; }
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

            public StorageFieldInfo StorageField_Id
            {
                get { return StorageTable.GetField(StorageFieldName_Id); }
            }

            public StorageFieldInfo StorageField_LabelUp
            {
                get { return StorageTable.GetField(StorageFieldName_LabelUp); }
            }

            public StorageFieldInfo StorageField_LabelDown
            {
                get { return StorageTable.GetField(StorageFieldName_LabelDown ); }
            }

            public StorageFieldInfo StorageField_Description
            {
                get { return StorageTable.GetField(StorageFieldName_Description); }
            }



            public AclPathId AclPathId_Object
            {
                get { return new AclPathId(this.System, AclPathIdValue_Object); }
            }

            public AclPathId AclPathId_ObjectChildren
            {
                get { return new AclPathId(this.System, AclPathIdValue_ObjectChildren); }
            }


            public AclPathId AclPathId_EntityClassInstances
            {
                get { return new AclPathId(this.System, AclPathIdValue_EntityClassInstances); }
            }

            public AclPathId AclPathId_PropertyValues
            {
                get { return new AclPathId(this.System, AclPathIdValue_PropertyValues); }
            }


            #endregion // Public Properties


            #region Static Helper Methods

            /// <summary>
            /// Returns the single instance of this type defined within the specified CMFSystem. Each instance may be 
            /// configured differently with per-system options.
            /// </summary>
            /// <param name="system"></param>
            /// <returns></returns>
            public static CMFType GetCMFType(CMFSystem system)
            {
                return system.Types[GetKey(typeof(CMFType))] as CMFType;
            }

            #endregion // Static Helper Methods
        }

        #endregion // END: NamedCMFObject.CMFType
    }
}
