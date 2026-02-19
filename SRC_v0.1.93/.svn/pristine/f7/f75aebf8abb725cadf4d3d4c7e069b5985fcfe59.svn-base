using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using ForeSite.CMF.Entities.Inventory.Parts.Hardware;
using ForeSite.CMF.Entities.Inventory.Parts.LinearMetal;
using ForeSite.CMF.Entities.Inventory.SupplierParts;
using ForeSite.Designer.MaterialList;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.DataTypes;
using Resolv.CMF.Storage;

namespace ForeSite.CMF.Entities.Inventory.Parts.SheetMetal
{
    public class SheetMetal : Part
    {
        #region CMF Constants

        protected const string PROPNAME_PanWidth = "SheetMetal.ProfilePanWidth";
        protected const string PROPNAME_RibWidth = "SheetMetal.ProfileRibWidth";
        protected const string PROPNAME_RibDepth = "SheetMetal.ProfileRibDepth";

        protected const string PROPNAME_SheetWidth = "SheetMetal.SheetWidth";
        protected const string PROPNAME_SheetCoverage = "SheetMetal.SheetCoverage";

        protected const string PROPNAME_Thickness = "SheetMetal.Thickness";

        #endregion // CMF Constants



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
        public SheetMetal(CMFEnvironment environment, EntityInitArgs args = null)
            : base(environment, environment.Root.Id, EntityType.CMF_CLASSNAME, args)
        {
        }

        protected SheetMetal(CMFEnvironment environment, Guid domainId, string className, EntityInitArgs args = null)
            : base(environment, domainId, className, args)
        {
        }

        #endregion // Constructors




        #region Part Implementation

        /// <summary>
        /// Gets the supplier part classes which may override this one. This is used by the 
        /// UI to instantiate the correct type of supplier part/part variations for parts 
        /// of this type.
        /// </summary>
        public override IList<Class> SupplierPartClasses
        {
            get { return new Class[] { this.Environment.Classes[GenericSupplierPart.EntityType.CMF_CLASSID] }; }
        }

        /// <summary>
        /// Gets the relationship between this part definition and supplier part implementations.
        /// </summary>
        public override SupplierPartRelationship SupplierPartRelationship
        {
            get { return SupplierPartRelationship.OneToOne; }
        }

        protected override PartUsage DoNewPartUsage(CMFEnvironment environment)
        {
            return new SheetMetalPartUsage(environment);
        }

        protected override Class DoGetSupplierPartClass(CMFEnvironment environment)
        {
            return environment.Classes[GenericSupplierPart.EntityType.CMF_CLASSID];
        }

        #endregion // Part Implementation




        #region CMF Properties

