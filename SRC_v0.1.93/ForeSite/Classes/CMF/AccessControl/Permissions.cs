using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Resolv.CMF;
using Resolv.CMF.AccessControl;
using Resolv.CMF.Schema;
using Resolv.CMF.Storage;

namespace ForeSite.CMF.AccessControl
{
    public class Permissions : IStorageInitializer
    {
        internal const int PermissionFieldIndex = 3;


        

        internal const int UiAccessEngineeringAdministrationBitIndex = 31;

        internal const int UiEditQuotesBitIndex = 21;
        internal const int UiDiscountQuotesBitIndex = 20;
        internal const int UiAppendToQuotesBitIndex = 19;
        internal const int UiAccessQuotesBitIndex = 18;

        internal const int UiEditMaterialListBitIndex = 16;
        internal const int UiAppendToMaterialListBitIndex = 15;

        internal const int UiOverrideDrawingGeometryTypeBitIndex = 10;

        internal const int UiAccessMaterialListBuyPricingBitIndex = 8;
        internal const int UiAccessMaterialListPricingBitIndex = 7;
        internal const int UiAccessMaterialListBitIndex = 6;
        internal const int UiOverrideNotForSubmissionWatermarkBitIndex = 5;


        internal const int UiAccessSupplierPartsAdministrationBitIndex = 2;
        internal const int UiAccessUserAdministrationBitIndex = 1;


        public static readonly PermissionIdValue UiEditQuotes = new PermissionIdValue(PermissionFieldIndex, UiEditQuotesBitIndex);
        public static readonly PermissionIdValue UiDiscountQuotes = new PermissionIdValue(PermissionFieldIndex, UiDiscountQuotesBitIndex);
        public static readonly PermissionIdValue UiAppendToQuotes = new PermissionIdValue(PermissionFieldIndex, UiAppendToQuotesBitIndex);
        public static readonly PermissionIdValue UiAccessQuotes = new PermissionIdValue(PermissionFieldIndex, UiAccessQuotesBitIndex);

        public static readonly PermissionIdValue UiAccessMaterialList = new PermissionIdValue(PermissionFieldIndex, UiAccessMaterialListBitIndex);
        public static readonly PermissionIdValue UiAccessMaterialListPricing = new PermissionIdValue(PermissionFieldIndex, UiAccessMaterialListPricingBitIndex);
        public static readonly PermissionIdValue UiAccessMaterialListBuyPricing = new PermissionIdValue(PermissionFieldIndex, UiAccessMaterialListBuyPricingBitIndex);

        public static readonly PermissionIdValue UiAppendToMaterialList = new PermissionIdValue(PermissionFieldIndex, UiAppendToMaterialListBitIndex);
        public static readonly PermissionIdValue UiEditMaterialList = new PermissionIdValue(PermissionFieldIndex, UiEditMaterialListBitIndex);


        public static readonly PermissionIdValue UiOverrideNotForSubmissionWatermark = new PermissionIdValue(PermissionFieldIndex, UiOverrideNotForSubmissionWatermarkBitIndex);

        public static readonly PermissionIdValue UiAccessEngineeringAdministration = new PermissionIdValue(PermissionFieldIndex, UiAccessEngineeringAdministrationBitIndex);

        public static readonly PermissionIdValue UiAccessSupplierPartsAdministration = new PermissionIdValue(PermissionFieldIndex, UiAccessSupplierPartsAdministrationBitIndex);

        public static readonly PermissionIdValue UiAccessUserAdministration = new PermissionIdValue(PermissionFieldIndex, UiAccessUserAdministrationBitIndex);

        public static readonly PermissionIdValue UiOverrideDrawingGeometryType = new PermissionIdValue(PermissionFieldIndex, UiOverrideDrawingGeometryTypeBitIndex);


        #region Implementation of IStorageInitializer

