using System;
using System.Collections.Generic;
using Resolv.CMF.AccessControl;
using Resolv.CMF.Entities.Location;
using Resolv.CMF.Schema;
using Resolv.CMF.Entities;
using Resolv.CMF.Entities.Contact;
using Resolv.CMF.Schema.RSCMFV1;
using Resolv.CMF.Schema.ValueTypes;


// Disable Obselete Warnings - this file is full of obsolute method usages for schema initialisation
// (612: Obsolete without message, 618: Obsolete with message)
#pragma warning disable 612, 618

namespace Resolv.CMF.Storage
{
    /// <summary>
    /// Defines CMF properties, schema and classes relating to contact management (personal contact details)
    /// </summary>
    public class RSCMFContactSchemaV1 : StorageSchemaInfo
    {
        #region Constants

        public static readonly StorageSchemaIdentifier Identifier = new StorageSchemaIdentifier("RSCMFContact", 1, 1);

        public const string CMF_CLASSNAME_CONTACTCATEGORY = "Contact.Category";
        public static readonly Guid CMF_CLASSID_CONTACTCATEGORY = new Guid("8B43D597-75BE-45B9-B8BC-A8657E064E51");

        #endregion


        public RSCMFContactSchemaV1(bool isActiveVersion)
            : base(Identifier, StorageSchemaIdentifier.Empty, isActiveVersion)
        {
        }


        protected override OperationResult DoInitializeMetadata()
        {
            // This schema does not use any custom storage tables
            return OperationResult.Success;
        }


        protected override OperationResult DoInitialize(CMFEnvironment environment, StorageSchemaStatusInfo status)
        {
            // STEP 1: Create tables and indexes, aborting on failure
                OperationResult result = base.DoInitialize(environment, status);
                if (!result.IsSuccess())
                    return result;

            // STEP 2: Initialise Properties, Schemata, and Classes
                InitializeEntityClass_Contact(environment);
                InitializeEntityClass_Category(environment);

            // STEP 3: Initialise permissions
                DoInitializeSecurity(environment);

            // RETURN: SUCCESS
            return OperationResult.Success | OperationResult.DataChanged;
        }



        private void DoInitializeSecurity(CMFEnvironment environment)
        {
            // STEP 1: Initialise working variables
                ISecurableObject target; Acl targetAcl;
                var recursiveSaveArgs = new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced };

            // STEP 2: Assign Permissions
                #region Default Enum Permissions (world readable)

                // ENUM 1: Contact Categories
                    target = environment.Classes[CMF_CLASSID_CONTACTCATEGORY];
                    targetAcl = Acl.GetOrCreateAcl(target);

                    targetAcl.GrantPermissions(
                        Role.EveryoneRoleId,
                        new[]
                        {
                            CMFPermissions.Traverse,
                            CMFPermissions.Read,
                        },
                        AclPath.CMFType.AclPathIdValue_EntityClassInstances
                    );

                    targetAcl.Save(recursiveSaveArgs);
                #endregion // Default Enum Permissions (world readable)

        }




