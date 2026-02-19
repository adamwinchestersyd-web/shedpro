using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.PerformanceData;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using Resolv.CMF.AccessControl;
using Resolv.CMF.Schema.RSCMFV1;
using Resolv.CMF.Storage;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.ValueTypes;
using Resolv.CMF.Entities;
using Resolv.CMF.UI;

namespace Resolv.CMF
{
    #region Supporting Types

    #region Event Args Classes


    public class CMFNotice
    {
        protected const int C_SystemAvailableMessageId = 1;
        protected const int C_SystemUnavailableIncompatibleSchemaMessageId = 2;
        protected const int C_SystemBusyInitializingSchemaMessageId = 10;


        protected const int C_SchemaInitializingMessageId = 1000;
        protected const int C_SchemaInitializedSuccessfullyMessageId = 1001;
        protected const int C_SchemaInitializationFailedMessageId = 1002;
        protected const int C_SchemaCoreDataInitializingMessageId = 1003;
        protected const int C_SchemaCoreDataInitializedSuccessfullyMessageId = 1004;


        public static readonly int SystemAvailableMessageId = C_SystemAvailableMessageId;
        public static readonly int SystemUnavailableIncompatibleSchemaMessageId = C_SystemUnavailableIncompatibleSchemaMessageId;
        public static readonly int SystemBusyInitializingSchemaMessageId = C_SystemBusyInitializingSchemaMessageId;


        public static readonly int SchemaInitializingMessageId = C_SchemaInitializingMessageId;
        public static readonly int SchemaInitializedSuccessfullyMessageId = C_SchemaInitializedSuccessfullyMessageId;

        public static readonly int SchemaInitializationFailedMessageId = C_SchemaInitializationFailedMessageId;

        public static readonly int SchemaCoreDataInitializingMessageId = C_SchemaCoreDataInitializingMessageId;
        public static readonly int SchemaCoreDataInitializedSuccessfullyMessageId = C_SchemaCoreDataInitializedSuccessfullyMessageId;


        public CMFNotice(int messageId, object data)
        {
            this.SetData(messageId, data);
        }


        public string Message
        {
            get { return this.GetMessage(Thread.CurrentThread.CurrentCulture, Thread.CurrentThread.CurrentUICulture); }
        }


        public string GetMessage(CultureInfo formattingCulture, CultureInfo languageCulture)
        {
            if (this.MessageId == 0)
                return "";

            // Return message using User's choice of language and formatting preferences
            return this.DoGetMessage(this.MessageId, this.Data, formattingCulture, languageCulture);
        }


        public int MessageId { get; protected set; }

        public object Data { get; protected set; }


        protected void SetData(int messageId, object data)
        {
            // Validate message id and expected type of data
            if (!DoValidateData(messageId, data))
            {
                throw new ArgumentException("Invalid Message ID, or unexpected data type for message");
            }

            this.MessageId = messageId;
            this.Data = data;
        }

        protected virtual bool DoValidateData(int messageId, object data)
        {
            switch (messageId)
            {
                case C_SchemaInitializingMessageId:
                case C_SchemaInitializedSuccessfullyMessageId:
                case C_SchemaInitializationFailedMessageId:
                case C_SchemaCoreDataInitializingMessageId:
                case C_SchemaCoreDataInitializedSuccessfullyMessageId:
                    return data is StorageSchemaInfo;

                case C_SystemAvailableMessageId:
                case C_SystemUnavailableIncompatibleSchemaMessageId:
                case C_SystemBusyInitializingSchemaMessageId:
                    return true;
            }

            return false;
        }


