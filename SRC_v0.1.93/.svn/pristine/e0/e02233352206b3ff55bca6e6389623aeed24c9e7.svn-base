using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using ForeSite.CMF.Entities.Inventory.SupplierParts;
using ForeSite.Designer.MaterialList;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.RSCMFV1;
using Resolv.CMF.Storage;

namespace ForeSite.CMF.Entities.Inventory.Parts.LinearMetal
{
    public class TopHatSteel : LinearMetal
    {
        #region Constants

        protected const string PROPNAME_ProfileBreadthCrown = "TopHatSteel.ProfileBreadthCrown";

        #endregion


        /// <summary>
        /// Instantiate a new Top Hat Part, using the default Entity class (if no other class 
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
        public TopHatSteel(CMFEnvironment environment, EntityInitArgs args = null)
            : base(environment, environment.Root.Id, TopHatSteel.EntityType.CMF_ClassName, args)
        {
        }




        /// <summary>
        /// Specifies the "top to bottom" distance between the "base" and the "crown" of the 
        /// top hat profile
        /// </summary>
        public double ProfileDepth
        {
            get { return GetSimplePropertyValue(LinearMetal.EntityType.PROPNAME_ProfileDepth, 0.0); }
            set { SetSimplePropertyValue(LinearMetal.EntityType.PROPNAME_ProfileDepth, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        /// <summary>
        /// Specifies the breadth across the entire "base" of the Top-Hat profile, including the two flanges
        /// </summary>
        public double ProfileBreadthBase
        {
            get { return GetSimplePropertyValue(LinearMetal.EntityType.PROPNAME_ProfileBreadth, 0.0); }
            set { SetSimplePropertyValue(LinearMetal.EntityType.PROPNAME_ProfileBreadth, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        /// <summary>
        /// Specifies breadth across the "crown" of the Top-Hat profile. The crown is always narrower 
        /// than the base minus the width of its two flanges
        /// </summary>
        public double ProfileBreadthCrown
        {
            get { return GetSimplePropertyValue(PROPNAME_ProfileBreadthCrown, 0.0); }
            set { SetSimplePropertyValue(PROPNAME_ProfileBreadthCrown, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        /// <summary>
        /// Specifies the breadth of the flange on either side of the profile
        /// </summary>
        public double ProfileLip
        {
            get { return GetSimplePropertyValue(LinearMetal.EntityType.PROPNAME_ProfileLip, 0.0); }
            set { SetSimplePropertyValue(LinearMetal.EntityType.PROPNAME_ProfileLip, value, PropertySetArgs.SystemSpecifiedValue); }
        }



        protected void RefreshTitle()
        {
            // Get Depth to nearest 50 mm
            int depth = (int)Math.Truncate(this.ProfileDepth);
            int thickness = (int)Math.Truncate(this.Thickness * ((this.Thickness >= 1.0) ? 10.0 : 100.0));

            this.PartNumber = string.Format("TS{0:00}{1:00}", depth, thickness);

            this.PartTitle = String.Format(
                "Top-Hat steel: {0}mm (D) x {1}mm (B), {2:0.0}mm BMT", 
                this.ProfileDepth, 
                this.ProfileBreadthBase, 
                this.Thickness
            );

            this.Description = String.Format(
                "{0}mm (D)epth x {1}mm Overall (B)readth at (Open) Base, {2:0.0}mm Base Metal Thickness",
                this.ProfileDepth,
                this.ProfileBreadthBase,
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
                || (propertyName == TopHatSteel.EntityType.PROPNAME_ProfileBreadthCrown)
                || (propertyName == LinearMetal.EntityType.PROPNAME_ProfileLip)
                )
            {
                RefreshTitle();
            }
                
        }


        #region Entity Type Declaration

        public new class EntityType : Entity.EntityTypeBase
        {
            #region CMF Constants

            public const string CMF_ClassName = "ForeSite.Inventory.TopHatSteel";

            public static readonly Guid CMF_ClassId = new Guid("0D510F21-2F5F-4DF5-A91F-C73279DAE662");
            public static readonly Guid CMF_SchemaId = new Guid("568CC0E5-5A11-46FB-9BAB-015F5EB69042");

            public static readonly string PROPNAME_ProfileBreadthCrown = TopHatSteel.PROPNAME_ProfileBreadthCrown;
            public static readonly Guid PROPID_ProfileBreadthCrown = new Guid("425A3ED3-F164-4D3C-92BC-71418556DF61");

            #endregion


            #region EntityType Implementation

            public EntityType(CMFSystem system)
                : base(system)
            {
            }

            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                return new TopHatSteel(environment, args);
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
                    Id = PROPID_ProfileBreadthCrown,
                    Domain = environment.Root,
                    Name = PROPNAME_ProfileBreadthCrown,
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
                    var profileBreadthCrownProperty = environment.Properties[TopHatSteel.EntityType.PROPID_ProfileBreadthCrown];
                    var profileBreadthProperty = environment.Properties[LinearMetal.EntityType.PROPID_ProfileBreadth];
                    var profileDepthProperty = environment.Properties[LinearMetal.EntityType.PROPID_ProfileDepth];
                    var profileLipProperty = environment.Properties[LinearMetal.EntityType.PROPID_ProfileLip];

                // STEP 2: Create new objects
                    new Resolv.CMF.Schema.Schema(environment)
                    {
                        Id = CMF_SchemaId,
                        Domain = environment.Root,
                        Name = CMF_ClassName,
                        InitialState = ObjectInitState.New,

                        Title = "Top-Hat Steel",
                        Description = "Master Part Details for Top-Hat Steel",

                        PropertiesList = new[] 
                            {
                                profileBreadthCrownProperty,
                                profileBreadthProperty, // Base Breadth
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
                        EntityTypeClass = typeof(TopHatSteel.EntityType),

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
                    var profileBreadthCrownProperty = environment.Properties[PROPID_ProfileBreadthCrown];
                    var profileBreadthProperty = environment.Properties[LinearMetal.EntityType.PROPID_ProfileBreadth];
                    var profileLipProperty = environment.Properties[LinearMetal.EntityType.PROPID_ProfileLip];
                    var entityClass = environment.Classes[TopHatSteel.EntityType.CMF_ClassId];
                    //var entitySchemata = environment.Schemata[TopHatSteel.EntityType.CMF_SchemaId];

                // STEP 2: Create new objects
                    PropertySettings.SetDefaultPropertySettings(
                        profileBreadthCrownProperty,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Profile Breadth (Crown)",
                            Description = "Specifies breadth across the \"crown\" of the Top-Hat profile. The crown is always narrower than the base minus the width of its two flanges.",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                            DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                            //DefaultValue = null,
                        }
                    );

                    var profileBreadthSettings = PropertySettings.GetDuplicateDefaultPropertySettingsAs<SimplePropertySettings>(environment, profileBreadthProperty.Id);
                    profileBreadthSettings.Title = "Profile Breadth (Base)";
                    profileBreadthSettings.Description = "Specifies the breadth across the entire \"base\" of the Top-Hat profile, including the two flanges.";
                    profileBreadthSettings.IsUserEditable = true;
                    profileBreadthSettings.IsUserVisible = true;
                    profileBreadthSettings.IsGroupSettable = true;
                    entityClass.RegisterPropertySettings(
                        profileBreadthProperty,
                        profileBreadthSettings
                    );


                    var profileLipSettings = PropertySettings.GetDuplicateDefaultPropertySettingsAs<SimplePropertySettings>(environment, profileLipProperty.Id);
                    profileLipSettings.Title = "Profile Flange Size";
                    profileLipSettings.Description = "Specifies the breadth of the flange on either side of the profile.";
                    profileLipSettings.IsUserEditable = true;
                    profileLipSettings.IsUserVisible = true;
                    profileLipSettings.IsGroupSettable = true;
                    entityClass.RegisterPropertySettings(
                        profileLipProperty,
                        profileLipSettings
                    );

                // STEP 3: Save updated class definition and all required objects 
                //         (e.g. property settings overrides)
                    entityClass.Save();


                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageValueSettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                    //var firstPropertySettings = environment.Properties[PROPID_First].Settings as SimplePropertySettings;
                    //var secondPropertySettings = environment.Properties[PROPID_Second].Settings as CollectionPropertySettings;

                // STEP 2: Create new objects
                    // Nothing to do

                // RETURN: SUCCESS
                return OperationResult.Success;
            }

            #endregion // Entity Storage Initialisation

            #endregion EntityType Implementation


            public static readonly Guid ENTITYID_TS4055_unused = new Guid("BE3C4E14-86BF-4A22-99E3-B6225D77837E");
            public static readonly Guid ENTITYID_TS4075_unused = new Guid("D106CC28-17B7-4CEA-9177-1AEDA861608B");

            // Stramit Tophats are 64mm high, not 61mm
            public static readonly Guid ENTITYID_TS6160_unused = new Guid("F786AFFC-9E73-4479-875A-7CF86D17EC1E");
            public static readonly Guid ENTITYID_TH64075 = new Guid("8FF65EBA-AD97-4BE8-B6D8-D5A879F78151");
            public static readonly Guid ENTITYID_TH64100 = new Guid("9311CD8B-3B35-4AE5-825F-854D2BC79A11");
            public static readonly Guid ENTITYID_TH64120 = new Guid("6798A052-C23F-44F6-A2DC-7C547F4FE863");

            public static readonly Guid ENTITYID_TH96075 = new Guid("F1B4F434-A8A0-449C-8217-F0EC7D37A90E");
            public static readonly Guid ENTITYID_TH96100 = new Guid("737A6CCE-D22A-4102-8B6A-DF017C1F18F8");
            public static readonly Guid ENTITYID_TH96120 = new Guid("17E57840-C689-4C36-9DD9-E858D33EDB9C");

            // Unsure what these are used for - possibly only mezzanine floors
            public static readonly Guid ENTITYID_TH12070 = new Guid("FF80127C-8B96-400F-B944-D6E045C69B24");
            public static readonly Guid ENTITYID_TH12090 = new Guid("516BF672-5309-46B2-A48A-34E13BC628CF");
            public static readonly Guid ENTITYID_TH120120 = new Guid("CEA9CACF-DFC2-4EFE-8740-1B35081098EC");

            /// <summary>
            /// Initialises standard C-Section sizes
            /// </summary>
            /// <param name="environment"></param>
            public static void CreateBaseData(StorageSchemaStatusInfo status, CMFEnvironment environment)
            {


                // TS 40 Items
                    new TopHatSteel(environment)
                    {
                        Id = ENTITYID_TS4055_unused,
                        InitialState = ObjectInitState.New,

                        
                        ProfileBreadthCrown = 32.0,
                        ProfileBreadthBase = 75.0,
                        ProfileLip = 12.0,
                        ProfileDepth = 40.0,
                        Thickness = 0.55,
                    }.Save();
                    

                    new TopHatSteel(environment)
                    {
                        Id = ENTITYID_TS4075_unused,
                        InitialState = ObjectInitState.New,

                        
                        ProfileBreadthCrown = 32.0,
                        ProfileBreadthBase = 75.0,
                        ProfileLip = 12.0,
                        ProfileDepth = 40.0,
                        Thickness = 0.75,
                    }.Save();
                    

                // TS 61 Items
                    // NOTE: Lysaght Spec is for 102.5mm - however actual delivered size is closer to 100mm and cyclonic 
                    //       engineering assumes 100mm width to fit 900mm window between two 1000mm spaced girts
                    new TopHatSteel(environment)
                    {
                        Id = ENTITYID_TS6160_unused,
                        InitialState = ObjectInitState.New,

                        
                        ProfileBreadthCrown = 36.5,
                        ProfileBreadthBase = 100.0,     
                        ProfileLip = 14.0,
                        ProfileDepth = 61.0,
                        Thickness = 0.60,
                    }.Save();
                    

                    new TopHatSteel(environment)
                    {
                        Id = ENTITYID_TH64075,
                        InitialState = ObjectInitState.New,

                        
                        ProfileBreadthCrown = 36.5,
                        ProfileBreadthBase = 100.0,
                        ProfileLip = 14.0,
                        ProfileDepth = 61.0,
                        Thickness = 0.75,
                    }.Save();
                    

                    new TopHatSteel(environment)
                    {
                        Id = ENTITYID_TH64100,
                        InitialState = ObjectInitState.New,

                        
                        ProfileBreadthCrown = 36.5,
                        ProfileBreadthBase = 100.0,
                        ProfileLip = 14.0,
                        ProfileDepth = 61.0,
                        Thickness = 1.0,
                    }.Save();
                    

                    new TopHatSteel(environment)
                    {
                        Id = ENTITYID_TH64120,
                        InitialState = ObjectInitState.New,

                        
                        ProfileBreadthCrown = 36.5,
                        ProfileBreadthBase = 100.0,
                        ProfileLip = 14.0,
                        ProfileDepth = 61.0,
                        Thickness = 1.20,
                    }.Save();
                    

                // TS 96 Items
                    new TopHatSteel(environment)
                    {
                        Id = ENTITYID_TH96075,
                        InitialState = ObjectInitState.New,

                        
                        ProfileBreadthCrown = 32.0,
                        ProfileBreadthBase = 117.0,
                        ProfileLip = 14.0,
                        ProfileDepth = 96.0,
                        Thickness = 0.75,
                    }.Save();
                    

                    new TopHatSteel(environment)
                    {
                        Id = ENTITYID_TH96100,
                        InitialState = ObjectInitState.New,

                        
                        ProfileBreadthCrown = 32.0,
                        ProfileBreadthBase = 117.0,
                        ProfileLip = 14.0,
                        ProfileDepth = 96.0,
                        Thickness = 1.0,
                    }.Save();
                    

                    new TopHatSteel(environment)
                    {
                        Id = ENTITYID_TH96120,
                        InitialState = ObjectInitState.New,

                        
                        ProfileBreadthCrown = 32.0,
                        ProfileBreadthBase = 117.0,
                        ProfileLip = 14.0,
                        ProfileDepth = 96.0,
                        Thickness = 1.2,
                    }.Save();
                    

                // TS 120 Items
                    new TopHatSteel(environment)
                    {
                        Id = ENTITYID_TH12070,
                        InitialState = ObjectInitState.New,

                        
                        ProfileBreadthCrown = 40.0,
                        ProfileBreadthBase = 150.0,
                        ProfileLip = 26.0,
                        ProfileDepth = 120.0,
                        Thickness = 0.70,
                    }.Save();
                    

                    new TopHatSteel(environment)
                    {
                        Id = ENTITYID_TH12090,
                        InitialState = ObjectInitState.New,

                        
                        ProfileBreadthCrown = 40.0,
                        ProfileBreadthBase = 150.0,
                        ProfileLip = 26.0,
                        ProfileDepth = 120.0,
                        Thickness = 0.90,
                    }.Save();
                    

                    new TopHatSteel(environment)
                    {
                        Id = ENTITYID_TH120120,
                        InitialState = ObjectInitState.New,

                        
                        ProfileBreadthCrown = 40.0,
                        ProfileBreadthBase = 150.0,
                        ProfileLip = 26.0,
                        ProfileDepth = 120.0,
                        Thickness = 1.0,
                    }.Save();
                    
            }
        }

        #endregion


    }
}
