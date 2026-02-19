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
using Resolv.Extensions.System;

namespace Resolv.CMF.AccessControl 
{

    public class User : Subject
    {
        #region CMF Property Names

        private const string C_PROPNAME_UserIdentifier = "User.UserIdentifier";
        private const string C_PROPNAME_PasswordHash = "User.PasswordHash";
        private const string C_PROPNAME_Password = "User.Password";
        private const string C_PROPNAME_Details = "User.Details";

        public static readonly Guid SystemUserId = new Guid("5C53CAAD-C664-4B15-9A44-585FD25E80D3");
        public static readonly Guid AnonymousUserId = new Guid("88F91FB6-BB24-45DE-8EA9-61CD9EABF903");

        #endregion

        #region Field Declarations

        private EntityPropertyValueStatus _passwordHashStatus;
        private string _passwordHash;

        private EntityPropertyValueStatus _detailsStatus;
        private Entity _details;


        #endregion // Field Declarations


        /// <summary>
        /// Instantiate a new User, using the default Entity class (if no other class 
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
        public User(CMFEnvironment environment, EntityInitArgs args = null) 
            : base(environment, environment.Root.Id, EntityType.CMF_ClassName, args)
        {
        }



        #region Public Instance Properties

        /// <summary>
        /// Gets or sets the user's unique identifier (username or email address, depending 
        /// on the preference of the application developer)
        /// </summary>
        public string UserIdentifier
        {
            set { SetSimplePropertyValue(EntityType.PROPNAME_UserIdentifier, value); }
            get
            {
                GetLazyLoadedValueEnsureLoaded(EntityType.PROPNAME_UserIdentifier, GetUserIdentifierStatus());
                return GetUserIdentifier();
            }
        }

        private const string C_USERIDENTIFIER_PREFIX = "User/";

        private EntityPropertyValueStatus GetUserIdentifierStatus()
        {
            return this.Detail.HasFlag(ObjectDetailLevel.FlagSummary)
                ? EntityPropertyValueStatus.Loaded
                : EntityPropertyValueStatus.Unloaded;
        }

        private string GetUserIdentifier()
        {
            return NameToUserIdentifier(this.Name);
        }


        public static string UserIdentifierToName(string userIdentifier)
        {
            return String.IsNullOrEmpty(userIdentifier)
                            ? ""
                            : String.Concat(C_USERIDENTIFIER_PREFIX, userIdentifier);
        }

        public static string NameToUserIdentifier(string name)
        {
            if (String.IsNullOrEmpty(name) || name.Length < C_USERIDENTIFIER_PREFIX.Length)
                return "";

            return (name.Substring(C_USERIDENTIFIER_PREFIX.Length));
        }


       


        public override string Name
        {
            get
            {
                return base.Name;
            }
            set
            {
                if (
                        !String.IsNullOrEmpty(value) 
                        && value.Substring(0, C_USERIDENTIFIER_PREFIX.Length) != C_USERIDENTIFIER_PREFIX
                    )
                {
                    value = String.Concat(C_USERIDENTIFIER_PREFIX, value);
                }
                    
                base.Name = value;
            }
        }


        public virtual bool IsAnonymous
        {
            get { return (this.Id == User.AnonymousUserId); }
        }

        /// <summary>
        /// Assigns a new password. This property cannot be read
        /// </summary>
        public string Password
        {
            set { this.PasswordHash = AccessControl.Password.GetHash(value); }
        }
    
        /// <summary>
        /// Gets or sets a hashed version of the user's password. Assigning a value 
        /// to the Password property will populate this property. It is not possible 
        /// to read back the user's password as only (one way encyrypted) hashes 
        /// are stored.
        /// </summary>
        public string PasswordHash { 
            private set { SetSimplePropertyValue(EntityType.PROPNAME_PasswordHash, value); }
            get { return GetValue(EntityType.PROPNAME_PasswordHash, this._passwordHashStatus, ref _passwordHash); }
        }

        /// <summary>
        /// Gets / Sets the user's contact details (name, address, phone number etc)
        /// </summary>
        public Entity Details
        {
            set { SetSimplePropertyValue(EntityType.PROPNAME_Details, value); }
            get { return GetValue(EntityType.PROPNAME_Details, this._detailsStatus, ref _details); }            
        }