        protected virtual string DoGetMessage(int messageId, object data, CultureInfo formattingCulture, CultureInfo languageCulture)
        {
            // STEP 1: Get Message Template
                // TODO: Load translations from resource file
                string messageTemplate = "";
                switch (messageId)
                {
                    case C_SchemaInitializingMessageId:
                        messageTemplate = "Schema {0} Initialising ...";
                        break;

                    case C_SchemaInitializedSuccessfullyMessageId:
                        messageTemplate = "Schema {0} Initialized.";
                        break;

                    case C_SchemaInitializationFailedMessageId:
                        messageTemplate = "Schema {0} Initialisation failed!";
                        break;

                    case C_SchemaCoreDataInitializingMessageId:
                        messageTemplate = "Schema {0}: Initialising Core Data ...";
                        break;

                    case C_SchemaCoreDataInitializedSuccessfullyMessageId:
                        messageTemplate = "Schema {0}: Core Data Initialised.";
                        break;


                    case C_SystemAvailableMessageId:
                        messageTemplate = "System Ready";
                        break;
                    case C_SystemUnavailableIncompatibleSchemaMessageId:
                        messageTemplate = "System Unavailable: Schema Update Required";
                        break;
                    case C_SystemBusyInitializingSchemaMessageId:
                        messageTemplate = "Schema Initialisation in Progress";
                        break;

            }

            // STEP 2: Format message
                switch (messageId)
                {
                    case C_SchemaInitializingMessageId:
                    case C_SchemaInitializedSuccessfullyMessageId:
                    case C_SchemaInitializationFailedMessageId:
                    case C_SchemaCoreDataInitializingMessageId:
                    case C_SchemaCoreDataInitializedSuccessfullyMessageId:
                    {
                        // RETURN: Message with placeholder for schema name
                        StorageSchemaInfo schemaInfo = (StorageSchemaInfo)data;
                        return string.Format(formattingCulture, messageTemplate, schemaInfo.VID);
                    }

                    default:
                        // RETURN: Message with no placeholder
                        return messageTemplate;
                }
        }
    }



    public class CMFSystemSchemaEventArgs : EventArgs
    {
        public CMFSystemSchemaEventArgs(StorageSchemaInfo schema)
        {
            this.Schema = schema;
        }


        public StorageSchemaInfo Schema { get; private set; }
    }


    public class CMFSystemNoticeEventArgs : EventArgs
    {
        private CMFNotice _notice;

        public CMFSystemNoticeEventArgs(int messageId, object data)
        {
            this._notice = new CMFNotice(messageId, data);
        }


        public string Message
        {
            get { return this._notice.Message; }
        }

        public string GetMessage(CultureInfo formattingCulture, CultureInfo languageCulture)
        {
            return this._notice.GetMessage(formattingCulture, languageCulture);
        }
    }


    public class CMFSystemStateChangedEventArgs : EventArgs
    {
        public CMFSystemStateChangedEventArgs(CMFSystemState previousState, CMFSystemState currentState)
        {
            this.PreviousState = previousState;
            this.CurrentState = currentState;
        }

        public CMFSystemState PreviousState { get; private set; }

        public CMFSystemState CurrentState { get; private set; }

    }

    #endregion // Event Args Classes


    [Flags]
    public enum CMFSystemState : int
    {
        UNDEFINED = 0,

        // System Connection Status
        [Description("System Offline")]
        Offline = 0x01,

        [Description("System Online")]
        Online = 0x02,


        //[Description("Available")]
        //Available = 0x04,

        // System Unavailable States ...

        /// <summary>
        /// System is not available, due to situations such as a required schema upgrade, or 
        /// a damaged or offline storage device
        /// </summary>
        [Description("Unavailable")]
        Unavailable = 0x08,

        /// <summary>
        /// The system is not available due to being busy.
        /// </summary>
        [Description("Busy")]
        Busy = 0x10,
    }

    [Flags]
    public enum CMFSystemStorageState : int
    {
        UNDEFINED = 0,

        // FLAGs that schema is completely empty
        SchemaUninitialized = 1,

        // FLAGs that Schema can be used as-is
        SchemaCompatible = 2,

        // FLAGs that Schema is not the most current version, and an optional (or required) upgrade is available
        SchemaUpgradeAvailable = 4,

        // FLAGS that Schema is not the most current version and MUST be upgraded. If this is set, SchemaCompatible will not be set
        SchemaUpgradeRequired = 8,

        // FLAGS that the Schema cannot be upgraded to the required version (or the schema is a later version than expected and is not backward compatible)
        SchemaIncompatible = 16,
    }



    public delegate void SystemSchemaEventHandler(CMFSystem sender, CMFSystemSchemaEventArgs e);

    public delegate void SystemConnectionEventHandler(CMFSystem sender, EventArgs e);


    public delegate void SystemStateChangedEventHandler(CMFSystem sender, CMFSystemStateChangedEventArgs e);

    public delegate void SystemNoticeEventHandler(CMFSystem sender, CMFSystemNoticeEventArgs e);


    #endregion // Supporting Types



    #region CMFSystem Implementations

