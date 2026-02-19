using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Windows;
using ForeSite.CMF.Entities;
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
using Resolv.CMF.Schema.DataTypes;
using Resolv.CMF.Storage;
using Resolv.Extensions.System;
using Condition = Resolv.CMF.Entities.Conditions.Condition;

namespace ForeSite.CMF.Storage
{
    public class FSSupplierInventoryDataStramitSchemaV1 : FSSupplierInventoryDataSchemaBase
    {
        public static readonly StorageSchemaIdentifier Identifier = new StorageSchemaIdentifier("FSSupplierInventoryDataStramit", 1, 1);

        #region Constructor

        public FSSupplierInventoryDataStramitSchemaV1(bool isActiveVersion)
            : base(id: Identifier, previousVersionId: StorageSchemaIdentifier.Empty, isActiveVersion: isActiveVersion)
        {

        }

        #endregion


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
            // Initialise Variables
                OperationResult result = OperationResult.Success;

            // STEP 1: Supplier Data
                #region Stramit Supplier
                    var stramitSupplier = new Supplier(environment)
                    {
                        Id = Supplier.StramitSupplierId,
                        InitialState = ObjectInitState.New,
                        ContactType = ContactType.Organization,
                        OrganizationName = "Stramit",
                        Email = "info@stramit.com.au",
                        PhoneWork = "02 9928 3600",
                        Description = "www.stramit.com.au\r\nABN 57 005 010 195",

                        AddressWork = new Address(environment, new EntityInitArgs(ObjectInitState.New))
                        {
                            Street1 = "Level 4",
                            Street2 = "68 Waterloo Rd",
                            City = "MACQUARIE PARK",
                            RegionLevel1 = "NSW",
                            PostalCode = "2113",
                            Country = Country.GetCountry(environment, "AU")
                        }
                    };
                    result = result.CombineLinked(stramitSupplier.Save(CMFObjectSaveArgs.SaveAllChildren));
                #endregion // Stramit Supplier

            // RETURN: SUCCESS (if all steps succeeded)
            return result;
        }


        protected override OperationResult DoInitializeSupplierPartsCatalogs(CMFEnvironment environment, StorageSchemaStatusInfo status)
        {
            // Initialise Variables
                OperationResult result = OperationResult.Success;

            // STEP 1: Supplier Data
                Supplier stramitSupplier = environment.GetEntityAs<Supplier>(Supplier.StramitSupplierId);
                    
                result = result.CombineLinked(DoInitializeMetalSupplierPartsCatalog(environment, SupplierPartsCatalog.StramitCatalogId, stramitSupplier));

                result = result.CombineLinked(DoInitializeRadSupplierPartsCatalog(environment, SupplierPartsCatalog.TaureanRadCatalogId, stramitSupplier));

            // RETURN: SUCCESS (if all steps succeeded)
            return result;
        }

