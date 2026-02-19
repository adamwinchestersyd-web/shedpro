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
    public sealed class NoteResource : ProjectResource
    {
        #region Constant Declarations

        private const string C_PROPNAME_NoteContent = "Note.Content";

        #endregion // Constant Declarations



        #region Constructors

        /// <summary>
        /// Instantiate a new MyEntity, using the default Entity class (if no other class 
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
        public NoteResource(CMFEnvironment environment, EntityInitArgs args = null)
            : base(environment, environment.Root.Id, EntityType.CMF_ClassName, args)
        {
        }
        
        #endregion // Constructors


        #region Property Accessors

        public string NoteContent
        {
            get { return GetSimplePropertyValue<string>(EntityType.PROPNAME_NoteContent, null); }
            set { SetSimplePropertyValue(EntityType.PROPNAME_NoteContent, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        #endregion // Property Accessors



        #region Entity Type Declaration

        public new class EntityType : Entity.EntityTypeBase
        {
            #region CMF Constants

            public const string CMF_ClassName = "ForeSite.Project.Note";
            public static readonly Guid CMF_ClassId = new Guid("318E8A13-8A8A-45CC-9AD6-75D4453EBDF6");

            public const string CMF_SchemaName = CMF_ClassName;
            public static readonly Guid CMF_SchemaId = new Guid("0F288DE5-490C-4931-9DAC-8000E8F3BD02");

            #region Property Ids

            public static readonly string PROPNAME_NoteContent = C_PROPNAME_NoteContent;
            public static readonly Guid PROPID_NoteContent = new Guid("952915AF-D39D-4849-838B-8EBE48B79ED2");

            #endregion // Property Ids

            #endregion // CMF Constants


            #region EntityType Implementation

            public EntityType(CMFSystem system)
                : base(system)
            {
            }

            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                return new NoteResource(environment, args);
            }
            
            protected override string DoGetDefaultClassName()
            {
                return CMF_ClassName;
            }


            #region Entity Storage Initialisation

            protected override OperationResult DoInitializeStorageProperties(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Create new objects
                    new Property(environment)
                    {
                        Id = PROPID_NoteContent,
                        Domain = environment.Root,
                        Name = PROPNAME_NoteContent,
                        InitialState = ObjectInitState.New,

                        Type = PropertyTypes.Simple,
                        ValueType = ValueTypes.String,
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
                        Id = CMF_SchemaId,
                        Domain = environment.Root,
                        Name = CMF_SchemaName,
                        InitialState = ObjectInitState.New,

                        Title = "Note",
                        Description = "Project notes allow you to add free text notes to a project. Use these to record miscellaneous information about the project, or records of interactions with the customer.",

                        PropertiesList = new[] 
                        {
                            environment.Properties[PROPID_NoteContent],
                        }
                    }.Save();

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageClasses(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                    var schema = environment.Schemata[CMF_SchemaId];

                // STEP 2: Create new objects
                    new Class(environment)
                    {
                        Id = CMF_ClassId,
                        Domain = environment.Root,
                        Name = CMF_ClassName,
                        InitialState = ObjectInitState.New,

                        BaseId = ProjectResource.EntityType.CMF_CLASSID,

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
                        PROPID_NoteContent,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Note",
                            Description = "Enter the body of your note here",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                            DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                            //DefaultValue = null,
                        }    
                    );

                    SetClassPropertySettings(
                        environment,
                        CMF_ClassId,
                        TitledEntity.EntityType.PROPID_Title,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Subject",
                            Description = "Enter a short title for your note here",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = false,
                            DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                            //DefaultValue = null,
                        }  
                    );

                    SetClassPropertySettings(
                        environment,
                        CMF_ClassId,
                        TitledEntity.EntityType.PROPID_Description,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Summary",
                            Description = "Shortened version of the note's contents. Open the note to view the full detail",
                            IsUserVisible = false,
                            IsUserEditable = false,
                            IsReadOnly = false,
                            IsGroupSettable = false,
                            DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                            //DefaultValue = null,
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
                    //ValueSettings.SetDefaultValueSettings(
                    //    PROPID_MyEntityProperty,
                    //    new NumericValueSettings(environment)
                    //    {
                    //        InitialState = ObjectInitState.New,
                    //        AllowedRange = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 100000, "xxx_Label_OPTIONAL_xxx")
                    //    }
                    //);

                    //ValueSettings.SetDefaultValueSettings(
                    //    PROPID_MyEntityProperty,
                    //    new EntityValueSettings(environment)
                    //    {
                    //        InitialState = ObjectInitState.New,
                    //        AllowedClassNamesList = new[]
                    //        {
                    //            MyOtherEntity.EntityType.CMF_CLASSNAME
                    //        }
                    //    }
                    //);

                // RETURN: SUCCESS
                //return OperationResult.Success | OperationResult.DataChanged;
                return OperationResult.Success;
            }

            #endregion // Entity Storage Initialisation

            #endregion EntityType Implementation

        }

        #endregion // Entity Type Declaration

    }
}