    public sealed class BasicSystem : CMFSystem
    {
        public BasicSystem(StorageDevice storageDevice)
            : base(storageDevice)
        {

        }

        protected override CMFEnvironment DoNewEnvironment(CMFUserSession session, bool isGlobal, string id)
        {
            return new BasicEnvironment(session, isGlobal, id);
        }
    }

    #endregion // CMFSystem Implementations








    /// <summary>
    /// Provides a root controller for all interaction with the storage 
    /// device. May also cache loaded data, holding loaded objects in 
    /// in-memory collections.
    /// </summary>
    public abstract class CMFSystem
    {
        // TODO: Add thread locking mechanisms to this class

        #region Field Declarations

        private StorageDevice _device;

        private CMFTypeCollection _types;
        private PropertyTypeCollection _propertyTypes;
        private PropertyValueTypeCollection _propertyValueTypes;

        private RSCMFSchemaV1 _storageSchema_rscmfv1;

        private CMFSystemState _state;
        private CMFNotice _stateNotice;
        private object _stateLocker = new object();

        private CMFSystemStorageState _storageState;
        private object _storageStateLocker = new object();

        private HashSet<StorageDevice> _devicesConnected;
        private object _devicesConnectedLocker = new object();

        #endregion // Field Declarations



        #region Event Declarations

        public event SystemSchemaEventHandler SchemaInitializing;

        public event SystemSchemaEventHandler SchemaInitialized;


        public event SystemStateChangedEventHandler StateChanged;

        public event SystemNoticeEventHandler Notice;


        //TODO: Implement this event
        public event SystemConnectionEventHandler Connected;

        //TODO: Implement this event
        public event SystemConnectionEventHandler Disconnected;



        #endregion Event Declarations



        #region Constructors

        public CMFSystem(StorageDevice device)
        {
            // STEP 1: FLAG State as "Offline"
                this.State = CMFSystemState.Offline;

            // STEP 2: Check and store reference to specified storage device
                if (device == null)
                    throw new ArgumentNullException("device");

                // TODO: Implement OnConnected event for StorageDevice
                this._devicesConnected = new HashSet<StorageDevice>();
                this._device = device;
                this._device.System = this;


            // STEP 3: Initialise "static" members
                // Property Value Types (String / Integer / Object etc)
                this._propertyValueTypes = new PropertyValueTypeCollection(this);
                this.DoValueTypesInitialize();

                // Property Types (Simple / Collection etc)
                this._propertyTypes = new PropertyTypeCollection(this);
                this.DoPropertyTypesInitialize();

                // TODO: Find a better scheme for initialising the CMFSystem, so that these virtual method calls can be considered truely safe.

            // STEP 4: Initialise in-memory representation of raw storage schema
                this.StorageSchema = new Storage.StorageSchemaInfoCollection(this);
                this.DoStorageSchemaMetaDataInitialize();      // Populate empty schema collection with schema

            // STEP 5: Built-in Property Types and Value Types registration
                // CMF (Persistent Object) Types
                this._types = new CMFTypeCollection(this);

            // STEP 6: Global Environment
                this.NewGlobalEnvironment();

            // STEP 7: Ensure that storage device is initialised. Initialise it automatically if necessary.
                this.RefreshState();
        }

        #endregion // Constructors


        protected void NewGlobalEnvironment()
        {
            this.Global = NewEnvironment(isGlobal: true, userId: User.SystemUserId);
        }


        #region Public Properties


        public string StateNoticeText
        {
            get
            {
                CMFNotice notice = this.StateNotice;
                return (notice != null) ? notice.Message : "";
            }
        }

        public CMFNotice StateNotice
        {
            get
            {
                lock (_stateLocker)
                {
                    return this._stateNotice;
                }
            }
            private set
            {
                // STEP 1: Modify Property
                lock (_stateLocker)
                {
                    // 1c) Change property
                    this._stateNotice = value;
                }
            }
        }


        public CMFSystemState State
        {
            get
            {
                lock (_stateLocker)
                {
                    return this._state;
                }
            }
            private set
            {
                // Thread-Local Working Vars
                    CMFSystemStateChangedEventArgs e;

                // STEP 1: Modify Property
                    lock (_stateLocker)
                    {
                        // 1a) ABORT if we cannot continue
                        if (this._state == value)
                            return;

                        // 1b) Prepare event args ahead of property change
                        e = new CMFSystemStateChangedEventArgs(this._state, value);

                        // 1c) Change property
                        this._state = value;
                    }

                // STEP 2: RAISE EVent
                    this.OnStateChanged(e);
            }
        }


