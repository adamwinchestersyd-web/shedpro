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
    public class FSSupplierInventoryDataLysaghtSchemaV2 : FSSupplierInventoryDataSchemaBase
    {
        public static readonly StorageSchemaIdentifier Identifier = new StorageSchemaIdentifier("FSSupplierInventoryDataLysaght", 2, 2);

        #region Constructor

        public FSSupplierInventoryDataLysaghtSchemaV2(bool isActiveVersion)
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
            OperationResult result = OperationResult.Success;

            result = result.CombineLinked(this.DoInitializeExInventorySchemaV2(environment, status));
            result = result.CombineLinked(this.DoInitializeExInventorySchemaV3(environment, status));
            result = result.CombineLinked(this.DoInitializeExInventorySchemaV4(environment, status));
            result = result.CombineLinked(this.DoInitializeExInventorySchemaV5(environment, status));

            return result;
        }

        protected override OperationResult DoInitializeSuppliers(CMFEnvironment environment, StorageSchemaStatusInfo status)
        {
            // Nothing to do
            return OperationResult.Success;
        }


        protected override OperationResult DoInitializeSupplierPartsCatalogs(CMFEnvironment environment, StorageSchemaStatusInfo status)
        {
            // Nothing to do
            return OperationResult.Success;
        }

        protected override OperationResult DoInitializeDomainPartsCatalogs(CMFEnvironment environment, StorageSchemaStatusInfo status)
        {
            // Nothing to do
            return OperationResult.Success;
        }

        #endregion


        #region Changes from former FSSupplierInventorySchemaV2

        private OperationResult DoInitializeExInventorySchemaV2(CMFEnvironment environment, StorageSchemaStatusInfo status)
        {
            // STEP 1: Update/create supplier parts
                DoUpdateLysaghtRADDrives(environment);
                DoCreateLysaghtRADRemoteControlHandsetPart(environment);

            // STEP 2: Update Pricing
                // 2a) Load Pricing Data
                    // Full Lysaght Catalogue (metal and RADs)
                    string csvData = ForeSite.Properties.Resources.PricingLysaght201610;

                    // NOTE: Alternative to load directly from embedded resource. Also Note: Buld action will have 
                    //       to be changed from NONE to Embedded Resource. Data can then be loaded as so: 
                    //
                    //       using (Stream pricingData = 
                    //                 Assembly.GetExecutingAssembly().GetManifestResourceStream(
                    //                      "ForeSite.Resources.Data.PricingLysaght201610.csv")
                    //             ) { ... }

                // 2b) Apply pricing data to catalogues
                    SupplierPartsCatalog lysaghtCatalog = LysaghtSupplierParts.SetPricing(environment, SupplierPartsCatalog.LysaghtCatalogId, csvData, saveCatalog: false);
                    lysaghtCatalog.Title = "Lysaght: PA Doors, Sheeting and Steel Framing: 2016/2017";
                    lysaghtCatalog.Save();

                    SupplierPartsCatalog lysaghtRadCatalog = LysaghtSupplierParts.SetPricing(environment, SupplierPartsCatalog.LysaghtRadCatalogId, csvData, saveCatalog: false);
                    lysaghtRadCatalog.Title = "Lysaght: Roller Doors: 2016/2017";
                    lysaghtRadCatalog.Save();

            // RETURN: SUCCESS
            return OperationResult.Success | OperationResult.DataChanged;
        }

        #endregion // Changes from former FSSupplierInventorySchemaV2



        #region Changes from former FSSupplierInventorySchemaV3

        private OperationResult DoInitializeExInventorySchemaV3(CMFEnvironment environment, StorageSchemaStatusInfo status)
        {
            // STEP 1: Update/create supplier parts
            DoFixLysaghtSeries3RADVariations(environment);
            DoCreateLysaghtRADRemoteControlHandsetPart(environment);

            return OperationResult.Success | OperationResult.DataChanged;
        }

        #endregion // Changes from former FSSupplierInventorySchemaV3



        #region Changes from former FSSupplierInventorySchemaV4

        private OperationResult DoInitializeExInventorySchemaV4(CMFEnvironment environment, StorageSchemaStatusInfo status)
        {
            DoFixLysaghtPartDefinitions(environment);
            DoFixScrewPackSizes(environment);

            return OperationResult.Success | OperationResult.DataChanged;
        }

        #endregion // Changes from former FSSupplierInventorySchemaV4



        #region Changes from former FSSupplierInventorySchemaV5

        private OperationResult DoInitializeExInventorySchemaV5(CMFEnvironment environment, StorageSchemaStatusInfo status)
        {
            SupplierPartsCatalog catalog = environment.GetEntityAs<SupplierPartsCatalog>(SupplierPartsCatalog.LysaghtCatalogId);

            // Correct Nozzle/Pop Part Number
            Flashing nozzlePart = environment.GetEntityAs<Flashing>(Flashing.EntityType.ENTITYID_GutterPop100x75);
            SupplierPart nozzleSupplierPart = catalog.GetSupplierPart(nozzlePart);
            nozzleSupplierPart.PartNumber = "700352540";
            nozzleSupplierPart.Description = "Nozzle/Drop 100x75/90mm Round: Zincalume";
            nozzleSupplierPart.Save();


            // Correct Trim Angle Part Number
            LFlashing trimAnglePart = environment.GetEntityAs<LFlashing>(LFlashing.EntityType.ENTITYID_TrimAngle);
            SupplierPart trimAngleSupplierPart = catalog.GetSupplierPart(trimAnglePart);
            trimAngleSupplierPart.PartNumber = "230990238";
            trimAngleSupplierPart.Save();


            // Modify No-Neoprene 10x16 screws to with-Neoprene
            Fixing tek10x16Part = environment.GetEntityAs<Fixing>(Fixing.EntityType.ENTITYID_TekScrewM10x16);
            tek10x16Part.PartTitle = "Tek Screw: 10G x 16mm";
            tek10x16Part.Description = "Tek Screw: 10G x 16mm length, with Neoprene Washer";
            tek10x16Part.Save();

            catalog.DeleteSupplierParts(tek10x16Part, true);
            catalog.AddSupplierPartWithFinishVariations(Fixing.EntityType.ENTITYID_TekScrewM10x16, "650110170", 5.49, "650110171", 8.63, 100, 100, 100, 100);


            // Remove unused Tek Screw parts
            catalog.DeleteSupplierPartsAndMasterPart(Fixing.EntityType.ENTITYID_TekScrewM12x35Unused, true);
            catalog.DeleteSupplierPartsAndMasterPart(Fixing.EntityType.ENTITYID_TekScrewM12x45Unused, true);
            catalog.DeleteSupplierPartsAndMasterPart(Fixing.EntityType.ENTITYID_TekScrewM12x55Unused, true);

            // Remove Unused Guttering
            catalog.DeleteSupplierPartsAndMasterPart(Guttering.QuadLoFrontId_Unused, true);
            catalog.DeleteSupplierPartsAndMasterPart(Flashing.EntityType.ENTITYID_QuadLoEndStop_Unused, true);
            catalog.DeleteSupplierPartsAndMasterPart(Bracket.EntityType.ENTITYID_QuadLoGutterBracket_Unused, true);

            // Remove Unused Brackets
            catalog.DeleteSupplierPartsAndMasterPart(Bracket.EntityType.ENTITYID_GPB350_Unused, true);
            catalog.DeleteSupplierPartsAndMasterPart(Bracket.EntityType.ENTITYID_GPB400_Unused, true);

            // Removed Unused C-Sections
            catalog.DeleteSupplierPartsAndMasterPart(CSectionSteel.EntityType.ENTITYID_SC20012_Unused, true);
            catalog.DeleteSupplierPartsAndMasterPart(CSectionSteel.EntityType.ENTITYID_SC20015_Unused, true);
            catalog.DeleteSupplierPartsAndMasterPart(CSectionSteel.EntityType.ENTITYID_SC20019_Unused, true);

            catalog.DeleteSupplierPartsAndMasterPart(CSectionSteel.EntityType.ENTITYID_SC25015_Unused, true);
            catalog.DeleteSupplierPartsAndMasterPart(CSectionSteel.EntityType.ENTITYID_SC25019_Unused, true);

            // Add Missing Parts

            // Add Parts for Cyclonic Roof Screws
            catalog.AddSupplierPartWithFinishVariations(Fixing.EntityType.ENTITYID_RoofZipCyclonic50, "650114610", 103.08, "650114611", 119.70, 250, 250, 250, 250);
            catalog.AddSupplierPartWithFinishVariations(Fixing.EntityType.ENTITYID_RoofZipCyclonic65, "650114612", 128.55, "650114613", 145.17, 250, 250, 250, 250);

            // Add missing C-Sections
            string partsData =
            @"SupplierPartNumber,PartNumber,PartTitle,PartDescription,PricingModel,UOM,UnitQty,UnitPrice,UnitIncrement,MinimumQuantity,UnitOptions
400242,SC40024,,Supa C400 24,Length,LM,1000,115.05,1,300,2
400302,SC40030,,Supa C400 30,Length,LM,1000,129.42,1,300,2
400322,SC40032,,Supa C400 32,Length,LM,1000,47.57,1,300,2
";
            catalog.ImportParts(partsData);
            catalog.Save(new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced });

            return OperationResult.Success | OperationResult.DataChanged;
        }

        #endregion // Changes from former FSSupplierInventorySchemaV5



        #region Schema Update Implementations

        private void DoUpdateLysaghtRADDrives(CMFEnvironment environment)
        {
            // STEP 1: UPDATE RAD Drive Remote Control Supplier Parts
                RadDriveSupplierPart residentialMotorDrivePart = environment.GetEntityAs<RadDriveSupplierPart>(LysaghtSupplierParts.LysaghtDriveIdResidentialRemoteDrive);
                residentialMotorDrivePart.PartTitle = "ATA RDO GDO-6v4 Easy Roller Gen2 Residential Door Opener";
                residentialMotorDrivePart.PartNumber = "62717";
                residentialMotorDrivePart.UnitPrice = 327.78;
                residentialMotorDrivePart.UnitPriceQuantity = 1.0;
                residentialMotorDrivePart.Save();

                RadDriveSupplierPart commercialMotorDrivePart = environment.GetEntityAs<RadDriveSupplierPart>(LysaghtSupplierParts.LysaghtDriveIdCommercialRemoteDrive);
                commercialMotorDrivePart.PartTitle = "ATA RDO GDO-10v3 Toro Industrial Door Opener (includes 2 x PTX-5v2 remotes)";
                commercialMotorDrivePart.PartNumber = "61480";
                commercialMotorDrivePart.UnitPrice = 616.67;
                commercialMotorDrivePart.UnitPriceQuantity = 1.0;
                residentialMotorDrivePart.Save();
        }

        private void DoCreateLysaghtRADRemoteControlHandsetPart(CMFEnvironment environment)
        { 
            // STEP 1: Add Remote Control Part (additional remote handset)
                GenericPart remoteControlPart = new GenericPart(environment)
                {
                    Id = GenericPart.EntityType.ENTITYID_RADRemoteControl,
                    InitialState = ObjectInitState.New,

                    PartNumber = "REMOTE-CONTROL",
                    PartTitle = "Additional Remote Control",
                    Description = "Additional remote control handset for remote roller door opener",
                    PricingModel = PricingModel.Count
                };
                remoteControlPart.Save();

                GenericSupplierPart remoteControlSupplierPart = new GenericSupplierPart(environment)
                {
                    Id = new Guid("1871A547-3054-4DA2-AECE-D1F709895F1F"),
                    InitialState = ObjectInitState.New,

                    PartNumber = "62498",
                    PartTitle = "ATA TrioCode™ 128 PTX-5v2 Black 4-Button Remote, for Industrial and Residential Openers",

                    UnitPrice = 61.0,
                    UnitPriceQuantity = 1
                };
                remoteControlSupplierPart.Save();

                SupplierPartsCatalog lysaghtRadCatalog = environment.GetEntityAs<SupplierPartsCatalog>(SupplierPartsCatalog.LysaghtRadCatalogId);
                lysaghtRadCatalog.AddSupplierPart(remoteControlPart, remoteControlSupplierPart);
                lysaghtRadCatalog.Save(new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllChildren });
        }


        private void DoFixLysaghtSeries3RADVariations(CMFEnvironment environment)
        {
            // STEP 1: UPDATE RAD Drive Remote Control Supplier Parts
                SupplierPartsCatalog radCatalog = environment.GetEntityAs<SupplierPartsCatalog>(SupplierPartsCatalog.LysaghtRadCatalogId);
                RadPart radMasterPart = environment.GetEntityAs<RadPart>(RadPart.DomesticMaxiRadId);

                ISupplierPartsCatalogEntry lysaghtSeries3RadEntry;
                if (!radCatalog.TryGetSupplierParts(radMasterPart, out lysaghtSeries3RadEntry))
                {
                    throw new Exception("Unable to update Lysaght Series 3 RAD variations. Could not get Series 3 Supplier Part from Lysaght RAD catalog!");
                }
                if (lysaghtSeries3RadEntry.SupplierPartsCount != 1)
                {
                    throw new Exception(String.Format("Unable to update Lysaght Series 3 RAD variations. Unexpected number of matching supplier RADs ({0}). There should be one!", lysaghtSeries3RadEntry.SupplierPartsCount));
                }

                RadSupplierPart lysaghtSeries3Rad = Converters.CastTo<RadSupplierPart>(lysaghtSeries3RadEntry[0], ensureNonNull:true);

                // Update door top overlap for series 3 doors
                lysaghtSeries3Rad.DoorTopOverlap = 80;

                // Correct missing variations by deleting all variations and re-establishing complete list
                lysaghtSeries3Rad.Variations.DeleteValues();
            
            string data= 
@"680412341,FRMADR SER3 <1200HX<3400W CB  ,835.23,,
680412342,FRMADR SER3 <2100HX<3400W CB  ,835.23,,
680412343,FRMADR SER3 <2400HX<3400W CB  ,879.57,,
680412344,FRMADR SER3 <2700HX<3400W CB  ,898.55,,
680412345,FRMADR SER3 <3000HX<3400W CB  ,1038.24,,
680412391,FRMADR SER3 <1200HX<3900W CB  ,885.84,,
680412392,FRMADR SER3 <2100HX<3900W CB  ,885.84,,
680412393,FRMADR SER3 <2400HX<3900W CB  ,917.59,,
680412394,FRMADR SER3 <2700HX<3900W CB  ,943.07,,
680412395,FRMADR SER3 <3000HX<3900W CB  ,1095.13,,
680412431,FRMADR SER3 <1200HX<4370W CB  ,955.78,,
680412432,FRMADR SER3 <2100HX<4370W CB  ,955.78,,
680412433,FRMADR SER3 <2400HX<4370W CB  ,1000.18,,
680412434,FRMADR SER3 <2700HX<4370W CB  ,1031.88,,
680412435,FRMADR SER3 <3000HX<4370W CB  ,1152.25,,
680412481,FRMADR SER3 <1200HX<4800W CB  ,1038.24,,
680412482,FRMADR SER3 <2100HX<4800W CB  ,1038.24,,
680412483,FRMADR SER3 <2400HX<4800W CB  ,1088.94,,
680412484,FRMADR SER3 <2700HX<4800W CB  ,1114.28,,
680412485,FRMADR SER3 <3000HX<4800W CB  ,1240.98,,
680412511,FRMADR SER3 <1200HX<5100W CB  ,1095.13,,
680412512,FRMADR SER3 <2100HX<5100W CB  ,1095.13,,
680412513,FRMADR SER3 <2400HX<5100W CB  ,1152.25,,
680412514,FRMADR SER3 <2700HX<5100W CB  ,1190.28,,
680412515,FRMADR SER3 <3000HX<5100W CB  ,1329.94,,
680413341,FRMADR SER3 <1200HX<3400W ZL  ,752.82,,
680413342,FRMADR SER3 <2100HX<3400W ZL  ,752.82,,
680413343,FRMADR SER3 <2400HX<3400W ZL  ,797.17,,
680413344,FRMADR SER3 <2700HX<3400W ZL  ,816.12,,
680413345,FRMADR SER3 <3000HX<3400W ZL  ,936.58,,
680413391,FRMADR SER3 <1200HX<3900W ZL  ,803.51,,
680413392,FRMADR SER3 <2100HX<3900W ZL  ,803.51,,
680413393,FRMADR SER3 <2400HX<3900W ZL  ,828.78,,
680413394,FRMADR SER3 <2700HX<3900W ZL  ,854.21,,
680413395,FRMADR SER3 <3000HX<3900W ZL  ,987.31,,
680413431,FRMADR SER3 <1200HX<4370W ZL  ,860.59,,
680413432,FRMADR SER3 <2100HX<4370W ZL  ,860.59,,
680413433,FRMADR SER3 <2400HX<4370W ZL  ,905.04,,
680413434,FRMADR SER3 <2700HX<4370W ZL  ,930.42,,
680413435,FRMADR SER3 <3000HX<4370W ZL  ,1038.11,,
680413481,FRMADR SER3 <1200HX<4800W ZL  ,936.58,,
680413482,FRMADR SER3 <2100HX<4800W ZL  ,936.58,,
680413483,FRMADR SER3 <2400HX<4800W ZL  ,981.1,,
680413484,FRMADR SER3 <2700HX<4800W ZL  ,1006.52,,
680413485,FRMADR SER3 <3000HX<4800W ZL  ,1120.59,,
680413511,FRMADR SER3 <1200HX<5100W ZL  ,987.31,,
680413512,FRMADR SER3 <2100HX<5100W ZL  ,987.31,,
680413513,FRMADR SER3 <2400HX<5100W ZL  ,1038.11,,
680413514,FRMADR SER3 <2700HX<5100W ZL  ,1076.14,,
680413515,FRMADR SER3 <3000HX<5100W ZL  ,1202.89,,
";

            LysaghtRadVariationImporter.Import(lysaghtSeries3Rad, data);
            lysaghtSeries3Rad.Save(new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllChildren });
        }


        private void DoFixLysaghtPartDefinitions(CMFEnvironment environment)
        {
            SupplierPartsCatalog catalog = environment.GetEntityAs<SupplierPartsCatalog>(SupplierPartsCatalog.LysaghtCatalogId);

            // STEP 1: Fix C10019
                CSectionSteel c10019Part = environment.GetEntityAs<CSectionSteel>(CSectionSteel.EntityType.ENTITYID_C10019);
                SupplierPart c10019SupplierPart = catalog.GetSupplierPart(c10019Part);
                c10019SupplierPart.UnitPriceQuantity = 1000;
                c10019SupplierPart.Save();

            // STEP 2: Fix Pop Rivets
                Fixing rivetPart = environment.GetEntityAs<Fixing>(Fixing.EntityType.ENTITYID_PopRivetAl32mm);
                SupplierPart rivetSupplierPart = catalog.GetSupplierPart(rivetPart);
                rivetSupplierPart.UnitPriceQuantity = 100;
                rivetSupplierPart.Save();
        }


        private void DoFixScrewPackSizes(CMFEnvironment environment)
        {
            string csvData = @"
Key,UOM,UOM Increment,Subgroup Description, Net 
650110152,TH,HU,SH 10X16 NO NEO UNPAINTED     ,54.94
650110153,TH,HU,SH 10X16 NO NEO PAINTED       ,83
650110160,TH,HU,SH 10X16 UNPAINTED PK/1000    ,77.83
650110161,TH,HU,SH 10X16 PAINTED PK/1000      ,88.46
650110162,TH,HU,SH 10X16 NO NEO UNP PK/1000   ,54.94
650110163,TH,HU,SH 10X16 NO NEO PAINTED PK1000,83
650110164,HU,,SH 10X16 NO NEO PNTD (PK/100) ,8.65
650110165,HU,,SH 10X16 NO NEO UNPNTD PK/100 ,7.86
650110170,HU,,SH 10X16 UNPAINTED (PK/100)   ,5.49
650110171,HU,,SH 10X16 PAINTED (PK/100)     ,8.63
650110202,TH,HU,SP 10X20 N/NEO RTEK UNP PK1000,152.2
650110203,TH,HU,SP 10X20 N/NEO RTEK PTD PK1000,183.26
650110204,HU,,SP 10X20 N/NEO RTEK UNP PK100 ,17.7
650110205,HU,,SP 10X20 N/NEO RTEK PTD PK100 ,20.65
650110207,TH,HU,SP 10X20 N/NEO RIPPLETEK PTD  ,183.26
650110250,TH,HU,SH 10X25 UNPAINTED  PK/1000   ,92.13
650110251,TH,HU,SH 10X25 PAINTED PK/1000      ,127.2
650112208,TH,HU,SH 12X20 UNPAINTED (PK OF 100),15.47
650112209,HU,,SH 12X20 PAINTED (PK OF 100)  ,18.58
650112210,HU,,SH 12X20 NO NEO UPTD (PK/100) ,12.05
650112211,500,HU,SH 12X20 UNPAINTED (PK OF 500),51.08
650112212,500,HU,SH 12X20 PAINTED   (PK OF 500),79.97
650112213,500,HU,SH 12X20 NO NEO UNPNTD PK/500 ,48.24
650112302,TH,HU,SH 12X30 NO NEO UNPNT PK/1000 ,128
650112303,HU,HU,SH 12X30 NO NEO UNPNTD PK/100 ,15.28
650112325,500,HU,SH 12X32 SERIES 500 PK/500    ,165.79
650112326,500,HU,SH 12X32 S/500 N/NEO PK/500   ,48.85
650112350,TH,HU,SH 12X35 UNPAINTED PK/1000    ,128.56
650112351,TH,HU,SH 12X35 PAINTED PK/1000      ,159.62
650112353,HU,,SH 12X35 UNPAINTED (PK OF 100),14.83
650112354,HU,,SH 12X35 PAINTED (PK OF 100)  ,17.83
650112450,TH,HU,SH 12X45 UNPAINTED PK/1000    ,132.67
650112451,TH,HU,SH 12X45 PAINTED PK/1000      ,162.84
650112452,TH,HU,SH 12X45 NO NEO UNPNT PK/1000 ,139.22
650112455,50,,SH 12X45 NO NEO PAINTED PK50  ,13.78
650112458,HU,,SH 12X45 UNPAINTED PK/100     ,15.68
650112459,HU,,SH 12X45 PAINTED PK/100       ,18.79
650112460,HU,,SH 12X45 NO NEO U/PNTD PK/100 ,13.92
";

            // STEP 1: Get reference to catalog (throws exception if not found)
                SupplierPartsCatalog catalog = environment.GetEntityAs<SupplierPartsCatalog>(SupplierPartsCatalog.LysaghtCatalogId, ObjectDetailLevel.ALL);

            // STEP 2: Get pricing data from embedded csv file and apply to catalog
                var operation = new SupplierPricingImportOperation(catalog);
                operation.CSVContents = csvData;
                operation.Import(forceImport:false);
                operation.Apply(saveCatalog:true);
        }

        #endregion // Schema Update Implementations
    }
}