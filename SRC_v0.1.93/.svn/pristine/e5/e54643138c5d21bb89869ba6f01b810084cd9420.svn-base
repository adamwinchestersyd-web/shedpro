using System;
using ForeSite.CMF.Entities.Inventory.Attributes;
using ForeSite.CMF.Entities.Inventory.Parts;
using ForeSite.Designer.BuildingModel.Conditions;
using ForeSite.Designer.MaterialList;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.RSCMFV1;
using Resolv.CMF.Storage;

namespace ForeSite.CMF.Entities.Inventory.SupplierParts
{
    public sealed class GenericSupplierPart : SupplierPart
    {
        #region Static Helper Methods

        // NOTE: This has been moved to SupplierPart.NewFinishedPart(...), which instantiates the appropriate type of supplier part automatically

        //public static GenericSupplierPart NewFinishedGenericPart(CMFEnvironment environment, Guid masterPartId, string zincalumePartNumber, double zincalumePrice, string colorbondPartNumber, double colorbondPrice, double? zincalumeUnitPriceQuantity = null, double? colorbondUnitPriceQuantity = null, double? zincalumeUnitIncrement = null, double? colorbondUnitIncrement = null, double? zincalumeMinimumQuantity = null, double? colorbondMinimumQuantity = null, UnitOptions? zincalumeUnitOptions = null, UnitOptions? colorbondUnitOptions = null)
        //{
        //    // STEP 1: Get reference to master part
        //        Part masterPart = environment.GetEntityAs<Part>(masterPartId);

        //    // RETURN: Results of  overload of this method
        //    return NewFinishedGenericPart(masterPart, zincalumePartNumber, zincalumePrice, colorbondPartNumber, colorbondPrice, zincalumeUnitPriceQuantity, colorbondUnitPriceQuantity, zincalumeUnitIncrement, colorbondUnitIncrement, zincalumeMinimumQuantity, colorbondMinimumQuantity, zincalumeUnitOptions, colorbondUnitOptions);
        //}

        //public static GenericSupplierPart NewFinishedGenericPart(Part masterPart, string zincalumePartNumber, double zincalumePrice, string colorbondPartNumber, double colorbondPrice, double? zincalumeUnitPriceQuantity = null, double? colorbondUnitPriceQuantity = null, double? zincalumeUnitIncrement = null, double? colorbondUnitIncrement = null, double? zincalumeMinimumQuantity = null, double? colorbondMinimumQuantity = null, UnitOptions? zincalumeUnitOptions = null, UnitOptions? colorbondUnitOptions = null)
        //{
        //    // STEP 1: Initialise variables / validate arguments
        //        if (masterPart == null)
        //        {
        //            throw new ArgumentNullException("masterPart");
        //        }
        //        CMFEnvironment environment = masterPart.Environment;

        //    // STEP 2: Establish values for UnitPriceQuantity and Increment if no explicit values have been provided
        //        Part.GetUnitDefaults(masterPart.PricingModel, ref zincalumeUnitOptions, ref zincalumeUnitIncrement, ref zincalumeUnitPriceQuantity, ref zincalumeMinimumQuantity);
        //        Part.GetUnitDefaults(masterPart.PricingModel, ref colorbondUnitOptions, ref colorbondUnitIncrement, ref colorbondUnitPriceQuantity, ref colorbondMinimumQuantity);

        //    // STEP 3: Initialise new part with variations
        //        var result = new GenericSupplierPart(environment)
        //        {
        //            InitialState = ObjectInitState.New,

        //            VariationsList = new SupplierPartVariation[]
        //            {
        //                new GenericSupplierPartVariation(environment)
        //                {
        //                    InitialState = ObjectInitState.New,
        //                    PartTitle = String.Concat(masterPart.PartTitle, " (Zincalume)"),
        //                    PartNumber = zincalumePartNumber,

        //                    UnitOptions = zincalumeUnitOptions,
        //                    MinimumQuantity = zincalumeMinimumQuantity,
        //                    UnitIncrement = zincalumeUnitIncrement,

        //                    UnitPrice = zincalumePrice,
        //                    UnitPriceQuantity = zincalumeUnitPriceQuantity,

