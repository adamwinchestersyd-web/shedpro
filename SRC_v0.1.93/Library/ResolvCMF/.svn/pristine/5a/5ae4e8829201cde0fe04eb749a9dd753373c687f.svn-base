using System;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using Resolv.CMF.AccessControl;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Storage;
using Resolv.CMF.Storage.Data;
using Resolv.Extensions.System;
using ConnectionState = Resolv.CMF.Storage.StorageConnectionState;


// TODO: Implement a Flag for Loading state, which will suppress all OnChange type behaviour (including flagging "dirty")


namespace Resolv.CMF
{
    #region Argument Classes

    public class CMFObjectIdentifierChangeEventArgs : EventArgs
    {
        public CMFObjectIdentifierChangeEventArgs(CMFIdentifier oldIdentifier, CMFIdentifier newIdentifier)
        {
            this.OldIdentifier = oldIdentifier;
            this.NewIdentifier = newIdentifier;
        }

        public CMFIdentifier OldIdentifier { get; private set; }

        public CMFIdentifier NewIdentifier { get; private set; }

    }

    public class CMFObjectSaveArgs
    {
        private static CMFObjectSaveArgs _saveAllChildren;
        private static CMFObjectSaveArgs _saveAllReferenced;

        /// <summary>
        /// Save root object + all children (recursively)
        /// </summary>
        public static CMFObjectSaveArgs SaveAllChildren
        {
            get
            {
                return _saveAllChildren ?? (_saveAllChildren = new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllChildren, IsLocked = true} );
            }
        }

