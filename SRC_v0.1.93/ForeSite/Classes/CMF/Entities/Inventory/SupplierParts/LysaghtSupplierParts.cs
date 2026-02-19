using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ForeSite.CMF.Operations;
using Resolv.CMF;

namespace ForeSite.CMF.Entities.Inventory.SupplierParts
{
    public static class LysaghtSupplierParts
    {
        #region Constants

        public static readonly Guid LysaghtDriveIdNone = new Guid("A47470B9-B581-4930-A7DB-9C18DE490F0A");
        public static string LysaghtDrivePartNumberNone = "LS-DRV-NONE";

        public static readonly Guid LysaghtDriveIdDirectDrive = new Guid("2376E2F9-B19B-4FBA-BB3C-24919984181C");
        public static string LysaghtDrivePartNumberDirectDrive = "LS-DRV-DIRECT";

        public static readonly Guid LysaghtDriveIdPlanetaryGearedDrive = new Guid("240CE2D6-946E-4A0E-89ED-93D0BD09497B");
        public static string LysaghtDrivePartNumberPlanetaryGearedDrive = "LS-DRV-PLANETARY";

        public static readonly Guid LysaghtDriveIdCommercialRemoteDrive = new Guid("16375A27-B47B-4366-8E64-BB1F2D7D0609");
        public static string LysaghtDrivePartNumberCommercialRemoteDrive = "LS-DRV-REMOTE-C";

        public static readonly Guid LysaghtDriveIdResidentialRemoteDrive = new Guid("E1C6F669-23A1-4ACC-B131-2A9B33832841");
        public static string LysaghtDrivePartNumberResidentialRemoteDrive = "LS-DRV-REMOTE-R";

        #endregion // Constants


        public static SupplierPartsCatalog SetPricing(CMFEnvironment environment, Guid catalogId, string csvData, bool saveCatalog = true)
        {
            // STEP 1: Get reference to catalog (throws exception if not found)
                SupplierPartsCatalog catalog = environment.GetEntityAs<SupplierPartsCatalog>(catalogId, ObjectDetailLevel.ALL);

            // STEP 2: Instantiate operation
                var operation = new SupplierPricingImportOperation(catalog);
                operation.CSVContents = csvData;
                operation.Import(forceImport: false);
                operation.Apply(saveCatalog);

            // RETURN: Reference to updated Catalogue
            return catalog;
        }
    }
}