        /// <summary>
        /// Gets the current stage of the Storage Device Schemata
        /// </summary>
        public CMFSystemStorageState StorageState
        {
            get
            {
                lock (_storageStateLocker)
                {
                    return this._storageState;
                }
                
            }
            private set
            {
                lock (_storageStateLocker)
                {
                    this._storageState = value;
                }
            }
        }


        /// <summary>
        /// Returns TRUE if the system is available for normal use (and is not busy, and 
        /// the schema is compatible).
        /// </summary>
        public bool IsAvailable
        {
            get
            {
                // RETURN: TRUE if the system is online and not busy or unavailable
                return (this.State & (CMFSystemState.Online | CMFSystemState.Busy | CMFSystemState.Unavailable)) == CMFSystemState.Online;
            }
        }

        /// <summary>
        /// Returns TRUE if the schema is completely empty and must be created for the first time
        /// </summary>
        public bool IsSchemaUninitialized { get { return this.StorageState.HasFlag(CMFSystemStorageState.SchemaUninitialized); } }

        /// <summary>
        /// Returns TRUE if the schema MUST be upgraded in order to work with this system
        /// </summary>
        public bool IsSchemaUpdateRequired
        {
            get { return this.StorageState.HasFlag(CMFSystemStorageState.SchemaUpgradeRequired); }
        }

        /// <summary>
        /// Returns TRUE if the schema may be updated to match this system. This includes optional 
        /// upgrades. Required upgrades are flagged by the IsSchemaUpdateRequired property.
        /// </summary>
        public bool IsSchemaUpdateAvailable
        {
            get { return this.StorageState.HasFlag(CMFSystemStorageState.SchemaUpgradeAvailable); }
        }

        /// <summary>
        /// Returns TRUE if the schema cannot be made compatible with this system
        /// </summary>
        public bool IsSchemaIncompatible
        {
            get { return this.StorageState.HasFlag(CMFSystemStorageState.SchemaIncompatible); }
        }



        protected bool FlagOnline(bool value)
        {
            this.DoSetStateFlag(CMFSystemState.Offline, !value);
            return this.DoSetStateFlag(CMFSystemState.Online, value);
        }

        protected bool FlagBusy(bool value)
        {
            return this.DoSetStateFlag(CMFSystemState.Busy, value);
        }

        protected bool FlagUnavailable(bool value)
        {
            return this.DoSetStateFlag(CMFSystemState.Unavailable, value);
        }



        private bool DoSetStateFlag(CMFSystemState flag, bool value)
        {
            lock (_stateLocker)
            {
                CMFSystemState state = this.State;
                bool existingValue = state.HasFlag(flag);
                if (value == existingValue)
                    return false;

                this.State = (value)
                    ? state | flag
                    : state & (~flag);
            }

            // RETURN: TRUE to indicate flag has changed
            return true;
        }










        /// <summary>
        /// Gets a reference to the Global environment, containing the "master" cache of 
        /// Classes, Properties, Entity Schemata and Entities
        /// </summary>
        public CMFEnvironment Global
        {
            get; 
            protected set;
        }

        /// <summary>
        /// Gets the meta data that defines the raw storage schema used by 
        /// this system
        /// </summary>
        public StorageSchemaInfoCollection StorageSchema
        {
            get;
            protected set;
        }

        /// <summary>
        /// Direct reference to CMF core schema, version 1. Suitable for referencing table 
        /// and field metadata while maintaining type safety and early-binding performance
        /// </summary>
        public RSCMFSchemaV1 StorageSchema_RSCMFV1
        {
            get
            {
                if (_storageSchema_rscmfv1 == null)
                    _storageSchema_rscmfv1 = new Storage.RSCMFSchemaV1(true);

                return _storageSchema_rscmfv1;
            }
        }


        /// <summary>
        /// Global collection of registered CMF types, each providing a factory method for 
        /// instantiating new objects of their class.
        /// </summary>
        public CMFTypeCollection Types
        {
            get { return _types; }
        }

        /// <summary>
        /// Global collection of registered CMF Property Types
        /// </summary>
        public PropertyTypeCollection PropertyTypes
        {
            get { return _propertyTypes; }
        }