        /// <summary>
        /// Save root object + all children (recursively) + all referenced objects (recursively)
        /// </summary>
        public static CMFObjectSaveArgs SaveAllReferenced
        {
            get
            {
                return _saveAllReferenced ?? (_saveAllReferenced = new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced, IsLocked = true });
            }
        }


        private ObjectTreeDepth _depth;
        private bool _isLocked;


        /// <summary>
        /// Gets or sets a value that indicates whether the properties of this 
        /// args object are locked. Shared instances (such as the static "default" 
        /// instances) should set this to prevent code from inadvertently changing 
        /// the default args
        /// </summary>
        public bool IsLocked
        {
            get { return _isLocked; }
            set
            {
                if (_isLocked == value)
                    return;

                if (value == false)
                {
                    throw new ArgumentException("Cannot unlock a locked CMFObjectSaveArgs. To edit this object, it should be cloned to a new instance", "IsLocked");
                }

                _isLocked = true;   // The only accepted assignment is to Lock the object
            }
        }


        /// <summary>
        /// Specifies the depth that the save operation will recurse.
        /// </summary>
        public ObjectTreeDepth Depth
        {
            get { return _depth; }
            set
            {
                if (_depth == value)
                    return;

                if (this.IsLocked)
                    throw new ReadOnlyException();

                _depth = value;
            }
        }
    }


    /// <summary>
    /// Event args called when an object is initialised (either as a new, virtual 
    /// or existing object)
    /// </summary>
    public class CMFObjectInitializedEventArgs : EventArgs
    {
        public CMFObjectInitializedEventArgs(CMFObject cmfObject, CMFObjectInitArgs initArgs)
        {
            this.CMFObject = cmfObject;
            this.InitArgs = initArgs;
        }

        #region Public Properties

        /// <summary>
        /// Object that has been initialised
        /// </summary>
        public CMFObject CMFObject
        {
            get; private set;
        }

        /// <summary>
        /// Arguments used to initialise the target object
        /// </summary>
        public CMFObjectInitArgs InitArgs { get; private set; }


        #endregion // Public Properties
    }


    /// <summary>
    /// Event args used when an object is in the process of being deleted. External listeners have 
    /// the option to cancel the delete by setting Cancel to true.
    /// </summary>
    public class CMFObjectDeletingArgs : EventArgs
    {
        public CMFObjectDeletingArgs(bool committingImmediately)
        {
            this.CommittingImmediately = committingImmediately;
        }

        #region Public Properties

        /// <summary>
        /// Returns TRUE if the deletion will be immediately saved. This will cause a Writing event 
        /// and then a Write event
        /// </summary>
        public bool CommittingImmediately { get; private set; }

        /// <summary>
        /// This property can be set to TRUE in order to cancel the deletion
        /// </summary>
        public bool Cancel { get; set; }

        #endregion // Public Properties
    }


    public class CMFObjectWritingArgs : CMFObjectWriteArgs
    {
        public CMFObjectWritingArgs(WriteOperationType operationType, CMFObject sourceObject)
            : base(operationType, sourceObject)
        {
        }

        #region Public Properties

        public bool Cancel { get; set; }

        #endregion // Public Properties
    }

    public class CMFObjectWriteArgs : CMFEventArgs
    {
        public CMFObjectWriteArgs(WriteOperationType operationType, CMFObject sourceObject)
        {
            this.SourceObject = sourceObject;
            this.OperationType = operationType;
        }

        #region Public Properties

        public override CMFEnvironment Environment
        {
            get
            {
                if (this.SourceObject == null || this.SourceObject.Environment == null)
                    throw new Exception("CMFObjectWriteArgs not correctly initialised. Cannot get Environment reference due to null source object, or source object with null environment.");

                return this.SourceObject.Environment;
            }
        }

        public WriteOperationType OperationType { get; protected set; }

        /// <summary>
        /// Gets the object that was written
        /// </summary>
        public CMFObject SourceObject { get; protected set; }

        /// <summary>
        /// Records the "time" that the event was raised, in terms of a sequential serial 
        /// number, set by the CMFEnvironment in use
        /// </summary>
        public CMFSerial? Serial
        {
            get;
            set;
        }

        #endregion // Public Properties

        protected override CMFEventArgs DoNewCopyInstance(CMFEnvironment environment, CopyDepth depth)
        {
            var objectLocal = (this.SourceObject != null) 
                ? this.SourceObject.CopyAs<CMFObject>(environment, depth)
                : null;

            return new CMFObjectWriteArgs(this.OperationType, objectLocal);
        }

        protected override void DoFillCopyInstance(CMFEventArgs target, CMFEnvironment targetEnvironment, CopyDepth depth)
        {
            // STEP 1: Get reference to native interface of target
                CMFObjectWriteArgs targetNative = Converters.CastTo<CMFObjectWriteArgs>(
                    target, 
                    "Unexpected taget type during ICMFCopyable Copy operation. Expected {0} but got {1}", 
                    ensureNonNull:true
                );

            // STEP 2: Copy Properties
                // 2a) Copy simple properties
                targetNative.Serial = this.Serial;
                targetNative.OperationType = this.OperationType;

                // 2b) Ensure that SourceObject reference is from the specified target environment
                if (depth == CopyDepth.InstanceAndPropertiesAndChildren || (this.SourceObject != null && (this.SourceObject.Environment != targetEnvironment)))
                {
                    targetNative.SourceObject = this.SourceObject.CopyAs<CMFObject>(targetEnvironment, CopyDepth.InstanceAndPropertiesAndChildren);
                } else
                {
                    targetNative.SourceObject = this.SourceObject;
                }
        }
    }


    #endregion // Argument Classes


    public delegate void CMFObjectEventHandler(CMFObject sender, EventArgs e);

    public delegate void CMFObjectInitializedEventHandler(CMFObject sender, CMFObjectInitializedEventArgs e);

    public delegate void CMFObjectDeletingEventHandler(CMFObject sender, CMFObjectDeletingArgs e);
    public delegate void CMFObjectWritingEventHandler(CMFObject sender, CMFObjectWritingArgs e);
    public delegate void CMFObjectWriteEventHandler(CMFObject sender, CMFObjectWriteArgs e);

    public delegate void CMFObjectIdentifierChangeEventHandler(CMFObject sender, CMFObjectIdentifierChangeEventArgs e);


    /// <summary>
    /// Base class for all persistable objects in the CMF. Provides a basic framework for persistence.
    /// </summary>
    public abstract class CMFObject : ICMFCopyable, IEquatable<CMFObject>, INotifyPropertyChanged
        // ICloneable
    {
        #region Field Declarations

        private static readonly CMFObjectSaveArgs DefaultSaveArgsCMFObject = new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllChildren, IsLocked = true };

        private CMFType _type;

        private ObjectState _state;
        private DateTime _synchronizedDate; // TODO: Consider if this should be a CMF Serial

        // Holds the current identifier for this object in storage
        private CMFIdentifier _identifierStored;

        private ObjectDetailLevel _detail = ObjectDetailLevel.NONE;

        // Last modified date (either local changes, or last modified in DB)
        private DateTime _modifiedDate;     

        // Last modified user id
        private Guid _modifiedUid;

        private object _syncRoot = new object();

        private MessageCollection _validationMessages;

        #endregion // Field Declarations


        #region Static Members

        /// <summary>
        /// Returns true if the two object instances refer to the same object - but 
        /// not necessarily the same object instance in memory. The test is based 
        /// on the two objects having the same ID. Note that this does not verify 
        /// whether the (in-memory) contents of one object instance are different 
        /// from the other.
        /// </summary>
        /// <param name="a"></param>
        /// <param name="b"></param>
        /// <returns></returns>
        public static bool ObjectReferencesAreEqual(ICMFObject a, ICMFObject b)
        {
            if ((a == null) && (b == null))
                return true;

            if (a == null || b == null)
                return false;

            // Neither reference is null. Check that both have valid identifiers
            var aId = a.Identifier;
            var bId = b.Identifier;
            if (aId == null || bId == null)
                return false;

            return (aId.Equals(bId));
        }


        #endregion // Static Members



        #region Constructors

        protected CMFObject(CMFEnvironment environment) 
        {
            if (environment == null)
                throw new ArgumentNullException("environment");

            this.Environment = environment;
            this.State = ObjectState.UNINITIALIZED;
        }

        #endregion // Constructors



        #region Events

        public CMFIdentifier IdentifierStored
        {
            get { lock (_syncRoot) { return this._identifierStored ?? this.Identifier; } }
            protected set
            {
                lock (_syncRoot)
                {
                    this._identifierStored = value;
                }
            }
        }


        public event CMFObjectIdentifierChangeEventHandler IdentifierChanged;

        protected virtual void OnIdentifierChanged(CMFObjectIdentifierChangeEventArgs e)
        {
            // STEP 1: RAISE IdentifierChanged event
                CMFObjectIdentifierChangeEventHandler handler = IdentifierChanged;
                if (handler != null) handler(this, e);

            // STEP 2: RAISE PropertyChanged event
                this.OnPropertyChanged("Identifier");
        }

        public event CMFObjectInitializedEventHandler Initialized;

        protected virtual void OnInitialized(CMFObjectInitializedEventArgs e)
        {
            CMFObjectInitializedEventHandler handler = this.Initialized;
            if (handler != null) handler(this, e);
        }


        public event CMFObjectEventHandler Deleted;

        protected virtual void OnDeleted(EventArgs e)
        {
            CMFObjectEventHandler handler = Deleted;
            if (handler != null) handler(this, e);
        }

        
        public event CMFObjectDeletingEventHandler Deleting;

        protected virtual void OnDeleting(CMFObjectDeletingArgs e)
        {
            CMFObjectDeletingEventHandler handler = Deleting;
            if (handler != null)
            {
                handler(this, e);
            }
        }

        public event CMFObjectWritingEventHandler Writing;

        public event CMFObjectWriteEventHandler Written;


        /// <summary>
        /// Method is called on completion of a successful write.
        /// </summary>
        /// <param name="e"></param>
        protected virtual void OnWritten(CMFObjectWriteArgs e)
        {
            CMFObjectWriteEventHandler handler = Written;
            if (handler != null) handler(this, e);

            if (this.Environment != null)
                this.Environment.OnObjectWrite(this, e);
        }

        #endregion




        // TODO: Replace this with a ReaderWriterLock mechanism for better performance
        protected object SyncRoot
        {
            get { return _syncRoot ?? (_syncRoot = new object()); }
        }


        #region Public Properties

        /// <summary>
        /// Reference to the root CMF System, required for all loading / saving / schema enquiries
        /// </summary>
        public CMFSystem System
        {
            get { return Environment.System; }
        }


        /// <summary>
        /// Reference to the CMF Environment this instance is working within
        /// </summary>
        public CMFEnvironment Environment { get; private set; }


        /// <summary>
        /// Returns the instance of the associated CMFType class within the current 
        /// System, cast to the specified type.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public T GetCMFType<T>() where T : CMFType
        {
            // STEP 1: Cache CMFType reference if not already fetched
                if (this._type == null)
                    this._type = this.System.Types[this.CMFTypeInfo];

            // STEP 2: If CMF Type is still null then we have a problem
                if (this._type == null)
                    throw new Exception("Internal Error. CMF Object type has not been implemented correctly. There is no CMF Type associated with this object");

            // STEP 3: Ensure Type fetched is of the correct CLR type
                T result = this._type as T;

                if (result == null)
                    throw new ArgumentException(
                        String.Format(
                            "CMF Type requested ({0}) is not type-compatible with the CMF type associated with this object ({1})", 
                            typeof(T).Name,
                            this._type.GetType().Name
                        )
                    );

            return result;
        }

        /// <summary>
        /// Returns information about whether the object exists in the persistent store 
        /// and if it is currently synchronised (saved)
        /// </summary>
        public virtual ObjectState State
        {
            get { lock (SyncRoot) { return _state; } }
            protected set
            {
                ObjectState statePrevious = this.State;
                if (statePrevious == value) return;

                lock (SyncRoot) { _state = value; }

                // Don't flag change due to this property. RAISE events
                OnStateChanged(value, statePrevious);
                OnPropertyChanged("State");
            }
        }


        public bool IsInitialized
        {
            get
            {
                // RETURN: TRUE if either of the existing, virtual or new flags is set
                return this.State.IsInitialized();
            }
        }


        public bool IsVirtual
        {
            get { return this.State.IsVirtual(); }
        }

        public bool IsExisting
        {
            get { return this.State.IsExisting(); }
        }

        public bool IsNew
        {
            get { return this.State.IsNew(); }
        }

        public virtual bool IsSynchronized
        {
            get { return this.State.IsSynchronized(); }
        }


        /// <summary>
        /// Returns TRUE if the object's properties have been checked for validity. This 
        /// does not mean that the object's properties are valid. To check whether an 
        /// object is valid check IsValid instead.
        /// </summary>
        public bool IsValidated
        {
            get { return this.State.IsValidated(); }
        }


        /// <summary>
        /// Returns TRUE if all property values in memory are valid. Will perform 
        /// validation automatically if it is queued.
        /// </summary>
        public bool IsValid
        {
            get 
            { 
                var state = this.State;
                if (!state.IsValidated())
                {
                    // Re-check state
                    state = this.State;
                }

                return state.IsValid();
            }
        }


        /// <summary>
        /// Perform validation if required. Optionally, validation may be forced.
        /// </summary>
        /// <param name="forceValidate"></param>
        public void Validate(bool forceValidate = false)
        {
            // STEP 1: ABORT if nothing to do (not being forced to 
            //         validate and already validated)
                if (!forceValidate && this.IsValidated)
                    return;

            // STEP 2: Perform validation and fill validation messages collection (will 
            //         be optionally initialised and populated by DoValidate implementation. 
            //         FLAG validated
                MessageCollection validationMessages = null;
                FlagValidated(
                    this.DoValidate(forceValidate, ref validationMessages)
                );

            // STEP 3: Store validation messages
                this._validationMessages = validationMessages;

        }


        public bool IsDeleted
        {
            get { return this.State.IsDeleted(); }
        }

        public bool IsDeletePending
        {
            get { return this.State.IsDeletePending(); }
        }


        public bool IsReading
        {
            get { return this.State.IsReading(); }
        }

        public bool IsWriting
        {
            get { return this.State.IsWriting(); }
        }

        public bool IsDeleting
        {
            get { return this.State.IsDeleting(); }
        }



        /// <summary>
        /// Gets the level of detail currently loaded for the object. Any detail not 
        /// loaded will be loaded on demand
        /// </summary>
        public ObjectDetailLevel Detail
        {
            get { lock (SyncRoot) { return _detail; } }
            protected set
            {
                lock (SyncRoot)
                {
                    if (_detail == value)
                        return;

                    _detail = value;
                }

                // Don't flag change due to this property
                OnPropertyChanged("Detail");
            }
        }


        /// <summary>
        /// Date that the object was last synchronised with the database (either 
        /// saved or loaded)
        /// </summary>
        public DateTime SynchronizedDate
        {
            get { lock (SyncRoot) { return _synchronizedDate; } }
            protected set
            {
                lock (SyncRoot)
                {
                    if (_synchronizedDate == value)
                        return;

                    _synchronizedDate = value;
                }

                // Don't flag change due to this property
                OnPropertyChanged("SynchronizedDate");
            }
        }

        public DateTime SynchronizedDateLocal
        {
            get
            {
                DateTime result = this.SynchronizedDate;
                return result.ToLocalTime();
            }
        }


        /// <summary>
        /// Date that object was last modified. This value is persistent, so will be 
        /// recorded in the database / re-loaded from the database between application runs
        /// </summary>
        public DateTime ModifiedDate
        {
            get { lock(SyncRoot) {return _modifiedDate;} }
            set
            {
                lock (SyncRoot)
                {
                    if (this._modifiedDate == value)
                        return;

                    this._modifiedDate = value;
                }
                
                // Don't flag change due to this property
                OnPropertyChanged("ModifiedDate");
            }
        }

        public DateTime ModifiedDateLocal
        {
            get 
            { 
                DateTime result = this.ModifiedDate;
                return result.ToLocalTime();
            }
        }


        /// <summary>
        /// Gets or sets the ID of the user who last modified this object
        /// </summary>
        public Guid ModifiedUID
        {
            get { lock (SyncRoot) { return _modifiedUid; } }
            set
            {
                SetValueAndFlagWithEvent<Guid>(new string[] {"ModifiedUID", "ModifiedUser"}, ref _modifiedUid, value);
            }
        }

        /// <summary>
        /// Gets or sets the User who last modified this object
        /// </summary>
        public Entity ModifiedUser
        {
            get 
            {
                return this.Environment.GetEntity(_modifiedUid, ObjectDetailLevel.Summary);
            }
            set
            {
                if (SetNamedCMFObjectReferenceAndFlag(ref _modifiedUid, value))
                {
                    OnPropertyChanged("ModifiedUID");
                    OnPropertyChanged("ModifiedUser");
                }
            }
        }

        #endregion // Public Properties





        #region Public Methods

        /// <summary>
        /// Initialises the object with optional arguments. If the argsAreOptional parameter is 
        /// set to true and null arguments are passed the object will remain uninitialised. If 
        /// argsAreOptional is false then this method behaves the same way as the single 
        /// parameter overload (and throws an ArgumentNullException)
        /// </summary>
        /// <param name="args"></param>
        /// <param name="argsAreOptional"> </param>
        /// <returns></returns>
        protected OperationResult Initialize(CMFObjectInitArgs args, bool argsAreOptional)
        {
            // STEP 1: Check state and arguments
                // 1a) Ensure we don't call Initialize more than once
                if (State.IsInitialized())
                    throw new InvalidOperationException("Cannot call Init on a CMF Object that is already initialised");

                // 1b) Perform any pre-initialisation (constructor-related setup)
                if (!this.DoPreInitialize(args).IsSuccess())
                {
                    throw new Exception(String.Format("Failure during pre-initialisation in CMF object {0}", this.GetCMFType<CMFType>().Title));
                }

                // 1c) Check that args are provided. If none are provided than silently 
                //     return if we have been invoked as an "optional" process.
                if (args == null)
                {
                    if (!argsAreOptional)
                        throw new ArgumentNullException("args");

                    return OperationResult.Success | OperationResult.Cancelled;
                }

                // 1c) Abort if nothing further to do
                if (args.State == ObjectInitState.UNINITIALIZED)
                {
                    return (OperationResult.Success | OperationResult.Cancelled);
                }

            // STEP 2: Perform basic checks on initialisation args
                this.DoInitializeValidateArgs(args);

            // STEP 3: Perform initialisation depending on state
                OperationResult result;
                switch (args.State)
                {
                    case ObjectInitState.Virtual:
                        this.FlagReading(true);
                        result = this.DoInitializeVirtual(args);
                        this.FlagReading(false);

                        if (result.IsSuccess())
                        {
                            this.FlagVirtual();
                            result |= OperationResult.DataChanged;
                        }
                        break;

                    case ObjectInitState.New:
                        this.FlagReading(true);
                        result = DoInitializeNew(args);
                        this.FlagReading(false);

                        if (result.IsSuccess())
                        {
                            this.FlagNew();
                            result |= OperationResult.DataChanged;
                        }

                        break;

                    case ObjectInitState.Existing:
                        result = DoInitializeExisting(args);

                        if (result.IsSuccess())
                        {
                            // FLAG existing state is done by the Read method
                            result |= OperationResult.DataChanged;
                        }

                        break;

                    default:
                        throw new ArgumentException(String.Format("Unrecognised State ({0}) in InitArgs", args.State), "args");
                }


            // STEP 4: Perform custom actions after object is initialised and flagged initialised, such as 
            //         registering the object with the relevant environment collection
                this.DoPostInitialize(args);

            // STEP 4: Call OnInitialized event invocator
                this.OnInitialized(new CMFObjectInitializedEventArgs(this, args));

            // RETURN: SUCCESS | Failure
            return result;
        }


        /// <summary>
        /// Initialises the object to a specified state (new object, existing object with details 
        /// loaded from storage, new virtual object that is non-persistable)
        /// </summary>
        /// <param name="args"></param>
        /// <returns></returns>
        public OperationResult Initialize(CMFObjectInitArgs args)
        {
            return this.Initialize(args, false);
        }


        internal OperationResult InitializeExisting(object data, CMFObjectReadArgs readArgs)
        {
            // STEP 1: Delegate to implementation to process data
                var result = this.DoReadProcessData(data, readArgs);

            // STEP 2: FLAG object initialised if data read was successful
                if (result.IsSuccess())
                {
                    InitializeExisting_FlagSuccess(readArgs);
                }

            // RETURN: Result of processing data
            return result;
        }

        internal OperationResult InitializeExisting(StorageTableData data, CMFObjectReadArgs readArgs)
        {
            // STEP 1: Delegate to implementation to process data
                var result = this.DoReadProcessData(data, readArgs);

            // STEP 2: FLAG object initialised if data read was successful
                if (result.IsSuccess())
                {
                    InitializeExisting_FlagSuccess(readArgs);
                }

            // RETURN: Result of processing data
            return result;
        }

        private void InitializeExisting_FlagSuccess(CMFObjectReadArgs readArgs)
        {
            // FLAG: Object Existing + Synchronised
            this.FlagSynchronized();

            // FLAG: Object Valid (since values loaded from storage must be valid)
            this.FlagValidated(true);

            // FLAG: Detail level loaded
            this.Detail |= readArgs.LoadDetail;

            // FLAG: Arguments used for reading (so we can use them for re-reading later)
            this.ReadArgs = readArgs; 
        }



        /// <summary>
        /// Sets the initial state for the object, using default arguments and the specified 
        /// state (new, virtual, existing). This is an alternative to calling Initialize that 
        /// is convenient for use with the c# object initialiser syntax.
        /// <code>
        /// var myObject = new NamedCMFObjectDerivedType(environment) 
        /// {
        ///     Id = Guid.NewGuid(),
        ///     Name = "MyObject",
        ///     InitialState = ObjectInitState.New
        /// }
        /// </code>
        /// </summary>
        public ObjectInitState InitialState
        {
            set { this.Initialize(this.GetCMFType<CMFTypeBase>().NewObjectInitArgs(this.Environment, value)); }
        }



        public OperationResult Save()
        {
            return Save(GetDefaultSaveArgs());
        }


        public OperationResult Save(CMFObjectSaveArgs args)
        {
            // STEP 1: Check input
                if (args == null)
                    throw new ArgumentNullException("args");

            // STEP 2: Determine whether we should attempt to open a transaction
                var storageDevice = this.Environment.StorageDevice;
                bool transactionEnabled = storageDevice.SupportsTransactions;

                if (transactionEnabled && !storageDevice.SupportsNestedTransactions)
                    transactionEnabled = (storageDevice.CurrentOpenTransaction == null);    // Don't try to open a nested transaction if storage device doesn't support it

            // STEP 3: Call protected Save method to do the work
                return Save(null, null, transactionEnabled, null, args);
        }


        /// <summary>
        /// Gets default save arguments for this object
        /// </summary>
        /// <returns></returns>
        protected virtual CMFObjectSaveArgs GetDefaultSaveArgs()
        {
            return DefaultSaveArgsCMFObject;
        }



        public OperationResult Delete(bool commitImmediately)
        {
            // STEP 1: Abort if nothing to do
                if (!commitImmediately && this.IsDeletePending)
                    return OperationResult.Success | OperationResult.Cancelled;

                if (this.IsDeleted)
                    return OperationResult.Success | OperationResult.Cancelled;

                if (this.IsDeleting)
                    return OperationResult.Failure | OperationResult.Cancelled;

            // STEP 2: RAISE Deleting event and provide an opportunity to cancel
                var deletingArgs = new CMFObjectDeletingArgs(commitImmediately);
                this.FlagDeleting(true);
                this.OnDeleting(deletingArgs);
                if (deletingArgs.Cancel)
                {
                    this.FlagDeleting(false);
                    return OperationResult.Failure | OperationResult.Cancelled;
                }

            // STEP 3: Delete child objects Recursively
                CMFObjectReferenceCollection references = this.GetReferencedObjectsInfo(ReferenceInfo.TargetIsChild);
                foreach (CMFObjectReference childReference in references)
                {
                    // TODO: Combine result of child deletion and consider aborting on failure?
                    childReference.Target.Delete(commitImmediately);
                }

            // STEP 4: FLAG deleted (and modified)
                this.State |= (ObjectState.Deleted);
                this.FlagDeleting(false);
                this.FlagChanged();
                OperationResult result = OperationResult.Success | OperationResult.DataChanged;

            // STEP 5: RAISE Deleted event
                this.OnDeleted(EventArgs.Empty);

            // STEP 6: Remove object from persistent storage if instructed
                if (commitImmediately)
                {
                    var storageDevice = this.Environment.StorageDevice;
                    bool transactionEnabled = storageDevice.SupportsTransactions;

                    if (transactionEnabled && !storageDevice.SupportsNestedTransactions)
                        transactionEnabled = (storageDevice.CurrentOpenTransaction == null);    // Don't try to open a nested transaction if storage device doesn't support it

                    result = result.CombineLinked(this.Save(null, null, transactionEnabled, null, new CMFObjectSaveArgs() {Depth = ObjectTreeDepth.AllReferenced}));
                }

            // RETURN: Result of delete operation
            return result;

        }


        public OperationResult Refresh(CMFObjectReadArgs args, bool forceRefresh = false)
        {
            // STEP 1: Test to see if specified args are the same as last used
                if (Equals(this.ReadArgs, args))
                {
                    // Read args are identical to the last used read args. Call on basic Refresh method to only perform 
                    // refresh if data in storage has changed
                    return this.Refresh(forceRefresh);
                }
                
            // STEP 2: Args differ from last used. Call on Read to read the specified data
                return this.Read(args);
        }


        public OperationResult Refresh(bool forceRefresh = false)
        {
            DateTime modifiedDate;

            // STEP 1: Ensure that this object actually exists in the database
                if (!this.IsExisting)
                    return OperationResult.Failure | OperationResult.Cancelled;

            // STEP 2: Read last modified date from database, and re-load this object if the database copy has changed since it was last read
                if (!forceRefresh)
                {
                    if (!DoReadModifiedDate(this.Environment.StorageDevice, out modifiedDate).IsSuccess())
                        throw new Exception("CMF Error. Object implementation was not able to successfully establish last modified date for object");

                    if (modifiedDate <= _synchronizedDate)
                    {
                        // RETURN: Success, but nothing changed
                        return OperationResult.Success | OperationResult.Cancelled;
                    }                    
                }

            // RETURN: Result of re-load
            return Read(this.ReadArgs);
        }




        #endregion // Public Methods





        #region Protected Members


        /// <summary>
        /// Stores the read args last used to read
        /// </summary>
        protected CMFObjectReadArgs ReadArgs { get; set; }


        /// <summary>
        /// Returns a reference to the active storage device. Throws exceptions if the necessary references are missing
        /// </summary>
        protected StorageDevice GetStorageDevice(bool requireOpenConnection = false)
        {
            if (this.System == null)
                throw new InvalidOperationException("CMF object not initialised correctly with a valid system reference");

            StorageDevice result = this.Environment.StorageDevice;
            if (result == null)
                throw new InvalidOperationException("CMF object not associated with valid CMF system. The system is not initialised with a Storage Device.");
            else if (requireOpenConnection && (result.ConnectionState != ConnectionState.Open))
                throw new InvalidOperationException("CMF object requires that the associated CMFSystem is linked to a connected Storage Device");
            else
                return result;
        }


        protected void ValidateEnvironmentForPersist()
        {
            if (this.Environment == null)
                throw new InvalidOperationException("Cannot save or load CMFObject until it is initialised with a valid CMFEnvironment reference");

            if (this.System == null)
                throw new InvalidOperationException("Cannot save or load CMFObject until it is initialised with a valid CMFSystem reference");

            if ((this.Environment.StorageDevice == null) || (this.Environment.StorageDevice.ConnectionState != ConnectionState.Open))
                throw new InvalidOperationException("CMFSystem must be initialised with a valid Storage Device, with its connection opened before PersistentObject can be saved or loaded");
        }


        protected OperationResult Read(CMFObjectReadArgs args)
        {
            // STEP 1: Initialise Result
                OperationResult result = OperationResult.Failure;

            // STEP 2: Check System is Available and Connected
                this.ValidateEnvironmentForPersist();

            try 
            {
                // STEP 3: FLAG: Loading
                    this.FlagReading(true);

                // STEP 4: Call on implementor to read from storage and populate this object's fields
                    if (DoRead(this.Environment.StorageDevice, args).IsSuccess())
                    {
                        // TODO: Make thread-safe by providing a member to FLAG that this object is 
                        //       loading (such a state should kill off change events too). State member 
                        //       should be accessible only through thread safe setting (provide locking 
                        //       object)

                        result = OperationResult.Success | OperationResult.DataChanged;
                    }
                    else
                    {
                        // TODO: Decide on proper procedure for "not found" scenarios
                        result = OperationResult.Failure | OperationResult.SystemError;
                    }
            }
            finally
            {
                // STEP 5: FLAG: Normal
                    this.FlagReading(false);
            }

            // RETURN: Success, or Failure
            return result;
        }


        protected OperationResult Save(CMFObject saveStartpoint, Dictionary<CMFIdentifier, CMFObject> saveStack, bool transactionEnabled, StorageTransactionInfo transaction, CMFObjectSaveArgs args)
        {
            // DEBUG CODE:
            //Debug.Print(">>> Save called on CMFObject ID:\"{0}\"", this.Identifier);

            // TODO: Consider generating "save" date once, storing it and passing it to both 
            //       PerformCreate/Update method *and* FlagSynchronized method (this would 
            //       ensure exact match between date in DB and in memory)

            // STEP 1: Prevent infinite recursion by aborting a recursive save that points back at the starting point
                if (saveStartpoint == this)
                    return OperationResult.Success | OperationResult.Cancelled;

                if ((saveStack != null) && saveStack.ContainsKey(this.Identifier))
                    return OperationResult.Success | OperationResult.Cancelled;

            // STEP 2: Initialise "start point" reference
                if (saveStartpoint == null)
                    saveStartpoint = this;

            // STEP 3: Check state is valid for save
                // Ensure System is valid and connected
                ValidateEnvironmentForPersist();

                // Ensure Object State is valid for save
                if (!this.IsInitialized && !this.IsDeleted)
                    throw new InvalidOperationException(
                        "Content object is not in a valid state to save. It must be initialised first!"
                    );

            // STEP 4: Record this item in the "save stack" (prior to possibly aborting if there 
            //         are no changes)
                if (saveStack == null)
                    saveStack = new Dictionary<CMFIdentifier, CMFObject>();

                saveStack.Add(this.Identifier, this);

            // STEP 5: Check to see if save is required
                if ( this.IsSynchronized || this.IsDeleted )
                    return OperationResult.Success | OperationResult.Cancelled; // Nothing to do

            // STEP 6: Determine type of operation to perform
                WriteOperationType opType;
                if (this.IsExisting)
                    opType = this.IsDeletePending ? WriteOperationType.Delete : WriteOperationType.Update;
                else
                    opType = WriteOperationType.Create;

            // STEP 7: Perform CREATE or UPDATE as appropriate
                OperationResult result = OperationResult.Success | OperationResult.Cancelled;
                CMFObjectWritingArgs writingArgs = new CMFObjectWritingArgs(opType, this);
                bool doTransactionClose = false;
                bool doBatchFinish = false;

                try
                {
                    doBatchFinish = this.Environment.TryBatchEditBegin();

                    // 7a) FLAG Write in progress
                    this.FlagWriting(true);

                    // 7b) Perform custom "before write" actions
                    this.OnWriting(writingArgs);

                    // 7c) Perform write operation
                    if (!writingArgs.Cancel)
                    {
                        // Begin transaction
                        if ((transaction == null) && transactionEnabled)
                        {
                            this.Environment.StorageDevice.TransactionStart("CMFObjectSave", out transaction);
                            doTransactionClose = true;
                        }

                        // DEBUG CODE:
                        //Debug.Print(">>> Saving dependencies of CMFObject ID:\"{0}\"", this.Identifier);

                        // Get information about all objects referenced by THIS object
                        CMFObjectReferenceCollection references = this.GetReferencedObjectsInfo();             

                        // 7d) Recursively SAVE dependencies of this object
                        this.SaveDependencies(saveStartpoint, saveStack, transactionEnabled, transaction, args, references);

                        // DEBUG CODE:
                        //Debug.Print(">>> SAVING CMFObject ID:\"{0}\"", this.Identifier);

                        // 7e) Write *this* object
                        switch (opType)
                        {
                            case WriteOperationType.Create:
                                result = DoCreate(this.Environment.StorageDevice);
                                break;

                            case WriteOperationType.Update:
                                result = DoUpdate(this.Environment.StorageDevice);
                                break;

                            case WriteOperationType.Delete:
                                result = DoDelete(this.Environment.StorageDevice);
                                break;

                            default:
                                throw new Exception("Unexpected value for opType (was not Create, Update, or Delete)");
                        }

                        // Call SaveDependents and OnWrite following Perform[Create|Update|Delete]()
                        if (result.IsSuccess())
                        {
                            // 7f) recursively save child objects that depend on this one
                            // TODO: This may not work properly in its present form - particularly if there are circular 
                            //       dependencies, since objects saved as Dependencies will be in the save stack. May need 
                            //       to add the saveStack conditional code in the SaveDependencies / SaveDependents methods, 
                            //       rather than at the beginning of this method. My brain hurts!
                            this.SaveDependents(saveStartpoint, saveStack, transactionEnabled, transaction, references, args);

                            // 7g) Call custom "on write" actions
                            result = result.CombineLinked( this.OnWrite(new CMFObjectWriteArgs(opType, this)) );
                        }
                    }

                    // 7h) Throw error on failure
                    if (!result.IsSuccess())        // Result is initialised to success + cancelled, so even if cancelled result will still be success
                        throw new Exception(String.Format("RsCMF: Error when performing {0} operation on object", opType.ToString()));

                }
                catch
                {
                    // Cancel transaction
                    if ((doTransactionClose) && (transaction != null) && (transaction.IsRunning))
                    {
                        this.Environment.StorageDevice.TransactionCancel(transaction);
                        doTransactionClose = false;
                    }

                    // re-throw exception
                    throw;
                }
                finally
                {
                    // Commit transaction
                    if ((doTransactionClose) && (transaction != null) && (transaction.IsRunning))
                    {
                        this.Environment.StorageDevice.TransactionCommit(transaction);
                    }

                    // Cancel Batch edit
                    if (doBatchFinish)
                    {
                        this.Environment.BatchEditFinish();
                    }

                    // 3i) FLAG: Write finished
                    FlagWriting(false);
                }

            // STEP 8: Update Object State. This code will not be reached if an exception was thrown in the previous code
                if (result.IsSuccess() && !result.IsCancelled())
                {
                    // Unset New flag
                    lock (SyncRoot)
                    {
                        // Get local copy of state
                        var state = this.State;

                        // UN-Set New Flag
                        state &= (~ObjectState.New);

                        // Set or Unset Existing Flag as appropriate
                        if (opType == WriteOperationType.Delete)
                        {
                            state &= (~ObjectState.Existing);                            
                        }
                        else
                        {
                            state |= ObjectState.Existing;
                        }

                        this.State = state;
                    }

                    // FLAG: Synchronised
                    FlagSynchronized();

                    // RAISE: Written event
                    this.OnWritten(new CMFObjectWriteArgs(opType, this));
                }

            // RETURN: Result of create/update operation
            return result;
        }


        protected void SaveDependencies(CMFObject saveStartPoint, Dictionary<CMFIdentifier, CMFObject> saveStack, bool transactionEnabled, StorageTransactionInfo transaction, CMFObjectSaveArgs args, CMFObjectReferenceCollection references) 
        {
            // STEP 2: Ensure dependencies are saved first
                foreach (CMFObjectReference reference in references)
                {
                    if (reference.Target == this)
                    {
                        // Prevent infinite loop by ignoring references that point back to the original object.
                        continue;
                    }

                    // Ignore virtual objects
                    if (reference.Target.IsVirtual)
                        continue;

                    // Ignore items that are not dependencies of the source
                    if (!reference.Info.HasFlag(ReferenceInfo.TargetIsSourceDependency))
                        continue;

                    // Check for circular dependencies
                    if (reference.Info.HasFlag(ReferenceInfo.SourceIsTargetDependency))
                    {
                        // We have a circular dependency (source is target dependency + target is source dependency).
                        if (reference.Target.IsNew)
                        {
                            // TODO: Implement procedure to store circular dependencies by setting temporary null reference, saving both objects, then creating the link
                            throw new NotImplementedException("Circular references between CMF objects are not supported at the present time");                            
                        }

                        // If a circular dependency has been successfully created by some manual means then we can leave it in place
                    }

                    // Filter dependencies based on args.Depth - unless the referenced dependency is un-saved 
                    // in which case we *must* save it to protect data validity
                        if (reference.Target.IsExisting)
                        {
                            // Do not proceed if we have been instructed to save only the root object
                            if (args.Depth == ObjectTreeDepth.Root)
                                continue;

                            // Do not continue if we are not allowed infinite recursion
                            if (this != saveStartPoint && (args.Depth != ObjectTreeDepth.AllReferenced))
                            {
                                // We have already recursed one level and are *not* allowed to recurse indefinitely for 
                                // all dependencies

                                if (!args.Depth.HasFlag(ObjectTreeDepth.AllChildren))
                                    continue;     // We are not allowed to recurse for any dependencies.

                                if (!reference.Info.HasFlag(ReferenceInfo.TargetIsChild))
                                    continue;    // We are allowed to recurse for all children, but the referenced object is not a child. Do not continue!
                            }

                            // Do not attempt to save (and recurse) into (existing) Backpointers
                            if (reference.Info.HasFlag(ReferenceInfo.TargetIsBackpointer))
                                continue;
                        }

                    // The target is an "interesting" dependency. Save the target recursively
                        OperationResult targetSaveResult = reference.Target.Save(saveStartPoint, saveStack, transactionEnabled, transaction, args);
                        if (!targetSaveResult.IsSuccess())
                        {
                            // TODO: Create Exception class for write error
                            throw new Exception(String.Format("Unable to save referenced object. Save method for object {0} returned failure", reference.Target.ToString()));
                        }                        

                }
        }


        protected void SaveDependents(CMFObject saveStartPoint, Dictionary<CMFIdentifier, CMFObject> saveStack, bool transactionEnabled, StorageTransactionInfo transaction, CMFObjectReferenceCollection references, CMFObjectSaveArgs args)
        {
            // STEP 1: Abort if nothing to do (if instructed *not* to save any dependent objects)
                if (args.Depth == ObjectTreeDepth.Root)
                    return;

                // Only allow one level of recursion
                if (args.Depth == ObjectTreeDepth.RootChildren && this != saveStartPoint)
                    return;

            // STEP 2: Ensure objects that are dependent on this one are saved as well
                foreach (CMFObjectReference reference in references)
                {
                    // Ignore references that do not start at this object
                    if (reference.Source != this)
                        continue;

                    if (reference.Target.IsVirtual)
                        continue;

                    if (!reference.Info.HasFlag(ReferenceInfo.TargetIsChild) || !reference.Info.HasFlag(ReferenceInfo.SourceIsTargetDependency))
                        continue;

                    // Save Dependent object and check result
                    OperationResult targetSaveResult = reference.Target.Save(saveStartPoint, saveStack, transactionEnabled, transaction, args);
                    if (!targetSaveResult.IsSuccess())
                    {
                        // TODO: Create Exception class for write error
                        throw new Exception("Unable to save referenced object. Save method returned failure");
                    }
                }
        }


        protected virtual void OnStateChanged(ObjectState state, ObjectState previousState)
        {
            // Default Implementation: DO NOTHING
        }


        protected virtual void FlagVirtual()
        {
            this.State = ObjectState.Virtual;
            this.Detail |= ObjectDetailLevel.ALL;
            this.SynchronizedDate = DateTime.MinValue;
        }


        protected virtual void FlagNew()
        {
            this.State = ObjectState.New;
            this.Detail |= ObjectDetailLevel.ALL;
            this.SynchronizedDate = DateTime.MinValue;
        }


        protected virtual void FlagNeedsValidation()
        {
            lock (SyncRoot)
            {
                var state = this.State;

                // UN-FLAG: Validated
                    state &= (~ObjectState.Validated);

                // UN-FLAG Is Valid (unknown)
                    state &= (~ObjectState.Valid);

                // Reassign State
                this.State = state;
            }
        }

        protected virtual void FlagValidated(bool isValid)
        {
            lock (SyncRoot)
            {
                var state = this.State;

                // FLAG: Validated
                state |= ObjectState.Validated;

                // FLAG or UN-FLAG Is Valid
                if (isValid)
                    state |= ObjectState.Valid;
                else
                    state &= (~ObjectState.Valid);

                // Reassign State
                this.State = state;
            }
        }


        protected virtual void FlagChanged()
        {
            if (this.IsReading) return;

            // Unset Synchronized Flag
            this.State &= (~ObjectState.Synchronized);

            // Record modified date
            this.ModifiedDate = DateTime.UtcNow;

            // Record modified user id
            this.ModifiedUID = this.Environment.CurrentUserId;
        }

        protected virtual void FlagSynchronized()
        {
            lock (SyncRoot)
            {
                var state = this.State;

                // Unset New Flag
                state &= (~ObjectState.New);

                // Set Synchronised Flag
                state |= ObjectState.Synchronized;

                // Set Existing Flag - unless we have just finished deleting, in which case 
                // the object will be Deleted + Synchronized
                if (!state.HasFlag(ObjectState.Deleted))
                    state |= ObjectState.Existing;

                // Re-apply state
                this.State = state;

                // Record Synchronised date
                this.SynchronizedDate = DateTime.UtcNow;

                // Update stored identifiers
                this.IdentifierStored = this.Identifier;
            }
        }

        protected void FlagReading(bool readingState)
        {
            if (readingState == this.IsReading)
                return;

            if (readingState)
            {
                // RAISE: ReadStarting
                this.OnReadStarting();

                // FLAG reading
                this.State |= ObjectState.Reading;

                // RAISE: ReadStarted
                this.OnReadStarted();
            }
            else
            {
                // RAISE: ReadFinishing
                this.OnReadFinishing();

                // UNFLAG: reading
                this.State &= (~ObjectState.Reading);

                // RAISE: ReadFinished
                this.OnReadFinished();
            }
        }



        protected void FlagDeleting(bool deletingState)
        {
            if (deletingState == this.IsDeleting)
                return;

            if (deletingState)
            {
                // FLAG deleting
                this.State |= (ObjectState.Deleting | ObjectState.Writing);
            }
            else
            {
                // UNFLAG: deleting
                this.State &= ~(ObjectState.Deleting | ObjectState.Writing);
            }
        }

        protected virtual void OnReadStarting()
        {
            // Default implementation: Do nothing
        }

        protected virtual void OnReadStarted()
        {
            // Default implementation: Do nothing
        }

        protected virtual void OnReadFinishing()
        {
            // Default implementation: Do nothing
        }

        protected virtual void OnReadFinished()
        {
            // Default implementation: Do nothing
        }


        protected void FlagWriting(bool writingState)
        {
            if (writingState)
                lock (SyncRoot) { _state |= ObjectState.Writing; }
            else
                lock (SyncRoot) { _state &= (~ObjectState.Writing); }
        }


        #region Value Assignment / Change Tracking Methods

        #region CMF Object Field Value Assignment / Caching

        /// <summary>
        /// Sets a CMF object reference (stored as an ID value) using an object reference 
        /// and FLAGs this object as modified if it has changed.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="idField"></param>
        /// <param name="value"></param>
        /// <returns>TRUE if the value was changed. FALSE if the specified value was equal to the existing value</returns>
        protected bool SetCMFObjectReferenceAndFlag<T>(ref CMFIdentifier idField, T value)
            where T : CMFObject
        {
                lock (SyncRoot)
                {
                    if (!SetCMFObjectReference(ref idField, value))
                    {
                        // RETURN: False to indicate that value has not changed
                        return false;
                    }
                }

            // STEP 4: FLAG Modified (if this change took place outside of a Read operation)
                if (!this.IsReading)
                {
                    this.FlagChanged();
                }

            // RETURN: TRUE to indicate the value was changed
            return true;
        }


        /// <summary>
        /// Update a cache-backed object reference and flag this entity as modified if the reference 
        /// has changed. Equality is based on CMF Identifier
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="identifierField"></param>
        /// <param name="cacheReference"></param>
        /// <param name="identifier"></param>
        /// <returns>TRUE if the entity reference was modified, FALSE if the new value was the same as the previous value</returns>
        protected bool SetCachedCMFObjectReferenceAndFlag<T>(ref CMFIdentifier identifierField, ref T cacheReference, CMFIdentifier identifier) 
            where T : CMFObject
        {
            // STEP 1: Update backing EID field and determine whether the value changed
                if (SetValueAndFlag<CMFIdentifier>(ref identifierField, identifier))
                {
                    // Clear cached value
                    cacheReference = null;

                    // RETURN: TRUE to indicate that the value has changed
                    return true;
                }

            // RETURN: FALSE to indicate nothing changed
            return false;
        }


        /// <summary>
        /// Update a cache-backed content object reference and flag this entity as modified if 
        /// the reference has changed. Equality is based on identifier (not revision or 
        /// object contents)
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="identifierField"></param>
        /// <param name="cacheReference"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        protected bool SetCachedCMFObjectReferenceAndFlag<T>(ref CMFIdentifier identifierField, ref T cacheReference, T value) 
            where T : CMFObject
        {
            // STEP 1: Update cached reference (always do this even if the EID hasn't changed - just incase a 
            //         caller wants to switch entity instances)
                bool result = (cacheReference != value);    // Test for referential equality (not value equality - i.e. default class behaviour)
                cacheReference = value;

            // STEP 2: Call on base flag-modified functionality for entity references (equality based on EID)
                result |= SetCMFObjectReferenceAndFlag<T>(ref identifierField, value);

            // RETURN: TRUE if the stored EID and/or the cached instance changed
            return result;
        }



        /// <summary>
        /// Sets a CMF object reference (stored as an ID value) using an object reference 
        /// and FLAGs this object as modified if it has changed.
        /// <para>This overload will only work where the CMF object type uses a CMF Identifier 
        /// derived from CMFIdentifierSimple&;t;T&gt;</para>
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <typeparam name="TIdValue"></typeparam>
        /// <param name="identifierField"></param>
        /// <param name="value"></param>
        /// <returns>TRUE if the value was changed. FALSE if the specified value was equal to the existing value</returns>
        protected bool SetCMFObjectReferenceAndFlag<T, TIdValue>(ref TIdValue identifierField, T value)
            where T : CMFObject
            where TIdValue : struct
        {
            // STEP 1: Validate arguments
                var valueIdentifier = (value != null) 
                    ? value.Identifier as CMFIdentifierSimple<TIdValue>
                    : null;

                if (value != null)
                {
                    if (!value.IsInitialized && !value.IsReading)
                        throw new ArgumentException(
                            "Specified content object cannot be referenced as it is not yet initialised. Content objects must be initialised with a call to Init[New|Existing|Virtual]"
                        );
                    
                    if (valueIdentifier == null)
                        throw new ArgumentException(
                            "Specified content object cannot be referenced as it did not return a valid Identifier. Expected an identifier derived from CMFIdentifierSimple<T>"
                        );
                }

                lock (SyncRoot)
                {
            // STEP 2: Determine if existing value matches proposed value
                    if (value == null)
                    {
                        // Default value of value type ID field represents null reference
                        if (EqualityComparer<TIdValue>.Default.Equals(new TIdValue()))
                            return false;
                    }
                    else
                    {
                        if (valueIdentifier.ObjectIdentifier.Equals(identifierField))
                            return false;
                    }

            // STEP 3: Perform assignment
                    identifierField = (value == null)
                        ? new TIdValue() 
                        : valueIdentifier.ObjectIdentifier;
                }

            // STEP 4: FLAG Modified (if this change took place outside of a Read operation)
                if (!IsReading)
                {
                    FlagChanged();
                }

            // RETURN: TRUE to indicate the value was changed
            return true;
        }



        /// <summary>
        /// Update a cache-backed content object reference and flag this object as modified if 
        /// the reference has changed. Equality is based on identifier (not revision or 
        /// object contents)
        /// <para>NOTE: This overload will only work where the CMF object type uses a CMF Identifier 
        /// derived from CMFIdentifierSimple&;t;T&gt;</para>
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <typeparam name="TIdValue"></typeparam>
        /// <param name="identifierField"></param>
        /// <param name="cacheReference"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        protected bool SetCachedCMFObjectReferenceAndFlag<T, TIdValue>(ref TIdValue identifierField, ref T cacheReference, T value )
            where T : CMFObject
            where TIdValue : struct
        {
            // STEP 1: Update cached reference (always do this even if the EID hasn't changed - just incase a 
            //         caller wants to switch entity instances)
                bool result = (cacheReference != value);    // Test for referential equality (not value equality - i.e. default class behaviour)
                cacheReference = value;
    
            // STEP 2: Call on base flag-modified functionality for entity references (equality based on EID)
                result |= SetCMFObjectReferenceAndFlag<T, TIdValue>(ref identifierField, value);

            // RETURN: TRUE if the stored EID and/or the cached instance changed
                return result;
        }


        /// <summary>
        /// Update a cache-backed content object reference and flag this object as modified if 
        /// the reference has changed. Equality is based on identifier (not revision or 
        /// object contents)
        /// <para>NOTE: This overload will only work where the CMF object type uses a CMF Identifier 
        /// derived from CMFIdentifierSimple&;t;T&gt;</para>
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <typeparam name="TIdValue"></typeparam>
        /// <param name="identifierField"></param>
        /// <param name="cacheReference"></param>
        /// <param name="identifier"></param>
        /// <returns>TRUE if the entity reference was modified, FALSE if the new value was the same as the previous value</returns>
        protected bool SetCachedCMFObjectReferenceAndFlag<T, TIdValue>(ref TIdValue identifierField, ref T cacheReference, TIdValue identifier)
            where T : CMFObject
            where TIdValue : new()
        {
            // STEP 1: Update backing EID field and determine whether the value changed
            if (SetValueAndFlag<TIdValue>(ref identifierField, identifier))
            {
                // Clear cached value
                cacheReference = null;

                // RETURN: TRUE to indicate that the value has changed
                return true;
            }

            // RETURN: FALSE to indicate nothing changed
            return false;
        }

        #endregion // CMF Object Field Value Assignment / Caching


        #region Named CMF Object Field Value Assignment / Caching

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="idField"></param>
        /// <param name="value"></param>
        /// <returns>TRUE if the value was changed. FALSE if the specified value was equal to the existing value</returns>
        protected bool SetNamedCMFObjectReferenceAndFlag<T>(ref Guid idField, T value)
            where T : NamedCMFObject
        {
            // STEP 1: Validate value and perform assignment
                bool changed = false;
                lock (SyncRoot)
                {
                    changed = NamedCMFObject.SetNamedCMFObjectReference(ref idField, value);
                }

            // STEP 2: FLAG Modified (if this change took place outside of a Read operation)
                if (changed && !IsReading)
                {
                    FlagChanged();
                }

            // RETURN: TRUE to indicate the value was changed
            return true;
        }

        /// <summary>
        /// Update a cache-backed entity reference and flag this entity as modified if the reference 
        /// has changed. Equality is based on EID (not revision or entity contents)
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="idField"></param>
        /// <param name="objectCacheField"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        protected bool SetCachedNamedCMFObjectReferenceAndFlag<T>(ref Guid idField, T value, ref T objectCacheField) where T: NamedCMFObject
        {
            // STEP 1: Update cached reference (always do this even if the EID hasn't changed - just incase a 
            //         caller wants to switch entity instances)
                bool result = (objectCacheField != value);    // Test for referential equality (not value equality - i.e. default class behaviour)
                objectCacheField = value;

            // STEP 2: Call on base flag-modified functionality for entity references (equality based on EID)
                result |= SetNamedCMFObjectReferenceAndFlag<T>(ref idField, value);

            // RETURN: TRUE if the stored EID and/or the cached instance changed
            return result;
        }


        /// <summary>
        /// Update a cache-backed entity reference and flag this entity as modified if the reference 
        /// has changed. Equality is based on EID (not revision or entity contents)
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="idField"></param>
        /// <param name="objectCacheField"></param>
        /// <param name="id"></param>
        /// <returns>TRUE if the entity reference was modified, FALSE if the new value was the same as the previous value</returns>
        protected bool SetCachedNamedCMFObjectReferenceAndFlag<T>(ref Guid idField, Guid id, ref T objectCacheField) 
            where T : NamedCMFObject
        {
            // STEP 1: Update backing EID field and determine whether the value changed
                if (SetValueAndFlag<Guid>(ref idField, id))
                {
                    objectCacheField = null;

                    // RETURN: TRUE to indicate that the value has changed
                    return true;
                }

            // RETURN: FALSE to indicate nothing changed
            return false;
        }

        #endregion // Named CMF Object Field Value Assignment / Caching








        /// <summary>
        /// Generic method for setting value and flagging whether a change has occurred
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="field"></param>
        /// <param name="value"></param>
        /// <returns>TRUE if the value was changed. FALSE if the specified value was equal to the existing value</returns>
        protected bool SetValueAndFlag<T>(ref T field, T value)
        {

            lock (SyncRoot)
            {
                // STEP 1: Abort if nothing to do - else Assign Value
                    if (EqualityComparer<T>.Default.Equals(field, value))
                        return false;
                    
                // STEP 2: Assign Value
                    field = value;
            }

            // STEP 3: FLAG Modified (if this change took place outside of a Read operation)
                if (!IsReading)
                {
                    FlagChanged();
                }

            // RETURN: TRUE to indicate the value was changed
            return true;
        }

        /// <summary>
        /// Generic method for setting value, flagging whether a change has occurred and raising a 
        /// PropertyChanged event for a specified property
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="propertyName"></param>
        /// <param name="field"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        protected bool SetValueAndFlagWithEvent<T>(string propertyName, ref T field, T value)
        {
            if (!SetValueAndFlag(ref field, value))
                return false;

            OnPropertyChanged(propertyName);

            return true;
        }


        /// <summary>
        /// Generic method for setting value, flagging whether a change has occurred and raising 
        /// multiple PropertyChanged events for a number of affected properties
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="propertyNames">Array of property names affected by the change</param>
        /// <param name="field"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        protected bool SetValueAndFlagWithEvent<T>(string[] propertyNames, ref T field, T value)
        {
            if (propertyNames == null)
                throw new ArgumentNullException("propertyNames");

            if (!SetValueAndFlag(ref field, value))
                return false;

            foreach (string propertyName in propertyNames)
            {
                OnPropertyChanged(propertyName);
            }

            return true;
        }



        #endregion // Value Assignment / Change Tracking Methods


        #endregion // Protected Members




        #region CMFObject Implementation

        /// <summary>
        /// CLR Type of associated CMFType class, which contains factory methods to generate 
        /// new instances of PersistentObject-derived objects as well as other "collection" 
        /// methods.
        /// </summary>
        public virtual Type CMFTypeInfo 
        {
            get { throw new NotImplementedException("Objects must not derive directly from CMFObject. Instead, use the provided base class CMFObjectBase<TCMFType>"); }
        }


        protected abstract OperationResult DoRead(StorageDevice storageDevice, CMFObjectReadArgs args);
        protected abstract OperationResult DoReadModifiedDate(StorageDevice storageDevice, out DateTime modifiedDate);

        protected abstract OperationResult DoCreate(StorageDevice storageDevice);
        protected abstract OperationResult DoUpdate(StorageDevice storageDevice);
        protected abstract OperationResult DoDelete(StorageDevice storageDevice);


        /// <summary>
        /// Performs validation of all unvalidated object properties - or All properties if forced
        /// </summary>
        /// <param name="forceValidateAll">Set to true by the called if a full validation is required.</param>
        /// <param name="messages">Reference to a MessageCollection variable. The supplied reference 
        /// may be null. It is the job of the DoValidate implementation to check for a null collection 
        /// and initialise a new collection if required (if one or more properties fail validation)</param>
        /// <returns></returns>
        protected virtual bool DoValidate(bool forceValidateAll, ref MessageCollection messages)
        {
            // Default implementation. Return TRUE, do not initialise validation messages.
            return true;
        }



        /// <summary>
        /// Validates initialisation arguments. Implementations must throw an exception 
        /// if the arguments do not validate
        /// </summary>
        /// <param name="args"></param>
        protected virtual void DoInitializeValidateArgs(CMFObjectInitArgs args)
        {
            // Check state is valid
            if ((args.State != ObjectInitState.Virtual) && (args.State != ObjectInitState.Existing) && (args.State != ObjectInitState.New))
                throw new InvalidOperationException(String.Format("Initialisation arguments contain unrecognised State: \"{0}\"", args.State));
        }


        /// <summary>
        /// Provides a mechanism to perform initialisation common to all states of an 
        /// object. This is where the common constructor code can be placed.
        /// </summary>
        /// <param name="args"></param>
        /// <returns></returns>
        protected virtual OperationResult DoPreInitialize(CMFObjectInitArgs args)
        {
            // Default Implementation: Do nothing
            return OperationResult.Success;
        }


        /// <summary>
        /// Provides a mechanism to perform initialisation common to all states of an 
        /// object. This is where the common constructor code can be placed.
        /// </summary>
        /// <param name="args"></param>
        /// <returns></returns>
        protected virtual OperationResult DoPostInitialize(CMFObjectInitArgs args)
        {
            // STEP 1: Ensure item is registered in environment library
                //if (this.Environment != null && this.Environment.AutoRegisterEnabled)
                //{
                //    IList<ICMFObjectLibrary> libraries;
                //    if (this.Environment.TryGetLocalObjectLibraries(this, out libraries))
                //    {
                //        foreach (ICMFObjectLibrary library in libraries)
                //        {
                //            library.RegisterObject(this);
                //        }                        
                //    }
                //}

            // RETURN: Success
            return OperationResult.Success;
        }


        protected abstract OperationResult DoInitializeVirtual(CMFObjectInitArgs args);

        protected abstract OperationResult DoInitializeNew(CMFObjectInitArgs args);

        protected virtual OperationResult DoInitializeExisting(CMFObjectInitArgs args)
        {
            // STEP 1: Get read args and initialise properties
                var result = this.DoInitializeExistingProcessArgs(args);
                if (!result.IsSuccess())
                    return result;

            // STEP 2: Read / FLAG object initialised
                return result.CombineLinked(this.Read(args.GetReadArgs(this)));
        }


        /// <summary>
        /// Performs any pre-processing of Init Args before Read is called. This can be used to 
        /// (for example) extract target IDs/Names etc from the arguments
        /// </summary>
        /// <param name="args"></param>
        protected abstract OperationResult DoInitializeExistingProcessArgs(CMFObjectInitArgs args);


        /// <summary>
        /// Initialises fields in the object based on native data read from storage device. Code here can be 
        /// optimised for known storage devices. If the data from the storage device is not recognised, then the 
        /// generalised version of this method can be employed instead (which accepts a StorageTableData object)
        /// </summary>
        /// <param name="data">Data retreived from the Storage Device (e.g. a DbDataReader object)</param>
        /// <returns>Implementation should return OperationResult.Success if successful, or OperationResult.Failure 
        /// if the data was not recognised. If failure is returned, then the load procedure will call the 
        /// StorageTableData overload of this method.
        /// 
        /// NOTE: This method should not advance the pointer in DbDataReader objects if they are provided as data
        /// </returns>
        protected virtual OperationResult DoReadProcessData(object data, CMFObjectReadArgs args)
        {
            // Default implementation (do nothing, return failure)
            return OperationResult.Failure;
        }


        /// <summary>
        /// Initialises fields in the object based on native data read from storage device and converted 
        /// to a StorageTableData object
        /// </summary>
        /// <param name="data"></param>
        /// <returns>OperationResult.Success if successful or OperationResult.Failure if any sort of fatal data 
        /// error was encountered.
        /// </returns>
        protected abstract OperationResult DoReadProcessData(StorageTableData data, CMFObjectReadArgs args);
        

        /// <summary>
        /// This method is called immediately prior to a Perform[Create|Update|Delete] being called. This 
        /// method is able to cancel the write operation if desired (by setting args.Cancel to true)
        /// </summary>
        /// <param name="args"></param>
        protected virtual void OnWriting(CMFObjectWritingArgs args)
        {
            CMFObjectWritingEventHandler handler = Writing;
            if (handler != null) handler(this, args);
        }

        /// <summary>
        /// This method is called immediately after a Perform[Create|Update|Delete] has been called, but before the object is flagged synchronised
        /// </summary>
        /// <param name="args"></param>
        protected virtual OperationResult OnWrite(CMFObjectWriteArgs args)
        {
            return OperationResult.Success;
        }



        /// <summary>
        /// Returns a list of all dependencies of this object, built recursively.
        /// </summary>
        /// <returns></returns>
        public CMFObjectReferenceCollection GetReferencedDependencyInfoRecursive(ReferenceInfo filter = ReferenceInfo.ALL)
        {
            return GetReferencedObjectsInfoRecursive(this, false, filter);  
        }

        /// <summary>
        /// Returns a list of all references (both dependencies and non-dependencies), built recursively.
        /// </summary>
        /// <returns></returns>
        public CMFObjectReferenceCollection GetReferencedObjectsInfoRecursive(ReferenceInfo filter = ReferenceInfo.ALL)
        {
            return GetReferencedObjectsInfoRecursive(this, true, filter);
        }



        public CMFObjectReferenceCollection GetReferencedObjectsInfo(ReferenceInfo filter = ReferenceInfo.ALL)
        {
            var result = new List<CMFObjectReference>();
            DoFillReferencedObjectsInfo(result, filter);

            return new CMFObjectReferenceCollection(this, result);
        }




        private static CMFObjectReferenceCollection GetReferencedObjectsInfoRecursive(CMFObject source, bool includeNonDependencies, ReferenceInfo filter)
        {
            var result = new CMFObjectReferenceCollection(source);

            // STEP 1: Build information about all referenced objects
                var tiers = new List<List<CMFObjectReference>>();
                GetReferencedObjectsInfoRecursive(source, result, tiers, 0, includeNonDependencies, filter);

            // STEP 2: Sort recursively generated "tiers" into a flat list from most specific to least specific
                result = new CMFObjectReferenceCollection(source);

                for (int i = (tiers.Count - 1); i >= 0; i--)
                {
                    var tier = tiers[i];
                    foreach (CMFObjectReference reference in tier)
                    {
                        result.Add(reference);
                    }
                }

            return result;   
        }

        private static void GetReferencedObjectsInfoRecursive(CMFObject source, CMFObjectReferenceCollection referencedObjects, List<List<CMFObjectReference>> tieredReferences, int level, bool includeNonDependencies, ReferenceInfo filter)
        {
            if (level > 255)
                throw new InvalidOperationException("Recursed too many times");

            // STEP 1: Get objects referenced by the specified "source"
                List<CMFObjectReference> sourceReferences;
                if (level < tieredReferences.Count)
                {
                    sourceReferences = tieredReferences[level];
                }
                else if (level == tieredReferences.Count)
                {
                    sourceReferences = new List<CMFObjectReference>();
                    tieredReferences.Add(sourceReferences);
                }
                else
                {
                    throw new Exception("Unexpected level in GetReferencedObjects recursion. A level has been skipped.");
                }

                var appendReferences = new List<CMFObjectReference>();
                source.DoFillReferencedObjectsInfo(appendReferences, filter);

            // STEP 2: Add references / determine a list of items to recurse into
                var recurseReferences = new List<CMFObjectReference>(tieredReferences.Count);
                foreach (CMFObjectReference reference in appendReferences)
                {
                    if (includeNonDependencies || reference.Info.HasFlag(ReferenceInfo.TargetIsSourceDependency) || reference.Info.HasFlag(ReferenceInfo.TargetIsChild))
                    {
                        // Include the reference in the output
                        sourceReferences.Add(reference);
                        referencedObjects.Add(reference);

                        // Prevent endless recursion by ignoring circular references
                        CMFObject target = reference.Target;
                        if (!referencedObjects.ObjectIsBase(target) && !referencedObjects.ObjectIsSource(target) && !(reference.Info.HasFlag(ReferenceInfo.TargetIsBackpointer)))
                        {
                            recurseReferences.Add(reference);
                        }
                    }
                }

            // STEP 3: Recurse
                foreach (CMFObjectReference reference in recurseReferences)
                {
                    GetReferencedObjectsInfoRecursive(reference.Target, referencedObjects, tieredReferences, level + 1, includeNonDependencies, filter);
                }

        }


        /// <summary>
        /// Returns information about CMF objects referenced by this object
        /// </summary>
        /// <returns></returns>
        protected abstract void DoFillReferencedObjectsInfo(List<CMFObjectReference> referencedObjects, ReferenceInfo filter);


        #endregion // CMFObject Implementation



        #region Serialisation

        public string Serialize()
        {
            throw new NotImplementedException();
        }

        public static CMFObject Deserialize()
        {
            throw new NotImplementedException();
        }

        // TODO: Define and Implement a ICMFSerializable Interface, defining 
        //       static methods for deserialization and serialization. Look 
        //       into using standard .NET ISerializable

        #endregion




        #region INotifyPropertyChanged Implementation

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            this.OnPropertyChanged(new PropertyChangedEventArgs(propertyName));
        }
        protected virtual void OnPropertyChanged(PropertyChangedEventArgs e)
        {
            var handler = this.PropertyChanged;
            if (handler != null)
                handler(this, e);
        }

        #endregion // INotifyPropertyChanged Implementation





        #region Equality Testing

        /// <summary>
        /// Gets an identifier that uniquely identifies this object its parent System ("database")
        /// </summary>
        public abstract CMFIdentifier Identifier { get; }


        public override bool Equals(object obj)
        {
            return Equals(obj as CMFObject);
        }


        public override int GetHashCode()
        {
            return this.Identifier.GetHashCode();
        }

        public virtual bool Equals(CMFObject obj)
        {
            if (obj == null || GetType() != obj.GetType())
                return false;

            if (!System.Equals(obj.System))
                return false;

            return this.Identifier.Equals(obj.Identifier);
        }



        #endregion


        #region Implementation of ICopyable

        ICopyable ICopyable.CopyObject(CopyDepth depth)
        {
            return this.CopyAs<CMFObject>(this.Environment, depth);
        }

        #endregion // Implementation of ICMFCopyable



        #region Implementation of ICMFCopyable

        public ICMFCopyable Copy(CMFEnvironment environment, CopyDepth depth)
        {
            return this.CopyAs<CMFObject>(this.Environment, depth);
        }


        public TResult CopyAs<TResult>(CMFEnvironment environment, CopyDepth depth)
            where TResult : class, ICMFCopyable
        {
            // STEP 1: Override depth for inter-environment copies
                // TODO: Consider improving this and calling on Environment functionality to fetch existing cached child instances if possible when depth == shallow
                if (environment != this.Environment && depth != CopyDepth.Instance)
                    depth = CopyDepth.InstanceAndPropertiesAndChildren;

            // STEP 2: Instantiate new copy
                var resultWorking = this.DoNewCopyInstance(environment, depth);
                if (resultWorking == null)
                    throw new Exception("Error during CMFObject Copy. DoNewCopyInstance() implementation returned null");

            // STEP 3: Ensure new copy instance is of correct type
                var result = Converters.CastTo<TResult>(
                    resultWorking, 
                    "Error during CMFObject CopyAs<>. DoNewCopyInstance() returned object of an unexpected type. An object derived from \"{0}\" was requested but copy intialiser returned \"{1}\"", 
                    ensureNonNull:true
                );

            // STEP 4: Fill new copy instance, if requested
                if (depth == CopyDepth.InstanceAndProperties || depth == CopyDepth.InstanceAndPropertiesAndChildren)
                    this.DoFillCopyInstance(resultWorking, environment, depth);
                else if (depth != CopyDepth.Instance)
                    throw new ArgumentException("Invalid value for [copy] depth parameter.");

            // RETURN: A copy of this object
            return result;
        }

        #endregion



        #region ICMFCopyable<CMFObject> Support

        /// <summary>
        /// Instantiate a new, uninitialised, clone of this object, bound 
        /// to the specified environment. A default implementation works in most 
        /// cases (where there is an associated CMFType for the class)
        /// </summary>
        /// <param name="environment"></param>
        /// <param name="depth">Depth of copy that will be performed (shallow or recursive)</param>
        /// <returns></returns>
        protected virtual CMFObject DoNewCopyInstance(CMFEnvironment environment, CopyDepth depth)
        {
            return this.GetCMFType<CMFTypeBase>().NewObject(environment);
        }

        /// <summary>
        /// Initialise properties of clone object. This is the "meat" of the 
        /// cloning process. Derived classes should first call base.CloneInit(obj) 
        /// in order to allow parent classes to perform their initialisation.
        /// </summary>
        /// <param name="target"></param>
        /// <param name="targetEnvironment"></param>
        /// <param name="depth">Depth of copy to perform (shallow or recursive)</param>
        protected virtual void DoFillCopyInstance(CMFObject target, CMFEnvironment targetEnvironment, CopyDepth depth)
        {
            target._state = this._state;
            target._synchronizedDate = this._synchronizedDate;
            target._detail = this._detail;
            target._modifiedDate = this._modifiedDate;
            target._modifiedUid = this._modifiedUid;
        }

        protected T GetFillCopyInstanceAs<T>(CMFObject target)
            where T : CMFObject
        {
            return Converters.CastTo<T>(
                    target,
                    "Unexpected taget type during CMFObject ICMFCopyable Copy operation. Expected {0} but got {1}",
                    ensureNonNull: true
                );
        }

        #endregion // ICMFCopyable<CMFObject> Support


        #region ToString Implementation

        public override string ToString()
        {
            var result = new StringBuilder();
            result.Append("{");

            result.Append(this.GetType().Name);

            var titledObject = this as ITitledObject;
            if (titledObject != null)
            {
                if (this.IsReading)
                {
                    result.Append("(loading...)");
                }
                else
                {
                    result.Append(" \"");
                    result.Append(titledObject.Title);
                    result.Append("\"");
                }
            }

            result.Append(": Identifier=");
            result.Append(this.Identifier.ToString());

            result.Append("}");

            return result.ToString();
        }

        #endregion // ToString Implementation


        #region Static Helper Methods

        #region CMF Object Reference Assignment / Retrieval

        /// <summary>
        /// Sets a CMF object reference (stored as an ID value) using an object reference 
        /// and FLAGs this object as modified if it has changed.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="idField"></param>
        /// <param name="value"></param>
        /// <returns>TRUE if the value was changed. FALSE if the specified value was equal to the existing value</returns>
        public static bool SetCMFObjectReference<T>(ref CMFIdentifier idField, T value)
            where T : CMFObject
        {
            // STEP 1: Validate arguments
                if ((value != null) && (!value.IsInitialized))
                {
                    throw new ArgumentException(
                        "Specified content object cannot be referenced as it is not yet initialised. Content objects must be initialised with a call to Init[New|Existing|Virtual]"
                    );                    
                }

            // STEP 2: Determine if existing value matches proposed value
                if (value == null)
                {
                    if (idField == null || idField.IsIndeterminate)
                        return false;
                }
                else if (value.Identifier.Equals(idField))
                {
                    return false;
                }

            // STEP 3: Perform assignment
                idField = (value == null) 
                    ? null 
                    : value.Identifier;

            // RETURN: TRUE to indicate the value was changed
            return true;
        }


        /// <summary>
        /// Update a cache-backed object reference and flag this entity as modified if the reference 
        /// has changed. Equality is based on CMF Identifier (not revision or object contents)
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="identifierField"></param>
        /// <param name="objectCacheField"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public static bool SetCachedCMFObjectReference<T>(ref CMFIdentifier identifierField, T value, ref T objectCacheField)
            where T : CMFObject
        {
            // STEP 1: Update cached reference (always do this even if the EID hasn't changed - just incase a 
            //         caller wants to switch entity instances)
                bool result = (objectCacheField != value);    // Test for referential equality (not value equality - i.e. default class behaviour)
                objectCacheField = value;

            // STEP 2: Call on base flag-modified functionality for entity references (equality based on EID)
                result |= SetCMFObjectReference<T>(ref identifierField, value);

            // RETURN: TRUE if the stored EID and/or the cached instance changed
            return result;
        }


        /// <summary>
        /// Returns a CMFObject instance, loading it from storage if necessary
        /// </summary>
        /// <typeparam name="T">NamedCMFObject derived Type</typeparam>
        /// <param name="identifier"></param>
        /// <param name="library">Reference to master "library" with access to all objects of the specified type</param>
        /// <returns></returns>
        public static T GetCMFObjectReference<T>(ICMFObjectLibrary<T> library, CMFIdentifier identifier)
            where T : CMFObject
        {
            // STEP 1: Handle empty "Null" reference
                if (identifier == null || identifier.IsIndeterminate)
                    return null;

            // STEP 2: Fetch Named CMF Object
                return library.GetItem(identifier);
        }




        /// <summary>
        /// Returns a CMF Object reference, loading the object if necessary and storing the 
        /// result in a "local" cache field.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="identifier"></param>
        /// <param name="library"></param>
        /// <param name="objectCacheField"></param>
        /// <returns></returns>
        public static T GetCachedCMFObjectReference<T>(ICMFObjectLibrary<T> library, CMFIdentifier identifier, ref T objectCacheField) 
            where T : CMFObject
        {
            // STEP 1: Load and cache reference if required
                if (objectCacheField == null)
                {
                    objectCacheField = GetCMFObjectReference<T>(library, identifier);
                }

            // RETURN: Cached reference
            return objectCacheField;
        }



        #endregion // CMF Object Reference Assignment / Retrieval

        #endregion // Static Helper Methods



        #region CMFType Base Implementation

        /// <summary>
        /// Abstract class for CMFType implementations to inherit from. 
        /// Subclasses should inherit from this class to gain access to 
        /// protected members of the CMFObject class they support.
        /// </summary>
        public abstract class CMFTypeBase : CMFType
        {
            protected CMFTypeBase(CMFSystem system) 
                : base(system)
            {
            }


            /// <summary>
            /// Gets a reference to the primary storage table used for the CMF object class.
            /// </summary>
            public abstract StorageTableInfo StorageTable { get; }

            /// <summary>
            /// Returns information about the Storage Field used for containing the modified 
            /// date of (stored) objects of this class.
            /// </summary>
            public abstract StorageFieldInfo StorageField_ModifiedDate { get; }

            /// <summary>
            /// Returns information about the Storage Field used for containing the Id of 
            /// the user that last modified (stored) objects of this class.
            /// </summary>
            public abstract StorageFieldInfo StorageField_ModifiedUID { get; }


            /// <summary>
            /// Loads all defined objects of this type
            /// </summary>
            /// <param name="environment"> </param>
            /// <param name="criteria"> </param>
            /// <param name="result"> </param>
            /// <param name="args"> </param>
            /// <returns></returns>
            protected OperationResult ReadMultiple(CMFEnvironment environment, FieldValueCollection criteria, out IEnumerable<CMFObject> result, CMFObjectReadArgs args = null)
            {
                // STEP 1: Initialise default read arguments of the correct type 
                //         if no args were explicitly provided.
                    if (args == null)
                    {
                        var initArgs = this.NewObjectInitArgs(environment, ObjectInitState.Existing);
                        args = initArgs.GetReadArgs(null);
                    }

                // STEP 2: Query the storage device
                    object returnData;
                    environment.StorageDevice.Read(
                        environment: environment, 
                        targetObjectType: this, 
                        targetObject: null, 
                        targetObjectReadArgs:args, 
                        args:   
                        new ReadArgs(
                            table: StorageTable, 
                            fields: StorageTable.Fields, 
                            key: criteria
                        ), 
                        handler:environment.StorageDevice.ReadDataHandler_InitMultipleObjects,
                        returnData: out returnData
                    );

                // STEP 3: Handle result data + RETURN a result
                    // 3a) RETURN: Success + Result Data (if possible)
                    var returnDataList = returnData as IList<CMFObject>;
                    if (returnDataList != null)
                    {
                        result = returnDataList.ToArray();
                        return OperationResult.Success;
                    }

                    // 3b) RETURN: Success + Result Data (if possible)
                    var resultDataEnumerable = returnData as IEnumerable<CMFObject>;
                    if (resultDataEnumerable != null)
                    {
                        result = resultDataEnumerable.ToArray();
                        return OperationResult.Success;
                    }

                    // 3c) RETURN: Failure
                    result = null;
                    return OperationResult.Failure;

            }

        }

        #endregion // CMFType Base implementation
    }
}
