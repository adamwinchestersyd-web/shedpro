using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using ForeSite.CMF.Entities.Inventory.Parts.Hardware;
using ForeSite.Designer.MaterialList;
using Resolv.CMF;
using Resolv.CMF.AccessControl;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.DataTypes;
using Resolv.CMF.Schema.RSCMFV1;
using Resolv.CMF.Storage;

namespace ForeSite.CMF.Entities.Inventory.Parts.LinearMetal
{
    public class Guttering : Flashing
    {
        protected const string C_PROPNAME_ProfileDepthFront = "Guttering.ProfileDepthFront";


        protected const string C_PROPNAME_BracketFrequency = "Guttering.BracketFrequency";
        protected const string C_PROPNAME_BracketPart = "Guttering.BracketPart";
        protected const string C_PROPNAME_EndCapPart = "Guttering.EndCapPart";


        public static readonly Guid QuadLoFrontId_Unused = new Guid("99691386-92FA-4631-A803-10D96D5DC182");
        public static readonly Guid QuadHiFrontId = new Guid("8CB12701-0078-41D2-9CCA-44BC733C2809");
        public static readonly Guid MPatternId = new Guid("14A67AA5-05EE-42E2-B74A-C648EA647194");


        #region Constructors

        /// <summary>
        /// Instantiate a new C-Section Part, using the default Entity class (if no other class 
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
        public Guttering(CMFEnvironment environment, EntityInitArgs args = null)
            : base(environment, environment.Root.Id, EntityType.CMF_ClassName, args)
        {
        }


        protected Guttering(CMFEnvironment environment, Guid domainId, string className, EntityInitArgs args = null)
            : base(environment, domainId, className, args)
        {
        }

        #endregion // Constructors



