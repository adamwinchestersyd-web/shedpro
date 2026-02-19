using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using Resolv.CMF;
using Resolv.CMF.AccessControl;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.DataTypes;
using Resolv.CMF.Schema.RSCMFV1;
using Resolv.CMF.Storage;

namespace ForeSite.CMF.Entities.Inventory.Parts.LinearMetal
{
    public class CFlashing : Flashing
    {
        protected const string C_PROPNAME_ProfileBreadthTop = "CFlashing.ProfileBreadthTop";
        protected const string C_PROPNAME_ProfileBreadthBottom = "CFlashing.ProfileBreadthBottom";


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
        public CFlashing(CMFEnvironment environment, EntityInitArgs args = null)
            : base(environment, environment.Root.Id, EntityType.CMF_ClassName, args)
        {
        }

        protected CFlashing(CMFEnvironment environment, Guid domainId, string className, EntityInitArgs args = null)
            : base(environment, domainId, className, args)
        {
        }

        #endregion // Constructors

        public double ProfileBreadthTop
        {
            get { return GetSimplePropertyValue(C_PROPNAME_ProfileBreadthTop, 0.0); }
            set { SetSimplePropertyValue(C_PROPNAME_ProfileBreadthTop, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public double ProfileBreadthBottom
        {
            get { return GetSimplePropertyValue(C_PROPNAME_ProfileBreadthBottom, 0.0); }
            set { SetSimplePropertyValue(C_PROPNAME_ProfileBreadthBottom, value, PropertySetArgs.SystemSpecifiedValue); }
        }


        //protected void RefreshTitle()
        //{
        //    // Get Depth to nearest 50 mm
        //    int depth = 50 * (int)Math.Round(this.ProfileDepth / 50.0);
        //    int thickness = (int)Math.Truncate(this.Thickness * 10.0);

        //    this.Title = string.Format("C{0:000}{1:00}", depth, thickness);

        //    this.Description = String.Format(
        //        "C-Section steel: {0}mm (D) x {1}mm (B), {2:0.0}mm thick steel.", 
        //        this.ProfileDepth, 
        //        this.ProfileBreadth, 
        //        this.Thickness
        //    );
        //}

        public void RefreshProfileBreadth()
        {
            this.ProfileBreadth = Math.Max(this.ProfileBreadthBottom, this.ProfileBreadthTop);
        }


        protected override void OnEntityPropertyChanged(EntityPropertyChangedArgs e)
        {
            base.OnEntityPropertyChanged(e);

            // Re-Generate Title based on dependencies
            var propertyName = (e != null && e.Property != null) ? e.Property.Name : "";
            switch (propertyName)
            {
                case C_PROPNAME_ProfileBreadthBottom:
                case C_PROPNAME_ProfileBreadthTop:
                    RefreshProfileBreadth();
                    break;
            }   
        }


        #region Entity Type Declaration

        public new class EntityType : Entity.EntityTypeBase
        {
            #region CMF Constants

            public const string CMF_ClassName = "ForeSite.Inventory.CFlashing";

            public static readonly Guid CMF_ClassId = new Guid("5BEA5BF2-50DB-4A9E-8478-1966D0F06ADE");
            public static readonly Guid CMF_SchemaId = new Guid("A38584F9-29D0-4561-B301-860D96B05BDC");

            public static readonly string PROPNAME_ProfileBreadthTop = C_PROPNAME_ProfileBreadthTop;
            public static readonly Guid PROPID_ProfileBreadthTop = new Guid("FD3499C3-9489-4437-A2FC-DE0D0C37B236");

            public static readonly string PROPNAME_ProfileBreadthBottom = C_PROPNAME_ProfileBreadthBottom;
            public static readonly Guid PROPID_ProfileBreadthBottom = new Guid("BCA13CF9-4899-4A59-9B84-0E10B4CE80AA");


            #endregion


            #region EntityType Implementation

            public EntityType(CMFSystem system)
                : base(system)
            {
            }

            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                return new CFlashing(environment, args);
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
                        Id = PROPID_ProfileBreadthTop,
                        Domain = environment.Root,
                        Name = PROPNAME_ProfileBreadthTop,
                        InitialState = ObjectInitState.New,

                        Type = SimplePropertyType.Instance,
                        ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.Float,
                        StorageType = PropertyStorageType.CMFStorage,
                    }.Save();

                new Property(environment)
                {
                    Id = PROPID_ProfileBreadthBottom,
                    Domain = environment.Root,
                    Name = PROPNAME_ProfileBreadthBottom,
                    InitialState = ObjectInitState.New,

                    Type = SimplePropertyType.Instance,
                    ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.Float,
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

                        Title = "C-Flashing",
                        Description = "properties relating to C-Flashings",

                        PropertiesList = new[]
                                             {
                                                 environment.Properties[PROPID_ProfileBreadthTop],
                                                 environment.Properties[PROPID_ProfileBreadthBottom]
                                             }
                    }.Save();

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageClasses(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                //var schema = environment.Schemata[CMF_SchemaId];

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

                        Title = "C-Flashing",
                        Description =
                            "Represents any C-shaped flashing with equal or unequal \"sides\". Provides a visual representation for drawings.",
                        EntityTypeClass = typeof (EntityType),

                        SchemataList = new[]
                                           {
                                               environment.Schemata[CMF_SchemaId],
                                           }
                    }.Save(new CMFObjectSaveArgs {Depth = ObjectTreeDepth.AllReferenced});

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStoragePropertySettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                PropertySettings.SetDefaultPropertySettings(
                    PROPID_ProfileBreadthTop,
                    new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Profile Breadth - Top Side (mm)",
                            Description =
                                "Specifies the size of the top side when the profile is viewed from the end as a C (open side facing right).",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                            DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                            //DefaultValue = null,
                        }
                    );

                PropertySettings.SetDefaultPropertySettings(
                    PROPID_ProfileBreadthBottom,
                    new SimplePropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Profile Breadth - Bottom Side (mm)",
                        Description =
                            "Specifies the size of the bottom side when the profile is viewed from the end as a C (open side facing right).",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                        //DefaultValue = null,
                    }
                    );

                SetClassPropertySettings(
                    environment,
                    CMF_ClassId,
                    LinearMetal.EntityType.PROPID_ProfileBreadth,
                    new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Profile Breadth (mm)",
                            Description = "Specifies the overall breadth of the flashing profile (in millimetres)",
                            IsUserVisible = true,
                            IsUserEditable = false,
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
                    PROPID_ProfileBreadthTop,
                    new NumericValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        AllowedRange = new NumericRange(ComparisonOperator.GTE, 0, ComparisonOperator.LTE, 2000.0)
                    }
                );

