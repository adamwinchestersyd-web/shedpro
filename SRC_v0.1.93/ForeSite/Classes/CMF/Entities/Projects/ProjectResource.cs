using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.DataTypes;
using Resolv.CMF.Schema.RSCMFV1;
using Resolv.CMF.Storage;

namespace ForeSite.CMF.Entities.Projects
{
    public abstract class ProjectResource : TitledEntity
    {

        #region Constructors
       
        /// <summary>
        /// Constructor available to subclasses for instantiation using default entity class
        /// </summary>
        /// <param name="environment">Reference to the environment that will contain the entity instance</param>
        /// <param name="defaultDomainId">Default domain ID for entity and class reference</param>
        /// <param name="defaultClassName">Default class name to use. If a class is specified in the EntityInitArgs it will be used instead</param>
        /// <param name="args"></param>
        protected ProjectResource(CMFEnvironment environment, Guid defaultDomainId, string defaultClassName, EntityInitArgs args = null) 
            : base(environment, defaultDomainId, defaultClassName, args)
        {
        }
        
        #endregion // Constructors



        #region CMF Properties

        public Project Parent
        {
            get { return GetSimplePropertyValue<Project>(EntityType.PROPNAME_Parent, null); }
            set { SetSimplePropertyValue(EntityType.PROPNAME_Parent, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        #endregion // CMF Properties



        #region Entity Type Declaration

        public new class EntityType : EntityTypeBase
        {
            #region CMF Constants

            public const string CMF_CLASSNAME = "ForeSite.ProjectResource";
            public static readonly Guid CMF_CLASSID = new Guid("F683B8C0-8842-4A6D-BE53-63E3D633FBD8");

            public const string CMF_SCHEMANAME = "ForeSite.ProjectResource";
            public static readonly Guid CMF_SCHEMAID = new Guid("857128BD-7AA4-47A6-BB65-FD38A4209F59");

            #region Property Ids

            public const string PROPNAME_Parent = "ForeSite.ProjectResource.Parent";
            public static readonly Guid PROPID_Parent = new Guid("7F97DEC6-5921-4A47-B93B-EEED2EF6ACCB");

            //public const string PROPNAME_ResourceIndex = "ForeSite.ProjectResource.Index";
            //public static readonly Guid PROPID_ResourceIndex = new Guid("0A512510-B98D-4318-9FB5-0D9B7EF0D98C");

            #endregion // Property Ids

            #endregion // CMF Constants


            #region EntityType Implementation

            public EntityType(CMFSystem system)
                : base(system)
            {
            }

            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                string className = (args != null && args.Class != null) ? args.Class.Name : CMF_CLASSNAME;
                throw new InvalidOperationException(String.Format("Cannot create a new entity of the type \"{0}\", because the class is abstract!", className));
            }

            protected override string DoGetDefaultClassName()
            {
                return CMF_CLASSNAME;
            }


            #region Entity Storage Initialisation

            protected override OperationResult DoInitializeStorageProperties(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Create new objects
                    new Property(environment)
                    {
                        Id = ProjectResource.EntityType.PROPID_Parent,
                        Domain = environment.Root,
                        Name = ProjectResource.EntityType.PROPNAME_Parent,
                        InitialState = ObjectInitState.New,

                        Type = PropertyTypes.Simple,
                        ValueType = ValueTypes.EntityBackpointer,
                        StorageType = PropertyStorageType.CMFStorage,
                    }.Save();


                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageSchemata(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                    //var myProperty = environment.Properties[PROPID_MyProperty],   // Not required unless extra processing needed

                // STEP 2: Create new objects
                    new Schema(environment)
                    {
                        Id = CMF_SCHEMAID,
                        Domain = environment.Root,
                        Name = CMF_SCHEMANAME,
                        InitialState = ObjectInitState.New,

                        Title = "Project Resource",
                        Description = "A resource within a ForeSite project: such as a note, or a building design.",

                        PropertiesList = new[] 
                            {
                                environment.Properties[PROPID_Parent],
                            }
                    }.Save();

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageClasses(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Reference existing objects
                    var schema = environment.Schemata[CMF_SCHEMAID];

                // STEP 2: Create new objects
                    new Class(environment)
                    {
                        Id = CMF_CLASSID,
                        Domain = environment.Root,
                        Name = CMF_CLASSNAME,
                        InitialState = ObjectInitState.New,

                        BaseId = TitledEntity.EntityType.CMF_CLASSID,

                        Title = schema.Title,
                        Description = schema.Description,
                        EntityTypeClass = typeof(EntityType),

                        SchemataList = new[]
                        {
                            schema,
                        }
                    }.Save(new CMFObjectSaveArgs { Depth = ObjectTreeDepth.AllReferenced });

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStoragePropertySettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Create new objects
                    PropertySettings.SetDefaultPropertySettings(
                        ProjectResource.EntityType.PROPID_Parent,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Project",
                            Description = "Specifies the project that this resource belongs to",
                            IsUserEditable = true,
                            IsUserVisible = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                            IsOptional = true,
                            DisplaySuggestion = PropertyDisplaySuggestion.ComboBox
                        }
                    );

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageValueSettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                    //var firstPropertySettings = environment.Properties[PROPID_First].Settings as SimplePropertySettings;

                // STEP 2: Create new objects
                    ValueSettings.SetDefaultValueSettings(
                        PROPID_Parent,
                        new EntityValueSettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            AllowedClassName = Project.EntityType.CMF_CLASSNAME
                        }
                    );

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            #endregion // Entity Storage Initialisation

            #endregion EntityType Implementation
        }

        #endregion // Entity Type Declaration

    }
}
