using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using Resolv.CMF.AccessControl;
using Resolv.CMF.Entities;
using Resolv.CMF.Commanding;
using Resolv.CMF.Schema;
using Resolv.CMF.Storage;
using Resolv.Extensions.System;

namespace Resolv.CMF
{

    #region Supporting Types

    public enum EnvironmentState : int
    {
        Uninitialized = 0x0,
        Initializing = 0x1,
        Initialized = 0x2,
        Disposing = 0x4,
        Disposed = 0x8
    }

    public enum EnvironmentChangePropagationMode : int
    {
        /// <summary>
        /// The environment won't update objects that are changed in another environment. 
        /// Environment instances used for editing objects should (as a general rule) use 
        /// this mode (to prevent changes from other environments loading in over the top 
        /// of in-progress edits by users).
        /// </summary>
        None = 0,

        /// <summary>
        /// The environment will automatically update any objects that are changed 
        /// in another environment. This setting is best used with environments that will 
        /// serve as the "main read only" environment (for browsing the contents of 
        /// the system - and linking to edit views).
        /// </summary>
        Live = 1
    }

    public delegate void CMFEnvironmentEventHandler(CMFEnvironment sender, EventArgs e);

    #endregion // Supporting Types


    public sealed class BasicEnvironment : CMFEnvironment
    {
        public BasicEnvironment(CMFUserSession userSession, bool isGlobal, string id = null)
            : base(userSession, isGlobal, id)
        {
            Initialize();
        }
    }


    /// <summary>
    /// A CMFEnvironment is the "root" object that CMF applications use to interact with a CMF system. For 
    /// multi-threaded applications, each thread should use it's own CMFEnvironment, which may be linked to 
    /// a shared CMFSystem.
    /// <para>Each CMFEncvironment also provides an undo/redo command queue, and as such even within a 
    /// single thread it may be desirable to create multiple CMFEnvironments (e.g. in an MDI application, 
    /// each "document" may have its own CMFEnvironment)</para>
    /// </summary>
    public abstract class CMFEnvironment : IEntityNamespace, IDisposable
    {
        private CMFSystem _system;
        private CMFUserSession _currentUserSession;

        private StorageDevice _storageDevice;
        private IEntityNamespace _entityNamespace;

        // Provides a convenient place to store a reference to an application's command queue, so that 
        // various parts of the application controller can access it.
        private CommandQueue _commandQueue;
        
        private bool _isBatchEditInProgress = false;

        private List<QueuedEventInfo> _batchEditEventsQueue;

        private Dictionary<Entity,EntityPropertyChangedEventHandler> _propertyChangedEventHandlersBySender;

        private Dictionary<CMFObject, CMFObjectWriteEventHandler> _objectWriteEventHandlersBySender;
        private Dictionary<CMFType, CMFObjectWriteEventHandler> _objectWriteEventHandlersByCMFType;
        private Dictionary<EntityType, CMFObjectWriteEventHandler> _objectWriteEventHandlersByEntityType;

        private EnvironmentChangePropagationMode _changePropagationMode;

        // Current State
        private EnvironmentState _state;

        // Current Serial
        private CMFSerial _serial;

        // Object Libraries
        private ClassLibrary _classes;
        private PropertyLibrary _properties;
        private SchemaLibrary _schemata;
        private EntityLibrary _entities;

        private PermissionLibrary _permissions;
        private EffectivePermissionsLibrary _effectivePermissions;

        private AclLibrary _acls;

        private User _currentUser;

        #region Events

        /// <summary>
        /// Global event for property changes. Subscribers should listen to this event if 
        /// they want notification of property changes in *any* entity
        /// </summary>
        public event EntityPropertyChangedEventHandler EntityPropertyChanged;

        /// <summary>
        /// Global event for object writes (saving new objects, updating existing 
        /// objects, deleting existing objects). This event will be fired whenever any 
        /// object in the environment is written. To subscribe to events from particular 
        /// classes of object, or particular object instances only, use the 
        /// AddObjectWriteHandler... methods
        /// </summary>
        public event CMFObjectWriteEventHandler ObjectWrite;


        public event CMFEnvironmentEventHandler BatchEditStarting;

        public event CMFEnvironmentEventHandler BatchEditStarted;

        public event CMFEnvironmentEventHandler BatchEditFinishing;

        public event CMFEnvironmentEventHandler BatchEditFinished;

        #endregion  // Events



        #region Constructors

        protected CMFEnvironment(CMFUserSession session, bool isGlobal, string id)
        {
            
            // FLAG: Initializing
                this.State = EnvironmentState.Initializing;

            // STEP 1: Initialise properties
                // 1a) Set system backpointer. Exception will be thrown if null
                this.CurrentUserSession = session;

                // 1b) Unique Identifier (useful for debugging)
                if (String.IsNullOrEmpty(id))
                {
                    id = isGlobal ? "GlobalEnvironment" : String.Concat("Unnamed Environment [", DateTime.Now.ToString(CultureInfo.InvariantCulture), "]");
                }
                this.Id = id;

                // 1c) FLAG: Whether this environment is the "global" environment referenced from the CMFSystem
                this.IsGlobal = isGlobal;

                // 1d) FLAG: Thread ID that created / "owns" this environment
                this.OwnerThreadId = Thread.CurrentThread.ManagedThreadId;

            // STEP 2: Initialise fields for operation tracking
                _propertyChangedEventHandlersBySender = new Dictionary<Entity, EntityPropertyChangedEventHandler>();

                _objectWriteEventHandlersBySender = new Dictionary<CMFObject, CMFObjectWriteEventHandler>();
                _objectWriteEventHandlersByCMFType = new Dictionary<CMFType, CMFObjectWriteEventHandler>();
                _objectWriteEventHandlersByEntityType = new Dictionary<EntityType, CMFObjectWriteEventHandler>();

                _serial = CMFSerial.NewSerial;

            // STEP 3: Instantiate root domain using special constructor that 
            //         doesn't require a CMF class object or any other "circular" dependency
                this.Root = new Domain(this);

            // STEP 5: Initialise Library collections
                // Entities Collection (circular dependency here with properties / schema / classes etc)
                new EntityLibrary(this);

                // Property Registration
                new PropertyLibrary(this);

                // Schemata Registration
                new SchemaLibrary(this);

                // Class Registration
                new ClassLibrary(this);

                // Permissions Registration
                new PermissionLibrary(this);

                // Acl Paths Registration
                new AclPathLibrary(this);

                // Acls Registration
                new AclLibrary(this);

            // STEP 6: Switch virtual Root Domain to a "saved" object from the DB (if possible)
                this.Root.LoadRoot();

            // STEP 6: Fill Libraries if storage device is initialised
                this.AutoRegisterIsEnabled = true;
                //this.AutoRegisterEnabled = false;     // TODO: Work on enabling AutoRegister by default for environments
        }


        protected void Initialize()
        {
            // STEP 1: ABORT if we have already run
                if (this.State == EnvironmentState.Initialized)
                    return;

            // STEP 2: Perform initialisation that must occur after all constructors have run
                this.DoInitialize();

            // STEP 3: Initialise base data in libraries if storage device is initialised
                if (this.System.StorageState.HasFlag(CMFSystemStorageState.SchemaCompatible))
                {
                    // If this call is not made, it will be made on receiving a SchemaInitialized event from the CMFSystem
                    this.DoFillBaseData();
                }

            // STEP 4: FLAG Initialised
                this.State = EnvironmentState.Initialized;
        }

        #endregion