        /// <summary>
        /// Gets or sets the Groups/Roles that this user is a member of
        /// </summary>
        public OrderedCollectionPropertyValue SubjectParents
        {
            set { SetPropertyValue(Schema.SubjectParentsSchema.PROPNAME_Parents, value); }
            get { return GetPropertyValue<OrderedCollectionPropertyValue>(Schema.SubjectParentsSchema.PROPNAME_Parents, loadUnloaded: true, resolveInheritedValues: true); }
        }

        /// <summary>
        /// Gets or sets the Groups/Roles that this user is a member of 
        /// (using a sytax convenient for working in code)
        /// </summary>
        public IList<IAclSubject> SubjectParentsList
        {
            get
            {
                // STEP 1: Initialise result array
                    // Every user is a member of two system roles: "Everyone" and 
                    // ("Registered Users" or "Anonymous Users"). Initialise the 
                    // result array to include space for these
                    var result = new List<IAclSubject>(this.SubjectParents.Count + 2);

                // STEP 2: Prepend appropriate system roles
                    result.Add(this.Environment.GetEntityAs<Role>(Role.EveryoneRoleId));
                    result.Add(
                        this.IsAnonymous
                            ? this.Environment.GetEntityAs<Role>(Role.AnonymousUsersRoleId)
                            : this.Environment.GetEntityAs<Role>(Role.RegisteredUsersRoleId)
                    );

                // STEP 3: Append groups/roles
                    // TODO: This needs to be recursive
                    foreach(var subject in this.SubjectParents.GetValuesAs<Subject>())
                    {
                        result.Add(subject);
                    }

                return result;
            }
            set
            {
                this.SubjectParents.Clear(PropertySetArgs.SystemSpecifiedValue);

                if (value == null)
                    return;

                foreach (Subject item in value)
                {
                    this.SubjectParents.AppendValue(item, PropertySetArgs.SystemSpecifiedValue);
                }
            }
        }


        #region IAclSubject Implementation

        // CMFIdentifier Identifier { get; } // <-- This is included in base Entity implementation

        public override IList<IAclSubject> AclSubjectParents
        {
            get { return this.SubjectParentsList; }
        }


        #endregion



        ///// <summary>
        ///// Gets the User's display Title (typically their first / last name), otherwise their username
        ///// </summary>
        //public virtual string Title
        //{
        //    get
        //    {
        //        var contact = this.Details as Contact;

        //        return (contact != null)
        //            ? contact.Title
        //            : this.UserIdentifier; 
        //    }
        //    set { throw new ReadOnlyException(); }
        //}

        //public bool TitleIsEditable { get { return false; } }

        ///// <summary>
        ///// Gets the user's description
        ///// </summary>
        //public virtual string Description
        //{
        //    get 
        //    {
        //        var contact = this.Details as Contact;
        //        return (contact != null)
        //            ? contact.Description
        //            : "";
        //    }
        //    set { throw new ReadOnlyException(); }
        //}

        //public bool DescriptionIsEditable { get { return false; } }

        #endregion //Public Instance Properties



        #region Public Instance Methods

        /// <summary>
        /// Returns TRUE if the specified string matched the stored (hashed) password
        /// </summary>
        /// <param name="password">Clear text password to test against stored (hashed) password</param>
        /// <returns></returns>
        public bool CheckPassword(string password)
        {
            return AccessControl.Password.ValidatePassword(password, this.PasswordHash);
        }


        #endregion //Public Instance Methods


        #region CMF Methods

        #region Custom Properties

        protected override PropertySetResult DoSetCustomPropertyValue(Property property, PropertyValue propertyValue, PropertyValue previousPropertyValue, PropertySetArgs args, PropertyAssignmentType assignmentType)
        {
            switch (property.Name)
            {
                case C_PROPNAME_Password:
                    string password = null;
                    var result = SetSimpleValue(ref password, property, propertyValue, previousPropertyValue, null);
                    this.Password = password;
                    return result;

                case C_PROPNAME_UserIdentifier:
                    string name = UserIdentifierToName(((SimplePropertyValue)propertyValue).Value.ToString());
                    PropertySetResult nameSetResult = this.SetSimplePropertyValue(Entities.EntityType.PROPNAME_Name, name, PropertySetArgs.SystemSpecifiedValue);
                    return new PropertySetResult(nameSetResult.Status, previousPropertyValue);

                case C_PROPNAME_PasswordHash:
                    return SetSimpleValue(ref this._passwordHash, property, propertyValue, previousPropertyValue, null);

                case C_PROPNAME_Details:
                    return SetSimpleValue(ref this._details, property, propertyValue, previousPropertyValue, null);

                default:
                    return base.DoSetCustomPropertyValue(property, propertyValue, previousPropertyValue, args, assignmentType);
            }
        }

