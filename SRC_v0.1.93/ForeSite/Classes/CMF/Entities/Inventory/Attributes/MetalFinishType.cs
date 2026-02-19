using System;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.RSCMFV1;
using Resolv.CMF.Storage;

namespace ForeSite.CMF.Entities.Inventory.Attributes
{
    public sealed class MetalFinishType : Attribute
    {
        #region Instance Members

        #region Constant Declarations

        public static readonly Guid ColorbondId = new Guid("C97E13BB-6FB1-4DBD-9A53-93F17FB73C2E");
        public static readonly Guid ZincAlumeId = new Guid("FB32B056-3981-41A8-8F7B-6D99296E6EDB");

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
        public MetalFinishType(CMFEnvironment environment, EntityInitArgs args = null) 
            : base(environment, environment.Root.Id, EntityType.CMF_CLASSNAME, args)
        {
        }

        #endregion // Constructors

        #endregion // Instance Members


        #region Entity Type Definition

        public new sealed class EntityType : EntityTypeBase
        {
            #region CMF Constants

            public static readonly string CMF_CLASSNAME = "ForeSite.Inventory.MetalFinishType";
            public static readonly Guid CMF_CLASSID = new Guid("A84CF1E8-6520-4397-932F-FFBDA86287BA");

            #endregion



            #region EntityType Implementation

            public EntityType(CMFSystem system)
                : base(system)
            {
            }

            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                return new MetalFinishType(environment, args);
            }

            protected override string DoGetDefaultClassName()
            {
                return CMF_CLASSNAME;
            }


            #region Entity Storage Initialisation

            protected override OperationResult DoInitializeStorageProperties(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // RETURN: SUCCESS
                return OperationResult.Success;
            }

            protected override OperationResult DoInitializeStorageSchemata(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // RETURN: SUCCESS
                return OperationResult.Success;
            }

            protected override OperationResult DoInitializeStorageClasses(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Create new objects
                new Class(environment)
                {
                    Id = CMF_CLASSID,
                    Domain = environment.Root,
                    Name = CMF_CLASSNAME,
                    InitialState = ObjectInitState.New,

                    BaseId = Attribute.EntityType.CMF_CLASSID,

                    Title = "Metal Finish Type",
                    Description = "Groups metal finishes into a basic type, which may be priced identically (e.g. Colourbond)",
                    EntityTypeClass = typeof(MetalFinishType.EntityType),

                    IsAbstract = false,
                }.Save(new CMFObjectSaveArgs { Depth = ObjectTreeDepth.AllReferenced });

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStoragePropertySettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Create new objects
                //PropertySettings.SetDefaultPropertySettings(
                //    PROPID_Code,
                //    new SimplePropertySettings(environment)
                //    {
                //        InitialState = ObjectInitState.New,
                //        Title = "Option Code",
                //        Description = "A unique, alpha-numeric code that identifies this option",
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
                new MetalFinishType(environment)
                    {
                        Id = ColorbondId,
                        InitialState = ObjectInitState.New,
                        Title = "Colorbond",
                        Description = "Factory painted Colorbond® finishes in a variety of colours"
                    }.Save();

                new MetalFinishType(environment)
                {
                    Id = ZincAlumeId,
                    InitialState = ObjectInitState.New,
                    Title = "ZincAlume",
                    Description = "Zinc/Aluminium coating for corrosion resistance in raw metal colour"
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
