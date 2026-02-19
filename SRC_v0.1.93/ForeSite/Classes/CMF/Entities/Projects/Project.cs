using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Entities.Contact;
using Resolv.CMF.Entities.Location;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.RSCMFV1;
using Resolv.CMF.Schema.ValueTypes;
using Resolv.CMF.Storage;
using Resolv.Extensions.System;

namespace ForeSite.CMF.Entities.Projects
{
    public enum ProjectStatus : int
    {
        [Description("--")]
        UNDEFINED = 0x0,

        [Description("New Project")]
        New = 0x10,

        [Description("1: Awaiting Client Quote Approval")]
        AwaitingClientQuoteApproval = 0x20,

        [Description("2: Awaiting Council Approval")]
        AwaitingCouncilApproval = 0x40,

        [Description("3: Awaiting Material Delivery Approval")]
        AwaitingMaterialDelivery = 0x80,        // Downpayment received, awaiting start of construction

        [Description("4: In Construction")]
        InConstruction = 0x100,                  // Construction Commenced

        [Description("5: Construction Complete, Awaiting Final Payment")]
        AwaitingFinalPayment = 0x200,            // Construction Complete

        [Description("Finalised: Fully Complete and Paid")]
        Complete = 0x40000000                    // Project Finalised
    }


    public class Project : TitledEntity
    {
        #region Instance Members

        #region Field Declarations

        private OrderedChildEntityPropertyValue _resources;

        #endregion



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
        public Project(CMFEnvironment environment, EntityInitArgs args = null) 
            : base(environment, environment.Root.Id, EntityType.CMF_CLASSNAME, args)
        {
        }

        #endregion // Constructors



        protected override OperationResult DoInitializeNew(CMFObjectInitArgs args)
        {
            var result = base.DoInitializeNew(args);
            if (!result.IsSuccess())
                return result;

            //_resources = new OrderedChildEntityPropertyValue(this, this.Environment.Properties[EntityType.PROPID_Resources]);
            //Hook up events here if necessary

            // STEP 2: Initialise properties to defaults
                this.Status = ProjectStatus.New;
            
            // RETURN: Success
            return result | OperationResult.DataChanged;
        }

        public int GetResourceCount(Class resourceClass)
        {
            int count = 0;
            foreach (Entity resource in Resources.GetValuesEntitiesAs<Entity>())
            {
                if (resource.Class.Equals(resourceClass))
                    count++;
            }

            return count;
        }

        /// <summary>
        /// Gets all resources of the specified type in this project
        /// </summary>
        /// <param name="resourceClass"></param>
        /// <returns></returns>
        public IList<ProjectResource> GetResourcesOfType(Class resourceClass)
        {
            List<ProjectResource> result = new List<ProjectResource>(this.Resources.Count);

            foreach (ProjectResource resource in Resources.GetValuesEntitiesAs<ProjectResource>())
            {
                if (resource.Class.Equals(resourceClass))
                {
                    result.Add(resource);
                }
            }

            return result;
        }

        /// <summary>
        /// Returns the first resource of the specified type
        /// </summary>
        /// <param name="resourceClass"></param>
        /// <returns></returns>
        public ProjectResource GetFirstResourceOfType(Class resourceClass)
        {
            return Resources.GetValuesEntitiesAs<ProjectResource>().FirstOrDefault(resource => resource.Class.Equals(resourceClass));
        }




        public Organization Agent
        {
            get { return this.Domain as Organization; }
            set { this.Domain = value; }
        }

        public string AgentDetails
        {
            get { return this.GetAgentDetails(includeAddress: true, includeBuilderLicenseNumber: false, addressFormat: AddressFormat.Full); }
        }
        public string AgentDetailsCompact
        {
            get { return this.GetAgentDetails(includeAddress: true, includeBuilderLicenseNumber: false, addressFormat: AddressFormat.Compact); }
        }
        public string AgentDetailsCompactWithLicense
        {
            get { return this.GetAgentDetails(includeAddress: true, includeBuilderLicenseNumber: true, addressFormat: AddressFormat.Compact); }
        }
        public string AgentDetailsNoAddress
        {
            get
            {
                return this.GetAgentDetails(includeAddress: false, includeBuilderLicenseNumber: false, addressFormat: AddressFormat.Compact); }
        }