        protected override PropertyValue DoGetCustomPropertyValue(Property property)
        {
            switch (property.Name)
            {
                case C_PROPNAME_Password:
                    return new SimplePropertyValue(this, property, "");

                case C_PROPNAME_UserIdentifier:
                    return new SimplePropertyValue(this, property, this.GetUserIdentifier());

                case C_PROPNAME_PasswordHash:
                    return new SimplePropertyValue(this, property, this._passwordHash);

                case C_PROPNAME_Details:
                    return new SimplePropertyValue(this, property, this._details);

                default:
                    return base.DoGetCustomPropertyValue(property);
            }

            
        }


        protected override EntityPropertyValueStatus DoGetCustomPropertyValueStatus(Property property)
        {
            switch (property.Name)
            {
                case C_PROPNAME_Password:
                    return EntityPropertyValueStatus.Loaded;

                case C_PROPNAME_PasswordHash:
                    return this._passwordHashStatus;

                case C_PROPNAME_UserIdentifier:
                    // UserIdentifier is an alias for the Name property
                    return GetUserIdentifierStatus();

                case C_PROPNAME_Details:
                    return this._detailsStatus;

                default:
                    return base.DoGetCustomPropertyValueStatus(property);
            }

        }

        protected override bool DoSetCustomPropertyValueStatus(Property property, EntityPropertyValueStatus status)
        {
            switch (property.Name)
            {
                case C_PROPNAME_Password:
                    // Do nothing
                    return true;

                case C_PROPNAME_PasswordHash:
                    this._passwordHashStatus = status;
                    return true;

                case C_PROPNAME_UserIdentifier:
                    // UserIdentifier is an alias for the Name property
                    return true;

                case C_PROPNAME_Details:
                    this._detailsStatus = status;
                    return true;

                default:
                    return base.DoSetCustomPropertyValueStatus(property, status);
            }
        }


        #endregion

        protected override OperationResult DoValidatePropertyValue(PropertyValue value, ref PropertyValuePolicy policy, ref MessageCollection validationMessages)
        {
            // STEP 1: Call on base validation
                OperationResult result = base.DoValidatePropertyValue(value, ref policy, ref validationMessages);
                if (!result.IsSuccess())
                {
                    return result;
                }

            // STEP 2: Special validation for specific properties
                switch (value.Property.Name)
                {
                    case C_PROPNAME_UserIdentifier:
                        // Convert UserIdentifier to name
                        SimplePropertyValue valueNative = Converters.CastTo<SimplePropertyValue>(value);
                        string entityName = UserIdentifierToName(valueNative.GetValueAs<string>(null));

                        if (!this.IsNameValid(entityName, ref validationMessages))
                        {
                            result = OperationResult.Failure | OperationResult.ValidationError;
                        }
                        break;
                }

            // RETURN: Result of all tests
            return result;
        }


        #endregion


        #region Event Handlers



        protected override void OnEntityPropertyAssigned(EntityPropertyChangedArgs e)
        {
            // STEP 1: Delegate to base functionality
                base.OnEntityPropertyAssigned(e);

            // STEP 2: Ensure we are listening to change events from our user details object
                var propertyName = (e != null && e.Property != null) ? e.Property.Name : "";
                if (propertyName == C_PROPNAME_Details)
                {
                    AssignEntityReferenceEvents(e as SimplePropertyChangedArgs, OnDetailsEntityPropertyChanged);
                }
        }