        public double ProfileDepthFront
        {
            get { return GetSimplePropertyValue(C_PROPNAME_ProfileDepthFront, 0.0); }
            set { SetSimplePropertyValue(C_PROPNAME_ProfileDepthFront, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public double ProfileDepthRear
        {
            get { return this.ProfileDepth; }
            set { this.ProfileDepth = value; }
        }


        public Part BracketPart
        {
            get { return GetSimplePropertyValue(C_PROPNAME_BracketPart, (Part)null); }
            set { SetSimplePropertyValue(C_PROPNAME_BracketPart, value, PropertySetArgs.SystemSpecifiedValue); }
        }


        /// <summary>
        /// Specifies the maximum allowable distance (in millimetres) between brackets
        /// </summary>
        public int BracketFrequency
        {
            get { return GetSimplePropertyValue(C_PROPNAME_BracketFrequency, 0); }
            set { SetSimplePropertyValue(C_PROPNAME_BracketFrequency, value, PropertySetArgs.SystemSpecifiedValue); }
        }


        public Part EndCapPart
        {
            get { return GetSimplePropertyValue(C_PROPNAME_EndCapPart, (Part)null); }
            set { SetSimplePropertyValue(C_PROPNAME_EndCapPart, value, PropertySetArgs.SystemSpecifiedValue); }
        }



        #region Entity Type Declaration

        public new class EntityType : Entity.EntityTypeBase
        {
            #region CMF Constants

            public const string CMF_ClassName = "ForeSite.Inventory.Guttering";

            public static readonly Guid CMF_ClassId = new Guid("CB34A3A8-29E7-4FB9-A6C1-943AB315A05E");
            public static readonly Guid CMF_SchemaId = new Guid("6D38643C-6491-4ED8-A58E-E814252F7C35");

            public static readonly string PROPNAME_ProfileDepthFront = C_PROPNAME_ProfileDepthFront;
            public static readonly Guid PROPID_ProfileDepthFront = new Guid("828B8F1F-26FC-4B25-B81E-D5B46BF9BC34");

            public static readonly string PROPNAME_BracketPart = C_PROPNAME_BracketPart;
            public static readonly Guid PROPID_BracketPart = new Guid("4FE7F418-4974-4B7D-8C2A-04A841DC90C5");

            public static readonly string PROPNAME_BracketFrequency = C_PROPNAME_BracketFrequency;
            public static readonly Guid PROPID_BracketFrequency = new Guid("425A7ADA-03F1-483A-81D4-ED84812F35FA");

            public static readonly string PROPNAME_EndCapPart = C_PROPNAME_EndCapPart;
            public static readonly Guid PROPID_EndCapPart = new Guid("DDBB86EC-899B-4F15-B6BD-279288166599");

            #endregion


            #region EntityType Implementation

            public EntityType(CMFSystem system)
                : base(system)
            {
            }

            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                return new Guttering(environment, args);
            }

            protected override string DoGetDefaultClassName()
            {
                return CMF_ClassName;
            }

            #region Entity Storage Initialisation

            protected override OperationResult DoInitializeStorageProperties(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                new Property(environment)
                {
                    Id = PROPID_ProfileDepthFront,
                    Domain = environment.Root,
                    Name = PROPNAME_ProfileDepthFront,
                    InitialState = ObjectInitState.New,

                    Type = PropertyTypes.Simple,
                    ValueType = ValueTypes.Float,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();

                new Property(environment)
                {
                    Id = PROPID_BracketPart,
                    Domain = environment.Root,
                    Name = PROPNAME_BracketPart,
                    InitialState = ObjectInitState.New,

                    Type = PropertyTypes.Simple,
                    ValueType = ValueTypes.EntityLink,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();

                new Property(environment)
                {
                    Id = PROPID_BracketFrequency,
                    Domain = environment.Root,
                    Name = PROPNAME_BracketFrequency,
                    InitialState = ObjectInitState.New,

                    Type = PropertyTypes.Simple,
                    ValueType = ValueTypes.Integer,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();

                new Property(environment)
                {
                    Id = PROPID_EndCapPart,
                    Domain = environment.Root,
                    Name = PROPNAME_EndCapPart,
                    InitialState = ObjectInitState.New,

                    Type = PropertyTypes.Simple,
                    ValueType = ValueTypes.EntityLink,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageSchemata(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                // STEP 2: Create new objects
                    new Resolv.CMF.Schema.Schema(environment)
                    {
                        Id = CMF_SchemaId,
                        Domain = environment.Root,
                        Name = CMF_ClassName,
                        InitialState = ObjectInitState.New,

                        Title = "Guttering",
                        Description = "Commmon properties relating to all gutters",

                        PropertiesList = new[] 
                        {
                            environment.Properties[PROPID_ProfileDepthFront],
                            environment.Properties[PROPID_BracketPart],
                            environment.Properties[PROPID_BracketFrequency],
                            environment.Properties[PROPID_EndCapPart],
                        }
                    }.Save();

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageClasses(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                    var schema = environment.Schemata[CMF_SchemaId];

                // STEP 2: Get reference to base class
                    //var baseClass = environment.Classes[LinearMetal.EntityType.CMF_CLASSID];

                // STEP 2: Create new objects
                    new Class(environment)
                    {
                        Id = CMF_ClassId,
                        Domain = environment.Root,
                        Name = CMF_ClassName,
                        InitialState = ObjectInitState.New,

                        BaseId = Flashing.EntityType.CMF_ClassId,

                        Title = "Guttering",
                        Description = "Generic Gutter Part",
                        EntityTypeClass = typeof(EntityType),
                        IsAbstract = false,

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
                PropertySettings.SetDefaultPropertySettings(
                    PROPID_ProfileDepthFront,
                    new SimplePropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Profile Depth - Front (mm)",
                        Description = "Specifies the depth of the front (outward facing) face of the gutter",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                        //DefaultValue = null,
                    }
                );


                PropertySettings.SetClassPropertySettings(
                    environment,
                    CMF_ClassId,
                    LinearMetal.EntityType.PROPID_ProfileBreadth,
                    new SimplePropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Profile Depth - Rear (mm)",
                        Description = "Specifies the depth of the main body/rear face of the gutter: i.e. the face that attaches to the eave",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                        //DefaultValue = null,
                    }
                );


                PropertySettings.SetClassPropertySettings(
                    environment,
                    CMF_ClassId,
                    LinearMetal.EntityType.PROPID_ProfileBreadth,
                    new SimplePropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Profile Breadth (mm)",
                        Description = "Specifies the breadth of the gutter (i.e. from front to back edge)",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                        //DefaultValue = null,
                    }
                );



                PropertySettings.SetDefaultPropertySettings(
                    PROPID_BracketPart,
                    new SimplePropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Bracket Part",
                        Description = "Specifies the type of gutter bracket to be used to fix this gutter to the fascia of the building.",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                        //DefaultValue = null,
                    }
                );

                PropertySettings.SetDefaultPropertySettings(
                    PROPID_BracketFrequency,
                    new SimplePropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Bracket Frequency (mm)",
                        Description = "Specifies the maximum distance between two brackets along the length of the gutter. A bracket will always be included for each end of the gutter, however how many brackets are placed between the two end brackets will depend on this maximum distance, expressed as whole millimetres",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                        //DefaultValue = null,
                    }
                );

                PropertySettings.SetDefaultPropertySettings(
                    PROPID_EndCapPart,
                    new SimplePropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "End Cap Part",
                        Description = "Specifies the type of end cap to be used at the ends of this gutter",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                        //DefaultValue = null,
                    }
                );



                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageValueSettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                ValueSettings.SetDefaultValueSettings(
                    PROPID_ProfileDepthFront,
                    new NumericValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        AllowedRange = new NumericRange(ComparisonOperator.GTE, 0, ComparisonOperator.LTE, 400.0)
                    }
                );

                ValueSettings.SetClassValueSettings(
                    environment,
                    CMF_ClassId,
                    LinearMetal.EntityType.PROPID_ProfileDepth,
                    new NumericValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        AllowedRange = new NumericRange(ComparisonOperator.GTE, 0, ComparisonOperator.LTE, 400.0)
                    }
                );

                ValueSettings.SetClassValueSettings(
                    environment,
                    CMF_ClassId,
                    LinearMetal.EntityType.PROPID_ProfileBreadth,
                    new NumericValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        AllowedRange = new NumericRange(ComparisonOperator.GTE, 0, ComparisonOperator.LTE, 400.0)
                    }
                );

                ValueSettings.SetDefaultValueSettings(
                    PROPID_BracketPart,
                    new EntityValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        AllowedClassName = Part.EntityType.CMF_CLASSNAME,
                        IsOptional = false
                    }
                );


                ValueSettings.SetDefaultValueSettings(
                    PROPID_BracketFrequency,
                    new NumericValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        AllowedRange = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.NONE, 0.0),
                        IsOptional = false
                    }
                );