        /// <summary>
        /// When enabled, CMF objects instantied via their constructors will automatically 
        /// be added to applicable CMFObjectLibraries in this environment.
        /// </summary>
        public bool AutoRegisterIsEnabled { get; set; }


        public Guid CurrentUserId
        {
            get { return this.CurrentUserSession.UserId; }
        }

        /// <summary>
        /// Returns a reference to the current user in the environment.
        /// </summary>
        public User CurrentUser
        {
            get { return Entity.GetCachedEntityReference(this, this.CurrentUserId, ref this._currentUser, ObjectDetailLevel.ALL); }
        }


        /// <summary>
        /// Returns a reference to the UserSession that spawned this environment
        /// </summary>
        public CMFUserSession CurrentUserSession
        {
            get { return _currentUserSession; }
            private set
            {
                if (value == null)
                    throw new ArgumentNullException("value", "Cannot set a null CMFUserSession in CMFEnvironment");

                _currentUserSession = value;

                this.System = value.System;
            }
        }

        /// <summary>
        /// Returns the domain that the current user logged in with.
        /// </summary>
        public Domain CurrentUserSessionDomain
        {
            get
            {
                return _currentUserSessionDomain 
                    ?? (_currentUserSessionDomain = this.GetEntityAs<Domain>(this.CurrentUserSession.DomainId));
            }
        }
        private Domain _currentUserSessionDomain;


        /// <summary>
        /// Unique Instance ID of this environment (auto generated). This is 
        /// mainly used for debugging.
        /// </summary>
        public string Id { get; private set; }


        /// <summary>
        /// Returns the current state of the Environment. Inspect this property to 
        /// determine whether the environment is fully initialised, or whether it 
        /// has been disposed.
        /// </summary>
        public EnvironmentState State
        {
            get { return _state; }
            protected set
            {
                // STEP 1: Validate argument (ensure progression)
                    switch (value)
                    {
                        case EnvironmentState.Disposed:
                            if (_state != EnvironmentState.Disposing)
                            {
                                throw new ArgumentException("Environment can only be flagged Disposed from Disposing state");
                            }
                            break;

                        case EnvironmentState.Disposing:
                            // Can set to disposing from any state
                            break;

                        case EnvironmentState.Initializing:
                            if (_state != EnvironmentState.Uninitialized && _state != EnvironmentState.Initializing)
                            {
                                throw new ArgumentException("Environment can only be flagged Initializing from Initializing or Uninitialized state");
                            }
                            break;

                        case EnvironmentState.Initialized:
                            if (_state != EnvironmentState.Uninitialized && _state != EnvironmentState.Initializing && _state != EnvironmentState.Initialized)
                            {
                                throw new ArgumentException("Environment can only be flagged Initialized from Initialized, Initializing or Uninitialized state");
                            }
                            break;

                        case EnvironmentState.Uninitialized:
                            throw new ArgumentException("Cannot set Environment to Unitialized!");
                    }

                // STEP 2: Store value
                _state = value;
            }
        }


        

        /// <summary>
        /// Specifies how the environment will treat changes made to objects in other 
        /// environments. If set to "Live" then any objects changed in other 
        /// environments will be automatically refreshed in this environment. If 
        /// set to "None" then no refresh will take place.
        /// </summary>
        public EnvironmentChangePropagationMode ChangePropagationMode
        {
            get { return _changePropagationMode; }
            set { _changePropagationMode = value; }
        }


        /// <summary>
        /// Backpointer to the shared, single, System instance used by this environment 
        /// (and possibly other environments in this application / other threads)
        /// </summary>
        public CMFSystem System
        {
            get { return _system; }
            private set
            {
                // STEP 1: Validate arguments
                    if (value == null)
                        throw new ArgumentNullException("System reference cannot be null in CMFEnvironment");

                // STEP 2: Unsubscribe from previous system events (if applicable)
                    SystemEventsUnsubscribe(this._system);

                // STEP 3: STORE reference
                    _system = value;

                // STEP 4: Subscribe to new system events
                    SystemEventsSubscribe(this._system);
            }
        }

        private void SystemEventsSubscribe(CMFSystem system)
        {
            if (system == null)
                return;

            system.Connected += this.OnSystemConnected;
            system.Disconnected += this.OnSystemDisconnected;

            system.SchemaInitialized += this.OnSystemSchemaInitialized;

            if (system.Global != null && system.Global != this)
            {
                system.Global.ObjectWrite += this.OnSystemObjectWrite;
                system.Global.EntityPropertyChanged += this.OnSystemEntityPropertyChanged;
            }
        }

        private void SystemEventsUnsubscribe(CMFSystem system)
        {
            if (system == null)
                return;

            system.Connected -= this.OnSystemConnected;
            system.Disconnected -= this.OnSystemDisconnected;

            system.SchemaInitialized -= this.OnSystemSchemaInitialized;

            if (system.Global != null)
            {
                system.Global.ObjectWrite -= this.OnSystemObjectWrite;
                system.Global.EntityPropertyChanged -= this.OnSystemEntityPropertyChanged;
            }
        }


        /// <summary>
        /// Gets a value that specifies whether this is the "global" environment 
        /// for the System.
        /// </summary>
        public bool IsGlobal { get; private set; }


        /// <summary>
        /// Global collection of CMF Class Definitions
        /// </summary>
        public ClassLibrary Classes
        {
            get { return _classes; }
            internal set { this._classes = value; }
        }

        /// <summary>
        /// Global collection of CMF Property Definitions. Contains a flat collection of 
        /// all properties used in all classes. Some classes may share property 
        /// definitions
        /// </summary>
        public PropertyLibrary Properties
        {
            get { return _properties; }
            internal set { _properties = value; }
        }

        /// <summary>
        /// Global collection of CMF Schemata instances for this environment
        /// </summary>
        public SchemaLibrary Schemata
        {
            get { return _schemata; }
            internal set { _schemata = value; }
        }


        /// <summary>
        /// Global collection of available permissions, which can be assigned to 
        /// users/groups/roles etc via Access Control Lists (ACLs)
        /// </summary>
        public PermissionLibrary Permissions
        {
            get { return _permissions; }
            internal set { _permissions = value; }
        }


        /// <summary>
        /// Global collection of available ACL inheritance paths
        /// </summary>
        public AclPathLibrary AclPaths
        {
            get; internal set;
        }


        /// <summary>
        /// Object instance cache for this environment
        /// </summary>
        public AclLibrary Acls
        {
            get { return _acls; }
            internal set { _acls = value; }
        }


        /// <summary>
        /// Entity instance cache for this environment
        /// </summary>
        public EntityLibrary Entities
        {
            get { return _entities; }
            internal set { _entities = value; }
        }


        public EffectivePermissionsLibrary EffectivePermissions
        {
            get {
                return this._effectivePermissions ??
                       (this._effectivePermissions = new EffectivePermissionsLibrary(this));
            }
        }



        /// <summary>
        /// Gets the command queue for this environment, consisting of commands that 
        /// have been executed
        /// </summary>
        public CommandQueue CommandQueue
        {
            get { return _commandQueue ?? (_commandQueue = new CommandQueue()); }
            set { _commandQueue = value; }
        }

        /// <summary>
        /// Gets the current "serial" for the environment. Serials are sequential numbers that 
        /// can be used to determine whether any of the objects in this environment have changed 
        /// since a particular event was raised
        /// </summary>
        public CMFSerial CurrentSerial
        {
            get { return _serial; }
        }

        /// <summary>
        /// Increments the current serial and returns the result
        /// </summary>
        /// <returns></returns>
        public CMFSerial GetNextSerial()
        {
            _serial++;
            return _serial;
        }