        protected override void OnEntityPropertyChanged(EntityPropertyChangedArgs e)
        {
            // STEP 1: Delegate to base functionality
                base.OnEntityPropertyChanged(e);

            // STEP 2: Update Title / Description on certain property changes
                var propertyName = (e != null && e.Property != null) 
                    ? e.Property.Name 
                    : "";

                // 2a) Ensure we are listening to change events from our user details object

                // 2b) Update title and/or description if user details change
                    if (
                        (propertyName == C_PROPNAME_Details) ||
                        (propertyName == C_PROPNAME_UserIdentifier)
                        )
                    {
                        // Refresh Title
                        RefreshTitle();
                        RefreshDescription(refreshOnChange: false);
                    }

                // 2c) Set user's contact to be owned by the user
                    if (propertyName == C_PROPNAME_Details)
                    {
                        if (this.Details != null)
                        {
                            this.Details.Owner = this;
                        }
                    }

                // 2d) Update user contact's domain if user domain changes
                    if (
                        (propertyName == C_PROPNAME_Details) ||
                        (propertyName == Entities.EntityType.PROPNAME_Domain)
                        )
                    {
                        if (this.Details != null)
                        {
                            this.Details.Domain = this.Domain;
                        }
                    }
        }


        /// <summary>
        /// Fired when a property in the associated Details contact changes
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnDetailsEntityPropertyChanged(Entity sender, EntityPropertyChangedArgs e)
        {
            if (e.Property.Name == TitledEntity.EntityType.PROPNAME_Title)
            {
                RefreshTitle();
            }

            else if (e.Property.Name == TitledEntity.EntityType.PROPNAME_Description)
            {
                var eNative = e as SimplePropertyChangedArgs;
                if (eNative != null)
                {
                    RefreshDescription(eNative.PreviousValueContents != null ? eNative.PreviousValueContents.ToString() : null);
                }

            }
        }

        private void RefreshTitle()
        {
            var contact = this.Details as Contact;
            this.Title = (contact != null) ? contact.Title : this.UserIdentifier;            
        }

        private void RefreshDescription(string previousDetailsDescription = "", bool refreshOnChange = true)
        {
            var description = this.Description;
            var detailsTitledObject = this.Details as ITitledObject;
            var detailsDescription = (detailsTitledObject != null) ? detailsTitledObject.Description : "";

            if (String.IsNullOrEmpty(description) || (refreshOnChange && (description == previousDetailsDescription)))
            {
                this.Description = detailsDescription;
            }
        }

        protected override void OnWriting(CMFObjectWritingArgs args)
        {
            // STEP 1: Delegate to base functionality
                base.OnWriting(args);

            // STEP 2: Update owner to self (except for special system users)
                // 2a) Delegate to overridable method for updating UID
                    bool cancelOwnerUIDUpdate = false;
                    Subject newOwner = this.Owner;
                    OnUpdatingOwner(ref newOwner, ref cancelOwnerUIDUpdate);

                // 2b) Apply new Owner Uid if provided
                    if (!cancelOwnerUIDUpdate)
                    {
                        this.Owner = newOwner;
                    }
        }

        protected virtual void OnUpdatingOwner(ref Subject newOwner, ref bool cancel)
        {
            if (this.Id == AnonymousUserId || this.Id == SystemUserId)
                cancel = true;

            // Set owner id to self (every user owns their account)
            newOwner = this;

            // Do not cancel OwnerUID update
            cancel = false;
        }


        #endregion




        #region Entity Type Declaration

        public new class EntityType : EntityTypeBase
        {
            #region CMF Constants

            public const string CMF_ClassName = "User";

            public static readonly Guid CMF_ClassId = new Guid("EEBE6F3E-4DC0-498D-9909-621FA030752A");
            public static readonly Guid CMF_SchemaId = new Guid("5D62BC13-7A9C-455D-A0C8-F0516AC199B0");

            public static readonly string PROPNAME_UserIdentifier = User.C_PROPNAME_UserIdentifier;
            public static readonly string PROPNAME_PasswordHash = User.C_PROPNAME_PasswordHash;
            public static readonly string PROPNAME_Password = User.C_PROPNAME_Password;
            public static readonly string PROPNAME_Details = User.C_PROPNAME_Details;

            public static readonly Guid PROPID_UserIdentifier = new Guid("75134DFC-27CF-4DF8-81B4-EE0A7D0C08F9");
            public static readonly Guid PROPID_PasswordHash = new Guid("4D45D00C-D186-4992-A715-BFB2BA3693C9");
            public static readonly Guid PROPID_Password = new Guid("2C7D601C-BF52-4E5D-9F10-17913D18B992");
            public static readonly Guid PROPID_Details = new Guid("9C8AA7E9-6B4B-4D69-B12F-8C84A767CA4B");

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
                return new User(environment, args);
            }

