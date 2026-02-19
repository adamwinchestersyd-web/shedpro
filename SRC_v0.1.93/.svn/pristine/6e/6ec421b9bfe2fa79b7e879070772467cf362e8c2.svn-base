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
    public class Roles : IStorageInitializer
    {
        internal const int PermissionFieldIndex = 3;


        public static readonly Guid SystemAdministratorsRoleId = new Guid("4FD01EC0-D102-4A8F-80A4-08C6EB184F88");
        public static readonly string SystemAdministratorsRoleName = "Role/SystemAdministrators";


        public static readonly Guid SystemUserManagersRoleId = new Guid("BC5F3EB1-A668-46B5-A2A6-9D9D0D2D2DE9");
        public static readonly string SystemUserManagersRoleName = "Role/SystemUserManagers";

        public static readonly Guid SystemInventoryManagersRoleId = new Guid("B8A00534-D4A8-4A7B-BE22-8E548AAC934A");
        public static readonly string SystemInventoryManagersRoleName = "Role/SystemInventoryManagers";


        #region Implementation of IStorageInitializer

        public OperationResult InitializeStorage(StorageSchemaIdentifier version, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment, StorageSchemaInitializeArgs args = StorageSchemaInitializeArgs.ALL)
        {
            // STEP 1: ABORT if nothing to do
                if (!args.HasFlag(StorageSchemaInitializeArgs.Instances))
                    return OperationResult.Success;

            // STEP 2: Initialise Object Instances
                new Role(environment)
                {
                    Id = SystemAdministratorsRoleId,
                    Name = SystemAdministratorsRoleName,
                    DomainId = environment.Root.Id,

                    InitialState = ObjectInitState.New,
                
                    Title = "System Administrators",
                    Description = "Users with full rights across the entire system. Grant this permission with caution, as it provides access to all engineering configuration!",
                }.Save();


                new Role(environment)
                {
                    Id = SystemUserManagersRoleId,
                    Name = SystemUserManagersRoleName,
                    DomainId = environment.Root.Id,

                    InitialState = ObjectInitState.New,

                    Title = "System User Managers",
                    Description = "Users with rights to add, modify and remove user accounts across all organisations",
                }.Save();


                new Role(environment)
                {
                    Id = SystemInventoryManagersRoleId,
                    Name = SystemInventoryManagersRoleName,
                    DomainId = environment.Root.Id,

                    InitialState = ObjectInitState.New,
                
                    Title = "System Inventory Administrators",
                    Description = "Users with rights to access pricing and supplier parts lists for all organisations in the system.",
                }.Save();


            // RETURN: SUCCESS + Data Changed
            return OperationResult.Success | OperationResult.DataChanged;
        }

        #endregion
    }
}
