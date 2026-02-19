using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using ForeSite.CMF.Entities.Inventory.SupplierParts;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Storage;

namespace ForeSite.CMF.Entities.Inventory.Parts.LinearMetal
{
    public abstract class LinearMetal : Part
    {

        #region CMF Constants

        protected const string PROPNAME_ProfileLip = "LinearMetal.ProfileLip";
        protected const string PROPNAME_ProfileDepth = "LinearMetal.ProfileDepth";
        protected const string PROPNAME_ProfileBreadth = "LinearMetal.ProfileBreadth";
        protected const string PROPNAME_LengthMax = "LinearMetal.LengthMax";
        protected const string PROPNAME_Thickness = "LinearMetal.Thickness";

        #endregion // CMF Constants



        #region Constructors

        protected LinearMetal(CMFEnvironment environment, Guid domainId, string className, EntityInitArgs args = null)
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

        #endregion // Part Implementation




        #region CMF Properties

        public double Thickness
        {
            get { return GetSimplePropertyValue(LinearMetal.EntityType.PROPNAME_Thickness, 0.0); }
            set { SetSimplePropertyValue(LinearMetal.EntityType.PROPNAME_Thickness, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public double LengthMax
        {
            get { return GetSimplePropertyValue(LinearMetal.EntityType.PROPNAME_LengthMax, 0.0); }
            set { SetSimplePropertyValue(LinearMetal.EntityType.PROPNAME_LengthMax, value, PropertySetArgs.SystemSpecifiedValue); }
        }


        public double? ProfileOverallDepth
        {
            get {
                return !this.Class.ContainsProperty(PROPNAME_ProfileDepth)
                           ? (double?) null
                           : GetSimplePropertyValue(PROPNAME_ProfileDepth, 0.0);
            }
        }

        public double? ProfileOverallBreadth
        {
            get {
                return !this.Class.ContainsProperty(PROPNAME_ProfileBreadth)
                           ? (double?) null
                           : GetSimplePropertyValue(PROPNAME_ProfileBreadth, 0.0);
            }
        }

        #endregion CMF Properties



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

            public static readonly Guid CMF_SCHEMAID = new Guid("3F63ACEA-1DF6-4446-90F8-C8A2EED226E7");

            public static readonly Guid CMF_CLASSID = new Guid("1519F186-CC00-4AEB-B1D4-004F9554C1E1");
            public const string CMF_CLASSNAME = "ForeSite.Inventory.LinearMetal";

            public const string PROPNAME_LengthMax = LinearMetal.PROPNAME_LengthMax;
            public static readonly Guid PROPID_LengthMax = new Guid("7F178436-B4E8-4195-849A-4EBBAE4D1192");

            public const string PROPNAME_Thickness = LinearMetal.PROPNAME_Thickness;
            public static readonly Guid PROPID_Thickness = new Guid("F56F0E1D-8CDD-4A7E-B55F-9FB56B3CC72B");


            public static readonly string PROPNAME_ProfileBreadth = LinearMetal.PROPNAME_ProfileBreadth;
            public static readonly Guid PROPID_ProfileBreadth = new Guid("5AA66F76-1010-4923-95D6-D9B42D55BD93");

            public static readonly string PROPNAME_ProfileDepth = LinearMetal.PROPNAME_ProfileDepth;
            public static readonly Guid PROPID_ProfileDepth = new Guid("B45F2327-8EA9-4DC0-92F8-E8080E6E6470");

            public static readonly string PROPNAME_ProfileLip = LinearMetal.PROPNAME_ProfileLip;
            public static readonly Guid PROPID_ProfileLip = new Guid("FDC710A6-A55E-49DE-B836-937B8A05FB5E");

            #endregion // CMF Constants


            public EntityType(CMFSystem system)
                : base(system)
            {
            }

            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                throw new Exception("Cannot directly instantiate LinearMetal entities (class is abstract)");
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
                    Id = PROPID_LengthMax,
                    Domain = environment.Root,
                    Name = PROPNAME_LengthMax,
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
                    Id = PROPID_ProfileBreadth,
                    Domain = environment.Root,
                    Name = PROPNAME_ProfileBreadth,
                    InitialState = ObjectInitState.New,

                    Type = SimplePropertyType.Instance,
                    ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.Float,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();

                new Property(environment)
                {
                    Id = PROPID_ProfileDepth,
                    Domain = environment.Root,
                    Name = PROPNAME_ProfileDepth,
                    InitialState = ObjectInitState.New,

                    Type = SimplePropertyType.Instance,
                    ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.Float,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();

                new Property(environment)
                {
                    Id = PROPID_ProfileLip,
                    Domain = environment.Root,
                    Name = PROPNAME_ProfileLip,
                    InitialState = ObjectInitState.New,

                    Type = SimplePropertyType.Instance,
                    ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.Float,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();

                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageSchemata(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                    var lengthMaxProperty = environment.Properties[PROPID_LengthMax];
                    var thicknessProperty = environment.Properties[PROPID_Thickness];

                // STEP 2: Create new objects
                    new Schema(environment)
                    {
                        Id = CMF_SCHEMAID,
                        Domain = environment.Root,
                        Name = CMF_CLASSNAME,
                        InitialState = ObjectInitState.New,

                        Title = "Linear Metal",
                        Description = "Linear Metal is used for framing purposes, being formed by rolling sheetmetal into a \"profile\". The Linear Metal class is the base class containing properties commoon to all types of linear metal (e.g. C-Section, Z-Section, Tophat etc)",

                        PropertiesList = new[] 
                            {
                                lengthMaxProperty,
                                thicknessProperty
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

                        IsAbstract = true,
                        EntityTypeClass = typeof(LinearMetal.EntityType),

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
                    var lengthMaxProperty = environment.Properties[PROPID_LengthMax];
                    var thicknessProperty = environment.Properties[PROPID_Thickness];

                    var profileBreadthProperty = environment.Properties[PROPID_ProfileBreadth];
                    var profileDepthProperty = environment.Properties[PROPID_ProfileDepth];
                    var profileLipProperty = environment.Properties[PROPID_ProfileLip];

                // STEP 2: Create new objects
                    lengthMaxProperty.Settings = new SimplePropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Maximum Length",
                        Description = "Specifies the maximum length this section of steel is available in",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsReadOnly = false,
                        IsGroupSettable = false,
                        DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                        //DefaultValue = null,
                    };
                    lengthMaxProperty.Save();

                    thicknessProperty.Settings = new SimplePropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Metal Thickness (mm)",
                        Description = "Specifies the thickness of the sheetmetal used (in millimetres)",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                        //DefaultValue = null,
                    };
                    thicknessProperty.Save();


                    profileBreadthProperty.Settings = new SimplePropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Profile Breadth (mm)",
                        Description = "Specifies the breadth (B) of the overall profile (in millimetres)",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                        //DefaultValue = null,
                    };
                    profileBreadthProperty.Save();


                    profileDepthProperty.Settings = new SimplePropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Profile Depth (mm)",
                        Description = "Specifies the depth (D) of the overall profile (in millimetres)",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                        //DefaultValue = null,
                    };
                    profileDepthProperty.Save();

                    profileLipProperty.Settings = new SimplePropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Profile Lip (mm)",
                        Description = "Specifies the size of the foolded Lip(s) (L) within the profile (in millimetres)",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                        //DefaultValue = null,
                    };
                    profileLipProperty.Save();


                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageValueSettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                //var firstPropertySettings = environment.Properties[PROPID_First].Settings as SimplePropertySettings;
                //var secondPropertySettings = environment.Properties[PROPID_Second].Settings as CollectionPropertySettings;

                // STEP 2: Create new objects
                // TODO: Implement this
                return OperationResult.Success | OperationResult.Cancelled;

                throw new NotImplementedException();

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            #endregion // Storage Initialisation

        }

        #endregion // Entity Type Definition


    }
}
