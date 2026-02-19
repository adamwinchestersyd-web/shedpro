using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Text;
using ForeSite.CMF.Entities.Inventory;
using ForeSite.CMF.Entities.Inventory.Parts;
using ForeSite.CMF.Entities.Inventory.SupplierParts;
using ForeSite.CMF.Entities.Quotations;
using ForeSite.Designer.WindCode;
using Component = ForeSite.Designer.BuildingModel.Component;

using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.DataTypes;
using Resolv.CMF.Schema.RSCMFV1;
using Resolv.CMF.Schema.ValueTypes;
using Resolv.CMF.Storage;
using Resolv.Extensions.System;


namespace ForeSite.Designer.MaterialList
{
    #region Supporting Types

    /// <summary>
    /// Callback used by NewPartUsages() method to allow calling code to set notes or other 
    /// properties of new part usages
    /// </summary>
    /// <param name="noteTemplate"></param>
    /// <param name="index"></param>
    /// <param name="partUsage"></param>
    /// <returns></returns>
    public delegate void NewPartUsagesFormatter(PartUsage partUsage, int index, string noteTemplate);

    #endregion

    public abstract class PartUsage : PartQuantity
    {

        #region Static Helper Methods

        public static Supplier GetSupplier(PartUsage partUsage)
        {
            // STEP 1: ABORT If not possible to continue
                if (partUsage == null)
                    return null;

            // STEP 2: Override part supplier with special "Customer to Supply" supplier 
            //         if appropriate
                if (partUsage.IsCustomerSuppliedPart)
                {
                    return partUsage.Environment.GetEntityAs<Supplier>(Supplier.CustomerSupplierId);
                }

            // STEP 3: Attempt to derive supplier from SupplierPart
                return global::ForeSite.CMF.Entities.Inventory.SupplierParts.SupplierPart.GetSupplier(partUsage.SupplierPart);
        }


        public static string GetSupplierTitle(PartUsage partUsage, string defaultSupplierTitle = null)
        {
            Supplier supplier = GetSupplier(partUsage);
            if (supplier == null)
                return defaultSupplierTitle;

            return supplier.Title;
        }

        public static string GetPartTitle(PartUsage partUsage, string defaultPartTitle = null)
        {
            if (partUsage == null)
                return defaultPartTitle;

            return partUsage.PartTitle;
        }


        public MaterialList GetParent(PartUsage partUsage, MaterialList defaultParent = null)
        {
            if (partUsage == null)
                return defaultParent;

            return partUsage.Parent;
        }

        public Quotation GetParentQuotation(PartUsage partUsage, Quotation defaultQuotation = null)
        {
            MaterialList parent = GetParent(partUsage);
            if (parent == null)
                return defaultQuotation;

            return parent.Quotation;
        }


        #endregion


        #region Static Factory Methods

        /// <summary>
        /// Initialise a part usage of the appropriate type for the specified supplier 
        /// part or master part.
        /// </summary>
        /// <typeparam name="TPartUsage"></typeparam>
        /// <param name="component"></param>
        /// <param name="supplierPart"></param>
        /// <param name="quantity"></param>
        /// <param name="masterPart"></param>
        /// <param name="note"></param>
        /// <param name="contextComponent"></param>
        /// <returns></returns>
        public static TPartUsage NewPartUsageAs<TPartUsage>(Component component, SupplierPart supplierPart, double quantity, Part masterPart = null, string note = null, Component contextComponent = null) 
            where TPartUsage : PartUsage
        {
            // STEP 1: Initialise PartUsage
                PartUsage partUsage = NewPartUsage(component, supplierPart, quantity, masterPart, note, contextComponent);

            // STEP 2: Cast part usage to requested type
                TPartUsage result = Converters.CastTo<TPartUsage>(partUsage);

            // RETURN: New Part Usage
            return result;
        }

        /// <summary>
        /// Initialise a part usage of the appropriate type for the specified supplier 
        /// part or master part.
        /// </summary>
        /// <param name="component"></param>
        /// <param name="supplierPart"></param>
        /// <param name="quantity"></param>
        /// <param name="masterPart"></param>
        /// <param name="note"></param>
        /// <param name="contextComponent"></param>
        /// <returns></returns>
        public static PartUsage NewPartUsage(Component component, SupplierPart supplierPart, double quantity, Part masterPart = null, string note = null, Component contextComponent = null)
        {
            // STEP 1: Validate arguments / populate defaults if possible
                if (masterPart == null)
                {
                    if (supplierPart == null)
                    {
                        throw new ArgumentNullException("supplierPart", "NewPartUsage was not called with either a supplier part reference, or a master part reference. At least one part reference must be supplied.");
                    }

                    masterPart = supplierPart.Part;
                    if (masterPart == null)
                    {
                        throw new ArgumentException("SupplierPart supplied to AppendPartUsage is not correctly initialised. Supplier parts must each reference a master part.");
                    }
                }

                if (supplierPart == null)
                {
                    Component domainComponent = component ?? contextComponent;
                    if (domainComponent != null)
                    {
                        supplierPart = DomainPartsCatalog.GetFirstSupplierPartAs<SupplierPart>(masterPart, domainComponent.Domain);
                    }
                }

            // STEP 2: Initialise PartUsage
                PartUsage partUsage = masterPart.ToPartUsage(1, quantity, supplierPart, component, note, ObjectInitState.New, contextComponent);

            // RETURN: New Part Usage
            return partUsage;
        }


        
        /// <summary>
        /// Initialises a collection of new part usages based on the specified lengths
        /// </summary>
        /// <param name="lengths"></param>
        /// <param name="part"></param>
        /// <param name="multiplier"></param>
        /// <param name="supplierPart"></param>
        /// <param name="displayComponent"></param>
        /// <param name="noteTemplate"></param>
        /// <param name="initState"></param>
        /// <param name="contextComponent"></param>
        /// <param name="formatter"></param>
        /// <returns></returns>
        public static IList<PartUsage> NewPartUsages(IList<NumericRange> lengths, Part part, int multiplier = 1, SupplierPart supplierPart = null, Component displayComponent = null, string noteTemplate = null, ObjectInitState initState = ObjectInitState.New, Component contextComponent = null, NewPartUsagesFormatter formatter = null)
        {
            // STEP 1: ABORT if not possible to continue
                if (lengths == null || lengths.Count == 0)
                    return null;

            // STEP 2: Iterate over supplied lengths and intialise part usages
                IList<PartUsage> result = new PartUsage[lengths.Count];
                for (int index = 0; index < lengths.Count; index++)
                {
                    var length = lengths[index];

                    string note = !String.IsNullOrEmpty(noteTemplate) 
                        ? String.Format(noteTemplate, index + 1)
                        : null;

                    PartUsage partUsage = NewPartUsage(component:displayComponent, supplierPart:supplierPart, quantity:length.GetRange(1.0), masterPart:part, note: note, contextComponent:contextComponent);
                    partUsage.Multiplier *= multiplier;     // Default multiplier shouild be one - unless quantity is translated into multiplier inside partUsage implementation (hence we apply our multiplier parameter to default multiplier)

                    if (formatter != null)
                    {
                        formatter(partUsage, index, noteTemplate);
                    }

                    result[index] = partUsage;
                }

            // RETURN: Collection of part usages
            return result;
        }

