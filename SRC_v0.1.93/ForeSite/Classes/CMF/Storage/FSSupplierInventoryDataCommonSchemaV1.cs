using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Windows;
using ForeSite.CMF.Entities.Inventory.Attributes;
using ForeSite.CMF.Entities.Inventory.Parts;
using ForeSite.CMF.Entities.Inventory.Parts.Floors;
using ForeSite.CMF.Entities.Inventory.Parts.Hardware;
using ForeSite.CMF.Entities.Inventory.Parts.LinearMetal;
using ForeSite.CMF.Entities.Inventory.Parts.Openings;
using ForeSite.CMF.Entities.Inventory.SupplierParts;
using ForeSite.CMF.Operations;
using ForeSite.Designer.BuildingModel.Conditions;
using ForeSite.Designer.MaterialList.PartUsageQuantities;
using ForeSite.Designer.WindCode;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Entities.Location;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.DataTypes;
using Resolv.CMF.Storage;
using Resolv.Extensions.System;
using Condition = Resolv.CMF.Entities.Conditions.Condition;

namespace ForeSite.CMF.Storage
{
    public class FSSupplierInventoryDataCommonSchemaV1 : FSSupplierInventoryDataSchemaBase
    {
        public static readonly StorageSchemaIdentifier Identifier = new StorageSchemaIdentifier("FSSupplierInventoryDataCommon", 1, 1);

        #region Constructor

        public FSSupplierInventoryDataCommonSchemaV1(bool isActiveVersion)
            : base(id: Identifier, previousVersionId: StorageSchemaIdentifier.Empty, isActiveVersion: isActiveVersion)
        {

        }

        #endregion


        #region Custom Schema Version Detection

        // TODO: Add detection for data files that have this data initialised under a different schema name. Perform empty initialisation and return success so that schema version can be flagged

        protected override StorageSchemaStatusInfo DoGetStatus(CMFEnvironment environment)
        {
            // Initialise Result
            StorageSchemaStatusInfo result = base.DoGetStatus(environment);

            // STEP 1: ABORT if we cannot continue
                if (environment.System.StorageState == CMFSystemStorageState.SchemaUninitialized)
                {
                    return result;
                }

                var cmfSchemaStatus = environment.System.StorageSchema_RSCMFV1.GetStatus(environment);
                if (!cmfSchemaStatus.Exists)
                {
                    return result;
                }


            // STEP 2: Test for existing data, to determine whether information in this schema has already been added through another means.
                if (result.ExistingVersion.IsEmpty)
                {
                    Supplier customerSupplier;
                    if (environment.TryGetEntityAs<Supplier>(Supplier.CustomerSupplierId, out customerSupplier, ObjectDetailLevel.Summary))
                    {
                        // There is no version of this schema in the database, yet key data contained 
                        // in this schema exists. This means the data file was originally created 
                        // before this schema was defined.
                        // TEMP CODE: No Upgrade path!
                        return new StorageSchemaStatusInfo(StorageSchemaStatus.ExistingVersionPrevious | StorageSchemaStatus.Exists, new StorageSchemaIdentifier(this.Id.Name, 0, 0), this.Id);
                    }
                }

            // RETURN: Status information from default process
            return result;
        }

        #endregion // Custom Schema Version Detection

        protected override OperationResult DoInitializeMetadata()
        {
            // This schema does not use any additional tables
            return OperationResult.Success;
        }


        #region StorageSchemaInfo Implementation

        protected override OperationResult DoInitializeBaseData(CMFEnvironment environment, StorageSchemaStatusInfo status)
        {
            // Nothing to do
            return OperationResult.Success;
        }