        protected override OperationResult DoInitializeDomainPartsCatalogs(CMFEnvironment environment, StorageSchemaStatusInfo status)
        {
            // Initialise Variables
                OperationResult result = OperationResult.Success;


            // STEP 1: Domain Parts Catalogue Data
                #region YLSM Domain Parts Data
                    DomainPartsCatalog ylsmCatalog = new DomainPartsCatalog(environment)
                    {
                        Id = DomainPartsCatalog.YLSMCatalogId,
                        InitialState = ObjectInitState.New,

                        //DomainId = FSCoreSchemaV1.OrgId_YLSM, // TODO: Return this to YLSM domain when bug #1125 fixed
                        DomainId = environment.Root.Id,

                        MarginPercent = 20.0,
                        MinimumMarkupPercent = 10.0,

                        RoyaltyOrganization = environment.GetEntityAs<Organization>(FSCoreSchemaV1.OrgId_YLSM),
                        RoyaltyMarginPercent = 10.0,

                        ContentList =
                        new[] {

                            //new SupplierPartsCatalogLink(environment)
                            //{
                            //    InitialState = ObjectInitState.New,
                            //    Catalog = environment.GetEntityAs<SupplierPartsCatalog>(SupplierPartsCatalog.LysaghtCatalogId),
                            //    PriceAdjustmentPercent = 0.0
                            //},
                            //new SupplierPartsCatalogLink(environment)
                            //{
                            //    InitialState = ObjectInitState.New,
                            //    Catalog = environment.GetEntityAs<SupplierPartsCatalog>(SupplierPartsCatalog.LysaghtRadCatalogId),
                            //    PriceAdjustmentPercent = 0.0
                            //},

                            new SupplierPartsCatalogLink(environment)
                            {
                                InitialState = ObjectInitState.New,
                                Catalog = environment.GetEntityAs<SupplierPartsCatalog>(SupplierPartsCatalog.StramitCatalogId),
                                PriceAdjustmentPercent = 0.0
                            },
                            new SupplierPartsCatalogLink(environment)
                            {
                                InitialState = ObjectInitState.New,
                                Catalog = environment.GetEntityAs<SupplierPartsCatalog>(SupplierPartsCatalog.TaureanRadCatalogId),
                                PriceAdjustmentPercent = 0.0
                            },



                            new SupplierPartsCatalogLink(environment)
                            {
                                InitialState = ObjectInitState.New,
                                Catalog = environment.GetEntityAs<SupplierPartsCatalog>(SupplierPartsCatalog.AllviewWindowCatalogId),
                                PriceAdjustmentPercent = 0.0
                            },

                            new SupplierPartsCatalogLink(environment)
                            {
                                InitialState = ObjectInitState.New,
                                Catalog = environment.GetEntityAs<SupplierPartsCatalog>(SupplierPartsCatalog.ConcreteCatalogId),
                                PriceAdjustmentPercent = 0.0
                            },
                            new SupplierPartsCatalogLink(environment)
                            {
                                InitialState = ObjectInitState.New,
                                Catalog = environment.GetEntityAs<SupplierPartsCatalog>(SupplierPartsCatalog.LaborCatalogId),
                                PriceAdjustmentPercent = 0.0
                            },
                        }
                    };
                    result = result.CombineLinked(ylsmCatalog.Save(CMFObjectSaveArgs.SaveAllReferenced));
                #endregion // YLSM Domain Parts Data

                #region Designer Sheds Parts Data
                    DomainPartsCatalog designerShedsCatalog = new DomainPartsCatalog(environment)
                    {
                        Id = DomainPartsCatalog.DesignerShedsCatalogId,
                        InitialState = ObjectInitState.New,

                        DomainId = FSCoreSchemaV1.OrgId_DesignerSheds,

                        MarginPercent = 20.0,
                        MinimumMarkupPercent = 10.0,

                        RoyaltyOrganization = environment.GetEntityAs<Organization>(FSCoreSchemaV1.OrgId_YLSM),
                        RoyaltyMarginPercent = 10.0,

                        ContentList =
                        new[] {
                            //new SupplierPartsCatalogLink(environment)
                            //{
                            //    InitialState = ObjectInitState.New,
                            //    Catalog = environment.GetEntityAs<SupplierPartsCatalog>(SupplierPartsCatalog.LysaghtCatalogId),
                            //    PriceAdjustmentPercent = 0.0
                            //},
                            //new SupplierPartsCatalogLink(environment)
                            //{
                            //    InitialState = ObjectInitState.New,
                            //    Catalog = environment.GetEntityAs<SupplierPartsCatalog>(SupplierPartsCatalog.LysaghtRadCatalogId),
                            //    PriceAdjustmentPercent = 0.0
                            //},

                            new SupplierPartsCatalogLink(environment)
                            {
                                InitialState = ObjectInitState.New,
                                Catalog = environment.GetEntityAs<SupplierPartsCatalog>(SupplierPartsCatalog.StramitCatalogId),
                                PriceAdjustmentPercent = 0.0
                            },
                            new SupplierPartsCatalogLink(environment)
                            {
                                InitialState = ObjectInitState.New,
                                Catalog = environment.GetEntityAs<SupplierPartsCatalog>(SupplierPartsCatalog.TaureanRadCatalogId),
                                PriceAdjustmentPercent = 0.0
                            },

                            new SupplierPartsCatalogLink(environment)
                            {
                                InitialState = ObjectInitState.New,
                                Catalog = environment.GetEntityAs<SupplierPartsCatalog>(SupplierPartsCatalog.CustomerWindowCatalogId),
                                PriceAdjustmentPercent = 0.0
                            },

                            new SupplierPartsCatalogLink(environment)
                            {
                                InitialState = ObjectInitState.New,
                                Catalog = environment.GetEntityAs<SupplierPartsCatalog>(SupplierPartsCatalog.ConcreteCatalogId),
                                PriceAdjustmentPercent = 0.0
                            },
                            new SupplierPartsCatalogLink(environment)
                            {
                                InitialState = ObjectInitState.New,
                                Catalog = environment.GetEntityAs<SupplierPartsCatalog>(SupplierPartsCatalog.LaborCatalogId),
                                PriceAdjustmentPercent = 0.0
                            },
                        }
                    };
                    result = result.CombineLinked(designerShedsCatalog.Save(CMFObjectSaveArgs.SaveAllReferenced));
            #endregion // Designer Sheds Parts Data

                #region ACME Domain Parts Data (Debug Only)
                    #if DEBUG
                        var acmeShedsCatalog = new DomainPartsCatalog(environment)
                            {
                                Id = DomainPartsCatalog.AcmeShedsCatalogId,
                                InitialState = ObjectInitState.New,
                                Domain = environment.GetEntityAs<Organization>(FSCoreSchemaV1.OrgId_ACMESheds),
                                EffectiveDate = new DateTime(2016,09,10),

                                MarkupPercent = 20.0,
                                MinimumMarkupPercent = 15.0,

                                RoyaltyOrganization = environment.GetEntityAs<Organization>(FSCoreSchemaV1.OrgId_ACMESheds),
                                RoyaltyMarkupPercent = 10.0,

                                ContentList =
                                new[] {
                                    //new SupplierPartsCatalogLink(environment)
                                    //{
                                    //    InitialState = ObjectInitState.New,
                                    //    Catalog = environment.GetEntityAs<SupplierPartsCatalog>(SupplierPartsCatalog.LysaghtCatalogId),
                                    //    PriceAdjustmentPercent = 0.0
                                    //},
                                    //new SupplierPartsCatalogLink(environment)
                                    //{
                                    //    InitialState = ObjectInitState.New,
                                    //    Catalog = environment.GetEntityAs<SupplierPartsCatalog>(SupplierPartsCatalog.LysaghtRadCatalogId),
                                    //    PriceAdjustmentPercent = 0.0
                                    //},

                                    new SupplierPartsCatalogLink(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Catalog = environment.GetEntityAs<SupplierPartsCatalog>(SupplierPartsCatalog.StramitCatalogId),
                                        PriceAdjustmentPercent = 0.0
                                    },
                                    new SupplierPartsCatalogLink(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Catalog = environment.GetEntityAs<SupplierPartsCatalog>(SupplierPartsCatalog.TaureanRadCatalogId),
                                        PriceAdjustmentPercent = 0.0
                                    },

                                    new SupplierPartsCatalogLink(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Catalog = environment.GetEntityAs<SupplierPartsCatalog>(SupplierPartsCatalog.AllviewWindowCatalogId),
                                        PriceAdjustmentPercent = 0.0
                                    },
                                    new SupplierPartsCatalogLink(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Catalog = environment.GetEntityAs<SupplierPartsCatalog>(SupplierPartsCatalog.CustomerWindowCatalogId),
                                        PriceAdjustmentPercent = 0.0
                                    },

                                    new SupplierPartsCatalogLink(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Catalog = environment.GetEntityAs<SupplierPartsCatalog>(SupplierPartsCatalog.ConcreteCatalogId),
                                        PriceAdjustmentPercent = 0.0
                                    },
                                    new SupplierPartsCatalogLink(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Catalog = environment.GetEntityAs<SupplierPartsCatalog>(SupplierPartsCatalog.LaborCatalogId),
                                        PriceAdjustmentPercent = 0.0
                                    },
                                }
                            };
                            result = result.CombineLinked(acmeShedsCatalog.Save(CMFObjectSaveArgs.SaveAllReferenced));

                            DomainPartsCatalog noosaShedsCatalog = Converters.CastTo<DomainPartsCatalog>(acmeShedsCatalog.Duplicate(ObjectInitState.New));
                            noosaShedsCatalog.DomainId = FSCoreSchemaV1.OrgId_ACMEShedsNoosa;
                            noosaShedsCatalog.MarkupPercent = 30.0;
                            result = result.CombineLinked(noosaShedsCatalog.Save(CMFObjectSaveArgs.SaveAllReferenced));
                #endif
            #endregion // ACME Sheds Domain Catalogue


            // RETURN: SUCCESS (if all steps succeeded)
            return result;
        }