        /// <summary>
        /// Register an event handler to receive notifications whenever any object 
        /// is written to storage (added, updated or deleted).
        /// </summary>
        /// <param name="handler"></param>
        public void AddObjectsWriteHandler(CMFObjectWriteEventHandler handler)
        {
            //this.ObjectWrite += (CMFObjectWriteEventHandler)handler.Clone();

            this.ObjectWrite -= handler;    // Ensure handler is not registered twice
            this.ObjectWrite += handler;
        }

        /// <summary>
        /// Register an event handler to receive notifications whenever an object of 
        /// a specific type is written to storage (added, updated or deleted).
        /// </summary>
        /// <param name="handler"></param>
        /// <param name="typeFilter"></param>
        public void AddCMFObjectsWriteHandler(CMFObjectWriteEventHandler handler, CMFType typeFilter)
        {
            CMFObjectWriteEventHandler handlerExisting;
            //CMFObjectWriteEventHandler handlerNew = (CMFObjectWriteEventHandler)handler.Clone();

            // STEP 1: Check to see if there is a current handler
            if (_objectWriteEventHandlersByCMFType.TryGetValue(typeFilter, out handlerExisting))
            {
                // OPTION 1a: Append new handler to existing multicast delegate
                handlerExisting += handler;
                _objectWriteEventHandlersByCMFType[typeFilter] = handlerExisting;   // Delegates are immutable, so copy the modified delegate back to the collection
            }
            else
            {
                // OPTION 1b: Add new handler to dictionary
                _objectWriteEventHandlersByCMFType.Add(typeFilter, handler);
            }
        }

        /// <summary>
        /// Remove an event handler for write events from CMF objects of a particular class
        /// </summary>
        /// <param name="handler"></param>
        /// <param name="typeFilter"></param>
        public void RemoveCMFObjectsWriteHandler(CMFObjectWriteEventHandler handler, CMFType typeFilter)
        {
            CMFObjectWriteEventHandler handlerExisting;

            // STEP 1: Check to see if there a current handler
                if (!_objectWriteEventHandlersByCMFType.TryGetValue(typeFilter, out handlerExisting))
                    return;

            // STEP 2: Remove specified handler. If the existing handler is *not* a multicast 
            //         delegate, then calling -= will set the handlerExisting variable to NULL 
            //         (i.e. removing the only delegate defined by the variable).
                handlerExisting -= handler;

            // STEP 3: If no delegates remain, remove the entry in the dictionary and unsubscribe 
            //         from PropertyChange events from the specified entity
                if (handlerExisting == null || handlerExisting.GetInvocationList().GetLength(0) == 0)
                {
                    _objectWriteEventHandlersByCMFType.Remove(typeFilter);
                }
                else
                {
                    // Delegates are immutable, so copy the modified delegate back to the collection
                    _objectWriteEventHandlersByCMFType[typeFilter] = handlerExisting;
                }
        }


        /// <summary>
        /// Register an event handler for write events in all entities (regardless of class)
        /// </summary>
        /// <param name="handler"></param>
        public void AddEntitiesWriteHandler(CMFObjectWriteEventHandler handler)
        {
            CMFType entityTypeBase = this.System.CMFTypeOf<Entity.EntityType>();

            this.AddCMFObjectsWriteHandler(handler, entityTypeBase);
        }

        /// <summary>
        /// Unregister an event handler for write events from all entities (regardless of class)
        /// </summary>
        /// <param name="handler"></param>
        public void RemoveEntitiesWriteHandler(CMFObjectWriteEventHandler handler)
        {
            CMFType entityTypeBase = this.System.CMFTypeOf<Entity.EntityType>();

            this.RemoveCMFObjectsWriteHandler(handler, entityTypeBase);
        }


        public void AddEntitiesWriteHandler(CMFObjectWriteEventHandler handler, EntityType typeFilter)
        {
            CMFObjectWriteEventHandler handlerExisting;
            //CMFObjectWriteEventHandler handlerNew = (CMFObjectWriteEventHandler)handler.Clone();

            // STEP 1: Check to see if there is a current handler
            if (_objectWriteEventHandlersByEntityType.TryGetValue(typeFilter, out handlerExisting))
            {
                // OPTION 1a: Append new handler to existing multicast delegate
                handlerExisting += handler;
                _objectWriteEventHandlersByEntityType[typeFilter] = handlerExisting;  // Delegates are immutable, so copy the modified delegate back to the collection
            }
            else
            {
                // OPTION 1b: Add new handler to dictionary
                _objectWriteEventHandlersByEntityType.Add(typeFilter, handler);
            }
        }

        public void RemoveEntitiesWriteHandler(CMFObjectWriteEventHandler handler, EntityType typeFilter)
        {
            CMFObjectWriteEventHandler handlerExisting;

            // STEP 1: Check to see if there a current handler
                if (!_objectWriteEventHandlersByEntityType.TryGetValue(typeFilter, out handlerExisting))
                    return;

            // STEP 2: Remove specified handler. If the existing handler is *not* a multicast 
            //         delegate, then calling -= will set the handlerExisting variable to NULL 
            //         (i.e. removing the only delegate defined by the variable).
                handlerExisting -= handler;

            // STEP 3: If no delegates remain, remove the entry in the dictionary and unsubscribe 
            //         from PropertyChange events from the specified entity
                if (handlerExisting == null || handlerExisting.GetInvocationList().Length == 0)
                {
                    _objectWriteEventHandlersByEntityType.Remove(typeFilter);
                } 
                else
                {
                    // Delegates are immutable, so copy the modified delegate back to the collection
                    _objectWriteEventHandlersByEntityType[typeFilter] = handlerExisting; 
                }
        }

        public void AddCMFObjectWriteHandler(CMFObject sender, CMFObjectWriteEventHandler handler)
        {
            CMFObjectWriteEventHandler handlerExisting;
            //CMFObjectWriteEventHandler handlerNew = (CMFObjectWriteEventHandler)handler.Clone();

            // STEP 1: Check to see if there is a current handler
                if (_objectWriteEventHandlersBySender.TryGetValue(sender, out handlerExisting))
                {
                    // OPTION 1a: Append new handler to existing multicast delegate
                    handlerExisting += handler;
                }
                else
                {
                    // OPTION 1b: Add new handler to dictionary
                    _objectWriteEventHandlersBySender.Add(sender, handler);
                }

            // STEP 2: Listen to PropertyChange events from the specified entity
                // Not necessary as all object Writes are fed to the evironment when objects directly call the environment's OnObjectWrite() method
                //sender.Written += new CMFObjectWriteEventHandler(OnObjectWrite);
        }

        public void RemoveCMFObjectWriteHandler(CMFObject sender, CMFObjectWriteEventHandler handler)
        {
            CMFObjectWriteEventHandler handlerExisting;

            // STEP 1: Check to see if there a current handler
                if (!_objectWriteEventHandlersBySender.TryGetValue(sender, out handlerExisting))
                    return;

            // STEP 2: Remove specified handler. If the existing handler is *not* a multicast 
            //         delegate, then calling -= will set the handlerExisting variable to NULL 
            //         (i.e. removing the only delegate defined by the variable).
                handlerExisting -= handler;

            // STEP 3: If no delegates remain, remove the entry in the dictionary and unsubscribe 
            //         from PropertyChange events from the specified entity
                if (handlerExisting == null)
                {
                    _objectWriteEventHandlersBySender.Remove(sender);
                }
        }