        protected override OperationResult DoInitializeSuppliers(CMFEnvironment environment, StorageSchemaStatusInfo status)
        {
            OperationResult result = OperationResult.Success;

            #region Customer to Supply Supplier (special supplier)

            Supplier customerSupplier = new Supplier(environment)
            {
                Id = Supplier.CustomerSupplierId,
                InitialState = ObjectInitState.New,
                ContactType = ContactType.Organization,
                OrganizationName = "Customer to Supply"
            };
            result = result.CombineLinked(customerSupplier.Save());

            #endregion // Customer to Supply Supplier


            #region Shed Erectors

            Supplier laborSupplier = new Supplier(environment)
            {
                Id = Supplier.LaborSupplierId,
                InitialState = ObjectInitState.New,
                ContactType = ContactType.Organization,
                OrganizationName = "Your Local Shed Market Shed Erectors"
            };
            result = result.CombineLinked(laborSupplier.Save());

            #endregion // Shed Errectors


            #region Concreters

            Supplier concreteSupplier = new Supplier(environment)
            {
                Id = Supplier.ConcreteSupplierId,
                InitialState = ObjectInitState.New,
                ContactType = ContactType.Organization,
                OrganizationName = "Your Local Shed Market Concreters"
            };
            concreteSupplier.Save();



            #endregion // Concreters


            #region AllView Windows and Sliding Glass Doors

            var windowSupplier = new Supplier(environment)
            {
                Id = Supplier.AllviewSupplierId,
                InitialState = ObjectInitState.New,
                ContactType = ContactType.Organization,
                OrganizationName = "Allview Windows and Doors",
                AddressWork = new Address(environment)
                {
                    InitialState = ObjectInitState.New,
                    Street2 = "184A Orlando St",
                    City = "COFFS HARBOUR",
                    RegionLevel1 = "NSW",
                    PostalCode = "2450",
                    Country = Country.GetCountry(environment, "AU")
                }
            };
            result = result.CombineLinked(windowSupplier.Save());

            #endregion // AllView Windows and Sliding Glass Doors

            // RETURN: SUCCESS, if all steps succeeded
            return result;
        }


        protected override OperationResult DoInitializeSupplierPartsCatalogs(CMFEnvironment environment, StorageSchemaStatusInfo status)
        {
            OperationResult result = OperationResult.Success;

            #region Shed Erectors
                Supplier laborSupplier = environment.GetEntityAs<Supplier>(Supplier.LaborSupplierId, ObjectDetailLevel.Summary);
                result = result.CombineLinked(DoInitializeLaborSupplierPartsCatalog(environment, SupplierPartsCatalog.LaborCatalogId, laborSupplier));
            #endregion // Shed Erectors


            #region Concrete
                Supplier concreteSupplier = environment.GetEntityAs<Supplier>(Supplier.ConcreteSupplierId, ObjectDetailLevel.Summary);
                result = result.CombineLinked(DoInitializeConcreteSupplierPartsCatalog(environment, SupplierPartsCatalog.ConcreteCatalogId, concreteSupplier));
            #endregion // Concrete


            #region AllView Windows and Sliding Glass Doors
                Supplier windowSupplier = environment.GetEntityAs<Supplier>(Supplier.AllviewSupplierId);
                //result = result.CombineLinked(this.DoInitializeWindowSupplierPartsCatalog(environment, SupplierPartsCatalog.AllviewWindowCatalogId, windowSupplier));

                SupplierPartsCatalog windowCatalog = new SupplierPartsCatalog(environment)
                {
                    Id = SupplierPartsCatalog.AllviewWindowCatalogId,
                    InitialState = ObjectInitState.New,
                    Title = "Allview Windows and Doors: Windows and Sliding Doors April 2015",
                    Supplier = windowSupplier,
                };

                this.DoUpdateWindowSupplierPartsCatalogAllViewPricing201802(windowCatalog);

            #endregion // AllView Windows and Sliding Glass Doors


            #region Customer Supplied Windows and Sliding Glass Doors

                Supplier customerSupplier = environment.GetEntityAs<Supplier>(Supplier.CustomerSupplierId);
                //SupplierPartsCatalog sourceWindowCatalog = environment.GetEntityAs<SupplierPartsCatalog>(SupplierPartsCatalog.AllviewWindowCatalogId, ObjectDetailLevel.ALL);

                var idMap = new Dictionary<Guid, Guid>() { { SupplierPartsCatalog.AllviewWindowCatalogId, SupplierPartsCatalog.CustomerWindowCatalogId } };
                SupplierPartsCatalog customerWindowCatalog = Converters.CastTo<SupplierPartsCatalog>(windowCatalog.Duplicate(ObjectInitState.New, idMap));
                customerWindowCatalog.Title = "Customer Supplied Windows and Doors";
                customerWindowCatalog.Description = "Windows and doors that must be supplied by the customer";
                customerWindowCatalog.Supplier = customerSupplier;
                foreach (var part in customerWindowCatalog.PartsAndVariations)
                {
                    // Zero-out all pricing in the catalogue copy
                    part.UnitPrice = 0.0;
                }
                result = result.CombineLinked(customerWindowCatalog.Save(CMFObjectSaveArgs.SaveAllChildren));

            #endregion // Customer Supplied Windows and Sliding Glass Doors


            // RETURN: SUCCESS, if all steps succeeded.
            return result;
        }