                ValueSettings.SetDefaultValueSettings(
                    PROPID_ProfileBreadthBottom,
                    new NumericValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        AllowedRange = new NumericRange(ComparisonOperator.GTE, 0, ComparisonOperator.LTE, 2000.0)
                    }
                );

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            #endregion // Entity Storage Initialisation

            #endregion EntityType Implementation


            #region Base Data

            public static readonly Guid ENTITYID_YLSM_HEH = new Guid("B66F7785-8251-42B2-9B8C-F2BF10A0E39E");
            public static readonly Guid ENTITYID_YLSM_HEL = new Guid("2FA22012-244D-4C8E-8BDD-84E3153322DA");
            public static readonly Guid ENTITYID_YLSM_HEC = new Guid("CF8F8B0B-91DF-40DC-89C5-BFADCE7A94D0");

            //public static readonly Guid ENTITYID_YLSM_DJ = new Guid("E31FF877-4376-4DA6-9DEB-8D9DF56471BE");        // PA Door Jamb

            public static readonly Guid ENTITYID_YLSM_AE10 = new Guid("D769BE01-28CF-46A3-83FA-4A357D9FB040");
            public static readonly Guid ENTITYID_YLSM_AE15 = new Guid("718F9F72-E65C-44D1-B570-D65939F350D0");
            public static readonly Guid ENTITYID_YLSM_AE20 = new Guid("7D033A73-F4AC-4663-B3AE-2C4213F372FB");
            public static readonly Guid ENTITYID_YLSM_AE25 = new Guid("75C5F324-CADC-470D-84C8-78FBE589DE5D");

