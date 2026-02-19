using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Storage;

namespace Resolv.CMF.AccessControl
{
    public abstract class Subject : TitledEntity, IAclSubject
    {

        #region Constant Declarations

        #endregion // Constant Declarations

        #region Constructors

        /// <summary>
        /// Constructor available to subclasses for instantiation using default entity class
        /// </summary>
        /// <param name="environment">Reference to the environment that will contain the entity instance</param>
        /// <param name="defaultDomainId">Default domain ID for entity and class reference</param>
        /// <param name="defaultClassName">Default class name to use. If a class is specified in the EntityInitArgs it will be used instead</param>
        /// <param name="args"></param>
        protected Subject(CMFEnvironment environment, Guid defaultDomainId, string defaultClassName, EntityInitArgs args = null) 
            : base(environment, defaultDomainId, defaultClassName, args)
        {
        }

        #endregion // Constructors



        #region Entity Type Declaration

        public new class EntityType : Entity.EntityTypeBase
        {
            #region CMF Constants

            public const string CMF_ClassName = "Subject";
            public static readonly Guid CMF_ClassId = new Guid("2FE0B02E-BA2B-41F2-983B-D5DEC2847D50");

            #region Property Ids
            #endregion // Property Ids

            #endregion // CMF Constants


            #region EntityType Implementation

            public EntityType(CMFSystem system)
                : base(system)
            {
            }

            protected override string DoGetDefaultClassName()
            {
                return CMF_ClassName;
            }

            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                throw new InvalidOperationException("Cannot create new Subject entity. Subject is an abstract entity type.");
            }


            protected override void DoRegisterVirtualPropertiesSettings(Class entityClass)
            {
                var environment = entityClass.Environment;

                // Override Domain Property settings
                entityClass.RegisterPropertySettings(
                    entityClass.GetProperty(PROPNAME_Domain),
                    new SimplePropertySettings(environment, new EntityInitArgs(ObjectInitState.Virtual))
                    {
                        Domain = entityClass.Domain,
                        Title = "Domain",
                        Description = "Namespace that this user, group or role is located within.",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                        ValueSettings = new EntityValueSettings(environment)
                        {
                            InitialState = ObjectInitState.Virtual,
                            AllowedClassName = Domain.EntityType.CMF_CLASSNAME,
                            IsOptional = false
                        }
                    }
                );
            }



            #region Entity Storage Initialisation

            protected override OperationResult DoInitializeStorageProperties(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // RETURN: SUCCESS
                return OperationResult.Success;
            }

            protected override OperationResult DoInitializeStorageSchemata(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // RETURN: SUCCESS
                return OperationResult.Success;
            }

            protected override OperationResult DoInitializeStorageClasses(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                // STEP 2: Create new objects
                // Nothing to do (this class is created manually)
                return OperationResult.Success;
            }

            protected override OperationResult DoInitializeStoragePropertySettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // RETURN: SUCCESS
                return OperationResult.Success;
            }

            protected override OperationResult DoInitializeStorageValueSettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // RETURN: SUCCESS
                return OperationResult.Success;
            }

            #endregion // Entity Storage Initialisation

            #endregion EntityType Implementation

        }

        #endregion

        /// <summary>
        /// Returns TRUE if the subject has been granted the specified permission on the target.
        /// </summary>
        /// <param name="target">Target for which this subject must have the specified permission</param>
        /// <param name="permissionId">permission that is being tested</param>
        /// <returns></returns>
        public bool HasPermission(ISecurableObject target, PermissionId permissionId)
        {
            var effectivePermissions = this.GetEffectivePermissions(target);
            return effectivePermissions.Contains(permissionId);
        }

        /// <summary>
        /// Returns TRUE if the subject has been granted the specified permission on the target.
        /// </summary>
        /// <param name="target">Target for which this subject must have the specified permission</param>
        /// <param name="permissionId">permission that is being tested</param>
        /// <returns></returns>
        public bool HasPermission(ISecurableObject target, PermissionIdValue permissionId)
        {
            return this.HasPermission(target, new PermissionId(this.System, permissionId));
        }



        public bool HasPermissions(ISecurableObject target, IEnumerable<PermissionIdValue> permissionIds)
        {
            return this.HasPermissions(target, new PermissionSet(this.Environment, permissionIds));
        }

        /// <summary>
        /// Returns TRUE if this subject has all of the specified permissions on the target.
        /// </summary>
        /// <param name="target">Target for which this subject must have the specified permissions</param>
        /// <param name="permissionIds">One or more permission IDs, specifying the permissions that the subject must have</param>
        /// <returns></returns>
        public bool HasPermissions(ISecurableObject target, IEnumerable<PermissionId> permissionIds)
        {
            // STEP 1: Validate arguments
                if (permissionIds == null)
                    throw new ArgumentNullException("permissionIds");

            // STEP 2: Get effective permissions for specified target
                var effectivePermissions = this.GetEffectivePermissions(target);

            // STEP 3: Ensure that the effective permissions contain *all* of the 
            //         specified permissions
                int testedPermissionsCount = 0;
                foreach (var permissionId in permissionIds)
                {
                    testedPermissionsCount++;
                    if (!effectivePermissions.Contains(permissionId))
                        return false;
                }

            // STEP 4: Validate arguments: Ensure that enumerable set of permission 
            //         IDs contained at least one item
                if (testedPermissionsCount == 0)
                    throw new ArgumentException("Subject.HasPermissions cannot be called with an empty set of permission Ids", "permissionIds");

            // RETURN: TRUE: The subject does have all specified permissions
            return true;
        }

        public bool HasPermissions(ISecurableObject target, PermissionSet permissions)
        {
            // STEP 1: Validate arguments
                if (permissions == null)
                    throw new ArgumentNullException("permissions");

                if (permissions.Count == 0)
                    throw new ArgumentException("Subject.HasPermissions cannot be called with an empty set of permission Ids", "permissions");

            // STEP 2: Get effective permissions for specified target
                var effectivePermissions = this.GetEffectivePermissions(target);

            // STEP 3: 
                return effectivePermissions.IsSupersetOf(permissions);
        }


        public PermissionSet GetEffectivePermissions(ISecurableObject target)
        {
            return this.Environment.EffectivePermissions.GetEffectivePermissions(target, this, forceRefresh: false);
        }




        #region IAclSubject Implementation

        // CMFIdentifier Identifier { get; } // <-- This is included in base Entity implementation

        public abstract IList<IAclSubject> AclSubjectParents 
        { 
            get;
        }

        #endregion


        public static IList<IAclSubject> GetAclSubjectParents(IAclSubject subject, int parentLevels = -1, bool includeStartingSubject = false)
        {
            var result = new Dictionary<Guid, IAclSubject>();

            if (subject != null)
            {
                if (includeStartingSubject)
                    result.Add(subject.Id, subject);

                FillAclSubjectParents(result, subject, parentLevels, 1);
            }

            return result.Values.ToArray();
        }

        private static void FillAclSubjectParents(Dictionary<Guid, IAclSubject> result, IAclSubject subject, int parentLevels, int currentLevel)
        {
            if (parentLevels > -1 && currentLevel > parentLevels)
                return;

            if (subject == null)
                return;

            foreach (var parent in subject.AclSubjectParents)
            {
                var id = parent.Id;
                if (result.ContainsKey(id))
                    continue;

                result.Add(id, parent);
                FillAclSubjectParents(result, parent, parentLevels, currentLevel + 1);
            }
        }

    }
}