        protected override OperationResult DoInitializeDomainPartsCatalogs(CMFEnvironment environment, StorageSchemaStatusInfo status)
        {
            // Nothing to do
            return OperationResult.Success;
        }


        private OperationResult DoInitializeLaborSupplierPartsCatalog(CMFEnvironment environment, Guid catalogId, Supplier laborSupplier)
        {
            OperationResult result = OperationResult.Success;

            // STEP 1: Catalogue Initialisation
                var laborCatalog = new SupplierPartsCatalog(environment)
                {
                    Id = SupplierPartsCatalog.LaborCatalogId,
                    InitialState = ObjectInitState.New,
                    Title = "Standard Erector Agreement",
                    Supplier = laborSupplier,
                };
                result = result.CombineLinked(laborCatalog.Save());

            // STEP 2: Catalogue Parts
                string data =
                @"SupplierPartNumber,PartNumber,PartTitle,PartDescription,PricingModel,UOM,UnitQty,UnitPrice,UnitIncrement
    LBR-BLD-MIN,LBR-BLD-MIN,,,Count,EA,1,720.00
    LBR-BLD-T1,LBR-BLD-T1,,,Volume,M3,1,7.55
    LBR-BLD-T2,LBR-BLD-T2,,,Volume,M3,1,6.60
    LBR-BLD-T3,LBR-BLD-T3,,,Volume,M3,1,5.70
    LBR-BLD-T4,LBR-BLD-T4,,,Volume,M3,1,4.80
    LBR-BLD-T5,LBR-BLD-T5,,,Volume,M3,1,4.44

    LBR-BLD-HRP,LBR-BLD-HRP,,,Area,M2,1,2.50

    LBR-AWN-T1,LBR-AWN-T1,,,Length,M,1000,47.50
    LBR-AWN-T2,LBR-AWN-T2,,,Length,M,1000,52.50
    LBR-AWN-T2,LBR-AWN-T3,,,Length,M,1000,58.00
    LBR-AWN-T2,LBR-AWN-T4,,,Length,M,1000,63.00
    LBR-AWN-T2,LBR-AWN-T5,,,Length,M,1000,67.50

    LBR-WALL,LBR-WALL,,,Area,M2,1,8.40
    LBR-RAD-T1,LBR-RAD-T1,,,Count,Unit,1,114.00
    LBR-RAD-T2,LBR-RAD-T2,,,Count,Unit,1,228.00
    LBR-WDW,LBR-WDW,,,Count,Unit,1,46.00
    LBR-PADOOR,LBR-PADOOR,,,Count,Unit,1,78.00
    LBR-RKB,LBR-RKB,,,Length,M,1000,19.20
    ";
                laborCatalog.ImportParts(data);

            // STEP 3: Save catalogue
                result = result.CombineLinked(laborCatalog.Save(CMFObjectSaveArgs.SaveAllChildren));

            // RETURN: Success, if all steps succeeded
            return result;
        }