                ValueSettings.SetDefaultValueSettings(
                    PROPID_EndCapPart,
                    new EntityValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        AllowedClassName = Part.EntityType.CMF_CLASSNAME,
                        IsOptional = true
                    }
                );


                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeEntities(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                var recursiveSaveArgs = new CMFObjectSaveArgs() {Depth = ObjectTreeDepth.AllReferenced};


                new Guttering(environment)
                {
                    Id = Guttering.QuadHiFrontId,
                    InitialState = ObjectInitState.New,
                    PricingModel = PricingModel.Length,

                    PartNumber = "GUTTER-QUAD-HI",
                    PartTitle = "Quad, Hi-Front Gutter",
                    Description = "Classic design rounded gutter with high front to obscure roofline for a more attractive finish",
                    ProfileBreadth = 115.0,
                    ProfileDepthRear = 65.0,        // Stramit 57
                    ProfileDepthFront = 90.0,       // Stramit 89
                    LengthMax = 8000.0,

                    BracketPart = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_QuadHiGutterBracket),
                    BracketFrequency = 1000,
                    EndCapPart = environment.GetEntityAs<Part>(Flashing.EntityType.ENTITYID_QuadHiEndStop),

                }.Save(recursiveSaveArgs);

                new Guttering(environment)
                {
                    Id = Guttering.QuadLoFrontId_Unused,
                    InitialState = ObjectInitState.New,
                    PricingModel = PricingModel.Length,

                    PartNumber = "GUTTER-QUAD-LO",
                    PartTitle = "Quad, Lo-Front Gutter",
                    Description = "Classic design rounded gutter with traditional low front for compatibility with older gutters",
                    ProfileBreadth = 115.0,
                    ProfileDepthRear = 65.0,
                    ProfileDepthFront = 70.0,
                    LengthMax = 8000.0,

                    BracketPart = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_QuadLoGutterBracket_Unused),
                    BracketFrequency = 1000,
                    EndCapPart = environment.GetEntityAs<Part>(Flashing.EntityType.ENTITYID_QuadLoEndStop_Unused),
                }.Save(recursiveSaveArgs);

                new Guttering(environment)
                {
                    Id = Guttering.MPatternId,
                    InitialState = ObjectInitState.New,
                    PricingModel = PricingModel.Length,

                    PartNumber = "GUTTER-TRIMLINE",
                    PartTitle = "Trimline Gutter",
                    Description = "Square profile gutter with concealed fixings",
                    ProfileBreadth = 124.0,         // Stramit M-Pattern 123
                    ProfileDepthRear = 73.0,        // Stramit M-Pattern is 85
                    ProfileDepthFront = 117.0,      // Stramit M Pattern is 140
                    LengthMax = 8000.0,

                    BracketPart = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_TrimlineGutterBracket),
                    BracketFrequency = 1000,
                    EndCapPart = environment.GetEntityAs<Part>(Flashing.EntityType.ENTITYID_TrimlineEndStop),
                }.Save(recursiveSaveArgs);

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            #endregion // Entity Storage Initialisation

            #endregion EntityType Implementation


        }


        #endregion
    }
}
