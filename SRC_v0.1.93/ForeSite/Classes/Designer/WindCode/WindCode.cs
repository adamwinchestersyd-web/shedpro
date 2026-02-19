using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ForeSite.CMF.Entities.Projects;
using ForeSite.Designer.BuildingFormatting;
using ForeSite.Designer.BuildingValidation;
using ForeSite.Designer.MaterialList;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.RSCMFV1;
using Resolv.CMF.Storage;

namespace ForeSite.Designer.WindCode
{
    public class WindCode : TitledEntity
    {
        private Validator _validator;
        private Formatter _formatter;
        private MaterialListGenerator _materialListGenerator;

        #region Constructors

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
        public WindCode(CMFEnvironment environment, EntityInitArgs args = null)
            : base(environment, environment.Root.Id, EntityType.CMF_CLASSNAME, args)
        {
        }

        /// <summary>
        /// Consturctor for use by subclasses
        /// </summary>
        /// <param name="environment"></param>
        /// <param name="domainId"></param>
        /// <param name="className"></param>
        /// <param name="args"></param>
        protected WindCode(CMFEnvironment environment, Guid domainId, string className, EntityInitArgs args = null)
            : base(environment, domainId, className, args)
        {
        }

        #endregion // Constructors



        #region Public Properties

        public Validator Validator
        {
            get { return _validator ?? (_validator = DoNewValidator()); }
        }

        public Formatter Formatter
        {
            get { return _formatter ?? (_formatter = DoNewFormatter()); }
        }

        public MaterialListGenerator MaterialListGenerator
        {
            get { return _materialListGenerator ?? (_materialListGenerator = DoNewMaterialListGenerator()); }
        }

        #endregion Public Properties


        #region CMF Properties

