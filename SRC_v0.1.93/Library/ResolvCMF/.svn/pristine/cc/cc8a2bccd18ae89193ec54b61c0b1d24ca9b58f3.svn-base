using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Resolv.CMF.AccessControl;
using Resolv.CMF.Schema;
using Resolv.CMF.Storage;
using Resolv.CMF.Storage.Data;
using Resolv.Extensions.System;

namespace Resolv.CMF.Entities
{
    public sealed class EntityLibrary : NamedCMFObjectLibrary<Entity, Entity.EntityType>
    {
        internal EntityLibrary(CMFEnvironment environment)
            : base(environment)
        {
            // Ensure two-way linkage to environment + perform other custom initialisation
            this.Initialize();
        }



        public override CMFObjectLibraryBehaviour LibraryBehaviour
        {
            get { return CMFObjectLibraryBehaviour.CachingLibrary; }
        }


        public IList<Entity> GetEntitiesByName(Guid scopeDomainId, string entityNames, ObjectDetailLevel loadDetail = ObjectDetailLevel.Summary)
        {
            return GetEntities(scopeDomainId, entityNames.Split(','), loadDetail);
        }

        public IList<Entity> GetEntities(Guid scopeDomainId, IEnumerable<string> entityNames, ObjectDetailLevel loadDetail = ObjectDetailLevel.Summary)
        {
            // STEP 1: Attempt to work more efficiently by establishing count of input values (entity ids)
                var entityNamesList = entityNames as IList<string>;
                if (entityNamesList != null)
                {
                    Entity[] result = new Entity[entityNamesList.Count];
                    for (int i = 0; i < entityNamesList.Count; i++)
                    {
                        result[i] = this.Environment.GetEntity(scopeDomainId, entityNamesList[i], loadDetail);
                    }
                    return result;
                }
                else

            // STEP 2: Revert to enumerating input entity Ids
                {
                    List<Entity> result = new List<Entity>();
                    foreach (var entityName in entityNames)
                    {
                        result.Add(this.Environment.GetEntity(scopeDomainId, entityName, loadDetail));
                    }
                    return result;
                }
        }


        public IList<Entity> GetEntitiesById(string entityIds, ObjectDetailLevel loadDetail = ObjectDetailLevel.Summary)
        {
            string[] entityIdsText = entityIds.Split(',');
            Guid[] entityIdsArray = new Guid[entityIdsText.Length];

            for (int i = 0; i < entityIdsText.Count(); i++)
            {
                entityIdsArray[i] = Guid.Parse(entityIdsText[i]);
            }

            return GetEntities(entityIdsArray, loadDetail);
        }

        public IList<Entity> GetEntities(IEnumerable<Guid> entityIds, ObjectDetailLevel loadDetail = ObjectDetailLevel.Summary)
        {
            // STEP 1: Attempt to work more efficiently by establishing count of input values (entity ids)
                var entityIdsList = entityIds as IList<Guid>;
                if (entityIdsList != null)
                {
                    Entity[] result = new Entity[entityIdsList.Count];
                    for (int i = 0; i < entityIdsList.Count; i++)
                    {
                        result[i] = this.Environment.GetEntity(entityIdsList[i], loadDetail);
                    }
                    return result;
                }
                else

            // STEP 2: Revert to enumerating input entity Ids
                {
                    List<Entity> result = new List<Entity>();
                    foreach (var entityId in entityIds)
                    {
                        result.Add(this.Environment.GetEntity(entityId, loadDetail));
                    }
                    return result;                
                }
        }


