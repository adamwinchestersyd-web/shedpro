using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using ForeSite.CMF.Entities.Inventory.SupplierParts;
using ForeSite.CMF.Entities.Projects;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Entities.Contact;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.DataTypes;
using Resolv.CMF.Schema.RSCMFV1;
using Resolv.CMF.Storage;
using Resolv.Extensions.System.Collections;

namespace ForeSite.CMF.Entities.Quotations
{
    public class Quotation : ProjectResource
    {
        internal const string C_PROPNAME_ContractNumber = "Quotation.ContractNumber";
        internal const string C_PROPNAME_Date = "Quotation.Date";
        internal const string C_PROPNAME_ExpiryDate = "Quotation.ExpiryDate";

        internal const string C_PROPNAME_Subject = "Quotation.Subject";     // Link to the building that the quotation is for

        internal const string C_PROPNAME_ContentGroupMap = "QuotationOptions.ContentGroupMap";

        internal const string C_PROPNAME_IsPublished = "Quotation.IsPublished";

        internal const string C_PROPNAME_Content = "Quotation.Content";

        //        public static readonly string PROPNAME_ItemsCategoryMap = C_PROPNAME_ItemsCategoryMap;
        //        public static readonly Guid PROPID_ItemsCategoryMap = new Guid("9C19005A-FAA3-4B89-B6F8-49F3C8D85B4E");


        private bool _amountIsValid;



        public static Quotation InitializeQuotation(BuildingDesignResource subject)
        {
            // STEP 1: Check arguments
                if (subject == null)
                {
                    throw new ArgumentNullException("subject");
                }

            // STEP 2: Determine parent project and organisation that "owns" the 
            //         building design
                CMFEnvironment environment = subject.Environment;
                Project project = subject.Parent;
                Organization organization = (project != null)
                                       ? project.Domain as Organization
                                       : subject.Building != null
                                            ? subject.Building.Domain as Organization
                                            : null;

            //this.Quotation = new Quotation(this) { InitialState = ObjectInitState.Virtual, PriceIsValid = false };
                Quotation result = new Quotation(environment) { InitialState = ObjectInitState.New };
                if (organization != null)
                {
                    result.Domain = organization;
                }
                result.InitializeContractNumber();
                result.InitializeDates();
                result.Subject = subject;


            // RETURN: Quotation linked to specified design resource
            return result;
        }




        public Quotation(CMFEnvironment environment, EntityInitArgs args = null)
            : base(environment, Domain.RootDomainId, EntityType.CMF_CLASSNAME, args)
        {

        }


        #region CMF Properties