        /// <summary>
        /// Subscribes an event handler to receive notifications about changes received via 
        /// a particular entity
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="handler"></param>
        public bool AddEntityPropertyChangeHandler(Entity sender, EntityPropertyChangedEventHandler handler)
        {
            // STEP 1: ABORT if nothing to do
                if (sender == null)
                {
                    return false;
                }

            // STEP 2: Check to see if there is a current handler
                EntityPropertyChangedEventHandler handlerExisting;
                //EntityPropertyChangedEventHandler handlerNew = (EntityPropertyChangedEventHandler)handler.Clone();
                if (_propertyChangedEventHandlersBySender.TryGetValue(sender, out handlerExisting))
                {
                    // OPTION 1a: Append new handler to existing multicast delegate
                    handlerExisting += handler;
                    _propertyChangedEventHandlersBySender[sender] = handlerExisting;
                }
                else
                {
                    // OPTION 1b: Add new handler to dictionary
                    _propertyChangedEventHandlersBySender.Add(sender, handler);
                }

            // STEP 3: Listen to PropertyChange events from the specified entity
                sender.EntityPropertyChanged -= new EntityPropertyChangedEventHandler(OnEntityPropertyChanged);     // Ensure we only have one handler attached
                sender.EntityPropertyChanged += new EntityPropertyChangedEventHandler(OnEntityPropertyChanged);

            // RETURN: Handler Added
            return true;
        }

        /// <summary>
        /// Unsubscribes an event handler delegate to notifications about changes received via 
        /// a particular entity
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="handler"></param>
        public bool RemoveEntityPropertyChangeHandler(Entity sender, EntityPropertyChangedEventHandler handler)
        {
            // STEP 1: ABORT if nothing to do
                if (sender == null)
                {
                    return false;
                }

            // STEP 2: Check to see if there a current handler
                EntityPropertyChangedEventHandler handlerExisting;
                if (!_propertyChangedEventHandlersBySender.TryGetValue(sender, out handlerExisting))
                {
                    return false; // Nothing to do
                }

            // STEP 3: Remove specified handler. If the existing handler is *not* a multicast 
            //         delegate, then calling -= will set the handlerExisting variable to NULL 
            //         (i.e. removing the only delegate defined by the variable).
                if (handlerExisting != null)
                {
                    handlerExisting -= handler;
                }

            // STEP 4: If no delegates remain, remove the entry in the dictionary and unsubscribe 
            //         from PropertyChange events from the specified entity
                if (handlerExisting == null)
                {
                    _propertyChangedEventHandlersBySender.Remove(sender);
                    sender.EntityPropertyChanged -= new EntityPropertyChangedEventHandler(OnEntityPropertyChanged);
                }

            // RETURN: Handler removed
            return true;
        }



        #region Batch Edit Control

        /// <summary>
        /// Returns TRUE if a batch edit is currently in progress
        /// </summary>
        public bool IsBatchEditInProgress
        {
            get { return _isBatchEditInProgress; }
            protected set
            {
                _isBatchEditInProgress = value;
            }
        }

        /// <summary>
        /// Starts a batch edit operation (if one is not already in progress)
        /// </summary>
        /// <returns>TRUE if a batch edit was stated. FALSE if a batch edit was already in progress</returns>
        public virtual bool TryBatchEditBegin()
        {
			// STEP 1: Ensure method is not called multiple times
            	if (IsBatchEditInProgress) 
                    return false;

            // STEP 2: Allow actions to run before batch edit begins
                this.OnBatchEditStarting();

			// STEP 3: FLAG batch edit in progress
            	this.IsBatchEditInProgress = true;

			// STEP 4: Flush list of queued events
	            this._batchEditEventsQueue = new List<QueuedEventInfo>();

            // STEP 5: Allow actions to run at start of batch edit
                this.OnBatchEditStarted();

            return true;
        }

        /// <summary>
        /// Gets or sets the id of the thread that "owns" this environment. This is 
        /// automatically initialised to the ID of the thread that instantiates the 
        /// environment.
        /// 
        /// The property is used to propagate property changes or 
        /// </summary>
        public int OwnerThreadId { get; set; }

        /// <summary>
        /// Commences a batch edit. Will throw an exception if a batch edit is 
        /// already in progress
        /// </summary>
        /// <exception cref="InvalidOperationException">Thrown if a batch edit is already in progress</exception>
        public virtual void BatchEditBegin()
        {
            if (!this.TryBatchEditBegin())
                throw new InvalidOperationException("Batch Edit is already in progress.");
        }

        /// <summary>
        /// Finishes a batch edit and raises any "stored" change events that 
        /// were intercepted during the batch edit
        /// </summary>
        public virtual void BatchEditFinish()
        {
            // STEP 1: Abort if there is nothing to do
                if (!this.IsBatchEditInProgress)
                    return;

            // STEP 2: Allow actions to run before the end of the batch edit
                this.OnBatchEditFinishing();

            // STEP 3: Make a local copy of the logged events - incase a nested call to set a 
            //         new BatchEdit process occurs as a result of raising events in this method.
                var eventsQueue = new List<QueuedEventInfo>(_batchEditEventsQueue);
                this._batchEditEventsQueue = null;       // Clear immediately (may not be necessary)

            // STEP 4: FLAG batch edit no longer in progress
                this.IsBatchEditInProgress = false;

            // STEP 5: Raise each of the logged events in turn. Event subscribers are 
            //         responsible for recording the last time they refreshed displays / recalculated 
            //         dependent data etc. They can then compare the order of these events to determine 
            //         whether or not the event is "newer" than the latest refresh.
                // TODO: There seem to be a bug here - the counter of _batchEditPropertyChanges seem to be broken - and the enumerator enters the loop even if the counter is 0!

                // TODO: Test ForeSite with this new arrangement to see if anything breaks

                // Copy the batch edit change list to a local variable incase an event handler triggered by the event we are 
                // about to raise begins a new batch edit.
                for (int i = 0; i < eventsQueue.Count; i++ )
                {
                    eventsQueue[i].RaiseEvent();
                }

            // STEP 6: Allow actions to run after batch edit
                this.OnBatchEditFinished();

                // TODO: Consider a single queue for stored events - to be raised in order that the events were intercepted
        }


        protected virtual void OnBatchEditStarting()
        {
            this.OnBatchEditStarting(EventArgs.Empty);
        }

        protected virtual void OnBatchEditStarted()
        {
            this.OnBatchEditStarted(EventArgs.Empty);
        }

        protected virtual void OnBatchEditFinishing()
        {
            this.OnBatchEditFinishing(EventArgs.Empty);
        }

        protected virtual void OnBatchEditFinished()
        {
            this.OnBatchEditFinished(EventArgs.Empty);
        }



        protected void OnBatchEditStarting(EventArgs e)
        {
            CMFEnvironmentEventHandler handler = BatchEditStarting;
            if (handler != null) handler(this, e);
        }
        protected void OnBatchEditStarted(EventArgs e)
        {
            CMFEnvironmentEventHandler handler = BatchEditStarted;
            if (handler != null) handler(this, e);
        }
        protected void OnBatchEditFinishing(EventArgs e)
        {
            CMFEnvironmentEventHandler handler = BatchEditFinishing;
            if (handler != null) handler(this, e);
        }
        protected void OnBatchEditFinished(EventArgs e)
        {
            CMFEnvironmentEventHandler handler = BatchEditFinished;
            if (handler != null) handler(this, e);
        }


        #endregion // Batch Edit Control


