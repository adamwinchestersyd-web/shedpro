using System;
using System.Collections.Generic;
using System.Linq;
using Resolv.CMF.AccessControl;
using Resolv.CMF.Schema;
using Resolv.CMF.Storage;
using Resolv.CMF.Storage.Data;
using Resolv.Extensions.System;


namespace Resolv.CMF.Entities
{
    public class Domain : TitledEntity
    {
        #region Constants

        public static readonly Guid RootDomainId = new Guid("3A227B6D-9D07-4F18-81A9-2858AD316D3F");
        public static readonly string RootDomainName = "System";

        #endregion // Constants


        #region Constructors

        /// <summary>
        /// Special constructor for instantiating the root domain
        /// </summary>
        /// <param name="environment"></param>
        internal Domain(CMFEnvironment environment) 
            : base(environment, RootDomainId, EntityType.CMF_CLASSNAME)
        {
            this.Id = RootDomainId;
            this.Name = RootDomainName;
            this.DomainId = RootDomainId;

            this.InitializeTitle("System");
            this.InitializeDescription("The System Domain is the root container of all entities.");

            this.Initialize(new EntityInitArgs(ObjectInitState.Virtual));
        }

        /// <summary>
        /// Instantiate a new instance of this Entity type, using the default Entity class (if no other class 
        /// is specified within the args argument)
        /// </summary>
        /// <param name="environment">
        /// Reference to the environment that will contain the entity instance
        /// </param>
        /// <param name="args">
        /// Optional entity initialisation args. This can be used to initialise an 
        /// existing object from storage, or specify whether a new object should be virtual. The 
        /// CMF class associated with the entity can also be overriden using the .Class property.
        /// </param>
        public Domain(CMFEnvironment environment, EntityInitArgs args = null) 
            : base(environment, environment.Root.Id, EntityType.CMF_CLASSNAME, args)
        {
        }



        /// <summary>
        /// Constructor available to subclasses for instantiation using default entity class
        /// </summary>
        /// <param name="environment">Reference to the environment that will contain the entity instance</param>
        /// <param name="defaultDomainId">Default domain ID for entity and class reference</param>
        /// <param name="defaultClassName">Default class name to use. If a class is specified in the EntityInitArgs it will be used instead</param>
        /// <param name="args"></param>
        protected Domain(CMFEnvironment environment, Guid defaultDomainId, string defaultClassName, EntityInitArgs args = null) 
            : base(environment, defaultDomainId, defaultClassName, args)
        {
        }


        #endregion // Constructors


        /// <summary>
        /// Returns TRUE if this domain has a parent other than itself (only the root domain 
        /// references itself as a parent)
        /// </summary>
        public bool IsChildDomain
        {
            get
            {
                return (this.DomainId != this.Id) && (this.DomainId != Guid.Empty);
            }
        }


        public bool IsChildOf(Domain domain)
        {
            return IsChildOfDomain(this, domain);
        }

        private static bool IsChildOfDomain(Domain domain, Domain parentDomain, int recurseLevel = 0)
        {
            if (recurseLevel > 255)
                throw new InvalidOperationException("Domain.IsChildOfDomain Recursed too many times");

            // ABORT if at top level
            if (!domain.IsChildDomain)
                return false;

            if (domain.DomainId == parentDomain.DomainId)
                return true;

            // Recurse
                return IsChildOfDomain(domain.Environment.GetEntityAs<Domain>(domain.DomainId), parentDomain, recurseLevel + 1);
        }

        /// <summary>
        /// Returns all unique domains referenced by the entities in the specified collection
        /// </summary>
        /// <param name="entities"></param>
        /// <returns></returns>
        public static IEnumerable<Domain> GetEntityDomains(IEnumerable<Entity> entities)
        {
            Dictionary<Guid, Domain> result = new Dictionary<Guid, Domain>();
            foreach (Entity entity in entities)
            {
                Domain entityDomain = entity.Domain;
                if (entityDomain == null)
                    continue;

                result[entityDomain.Id] = entityDomain;
            }

            return result.Values;
        }

        /// <summary>
        /// Returns a common parent domain that includes all specified domains
        /// </summary>
        /// <param name="domains"></param>
        /// <returns></returns>
        public static Domain GetCommonDomain(IEnumerable<Domain> domains)
        {
            if (domains == null)
            {
                return null;
            }

            Domain prevDomain = null;
            Domain result = null;

            foreach (Domain domain in domains)
            {
                if (prevDomain == null)
                {
                    // Handle first iteration
                    prevDomain = domain;
                    continue;
                }

                // Get comon parent domain
                result = GetCommonDomain(prevDomain, domain);

                // Prepare for next iteration
                prevDomain = domain;
            }

            // RETURN: Highest common domain -or- only domain in collection (if domains argument contained only one domain)
            return result ?? prevDomain;
        }

