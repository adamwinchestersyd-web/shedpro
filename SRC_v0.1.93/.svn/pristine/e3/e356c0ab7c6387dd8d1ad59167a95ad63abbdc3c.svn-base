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
    public sealed class Downpipe : Flashing
    {
        //public static readonly Guid NoDownpipeId = new Guid("37C112A0-EA72-4D29-AA04-5670107052F2");
        public static readonly Guid RectangularDownpipe100x75Id = new Guid("03F6DBDA-7556-4360-94C4-0A163EB237B4");

        public static readonly double DownpipeBottomClearance = 150.0;

        protected const string C_PROPNAME_NozzlePart = "Downpipe.NozzlePart";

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
        public Downpipe(CMFEnvironment environment, EntityInitArgs args = null)
            : base(environment, environment.Root.Id, EntityType.CMF_ClassName, args)
        {
        }

        #endregion // Constructors



        public Part NozzlePart
        {
            get { return GetSimplePropertyValue(C_PROPNAME_NozzlePart, (Part)null); }
            set { SetSimplePropertyValue(C_PROPNAME_NozzlePart, value, PropertySetArgs.SystemSpecifiedValue); }
        }


        #region Entity Type Declaration

        public new class EntityType : Entity.EntityTypeBase
        {
            #region CMF Constants

            public const string CMF_ClassName = "ForeSite.Inventory.Downpipe";

            public static readonly Guid CMF_ClassId = new Guid("1144232B-029B-4755-9758-41103E27B452");
            public static readonly Guid CMF_SchemaId = new Guid("EBF4E331-87B6-4D29-9F51-4A09DC68302E");

            public static readonly string PROPNAME_NozzlePart = C_PROPNAME_NozzlePart;
            public static readonly Guid PROPID_NozzlePart = new Guid("3981BA7D-38B1-4474-9E2D-B1B3BAEDE936");

            #endregion


            #region EntityType Implementation

            public EntityType(CMFSystem system)
                : base(system)
            {
            }

            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                return new Downpipe(environment, args);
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
                    Id = PROPID_NozzlePart,
                    Domain = environment.Root,
                    Name = PROPNAME_NozzlePart,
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

                    Title = "Downpipe",
                    Description = "Commmon properties relating to all downpipes",

                    PropertiesList = new[] 
                        {
                            //environment.Properties[LinearMetal.EntityType.PROPID_ProfileDepth],
                            //environment.Properties[LinearMetal.EntityType.PROPID_ProfileBreadth],
                            environment.Properties[PROPID_NozzlePart],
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

                    Title = "Downpipe",
                    Description = "Generic Downpipe Part",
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
                    PROPID_NozzlePart,
                    new SimplePropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Nozzle Part",
                        Description = "Specifies the type of nozzle (pop) used to fix this downpipe profile to guttering. If no pop is required then leave this property empty.",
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
                        Title = "Downpipe Profile Breadth",
                        Description = "Specifies the breadth of the downpipe (which runs parallel to the wall when installed)",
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
                        Title = "Downpipe Profile Depth",
                        Description = "Specifies the depth of the downpipe (which runs perpendicular to the wall when installed)",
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
                    PROPID_NozzlePart,
                    new EntityValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        AllowedClassName = Part.EntityType.CMF_CLASSNAME,
                        IsOptional = true
                    }
                );

                ValueSettings.SetClassValueSettings(
                    environment,
                    CMF_ClassId,
                    LinearMetal.EntityType.PROPID_ProfileBreadth,
                    new NumericValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        AllowedRange = new NumericRange(ComparisonOperator.GTE, 0, ComparisonOperator.LTE, 200.0)
                    }
                );

                ValueSettings.SetClassValueSettings(
                    environment,
                    CMF_ClassId,
                    LinearMetal.EntityType.PROPID_ProfileDepth,
                    new NumericValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        AllowedRange = new NumericRange(ComparisonOperator.GTE, 0, ComparisonOperator.LTE, 200.0)
                    }
                );


                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeEntities(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                var recursiveSaveArgs = new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced };


                //new Downpipe(environment)
                //{
                //    Id = Downpipe.NoDownpipeId,
                //    InitialState = ObjectInitState.New,
                //    PricingModel = PricingModel.Length,

                //    PartNumber = "DOWNPIPE-NOTFITTED",
                //    PartTitle = "No Downpipes",
                //    Description = "Downpipes are not fitted to this building",


                //}.Save(recursiveSaveArgs);

                new Downpipe(environment)
                {
                    Id = Downpipe.RectangularDownpipe100x75Id,
                    InitialState = ObjectInitState.New,
                    PricingModel = PricingModel.Length,

                    PartNumber = "DOWNPIPE-100x75",
                    Title = "Rectangular Downpipe: 100x75",
                    Description = "100 x 75mm rectangular steel downpipe",
                    ProfileBreadth = 100.0,
                    ProfileDepth = 75.0,

                    NozzlePart = environment.GetEntityAs<Part>(Flashing.EntityType.ENTITYID_GutterPop100x75),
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