        public IList<T> GetEntitiesAs<T>(Domain targetDomain, Class targetClass, int subDomainLevels = -1, int parentDomainLevels = -1, int subClassLevels = -1, IEntityFilterExpression filterExpression = null, EntityPropertySortArgumentCollection sortArguments = null, EntityInitArgs args = null) 
            where T : Entity
        {
            // STEP 1: Build a query for DomainEID / Class ID
                //var tblRevisions = this.System.StorageSchema_RSCMFV1.Table_EntitiesRevisions;
                
                var entityCmfType = this.System.CMFTypeOf<Entity.EntityType>();
                var fldDomainId = entityCmfType.StorageField_DomainEID;
                var fldClassId = entityCmfType.StorageField_Revisions_ClassID;
                var fldId = entityCmfType.StorageField_ID;

            // STEP 2: Get complete lists of classes and domains to query for
                // 2a) Classes (target class and all its subclasses)
                List<Class> classes = targetClass.GetSubclasses(subClassLevels, includeThisClass:true);

                // 2b) Domains (target domain, specified depth of sub-domains and specified number of parent domains)
                List<Domain> domains = targetDomain.GetSubDomains(subDomainLevels, includeThisDomain: true, enforcePermissions:false);

                if (parentDomainLevels != 0)
                {
                    List<Domain> parentDomains = targetDomain.GetParentDomains(parentDomainLevels, includeThisDomain: false, enforcePermissions: false);
                    domains.AddRange(parentDomains);
                }


            // STEP 3: Build query criteria
                var criteria = new FieldValueCriteria();

                // TODO: It may be that the limit of "OR" conditions is reached (since we're dealing with n*m conditions)
                foreach (var domain in domains)
                {
                    foreach (var cmfClass in classes)
                    {
                        criteria.Add(
                            new FieldValueCollection()
                            {
                                {
                                    fldDomainId,
                                    domain.Id
                                },
                                {
                                    fldClassId,
                                    cmfClass.Id
                                }
                            }
                        );
                    }                    
                }

                // Special case, if the filter specifies "domain" as one of the 
                // classes, include the actual target domain.
                if (classes.Contains(targetDomain.Class))
                {
                    criteria.Add(
                        new FieldValueCollection()
                        {
                            {
                                fldId,
                                targetDomain.Id
                            },
                        }
                    );
                }


            // STEP 4: Delegate to core overload of this method
                var result = GetEntitiesAs<T>(criteria, args);

            // STEP 5: Apply further filtering if requested
                // TODO: Apply filters at the database by constructing criteria from the specified property filters
                if (filterExpression != null && result != null && result.Count > 0)
                {
                    var resultSource = result;
                    result = new List<T>(resultSource.Count);

                    for (int idx = 0; idx < resultSource.Count; idx++)
                    {
                        var entity = resultSource[idx];
                        if (filterExpression.Matches(entity))
                        {
                            result.Add(entity);
                        }
                    }
                }

            // STEP 6: Sort results as requested
                if ((result != null) && (sortArguments != null && sortArguments.Count > 0))
                {
                    var comparer = new EntityPropertyValueComparer(sortArguments);
                    result.Sort(comparer);
                }

            // RETURN: Sorted, Filtered result
            return result;
        }




        /// <summary>
        /// Returns a collection of all entities of a specific class, within a specific domain
        /// </summary>
        /// <param name="targetDomain"></param>
        /// <param name="targetClass"></param>
        /// <param name="subDomainLevels"></param>
        /// <param name="parentDomainLevels">Include matching entities in parent domains up to N levels above the specified domain. -1 means all parent levels.</param>
        /// <param name="subClassLevels">Number of levels of sub-class to include. -1 = unlimited</param>
        /// <param name="args"></param>
        /// <returns></returns>
        public IList<Entity> GetEntities(Domain targetDomain, Class targetClass, int subDomainLevels = -1, int parentDomainLevels = -1, int subClassLevels = -1, IEntityFilterExpression filterExpression = null, EntityPropertySortArgumentCollection sortArguments = null, EntityInitArgs args = null)
        {
            // This method is used by EntityReferenceCombo
            return GetEntitiesAs<Entity>(targetDomain, targetClass, subDomainLevels, parentDomainLevels, subClassLevels, filterExpression, sortArguments, args);
        }