        /// <summary>
        /// Global collection of registered CMF Data Types
        /// </summary>
        public PropertyValueTypeCollection PropertyValueTypes
        {
            get { return _propertyValueTypes; }
        }


        #endregion // Public Properties



        #region Public Methods

        /// <summary>
        /// Instantiates the appropriate type of binding for the specified property
        /// </summary>
        /// <param name="entities"> </param>
        /// <param name="property"></param>
        /// <returns></returns>
        public PropertyValueEditorEntityBinding NewPropertyValueEditorEntityBinding(EntitySelection entities, Property property)
        {
            // TODO: Implement registration mechanism for additional property types
            PropertyValueEditorEntityBinding result = null;

            if (property.Type is CollectionPropertyType)
                result = new CollectionPropertyValueEditorEntityBinding();

            if (property.Type is SimplePropertyType)
                result = new SimplePropertyValueEditorEntityBinding();

            if (result != null)
            {
                result.Property = property;
                result.Entities = entities;
            }

            return result;
        }


        /// <summary>
        /// Returns a new environment of the correct type for this system
        /// </summary>
        /// <returns></returns>
        public CMFEnvironment NewEnvironment(bool isGlobal = false, Guid userId = new Guid(), string id = null)
        {
            CMFUserSession session = new CMFUserSession(this, userId);
            return this.DoNewEnvironment(session, isGlobal, id);
        }

        /// <summary>
        /// Returns a new environment of the correct type for this system
        /// </summary>
        /// <returns></returns>
        public CMFEnvironment NewEnvironment(CMFUserSession session, bool isGlobal = false, string id = null)
        {
            return this.DoNewEnvironment(session, isGlobal, id);
        }


        //public Result TryNewEnvironment(Guid domainEid, string userIdentifier, string password, out CMFEnvironment environment)
        //{
        //    Result result = null;            

        //    // STEP 1: Attempt to get specified user
        //        var userName = new EntityName(this, domainEid, User.UserIdentifierToName(userIdentifier));
        //        Entity userEntity;
        //        bool userNameInvalid = !this.Global.Entities.TryGetItem(userName, out userEntity);
        //        User user = userEntity as User;
        //        userNameInvalid |= (user == null);

        //        if (userNameInvalid)
        //        {
        //            result = new Result(OperationResult.Failure, MessageType.ValidationError, "Log in Error", "The user name was not recognised", "ERR.LOGIN.USERNAME_INVALID");
        //        }

        //    // STEP 2: Check password
        //        // 2a) Handle built-in users
        //        if (result == null)
        //        {
        //            if (user.Id == User.SystemUserId)
        //            {
        //                result = new Result(OperationResult.Failure, MessageType.ValidationError, "Cannot log in as System", "You cannot log in with the special System user account", "ERR.LOGIN.NO_SYSTEM_LOGIN");
        //            }                    
        //            else if (user.Id == User.AnonymousUserId)
        //            {
        //                // User can log in as anonymous if they really want to
        //                result = new Result(OperationResult.Success);
        //            }
        //        }

        //        // 2b) Handle normal user logins
        //        if (result == null)
        //        {
        //            result = user.CheckPassword(password)
        //                         ? new Result(OperationResult.Success)
        //                         : new Result(OperationResult.Failure, MessageType.ValidationError, "Log in Error", "The password was incorrect", "ERR_LOGIN.PASSWORD_INVALID");
        //        }

        //    // STEP 3: Get environment if result is success
        //        if (result == null)
        //        {
        //            throw new Exception("Internal Error: TryNewEnvironment failed to generate a result");
        //        }

        //        environment = (result.IsSuccess()) 
        //            ? this.DoNewEnvironment(isGlobal: false, userId:user.Id) 
        //            : null;

        //    // RETURN: Success/Failure result
        //    return result;
        //}


        /// <summary>
        /// Returns a CMF Type instance, specified as the equivalent CLR type. For example, for class 
        /// objects, the CMF type is defined by an instance of CmfClass.CmfType. Called as 
        /// system.CMFTypeOf&lt;CMFClass.CMFType&gt; this method will return that instance.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public T CMFTypeOf<T>()
            where T : CMFType
        {
            var item = this.Types[typeof(T)];

            var result = item as T;
            if (result == null)
                throw new ArgumentException(
                    String.Format(
                        "Cmf Type in library ({0}) is not type-compatible with requested Cmf Type ({1}).",
                        item.GetType().Name,
                        typeof(T).Name
                    )
                );

            return result;
        }

