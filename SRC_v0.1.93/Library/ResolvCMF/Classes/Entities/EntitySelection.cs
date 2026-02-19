using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using Resolv.CMF.Schema;

namespace Resolv.CMF.Entities
{
    /// <summary>
    /// Specifies the type of "entity selection" used by the property sheet. If multiple 
    /// entities are selected then common property values will be displayed wherever 
    /// possible.
    /// </summary>
    public enum EntitySelectionType : int
    {
        NONE = 0,
        SingleSelection = 1,
        MultipleSelection = 2
    }


    /// <summary>
    /// Holds a list of entities that are considered a "selection" for property 
    /// editing controls.
    /// </summary>
    public sealed class EntitySelection : IList<Entity>, INotifyCollectionChanged, INotifyPropertyChanged, IEquatable<EntitySelection>, IDisposable
    {
        #region Events

        private object _entityPropertyChangedLocker = new object();
        private EntityPropertyChangedEventHandler _entityPropertyChanged;

        private object _entityPropertyValuePolicyChangedLocker = new object();
        private EntityPropertyValuePolicyChangedEventHandler _entityPropertyValuePolicyChanged;

        public event EntityPropertyChangedEventHandler EntityPropertyChanged
        {
            add
            {
                lock (_entityPropertyChangedLocker)
                {
                    this._entityPropertyChanged += value;
                }
                this.SyncEntityListeners();
            }
            remove
            {
                lock (_entityPropertyChangedLocker)
                {
                    this._entityPropertyChanged += value;
                }
            }
        }

        public event EntityPropertyValuePolicyChangedEventHandler EntityPropertyValuePolicyChanged
        {
            add
            {
                lock (_entityPropertyValuePolicyChangedLocker)
                {
                    this._entityPropertyValuePolicyChanged += value;
                }
                this.SyncEntityListeners();
            }
            remove
            {
                lock (_entityPropertyValuePolicyChangedLocker)
                {
                    this._entityPropertyValuePolicyChanged += value;
                }
            }
        }



        public event NotifyCollectionChangedEventHandler CollectionChanged;

        public event PropertyChangedEventHandler PropertyChanged;

        #endregion // Events


        #region Field Declarations

        private Dictionary<string, Class> _selectionClassesByName;
        private IList<Class> _selectionClassesList;
        private ObservableCollection<Entity> _selectionEntities;
        private Entity _selectionEntity;

        private CMFEnvironment _environment;

        #endregion // Field Declarations


        #region Debugging Id (Instance ID)

        private int _debugId;

        #if DEBUG
        private static int _debugIdLast;
        private static readonly object _debugIdLocker = new object();
        #endif

        private static int GetNewDebugId()
        {
            int result = 0;

            #if DEBUG
            lock (_debugIdLocker)
            {
                _debugIdLast++;
                result = _debugIdLast;
            }
            #endif

            return result;
        }

        #endregion // Debugging Id (Instance ID)



        #region Constructors

        private EntitySelection(bool autoRemoveDeletedEntities, bool useBatchEvents)
        {
            this._debugId = GetNewDebugId();

            this.AutoRemoveDeletedEntities = autoRemoveDeletedEntities;
            this.UseBatchEvents = useBatchEvents;
        }



        public EntitySelection(Domain domain, bool autoRemoveDeletedEntities = true, bool useBatchEvents = true)
            : this(autoRemoveDeletedEntities, useBatchEvents)
        {
            this.Domain = domain;
            this.DomainDefault = domain;
        }

        public EntitySelection(Entity entity, bool autoRemoveDeletedEntities = true, bool useBatchEvents = true)
            : this(autoRemoveDeletedEntities, useBatchEvents)
        {
            if (entity == null)
                throw new ArgumentNullException("entity");

            this.Add(entity);

            this.Domain = entity.Domain;
            this.DomainDefault = entity.Domain;
        }

        public EntitySelection(IEnumerable<Entity> entities, bool autoRemoveDeletedEntities = true, bool useBatchEvents = true)
            : this(autoRemoveDeletedEntities, useBatchEvents)
        {
            if (entities == null)
                throw new ArgumentNullException("entities");

            if (!entities.Any())
            {
                throw new ArgumentException("entities", "EntitySelection must be passed at least one entity, or a domain reference");
            }

            this.SelectionEntities = new ObservableCollection<Entity>(entities);            // This will set Domain property
            this.DomainDefault = this.Domain;
        }