        /// <summary>
        /// Returns a common parent domain that includes both specified domains.
        /// </summary>
        /// <param name="domainA"></param>
        /// <param name="domainB"></param>
        /// <returns></returns>
        public static Domain GetCommonDomain(Domain domainA, Domain domainB)
        {
            if (domainA == null)
                throw new ArgumentNullException("domainA");
            if (domainB == null)
                throw new ArgumentNullException("domainB");

            if (domainA.Id == domainB.Id)
                return domainA;

            // If either domain is the root domain, then is is the common 
            // parent (there is no higher domain)
            if (!domainA.IsChildDomain)
                return domainA;

            if (!domainB.IsChildDomain)
                return domainB;

            var domainAParentsByOrder = domainA.GetParentDomains(includeThisDomain: true);
            var domainBParentsByOrder = domainB.GetParentDomains(includeThisDomain: true);
            var domainBParents = GetDomainDictionary(domainBParentsByOrder);

            foreach (Domain domain in domainAParentsByOrder)
            {
                // Save a call to hash function (minor performance tweak)
                if (Entity.EntityReferencesAreEqual(domain, domainB))
                    return domainB;

                if (!domain.IsChildDomain)
                    return domain;

                // Check to see if chain of parents from domainB includes the 
                // current parent of domainA
                if (domainBParents.ContainsKey(domain.Id))
                    return domain;
            }

            // The two domains do not have a common parent (this should never happen)
            throw new Exception(String.Format("A common parent could not be determined for domains {0} and {1}", domainA, domainB));
            
        }

        private static Dictionary<Guid,Domain> GetDomainDictionary(IList<Domain> domains)
        {
            Dictionary<Guid,Domain> result = new Dictionary<Guid, Domain>(domains.Count);
            foreach (var domain in domains)
            {
                result.Add(domain.Id, domain);
            }
            return result;
        }



        /// <summary>
        /// Gets all sub-classes of this class, recursing a specified maximum 
        /// number of levels. The default is -1, which will return all descendents 
        /// of this class, with no limit on the depth of the tree.
        /// </summary>
        /// <param name="levels"></param>
        /// <param name="includeThisDomain">Specify TRUE to include this domain in the result</param>
        /// <param name="args"> </param>
        /// <param name="enforcePermissions"> </param>
        /// <returns></returns>
        public List<Domain> GetParentDomains(int levels = -1, bool includeThisDomain = false, EntityInitArgs args = null, bool enforcePermissions = true)
        {
            // STEP 1: Initialise result
                var result = new List<Domain>();

            // STEP 2: Initialise list of required permissions
                IList<PermissionIdValue> requiredPermissions = enforcePermissions
                    ? new PermissionIdValue[] { CMFPermissions.Traverse }   // default: traverse permission
                    : new PermissionIdValue[0]; // specify "no permissions required"

            // STEP 3: Recursively populate inheritence tree
                FillParentDomains(
                    result:result, 
                    levelCurrent: 0, 
                    levelMax: levels, 
                    levelMin: (includeThisDomain ? 0 : 1),
                    domain:this, 
                    requiredPermissions:requiredPermissions, 
                    args:args
                );    

            // RETURN: Working list of results
            return result;
        }

        protected static void FillParentDomains(List<Domain> result, int levelCurrent, int levelMax, int levelMin, Domain domain, IList<PermissionIdValue> requiredPermissions, EntityInitArgs args = null)
        {
            // STEP 1: ABORT if we have reached maximum depth
                if ((levelMax != -1) && (levelCurrent > levelMax))
                    return;

                if (domain == null)
                    return;

            // STEP 2: Add domain to result, if user has permission
                if (
                    (levelCurrent >= levelMin)
                    && ((requiredPermissions.Count == 0) || domain.Environment.CurrentUser.HasPermissions(domain, requiredPermissions))
                    )
                {
                    result.Add(domain);
                }

            // STEP 3: Recurse into parent
                if (domain.DomainId != Guid.Empty && domain.DomainId != domain.Id)
                {
                    var parent = Converters.CastTo<Domain>(domain.Environment.Entities.GetItem(domain.DomainId, args), ensureNonNull:true);
                    FillParentDomains(result, 1, levelMax, levelMin, parent, requiredPermissions, args);    
                }
        }




