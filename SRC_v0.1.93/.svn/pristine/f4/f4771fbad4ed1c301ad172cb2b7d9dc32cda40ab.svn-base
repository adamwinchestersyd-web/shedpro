using System;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.RSCMFV1;
using Resolv.CMF.Storage;

namespace ForeSite.CMF.Entities.Inventory.Attributes
{
    public abstract class Attribute : TitledEntity
    {
        #region Instance Members

        #region Field Declarations
        #endregion



        #region Constructors

        protected Attribute(CMFEnvironment environment, Guid domainEID, string className, EntityInitArgs args)
            : base(environment, domainEID, className, args)
        {
        }

        #endregion // Constructors





        #region CMF

        public string Code
        {
            get { return GetSimplePropertyValue<string>(EntityType.PROPNAME_Code, "", true); }
            set { SetSimplePropertyValue(EntityType.PROPNAME_Code, value, PropertySetArgs.SystemSpecifiedValue); }
        }


        // TODO: Add Pricing Model Properties (Unit Price, Unit Model, Unit etc) - or consider subclassing based on pricing model

        #endregion

        #endregion // Instance Members


        #region Entity Type Definition

        public new sealed class EntityType : EntityTypeBase
        {
            #region CMF Constants

            public static readonly string CMF_CLASSNAME = "ForeSite.Inventory.Attribute";
            public static readonly Guid CMF_CLASSID = new Guid("51B60320-9D5D-4CB1-B1BF-DE9541F77411");
            public static readonly Guid CMF_SCHEMAID = new Guid("3E914611-F00E-46BB-94E4-1B7A5AF8D821");
            public static readonly string CMF_SCHEMANAME = "ForeSite.Inventory.AttributeSchema";


            public static readonly string PROPNAME_Code = "ForeSite.Inventory.Attribute.Code";
            public static readonly Guid PROPID_Code = new Guid("625ADA88-33B8-4F4C-BDB5-A63F1D402826");

            #endregion



            #region EntityType Implementation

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


            #region Entity Storage Initialisation

            protected override OperationResult DoInitializeStorageProperties(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Create new objects
                    new Property(environment)
                    {
                        Id = PROPID_Code,
                        Domain = environment.Root,
                        Name = PROPNAME_Code,
                        InitialState = ObjectInitState.New,

                        Type = PropertyTypes.Simple,
                        ValueType = ValueTypes.String,
                        StorageType = PropertyStorageType.CMFStorage,
                    }.Save();

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageSchemata(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Create new objects
                    new Resolv.CMF.Schema.Schema(environment)
                    {
                        Id = CMF_SCHEMAID,
                        Domain = environment.Root,
                        Name = CMF_SCHEMANAME,
                        InitialState = ObjectInitState.New,

                        Title = "Inventory Item Attribute",
                        Description = "ForeSite inventory item attribute common properties",

                        PropertiesList = new[] 
                                        {
                                            environment.Properties[PROPID_Code],
                                        }
                    }.Save();

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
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

                        BaseId = TitledEntity.EntityType.CMF_CLASSID,

                        Title = "Inventory Item Attribute",
                        Description = "Inventory item attributes allow for variation in parts (such as colour and grade etc).",
                        EntityTypeClass = typeof(Attribute.EntityType),

                        SchemataList = new[]
                        {
                            environment.Schemata[CMF_SCHEMAID],
                        }
                    }.Save(new CMFObjectSaveArgs { Depth = ObjectTreeDepth.AllReferenced });

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStoragePropertySettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Create new objects
                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_Code,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Option Code",
                            Description = "A unique, alpha-numeric code that identifies this option",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                            DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                            //DefaultValue = null,
                        }
                    );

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

            #endregion // Entity Storage Initialisation

            #endregion EntityType Implementation
        }

        #endregion // Entity Type Definition

    }
}