        /// <summary>
        /// Core method for loading "multiple entities", matching a set of query criteria
        /// </summary>
        /// <param name="criteria"></param>
        /// <param name="args"></param>
        /// <param name="requiredPermissions">Specifies the permissions that must be present in order for 
        /// an item to be included in the result. Specifying NULL will use the default required permissions 
        /// of "Traverse". In order to specify "no pemissions required", pass in a zero length array.</param>
        /// <returns></returns>
        internal List<T> GetEntitiesAs<T>(FieldValueCriteria criteria, EntityInitArgs args, IList<PermissionIdValue> requiredPermissions = null) 
            where T:Entity
        {
            // TODO: This is almost an exact duplicate of code in Entity.LoadEntitySummary(). Refactor this!

            var system = this.System;
            var environment = this.Environment;
            List<T> result;

            // Initialise References
            var tblRevisions = system.StorageSchema_RSCMFV1.Table_EntitiesRevisions;
            var tblEntities = system.StorageSchema_RSCMFV1.Table_Entities;

            // Join Fields for current revision
            var fldRID = tblRevisions.GetField(EntityType.StorageFieldName_Revisions_RID);
            var fldActiveRID = tblEntities.GetField(EntityType.StorageFieldName_Entities_ActiveRID);

            // Data Fields
            var fldClassID = tblRevisions.GetField(EntityType.StorageFieldName_Revisions_CID);
            var fldEID = tblEntities.GetField(EntityType.StorageFieldName_Entities_EID);
            var fldDomainEID = tblRevisions.GetField(EntityType.StorageFieldName_Revisions_DomainEID);
            var fldName = tblRevisions.GetField(EntityType.StorageFieldName_Revisions_Name);

            var fldModifiedDate = tblRevisions.GetField(EntityType.StorageFieldName_Revisions_ModifiedDate);
            var fldModifiedUID = tblRevisions.GetField(EntityType.StorageFieldName_Revisions_ModifiedUID);

            var fldOwnerUID = tblRevisions.GetField(EntityType.StorageFieldName_Revisions_OwnerUID);

            var fldAclID = tblRevisions.GetField(EntityType.StorageFieldName_Revisions_ACLID);

            // Instantiate default init args if none were supplied
                // TODO: Implement a property Clone of object init args, so that specified args can be cloned for every object instantiated (but each loaded with a unique id)
                ObjectDetailLevel requestedDetail = (args != null) ? args.Detail : ObjectDetailLevel.Summary;
                string[] requestedDetailProperties = (args != null) ? args.DetailSelection : null;

            // STEP 1: Prepare Read Args
                // Get default read arguments for core table(s)
                var readArgs = DoGetItemsSummaryReadArgs();

                // Join on Revisions.RID == Entities.ActiveRID (in addition to Revisions.EID == Entities.EID)
                readArgs.Relationships.GetItemByName(tblEntities.Name).Fields.Add(new StorageTableRelationshipFieldPair(fldRID, fldActiveRID));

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
                    throw new Exception("Unexpected error in EntityLibrary.GetEntities(). Read Result was Failure!");

            // STEP 3: Load Entities into result
                result = new List<T>(returnData.Count);
                while (returnData.MoveNext()) {
                    Guid entityId = (Guid)returnData.GetValue(fldEID);


                    if (requiredPermissions == null)
                    {
                        requiredPermissions = new PermissionIdValue[] { CMFPermissions.Traverse } ;
                    }

                    // Fetch cached entity, or load from storage
                    // TODO: Make this revision aware
                    Entity item;
                    if (!this.TryGetItemFromCache(entityId, out item))
                    {
                        // Get reference to Entity class factory
                        Guid classId = (Guid)returnData.GetValue(fldClassID);
                        Class cmfClass = environment.Classes[classId];

                        // Current Revision ID
                        Guid revisionId = (Guid)returnData.GetValue(fldRID);

                        Guid domainId = (Guid)returnData.GetValue(fldDomainEID);
                        string name = returnData.GetValueAsString(fldName, null);

                        Guid aclId = returnData.GetValue(fldAclID, Guid.Empty);

                        item = cmfClass.NewEntity();
                        item.RevisionId = revisionId;
                        item.Id = entityId;
                        item.DomainId = domainId;
                        item.Name = name;
                        item.AclId = aclId;

                        RegisterItem(item);
                    }

                    
                    if (!item.IsInitialized)
                    {
                        args = NewItemEntityInitArgs(ObjectInitState.Existing);
                        args.Detail = requestedDetail;
                        args.DetailSelection = requestedDetailProperties;
                        //args.DomainId = domainId;

                        item.Initialize(args);        // Load full detail
                    }

                    // Add the item to the result - if the current user has permission to see it
                    var itemNative = item as T;
                    if (itemNative != null)
                    {
                        if (requiredPermissions.Count == 0 || this.Environment.CurrentUser.HasPermissions(item, requiredPermissions))
                        {
                            result.Add(itemNative);
                        }                        
                    }
                }

            // RETURN: Collection of entities
            return result;
        }


        /// <summary>
        /// Returns read arguments (suitable for passing to a storage device PerformRead method), that return all fields from the entity revisions and entity tables
        /// </summary>
        /// <returns></returns>
        protected override ReadArgs DoGetItemsSummaryReadArgs()
        {
            var readArgs = new ReadArgs();
            var system = this.System;

            // STEP 1: Add required fields and tables from core entity tables
                var tblRevisions = system.StorageSchema_RSCMFV1.Table_EntitiesRevisions;
                var tblEntities = system.StorageSchema_RSCMFV1.Table_Entities;

                // Entity Revisions Table (Primary / "leftmost" Table)
                readArgs.Tables.Add(tblRevisions);
                readArgs.Fields.AddRange(tblRevisions.Fields);

                // Entities Table
                readArgs.Tables.Add(tblEntities);
                readArgs.Fields.AddRange(tblEntities.Fields);

            // STEP 2: Relationships
                // Revisions <--> Entities
                readArgs.Relationships.Add(
                    new StorageTableRelationship(
                        tblRevisions, tblEntities, StorageTableRelationshipCardinality.OneToOne,
                        new StorageFieldInfo[] { tblRevisions.GetField(EntityType.StorageFieldName_Revisions_EID) },
                        new StorageFieldInfo[] { tblEntities.GetField(EntityType.StorageFieldName_Entities_EID) }
                    )
                );

            // Schema Tables
            // TODO: Implement this in a separate method to append

            // RETURN: 
            return readArgs;
        }



