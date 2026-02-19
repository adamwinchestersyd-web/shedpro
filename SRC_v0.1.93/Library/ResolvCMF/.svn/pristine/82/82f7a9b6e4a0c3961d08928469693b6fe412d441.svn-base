using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Text;

using Resolv.CMF.Entities;
using Resolv.CMF.Entities.Contact;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.RSCMFV1;
using Resolv.CMF.Storage;

namespace Resolv.CMF.AccessControl 
{
    /// <summary>
    /// A role provides an ACL Subject that permissions can be added to
    /// </summary>
    public class Role : Subject
    {
        #region CMF Entity Ids

        public static readonly Guid EveryoneRoleId = new Guid("C761F3C6-CDF9-45F1-8EE0-B4BDEE9A600C");
        public static readonly string EveryoneRoleName = "Role/Everyone";


        public static readonly Guid RegisteredUsersRoleId = new Guid("704A3960-08EE-4A71-95CA-94448B79EBE4");
        public static readonly string RegisteredUsersRoleName = "Role/RegisteredUsers";

        public static readonly Guid AnonymousUsersRoleId = new Guid("3A9C4BEF-21CE-4B2D-8743-B3818624FFE3");
        public static readonly string AnonymousUsersRoleName = "Role/AnonymousUsers";

        public static readonly Guid CreatorOwnerRoleId = new Guid("0598D02C-A6E7-477F-915F-46CE07FB1A0F");
        public static readonly string CreatorOwnerRoleName = "Role/CreatorOwner";



        #endregion // CMF ENtity Ids


        #region CMF Property Names

        #endregion

        #region Field Declarations


        #endregion // Field Declarations


        /// <summary>
        /// Instantiate a new Role, using the default Entity class (if no other class 
        /// is specified within the args argument)
        /// </summary>
        /// <param name="environment">
        /// Reference to the environment that will contain the entity instance
        /// </param>
        /// <param name="args">
        /// Optional entity initialisation args. This can be used to initialise an 
        /// existing object from storage, or specify whether a new object should be virtual. The 
        /// CMF class associated with the entity can also be overriden using the .Class property.
        /// </param>
        public Role(CMFEnvironment environment, EntityInitArgs args = null) 
            : base(environment, environment.Root.Id, EntityType.CMF_ClassName, args)
        {
        }

        #region Public Instance Properties
        #endregion //Public Instance Properties



        #region Public Instance Methods
        #endregion //Public Instance Methods


        #region CMF Methods
        #endregion


        #region Event Handlers
        #endregion


        #region IAclSubject Implementation

        // CMFIdentifier Identifier { get; } // <-- This is included in base Entity implementation

        public override IList<IAclSubject> AclSubjectParents
        {
            get
            {
                return new IAclSubject[0];
            }
        }


        #endregion



        #region Entity Type Declaration

        public new class EntityType : EntityTypeBase
        {
            #region CMF Constants

            public const string CMF_ClassName = "Role";
            public static readonly Guid CMF_ClassId = new Guid("C6AC39BB-F465-40C1-821D-B856F52294DD");

            #endregion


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
                return new Role(environment, args);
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
                // STEP 2: Get reference to base class
                // STEP 3: Create new objects
                    new Class(environment)
                    {
                        Id = CMF_ClassId,
                        Domain = environment.Root,
                        Name = CMF_ClassName,
                        InitialState = ObjectInitState.New,

                        BaseId = Subject.EntityType.CMF_ClassId,

                        Title = "Role",
                        Description = "A role provides an entity that permissions can be assigned to. Users may then be made members of one or more roles and inherit their permissions.",
                        EntityTypeClass = typeof(Role.EntityType),

                    }.Save(new CMFObjectSaveArgs { Depth = ObjectTreeDepth.AllReferenced });

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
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


            protected override OperationResult DoInitializeEntities(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Call on base implementation
                    var result = base.DoInitializeEntities(schemaVersion, schemaStatus, environment);
                    if (!result.IsSuccess())
                        return result;

                // STEP 2: Create system entities
                    // 2a) Everyone
                        Role role;
                        role = new Role(environment)
                                   {
                                       Id = Role.EveryoneRoleId,
                                       Name = Role.EveryoneRoleName,
                                       InitialState = ObjectInitState.New,

                                       Title = "Everyone",
                                       Description = "All registered users and anonymous users",
                                   };
                        result.CombineLinked(role.Save());

                        // Abort on failure
                        if (!result.IsSuccess())
                            return result;

                    // 2b) Registered Users
                        role = new Role(environment)
                        {
                            Id = Role.RegisteredUsersRoleId,
                            Name = Role.RegisteredUsersRoleName,
                            InitialState = ObjectInitState.New,

                            Title = "Registered Users",
                            Description = "Users that have signed in with a username and password.",
                        };
                        result.CombineLinked(role.Save());

                        // Abort on failure
                        if (!result.IsSuccess())
                            return result;

                    // 2c) Anonymous Users
                        role = new Role(environment)
                        {
                            Id = Role.AnonymousUsersRoleId,
                            Name = Role.AnonymousUsersRoleName,
                            InitialState = ObjectInitState.New,

                            Title = "Anonymous Users",
                            Description = "Users that have not signed in with a username and password.",
                        };
                        result.CombineLinked(role.Save());

                    // 2d) Creator / Owner
                        role = new Role(environment)
                        {
                            Id = Role.CreatorOwnerRoleId,
                            Name = Role.CreatorOwnerRoleName,
                            InitialState = ObjectInitState.New,

                            Title = "Creator/Owner",
                            Description = "The creator (owner) of an object",
                        };
                        result.CombineLinked(role.Save());

                // RETURN: Combined result of all actions
                return result;
            }

            #endregion // Entity Storage Initialisation

            #endregion EntityType Implementation

        }

        #endregion

    }
}
