using System;
using Resolv.CMF;
using Resolv.CMF.Entities;
using System.Windows.Media;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.RSCMFV1;
using Resolv.CMF.Storage;
using Resolv.Extensions.System;


//using Attribute = ForeSite.Inventory.Attributes.Attribute;

namespace ForeSite.CMF.Entities.Inventory.Attributes
{
    public static class MetalFinishNames
    {
        public static readonly string ColorbondUnspecified = "Colorbond.Unspecified";

        public static readonly string ColorbondClassicCream = "Colorbond.ClassicCream";
        public static readonly string ColorbondSurfmist = "Colorbond.Surfmist";
        public static readonly string ColorbondPaperbark = "Colorbond.Paperbark";
        public static readonly string ColorbondEveningHaze = "Colorbond.EveningHaze";
        public static readonly string ColorbondShaleGrey = "Colorbond.ShaleGrey";
        public static readonly string ColorbondDune = "Colorbond.Dune";
        public static readonly string ColorbondCove = "Colorbond.Cove";
        public static readonly string ColorbondWindspray = "Colorbond.WindSpray";
        public static readonly string ColorbondPaleEucalypt = "Colorbond.PaleEucalypt";
        public static readonly string ColorbondGully = "Colorbond.Gully";
        public static readonly string ColorbondMangrove = "Colorbond.Mangrove";
        public static readonly string ColorbondWallaby = "Colorbond.Wallaby";
        public static readonly string ColorbondJasper = "Colorbond.Jasper";
        public static readonly string ColorbondManorRed = "Colorbond.ManorRed";
        public static readonly string ColorbondTerrain = "Colorbond.Terrain";
        public static readonly string ColorbondBasalt = "Colorbond.Basalt";
        public static readonly string ColorbondWoodlandGrey = "Colorbond.WoodlandGrey";
        public static readonly string ColorbondMonument = "Colorbond.Monument";
        public static readonly string ColorbondIronstone = "Colorbond.Ironstone";
        public static readonly string ColorbondCottageGreen = "Colorbond.CottageGreen";
        public static readonly string ColorbondDeepOcean = "Colorbond.DeepOcean";
        public static readonly string ColorbondNightSky = "Colorbond.NightSky";


        public static readonly string Zincalume = "Zincalume";
    }

    public static class MetalFinishIds
    {
        public static readonly Guid ColorbondUnspecified = new Guid("5797F0FB-6A64-40B5-8094-5BAF273053F3");

        public static readonly Guid ColorbondClassicCream = new Guid("35161ACC-D5D2-41AA-B189-7B79FABAB9F0");
        public static readonly Guid ColorbondSurfmist = new Guid("9BA5042A-4FC2-4FFE-98A7-614CE82D50F1");
        public static readonly Guid ColorbondPaperbark = new Guid("31D8AA39-76F0-4117-B5F2-31B3C5DA142A");
        public static readonly Guid ColorbondEveningHaze = new Guid("DCE0C09E-9A50-41CB-A0C2-D6DA935EA3EC");
        public static readonly Guid ColorbondShaleGrey = new Guid("94CA7DE8-7C5E-4E26-96C7-838C5D0C712F");
        public static readonly Guid ColorbondDune = new Guid("1F127F3E-910A-40CB-ACFF-5C6C5B494D91");
        public static readonly Guid ColorbondCove = new Guid("022126C7-C1BF-4D51-B8B9-FDF9BAD5D302");
        public static readonly Guid ColorbondWindspray = new Guid("09680686-43AE-4923-A447-EE07CCD201AF");
        public static readonly Guid ColorbondPaleEucalypt = new Guid("7261F775-9AD0-49A7-B1D0-3897D249E914");
        public static readonly Guid ColorbondGully = new Guid("929F0947-A7FA-4641-99BE-7C44FD50B4D1");
        public static readonly Guid ColorbondMangrove = new Guid("3B3E213D-D69B-4CE3-BC3E-4567EA85C167");
        public static readonly Guid ColorbondWallaby = new Guid("5677355A-B5CA-4E11-9B08-184422E19BF9");
        public static readonly Guid ColorbondJasper = new Guid("D725B05B-42EB-4C6C-81CC-B4012417EBE3");
        public static readonly Guid ColorbondManorRed = new Guid("1DEED41D-9F65-4B1D-AE65-D291F22C0058");
        public static readonly Guid ColorbondTerrain = new Guid("9D234CCD-6584-414B-9ED2-906745122B99");
        public static readonly Guid ColorbondBasalt = new Guid("CE8ADF86-A210-4CCB-B0AB-354CCF999818");
        public static readonly Guid ColorbondWoodlandGrey = new Guid("2EB092DE-AAC5-41AC-A60E-0C648C7E3829");
        public static readonly Guid ColorbondMonument = new Guid("639B8729-FC1F-46C0-9197-4E85B33B189B");
        public static readonly Guid ColorbondIronstone = new Guid("7326349B-3058-4499-AD1C-D504AFC1ADE6");
        public static readonly Guid ColorbondCottageGreen = new Guid("89B33D75-35E2-4E38-9A9C-01035996FFB7");
        public static readonly Guid ColorbondDeepOcean = new Guid("B68E7301-EF4F-4B31-9CC1-86D4484525F6");
        public static readonly Guid ColorbondNightSky = new Guid("931303FF-6A1C-4D7D-A858-AEE0F22240D3");