        public EntitySelection(List<Entity> entities, bool autoRemoveDeletedEntities = true, bool useBatchEvents = true)
            : this(autoRemoveDeletedEntities, useBatchEvents)
        {
            if (entities == null)
                throw new ArgumentNullException("entities");

            if (entities.Count == 0)
                throw new ArgumentException("entities", "EntitySelection must be passed at least one entity, or a domain reference");

            this.SelectionEntities = new ObservableCollection<Entity>(entities);            // This will set Domain property
            this.DomainDefault = this.Domain;
        }



        #endregion // Constructors

        /// <summary>
        /// Set to TRUE to fire events only on completion of batch (via the CMF environment). This is 
        /// useful when the EntitySelection is being used as a connector to some sort of UI control, 
        /// since events will not fire (and the UI won't update) until all cascading updates/events 
        /// have fired.
        /// </summary>
        public bool UseBatchEvents { get; private set; }

        public int DebugId { get { return this._debugId; } }
        public string DebugLabel { get; set; }

        private Domain GetEntitiesCommonDomain()
        {
            Domain result = null;
            foreach (var entity in this)
            {
                if (result == null)
                {
                    result = entity.Domain;
                    continue;
                }
                    
                if (entity.Domain == result)
                    continue;

                if (entity.Domain.IsChildOf(result))
                    continue;

                result = Domain.GetCommonDomain(entity.Domain, result);
            }

            return result ?? this.DomainDefault;
        }


        private void RefreshEnvironment()
        {
            // STEP 1: Get environment from selection if possible
                CMFEnvironment environment = null;
                foreach (var entity in this)
                {
                    // Skip null environments
                    if (entity == null || entity.Environment == null) 
                        continue;

                    // THROW an exception if we find more than one environment
                    if (environment != null && entity.Environment != environment)
                        throw new ArgumentException("Cannot load entities from different environments into a single selection!", "entities");

                    // Take environment from this item
                    environment = entity.Environment;
                }

            // STEP 2: Get environment from domain if possible (fallback)
                if (environment == null)
                {
                    environment = (this._domain != null) ? this._domain.Environment : null;
                }

            // STEP 4: Apply new Environment
                if (environment != null)
                    this.Environment = environment;
        }

        /// <summary>
        /// Set this to true in order to automatically remove entities from 
        /// the selection when they are deleted (or queued for deletion)
        /// </summary>
        public bool AutoRemoveDeletedEntities { get; set; }



        /// <summary>
        /// Gets or sets a reference to the environment this selection will 
        /// work in
        /// </summary>
        public CMFEnvironment Environment 
        {
            get
            {
                if (_environment == null)
                    RefreshEnvironment();
                
                return _environment;
            }
            private set 
            {
                if (_environment == value)
                    return;

                // STEP 1: Unregister event handlers for items
                    foreach (Entity entity in this)
                    {
                        DetachEntityListeners(entity);
                    }

                // STEP 2: Replace environment reference
                    _environment = value;

                // STEP 3: Register event handlers for items
                    foreach (Entity entity in this)
                        {
                            AttachEntityListeners(entity);
                        }

                // STEP 4: RAISE PropertyChange event
                    this.OnPropertyChanged("Environment");

                // STEP 5: Ensure that our domain reference is from the correct environment
                    if (_environment != null && this._domain != null)
                    {
                        Domain domain;
                        if (this._domain.Environment != _environment && _environment.TryGetLocalObjectInstance(this._domain, out domain))
                        {
                            this.Domain = domain;
                        }
                    }
            }
        }


        public Domain Domain
        {
            get
            {
                //if (_domain == null)
                //    RefreshDomain();

                return _domain ?? this.DomainDefault;
            }
            set
            {
                if (value == null)
                    throw new ArgumentNullException("value", "EntitySelection may not have an empty domain reference");

                if (_domain == value)
                    return;

                // STEP 1: Replace reference
                    _domain = value;

                // STEP 2: If Environment is not set, set it now
                    this.RefreshEnvironment();

                this.OnPropertyChanged("Domain");
            }
        }
        private Domain _domain;


        private Domain DomainDefault { get; set; }


        public EntitySelectionType SelectionType
        {
            get
            {
                switch (this.Count)
                {
                    case 0:
                        return EntitySelectionType.NONE;
                    case 1:
                        return EntitySelectionType.SingleSelection;
                    default:
                        return EntitySelectionType.MultipleSelection;
                }
            }
        }