        private string GetAgentDetails(bool includeAddress, bool includeBuilderLicenseNumber, AddressFormat addressFormat, bool fieldsOnSeparateLines = false)
        {
            var agent = this.Agent;
            var agentDetails = (agent != null) ? agent.Details : null;

            if (agentDetails != null)
            {
                string result = String.Concat(
                    agentDetails.Title,
                    global::System.Environment.NewLine,
                    agentDetails.GetContent(useLooseLabels: true, includeAddress: includeAddress, addressFormat: addressFormat, fieldsOnSeparateLines: fieldsOnSeparateLines)
                );

                if (includeBuilderLicenseNumber)
                {
                    result += String.Concat("\r\nLicense No: ", agent.BuilderLicenseNumberEffective);
                }

                return result;
            }

            if (agent != null)
            {
                return agent.Title;
            }

            return "(Unknown Agent)";
        }


        public string LiaisonEffectiveDetails
        {
            get { return Contact.GetContactContent(this.LiaisonEffective, includeEmail: true, includePhoneNumbers: true, includeAddress: true, addressFormat: AddressFormat.Full, nullContactTitle: "(No Customer or Customer Liaison Selected)", fieldsOnSeparateLines:true); }
        }
        public string LiaisonEffectiveDetailsCompact
        {
            get { return Contact.GetContactContent(this.LiaisonEffective, includeEmail: true, includePhoneNumbers: true, includeAddress: true, addressFormat: AddressFormat.Compact, nullContactTitle: "(No Customer or Customer Liaison Selected)", fieldsOnSeparateLines: true); }
        }
        public string LiaisonEffectiveDetailsNoAddress
        {
            get { return Contact.GetContactContent(this.LiaisonEffective, includeEmail: true, includePhoneNumbers: true, includeAddress: false, addressFormat: AddressFormat.Compact, nullContactTitle: "(No Customer or Customer Liaison Selected)", fieldsOnSeparateLines: true); }
        }


        public string CustomerDetails
        {
            get { return Contact.GetContactContent(this.Customer, includeEmail: false, includePhoneNumbers: false, includeAddress: true, addressFormat: AddressFormat.Full, nullContactTitle: "(No Customer Selected)"); }
        }
        public string CustomerDetailsCompact
        {
            get { return Contact.GetContactContent(this.Customer, includeEmail: false, includePhoneNumbers: false, includeAddress: true, addressFormat: AddressFormat.Compact, nullContactTitle: "(No Customer Selected)"); }
        }
        public string CustomerDetailsNoAddress
        {
            get { return Contact.GetContactContent(this.Customer, includeEmail: false, includePhoneNumbers: false, includeAddress: false, addressFormat: AddressFormat.Compact, nullContactTitle: "(No Customer Selected)"); }
        }


        public string StaffDetails
        {
            get { return Contact.GetContactContent(this.Staff, includeEmail: true, includePhoneNumbers: true, includeAddress: true, addressFormat: AddressFormat.Full, nullContactTitle: "(No Staff Member Selected)"); }
        }
        public string StaffDetailsCompact
        {
            get { return Contact.GetContactContent(this.Staff, includeEmail: true, includePhoneNumbers: true, includeAddress: true, addressFormat: AddressFormat.Compact, nullContactTitle: "(No Staff Member Selected)"); }
        }
        public string StaffDetailsNoAddress
        {
            get { return Contact.GetContactContent(this.Staff, includeEmail:true, includePhoneNumbers: true, includeAddress: false, addressFormat: AddressFormat.Compact, nullContactTitle: "(No Staff Member Selected)"); }
        }







        #region CMF Properties