        #endregion // Public Methods



        #region Private Methods

        protected void RefreshState()
        {
            // STEP 1: Determine whether schema is compatible
                //bool schemaIsCompatible = IsStorageDeviceInitialized(this.AlwaysUpgradeSchemata);
                CMFSystemStorageState storageState = this.StorageSchema.GetStorageState();
                this.StorageState = storageState;

            // STEP 2: UPDATE System State, depending on storage
                if (storageState.HasFlag(CMFSystemStorageState.SchemaCompatible))
                {
                    this.StateNotice = new CMFNotice(CMFNotice.SystemAvailableMessageId, null);
                    this.FlagUnavailable(false);
                }
                else
                {
                    this.StateNotice = new CMFNotice(CMFNotice.SystemUnavailableIncompatibleSchemaMessageId, null);
                    this.FlagUnavailable(true);
                }
                
        }


        /// <summary>
        /// Initialises the current storage device, creating each schema defined in 
        /// the storage schema metadata
        /// </summary>
        /// <param name="upgradeAll"> If set to TRUE then all schema with available 
        /// upgrades will be upgraded (even optional upgrades). If set to FALSE 
        /// only mandatory upgrades will be performed
        /// </param>
        public void InitializeStorage(bool upgradeAll)
        {
            // STEP 1: Determine which schema require initialisation / ABORT if nothing to do
                List<StorageSchemaStatusInfo> schemataToInitialize = this.StorageSchema.GetSchemataRequiringUpgrade(upgradeAll);
                if (schemataToInitialize == null || schemataToInitialize.Count == 0)
                {
                    return;
                }

            // STEP 2: FLAG that system is unavailable
                // TODO: Add interlocked (thread safe, atomic) operation to flag busy state with notice - and add StateNoticeChanged event
                this.StateNotice = new CMFNotice(CMFNotice.SystemBusyInitializingSchemaMessageId, null);
                bool unsetBusy = this.FlagBusy(true);

            // STEP 3: Iterate over schemata to be initialised
                int schemaInitCount = 0;
                foreach (StorageSchemaStatusInfo schemaStatusInfo in schemataToInitialize)
                {
                    this.DoInitializeStorageSchema(schemaStatusInfo, ref schemaInitCount);
                }

            // STEP 4: FLAG that system is available again
                if (unsetBusy)
                {
                    this.FlagBusy(false);
                }

            // STEP 5: FLAG that schema is initialised 
                this.RefreshState();

            if (schemaInitCount > 0)
            {
                // TODO: Raise "SchemataInitialized" event (i.e. completed upgrading for all schemas)
            }
                
        }


        private void DoInitializeStorageSchema(StorageSchemaStatusInfo targetSchemaStatusInfo, ref int schemaInitCount)
        {
            // STEP 1: Get target schema information
                StorageSchemaInfo targetSchema = this.StorageSchema[targetSchemaStatusInfo.RequiredVersion];

            // STEP 2: Get full list of schema versions that must be initialised to reach 
            //         the target schema version (from the current version)
                List<StorageSchemaInfo> schemaUpgradePath = this.StorageSchema.GetUpgradePath(targetSchemaStatusInfo.ExistingVersion, targetSchema);

            // STEP 3: Iterate over all intermediate versions to reach the target version
                int upgradeIterations = 0;
                foreach (StorageSchemaInfo schema in schemaUpgradePath)
                {
                    using (CMFEnvironment environment = this.NewEnvironment(isGlobal: false, userId: User.SystemUserId))
                    {
                        // 3a) Configure Environment
                            environment.ChangePropagationMode = EnvironmentChangePropagationMode.None;
                            environment.BatchEditBegin();

                        // 3b) Begin transaction
                            StorageTransactionInfo transaction = null;
                            this.Global.StorageDevice.TransactionStart("MAIN", out transaction);

                        // 3c) If we have performed at least one update to the current schema, which has 
                        //     modified the schemaStatusInfo then use updated schema status info
                            StorageSchemaStatusInfo schemaUpgradeInfo = (upgradeIterations == 0)
                                ? targetSchemaStatusInfo
                                : schema.GetStatus(environment, forceRefresh: true);

                        // 3d) Initialise Schema
                            // Turn off auto registration when setting up base classes (too many circular references)
                            environment.AutoRegisterIsEnabled = false;

                            schema.Initialize(environment, schemaUpgradeInfo);

                            // Re-emable auto registration
                            environment.AutoRegisterIsEnabled = true;

                        // 3d) Commit Transaction (if one was started)
                            this.Global.StorageDevice.TransactionCommit(transaction);

                        // 3e) HACK: Register core classes in global environment
                            // TODO: BAD DESIGN: Replace this call with a notification of schema upgrade, so that Class Library can listen and call RegisterCoreClasses on itself
                            this.Global.Classes.RegisterCoreClasses();

                        // 3f) FLAG end of batch changes
                            environment.BatchEditFinish();

                        // 3g) RAISE: Initialized event
                            this.OnSchemaInitialized(new CMFSystemSchemaEventArgs(schema));

                        upgradeIterations++;
                    }
                }

            // STEP 4: FLAG that schema was initialised
                if (upgradeIterations > 0)
                {
                    schemaInitCount++;
                }                
        }