        public T GetEntityByNameAs<T>(Guid domainId, string name, ObjectDetailLevel detail = ObjectDetailLevel.Summary, string[] detailSelection = null)
            where T : Entity
        {
            Entity result = this.Entities.GetItem(
                domainId,
                name,
                new EntityInitArgs
                {
                    State = ObjectInitState.Existing,
                    Detail = detail,
                    DetailSelection = detailSelection
                }
            );

            var resultNative = result as T;
            if (resultNative == null)
                throw new Exception(String.Format("Requested entity was of an unexpected type. Entity {0} is not derived from {1}", result, typeof(T).Name));

            return resultNative;
        }


        /// <summary>
        /// Returns the specified entity, loading it from persistent storage if necessary
        /// </summary>
        /// <param name="eid"></param>
        /// <param name="detail">Specifies the level of detail to ensure is loaded</param>
        /// <param name="detailSelection">If specifying custom detail, then this should be set to an array of property names that will be loaded</param>
        /// <exception cref="InvalidCastException">Throws an exception if the type of the specified entity is not castable to the requested return type</exception>
        /// <returns></returns>
        public T GetEntityAs<T>(Guid eid, ObjectDetailLevel detail = ObjectDetailLevel.Summary, string[] detailSelection = null) 
            where T : Entity
        {
            Entity result = this.Entities.GetItem(
                eid,
                new EntityInitArgs
                {
                    State = ObjectInitState.Existing,
                    Detail = detail,
                    DetailSelection = detailSelection
                }
            );

            var resultNative = result as T;
            if (resultNative == null)
                throw new InvalidCastException(String.Format("Requested entity was of an unexpected type. Entity {0} is not derived from {1}", result, typeof(T).Name));

            return resultNative;
        }

        /// <summary>
        /// Attempts to get the specified entity, loading if from persistent storage if necessary.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="eid"></param>
        /// <param name="result"></param>
        /// <param name="detail"></param>
        /// <param name="detailSelection"></param>
        /// <exception cref="InvalidCastException">Throws an exception if the type of the specified entity is not castable to the requested return type</exception>
        /// <returns></returns>
        public bool TryGetEntityAs<T>(Guid eid, out T result, ObjectDetailLevel detail = ObjectDetailLevel.Summary, string[] detailSelection = null)
                    where T : Entity
        {
            // STEP 1: Build Init Args
                var args = new EntityInitArgs
                {
                    State = ObjectInitState.Existing,
                    Detail = detail,
                    DetailSelection = detailSelection
                };

            // STEP 2: Attempt to fetch object
                Entity entity;
                if (!this.Entities.TryGetItem(eid, out entity, args))
                {
                    result = null;
                    return false;
                }

            // STEP 3: Ensure returned entity is of the correct type
                result = entity as T;
                if (result == null)
                    throw new InvalidCastException(String.Format("Requested entity was of an unexpected type. Entity {0} is not derived from {1}", entity, typeof(T).Name));

            // RETURN: Success
            return true;
        }



        /// <summary>
        /// Attempts to get the specified entity, loading if from persistent storage if necessary. An 
        /// exception will be thrown if an entity with the specified name cannot be found in the domain
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="domainId"></param>
        /// <param name="name"></param>
        /// <param name="detail"></param>
        /// <param name="detailSelection"></param>
        /// <returns></returns>
        public T GetEntityAs<T>(Guid domainId, string name, ObjectDetailLevel detail = ObjectDetailLevel.Summary, string[] detailSelection = null)
            where T : Entity
        {
            // STEP 1: Build Init Args
                var args = new EntityInitArgs
                {
                    State = ObjectInitState.Existing,
                    Detail = detail,
                    DetailSelection = detailSelection
                };

            // STEP 2: Attempt to fetch object
                Entity entity = this.Entities.GetItem(domainId, name, args);

            // STEP 3: Ensure returned entity is of the correct type
                T result = entity as T;
                if (result == null)
                    throw new InvalidCastException(String.Format("Requested entity was of an unexpected type. Entity {0} is not derived from {1}", entity, typeof(T).Name));

            // RETURN: Result entity as specified type
            return result;
        }


        /// <summary>
        /// Attempts to get the specified entity, loading if from persistent storage if necessary.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="domainId"></param>
        /// <param name="name"></param>
        /// <param name="result"></param>
        /// <param name="detail"></param>
        /// <param name="detailSelection"></param>
        /// <exception cref="InvalidCastException">Throws an exception if the type of the specified entity is not castable to the requested return type</exception>
        /// <returns></returns>
        public bool TryGetEntityAs<T>(Guid domainId, string name, out T result, ObjectDetailLevel detail = ObjectDetailLevel.Summary, string[] detailSelection = null)
            where T : Entity
        {
            // STEP 1: Build Init Args
                var args = new EntityInitArgs
                {
                    State = ObjectInitState.Existing,
                    Detail = detail,
                    DetailSelection = detailSelection
                };

            // STEP 2: Attempt to fetch object
                Entity entity;
                if (!this.Entities.TryGetItem(domainId, name, out entity, args))
                {
                    result = null;
                    return false;
                }

            // STEP 3: Ensure returned entity is of the correct type
                result = entity as T;
                if (result == null)
                    throw new InvalidCastException(String.Format("Requested entity was of an unexpected type. Entity {0} is not derived from {1}", entity, typeof(T).Name));

            // RETURN: Success
            return true;
        }


        /// <summary>
        /// Returns the specified entity, loading it from persistent storage if necessary
        /// </summary>
        /// <param name="eid"></param>
        /// <param name="detail">Specifies the level of detail to ensure is loaded</param>
        /// <param name="detailSelection">If specifying custom detail, then this should be set to an array of property names that will be loaded</param>
        /// <returns></returns>
        public Entity GetEntity(Guid eid, ObjectDetailLevel detail, string[] detailSelection = null)
        {
            return this.Entities.GetItem(
                eid,
                new EntityInitArgs {
                    State = ObjectInitState.Existing,
                    Detail = detail,
                    DetailSelection = detailSelection
                }
            );
        }

        /// <summary>
        /// Returns the specified entity, loading it from persistent storage if necessary
        /// </summary>
        /// <param name="domainId"></param>
        /// <param name="name"> </param>
        /// <param name="detail">Specifies the level of detail to ensure is loaded</param>
        /// <param name="detailSelection">If specifying custom detail, then this should be set to an array of property names that will be loaded</param>
        /// <returns></returns>
        public Entity GetEntity(Guid domainId, string name, ObjectDetailLevel detail, string[] detailSelection = null)
        {
            return this.Entities.GetItem(
                domainId,
                name,
                new EntityInitArgs
                {
                    State = ObjectInitState.Existing,
                    Detail = detail,
                    DetailSelection = detailSelection
                }
            );
        }


        /// <summary>
        /// Gets or sets a reference to a root entity. Useful for architectures 
        /// where it is desirable to store only one reference to the environment 
        /// and its data.
        /// </summary>
        public virtual IEntityNamespace EntityNamespace
        {
            get { return _entityNamespace; }
            set { _entityNamespace = value; }
        }


        /// <summary>
        /// Gets the storage device "connection" being used for this "session". Currently 
        /// each system supports only one storage device connection, however in the future 
        /// multi-threaded applications may be able to access a thread-specific 
        /// (environment specific) connection instance here.
        /// </summary>
        public StorageDevice StorageDevice
        {
            get
            {
                if (_storageDevice == null)
                {
                    this._storageDevice = this.System.GetStorageDevice(this);
                }
                
                return _storageDevice;
            }
        }

        /// <summary>
        /// Returns a reference to the "root" entity in the system (initialised within 
        /// this environment). Typically this is the root domain.
        /// </summary>
        public Domain Root { get; private set; }