        private OperationResult DoInitializeConcreteSupplierPartsCatalog(CMFEnvironment environment, Guid catalogId, Supplier concreteSupplier)
        {
            OperationResult result = OperationResult.Success;

            // STEP 1: Catalogue Initialisation
                var concreteCatalog = new SupplierPartsCatalog(environment)
                {
                    Id = catalogId,
                    InitialState = ObjectInitState.New,
                    Title = "Standard Concreting Agreement",
                    Supplier = concreteSupplier,
                };
                result = result.CombineLinked(concreteCatalog.Save());


            // STEP 2: Catalogue Parts
                #region Supplier Parts Data (CSV)
                // Supplier Parts Data (Translated into code below, with conditions not supported in CSV import)
                //                data =
                //                    @"SupplierPartNumber,PartNumber,PartTitle,PartDescription,PricingModel,UOM,UnitQty,UnitPrice
                //LBR-SLAB100-T1,LBR-SLAB100-T1,,,Area,M2,1,73.00
                //LBR-SLAB100-T2,LBR-SLAB100-T2,,,Area,M2,1,68.00
                //LBR-SLAB100-T3,LBR-SLAB100-T3,,,Area,M2,1,68.00
                //
                //LBR-SLAB125-T1,LBR-SLAB125-T1,,,Area,M2,1,86.00
                //LBR-SLAB125-T2,LBR-SLAB125-T2,,,Area,M2,1,81.00
                //LBR-SLAB125-T3,LBR-SLAB125-T3,,,Area,M2,1,81.00
                //
                //LBR-SLAB150-T1,LBR-SLAB150-T1,,,Area,M2,1,90.00
                //LBR-SLAB150-T2,LBR-SLAB150-T2,,,Area,M2,1,85.00
                //LBR-SLAB150-T3,LBR-SLAB150-T3,,,Area,M2,1,85.00
                //";
                //                concreteCatalog.ImportParts(data);
                #endregion

                #region Supplier Parts Data (Catalogue Initialisation)

                SlabFloorSupplierPart slabPart;
                slabPart = new SlabFloorSupplierPart(environment)
                {
                    InitialState = ObjectInitState.New,
                    Thickness = 100,
                    PartNumber = "SLAB-100",
                    PartTitle = "Concrete Slab: 100mm",
                    Description = "100mm thick concrete slab. Suitable for light duty applications.",

                    VariationsList = new SupplierPartVariation[]
                    {
                            new GenericSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,

                                PartNumber = "SLAB-100-T1",
                                PartTitle = "Concrete Slab: 100mm (supply and install up to 36m2 total)",
                                UnitPrice = 73.00,

                                ConditionsList = new Condition[]
                                {
                                    new DesignSlabAreaCondition(environment)
                                        {
                                            InitialState = ObjectInitState.New,
                                            Condition = new NumericRange(ComparisonOperator.NONE, 0.0, ComparisonOperator.LTE, 36.0)
                                        }
                                }
                            },
                            new GenericSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,

                                PartNumber = "SLAB-100-T2",
                                PartTitle = "Concrete Slab: 100mm (supply and install more than 36m2 total)",
                                UnitPrice = 68.00,

                                ConditionsList = new Condition[]
                                {
                                    new DesignSlabAreaCondition(environment)
                                        {
                                            InitialState = ObjectInitState.New,
                                            Condition = new NumericRange(ComparisonOperator.GT, 36.0, ComparisonOperator.NONE, 0.0)
                                        }
                                }
                            }
                    }
                };
                concreteCatalog.AddSupplierPart(environment.GetEntityAs<SlabFloorPart>(SlabFloorPart.PartId), slabPart);