        #endregion // Static Factory Methods


        #region Constants

        internal const string C_PROPNAME_Parent = "MaterialList.Parent";

        internal const string C_PROPNAME_DisplayComponent = "MaterialList.DisplayComponent";
        internal const string C_PROPNAME_ContextComponent = "MaterialList.ContextComponent";

        internal const string C_PROPNAME_IsCustomerSuppliedPart = "MaterialList.IsCustomerSuppliedPart";
        internal const string C_PROPNAME_SupplierPart = "MaterialList.SupplierPart";
        internal const string C_PROPNAME_SupplierPartLink = "MaterialList.SupplierPartLink";

        internal const string C_PROPNAME_TaxCode = "MaterialList.TaxCode";
        internal const string C_PROPNAME_TaxPercent = "MaterialList.TaxPercent";

        internal const string C_PROPNAME_Note = "ForeSite.Note";

        internal const string C_PROPNAME_Multiplier = "MaterialList.Multiplier";

        internal const string C_PROPNAME_UseEffectiveQuantity = "MaterialList.UseEffectiveQuantity";

        #endregion


        #region Constructors

        /// <summary>
        /// Constructor available to subclasses for instantiation using default entity class
        /// </summary>
        /// <param name="environment"></param>
        /// <param name="defaultDomainId">Default domain ID for entity and class reference</param>
        /// <param name="defaultClassName">Default class name to use. If a class is specified in the EntityInitArgs it will be used instead</param>
        /// <param name="args"></param>
        protected PartUsage(CMFEnvironment environment, Guid defaultDomainId, string defaultClassName, EntityInitArgs args = null)
            : base(environment, defaultDomainId, defaultClassName, args)
        {
        }

        #endregion // Constructors


        #region Properties

        #region CMF Properties


        public DomainPartsCatalog DomainPartsCatalog
        {
            get
            {
                if (this.Parent == null)
                    return null;

                return this.Parent.DomainPartsCatalog;
            }
        }

