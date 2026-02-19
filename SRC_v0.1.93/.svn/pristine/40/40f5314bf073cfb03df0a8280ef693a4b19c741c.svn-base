using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ForeSite.CMF.Entities.Inventory.SupplierParts;
using ForeSite.CMF.Entities.Projects;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.RSCMFV1;
using Resolv.CMF.Storage;
using Resolv.CMF.Schema.DataTypes;
using Resolv.CMF.Schema.ValueTypes;
using Resolv.CMF.Storage;
using Resolv.Extensions.System;

namespace ForeSite.CMF.Entities.Quotations
{
    public class QuotationLineItem : Entity
    {
        internal const string C_PROPNAME_Parent = "QuotationLineItem.Parent";

        internal const string C_PROPNAME_Item = "QuotationLineItem.Item";
        internal const string C_PROPNAME_Description = "QuotationLineItem.Description";


        internal const string C_PROPNAME_Amount = "QuotationLineItem.Amount";
        internal const string C_PROPNAME_AdjustmentAmount = "QuotationLineItem.AdjustmentAmount";

        internal const string C_PROPNAME_AmountCents = "QuotationLineItem.AmountCents";
        internal const string C_PROPNAME_AdjustmentCents = "QuotationLineItem.AdjustmentCents";
        internal const string C_PROPNAME_AdjustmentPercent = "QuotationLineItem.AdjustmentPercent";

        internal const string C_PROPNAME_TaxPercent = "QuotationLineItem.TaxPercent";
        internal const string C_PROPNAME_TaxCode = "QuotationLineItem.TaxCode";

        internal const string C_PROPNAME_IsHidden = "QuotationLineItem.IsHidden";
        internal const string C_PROPNAME_IsExcluded = "QuotationLineItem.IsExcluded";
        internal const string C_PROPNAME_GroupName = "QuotationLineItem.GroupName";
        internal const string C_PROPNAME_IsCustom = "QuotationLineItem.IsCustom";



        public QuotationLineItem(CMFEnvironment environment, EntityInitArgs args = null) 
            : base(environment, Domain.RootDomainId, EntityType.CMF_CLASSNAME, args)
        {
            
        }



        #region CMF Properties

