using System;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Storage;

namespace ForeSite.CMF.Entities
{
    public class ContactCategories : IStorageInitializer
    {
        //public const string CmfClassName = "Contact.Category";
        //public static readonly Guid CmfClassId = new Guid("8B43D597-75BE-45B9-B8BC-A8657E064E51");


        public static readonly Guid OrganizationsCategoryId = new Guid("F9A86BB1-2880-4EC4-8DD5-978E930A04A5");
        public static readonly string OrganizationsCategoryName = "ContactCategory/OrganizationsCategory";

        public static readonly Guid CustomersCategoryId = new Guid("AFC5E64D-3767-4B88-8159-28F0C19C8E31");
        public static readonly string CustomersCategoryName = "ContactCategory/CustomersCategory";


        public static readonly Guid StaffCategoryId = new Guid("1F7C8D0A-E274-4328-BBD3-8127945FAABA");
        public static readonly string StaffCategoryName = "ContactCategory/StaffCategory";

        public static readonly Guid SuppliersCategoryId = new Guid("57E23DD8-CAA8-4F38-8381-C4EECE87D24A");
        public static readonly string SuppliersCategoryName = "ContactCategory/SuppliersCategory";


        #region Implementation of IStorageInitializer

        public OperationResult InitializeStorage(StorageSchemaIdentifier version, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment, StorageSchemaInitializeArgs args = StorageSchemaInitializeArgs.ALL)
        {
            // STEP 1: ABORT if nothing to do
                if (!args.HasFlag(StorageSchemaInitializeArgs.Instances))
                    return OperationResult.Success;

            // STEP 2: Initialise Object Instances
                var containerClass = environment.Classes[RSCMFContactSchemaV1.CMF_CLASSID_CONTACTCATEGORY];

                new Container(
                    environment,
                    new EntityInitArgs(ObjectInitState.New)
                    {
                        Class = containerClass,
                        EntityId = new EntityId(environment.System, CustomersCategoryId),
                        EntityName = new EntityName(environment.System, environment.Root.Id, CustomersCategoryName)
                    }
                )
                {
                    Title = "Customers",
                    Description = "Purchasers of our products - either individuals or companies",
                }.Save();


                new Container(
                    environment,
                    new EntityInitArgs(ObjectInitState.New)
                    {
                        Class = containerClass,
                        EntityId = new EntityId(environment.System, SuppliersCategoryId),
                        EntityName = new EntityName(environment.System, environment.Root.Id, SuppliersCategoryName)                        
                    }
                )
                {
                    Title = "Suppliers",
                    Description = "Suppliers of building materials, other goods and labour",
                }.Save();


                new Container(
                    environment,
                    new EntityInitArgs(ObjectInitState.New)
                    {
                        Class = containerClass,
                        EntityId = new EntityId(environment.System, StaffCategoryId),
                        EntityName = new EntityName(environment.System, environment.Root.Id, StaffCategoryName)    
                    }
                )
                {
                    Title = "Staff",
                    Description = "Employees and contractors working for our organisation",
                }.Save();


                new Container(
                    environment,
                    new EntityInitArgs(ObjectInitState.New)
                    {
                        Class = containerClass,
                        EntityId = new EntityId(environment.System, OrganizationsCategoryId),
                        EntityName = new EntityName(environment.System, environment.Root.Id, OrganizationsCategoryName)
                    }
                )
                {
                    Title = "Agencies",
                    Description = "Organisations (groups of agents) and individual agents",
                }.Save();


            // RETURN: SUCCESS + Data Changed
            return OperationResult.Success | OperationResult.DataChanged;
        }

        #endregion
    }
}