            public static readonly Guid ENTITYID_YLSM_AS10 = new Guid("3E5D0131-7AE0-495B-B48F-B0B939298085");
            public static readonly Guid ENTITYID_YLSM_AS15 = new Guid("BF9E4714-C763-451F-91FC-C0B607DBE8A9");
            public static readonly Guid ENTITYID_YLSM_AS20 = new Guid("C0945B7D-7FD7-4962-A9A0-ED9BE431A44B");
            public static readonly Guid ENTITYID_YLSM_AS25 = new Guid("F6DD4C6C-96F6-44A6-920C-EB5BB05A0F65");

            public static readonly Guid ENTITYID_YLSM_CC10 = new Guid("DFF81228-6E0E-418C-9042-A9274FB200F7");
            public static readonly Guid ENTITYID_YLSM_CC15 = new Guid("236BC970-0A5C-4FD2-9420-58D50533CF78");
            public static readonly Guid ENTITYID_YLSM_CC20 = new Guid("1579A970-2A98-4635-8882-2F86C8F37A7F");
            public static readonly Guid ENTITYID_YLSM_CC25 = new Guid("5844108E-C95D-460B-99BC-81245433F658");
            public static readonly Guid ENTITYID_YLSM_CC30 = new Guid("86EBAF47-BDCE-4FFF-81FB-26844DE89DCA");
            public static readonly Guid ENTITYID_YLSM_CC35 = new Guid("BD49FC60-1419-45B7-9B29-3BC19350132D");
            public static readonly Guid ENTITYID_YLSM_CC40 = new Guid("EC3B54DB-25C0-4C1C-AE57-3BDD018CBAD8");


            public static readonly Guid ENTITYID_YLSM_ER15H = new Guid("229ECB62-98C5-4835-8283-CA2C1137EFB1");
            public static readonly Guid ENTITYID_YLSM_ER15L = new Guid("880F9BE8-1122-4B97-9E28-EFB8FB2B9EE6");
            public static readonly Guid ENTITYID_YLSM_ER15C = new Guid("C373C35E-BAB4-46F4-B967-C621B025995D");

            public static readonly Guid ENTITYID_YLSM_ER20H = new Guid("E712B622-5F9C-45D9-AE50-50D962046C45");
            public static readonly Guid ENTITYID_YLSM_ER20L = new Guid("B6991310-18F4-43A9-B0E0-7EA9ED68555A");
            public static readonly Guid ENTITYID_YLSM_ER20C = new Guid("5E6DC76B-76DB-4514-9614-712391730AA0");
            
            public static readonly Guid ENTITYID_YLSM_ER25H = new Guid("07E9633B-9912-4BB7-925E-A345589EC21B");
            public static readonly Guid ENTITYID_YLSM_ER25L = new Guid("4F61BC39-1BBA-4695-B5CE-9BA9EF756969");
            public static readonly Guid ENTITYID_YLSM_ER25C = new Guid("86A53E2E-BE15-43C7-B5AA-C1E54DD1F8EA");

            public static readonly Guid ENTITYID_YLSM_ER30H = new Guid("7FE74407-9E99-4105-ADE5-BEFE1BEA5314");
            public static readonly Guid ENTITYID_YLSM_ER30L = new Guid("C01A181F-A26D-4FF0-9698-822B13814FED");
            public static readonly Guid ENTITYID_YLSM_ER30C = new Guid("C955CEBD-E7D3-4E79-A9D7-4ED3C5E9BB37");

            public static readonly Guid ENTITYID_YLSM_ER35H = new Guid("DA329E0B-3E12-43DD-8989-85FD455EC685");
            public static readonly Guid ENTITYID_YLSM_ER35L = new Guid("3EBA722D-5E68-4F52-92DA-742FEBB25BC3");
            public static readonly Guid ENTITYID_YLSM_ER35C = new Guid("3838F0DB-3EAD-4A9C-8315-A884DC745D48");