        public IList<Class> SelectionClasses
        {
            get
            {
                if (this._selectionClassesList != null)
                    return this._selectionClassesList;

                if (this._selectionClassesByName != null)
                {
                    this._selectionClassesList = new List<Class>(this._selectionClassesByName.Values);
                }
                else
                {
                    if (this.SelectionEntities != null)
                    {
                        this._selectionClassesList = new List<Class>(this.SelectionClassesByName.Values);
                    }
                    else
                    {
                        this._selectionClassesList = (this.SelectionEntity != null) 
                            ? new Class[] { this[0].Class } 
                            : new Class[0];
                    }                  
                }

                return this._selectionClassesList;
            }
        }

        public bool SelectionClassesContains(Class entityClass)
        {
            return SelectionClassesByName.ContainsKey(entityClass.Name);
        }

        private Dictionary<string, Class> SelectionClassesByName
        {
            get { return _selectionClassesByName ?? (_selectionClassesByName = Entity.GetUniqueClassesInCollection(this)); }
        }


        /// <summary>
        /// Returns a property value shared by all entities in the selection. If the entities 
        /// in the selection do not *all* have the same value for the specified property, then 
        /// an "indeterminate" value will be returned.
        /// </summary>
        /// <param name="property"></param>
        /// <returns></returns>
        public PropertyValue GetPropertyValue(Property property)
        {
            // STEP 1: RETURN Indeterminate property value for empty selection
                if (this.SelectionType == EntitySelectionType.NONE)
                    return new IndeterminatePropertyValue(this, property, "(No Entities Selected)");

            // STEP 2: RETURN property value of first item for single selections
                if (this.SelectionType == EntitySelectionType.SingleSelection)
                    return this[0].GetPropertyValue(property);

            // STEP 3: Iterate over all entities in the selection, checking the value of the 
            //         specified property. Stop if any values are found which are not equal 
            //         to other properties.
                PropertyValue propertyValue = null;
                bool isMultiple = false;
                foreach (Entity entity in this)
                {
                    PropertyValue entityValue = entity.GetPropertyValue(property).ShallowCopy(this);

                    if (propertyValue == null)
                    {
                        propertyValue = entityValue;
                    }
                    else if (!propertyValue.Equals(entityValue))
                    {
                        // We have at least one different value
                        isMultiple = true;
                        break;
                    }
                }

            // RETURN: Either an "indeterminate" value, or a single value that is 
            //         shared by all entities in the selection
            if (isMultiple)
                return new IndeterminatePropertyValue(this, property, "(Multiple Values)");
            else
                return propertyValue;
        }




        /// <summary>
        /// Returns a property value policy for the specified property, by checking each 
        /// entity in the selection.
        /// </summary>
        /// <param name="property"></param>
        /// <returns></returns>
        public PropertyValuePolicy GetPropertyValuePolicy(Property property)
        {
            List<PropertyValuePolicy> propertyValuePolicies = new List<PropertyValuePolicy>();
            PropertyValuePolicy previousNonNullPolicy = null;
            bool performIntersect = false;

            int idx = -1;
            foreach (Entity entity in this)
            {
                idx++;
                propertyValuePolicies.Add(entity.GetPropertyValuePolicy(property));

                // FLAG: That a merge is required if we find two unequal items
                if ((previousNonNullPolicy != null) && (propertyValuePolicies[idx] != null))
                {
                    performIntersect =
                        performIntersect
                        || (!propertyValuePolicies[idx].Equals(previousNonNullPolicy));
                }

                // Record current policy as the last "non-null" policy (if appropriate).
                if (propertyValuePolicies[idx] != null)
                    previousNonNullPolicy = propertyValuePolicies[idx];

            }

            // RETURN: Either an intersection of all property value policies returned, or 
            //         the common value policy
            if (performIntersect)
            {
                PropertyValuePolicy policyResult = null;
                foreach (PropertyValuePolicy policy in propertyValuePolicies)
                {
                    if (policyResult == null)
                        policyResult = policy;
                    else if (policy != null)
                        policyResult = policy.Intersect(policyResult);
                }

                return policyResult; // May be null
            }
            else
            {
                // Return the last (non-null) value policy
                return previousNonNullPolicy;   // May actually be null if there were *no* non-null policies
            }
        }


        /// <summary>
        /// Returns TRUE if all items are synchronised (i.e. have no unsaved changes)
        /// </summary>
        public bool ItemsAreSynchronized
        {
            get 
            { 
                foreach (var item in this)
                {
                    if (!item.IsSynchronized)
                        return false;
                }

                return true;
            }
        }


