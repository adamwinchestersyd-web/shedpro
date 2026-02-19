using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ForeSite.CMF.Entities.Inventory.Parts;
using ForeSite.CMF.Entities.Inventory.Parts.Hardware;
using ForeSite.CMF.Entities.Inventory.Parts.LinearMetal;
using ForeSite.CMF.Entities.Inventory.Parts.SheetMetal;
using ForeSite.Designer.MaterialList;
using ForeSite.Designer.WindCode;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.DataTypes;
using Resolv.CMF.Storage;

namespace ForeSite.CMF.Storage
{
    public sealed class FSEngineeringSchemaV6 : StorageSchemaInfo
    {
        public static readonly StorageSchemaIdentifier Identifier = new StorageSchemaIdentifier(FSEngineeringSchema.SchemaName, 6, 6);

        #region Constructor

        public FSEngineeringSchemaV6(bool isActiveVersion)
            : base(Identifier, FSEngineeringSchemaV5.Identifier, isActiveVersion)
        {
        }

        #endregion



        #region StorageSchemaInfo Implementation

        protected override StorageSchemaStatusInfo DoGetStatus(CMFEnvironment environment)
        {
            StorageSchemaStatusInfo result = base.DoGetStatus(environment);
            return FSEngineeringSchema.GetSchemaStatus(environment, result);        // Further process loaded status information to deduce versions prior to version 3
        }

        protected override OperationResult DoInitializeMetadata()
        {
            // This schema does not use any additional tables
            return OperationResult.Success;
        }

        protected override OperationResult DoInitialize(CMFEnvironment environment, StorageSchemaStatusInfo status)
        {
            // STEP 1: Create Parts for Cyclonic Roof Screws
                new Fixing(environment)
                {
                    Id = Fixing.EntityType.ENTITYID_RoofZipCyclonic50,
                    InitialState = ObjectInitState.New,
                    PartNumber = "RFCYC50",
                    PartTitle = "Roof-Lock Cyclonic Screw Assembly: 50mm",
                    Description = "Roof Lock Cyclonic Screw Assembly: 50mm",
                    PricingModel = PricingModel.Count
                }.Save();

                new Fixing(environment)
                {
                    Id = Fixing.EntityType.ENTITYID_RoofZipCyclonic65,
                    InitialState = ObjectInitState.New,
                    PartNumber = "RFCYC65",
                    PartTitle = "Roof-Lock Cyclonic Screw Assembly: 65mm",
                    Description = "Roof Lock Cyclonic Screw Assembly: 65mm",
                    PricingModel = PricingModel.Count
                }.Save();

            // STEP 2: Add Cyclonic Roof Screw parts to wind codes
                var recursiveSaveArgs = new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllChildren };

                var windCodeC1 = environment.GetEntityAs<WindCode>(WindCode.EntityType.ENTITYID_C1);
                DoInitialize_UpdateWindCodeCyclonicRoofScrews(windCodeC1);
                windCodeC1.Save(recursiveSaveArgs);

                var windCodeC2 = environment.GetEntityAs<WindCode>(WindCode.EntityType.ENTITYID_C2);
                DoInitialize_UpdateWindCodeCyclonicRoofScrews(windCodeC2);
                windCodeC2.Save(recursiveSaveArgs);


            // STEP 3: Update WindCodeSettings
                this.InitializeEntityType<WindCodeSettings.EntityType>(status, environment, StorageSchemaInitializeArgs.ALL);


            return OperationResult.Success | OperationResult.DataChanged;
        }


        private void DoInitialize_UpdateWindCodeCyclonicRoofScrews(WindCode windCode)
        {
            var windCodeSettings = windCode.Settings;

            foreach (
                SheetMetalEngineeringProfile scheduleItem in
                windCodeSettings.PurlinSpacingSchedule.GetValuesEntitiesAs<SheetMetalEngineeringProfile>())
            {
                scheduleItem.ScrewType = DoInitialize_UpdateWindCodeCyclonicRoofScrews_GetScrewPart(scheduleItem.Part);

                // TODO: Determine whether screw count needs to change?
            }
        }

        private Fixing DoInitialize_UpdateWindCodeCyclonicRoofScrews_GetScrewPart(SheetMetal sheetMetalPart)
        {
            CMFEnvironment environment = sheetMetalPart.Environment;

            if (sheetMetalPart.Id == SheetMetal.EntityType.ENTITYID_TrimDek || sheetMetalPart.Id == SheetMetal.EntityType.ENTITYID_TrimWall)
            {
                return environment.GetEntityAs<Fixing>(Fixing.EntityType.ENTITYID_RoofZipCyclonic65);
            }
            else if (sheetMetalPart.Id == SheetMetal.EntityType.ENTITYID_CustomOrb)
            {
                return environment.GetEntityAs<Fixing>(Fixing.EntityType.ENTITYID_RoofZipCyclonic50);
            }
            else
            {
                return environment.GetEntityAs<Fixing>(Fixing.EntityType.ENTITYID_RoofZipScrew50);
            }
        }

        #endregion
    }
}