            public static readonly Guid ENTITYID_YLSM_ER40H = new Guid("35A73EB7-7D6F-4761-A8C8-8B143E40140B");
            public static readonly Guid ENTITYID_YLSM_ER40L = new Guid("7E432524-F543-4E8C-A66C-3F2879F0841D");
            public static readonly Guid ENTITYID_YLSM_ER40C = new Guid("EE2EA9A1-A393-49F4-BD90-AC46680A60FF");


            public static void CreateBaseData(StorageSchemaStatusInfo status, CMFEnvironment environment)
            {
                #region Head Flashing

                new CFlashing(environment)
                {
                    Id = ENTITYID_YLSM_HEH,
                    InitialState = ObjectInitState.New,

                    PartNumber = "YLSM-HE/H",
                    PartTitle = "Head Flashing: High Rib Profile",

                    LengthMax = 8000.0,
                    ProfileDepth = 30.0,
                    ProfileBreadthTop = 40.0,
                    ProfileBreadthBottom = 20.0,
                    Thickness = 0.55

                }.Save();
                new CFlashing(environment)
                {
                    Id = ENTITYID_YLSM_HEL,
                    InitialState = ObjectInitState.New,

                    PartNumber = "YLSM-HE/L",
                    PartTitle = "Head Flashing: Low Rib Profile",

                    LengthMax = 8000.0,
                    ProfileDepth = 20.0,
                    ProfileBreadthTop = 40.0,
                    ProfileBreadthBottom = 20.0,
                    Thickness = 0.55

                }.Save();
                new CFlashing(environment)
                {
                    Id = ENTITYID_YLSM_HEC,
                    InitialState = ObjectInitState.New,

                    PartNumber = "YLSM-HE/C",
                    PartTitle = "Head Flashing: Corrugated Profile",

                    LengthMax = 8000.0,
                    ProfileDepth = 20.0,
                    ProfileBreadthTop = 40.0,
                    ProfileBreadthBottom = 20.0,
                    Thickness = 0.55

                }.Save();

                #endregion


                #region Awning Eave Flashing

                new CFlashing(environment)
                {
                    Id = ENTITYID_YLSM_AE10,
                    InitialState = ObjectInitState.New,

                    PartNumber = "YLSM-AE10",
                    PartTitle = "Awning Eave Flashing: 100mm",

                    LengthMax = 8000.0,
                    ProfileDepth = 105.0,
                    ProfileBreadthTop = 25.0,
                    ProfileBreadthBottom = 50.0,
                    Thickness = 0.55
                }.Save();
                new CFlashing(environment)
                {
                    Id = ENTITYID_YLSM_AE15,
                    InitialState = ObjectInitState.New,

                    PartNumber = "YLSM-AE15",
                    PartTitle = "Awning Eave Flashing: 150mm",

                    LengthMax = 8000.0,
                    ProfileDepth = 155.0,
                    ProfileBreadthTop = 25.0,
                    ProfileBreadthBottom = 65.0,
                    Thickness = 0.55
                }.Save();
                new CFlashing(environment)
                {
                    Id = ENTITYID_YLSM_AE20,
                    InitialState = ObjectInitState.New,

                    PartNumber = "YLSM-AE20",
                    PartTitle = "Awning Eave Flashing: 200mm",

                    LengthMax = 8000.0,
                    ProfileDepth = 206.0,
                    ProfileBreadthTop = 25.0,
                    ProfileBreadthBottom = 75.0,
                    Thickness = 0.55
                }.Save();
                new CFlashing(environment)
                {
                    Id = ENTITYID_YLSM_AE25,
                    InitialState = ObjectInitState.New,

                    PartNumber = "YLSM-AE25",
                    PartTitle = "Awning Eave Flashing: 250mm",

                    LengthMax = 8000.0,
                    ProfileDepth = 257.0,
                    ProfileBreadthTop = 25.0,
                    ProfileBreadthBottom = 75.0,
                    Thickness = 0.55
                }.Save();

                #endregion // Awning Eave Flashing


                #region Awning Side Flashing

                new CFlashing(environment)
                {
                    Id = ENTITYID_YLSM_AS10,
                    InitialState = ObjectInitState.New,

                    PartNumber = "YLSM-AS10",
                    PartTitle = "Awning Side Flashing: 100mm",

                    LengthMax = 8000.0,
                    ProfileDepth = 105.0,
                    ProfileBreadthTop = 45.0,
                    ProfileBreadthBottom = 75.0,
                    Thickness = 0.55
                }.Save();
                new CFlashing(environment)
                {
                    Id = ENTITYID_YLSM_AS15,
                    InitialState = ObjectInitState.New,

                    PartNumber = "YLSM-AS15",
                    PartTitle = "Awning Side Flashing: 150mm",

                    LengthMax = 8000.0,
                    ProfileDepth = 155.0,
                    ProfileBreadthTop = 45.0,
                    ProfileBreadthBottom = 90.0,
                    Thickness = 0.55
                }.Save();
                new CFlashing(environment)
                {
                    Id = ENTITYID_YLSM_AS20,
                    InitialState = ObjectInitState.New,

                    PartNumber = "YLSM-AS20",
                    PartTitle = "Awning Side Flashing: 200mm",

                    LengthMax = 8000.0,
                    ProfileDepth = 206.0,
                    ProfileBreadthTop = 45.0,
                    ProfileBreadthBottom = 100.0,
                    Thickness = 0.55
                }.Save();
                new CFlashing(environment)
                {
                    Id = ENTITYID_YLSM_AS25,
                    InitialState = ObjectInitState.New,

                    PartNumber = "YLSM-AS25",
                    PartTitle = "Awning Side Flashing: 250mm",

                    LengthMax = 8000.0,
                    ProfileDepth = 257.0,
                    ProfileBreadthTop = 45.0,
                    ProfileBreadthBottom = 100.0,
                    Thickness = 0.55
                }.Save();

                #endregion // Awning Side Flashing


                #region Column Caps

                new CFlashing(environment)
                {
                    Id = ENTITYID_YLSM_CC10,
                    InitialState = ObjectInitState.New,

                    PartNumber = "YLSM-CC10",
                    PartTitle = "Column Cap: 100mm",

                    LengthMax = 8000.0,
                    ProfileDepth = 105.0,
                    ProfileBreadthTop = 50.0,
                    ProfileBreadthBottom = 50.0,
                    Thickness = 0.55
                }.Save();

                new CFlashing(environment)
                {
                    Id = ENTITYID_YLSM_CC15,
                    InitialState = ObjectInitState.New,

                    PartNumber = "YLSM-CC15",
                    PartTitle = "Column Cap: 150mm",

                    LengthMax = 8000.0,
                    ProfileDepth = 155.0,
                    ProfileBreadthTop = 60.0,
                    ProfileBreadthBottom = 60.0,
                    Thickness = 0.55
                }.Save();

                new CFlashing(environment)
                {
                    Id = ENTITYID_YLSM_CC20,
                    InitialState = ObjectInitState.New,

                    PartNumber = "YLSM-CC20",
                    PartTitle = "Column Cap: 200mm",

                    LengthMax = 8000.0,
                    ProfileDepth = 206.0,
                    ProfileBreadthTop = 75.0,
                    ProfileBreadthBottom = 75.0,
                    Thickness = 0.55
                }.Save();

                new CFlashing(environment)
                {
                    Id = ENTITYID_YLSM_CC25,
                    InitialState = ObjectInitState.New,

                    PartNumber = "YLSM-CC25",
                    PartTitle = "Column Cap: 250mm",

                    LengthMax = 8000.0,
                    ProfileDepth = 257.0,
                    ProfileBreadthTop = 75.0,
                    ProfileBreadthBottom = 75.0,
                    Thickness = 0.55
                }.Save();

                new CFlashing(environment)
                {
                    Id = ENTITYID_YLSM_CC30,
                    InitialState = ObjectInitState.New,

                    PartNumber = "YLSM-CC30",
                    PartTitle = "Column Cap: 300mm",

                    LengthMax = 8000.0,
                    ProfileDepth = 303.0,
                    ProfileBreadthTop = 96.0,
                    ProfileBreadthBottom = 96.0,
                    Thickness = 0.55
                }.Save();

                new CFlashing(environment)
                {
                    Id = ENTITYID_YLSM_CC35,
                    InitialState = ObjectInitState.New,

                    PartNumber = "YLSM-CC35",
                    PartTitle = "Column Cap: 350mm",

                    LengthMax = 8000.0,
                    ProfileDepth = 353.0,
                    ProfileBreadthTop = 125.0,
                    ProfileBreadthBottom = 125.0,
                    Thickness = 0.55
                }.Save();

                new CFlashing(environment)
                {
                    Id = ENTITYID_YLSM_CC40,
                    InitialState = ObjectInitState.New,

                    PartNumber = "YLSM-CC40",
                    PartTitle = "Column Cap: 400mm",

                    LengthMax = 8000.0,
                    ProfileDepth = 403.0,
                    ProfileBreadthTop = 125.0,
                    ProfileBreadthBottom = 125.0,
                    Thickness = 0.55
                }.Save();

                #endregion // Column Caps


                #region End RAD Flashing: Low-Rib

                new CFlashing(environment)
                {
                    Id = ENTITYID_YLSM_ER15L,
                    InitialState = ObjectInitState.New,

                    PartNumber = "YLSM-ER15L",
                    PartTitle = "End RAD Flashing (Low-Rib): 150mm",
                    Description = "End RAD flashing to suit low ribbed (e.g. Multiclad) wall sheeting",

                    LengthMax = 8000.0,
                    ProfileDepth = 223.0,
                    ProfileBreadthTop = 105.0,
                    ProfileBreadthBottom = 65.0,
                    Thickness = 0.55
                }.Save();

                new CFlashing(environment)
                {
                    Id = ENTITYID_YLSM_ER20L,
                    InitialState = ObjectInitState.New,

                    PartNumber = "YLSM-ER20L",
                    PartTitle = "End RAD Flashing (Low-Rib): 200mm",
                    Description = "End RAD flashing to suit low ribbed (e.g. Multiclad) wall sheeting",

                    LengthMax = 8000.0,
                    ProfileDepth = 273.0,
                    ProfileBreadthTop = 105.0,
                    ProfileBreadthBottom = 75.0,
                    Thickness = 0.55
                }.Save();

                new CFlashing(environment)
                {
                    Id = ENTITYID_YLSM_ER25L,
                    InitialState = ObjectInitState.New,

                    PartNumber = "YLSM-ER25L",
                    PartTitle = "End RAD Flashing (Low-Rib): 250mm",
                    Description = "End RAD flashing to suit low ribbed (e.g. Multiclad) wall sheeting",

                    LengthMax = 8000.0,
                    ProfileDepth = 323.0,
                    ProfileBreadthTop = 105.0,
                    ProfileBreadthBottom = 75.0,
                    Thickness = 0.55
                }.Save();

                new CFlashing(environment)
                {
                    Id = ENTITYID_YLSM_ER30L,
                    InitialState = ObjectInitState.New,

                    PartNumber = "YLSM-ER30L",
                    PartTitle = "End RAD Flashing (Low-Rib): 300mm",
                    Description = "End RAD flashing to suit low ribbed (e.g. Multiclad) wall sheeting",

                    LengthMax = 8000.0,
                    ProfileDepth = 383.0,
                    ProfileBreadthTop = 105.0,
                    ProfileBreadthBottom = 96.0,
                    Thickness = 0.55
                }.Save();

                new CFlashing(environment)
                {
                    Id = ENTITYID_YLSM_ER35L,
                    InitialState = ObjectInitState.New,

                    PartNumber = "YLSM-ER35L",
                    PartTitle = "End RAD Flashing (Low-Rib): 350mm",
                    Description = "End RAD flashing to suit low ribbed (e.g. Multiclad) wall sheeting",

                    LengthMax = 8000.0,
                    ProfileDepth = 423.0,
                    ProfileBreadthTop = 105.0,
                    ProfileBreadthBottom = 125.0,
                    Thickness = 0.55
                }.Save();

                new CFlashing(environment)
                {
                    Id = ENTITYID_YLSM_ER40L,
                    InitialState = ObjectInitState.New,

                    PartNumber = "YLSM-ER40L",
                    PartTitle = "End RAD Flashing (Low-Rib): 400mm",
                    Description = "End RAD flashing to suit low ribbed (e.g. Multiclad) wall sheeting",

                    LengthMax = 8000.0,
                    ProfileDepth = 473.0,
                    ProfileBreadthTop = 105.0,
                    ProfileBreadthBottom = 125.0,
                    Thickness = 0.55
                }.Save();

                #endregion // End RAD Flashing: Low-Rib


                #region End RAD Flashing: High-Rib

                new CFlashing(environment)
                {
                    Id = ENTITYID_YLSM_ER15H,
                    InitialState = ObjectInitState.New,

                    PartNumber = "YLSM-ER15H",
                    PartTitle = "End RAD Flashing (High-Rib): 150mm",
                    Description = "End RAD flashing to suit high ribbed (e.g. Trimdek) wall sheeting",

                    LengthMax = 8000.0,
                    ProfileDepth = 243.0,
                    ProfileBreadthTop = 90.0,
                    ProfileBreadthBottom = 65.0,
                    Thickness = 0.55
                }.Save();

                new CFlashing(environment)
                {
                    Id = ENTITYID_YLSM_ER20H,
                    InitialState = ObjectInitState.New,

                    PartNumber = "YLSM-ER20H",
                    PartTitle = "End RAD Flashing (High-Rib): 200mm",
                    Description = "End RAD flashing to suit high ribbed (e.g. Trimdek) wall sheeting",

                    LengthMax = 8000.0,
                    ProfileDepth = 293.0,
                    ProfileBreadthTop = 90.0,
                    ProfileBreadthBottom = 75.0,
                    Thickness = 0.55
                }.Save();

                new CFlashing(environment)
                {
                    Id = ENTITYID_YLSM_ER25H,
                    InitialState = ObjectInitState.New,

                    PartNumber = "YLSM-ER25H",
                    PartTitle = "End RAD Flashing (High-Rib): 250mm",
                    Description = "End RAD flashing to suit high ribbed (e.g. Trimdek) wall sheeting",

                    LengthMax = 8000.0,
                    ProfileDepth = 343.0,
                    ProfileBreadthTop = 90.0,
                    ProfileBreadthBottom = 75.0,
                    Thickness = 0.55
                }.Save();

                new CFlashing(environment)
                {
                    Id = ENTITYID_YLSM_ER30H,
                    InitialState = ObjectInitState.New,

                    PartNumber = "YLSM-ER30H",
                    PartTitle = "End RAD Flashing (High-Rib): 300mm",
                    Description = "End RAD flashing to suit high ribbed (e.g. Trimdek) wall sheeting",

                    LengthMax = 8000.0,
                    ProfileDepth = 393.0,
                    ProfileBreadthTop = 90.0,
                    ProfileBreadthBottom = 96.0,
                    Thickness = 0.55
                }.Save();

                new CFlashing(environment)
                {
                    Id = ENTITYID_YLSM_ER35H,
                    InitialState = ObjectInitState.New,

                    PartNumber = "YLSM-ER35H",
                    PartTitle = "End RAD Flashing (High-Rib): 350mm",
                    Description = "End RAD flashing to suit high ribbed (e.g. Trimdek) wall sheeting",

                    LengthMax = 8000.0,
                    ProfileDepth = 443.0,
                    ProfileBreadthTop = 90.0,
                    ProfileBreadthBottom = 125.0,
                    Thickness = 0.55
                }.Save();

                new CFlashing(environment)
                {
                    Id = ENTITYID_YLSM_ER40H,
                    InitialState = ObjectInitState.New,

                    PartNumber = "YLSM-ER40H",
                    PartTitle = "End RAD Flashing (High-Rib): 400mm",
                    Description = "End RAD flashing to suit high ribbed (e.g. Trimdek) wall sheeting",

                    LengthMax = 8000.0,
                    ProfileDepth = 493.0,
                    ProfileBreadthTop = 90.0,
                    ProfileBreadthBottom = 125.0,
                    Thickness = 0.55
                }.Save();

                #endregion // End RAD Flashing: High Profile


                #region End RAD Flashing: Corrugated

                new CFlashing(environment)
                {
                    Id = ENTITYID_YLSM_ER15C,
                    InitialState = ObjectInitState.New,

                    PartNumber = "YLSM-ER15C",
                    PartTitle = "End RAD Flashing (Corrugated): 150mm",
                    Description = "End RAD flashing to suit corrugated wall sheeting",

                    LengthMax = 8000.0,
                    ProfileDepth = 233.0,
                    ProfileBreadthTop = 110.0,
                    ProfileBreadthBottom = 65.0,
                    Thickness = 0.55
                }.Save();

                new CFlashing(environment)
                {
                    Id = ENTITYID_YLSM_ER20C,
                    InitialState = ObjectInitState.New,

                    PartNumber = "YLSM-ER20C",
                    PartTitle = "End RAD Flashing (Corrugated): 200mm",
                    Description = "End RAD flashing to suit corrugated wall sheeting",

                    LengthMax = 8000.0,
                    ProfileDepth = 283.0,
                    ProfileBreadthTop = 110.0,
                    ProfileBreadthBottom = 75.0,
                    Thickness = 0.55
                }.Save();

                new CFlashing(environment)
                {
                    Id = ENTITYID_YLSM_ER25C,
                    InitialState = ObjectInitState.New,

                    PartNumber = "YLSM-ER25C",
                    PartTitle = "End RAD Flashing (Corrugated): 250mm",
                    Description = "End RAD flashing to suit corrugated wall sheeting",

                    LengthMax = 8000.0,
                    ProfileDepth = 333.0,
                    ProfileBreadthTop = 110.0,
                    ProfileBreadthBottom = 75.0,
                    Thickness = 0.55
                }.Save();

                new CFlashing(environment)
                {
                    Id = ENTITYID_YLSM_ER30C,
                    InitialState = ObjectInitState.New,

                    PartNumber = "YLSM-ER30C",
                    PartTitle = "End RAD Flashing (Corrugated): 300mm",
                    Description = "End RAD flashing to suit corrugated wall sheeting",

                    LengthMax = 8000.0,
                    ProfileDepth = 383.0,
                    ProfileBreadthTop = 110.0,
                    ProfileBreadthBottom = 96.0,
                    Thickness = 0.55
                }.Save();

                new CFlashing(environment)
                {
                    Id = ENTITYID_YLSM_ER35C,
                    InitialState = ObjectInitState.New,

                    PartNumber = "YLSM-ER35C",
                    PartTitle = "End RAD Flashing (Corrugated): 350mm",
                    Description = "End RAD flashing to suit corrugated wall sheeting",

                    LengthMax = 8000.0,
                    ProfileDepth = 433.0,
                    ProfileBreadthTop = 110.0,
                    ProfileBreadthBottom = 125.0,
                    Thickness = 0.55
                }.Save();

                new CFlashing(environment)
                {
                    Id = ENTITYID_YLSM_ER40C,
                    InitialState = ObjectInitState.New,

                    PartNumber = "YLSM-ER40C",
                    PartTitle = "End RAD Flashing (Corrugated): 400mm",
                    Description = "End RAD flashing to suit corrugated wall sheeting",

                    LengthMax = 8000.0,
                    ProfileDepth = 483.0,
                    ProfileBreadthTop = 110.0,
                    ProfileBreadthBottom = 125.0,
                    Thickness = 0.55
                }.Save();

                #endregion // End RAD Flashing: Corrugated

            }

            #endregion Base Data

        }
        
        #endregion

    }
}