        /// <summary>
        /// Saves every item in the selection
        /// </summary>
        /// <param name="args"></param>
        /// <returns></returns>
        public OperationResult SaveItems(CMFObjectSaveArgs args = null)
        {
            OperationResult result = OperationResult.Success;

            // TODO: Wrap the entire operation in a transaction and abort / rollback if one item fails!

            foreach (var item in this)
            {
                result = (args != null)
                             ? result.CombineLinked(item.Save(args))
                             : result.CombineLinked(item.Save());
            }

            return result;
        }



        private void OnPropertyChanged(string propertyName)
        {
            this.OnPropertyChanged(new PropertyChangedEventArgs(propertyName));
        }
        private void OnPropertyChanged(PropertyChangedEventArgs e)
        {
            var handler = this.PropertyChanged;
            if (handler != null)
            {
                handler(this, e);
            }
        }



        private void OnCollectionChanged(NotifyCollectionChangedEventArgs e)
        {
            // STEP 1: Invalidate any cached properties that rely on the selection 
            //         contents (e.g. list of unique classes)
                this.InvalidateCachedProperties();

            // STEP 2: Attach / Detach entity Property Change listeners
                switch (e.Action)
                {
                    case NotifyCollectionChangedAction.Add:
                    case NotifyCollectionChangedAction.Remove:
                    case NotifyCollectionChangedAction.Replace:
                        // Unsubscribe from removed items
                        if (e.OldItems != null)
                        {
                            foreach (object item in e.OldItems)
                            {
                                DetachEntityListeners(item as Entity);  // Silently returns if entity is null
                            }
                        }

                        // Subscribe to added items
                        if (e.NewItems != null)
                        {
                            foreach (object item in e.NewItems)
                            {
                                AttachEntityListeners(item as Entity);  // Silently returns if entity is null
                            }
                        }

                        break;
                }

            // STEP 3: RAISE CollectionChanged event
                var handler = this.CollectionChanged;
                if (handler != null)
                {
                    handler(this, e);
                }

            // TODO: Ensure that New entities belong to the same environment as the collection

            // STEP 4: RAISE Change event for properties
                switch (e.Action)
                {
                    case NotifyCollectionChangedAction.Reset:
                        // Count may have changed
                        this.OnPropertyChanged("Count");
                        break;

                    case NotifyCollectionChangedAction.Add:
                        // Count has changed
                        this.OnPropertyChanged("Count");

                        if (this.Count <= 2)
                        {
                            // We have changed from count 0 to 1, or 1 to 2 (empty to single selection, or single to multiple selection)
                            this.OnPropertyChanged("SelectionType");
                        }
                        break;

                    case NotifyCollectionChangedAction.Remove:
                        // Count has changed
                        this.OnPropertyChanged("Count");

                        if (this.Count <= 1)
                        {
                            // We have changed from count 0 to 1, or 1 to 2 (empty to single selection, or single to multiple selection)
                            this.OnPropertyChanged("SelectionType");
                        }
                        break;
                }

            // STEP 5: Ensure domain reference is maintained
                this.Domain = this.GetEntitiesCommonDomain();
        }


        /// <summary>
        /// Gets the number of event subscribers that are listening to entity 
        /// events from this Entity Selection
        /// </summary>
        private int EntityEventSubscriberCount
        {
            get
            {
                return this.OnEntityPropertyChangedInvocationCount +
                       this.OnEntityPropertyValuePolicyChangedInvocationCount;
            }
        }


        /// <summary>
        /// Handle changes in member entity properties (bubble event)
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnEntityPropertyChanged(Entity sender, EntityPropertyChangedArgs e)
        {
            // Raise an EntityPropertyChanged event when entities in the collection change
            var handler = this._entityPropertyChanged;
            if (handler != null)
                handler(sender, e);
        }

        private int OnEntityPropertyChangedInvocationCount
        {
            get
            {
                var handler = this._entityPropertyChanged;
                if (handler == null)
                    return 0;

                return handler.GetInvocationList().Length;
            }
        }

        /// <summary>
        /// Raise an OnEntityPropertyValuePolicyChanged event when any 
        /// entities in the collection change their value policies
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnEntityPropertyValuePolicyChanged(object sender, EntityPropertyValuePolicyChangedArgs e)
        {
            var handler = this._entityPropertyValuePolicyChanged;
            if (handler != null)
                handler(sender, e);
        }

        private int OnEntityPropertyValuePolicyChangedInvocationCount
        {
            get
            {
                var handler = this._entityPropertyValuePolicyChanged;
                if (handler == null)
                    return 0;

                return handler.GetInvocationList().Length;
            }
        }


