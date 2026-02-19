using System;
using System.Text;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Entities.Location;
using Resolv.CMF.Storage;

namespace Resolv.CMF.Entities.Contact
{
    public class Contact : TitledEntity
    {
        // TODO: Add Website and Fax Number Properties

        /// <summary>
        /// Returns a string "contact card" for the specified contact, or some default string content for a null contact
        /// </summary>
        /// <param name="contact"></param>
        /// <param name="includeEmail"></param>
        /// <param name="includePhoneNumbers"></param>
        /// <param name="includeAddress"></param>
        /// <param name="addressFormat"></param>
        /// <param name="nullContactTitle"></param>
        /// <param name="fieldsOnSeparateLines"></param>
        /// <returns></returns>
        public static string GetContactContent(Contact contact, bool includeEmail, bool includePhoneNumbers, bool includeAddress, AddressFormat addressFormat = AddressFormat.Full, string nullContactTitle = "(No Details Provided)", bool fieldsOnSeparateLines = false)
        {
            if (contact == null)
                return nullContactTitle;

            return String.Concat(
                contact.Title,
                global::System.Environment.NewLine,
                contact.GetContent(useLooseLabels: true, includeEmail:includeEmail, includePhoneNumbers: includePhoneNumbers, includeAddress: includeAddress, addressFormat: addressFormat, fieldsOnSeparateLines:fieldsOnSeparateLines)
            );
        }


        #region Instance Members

        #region Field Declarations
        #endregion //Field Declarations


        #region Constructors

        /// <summary>
        /// Instantiate a new instance of this Entity type, using the default Entity class (if no other class 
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
        public Contact(CMFEnvironment environment, EntityInitArgs args = null) 
            : base(environment, environment.Root.Id, EntityType.CMF_CLASSNAME, args)
        {
        }

        /// <summary>
        /// Constructor available to subclasses for instantiation using default entity class
        /// </summary>
        /// <param name="environment"></param>
        /// <param name="defaultDomainId">Default domain ID for entity and class reference</param>
        /// <param name="defaultClassName">Default class name to use. If a class is specified in the EntityInitArgs it will be used instead</param>
        /// <param name="args"></param>
        protected Contact(CMFEnvironment environment, Guid defaultDomainId, string defaultClassName, EntityInitArgs args = null) 
            : base(environment, defaultDomainId, defaultClassName, args)
        {
        }

        #endregion // Constructors


        #region CMF Properties

        private void RefreshTitle()
        {
            string title = "(Unnamed Contact)";
            switch (this.ContactType)
            {
                case ContactType.Individual:
                    title = String.Concat(
                        this.NameFirst,
                        (String.IsNullOrEmpty(this.NameFirst) || String.IsNullOrEmpty(this.NameLast)) ? "" : " ",
                        this.NameLast
                    );
                    break;

                case ContactType.Organization:
                    title = this.OrganizationName;

                    // Set first and last name to equal the organisation name (allows for sort by last name or sort by first name to both include organisations correctly)
                    SetSimplePropertyValue(Contact.EntityType.PROPNAME_NameFirst, title, PropertySetArgs.SystemSpecifiedValue | PropertySetArgs.BypassValidation);
                    SetSimplePropertyValue(Contact.EntityType.PROPNAME_NameMiddle, "", PropertySetArgs.SystemSpecifiedValue | PropertySetArgs.BypassValidation);
                    SetSimplePropertyValue(Contact.EntityType.PROPNAME_NameLast, title, PropertySetArgs.SystemSpecifiedValue | PropertySetArgs.BypassValidation);

                    // TODO: Consider removing OrganisationName property and just using NameLast for organisation names
                    break;
            }

            SetSimplePropertyValue(TitledEntity.EntityType.PROPNAME_Title, title, PropertySetArgs.SystemSpecifiedValue | PropertySetArgs.BypassValidation);
        }


        public override string Description
        {
            get
            {
                string tmp = base.Description;
                if (!String.IsNullOrEmpty(tmp))
                    return tmp;

                return this.GetContent(useLooseLabels: true, addressFormat: AddressFormat.Compact);
            }
            set
            {
                base.Description = value;
            }
        }


