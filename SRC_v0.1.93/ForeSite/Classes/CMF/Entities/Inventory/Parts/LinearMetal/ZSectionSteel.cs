using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using ForeSite.CMF.Entities.Inventory.SupplierParts;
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
    public class ZSectionSteel : LinearMetal
    {
        protected const string PROPNAME_ProfileBreadthF = "ZSectionSteel.ProfileBreadthF";
        protected const string PROPNAME_ProfileBreadthE = "ZSectionSteel.ProfileBreadthE";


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
        public ZSectionSteel(CMFEnvironment environment, EntityInitArgs args = null)
            : base(environment, environment.Root.Id, EntityType.CMF_ClassName, args)
        {
        }




        public double ProfileDepth
        {
            get { return GetSimplePropertyValue(LinearMetal.EntityType.PROPNAME_ProfileDepth, 0.0); }
            set { SetSimplePropertyValue(LinearMetal.EntityType.PROPNAME_ProfileDepth, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public double ProfileBreadth
        {
            get { return this.ProfileBreadthE + this.ProfileBreadthF - this.Thickness; }
        }

        public double ProfileBreadthF
        {
            get { return GetSimplePropertyValue(PROPNAME_ProfileBreadthF, 0.0); }
            set { SetSimplePropertyValue(PROPNAME_ProfileBreadthF, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public double ProfileBreadthE
        {
            get { return GetSimplePropertyValue(PROPNAME_ProfileBreadthE, 0.0); }
            set { SetSimplePropertyValue(PROPNAME_ProfileBreadthE, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public double ProfileLip
        {
            get { return GetSimplePropertyValue(LinearMetal.EntityType.PROPNAME_ProfileLip, 0.0); }
            set { SetSimplePropertyValue(LinearMetal.EntityType.PROPNAME_ProfileLip, value, PropertySetArgs.SystemSpecifiedValue); }
        }



        protected void RefreshTitle()
        {
            // Get Depth to nearest 50 mm
            int depth = 50 * (int)Math.Round(this.ProfileDepth / 50.0);
            int thickness = (int)Math.Truncate(this.Thickness * 10.0);

            this.PartNumber = string.Format("Z{0:000}{1:00}", depth, thickness);

            this.PartTitle = String.Format(
                "Z-Section steel: {0}mm (D) x {1}mm (B), {2:0.0}mm BMT",
                this.ProfileDepth,
                this.ProfileBreadth,
                this.Thickness
            );

            this.Description = String.Format(
                "{0}mm (D)epth x {1}mm (B)readth, {2:0.0}mm Base Metal Thickness",
                this.ProfileDepth,
                this.ProfileBreadth,
                this.Thickness
            );
        }

        protected override PartUsage DoNewPartUsage(CMFEnvironment environment)
        {
            return new GenericPartUsage(environment);
        }

        protected override Class DoGetSupplierPartClass(CMFEnvironment environment)
        {
            return environment.Classes[GenericSupplierPart.EntityType.CMF_CLASSID];
        }

        protected override void OnEntityPropertyChanged(EntityPropertyChangedArgs e)
        {
            base.OnEntityPropertyChanged(e);

            // Re-Generate Title based on dependencies
            var propertyName = (e != null && e.Property != null) ? e.Property.Name : "";
            if (
                (propertyName == LinearMetal.EntityType.PROPNAME_Thickness)
                || (propertyName == LinearMetal.EntityType.PROPNAME_ProfileDepth)
                || (propertyName == LinearMetal.EntityType.PROPNAME_ProfileBreadth)
                )
            {
                RefreshTitle();
            }

        }


        #region Entity Type Declaration

        public new class EntityType : Entity.EntityTypeBase
        {
            #region CMF Constants

            public const string CMF_ClassName = "ForeSite.Inventory.ZSectionSteel";

            public static readonly Guid CMF_ClassId = new Guid("2F030BA9-C5AF-4956-B61D-FE667C677BBA");
            public static readonly Guid CMF_SchemaId = new Guid("6DEB8776-ABBD-416D-A076-C02D0CDF35BB");

            public static readonly string PROPNAME_ProfileBreadthF = ZSectionSteel.PROPNAME_ProfileBreadthF;
            public static readonly Guid PROPID_ProfileBreadthF = new Guid("AD2B822C-BAA0-4D63-BC1A-316ABD1D8D0B");

            public static readonly string PROPNAME_ProfileBreadthE = ZSectionSteel.PROPNAME_ProfileBreadthE;
            public static readonly Guid PROPID_ProfileBreadthE = new Guid("F054B2CF-9973-4828-BF6A-BFC966B588E8");

            #endregion


            #region EntityType Implementation

            public EntityType(CMFSystem system)
                : base(system)
            {
            }

            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                return new ZSectionSteel(environment, args);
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
                    Id = PROPID_ProfileBreadthF,
                    Domain = environment.Root,
                    Name = PROPNAME_ProfileBreadthF,
                    InitialState = ObjectInitState.New,

                    Type = SimplePropertyType.Instance,
                    ValueType = ValueTypes.Float,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();

                new Property(environment)
                {
                    Id = PROPID_ProfileBreadthE,
                    Domain = environment.Root,
                    Name = PROPNAME_ProfileBreadthE,
                    InitialState = ObjectInitState.New,

                    Type = SimplePropertyType.Instance,
                    ValueType = ValueTypes.Float,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageSchemata(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                    var profileBreadthFProperty = environment.Properties[ZSectionSteel.EntityType.PROPID_ProfileBreadthF];
                    var profileBreadthEProperty = environment.Properties[ZSectionSteel.EntityType.PROPID_ProfileBreadthE];

                    var profileDepthProperty = environment.Properties[LinearMetal.EntityType.PROPID_ProfileDepth];
                    var profileLipProperty = environment.Properties[LinearMetal.EntityType.PROPID_ProfileLip];

                // STEP 2: Create new objects
                new Resolv.CMF.Schema.Schema(environment)
                {
                    Id = CMF_SchemaId,
                    Domain = environment.Root,
                    Name = CMF_ClassName,
                    InitialState = ObjectInitState.New,

                    Title = "Z-Section Steel",
                    Description = "Master Part Details for Z-Section Steel",

                    PropertiesList = new[] 
                            {
                                profileBreadthFProperty,
                                profileBreadthEProperty,
                                profileDepthProperty,
                                profileLipProperty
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

                        BaseId = LinearMetal.EntityType.CMF_CLASSID,

                        Title = schema.Title,
                        Description = schema.Description,
                        EntityTypeClass = typeof(ZSectionSteel.EntityType),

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
                // STEP 1: Get references to dependencies
                var profileBreadthFProperty = environment.Properties[PROPID_ProfileBreadthF];
                var profileBreadthEProperty = environment.Properties[PROPID_ProfileBreadthE];

                // STEP 2: Create new objects
                    profileBreadthFProperty.Settings = new SimplePropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Profile Breadth (F)",
                        Description = "Specifies the \"Left/Top\" Profile Breadth (Measurement 'F')",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                        //DefaultValue = null,
                    };
                    profileBreadthFProperty.Save();

                    profileBreadthEProperty.Settings = new SimplePropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Profile Breadth (E)",
                        Description = "Specifies the \"Bottom/Right\" Profile Breadth (Measurement 'E')",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                        //DefaultValue = null,
                    };
                    profileBreadthEProperty.Save();


                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageValueSettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                //var firstPropertySettings = environment.Properties[PROPID_First].Settings as SimplePropertySettings;
                //var secondPropertySettings = environment.Properties[PROPID_Second].Settings as CollectionPropertySettings;

                // STEP 2: Create new objects
                    ValueSettings.SetDefaultValueSettings(
                        PROPID_ProfileBreadthF, 
                        new NumericValueSettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            IsOptional = false,
                            AllowedRange = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 1000.0)
                        }
                    );

                    ValueSettings.SetDefaultValueSettings(
                        PROPID_ProfileBreadthE,
                        new NumericValueSettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            IsOptional = false,
                            AllowedRange = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 1000.0)
                        }
                    );

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            #endregion // Entity Storage Initialisation

            #endregion EntityType Implementation



            public static readonly Guid ENTITYID_Z10010 = new Guid("4AD96E65-7031-4700-B0FF-BB9250F8BD49");
            public static readonly Guid ENTITYID_Z10012 = new Guid("A9E4CDC5-FDEE-4B39-A0AC-1A540F0D7A6F");
            public static readonly Guid ENTITYID_Z10015 = new Guid("9CC18D68-10F0-45C2-AD07-2C0B286C6BBB");
            public static readonly Guid ENTITYID_Z10019 = new Guid("7A880B96-77F3-42A7-B6B0-EFC653514AB7");

            public static readonly Guid ENTITYID_Z15012 = new Guid("965E4EC5-6EC2-46A0-8EC8-97366AA5B919");
            public static readonly Guid ENTITYID_Z15015 = new Guid("3353B901-0FEF-4C09-8A9A-82263FCBB28D");
            public static readonly Guid ENTITYID_Z15019 = new Guid("A9627E10-0C70-4118-9193-ADC2F5615215");
            public static readonly Guid ENTITYID_Z15024 = new Guid("75DF597D-2C24-4B38-8FF2-6AE3B24ECC95");

            public static readonly Guid ENTITYID_Z20015 = new Guid("D73ECBFA-A243-48FE-AB8B-B21B910C7CBB");
            public static readonly Guid ENTITYID_Z20019 = new Guid("8A87D21A-7829-491E-8C26-58069A1DA27A");
            public static readonly Guid ENTITYID_Z20024 = new Guid("692CDBF3-1A38-4E64-9B9A-0237BB6D915D");

            public static readonly Guid ENTITYID_Z25015 = new Guid("811BCEDA-F07F-4A09-A949-75AA424BE00D");
            public static readonly Guid ENTITYID_Z25019 = new Guid("6B920035-D853-45A7-B40F-092512B4599F");
            public static readonly Guid ENTITYID_Z25024 = new Guid("952C3E09-8EA3-41D9-BA04-782D2923B84F");
            public static readonly Guid ENTITYID_Z25030 = new Guid("78BEB628-3D43-43A6-8BF9-901D158E6822");

            public static readonly Guid ENTITYID_Z30024 = new Guid("5C077F4F-E061-47BF-BBC2-A5C0182496C5");
            public static readonly Guid ENTITYID_Z30030 = new Guid("C1150BEC-CE75-4BFE-BB59-ACFFE8645BE6");

            public static readonly Guid ENTITYID_Z35030 = new Guid("C8BE26EC-237C-4E15-8A87-C921B0CC0741");


            public static readonly Guid ENTITYID_SZ30019 = new Guid("47161562-2F87-4889-ACF0-C3C733759665");
            public static readonly Guid ENTITYID_SZ30024 = new Guid("F559FFB5-0435-4FB8-8016-4DD9758EC787");
            public static readonly Guid ENTITYID_SZ30030 = new Guid("DFA11B36-72C8-4760-9888-2520CDA9FACE");

            public static readonly Guid ENTITYID_SZ35024 = new Guid("AA03CBB8-8AF6-4600-A221-B63FA1557610");
            public static readonly Guid ENTITYID_SZ35030 = new Guid("70822EE3-A134-4C2F-B7A2-587E5BF921E2");

            public static readonly Guid ENTITYID_SZ40024 = new Guid("53C317C0-E7CA-4C18-86C1-5313BDFEA702");
            public static readonly Guid ENTITYID_SZ40030 = new Guid("EF722324-666B-4B44-A31C-86C3B92BCBBC");
            public static readonly Guid ENTITYID_SZ40032 = new Guid("2A2A976D-849A-4147-84C4-CDABE362BB48");


            /// <summary>
            /// Initialises standard C-Section sizes
            /// </summary>
            /// <param name="environment"></param>
            public static void CreateBaseData(StorageSchemaStatusInfo status, CMFEnvironment environment)
            {
                new ZSectionSteel(environment)
                {
                    Id = ENTITYID_Z10010,
                    InitialState = ObjectInitState.New,

                    
                    ProfileBreadthE = 53,
                    ProfileBreadthF = 49,
                    ProfileDepth = 102,
                    ProfileLip = 12.5,
                    Thickness = 1.0,
                }.Save();
                
                new ZSectionSteel(environment)
                {
                    Id = ENTITYID_Z10012,
                    InitialState = ObjectInitState.New,

                    
                    ProfileBreadthE = 53,
                    ProfileBreadthF = 49,
                    ProfileDepth = 102,
                    ProfileLip = 12.5,
                    Thickness = 1.2,
                }.Save();
                
                new ZSectionSteel(environment)
                {
                    Id = ENTITYID_Z10015,
                    InitialState = ObjectInitState.New,

                    
                    ProfileBreadthE = 53,
                    ProfileBreadthF = 49,
                    ProfileDepth = 102,
                    ProfileLip = 13.5,
                    Thickness = 1.5,
                }.Save();
                
                new ZSectionSteel(environment)
                {
                    Id = ENTITYID_Z10019,
                    InitialState = ObjectInitState.New,

                    
                    ProfileBreadthE = 53,
                    ProfileBreadthF = 49,
                    ProfileDepth = 102,
                    ProfileLip = 124.5,
                    Thickness = 1.9,
                }.Save();
                

                // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -

                new ZSectionSteel(environment)
                {
                    Id = ENTITYID_Z15012,
                    InitialState = ObjectInitState.New,

                    
                    ProfileBreadthE = 65,
                    ProfileBreadthF = 61,
                    ProfileDepth = 152.0,
                    ProfileLip = 15.5,
                    Thickness = 1.2,
                }.Save();
                
                new ZSectionSteel(environment)
                {
                    Id = ENTITYID_Z15015,
                    InitialState = ObjectInitState.New,

                    
                    ProfileBreadthE = 65,
                    ProfileBreadthF = 61,
                    ProfileDepth = 152.0,
                    ProfileLip = 16.5,
                    Thickness = 1.5,
                }.Save();
                
                new ZSectionSteel(environment)
                {
                    Id = ENTITYID_Z15019,
                    InitialState = ObjectInitState.New,

                    
                    ProfileBreadthE = 65,
                    ProfileBreadthF = 61,
                    ProfileDepth = 152.0,
                    ProfileLip = 17.5,
                    Thickness = 1.9,
                }.Save();
                
                new ZSectionSteel(environment)
                {
                    Id = ENTITYID_Z15024,
                    InitialState = ObjectInitState.New,

                    
                    ProfileBreadthE = 66,
                    ProfileBreadthF = 60,
                    ProfileDepth = 152.0,
                    ProfileLip = 19.5,
                    Thickness = 2.4,
                }.Save();
                

                // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -

                new ZSectionSteel(environment)
                {
                    Id = ENTITYID_Z20015,
                    InitialState = ObjectInitState.New,

                    
                    ProfileBreadthE = 79,
                    ProfileBreadthF = 74,
                    ProfileDepth = 203.0,
                    ProfileLip = 15.0,
                    Thickness = 1.5,
                }.Save();
                
                new ZSectionSteel(environment)
                {
                    Id = ENTITYID_Z20019,
                    InitialState = ObjectInitState.New,

                    
                    ProfileBreadthE = 79,
                    ProfileBreadthF = 74,
                    ProfileDepth = 203.0,
                    ProfileLip = 18.5,
                    Thickness = 1.9,
                }.Save();
                
                new ZSectionSteel(environment)
                {
                    Id = ENTITYID_Z20024,
                    InitialState = ObjectInitState.New,

                    
                    ProfileBreadthE = 79,
                    ProfileBreadthF = 73,
                    ProfileDepth = 203.0,
                    ProfileLip = 21.5,
                    Thickness = 2.4,
                }.Save();
                

                // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -


                new ZSectionSteel(environment)
                {
                    Id = ENTITYID_Z25015,
                    InitialState = ObjectInitState.New,

                    
                    ProfileBreadthE = 79,
                    ProfileBreadthF = 74,
                    ProfileDepth = 254.0,
                    ProfileLip = 16.0,
                    Thickness = 1.5,
                }.Save();

                new ZSectionSteel(environment)
                {
                    Id = ENTITYID_Z25019,
                    InitialState = ObjectInitState.New,

                    
                    ProfileBreadthE = 79,
                    ProfileBreadthF = 74,
                    ProfileDepth = 254.0,
                    ProfileLip = 18.0,
                    Thickness = 1.9,
                }.Save();
                
                new ZSectionSteel(environment)
                {
                    Id = ENTITYID_Z25024,
                    InitialState = ObjectInitState.New,

                    
                    ProfileBreadthE = 79,
                    ProfileBreadthF = 73,
                    ProfileDepth = 254.0,
                    ProfileLip = 21.0,
                    Thickness = 2.4,
                }.Save();
                

                // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -

                new ZSectionSteel(environment)
                {
                    Id = ENTITYID_Z30024,
                    InitialState = ObjectInitState.New,

                    
                    ProfileBreadthE = 100,
                    ProfileBreadthF = 93,
                    ProfileDepth = 300.0,
                    ProfileLip = 27.0,
                    Thickness = 2.4,
                }.Save();
                
                new ZSectionSteel(environment)
                {
                    Id = ENTITYID_Z30030,
                    InitialState = ObjectInitState.New,

                    
                    ProfileBreadthE = 100,
                    ProfileBreadthF = 93,
                    ProfileDepth = 300.0,
                    ProfileLip = 31.0,
                    Thickness = 3.0,
                }.Save();
                

                // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -

                new ZSectionSteel(environment)
                {
                    Id = ENTITYID_Z35030,
                    InitialState = ObjectInitState.New,

                    
                    ProfileBreadthE = 129,
                    ProfileBreadthF = 121,
                    ProfileDepth = 350.0,
                    ProfileLip = 30.0,
                    Thickness = 3.0,
                }.Save();


                // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                ZSectionSteel item;

                item = new ZSectionSteel(environment)
                {
                    Id = ENTITYID_SZ30019,
                    InitialState = ObjectInitState.New,

                    
                    ProfileBreadthE = 103.5,
                    ProfileBreadthF = 88.0,
                    ProfileDepth = 300.0,
                    ProfileLip = 26.0,
                    Thickness = 3.2,

                    PartNumber = "SZ30019",
                };
                item.PartTitle = "Supa " + item.PartTitle;
                item.Save();
                item = new ZSectionSteel(environment)
                {
                    Id = ENTITYID_SZ30024,
                    InitialState = ObjectInitState.New,

                    
                    ProfileBreadthE = 104.5,
                    ProfileBreadthF = 87.5,
                    ProfileDepth = 300.0,
                    ProfileLip = 27.0,
                    Thickness = 2.4,

                    PartNumber = "SZ30024",
                };
                item.PartTitle = "Supa " + item.PartTitle;
                item.Save();

                item = new ZSectionSteel(environment)
                {
                    Id = ENTITYID_SZ30030,
                    InitialState = ObjectInitState.New,

                    
                    ProfileBreadthE = 106.5,
                    ProfileBreadthF = 88.0,
                    ProfileDepth = 300.0,
                    ProfileLip = 28.0,
                    Thickness = 3.0,

                    PartNumber = "SZ30030",
                };
                item.PartTitle = "Supa " + item.PartTitle;
                item.Save();



                item = new ZSectionSteel(environment)
                {
                    Id = ENTITYID_SZ35024,
                    InitialState = ObjectInitState.New,

                    
                    ProfileBreadthE = 131.5,
                    ProfileBreadthF = 114,
                    ProfileDepth = 350.0,
                    ProfileLip = 31.0,
                    Thickness = 2.4,

                    PartNumber = "SZ35024",
                };
                item.PartTitle = "Supa " + item.PartTitle;
                item.Save();

                item = new ZSectionSteel(environment)
                {
                    Id = ENTITYID_SZ35030,
                    InitialState = ObjectInitState.New,

                    
                    ProfileBreadthE = 134,
                    ProfileBreadthF = 115,
                    ProfileDepth = 350.0,
                    ProfileLip = 31.0,
                    Thickness = 3.0,

                    PartNumber = "SZ35030",
                };
                item.PartTitle = "Supa " + item.PartTitle;
                item.Save();





                item = new ZSectionSteel(environment)
                           {
                               Id = ENTITYID_SZ40024,
                               InitialState = ObjectInitState.New,

                               
                               ProfileBreadthE = 131.5,
                               ProfileBreadthF = 114,
                               ProfileDepth = 400.0,
                               ProfileLip = 31.0,
                               Thickness = 2.4,

                               PartNumber = "SZ40024",
                           };
                item.PartTitle = "Supa " + item.PartTitle;
                item.Save();

                item = new ZSectionSteel(environment)
                {
                    Id = ENTITYID_SZ40030,
                    InitialState = ObjectInitState.New,

                    
                    ProfileBreadthE = 134,
                    ProfileBreadthF = 115,
                    ProfileDepth = 400.0,
                    ProfileLip = 31.0,
                    Thickness = 3.0,

                    PartNumber = "SZ40030",
                };
                item.PartTitle = "Supa " + item.PartTitle;
                item.Save();

                item = new ZSectionSteel(environment)
                {
                    Id = ENTITYID_SZ40032,
                    InitialState = ObjectInitState.New,

                    
                    ProfileBreadthE = 134.5,
                    ProfileBreadthF = 115.5,
                    ProfileDepth = 400.0,
                    ProfileLip = 31.0,
                    Thickness = 3.2,

                    PartNumber = "SZ40032",
                };
                item.PartTitle = "Supa " + item.PartTitle;
                item.Save();

            }
        }

        #endregion
    }
}
