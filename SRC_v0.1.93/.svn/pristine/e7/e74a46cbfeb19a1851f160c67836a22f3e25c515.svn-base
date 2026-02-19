using ForeSite.CMF.Entities.Inventory.Parts;
using ForeSite.CMF.Entities.Inventory.Parts.Hardware;
using ForeSite.CMF.Entities.Inventory.Parts.Openings;
using ForeSite.CMF.Entities.Inventory.SupplierParts;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Storage;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ForeSite.CMF.Storage {
    public class FSSupplierInventoryDataStramitSchemaV5 : FSSupplierInventoryDataSchemaBase {

        public static readonly StorageSchemaIdentifier Identifier = new StorageSchemaIdentifier("FSSupplierInventoryDataStramit", 5, 5);

        #region Constructor
        public FSSupplierInventoryDataStramitSchemaV5(bool isActiveVersion) 
            : base(id: Identifier, previousVersionId: FSSupplierInventoryDataStramitSchemaV4.Identifier, isActiveVersion: isActiveVersion)
        {
        }
        #endregion

        protected override OperationResult DoInitializeBaseData(CMFEnvironment environment, StorageSchemaStatusInfo status) {
            return OperationResult.Success;
        }

        protected override OperationResult DoInitializeDomainPartsCatalogs(CMFEnvironment environment, StorageSchemaStatusInfo status) {
            return OperationResult.Success;
        }

        protected override OperationResult DoInitializeSupplierPartsCatalogs(CMFEnvironment environment, StorageSchemaStatusInfo status) {
            
            // STEP 1: Load full catalog and all supplier parts
                SupplierPartsCatalog catalog = environment.GetEntityAs<SupplierPartsCatalog>(SupplierPartsCatalog.TaureanRadCatalogId, ObjectDetailLevel.ALL); // Throws exception if not found
            

            // STEP 2: Update Motor Drive Supplier Parts
                RadDrivePart motorDriveMasterPart = environment.GetEntityAs<RadDrivePart>(RadDrivePart.MotorDriveId);    

                // 2a) Commercial and Windlocked Door Motor (Grifco)
                    RadDriveSupplierPart grifcoDrive = environment.GetEntityAs<RadDriveSupplierPart>(StramitSupplierParts.CommercialRemoteDriveId);
                    grifcoDrive.PartNumber = StramitSupplierParts.CommercialRemoteDrivePartNumberV5;
                    grifcoDrive.Title = "GRIFCO LR-Drive";
                    grifcoDrive.UnitPrice = 476.29;
                    //grifcoDrive.Save(CMFObjectSaveArgs.SaveAllChildren);      // Item will be saved on catalog save

                // 2b) Residential (A and AA) Non-Windlocked Motor
                    RadDriveSupplierPart merlinDrive = environment.GetEntityAs<RadDriveSupplierPart>(StramitSupplierParts.ResidentialRemoteDriveId);
                    merlinDrive.PartNumber = StramitSupplierParts.ResidentialRemoteDrivePartNumberV5;
                    merlinDrive.Title = "Merlin Silent Drive Elite";
                    merlinDrive.UnitPrice = 223.0;
                    //merlinDrive.Save(CMFObjectSaveArgs.SaveAllChildren);      // Item will be saved on catalog save


            // STEP 3: Update RAD DriveTypesAllowed mappings
                Guid[] radMasterPartIds = new Guid[] { RadPart.DomesticRadId, RadPart.DomesticMaxiRadId, RadPart.CommercialRadId };
                RadDriveSupplierPart[] windlockedMotorDrives = new RadDriveSupplierPart[] { grifcoDrive, grifcoDrive, grifcoDrive };    // All door series use the Grifco drive when Windlocks are used
                RadDriveSupplierPart[] nonWindlockedMotorDrives = new RadDriveSupplierPart[] { merlinDrive, merlinDrive, grifcoDrive };

                for (int i = 0; i < radMasterPartIds.Length; i++)
                {
                    Guid radPartId = radMasterPartIds[i];
                    DoUpdateRadMotorDriveType(catalog, radPartId, windlockedMotorDrives[i], nonWindlockedMotorDrives[i]);
                }


            // STEP 4: Save Updated Catalogue
                OperationResult result = catalog.Save(CMFObjectSaveArgs.SaveAllChildren);

            // RETURN: SUCCESS, if all measurable steps were successful
            return result;

        }

        protected override OperationResult DoInitializeSuppliers(CMFEnvironment environment, StorageSchemaStatusInfo status) {
            return OperationResult.Success;
        }




        private void DoUpdateRadMotorDriveType(SupplierPartsCatalog catalog, Guid radMasterPartID, RadDriveSupplierPart windlockedDriveSupplierPart, RadDriveSupplierPart nonWindlockedDriveSupplierPart)
        {
            // STEP 1: Get all Supplier RAD parts (door series) linked to the master part
                IEnumerable<RadSupplierPart> radSupplierParts = catalog.GetSupplierPartsAs<RadSupplierPart>(radMasterPartID);
                if (radSupplierParts == null)
                {
                    return;
                }

            // STEP 2: Replace motor drive option with appropriate motor drive part
                bool isReplaced = false;
                foreach (var radSupplierPart in radSupplierParts)
                {
                    RadDriveSupplierPart newDrivePart = (radSupplierPart.IsWindlocked)
                        ? windlockedDriveSupplierPart
                        : nonWindlockedDriveSupplierPart;

                    for (int i = 0; i < radSupplierPart.DrivePartsSupported.Count; i++)
                    {
                        var existingDrivePart = radSupplierPart.DrivePartsSupported.GetValueAs<RadDriveSupplierPart>(i);
                        if (existingDrivePart != null && existingDrivePart.Part != null && existingDrivePart.Part.Id == RadDrivePart.MotorDriveId)
                        {
                            if (newDrivePart != null)
                            {
                                radSupplierPart.DrivePartsSupported.SetValue(i, newDrivePart, PropertySetArgs.SystemSpecifiedValue);
                            }
                            else
                            {
                                radSupplierPart.DrivePartsSupported.DeleteValue(i, PropertySetArgs.SystemSpecifiedValue);
                            }
                            
                            isReplaced = true;
                        }
                    }

                    // If we couldn't find an existing motor drive, then add one
                    if (!isReplaced && (newDrivePart != null))
                    {
                        radSupplierPart.DrivePartsSupported.AppendValue(newDrivePart, PropertySetArgs.SystemSpecifiedValue);
                    }
                }


        }

    }
}