        protected override void OnInitialize()
        {
            // STEP 1: Delegate to base class to perform core initialisation (e.g. setting library link)
                base.OnInitialize();

            // STEP 2: Ensure that root entity is included in collection
                var env = this.Environment;
                //this.AddItem(env.Root, new EntityName(env.System, env.Root.Id, env.Root.Name));
                this.RegisterItem(env.Root);
        }

        protected override NamedCMFObjectLibrary<Entity, Entity.EntityType> GetEnvironmentLibrary(CMFEnvironment environment)
        {
            return environment.Entities;
        }

        protected override void SetEnvironmentLibrary(CMFEnvironment environment, NamedCMFObjectLibrary<Entity, Entity.EntityType> library)
        {
            if (!(library is EntityLibrary))
                throw new ArgumentException("library must be an EntityLibrary", "library");

            environment.Entities = library as EntityLibrary;
        }


        protected override CMFIdentifierSimple<Guid> NewItemIdentifier(Guid id)
        {
            return NewItemEntityIdentifier(id);
        }

        private EntityId NewItemEntityIdentifier(Guid id)
        {
            var result = this.ItemsCMFType.NewCMFId(id) as EntityId;
            if (result == null)
                throw new Exception("Unexpected result from Entity CMFType. Returned CMFIdentifier not compatible with Entity Objects (i.e. not derived from EntityId)");

            return result;
        }


        protected override NamedCMFObjectInitArgs NewItemInitArgs(ObjectInitState state)
        {
            return NewItemEntityInitArgs(state);
        }

        /// <summary>
        /// Returns a set of default entity init args
        /// </summary>
        /// <param name="state"></param>
        /// <returns></returns>
        private EntityInitArgs NewItemEntityInitArgs(ObjectInitState state)
        {
            var result = this.ItemsCMFType.NewObjectInitArgs(this.Environment, state) as EntityInitArgs;

            if (result == null)
                throw new Exception("Unexpected result from Entity CMFType. Returned CMFObjectInitArgs not derived from EntityInitArgs");

            return result;
        }


        protected override bool TryLoadAndRegisterItem(NamedCMFObjectInitArgs args, out Entity item, bool raiseNotFoundExceptions)
        {
            bool result = false;

            // STEP 1: Validate arguments
                // 1a) Ensure some Init Args were provided
                if (args == null)
                    throw new ArgumentNullException("args");

                // 1b) Ensure init args are of the right type
                var entityArgs = args as EntityInitArgs;
                if (entityArgs == null)
                    throw new ArgumentException("Type Mismatch: Entity Library expects EntityInitArgs-derived initialisation arguments when loading entities", "args");

                // 1c) Ensure init args refer to an existing object (not a new object, or a virtual object)
                if (entityArgs.State != ObjectInitState.Existing)
                    throw new ArgumentException("Entity Init Args passed to LoadAndRegister item must have State=Existing", "args");

            // STEP 2: Attempt to load the item by ID or Name
                if (entityArgs.Id != null)
                    result = Entity.TryLoadEntitySummary(this.Environment, entityArgs.Id.ObjectIdentifier, out item);
                else if (entityArgs.EntityName != null)
                    result = Entity.TryLoadEntitySummary(this.Environment, entityArgs.EntityName, out item);
                else
                    throw new ArgumentException("Invalid Entity Initialisation Arguments. Neither an Entity ID (EID) or Entity Name were specified", "args");

            // STEP 3: Check that load attempt was successful
                if (!result)
                {
                    // TODO: Refactor this (it is copy and pasted from base implementation)

                    // 3a) If we are loading the item by name and it wasn't found in the specified domain, 
                    //     then attempt to recurse UP the hierarchy of domains to the domain's parent 
                    //     and try again.
                    if (args.Identifier is CMFName)
                    {
                        var argsName = (CMFName)args.Identifier;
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

            // STEP 4: If load attempt was a success then add item to in-memory collection. Do 
            //         this before loading all property details to ensure that any circular 
            //         references don't end up in infinite recursion.
                RegisterItem(item);


            // STEP 4: Complete loading
                item.Initialize(entityArgs);

            // RETURN: Success
            return true;
        }
    }
}
