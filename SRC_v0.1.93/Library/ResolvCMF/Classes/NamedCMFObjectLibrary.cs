using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Runtime;
using Resolv.CMF;
using Resolv.CMF.AccessControl;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Storage;
using Resolv.CMF.Storage.Data;
using Resolv.Extensions.System;


namespace Resolv.CMF
{
    public interface INamedCMFObjectLibrary : ICMFObjectLibrary
    {
        NamedCMFObject GetObject(Guid id, NamedCMFObjectInitArgs args = null);
        NamedCMFObject GetObject(Guid domainEID, string name, NamedCMFObjectInitArgs args = null);
        bool TryGetObject(Guid domainEID, string name, out NamedCMFObject item, NamedCMFObjectInitArgs args = null);
        bool TryGetObject(Guid id, out NamedCMFObject item, NamedCMFObjectInitArgs args = null);
        bool TryGetObjectFromCache(Guid id, out NamedCMFObject item);
        bool TryGetObjectFromCache(Guid domainEID, string name, out NamedCMFObject item);
    }


    public interface INamedCMFObjectLibrary<T> : ICMFObjectLibrary<T>, INamedCMFObjectLibrary
        where T : NamedCMFObject
    {
        T GetItem(Guid domainEID, string name, NamedCMFObjectInitArgs args = null);
        bool TryGetItem(Guid domainEID, string name, out T item, NamedCMFObjectInitArgs args = null);

        T GetItem(Guid id, NamedCMFObjectInitArgs args = null);
        bool TryGetItem(Guid id, out T item, NamedCMFObjectInitArgs args = null);

        T GetItem(NamedCMFObjectInitArgs args);
        bool TryGetItem(NamedCMFObjectInitArgs args, out T item);

        T this[Guid id] { get; }

        //void RegisterItem(T item);

        //OperationResult LoadItems(CMFObjectReadArgs args = null);

        ///// <summary>
        ///// Returns an enumerable list of all items currently loaded into memory.
        ///// </summary>
        //IEnumerable<T> ItemsLoaded { get; }

        ///// <summary>
        ///// Returns an enumerable list of all items defined, loading them if necessary. Accessing this 
        ///// member may trigger a substantial load operation if the collection is not already populated.
        ///// </summary>
        //IEnumerable<T> Items { get; }


        /// <summary>
        /// Returns all items within the specified domain(s)
        /// </summary>
        /// <param name="targetDomain"></param>
        /// <param name="subDomainLevels">Search N levels down from specified target domain. By default no objects from child domains are included (0). To include objects from all child domains, specify -1</param>
        /// <param name="parentDomainLevels">Search N levels up from specified target domain. By default, all parent domains (-1) are included</param>
        /// <param name="args"></param>
        /// <param name="requiredPermissions">Optional - permissions that the current user must posess in order for an object to be included in the result. Defaults to requiring Traverse permission (if no value is provided). To ignore permissions, pass in an empty list of permission ID values.</param>
        /// <returns></returns>
        IList<T> GetItems(Domain targetDomain, int parentDomainLevels = -1, int subDomainLevels = 0, NamedCMFObjectInitArgs args = null, IList<PermissionIdValue> requiredPermissions = null);

    }