        public WindCodeSettings Settings
        {
            get { return GetSimplePropertyValue<WindCodeSettings>(EntityType.PROPNAME_Settings, null); }
            set { SetSimplePropertyValue(EntityType.PROPNAME_Settings, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        #endregion // CMF Properties



        #region CMF Methods


        /// <summary>
        /// Initialise correct type of wind code settings for this code
        /// </summary>
        /// <returns></returns>
        protected virtual WindCodeSettings DoNewWindCodeSettings(EntityInitArgs args)
        {
            return new WindCodeSettings(this.Environment, args);
        }


        /// <summary>
        /// Initialise the appropriate type of validator for this wind code
        /// </summary>
        /// <returns></returns>
        protected virtual Validator DoNewValidator()
        {
            return new StandardValidator2010(this);
        }

        /// <summary>
        /// Initialise the appropriate type of formatter for this wind code
        /// </summary>
        /// <returns></returns>
        protected virtual Formatter DoNewFormatter()
        {
            return new StandardFormatter2010(this);
        }


        protected virtual MaterialListGenerator DoNewMaterialListGenerator()
        {
            return new StandardMaterialListGenerator2015(this);
        }


        protected override OperationResult DoInitializeNew(CMFObjectInitArgs args)
        {
            // STEP 1: Delegate to base functionality
                var result = base.DoInitializeNew(args);
                if (!result.IsSuccess())
                    return result;

            // STEP 2: Create a new WindCodeSettings child
                var settings = this.DoNewWindCodeSettings(new EntityInitArgs(ObjectInitState.New));
                this.Settings = settings;

            // RETURN: SUCCESS
            return OperationResult.Success | OperationResult.DataChanged;
        }


        protected override OperationResult DoInitializeVirtual(CMFObjectInitArgs args)
        {
            // STEP 1: Delegate to base functionality
                var result = base.DoInitializeVirtual(args);
                if (!result.IsSuccess())
                    return result;

            // STEP 2: Create a new WindCodeSettings child
                var settings = this.DoNewWindCodeSettings(new EntityInitArgs(ObjectInitState.Virtual));
                this.Settings = settings;

            // RETURN: SUCCESS
            return OperationResult.Success | OperationResult.DataChanged;
        }


        #endregion CMF Methods



        #region Entity Type Declaration

        public new class EntityType : Entity.EntityTypeBase
        {
            #region CMF Entity ID Constants

            public static readonly Guid ENTITYID_N2 = new Guid("B92E9C74-2867-4353-BB39-F46AF33186A3");
            public static readonly Guid ENTITYID_N3 = new Guid("80600FB8-A797-4E76-8F30-A109BAA012F6");
            public static readonly Guid ENTITYID_N4 = new Guid("4052F1E0-76DA-4215-B6C1-BE7293B99966");
            public static readonly Guid ENTITYID_C1 = new Guid("683EB6E7-C7F8-43B1-9A8D-E411F17F8AEB");
            public static readonly Guid ENTITYID_C2 = new Guid("42C37241-6208-4E99-9FE6-FB43FE4C81CB");

            public static readonly Guid ENTITYID_S1 = new Guid("872F56EE-59B5-48BC-A5A1-F9C3A25E4A62");
            public static readonly Guid ENTITYID_S2 = new Guid("807A71B1-EDB1-4AA9-BC4C-B8C9C52179AE");

            #endregion


            #region CMF Constants

            public const string CMF_CLASSNAME = "ForeSite.Designer.WindCode";
            public static readonly Guid CMF_CLASSID = new Guid("1298D84F-709A-4072-A875-53D5BC66A3E8");

            public const string CMF_SCHEMANAME = "ForeSite.Designer.WindCode";
            public static readonly Guid CMF_SCHEMAID = new Guid("ACFEE120-A9A8-4A69-B818-2F611C90481E");

            #region Property Ids

            public const string PROPNAME_Settings = "ForeSite.WindCode.Settings";
            public static readonly Guid PROPID_Settings = new Guid("75614546-F4C9-48D8-B68C-1435EC0142D9");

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
                return new WindCode(environment, args);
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
                        Id = PROPID_Settings,
                        Domain = environment.Root,
                        Name = PROPNAME_Settings,
                        InitialState = ObjectInitState.New,

                        Type = PropertyTypes.Simple,
                        ValueType = ValueTypes.EntityChild,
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

                        Title = "Wind Code",
                        Description = "A wind code defines engineering parameters that affect various aspects of a building design - such as the maximum allowable lengths of various parts of the building, and the sizes of framing members.",

                        PropertiesList = new[] 
                            {
                                environment.Properties[PROPID_Settings],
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
                        EntityTypeClass = typeof(WindCode.EntityType),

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
                        PROPID_Settings,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Settings",
                            Description = "Specifies engineering parameters that affect buildings constructed to this wind code, materials for use in construction and details on the makeup of sub-assembles (such as joints) in the building",
                            IsUserEditable = true,
                            IsUserVisible = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,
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
                        PROPID_Settings,
                        new EntityValueSettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            AllowedClassName = WindCodeSettings.EntityType.CMF_CLASSNAME
                        }
                    );

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeEntities(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                WindCode item;
                CMFObjectSaveArgs recursiveSaveArgs = new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced };

                new WindCode(environment)
                {
                    Id = ENTITYID_N2,
                    InitialState = ObjectInitState.New,

                    Title = "Reg A/Cat 3   (old N2 + W33)",
                    Description = "Refer to AS/NZS 1170.2 for full explanation of Regions and Categories (including a coverage map for regions). For a precise determination of the applicable region consult a structural engineer, building certifier, surveyor or the regional council. The information below is a guide only!\r\n\r\n" +
                                  "Region A covers all of Australia below latitide 30S, and inland areas north of that latitude.\r\n" +
                                  "Terrain Category 3 refers to \"Terrain with numerous closely spaced obstructions 3m to 5m high, such as areas of suburban housing\".",
                    Settings = environment.GetEntityAs<WindCodeSettings>(WindCodeSettings.EntityType.ENTITYID_N2)
                }.Save(recursiveSaveArgs);


                new WindCode(environment)
                {
                    Id = ENTITYID_N3,
                    InitialState = ObjectInitState.New,

                    Title = "Reg A/Cat 2 + Reg B/Cat 2.5   (old N3 + W41N)",
                    Description = "Refer to AS/NZS 1170.2 for full explanation of Regions and Categories (including a coverage map for regions). For a precise determination of the applicable region consult a structural engineer, building certifier, surveyor or the regional council. The information below is a guide only!\r\n\r\n" +
                                  "Region A covers all of Australia below latitide 30S, and inland areas (more than 100km from the coast) north of that latitude - except for the WA coast between latitude 25S and 20S where region A ends 150km from the coast.\r\n" +
                                  "Terrain Category 2 refers to \"Water surfaces, open terrain, grassland with few, well-scattered obstructions having heights generally from 1.5 m to 10 m.\".\r\n\r\n" +
                                  "Region B covers all coastal areas of Australia between latitides 25S and 30S (within 100km of the coast), and inland areas (between 50 and 100 km from the coast) north of latitude 25S. The WA coast between Latitude 25S and 20S is an exception, where Region B is located between 100 and 150 km of the coast.\r\n" +
                                  "Terrain Category 2.5 refers to \"Terrain with few trees, isolated obstructions such as agricultural land, cane fields or long grass, up to 600 mm high\".",
                    Settings = environment.GetEntityAs<WindCodeSettings>(WindCodeSettings.EntityType.ENTITYID_N3)
                }.Save(recursiveSaveArgs);


                new WindCode(environment)
                {
                    Id = ENTITYID_N4,
                    InitialState = ObjectInitState.New,

                    Title = "Reg B/Cat 2  (old N4 + W50N)",
                    Description = "Refer to AS/NZS 1170.2 for full explanation of Regions and Categories (including a coverage map for regions). For a precise determination of the applicable region consult a structural engineer, building certifier, surveyor or the regional council. The information below is a guide only!\r\n\r\n" +
                                  "Region B covers all coastal areas of Australia between latitides 25S and 30S (within 100km of the coast), and inland areas (between 50 and 100 km from the coast) north of latitude 25S. The WA coast between Latitude 25S and 20S is an exception, where Region B is located between 100 and 150 km of the coast.\r\n" +
                                  "Terrain Category 2 refers to \"Water surfaces, open terrain, grassland with few, well-scattered obstructions having heights generally from 1.5 m to 10 m.\".",
                    Settings = environment.GetEntityAs<WindCodeSettings>(WindCodeSettings.EntityType.ENTITYID_N4)
                }.Save(recursiveSaveArgs);


                new WindCode(environment)
                {
                    Id = ENTITYID_C1,
                    InitialState = ObjectInitState.New,

                    Title = "Reg B/Cat 2.5 + Reg C/Cat 3   (old C1 + W41C)",
                    Description = "Refer to AS/NZS 1170.2 for full explanation of Regions and Categories (including a coverage map for regions). For a precise determination of the applicable region consult a structural engineer, building certifier, surveyor or the regional council. The information below is a guide only!\r\n\r\n" +
                                  "Region B covers all coastal areas of Australia between latitides 25S and 30S, and some inland areas near the coast north of latitude 25S.\r\n" +
                                  "Terrain Category 2.5 refers to \"Terrain with few trees, isolated obstructions such as agricultural land, cane fields or long grass, up to 600 mm high\".\r\n\r\n" +

                                  "Region C covers all coastal areas of Australia (within 50km of the coast) north of latitides 25S - except for the WA coast between Latitude 25S and 20S, where it covers an inland area between 50 and 100km from the coast (Region D covers the area within 50km of the coast in that highly cylonic part of Australia).\r\n" +
                                  "Terrain Category 3 refers to \"Terrain with numerous closely spaced obstructions 3 m to 5 m high such as areas of suburban housing.\".",
                    Settings = environment.GetEntityAs<WindCodeSettings>(WindCodeSettings.EntityType.ENTITYID_C1)
                }.Save(recursiveSaveArgs);


                new WindCode(environment)
                {
                    Id = ENTITYID_C2,
                    InitialState = ObjectInitState.New,

                    Title = "Reg C/Cat 2.5   (old C2 + W50C)",
                    Description = "Refer to AS/NZS 1170.2 for full explanation of Regions and Categories (including a coverage map for regions). For a precise determination of the applicable region consult a structural engineer, building certifier, surveyor or the regional council. The information below is a guide only!\r\n\r\n" +
                                  "Region C covers all coastal areas of Australia (within 50km of the coast) north of latitides 25S - except for the WA coast between Latitude 25S and 20S, where it covers an inland area between 50 and 100km from the coast (Region D covers the area within 50km of the coast in that highly cylonic part of Australia).\r\n" +
                                  "Terrain Category 2.5 refers to \"Terrain with few trees, isolated obstructions such as agricultural land, cane fields or long grass, up to 600 mm high\"",
                    Settings = environment.GetEntityAs<WindCodeSettings>(WindCodeSettings.EntityType.ENTITYID_C2)
                }.Save(recursiveSaveArgs);


                new WindCode(environment)
                {
                    Id = ENTITYID_S1,
                    InitialState = ObjectInitState.New,

                    Title = "1.5kPa Snow Rated   (Meets or exceeds Reg C/Cat 2.5)",
                    Description = "Code to be used for buildings built above the snow line, requiring a snow rating for up to 1.5kPa ground snow load (Sg)\r\n\r\n",
                    Settings = environment.GetEntityAs<WindCodeSettings>(WindCodeSettings.EntityType.ENTITYID_S1)
                }.Save(recursiveSaveArgs);

                new WindCode(environment)
                {
                    Id = ENTITYID_S2,
                    InitialState = ObjectInitState.New,

                    Title = "3.0kPa Snow Rated   (Meets or exceeds Reg C/Cat 2.5)",
                    Description = "Code to be used for buildings built above the snow line, requiring a snow rating for up to 3.0kPa ground snow load (Sg)\r\n\r\n",
                    Settings = environment.GetEntityAs<WindCodeSettings>(WindCodeSettings.EntityType.ENTITYID_S2)
                }.Save(recursiveSaveArgs);


                return OperationResult.Success | OperationResult.DataChanged;
            }


            #endregion // Entity Storage Initialisation

            #endregion EntityType Implementation
        }

        #endregion // Entity Type Declaration


    }
}