        private OperationResult DoInitializeMetalSupplierPartsCatalog(CMFEnvironment environment, Guid catalogId, Supplier supplier)
        {
            OperationResult result = OperationResult.Success;

            // STEP 1: Catalogue Initialisation
                var concreteCatalog = new SupplierPartsCatalog(environment)
                {
                    Id = catalogId,
                    InitialState = ObjectInitState.New,
                    Title = "Stramit: Sheetmetal, Purlins, and Fixings (Apr 2018)",
                    Supplier = supplier,
                };
                result = result.CombineLinked(concreteCatalog.Save());


            // STEP 2: Catalogue Parts
                #region Supplier Parts Data (CSV)
                #endregion

                #region Supplier Parts Data (Catalogue Initialisation)
                #endregion // Supplier Parts Data (Catalogue Initialisation)


            // STEP 3: Save Catalogue
                result = result.CombineLinked(concreteCatalog.Save(CMFObjectSaveArgs.SaveAllChildren));

            // RETURN: SUCCESS, if all [measurable] steps succeeded
            return result;
        }


        private OperationResult DoInitializeRadSupplierPartsCatalog(CMFEnvironment environment, Guid catalogId, Supplier supplier)
        {
            OperationResult result = OperationResult.Success;

            // STEP 1: Catalogue Initialisation
                var catalog = new SupplierPartsCatalog(environment)
                {
                    Id = catalogId,
                    InitialState = ObjectInitState.New,
                    Title = "Stramit: Taurean Roller Doors (Apr 2018)",
                    Supplier = supplier,
                };
                result = result.CombineLinked(catalog.Save());

            // STEP 2: Catalogue Parts
                #region RAD Drives

                //Dictionary<string, RadDriveSupplierPart> drivePartsMap = new Dictionary<string, RadDriveSupplierPart>();

                RadDriveSupplierPart noDrivePart = new RadDriveSupplierPart(environment)
                {
                    Id = StramitSupplierParts.NoDriveId,
                    InitialState = ObjectInitState.New,
                    PartNumber = StramitSupplierParts.NoDrivePartNumber
                };
                catalog.AddSupplierPart(
                    environment.GetEntityAs<RadDrivePart>(RadDrivePart.NoDriveId),
                    noDrivePart
                );
                //drivePartsMap.Add(LysaghtDrivePartNumberNone, noDrivePart);


                RadDriveSupplierPart directChainDrivePart = new RadDriveSupplierPart(environment)
                {
                    Id = StramitSupplierParts.DirectDriveId,
                    InitialState = ObjectInitState.New,
                    PartTitle = "Direct Chain Drive",
                    PartNumber = StramitSupplierParts.DirectDrivePartNumber
                };
                catalog.AddSupplierPart(
                    environment.GetEntityAs<RadDrivePart>(RadDrivePart.ChainDriveId),
                    directChainDrivePart
                );
                //drivePartsMap.Add(LysaghtDrivePartNumberDirectDrive, directChainDrivePart);

                RadDriveSupplierPart planetaryChainDrivePart = new RadDriveSupplierPart(environment)
                {
                    Id = StramitSupplierParts.PlanetaryGearedDriveId,
                    InitialState = ObjectInitState.New,
                    PartTitle = "Planetary Gear Chain Drive",
                    PartNumber = StramitSupplierParts.PlanetaryGearedDrivePartNumber
                };
                catalog.AddSupplierPart(
                    environment.GetEntityAs<RadDrivePart>(RadDrivePart.ChainDriveId),
                    planetaryChainDrivePart
                );
                //drivePartsMap.Add(LysaghtDrivePartNumberPlanetaryGearedDrive, planetaryChainDrivePart);


                RadDriveSupplierPart commercialMotorDrivePart = new RadDriveSupplierPart(environment)
                {
                    Id = StramitSupplierParts.CommercialRemoteDriveId,
                    InitialState = ObjectInitState.New,
                    PartTitle = "Remote Opener: GDO-10 v2 Toro (Commercial)",
                    PartNumber = StramitSupplierParts.CommercialRemoteDrivePartNumber
                };
                catalog.AddSupplierPart(
                    environment.GetEntityAs<RadDrivePart>(RadDrivePart.MotorDriveId),
                    commercialMotorDrivePart
                );
                //drivePartsMap.Add(LysaghtDrivePartNumberCommercialRemoteDrive, commercialMotorDrivePart);

                RadDriveSupplierPart residentialMotorDrivePart = new RadDriveSupplierPart(environment)
                {
                    Id = StramitSupplierParts.ResidentialRemoteDriveId,
                    InitialState = ObjectInitState.New,
                    PartTitle = "Remote Opener: GDO-6 v3 Urban (Residential)",
                    PartNumber = StramitSupplierParts.ResidentialRemoteDrivePartNumber
                };
                catalog.AddSupplierPart(
                    environment.GetEntityAs<RadDrivePart>(RadDrivePart.MotorDriveId),
                    residentialMotorDrivePart
                );
                //drivePartsMap.Add(LysaghtDrivePartNumberResidentialRemoteDrive, residentialMotorDrivePart);

                catalog.Save(CMFObjectSaveArgs.SaveAllReferenced);

                #endregion // RAD Drives



            //Dictionary<string, RadDriveSupplierPart> drivePartsMap = LysaghtRadVariationImporter.GetDrivePartsMap(environment);
            
            RadPart radMasterPartSeriesA = environment.GetEntityAs<RadPart>(RadPart.DomesticRadId);
            RadPart radMasterPartSeriesAA = environment.GetEntityAs<RadPart>(RadPart.DomesticMaxiRadId);
            RadPart radMasterPartSeriesB = environment.GetEntityAs<RadPart>(RadPart.CommercialRadId);

            // Series A Doors
            #region Series A Doors
            {
                RadSupplierPart radPart = new RadSupplierPart(environment)
                {
                    InitialState = ObjectInitState.New,
                    Title = "Taurean Series A \"Domestic PR1ME\"",
                    WidthConstraint =
                        new NumericRange(ComparisonOperator.GTE, 750.0, ComparisonOperator.LTE, 3430),
                    HeightConstraint =
                        new NumericRange(ComparisonOperator.GTE, 1200.0, ComparisonOperator.LTE, 3100),

                    PartNumber = "RDA",

                    DoorTopOverlap = 0.0,
                    DoorSideOverlap = 25.0,
                    TrackProfileBreadth = 25.0,
                    TrackProfileDepth = 30.0,

                    JambPartNonDriveSide = environment.GetEntityAs<ZSectionSteel>(ZSectionSteel.EntityType.ENTITYID_Z10010),
                    JambPartDriveSide = environment.GetEntityAs<ZSectionSteel>(ZSectionSteel.EntityType.ENTITYID_Z15012),

                    DrivePartsSupportedList = new[]
                    {
                        noDrivePart,
                        directChainDrivePart,
                        residentialMotorDrivePart
                    },
                };


                #region Data

//                string data =
//@"680404121,FRMADR SER1 <1200HX<1250W CB  ,367.98,,
//680404122,FRMADR SER1 <2200HX<1250W CB  ,367.97,,
//680404123,FRMADR SER1 <2500HX<1250W CB  ,433.75,,
//680404124,FRMADR SER1 <3000HX<1250W CB  ,525.78,,
//680404181,FRMADR SER1 <1200HX<1850W CB  ,368.05,,
//680404182,FRMADR SER1 <2200HX<1850W CB  ,368.01,,
//680404183,FRMADR SER1 <2500HX<1850W CB  ,433.77,,
//680404184,FRMADR SER1 <3000HX<1850W CB  ,525.74,,
//680404251,FRMADR SER1 <1200HX<2515W CB  ,368.05,,
//680404252,FRMADR SER1 <2200HX<2515W CB  ,368.02,,
//680404253,FRMADR SER1 <2500HX<2515W CB  ,433.77,,
//680404254,FRMADR SER1 <3000HX<2515W CB  ,525.7,,
//680404281,FRMADR SER1 <1200HX<2800W CB  ,400.83,,
//680404282,FRMADR SER1 <2200HX<2800W CB  ,400.91,,
//680404283,FRMADR SER1 <2500HX<2800W CB  ,473.21,,
//680404284,FRMADR SER1 <3000HX<2800W CB  ,552.02,,
//680404311,FRMADR SER1 <1200HX<3150W CB  ,519.15,,
//680404312,FRMADR SER1 <2200HX<3150W CB  ,519.18,,
//680404313,FRMADR SER1 <2500HX<3150W CB  ,571.78,,
//680404314,FRMADR SER1 <3000HX<3150W CB  ,630.94,,
//680405121,FRMADR SER1 <1200HX<1250W ZL  ,387.71,,
//680405122,FRMADR SER1 <2200HX<1250W ZL  ,387.72,,
//680405123,FRMADR SER1 <2500HX<1250W ZL  ,453.49,,
//680405124,FRMADR SER1 <3000HX<1250W ZL  ,545.4,,
//680405181,FRMADR SER1 <1200HX<1850W ZL  ,387.69,,
//680405182,FRMADR SER1 <2200HX<1850W ZL  ,387.77,,
//680405183,FRMADR SER1 <2500HX<1850W ZL  ,453.47,,
//680405184,FRMADR SER1 <3000HX<1850W ZL  ,545.4,,
//680405251,FRMADR SER1 <1200HX<2515W ZL  ,387.75,,
//680405252,FRMADR SER1 <2200HX<2515W ZL  ,387.75,,
//680405253,FRMADR SER1 <2500HX<2515W ZL  ,453.48,,
//680405254,FRMADR SER1 <3000HX<2515W ZL  ,545.49,,
//680405281,FRMADR SER1 <1200HX<2800W ZL  ,420.61,,
//680405282,FRMADR SER1 <2200HX<2800W ZL  ,420.55,,
//680405283,FRMADR SER1 <2500HX<2800W ZL  ,492.9,,
//680405284,FRMADR SER1 <3000HX<2800W ZL  ,571.8,,
//680405311,FRMADR SER1 <1200HX<3150W ZL  ,538.93,,
//680405312,FRMADR SER1 <2200HX<3150W ZL  ,538.82,,
//680405313,FRMADR SER1 <2500HX<3150W ZL  ,591.48,,
//680405314,FRMADR SER1 <3000HX<3150W ZL  ,650.62,,
//";
//                LysaghtRadVariationImporter.Import(radPart, data, drivePartsMap);
//                radPart.Save(new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllChildren });
                #endregion

                catalog.AddSupplierPart(radMasterPartSeriesA, radPart);
            }

            {
                var radPart = new RadSupplierPart(environment)
                {
                    InitialState = ObjectInitState.New,

                    Title = "Taurean Series A \"Domestic PR1ME\" WindStrong",
                    WidthConstraint =
                        new NumericRange(ComparisonOperator.GTE, 750.0, ComparisonOperator.LTE, 3430),
                    HeightConstraint =
                        new NumericRange(ComparisonOperator.GTE, 1200.0, ComparisonOperator.LTE, 3100),

                    PartNumber = "RDA+RDWS",

                    IsWindlocked = true,

                    DoorTopOverlap = 0.0,
                    DoorSideOverlap = 50.0,
                    TrackProfileBreadth = 25.0,
                    TrackProfileDepth = 127.0,      // TODO: Check this number - find some technical specs for windolocked series A/AA doors

                    JambPartNonDriveSide = environment.GetEntityAs<ZSectionSteel>(ZSectionSteel.EntityType.ENTITYID_Z15012),
                    JambPartDriveSide = environment.GetEntityAs<ZSectionSteel>(ZSectionSteel.EntityType.ENTITYID_Z15012),

                    DrivePartsSupportedList = new[]
                    {
                        noDrivePart,
                        directChainDrivePart,
                        residentialMotorDrivePart
                    },
                };

                catalog.AddSupplierPart(radMasterPartSeriesA, radPart);
            }
            #endregion // Series A Doors


            // Series AA Doors
            #region Series AA Doors
            {
                RadSupplierPart radPart = new RadSupplierPart(environment)
                {
                    InitialState = ObjectInitState.New,

                    Title = "Taurean Series AA \"Domestic PR1ME\"",

                    WidthConstraint =
                        new NumericRange(ComparisonOperator.GT, 3430, ComparisonOperator.LTE, 5400),
                    HeightConstraint =
                        new NumericRange(ComparisonOperator.GTE, 1200.0, ComparisonOperator.LTE, 3100),

                    PartNumber = "RDAA",

                    DoorTopOverlap = 0.0,
                    DoorSideOverlap = 50.0,
                    TrackProfileBreadth = 25.0,
                    TrackProfileDepth = 60.0,

                    JambPartNonDriveSide = environment.GetEntityAs<ZSectionSteel>(ZSectionSteel.EntityType.ENTITYID_Z15012),
                    JambPartDriveSide = environment.GetEntityAs<ZSectionSteel>(ZSectionSteel.EntityType.ENTITYID_Z25015),

                    DrivePartsSupportedList = new[]
                    {
                        noDrivePart,
                        directChainDrivePart,
                        residentialMotorDrivePart
                    },
                };

                catalog.AddSupplierPart(radMasterPartSeriesAA, radPart);
            }

            {
                var radPart = new RadSupplierPart(environment)
                {
                    InitialState = ObjectInitState.New,

                    Title = "Taurean Series AA \"Domestic PR1ME\" WindStrong",

                    WidthConstraint =
                        new NumericRange(ComparisonOperator.GT, 3430, ComparisonOperator.LTE, 5400),
                    HeightConstraint =
                        new NumericRange(ComparisonOperator.GTE, 1200.0, ComparisonOperator.LTE, 3100),

                    PartNumber = "RDAA+RDWS",

                    IsWindlocked = true,

                    DoorTopOverlap = 0.0,
                    DoorSideOverlap = 50.0,
                    TrackProfileBreadth = 25.0,
                    TrackProfileDepth = 127.0,      // TODO: Check this number - find some technical specs for windolocked series A/AA doors

                    JambPartNonDriveSide = environment.GetEntityAs<ZSectionSteel>(ZSectionSteel.EntityType.ENTITYID_Z15012),
                    JambPartDriveSide = environment.GetEntityAs<ZSectionSteel>(ZSectionSteel.EntityType.ENTITYID_Z25015),

                    DrivePartsSupportedList = new[]
                    {
                        noDrivePart,
                        directChainDrivePart,
                        residentialMotorDrivePart
                    },
                };

                catalog.AddSupplierPart(radMasterPartSeriesAA, radPart);
            }
            #endregion // Series AA Doors


            // Series AA Doors
            #region Series B Doors
            {
                RadSupplierPart radPart = new RadSupplierPart(environment)
                {
                    InitialState = ObjectInitState.New,

                    Title = "Taurean Series B \"Commando Light Industrial\"",

                    WidthConstraint =
                        new NumericRange(ComparisonOperator.GTE, 750, ComparisonOperator.LTE, 5100),
                    HeightConstraint =
                        new NumericRange(ComparisonOperator.GTE, 2200.0, ComparisonOperator.LTE, 5100),

                    PartNumber = "RDB",

                    DoorTopOverlap = 0.0,
                    DoorSideOverlap = 50.0,
                    TrackProfileBreadth = 25.0,
                    TrackProfileDepth = 127.0,      // TODO: Check this number - find some technical specs for this series of door

                    JambPartNonDriveSide = environment.GetEntityAs<ZSectionSteel>(ZSectionSteel.EntityType.ENTITYID_Z15012),
                    JambPartDriveSide = environment.GetEntityAs<ZSectionSteel>(ZSectionSteel.EntityType.ENTITYID_Z25015),

                    DrivePartsSupportedList = new[]
                    {
                        noDrivePart,
                        directChainDrivePart,
                        planetaryChainDrivePart,
                        commercialMotorDrivePart
                    },
                };

                catalog.AddSupplierPart(radMasterPartSeriesB, radPart);
            }

            {
                var radPart = new RadSupplierPart(environment)
                {
                    InitialState = ObjectInitState.New,

                    Title = "Taurean Series B \"Commando Light Industrial\" WindStrong",

                    WidthConstraint =
                        new NumericRange(ComparisonOperator.GTE, 750, ComparisonOperator.LTE, 5100),
                    HeightConstraint =
                        new NumericRange(ComparisonOperator.GTE, 2200.0, ComparisonOperator.LTE, 5100),

                    PartNumber = "RDB+RDWS",

                    IsWindlocked = true,

                    DoorTopOverlap = 0.0,
                    DoorSideOverlap = 50.0,
                    TrackProfileBreadth = 25.0,
                    TrackProfileDepth = 127.0,      // TODO: Check this number - find some technical specs for this series of door

                    JambPartNonDriveSide = environment.GetEntityAs<ZSectionSteel>(ZSectionSteel.EntityType.ENTITYID_Z20015),
                    JambPartDriveSide = environment.GetEntityAs<ZSectionSteel>(ZSectionSteel.EntityType.ENTITYID_Z25015),

                    DrivePartsSupportedList = new[]
                    {
                        noDrivePart,
                        directChainDrivePart,
                        planetaryChainDrivePart,
                        commercialMotorDrivePart
                    },
                };

                catalog.AddSupplierPart(radMasterPartSeriesB, radPart);
            }
            #endregion // Series B Doors

            // STEP 3: Save Catalogue
            result = result.CombineLinked(catalog.Save(CMFObjectSaveArgs.SaveAllReferenced));

            // RETURN: SUCCESS, if all [measurable] steps succeeded
            return result;
        }


        #endregion
    }
}