            protected override void DoRegisterVirtualProperties(Class entityClass)
            {
                var environment = entityClass.Environment;

                entityClass.RegisterVirtualProperty(
                    new Property(environment)
                    {
                        Id = PROPID_Password,
                        Domain = environment.Root,
                        Name = PROPNAME_Password,
                        InitialState = ObjectInitState.Virtual,

                        Type = SimplePropertyType.Instance,
                        ValueType = ValueTypes.String,
                        StorageType = PropertyStorageType.CustomStorage
                    }
                );

                entityClass.RegisterVirtualProperty(
                    new Property(environment)
                    {
                        Id = PROPID_UserIdentifier,
                        Domain = environment.Root,
                        Name = PROPNAME_UserIdentifier,
                        InitialState = ObjectInitState.Virtual,

                        Type = SimplePropertyType.Instance,
                        ValueType = ValueTypes.String,
                        StorageType = PropertyStorageType.CustomStorage
                    }
                );


            }

            protected override void DoRegisterVirtualPropertiesSettings(Class entityClass)
            {
                var environment = entityClass.Environment;

                entityClass.GetProperty(PROPNAME_Password).Settings =
                    new SimplePropertySettings(environment)
                    {
                        InitialState = ObjectInitState.Virtual,
                        Domain = entityClass.Domain,
                        Title = "Password",
                        Description = "You may enter a new password for the user.",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsOptional = true,
                        IsReadOnly = false,
                        IsGroupSettable = false,
                        DisplaySuggestion = PropertyDisplaySuggestion.Textbox
                    };

                entityClass.GetProperty(PROPNAME_UserIdentifier).Settings = 
                    new SimplePropertySettings(environment)
                    {
                        InitialState = ObjectInitState.Virtual,
                        Title = "User Identifier",
                        Description = "Username or Login Email Address",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsReadOnly = false,
                        IsGroupSettable = false,
                        DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                        //DefaultValue = null,
                        IsOptional = false,
                    };


            }

            #region Entity Storage Initialisation

            protected override OperationResult DoInitializeStorageProperties(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies

                // STEP 2: Create new objects
                    //new Property(environment)
                    //{
                    //    Id = PROPID_UserIdentifier,
                    //    Domain = environment.Root,
                    //    Name = PROPNAME_UserIdentifier,
                    //    InitialState = ObjectInitState.New,

                    //    Type = SimplePropertyType.Instance,
                    //    ValueType = ValueTypes.String,
                    //    StorageType = PropertyStorageType.CustomStorage

                    //}.Save();

                    new Property(environment)
                    {
                        Id = PROPID_PasswordHash,
                        Domain = environment.Root,
                        Name = PROPNAME_PasswordHash,
                        InitialState = ObjectInitState.New,

                        Type = SimplePropertyType.Instance,
                        ValueType = ValueTypes.String,
                        StorageType = PropertyStorageType.CustomStorage

                    }.Save();

                    new Property(environment)
                    {
                        Id = PROPID_Details,
                        Domain = environment.Root,
                        Name = PROPNAME_Details,
                        InitialState = ObjectInitState.New,

                        Type = SimplePropertyType.Instance,
                        ValueType = ValueTypes.EntityChild,
                        StorageType = PropertyStorageType.CustomStorage

                    }.Save();

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageSchemata(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                    var passwordHashProperty = environment.Properties[PROPID_PasswordHash];
                    var detailsProperty = environment.Properties[PROPID_Details];

                // STEP 2: Create new objects
                    new Resolv.CMF.Schema.Schema(environment)
                    {
                        Id = CMF_SchemaId,
                        Domain = environment.Root,
                        Name = CMF_ClassName,
                        InitialState = ObjectInitState.New,

                        Title = "User",
                        Description = "Properties common to all users",

                        PropertiesList = new[] 
                        {
                            passwordHashProperty,
                            detailsProperty
                        }
                    }.Save();

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageClasses(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                    var userSchema = environment.Schemata[CMF_SchemaId];

                // STEP 2: Get reference to base class

                // STEP 2: Create new objects
                    var userClass = environment.Classes[CMF_ClassId];
                    userClass.SchemataList = new[]
                                                 {
                                                     userSchema,
                                                     environment.Schemata[Schema.SubjectParentsSchema.CMF_SchemaId],
                                                 };
                    userClass.Save(new CMFObjectSaveArgs { Depth = ObjectTreeDepth.AllReferenced });

                    //new Class(environment)
                    //{
                    //    Id = CMF_ClassId,
                    //    Domain = environment.Root,
                    //    Name = CMF_ClassName,
                    //    InitialState = ObjectInitState.New,

                    //    BaseId = Subject.EntityType.CMF_ClassId,

                    //    Title = "User",
                    //    Description = "User Account",
                    //    EntityTypeClass = typeof(User.EntityType),

                    //    SchemataList = new[]
                    //    {
                    //        userSchema,
                    //        environment.Schemata[Schema.SubjectParentsSchema.CMF_SchemaId],
                    //    }
                    //}.Save(new CMFObjectSaveArgs { Depth = ObjectTreeDepth.AllReferenced });

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStoragePropertySettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                    var passwordHashProperty = environment.Properties[PROPID_PasswordHash];
                    var detailsProperty = environment.Properties[PROPID_Details];

                // STEP 2: Create new objects
                    SetClassPropertySettings(
                        environment,
                        CMF_ClassId,
                        TitledEntity.EntityType.PROPID_Title,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Title",
                            Description = "The full name of the user. To change this value, edit the user's contact details",
                            IsUserVisible = true,
                            IsUserEditable = false,
                            IsOptional = true,
                            IsReadOnly = false,
                            IsGroupSettable = false,
                            DisplaySuggestion = PropertyDisplaySuggestion.Textbox
                        }
                    );

                    passwordHashProperty.Settings = new SimplePropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Password Hash",
                        Description = "Encrypted hash of user's password",
                        IsUserVisible = false,
                        IsUserEditable = false,
                        IsReadOnly = false,
                        IsGroupSettable = false,
                        DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                        //DefaultValue = null,
                    };
                    passwordHashProperty.Save();

                    detailsProperty.Settings = new SimplePropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "User Details",
                        Description = "User Profile (containing the user's name, address, contact details etc)",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                        //DefaultValue = null,
                    };
                    detailsProperty.Save();

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageValueSettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                //var firstPropertySettings = environment.Properties[PROPID_First].Settings as SimplePropertySettings;
                //var secondPropertySettings = environment.Properties[PROPID_Second].Settings as CollectionPropertySettings;

