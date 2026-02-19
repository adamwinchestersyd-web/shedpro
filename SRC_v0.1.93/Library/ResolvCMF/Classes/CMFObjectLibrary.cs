using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Runtime;
using System.Text;
using Resolv.CMF.Schema;

namespace Resolv.CMF
{
    public enum CMFObjectLibraryBehaviour : int
    {
        /// <summary>
        /// The library loads objects on demand
        /// </summary>
        CachingLibrary = 1,

        /// <summary>
        /// The library always contains all existing objects
        /// </summary>
        AuthorativeLibrary = 2
    }


    public interface ICMFObjectLibrary
    {
        CMFObject GetObject(CMFIdentifier identifier, CMFObjectInitArgs args = null);
        bool TryGetObject(CMFIdentifier identifier, out CMFObject item, CMFObjectInitArgs args = null);

        void RegisterObject(CMFObject item);
        void UnregisterObject(CMFObject item);

        /// <summary>
        /// Invalidate an item in the library. Depending on the type of library 
        /// this will either; remove the object from the cache, or refresh it.
        /// </summary>
        /// <param name="item"></param>
        void InvalidateObject(CMFObject item);

        OperationResult LoadItems(CMFObjectReadArgs args = null);

        /// <summary>
        /// Returns TRUE if this is a global library, shared between all threads (i.e. within the 
        /// Global environment)
        /// </summary>
        bool IsGlobal { get; }

        bool ObjectIsCached(CMFIdentifier id);
        bool TryGetObjectFromCache(CMFIdentifier id, out CMFObject item);

        /// <summary>
        /// Returns the type of library: a caching "load-on-demand" library - or an Authorative "load-everything" library.
        /// </summary>
        CMFObjectLibraryBehaviour LibraryBehaviour { get; } 
    }


    public interface ICMFObjectLibrary<T> : ICMFObjectLibrary
        where T : CMFObject
    {
        T GetItem(CMFIdentifier identifier, CMFObjectInitArgs args = null);
        bool TryGetItem(CMFIdentifier identifier, out T item, CMFObjectInitArgs args = null);

        T GetItem(CMFObjectInitArgs args);
        bool TryGetItem(CMFObjectInitArgs args, out T item);

        T this[CMFIdentifier identifier] { get; }

        void RegisterItem(T item);
        void UnregisterItem(T item);

        /// <summary>
        /// Returns an enumerable list of all items currently loaded into memory.
        /// </summary>
        IEnumerable<T> ItemsLoaded { get; }

        /// <summary>
        /// Returns an enumerable list of all items defined, loading them if necessary. Accessing this 
        /// member may trigger a substantial load operation if the collection is not already populated.
        /// </summary>
        IEnumerable<T> Items { get; }
    }