        #endregion // Private Methods


        #region Event Handlers / Invocators

        protected virtual void OnStateChanged(CMFSystemStateChangedEventArgs e)
        {
            SystemStateChangedEventHandler handler = StateChanged;
            if (handler != null) handler(this, e);
        }

        protected virtual void OnSchemaInitialized(CMFSystemSchemaEventArgs e)
        {
            SystemSchemaEventHandler handler = SchemaInitialized;
            if (handler != null) handler(this, e);
        }
        protected virtual void OnConnected(EventArgs e)
        {
            lock (_stateLocker)
            {
                this.DoSetStateFlag(CMFSystemState.Online, true);
                this.DoSetStateFlag(CMFSystemState.Offline, false);
            }

            SystemConnectionEventHandler handler = Connected;
            if (handler != null) handler(this, e);
        }
        protected virtual void OnDisconnected(EventArgs e)
        {
            lock (_stateLocker)
            {
                this.DoSetStateFlag(CMFSystemState.Online, false);
                this.DoSetStateFlag(CMFSystemState.Offline, true);
            }

            SystemConnectionEventHandler handler = this.Disconnected;
            if (handler != null) handler(this, e);
        }

        protected virtual void OnNotice(CMFSystemNoticeEventArgs e)
        {
            var handler = this.Notice;
            if (handler != null)
            {
                handler(this, e);
            }
        }

        internal void RaiseNotice(int messageId, object data)
        {
            try
            {
                CMFSystemNoticeEventArgs e = new CMFSystemNoticeEventArgs(messageId, data);
                this.OnNotice(e);
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Exception when generating notice {0}", ex);
            }
        }

        #endregion // Event Handlers / Invocators


        #region Implementation Details

        /// <summary>
        /// Returns the root domain Id for this system. May be overridden for specific implementations
        /// </summary>
        public virtual Guid RootDomainId
        {
            get { return Domain.RootDomainId; }
        }

        /// <summary>
        /// Factory method to return a new environment of the correct type for this System.
        /// </summary>
        /// <param name="session"> </param>
        /// <param name="isGlobal"></param>
        /// <returns></returns>
        protected abstract CMFEnvironment DoNewEnvironment(CMFUserSession session, bool isGlobal, string id);

        /// <summary>
        /// Initialise storage schema metadata. This method is called on construction and is responsible 
        /// for registering any current and previously-known schema objects. Schemata marked Active will 
        /// be created in new storage devices (databases).
        /// </summary>
        protected virtual void DoStorageSchemaMetaDataInitialize()
        {
            // STEP 1: RSCMF Schema Version 1.0
            StorageSchema.Add(this.StorageSchema_RSCMFV1);

            // STEP 2: RSCMF Location Schema (Street Addresses)
            StorageSchema.Add(new RSCMFLocationSchemaV1(true));

            // STEP 3: RSCMF Contact Schema (Personal contact details)
            StorageSchema.Add(new RSCMFContactSchemaV1(true));
        }


