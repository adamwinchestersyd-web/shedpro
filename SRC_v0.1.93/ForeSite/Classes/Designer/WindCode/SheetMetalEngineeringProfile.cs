using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using ForeSite.CMF.Entities.Inventory.Parts.Hardware;
using ForeSite.CMF.Entities.Inventory.Parts.LinearMetal;
using ForeSite.CMF.Entities.Inventory.Parts.SheetMetal;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Storage;

namespace ForeSite.Designer.WindCode
{
    public sealed class SheetMetalEngineeringProfileData
    {
        public SheetMetalEngineeringProfileData()
        {
            
        }

        public SheetMetalEngineeringProfileData(SheetMetalEngineeringProfile source)
        {
            this.Part = source.Part;

            this.EndSpanSpacingMax = source.EndSpanSpacingMax;
            this.EndSpanSpacingPreferred = source.EndSpanSpacingPreferred;

            this.IntermediateSpanSpacingMax = source.IntermediateSpanSpacingMax;
            this.IntermediateSpanSpacingPreferred = source.IntermediateSpanSpacingPreferred;

            this.OverhangMax = source.OverhangMax;
            this.OverhangPreferred = source.OverhangPreferred;

            this.ScrewsPerRow = source.ScrewsPerRow;
            this.ScrewType = source.ScrewType;
        }

        public SheetMetal Part { get; set; }

        public double EndSpanSpacingMax { get; set; }


        public double EndSpanSpacingPreferred { get; set; }


        public double IntermediateSpanSpacingMax { get; set; }


        public double IntermediateSpanSpacingPreferred { get; set; }

        public double OverhangMax { get; set; }
        public double OverhangPreferred { get; set; }

        public int ScrewsPerRow { get; set; }

        public Fixing ScrewType { get; set; }

        /// <summary>
        /// Limits the spacings in this engineering profile to a specified maximum value
        /// </summary>
        /// <param name="maxSpacing"></param>
        /// <param name="applyToPreferred"></param>
        public void SetSpacingLimit(double maxSpacing, bool applyToPreferred = true)
        {
            this.OverhangMax = Math.Min(this.OverhangMax, maxSpacing);
            this.EndSpanSpacingMax = Math.Min(this.EndSpanSpacingMax, maxSpacing);
            this.IntermediateSpanSpacingMax = Math.Min(this.IntermediateSpanSpacingMax, maxSpacing);


            if (applyToPreferred)
            {
                this.OverhangPreferred = Math.Min(this.OverhangMax, maxSpacing);
                this.IntermediateSpanSpacingPreferred = Math.Min(this.IntermediateSpanSpacingPreferred, maxSpacing);
                this.EndSpanSpacingPreferred = Math.Min(this.EndSpanSpacingPreferred, maxSpacing);
            }
        }
    }


    public sealed class SheetMetalEngineeringProfile : Entity, ITitledObject
    {
        #region Constants

        private const string PROPNAME_Part = "SheetMetalEngineeringProfile.Part";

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
        public SheetMetalEngineeringProfile(CMFEnvironment environment, EntityInitArgs args = null)
            : base(environment, environment.Root.Id, SheetMetalEngineeringProfile.EntityType.CMF_CLASSNAME, args)
        {
        }

        #endregion // Constructors


        #region Implementation of ITitledObject

        public string Title
        {
            get { 
                var part = this.Part;

                return String.Concat(
                    new string[]
                    {
                        (part != null) ? part.Title : "(No Sheet Profile Selected)",
                        ":",
                        " Max End Span:", this.EndSpanSpacingMax.ToString(CultureInfo.CurrentUICulture),
                        " | Max Intermediate Span:", this.IntermediateSpanSpacingMax.ToString(CultureInfo.CurrentUICulture),
                        " | Max Overhang:", this.OverhangMax.ToString(CultureInfo.CurrentUICulture),
                    }
                );
            }
            set { throw new ReadOnlyException(); }
        }

        public bool TitleIsEditable
        {
            get { return false; }
        }

        public string Description
        {
            get { return ""; }
            set { throw new ReadOnlyException(); }
        }

        public bool DescriptionIsEditable
        {
            get { return false; }
        }

        #endregion



        #region Properties

