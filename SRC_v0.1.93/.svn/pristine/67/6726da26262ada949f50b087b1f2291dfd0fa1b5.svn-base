using System;
using ForeSite.CMF.Entities.Inventory.SupplierParts;
using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.Drawing;
using ForeSite.Designer.ViewModel;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.RSCMFV1;
using Resolv.CMF.Storage;

namespace ForeSite.CMF.Entities.Inventory.Parts.Openings
{
    public abstract class OpeningPart : Part
    {
        #region Constants

        #endregion


        #region Field Declarations

        private string _parameters;

        #endregion // Field Declarations


        #region Constructors

        /// <summary>
        /// Constructor available to subclasses for instantiation using default entity class
        /// </summary>
        /// <param name="environment"></param>
        /// <param name="defaultDomainId">Default domain ID for entity and class reference</param>
        /// <param name="defaultClassName">Default class name to use. If a class is specified in the EntityInitArgs it will be used instead</param>
        /// <param name="args"></param>
        protected OpeningPart(CMFEnvironment environment, Guid defaultDomainId, string defaultClassName, EntityInitArgs args = null)
            : base(environment, defaultDomainId, defaultClassName, args)
        {
        }

        #endregion // Constructors



        #region Properties

        public abstract bool IsFixedSize { get; }

        #endregion




        #region Rendering Methods

        public abstract ModelPlane[] GetModelPlanesForOrtho(Opening opening, DrawingLayer layer, DrawingController drawingController);

        public abstract ModelPlane[] GetModelPlanesForPlan(Opening opening, DrawingLayer layer, DrawingController drawingController);

        //public abstract bool IsRenderable { get; }

        #endregion Rendering Methods




        #region CMF Properties

        public string Parameters
        {
            get { return _parameters; }
            set { SetSimplePropertyValue(EntityType.PROPNAME_Parameters, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        #endregion


        #region CMF Methods

        protected override bool DoTryGetClrPropertyValue(string clrPropertyName, out object value)
        {
            switch (clrPropertyName)
            {
                case "Parameters":
                    value = this.Parameters;
                    return true;

                default:
                    return base.DoTryGetClrPropertyValue(clrPropertyName, out value);
            }
        }

        protected override bool DoTrySetClrPropertyValue(string clrPropertyName, object value)
        {
            switch (clrPropertyName)
            {
                case "Parameters":
                    this._parameters = (value != null) ? value.ToString() : null;
                    return true;

                default:
                    return base.DoTrySetClrPropertyValue(clrPropertyName, value);
            }
        }

        #endregion // CMF Methods




        #region Entity Type Definition

        public new class EntityType : EntityTypeBase
        {
            #region CMF Constants

            public static readonly Guid CMF_CLASSID = new Guid("959523DF-3122-4C2A-8DA3-466197E72D3B");
            public static readonly string CMF_CLASSNAME = "ForeSite.Inventory.OpeningPart";

            public static readonly Guid CMF_SCHEMAID = new Guid("1896CFF7-4354-4C16-8ECB-7564412752B5");
            public static readonly string CMF_SCHEMANAME = CMF_CLASSNAME;

            public static readonly string PROPNAME_Parameters = "OpeningPart.Parameters";
            public static readonly Guid PROPID_Parameters = new Guid("D8F138DD-404E-4337-A09B-1E2705D32568");

            #endregion // CMF Constants


            public EntityType(CMFSystem system)
                : base(system)
            {
            }

            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                string className = (args != null && args.Class != null) ? args.Class.Name : CMF_CLASSNAME;
                throw new InvalidOperationException(String.Format("Cannot create a new entity of the type \"{0}\", because the class is abstract!", className));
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
                    Id = PROPID_Parameters,
                    Domain = environment.Root,
                    Name = PROPNAME_Parameters,
                    InitialState = ObjectInitState.New,

                    Type = PropertyTypes.Simple,
                    ValueType = ValueTypes.String,
                    StorageType = PropertyStorageType.CLRStorage,
                    ClrPropertyName = "Parameters"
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
                    Name = CMF_SCHEMANAME,
                    InitialState = ObjectInitState.New,

                    Title = "Opening Part Properties",
                    Description = "Properties common to all opening parts (e.g. rendering parameters)",

                    PropertiesList = new[] 
					{
                        environment.Properties[PROPID_Parameters],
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

                        BaseId = Part.EntityType.CMF_CLASSID,

                        Title = "Opening Part",
                        Description = "Master opening part definition (such as a door or window)",

                        IsAbstract = true,

                        SchemataList = new[]
                        {
                            environment.Schemata[CMF_SCHEMAID]
                        },

                        EntityTypeClass = typeof(EntityType),

                    }.Save(new CMFObjectSaveArgs { Depth = ObjectTreeDepth.AllReferenced });


                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStoragePropertySettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                PropertySettings.SetDefaultPropertySettings(
                    PROPID_Parameters,
                    new SimplePropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Parameters",
                        Description = "Custom parameters affecting the opening definition. The exact format and combination of parameters will depend on the end Supplier Part implementation.",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                        //DefaultValue = null,
                    }
                );

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageValueSettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                ValueSettings.SetDefaultValueSettings(
                    PROPID_Parameters,
                    new StringValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        AcceptsReturn = false,
                        MinimumLength = 0,
                        MaximumLength = 255,
                        IsOptional = true
                    }
                );

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            #endregion // Storage Initialisation
        }

        #endregion // Entity Type Implementation

    }
}