        /// <summary>
        /// Gets or sets a reference to the parent Material List
        /// </summary>
        public MaterialList Parent
        {
            get { return GetSimplePropertyValue(C_PROPNAME_Parent, (MaterialList)null); }
            set { SetSimplePropertyValue(C_PROPNAME_Parent, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public bool UseEffectiveQuantity
        {
            get { return GetSimplePropertyValue(propertyName: C_PROPNAME_UseEffectiveQuantity, nullValue: false); }
            set { SetSimplePropertyValue(C_PROPNAME_UseEffectiveQuantity, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        /// <summary>
        /// Gets or sets the building component associated with the part usage
        /// </summary>
        public BuildingModel.Component DisplayComponent
        {
            get { return GetSimplePropertyValue(C_PROPNAME_DisplayComponent, (BuildingModel.Component)null); }
            set { SetSimplePropertyValue(C_PROPNAME_DisplayComponent, value, PropertySetArgs.SystemSpecifiedValue); }            
        }

        /// <summary>
        /// Gets or sets the building component associated with the part usage
        /// </summary>
        public BuildingModel.Component ContextComponent
        {
            get { return GetSimplePropertyValue(C_PROPNAME_ContextComponent, (BuildingModel.Component)null); }
            set { SetSimplePropertyValue(C_PROPNAME_ContextComponent, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public BuildingModel.Component ContextComponentEffective
        {
            get { return this.ContextComponent ?? this.DisplayComponent; }
        }


        public Supplier Supplier //Convenience wrapper     
        {
            get
            {
                // RETURN: Part Supplier, or NULL
                    return GetSupplier(this);
            }
        }


        public IPart SupplierPart //Convenience wrapper     
        {
            get { return GetSimplePropertyValue(C_PROPNAME_SupplierPart, (IPart)null); }
            set { SetSimplePropertyValue(C_PROPNAME_SupplierPart, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        /// <summary>
        /// Gets or sets a reference to the parts catalogue link that imported the supplier part. This 
        /// allows access to catalogue modifiers (such as the price adjustment property)
        /// </summary>
        public SupplierPartsCatalogLink SupplierPartLink
        {
            get { return GetSimplePropertyValue(C_PROPNAME_SupplierPartLink, (SupplierPartsCatalogLink)null); }
            set { SetSimplePropertyValue(C_PROPNAME_SupplierPartLink, value, PropertySetArgs.SystemSpecifiedValue); }
        }


        public string Note      //Convenience wrapper   
        {
            get { return GetSimplePropertyValue(C_PROPNAME_Note, (string)null); }
            set { SetSimplePropertyValue(C_PROPNAME_Note, value, PropertySetArgs.SystemSpecifiedValue); }
        }


        public int Multiplier      // Convenience wrapper   
        {
            get { return GetSimplePropertyValue(C_PROPNAME_Multiplier, 1); }
            set { SetSimplePropertyValue(C_PROPNAME_Multiplier, value, PropertySetArgs.SystemSpecifiedValue); }
        }


        public string TaxCode
        {
            get { return this.GetSimplePropertyValue(C_PROPNAME_TaxCode, (string)null, loadUnloaded:true, resolveInheritedValues:true);}
            set { SetSimplePropertyValue(C_PROPNAME_TaxCode, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public double TaxPercent
        {
            get { return this.GetSimplePropertyValue(C_PROPNAME_TaxPercent, 0.0, loadUnloaded: true, resolveInheritedValues: true); }
            set { SetSimplePropertyValue(C_PROPNAME_TaxPercent, value, PropertySetArgs.SystemSpecifiedValue); }
        }



        public bool IsCustomerSuppliedPart // Convenience wrapper   
        {
            get { return GetSimplePropertyValue(C_PROPNAME_IsCustomerSuppliedPart, false, loadUnloaded: true, resolveInheritedValues: true); }
            set { SetSimplePropertyValue(C_PROPNAME_IsCustomerSuppliedPart, value, PropertySetArgs.SystemSpecifiedValue); }
        }




        /// <summary>
        /// Returns TRUE if this usage should show a single quantity figure, instead of a separate 
        /// multiplier and quanity. Combined quantity best suits per-count parts that are sold as 
        /// individual items (e.g. 20 dynabolts, rather than 20 x 1 dynabolt). 
        /// 
        /// Packs of by-count items (e.g. boxes of screws) are still shown as a separate multiplier 
        /// and quantity (e.g. 5 x 500 screws).
        /// </summary>
        public bool ShowCombinedQuantity
        {
            get
            {
                return (this.PartDefinition.PricingModel == PricingModel.Count && (this.SupplierPart == null || this.SupplierPart.UnitIncrement == 1.0));
            }
        }


        /// <summary>
        /// Returns TRUE if the MultiplierEffective and QuantityEffective values should represent 
        /// the minimum number of "increments" or "packs" that must be ordered.
        /// </summary>
        public bool ShowFixedIncrementQuantity
        {
            get
            {
                //if (!this.UseEffectiveQuantity)
                //    return false;

                if (this.PartDefinitionPricingModel == PricingModel.Count)
                    return true;

                if (
                    this.SupplierPart != null && 
                    this.SupplierPart.UnitOptions != null &&
                    this.SupplierPart.UnitOptions.Value == UnitOptions.FixedQuantityAndPerOrderMinimum
                    )
                    return true;
                
                return false;
            }
        }



        public string MultiplierFormatted
        {
            get
            {
                return String.Concat(this.Multiplier.ToString("#,#", CultureInfo.InvariantCulture), "x");
            }
        }


        /// <summary>
        /// Multiplier, which may contain the total number of parts 
        /// (for single-item by count parts), or the total number of packs, or the repeat 
        /// quantity of a to-measure part (such as linear parts, or volume parts etc)
        /// </summary>
        public double MultiplierEffective
        {
            get
            {
                // STEP 1: If using a single quantity (e.g. for single-item by-count parts), then show total 
                //         quantity in multiplier field (quantity field will be empty)
                    if (this.ShowCombinedQuantity)
                        return this.TotalQuantityEffective;      // Use total quantity as multiplier for better readability

                // STEP 2: Show separate multiplier and base quantity. This is used with parts that 
                //         are "packs" of items (e.g. boxes of screws) as well as by-length parts
                    // OPTION 2a: For Packs, return SupplierPartIncrements
                        if (this.ShowFixedIncrementQuantity)
                            return this.SupplierPartIncrements; 

                    // OPTION 2b: For all other parts, show multiplier
                        return this.Multiplier;
            }
        }


        /// <summary>
        /// Display-formatted Multiplier, which may contain the total number of parts 
        /// (for single-item by count parts), or the total number of packs, or the repeat 
        /// quantity of a to-measure part (such as linear parts, or volume parts etc)
        /// </summary>
        public string MultiplierEffectiveFormatted
        {
            get
            {
                return String.Concat(this.MultiplierEffective.ToString("#,#", CultureInfo.InvariantCulture), "x");
            }
        }


        /// <summary>
        /// Represents the quantity of the supplier part to be ordered. In the case of 
        /// parts that are "packs" (e.g. packs of screws), this will be the pack 
        /// quantity (e.g. 3 packs of 1000 screws), while the total quantity effective 
        /// will show the number of individual items (e.g. 3000 screws) 
        /// </summary>
        public double SupplierPartIncrements
        {
            get
            {
                double increment = this.UnitIncrementEffective;

                return Math.Ceiling(this.TotalQuantity / increment);
            }
        }


        /// <summary>
        /// Returns the unit increment, using a default value if the supplier part's 
        /// unit increment is null.
        /// </summary>
        public double UnitIncrementEffective
        {
            get
            {
                const double C_RESULT_DEFAULT = 1.0;
                var supplierPart = this.SupplierPart;

                return (supplierPart != null) 
                    ? supplierPart.UnitIncrement ?? C_RESULT_DEFAULT 
                    : C_RESULT_DEFAULT;
            }
        }






        /// <summary>
        /// The total quantity of items (quantity times multiplier). This returns 
        /// the exact number of individual items, disregarding pack-sizes (minimum 
        /// unit increments)
        /// </summary>
        public double TotalQuantity
        {
            get
            {
                return this.QuantityFiltered * this.Multiplier;
            }
        }


        /// <summary>
        /// Returns either:
        /// 
        /// The total quantity of items (quantity times multiplier)
        /// 
        /// or
        /// 
        /// The total quantity of individual items that must be ordered, respecting 
        /// the minimum unit increment (e.g. multiples of 100 screws, or 5mm length 
        /// incremements) - if UseEffectiveQuantity is set to TRUE
        /// </summary>
        public double TotalQuantityEffective
        {
            get
            {
                if (!this.UseEffectiveQuantity)
                {
                    return this.TotalQuantity;
                }

                double increment = this.UnitIncrementEffective;
                return this.SupplierPartIncrements * increment;
            }
        }



        /// <summary>
        /// Gets the price per unit. This is specified in the supplier part catalogue, and 
        /// is adjusted according to the supplier part catalogue link which imports the 
        /// supplier part into the active Domain parts catalogue.
        /// </summary>
        public double UnitPrice
        {
            get
            {
                if (this.IsCustomerSuppliedPart || this.SupplierPart == null || this.SupplierPart.UnitPrice == null)
                    return 0.0;

                return this.SupplierPart.UnitPrice .Value * this.UnitPriceAdjustmentMultiplier * this.RoyaltyAdjustmentMultiplier;
            }
        }


        /// <summary>
        /// Gets the total "cost" price for the part usage. This is the unit price multiplied by the quantity 
        /// of the part in this usage.
        /// </summary>
        public double CostPrice
        {
            get
            {
                double unitQuantity = (this.SupplierPart != null) 
                    ? this.SupplierPart.UnitPriceQuantity ?? 1.0 
                    : 1.0;

                return this.UnitPrice * (this.TotalQuantityEffective / unitQuantity);
            }
        }

        public string CostPriceFormatted
        {
            get
            {
                return this.CostPrice.ToString("C2");
            }
        }



        /// <summary>
        /// Returns the full inc-tax amount that would be chargeable to the customer 
        /// before any Adjustment is applied
        /// </summary>
        public double TotalRetailPrice
        {
            get { return this.RetailPrice * this.TaxMultiplier; }
        }
        public string TotalRetailPriceFormatted
        {
            get
            {
                return this.TotalRetailPrice.ToString("C2");
            }
        }


        /// <summary>
        /// Returns the ex-tax amount chargeable to the customer 
        /// before any Adjustment is applied
        /// </summary>
        public double RetailPrice
        {
            get
            {
                return this.CostPrice * this.MarkupMultiplier;
            }
        }
        public string RetailPriceFormatted
        {
            get
            {
                return this.RetailPrice.ToString("C2");
            }
        }


        /// <summary>
        /// Returns the full (Inc-Tax) amount chargeable to the customer (with Adjustment)
        /// </summary>
        public double TotalSalePrice
        {
            get { return this.SalePrice * this.TaxMultiplier; }
        }
        public string TotalSalePriceFormatted
        {
            get
            {
                return this.TotalSalePrice.ToString("C2");
            }
        }


        /// <summary>
        /// Returns the Ex-Tax amount chargeable to the customer (with Adjustment)
        /// </summary>
        public double SalePrice
        {
            get
            {
                return this.RetailPrice * this.AdjustmentMultiplier;
            }
        }

        public string SalePriceFormatted
        {
            get
            {
                return this.SalePrice.ToString("C2");
            }
        }


        /// <summary>
        /// Returns the tax amount that is to be added to the sale price
        /// </summary>
        public double TaxAmount
        {
            get { return this.SalePrice * (this.TaxMultiplier - 1.0); }
        }

        public string TaxAmountFormatted
        {
            get
            {
                return this.TaxAmount.ToString("C2");
            }
        }
        
        public double TaxMultiplier
        {
            get { return 1.0 + (this.TaxPercent / 100.0); }
        }



        /// <summary>
        /// Returns the full inc-tax amount that would be chargeable to the customer 
        /// before any Adjustment is applied
        /// </summary>
        public double TotalAdjustmentAmount
        {
            get { return this.TotalSalePrice - this.TotalRetailPrice; }
        }
        public string TotalAdjustmentAmountFormatted
        {
            get { return this.TotalAdjustmentAmount.ToString("C2"); }
        }


        /// <summary>
        /// Amount to be Adjusted. Will be negative if a discount rate has been specified
        /// </summary>
        public double AdjustmentAmount
        {
            get { return this.RetailPrice * (this.AdjustmentPercent / 100.0); }
        }
        public string AdjustmentAmountFormatted
        {
            get { return this.AdjustmentAmount.ToString("C2"); }
        }


        /// <summary>
        /// Gets the target quotation line item from the current quote
        /// </summary>
        public QuotationLineItem QuotationLineItem
        {
            get
            {
                if (_quotationLineItem == null)
                {
                    this.TryGetQuotationLineItem(out _quotationLineItem);
                }

                return _quotationLineItem;
            }
        }


        public string QuotationLineItemCategoryName
        {
            get
            {
                Part part = this.Part;
                if (part == null)
                {
                    return "";
                }

                return Part.GetCategoryName(part);
            }

        }


        private QuotationLineItem _quotationLineItem;


        public bool TryGetQuotationLineItem(out QuotationLineItem result)
        {
            Quotation quotation = GetParentQuotation(this);
            if (quotation == null)
            {
                result = null;
                return false;
            }

            string itemName = this.QuotationLineItemCategoryName;
            if (string.IsNullOrEmpty(itemName))
            {
                result = null;
                return false;
            }


            return quotation.TryGetLineItem(itemName, out result);
        }


        /// <summary>
        /// Adjustment from quotation (surcharge or discount)
        /// </summary>
        public double AdjustmentPercent
        {
            get
            {
                QuotationLineItem lineItem = this.QuotationLineItem;
                if (lineItem == null || lineItem.AdjustmentPercent == null)
                {
                    return 0.0;
                }

                return (double)lineItem.AdjustmentPercent.Value;
            }
        }

        /// <summary>
        /// Adjustment from quotation (surcharge or discount)
        /// </summary>
        public double AdjustmentMultiplier
        {
            get { return 1.0 + (this.AdjustmentPercent / 100.0); }
        }




        public double RoyaltyAdjustmentMultiplier
        {
            get
            {
                DomainPartsCatalog domainCatalog = this.DomainPartsCatalog;
                if (domainCatalog == null)
                    return 1.0;

                return 1.0 + (domainCatalog.RoyaltyMarkupPercent / 100.0);
            }
        }
        public double UnitPriceAdjustmentMultiplier
        {
            get
            {
                var catalogLink = this.SupplierPartLink;
                if (catalogLink == null)
                    return 1.0;

                return 1.0 + (catalogLink.PriceAdjustmentPercent / 100.0);
            }
        }

        public double MarkupMultiplier
        {
            get
            {
                MaterialList materialList = this.Parent;
                if (materialList == null)
                    return 1.0;

                return materialList.MarkupMultiplier;
            }
        }

        public double MarkupPercent
        {
            get
            {
                MaterialList materialList = this.Parent;
                if (materialList == null)
                    return 1.0;

                return materialList.MarkupPercent;
            }
        }




        //public double CostPricePack
        //{
        //    get
        //    {
        //        double unitQuantity = (this.SupplierPart != null)
        //            ? this.SupplierPart.UnitQuantity ?? 1.0
        //            : 1.0;

        //        return this.UnitPrice * (this.Quantity / unitQuantity);
        //    }
        //}

        //public string CostPricePackFormatted
        //{
        //    get
        //    {
        //        return this.CostPrice.ToString("C2");
        //    }
        //}


        //public double SalePricePack
        //{
        //    get { return this.CostPrice * 1.1; }
        //}

        //public string SalePricePackFormatted
        //{
        //    get
        //    {
        //        return this.SalePrice.ToString("C2");
        //    }
        //}


        public string PartCombinationGroupKey
        {
            get
            {
                string partId = this.PartDefinition != null ? this.PartDefinition.Id.ToString() : "NULL";

                string optionsKey = this.GetOptionsKey();

                return string.Concat("|P", partId, "|O", optionsKey);
            }
        }

        public string AssemblyPartCombinationGroupKey
        {
            get
            {
                string componentId = this.DisplayComponent != null ? this.DisplayComponent.Id.ToString() : "NULL";
                string partId = this.PartDefinition != null ? this.PartDefinition.Id.ToString() : "NULL";

                string optionsKey = this.GetOptionsKey();

                return string.Concat("C", componentId, "|P", partId, "|O", optionsKey);
            }
        }

        protected virtual string GetOptionsKey()
        {
            string result = "";

            if (this.DoGetOptionsCount() > 0)
            {
                StringBuilder options = new StringBuilder();
                var optionsList = new List<KeyValuePair<string, string>>();
                this.DoAppendOptions(optionsList);

                for (int i = 0; i < optionsList.Count; i++)
                {
                    if (i > 0)
                    {
                        options.Append("|");
                    }

                    var item = optionsList[i];
                    options.AppendFormat("{0}={1}", item.Key, item.Value);
                }
                options.Append("|");

                result = options.ToString();
            }

            return (this.IsGroupedByQuantity) 
                ? String.Concat(result, "qty:", this.QuantityEffective.Value.ToString(CultureInfo.InvariantCulture)) 
                : String.Concat(result, "qty:na");

        }


        public virtual bool IsGroupedByQuantity
        {
            get
            {
                return (this.Part == null) || this.Part.IsGroupedByQuantity;
            }
        }


        public virtual string OptionsTitle
        {
            get
            {
                if (this.DoGetOptionsCount() <= 0)
                {
                    return "";
                }

                var optionsList = new List<KeyValuePair<string, string>>();
                this.DoAppendOptions(optionsList);

                StringBuilder result = new StringBuilder();
                for (int i = 0; i < optionsList.Count; i++)
                {
                    if (i > 0)
                    {
                        result.AppendLine();
                    }

                    var item = optionsList[i];
                    result.AppendFormat("{0}: {1}", item.Key, item.Value);
                }

                return result.ToString();
            }
        }

        protected abstract int DoGetOptionsCount();

        protected abstract void DoAppendOptions(List<KeyValuePair<string, string>> options);


        #endregion // CMF Properties


        #region Derived Properties


        public string ComponentTitle
        {
            get
            {
                if (this.DisplayComponent == null)
                    return "(General Parts)";

                return this.DisplayComponent.Title;
            }
        }


        /// <summary>
        /// Gets the part definition associated with this usage. This will 
        /// either be the supplier part (if one has been specified or could 
        /// be determined automatically) - or the master part.
        /// </summary>
        public override IPartDefinition PartDefinition
        {
            get
            {
                return this.SupplierPart ?? this.Part as IPartDefinition;
            }
        }



        public override string QuantityFormatted
        {
            get
            {
                // STEP 1: If using a single quantity (e.g. for single-item by-count parts), then show total 
                //         quantity in multiplier field and RETURN empty quantity
                    if (this.ShowCombinedQuantity)
                        return "";

                // STEP 2: Show separate multiplier and base quantity. This raw quantity formatted method 
                //         does not calculate pack quantities, or increments
                        return this.GetQuantityFormatted(this.PartDefinition, this.Quantity, "S");

            }
        }




        public override double? QuantityEffective
        {
            get
            {
                // STEP 1: If using a single quantity (e.g. for single-item by-count parts), then show total 
                //         quantity in multiplier field and RETURN empty quantity
                    if (this.ShowCombinedQuantity)
                        return null;

                // STEP 2: Show separate multiplier and base quantity. This is used with parts that 
                //         are "packs" of items (e.g. boxes of screws) as well as by-length parts
                    // OPTION 2a: For Packs, return increment
                        if (this.ShowFixedIncrementQuantity)
                            return this.UnitIncrementEffective; 

                    // OPTION 2b: For all other parts, show quantity
                        return this.QuantityFiltered;
            }
        }

        public override string QuantityEffectiveFormatted
        {
            get
            {
                // STEP 1: If using a single quantity (e.g. for single-item by-count parts), then show total 
                //         quantity in multiplier field and RETURN empty quantity
                    if (this.ShowCombinedQuantity)
                        return "";

                // STEP 2: Show separate multiplier and base quantity. This is used with parts that 
                //         are "packs" of items (e.g. boxes of screws) as well as by-length parts
                    // OPTION 2a: For Packs, return increment
                        if (this.ShowFixedIncrementQuantity)
                            return this.UnitIncrementEffective.ToString("#,#", CultureInfo.InvariantCulture); 

                    // OPTION 2b: For all other parts, show quantity
                        return this.GetQuantityFormatted(this.PartDefinition, this.QuantityFiltered, "S");
            }
        }



        /// <summary>
        /// Returns the quantity, adjusted to meet constraints. This value may be further adjusted to 
        /// create the final QuantityEffective value
        /// </summary>
        public double QuantityFiltered
        {
            get
            {
                double result = this.Quantity;      // Get Raw Quantity

                // Ensure that minimum quantity is enforced
                if (this.SupplierPart != null && this.SupplierPart.MinimumQuantity != null)
                {
                    result = Math.Max(this.SupplierPart.MinimumQuantity.Value, result);
                }

                return result;
            }
        }


        public virtual string CombinedQuantityFormatted
        {
            get
            {
                return GetCombinedQuantityFormatted(this.Multiplier, this.MultiplierFormatted, this.QuantityFormatted);
            }
        }

        public virtual string CombinedQuantityEffectiveFormatted
        {
            get
            {
                return GetCombinedQuantityFormatted(this.Multiplier, this.MultiplierEffectiveFormatted, this.QuantityEffectiveFormatted);
            }
        }


        protected string GetCombinedQuantityFormatted(int multiplier, string multiplierFormatted, string quantityFormatted)
        {
            // Always return a multiplier for by-count items, but only show multiplier when it is not 1 for other pricing models
            multiplierFormatted = (multiplier != 1 || String.IsNullOrEmpty(quantityFormatted)) 
                ? multiplierFormatted 
                : "";

            // Prevent "32x 1" display for by-count items
            if (this.PartDefinitionPricingModel == PricingModel.Count && !String.IsNullOrWhiteSpace(multiplierFormatted) && quantityFormatted == "1")
            {
                quantityFormatted = "";
            }

            // Determine whether to include a space between multiplier and quantityFormatted
            string separator = !string.IsNullOrEmpty(quantityFormatted) && !string.IsNullOrEmpty(multiplierFormatted) ? " " : "";

            return string.Concat(multiplierFormatted, separator, quantityFormatted);
        }



        protected string GetQuantityFormatted(double quantity)
        {
            // TODO: Delete Method
            throw new InvalidOperationException("TODO: Delete this method");
        }



        public string PartNumber
        {
            get {
                return (this.SupplierPart != null && !String.IsNullOrEmpty(this.SupplierPart.PartNumber)) 
                    ? this.SupplierPart.PartNumber 
                    : this.Part.PartNumber;
            }
        }

        public string PartTitle
        {
            get
            {
                var result = (this.SupplierPart != null && !String.IsNullOrEmpty(this.SupplierPart.PartTitle))
                    ? this.SupplierPart.PartTitle
                    : this.Part.PartTitle;

                return (this.IsCustomerSuppliedPart)
                           ? String.Concat(result, " (Supplied by Customer)")
                           : result;
            }
        }

        public string PartDescription
        {
            get
            {
                return (this.SupplierPart != null && !String.IsNullOrEmpty(this.SupplierPart.Description))
                    ? this.SupplierPart.Description
                    : this.Part.Description;
            }
        }


        #endregion // Derived Properties

        #endregion


        #region Implementation of ITitledObject

        public override string Title
        {
            get
            {
                return this.GetTitle(this.PartDefinition);
            }
            set { throw new ReadOnlyException(); }
        }

        protected override string GetPartTitle(IPartDefinition part)
        {
            if (this.IsCustomerSuppliedPart)
            {
                return String.Concat(base.GetPartTitle(part), " (Supplied by Customer)");
            }

            return base.GetPartTitle(part);
        }

        #endregion



        #region CMF Events

        protected override OperationResult DoValidatePropertyValue(PropertyValue value, ref PropertyValuePolicy policy, ref MessageCollection validationMessages)
        {
            var result = base.DoValidatePropertyValue(value, ref policy, ref validationMessages);
            if (!result.IsSuccess())
            {
                return result;
            }

            switch (value.Property.Name)
            {
                case C_PROPNAME_SupplierPart:
                    return DoValidatePropertyValue_PartDefinition(value.Property.Name, value as SimplePropertyValue, ref validationMessages);
            }

            return OperationResult.Success;
        }


        protected override void OnEntityPropertyChanged(EntityPropertyChangedArgs e)
        {
            // STEP 1: Call on inherited functionality
                base.OnEntityPropertyChanged(e);

            // STEP 2: RAISE PropertyChanged events for properties with CLR wrappers
                switch (e.Property.Name)
                {
                    case C_PROPNAME_Part:
                    case C_PROPNAME_Quantity:
                    case C_PROPNAME_IsCustomerSuppliedPart:
                        OnPropertyChanged("Title");
                        break;

                    case C_PROPNAME_SupplierPart:
                        var supplierPart = this.SupplierPart as SupplierPart;

                        // Set IsCustomerSupplied flag if it is not already set
                        if ((supplierPart != null) && supplierPart.IsCustomerSupplied)
                        {
                            this.IsCustomerSuppliedPart = true;    
                        }
                        break;
                }

                // TODO: Add property in IPart to return master part definition
                //switch (e.Property.Name)
                //{
                //    case C_PROPNAME_SupplierPart:
                //        if (this.SupplierPart != null)
                //        {
                //            this.Part = this.SupplierPart.
                //        }
                //}
        }

        #endregion



        #region Entity Type Definition

        public new class EntityType : EntityTypeBase
        {
            #region CMF Constants

            public static readonly Guid CMF_SCHEMAID = new Guid("5FF6C712-21CD-4F72-9F9C-DFD08F95E20E");

            public static readonly Guid CMF_CLASSID = new Guid("422806D7-B83C-4C80-B4D0-34066A24AE07");
            public static readonly string CMF_CLASSNAME = "ForeSite.Designer.MaterialList.PartUsage";


            public static readonly Guid PROPID_Parent = new Guid("295A146A-7069-4E43-A52A-E75DBD1E94B9");
            public static readonly string PROPNAME_Parent = C_PROPNAME_Parent;

            public static readonly Guid PROPID_DisplayComponent = new Guid("133C22FE-BD0F-4AF9-87DA-5450569F758C");
            public static readonly string PROPNAME_DisplayComponent = C_PROPNAME_DisplayComponent;

            public static readonly Guid PROPID_ContextComponent = new Guid("BEFC4DA3-1C90-4F55-9192-474008C90580");
            public static readonly string PROPNAME_ContextComponent = C_PROPNAME_ContextComponent;


            public static readonly Guid PROPID_IsCustomerSuppliedPart = new Guid("8D02F500-FDEE-4845-B4E7-61CF2EF573E9");
            public static readonly string PROPNAME_IsCustomerSuppliedPart = C_PROPNAME_IsCustomerSuppliedPart;

            public static readonly Guid PROPID_SupplierPart = new Guid("67EB97B9-17CD-4C04-A8CA-0ED4416093FC");
            public static readonly string PROPNAME_SupplierPart = C_PROPNAME_SupplierPart;

            public static readonly Guid PROPID_SupplierPartLink = new Guid("23727650-2DD1-4300-AAAD-E15BBF8F4AAE");
            public static readonly string PROPNAME_SupplierPartLink = C_PROPNAME_SupplierPartLink;

            public static readonly Guid PROPID_TaxCode = new Guid("DC03697A-9685-451A-AF13-0BB0436D78D2");
            public static readonly string PROPNAME_TaxCode = C_PROPNAME_TaxCode;

            public static readonly Guid PROPID_TaxPercent = new Guid("E88F03F4-09C2-4587-A04C-AC5B846F03D3");
            public static readonly string PROPNAME_TaxPercent = C_PROPNAME_TaxPercent;


            public static readonly Guid PROPID_Note = new Guid("44FDA97F-0C90-471E-9EA8-7954C0CEF831");
            public static readonly string PROPNAME_Note = C_PROPNAME_Note;


            public static readonly Guid PROPID_Multiplier = new Guid("5355A02B-C601-41DC-A0ED-57BB0EB326DF");
            public static readonly string PROPNAME_Multiplier = C_PROPNAME_Multiplier;

            public static readonly Guid PROPID_UseEffectiveQuantity = new Guid("E984E825-ADC6-468D-A2D3-5BF8C456564E");
            public static readonly string PROPNAME_UseEffectiveQuantity = C_PROPNAME_UseEffectiveQuantity;



            #endregion // CMF Constants


            public EntityType(CMFSystem system)
                : base(system)
            {
            }

            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                throw new InvalidOperationException("Cannot instantiate abstract cmf entity class");
            }

            protected override string DoGetDefaultClassName()
            {
                return CMF_CLASSNAME;
            }

            #region Storage Initialisation

            protected override OperationResult DoInitializeStorageProperties(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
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
                    Id = PROPID_Multiplier,
                    Domain = environment.Root,
                    Name = PROPNAME_Multiplier,
                    InitialState = ObjectInitState.New,

                    Type = PropertyTypes.Simple,
                    ValueType = ValueTypes.Integer,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();

                new Property(environment)
                {
                    Id = PROPID_TaxPercent,
                    Domain = environment.Root,
                    Name = PROPNAME_TaxPercent,
                    InitialState = ObjectInitState.New,

                    Type = PropertyTypes.Simple,
                    ValueType = ValueTypes.Float,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();


                new Property(environment)
                {
                    Id = PROPID_Note,
                    Domain = environment.Root,
                    Name = PROPNAME_Note,
                    InitialState = ObjectInitState.New,

                    Type = PropertyTypes.Simple,
                    ValueType = ValueTypes.String,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();



                new Property(environment)
                {
                    Id = PROPID_IsCustomerSuppliedPart,
                    Domain = environment.Root,
                    Name = PROPNAME_IsCustomerSuppliedPart,
                    InitialState = ObjectInitState.New,

                    Type = PropertyTypes.Simple,
                    ValueType = ValueTypes.Boolean,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();

                new Property(environment)
                {
                    Id = PROPID_SupplierPart,
                    Domain = environment.Root,
                    Name = PROPNAME_SupplierPart,
                    InitialState = ObjectInitState.New,

                    Type = PropertyTypes.Simple,
                    ValueType = ValueTypes.EntityLink,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();
                new Property(environment)
                {
                    Id = PROPID_SupplierPartLink,
                    Domain = environment.Root,
                    Name = PROPNAME_SupplierPartLink,
                    InitialState = ObjectInitState.New,

                    Type = PropertyTypes.Simple,
                    ValueType = ValueTypes.EntityLink,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();


                new Property(environment)
                {
                    Id = PROPID_DisplayComponent,
                    Domain = environment.Root,
                    Name = PROPNAME_DisplayComponent,
                    InitialState = ObjectInitState.New,

                    Type = PropertyTypes.Simple,
                    ValueType = ValueTypes.EntityLink,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();

                new Property(environment)
                {
                    Id = PROPID_ContextComponent,
                    Domain = environment.Root,
                    Name = PROPNAME_ContextComponent,
                    InitialState = ObjectInitState.New,

                    Type = PropertyTypes.Simple,
                    ValueType = ValueTypes.EntityLink,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();


                new Property(environment)
                {
                    Id = PROPID_TaxCode,
                    Domain = environment.Root,
                    Name = PROPNAME_TaxCode,
                    InitialState = ObjectInitState.New,

                    Type = PropertyTypes.Simple,
                    ValueType = ValueTypes.String,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();

                new Property(environment)
                {
                    Id = PROPID_UseEffectiveQuantity,
                    Domain = environment.Root,
                    Name = PROPNAME_UseEffectiveQuantity,
                    InitialState = ObjectInitState.New,

                    Type = PropertyTypes.Simple,
                    ValueType = ValueTypes.Boolean,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();

                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageSchemata(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                // STEP 2: Create new objects
                    new Schema(environment)
                    {
                        Id = CMF_SCHEMAID,
                        Domain = environment.Root,
                        Name = CMF_CLASSNAME,
                        InitialState = ObjectInitState.New,

                        Title = "Material List Part Usage",
                        Description = "Specifies a part and quantity along with supplier part information and part options, for inclusion in a material list",

                        PropertiesList = new[] 
                        {
                            environment.Properties[PROPID_Parent],
                            environment.Properties[PROPID_UseEffectiveQuantity],

                            environment.Properties[PROPID_Multiplier],

                            environment.Properties[PROPID_TaxCode],
                            environment.Properties[PROPID_TaxPercent],

                            environment.Properties[PROPID_IsCustomerSuppliedPart],
                            environment.Properties[PROPID_SupplierPart],
                            environment.Properties[PROPID_SupplierPartLink],

                            environment.Properties[PROPID_DisplayComponent],
                            environment.Properties[PROPID_ContextComponent],
                            environment.Properties[PROPID_Note]
                        }
                    }.Save();


                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageClasses(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                var schema = environment.Schemata[CMF_SCHEMAID];

                // STEP 2: Create new objects
                new Class(environment)
                {
                    Id = CMF_CLASSID,
                    Domain = environment.Root,
                    Name = CMF_CLASSNAME,
                    InitialState = ObjectInitState.New,

                    BaseId = PartQuantity.EntityType.CMF_CLASSID,

                    Title = schema.Title,
                    Description = schema.Description,

                    EntityTypeClass = typeof(PartQuantity.EntityType),

                    SchemataList = new[]
                        {
                            schema,
                        }
                }.Save(new CMFObjectSaveArgs { Depth = ObjectTreeDepth.AllReferenced });


                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStoragePropertySettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                // STEP 2: Create new objects
                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_Parent,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Parent",
                            Description = "Parent Material List",
                            IsUserVisible = false,
                            IsUserEditable = false,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                            DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                                //DefaultValue = null,
                            }
                    );
                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_UseEffectiveQuantity,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Use Minimum Order Quantity",
                            Description = "If set to YES, then the total quantity and pricing will reflect the quantity that must be ordered (respecting minimum orderable quantities and pack sizes)",
                            IsUserVisible = true,
                            IsUserEditable = false,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                            DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                                //DefaultValue = null,
                            }
                    );

                    PropertySettings.SetDefaultPropertySettings(
                            PROPID_Multiplier,
                            new SimplePropertySettings(environment)
                            {
                                InitialState = ObjectInitState.New,
                                Title = "Multiplier",
                                Description = "Number of repetitions of the specified part quantity.",
                                IsUserVisible = true,
                                IsUserEditable = true,
                                IsReadOnly = false,
                                IsGroupSettable = true,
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
                                Description = "Type of tax that will be added to this item's sale price (e.g. GST)",
                                IsUserVisible = true,
                                IsUserEditable = true,
                                IsReadOnly = false,
                                IsGroupSettable = true,
                                DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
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
                                IsGroupSettable = true,
                                DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                                    //DefaultValue = null,
                                }
                        );


                PropertySettings.SetDefaultPropertySettings(
                        PROPID_IsCustomerSuppliedPart,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Is Customer Supplied Part",
                            Description = "Specifies whether this is a part that will be supplied by the customer",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                            DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                            //DefaultValue = null,
                        }
                    );

                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_SupplierPart,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Supplier Part",
                            Description = "Specifies the (supplier-specific) part that will be included in the Material List",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                            DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                            //DefaultValue = null,
                        }
                    );
                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_SupplierPartLink,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Supplier Part Link",
                            Description = "References the link to the Supplier Parts Catalogue that the Supplier Part is defined in. This provides access to modifiers (such as the price adjustment) that can be applied to a re-usable supplier parts catalogue.",
                            IsUserVisible = true,
                            IsUserEditable = false,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                            DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                                //DefaultValue = null,
                            }
                    );

                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_DisplayComponent,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Display Component",
                            Description = "Specifies which component of the building this part is used within. The part usage will be grouped under this component in the material list",
                            IsUserVisible = true,
                            IsUserEditable = false,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                            DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                            //DefaultValue = null,
                        }
                    );

                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_ContextComponent,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Context Component",
                            Description = "Specifies which component of the building this part is used within. This may be a more specific component than the display component and is used for evaluating conditional part schedules.",
                            IsUserVisible = true,
                            IsUserEditable = false,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                            DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                            //DefaultValue = null,
                        }
                    );

                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_Note,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Note",
                            Description = "Notes or special instructions to the supplier relating to this part",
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
                // STEP 1: Get references to dependencies
                // STEP 2: Create new objects
                ValueSettings.SetDefaultValueSettings(
                    PROPID_Parent,
                    new EntityValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        IsOptional = true,
                        AllowedClassName = MaterialList.EntityType.CMF_CLASSNAME
                    }
                );

                ValueSettings.SetDefaultValueSettings(
                    PROPID_UseEffectiveQuantity,
                    new BooleanValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        IsOptional = false,
                        DefaultValueNative = false
                    }
                );

                ValueSettings.SetDefaultValueSettings(
                    PROPID_Multiplier,
                    new NumericValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        IsOptional = false,
                        AllowedRange = new NumericRange(ComparisonOperator.GTE, 1, ComparisonOperator.NONE, 0),
                        DefaultValueNative = 1.0
                    }
                );

                ValueSettings.SetDefaultValueSettings(
                    PROPID_TaxCode,
                    new StringValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        IsOptional = true,
                        AcceptsReturn = false,
                        DefaultValueNative = "GST"
                    }
                );

                ValueSettings.SetDefaultValueSettings(
                    PROPID_TaxPercent,
                    new NumericValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        IsOptional = false,
                        AllowedRange = new NumericRange(ComparisonOperator.GTE, 0, ComparisonOperator.NONE, 0),
                        DefaultValueNative = 10.0
                    }
                );


                ValueSettings.SetDefaultValueSettings(
                    PROPID_SupplierPart,
                    new EntityValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        IsOptional = false,
                        AllowedClassNamesList = new[]
                        {
                            ForeSite.CMF.Entities.Inventory.SupplierParts.SupplierPart.EntityType.CMF_CLASSNAME,
                            ForeSite.CMF.Entities.Inventory.SupplierParts.SupplierPartVariation.EntityType.CMF_CLASSNAME
                        }
                    }
                );

                ValueSettings.SetDefaultValueSettings(
                    PROPID_SupplierPartLink,
                    new EntityValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        IsOptional = true,
                        AllowedClassName = SupplierPartsCatalogLink.EntityType.CMF_CLASSNAME
                    }
                );


                ValueSettings.SetDefaultValueSettings(
                    PROPID_DisplayComponent,
                    new EntityValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        AllowedClassName = ForeSite.Designer.BuildingModel.Component.EntityType.CMF_CLASSNAME,
                    }
                );


                ValueSettings.SetDefaultValueSettings(
                    PROPID_ContextComponent,
                    new EntityValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        AllowedClassName = ForeSite.Designer.BuildingModel.Component.EntityType.CMF_CLASSNAME,
                    }
                );

                ValueSettings.SetDefaultValueSettings(
                    PROPID_Note,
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

            #endregion // Storage Initialisation

        }

        #endregion // Entity Type Implementation


        public bool CanMerge(PartUsage partUsage, bool mergeFromSameComponentOnly = false)
        {
            // STEP 1: Determine whether referenced parts are the same
                if (partUsage.SupplierPart != null && !object.Equals(this.SupplierPart, partUsage.SupplierPart))
                    return false;

            // STEP 2: Determine whether referenced master parts are the same
                if (!object.Equals(this.Part, partUsage.Part))
                    return false;

            // STEP 3: Determine whether we can merge for differenct components
                if (
                    mergeFromSameComponentOnly 
                    && (partUsage.DisplayComponent != null && !Entity.EntityReferencesAreEqual(this.DisplayComponent, partUsage.DisplayComponent))
                    )
                    return false;

            // STEP 4: Determine whether quantities must match
                //if (this.IsGroupedByQuantity && !partUsage.QuantityEffective.Value.IsEqualToModelDimension(this.QuantityEffective.Value))
                //{
                //    // Usages that are grouped by quantity must have the same quantities in order to be mergable
                //    return false;
                //}   

                if (this.IsGroupedByQuantity)
                {
                    if (this.UseEffectiveQuantity)
                    {
                        // We are set to compare by Effective Quantity
                        if (!partUsage.QuantityEffective.Value.IsEQ(this.QuantityEffective.Value, FloatValueType.Instance.PrecisionDefault))
                        {
                            return false;
                        }
                    }
                    else
                    {
                        // We are not set to compare by Effective Quantity
                        if (!partUsage.Quantity.IsEQ(this.Quantity, FloatValueType.Instance.PrecisionDefault))
                        {
                            return false;
                        }
                    }
                }

            // STEP 5: Compare options keys
                if (!String.Equals(this.GetOptionsKey(), partUsage.GetOptionsKey()))
                {
                    return false;
                }
                    
            // RETURN: All tests passed (mergable)
            return true;
        }

        public void Merge(PartUsage partUsage, bool mergeFromSameComponentOnly = false)
        {
            this.DoMerge(partUsage, true, mergeFromSameComponentOnly, null);
        }

        private void DoMerge(PartUsage partUsage, bool mergeQuantities, bool mergeFromSameComponentOnly, NoteMerger noteMerger)
        {
            if (!this.CanMerge(partUsage, mergeFromSameComponentOnly))
            {
                throw new ArgumentException("partUsage", String.Format("The specified part usage ({0}) cannot be merged into existing part usage ({1})", partUsage.Title, this.Title));
            }

            // STEP 1: Combine note
                if (noteMerger == null)
                {
                    noteMerger = DefaultNoteMerge;
                }
                this.Note = noteMerger(this, partUsage);

            // STEP 2: ABORT if nothing further to do
                if (!mergeQuantities)
                    return;

            // STEP 2: Ignore zero-quantity merges
                if (partUsage.QuantityFiltered.IsEQ(0.0, FloatValueType.Instance.PrecisionDefault))
                    return;

            // STEP 3: Ensure that resulting part usage uses Multiplier field instead 
            //         of quantity (for by-Count items only)
                if ((this.PartDefinitionPricingModel == PricingModel.Count) && (this.QuantityFiltered != 1.0))
                {
                    Message error;
                    if (!IsQuantityValidForPart(this.Part, this.QuantityFiltered, out error))
                    {
                        throw new InvalidOperationException(error.ToString(includeType: false, includeCode: false, includeDescription: true));
                    }

                    this.Multiplier *= (int)this.Quantity;          // Use raw quantity, rather than filtered quantity
                    this.Quantity = 1.0;
                }

            // STEP 5: Combine total
                if (this.IsGroupedByQuantity || partUsage.IsGroupedByQuantity)
                {
                    if (this.UseEffectiveQuantity)
                    {
                        this.Quantity = this.QuantityEffective.Value;
                        this.Multiplier = (int)(this.MultiplierEffective + partUsage.MultiplierEffective);    
                    }
                    else
                    {
                        this.Multiplier += partUsage.Multiplier;
                    }
                } 
                else
                {
                    if (this.Multiplier != 1)
                    {
                        //this.Quantity = this.TotalQuantityEffective;
                        this.Quantity = this.TotalQuantity;
                        this.Multiplier = 1;
                    }

                    //this.Quantity += partUsage.TotalQuantityEffective;        // Leave QuantityEffective calculation to request-time
                    this.Quantity += partUsage.TotalQuantity;       // Increment raw quantity, rather than filtered quantity
                }
                

        }

        public static string DefaultNoteMerge(PartUsage basePartUsage, PartUsage mergingPartUsage)
        {
            string mergingNote = String.Concat(mergingPartUsage.CombinedQuantityFormatted, ": ", mergingPartUsage.Note);

            if (String.IsNullOrEmpty(basePartUsage.Note))
            {
                return (!String.IsNullOrEmpty(mergingPartUsage.Note)) 
                    ? mergingNote 
                    : "";
            }
            
            string baseNote = basePartUsage.Note;
            if (!baseNote.IsNumeric(0, 1))
            {
                baseNote = String.Concat(basePartUsage.CombinedQuantityFormatted, ": ", baseNote);
            }

            return String.Concat(baseNote, "\r\n", mergingNote);
        }


        public static PartUsage Merge(IEnumerable<PartUsage> partUsages, bool mergeFromSameComponentOnly = false, bool useEffectiveQuantity = false, ObjectInitState resultState = ObjectInitState.New, NoteMerger noteMerger = null)
        {
            PartUsage result = null;

            foreach (PartUsage partUsage in partUsages)
            {
                //PartUsage mergePartUsage = partUsage;
                //if (partUsage.UseEffectiveQuantity != useEffectiveQuantity)
                //{
                //    // Clone part usage and set UseEffectiveQuantity as specified in arguments
                //    mergePartUsage = Converters.CastTo<PartUsage>(partUsage.Duplicate(resultState));
                //    mergePartUsage.UseEffectiveQuantity = useEffectiveQuantity;
                //}

                // Initialise result with first item to be merged
                if (result == null)
                {
                    #if DEBUG

                    if (partUsage.PartDefinitionPricingModel == PricingModel.Length &&
                        partUsage.SupplierPart != null &&
                        partUsage.SupplierPart.UnitOptions != null &&
                        partUsage.SupplierPart.UnitOptions.Value == UnitOptions.FixedQuantityAndPerOrderMinimum)
                    {
                        Debug.Print("Merging Fixed Length PartUsage");
                    }

                    #endif

                    result = Converters.CastTo<PartUsage>(partUsage.Duplicate(resultState));
                    result.UseEffectiveQuantity = useEffectiveQuantity;

                    //result.Quantity = 0.0;
                    //result.Multiplier = 0;
                    result.Note = "";

                    // Merge note only
                    result.DoMerge(partUsage, mergeQuantities:false, mergeFromSameComponentOnly:false, noteMerger:noteMerger);
                    continue;
                }

                // Merge second item and above
                result.DoMerge(partUsage, mergeQuantities:true, mergeFromSameComponentOnly:mergeFromSameComponentOnly, noteMerger:noteMerger);
            }

            return result;
        }

    }

    public delegate string NoteMerger(PartUsage basePartUsage, PartUsage mergingPartUsage);
}