        public double PanWidth
        {
            get { return GetSimplePropertyValue(PROPNAME_PanWidth, 0.0); }
            set { SetSimplePropertyValue(PROPNAME_PanWidth, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public double RibWidth
        {
            get { return GetSimplePropertyValue(PROPNAME_RibWidth, 0.0); }
            set { SetSimplePropertyValue(PROPNAME_RibWidth, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public double RibDepth
        {
            get { return GetSimplePropertyValue(PROPNAME_RibDepth, 0.0); }
            set { SetSimplePropertyValue(PROPNAME_RibDepth, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public double Thickness
        {
            get { return GetSimplePropertyValue(PROPNAME_Thickness, 0.0); }
            set { SetSimplePropertyValue(PROPNAME_Thickness, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public double SheetWidth
        {
            get { return GetSimplePropertyValue(PROPNAME_SheetWidth, 0.0); }
            set { SetSimplePropertyValue(PROPNAME_SheetWidth, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public double SheetCoverage
        {
            get { return GetSimplePropertyValue(PROPNAME_SheetCoverage, 0.0); }
            set { SetSimplePropertyValue(PROPNAME_SheetCoverage, value, PropertySetArgs.SystemSpecifiedValue); }
        }


        // Sheet Metal Engineering Properties
        public double EndSpanSpacingMax
        {
            get { return GetSimplePropertyValue(ForeSite.Designer.WindCode.CMFSchema.SheetMetalEngineering.PROPNAME_EndSpanSpacingMax, 0.0); }
            set { SetSimplePropertyValue(ForeSite.Designer.WindCode.CMFSchema.SheetMetalEngineering.PROPNAME_EndSpanSpacingMax, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public double EndSpanSpacingPreferred
        {
            get { return GetSimplePropertyValue(ForeSite.Designer.WindCode.CMFSchema.SheetMetalEngineering.PROPNAME_EndSpanSpacingPreferred, 0.0); }
            set { SetSimplePropertyValue(ForeSite.Designer.WindCode.CMFSchema.SheetMetalEngineering.PROPNAME_EndSpanSpacingPreferred, value, PropertySetArgs.SystemSpecifiedValue); }
        }


        public double IntermediateSpanSpacingMax
        {
            get { return GetSimplePropertyValue(ForeSite.Designer.WindCode.CMFSchema.SheetMetalEngineering.PROPNAME_IntermediateSpanSpacingMax, 0.0); }
            set { SetSimplePropertyValue(ForeSite.Designer.WindCode.CMFSchema.SheetMetalEngineering.PROPNAME_IntermediateSpanSpacingMax, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public double IntermediateSpanSpacingPreferred
        {
            get { return GetSimplePropertyValue(ForeSite.Designer.WindCode.CMFSchema.SheetMetalEngineering.PROPNAME_IntermediateSpanSpacingPreferred, 0.0); }
            set { SetSimplePropertyValue(ForeSite.Designer.WindCode.CMFSchema.SheetMetalEngineering.PROPNAME_IntermediateSpanSpacingPreferred, value, PropertySetArgs.SystemSpecifiedValue); }
        }


        public double OverhangMax
        {
            get { return GetSimplePropertyValue(ForeSite.Designer.WindCode.CMFSchema.SheetMetalEngineering.PROPNAME_OverhangMax, 0.0); }
            set { SetSimplePropertyValue(ForeSite.Designer.WindCode.CMFSchema.SheetMetalEngineering.PROPNAME_OverhangMax, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public double OverhangPreferred
        {
            get { return GetSimplePropertyValue(ForeSite.Designer.WindCode.CMFSchema.SheetMetalEngineering.PROPNAME_OverhangPreferred, 0.0); }
            set { SetSimplePropertyValue(ForeSite.Designer.WindCode.CMFSchema.SheetMetalEngineering.PROPNAME_OverhangPreferred, value, PropertySetArgs.SystemSpecifiedValue); }
        }


        public int ScrewsPerRow
        {
            get { return GetSimplePropertyValue(ForeSite.Designer.WindCode.CMFSchema.SheetMetalEngineering.PROPNAME_ScrewsPerRow, 0); }
            set { SetSimplePropertyValue(ForeSite.Designer.WindCode.CMFSchema.SheetMetalEngineering.PROPNAME_ScrewsPerRow, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public Fixing ScrewType
        {
            get { return GetSimplePropertyValue(ForeSite.Designer.WindCode.CMFSchema.SheetMetalEngineering.PROPNAME_ScrewType, (Fixing)null); }
            set { SetSimplePropertyValue(ForeSite.Designer.WindCode.CMFSchema.SheetMetalEngineering.PROPNAME_ScrewType, value, PropertySetArgs.SystemSpecifiedValue); }
        }


        #endregion CMF Properties



        #region Public / Derived Properties

        public double SheetOverlap
        {
            get { return SheetWidth - SheetCoverage; }
        }



        public Flashing RidgeCapFlashingPart
        {
            get
            {
                var partId = this.Id;

                if (partId == SheetMetal.EntityType.ENTITYID_TrimDek || partId == SheetMetal.EntityType.ENTITYID_TrimWall || partId == SheetMetal.EntityType.ENTITYID_MultiClad)
                {
                    return this.Environment.GetEntityAs<Flashing>(Flashing.EntityType.ENTITYID_RC_TB);
                }

                if (partId == SheetMetal.EntityType.ENTITYID_CustomOrb)
                {
                    return this.Environment.GetEntityAs<Flashing>(Flashing.EntityType.ENTITYID_RC_RT);
                }

                return null;
            }
            set { throw new NotImplementedException(); }
        }


        public Flashing BargeCapFlashingPart
        {
            get { return this.Environment.GetEntityAs<LFlashing>(LFlashing.EntityType.ENTITYID_YLSM_BC); }
        }

        public Flashing CornerFlashingPart
        {
            get
            {
                var partId = this.Id;

                if (partId == SheetMetal.EntityType.ENTITYID_TrimDek || partId == SheetMetal.EntityType.ENTITYID_TrimWall)
                {
                    return this.Environment.GetEntityAs<Flashing>(LFlashing.EntityType.ENTITYID_YLSM_COH);
                }

                if (partId == SheetMetal.EntityType.ENTITYID_MultiClad)
                {
                    return this.Environment.GetEntityAs<Flashing>(LFlashing.EntityType.ENTITYID_YLSM_COL);
                }

                if (partId == SheetMetal.EntityType.ENTITYID_CustomOrb)
                {
                    return this.Environment.GetEntityAs<Flashing>(LFlashing.EntityType.ENTITYID_YLSM_COC);
                }

                return null;
            }
            set { throw new NotImplementedException(); }
        }

        /// <summary>
        /// Specifies the "end cap" flashing for sections of wall
        /// </summary>
        public Flashing WallOpeningFlashingPart
        {
            get
            {
                var partId = this.Id;

                if (partId == SheetMetal.EntityType.ENTITYID_TrimDek || partId == SheetMetal.EntityType.ENTITYID_TrimWall)
                {
                    return this.Environment.GetEntityAs<Flashing>(LFlashing.EntityType.ENTITYID_YLSM_WOH);
                }

                if (partId == SheetMetal.EntityType.ENTITYID_MultiClad)
                {
                    return this.Environment.GetEntityAs<Flashing>(LFlashing.EntityType.ENTITYID_YLSM_WOL);
                }

                if (partId == SheetMetal.EntityType.ENTITYID_CustomOrb)
                {
                    return this.Environment.GetEntityAs<Flashing>(LFlashing.EntityType.ENTITYID_YLSM_WOC);
                }

                return null;
            }
            set { throw new NotImplementedException(); }
        }

        public Flashing GetEndRadFlashingPart(CSectionSteel columnProfile)
        {
            // TODO: Implement part schedule that will return different size end rad corner flashing based on column size

            // STEP 1: Initialise Working Vars
                Guid partId = this.Id;
                Guid flashingId = Guid.Empty;

                if (columnProfile == null)
                {
                    return null;
                }

                // Get column profile depth to nearest 50mm
                int columnProfileDepth = 50 * (int)Math.Round(columnProfile.ProfileDepth / 50.0);


            // STEP 2: Determine Part ID
                if (partId == SheetMetal.EntityType.ENTITYID_TrimDek || partId == SheetMetal.EntityType.ENTITYID_TrimWall)
                {
                    switch (columnProfileDepth)
                    {
                        case 100:
                        case 150:
                            flashingId = CFlashing.EntityType.ENTITYID_YLSM_ER15H;
                            break;
                        case 200:
                            flashingId = CFlashing.EntityType.ENTITYID_YLSM_ER20H;
                            break;
                        case 250:
                            flashingId = CFlashing.EntityType.ENTITYID_YLSM_ER25H;
                            break;
                        case 300:
                            flashingId = CFlashing.EntityType.ENTITYID_YLSM_ER30H;
                            break;
                        case 350:
                            flashingId = CFlashing.EntityType.ENTITYID_YLSM_ER35H;
                            break;
                        case 400:
                            flashingId = CFlashing.EntityType.ENTITYID_YLSM_ER40H;
                            break;
                    }
                }

                if (partId == SheetMetal.EntityType.ENTITYID_MultiClad)
                {
                    switch (columnProfileDepth)
                    {
                        case 100:
                        case 150:
                            flashingId = CFlashing.EntityType.ENTITYID_YLSM_ER15L;
                            break;
                        case 200:
                            flashingId = CFlashing.EntityType.ENTITYID_YLSM_ER20L;
                            break;
                        case 250:
                            flashingId = CFlashing.EntityType.ENTITYID_YLSM_ER25L;
                            break;
                        case 300:
                            flashingId = CFlashing.EntityType.ENTITYID_YLSM_ER30L;
                            break;
                        case 350:
                            flashingId = CFlashing.EntityType.ENTITYID_YLSM_ER35L;
                            break;
                        case 400:
                            flashingId = CFlashing.EntityType.ENTITYID_YLSM_ER40L;
                            break;
                    }
                }

                if (partId == SheetMetal.EntityType.ENTITYID_CustomOrb)
                {
                    switch (columnProfileDepth)
                    {
                        case 100:
                        case 150:
                            flashingId = CFlashing.EntityType.ENTITYID_YLSM_ER15C;
                            break;
                        case 200:
                            flashingId = CFlashing.EntityType.ENTITYID_YLSM_ER20C;
                            break;
                        case 250:
                            flashingId = CFlashing.EntityType.ENTITYID_YLSM_ER25C;
                            break;
                        case 300:
                            flashingId = CFlashing.EntityType.ENTITYID_YLSM_ER30C;
                            break;
                        case 350:
                            flashingId = CFlashing.EntityType.ENTITYID_YLSM_ER35C;
                            break;
                        case 400:
                            flashingId = CFlashing.EntityType.ENTITYID_YLSM_ER40C;
                            break;
                    }
                }


            return (flashingId != Guid.Empty) 
                ? this.Environment.GetEntityAs<Flashing>(flashingId)
                : null;
        }

        public Flashing ApronFlashingPart
        {
            get
            {
                // Apron flashing is specified for the roof sheeting underneath it - thus there 
                // is no low-rib version for multiclad.
                var partId = this.Id;

                if (partId == SheetMetal.EntityType.ENTITYID_TrimDek || partId == SheetMetal.EntityType.ENTITYID_TrimWall)
                {
                    return this.Environment.GetEntityAs<Flashing>(LFlashing.EntityType.ENTITYID_YLSM_APH);
                }

                if (partId == SheetMetal.EntityType.ENTITYID_CustomOrb)
                {
                    return this.Environment.GetEntityAs<Flashing>(LFlashing.EntityType.ENTITYID_YLSM_APC);
                }

                return null;
            }
            set { throw new NotImplementedException(); }
        }

        public Flashing RADSideFlashingPart
        {
            get
            {
                var partId = this.Id;

                if (partId == SheetMetal.EntityType.ENTITYID_TrimDek || partId == SheetMetal.EntityType.ENTITYID_TrimWall)
                {
                    return this.Environment.GetEntityAs<Flashing>(LFlashing.EntityType.ENTITYID_YLSM_RSH);
                }

                if (partId == SheetMetal.EntityType.ENTITYID_MultiClad)
                {
                    return this.Environment.GetEntityAs<Flashing>(LFlashing.EntityType.ENTITYID_YLSM_RSL);
                }

                if (partId == SheetMetal.EntityType.ENTITYID_CustomOrb)
                {
                    return this.Environment.GetEntityAs<Flashing>(LFlashing.EntityType.ENTITYID_YLSM_RSC);
                }

                return null;
            }
            set { throw new NotImplementedException(); }
        }

        public Flashing WindowSideFlashingPart
        {
            get
            {
                return this.Environment.GetEntityAs<Flashing>(LFlashing.EntityType.ENTITYID_YLSM_WE);
            }
            set { throw new NotImplementedException(); }
        }

        public Flashing PADoorSideFlashingPart
        {
            get
            {
                return this.Environment.GetEntityAs<Flashing>(LFlashing.EntityType.ENTITYID_YLSM_DS);
            }
            set { throw new NotImplementedException(); }
        }

        public Flashing OpeningHeadFlashingPart
        {
            get
            {
                var partId = this.Id;

                if (partId == SheetMetal.EntityType.ENTITYID_TrimDek || partId == SheetMetal.EntityType.ENTITYID_TrimWall)
                {
                    return this.Environment.GetEntityAs<Flashing>(CFlashing.EntityType.ENTITYID_YLSM_HEH);
                }

                if (partId == SheetMetal.EntityType.ENTITYID_MultiClad)
                {
                    return this.Environment.GetEntityAs<Flashing>(CFlashing.EntityType.ENTITYID_YLSM_HEL);
                }

                if (partId == SheetMetal.EntityType.ENTITYID_CustomOrb)
                {
                    return this.Environment.GetEntityAs<Flashing>(CFlashing.EntityType.ENTITYID_YLSM_HEC);
                }

                return null;
            }
            set { throw new NotImplementedException(); }
        }

        #endregion



        protected override OperationResult DoInitializeNew(CMFObjectInitArgs args)
        {
            OperationResult result = base.DoInitializeNew(args);
            if (!result.IsSuccess())
                return result;

            this.PricingModel = PricingModel.Length;

            return OperationResult.Success | OperationResult.DataChanged;
        }




        #region Entity Type Definition

        public new class EntityType : EntityTypeBase
        {
            #region CMF Constants

            public static readonly Guid CMF_SCHEMAID = new Guid("24AF596C-1D0E-4669-86FF-326D0143766C");

            public static readonly Guid CMF_CLASSID = new Guid("BBD3CA77-A7EC-4203-9E49-6CFB784D409E");
            public const string CMF_CLASSNAME = "ForeSite.Inventory.SheetMetal";


            public static readonly string PROPNAME_PanWidth = SheetMetal.PROPNAME_PanWidth;
            public static readonly Guid PROPID_PanWidth = new Guid("7001D086-290B-4A0D-8053-D67CEF17ED95");

            public static readonly string PROPNAME_RibWidth = SheetMetal.PROPNAME_RibWidth;
            public static readonly Guid PROPID_RibWidth = new Guid("3A03EC4E-C5C9-4A3C-A3B5-F001D289569E");

            public static readonly string PROPNAME_RibDepth = SheetMetal.PROPNAME_RibDepth;
            public static readonly Guid PROPID_RibDepth = new Guid("A892C8ED-DA7F-4D8F-924E-A5E9CAEEB435");

            public const string PROPNAME_SheetCoverage = SheetMetal.PROPNAME_SheetCoverage;
            public static readonly Guid PROPID_SheetCoverage = new Guid("3EA8213A-B7AA-4B1E-B5CE-78FD9F262663");

            public const string PROPNAME_SheetWidth = SheetMetal.PROPNAME_SheetWidth;
            public static readonly Guid PROPID_SheetWidth = new Guid("0B08E35F-7B2A-4510-940C-FFAB963BBA78");

            public const string PROPNAME_Thickness = SheetMetal.PROPNAME_Thickness;
            public static readonly Guid PROPID_Thickness = new Guid("BAFCA57E-8014-4382-BDF6-2C3860FD6E61");

            #endregion // CMF Constants


            public EntityType(CMFSystem system)
                : base(system)
            {
            }

            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                return new SheetMetal(environment, args);
            }


            protected override string DoGetDefaultClassName()
            {
                return CMF_CLASSNAME;
            }


            #region Storage Initialisation

            protected override OperationResult DoInitializeStorageProperties(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                new Property(environment)
                {
                    Id = PROPID_PanWidth,
                    Domain = environment.Root,
                    Name = PROPNAME_PanWidth,
                    InitialState = ObjectInitState.New,

                    Type = SimplePropertyType.Instance,
                    ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.Float,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();

                new Property(environment)
                {
                    Id = PROPID_RibWidth,
                    Domain = environment.Root,
                    Name = PROPNAME_RibWidth,
                    InitialState = ObjectInitState.New,

                    Type = SimplePropertyType.Instance,
                    ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.Float,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();

                new Property(environment)
                {
                    Id = PROPID_RibDepth,
                    Domain = environment.Root,
                    Name = PROPNAME_RibDepth,
                    InitialState = ObjectInitState.New,

                    Type = SimplePropertyType.Instance,
                    ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.Float,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();

                new Property(environment)
                {
                    Id = PROPID_Thickness,
                    Domain = environment.Root,
                    Name = PROPNAME_Thickness,
                    InitialState = ObjectInitState.New,

                    Type = SimplePropertyType.Instance,
                    ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.Float,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();

                new Property(environment)
                {
                    Id = PROPID_SheetWidth,
                    Domain = environment.Root,
                    Name = PROPNAME_SheetWidth,
                    InitialState = ObjectInitState.New,

                    Type = SimplePropertyType.Instance,
                    ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.Float,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();

                new Property(environment)
                {
                    Id = PROPID_SheetCoverage,
                    Domain = environment.Root,
                    Name = PROPNAME_SheetCoverage,
                    InitialState = ObjectInitState.New,

                    Type = SimplePropertyType.Instance,
                    ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.Float,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();



                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageSchemata(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Create new objects
                    new Schema(environment)
                    {
                        Id = CMF_SCHEMAID,
                        Domain = environment.Root,
                        Name = CMF_CLASSNAME,
                        InitialState = ObjectInitState.New,

                        Title = "Sheet-Metal",
                        Description = "Sheet-Metal is used for covering walls and roofs, being formed by rolling sheetmetal into a \"profile\". " +
                                      "The Linear Metal class is the base class containing properties commoon to all types of linear metal (e.g. C-Section, Z-Section, Tophat etc)",

                        PropertiesList = new[] 
                                {
                                    environment.Properties[PROPID_PanWidth],
                                    environment.Properties[PROPID_RibWidth],
                                    environment.Properties[PROPID_RibDepth],

                                    environment.Properties[PROPID_Thickness],

                                    environment.Properties[PROPID_SheetWidth],
                                    environment.Properties[PROPID_SheetCoverage],
                                }
                    }.Save();


                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageClasses(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                    var schema = environment.Schemata[CMF_SCHEMAID];    

                // STEP 2: Create new objects
                    new Class(environment)
                    {
                        Id = CMF_CLASSID,
                        BaseId = Part.EntityType.CMF_CLASSID,

                        Domain = environment.Root,
                        Name = CMF_CLASSNAME,
                        InitialState = ObjectInitState.New,

                        Title = schema.Title,
                        Description = schema.Description,
                        EntityTypeClass = typeof(SheetMetal.EntityType),

                        SchemataList = new[]
                        {
                            schema,
                            environment.Schemata[ForeSite.Designer.WindCode.CMFSchema.SheetMetalEngineering.CMF_SchemaId],
                        }
                    }.Save(new CMFObjectSaveArgs { Depth = ObjectTreeDepth.AllReferenced });


                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStoragePropertySettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 2: Create new objects
                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_PanWidth,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Pan Width",
                            Description = "Specifies the width of the \"Pan\" between adjacent Ribs in the corrugated profile",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = false,
                            DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                            //DefaultValue = null,
                        }
                    );

                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_RibWidth,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Rib Width",
                            Description = "Specifies the width of a single Rib in the corrugated profile",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = false,
                            DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                            //DefaultValue = null,
                        }
                    );

                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_RibDepth,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Rib Depth",
                            Description = "Specifies the depth of a single Rib in the corrugated profile. This in turn determines the space allowed for the \"thickness\" of the overall corrugated sheeting.",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = false,
                            DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                            //DefaultValue = null,
                        }
                    );

                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_Thickness,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Thickness (BMT)",
                            Description = "The Base Metal Thickness of the sheet metal that the sheeting is made from",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = false,
                            DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                            //DefaultValue = null,
                        }
                    );


                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_SheetWidth,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Sheet Width",
                            Description = "The overall width of a single sheet of this profile",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = false,
                            DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                            //DefaultValue = null,
                        }
                    );

                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_SheetCoverage,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Sheet Coverage",
                            Description = "The actual width covered by a single sheet, allowing for any overlap. " +
                                          "This figure is usually provided in manufacturer's specifications. " +
                                          "It corresponds with the actual width of the sheet minus the recommended overlap.",
                            IsUserVisible = true,
                            IsUserEditable = true,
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
                    ValueSettings.SetDefaultValueSettings(
                        PROPID_PanWidth,
                        new NumericValueSettings(environment)
                            {
                                InitialState = ObjectInitState.New,
                                AllowedRange = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 900.0),
                            }
                        );

                    ValueSettings.SetDefaultValueSettings(
                        PROPID_RibWidth,
                        new NumericValueSettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            AllowedRange = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 900.0),
                        }
                    );

                    ValueSettings.SetDefaultValueSettings(
                        PROPID_RibDepth,
                        new NumericValueSettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            AllowedRange = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 300.0),
                        }
                    );

                    ValueSettings.SetDefaultValueSettings(
                        PROPID_Thickness,
                        new NumericValueSettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            AllowedRange = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 5.0),
                        }
                    );

                    ValueSettings.SetDefaultValueSettings(
                        PROPID_SheetWidth,
                        new NumericValueSettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            AllowedRange = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.NONE, 0.0),
                        }
                    );

                    ValueSettings.SetDefaultValueSettings(
                        PROPID_SheetCoverage,
                        new NumericValueSettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            AllowedRange = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.NONE, 0.0),
                        }
                    );

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }


            public static readonly Guid ENTITYID_TrimDek = new Guid("BD93C3D1-E38D-42E8-A5D4-AF17DBCD7AE9");
            public static readonly Guid ENTITYID_TrimWall = new Guid("96BC9EDA-5BB2-4BB0-A71A-87F222DB4F61");
            public static readonly Guid ENTITYID_MultiClad = new Guid("2CF0B4B3-68FA-4425-9887-037440F2D9E7");
            public static readonly Guid ENTITYID_CustomOrb = new Guid("959B2275-2B85-4490-BA54-4BE3A1D1A461");

            public static void CreateBaseData(StorageSchemaStatusInfo status, CMFEnvironment environment)
            {
                new SheetMetal(environment)
                {
                    Id = ENTITYID_TrimDek,
                    InitialState = ObjectInitState.New,

                    Title = "TrimDek (0.42)",
                    PartNumber = "SHT-TD-042",
                    PanWidth = 136.5,
                    RibWidth = 54.0,
                    RibDepth = 29.0,

                    Thickness = 0.42,

                    SheetWidth = 816.0,
                    SheetCoverage = 762.0,

                    IntermediateSpanSpacingMax = 3000.0,
                    EndSpanSpacingMax = 3000.0,
                    OverhangMax = 150.0,

                    ScrewsPerRow = 4,
                    ScrewType = environment.GetEntityAs<Fixing>(Fixing.EntityType.ENTITYID_TekScrewM10x16)

                }.Save();

                new SheetMetal(environment)
                {
                    Id = ENTITYID_CustomOrb,
                    InitialState = ObjectInitState.New,
                    Title = "Custom Orb (0.42)",

                    PartNumber = "SHT-CO-042",
                    PanWidth = 78.5,
                    RibWidth = 78.5,
                    RibDepth = 16.0,

                    Thickness = 0.42,

                    SheetWidth = 838.0,
                    SheetCoverage = 762.0,

                    IntermediateSpanSpacingMax = 2700.0,
                    EndSpanSpacingMax = 2500.0,
                    OverhangMax = 200.0,

                    ScrewsPerRow = 5,
                    ScrewType = environment.GetEntityAs<Fixing>(Fixing.EntityType.ENTITYID_TekScrewM10x16)
                }.Save();

                new SheetMetal(environment)
                {
                    Id = ENTITYID_TrimWall,
                    InitialState = ObjectInitState.New,
                    Title = "TrimWall (0.35)",
                    PartNumber = "SHT-TW-035",

                    PanWidth = 136.5,
                    RibWidth = 54.0,
                    RibDepth = 29.0,

                    Thickness = 0.35,

                    SheetWidth = 816.0,
                    SheetCoverage = 762.0,

                    IntermediateSpanSpacingMax = 3000.0,
                    EndSpanSpacingMax = 2900.0,
                    OverhangMax = 150.0,

                    ScrewsPerRow = 4,
                    ScrewType = environment.GetEntityAs<Fixing>(Fixing.EntityType.ENTITYID_TekScrewM10x16)
                }.Save();

                new SheetMetal(environment)
                {
                    Id = ENTITYID_MultiClad,
                    InitialState = ObjectInitState.New,
                    Title = "Multiclad (0.35)",
                    PartNumber = "SHT-MC-035",

                    PanWidth = 176.25,
                    RibWidth = 35.0,
                    RibDepth = 12.0,

                    Thickness = 0.35,

                    SheetWidth = 880.0,
                    SheetCoverage = 840.0,

                    IntermediateSpanSpacingMax = 1800.0,
                    EndSpanSpacingMax = 1800.0,
                    OverhangMax =  150.0,

                    ScrewsPerRow = 4,
                    ScrewType = environment.GetEntityAs<Fixing>(Fixing.EntityType.ENTITYID_TekScrewM10x16)
                }.Save();



            }

            #endregion // Storage Initialisation

        }

        #endregion // Entity Type Definition


    }
}