        private void OnEntityDeleted(CMFObject sender, EventArgs e)
        {
            if (!this.AutoRemoveDeletedEntities)
                return;

            var senderEntity = sender as Entity;
            if (senderEntity == null)
                return;

            this.Remove(senderEntity);
        }

        //private int OnEntityDeletedInvocationCount
        //{
        //    get
        //    {
        //        var handler = this._entityDeleted;
        //        if (handler == null)
        //            return 0;

        //        return handler.GetInvocationList().Length;
        //    }
        //}



        private void InvalidateCachedProperties() 
        {
            _selectionClassesByName = null;
            _selectionClassesList = null;
        }


        private void SyncEntityListeners()
        {
            foreach (var entity in this)
            {
                AttachEntityListeners(entity);
            }
        }


        private void AttachEntityListeners(Entity entity)
        {
            // STEP 1: ABORT if we cannot continue
                if (entity == null)
                    return;

            // STEP 2: Attach event listeners
                // 2a) EntityPropertyChanged event
                    if (this.OnEntityPropertyChangedInvocationCount > 0)
                    {
                        if (this.UseBatchEvents && this.Environment != null)
                        {
                            this.Environment.RemoveEntityPropertyChangeHandler(entity, this.OnEntityPropertyChanged);
                            this.Environment.AddEntityPropertyChangeHandler(entity, this.OnEntityPropertyChanged);
                        }
                        else
                        {
                            entity.EntityPropertyChanged -= this.OnEntityPropertyChanged;
                            entity.EntityPropertyChanged += this.OnEntityPropertyChanged;
                        }                        
                    }

                // 2b) EntityPropertyValuePolicyChanged event
                    if (this.OnEntityPropertyValuePolicyChangedInvocationCount > 0)
                    {
                        entity.EntityPropertyValuePolicyChanged -= this.OnEntityPropertyValuePolicyChanged;    
                        entity.EntityPropertyValuePolicyChanged += this.OnEntityPropertyValuePolicyChanged;    
                    }

                // 2c) Deleted event
                    if (this.AutoRemoveDeletedEntities)
                    {
                        entity.Deleted -= new CMFObjectEventHandler(OnEntityDeleted);
                        entity.Deleted += new CMFObjectEventHandler(OnEntityDeleted);                        
                    }
        }




        private void DetachEntityListeners(Entity entity)
        {
            // STEP 1: ABORT if we cannot continue
                if (entity == null)
                    return;

            // STEP 2: Detach event listeners
                // 2a) EntityPropertyChanged event
                    if (this._environment != null)  // This must use the field, as referencing the property getter will cause infinite recursion
                    {
                        this.Environment.RemoveEntityPropertyChangeHandler(entity, this.OnEntityPropertyChanged);
                    }

                    // Always unsubscribe to direct entity events
                    entity.EntityPropertyChanged -= this.OnEntityPropertyChanged;

                // 2b) EntityPropertyValuePolicyChanged event
                    entity.EntityPropertyValuePolicyChanged -= this.OnEntityPropertyValuePolicyChanged;

                // 2c) Deleted event
                    entity.Deleted -= this.OnEntityDeleted;
        }


        private Entity SelectionEntity
        {
            get { return this._selectionEntity; }
            set
            {
                //if (this._selectionEntity == value)
                //    return;

                //var selectionEntityPrev = this._selectionEntity;
                this._selectionEntity = value;

                //this.OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Replace, this._selectionEntity, selectionEntityPrev, 0));
            }
        }