        /// <summary>
        /// Event handler to receive property change notifications 
        /// from Global environment
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        void OnSystemEntityPropertyChanged(Entity sender, EntityPropertyChangedArgs e)
        {
            if (this.ChangePropagationMode != EnvironmentChangePropagationMode.Live)
                return;

            if (this.State != EnvironmentState.Initialized)
                return;

            if (sender.Environment == this || (e != null && e.Entity != null && e.Entity.Environment == this))
                return;

            // TODO: Need to consider thread safety here - and to NOT pass on entity references from another environment
            // TODO: There is no need for a property change event from an entity in another environment - however, an ExternalEnvironmentEntityPropertyChanged event could be provided
            //OnEntityPropertyChanged(sender, e); 
        }

        /// <summary>
        /// Event handler to receive write events from Global environment
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        void OnSystemObjectWrite(CMFObject sender, CMFObjectWriteArgs e)
        {
            // STEP 1: ABORT if this environment isn't required to propagate changes 
            //         from other environments
                if (this.ChangePropagationMode != EnvironmentChangePropagationMode.Live)
                    return;

                if (this.State != EnvironmentState.Initialized)
                    return;

            // STEP 2: ABORT if we are receiving an event that originated from THIS environment
                if (sender.Environment == this || (e != null && e.SourceObject != null && e.SourceObject.Environment == this))
                    return;

                if (e == null)
                    throw new ArgumentNullException("e");

            // STEP 3: REFRESH instances of the object in this environment if necessary
                var objectsRefreshed = new HashSet<CMFObject>();

                var id = (e.SourceObject != null) ? e.SourceObject.Identifier : null;

                foreach (var library in GetLocalObjectLibraries(e.SourceObject))
                {
                    // If we're dealing with an object that has associated libraries, then 
                    // the ID is important. Check it is not indeterminate
                    if (id == null || id.IsIndeterminate)
                        throw new InvalidOperationException("ObjectWrite event raised without a specific SourceObject reference!");

                    CMFObject objLocal;
                    if (library.TryGetObjectFromCache(id, out objLocal))
                    {
                        if (e.OperationType == WriteOperationType.Delete)
                        {
                            library.UnregisterObject(objLocal);
                        }
                        else
                        {
                            // An environment-local instance of the object is already 
                            // loaded within the library. Refresh (re-load) it, provided 
                            // the instance is not shared with another library and has 
                            // already been refreshed.
                            if (!objectsRefreshed.Contains(objLocal))
                            {
                                objLocal.Refresh();
                                objectsRefreshed.Add(objLocal);
                            }                            
                        }
                    }
                    else if (library.LibraryBehaviour == CMFObjectLibraryBehaviour.AuthorativeLibrary && (e.OperationType != WriteOperationType.Delete))
                    {
                        // Object has not been loaded into library yet. Library is an "authorative" 
                        // library that should contain a current list of ALL applicable objects.
                        
                        library.TryGetObject(id, out objLocal); // Load an environment-local instance from storage
                    }
                }

            //if (e == null)
            //    throw new ArgumentNullException("e", "Invalid ObjectWrite event raised (event args are null). ObjectWrite event arguments are not optional.");

            this.OnObjectWrite(sender, e);
        }


        /// <summary>
        /// Gets the object library/libraries associated with the specified 
        /// object. If no libraries can be found then an empty list will be 
        /// returned. No exception is thrown.
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public IList<ICMFObjectLibrary> GetLocalObjectLibraries(CMFObject obj, bool raiseExceptions = false)
        {
            IList<ICMFObjectLibrary> result;
            if (TryGetLocalObjectLibraries(obj, out result))
                return result;

            if (raiseExceptions)
                throw new InvalidOperationException(String.Format("Internal Error: Could not find the library or libraries associated with object {0}", obj));

            return new ICMFObjectLibrary[0];
        }

        public bool TryGetLocalObjectLibraries(CMFObject obj, out IList<ICMFObjectLibrary> libraries)
        {
            if (obj == null)
            {
                libraries = null;
                return false;
            }

            var cmfType = obj.GetCMFType<CMFType>();
            if (cmfType == null)
                throw new Exception("Internal Error: CMFObject does not have an associated CMF Type!");

            libraries = cmfType.GetLibraries(this);

            return (libraries != null) && (libraries.Count > 0);
        }


        /// <summary>
        /// Returns a local instance of the specified object - loading the object from 
        /// storage if required - or cloning the specified object if a copy cannot be 
        /// loaded from this environment.
        /// 
        /// This method is useful for resolving object references during cloning.
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public CMFObject GetLocalObjectReference(CMFObject obj)
        {
            // STEP 1: Perform some pre-checks here for better performance
                if (obj == null)
                    return null;

                if (obj.Environment == this)
                    return obj;

            // STEP 2: Attempt to get current environment instance if possible. This 
            //         call will also return the original object if it is a member 
            //         of this environment.
                CMFObject objLocal;
                if (TryGetLocalObjectInstance(obj, out objLocal, loadObjectsInAuthorativeLibraries:true, loadAllObjects:true))
                    return objLocal;

            // STEP 3: If the original object is from a differnet environment and 
            //         we could not find it in local libraries (e.g. it's an unsaved 
            //         object, or a virtual object), then we will clone it in memory.
                return obj.CopyAs<CMFObject>(this, CopyDepth.InstanceAndPropertiesAndChildren);
        }


        /// <summary>
        /// Returns a local instance of the specified object - loading the object from 
        /// storage if required. An exception will be raised if the specified object 
        /// cannot be found in this environment (as will be the case for unsaved 
        /// objects from other environments)
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public T GetLocalObjectInstance<T>(T obj) 
            where T : CMFObject
        {
            // Perform some pre-checks here for better performance
            if (obj == null)
                return null;

            if (obj.Environment == this)
                return obj;

            // Delegate to TryGetLocalObjectInstance
            CMFObject objLocal;
            if (!TryGetLocalObjectInstance(obj, out objLocal, loadObjectsInAuthorativeLibraries: true, loadAllObjects: true))
                throw new ArgumentException(String.Format("Could not retrieve an environment-local instance of object \"{0}\" from any of its associated libraries", obj));

            // RETURN: Local object instance, from library
            return Converters.CastTo<T>(
                objLocal, 
                String.Concat(
                    "Internal Error: Could not retrieve an environment-local instance of object \"", 
                    obj.ToString(), 
                    "\". The returned object was of type \"{1}\", whereas the expected result should be derived from \"{0}\""
                ),
                ensureNonNull:true
            );            
        }