                slabPart = new SlabFloorSupplierPart(environment)
                {
                    InitialState = ObjectInitState.New,
                    Thickness = 125,
                    PartNumber = "SLAB-125",
                    PartTitle = "Concrete Slab: 125mm",
                    Description = "125mm thick concrete slab. Suitable for medium duty applications.",

                    VariationsList = new SupplierPartVariation[]
                    {
                            new GenericSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,

                                PartNumber = "SLAB-125-T1",
                                PartTitle = "Concrete Slab: 125mm (supply and install up to 43m2 total)",
                                UnitPrice = 86.00,

                                ConditionsList = new Condition[]
                                {
                                    new DesignSlabAreaCondition(environment)
                                        {
                                            InitialState = ObjectInitState.New,
                                            Condition = new NumericRange(ComparisonOperator.NONE, 0.0, ComparisonOperator.LTE, 43.0)
                                        }
                                }
                            },
                            new GenericSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,

                                PartNumber = "SLAB-125-T2",
                                PartTitle = "Concrete Slab: 125mm (supply and install more than 43m2 total)",
                                UnitPrice = 81.00,

                                ConditionsList = new Condition[]
                                {
                                    new DesignSlabAreaCondition(environment)
                                        {
                                            InitialState = ObjectInitState.New,
                                            Condition = new NumericRange(ComparisonOperator.GT, 43.0, ComparisonOperator.NONE, 0.0)
                                        }
                                }
                            }
                    }
                };
                concreteCatalog.AddSupplierPart(environment.GetEntityAs<SlabFloorPart>(SlabFloorPart.PartId), slabPart);

                slabPart = new SlabFloorSupplierPart(environment)
                {
                    InitialState = ObjectInitState.New,
                    Thickness = 150,
                    PartNumber = "SLAB-150",
                    PartTitle = "Concrete Slab: 150mm",
                    Description = "150mm thick concrete slab. Suitable for heavy duty applications / parking heavy trucks and machinery.",

                    VariationsList = new SupplierPartVariation[]
                    {
                            new GenericSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,

                                PartNumber = "SLAB-150-T1",
                                PartTitle = "Concrete Slab: 150mm (supply and install up to 43m2 total)",
                                UnitPrice = 90.00,

                                ConditionsList = new Condition[]
                                {
                                    new DesignSlabAreaCondition(environment)
                                        {
                                            InitialState = ObjectInitState.New,
                                            Condition = new NumericRange(ComparisonOperator.NONE, 0.0, ComparisonOperator.LTE, 43.0)
                                        }
                                }
                            },
                            new GenericSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,

                                PartNumber = "SLAB-150-T2",
                                PartTitle = "Concrete Slab: 150mm (supply and install more than 43m2 total)",
                                UnitPrice = 85.00,

                                ConditionsList = new Condition[]
                                {
                                    new DesignSlabAreaCondition(environment)
                                        {
                                            InitialState = ObjectInitState.New,
                                            Condition = new NumericRange(ComparisonOperator.GT, 43.0, ComparisonOperator.NONE, 0.0)
                                        }
                                }
                            }
                    }
                };
                concreteCatalog.AddSupplierPart(environment.GetEntityAs<SlabFloorPart>(SlabFloorPart.PartId), slabPart);

                FootingsFloorSupplierPart footingsPart;
                footingsPart = new FootingsFloorSupplierPart(environment)
                {
                    InitialState = ObjectInitState.New,
                    PartNumber = "FOOTING",
                    PartTitle = "Footing (price per footing)",
                    Description = "Concrete footings only - no solid floor to be provided",
                    UnitPrice = 200.0,
                };
                concreteCatalog.AddSupplierPart(environment.GetEntityAs<FootingsFloorPart>(FootingsFloorPart.PartId), footingsPart);

                #endregion // Supplier Parts Data (Catalogue Initialisation)


            // STEP 3: Save Catalogue
                result = result.CombineLinked(concreteCatalog.Save(CMFObjectSaveArgs.SaveAllChildren));

            // RETURN: SUCCESS, if all [measurable] steps succeeded
            return result;
        }



        private OperationResult DoUpdateWindowSupplierPartsCatalogAllViewPricing201802(SupplierPartsCatalog catalog)
        {
            // Initialise Variables + Validate Arguments
                OperationResult result = OperationResult.Success;

                if (catalog == null)
                {
                    throw new ArgumentNullException("catalog");
                }
                //SupplierPartsCatalog catalog = environment.GetEntityAs<SupplierPartsCatalog>(SupplierPartsCatalog.AllviewWindowCatalogId);

            // STEP 1: Blank existing Supplier Parts
                catalog.Content.DeleteValues();
                result = result.CombineLinked(catalog.Save(CMFObjectSaveArgs.SaveAllChildren));

            // STEP 2: Add new supplier parts with mappings to master parts
                Class entityClass;
                string csvData;

csvData = @"SupplierPartNumber,PartNumber,PartTitle,PartDescription,PricingModel,UOM,UnitQty,UnitPrice,UnitIncrement,MinimumQuantity,UnitOptions
CW0606,S0606,Clear Glass Sliding Window - 600h x 600w,,Count,EA,1,159.84
CW0609,S0609,Clear Glass Sliding Window - 600h x 900w,,Count,EA,1,181.44
CW0612,S0612,Clear Glass Sliding Window - 600h x 1200w,,Count,EA,1,197.64
CW0906,S0906,Clear Glass Sliding Window - 900h x 600w,,Count,EA,1,187.92
CW0909,S0909,Clear Glass Sliding Window - 900h x 900w,,Count,EA,1,210.60
CW0912,S0912,Clear Glass Sliding Window - 900h x 1200w,,Count,EA,1,233.28
CW0915,S0915,Clear Glass Sliding Window - 900h x 1500w,,Count,EA,1,255.96
CW0918,S0918,Clear Glass Sliding Window - 900h x 1800w,,Count,EA,1,279.72
CW1212,S1212,Clear Glass Sliding Window - 1200h x 1200w,,Count,EA,1,270.00
CW1215,S1215,Clear Glass Sliding Window - 1200h x 1500w,,Count,EA,1,294.84
CW1218,S1218,Clear Glass Sliding Window - 1200h x 1800w,,Count,EA,1,331.56
";
                entityClass = catalog.Environment.Classes[WindowSupplierPart.EntityType.CMF_CLASSID];
                catalog.ImportParts(csvData, entityClass);


csvData = @"SupplierPartNumber,PartNumber,PartTitle,PartDescription,PricingModel,UOM,UnitQty,UnitPrice,UnitIncrement,MinimumQuantity,UnitOptions
SD2115,SD2115,Sliding Door - 2100h x 1500w,,Count,EA,1,853.20 
SD2118,SD2118,Sliding Door - 2100h x 1800w,,Count,EA,1,950.40 
SD2121,SD2121,Sliding Door - 2100h x 2100w,,Count,EA,1,1036.80 
SD2124,SD2124,Sliding Door - 2100h x 2400w,,Count,EA,1,1123.20
";
                entityClass = catalog.Environment.Classes[SlidingGlassDoorSupplierPart.EntityType.CMF_CLASSID];
                catalog.ImportParts(csvData, entityClass);


            // STEP 3: Update catalogue basic properties
                catalog.Title = "Allview Windows and Doors: Windows and Sliding Doors (Feb 2018)";

            // STEP 4: Save Updated Catalogue
                result = result.CombineLinked(catalog.Save(CMFObjectSaveArgs.SaveAllChildren));

            // RETURN: SUCCESS, if all measurable steps were successful
            return result;
        }


        #endregion


        #region DISCARDS

        //private OperationResult DoInitializeWindowSupplierPartsCatalog(CMFEnvironment environment, Guid catalogId, Supplier windowSupplier)
        //{
        //        OperationResult result = OperationResult.Success;
        //        WindowSupplierPart windowPart;

        //        var windowCatalog = new SupplierPartsCatalog(environment)
        //        {
        //            Id = catalogId,
        //            InitialState = ObjectInitState.New,
        //            Title = "Allview Windows and Doors: Windows and Sliding Doors April 2015",
        //            Supplier = windowSupplier,
        //        };

        //        //windowPart = new WindowSupplierPart(environment)
        //        //                 {
        //        //                     InitialState = ObjectInitState.New,
        //        //                     Part = environment.GetEntityAs<WindowPart>(WindowPart.S0609Id)
        //        //                 }

        //        windowPart = new WindowSupplierPart(environment)
        //        {
        //            InitialState = ObjectInitState.New,
        //            Width = 600.0,
        //            Height = 600.0,
        //            PartNumber = "S0606",
        //            PartTitle = "Sliding Glass Window: 600h x 600w",
        //            UnitPrice = 120.84
        //        };
        //        windowCatalog.AddSupplierPart(environment.GetEntityAs<WindowPart>(WindowPart.S0606Id), windowPart);

        //        windowPart = new WindowSupplierPart(environment)
        //        {
        //            InitialState = ObjectInitState.New,
        //            Width = 900.0,
        //            Height = 600.0,
        //            PartNumber = "S0609",
        //            PartTitle = "Sliding Glass Window: 600h x 900w",
        //            UnitPrice = 137.80
        //        };
        //        windowCatalog.AddSupplierPart(environment.GetEntityAs<WindowPart>(WindowPart.S0609Id), windowPart);

        //        windowPart = new WindowSupplierPart(environment)
        //        {
        //            InitialState = ObjectInitState.New,
        //            Width = 1200.0,
        //            Height = 600.0,
        //            PartNumber = "S0612",
        //            PartTitle = "Sliding Glass Window: 600h x 1200w",
        //            UnitPrice = 153.70
        //        };
        //        windowCatalog.AddSupplierPart(environment.GetEntityAs<WindowPart>(WindowPart.S0612Id), windowPart);


        //        //windowPart = new WindowSupplierPart(environment)
        //        //{
        //        //    InitialState = ObjectInitState.New,
        //        //    Width = 1500.0,
        //        //    Height = 600.0,
        //        //    PartNumber = "S0615",
        //        //    PartTitle = "Sliding Glass Window: 600h x 1500w",
        //        //    UnitPrice = 
        //        //};
        //        //windowCatalog.AddSupplierPart(environment.GetEntityAs<WindowPart>(WindowPart.S0615Id), windowPart);

        //        //windowPart = new WindowSupplierPart(environment)
        //        //{
        //        //    InitialState = ObjectInitState.New,
        //        //    Width = 1800.0,
        //        //    Height = 600.0,
        //        //    PartNumber = "S0618",
        //        //    PartTitle = "Sliding Glass Window: 600h x 1800w",

        //        //};
        //        //windowCatalog.AddSupplierPart(environment.GetEntityAs<WindowPart>(WindowPart.S0618Id), windowPart);


        //        windowPart = new WindowSupplierPart(environment)
        //        {
        //            InitialState = ObjectInitState.New,
        //            Width = 600.0,
        //            Height = 900.0,
        //            PartNumber = "S0906",
        //            PartTitle = "Sliding Glass Window: 900h x 600w",
        //            UnitPrice = 146.28
        //        };
        //        windowCatalog.AddSupplierPart(environment.GetEntityAs<WindowPart>(WindowPart.S0906Id), windowPart);

        //        windowPart = new WindowSupplierPart(environment)
        //        {
        //            InitialState = ObjectInitState.New,
        //            Width = 900.0,
        //            Height = 900.0,
        //            PartNumber = "S0909",
        //            PartTitle = "Sliding Glass Window: 900h x 900w",
        //            UnitPrice = 163.24
        //        };
        //        windowCatalog.AddSupplierPart(environment.GetEntityAs<WindowPart>(WindowPart.S0909Id), windowPart);

        //        windowPart = new WindowSupplierPart(environment)
        //        {
        //            InitialState = ObjectInitState.New,
        //            Width = 1200.0,
        //            Height = 900.0,
        //            PartNumber = "S0912",
        //            PartTitle = "Sliding Glass Window: 900h x 1200w",
        //            UnitPrice = 182.32
        //        };
        //        windowCatalog.AddSupplierPart(environment.GetEntityAs<WindowPart>(WindowPart.S0912Id), windowPart);

        //        windowPart = new WindowSupplierPart(environment)
        //        {
        //            InitialState = ObjectInitState.New,
        //            Width = 1500.0,
        //            Height = 900.0,
        //            PartNumber = "S0915",
        //            PartTitle = "Sliding Glass Window: 900h x 1500w",
        //            UnitPrice = 200.34
        //        };
        //        windowCatalog.AddSupplierPart(environment.GetEntityAs<WindowPart>(WindowPart.S0915Id), windowPart);

        //        windowPart = new WindowSupplierPart(environment)
        //        {
        //            InitialState = ObjectInitState.New,
        //            Width = 1800.0,
        //            Height = 900.0,
        //            PartNumber = "S0918",
        //            PartTitle = "Sliding Glass Window: 900h x 1800w",
        //            UnitPrice = 218.36
        //        };
        //        windowCatalog.AddSupplierPart(environment.GetEntityAs<WindowPart>(WindowPart.S0918Id), windowPart);


        //        //windowPart = new WindowSupplierPart(environment)
        //        //{
        //        //    InitialState = ObjectInitState.New,
        //        //    Width = 900.0,
        //        //    Height = 1200.0,
        //        //    PartNumber = "S1209",
        //        //    PartTitle = "Sliding Glass Window: 1200h x 900w",
        //        //    UnitPrice =
        //        //};
        //        //windowCatalog.AddSupplierPart(environment.GetEntityAs<WindowPart>(WindowPart.S1209Id), windowPart);

        //        windowPart = new WindowSupplierPart(environment)
        //        {
        //            InitialState = ObjectInitState.New,
        //            Width = 1200.0,
        //            Height = 1200.0,
        //            PartNumber = "S1212",
        //            PartTitle = "Sliding Glass Window: 1200h x 1200w",
        //            UnitPrice = 209.88
        //        };
        //        windowCatalog.AddSupplierPart(environment.GetEntityAs<WindowPart>(WindowPart.S1212Id), windowPart);

        //        windowPart = new WindowSupplierPart(environment)
        //        {
        //            InitialState = ObjectInitState.New,
        //            Width = 1500.0,
        //            Height = 1200.0,
        //            PartNumber = "S1215",
        //            PartTitle = "Sliding Glass Window: 1200h x 1500w",
        //            UnitPrice = 230.02
        //        };
        //        windowCatalog.AddSupplierPart(environment.GetEntityAs<WindowPart>(WindowPart.S1215Id), windowPart);

        //        windowPart = new WindowSupplierPart(environment)
        //        {
        //            InitialState = ObjectInitState.New,
        //            Width = 1800.0,
        //            Height = 1200.0,
        //            PartNumber = "S1218",
        //            PartTitle = "Sliding Glass Window: 1200h x 1800w",
        //            UnitPrice = 257.58
        //        };
        //        windowCatalog.AddSupplierPart(environment.GetEntityAs<WindowPart>(WindowPart.S1218Id), windowPart);


        //        SlidingGlassDoorSupplierPart doorPart;
        //        doorPart = new SlidingGlassDoorSupplierPart(environment)
        //        {
        //            InitialState = ObjectInitState.New,
        //            Width = 1500.0,
        //            Height = 2100.0,
        //            PartNumber = "SD2115",
        //            PartTitle = "Sliding Glass Door: 2100h x 1500w",
        //            UnitPrice = 679.46
        //        };
        //        windowCatalog.AddSupplierPart(environment.GetEntityAs<SlidingGlassDoorPart>(SlidingGlassDoorPart.SD2115Id), doorPart);

        //        doorPart = new SlidingGlassDoorSupplierPart(environment)
        //        {
        //            InitialState = ObjectInitState.New,
        //            Width = 1800.0,
        //            Height = 2100.0,
        //            PartNumber = "SD2118",
        //            PartTitle = "Sliding Glass Door: 2100h x 1800w",
        //            UnitPrice = 749.42
        //        };
        //        windowCatalog.AddSupplierPart(environment.GetEntityAs<SlidingGlassDoorPart>(SlidingGlassDoorPart.SD2118Id), doorPart);

        //        doorPart = new SlidingGlassDoorSupplierPart(environment)
        //        {
        //            InitialState = ObjectInitState.New,
        //            Width = 2100.0,
        //            Height = 2100.0,
        //            PartNumber = "SD2121",
        //            PartTitle = "Sliding Glass Door: 2100h x 2100w",
        //            UnitPrice = 818.32
        //        };
        //        windowCatalog.AddSupplierPart(environment.GetEntityAs<SlidingGlassDoorPart>(SlidingGlassDoorPart.SD2121Id), doorPart);

        //        doorPart = new SlidingGlassDoorSupplierPart(environment)
        //        {
        //            InitialState = ObjectInitState.New,
        //            Width = 2400.0,
        //            Height = 2100.0,
        //            PartNumber = "SD2124",
        //            PartTitle = "Sliding Glass Door: 2100h x 2400w",
        //            UnitPrice = 889.34
        //        };
        //        windowCatalog.AddSupplierPart(environment.GetEntityAs<SlidingGlassDoorPart>(SlidingGlassDoorPart.SD2124Id), doorPart);

        //        // Save Parts Catalogue
        //        result = result.CombineLinked(windowCatalog.Save(CMFObjectSaveArgs.SaveAllChildren));


        //    // RETURN: SUCCESS, if all measurable steps were successful
        //    return result;
        //}

        #endregion // DISCARDS
    }
}