        /// <summary>
        /// Gets all sub-classes of this class, recursing a specified maximum 
        /// number of levels. The default is -1, which will return all descendents 
        /// of this class, with no limit on the depth of the tree.
        /// </summary>
        /// <param name="levels"></param>
        /// <param name="includeThisDomain">Specify TRUE to include this class in the result</param>
        /// <returns></returns>
        public List<Domain> GetSubDomains(int levels = -1, bool includeThisDomain = false, EntityInitArgs args = null, bool enforcePermissions = true)
        {
            var result = new Dictionary<Guid, Domain>();

            // Ensure no recursion back into self
            result.Add(this.Id, this);

            // Get all classes descended from Domain
            var domainClasses = this.Class.GetSubclasses(levels:-1, includeThisClass: true);

            IList<PermissionIdValue> requiredPermissions = enforcePermissions 
                ? null // use default permissions
                : new PermissionIdValue[0]; // specify "no permissions required"

            // Recursively populate inheritence tree
            this.FillSubDomains(result, 1, levels, domainClasses, requiredPermissions, args);

            // Leave this class in result if requested
            if (!includeThisDomain)
            {
                result.Remove(this.Id);
            }

            return new List<Domain>(result.Values);
        }

        protected void FillSubDomains(Dictionary<Guid, Domain> result, int levelCurrent, int levelMax, List<Class> domainClasses, IList<PermissionIdValue> requiredPermissions, EntityInitArgs args = null)
        {
            // STEP 1: ABORT if we have reached maximum depth
                if ((levelMax != -1) && (levelCurrent > levelMax))
                    return;

            // STEP 2: Build a query for DomainEID / Class ID
                var tblRevisions = this.System.StorageSchema_RSCMFV1.Table_EntitiesRevisions;

                var criteria = new FieldValueCriteria();
                foreach (var domainClass in domainClasses)
                {
                    criteria.Add(
                        new FieldValueCollection()
                        {
                            {
                                tblRevisions.GetField(Entities.EntityType.StorageFieldName_Revisions_DomainEID),
                                this.Id
                            },
                            {
                                tblRevisions.GetField(Entities.EntityType.StorageFieldName_Revisions_CID),
                                domainClass.Id
                            }
                        }
                    );
                }

            // STEP 3: Add immediate children of this domain, and recurse into those children
                foreach (Domain domain in this.Environment.Entities.GetEntitiesAs<Domain>(criteria, args, requiredPermissions))
                {
                    // Prevent infinite recursion
                    if (result.ContainsKey(domain.Id))
                        continue;

                    // Append class to result
                    result.Add(domain.Id, domain);

                    // Recurse to get grandchildren
                    domain.FillSubDomains(result, levelCurrent + 1, levelMax, domainClasses, requiredPermissions, args);
                }
        }

        public new class EntityType : EntityTypeBase
        {
            #region CMF Constants

            public static readonly Guid CMF_CLASSID = new Guid("67BDEEBF-AE3E-46C6-B094-FC35AF2BF31D");
            public static readonly string CMF_CLASSNAME = "Domain";

            #endregion


            #region EntityType Implementation

            public EntityType(CMFSystem system)
                : base(system)
            {
            }



            protected override string DoGetDefaultClassName()
            {
                return CMF_CLASSNAME;
            }

            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                return new Domain(environment, args);
            }

            protected override void DoRegisterVirtualProperties(Class entityClass)
            {
                // Nothing to do
            }

            protected override void DoRegisterVirtualPropertiesSettings(Class entityClass)
            {

                var environment = entityClass.Environment;

                // Override Domain Property settings
                entityClass.RegisterPropertySettings(
                    entityClass.GetProperty(PROPNAME_Domain),
                    new SimplePropertySettings(environment, new EntityInitArgs(ObjectInitState.Virtual))
                    {
                        Domain = entityClass.Domain,
                        Title = "Parent Domain",
                        Description = "This domain's parent.",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                        ValueSettings = new EntityValueSettings(environment)
                        {
                            InitialState = ObjectInitState.Virtual,
                            AllowedClassName = CMF_CLASSNAME, 
                            IsOptional = false
                        }
                    }                  
                );


                entityClass.RegisterPropertySettings(
                    entityClass.GetProperty(PROPNAME_Name), 
                    new SimplePropertySettings(environment, new EntityInitArgs(ObjectInitState.Virtual))
                    {
                        Domain = entityClass.Domain,
                        Title = "Name",
                        Description = "Unique name for the entity. This is an internal name used to locate the entity. It is not normally displayed.",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsReadOnly = false,
                        IsGroupSettable = false,
                        DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                        ValueSettings = new StringValueSettings(environment)
                        {
                            InitialState = ObjectInitState.Virtual,
                            IsOptional = false
                        }
                    }
                );
            }