        protected void InitializeEntityClass_Contact(CMFEnvironment environment)
        {
            Property contactTypeProperty = Property.NewProperty(
                environment,
                Contact.EntityType.PROPID_ContactType,
                environment.Root, Contact.EntityType.PROPNAME_ContactType,
                SimplePropertyType.Instance, ValueTypes.Enum,
                PropertyScope.Entity, PropertyStorageType.CMFStorage, "",
                new SimplePropertySettings(environment, new EntityInitArgs(ObjectInitState.New))
                {
                    Title = "Contact Type",
                    Description = "",
                    IsUserVisible = true,
                    IsUserEditable = true,
                    IsOptional = false,
                    IsReadOnly = false,
                    IsGroupSettable = true,
                    DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                    //DefaultValue = new SimplePropertyValue(null, null, ContactType.Individual)
                    ValueSettings = new EnumValueSettings(environment, typeof(ContactType))
                },
                true
                );

            Property organizationNameProperty = Property.NewProperty(
                environment,
                Contact.EntityType.PROPID_OrganizationName,
                environment.Root, Contact.EntityType.PROPNAME_OrganizationName,
                SimplePropertyType.Instance, ValueTypes.String,
                PropertyScope.Entity, PropertyStorageType.CMFStorage, "",
                new SimplePropertySettings(environment, new EntityInitArgs(ObjectInitState.New))
                {
                    Title = "Organisation Name",
                    Description = "",
                    IsUserVisible = true,
                    IsUserEditable = true,
                    IsOptional = false,
                    IsReadOnly = false,
                    IsGroupSettable = false,
                    DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                    //DefaultValue = new SimplePropertyValue(null, null, "")
                },
                true
                );

            Property nameFirstProperty = Property.NewProperty(
                environment,
                Contact.EntityType.PROPID_NameFirst,
                environment.Root, Contact.EntityType.PROPNAME_NameFirst,
                SimplePropertyType.Instance, ValueTypes.String,
                PropertyScope.Entity, PropertyStorageType.CMFStorage, "",
                new SimplePropertySettings(environment, new EntityInitArgs(ObjectInitState.New))
                {
                    Title = "First Name",
                    Description = "",
                    IsUserVisible = true,
                    IsUserEditable = true,
                    IsOptional = true,
                    IsReadOnly = false,
                    IsGroupSettable = false,
                    DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                    //DefaultValue = new SimplePropertyValue(null, null, "")
                },
                true
                );

            Property nameMiddleProperty = Property.NewProperty(
                environment,
                Contact.EntityType.PROPID_NameMiddle,
                environment.Root, Contact.EntityType.PROPNAME_NameMiddle,
                SimplePropertyType.Instance, ValueTypes.String,
                PropertyScope.Entity, PropertyStorageType.CMFStorage, "",
                new SimplePropertySettings(environment, new EntityInitArgs(ObjectInitState.New))
                {
                    Title = "Middle Name",
                    Description = "",
                    IsUserVisible = true,
                    IsUserEditable = true,
                    IsOptional = true,
                    IsReadOnly = false,
                    IsGroupSettable = false,
                    DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                    //DefaultValue = new SimplePropertyValue(null, null, "")
                },
                true
                );

            Property nameLastProperty = Property.NewProperty(
                environment,
                Contact.EntityType.PROPID_NameLast,
                environment.Root, Contact.EntityType.PROPNAME_NameLast,
                SimplePropertyType.Instance, ValueTypes.String,
                PropertyScope.Entity, PropertyStorageType.CMFStorage, "",
                new SimplePropertySettings(environment, new EntityInitArgs(ObjectInitState.New))
                {
                    Title = "Family Name",
                    Description = "",
                    IsUserVisible = true,
                    IsUserEditable = true,
                    IsOptional = false,
                    IsReadOnly = false,
                    IsGroupSettable = false,
                    DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                    //DefaultValue = new SimplePropertyValue(null, null, "")
                },
                true
                );

            Property emailProperty = Property.NewProperty(
                environment,
                Contact.EntityType.PROPID_Email,
                environment.Root, Contact.EntityType.PROPNAME_Email,
                SimplePropertyType.Instance, ValueTypes.String,
                PropertyScope.Entity, PropertyStorageType.CMFStorage, "",
                new SimplePropertySettings(environment, new EntityInitArgs(ObjectInitState.New))
                {
                    Title = "Email",
                    Description = "",
                    IsUserVisible = true,
                    IsUserEditable = true,
                    IsOptional = true,
                    IsReadOnly = false,
                    IsGroupSettable = false,
                    DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                    //DefaultValue = new SimplePropertyValue(null, null, "")
                },
                true
                );

            Property phoneMobileProperty = Property.NewProperty(
                environment,
                Contact.EntityType.PROPID_PhoneMobile,
                environment.Root, Contact.EntityType.PROPNAME_PhoneMobile,
                SimplePropertyType.Instance, ValueTypes.String,
                PropertyScope.Entity, PropertyStorageType.CMFStorage, "",
                new SimplePropertySettings(environment, new EntityInitArgs(ObjectInitState.New))
                {
                    Title = "Mobile Telephone Number",
                    Description = "",
                    IsUserVisible = true,
                    IsUserEditable = true,
                    IsOptional = true,
                    IsReadOnly = false,
                    IsGroupSettable = false,
                    DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                    //DefaultValue = new SimplePropertyValue(null, null, "")
                },
                true
                );

            Property phoneWorkProperty = Property.NewProperty(
                environment,
                Contact.EntityType.PROPID_PhoneWork,
                environment.Root, Contact.EntityType.PROPNAME_PhoneWork,
                SimplePropertyType.Instance, ValueTypes.String,
                PropertyScope.Entity, PropertyStorageType.CMFStorage, "",
                new SimplePropertySettings(environment, new EntityInitArgs(ObjectInitState.New))
                {
                    Title = "Business Telephone Number",
                    Description = "",
                    IsUserVisible = true,
                    IsUserEditable = true,
                    IsOptional = true,
                    IsReadOnly = false,
                    IsGroupSettable = false,
                    DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                    //DefaultValue = new SimplePropertyValue(null, null, "")
                },
                true
                );

            Property phoneHomeProperty = Property.NewProperty(
                environment,
                Contact.EntityType.PROPID_PhoneHome,
                environment.Root, Contact.EntityType.PROPNAME_PhoneHome,
                SimplePropertyType.Instance, ValueTypes.String,
                PropertyScope.Entity, PropertyStorageType.CMFStorage, "",
                new SimplePropertySettings(environment, new EntityInitArgs(ObjectInitState.New))
                {
                    Title = "Home Telephone Number",
                    Description = "",
                    IsUserVisible = true,
                    IsUserEditable = true,
                    IsOptional = true,
                    IsReadOnly = false,
                    IsGroupSettable = false,
                    DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                    //DefaultValue = new SimplePropertyValue(null, null, "")
                },
                true
                );

            Property dateOfBirthProperty = Property.NewProperty(
                environment,
                Contact.EntityType.PROPID_DateOfBirth,
                environment.Root, Contact.EntityType.PROPNAME_DateOfBirth,
                SimplePropertyType.Instance, ValueTypes.String,
                PropertyScope.Entity, PropertyStorageType.CMFStorage, "",
                new SimplePropertySettings(environment, new EntityInitArgs(ObjectInitState.New))
                {
                    Title = "Date of Birth",
                    Description = "",
                    IsUserVisible = true,
                    IsUserEditable = true,
                    IsOptional = true,
                    IsReadOnly = false,
                    IsGroupSettable = false,
                    DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                    //DefaultValue = new SimplePropertyValue(null, null, "")
                },
                true
                );

            Property addressWorkProperty = Property.NewProperty(
                environment,
                Contact.EntityType.PROPID_AddressWork,
                environment.Root, Contact.EntityType.PROPNAME_AddressWork,
                SimplePropertyType.Instance, ValueTypes.EntityChild,
                PropertyScope.Entity, PropertyStorageType.CMFStorage, "",
                new SimplePropertySettings(environment, new EntityInitArgs(ObjectInitState.New))
                {
                    Title = "Business Address",
                    Description = "",
                    IsUserVisible = true,
                    IsUserEditable = true,
                    IsOptional = true,
                    IsReadOnly = false,
                    IsGroupSettable = false,
                    //DefaultValue = null
                    ValueSettings = new EntityValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        AllowedClassName = Address.EntityType.CMF_CLASSNAME
                    },
                },
                true
                );