        /// <summary>
        /// Gets or sets a reference to the parent Quotation
        /// </summary>
        public Quotation Parent
        {
            get { return GetSimplePropertyValue(C_PROPNAME_Parent, (Quotation)null); }
            set { SetSimplePropertyValue(C_PROPNAME_Parent, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public string Item //Convenience wrapper
        {
            get { return GetSimplePropertyValue(C_PROPNAME_Item, (string)null, loadUnloaded: true, resolveInheritedValues: true); }
            set { SetSimplePropertyValue(C_PROPNAME_Item, value, PropertySetArgs.SystemSpecifiedValue); }
        }
        public string Description //Convenience wrapper
        {
            get { return GetSimplePropertyValue(C_PROPNAME_Description, (string)null, loadUnloaded: true, resolveInheritedValues: true); }
            set { SetSimplePropertyValue(C_PROPNAME_Description, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public int AmountCents //Convenience wrapper
        {
            get { return GetSimplePropertyValue(C_PROPNAME_AmountCents, 0, loadUnloaded: true, resolveInheritedValues: true); }
            set { SetSimplePropertyValue(C_PROPNAME_AmountCents, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public int AdjustmentCents //Convenience wrapper
        {
            get { return GetSimplePropertyValue(C_PROPNAME_AdjustmentCents, 0, loadUnloaded: true, resolveInheritedValues: true); }
            set { SetSimplePropertyValue(C_PROPNAME_AdjustmentCents, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public double? AdjustmentPercent //Convenience wrapper
        {
            get { return GetSimplePropertyValue(C_PROPNAME_AdjustmentPercent, loadUnloaded: true, resolveInheritedValues: true, nullValue: (double?)null); }
            set { SetSimplePropertyValue(C_PROPNAME_AdjustmentPercent, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public double TaxPercent //Convenience wrapper
        {
            get { return GetSimplePropertyValue(C_PROPNAME_TaxPercent, 0.0, loadUnloaded: true, resolveInheritedValues: true); }
            set { SetSimplePropertyValue(C_PROPNAME_TaxPercent, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public string TaxCode //Convenience wrapper
        {
            get { return GetSimplePropertyValue(C_PROPNAME_TaxCode, (string)null, loadUnloaded: true, resolveInheritedValues: true); }
            set { SetSimplePropertyValue(C_PROPNAME_TaxCode, value, PropertySetArgs.SystemSpecifiedValue); }
        }


        public string GroupName //Convenience wrapper
        {
            get { return GetSimplePropertyValue(C_PROPNAME_GroupName, (string)null, loadUnloaded: true, resolveInheritedValues: true); }
            set { SetSimplePropertyValue(C_PROPNAME_GroupName, value, PropertySetArgs.SystemSpecifiedValue); }
        }


        public bool IsExcluded //Convenience wrapper
        {
            get { return GetSimplePropertyValue(C_PROPNAME_IsExcluded, false, loadUnloaded: true, resolveInheritedValues: true); }
            set { SetSimplePropertyValue(C_PROPNAME_IsExcluded, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public bool IsCustom //Convenience wrapper
        {
            get { return GetSimplePropertyValue(C_PROPNAME_IsCustom, false, loadUnloaded: true, resolveInheritedValues: true); }
            set { SetSimplePropertyValue(C_PROPNAME_IsCustom, value, PropertySetArgs.SystemSpecifiedValue); }
        }



        #endregion // CMF Properties


        protected override OperationResult DoValidatePropertyValue(PropertyValue value, ref PropertyValuePolicy policy,
            ref MessageCollection validationMessages)
        {
            // STEP 1: Call on base validation and ABORT on failure
            OperationResult result = base.DoValidatePropertyValue(value, ref policy, ref validationMessages);


            // STEP 2: Perform custom validation
            SimplePropertyValue simplePropertyValue = value as SimplePropertyValue;
            if (result.IsSuccess())
            {
                switch (value.Property.Name)
                {
                    case C_PROPNAME_AdjustmentPercent:
                        // Check that Adjustment is within allowable limits
                        if (simplePropertyValue != null)
                        {
                            double adjustmentPercent = simplePropertyValue.GetValueAs<double>(0.0);

                            Domain domain = this.Domain;
                            if (this.Parent != null && this.Parent.Subject != null && this.Parent.Subject.Domain != null)
                            {
                                domain = this.Parent.Subject.Domain;
                            }

                            DomainPartsCatalog catalog = DomainPartsCatalog.GetDomainPartsCatalogEffective(domain);
                            double maximumDiscountPercent = (catalog != null) 
                                ? Math.Floor(catalog.MaximumDiscount) 
                                : 0.0;

                            if ((adjustmentPercent * -1.0) > maximumDiscountPercent)
                            {
                                string errorMessage = (maximumDiscountPercent == 0.0)
                                    ? "Discounts (negative adjustments) are not allowed. You can only apply surcharges using a positive adjustment."
                                    : String.Format("The maximum allowable discount is {0}%", maximumDiscountPercent);

                                MessageCollection.Append(
                                    ref validationMessages,
                                    MessageType.ValidationError,
                                    errorMessage,
                                    "",
                                    "ERR_OUTOFRANGE"
                                );
                                return OperationResult.Failure | OperationResult.ValidationError;
                            }
                        }
                        break;
                }
            }

            return result;
        }



        #region Derived Properties



        /// <summary>
        /// Gets the tax-exclusive amount chargeable to the customer
        /// </summary>
        public double Amount
        {
            get { return (double)this.AmountCents / 100.0; }
            set { this.AmountCents = (int)(value * 100.0); }
        }

        public string AmountFormatted
        {
            get { return this.Amount.ToString("C0"); }
        }


        /// <summary>
        /// Gets the pre-tax Adjustment amount
        /// </summary>
        public double AdjustmentAmount
        {
            get
            {
                return this.AdjustmentCents / 100.0;
            }
            set { this.AdjustmentCents = (int)(value * 100.0); }
        }

        public string AdjustmentAmountFormatted
        {
            get
            {
                double amount = this.AdjustmentAmount;

                return (amount.IsEQ(0.0, FloatValueType.Instance.PrecisionDefault))
                    ? ""
                    : this.AdjustmentAmount.ToString("C0");
            }
        }



        /// <summary>
        /// Gets the tax-exlusive amount chargeable to the customer (amount +/- adjustment)
        /// </summary>
        public double AdjustedAmount
        {
            get { return this.Amount + this.AdjustmentAmount; }
        }
        public string AdjustedAmountFormatted
        {
            get { return this.AdjustedAmount.ToString("C0"); }
        }




        /// <summary>
        /// Gets the amount of tax charged to the customer
        /// </summary>
        public double TaxAmount
        {
            get { return this.AdjustedAmount * (this.TaxPercent / 100.0); }
        }

        public string TaxAmountFormatted
        {
            get { return this.TaxAmount.ToString("C0"); }
        }


        /// <summary>
        /// Gets the Adjustment amount with tax
        /// </summary>
        public double TotalAdjustmentAmount
        {
            get { return this.AdjustmentAmount * (1.0 + (this.TaxPercent / 100.0)); }
        }

        public string TotalAdjustmentAmountFormatted
        {
            get { return this.TotalAdjustmentAmount.ToString("C0"); }
        }


        /// <summary>
        /// Gets the tax-inclusive amount chargeable to the customer
        /// </summary>
        public double TotalAmount
        {
            get { return this.AdjustedAmount + this.TaxAmount; }
        }

        public string TotalAmountFormatted
        {
            get { return this.TotalAmount.ToString("C0"); }
        }



        #endregion // Derived Properties




        protected override void OnEntityPropertyChanged(EntityPropertyChangedArgs e)
        {
            // STEP 1: Call on base validation
                base.OnEntityPropertyChanged(e);

            // STEP 2: Special case handling
                SimplePropertyChangedArgs eSimple = e as SimplePropertyChangedArgs;

                if (eSimple != null)
                {
                    switch (e.Property.Name)
                    {
                        case C_PROPNAME_AmountCents:
                        case C_PROPNAME_AdjustmentPercent:
                        case C_PROPNAME_IsCustom:
                            this.DoRefreshAdjustmentCents();
                            break;
                    }

                    // Linked Virtual Properties
                    switch (e.Property.Name)
                    {
                        case C_PROPNAME_AmountCents:
                            base.OnEntityPropertyChanged(
                                new SimplePropertyChangedArgs(
                                    entity: e.Entity, 
                                    propertyName: C_PROPNAME_Amount, 
                                    previousValue: eSimple.GetPreviousValueAsDouble(0.0) / 100.0, 
                                    newValue: eSimple.GetNewValueAsDouble(0.0) / 100.0, 
                                    changeType: e.ChangeType, 
                                    flags: e.Flags
                                )
                            );
                            break;

                        case C_PROPNAME_AdjustmentCents:
                            base.OnEntityPropertyChanged(
                                new SimplePropertyChangedArgs(
                                    entity: e.Entity, 
                                    propertyName: C_PROPNAME_AdjustmentAmount, 
                                    previousValue: eSimple.GetPreviousValueAsDouble(0.0) / 100.0, 
                                    newValue: eSimple.GetNewValueAsDouble(0.0) / 100.0, 
                                    changeType: e.ChangeType, 
                                    flags: e.Flags
                                )
                            );
                            break;

                    }

                    
                    // Non-CMF Properties dependent on a single CMF property
                    switch (e.Property.Name)
                    {
                        // Base Amount
                        case C_PROPNAME_AmountCents:
                            this.OnPropertyChanged("AmountFormatted");
                            break;
                        
                        case C_PROPNAME_AdjustmentCents:
                            // Adjustment Amount Total (non CMF Property)
                            this.OnPropertyChanged("AdjustmentAmount");
                            this.OnPropertyChanged("AdjustmentAmountFormatted");
                            break;
                    }

                    // Amount Totals (non CMF properties), dependent on multiple inputs
                    switch (e.Property.Name)
                    {
                        case C_PROPNAME_AmountCents:
                        case C_PROPNAME_AdjustmentCents:
                        case C_PROPNAME_TaxPercent:
                            this.OnPropertyChanged("TaxAmount");
                            this.OnPropertyChanged("TaxAmountFormatted");
                            this.OnPropertyChanged("TotalAdjustmentAmount");
                            this.OnPropertyChanged("TotalAdjustmentAmountFormatted");
                            this.OnPropertyChanged("TotalAmount");
                            this.OnPropertyChanged("TotalAmountFormatted");
                            break;
                    }
            }


        }


        private void DoRefreshAdjustmentCents()
        {
            if (this.AdjustmentPercent == null)
                return;

            if (!this.IsCustom)
                return;         // System generated items apply their own discount amounts

            this.AdjustmentCents = (int)(((double)this.AmountCents) * ((double)(this.AdjustmentPercent.Value)) / 100.0);
        }


        //protected override PropertyValuePolicy DoGetEntityPropertyValuePolicy(Property property, PropertySettings settings)
        //{
        //    PropertyValuePolicy result = base.DoGetEntityPropertyValuePolicy(property, settings);

        //    switch (property.Name)
        //    {
        //        case C_PROPNAME_Amount:
        //            // TODO: Controls should use PropertyValuePolicy to determine whether property is user editable (not property settings as is currently the case)
        //            SimplePropertyValuePolicy resultNative = result as SimplePropertyValuePolicy;


        //    }


        //    return result;
        //}

        #region Entity Type Definition

        public new class EntityType : EntityTypeBase
        {
            #region CMF Constants

            public const string CMF_SCHEMANAME = "ForeSite.QuotationLineItem";
            public static readonly Guid CMF_SCHEMAID = new Guid("AD56615A-9C6A-43EC-927A-88171DE6D724");

            public const string CMF_CLASSNAME = "ForeSite.QuotationLineItem";
            public static readonly Guid CMF_CLASSID = new Guid("0EF3B51E-582C-4FDE-AA61-8B0F3E8EA6AA");


            public static readonly Guid PROPID_Parent = new Guid("56C27D30-60EB-40FE-9B0D-BD1AA4FF3095");
            public static readonly string PROPNAME_Parent = C_PROPNAME_Parent;


            public const string PROPNAME_Item = C_PROPNAME_Item;
            public static readonly Guid PROPID_Item = new Guid("E9B1F604-F451-4EBD-91D1-F1BFD55F99D8");

            public const string PROPNAME_Description = C_PROPNAME_Description;
            public static readonly Guid PROPID_Description = new Guid("1F6B17F5-FE69-4A3E-BE79-6BCBB81E38F3");


            public const string PROPNAME_AmountCents = C_PROPNAME_AmountCents;
            public static readonly Guid PROPID_AmountCents = new Guid("1E194E13-898F-4B3F-9BC0-496823DA7F62");

            public const string PROPNAME_AdjustmentCents = C_PROPNAME_AdjustmentCents;
            public static readonly Guid PROPID_AdjustmentCents = new Guid("FCAFB869-9706-4006-8E84-89A37037FFDB");

            public static readonly string PROPNAME_AdjustmentPercent = C_PROPNAME_AdjustmentPercent;
            public static readonly Guid PROPID_AdjustmentPercent = new Guid("09AB9C08-DD2B-4434-B32D-0BC0BF2AA329");


            public static readonly string PROPNAME_TaxPercent = C_PROPNAME_TaxPercent;
            public static readonly Guid PROPID_TaxPercent = new Guid("165E7EB3-65DC-410D-9F37-C8B0C7B0AEB3");

            public static readonly string PROPNAME_TaxCode = C_PROPNAME_TaxCode;
            public static readonly Guid PROPID_TaxCode = new Guid("02B1FF1E-37BC-4454-A301-073256531AD5");


            public const string PROPNAME_GroupName = C_PROPNAME_GroupName;
            public static readonly Guid PROPID_GroupName = new Guid("C7D2A054-7B9B-42F2-9625-B1EFBBBB0A1F");

            public const string PROPNAME_IsExcluded = C_PROPNAME_IsExcluded;
            public static readonly Guid PROPID_IsExcluded = new Guid("AB176FF5-86EE-44AD-9350-037C3EFFE9CF");

            public const string PROPNAME_IsCustom = C_PROPNAME_IsCustom;
            public static readonly Guid PROPID_IsCustom = new Guid("4BCEFA88-149D-4EEB-8AD3-30A37762FBF4");


            public const string PROPNAME_Amount = C_PROPNAME_Amount;
            public static readonly Guid PROPID_Amount = new Guid("36569E03-6FFE-4F7C-B34A-80FDB7027949");

            public const string PROPNAME_AdjustmentAmount = C_PROPNAME_AdjustmentAmount;
            public static readonly Guid PROPID_AdjustmentAmount = new Guid("6B2D4C67-2556-4C5A-96D8-8D911ACD2B4F");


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
                return new QuotationLineItem(environment, args);
            }


            protected override void DoRegisterVirtualProperties(Class entityClass)
            {
                CMFEnvironment environment = entityClass.Environment;

                entityClass.RegisterVirtualProperty(
                    new Property(environment)
                    {
                        Id = PROPID_Amount,
                        Domain = environment.Root,
                        Name = PROPNAME_Amount,
                        InitialState = ObjectInitState.Virtual,

                        Type = PropertyTypes.Simple,
                        ValueType = ValueTypes.Float,
                        StorageType = PropertyStorageType.CLRStorage,
                        ClrPropertyName = "Amount"
                    }
                );

                entityClass.RegisterVirtualProperty(
                    new Property(environment)
                    {
                        Id = PROPID_AdjustmentAmount,
                        Domain = environment.Root,
                        Name = PROPNAME_AdjustmentAmount,
                        InitialState = ObjectInitState.Virtual,

                        Type = PropertyTypes.Simple,
                        ValueType = ValueTypes.Float,
                        StorageType = PropertyStorageType.CLRStorage,
                        ClrPropertyName = "AdjustmentAmount"
                    }
                );
            }

            protected override void DoRegisterVirtualPropertiesSettings(Class entityClass)
            {
                CMFEnvironment environment = entityClass.Environment;

                // Pattern for setting root Property settings for virtual properties created in this Entity Type
                entityClass.GetProperty(PROPNAME_Amount).Settings =
                    new SimplePropertySettings(environment, new EntityInitArgs(ObjectInitState.Virtual))
                    {
                        Domain = entityClass.Domain,
                        Title = "Amount (ex tax)",
                        Description = "Amount that is billable to the customer, excluding any taxes (such as GST)",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                    };

                entityClass.GetProperty(PROPNAME_AdjustmentAmount).Settings =
                    new SimplePropertySettings(environment, new EntityInitArgs(ObjectInitState.Virtual))
                    {
                        Domain = entityClass.Domain,
                        Title = "Adjustment (ex tax)",
                        Description = "Amount that has been added to, or discounted from the recommended price (in order to reach the ex tax amount)",
                        IsUserVisible = true,
                        IsUserEditable = false,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        DisplaySuggestion = PropertyDisplaySuggestion.Textbox
                    };
            }

            #region Entity Storage Initialisation

            protected override OperationResult DoInitializeStorageProperties(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies

                // STEP 2: Create new objects
                    new Property(environment)
                    {
                        Id = PROPID_Parent,
                        Domain = environment.Root,
                        Name = PROPNAME_Parent,
                        InitialState = ObjectInitState.New,

                        Type = PropertyTypes.Simple,
                        ValueType = ValueTypes.EntityBackpointer,
                        StorageType = PropertyStorageType.CMFStorage,
                    }.Save();

                    new Property(environment)
                    {
                        Id = PROPID_Item,
                        Domain = environment.Root,
                        Name = PROPNAME_Item,
                        InitialState = ObjectInitState.New,

                        Type = PropertyTypes.Simple,
                        ValueType = ValueTypes.String,
                        StorageType = PropertyStorageType.CMFStorage

                    }.Save();

                    new Property(environment)
                    {
                        Id = PROPID_Description,
                        Domain = environment.Root,
                        Name = PROPNAME_Description,
                        InitialState = ObjectInitState.New,

                        Type = PropertyTypes.Simple,
                        ValueType = ValueTypes.String,
                        StorageType = PropertyStorageType.CMFStorage

                    }.Save();

                    new Property(environment)
                    {
                        Id = PROPID_AmountCents,
                        Domain = environment.Root,
                        Name = PROPNAME_AmountCents,
                        InitialState = ObjectInitState.New,

                        Type = PropertyTypes.Simple,
                        ValueType = ValueTypes.Integer,
                        StorageType = PropertyStorageType.CMFStorage

                    }.Save();

                    new Property(environment)
                    {
                        Id = PROPID_AdjustmentCents,
                        Domain = environment.Root,
                        Name = PROPNAME_AdjustmentCents,
                        InitialState = ObjectInitState.New,

                        Type = PropertyTypes.Simple,
                        ValueType = ValueTypes.Integer,
                        StorageType = PropertyStorageType.CMFStorage

                    }.Save();

                    new Property(environment)
                    {
                        Id = PROPID_AdjustmentPercent,
                        Domain = environment.Root,
                        Name = PROPNAME_AdjustmentPercent,
                        InitialState = ObjectInitState.New,

                        Type = PropertyTypes.Simple,
                        ValueType = ValueTypes.Float,
                        StorageType = PropertyStorageType.CMFStorage

                    }.Save();

                    new Property(environment)
                    {
                        Id = PROPID_TaxPercent,
                        Domain = environment.Root,
                        Name = PROPNAME_TaxPercent,
                        InitialState = ObjectInitState.New,

                        Type = PropertyTypes.Simple,
                        ValueType = ValueTypes.Float,
                        StorageType = PropertyStorageType.CMFStorage

                    }.Save();

                    new Property(environment)
                    {
                        Id = PROPID_TaxCode,
                        Domain = environment.Root,
                        Name = PROPNAME_TaxCode,
                        InitialState = ObjectInitState.New,

                        Type = PropertyTypes.Simple,
                        ValueType = ValueTypes.String,
                        StorageType = PropertyStorageType.CMFStorage
                    }.Save();


                    new Property(environment)
                    {
                        Id = PROPID_GroupName,
                        Domain = environment.Root,
                        Name = PROPNAME_GroupName,
                        InitialState = ObjectInitState.New,

                        Type = PropertyTypes.Simple,
                        ValueType = ValueTypes.String,
                        StorageType = PropertyStorageType.CMFStorage
                    }.Save();


                    new Property(environment)
                    {
                        Id = PROPID_IsExcluded,
                        Domain = environment.Root,
                        Name = PROPNAME_IsExcluded,
                        InitialState = ObjectInitState.New,

                        Type = PropertyTypes.Simple,
                        ValueType = ValueTypes.Boolean,
                        StorageType = PropertyStorageType.CMFStorage

                    }.Save();

                    new Property(environment)
                    {
                        Id = PROPID_IsCustom,
                        Domain = environment.Root,
                        Name = PROPNAME_IsCustom,
                        InitialState = ObjectInitState.New,

                        Type = PropertyTypes.Simple,
                        ValueType = ValueTypes.Boolean,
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

                        Title = "Value Settings",
                        Description = "Properties common to all Value Settings entities",

                        PropertiesList = new[] 
                        {
                            environment.Properties[PROPID_Parent],

                            environment.Properties[PROPID_Item],
                            environment.Properties[PROPID_Description],
                            
                            environment.Properties[PROPID_AmountCents],
                            environment.Properties[PROPID_AdjustmentCents],
                            environment.Properties[PROPID_AdjustmentPercent],

                            environment.Properties[PROPID_TaxCode],
                            environment.Properties[PROPID_TaxPercent],

                            environment.Properties[PROPID_GroupName],
                            environment.Properties[PROPID_IsExcluded],
                            environment.Properties[PROPID_IsCustom],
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

                        Title = "Quotation Line Item",
                        Description = "A single line item within a quotation",
                        EntityTypeClass = typeof(QuotationLineItem.EntityType),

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
                        PROPID_Parent,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Parent",
                            Description = "Parent Quotation",
                            IsUserVisible = false,
                            IsUserEditable = false,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                            DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                                //DefaultValue = null,
                            }
                    );

                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_Item,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Item",
                            Description = "Name of the quotation item (a short description, or alpha-numeric code). Must be unique within the quote.",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = false,
                            DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                            //DefaultValue = null,
                        }
                    );
                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_Description,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Description",
                            Description = "Free text description of the quote item",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = false,
                            DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                            //DefaultValue = null,
                        }
                    );

                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_AmountCents,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Amount (Cents)",
                            Description = "Total amount (in cents) of the quote item, with Adjustment applied, but excluding any tax and excluding any discount or surcharge",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = false,
                            DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                            //DefaultValue = null,
                        }
                    );

                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_AdjustmentCents,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Adjustment (Cents)",
                            Description = "Total amount (in cents) to add to the base amount as a surcharge, or to discount (in the case of a negative value)",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = false,
                            DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                            //DefaultValue = null,
                        }
                    );

                PropertySettings.SetDefaultPropertySettings(
                    PROPID_AdjustmentPercent,
                    new SimplePropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Adjustment (%)",
                        Description = "Specifies an adjustment to be applied, as a percentage. Use negative percentages to create discounts, or positive adjustments to create surcharges.",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                            //DefaultValue = null,
                        }
                );

                PropertySettings.SetDefaultPropertySettings(
                        PROPID_TaxPercent,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Tax Rate",
                            Description = "Rate that tax will be applied at (as percentage), e.g. 10 for 10%",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = false,
                            DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                            //DefaultValue = null,
                        }
                    );

                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_TaxCode,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Tax Code",
                            Description = "The name of the tax(es) applied to this line item (e.g. GST)",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = false,
                            DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                            //DefaultValue = null,
                        }
                    );

                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_GroupName,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Group Name",
                            Description = "Group identifier for grouping this item. Default is TOTAL. Other examples are ESTIMATE, and EXCLUDED",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = false,
                            DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                            //DefaultValue = null,
                        }
                    );

                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_IsExcluded,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Is Excluded?",
                            Description = "Has this (automatically generated) item been removed from the quote manually?",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = false,
                            DisplaySuggestion = PropertyDisplaySuggestion.Checkbox,
                            //DefaultValue = null,
                        }
                    );

                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_IsCustom,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Is Custom?",
                            Description = "Set to True if this item is a manually added item",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = false,
                            DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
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
                        PROPID_Parent,
                        new EntityValueSettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            IsOptional = true,
                            AllowedClassName = Quotation.EntityType.CMF_CLASSNAME
                        }
                    );

                    ValueSettings.SetDefaultValueSettings(
                        PROPID_Item,
                        new StringValueSettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            MinimumLength = 1,
                            MaximumLength = 128,
                            IsOptional = false, 
                            AcceptsReturn = false
                        }
                    );
                    ValueSettings.SetDefaultValueSettings(
                        PROPID_Description,
                        new StringValueSettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            IsOptional = true, 
                            AcceptsReturn = true
                        }
                    );


                    ValueSettings.SetDefaultValueSettings(
                        PROPID_AdjustmentPercent,
                        new NumericValueSettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            AllowedRange = new NumericRange(ComparisonOperator.NONE, -100.0, ComparisonOperator.NONE, 0.0),
                            IsOptional = true,
                            DefaultValueNative = 0
                        }
                    );


                    ValueSettings.SetDefaultValueSettings(
                        PROPID_TaxPercent,
                        new NumericValueSettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            AllowedRange = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.NONE, 0.0),
                            IsOptional = false,
                            DefaultValueNative = 10.0
                        }
                    );

                    ValueSettings.SetDefaultValueSettings(
                        PROPID_TaxCode,
                        new StringValueSettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            MinimumLength = 0,
                            MaximumLength = 16,
                            IsOptional = true, 
                            AcceptsReturn = false,
                            DefaultValueNative = "GST"
                        }
                    );

                    ValueSettings.SetDefaultValueSettings(
                        PROPID_GroupName,
                        new StringValueSettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            MinimumLength = 1,
                            MaximumLength = 64,
                            IsOptional = false, 
                            AcceptsReturn = false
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