        public string Code
        {
            get { return GetSimplePropertyValue<string>(EntityType.PROPNAME_Code, "", true); }
            set { SetSimplePropertyValue(EntityType.PROPNAME_Code, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        /// <summary>
        /// Gets or sets the underlying project Title
        /// </summary>
        public string Label
        {
            get { return base.Title; }
            set { base.Title = value; }
        }

        public override string Title
        {
            get
            {
                return string.Format("{0} \"{1}\"", this.Code, base.Title);
            }
            set
            {
                base.Title = value;
            }
        }


        public override string Description
        {
            get
            {
                string tmp = base.Description;
                if (!String.IsNullOrEmpty(tmp))
                    return tmp;


                // Auto Generate a description
                StringBuilder resultBuilder = new StringBuilder();



                tmp = (this.Customer != null) ? this.Customer.Title : null;
                if (!String.IsNullOrEmpty(tmp))
                {
                    if (resultBuilder.Length > 0)
                        resultBuilder.Append("\r\n");

                    resultBuilder.Append(tmp);
                }

                tmp = (this.Domain != null) ? this.Domain.Title : "(not specified)";
                if (resultBuilder.Length > 0)
                    resultBuilder.Append(", ");

                resultBuilder.Append("agent:");
                resultBuilder.Append(tmp);


                tmp = (this.Staff != null) ? this.Staff.Title : null;
                if (!String.IsNullOrEmpty(tmp))
                {
                    if (resultBuilder.Length > 0)
                        resultBuilder.Append(", ");

                    resultBuilder.Append("salesperson:");
                    resultBuilder.Append(tmp);                    
                }

                tmp = (this.Address != null) ? this.Address.ContentSingleLine : null;
                if (!String.IsNullOrEmpty(tmp))
                {
                    if (resultBuilder.Length > 0)
                        resultBuilder.Append("\r\n");

                    resultBuilder.Append(tmp);
                }

                return resultBuilder.ToString();
            }
            set
            {
                base.Description = value;
            }
        }





        public ProjectStatus Status
        {
            get { return GetSimplePropertyValue<ProjectStatus>(EntityType.PROPNAME_Status, ProjectStatus.New, true); }
            set { SetSimplePropertyValue(EntityType.PROPNAME_Status, value, PropertySetArgs.SystemSpecifiedValue); }
        }


        public OrderedChildEntityPropertyValue Resources
        {
            get { return GetPropertyValue<OrderedChildEntityPropertyValue>(EntityType.PROPNAME_Resources, loadUnloaded: true, resolveInheritedValues: true); }
            protected set { SetPropertyValue(EntityType.PROPNAME_Resources, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public Contact Customer
        {
            get { return GetSimplePropertyValue<Contact>(EntityType.PROPNAME_Customer, null, true); }
            set { SetSimplePropertyValue(EntityType.PROPNAME_Customer, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public Contact Liaison
        {
            get { return GetSimplePropertyValue<Contact>(EntityType.PROPNAME_CustomerLiaison, null, true); }
            set { SetSimplePropertyValue(EntityType.PROPNAME_CustomerLiaison, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public Contact LiaisonEffective
        {
            get { return this.Liaison ?? this.Customer; }
        }

        public Contact Staff
        {
            get { return GetSimplePropertyValue<Contact>(EntityType.PROPNAME_Staff, null, true); }
            set { SetSimplePropertyValue(EntityType.PROPNAME_Staff, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public Address Address
        {
            get { return GetSimplePropertyValue<Address>(EntityType.PROPNAME_Address, null, true); }
            set { SetSimplePropertyValue(EntityType.PROPNAME_Address, value, PropertySetArgs.SystemSpecifiedValue); }
        }





        protected override bool DoTrySetClrPropertyValue(string clrPropertyName, object value)
        {
            switch (clrPropertyName)
            {
                case "Resources":
                    this.Resources = (OrderedChildEntityPropertyValue)value;
                    return true;

                default:
                    return base.DoTrySetClrPropertyValue(clrPropertyName, value);
            }
        }

        #endregion

        #endregion // Instance Members


        #region Entity Type Definition

        public new class EntityType : EntityTypeBase
        {
            #region CMF Constants

            public const string CMF_CLASSNAME = "ForeSite.Project";
            public static readonly Guid CMF_CLASSID = new Guid("21468F62-913A-4AA8-9239-19E6437E58BC");
            public static readonly Guid CMF_SCHEMAID = new Guid("420D489D-23A9-4963-BB82-1EB4EF689F85");


            public const string PROPNAME_Address = "ForeSite.Project.Address";
            public static readonly Guid PROPID_Address = new Guid("7EB5D71F-FD7F-410C-9991-ED1134E8C70D");

            public const string PROPNAME_Code = "ForeSite.Project.Code";
            public static readonly Guid PROPID_Code = new Guid("066CF392-645B-470F-B770-843455663096");

            public const string PROPNAME_Status = "ForeSite.Project.Status";
            public static readonly Guid PROPID_Status = new Guid("C6FDE3FB-5B99-4D78-9B47-904C1DA639DE");

            public const string PROPNAME_Customer = "ForeSite.Project.Customer";
            public static readonly Guid PROPID_Customer = new Guid("43412ED7-AFB6-401E-9154-15B729350F8D");

            public const string PROPNAME_CustomerLiaison = "ForeSite.Project.Liaison";
            public static readonly Guid PROPID_CustomerLiaison = new Guid("D15EE027-FA73-4E7A-ADBA-0AA165262278");

            public const string PROPNAME_Staff = "ForeSite.Project.Staff";
            public static readonly Guid PROPID_Staff = new Guid("D3B3CBCE-BBE7-4537-8B57-2C517A7B473A");

            public const string PROPNAME_Resources = "ForeSite.Project.Resources";
            public static readonly Guid PROPID_Resources = new Guid("9276FD7E-2DA5-47D1-9F85-D7C90419990A");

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
                return new Project(environment, args);
            }


            protected override void DoRegisterVirtualPropertiesSettings(Class entityClass)
            {
                // TEMP CODE: The collection parent linked property name will eventually be stored in a PropertySettings object for Child Entity collections.
                    // TODO: Implement proper mechanism in an *ChildCollectionEntityPropertySettings class to capture this
                var resourcesProp = entityClass.Environment.Properties[PROPID_Resources];
                resourcesProp.CollectionParentLinkedPropertyName = ProjectResource.EntityType.PROPNAME_Parent;

                var environment = entityClass.Environment;

                entityClass.RegisterPropertySettings(
                    environment.Properties[PROPID_Domain],
                    new SimplePropertySettings(environment)
                    {
                        InitialState = ObjectInitState.Virtual,
                        Title = "Agent Organisation",
                        Description = "Specifies which agent/reseller \"owns\" this project.",
                        IsUserEditable = true,
                        IsUserVisible = true,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        IsOptional = false,
                        ValueSettings = new EntityValueSettings(environment)
                        {
                            InitialState = ObjectInitState.Virtual,
                            AllowedClassName = Organization.EntityType.CMF_ClassName
                        },
                        DisplaySuggestion = PropertyDisplaySuggestion.ComboBox
                    }
                );

            }


            #region Entity Storage Initialisation

            protected override OperationResult DoInitializeStorageProperties(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Create new Project Properties
                    new Property(environment)
                    {
                        Id = PROPID_Code,
                        Domain = environment.Root,
                        Name = PROPNAME_Code,
                        InitialState = ObjectInitState.New,

                        Type = SimplePropertyType.Instance,
                        ValueType = ValueTypes.String,
                        StorageType = PropertyStorageType.CMFStorage,
                    }.Save();

                    new Property(environment)
                    {
                        Id = PROPID_Status,
                        Domain = environment.Root,
                        Name = PROPNAME_Status,
                        InitialState = ObjectInitState.New,

                        Type = SimplePropertyType.Instance,
                        ValueType = ValueTypes.Enum,
                        StorageType = PropertyStorageType.CMFStorage,
                    }.Save();


                    new Property(environment)
                    {
                        Id = PROPID_Address,
                        Domain = environment.Root,
                        Name = PROPNAME_Address,
                        InitialState = ObjectInitState.New,

                        Type = SimplePropertyType.Instance,
                        ValueType = ValueTypes.EntityChild,
                        StorageType = PropertyStorageType.CMFStorage,
                    }.Save();


                    new Property(environment)
                    {
                        Id = PROPID_Customer,
                        Domain = environment.Root,
                        Name = PROPNAME_Customer,
                        InitialState = ObjectInitState.New,

                        Type = SimplePropertyType.Instance,
                        ValueType = ValueTypes.EntityLink,
                        StorageType = PropertyStorageType.CMFStorage,
                    }.Save();

                    new Property(environment)
                    {
                        Id = PROPID_CustomerLiaison,
                        Domain = environment.Root,
                        Name = PROPNAME_CustomerLiaison,
                        InitialState = ObjectInitState.New,

                        Type = SimplePropertyType.Instance,
                        ValueType = ValueTypes.EntityLink,
                        StorageType = PropertyStorageType.CMFStorage,
                    }.Save();

                    new Property(environment)
                    {
                        Id = PROPID_Staff,
                        Domain = environment.Root,
                        Name = PROPNAME_Staff,
                        InitialState = ObjectInitState.New,

                        Type = SimplePropertyType.Instance,
                        ValueType = ValueTypes.EntityLink,
                        StorageType = PropertyStorageType.CMFStorage,
                    }.Save();


                    new Property(environment)
                    {
                        Id = PROPID_Resources,
                        Domain = environment.Root,
                        Name = PROPNAME_Resources,
                        InitialState = ObjectInitState.New,

                        Type = OrderedChildEntityPropertyType.Instance,
                        ValueType = ValueTypes.EntityChild,
                        StorageType = PropertyStorageType.CMFStorage,
                    }.Save();


                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageSchemata(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Create new objects
                    new Schema(environment)
                    {
                        Id = CMF_SCHEMAID,
                        Domain = environment.Root,
                        Name = CMF_CLASSNAME,
                        InitialState = ObjectInitState.New,

                        Title = "Project",
                        Description = "ForeSite project properties",

                        PropertiesList = new[] 
                        {
                            environment.Properties[PROPID_Code],
                            environment.Properties[PROPID_Status],

                            environment.Properties[PROPID_Address],

                            environment.Properties[PROPID_Customer],
                            environment.Properties[PROPID_CustomerLiaison],
                            environment.Properties[PROPID_Staff],

                            environment.Properties[PROPID_Resources],
                        }
                    }.Save();


                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageClasses(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Create new objects
                    new Class(environment)
                    {
                        Id = CMF_CLASSID,
                        Domain = environment.Root,
                        Name = CMF_CLASSNAME,
                        InitialState = ObjectInitState.New,

                        BaseId = TitledEntity.EntityType.CMF_CLASSID,

                        Title = "Project",
                        Description = "A project contains all of the information related to the construction of a single building: including customer details, notes, building designs, quotes and supplier orders.",
                        EntityTypeClass = typeof(EntityType),

                        SchemataList = new[]
                        {
                            environment.Schemata[CMF_SCHEMAID],
                        }
                    }.Save(new CMFObjectSaveArgs { Depth = ObjectTreeDepth.AllReferenced });

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStoragePropertySettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Create new objects
                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_Code,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Project Code",
                            Description = "Specify an optional alpha-numeric identifier for the project to aid in finding it later on.",
                            IsUserEditable = true,
                            IsUserVisible = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                            IsOptional = false,
                            ValueSettings = null,
                            DisplaySuggestion = PropertyDisplaySuggestion.Textbox
                        }
                    );

                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_Status,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Project Status",
                            Description = "Records the current progress of the project.",
                            IsUserEditable = true,
                            IsUserVisible = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                            IsOptional = false,
                            ValueSettings = new EnumValueSettings(environment, typeof(ProjectStatus)),
                            DisplaySuggestion = PropertyDisplaySuggestion.Textbox
                        }
                    );


                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_Address,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Site Address",
                            Description = "The building site location",
                            IsUserEditable = true,
                            IsUserVisible = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                            IsOptional = false,
                            ValueSettings = new EntityValueSettings(environment)
                            {
                                InitialState = ObjectInitState.New,
                                AllowedClassName = Address.EntityType.CMF_CLASSNAME
                            },
                            DisplaySuggestion = PropertyDisplaySuggestion.ComboBox
                        }
                    );

                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_Customer,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Customer",
                            Description = "The billing contact for this project",
                            IsUserEditable = true,
                            IsUserVisible = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                            IsOptional = false,
                            ValueSettings = new EntityValueSettings(environment)
                            {
                                InitialState = ObjectInitState.New,
                                AllowedClassName = Contact.EntityType.CMF_CLASSNAME
                            },
                            DisplaySuggestion = PropertyDisplaySuggestion.ComboBox
                        }
                    );

                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_CustomerLiaison,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Customer Liaison",
                            Description = "The customer's representative for this project. In many cases this will be the customer themselves.",
                            IsUserEditable = true,
                            IsUserVisible = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                            IsOptional = false,
                            ValueSettings = new EntityValueSettings(environment)
                            {
                                InitialState = ObjectInitState.New,
                                AllowedClassName = Contact.EntityType.CMF_CLASSNAME
                            },
                            DisplaySuggestion = PropertyDisplaySuggestion.ComboBox
                        }
                    );

                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_Staff,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Staff Liaison",
                            Description = "The staff member assigned to manage this project/account.",
                            IsUserEditable = true,
                            IsUserVisible = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                            IsOptional = false,
                            ValueSettings = new EntityValueSettings(environment)
                            {
                                InitialState = ObjectInitState.New,
                                AllowedClassName = Contact.EntityType.CMF_CLASSNAME
                            },
                            DisplaySuggestion = PropertyDisplaySuggestion.ComboBox
                        }
                    );

                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_Resources,
                        new CollectionPropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Resources",
                            Description = "Resources associated with this project: such as building designs and notes",
                            IsUserEditable = true,
                            IsUserVisible = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                            IsOptional = false,
                            ItemValueSettings = null,
                            DisplaySuggestion = PropertyDisplaySuggestion.ComboBox
                        }
                    );

                    var titlePropertySettings = PropertySettings.SetClassPropertySettingsOverrideAs<SimplePropertySettings>(environment, CMF_CLASSID, TitledEntity.EntityType.PROPID_Title);
                    var titleValueSettings = Converters.CastTo<StringValueSettings>(titlePropertySettings.ValueSettings);
                    titleValueSettings.IsOptional = false;
                    titleValueSettings.MinimumLength = 5;
                    titleValueSettings.MaximumLength = 100;
                    titlePropertySettings.Title = "Project Name";
                    titlePropertySettings.Description = "Enter a descriptive name for the project and include the client name - e.g. \"Joe Bloggs Tractor Shed\"";

                    var cmfClass = environment.Classes[CMF_CLASSID];
                    cmfClass.Save(new CMFObjectSaveArgs() {Depth = ObjectTreeDepth.AllChildren });


                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageValueSettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Create new objects
                    // Settings declared in PropertySettings step (no circular dependencies)
                    ValueSettings.SetDefaultValueSettings(
                        PROPID_Status,
                        new EnumValueSettings(environment, typeof(ProjectStatus))
                    );

                    ValueSettings.SetDefaultValueSettings(
                        PROPID_Resources,
                        new EntityValueSettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            AllowedClassName = ProjectResource.EntityType.CMF_CLASSNAME,
                        }
                    );

                // RETURN: SUCCESS
                //return OperationResult.Success | OperationResult.DataChanged;
                return OperationResult.Success;
            }

            #endregion // Entity Storage Initialisation


            #endregion EntityType Implementation
        }

        #endregion // Entity Type Definition

    }
}