        /// <summary>
        /// Attempts to fetch an instance of the specified object from this environment's libraries.
        /// </summary>
        /// <param name="obj"></param>
        /// <param name="objLocal"></param>
        /// <param name="loadObjectsInAuthorativeLibraries">Load objects that belong to an "Authorative library" if they are not already in memory in this environment. The default is TRUE, since an object that is newly created in another environment won't yet be loaded in this environment and authorative libraries should always contain a complete collection of all objects</param>
        /// <param name="loadAllObjects">If set to true then the object will be loaded from disk if it is not already loaded for this environment - regardless of the type of its associated library</param>
        /// <returns>TRUE if a local copy of the object could be found. FALSE if the source reference is null, or a local instance could not be fetched.</returns>
        public bool TryGetLocalObjectInstance<T>(T obj, out T objLocal, bool loadObjectsInAuthorativeLibraries = true, bool loadAllObjects = false)
            where T : CMFObject
        {
            // Initialise result;
            objLocal = null;

            // STEP 1: ABORT if nothing to do (specified object null or already from this environment)
                if (obj == null)
                    return false;

                if (obj.Environment == this)
                {
                    objLocal = obj;
                    return true;
                }

            // STEP 2: Determine whether we can get a local instance
                IList<ICMFObjectLibrary> libraries;
                if (!TryGetLocalObjectLibraries(obj, out libraries))
                    return false;

                var id = obj.Identifier;
                if (id == null || id.IsIndeterminate)
                    throw new Exception("Internal Error: Specified object does not have a valid identifier");

            // STEP 3: Attempt to fetch a local instance from one of the environment-local 
            //         libraries that serve the specified object
                CMFObject objWorking = null;
                foreach (var library in libraries)
                {
                    if (library.TryGetObjectFromCache(id, out objWorking))
                        break;

                    bool loadObjects = loadAllObjects ||
                                       ((library.LibraryBehaviour == CMFObjectLibraryBehaviour.AuthorativeLibrary) && loadObjectsInAuthorativeLibraries);

                    if (loadObjects && library.TryGetObject(id, out objWorking))
                        break;
                }
                if (objWorking != null)
                {
                    objLocal = objWorking as T;
                    if (objLocal == null)
                        throw new InvalidOperationException(String.Format("Internal Error: Object \"{0}\" found in library does not match requested type {1}", objWorking, typeof(T).Name));
                }

            // RETURN: TRUE if a local object reference could be found
            return (objLocal != null);
        }


        /// <summary>
        /// Ensures that the CMFObjectWriteArgs supplied are local to this environment. Updates the source 
        /// variable and returns the variable for method-chaining.
        /// </summary>
        /// <param name="e"></param>
        /// <returns></returns>
        private CMFObjectWriteArgs EnsureLocalObjectWriteArgs(ref CMFObjectWriteArgs e)
        {
            if (e == null)
                throw new ArgumentNullException("e", "Invalid ObjectWrite event raised (event args are null). ObjectWrite event arguments are not optional.");

            if (e.Environment != this)
                e = e.CopyAs<CMFObjectWriteArgs>(this, CopyDepth.InstanceAndPropertiesAndChildren);

            return e;
        }

        /// <summary>
        /// Ensures that the specified object reference is local to this environment. Updates the source 
        /// variable and returns the local object reference for method-chaining.
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public CMFObject EnsureLocalObject(ref CMFObject obj)
        {
            // STEP 1: Return NULL reference unmodified
                if (obj == null)
                    return null;

            // STEP 2: Return local object reference unmodified
                if (obj.Environment == this)
                    return obj;

            // STEP 3: Load local instance of object (if existing), or clone (if virtual or new, or if the type does not have an associated library)
                CMFObject objLocal;

                if (!obj.IsExisting || !TryGetLocalObjectInstance(obj, out objLocal, loadObjectsInAuthorativeLibraries: true, loadAllObjects: true))
                {
                    objLocal = obj.CopyAs<CMFObject>(this, CopyDepth.InstanceAndProperties);
                }

            // STEP 4: Update supplied reference, replacing it with the local version
                obj = objLocal;

            // RETURN: Local reference
            return obj;
        }

        /// <summary>
        /// Ensures the specified set of objects is local to this environment
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="objects"></param>
        public void EnsureLocalObjects<T>(IList<T> objects) where T : CMFObject
        {
            if (objects == null)
                return;

            for (int i = 0; i < objects.Count; i++)
            {
                CMFObject item = objects[i];
                EnsureLocalObject(ref item);

                objects[i] = (T)item;
            }
        }



        protected virtual void OnEntityPropertyChanged(Entity sender, EntityPropertyChangedArgs e)
        {
            // STEP 1: Create a new "latest" serial and store this with the 
            //         event args.
                e.EnsureSerial();
                // TODO: Implement cloning for EntityPropertyChangedArgs and fetch serial local to THIS environment

            // STEP 2: Determine whether to raise the event, or log it.
                if (IsBatchEditInProgress)
                {
                    // OPTION 2a: Log the event
                    _batchEditEventsQueue.Add(new QueuedPropertyChangedEvent(this, sender, e));
                }
                else
                {
                    // OPTION 2b: Raise the event
                    RaiseEntityPropertyChanged(sender, e);
                }
        }


        protected virtual void RaiseEntityPropertyChanged(Entity sender, EntityPropertyChangedArgs e)
        {
            // STEP 1: Raise "global" property change event if any listeners are 
            //         subscribed
                var handlerGlobal = this.EntityPropertyChanged;
                if (handlerGlobal != null)
                {
                    handlerGlobal(sender, e);
                }

            // STEP 2: Call delegates registered to receive the sender's events
                EntityPropertyChangedEventHandler handler;
                if (_propertyChangedEventHandlersBySender.TryGetValue(sender, out handler))
                {
                    handler(sender, e);
                }

            // STEP 3: Notify global environment (provided we are the "source environment" of the 
            //         change, and that the property change is due to a change in the stored value)
                if (e.Flags.HasFlag(PropertySetArgs.SystemLoadedValue))
                {
                    if (
                        !this.IsGlobal && 
                        (sender.Environment == this || (e.Entity != null && e.Entity.Environment == this))
                        )
                    {
                        this.System.Global.OnEntityPropertyChanged(sender, e);
                    }                    
                }

        }



        /// <summary>
        /// Called by all CMFObjects when they are written to notify environment of change
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        internal virtual void OnObjectWrite(CMFObject sender, CMFObjectWriteArgs e)
        {
            // STEP 1: Create a new "latest" serial and store this with the 
            //         event args.
                e.Serial = this.GetNextSerial();

            // STEP 2: Determine whether to raise the event, or log it.
                if (this.IsBatchEditInProgress)
                {
                    // OPTION 2a: Log the event
                    _batchEditEventsQueue.Add(new QueuedCMFObjectWriteEvent(this, sender, e));
                }
                else
                {
                    // OPTION 2b: Raise the event
                    RaiseObjectWrite(sender, e);
                }
        }

        protected virtual void RaiseObjectWrite(CMFObject sender, CMFObjectWriteArgs e)
        {
            var senderOriginal = sender;
            var eOriginal = e;


            // STEP 1: Raise "global" property change event if any listeners are 
            //         subscribed
                CMFObjectWriteEventHandler handlerGlobal = this.ObjectWrite;
                if (handlerGlobal != null)
                    handlerGlobal(EnsureLocalObject(ref sender), EnsureLocalObjectWriteArgs(ref e));

            // STEP 2: Call delegates registered to receive the sender's events
                CMFObjectWriteEventHandler handler;

                // TODO: Provide support for inheritence in event handler subscriptions
                //       (i.e. ability to register event handlers for a parent type and receive events from all subtypes)

                // 2a) Notify event handlers subscribed to receive events for a particular CMF type
                    CMFType cmfType = sender.GetCMFType<CMFType>();
                    if (_objectWriteEventHandlersByCMFType.TryGetValue(cmfType, out handler))
                    {
                        handler(EnsureLocalObject(ref sender), EnsureLocalObjectWriteArgs(ref e));
                    }

                // 2b) Notify event handlers subscribed to receive events for a particular entity type
                    var senderEntity = sender as Entity;
                    if (senderEntity != null)
                    {
                        EntityType entityType = senderEntity.GetEntityType();
                        if (_objectWriteEventHandlersByEntityType.TryGetValue(entityType, out handler))
                        {
                            handler(EnsureLocalObject(ref sender), EnsureLocalObjectWriteArgs(ref e));
                        }
                    }

                // 2c) Notify event handlers subscribed to receive events from a specific 
                //     CMF object instance
                    if (_objectWriteEventHandlersBySender.TryGetValue(sender, out handler))
                    {
                        handler(EnsureLocalObject(ref sender), EnsureLocalObjectWriteArgs(ref e));
                    }

            // STEP 3: Notify global environment (provided we are the 
            //         "source environment" of the change)
                if (!this.IsGlobal && (senderOriginal.Environment == this || (eOriginal.SourceObject != null && eOriginal.SourceObject.Environment == this)))
                {
                    this.System.Global.OnObjectWrite(senderOriginal, eOriginal);
                }
        }