        private ObservableCollection<Entity> SelectionEntities
        {
            get { return this._selectionEntities; }
            set
            {
                if (this._selectionEntities == value)
                    return;

                var selectionEntitiesPrev = this._selectionEntities;

                this._selectionEntities = value;

                if (selectionEntitiesPrev != null)
                {
                    foreach (var entity in selectionEntitiesPrev)
                    {
                        this.DetachEntityListeners(entity);
                    }

                    selectionEntitiesPrev.CollectionChanged -= this.OnSelectionEntitiesCollectionChanged;
                }

                if (this._selectionEntities != null)
                {
                    this._selectionEntities.CollectionChanged += this.OnSelectionEntitiesCollectionChanged;

                    foreach (var entity in this._selectionEntities)
                    {
                        this.AttachEntityListeners(entity);
                    }
                }

                Entity[] newItems = (this._selectionEntities != null) ? this._selectionEntities.ToArray() : new Entity[0];
                Entity[] oldItems = (selectionEntitiesPrev != null) ? selectionEntitiesPrev.ToArray() : new Entity[0];

                this.OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Replace, newItems, oldItems));
            }
        }


        //private Entity SelectionEntity
        //{
        //    get { return this._selectionEntity; }
        //    set
        //    {
        //        if (this._selectionEntity == value)
        //            return;

        //        this.DetachEntityListeners(this._selectionEntity);

        //        this._selectionEntity = value;

        //        this.AttachEntityListeners(this._selectionEntity);
        //    }
        //}


        //private ObservableCollection<Entity> SelectionEntities
        //{
        //    get { return this._selectionEntities; }
        //    set
        //    {
        //        if (this._selectionEntities == value)
        //            return;

        //        if (this._selectionEntities != null)
        //        {
        //            foreach (var entity in this._selectionEntities)
        //            {
        //                this.DetachEntityListeners(entity);
        //            }

        //            this._selectionEntities.CollectionChanged -= this.OnSelectionEntitiesCollectionChanged;
        //        }

        //        this._selectionEntities = value;

        //        if (this._selectionEntities != null)
        //        {
        //            this._selectionEntities.CollectionChanged += this.OnSelectionEntitiesCollectionChanged;

        //            foreach (var entity in this._selectionEntities)
        //            {
        //                this.AttachEntityListeners(entity);
        //            }
        //        }

        //        this.Domain = this.GetEntitiesCommonDomain();
        //    }
        //}

        void OnSelectionEntitiesCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            this.OnCollectionChanged(e);
        }




        #region Implementation of IEquatable<EntitySelection>

        /// <summary>
        /// Returns TRUE if this and the other EntitySelection both 
        /// contain the same items (irrespective of order)
        /// </summary>
        /// <param name="other"></param>
        /// <returns></returns>
        public bool Equals(EntitySelection other)
        {
            if (other == null)
                return false;

            if (this.Count != other.Count)
                return false;

            Dictionary<Guid, Entity> otherEntities = new Dictionary<Guid, Entity>(this.Count);
            foreach (Entity entity in other)
            {
                otherEntities.Add(entity.Id, entity);
            }

            foreach (Entity entity in this)
            {
                if (!otherEntities.ContainsKey(entity.Id))
                    return false;
            }

            // Collections are equal!
            return true;
        }

        /// <summary>
        /// Returns TRUE if this entity selection contains only the specified 
        /// entities in the exact order specified.
        /// </summary>
        /// <param name="entities"></param>
        /// <returns></returns>
        public bool SequenceEquals(IEnumerable<Entity> entities)
        {
            int idx = 0;
            foreach (var entity in entities)
            {
                if (idx >= this.Count)
                    return false;

                if (this[idx] != entity)
                    return false;

                idx++;
            }

            return idx == this.Count;
        }

        /// <summary>
        /// Returns TRUE if this entity selection contains only the specified 
        /// entities, regardless of order
        /// </summary>
        /// <param name="entities"></param>
        /// <returns></returns>
        public bool ContentEquals(IEnumerable<Entity> entities)
        {
            int idx = 0;
            foreach (var entity in entities)
            {
                if (idx >= this.Count)
                    return false;

                if (!this.Contains(entity))     // TODO: This is very inefficient
                    return false;

                idx++;
            }

            return idx == this.Count;
        }

        /// <summary>
        /// Returns TRUE if this entity selection contains only the specified entity
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public bool ContentEquals(Entity entity)
        {
            return (this.Count == 1) && (this[0] == entity);
        }

        #endregion

        public override bool Equals(object obj)
        {
            return this.Equals(obj as EntitySelection);
        }

        public override int GetHashCode()
        {
            /* 
                // OPTION 1 for hashing algorythm - see C# in a nutshell, chapter 6. Works with 2 or more fields
                int result = 23;    // 23 = prime number "seed"
                result = result*53 + _domainEID.GetHashCode();      // 31 = another prime number    
                result = result*53 + _name.GetHashCode();
                return result;
             */

            int result = 17;    // 23 = prime number "seed"

            Guid[] itemsIds = new Guid[this.Count];
            for (int idx = 0; idx < this.Count; idx++)
            {
                itemsIds[idx] = this[idx].Id;
            }
            Array.Sort(itemsIds);

            foreach (Guid id in itemsIds)
            {
                result = result * 7 + id.GetHashCode();    // 7 = another prime number
            }

            return result;
        }

        public void Dispose()
        {
            // Setting environment to null will unsubscribe from all events
            foreach (Entity entity in this)
            {
                DetachEntityListeners(entity);
            }

            this._environment = null;
            this.InvalidateCachedProperties();
        }

        public int IndexOf(Entity item)
        {
            if (this.SelectionEntities != null)
                return this.SelectionEntities.IndexOf(item);

            if (item == null)
                return -1;

            return (this.SelectionEntity == item) ? 0 : -1;
        }



        private void ValidateCollectionStateForModifyOperation(Entity item)
        {
            if (this.IsReadOnly)
                throw new InvalidOperationException("Cannot modify read-only entity selection");
        }

        private void InitializeNewCollection()
        {
            var entity = this.SelectionEntity;
            this._selectionEntity = null;

            this._selectionEntities = (entity != null)
                ? new ObservableCollection<Entity>() { entity }     // We will already be subscribed to events - collection has not changed
                : new ObservableCollection<Entity>();  
            
            // Listen for change events from collection
            this._selectionEntities.CollectionChanged += this.OnSelectionEntitiesCollectionChanged;
        }

        
        public void Add(Entity item)
        {
            // Validate Arguments and State
                ValidateCollectionStateForModifyOperation(item);

            // STEP 1: Determine existing count
                //int previousCount = this.Count;

            // STEP 2: Append item
                if (this.SelectionEntities != null)
                {
                    this.SelectionEntities.Add(item);       // Raises a CollectionChanged event
                }
                else if (this.Count == 1)
                {
                    this.InitializeNewCollection();
                    this.SelectionEntities.Add(item);       // Raises a CollectionChanged event
                }
                else
                {
                    // Count is zero
                    this.SelectionEntity = item;
                    this.OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Add, item, 0));
                }

            //// STEP 3: RAISE PropertyChanged Events
            //    // 3a) Count
            //        OnPropertyChanged("Count");

            //    // 3b) SelectionType
            //        if (previousCount <= 1)
            //        {
            //            // We have changed from none to single selection, or from single to multiple
            //            this.OnPropertyChanged("SelectionType");
            //        }

            //// STEP 4: Recalculate common domain
            //    this.Domain = this.GetEntitiesCommonDomain();
        }


        public void Insert(int index, Entity item)
        {
            // Validate Arguments and State
                ValidateCollectionStateForModifyOperation(item);

                if ((index >= this.Count) || (index < 0))
                    throw new ArgumentOutOfRangeException("index");

            // STEP 1: Determine existing count
                int previousCount = this.Count;

            // STEP 2: Append item
                if (this.SelectionEntities != null)
                {
                    // Multiple Selection collection already initialised
                    this.SelectionEntities.Insert(index, item);     // Raises a CollectionChanged event
                }
                else
                {
                    // Transition to Multiple Selection - initialise new collection and transfer item #0
                    this.InitializeNewCollection();
                    this.SelectionEntities.Insert(index, item);     // Raises a CollectionChanged event
                }

            //// STEP 3: RAISE PropertyChanged Events
            //    // 3a) Count
            //        OnPropertyChanged("Count");

            //    // 3b) SelectionType
            //        if (previousCount <= 1)
            //        {
            //            // We have changed from none to single selection, or from single to multiple
            //            this.OnPropertyChanged("SelectionType");
            //        }

            //// STEP 4: Recalculate common domain
            //    this.Domain = this.GetEntitiesCommonDomain();
        }


        public bool Remove(Entity item)
        {
            // Validate Arguments and State
                ValidateCollectionStateForModifyOperation(item);

                if (item == null)
                    return false;

            // STEP 1: Determine existing count
                int previousCount = this.Count;

            // STEP 2: Remove item
                if (this.SelectionEntities != null)
                {
                    this.SelectionEntities.Remove(item);        // Raises a CollectionChanged event
                }
                else if (this.SelectionEntity == item)
                {
                    this.SelectionEntity = null;
                    this.OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Remove, item, 0));
                }
                else
                {
                    // Item not found in collection
                    return false;
                }

            //// STEP 3: RAISE PropertyChanged Events
            //    // 3a) Count
            //        OnPropertyChanged("Count");

            //    // 3b) SelectionType
            //        if (previousCount <= 2)
            //        {
            //            // We have changed from single selection to none, or from multiple to single
            //            this.OnPropertyChanged("SelectionType");
            //        }

            //// STEP 4: Recalculate common domain
            //    this.Domain = this.GetEntitiesCommonDomain();

            // RETURN: SUCCESS
            return true;
        }

        public void RemoveAt(int index)
        {
            // Validate Arguments and State
                if ((index >= this.Count) || (index < 0))
                    throw new ArgumentOutOfRangeException("index");

                ValidateCollectionStateForModifyOperation(this[index]);

            // STEP 1: Determine existing count
                int previousCount = this.Count;

            // STEP 2: Remove item
                if (this.SelectionEntities != null)
                {
                    this.SelectionEntities.RemoveAt(index);     // Raises a CollectionChanged event
                }
                else
                {
                    var item = this.SelectionEntity;
                    this.SelectionEntity = null;
                    this.OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Remove, item, 0));
                }

            //// STEP 3: RAISE PropertyChanged Events
            //    // 3a) Count
            //        OnPropertyChanged("Count");

            //    // 3b) SelectionType
            //        if (previousCount <= 2)
            //        {
            //            // We have changed from single selection to none, or from multiple to single
            //            this.OnPropertyChanged("SelectionType");
            //        }

            //// STEP 4: Recalculate common domain
            //    this.Domain = this.GetEntitiesCommonDomain();
        }

        public Entity this[int index]
        {
            get
            {
                if (this.SelectionEntities != null)
                    return this.SelectionEntities[index];

                if (index >= this.SingleSelectionCount)
                    throw new ArgumentOutOfRangeException("index");

                return this.SelectionEntity;
            }
            set
            {
                ValidateCollectionStateForModifyOperation(this[index]);

                if (this.SelectionEntities != null)
                {
                    this.SelectionEntities[index] = value;
                    return;
                }

                if (this.SingleSelectionCount >= index)
                    throw new ArgumentOutOfRangeException("index");

                if (this.SelectionEntity == value)
                    return;

                var selectionEntityPrev = this.SelectionEntity;
                this.SelectionEntity = value;

                this.OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Replace, value, selectionEntityPrev, index));
            }
        }



        public void Clear()
        {
            ValidateCollectionStateForModifyOperation(null);

            var previousCount = this.Count;
            Entity[] prevContents;
            if (previousCount == 0)
            {
                prevContents = null;
            }
            if (this.SelectionEntities != null)
            {
                prevContents = this.SelectionEntities.ToArray();
            }
            else if (this.SelectionEntity != null)
            {
                prevContents = new Entity[] { this.SelectionEntity };
            }
            else
            {
                prevContents = new Entity[0];
            }

            // Clear collection and single entity
            this.SelectionEntity = null;
            this.SelectionEntities = null;

            if (previousCount != 0)
            {
                this.OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Replace, prevContents, new Entity[0]));
                OnPropertyChanged("Count");
                OnPropertyChanged("SelectionType");
            }
        }

        public bool Contains(Entity item)
        {
            // TODO: Improve performance here with a hashtable of entity IDs
            if (this.SelectionEntities != null)
                return this.SelectionEntities.Contains(item);

            return (this.SelectionEntity == item);
        }

        public void CopyTo(Entity[] array, int arrayIndex)
        {
            if (this.SelectionEntities != null)
            {
                this.SelectionEntities.CopyTo(array, arrayIndex);
                return;
            }

            if (array == null)
                throw new ArgumentNullException("array");

            if (this.SelectionEntity == null)
                return;

            if (array.Length <= arrayIndex)
                throw new ArgumentException("array", "array not large enough to hold item(s) from EntitySelection in CopyTo()");

            array[arrayIndex] = SelectionEntity;

        }

        public int Count
        {
            get 
            {
                if (this.SelectionEntities != null)
                    return this.SelectionEntities.Count;

                return this.SingleSelectionCount;
            }
        }
        private int SingleSelectionCount
        {
            get { return (this.SelectionEntity != null) ? 1 : 0; }
        }

        public bool IsReadOnly
        {
            get { return _isReadOnly; }
            set
            {
                if (value == _isReadOnly)
                    return;

                if (!value)
                    throw new ArgumentException("Cannot change a ReadOnly entity selection to read/write");

                _isReadOnly = value;
            }
        }
        private bool _isReadOnly;



        public IEnumerator<Entity> GetEnumerator()
        {
            if (this.SelectionEntities != null)
            {
                return this.SelectionEntities.GetEnumerator();
            }

            return this.EnumerateSingleSelection().GetEnumerator();
        }

        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return this.GetEnumerator();
        }



        /// <summary>
        /// Enumerates single and empty selections. Compiler will generate an Enumerator 
        /// class automatically for us.
        /// </summary>
        /// <returns></returns>
        private IEnumerable<Entity> EnumerateSingleSelection()
        {
            if (this.SelectionEntity != null)
            {
                yield return this.SelectionEntity;
            }
        }
    }
}