        public OperationResult InitializeStorage(StorageSchemaIdentifier version, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment, StorageSchemaInitializeArgs args = StorageSchemaInitializeArgs.ALL)
        {
            // STEP 1: ABORT if nothing to do
                if (!args.HasFlag(StorageSchemaInitializeArgs.Instances))
                    return OperationResult.Success;

            // STEP 2: Initialise Object Instances
                new Permission(
                    environment,
                    UiAccessEngineeringAdministration.ToPermissionInitArgs(environment.System, ObjectInitState.New)
                )
                {
                    Title = "Access Engineering Administration",
                    Description = "User is allowed to access engineering administration, such as parts schedules and wind code parameters",
                }.Save();

                new Permission(
                    environment,
                    UiAccessSupplierPartsAdministration.ToPermissionInitArgs(environment.System, ObjectInitState.New)
                )
                {
                    Title = "Access Supplier Parts Administration",
                    Description = "User is allowed to access supplier parts administration for pricing and regional variations in building options.",
                }.Save();

                new Permission(
                    environment,
                    UiAccessUserAdministration.ToPermissionInitArgs(environment.System, ObjectInitState.New)
                )
                {
                    Title = "Access User Administration",
                    Description = "User is allowed to access user administration in order to manage users in their organisation",
                }.Save();

                new Permission(
                    environment,
                    UiOverrideNotForSubmissionWatermark.ToPermissionInitArgs(environment.System, ObjectInitState.New)
                )
                {
                    Title = "Override Not For Council Submission Watermark",
                    Description = "User is allowed to print building plans without the \"Not for Council Submission\" watermark. Without this permission, only plans that have moved to a project state can be printed without the watermark.",
                }.Save();

                new Permission(
                    environment,
                    UiOverrideDrawingGeometryType.ToPermissionInitArgs(environment.System, ObjectInitState.New)
                )
                {
                    Title = "Override Drawing Geometry Type",
                    Description = "Shows or hides options to change the type of geometry (as supplied vs as contructed) shown in framing and/or sheeting diagrams. Under normal circumstances there is no need to change these defaults and this permission can be reserved for engineering users and debugging only",
                }.Save();


                new Permission(
                    environment,
                    UiAccessMaterialList.ToPermissionInitArgs(environment.System, ObjectInitState.New)
                )
                {
                    Title = "Access Building Material List",
                    Description = "User is allowed to view the building material list. Without this permission, the parts list tab will be hidden in the building editor.",
                }.Save();
                new Permission(
                    environment,
                    UiAccessMaterialListPricing.ToPermissionInitArgs(environment.System, ObjectInitState.New)
                )
                {
                    Title = "Access Building Material List Pricing",
                    Description = "User is allowed to view the building material list pricing detail. Without this permission, users will be able to see parts, but not per-part pricing.",
                }.Save();

                new Permission(
                    environment,
                    UiAccessMaterialListBuyPricing.ToPermissionInitArgs(environment.System, ObjectInitState.New)
                )
                {
                    Title = "Access Building Material List Cost Prices",
                    Description = "User is allowed to see purchase price of parts in the material list. This permission requires the user to also have 'Access Building Material List Pricing'",
                }.Save();

                new Permission(
                    environment,
                    UiAppendToMaterialList.ToPermissionInitArgs(environment.System, ObjectInitState.New)
                )
                {
                    Title = "Append to Building Material List",
                    Description = "User is allowed to add additional parts to the material list. Users only require this permission in order to add parts - the Access Material List permission is not necessary.",
                }.Save();
                new Permission(
                    environment,
                    UiEditMaterialList.ToPermissionInitArgs(environment.System, ObjectInitState.New)
                )
                {
                    Title = "Edit Building Material List",
                    Description = "User is allowed to modify system-generated parts in the material list. Users must also have the Access Material List permission in order to use this permission.",
                }.Save();


                new Permission(
                    environment,
                    UiAccessQuotes.ToPermissionInitArgs(environment.System, ObjectInitState.New)
                )
                {
                    Title = "Access Quotations",
                    Description = "User is allowed to view the Quotation tab in the building designer and to open previous quotes.",
                }.Save();

                new Permission(
                    environment,
                    UiAppendToQuotes.ToPermissionInitArgs(environment.System, ObjectInitState.New)
                )
                {
                    Title = "Append to Quotations",
                    Description = "User is allowed to add additional charges to quotes.",
                }.Save();

                new Permission(
                    environment,
                    UiDiscountQuotes.ToPermissionInitArgs(environment.System, ObjectInitState.New)
                )
                {
                    Title = "Discount Quotations",
                    Description = "User is allowed to apply discounts to quotations, within a pre-configured range.",
                }.Save();

                new Permission(
                    environment,
                    UiEditQuotes.ToPermissionInitArgs(environment.System, ObjectInitState.New)
                )
                {
                    Title = "Edit Quotations",
                    Description = "User is allowed to fully edit items in quotations (including removal of items).",
                }.Save();


            // RETURN: SUCCESS + Data Changed
            return OperationResult.Success | OperationResult.DataChanged;
        }

        #endregion
    }
}