    /// <summary>
    /// Base class for libraries of CMF objects loaded transparently from the CMF system's 
    /// storage device. Provides an interface to fetch CMF objects by ID or Name
    /// </summary>
    /// <typeparam name="T">NamedCMFObject derived type to expose collection members as</typeparam>
    /// <typeparam name="TF">CMFType derived factory class, containing constructor for T and various CMF metadata for T</typeparam>
    /// <typeparam name="TId"> </typeparam>
    public abstract class CMFObjectLibrary<T, TF, TId> : ICMFObjectLibrary<T>, IDisposable
        where T : CMFObject
        where TF : CMFType
        where TId : CMFIdentifier
    {
        #region Field Declarations

        private Dictionary<TId, T> _itemsById;

        private CMFEnvironment _environment;
        private bool _isInitialized;

        #endregion // Field Declarations


        #region Constructors

        protected CMFObjectLibrary(CMFEnvironment environment) 
        {
            // STEP 1: Initialise collections
                _itemsById = new Dictionary<TId, T>();

            // STEP 2: Set Environment and CMF Type reference
                this.Environment = environment;
        }

        #endregion // Constructors


        #region Public Properties

        public abstract CMFObjectLibraryBehaviour LibraryBehaviour { get; } 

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

                // STEP 2: Store environment
                    _environment = value;

                // STEP 3: Set CMF Type reference
                    this.ItemsCMFType = cmfType as TF;
            }
        }

        /// <summary>
        /// Gets the CMFType associated with the items in this library
        /// </summary>
        public TF ItemsCMFType
        {
            get;
            private set;
        }

        #endregion // Public Properties


        #region Public Methods

        #region Implementation of ICMFObjectLibrary

        public bool ObjectIsCached(CMFIdentifier id)
        {
            var idNative = id as TId;
            return (idNative != null) && this.ItemIsCached(idNative);
        }

        public bool TryGetObjectFromCache(CMFIdentifier id, out CMFObject item)
        {
            TId idNative = id as TId;

            if (idNative == null)
            {
                item = null;
                return false;
            }

            T itemNative;
            item = this.TryGetItemFromCache(idNative, out itemNative) ? itemNative : null;

            return (item != null);
        }


        public CMFObject GetObject(CMFIdentifier identifier, CMFObjectInitArgs args = null)
        {
            return GetItem(identifier, args);
        }

        public bool TryGetObject(CMFIdentifier identifier, out CMFObject item, CMFObjectInitArgs args = null)
        {
            T itemNative;
            item = (TryGetItem(identifier, out itemNative, args)) ? itemNative : null;

            return (item != null);
        }

        public void RegisterObject(CMFObject item)
        {
            if (item == null)
                throw new ArgumentNullException("item");

            var itemNative = item as T;
            if (itemNative == null)
                throw new ArgumentException(String.Format("Item {0} is not of the correct type for registration in the library. This library expects objects of type \"{1}\"", item, typeof(T).Name ), "item");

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
        public void InvalidateObject(CMFObject item)
        {
            throw new NotImplementedException();
        }


        /// <summary>
        /// Returns TRUE if this is a global library, shared between all threads (i.e. within the 
        /// Global environment)
        /// </summary>
        public bool IsGlobal
        {
            get { return this.Environment.IsGlobal; }
        }

        #endregion // Implementation of ICMFObjectLibrary


        public bool ItemIsCached(TId id)
        {
            return _itemsById.ContainsKey(id);
        }

        public bool TryGetItemFromCache(TId id, out T item)
        {
            return _itemsById.TryGetValue(id, out item);
        }

        public bool TryGetItemFromCache(CMFObjectInitArgs args, out T item)
        {
            // STEP 1: Validate arguments
                if (args == null)
                    throw new ArgumentNullException("args");

            // STEP 2: Call appropriate overload of TryGetItemFromCache
                if (args.Identifier != null)
                {
                    return TryGetItemFromCache(args.Identifier as TId, out item);
                }

            // ERROR: Could not get a compatible identifier
            throw new ArgumentException("Invalid Object Initialisation Arguments. An Identifier was not specified", "args");
        }


        /// <summary>
        /// Returns a collection of Object instances matching the specfied 
        /// collection of identifiers.
        /// </summary>
        /// <param name="identifiers"></param>
        /// <returns></returns>
        public T[] GetItems(TId[] identifiers)
        {
            if (identifiers == null)
                return new T[0];

            T[] result = new T[identifiers.Length];
            for (int i = 0; i < identifiers.Length; i++)
            {
                result[i] = this[identifiers[i]];
            }

            return result;
        }


        #region Implementation of ICMFObjectLibrary<T,TId>

        public T GetItem(CMFIdentifier identifier, CMFObjectInitArgs args = null)
        {
            T result;
            if (TryGetItem(identifier, out result))
                return result;

            throw new IndexOutOfRangeException(
                String.Format("{0} id \"{1}\" could not be found", typeof(T).Name, identifier)
            );
        }

        public bool TryGetItem(CMFIdentifier identifier, out T item, CMFObjectInitArgs args = null)
        {
            // STEP 1: Insantiate default init arguments
                if (args == null)
                    args = this.DoNewItemInitArgs(ObjectInitState.Existing);

            // STEP 2: Populate args
                args.Identifier = identifier;

            // STEP 2: Delegate to args-based overload
                return this.TryGetItem(args, out item);
        }

        public T GetItem(CMFObjectInitArgs args)
        {
            // TODO: Investigate Refactoring. This is the same code as in NamedCMFObjectLibrary

            T result;
            if (TryGetItem(args, out result))
                return result;

            string id = args.Identifier != null ? args.Identifier.ToString() : "(UNKNOWN Identifier)";
            throw new IndexOutOfRangeException(
                String.Format("{0} with identifier \"{1}\" could not be found", typeof(T).Name, id)
            );
        }

        public bool TryGetItem(CMFObjectInitArgs args, out T item)
        {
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
                if (LoadAndRegisterItem(args, out item))
                    return true;

            // RETURN: Not found
            item = null;
            return false;
        }

        public T this[CMFIdentifier identifier]
        {
            get 
            {
                T result;
                if (TryGetItem(identifier, out result))
                    return result;

                throw new IndexOutOfRangeException(
                    String.Format("{0} id \"{1}\" could not be found", typeof(T).Name, identifier.ToString())
                );            
            }
        }

        public void RegisterItem(T item)
        {
            // STEP 1: Validate arguments + Get native Identifier
                var identifier = GetItemIdentifier(item, allowNull:false);

            // STEP 2: Check for existing item with the same Identifier (i.e. duplicate)
                T itemByIdExisting = null;
                bool itemIdTaken = _itemsById.TryGetValue(identifier, out itemByIdExisting);

                if (itemIdTaken && (item == itemByIdExisting))
                    return;     // Current instance is already registeted. No need to re-add

            // STEP 2: THROW error if another object with the same name, or id, is already defined in the collection
                if (itemIdTaken)
                {
                    // ERROR: Attempt to add a duplicate item.
                    // TODO: May need to look at how to test equality of CMF Objects here as this test is simply checking whether the instances are the same.
                    throw new InvalidOperationException(
                        String.Format(
                            "{0} instance with identifier \"{1}\" is already registered with the system. Cannot register the same item twice", 
                            item.GetType().Name, 
                            item.Identifier
                        )
                    );
                }

            // STEP 4: Add the specified item to the collection
                _itemsById.Add(identifier, item); ;
        }


        public void UnregisterItem(T item)
        {
            if (item == null)
                throw new ArgumentNullException("item");

            // STEP 1: Validate arguments + Get native Identifier
                var identifier = GetItemIdentifier(item, allowNull: false);

            // STEP 2: Check for existing item with the same Identifier
                _itemsById.Remove(identifier);
        }


        /// <summary>
        /// Loads all items in the library from storage (i.e. all objects of the type[s] 
        /// associated with the library that exist in the System).
        /// </summary>
        /// <param name="args"></param>
        /// <returns></returns>
        public OperationResult LoadItems(CMFObjectReadArgs args = null)
        {
            // STEP 1: Initialise args
                if (args == null)
                    args = CMFObjectReadArgs.All;

            // STEP 2: Call on implementation to load all items
                IEnumerable<T> items;
                OperationResult result = this.DoLoadItems(args, out items);

            // STEP 3: Append items to collection
                if (result.IsSuccess() && (items != null))
                {
                    foreach (var item in items)
                    {
                        TId itemIdentifier = GetItemIdentifier(item, allowNull:false);

                        // TEMP CODE: Test for existing item, and replace it if necessary
                        T itemNativeExisting;
                        if (_itemsById.TryGetValue(itemIdentifier, out itemNativeExisting))
                        {
                            RemoveItem(itemIdentifier);
                        }

                        RegisterItem(item);
                    }
                }

            // RETURN: Result of ReadAll operation
            return result;
        }

        public IEnumerable<T> ItemsLoaded
        {
            get { return _itemsById.Values; }
        }

        public IEnumerable<T> Items
        {
            get
            {
                // TODO: Implement "refresh" method to check modified dates etc. 
                // TODO: Implement more intelligent load behaviour to load unloaded items when itemsById is partially populated
                Debug.Print("WARNING: Call to CMFObjectLibrary.Items property. Reliable load behaviour is required!");

                // STEP 1: Ensure all items are loaded
                    if (_itemsById.Count == 0)
                        this.LoadItems();

                // RETURN: Contents of library
                return _itemsById.Values;
            }
        }

        #endregion

        #endregion // Public Methods


        #region Protected Methods

        [TargetedPatchingOptOut("Performance critical to inline across NGen image boundaries")]
        protected TId GetItemIdentifier(T item, bool allowNull = true)
        {
            // STEP 1: Handle null items
                if (item == null)
                {
                    if (allowNull)
                        return null;

                    throw new ArgumentNullException("item");
                }

            // STEP 2: Ensure that item identifier is not null ans is of the correct type
                TId result = item.Identifier as TId;
                if (result == null)
                {
                    throw new ArgumentException(
                        String.Format(
                            "Cannot register {0} \"{1}\" in the Library as it does not return an identifier of type {2}",
                            item.GetType().Name,
                            item.Identifier,
                            typeof(TId).Name
                            ),
                        "item"
                    );
                }

            // RETURN: Item identifier, cast to specified type
            return result;
        }

        [TargetedPatchingOptOut("Performance critical to inline across NGen image boundaries")]
        protected void AddItem(TId identifier, T item)
        {
            // STEP 1: Maintain "By ID" collection
                _itemsById.Add(identifier, item);

            // STEP 2: Call custom actions
                this.OnAdded(item);
        }


        protected void RemoveItem(TId identifier)
        {
            // STEP 1: Maintain "By ID" collection
                _itemsById.Remove(identifier);

            // STEP 2: Call custom actions
                this.OnRemoved(identifier);
        }


        protected virtual bool LoadAndRegisterItem(CMFObjectInitArgs args, out T item)
        {
            // STEP 1: Validate arguments
                if (args == null)
                    throw new ArgumentNullException("args");

            // STEP 2: Attempt to load the item
                item = DoNewItem();
                OperationResult loadResult = item.Initialize(args);

            // STEP 3: Check that load attempt was successful
                if (!loadResult.IsSuccess())
                {
                    item = null;
                    return false;
                }

            // STEP 4: If load attempt was a success then add item to in-memory collection
                RegisterItem(item);

            // RETURN: Success
            return true;
        }

        protected void Initialize()
        {
            // STEP 1: Check state
                if (this._isInitialized)
                    throw new InvalidOperationException("NamedCMFObjectLibrary already initialized");

            // STEP 2: Call virtual methods to do the work
                this.OnInitialize();

            // STEP 3: FLAG: Initialized
                this._isInitialized = true;
        }

        #endregion


        #region CMFObjectLibrary Implementation

        protected virtual void OnRemoved(TId identifier)
        {
            // Default: Do nothing
        }

        protected virtual void OnAdded(T item)
        {
            // Default: Do nothing
        }

        protected abstract OperationResult DoLoadItems(CMFObjectReadArgs args, out IEnumerable<T> items);
        //// STEP 1: Get instance of CMF Type Factory (with ReadAll method)
        //var factory = System.CMFTypeOf<TF>();

        //// STEP 2: Load all items
        //IEnumerable<CMFObject> items;
        //OperationResult result = factory.ReadAll(this.Environment, args, out items);


        /// <summary>
        /// Instantiates a new CMFObject of the appropriate type
        /// </summary>
        /// <returns></returns>
        protected virtual T DoNewItem()
        {
            var item = this.ItemsCMFType.NewObject(this.Environment) as T;
            if (item == null)
                throw new Exception("System configuration error. Could not instantiate new item of required type in CMFObjectLibrary");

            return item;
        }


        /// <summary>
        /// Derived classes may call any initialisation they wish here. This method is called before derived 
        /// constructors, so ideally those constructors should be empty and custom constructor logic placed 
        /// here.
        /// </summary>
        protected virtual void OnInitialize()
        {
            // STEP 1: Ensure that the environment's library reference (of whatever library the subclass implements) 
            //         points to *this* library. This reference needs to be in place before attempting to 
            //         load/register any items (classes).
                DoSetEnvironmentLibrary(this.Environment, this);
        }



        protected virtual CMFObjectInitArgs DoNewItemInitArgs(ObjectInitState state)
        {
            // TODO: Investigate Refactoring. This is the same code as in NamedCMFObjectLibrary

            var result = this.ItemsCMFType.NewObjectInitArgs(this.Environment, state);

            if (result == null)
                throw new Exception("Internal error. Returned CMFObjectInitArgs were null");

            return result;
        }


        /// <summary>
        /// Gets the current "singleton" reference of this type from the specified environment. Not currently 
        /// used, but could be used for gracefully tearing down an old library object before replacing with 
        /// the current instance.
        /// </summary>
        /// <param name="environment"></param>
        /// <returns></returns>
        protected abstract CMFObjectLibrary<T, TF, TId> DoGetEnvironmentLibrary(CMFEnvironment environment);


        /// <summary>
        /// Sets the current "singleton" reference (of this type) on the specified environment
        /// </summary>
        /// <param name="environment"></param>
        /// <param name="library"></param>
        protected abstract void DoSetEnvironmentLibrary(CMFEnvironment environment, CMFObjectLibrary<T, TF, TId> library);

        #endregion

        public virtual void Dispose()
        {
            this._environment = null;
            this.ItemsCMFType = null;

            this._itemsById = null;
            this._isInitialized = false;
        }
    }
}
