using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ForeSite.CMF.Entities.Quotations;
using ForeSite.Designer.BuildingModel;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.DataTypes;
using Resolv.CMF.Schema.RSCMFV1;
using Resolv.CMF.Storage;

namespace ForeSite.CMF.Entities.Projects
{
    public sealed class BuildingDesignResource : ProjectResource
    {
        #region Constant Declarations

        internal const string C_PROPNAME_Building = "BuildingDesign.Building";
        internal const string C_PROPNAME_DraftQuotation = "Building.DraftQuotation";
        internal const string C_PROPNAME_PublishedQuotation = "Building.PublishedQuotation";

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
        public BuildingDesignResource(CMFEnvironment environment, EntityInitArgs args = null)
            : base(environment, environment.Root.Id, EntityType.CMF_ClassName, args)
        {
        }

        #endregion // Constructors


        #region CMF Properties

        public Building Building
        {
            get { return GetSimplePropertyValue<Building>(C_PROPNAME_Building, null); }
            set { SetSimplePropertyValue(C_PROPNAME_Building, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public Quotation DraftQuotation
        {
            get { return GetSimplePropertyValue(C_PROPNAME_DraftQuotation, (Quotation)null, loadUnloaded:true, resolveInheritedValues:true); }
            set { SetSimplePropertyValue(C_PROPNAME_DraftQuotation, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public Quotation PublishedQuotation
        {
            get { return GetSimplePropertyValue(C_PROPNAME_PublishedQuotation, (Quotation)null, loadUnloaded: true, resolveInheritedValues: true); }
            set { SetSimplePropertyValue(C_PROPNAME_PublishedQuotation, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        #endregion // CMF Properties



        #region Entity Type Declaration

        public new class EntityType : Entity.EntityTypeBase
        {
            #region CMF Constants

            public const string CMF_ClassName = "ForeSite.Project.BuildingDesign";
            public static readonly Guid CMF_ClassId = new Guid("6B2AB3D9-9503-4B8F-9B97-4B2D9D3C8E2C");

            public const string CMF_SchemaName = CMF_ClassName;
            public static readonly Guid CMF_SchemaId = new Guid("DD9155C0-1E02-408B-8F4F-452D7E688956");

            public static readonly Guid PROPID_DraftQuotation = new Guid("B2F4EEEF-B5B2-482E-B26D-E4DAEC5A06BE");
            public static readonly string PROPNAME_DraftQuotation = BuildingDesignResource.C_PROPNAME_DraftQuotation;

            public static readonly Guid PROPID_PublishedQuotation = new Guid("E71B2E0D-B904-41D8-BD5B-6A68E6B8CD49");
            public static readonly string PROPNAME_PublishedQuotation = BuildingDesignResource.C_PROPNAME_PublishedQuotation;

            #region Property Ids

            public static readonly string PROPNAME_Building = C_PROPNAME_Building;
            public static readonly Guid PROPID_Building = new Guid("A9DF89BC-4926-4D7C-8454-55B429F8E832");

            #endregion // Property Ids

            #endregion // CMF Constants


            #region EntityType Implementation

            public EntityType(CMFSystem system)
                : base(system)
            {
            }

            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                return new BuildingDesignResource(environment, args);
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
                        Id = PROPID_Building,
                        Domain = environment.Root,
                        Name = PROPNAME_Building,
                        InitialState = ObjectInitState.New,

                        Type = PropertyTypes.Simple,
                        ValueType = ValueTypes.EntityChild,
                        StorageType = PropertyStorageType.CMFStorage,
                    }.Save();

                    new Property(environment)
                    {
                        Id = PROPID_DraftQuotation,
                        Domain = environment.Root,
                        Name = PROPNAME_DraftQuotation,
                        InitialState = ObjectInitState.New,

                        Type = PropertyTypes.Simple,
                        ValueType = ValueTypes.EntityChild,
                        StorageType = PropertyStorageType.CMFStorage,

                    }.Save(new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced });

                    new Property(environment)
                    {
                        Id = PROPID_PublishedQuotation,
                        Domain = environment.Root,
                        Name = PROPNAME_PublishedQuotation,
                        InitialState = ObjectInitState.New,

                        Type = PropertyTypes.Simple,
                        ValueType = ValueTypes.EntityLink,
                        StorageType = PropertyStorageType.CMFStorage,

                    }.Save(new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced });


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

                    Title = "Building Design",
                    Description = "A building design describes the layout of a shed, which can then be costed, turned into a quote for the customer and finally managed throughout it's construction. You may create any number of building designs in a project - but only one can be progressed to construction.",

                    PropertiesList = new[] 
                    {
                        environment.Properties[PROPID_Building],
                        environment.Properties[PROPID_DraftQuotation],
                        environment.Properties[PROPID_PublishedQuotation],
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
                    PROPID_Building,
                    new SimplePropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Building",
                        Description = "Contains the building design",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                        //DefaultValue = null,
                    }
                );


                PropertySettings.SetDefaultPropertySettings(
                    PROPID_DraftQuotation,
                    new SimplePropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Draft Quotation",
                        Description = "Links to a draft quotation for this building that is editable (and not yet formalised)",
                        IsUserVisible = true,
                        IsUserEditable = false,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                        ValueSettings = new EntityValueSettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            AllowedClassName = Quotation.EntityType.CMF_CLASSNAME,
                            IsOptional = true
                        }
                    }
                );

                PropertySettings.SetDefaultPropertySettings(
                    PROPID_PublishedQuotation,
                    new SimplePropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Published Quotation",
                        Description = "Links to the quotation for this building that has been issued to the customer",
                        IsUserVisible = true,
                        IsUserEditable = false,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                        ValueSettings = new EntityValueSettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            AllowedClassName = Quotation.EntityType.CMF_CLASSNAME,
                            IsOptional = true
                        }
                    }
                );



                var recursiveSaveArgs = new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllChildren };

                var titlePropertySettings = PropertySettings.SetClassPropertySettingsOverrideAs<SimplePropertySettings>(environment, CMF_ClassId, TitledEntity.EntityType.PROPID_Title);
                titlePropertySettings.Title = "Title";
                titlePropertySettings.Description = "If preparing multiple designs you may wish to edit the title to better describe the building (e.g. \"Extra Tall with Barn Awnings\")";
                titlePropertySettings.Save(recursiveSaveArgs);

                var descriptionPropertySettings = PropertySettings.SetClassPropertySettingsOverrideAs<SimplePropertySettings>(environment, CMF_ClassId, TitledEntity.EntityType.PROPID_Description);
                descriptionPropertySettings.Title = "Description";
                descriptionPropertySettings.Description = "If are preparing multiple designs for a customer you may wish to provide a description of this design's unique features and/or why it has been prepared (e.g. \"Propvides additional headroom in main shed for tractor boom, with barn awnings for feed storage areas.\")";
                descriptionPropertySettings.Save(recursiveSaveArgs);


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

                ValueSettings.SetDefaultValueSettings(
                    PROPID_DraftQuotation,
                    new EntityValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        AllowedClassNamesList = new[]
                        {
                            Quotation.EntityType.CMF_CLASSNAME
                        }
                    }
                );
                ValueSettings.SetDefaultValueSettings(
                    PROPID_PublishedQuotation,
                    new EntityValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        AllowedClassNamesList = new[]
                        {
                            Quotation.EntityType.CMF_CLASSNAME
                        }
                    }
                );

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