            Property addressHomeProperty = Property.NewProperty(
                environment,
                Contact.EntityType.PROPID_AddressHome,
                environment.Root, Contact.EntityType.PROPNAME_AddressHome,
                SimplePropertyType.Instance, ValueTypes.EntityChild,
                PropertyScope.Entity, PropertyStorageType.CMFStorage, "",
                new SimplePropertySettings(environment, new EntityInitArgs(ObjectInitState.New))
                {
                    Title = "Home Address",
                    Description = "",
                    IsUserVisible = true,
                    IsUserEditable = true,
                    IsOptional = true,
                    IsReadOnly = false,
                    IsGroupSettable = false,
                    //DefaultValue = null
                    ValueSettings = new EntityValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        AllowedClassName = Address.EntityType.CMF_CLASSNAME
                    },
                },
                true
                );

            Property categoriesProperty = Property.NewProperty(
                environment,
                Contact.EntityType.PROPID_Categories,
                environment.Root, Contact.EntityType.PROPNAME_Categories,
                OrderedCollectionPropertyType.Instance, EntityLinkValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CMFStorage, "Categories",
                new CollectionPropertySettings(environment, new EntityInitArgs(ObjectInitState.New)) 
                {
                    Title = "Categories",
                    Description = "Contact Categories",
                    IsUserVisible = true,
                    IsUserEditable = true,
                    IsOptional = false,
                    IsReadOnly = false,
                    IsGroupSettable = true,
                    DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                    //MaximumItems = -1	// Have set global default to -1 instead (all collection properties allow unlimited selections by default)
                    //DefaultValue = null,
                },
                true
                );

            Schema.Schema contactSchema = Schema.Schema.NewSchema(
                environment,
                Contact.EntityType.CMF_SCHEMAID_Contact,
                environment.Root, Contact.EntityType.CMF_CLASSNAME,
                "Contact", "Contact properties",
                new Property[]
                    {
                        contactTypeProperty,
                        organizationNameProperty,
                        nameFirstProperty,
                        nameMiddleProperty,
                        nameLastProperty,
                        emailProperty,
                        phoneMobileProperty,
                        phoneWorkProperty,
                        phoneHomeProperty,
                        dateOfBirthProperty,
                        addressWorkProperty,
                        addressHomeProperty,
                        categoriesProperty
                    },
                true
            );

            Class baseClass = environment.Classes[TitledEntity.EntityType.CMF_CLASSID];
            Class.NewClass(
                Contact.EntityType.CMF_CLASSID,
                environment.Root, Contact.EntityType.CMF_CLASSNAME,
                "Contact", "Contact",
                baseClass, typeof(Contact.EntityType),
                new Schema.Schema[]
                    {
                        contactSchema
                    },
                true
                );

            // Update User class to link to use Contact as its Details property
                var userDetailsProperty = environment.Properties[User.EntityType.PROPID_Details];
                if (userDetailsProperty.Settings != null)
                {
                    var userDetailsPropertySettings = userDetailsProperty.Settings as SimplePropertySettings;
                    if ((userDetailsPropertySettings != null) && userDetailsPropertySettings.ValueSettings == null)
                    {
                        userDetailsPropertySettings.ValueSettings =
                            new EntityValueSettings(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    AllowedClassName = Contact.EntityType.CMF_CLASSNAME
                                };
                        userDetailsPropertySettings.Save(CMFObjectSaveArgs.SaveAllChildren);
                    }
                }


        }

        protected void InitializeEntityClass_Category(CMFEnvironment environment)
        {
            Class containerClass = environment.Classes.GetItem(environment.Root.Id, Container.EntityType.CMF_CLASSNAME);
            Class.NewClass(
                CMF_CLASSID_CONTACTCATEGORY,
                environment.Root, CMF_CLASSNAME_CONTACTCATEGORY,
                "Contact Category", "Contact Category",
                containerClass, typeof(Container.EntityType),
                null,
                true
                );
        }
    }
}

// Restore Obsolete Warnings
// (612: Obsolete without message, 618: Obsolete with message)
#pragma warning restore 612, 618 