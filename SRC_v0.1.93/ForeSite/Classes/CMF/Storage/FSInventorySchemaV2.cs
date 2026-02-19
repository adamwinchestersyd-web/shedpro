using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ForeSite.CMF.Entities.Inventory.Attributes;
using ForeSite.CMF.Entities.Inventory.Parts;
using ForeSite.CMF.Entities.Inventory.Parts.Floors;
using ForeSite.CMF.Entities.Inventory.Parts.Hardware;
using ForeSite.CMF.Entities.Inventory.Parts.LinearMetal;
using ForeSite.CMF.Entities.Inventory.Parts.Openings;
using ForeSite.CMF.Entities.Inventory.Parts.SheetMetal;
using ForeSite.CMF.Entities.Inventory.SupplierParts;
using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.BuildingModel.Conditions;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.ValueTypes;
using Resolv.CMF.Storage;
using Attribute = System.Attribute;



namespace ForeSite.CMF.Storage
{
    /// <summary>
    /// Changeover to Stramit
    /// </summary>
    public sealed class FSInventorySchemaV2 : StorageSchemaInfo
    {
        public static readonly StorageSchemaIdentifier Identifier = new StorageSchemaIdentifier("FSInventory", 2, 2);

        #region Constructor

        public FSInventorySchemaV2(bool isActiveVersion)
            : base(Identifier, FSInventorySchemaV1.Identifier, isActiveVersion)
        {
        }

        #endregion


        #region StorageSchemaInfo Implementation

        protected override OperationResult DoInitializeMetadata()
        {
            // This schema does not use any additional tables
            return OperationResult.Success;
        }


        protected override OperationResult DoInitialize(CMFEnvironment environment, StorageSchemaStatusInfo status)
        {
            // STEP 1: Call on default initialiser (to initialise tables / indexes etc)
                OperationResult resultBase = base.DoInitialize(environment, status);
                if (!resultBase.IsSuccess())
                    return resultBase;

            // STEP 2: Change names and properties of master parts
                // 2a) Sheet Metal
                    SetSheetMetalProperties(environment, SheetMetal.EntityType.ENTITYID_TrimDek, "Monoclad");
                    SetSheetMetalProperties(environment, SheetMetal.EntityType.ENTITYID_CustomOrb, "Corrugated");
                    SetSheetMetalProperties(environment, SheetMetal.EntityType.ENTITYID_TrimWall, "Monoclad (0.35)");
                    SetSheetMetalProperties(environment, SheetMetal.EntityType.ENTITYID_MultiClad, "K-Panel", 864.0);

                    // TODO: Put all sheetmetal into CSV, delete and re-create

                // 2b) Purlins
                    SetCSectionProperties(environment, CSectionSteel.EntityType.ENTITYID_C35030, 125.0);
                    // TODO: Put all C-Section into CSV, delete and re-create

                    // 2c) Tophats
                    // TODO: Put all tophat into CSV, delete and re-create
                    SetTopHatProperties(environment, TopHatSteel.EntityType.ENTITYID_TH64075, profileBreadthCrown:36.0, profileDepth:64.0, profileLip:22.0);
                    SetTopHatProperties(environment, TopHatSteel.EntityType.ENTITYID_TH64100, profileBreadthCrown: 36.0, profileDepth: 64.0, profileLip: 22.0);
                    SetTopHatProperties(environment, TopHatSteel.EntityType.ENTITYID_TH64120, profileBreadthCrown: 36.0, profileDepth: 64.0, profileLip: 22.0);

                    SetTopHatProperties(environment, TopHatSteel.EntityType.ENTITYID_TH96075, profileBreadthCrown: 36.0, profileDepth: 96.0, profileLip: 22.0, profileBreadthBase:109.0);
                    SetTopHatProperties(environment, TopHatSteel.EntityType.ENTITYID_TH96100, profileBreadthCrown: 36.0, profileDepth: 96.0, profileLip: 22.0, profileBreadthBase: 109.0);
                    SetTopHatProperties(environment, TopHatSteel.EntityType.ENTITYID_TH96120, profileBreadthCrown: 36.0, profileDepth: 96.0, profileLip: 22.0, profileBreadthBase: 109.0);

                // 2c) Flashings: Gutters
                    Guttering mPatternGuttering = environment.GetEntityAs<Guttering>(Guttering.MPatternId);
                    mPatternGuttering.PartNumber = "GUTTER-TRIMLINE";       // NOTE: This must be changed when STRAMIT Part Catalogue is introduced
                    mPatternGuttering.PartTitle = "M Pattern Gutter";
                    mPatternGuttering.Description = "Square profile gutter with concealed fixings";
                    mPatternGuttering.ProfileBreadth = 123.0;         
                    mPatternGuttering.ProfileDepthRear = 85.0;        
                    mPatternGuttering.ProfileDepthFront = 140.0;      
                    mPatternGuttering.Save();

            // RETURN: SUCCESS
            return OperationResult.Success | OperationResult.DataChanged;
        }


        private TopHatSteel SetTopHatProperties(CMFEnvironment environment, Guid id, double? profileBreadthCrown = null,
            double? profileBreadthBase = null, double? profileLip = null, double? profileDepth = null,
            double? thickness = null)
        {
            TopHatSteel part = environment.GetEntityAs<TopHatSteel>(id);
            string partNumber = part.PartNumber;

            if (profileBreadthCrown != null)
            {
                part.ProfileBreadthCrown = profileBreadthCrown.Value;
            }
            if (profileBreadthBase != null)
            {
                part.ProfileBreadthBase = profileBreadthBase.Value;
            }
            if (profileLip != null)
            {
                part.ProfileLip = profileLip.Value;
            }
            if (profileDepth != null)
            {
                part.ProfileDepth = profileDepth.Value;
            }

            // Retain Part Number
            part.PartNumber = partNumber;

            part.Save();

            // RETURN: Reference to loaded part
            return part;
        }


        private CSectionSteel SetCSectionProperties(CMFEnvironment environment, Guid id, double? profileBreadth = null)
        {
            CSectionSteel part = environment.GetEntityAs<CSectionSteel>(id);
            string partNumber = part.PartNumber;

            if (profileBreadth != null)
            {
                part.ProfileBreadth = profileBreadth.Value;
            }
            part.Save();


            part.PartNumber = partNumber;

            // RETURN: Reference to loaded part
            return part;
        }


        private SheetMetal SetSheetMetalProperties(CMFEnvironment environment, Guid id, string title = null, double? coverage = null)
        {
            SheetMetal part = environment.GetEntityAs<SheetMetal>(id);
            string partNumber = part.PartNumber;

            if (title != null)
            {
                part.Title = title;
            }
            if (coverage != null)
            {
                part.SheetCoverage = coverage.Value;
            }
            part.Save();

            part.PartNumber = partNumber;

            // RETURN: Reference to loaded part
            return part;
        }


        #endregion
    }
}