        public string GetContent(bool useLooseLabels = false, bool includeEmail = true, bool includePhoneNumbers = true, bool includeAddress = true, AddressFormat addressFormat = AddressFormat.SingleLine, bool fieldsOnSeparateLines = false)
        {
            StringBuilder resultBuilder = new StringBuilder();

            // STEP 1: Email
                if (includeEmail)
                {
                    string tmp = this.Email;
                    if (!String.IsNullOrEmpty(tmp))
                    {
                        resultBuilder.Append(tmp);
                    }
                }

            // STEP 2: Phone Numbers
                if (includePhoneNumbers)
                {
                    string phoneWork = this.PhoneWork;
                    string phoneHome = this.PhoneHome;
                    string phoneMobile = this.PhoneMobile;

                    if (!String.IsNullOrEmpty(phoneWork))
                    {
                        if (resultBuilder.Length > 0)
                            resultBuilder.Append(fieldsOnSeparateLines ? "\r\n" : ", ");

                        resultBuilder.Append((useLooseLabels && string.IsNullOrEmpty(phoneHome)) ? "ph: " : "bh:");
                        resultBuilder.Append(phoneWork);
                    }
                    else if (!String.IsNullOrEmpty(phoneHome))
                    {
                        if (resultBuilder.Length > 0)
                            resultBuilder.Append(fieldsOnSeparateLines ? "\r\n" : ", ");

                        resultBuilder.Append((useLooseLabels && string.IsNullOrEmpty(phoneWork)) ? "ph: " : "ah:");
                        resultBuilder.Append(phoneHome);
                    }

                    if (!String.IsNullOrEmpty(phoneMobile))
                    {
                        if (resultBuilder.Length > 0)
                            resultBuilder.Append(fieldsOnSeparateLines ? "\r\n" : ", ");

                        resultBuilder.Append((useLooseLabels && string.IsNullOrEmpty(phoneWork) && string.IsNullOrEmpty(phoneHome)) ? "ph: " : "mob: ");
                        resultBuilder.Append(phoneMobile);
                    }
                }

            // STEP 3: Address
                if (includeAddress)
                {
                    string tmp = (this.AddressWork != null) ? this.AddressWork.GetContent(addressFormat) : null;
                    if (!String.IsNullOrEmpty(tmp))
                    {
                        if (resultBuilder.Length > 0)
                            resultBuilder.Append("\r\n");

                        resultBuilder.Append(tmp);
                    }
                    else
                    {
                        tmp = (this.AddressHome != null) ? this.AddressHome.GetContent(addressFormat) : null;
                        if (!String.IsNullOrEmpty(tmp))
                        {
                            if (resultBuilder.Length > 0)
                                resultBuilder.Append("\r\n");

                            resultBuilder.Append(tmp);
                        }
                    }
                }

            // RETURN: String details of contact
            return resultBuilder.ToString();
        }