        /// <summary>
        /// Initialise property value types. This method is called on construction.
        /// </summary>
        protected virtual void DoValueTypesInitialize()
        {
            this.PropertyValueTypes.Add(ValueTypes.String);
            this.PropertyValueTypes.Add(ValueTypes.Integer);
            this.PropertyValueTypes.Add(ValueTypes.Enum);
            this.PropertyValueTypes.Add(ValueTypes.Boolean);
            this.PropertyValueTypes.Add(ValueTypes.Float);

            this.PropertyValueTypes.Add(ValueTypes.EntityLink);
            this.PropertyValueTypes.Add(ValueTypes.EntityDependentLink);
            this.PropertyValueTypes.Add(ValueTypes.EntityChild);
            this.PropertyValueTypes.Add(ValueTypes.EntityBackpointer);

            this.PropertyValueTypes.Add(ValueTypes.NumericRange);
        }

        /// <summary>
        /// Initialise property types. This method is called on construction
        /// </summary>
        protected virtual void DoPropertyTypesInitialize()
        {
            this.PropertyTypes.Add(SimplePropertyType.Instance);
            this.PropertyTypes.Add(AssociativeCollectionPropertyType.Instance);
            this.PropertyTypes.Add(AssociativeChildEntityPropertyType.Instance);
            this.PropertyTypes.Add(OrderedCollectionPropertyType.Instance);
            this.PropertyTypes.Add(OrderedChildEntityPropertyType.Instance);
        }

        #endregion // Implementation Details



        /// <summary>
        /// <para>Returns a storage device instance to work with the specified environment. This is 
        /// called by the Environment.StorageDevice getter to lazy-initialise the Storage 
        /// Device in use.</para>
        /// <para>Depending on the Storage Device implementation and its configuration, this method 
        /// may return a reference to a global storage device instance, or instantiate a new 
        /// per-environment storage device instance.</para>
        /// <para>This method should ONLY be called by the Environment.StorageDevice getter, otherwise 
        /// an excessive number of new storage device instances may be created.</para>
        /// </summary>
        /// <param name="environment"></param>
        /// <returns></returns>
        internal StorageDevice GetStorageDevice(CMFEnvironment environment)
        {
            if (this._device == null)
                throw new InvalidOperationException("CMF System not correctly initialised. Require a valid StorageDevice");

            StorageDevice result = this._device.DoGetInstance(environment);
            if (result.System == null)
            {
                result.System = this;
            }

            return result;
        }


        internal void OnConnectionOpened(StorageDevice storageDevice)
        {
            int devicesConnectedCount = 0;
            lock (_devicesConnectedLocker)
            {
                this._devicesConnected.Add(storageDevice);
                devicesConnectedCount = this._devicesConnected.Count;
            }

            // RAISE: Connected event
            if (devicesConnectedCount == 1)
            {
                this.OnConnected(EventArgs.Empty);
            }
        }

        internal void OnConnectionClosed(StorageDevice storageDevice)
        {
            int devicesConnectedCount = 0;
            lock (_devicesConnectedLocker)
            {
                this._devicesConnected.Remove(storageDevice);
                devicesConnectedCount = this._devicesConnected.Count;
            }

            // RAISE Disconnected event on last connection closed
            if (devicesConnectedCount == 0)
            {
                this.OnDisconnected(EventArgs.Empty);
            }
        }

        #region DISCARDS

        ///// <summary>
        ///// Returns TRUE if the specified schema version is initialised (exists and the 
        ///// existing version is at least compatible with the specified version, if not 
        ///// the exact version specified).
        ///// </summary>
        ///// <param name="schemaId"></param>
        ///// <returns></returns>
        //public bool IsStorageSchemaInitialized(StorageSchemaIdentifier schemaId)
        //{
        //    StorageSchemaInfo schema;
        //    if (!this.StorageSchema.TryGetSchema(RSCMFSchemaV1.Identifier, out schema))
        //        return false;

        //    StorageSchemaStatusInfo status = schema.GetStatus(this.Global);
        //    return status.Exists && status.ExistingVersionIsCompatible;
        //}


        ///// <summary>
        ///// Checks to ensure that the selected storage device (usually a database) is 
        ///// initialised with system tables, compatible with the currently known schema
        ///// </summary>
        //public bool IsStorageDeviceInitialized(bool requireExactSchemaVersions) 
        //{
        //    List<StorageSchemaStatusInfo> schemaRequiringUpgrades = this.StorageSchema.GetSchemataRequiringUpgrade(requireExactSchemaVersions);
        //    return schemaRequiringUpgrades == null || schemaRequiringUpgrades.Count == 0;
        //}

        #endregion // DISCARDS


    }
}