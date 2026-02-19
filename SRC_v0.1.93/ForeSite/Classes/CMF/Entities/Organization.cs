using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Markup;
using System.Windows.Media;
using ForeSite.CMF.AccessControl;
using ForeSite.CMF.Entities.Inventory.SupplierParts;
using Resolv.CMF;
using Resolv.CMF.AccessControl;
using Resolv.CMF.Entities;
using Resolv.CMF.Entities.Contact;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.RSCMFV1;
using Resolv.CMF.Storage;

namespace ForeSite.CMF.Entities
{
    public sealed class Organization : Domain
    {
        internal const string C_PROPNAME_Details = "Organization.Details";

        internal const string C_PROPNAME_DomainPartsCatalog = "Organization.DomainPartsCatalog";
        internal const string C_PROPNAME_LogoXaml = "Organization.LogoXaml";
        internal const string C_PROPNAME_QuotationTerms = "Organization.QuotationTerms";
        internal const string C_PROPNAME_BuilderLicenseNumber = "Organization.BuilderLicenseNumber";

        /// <summary>
        /// Stores a cache of template roles belonging directly to this domain
        /// </summary>
        private Dictionary<string, Role> _linkedRoles;

        #region Constructor

        /// <summary>
        /// Instantiate a new MyEntity, using the default Entity class (if no other class 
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
        public Organization(CMFEnvironment environment, EntityInitArgs args = null)
            : base(environment, environment.Root.Id, EntityType.CMF_ClassName, args)
        {
        }

        #endregion // Constructor



        #region CMF Properties

        /// <summary>
        /// Organisation contact details
        /// </summary>
        public Contact Details
        {
            get { return GetSimplePropertyValue<Contact>(EntityType.PROPNAME_Details, null); }
            set { SetSimplePropertyValue(EntityType.PROPNAME_Details, value, PropertySetArgs.SystemSpecifiedValue); }
        }


        public DrawingImage LogoDrawingImageEffective
        {
            get
            {
                return this.DoGetLogoXamlObject(this.LogoXamlEffective) as DrawingImage;
            }
        }

        /// <summary>
        /// Gets the logo image (suitable for the source property of a WPF image 
        /// control) for this organisation
        /// </summary>
        public object LogoImageEffective
        {
            get
            {
                // TODO: Provide support for embedded raster images or other XAML formats.
                return this.DoGetLogoXamlObject(this.LogoXamlEffective) as DrawingImage;
            }
        }





        /// <summary>
        /// Terms and conditions for display on quotations issued by this organisation
        /// </summary>
        public string LogoXaml
        {
            get { return GetSimplePropertyValue(C_PROPNAME_LogoXaml, (string)null, loadUnloaded: true, resolveInheritedValues: true); }
            set { SetSimplePropertyValue(C_PROPNAME_LogoXaml, value, PropertySetArgs.SystemSpecifiedValue); }
        }
        public string LogoXamlEffective
        {
            get { return this.DoGetInheritableStringValue(C_PROPNAME_LogoXaml); }
        }