            #region Entity Storage Initialisation

            protected override OperationResult DoInitializeStorageProperties(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies

                // STEP 2: Create new objects
                //new Property(environment)
                //{
                //    Id = PROPID_First,
                //    Domain = environment.Root,
                //    Name = PROPNAME_First,
                //    InitialState = ObjectInitState.New,

                //    Type = SimplePropertyType.Instance,
                //    ValueType = RSCMFV1.ValueTypes.ValueTypeName,
                //    StorageType = PropertyStorageType.OptionName

                //}.Save();

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageSchemata(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                    //var firstProperty = environment.Properties[PROPID_First];
                    //var secondProperty = environment.Properties[PROPID_Second];

                // STEP 2: Create new objects
                    //new Schema(environment)
                    //{
                    //    Id = CMF_SCHEMAID_ValueSettings,
                    //    Domain = environment.Root,
                    //    Name = CMF_CLASSNAME,
                    //    InitialState = ObjectInitState.New,

                    //    Title = "Value Settings",
                    //    Description = "Properties common to all Value Settings entities",

                    //    PropertiesList = new[] 
                    //    {
                    //        firstProperty,
                    //        secondProperty
                    //    }
                    //}.Save();

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageClasses(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                    //var firstSchema = environment.Schemata[CMF_SCHEMAID_First];
                    //var secondSchema = environment.Schemata[CMF_SCHEMAID_Second];

                // STEP 2: Get reference to base class
                    //var baseClass = environment.Classes[Entity.EntityType.CMF_CLASSID];

                // STEP 3: Create new objects
                    //new Class(environment)
                    //{
                    //    Id = CMF_CLASSID,
                    //    Domain = environment.Root,
                    //    Name = CMF_CLASSNAME,
                    //    InitialState = ObjectInitState.New,

                    //    Base = baseClass,

                    //    Title = "Display_Class_Name_Here__Spaces_OK",
                    //    Description = "Description_Here__Spaces_OK",
                    //    EntityTypeClass = typeof(EntityDerivedClass.EntityType),

                    //    SchemataList = new[]
                    //    {
                    //        firstSchema,
                    //        secondSchema
                    //    }
                    //}.Save(new CMFObjectSaveArgs { Depth = ObjectTreeDepth.AllReferenced });

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStoragePropertySettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                //var firstProperty= environment.Properties[PROPID_Property1];
                //var secondProperty= environment.Properties[PROPID_Property2];

                // STEP 2: Create new objects
                //firstProperty.Settings = new SimplePropertySettings(environment)
                //{
                //    InitialState = ObjectInitState.New,
                //    Title = "Property_Title_Here_Spaces_OK",
                //    Description = "Property_Desceription_Here_Spaces_OK",
                //    IsUserVisible = true,
                //    IsUserEditable = true,
                //    IsReadOnly = false,
                //    IsGroupSettable = true,
                //    DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                //    //DefaultValue = null,
                //};
                //firstProperty.Save();

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageValueSettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                    //var firstPropertySettings = environment.Properties[PROPID_First].Settings as SimplePropertySettings;
                    //var secondPropertySettings = environment.Properties[PROPID_Second].Settings as CollectionPropertySettings;

                // STEP 2: Create new objects
                    // TODO: Implement this

                throw new NotImplementedException();

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            #endregion // Entity Storage Initialisation

            #endregion EntityType Implementation
        }


        /// <summary>
        /// This method is called by the Environment after all initialisation is done
        /// </summary>
        internal bool LoadRoot(bool forceLoadBeforeSchemaInitialized = false)
        {
            // STEP 1: ABORT if nothing to do
                if (!this.IsVirtual)
                {
                    // RETURN: TRUE to indicate that we are using an "existing" object (not a virtual one)
                    return true;
                }

            // STEP 2: ABORT if we cannot continue
                if (!forceLoadBeforeSchemaInitialized && !this.System.StorageSchema_RSCMFV1.GetStatus(this.Environment).Exists)
                    return false;

            // STEP 3: Convert object from virtual to existing and refresh
                this.State &= ~(ObjectState.Virtual);
                this.FlagSynchronized();
                this.ReadArgs = new EntityInitArgs(ObjectInitState.Existing) { Detail = ObjectDetailLevel.ALL }.GetReadArgs(this);
                this.Refresh(forceRefresh: true);

            // RETURN: TRUE to indicate that we are using an "existing" object (not a virtual one)
            return true;
        }
    }
}