        public SheetMetal Part //Convenience wrapper   
        {
            get { return GetSimplePropertyValue(PROPNAME_Part, (Entity)null) as SheetMetal; }
            set { SetSimplePropertyValue(PROPNAME_Part, (Entity)value, PropertySetArgs.SystemSpecifiedValue); }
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

        #endregion



        #region CMF Events

        protected override void OnEntityPropertyChanged(EntityPropertyChangedArgs e)
        {
            // STEP 1: Call on inherited functionality
            base.OnEntityPropertyChanged(e);

            // STEP 2: RAISE PropertyChanged events for properties with CLR wrappers
            switch (e.Property.Name)
            {
                case CMFSchema.SheetMetalEngineering.C_PROPNAME_EndSpanSpacingMax:
                case CMFSchema.SheetMetalEngineering.C_PROPNAME_EndSpanSpacingPreferred:
                case CMFSchema.SheetMetalEngineering.C_PROPNAME_IntermediateSpanSpacingMax:
                case CMFSchema.SheetMetalEngineering.C_PROPNAME_IntermediateSpanSpacingPreferred:
                case CMFSchema.SheetMetalEngineering.C_PROPNAME_OverhangMax:
                case CMFSchema.SheetMetalEngineering.C_PROPNAME_OverhangPreferred:
                case PROPNAME_Part:
                    OnPropertyChanged("Title");
                    break;
            }
        }

        #endregion


        public SheetMetalEngineeringProfileData ToData()
        {
            return new SheetMetalEngineeringProfileData(this);
        }


        // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
        #region Entity Type Definition

        public new class EntityType : Entity.EntityTypeBase
        {
            #region CMF Constants

            public static readonly Guid CMF_SCHEMAID = new Guid("36D42431-1061-4F40-916C-347A4181EE76");
            public static readonly string CMF_SCHEMANAME = "ForeSite.Designer.SheetMetalProfile";

            public static readonly Guid CMF_CLASSID = new Guid("0929C211-F5AF-47B9-99ED-1A713B1D1757");
            public static readonly string CMF_CLASSNAME = "ForeSite.Designer.SheetMetalEngineeringProfile";

            public static readonly Guid PROPID_Part = new Guid("9AF61AED-F737-4FBA-9055-4FFC2D067CAE");
            public static readonly string PROPNAME_Part = SheetMetalEngineeringProfile.PROPNAME_Part;

            #endregion // CMF Constants


            public EntityType(CMFSystem system)
                : base(system)
            {
            }

            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                return new SheetMetalEngineeringProfile(environment, args);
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
                    Id = PROPID_Part,
                    Domain = environment.Root,
                    Name = PROPNAME_Part,
                    InitialState = ObjectInitState.New,

                    Type = SimplePropertyType.Instance,
                    ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.EntityLink,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();


                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageSchemata(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies

                // STEP 2: Create new objects
                    new Schema(environment)
                    {
                        Id = CMF_SCHEMAID,
                        Domain = environment.Root,
                        Name = CMF_SCHEMANAME,
                        InitialState = ObjectInitState.New,

                        Title = "Sheet-Metal Profile",
                        Description = "Provides a reference to a Sheet-Metal profile. Used in conjunction with the Sheet Metal Engineering Profile, a per-part sheet metail engineering profile can be created",

                        PropertiesList = new[] 
                        {
                            environment.Properties[PROPID_Part],
                        }
                    }.Save();


                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageClasses(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                // STEP 2: Create new objects
                    new Class(environment)
                    {
                        Id = CMF_CLASSID,
                        Domain = environment.Root,
                        Name = CMF_CLASSNAME,
                        InitialState = ObjectInitState.New,

                        BaseId = Entity.EntityType.CMF_CLASSID,

                        Title = "Sheet-Metal Engineering Profile",
                        Description = "Specifies engineering parameters for use with a specific type of sheet metal",

                        EntityTypeClass = typeof(EntityType),

                        SchemataList = new[]
                        {
                            environment.Schemata[CMF_SCHEMAID],
                            environment.Schemata[CMFSchema.SheetMetalEngineering.CMF_SchemaId]
                        }

                    }.Save(new CMFObjectSaveArgs { Depth = ObjectTreeDepth.AllReferenced });


                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStoragePropertySettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                // STEP 2: Registerproperty settings
                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_Part,
                        new SimplePropertySettings(environment)
                            {
                                InitialState = ObjectInitState.New,
                                Title = "Sheet Metal Profile",
                                Description = "",
                                IsUserVisible = true,
                                IsUserEditable = true,
                                IsReadOnly = false,
                                IsGroupSettable = true,
                            }
                        );

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageValueSettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                // STEP 2: Register property value settings
                    ValueSettings.SetDefaultValueSettings(
                        PROPID_Part,
                        new EntityValueSettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            IsOptional = false,
                            AllowedClassName = SheetMetal.EntityType.CMF_CLASSNAME
                        }
                    );

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            #endregion // Storage Initialisation

        }

        #endregion // Entity Type Definition
        // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
    }
}