        /// <summary>
        /// Terms and conditions for display on quotations issued by this organisation
        /// </summary>
        public string QuotationTerms
        {
            get { return GetSimplePropertyValue(C_PROPNAME_QuotationTerms, (string)null, loadUnloaded:true, resolveInheritedValues:true); }
            set { SetSimplePropertyValue(C_PROPNAME_QuotationTerms, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public string QuotationTermsEffective
        {
            get { return this.DoGetInheritableStringValue(C_PROPNAME_QuotationTerms); }
        }


        /// <summary>
        /// Builders' License Number
        /// </summary>
        public string BuilderLicenseNumber
        {
            get { return GetSimplePropertyValue(C_PROPNAME_BuilderLicenseNumber, (string)null, loadUnloaded: true, resolveInheritedValues: true); }
            set { SetSimplePropertyValue(C_PROPNAME_BuilderLicenseNumber, value, PropertySetArgs.SystemSpecifiedValue); }
        }
        public string BuilderLicenseNumberEffective
        {
            get { return this.DoGetInheritableStringValue(C_PROPNAME_BuilderLicenseNumber); }
        }



        /// <summary>
        /// Organisation contact details
        /// </summary>
        public DomainPartsCatalog DomainPartsCatalog
        {
            get { return GetSimplePropertyValue<DomainPartsCatalog>(C_PROPNAME_DomainPartsCatalog, null); }
            set { SetSimplePropertyValue(C_PROPNAME_DomainPartsCatalog, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        #endregion // CMF Properties




        private object DoGetLogoXamlObject(string xamlText)
        {
            if (String.IsNullOrEmpty(xamlText))
                return null;

            return XamlReader.Parse(xamlText);
        }


        private string DoGetInheritableStringValue(string propertyName, int recurseCount = 0)
        {
            // STEP 1: ABORT if in recursion loop
                if (recurseCount > 64)
                {
                    return null;
                }

            // STEP 2: Test local property value
                string thisPropertyValue = this.GetSimplePropertyValue(propertyName, (string)null, loadUnloaded: true, resolveInheritedValues: true);

                if (!String.IsNullOrEmpty(thisPropertyValue))
                {
                    return thisPropertyValue.Trim();
                }

            // STEP 3: Recurse into parent organisation if local value was empty string or null
                Organization parent = this.Domain as Organization;
                if (parent != null)
                {
                    return parent.DoGetInheritableStringValue(propertyName, recurseCount + 1);
                }

            // RETURN: Empty value (default)
            return "";
        }


        #region ISecurableObject Implementation

        protected override void DoFillAclChildPaths(List<AclPath> result, AclPath.CMFType aclPathCMFType)
        {
            // STEP 1: Append paths supported by base class(es)
                base.DoFillAclChildPaths(result, aclPathCMFType);

            // STEP 2: Append "Child" relationship
                result.Add(this.Environment.AclPaths[new AclPathId(this.System, AclPaths.OrganizationUsersAclPathIdValue)]);
        }

        protected override void DoFillAclParentPaths(List<AclPath> result, AclPath.CMFType aclPathCMFType)
        {
            // STEP 1: Append paths supported by base class(es)
                base.DoFillAclParentPaths(result, aclPathCMFType);

            // STEP 2: Append "Child" relationship
                result.Add(this.Environment.AclPaths[new AclPathId(this.System, AclPaths.OrganizationUsersAclPathIdValue)]);
        }


        protected override void DoFillAclPermissionsAvailable(List<Permission> result, AclPath aclPath)
        {
            base.DoFillAclPermissionsAvailable(result, aclPath);

            if (aclPath.Id == AclPath.CMFType.AclPathIdValue_Object || aclPath.Id == AclPath.CMFType.AclPathIdValue_ObjectChildren)
            {
                result.Add(this.Environment.Permissions[Permissions.UiAccessEngineeringAdministration]);
                result.Add(this.Environment.Permissions[Permissions.UiAccessSupplierPartsAdministration]);
                result.Add(this.Environment.Permissions[Permissions.UiAccessUserAdministration]);

                result.Add(this.Environment.Permissions[Permissions.UiOverrideNotForSubmissionWatermark]);
                result.Add(this.Environment.Permissions[Permissions.UiOverrideDrawingGeometryType]);

                result.Add(this.Environment.Permissions[Permissions.UiAccessMaterialListPricing]);
                result.Add(this.Environment.Permissions[Permissions.UiAccessMaterialListBuyPricing]);
                result.Add(this.Environment.Permissions[Permissions.UiAppendToMaterialList]);
                result.Add(this.Environment.Permissions[Permissions.UiEditMaterialList]);

                result.Add(this.Environment.Permissions[Permissions.UiAccessQuotes]);
                result.Add(this.Environment.Permissions[Permissions.UiDiscountQuotes]);
                result.Add(this.Environment.Permissions[Permissions.UiAppendToQuotes]);
                result.Add(this.Environment.Permissions[Permissions.UiEditQuotes]);
            }
        }


        #endregion // ISecurableObject Implementation


        protected override void DoFillReferencedObjectsInfo(List<CMFObjectReference> referencedObjects, ReferenceInfo filter)
        {
            // STEP 1: Delegate to base functionality
                base.DoFillReferencedObjectsInfo(referencedObjects, filter);

            // STEP 2: Add linked roles as dependencies to ensure that objects are saved along with this domain
                if (filter.HasFlag(ReferenceInfo.TargetIsChild))
                {
                    if (this._linkedRoles != null)
                    {
                        foreach (Role role in _linkedRoles.Values)
                        {
                            referencedObjects.Add(new CMFObjectReference(this, role, ReferenceInfo.TargetIsChild));
                        }
                    }
                }
        }


        protected override void OnInitialized(CMFObjectInitializedEventArgs e)
        {
            if (e == null || e.InitArgs == null)
            {
                return;
            }

            switch (e.InitArgs.State)
            {
                case ObjectInitState.New:
                    DoInitializeLinkedRoles(linkedRoles: ref this._linkedRoles, autoCreate: true, updateRoleProperties: true, save: false);
                    break;

                case ObjectInitState.Existing:
                    DoInitializeLinkedRoles(linkedRoles: ref this._linkedRoles, autoCreate: false, updateRoleProperties: false, save: false);
                    break;
            }

        }


        protected override void OnEntityPropertyChanged(EntityPropertyChangedArgs e)
        {
            // STEP 1: process base actions
                base.OnEntityPropertyChanged(e);

            // STEP 2: React to title changes
                if (e.Property != null && e.Property.Name == TitledEntity.EntityType.PROPNAME_Title)
                {
                    // Propagate title change to linked entities
                    this.DoInitializeLinkedRoles(linkedRoles: ref this._linkedRoles, autoCreate: false, updateRoleProperties: true, save: false);
                }

        }

        //protected override void OnWriting(CMFObjectWritingArgs args)
        //{
        //    base.OnWriting(args);

        //    // Initialise or update linked roles. The method won't 
        //    // execute a second time if it has already run during 
        //    // InitNew
        //    DoInitializeLinkedRoles(linkedRoles: ref this._linkedRoles, save: true);
        //}


        protected override void OnWritten(CMFObjectWriteArgs e)
        {
            // STEP 1: Delegate to base
                base.OnWritten(e);

            // STEP 2: Perform custom actions
                // 2a) Update/Create linked roles
                DoInitializeLinkedRoles(linkedRoles: ref this._linkedRoles, autoCreate:false, updateRoleProperties:true, save: true);
        }


        private void DoInitializeLinkedRoles(ref Dictionary<string, Role> linkedRoles, bool autoCreate = true, bool updateRoleProperties = true, bool save = true)
        {
            // STEP 0: Initialise optional arguments
                if (linkedRoles == null)
                {
                    linkedRoles = new Dictionary<string, Role>();    
                }

            // STEP 1: Initialise all linked roles
                // 1a) Inventory Managers
                    DoInitializeLinkedRole(
                        EntityType.RoleName_InventoryManagers,
                        String.Format("{0} Inventory Managers", this.Title),
                        String.Format("Users with the ability to manage supplier parts and pricing within the \"{0}\" organisation.", this.Title),
                        linkedRoles,
                        autoCreate,
                        updateRoleProperties
                    );


                // 1b) User Managers
                    DoInitializeLinkedRole(
                        EntityType.RoleName_UserManagers,
                        String.Format("{0} User Managers", this.Title),
                        String.Format("Users with the ability to create, modify and remove other user accounts within the \"{0}\" organisation.", this.Title),
                        linkedRoles,
                        autoCreate,
                        updateRoleProperties
                    );

                // 1c) Users
                    DoInitializeLinkedRole(
                        EntityType.RoleName_Users,
                        String.Format("{0} Users", this.Title),
                        String.Format("Users with access to create and edit projects and contacts within the \"{0}\" organisation.", this.Title),
                        linkedRoles,
                        autoCreate,
                        updateRoleProperties
                    );

                // 1d) Users
                    DoInitializeLinkedRole(
                        EntityType.RoleName_Viewers,
                        String.Format("{0} Viewers", this.Title),
                        String.Format("Users with access to view projects and contacts within the \"{0}\" organisation.", this.Title),
                        linkedRoles,
                        autoCreate,
                        updateRoleProperties
                    );


            // STEP 2: Set ACL on this object, granting permissions to linked roles
                Acl acl = Acl.GetOrCreateAcl(this);
                if (autoCreate)
                {
                    acl.GrantPermissions(
                        linkedRoles[EntityType.RoleName_InventoryManagers].Id,
                        new PermissionIdValue[]
                        {
                            CMFPermissions.Traverse,
                            CMFPermissions.Read,
                            CMFPermissions.Write,
                            CMFPermissions.Delete,
                        },
                        AclPath.CMFType.AclPathIdValue_ObjectChildren
                    );
                    acl.GrantPermissions(
                        linkedRoles[EntityType.RoleName_InventoryManagers].Id,
                        new PermissionIdValue[]
                        {
                            Permissions.UiAccessSupplierPartsAdministration
                        },
                        AclPath.CMFType.AclPathIdValue_Object | 
                        AclPath.CMFType.AclPathIdValue_ObjectChildren
                    );
                    acl.GrantPermissions(
                        linkedRoles[EntityType.RoleName_InventoryManagers].Id,
                        new PermissionIdValue[]
                        {
                            CMFPermissions.Traverse,
                            CMFPermissions.Read,
                        },
                        AclPath.CMFType.AclPathIdValue_Object
                    );


                    acl.GrantPermissions(
                        linkedRoles[EntityType.RoleName_UserManagers].Id,
                        new PermissionIdValue[]
                        {
                            CMFPermissions.Traverse,
                            CMFPermissions.Read,
                            CMFPermissions.Write,
                            CMFPermissions.Delete,
                        },
                        AclPath.CMFType.AclPathIdValue_ObjectChildren
                    );
                    acl.GrantPermissions(
                        linkedRoles[EntityType.RoleName_UserManagers].Id,
                        new PermissionIdValue[]
                        {
                            Permissions.UiAccessUserAdministration
                        },
                        AclPath.CMFType.AclPathIdValue_Object |
                        AclPath.CMFType.AclPathIdValue_ObjectChildren
                    );
                    acl.GrantPermissions(
                        linkedRoles[EntityType.RoleName_UserManagers].Id,
                        new PermissionIdValue[]
                        {
                            CMFPermissions.Traverse,
                            CMFPermissions.Read,
                        },
                        AclPath.CMFType.AclPathIdValue_Object
                    );

                    acl.GrantPermissions(
                        linkedRoles[EntityType.RoleName_Users].Id,
                        new PermissionIdValue[]
                        {
                            CMFPermissions.Traverse,
                            CMFPermissions.Read,
                            CMFPermissions.Write,
                            CMFPermissions.Delete,
                        },
                        AclPath.CMFType.AclPathIdValue_ObjectChildren
                    );
                    acl.GrantPermissions(
                        linkedRoles[EntityType.RoleName_Users].Id,
                        new PermissionIdValue[]
                        {
                            CMFPermissions.Traverse,
                            CMFPermissions.Read,
                        },
                        AclPath.CMFType.AclPathIdValue_Object
                    );

                    acl.GrantPermissions(
                        linkedRoles[EntityType.RoleName_Viewers].Id,
                        new PermissionIdValue[]
                        {
                            CMFPermissions.Traverse,
                            CMFPermissions.Read,
                        },
                        AclPath.CMFType.AclPathIdValue_Object |
                        AclPath.CMFType.AclPathIdValue_ObjectChildren
                    );
                }

            // STEP 2: Save all roles and Acl if requested
                if (save)
                {
                    foreach(Role role in linkedRoles.Values)
                    {
                        role.Save();
                    }

                    acl.Save();
                }
        }

        private void DoInitializeLinkedRole(string name, string title, string description, Dictionary<string, Role> linkedRoles, bool autoCreate, bool updateRoleProperties)
        {
            Role role;
            Entity entity;
            if (linkedRoles == null)
                throw new ArgumentNullException("linkedRoles");

            // STEP 1: Get existing role, or initialise new role
                if (
                    this.IsExisting && 
                    this.Environment.Entities.TryGetItem(
                        domainEID: this.Id, 
                        name: name, 
                        item: out entity, 
                        args: new EntityInitArgs(ObjectInitState.Existing) { Detail = ObjectDetailLevel.AllProperties }
                    ) 
                    && entity.DomainId == this.Id
                    )
                {
                    role = entity as Role;
                }
                else if (autoCreate)
                {
                    // Either: This domain doesn't exist yet (and therefore an attempt to load a 
                    // role within it would fail), the role doesn't exist (someone has deleted 
                    // it?) or the role has been moved to another domain or renamed.
                    role = new Role(this.Environment)
                               {
                                   Name = name,
                                   Domain = this,
                                   InitialState = ObjectInitState.New,
                               };

                    updateRoleProperties = true;
                }
                else
                {
                    // Role could not be found
                    return;
                }

            // STEP 2: Update title and description and ADD to result collection
                if (role != null)
                {
                    if (updateRoleProperties)
                    {
                        role.Title = title;
                        role.Description = description;                        
                    }

                    linkedRoles[role.Name] = role;
                }
                   
        }



        #region Entity Type Declaration

        public new class EntityType : Entity.EntityTypeBase
        {
            #region CMF Constants

            public static readonly string RoleName_InventoryManagers = "Role/InventoryManagers";
            public static readonly string RoleName_UserManagers = "Role/UserManagers";
            public static readonly string RoleName_Users = "Role/Users";
            public static readonly string RoleName_Viewers = "Role/Viewers";

            public const string CMF_ClassName = "ForeSite.Organization";
            public static readonly Guid CMF_ClassId = new Guid("2A44C4A8-53D6-4886-AB4E-F9CEA09C42CF");

            public const string CMF_SchemaName = CMF_ClassName;
            public static readonly Guid CMF_SchemaId = new Guid("BADF6412-B83C-4630-87F1-767237947DCC");

            // Organisation Contact Details
            public const string PROPNAME_Details = C_PROPNAME_Details;
            public static readonly Guid PROPID_Details = new Guid("3A2D3FDC-4515-4ECC-90CB-91D0C579205A");

            public const string PROPNAME_DomainPartsCatalog = C_PROPNAME_DomainPartsCatalog;
            public static readonly Guid PROPID_DomainPartsCatalog = new Guid("0A0D10C2-743D-4077-95EB-7C9478802225");

            public static readonly string PROPNAME_QuotationTerms = C_PROPNAME_QuotationTerms;
            public static readonly Guid PROPID_QuotationTerms = new Guid("558F83FD-FBA0-4BD1-B5D9-345EAA08E9D6");

            public static readonly string PROPNAME_BuilderLicenseNumber = C_PROPNAME_BuilderLicenseNumber;
            public static readonly Guid PROPID_BuilderLicenseNumber = new Guid("45ABA8B9-0D81-4863-B3CC-C5E7E8A9BD29");

            public static readonly string PROPNAME_LogoXaml = C_PROPNAME_LogoXaml;
            public static readonly Guid PROPID_LogoXaml = new Guid("95F931ED-6F65-4E87-AFCD-487B0017AD9E");

            #region Property Ids


            #endregion // Property Ids

            #endregion // CMF Constants


            #region EntityType Implementation

            public EntityType(CMFSystem system)
                : base(system)
            {
            }

            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                return new Organization(environment, args);
            }


            protected override string DoGetDefaultClassName()
            {
                return CMF_ClassName;
            }


            #region Entity Storage Initialisation

            protected override OperationResult DoInitializeStorageProperties(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Create new objects
                    new Property(environment)
                    {
                        Id = PROPID_Details,
                        Domain = environment.Root,
                        Name = PROPNAME_Details,
                        InitialState = ObjectInitState.New,

                        Type = PropertyTypes.Simple,
                        ValueType = ValueTypes.EntityChild,
                        StorageType = PropertyStorageType.CMFStorage,
                    }.Save();

                    new Property(environment)
                    {
                        Id = PROPID_LogoXaml,
                        Domain = environment.Root,
                        Name = PROPNAME_LogoXaml,
                        InitialState = ObjectInitState.New,

                        Type = PropertyTypes.Simple,
                        ValueType = ValueTypes.String,
                        StorageType = PropertyStorageType.CMFStorage,
                    }.Save();

                    new Property(environment)
                    {
                        Id = PROPID_BuilderLicenseNumber,
                        Domain = environment.Root,
                        Name = PROPNAME_BuilderLicenseNumber,
                        InitialState = ObjectInitState.New,

                        Type = PropertyTypes.Simple,
                        ValueType = ValueTypes.String,
                        StorageType = PropertyStorageType.CMFStorage,
                    }.Save();

                    new Property(environment)
                    {
                        Id = PROPID_QuotationTerms,
                        Domain = environment.Root,
                        Name = PROPNAME_QuotationTerms,
                        InitialState = ObjectInitState.New,

                        Type = PropertyTypes.Simple,
                        ValueType = ValueTypes.String,
                        StorageType = PropertyStorageType.CMFStorage,
                    }.Save();

                    new Property(environment)
                    {
                        Id = PROPID_DomainPartsCatalog,
                        Domain = environment.Root,
                        Name = PROPNAME_DomainPartsCatalog,
                        InitialState = ObjectInitState.New,

                        Type = PropertyTypes.Simple,
                        ValueType = ValueTypes.EntityLink,
                        StorageType = PropertyStorageType.CMFStorage,
                    }.Save();

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageSchemata(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                // STEP 2: Create new objects
                new Schema(environment)
                {
                    Id = CMF_SchemaId,
                    Domain = environment.Root,
                    Name = CMF_SchemaName,
                    InitialState = ObjectInitState.New,

                    Title = "Organisation",
                    Description = "ForeSite Organisation-specific properties",

                    PropertiesList = new[] 
                        {
                            environment.Properties[PROPID_Details],

                            environment.Properties[PROPID_LogoXaml],
                            environment.Properties[PROPID_BuilderLicenseNumber],
                            environment.Properties[PROPID_QuotationTerms],
                            environment.Properties[PROPID_DomainPartsCatalog],
                        }
                }.Save();


                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageClasses(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                // STEP 2: Create new objects
                    new Class(environment)
                    {
                        Id = CMF_ClassId,
                        Domain = environment.Root,
                        Name = CMF_ClassName,
                        InitialState = ObjectInitState.New,

                        BaseId = Domain.EntityType.CMF_CLASSID,

                        Title = "Organisation",
                        Description = "A company, or an individual distributor within the network. Organisations can be nested into heirarchies and contain user login accounts.",

                        SchemataList = new[]
                        {
                            environment.Schemata[CMF_SchemaId]
                        },

                        EntityTypeClass = typeof(EntityType),

                    }.Save(new CMFObjectSaveArgs { Depth = ObjectTreeDepth.AllReferenced });

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStoragePropertySettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                PropertySettings.SetDefaultPropertySettings(
                    PROPID_Details,
                    new SimplePropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Organisation Details",
                        Description = "Organisation name and contact details",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                        //DefaultValue = null,
                    }
                );

                PropertySettings.SetDefaultPropertySettings(
                    PROPID_LogoXaml,
                    new SimplePropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Logo (XAML Format)",
                        Description = "Logo in XAML DrawingImage format. Paste XAML markup here",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        DisplaySuggestion = PropertyDisplaySuggestion.Textarea,
                        //DefaultValue = null,
                    }
                );

                PropertySettings.SetDefaultPropertySettings(
                    PROPID_BuilderLicenseNumber,
                    new SimplePropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Builder License Number",
                        Description = "Licensed builder number for organisation. This will be inherited from parent organisations if left blank.",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                        //DefaultValue = null,
                    }
                );

                PropertySettings.SetDefaultPropertySettings(
                    PROPID_QuotationTerms,
                    new SimplePropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Quotation Terms",
                        Description = "Terms and conditions to be appended to the botom of quotations generated from the organisation.",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        DisplaySuggestion = PropertyDisplaySuggestion.Textarea,
                        //DefaultValue = null,
                    }
                );


                PropertySettings.SetDefaultPropertySettings(
                    PROPID_DomainPartsCatalog,
                    new SimplePropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Current Parts Catalogue",
                        Description = "Current parts catalogue for supplier selection and pricing.",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                        //DefaultValue = null,
                    }
                );




                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageValueSettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                ValueSettings.SetDefaultValueSettings(
                    PROPID_Details,
                    new EntityValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        AllowedClassName = Contact.EntityType.CMF_CLASSNAME
                    }
                );

                ValueSettings.SetDefaultValueSettings(
                    PROPID_LogoXaml,
                    new StringValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        IsOptional = true,
                        AcceptsReturn = true
                    }
                );
                ValueSettings.SetDefaultValueSettings(
                    PROPID_QuotationTerms,
                    new StringValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        IsOptional = true,
                        AcceptsReturn = true
                    }
                );


                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            #endregion // Entity Storage Initialisation

            #endregion EntityType Implementation

        }

        #endregion


    }
}