        public OrderedCollectionPropertyValue Categories
        {
            get { return GetPropertyValue<OrderedCollectionPropertyValue>(EntityType.PROPNAME_Categories, loadUnloaded: true, resolveInheritedValues: true); }
            set { SetPropertyValue(EntityType.PROPNAME_Categories, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public ContactType ContactType
        {
            get { return (ContactType)(GetSimplePropertyValue<int>(EntityType.PROPNAME_ContactType, (int)ContactType.Individual)); }
            set { SetSimplePropertyValue(EntityType.PROPNAME_ContactType, (int)value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public string OrganizationName 
        {
            get { return GetSimplePropertyValue<string>(EntityType.PROPNAME_OrganizationName, null); }
            set { SetSimplePropertyValue(EntityType.PROPNAME_OrganizationName, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public string NameFirst
        {
            get { return GetSimplePropertyValue<string>(EntityType.PROPNAME_NameFirst, null); }
            set { SetSimplePropertyValue(EntityType.PROPNAME_NameFirst, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public string NameMiddle
        {
            get { return GetSimplePropertyValue<string>(EntityType.PROPNAME_NameMiddle, null); }
            set { SetSimplePropertyValue(EntityType.PROPNAME_NameMiddle, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public string NameLast
        {
            get { return GetSimplePropertyValue<string>(EntityType.PROPNAME_NameLast, null); }
            set { SetSimplePropertyValue(EntityType.PROPNAME_NameLast, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public string Email
        {
            get { return GetSimplePropertyValue<string>(EntityType.PROPNAME_Email, null); }
            set { SetSimplePropertyValue(EntityType.PROPNAME_Email, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public string PhoneMobile
        {
            get { return GetSimplePropertyValue<string>(EntityType.PROPNAME_PhoneMobile, null); }
            set { SetSimplePropertyValue(EntityType.PROPNAME_PhoneMobile, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public string PhoneWork
        {
            get { return GetSimplePropertyValue<string>(EntityType.PROPNAME_PhoneWork, null); }
            set { SetSimplePropertyValue(EntityType.PROPNAME_PhoneWork, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public string PhoneHome
        {
            get { return GetSimplePropertyValue<string>(EntityType.PROPNAME_PhoneHome, null); }
            set { SetSimplePropertyValue(EntityType.PROPNAME_PhoneHome, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public string DateOfBirth
        {
            get { return GetSimplePropertyValue<string>(EntityType.PROPNAME_DateOfBirth, null); }
            set { SetSimplePropertyValue(EntityType.PROPNAME_DateOfBirth, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public Address AddressWork
        {
            get { return GetSimplePropertyValue<Address>(EntityType.PROPNAME_AddressWork, null); }
            set { SetSimplePropertyValue(EntityType.PROPNAME_AddressWork, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public Address AddressHome
        {
            get { return GetSimplePropertyValue<Address>(EntityType.PROPNAME_AddressHome, null); }
            set { SetSimplePropertyValue(EntityType.PROPNAME_AddressHome, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        #endregion //CMF Properties


        protected override OperationResult DoInitializeNew(CMFObjectInitArgs args)
        {
            var result = base.DoInitializeNew(args);
            if (!result.IsSuccess())
                return result;

            InitializeSimplePropertyValue(TitledEntity.EntityType.PROPNAME_Title, "New Contact");
            InitializeSimplePropertyValue(TitledEntity.EntityType.PROPNAME_Description, "");

            return result | OperationResult.DataChanged;
        }


        protected override void OnEntityPropertyChanged(EntityPropertyChangedArgs e)
        {
            // STEP 1: Call base functionality
            base.OnEntityPropertyChanged(e);

            // STEP 2: Trigger update of auto-generated title on certain property changes
                if ((e == null) || (e.Property == null) || (e.Property.Name == null))
                    return;

                if (e.Entity != this)
                    return;

                switch (e.Property.Name)
                {
                    case EntityType.PROPNAME_NameFirst:
                    case EntityType.PROPNAME_NameLast:
                    case EntityType.PROPNAME_OrganizationName:
                        RefreshTitle();
                        break;

                    case EntityType.PROPNAME_ContactType:
                        if (this.ContactType == ContactType.Individual)
                        {
                            // Returning from Organisation to Individual
                            if (String.Equals(this.NameFirst, this.OrganizationName))
                                this.NameFirst = "";

                            if (String.Equals(this.NameLast, this.OrganizationName))
                                this.NameLast = "";
                        }

                        RefreshTitle();
                        break;
                }
        }

        #endregion // Instance Members


        #region Entity Type Definition

        public new class EntityType : EntityTypeBase
        {
            #region CMF Constants

            public const string CMF_SCHEMANAME_Contact = "Contact.Contact";
            public static readonly Guid CMF_SCHEMAID_Contact = new Guid("FE5DB983-EB0B-47D7-8244-DBC3B7926246");

            public const string CMF_CLASSNAME = "Contact.Contact";
            public static readonly Guid CMF_CLASSID = new Guid("6E53EF56-B79B-4175-B2B3-AFFDCB87F077");

            public const string PROPNAME_ContactType = "Contact.ContactType";
            public const string PROPNAME_OrganizationName = "Contact.OrganizationName";
            public const string PROPNAME_NameFirst = "Contact.NameFirst";
            public const string PROPNAME_NameMiddle = "Contact.NameMiddle";
            public const string PROPNAME_NameLast = "Contact.NameLast";
            public const string PROPNAME_Email = "Contact.Email";
            public const string PROPNAME_PhoneMobile = "Contact.PhoneMobile";
            public const string PROPNAME_PhoneWork = "Contact.PhoneWork";
            public const string PROPNAME_PhoneHome = "Contact.PhoneHome";
            public const string PROPNAME_DateOfBirth = "Contact.DateOfBirth";
            public const string PROPNAME_AddressWork = "Contact.AddressWork";
            public const string PROPNAME_AddressHome = "Contact.AddressHome";
            public const string PROPNAME_Categories = "Contact.Categories";

            public static readonly Guid PROPID_ContactType = new Guid("01583153-CFF0-471A-8DD6-7B67FCA65075");
            public static readonly Guid PROPID_OrganizationName = new Guid("53403C8C-7D58-4C49-A669-CF47A7D560A5");
            public static readonly Guid PROPID_NameFirst = new Guid("E228C800-AA42-4F91-8065-0777A04440EC");
            public static readonly Guid PROPID_NameMiddle = new Guid("F645BC3D-F777-41A9-898E-7D3757562582");
            public static readonly Guid PROPID_NameLast = new Guid("1187E28C-D053-4696-A230-5D3A951C2A0C");
            public static readonly Guid PROPID_Email = new Guid("B5886F2F-952F-4446-A358-859515D0E843");
            public static readonly Guid PROPID_PhoneMobile = new Guid("CF713265-6804-4AC4-A2F0-B167FA711612");
            public static readonly Guid PROPID_PhoneWork = new Guid("809A2BAA-44A4-46B8-B93A-E653A762541F");
            public static readonly Guid PROPID_PhoneHome = new Guid("DE4AECF8-1B9C-45C1-BC35-86F631BC863D");
            public static readonly Guid PROPID_DateOfBirth = new Guid("1916531A-94FC-44C0-A114-3C78AFCBB695");
            public static readonly Guid PROPID_AddressWork = new Guid("E2067FD4-1ACF-4A26-AA77-6AD91A0410A3");
            public static readonly Guid PROPID_AddressHome = new Guid("8D8F7DB3-3E51-47E9-848D-EBD75A7A1256");
            public static readonly Guid PROPID_Categories = new Guid("88216288-159E-4B79-8AD2-1FA3CE25B160");

            #endregion



            #region EntityType Implementation

            public EntityType(CMFSystem system)
                : base(system)
            {
            }


            protected override string DoGetDefaultClassName()
            {
                return CMF_CLASSNAME;
            }

            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                return new Contact(environment, args);
            }


            #region Entity Storage Initialisation

            protected override OperationResult DoInitializeStorageProperties(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies

                // STEP 2: Create new objects
                    //new Property(environment)
                    //{
                    //    Id = PROPID_First,
                    //    Domain = environment.Root,
                    //    Name = PROPNAME_First,
                    //    InitialState = ObjectInitState.New,

                    //    Type = SimplePropertyType.Instance,
                    //    ValueType = RSCMFV1.ValueTypes.ValueTypeName,
                    //    StorageType = PropertyStorageType.OptionName

                    //}.Save();

                throw new NotImplementedException();

                // RETURN: SUCCESS
                //return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageSchemata(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                    //var firstProperty = environment.Properties[PROPID_First];
                    //var secondProperty = environment.Properties[PROPID_Second];

                // STEP 2: Create new objects
                    //new Schema(environment)
                    //{
                    //    Id = CMF_SCHEMAID_ValueSettings,
                    //    Domain = environment.Root,
                    //    Name = CMF_CLASSNAME,
                    //    InitialState = ObjectInitState.New,

                    //    Title = "Value Settings",
                    //    Description = "Properties common to all Value Settings entities",

                    //    PropertiesList = new[] 
                    //    {
                    //        firstProperty,
                    //        secondProperty
                    //    }
                    //}.Save();

                throw new NotImplementedException();

                // RETURN: SUCCESS
                //return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageClasses(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                    //var firstSchema = environment.Schemata[CMF_SCHEMAID_First];
                    //var secondSchema = environment.Schemata[CMF_SCHEMAID_Second];

                // STEP 2: Create new objects
                    //new Class(environment)
                    //{
                    //    Id = CMF_CLASSID,
                    //    Domain = environment.Root,
                    //    Name = CMF_CLASSNAME,
                    //    InitialState = ObjectInitState.New,

                    //    Title = "Display_Class_Name_Here__Spaces_OK",
                    //    Description = "Description_Here__Spaces_OK",
                    //    EntityTypeClass = typeof(EntityDerivedClass.EntityType),

                    //    SchemataList = new[]
                    //    {
                    //        firstSchema,
                    //        secondSchema
                    //    }
                    //}.Save(new CMFObjectSaveArgs { Depth = ObjectTreeDepth.AllReferenced });

                throw new NotImplementedException();

                // RETURN: SUCCESS
                //return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStoragePropertySettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                    //var firstProperty= environment.Properties[PROPID_Property1];
                    //var secondProperty= environment.Properties[PROPID_Property2];

                // STEP 2: Create new objects
                    //firstProperty.Settings = new SimplePropertySettings(environment)
                    //{
                    //    InitialState = ObjectInitState.New,
                    //    Title = "Property_Title_Here_Spaces_OK",
                    //    Description = "Property_Desceription_Here_Spaces_OK",
                    //    IsUserVisible = true,
                    //    IsUserEditable = true,
                    //    IsReadOnly = false,
                    //    IsGroupSettable = true,
                    //    DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                    //    //DefaultValue = null,
                    //};
                    //firstProperty.Save();

                throw new NotImplementedException();

                // RETURN: SUCCESS
                //return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageValueSettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                    //var firstPropertySettings = environment.Properties[PROPID_First].Settings as SimplePropertySettings;
                    //var secondPropertySettings = environment.Properties[PROPID_Second].Settings as CollectionPropertySettings;

                // STEP 2: Create new objects
                    // TODO: Implement this

                throw new NotImplementedException();

                // RETURN: SUCCESS
                //return OperationResult.Success | OperationResult.DataChanged;
            }

            #endregion // Entity Storage Initialisation


            #endregion // EntityType Implementation
        }

        #endregion // Entity Type Definition

    }
}