        public string ContractNumber //Convenience wrapper
        {
            get { return GetSimplePropertyValue(C_PROPNAME_ContractNumber, loadUnloaded: true, resolveInheritedValues: true, nullValue: (string)""); }
            set { SetSimplePropertyValue(C_PROPNAME_ContractNumber, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public DateTime? Date
        {
            get { return this.GetSimpleDatePropertyValue(C_PROPNAME_Date, includeTime: false, storeUtc: false, loadUnloaded: true, resolveInheritedValues: true); }
            set { this.SetSimpleDatePropertyValue(C_PROPNAME_Date, value, includeTime: false, storeUtc: false); }
        }

        public string DateFormatted
        {
            get { return this.Date != null ? this.Date.Value.ToString("d-MMM-yyyy") : ""; }
        }

        public DateTime? ExpiryDate
        {
            get { return this.GetSimpleDatePropertyValue(C_PROPNAME_ExpiryDate, includeTime: false, storeUtc: false, loadUnloaded: true, resolveInheritedValues: true); }
            set { this.SetSimpleDatePropertyValue(C_PROPNAME_ExpiryDate, value, includeTime: false, storeUtc: false); }
        }

        public string ExpiryDateFormatted
        {
            get { return this.ExpiryDate != null ? this.ExpiryDate.Value.ToString("d-MMM-yyyy") : ""; }
        }


        public bool IsPublished //Convenience wrapper
        {
            get { return GetSimplePropertyValue(C_PROPNAME_IsPublished, loadUnloaded: true, resolveInheritedValues: true, nullValue: false); }
            set { SetSimplePropertyValue(C_PROPNAME_IsPublished, value, PropertySetArgs.SystemSpecifiedValue); }
        }


        public BuildingDesignResource Subject //Convenience wrapper
        {
            get { return GetSimplePropertyValue(C_PROPNAME_Subject, loadUnloaded: true, resolveInheritedValues: true, nullValue:(BuildingDesignResource)null); }
            set { SetSimplePropertyValue(C_PROPNAME_Subject, value, PropertySetArgs.SystemSpecifiedValue); }
        }


        public AssociativeCollectionPropertyValue ContentGroupMap
        {
            get { return this.GetPropertyValue<AssociativeCollectionPropertyValue>(C_PROPNAME_ContentGroupMap, loadUnloaded: true, resolveInheritedValues: true); } 
        }

        public OrderedChildEntityPropertyValue Content //Convenience wrapper
        {
            get { return (OrderedChildEntityPropertyValue)GetPropertyValue(C_PROPNAME_Content, loadUnloaded: true, resolveInheritedValues: true); }
            //set { SetPropertyValue(C_PROPNAME_Content, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        #endregion // CMF Properties




        protected override void OnEntityPropertyChanged(EntityPropertyChangedArgs e)
        {
            base.OnEntityPropertyChanged(e);

            switch (e.Property.Name)
            {
                case C_PROPNAME_Date:
                case C_PROPNAME_ExpiryDate:
                case C_PROPNAME_Subject:
                case C_PROPNAME_ContractNumber:
                    // Refresh Title automatically
                    this.Title = this.GetTitle();
                    break;

                case C_PROPNAME_Content:
                    this.DoRefreshContentDomain();
                    break;

                default:
                    if (e.Property.Name.Equals(Resolv.CMF.Entities.EntityType.PROPNAME_Domain))
                    {
                        this.DoRefreshContentDomain();
                    }
                    break;
            }
        }


        protected void DoRefreshContentDomain()
        {
            foreach (var item in this.Content.GetValuesAs<QuotationLineItem>())
            {
                item.Domain = this.Domain;
            }
        }




        /// <summary>
        /// Returns the project that this quotation relates to (via the "subject" 
        /// of the quotation: a resource in this project)
        /// </summary>
        public Project Project
        {
            get
            {
                if (this.Subject == null)
                    return null;

                return this.Subject.Parent;
            }
        }

        /// <summary>
        /// Generates a unique contract number and applies it to this quotation
        /// </summary>
        public void InitializeContractNumber()
        {
            string contractNumber = "";

            var project = this.Project;
            if (project != null)
            {
                // Ensure project is properly loaded in this environment
                if (project.Resources.Count == 0)
                {
                    project.RefreshAllProperties();
                }

                // Get number of quotes
                int quoteCount = project.GetResourceCount(this.Environment.Classes[Quotation.EntityType.CMF_CLASSID]);
                quoteCount++;

                contractNumber = String.Concat(project.Code, "-", quoteCount.ToString(CultureInfo.InvariantCulture));
            }

            this.ContractNumber = contractNumber;
        }


        /// <summary>
        /// Sets the date and expiry date of this quotation based on the current date.
        /// </summary>
        public void InitializeDates()
        {
            this.Date = DateTime.Now;
            this.ExpiryDate = DateTime.Now.AddDays(30);
        }

        public void ClearLineItemAmounts(bool clearCustomItems = false)
        {
            foreach (QuotationLineItem item in this.Content.GetValuesEntitiesAs<QuotationLineItem>())
            {
                if (!clearCustomItems && item.IsCustom)
                    continue;

                item.AmountCents = 0;
                item.AdjustmentCents = 0;
            }
        }


        public void MergeLineItems(IEnumerable<QuotationLineItem> items, bool mergeCustomItems = false)
        {
            foreach (QuotationLineItem mergeItem in items)
            {
                QuotationLineItem existingItem;
                if (this.TryGetLineItem(mergeItem.Item, out existingItem))
                {
                    if (mergeCustomItems || !existingItem.IsCustom)
                    {
                        // Keep the description from the existing item, but increment the amount 
                        // and apply tax information from the new item
                        existingItem.AmountCents += mergeItem.AmountCents;
                        existingItem.AdjustmentCents += mergeItem.AdjustmentCents;
                        existingItem.TaxCode = mergeItem.TaxCode;
                        existingItem.TaxPercent = mergeItem.TaxPercent;
                    }
                    else
                    {
                        // Item already exists, but we are not allowed to merge into a custom 
                        // line item. Modify the new line item's item code and append it as a 
                        // new line.
                        mergeItem.Item = this.GetUniqueLineItemName(mergeItem.Item);
                        this.Content.AppendValue(mergeItem, PropertySetArgs.SystemSpecifiedValue);
                    }
                }
                else
                {
                    // Item is new to this quotation
                    this.Content.AppendValue(mergeItem, PropertySetArgs.SystemSpecifiedValue);
                }
            }
        }


        public string GetUniqueLineItemName(string name)
        {
            // STEP 1: Get a list of all item names
                string[] itemNames = this.LineItemNames;

            // STEP 2: Get unique name
                return UniqueNames.GetUniqueName(name, itemNames, "{0}-{1}", 255);
        }


        public string[] LineItemNames
        {
            get
            {
                string[] result = new string[this.Content.Count];
                for (int i = 0; i < this.Content.Count; i++)
                {
                    QuotationLineItem item = this.Content.GetValueAs<QuotationLineItem>(i);
                    result[i] = item.Item;
                }

                return result;
            }
        }


        /// <summary>
        /// Gets the specified line item from the quote Content collection
        /// </summary>
        /// <param name="itemName"></param>
        /// <returns></returns>
        public QuotationLineItem GetLineItem(string itemName)
        {
            QuotationLineItem result;
            this.TryGetLineItem(itemName, out result);

            return result;
        }


        /// <summary>
        /// Gets the specified line item from the quote Content collection. Returns TRUE if an item is found
        /// </summary>
        /// <param name="itemName"></param>
        /// <param name="result"></param>
        /// <returns></returns>
        public bool TryGetLineItem(string itemName, out QuotationLineItem result)
        {
            if (String.IsNullOrEmpty(itemName))
                throw new ArgumentNullException("itemName", "Quotation.TryGetLineItem requires an item name");

            foreach (QuotationLineItem item in this.Content.GetValuesEntitiesAs<QuotationLineItem>())
            {
                if (String.Equals(item.Item, itemName))
                {
                    result = item;
                    return true;
                }
            }

            result = null;
            return false;
        }


        protected string GetTitle()
        {
            string expiryDateLabel = this.ExpiryDate.HasValue 
                ? String.Format(" (expires {0:d-MMM-yyyy})", this.ExpiryDate.Value) 
                : "";

            string contractNumberLabel = !String.IsNullOrEmpty(this.ContractNumber) 
                ? String.Concat(" (", this.ContractNumber, ")")
                : "";

            string subjectLabel = this.Subject != null
                ? String.Concat("Quotation for \"", this.Subject.Title, "\"")
                : "Untitled Quotation";

            return String.Concat(subjectLabel, contractNumberLabel, expiryDateLabel);
        }


        public IList<QuotationLineItem> ContentEffectiveList
        {
            get
            {
                return this.Content.GetValuesEntitiesAs<QuotationLineItem>().Where(item => !item.IsExcluded).ToArray();
            }
        }


        public IList<QuotationLineItem> ContentList
        {
            get
            {
                return this.Content.ToArray<QuotationLineItem>();
            }
        }


        public string Footnotes
        {
            get
            {
                Organization org = this.Domain as Organization;
                if (org != null)
                    return org.QuotationTermsEffective;

                return "";
            }
        }

        public decimal TotalAmount
        {
            get
            {
                decimal result = 0;
                foreach (QuotationLineItem item in this.Content.GetValuesEntitiesAs<QuotationLineItem>())
                {
                    if (item.IsExcluded)
                        continue;

                    result += Convert.ToDecimal(item.TotalAmount);
                }

                return result;
            }
        }

        public string TotalAmountFormatted
        {
            get { return this.TotalAmount.ToString("C0"); }
        }



        public decimal TotalTaxAmount
        {
            get
            {
                decimal result = 0;
                foreach (QuotationLineItem item in this.Content.GetValuesEntitiesAs<QuotationLineItem>())
                {
                    if (item.IsExcluded)
                        continue;

                    result += Convert.ToDecimal(item.TaxAmount);
                }

                return result;
            }
        }
        public string TotalTaxAmountFormatted
        {
            get { return this.TotalTaxAmount.ToString("C0"); }
        }





        public bool AmountIsValid
        {
            get { return _amountIsValid; }
            set
            {
                _amountIsValid = value;
            }
        }


        #region Entity Type Definition

        public new class EntityType : EntityTypeBase
        {
            #region CMF Constants

            public static readonly string CMF_SCHEMANAME = "ForeSite.Quotation";
            public static readonly Guid CMF_SCHEMAID = new Guid("28B76585-115A-47D0-912E-F040D40F37FD");

            public static readonly string CMF_CLASSNAME = "ForeSite.Quotation";
            public static readonly Guid CMF_CLASSID = new Guid("B918B200-60BD-4260-A50F-AEC2DBFCFC9A");


            public static readonly string PROPNAME_ContractNumber = C_PROPNAME_ContractNumber;
            public static readonly Guid PROPID_ContractNumber = new Guid("A798DE49-8141-4B22-BA20-1875E9EC5DF6");

            public static readonly string PROPNAME_Date = C_PROPNAME_Date;
            public static readonly Guid PROPID_Date = new Guid("7E246995-C778-4E8A-BD0E-58E115D1A04F");

            public static readonly string PROPNAME_Subject = C_PROPNAME_Subject;
            public static readonly Guid PROPID_Subject = new Guid("AF231235-3089-40BA-81D8-BA3EBFB86AEB");

            public static readonly string PROPNAME_ExpiryDate = C_PROPNAME_ExpiryDate;
            public static readonly Guid PROPID_ExpiryDate = new Guid("12076E92-6113-489F-B834-BBE80AF9A9D7");

            public static readonly string PROPNAME_ContentGroupMap = C_PROPNAME_ContentGroupMap;
            public static readonly Guid PROPID_ContentGroupMap = new Guid("9D23C1FD-2883-4239-8405-A6DCB494F1DA");

            public static readonly string PROPNAME_IsPublished = C_PROPNAME_IsPublished;
            public static readonly Guid PROPID_IsPublished = new Guid("036C53EF-5B08-475B-A490-A363DD8D508C");

            public static readonly string PROPNAME_Content = C_PROPNAME_Content;
            public static readonly Guid PROPID_Content = new Guid("4FE2FFEC-8544-4B07-AE02-CAFA8658D5BD");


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
                return new Quotation(environment, args);
            }

            protected override void DoRegisterVirtualPropertiesSettings(Class entityClass)
            {
                CMFEnvironment environment = entityClass.Environment;

                // TODO: Remove this once CMF is updated
                Property contentProperty = environment.Properties[PROPID_Content];
                    //contentProperty.CollectionIndexLinkedPropertyName = XXX;
                    contentProperty.CollectionParentLinkedPropertyName = QuotationLineItem.EntityType.PROPNAME_Parent;
            }


            #region Entity Storage Initialisation

            protected override OperationResult DoInitializeStorageProperties(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies

                // STEP 2: Create new objects
                    new Property(environment)
                    {
                        Id = PROPID_ContractNumber,
                        Domain = environment.Root,
                        Name = PROPNAME_ContractNumber,
                        InitialState = ObjectInitState.New,

                        Type = PropertyTypes.Simple,
                        ValueType = ValueTypes.String,
                        StorageType = PropertyStorageType.CMFStorage

                    }.Save();

                    new Property(environment)
                    {
                        Id = PROPID_Subject,
                        Domain = environment.Root,
                        Name = PROPNAME_Subject,
                        InitialState = ObjectInitState.New,

                        Type = PropertyTypes.Simple,
                        ValueType = ValueTypes.EntityBackpointer,
                        StorageType = PropertyStorageType.CMFStorage

                    }.Save();

                    new Property(environment)
                    {
                        Id = PROPID_Date,
                        Domain = environment.Root,
                        Name = PROPNAME_Date,
                        InitialState = ObjectInitState.New,

                        Type = PropertyTypes.Simple,
                        ValueType = ValueTypes.String,
                        StorageType = PropertyStorageType.CMFStorage

                    }.Save();



                    new Property(environment)
                    {
                        Id = PROPID_ExpiryDate,
                        Domain = environment.Root,
                        Name = PROPNAME_ExpiryDate,
                        InitialState = ObjectInitState.New,

                        Type = PropertyTypes.Simple,
                        ValueType = ValueTypes.String,
                        StorageType = PropertyStorageType.CMFStorage

                    }.Save();

                    new Property(environment)
                    {
                        Id = PROPID_IsPublished,
                        Domain = environment.Root,
                        Name = PROPNAME_IsPublished,
                        InitialState = ObjectInitState.New,

                        Type = PropertyTypes.Simple,
                        ValueType = ValueTypes.Boolean,
                        StorageType = PropertyStorageType.CMFStorage

                    }.Save();

                    new Property(environment)
                    {
                        Id = PROPID_ContentGroupMap,
                        Domain = environment.Root,
                        Name = PROPNAME_ContentGroupMap,
                        InitialState = ObjectInitState.New,

                        Type = PropertyTypes.AssociativeCollection,
                        ValueType = ValueTypes.String,
                        StorageType = PropertyStorageType.CMFStorage

                    }.Save();

                    new Property(environment)
                    {
                        Id = PROPID_Content,
                        Domain = environment.Root,
                        Name = PROPNAME_Content,
                        InitialState = ObjectInitState.New,

                        Type = PropertyTypes.OrderedChildEntity,
                        ValueType = ValueTypes.EntityChild,
                        StorageType = PropertyStorageType.CMFStorage

                    }.Save();


                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageSchemata(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                    //var firstProperty = environment.Properties[PROPID_First];
                    //var secondProperty = environment.Properties[PROPID_Second];

                // STEP 2: Create new objects
                    new Schema(environment)
                    {
                        Id = CMF_SCHEMAID,
                        Domain = environment.Root,
                        Name = CMF_SCHEMANAME,
                        InitialState = ObjectInitState.New,

                        Title = "Quotation",
                        Description = "Quotation document properties",

                        PropertiesList = new[] 
                            {
                                environment.Properties[PROPID_ContractNumber],
                                environment.Properties[PROPID_Subject],
                                environment.Properties[PROPID_Date],
                                environment.Properties[PROPID_ExpiryDate],

                                environment.Properties[PROPID_IsPublished],

                                environment.Properties[PROPID_ContentGroupMap],

                                environment.Properties[PROPID_Content],

                            }
                    }.Save();

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageClasses(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                    //var firstSchema = environment.Schemata[CMF_SCHEMAID_First];
                    //var secondSchema = environment.Schemata[CMF_SCHEMAID_Second];

                // STEP 2: Create new objects
                    new Class(environment)
                    {
                        Id = CMF_CLASSID,
                        Domain = environment.Root,
                        Name = CMF_CLASSNAME,
                        InitialState = ObjectInitState.New,

                        BaseId = ProjectResource.EntityType.CMF_CLASSID,

                        Title = "Quotation",
                        Description = "Quotation document, containing a list of line items",
                        EntityTypeClass = typeof(Quotation.EntityType),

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
                // STEP 1: Get references to dependencies
                    //var firstProperty= environment.Properties[PROPID_Property1];
                    //var secondProperty= environment.Properties[PROPID_Property2];

                // STEP 2: Create new objects
                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_ContractNumber,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Contract Number",
                            Description = "A unique identifier for this quotation and a contract (if accepted)",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = false,
                            DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                            //DefaultValue = null,
                        }
                    );

                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_Subject,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Subject",
                            Description = "Sepcifies which item (such as a building design) the quote is for",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                            DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                            //DefaultValue = null,
                        }
                    );

                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_Date,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Quotation Date",
                            Description = "Date this quotation was generated",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = false,
                            DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                            //DefaultValue = null,
                        }
                    );
                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_ExpiryDate,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Expiry Date",
                            Description = "Date this quotation is valid until. If not accepted by this date, then the quotation will be considered void.",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = false,
                            DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                            //DefaultValue = null,
                        }
                    );


                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_IsPublished,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Is Published?",
                            Description = "True if this quotation has been sent to the customer, and is therefore no longer editable.",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = false,
                            DisplaySuggestion = PropertyDisplaySuggestion.Checkbox,
                            //DefaultValue = null,
                        }
                    );


                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_ContentGroupMap,
                        new CollectionPropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Content Group Map",
                            Description = "Specifies how content items will be grouped for sub-totalling. Each item name (included as a key) is mapped to a group name. As items are added to the quotation their groups will be set accordingly",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = false,
                            DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                            MinimumItems = 0
                            //DefaultValue = null,
                        }
                    );


                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_Content,
                        new CollectionPropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Content",
                            Description = "List of line items, forming the body of the quotation",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = false,
                            DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                            MinimumItems = 0
                            //DefaultValue = null,
                        }
                    );


                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageValueSettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                    //var firstPropertySettings = environment.Properties[PROPID_First].Settings as SimplePropertySettings;
                    //var secondPropertySettings = environment.Properties[PROPID_Second].Settings as CollectionPropertySettings;

                // STEP 2: Create new objects
                    ValueSettings.SetDefaultValueSettings(
                        PROPID_ContractNumber,
                        new StringValueSettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            MinimumLength = 0,
                            MaximumLength = 32,
                            IsOptional = true,
                            AcceptsReturn = false
                        }
                    );

                    ValueSettings.SetDefaultValueSettings(
                        PROPID_Subject,
                        new EntityValueSettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            IsOptional = true,
                            AllowedClassName = BuildingDesignResource.EntityType.CMF_ClassName,
                        }
                    );

                    ValueSettings.SetDefaultValueSettings(
                        PROPID_Date,
                        new StringValueSettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            MinimumLength = 0,
                            MaximumLength = 12,
                            IsOptional = true,
                            AcceptsReturn = false
                        }
                    );


                    ValueSettings.SetDefaultValueSettings(
                        PROPID_ExpiryDate,
                        new StringValueSettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            MinimumLength = 0,
                            MaximumLength = 12,
                            IsOptional = true,
                            AcceptsReturn = false
                        }
                    );

                    ValueSettings.SetDefaultValueSettings(
                        PROPID_IsPublished,
                        new BooleanValueSettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            IsOptional = false,
                            DefaultValueNative = false
                        }
                    );


                    ValueSettings.SetDefaultValueSettings(
                        PROPID_ContentGroupMap,
                        new StringValueSettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            MinimumLength = 0,
                            MaximumLength = 64,
                            IsOptional = true,
                            AcceptsReturn = false
                        }
                    );


                    ValueSettings.SetDefaultValueSettings(
                        PROPID_Content,
                        new EntityValueSettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            IsOptional = true,
                            AllowedClassName = QuotationLineItem.EntityType.CMF_CLASSNAME
                        }
                    );

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            #endregion // Entity Storage Initialisation


            #endregion // EntityType Implementation
        }

        #endregion // Entity Type Definition

    }
}