        //                    ConditionsList = new Condition[]
        //                    {
        //                        new MetalFinishTypeCondition(environment)
        //                        {
        //                            InitialState = ObjectInitState.New,
        //                            Condition = environment.GetEntity(MetalFinishType.ZincAlumeId, ObjectDetailLevel.Summary)
        //                        }
        //                    }
        //                },
        //                new GenericSupplierPartVariation(environment)
        //                {
        //                    InitialState = ObjectInitState.New,
        //                    PartTitle = String.Concat(masterPart.PartTitle, " (Colorbond)"),
        //                    PartNumber = colorbondPartNumber,

        //                    UnitOptions = colorbondUnitOptions,
        //                    MinimumQuantity = colorbondMinimumQuantity,
        //                    UnitIncrement = colorbondUnitIncrement,

        //                    UnitPrice = colorbondPrice,
        //                    UnitPriceQuantity = colorbondUnitPriceQuantity,

        //                    ConditionsList = new Condition[]
        //                    {
        //                        new MetalFinishTypeCondition(environment)
        //                        {
        //                            InitialState = ObjectInitState.New,
        //                            Condition = environment.GetEntity(MetalFinishType.ColorbondId, ObjectDetailLevel.Summary)
        //                        }
        //                    }
        //                }
        //            }
        //        };

        //    // RETURN: Reference to new supplier part
        //    return result;
        //}

        #endregion // Static Helper Methods


        #region Constants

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
        public GenericSupplierPart(CMFEnvironment environment, EntityInitArgs args = null)
            : base(environment, environment.Root.Id, EntityType.CMF_CLASSNAME, args)
        {

        }

        #endregion // Constructors


        #region Properties

        #endregion



        #region Entity Type Definition

        public new class EntityType : EntityTypeBase
        {
            #region CMF Constants

            public static readonly Guid CMF_CLASSID = new Guid("36511579-F6FC-4D88-AB35-7C4AD58362DB");
            public static readonly string CMF_CLASSNAME = "ForeSite.Inventory.GenericSupplierPart";

            #endregion // CMF Constants


            public EntityType(CMFSystem system)
                : base(system)
            {
            }

            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                return new GenericSupplierPart(environment, args);
            }

            protected override string DoGetDefaultClassName()
            {
                return CMF_CLASSNAME;
            }

            #region Storage Initialisation

            protected override OperationResult DoInitializeStorageProperties(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                return OperationResult.Success;
            }

            protected override OperationResult DoInitializeStorageSchemata(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // RETURN: SUCCESS
                return OperationResult.Success;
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

                    BaseId = SupplierPart.EntityType.CMF_CLASSID,

                    Title = "Generic Supplier Part",
                    Description = "Generic supplier-specific version of a part (e.g. C-section steel, Apex Bracket etc)",

                    EntityTypeClass = typeof(EntityType),

                }.Save(new CMFObjectSaveArgs { Depth = ObjectTreeDepth.AllReferenced });


                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStoragePropertySettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                //var propertySettings = environment.Properties[SupplierPart.EntityType.PROPID_Variations].Settings;

                //PropertySettings.SetClassPropertySettings(
                //    environment,
                //    CMF_CLASSID,
                //    SupplierPart.EntityType.PROPID_Variations,
                //    new CollectionPropertySettings(environment)
                //    {
                //        InitialState = ObjectInitState.New,
                //        Title = "Variations",
                //        Description = "Specify variations to part number and pricing based on criteria",
                //        IsUserVisible = true,
                //        IsUserEditable = true,
                //        IsReadOnly = false,
                //        IsGroupSettable = false,
                //        DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                //        //MaximumItems = 0,
                //        //DefaultValue = null,
                //    }
                //);
                var cmfClass = environment.Classes[CMF_CLASSID];
                PropertySettings.SetClassPropertySettingsOverrideAs<CollectionPropertySettings>(environment, cmfClass.Id, SupplierPart.EntityType.PROPID_Variations);
                cmfClass.Save(new CMFObjectSaveArgs() {Depth = ObjectTreeDepth.AllChildren});


                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
                //return OperationResult.Success;
            }

            protected override OperationResult DoInitializeStorageValueSettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                // STEP 2: Create new objects
                ValueSettings.SetClassValueSettings(
                    environment,
                    CMF_CLASSID,
                    SupplierPart.EntityType.PROPID_Variations,
                    new EntityValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        IsOptional = true,
                        AllowedClassName = GenericSupplierPartVariation.EntityType.CMF_CLASSNAME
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