        #region Event Handlers

        protected virtual void OnSystemSchemaInitialized(CMFSystem sender, EventArgs e)
        {
            this.DoFillBaseData();
        }

        protected virtual void OnSystemDisconnected(CMFSystem sender, EventArgs e)
        {
            // DEFAULT IMPLEMENTATION: Do nothing
        }

        protected virtual void OnSystemConnected(CMFSystem sender, EventArgs e)
        {
            // DEFAULT IMPLEMENTATION: Do nothing
        }



        #endregion




        #region Implementation


        /// <summary>
        /// Implementors may use this method to populate base data (e.g. Libraries) 
        /// when the schema is initialised. This will be called either on instantiation of the 
        /// Environment (if the storage device is already initialised) - or 
        /// immediately following initialisation.
        /// </summary>
        protected virtual void DoFillBaseData()
        {
            // TODO: Consider refactoring this into libraries themselves

            // DEFAULT IMPLEMENTATION: Fill Permissions library
            this.Permissions.LoadItems();

            // DEFAULT IMPLEMENTATION: Fill AclPaths library
            this.AclPaths.LoadItems();
        }

        /// <summary>
        /// Implementors may use this method to perform initialisation after all constructors 
        /// have run. A call to Initialize() must be made in the concreete class constructor.
        /// </summary>
        protected virtual void DoInitialize()
        {
            // DEFAULT IMPLEMENTATION: Nothing to do.

        }


        #endregion // Implementation




        #region IEntityNamespace Members

        public Entity GetEntityByName(string name)
        {
            return EntityNamespace.GetEntityByName(name);
        }

        public bool TryGetEntityByName(string name, out Entity entity)
        {
            return EntityNamespace.TryGetEntityByName(name, out entity);
        }

        public void RegisterEntity(Entity entity)
        {
            EntityNamespace.RegisterEntity(entity);
        }

        public void UnregisterEntity(Entity entity)
        {
            EntityNamespace.UnregisterEntity(entity);
        }

        public void UpdateEntity(Entity entity, string previousName)
        {
            EntityNamespace.UpdateEntity(entity, previousName);
        }

        #endregion



        #region Private Classes


        protected abstract class QueuedEventInfo
        {
            private CMFEnvironment _environment;

            protected QueuedEventInfo(CMFEnvironment environment)
            {
                this._environment = environment;
            }


            public CMFEnvironment Environment
            {
                get { return _environment; }
            }

            public abstract CMFObject Sender { get; }
            public abstract EventArgs Args { get; }

            public abstract void RaiseEvent();


        }

        /// <summary>
        /// Base class for a queued event
        /// </summary>
        /// <typeparam name="TSender"></typeparam>
        /// <typeparam name="TArgs"></typeparam>
        protected abstract class QueuedEventInfo<TSender, TArgs> 
            : QueuedEventInfo
            where TSender : CMFObject
            where TArgs : EventArgs
        {
            private TSender _senderNative;
            private TArgs _argsNative;


            protected QueuedEventInfo(CMFEnvironment environment, TSender sender, TArgs args) 
                : base(environment)
            {
                _senderNative = sender;
                _argsNative = args;
            }


            public override CMFObject Sender
            {
	            get { return _senderNative; }
            }

            protected TSender SenderNative
            {
                get { return _senderNative; }
            }

            public override EventArgs Args
            {
	            get { return _argsNative; }
            }

            public TArgs ArgsNative
            {
                get { return _argsNative; }
            }
        }

        protected sealed class QueuedPropertyChangedEvent : QueuedEventInfo<Entity, EntityPropertyChangedArgs>
        {
            public QueuedPropertyChangedEvent(CMFEnvironment environment, Entity sender, EntityPropertyChangedArgs args) 
                : base(environment, sender, args)
            {
            }

            public override void RaiseEvent()
            {
                this.Environment.RaiseEntityPropertyChanged(this.SenderNative, this.ArgsNative);
            }
        }

        protected sealed class QueuedCMFObjectWriteEvent : QueuedEventInfo<CMFObject, CMFObjectWriteArgs>
        {
            public QueuedCMFObjectWriteEvent(CMFEnvironment environment, CMFObject sender, CMFObjectWriteArgs args)
                : base(environment, sender, args)
            {
            }

            public override void RaiseEvent()
            {
                this.Environment.OnObjectWrite(this.SenderNative, this.ArgsNative);
            }
        }


        #endregion // Private Classes

    


        public void Dispose()
        {
            if (this.State != EnvironmentState.Disposed)
                this.State = EnvironmentState.Disposing;

            Dispose(true);

            // Call SupressFinalize in case a subclass implements a finalizer.
            GC.SuppressFinalize(this);

            this.State = EnvironmentState.Disposed;
        }

        /// <summary>
        /// See canonical "IDisposable" pattern at http://msdn.microsoft.com/en-us/library/fs2xkftw.aspx and http://msdn.microsoft.com/en-us/library/ms244737.aspx
        /// </summary>
        /// <param name="disposing"></param>
        protected virtual void Dispose(bool disposing)
        {
            if (this.State == EnvironmentState.Disposed)
                return;

            // STEP 1: Pass on call to dispose to child IDisposable objects - and perform 
            //         any operations that rely on valid object references in members.
                if (disposing)
                {
                    // Pass on call to dispose to child IDisposable objects. Only do this if we have 
                    // been called by the Dispose() method (and disposing = true). If we have been 
                    // called via the finalizer we cannot be certain these objects will still exist!

                    // Dispose of libraries
                    this._entities.Dispose();
                    this._classes.Dispose();
                    this._schemata.Dispose();
                    this._properties.Dispose();

                    this._acls.Dispose();

                    this._permissions.Dispose();

                    // Unregister global event handlers and remove system backpointer
                    SystemEventsUnsubscribe(this._system);
                }

            // STEP 2: Common code that will run even if we are being finalised.
                // 2a) Clear backpointers
                    this._system = null;
                    
                // 2b) Clear event handlers
                    this.ObjectWrite = null;
                    this.EntityPropertyChanged = null;
        }


        // Use C# destructor syntax for finalization code. 
        // This destructor will run only if the Dispose method  
        // does not get called. 
        // It gives this class the opportunity to finalize. 
        // Do not provide destructors in types derived from this class.
        ~CMFEnvironment()      
        {
            if (this.State != EnvironmentState.Disposed)
                this.State = EnvironmentState.Disposing;

            // Call Dispose implementation, flagging that it has not been called 
            // via an invokation of Dispose() (and that object references may have 
            // been finalised already)
            Dispose(false);

            this.State = EnvironmentState.Disposed;
        }
    }
}


/*
        /// <summary>
        /// Provides somewhere for derived classes to perform custom actions between establishing a 
        /// Serial for the event, and logging/raising it.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        /// <param name="raiseEvent">Set this to FALSE in order to block the event from being raised/logged.</param>
        protected virtual void OnEntityPropertyChanged(Entity sender, PropertyChangedArgs e, ref bool raiseEvent) 
        {
            // Do nothing
        }

*/