        public static readonly Guid Zincalume = new Guid("43359370-5F23-4219-80F0-49233A39D503");
    }


    public class MetalFinish : Attribute
    {
        public static readonly Color ErrorColor = Colors.Orange;
        public static readonly Color NullColor = Colors.DeepPink;


        #region Instance Members

        #region Constants

        // TODO: Replace this with real data
        

        #endregion

        #region Field Declarations
        #endregion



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
        public MetalFinish(CMFEnvironment environment, EntityInitArgs args = null) 
            : base(environment, environment.Root.Id, EntityType.CMF_CLASSNAME, args)
        {
        }

        #endregion // Constructors


        public Color DisplayColor
        {
            get
            {
                if (String.IsNullOrEmpty(this.Color))
                    return NullColor;
                
                // ReSharper disable PossibleNullReferenceException
                return (Color)(ColorConverter.ConvertFromString(this.Color));
                // ReSharper restore PossibleNullReferenceException
            }
        }


        #region CMF

        public string Color
        {
            get { return this.GetSimplePropertyValue<string>(EntityType.PROPNAME_Color, "", true); }
            set { this.SetSimplePropertyValue(EntityType.PROPNAME_Color, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public MetalFinishType MetalFinishType
        {
            get { return this.GetSimplePropertyValue<MetalFinishType>(EntityType.PROPNAME_MetalFinishType, (MetalFinishType)null); }
            set { this.SetSimplePropertyValue(EntityType.PROPNAME_MetalFinishType, value, PropertySetArgs.SystemSpecifiedValue); }
        }



        #endregion

        #endregion // Instance Members

        #region Static Helpers

        /// <summary>
        /// Returns or initialises a new "Default" metal finish, which can be used to 
        /// represent an inherited value
        /// </summary>
        /// <param name="cachedDefaultInstance"></param>
        /// <param name="environment"></param>
        /// <param name="defaultId"></param>
        /// <param name="inheritedValue"></param>
        /// <param name="titleTemplate"></param>
        /// <param name="forceRefresh">Updates the result with details from the inherited object</param>
        /// <returns></returns>
        public static MetalFinish GetDefaultMetalFinish(ref MetalFinish cachedDefaultInstance, CMFEnvironment environment, Guid defaultId, MetalFinish inheritedValue, string titleTemplate = "Default ({0})", bool forceRefresh = false)
        {
            if (cachedDefaultInstance == null || forceRefresh)
            {
                if (cachedDefaultInstance == null)
                {
                    cachedDefaultInstance = new MetalFinish(environment)
                    {
                        Id = defaultId,
                        InitialState = ObjectInitState.Virtual,
                    };                    
                }

                cachedDefaultInstance.Color = inheritedValue != null ? inheritedValue.Color : "#FFFF00";
                cachedDefaultInstance.Title = string.Format(titleTemplate, inheritedValue != null ? inheritedValue.Title : "None Selected");
            }


            return cachedDefaultInstance;
        }



        public static Color GetDisplayColor(MetalFinish finish)
        {
            return GetDisplayColor(finish, NullColor, ErrorColor);
        }

        public static Color GetDisplayColor(MetalFinish finish, Color nullColor, Color errorColor)
        {
            if (finish == null)
            {
                return nullColor;
            }

            object resultColor = null;
            try
            {
                resultColor = ColorConverter.ConvertFromString(finish.Color);
            }
            catch { }

            if (resultColor != null && resultColor is Color)
            {
                return (Color) resultColor;
            }

            return errorColor;
        }

        #endregion // Static Helpers


        #region Entity Type Definition

        public new class EntityType : EntityTypeBase
        {
            #region CMF Constants

            public static readonly string  CMF_CLASSNAME = "ForeSite.Inventory.Attribute.MetalFinish";
            public static readonly Guid CMF_CLASSID = new Guid("1FB12982-722C-4CB8-8987-D0451C38329A");
            public static readonly Guid CMF_SCHEMAID = new Guid("01536895-73D5-4A23-87F6-4EA540D449FE");

            public static readonly string PROPNAME_Color = "ForeSite.MetalFinish.Color";
            public static readonly Guid PROPID_Color = new Guid("C11ED26B-C26E-4A13-9FDA-8DBA39DD22AA");

            public static readonly string PROPNAME_MetalFinishType = "ForeSite.MetalFinish.Type";
            public static readonly Guid PROPID_MetalFinishType = new Guid("27344A7E-BEF4-42F7-9453-0553E4195058");

            #endregion



            #region EntityType Implementation

            public EntityType(CMFSystem system)
                : base(system)
            {
            }


			protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
			{
                return new MetalFinish(environment, args);
			}

			protected override string DoGetDefaultClassName()
			{
				return CMF_CLASSNAME;
			}


			#region Entity Storage Initialisation

			protected override OperationResult DoInitializeStorageProperties(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
			{
				// STEP 1: Create new objects
                //Property colorProperty = Property.NewProperty(
                //    environment,
                //    MetalFinish.EntityType.PROPID_Color,
                //    environment.Root, MetalFinish.EntityType.PROPNAME_Color,
                //    SimplePropertyType.Instance, StringValueType.Instance,
                //    PropertyScope.Entity, PropertyStorageType.CMFStorage, "",
                //      new SimplePropertySettings(environment)
                //      {
                //          InitialState = ObjectInitState.New,
                //          Title = "Colour",
                //          Description = "The colour of the finish. This is used when rendering parts that use this finish.",
                //          IsUserVisible = true,
                //          IsUserEditable = true,
                //          IsReadOnly = false,
                //          IsOptional = false,
                //          IsGroupSettable = true,
                //          ValueSettings = null,
                //          DisplaySuggestion = PropertyDisplaySuggestion.ComboBox
                //      },
                //    true
                //);

                //new Property(environment)
                //{
                //    Id = PROPID_Color,
                //    Domain = environment.Root,
                //    Name = PROPNAME_Color,
                //    InitialState = ObjectInitState.New,

                //    Type = PropertyTypes.Simple,
                //    ValueType = ValueTypes.String,
                //    StorageType = PropertyStorageType.CMFStorage,
                //}.Save();

					//new Property(environment)
					//{
					//    Id = PROPID_MyEntityProperty,
					//    Domain = environment.Root,
					//    Name = PROPNAME_MyEntityProperty,
					//    InitialState = ObjectInitState.New,

					//    Type = OrderedChildEntityPropertyType.Instance,
					//    ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.EntityLink,
					//    StorageType = PropertyStorageType.CMFStorage,
					//}.Save();

				// RETURN: SUCCESS
				//return OperationResult.Success | OperationResult.DataChanged;
				return OperationResult.Success;
			}

			protected override OperationResult DoInitializeStorageSchemata(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
			{
				// STEP 1: Create new objects
					//new Resolv.CMF.Schema.Schema(environment)
					//{
					//    Id = CMF_SchemaId,
					//    Domain = environment.Root,
					//    Name = CMF_SchemaName,
					//    InitialState = ObjectInitState.New,

					//    Title = "xxx_Title_xxx",
					//    Description = "",

					//    PropertiesList = new[] 
					//                    {
					//                        environment.Properties[PROPID_MyFloatProperty],
					//                        environment.Properties[PROPID_MyEntityProperty],
					//                    }
					//}.Save();

				// RETURN: SUCCESS
				//return OperationResult.Success | OperationResult.DataChanged;
				return OperationResult.Success;
			}

			protected override OperationResult DoInitializeStorageClasses(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
			{
				// STEP 1: Create new objects
					//new Class(environment)
					//{
					//    Id = CMF_ClassId,
					//    Domain = environment.Root,
					//    Name = CMF_ClassName,
					//    InitialState = ObjectInitState.New,

					//    BaseId = Entity.EntityType.CMF_CLASSID,

					//    Title = schema.Title,
					//    Description = schema.Description,
					//    EntityTypeClass = typeof(MyEntity.EntityType),

					//    SchemataList = new[]
					//                    {
					//                        environment.Schemata[CMF_SchemaId],
					//                    }
					//}.Save(new CMFObjectSaveArgs { Depth = ObjectTreeDepth.AllReferenced });

				// RETURN: SUCCESS
				//return OperationResult.Success | OperationResult.DataChanged;
				return OperationResult.Success;
			}

			protected override OperationResult DoInitializeStoragePropertySettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
			{
				// STEP 1: Create new objects
					//PropertySettings.SetDefaultPropertySettings(
					//    PROPID_MyFloatProperty,
					//    new SimplePropertySettings(environment)
					//    {
					//        InitialState = ObjectInitState.New,
					//        Title = "xxx_Title_xxx",
					//        Description = "xxx_Description_xxx",
					//        IsUserVisible = true,
					//        IsUserEditable = true,
					//        IsReadOnly = false,
					//        IsGroupSettable = true,
					//        DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
					//        //DefaultValue = null,
					//    }
					//);

					//PropertySettings.SetDefaultPropertySettings(
					//    PROPID_MyEntityProperty,
					//    new CollectionPropertySettings(environment)
					//    {
					//        InitialState = ObjectInitState.New,
					//        Title = "xxx_Title_xxx",
					//        Description = "xxx_Description_xxx",
					//        IsUserVisible = true,
					//        IsUserEditable = true,
					//        IsReadOnly = false,
					//        IsGroupSettable = false,
					//        DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
					//        MinimumItems = 1,
					//        MaximumItems = 10,
					//        //DefaultValue = null,
					//    }
					//);

				// RETURN: SUCCESS
				//return OperationResult.Success | OperationResult.DataChanged;
				return OperationResult.Success;
			}

			protected override OperationResult DoInitializeStorageValueSettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
			{
				// STEP 1: Create new objects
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
					//                {
					//                    MyOtherEntity.EntityType.CMF_CLASSNAME
					//                }
					//    }
					//);

				// RETURN: SUCCESS
				//return OperationResult.Success | OperationResult.DataChanged;
				return OperationResult.Success;
			}

            protected override OperationResult DoInitializeEntities(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                var zincAlumeType = environment.GetEntityAs<MetalFinishType>(MetalFinishType.ZincAlumeId);
                var colorbondType = environment.GetEntityAs<MetalFinishType>(MetalFinishType.ColorbondId);

                // STEP 4: TEMP CODE: Initialise list of objects
                    new MetalFinish(environment)
                    {
                        Id = MetalFinishIds.ColorbondUnspecified,
                        Name = MetalFinishNames.ColorbondUnspecified,
                        InitialState = ObjectInitState.New,
                        Title = "Colorbond - UNSPECIFIED COLOUR",
                        Description = "Colorbond finish, in a colour to be determined later. Please specify a colour before ordering parts.",
                        Code = "CB-UNSPECIFIED",
                        Color = "#FFFF00",
                        MetalFinishType = colorbondType,
                    }.Save();

                    new MetalFinish(environment)
                    {
                        Id = MetalFinishIds.ColorbondBasalt,
                        Name = MetalFinishNames.ColorbondBasalt,
                        InitialState = ObjectInitState.New,
                        Title = "Colorbond - Basalt",
                        Description = "",
                        Code = "CB-Basalt",
                        Color = "#6D6C6E",
                        MetalFinishType = colorbondType,
                    }.Save();

                    new MetalFinish(environment)
                    {
                        Id = MetalFinishIds.ColorbondClassicCream,
                        Name = MetalFinishNames.ColorbondClassicCream,
                        InitialState = ObjectInitState.New,
                        Title = "Colorbond - Classic Cream",
                        Description = "",
                        Code = "CB-ClassicCream",
                        Color = "#E9DCB8",
                        MetalFinishType = colorbondType,
                    }.Save();


                    new MetalFinish(environment)
                    {
                        Id = MetalFinishIds.ColorbondCottageGreen,
                        Name = MetalFinishNames.ColorbondCottageGreen,
                        InitialState = ObjectInitState.New,
                        Title = "Colorbond - Cottage Green",
                        Description = "",
                        Code = "CB-CottageGreen",
                        Color = "#304C3C",
                        MetalFinishType = colorbondType,
                    }.Save();


                    new MetalFinish(environment)
                    {
                        Id = MetalFinishIds.ColorbondCove,
                        Name = MetalFinishNames.ColorbondCove,
                        InitialState = ObjectInitState.New,
                        Title = "Colorbond - Cove",
                        Description = "",
                        Code = "CB-Cove",
                        Color = "#A59F8A",
                        MetalFinishType = colorbondType,
                    }.Save();

                    new MetalFinish(environment)
                    {
                        Id = MetalFinishIds.ColorbondDeepOcean,
                        Name = MetalFinishNames.ColorbondDeepOcean,
                        InitialState = ObjectInitState.New,
                        Title = "Colorbond - Deep Ocean",
                        Description = "",
                        Code = "CB-DeepOcean",
                        Color = "#364152",
                        MetalFinishType = colorbondType,
                    }.Save();


                    new MetalFinish(environment)
                    {
                        Id = MetalFinishIds.ColorbondDune,
                        Name = MetalFinishNames.ColorbondDune,
                        InitialState = ObjectInitState.New,
                        Title = "Colorbond - Dune",
                        Description = "",
                        Code = "CB-Dune",
                        Color = "#B1ADA3",
                        MetalFinishType = colorbondType,
                    }.Save();

                    new MetalFinish(environment)
                    {
                        Id = MetalFinishIds.ColorbondEveningHaze,
                        Name = MetalFinishNames.ColorbondEveningHaze,
                        InitialState = ObjectInitState.New,
                        Title = "Colorbond - Evening Haze",
                        Description = "",
                        Code = "CB-EveningHaze",
                        Color = "#C5C2AA",
                        MetalFinishType = colorbondType,
                    }.Save();

                    new MetalFinish(environment)
                    {
                        Id = MetalFinishIds.ColorbondGully,
                        Name = MetalFinishNames.ColorbondGully,
                        InitialState = ObjectInitState.New,
                        Title = "Colorbond - Gully",
                        Description = "",
                        Code = "CB-Gully",
                        Color = "#857E73",
                        MetalFinishType = colorbondType,
                    }.Save();

                    new MetalFinish(environment)
                    {
                        Id = MetalFinishIds.ColorbondIronstone,
                        Name = MetalFinishNames.ColorbondIronstone,
                        InitialState = ObjectInitState.New,
                        Title = "Colorbond - Ironstone",
                        Description = "",
                        Code = "CB-Ironstone",
                        Color = "#3E434C",
                        MetalFinishType = colorbondType,
                    }.Save();

                    new MetalFinish(environment)
                    {
                        Id = MetalFinishIds.ColorbondJasper,
                        Name = MetalFinishNames.ColorbondJasper,
                        InitialState = ObjectInitState.New,
                        Title = "Colorbond - Jasper",
                        Description = "",
                        Code = "CB-Jasper",
                        Color = "#6C6153",
                        MetalFinishType = colorbondType,
                    }.Save();

                    new MetalFinish(environment)
                    {
                        Id = MetalFinishIds.ColorbondMangrove,
                        Name = MetalFinishNames.ColorbondMangrove,
                        InitialState = ObjectInitState.New,
                        Title = "Colorbond - Mangrove",
                        Description = "",
                        Code = "CB-Mangrove",
                        Color = "#737562",
                        MetalFinishType = colorbondType,
                    }.Save();

                    new MetalFinish(environment)
                    {
                        Id = MetalFinishIds.ColorbondManorRed,
                        Name = MetalFinishNames.ColorbondManorRed,
                        InitialState = ObjectInitState.New,
                        Title = "Colorbond - Manor Red",
                        Description = "",
                        Code = "CB-ManorRed",
                        Color = "#5E1D0E",
                        MetalFinishType = colorbondType,
                    }.Save();

                    new MetalFinish(environment)
                    {
                        Id = MetalFinishIds.ColorbondMonument,
                        Name = MetalFinishNames.ColorbondMonument,
                        InitialState = ObjectInitState.New,
                        Title = "Colorbond - Monument",
                        Description = "",
                        Code = "CB-Monument",
                        Color = "#323233",
                        MetalFinishType = colorbondType,
                    }.Save();

                    new MetalFinish(environment)
                    {
                        Id = MetalFinishIds.ColorbondNightSky,
                        Name = MetalFinishNames.ColorbondNightSky,
                        InitialState = ObjectInitState.New,
                        Title = "Colorbond - NightSky",
                        Description = "",
                        Code = "CB-NightSky",
                        Color = "#000000",
                        MetalFinishType = colorbondType,
                    }.Save();

                    new MetalFinish(environment)
                    {
                        Id = MetalFinishIds.ColorbondPaleEucalypt,
                        Name = MetalFinishNames.ColorbondPaleEucalypt,
                        InitialState = ObjectInitState.New,
                        Title = "Colorbond - Pale Eucalypt",
                        Description = "",
                        Code = "CB-PaleEucalypt",
                        Color = "#7C846A",
                        MetalFinishType = colorbondType,
                    }.Save();


                    new MetalFinish(environment)
                    {
                        Id = MetalFinishIds.ColorbondPaperbark,
                        Name = MetalFinishNames.ColorbondPaperbark,
                        InitialState = ObjectInitState.New,
                        Title = "Colorbond - Paperbark",
                        Description = "",
                        Code = "CB-Paperbark",
                        Color = "#CABFA4",
                        MetalFinishType = colorbondType,
                    }.Save();

                    new MetalFinish(environment)
                    {
                        Id = MetalFinishIds.ColorbondShaleGrey,
                        Name = MetalFinishNames.ColorbondShaleGrey,
                        InitialState = ObjectInitState.New,
                        Title = "Colorbond - ShaleGrey",
                        Description = "",
                        Code = "CB-ShaleGrey",
                        Color = "#BDBFBA",
                        MetalFinishType = colorbondType,
                    }.Save();

                    new MetalFinish(environment)
                    {
                        Id = MetalFinishIds.ColorbondSurfmist,
                        Name = MetalFinishNames.ColorbondSurfmist,
                        InitialState = ObjectInitState.New,
                        Title = "Colorbond - Surfmist",
                        Description = "",
                        Code = "CB-Surfmist",
                        Color = "#E4E2D5",
                        MetalFinishType = colorbondType,
                    }.Save();

                    new MetalFinish(environment)
                    {
                        Id = MetalFinishIds.ColorbondTerrain,
                        Name = MetalFinishNames.ColorbondTerrain,
                        InitialState = ObjectInitState.New,
                        Title = "Colorbond - Terrain",
                        Description = "",
                        Code = "CB-Terrain",
                        Color = "#67432E",
                        MetalFinishType = colorbondType,
                    }.Save();

                    new MetalFinish(environment)
                    {
                        Id = MetalFinishIds.ColorbondWallaby,
                        Name = MetalFinishNames.ColorbondWallaby,
                        InitialState = ObjectInitState.New,
                        Title = "Colorbond - Wallaby",
                        Description = "",
                        Code = "CB-Wallaby",
                        Color = "#7F7C78",
                        MetalFinishType = colorbondType,
                    }.Save();

                    new MetalFinish(environment)
                    {
                        Id = MetalFinishIds.ColorbondWindspray,
                        Name = MetalFinishNames.ColorbondWindspray,
                        InitialState = ObjectInitState.New,
                        Title = "Colorbond - Windspray",
                        Description = "",
                        Code = "CB-Windspray",
                        Color = "#888B8A",
                        MetalFinishType = colorbondType,
                    }.Save();

                    new MetalFinish(environment)
                    {
                        Id = MetalFinishIds.ColorbondWoodlandGrey,
                        Name = MetalFinishNames.ColorbondWoodlandGrey,
                        InitialState = ObjectInitState.New,
                        Title = "Colorbond - Woodland Grey",
                        Description = "",
                        Code = "CB-WoodlandGrey",
                        Color = "#4B4C46",
                        MetalFinishType = colorbondType,
                    }.Save();



                    new MetalFinish(environment)
                    {
                        Id = MetalFinishIds.Zincalume,
                        Name = MetalFinishNames.Zincalume,
                        InitialState = ObjectInitState.New,
                        Title = "ZincAlume",
                        Description = "Unpainted Zinc-Alum Finish",
                        Code = "ZA",
                        Color = "#D3D3D3",
                        MetalFinishType = zincAlumeType,
                    }.Save();
                
                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

			#endregion // Entity Storage Initialisation

            #endregion EntityType Implementation
        }

        #endregion // Entity Type Definition


    }
}