                // STEP 2: Create new objects

                // RETURN: SUCCESS
                return OperationResult.Success;
            }

            protected override OperationResult DoInitializeEntities(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Call on base implementation
                    var result = base.DoInitializeEntities(schemaVersion, schemaStatus, environment);
                    if (!result.IsSuccess())
                        return result;

                // STEP 2: Update manually created instances
                    environment.Classes[CMF_ClassId].Refresh(forceRefresh: true);

                    // 2a) System user
                    User user;
                    user = environment.GetEntityAs<User>(User.SystemUserId);
                    user.Refresh(forceRefresh: true);
                    user.Title = "System";
                    user.Description = "The CMF System";
                    result.CombineLinked(user.Save());
                    // Abort on failure
                    if (!result.IsSuccess())
                        return result;

                    //// 2b) Anonymous User
                    //user = environment.GetEntityAs<User>(User.AnonymousUserId);
                    //user.UserIdentifier = "Anonymous";
                    //user.Title = "Anonymous";
                    //user.Description = "User(s) that have not signed in with a username and password.";
                    //result.CombineLinked(user.Save());

                    //// 2a) System user
                    //User user;
                    //user = new User(environment)
                    //           {
                    //               Id = SystemUserId,
                    //               InitialState = ObjectInitState.New,

                    //               UserIdentifier = "System",
                    //               Description = "The CMF System",
                    //           };
                    //result.CombineLinked(user.Save());
                    //// Abort on failure
                    //if (!result.IsSuccess())
                    //    return result;

                    // 2b) Anonymous User
                    user = new User(environment)
                    {
                        Id = AnonymousUserId,
                        Domain = environment.Root,
                        InitialState = ObjectInitState.New,

                        UserIdentifier = "Anonymous",
                        Description = "User(s) that have not signed in with a username and password.",
                    };
                    result.CombineLinked(user.Save());

                // RETURN: Combined result of all actions
                return result;
            }

            #endregion // Entity Storage Initialisation




            #endregion EntityType Implementation

        }

        #endregion

    }
}