    /// <summary>
    /// Base class for libraries of CMF objects loaded transparently from the CMF system's 
    /// storage device. Provides an interface to fetch CMF objects by ID or Name
    /// </summary>
    /// <typeparam name="T">NamedCMFObject derived type to expose collection members as</typeparam>
    /// <typeparam name="TF">CMFType derived factory class, containing constructor for T and various CMF metadata for T</typeparam>
    public abstract class NamedCMFObjectLibrary<T, TF> : INamedCMFObjectLibrary<T>, IDisposable 
        where T : NamedCMFObject 
        where TF : NamedCMFObject.CMFType
    {
        // TODO: Refine ItemsByName storage mechanism to store items in "per domain" collections and resolve names using an upward search through nested domains

        #region Field Declarations

        private Dictionary<CMFName, T> _itemsByName;
        private Dictionary<Guid, T> _itemsById;

        private CMFEnvironment _environment;
        private bool _isInitialized;

        #endregion // Field Declarations


        #region Constructors

        protected NamedCMFObjectLibrary(CMFEnvironment environment) 
        {
            // STEP 1: Initialise collections
                _itemsById = new Dictionary<Guid, T>();
                _itemsByName = new Dictionary<CMFName, T>();

            // STEP 2: Set Environment and CMF Type reference
                this.Environment = environment;
        }

        #endregion // Constructors


        #region Public Properties

        /// <summary>
        /// Gets a reference to the CMF System this library belongs to
        /// </summary>
        public CMFSystem System
        {
            get { return this.Environment.System; }
        }

        /// <summary>
        /// Gets a refeence to the CMF Environment this library belongs to
        /// </summary>
        public CMFEnvironment Environment
        {
            get { return _environment; }
            private set 
            {
                // STEP 1: Validate arguments
                    if (value == null)
                        throw new ArgumentNullException("value");

                    if (value.System == null)
                        throw new ArgumentException("Supplied CMFEnvironment is not correctly initialised with a System reference", "value");

                    if (_environment != null)
                        throw new ReadOnlyException("Cannot change environment once set");

                // STEP 2: Get a reference to the instance of our CMFType from specified environment
                    // 2a) Get the CMFType instance (equivalent to the CLR Type TF) from the System
                    CMFType cmfType;
                    if (!value.System.Types.TryGetValue(typeof(TF), out cmfType))
                        throw new InvalidOperationException(String.Format("Could not fetch System instance of CMFType for CLR Type {0}", (typeof(T)).Name));

                    // 2b) Ensure that the CMFType referenced by the TF attribute is 
                    //     of the correct type
                    var cmfTypeNative = cmfType as NamedCMFObject.CMFType;
                    if (cmfTypeNative == null)
                        throw new InvalidOperationException("Could not initialise NamedCMFObjectLibrary for the specified Factory Type. The Factory is not derived from NamedCMFObject.CMFType");

                // STEP 2: Store environment
                    _environment = value;

                // STEP 3: Set CMF Type reference
                    this.ItemsCMFType = cmfTypeNative;
            }
        }

        /// <summary>
        /// Gets the CMFType associated with the items in this library
        /// </summary>
        public NamedCMFObject.CMFType ItemsCMFType
        {
            get; 
            private set; 
        }


        #endregion // Public Properties



        #region Public Methods


        public bool ItemIsCached(Guid id)
        {
            return _itemsById.ContainsKey(id);
        }

        public bool TryGetItemFromCache(Guid id, out T item)
        {
            return _itemsById.TryGetValue(id, out item);
        }

        public bool TryGetItemFromCache(Guid domainEID, string name, out T item)
        {
            // STEP 1: Construct a "key" to query with
                var cmfName = this.ItemsCMFType.NewCMFName(domainEID, name);

            // STEP 2: Delegate to other overload
            return TryGetItemFromCache(cmfName, out item);
        }
       

        public bool TryGetItemFromCache(CMFName name, out T item)
        {
            return _itemsByName.TryGetValue(name, out item);
        }


        public bool TryGetItemFromCache(NamedCMFObjectInitArgs args, out T item)
        {
            // STEP 1: Validate arguments
                if (args == null)
                    throw new ArgumentNullException("args");

            // STEP 2: Call appropriate overload of TryGetItemFromCache
                if (args.Id != null)
                {
                    return TryGetItemFromCache(args.Id.ObjectIdentifier, out item);
                }

                if (args.Name != null)
                {
                    return TryGetItemFromCache(args.Name, out item);
                }

            // ERROR: Could not get a compatible identifier
            throw new ArgumentException("Invalid Named Object Initialisation Arguments. Neither an ID or Name were specified", "args");
        }


        #endregion



        #region Implementation of INamedCMFObjectLibrary

        public NamedCMFObject GetObject(Guid id, NamedCMFObjectInitArgs args = null)
        {
            return this.GetItem(id, args);
        }

        public NamedCMFObject GetObject(Guid domainEID, string name, NamedCMFObjectInitArgs args = null)
        {
            return this.GetItem(domainEID, name, args);
        }

        public bool TryGetObject(Guid domainEID, string name, out NamedCMFObject item, NamedCMFObjectInitArgs args = null)
        {
            T itemNative;
            bool result = this.TryGetItem(domainEID, name, out itemNative, args);

            item = itemNative;
            return result;
        }

        public bool TryGetObject(Guid id, out NamedCMFObject item, NamedCMFObjectInitArgs args = null)
        {
            T itemNative;
            bool result = this.TryGetItem(id, out itemNative, args);

            item = itemNative;
            return result;
        }

        public bool TryGetObjectFromCache(Guid id, out NamedCMFObject item)
        {
            T itemNative;
            bool result = this.TryGetItemFromCache(id, out itemNative);

            item = itemNative;
            return result;
        }

        public bool TryGetObjectFromCache(Guid domainEID, string name, out NamedCMFObject item)
        {
            T itemNative;
            bool result = this.TryGetItemFromCache(domainEID, name, out itemNative);

            item = itemNative;
            return result;
        }

        #endregion



        #region ICMFObjectLibrary Interface Implementation

        public abstract CMFObjectLibraryBehaviour LibraryBehaviour { get; }

        public bool ObjectIsCached(CMFIdentifier id)
        {
            var idNative = id as NamedCMFObjectId;
            return (idNative != null) && this.ItemIsCached(idNative.ObjectIdentifier);
        }

        public bool TryGetObjectFromCache(CMFIdentifier id, out CMFObject item)
        {
            NamedCMFObjectId idNative;
            CMFName name;
            if (TryParseIdentifier(id, out idNative, out name))
            {
                T itemNative;
                if (idNative != null)
                    item = this.TryGetItemFromCache(idNative.ObjectIdentifier, out itemNative) ? itemNative : null;
                else
                    item = this.TryGetItemFromCache(name.DomainEID, name.Name, out itemNative) ? itemNative : null;
            }
            else
            {
                item = null;
            }

            return (item != null);
        }

        private bool TryParseIdentifier(CMFIdentifier identifier, out NamedCMFObjectId namedCMFObjectId, out CMFName name, bool raiseExceptions = false)
        {
            namedCMFObjectId = identifier as NamedCMFObjectId;
            name = identifier as CMFName;

            if (namedCMFObjectId == null && name == null)
            {
                if (raiseExceptions)
                    throw new ArgumentException("Identifier is not of the correct type. This library expects identifiers derived from NamedCMFObjectId or CMFName");

                return false;
            }

            return true;
        }

        private bool TryParseObjectInitArgs(CMFObjectInitArgs args, out NamedCMFObjectInitArgs argsNative, bool nullIsAllowed = true, bool raiseTypeExceptions = false)
        {
            if (args == null)
            {
                if (!nullIsAllowed)
                    throw new ArgumentNullException("args");

                argsNative = null;
                return false;
            }

            argsNative = args as NamedCMFObjectInitArgs;
            if (argsNative == null)
            {
                // THROW exception on wrong arg type
                if (raiseTypeExceptions)
                    throw new ArgumentException("CMFObjectInitArgs were not of the correct type. This library expects args derived from NamedCMFObjectInitArgs");

                return false;
            }

            return true;
        }


        public CMFObject GetObject(CMFIdentifier identifier, CMFObjectInitArgs args = null)
        {
            return GetItem(identifier, args);
        }

        public bool TryGetObject(CMFIdentifier identifier, out CMFObject item, CMFObjectInitArgs args = null)
        {
            T itemNative;
            bool result = TryGetItem(identifier, out itemNative, args);

            item = itemNative;
            return result;
        }

        public void RegisterObject(CMFObject item)
        {
            if (item == null)
                throw new ArgumentNullException("item");

            var itemNative = item as T;
            if (itemNative == null)
                throw new ArgumentException(String.Format("Item {0} is not of the correct type for registration in the library. This library expects objects of type \"{1}\"", item, typeof(T).Name), "item");

            RegisterItem(itemNative);
        }

        public void UnregisterObject(CMFObject item)
        {
            if (item == null)
                throw new ArgumentNullException("item");

            var itemNative = item as T;
            if (itemNative == null)
                throw new ArgumentException(String.Format("Item {0} is not of the correct type for registration in the library. This library expects objects of type \"{1}\"", item, typeof(T).Name), "item");

            UnregisterItem(itemNative);
        }

        /// <summary>
        /// Invalidate an item in the library. Depending on the type of library 
        /// this will either; remove the object from the cache, or refresh it.
        /// </summary>
        /// <param name="item"></param>
        public virtual void InvalidateObject(CMFObject item)
        {
            // STEP 1: Validate argument
                if (item == null)
                    throw new ArgumentNullException("item");

                var itemNative = item as T;
                if (itemNative == null)
                    throw new ArgumentException(String.Format("Invalid Item. This library only accepts items of type {0}", typeof(T).Name));

            // STEP 2: Refresh object to bring in changes
                T itemNativeCached;
                if (TryGetItemFromCache(itemNative.Id, out itemNativeCached))
                {
                    itemNativeCached.Refresh();
                }

            // STEP 3: If object is not already loaded, and this library is 
            //         intended to be an "Authorative" library (with all objects 
            //         loaded), then load the object and add it to the collection.
                if (this.LibraryBehaviour == CMFObjectLibraryBehaviour.AuthorativeLibrary)
                {
                    // Load the object
                    this.TryGetItem(itemNative.Id, out itemNativeCached);
                }
        }


        /// <summary>
        /// Returns TRUE if this is a global library, shared between all threads (i.e. within the 
        /// Global environment)
        /// </summary>
        public bool IsGlobal
        {
            get { return this.Environment.IsGlobal; }
        }

        #endregion // ICMFObjectLibrary Interface Implementation



        #region ICMFObjectLibrary<T> Interface Implementation

        public T GetItem(CMFIdentifier identifier, CMFObjectInitArgs args = null)
        {
            T result;
            if (TryGetItem(identifier, out result, args))
                return result;

            string id = args.Identifier != null ? args.Identifier.ToString() : "(UNKNOWN Identifier)";
            throw new IndexOutOfRangeException(
                String.Format("{0} with identifier \"{1}\" could not be found", typeof(T).Name, id)
            );
        }
        public bool TryGetItem(CMFIdentifier identifier, out T item, CMFObjectInitArgs args = null)
        {
            NamedCMFObjectId idNative;
            CMFName name;
            TryParseIdentifier(identifier, out idNative, out name, raiseExceptions: true);

            NamedCMFObjectInitArgs argsNative;
            TryParseObjectInitArgs(args, out argsNative, nullIsAllowed: true, raiseTypeExceptions: true);

            bool result = (idNative != null)
                              ? TryGetItem(idNative.ObjectIdentifier, out item, argsNative)
                              : TryGetItem(name.DomainEID, name.Name, out item, argsNative);

            return result;
        }

        public T GetItem(CMFObjectInitArgs args)
        {
            NamedCMFObjectInitArgs argsNative;
            TryParseObjectInitArgs(args, out argsNative, nullIsAllowed:false, raiseTypeExceptions:true);

            return GetItem(argsNative);
        }

        public bool TryGetItem(CMFObjectInitArgs args, out T item)
        {
            NamedCMFObjectInitArgs argsNative;
            TryParseObjectInitArgs(args, out argsNative, nullIsAllowed: false, raiseTypeExceptions: true);

            return TryGetItem(argsNative, out item);            
        }

        public T this[CMFIdentifier identifier] 
        { 
            get
            {
                NamedCMFObjectId idNative;
                CMFName name;
                TryParseIdentifier(identifier, out idNative, out name, raiseExceptions: true);

                return (idNative != null)
                    ? GetItem(idNative.ObjectIdentifier, args: null)
                    : GetItem(name.DomainEID, name.Name, args: null);
            } 
        }


        #endregion // ICMFObjectLibrary<T> Interface Implementation



        #region INamedCMFObjectLibrary<T> Interface Implementation


        public IEnumerable<T> ItemsLoaded 
        { 
            get { return _itemsById.Values; } 
        }

        public IEnumerable<T> Items
        {
            get
            {
                // STEP 1: Ensure all items are loaded
                    // TODO: Implement "refresh" method to check modified dates etc

                throw new NotImplementedException();
            }
        }




        public IList<T> GetItems(Domain targetDomain, int parentDomainLevels = -1, int subDomainLevels = 0, NamedCMFObjectInitArgs args = null, IList<PermissionIdValue> requiredPermissions = null)
        {
            // STEP 1: Build a query for DomainEID / Class ID
                var tblRevisions = this.System.StorageSchema_RSCMFV1.Table_EntitiesRevisions;

            // STEP 2: Get complete lists of classes and domains to query for
                var domains = targetDomain.GetParentDomains(parentDomainLevels, includeThisDomain: true, enforcePermissions: false);
                
                if (subDomainLevels != 0)
                {
                    var subDomains = targetDomain.GetSubDomains(subDomainLevels, includeThisDomain: false, enforcePermissions: false);
                    if (subDomains.Count > 0)
                    {
                        domains.AddRange(subDomains);
                    }
                }

            // STEP 3: Build query criteria
                var cmfType = this.ItemsCMFType;
                var fldDomainId = cmfType.StorageField_DomainEID;

                var criteria = new FieldValueCriteria();
                foreach (var domain in domains)
                {
                    criteria.Add(
                        new FieldValueCollection()
                            {
                                {
                                    fldDomainId,
                                    domain.Id
                                },
                            }
                    );
                }


            // STEP 4: Delegate to core overload of this method
            return GetItems(criteria, args, requiredPermissions);

        }






        internal List<T> GetItems(FieldValueCriteria criteria, NamedCMFObjectInitArgs args, IList<PermissionIdValue> requiredPermissions = null)
        {
            // TODO: This code based on Entity.LoadEntitySummary() and EntityLibrary.GetEntities(). Consider Refactoring
           
            var environment = this.Environment;
            var cmfType = this.ItemsCMFType;

            // Data Fields
            var fldId = cmfType.StorageField_ID;


            //var fldModifiedDate = cmfType.StorageField_ModifiedDate;
            //var fldModifiedUID = cmfType.StorageField_ModifiedUID;

            //var fldOwnerUID = cmfType.StorageField_OwnerId;

            // Instantiate default init args if none were supplied
                // TODO: Implement a property Clone of object init args, so that specified args can be cloned for every object instantiated (but each loaded with a unique id)
                ObjectDetailLevel requestedDetail = (args != null) ? args.Detail : ObjectDetailLevel.Summary;
                string[] requestedDetailProperties = (args != null) ? args.DetailSelection : null;

            // STEP 1: Prepare Read Args
                // Get default read arguments for core table(s)
                var readArgs = DoGetItemsSummaryReadArgs();

                // Append criteria specified by calling code
                    // TODO: Need a better method to "merge" criteria here
                    readArgs.Criteria.AddRange(criteria);

            // STEP 2: Execute query to get core information about entities
                var storageDevice = environment.StorageDevice;

                StorageTableData returnData;
                OperationResult readResult = storageDevice.Read(
                    this.Environment,
                    readArgs,
                    out returnData
                );

                if (!readResult.IsSuccess())
                    throw new Exception("Unexpected error in NamedCMFObject.GetItems(). Read Result was Failure!");

            // STEP 3: Load Entities into result
                List<T> result = new List<T>(returnData.Count);
                while (returnData.MoveNext()) {
                    Guid id = (Guid)returnData.GetValue(fldId);

                    // Initialise requiredPermissions argument, if necessary
                    if (requiredPermissions == null)
                    {
                        requiredPermissions = new PermissionIdValue[] { CMFPermissions.Traverse } ;
                    }

                    // Fetch cached object, or load from storage
                    T item;
                    if (!this.TryGetItemFromCache(id, out item))
                    {
                        item = this.NewItem();

                        DoPreInitialize(item, returnData);

                        RegisterItem(item);
                    }

                    // Perform full initialisation (to specified detail level) for single object
                    if (!item.IsInitialized)
                    {
                        args = NewItemInitArgs(ObjectInitState.Existing);
                        args.Detail = requestedDetail;
                        args.DetailSelection = requestedDetailProperties;
                        //args.DomainId = domainId;

                        item.Initialize(args);        // Load full detail
                    }

                    // Add the item to the result - if the current user has permission to see it
                    if (requiredPermissions.Count == 0 || this.Environment.CurrentUser.HasPermissions(item, requiredPermissions))
                    {
                        result.Add(item);    
                    }
                }

            // RETURN: Collection of items
            return result;
        }


        protected virtual void DoPreInitialize(T target, StorageTableData data)
        {
            var cmfType = this.ItemsCMFType;
            var fldId = cmfType.StorageField_ID;
            var fldDomainId = cmfType.StorageField_DomainEID;
            var fldName = cmfType.StorageField_Name;
            var fldAclId = cmfType.StorageField_AclId;

            // Get reference to Entity class factory
            Guid id = (Guid)data.GetValue(fldId);

            Guid domainId = (Guid)data.GetValue(fldDomainId);
            string name = data.GetValueAsString(fldName, null);

            Guid aclId = data.GetValue(fldAclId, Guid.Empty);

            target.Id = id;
            target.DomainId = domainId;
            target.Name = name;
            target.AclId = aclId;
        }

        /// <summary>
        /// Returns ReadArgs with table, field and basic criteria for reading item summary data
        /// </summary>
        /// <returns></returns>
        protected virtual ReadArgs DoGetItemsSummaryReadArgs()
        {
            var cmfType = this.ItemsCMFType;
            var readArgs = new ReadArgs();

            // STEP 1: Add required fields and tables from core entity tables
                var tblObjects = cmfType.StorageTable;

                // Objects Table
                readArgs.Tables.Add(tblObjects);
                readArgs.Fields.AddRange(tblObjects.Fields);

            // STEP 2: Relationships

            // Schema Tables
            // TODO: Implement this in a separate method to append

            // RETURN: 
            return readArgs;
        }



        #region GetItem Methods

        public T GetItem(NamedCMFObjectInitArgs args)
        {
            T result;
            if (TryGetItem(args, out result))
                return result;

            string id = args.Identifier != null ? args.Identifier.ToString() : "(UNKNOWN Identifier)";
            throw new IndexOutOfRangeException(
                String.Format("{0} with identifier \"{1}\" could not be found", typeof(T).Name, id)
            );
        }

        public bool TryGetItem(NamedCMFObjectInitArgs args, out T item)
        {
            // NOTE: This is the "work" function, which performs the actual cache fetch/load 
            //       and register operation.


            // STEP 1: Validate arguments
                if (args == null)
                    throw new ArgumentNullException("args");

            // STEP 2: Attempt to fetch cached item by name or ID
                if (TryGetItemFromCache(args, out item))
                {
                    // Ensure that all detail requested in the args is loaded
                    if (item.IsExisting && !item.IsVirtual && ((item.Detail & args.Detail) != args.Detail))
                    {
                        // TODO: Implement an EnsureLoaded method that will not refresh detail already loaded
                        item.Refresh(args.GetReadArgs(item));
                    }

                    return true;
                }
            
            // STEP 3: Attempt to fetch object from storage
                if (TryLoadAndRegisterItem(args, out item, raiseNotFoundExceptions:false))
                    return true;

            // RETURN: Not found
            item = null;
            return false;
        }


        public T GetItem(Guid domainEID, string name, NamedCMFObjectInitArgs args = null)
        {
            // STEP 1: Attempt to find the item in the specified domain
                T result;
                if (TryGetItem(domainEID, name, out result))
                    return result;

            // STEP 2: THROW not found exception
                throw new IndexOutOfRangeException(
                    String.Format("{0} name \"{1}\" could not be found", typeof(T).Name, name)
                );
        }

        public bool TryGetItem(Guid domainEID, string name, out T item, NamedCMFObjectInitArgs args = null)
        {
            // STEP 1: Insantiate default init arguments
                if (args == null)
                    args = this.NewItemInitArgs(ObjectInitState.Existing);

            // STEP 2: Create CMFName from separate domain/name values and apply to arguments
                args.Name = this.ItemsCMFType.NewCMFName(domainEID, name);

            // STEP 3: Delegate to args-based overload
                return this.TryGetItem(args, out item);
        }


        public T GetItem(Guid id, NamedCMFObjectInitArgs args = null)
        {
            T result;
            if (TryGetItem(id, out result, args))
                return result;

            throw new IndexOutOfRangeException(
                String.Format("{0} id \"{1}\" could not be found", typeof(T).Name, id.ToString())
            );
        }


        public bool TryGetItem(Guid id, out T item, NamedCMFObjectInitArgs args = null)
        {
            // STEP 1: Insantiate default init arguments
                if (args == null)
                    args = this.NewItemInitArgs(ObjectInitState.Existing);

            // STEP 2: Create CMFName from separate domain/name values and apply to arguments
                var identifier = NewItemIdentifier(id);

                args.Id = identifier;

            // STEP 3: Delegate to args-based overload
            return this.TryGetItem(args, out item);
        }






        #endregion // GetItem Methods

        public T this[Guid id]
        {
            get
            {
                return GetItem(id);
            }
        }


        public virtual void RegisterItem(T item)
        {
            // STEP 1: Check for existing item with the same Id (i.e. duplicate)
                T itemByIdExisting = null;
                bool itemIdTaken = _itemsById.TryGetValue(item.Id, out itemByIdExisting);
                bool itemIdRegistered = (itemIdTaken && (item == itemByIdExisting));

                if (itemIdRegistered && String.IsNullOrEmpty(item.Name))
                {
                    return;     // Current instance is already registered. No need to re-add                        
                }
                // Continue on to find out if name has been registered
                    

            // STEP 2: Check for existing item with the same Name (i.e. duplicate)
                bool itemNameTaken;
                bool itemNameRegistered;
                CMFName name = null;
                if (String.IsNullOrEmpty(item.Name))
                {
                    // D.Scott: Removed this test when adding call to RegisterItem in new CMFObject.DoPostInitialize method (as registration will happen before 
                    //if (!this.ItemsCMFType.NameIsOptional)
                    //    throw new ArgumentException("Item being added to the library is missing the required Name property", "item");
                    //else
                        itemNameTaken = false;
                        itemNameRegistered = true;
                } else
                {
                    T itemByNameExisting = null;
                    name = this.ItemsCMFType.NewCMFName(item.DomainId, item.Name);

                    itemNameTaken = (!name.IsIndeterminate) && _itemsByName.TryGetValue(name, out itemByNameExisting);
                    itemNameRegistered = (itemNameTaken && (item == itemByNameExisting));
                }

            // STEP 3: THROW error if another object with the same name, or id, is already defined in the collection
                if (itemIdTaken && !itemIdRegistered)
                {
                    // ERROR: Attempt to add a duplicate item.
                    // TODO: May need to look at how to test equality of CMF Objects here as this test is simply checking whether the instances are the same.
                    throw new InvalidOperationException(String.Format("{0} instance with id \"{1}\" is already registered with the system. Cannot register the same item twice", item.GetType().Name, item.Id));
                }                

                if (itemNameTaken && !itemNameRegistered)
                {
                    // ERROR: Attempt to add a duplicate item.
                    // TODO: May need to look at how to test equality of CMF Objects here as this test is simply checking whether the instances are the same.
                    throw new InvalidOperationException(String.Format("{0} instance with name \"{1}\" is already registered with the system. Cannot register the same item twice", item.GetType().Name, item.Name));
                }

            // STEP 4: Add the specified item to the collection if it has not already been added
                if (!(itemIdRegistered && itemNameRegistered))
                {
                    // 4a) Maintain "By ID" collection
                    _itemsById.Add(item.Id, item);

                    // 4b) Maintain "By Name" collection
                    if ((name != null) && (!name.IsIndeterminate))
                    {
                        _itemsByName.Add(name, item);
                    }
                }
        }


        public virtual void UnregisterItem(T item)
        {
            if (item == null)
                throw new ArgumentNullException("item");

            // STEP 1: Remove existing item with the same Id (i.e. duplicate)
                _itemsById.Remove(item.Id);

            // STEP 2: Remove existing item with the same Name (i.e. duplicate)
                if (item.CMFName != null && !item.CMFName.IsIndeterminate && !string.IsNullOrEmpty(item.CMFName.Name))
                {
                    _itemsByName.Remove(item.CMFName);
                }                
        }


        public virtual OperationResult LoadItems(CMFObjectReadArgs args = null)
        {
            // STEP 1: Initialise args
                if (args == null)
                    args = CMFObjectReadArgs.All;

            // STEP 1: Get instance of CMF Type Factory (with ReadAll method)
                var factory = System.CMFTypeOf<TF>();

            // STEP 2: Load all items
                IEnumerable<CMFObject> items;
                OperationResult result = factory.ReadAll(this.Environment, args, out items);
                
            // STEP 3: Append items to collection
                if (result.IsSuccess() && (items != null))
                {
                    foreach (CMFObject item in items)
                    {
                        var itemNative = item as T;
                        if (itemNative == null)
                            throw new InvalidOperationException("Object of an unexpected type encountered during call to LoadItems");
                        
                        // TEMP CODE: Test for existing item
                        T itemNativeExisting;
                        if (_itemsById.TryGetValue(itemNative.Id, out itemNativeExisting))
                        {
                            this.UnregisterItem(itemNativeExisting);
                        }

                        RegisterItem(itemNative);
                    }                    
                }

            // RETURN: Result of ReadAll operation
            return result;
        }

        #endregion // IObjectLibrary<T> Interface Implementation







        #region Protected Members

        protected void Initialize()
        {
            if (this._isInitialized)
                throw new InvalidOperationException("NamedCMFObjectLibrary already initialized");

            // Call virtual method to do the work
            this.OnInitialize();

            // FLAG: Initialized
            this._isInitialized = true;
        }

        /// <summary>
        /// Derived classes may call any initialisation they wish here. This method is called before derived 
        /// constructors, so ideally those constructors should be empty and custom constructor logic placed 
        /// here.
        /// </summary>
        protected virtual void OnInitialize()
        {
            // STEP 1: Ensure that the environment's Classes reference points to *this* library. This 
            //         reference needs to be in place before attempting to load/register any items 
            //         (classes).
                SetEnvironmentLibrary(this.Environment, this);
        }



        protected virtual CMFIdentifierSimple<Guid> NewItemIdentifier(Guid id)
        {
            var result = this.ItemsCMFType.NewCMFId(id) as CMFIdentifierSimple<Guid>;

            if (result == null)
                throw new Exception("Unexpected result from CMFType in library. Returned CMFIdentifier not compatible with Named CMF Objects (i.e. not derived from CMFIdentifierSimple<Guid>)");

            return result;
        }

        protected virtual NamedCMFObjectInitArgs NewItemInitArgs(ObjectInitState state)
        {
            var result = this.ItemsCMFType.NewObjectInitArgs(this.Environment, state) as NamedCMFObjectInitArgs;

            if (result == null)
                throw new Exception("Unexpected result from CMFType in library. Returned CMFObjectInitArgs not derived from NamedCMFObjectInitArgs");

            return result;
        }


        /// <summary>
        /// Instantiates a new NamedCMFObject of the appropriate type
        /// </summary>
        /// <returns></returns>
        protected T NewItem()
        {
            var item = this.ItemsCMFType.NewObject(this.Environment) as T;
            if (item == null)
                throw new Exception("System configuration error. Could not instantiate new item of required type in CMFObjectLibrary");

            return item;
        }



        protected virtual bool TryLoadAndRegisterItem(NamedCMFObjectInitArgs args, out T item, bool raiseNotFoundExceptions)
        {
            // STEP 1: Validate arguments
                if (args == null)
                    throw new ArgumentNullException("args");

            // STEP 2: Attempt to load the item
                item = NewItem();
                OperationResult loadResult = item.Initialize(args);

            // STEP 3: Check that load attempt was successful
                if (!loadResult.IsSuccess())
                {

                    // 3a) If we are loading the item by name and it wasn't found in the specified domain, 
                    //     then attempt to recurse UP the hierarchy of domains to the domain's parent 
                    //     and try again.
                    if (args.Identifier is CMFName)
                    {
                        var argsName = (CMFName) args.Identifier;
                        Domain domain = this.Environment.GetEntityAs<Domain>(argsName.DomainEID);
                        if (domain.IsChildDomain)
                        {
                            NamedCMFObjectInitArgs recursiveArgs = args.CopyAs<NamedCMFObjectInitArgs>(CopyDepth.InstanceAndPropertiesAndChildren);
                            recursiveArgs.Identifier = argsName.NewSiblingName(domain.DomainId, argsName.Name);

                            return TryGetItem(recursiveArgs, out item);
                        }
                    }

                    // 3b) THROW exception if requested
                    if (raiseNotFoundExceptions)
                        throw new ArgumentOutOfRangeException("args", String.Format("Object id:{0} could not be loaded", args.Identifier));

                    // 3c) RETURN: FALSE to indicate item not found
                    item = null;
                    return false;
                }

            // STEP 4: If load attempt was a success then add item to in-memory collection
                RegisterItem(item);

            // RETURN: Success
            return true;
        }


        /// <summary>
        /// Gets the current "singleton" reference of this type from the specified environment. Not currently 
        /// used, but could be used for gracefully tearing down an old library object before replacing with 
        /// the current instance.
        /// </summary>
        /// <param name="environment"></param>
        /// <returns></returns>
        protected abstract NamedCMFObjectLibrary<T, TF> GetEnvironmentLibrary(CMFEnvironment environment);


        /// <summary>
        /// Sets the current "singleton" reference (of this type) on the specified environment
        /// </summary>
        /// <param name="environment"></param>
        /// <param name="library"></param>
        protected abstract void SetEnvironmentLibrary(CMFEnvironment environment, NamedCMFObjectLibrary<T, TF> library);


        #endregion // Protected Members



        public virtual void Dispose()
        {
            this._environment = null;
            this.ItemsCMFType = null;

            this._itemsById = null;
            this._itemsByName = null;
            this._isInitialized = false;
        }
    }
}
