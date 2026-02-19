using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using CsvHelper;
using ForeSite.CMF.Entities.Inventory;
using ForeSite.CMF.Entities.Inventory.Parts;
using ForeSite.CMF.Entities.Inventory.SupplierParts;
using ForeSite.CMF.Entities.Quotations;
using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.WindCode;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Entities.Conditions;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.DataTypes;
using Resolv.CMF.Schema.RSCMFV1;
using Resolv.CMF.Storage;
using Resolv.Extensions.System;
using Component = ForeSite.Designer.BuildingModel.Component;

namespace ForeSite.Designer.MaterialList
{
    #region Supporting Types

    public enum MaterialListViewType
    {
        PartsByComponent = 1,
        PartsByType = 2
    }

    #endregion //Supporting Types


    public sealed class MaterialList : TitledEntity
    {
        #region Constants

        private const string C_PROPNAME_Content = "MaterialList.Content";
        private const string C_PROPNAME_Building = "MaterialList.Building";
        private const string C_PROPNAME_DomainPartsCatalog = "MaterialList.DomainPartsCatalog";

        private const string C_PROPNAME_IsCurrent = "MaterialList.IsCurrent";       // Specifies whether the material list is up to date (false if the material list needs re-generating)
        private const string C_PROPNAME_Quotation = "MaterialList.Quotation";       // Used to fetch details of applied discounts and other options relevant to pricing

        private Dictionary<string, PartUsage> _totalsByPartCombination;
        private PartUsage[] _totalsByPartCombinationList;
        private bool _totalsByPartCombinationIsValid;

        private Dictionary<string, IList<PartUsage>> _contentsByPartCombination;
        private Dictionary<string, IList<PartUsage>> _contentsByAssemblyPartCombination;
        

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
        public MaterialList(CMFEnvironment environment, EntityInitArgs args = null)
            : base(environment, environment.Root.Id, MaterialList.EntityType.CMF_CLASSNAME, args)
        {
        }

        protected override OperationResult DoPreInitialize(CMFObjectInitArgs args)
        {
            this._contentsByPartCombination = new Dictionary<string, IList<PartUsage>>();
            this._contentsByAssemblyPartCombination = new Dictionary<string, IList<PartUsage>>();

            return OperationResult.Success | OperationResult.DataChanged;
        }

        #endregion // Constructors



        #region CMF Properties

        public bool IsCurrent //Convenience wrapper
        {
            get { return GetSimplePropertyValue(C_PROPNAME_IsCurrent, false, loadUnloaded: true, resolveInheritedValues: true); }
            set { SetSimplePropertyValue(C_PROPNAME_IsCurrent, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public Building Building
        {
            get { return this.GetSimplePropertyValue(C_PROPNAME_Building, (Building)null, loadUnloaded: true, resolveInheritedValues: true); }
            set { this.SetSimplePropertyValue(C_PROPNAME_Building, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public DomainPartsCatalog DomainPartsCatalog
        {
            get { return this.GetSimplePropertyValue(C_PROPNAME_DomainPartsCatalog, (DomainPartsCatalog)null, loadUnloaded: true, resolveInheritedValues: true); }
            set { this.SetSimplePropertyValue(C_PROPNAME_DomainPartsCatalog, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public Quotation Quotation
        {
            get { return this.GetSimplePropertyValue(C_PROPNAME_Quotation, (Quotation)null, loadUnloaded: true, resolveInheritedValues: true); }
            set { this.SetSimplePropertyValue(C_PROPNAME_Quotation, value, PropertySetArgs.SystemSpecifiedValue); }
        }


        public OrderedChildEntityPropertyValue Content //Convenience wrapper
        {
            get { return (OrderedChildEntityPropertyValue)GetPropertyValue(C_PROPNAME_Content, loadUnloaded: true, resolveInheritedValues: true); }
            set { SetSimplePropertyValue(C_PROPNAME_Content, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        #endregion // CMF Properties



        #region Public Properties (Derived)


        public double MarkupPercent
        {
            get
            {
                DomainPartsCatalog catalog = this.DomainPartsCatalog;
                if (catalog == null)
                    return 0.0;

                return catalog.MarkupPercent;
            }
        }

        public double MarkupMultiplier
        {
            get
            {
                return 1.0 + (this.MarkupPercent / 100.0);
            }
        }


        public IList<PartUsage> TotalsByPartCombination
        {
            get
            {
                if (!this._totalsByPartCombinationIsValid)
                {
                    this._totalsByPartCombination = new Dictionary<string, PartUsage>();

                    foreach (KeyValuePair<string, IList<PartUsage>> groupItem in _contentsByPartCombination)
                    {
                        string key = groupItem.Key;

                        PartUsage resultItem = PartUsage.Merge(
                            partUsages: groupItem.Value,
                            mergeFromSameComponentOnly: false,
                            useEffectiveQuantity: true,
                            resultState: ObjectInitState.Virtual,
                            noteMerger: DoMergeNotes_TotalsByPartCombination
                        );

                        this._totalsByPartCombination.Add(key, resultItem);
                    }

                    this._totalsByPartCombinationIsValid = true;

                    this._totalsByPartCombinationList = this._totalsByPartCombination.Values.ToArray();
                }

                return this._totalsByPartCombinationList;
            }
        }

        #endregion // Public Properties (Derived)




        #region Public Methods

        /// <summary>
        /// Append an error message to the parts list. An "error" part usage will be generated
        /// </summary>
        /// <param name="component"></param>
        /// <param name="error"></param>
        /// <returns></returns>
        public bool AppendError(Component component, string error)
        {
            Component displayComponent = this.Environment.GetLocalObjectInstance(component);


            GenericPartUsage errorPartUsage = new GenericPartUsage(this.Environment)
            {
                InitialState = ObjectInitState.New,
                DisplayComponent = displayComponent,
                Part = this.Environment.GetEntityAs<Part>(GenericPart.EntityType.ENTITYID_Other),
                SupplierPart = null,
                Quantity = 1,
                Multiplier = 1,

                Note = String.Concat("Error: ", error)
            };
            return this.AppendPartUsage(errorPartUsage);
        }


        /// <summary>
        /// Append multiple part usages
        /// </summary>
        /// <param name="partUsages"></param>
        /// <returns></returns>
        public bool AppendPartUsages(IList<PartUsage> partUsages)
        {
            if (partUsages == null)
            {
                return false;
            }

            bool result = true;            
            for (int index = 0; index < partUsages.Count; index++)
            {
                var partUsage = partUsages[index];
                result &= this.AppendPartUsage(partUsage);
            }

            return result;
        }


        /// <summary>
        /// Append multiple part usages
        /// </summary>
        /// <param name="partUsages"></param>
        /// <returns></returns>
        public bool AppendPartUsages(IEnumerable<PartUsage> partUsages)
        {
            if (partUsages == null)
            {
                return false;
            }

            bool result = true;
            foreach (var partUsage in partUsages)
            {
                result &= this.AppendPartUsage(partUsage);
            }

            return result;
        }


        /// <summary>
        /// Append a single part usage that has been initialised previously
        /// </summary>
        /// <param name="partUsage"></param>
        /// <returns></returns>
        public bool AppendPartUsage(PartUsage partUsage)
        {
            // STEP 1: Validate args
                if (partUsage.PartDefinition == null)
                {
                    throw new ArgumentException("Invalid Part Usage added to Material List. All Part Usage entries must reference a supplier and/or master part definition");
                }

            // STEP 2: Include warning for lack of supplier part
                if (partUsage.SupplierPart == null || partUsage.SupplierPartLink == null)
                {
                    // 2a) Get domain part information (i.e. which supplier part catalog link and which supplier part)
                    DomainPart<SupplierPart> domainPart = this.DomainPartsCatalog.GetFirstDomainPartAs<SupplierPart>(partUsage.Part);

                    if (domainPart != null)
                    {
                        // 2b) Apply supplier part if needed
                        if (partUsage.SupplierPart == null)
                        {
                            //partUsage.SupplierPart = DomainPartsCatalog.GetFirstSupplierPartAs<SupplierPart>(partUsage.Part, partUsage.Domain);
                            partUsage.SupplierPart = domainPart.Part;
                        }

                        // 2c) Apply supplier part link if needed
                        if (partUsage.SupplierPartLink == null)
                        {
                            partUsage.SupplierPartLink = domainPart.PartLink;
                        }
                    }

                    // 2d) FLAG warning if we could not get a supplier part
                    if (partUsage.SupplierPart == null)
                    {
                        string err = String.Format("WARNING: There are no supplier parts configured for master part {0}", partUsage.PartTitle);
                        partUsage.Note = String.IsNullOrEmpty(partUsage.Note) ? err : String.Concat(partUsage.Note, "\r\n", err);
                    }
                }

            
            // STEP 3: Determine whether part usage can be "merged" with existing part usages for the same part/assembly
                //bool canMerge;
                //switch (partUsage.PartDefinition.PricingModel)
                //{
                //    case PricingModel.Length:
                //        canMerge = false;
                //        break;

                //    case PricingModel.FluidVolume:
                //    case PricingModel.Area:
                //    case PricingModel.Volume:
                //    case PricingModel.Count:
                //        canMerge = true;
                //        break;

                //    default:
                //        throw new ArgumentException(String.Format("Invalid Part Usage added to Material List. Associated master part defintion ({0} / {1}) does not specify a pricing model", partUsage.PartDefinition.PartNumber, partUsage.PartDefinition.PartTitle));
                //}

            // STEP 4: Resolve Supplier Part variation if necessary
                SupplierPartVariation matchedVariation = null;
                SupplierPart supplierPart = partUsage.SupplierPart as SupplierPart;
                if (supplierPart != null && supplierPart.Variations != null && supplierPart.Variations.Count > 0)
                {
                    foreach (var variation in supplierPart.Variations.GetValuesAs<SupplierPartVariation>())
                    {
                        bool isMatched = true;
                        foreach (var condition in variation.Conditions.GetValuesAs<Condition>())
                        {
                            object context = (condition.ContextIsValid(partUsage))
                                                 ? (object)partUsage
                                                 : GetContextComponent(condition, partUsage.ContextComponentEffective);

                            if (!condition.Evaluate(context))
                            {
                                isMatched = false;
                                break;
                            }
                        }

                        if (isMatched)
                        {
                            matchedVariation = variation;
                            break;
                        }
                    }

                    if (matchedVariation == null)
                    {
                        partUsage.Note += "\r\nWARNING: Supplier part has variations, but none could be matched! Check the configuration of the supplier parts catalogue";
                    }
                }

                if (matchedVariation != null)
                {
                    partUsage.SupplierPart = matchedVariation;
                }


            // STEP 4: Determine whether existing part is already in the list
                PartUsage partUsageExisting;
                string key = partUsage.AssemblyPartCombinationGroupKey;
                if (this.TryGetFirstPartUsage(this._contentsByAssemblyPartCombination, key, out partUsageExisting))
                {
                    if (partUsageExisting.CanMerge(partUsage, mergeFromSameComponentOnly:true))
                    {
                        partUsageExisting.Merge(partUsage);
                        return false;
                    }
                }

            // STEP 5: Append separate part usage to material list
                this.Content.AppendValue(partUsage, PropertySetArgs.UserSpecifiedValue);
                return true;

            
        }

        public PartUsage AppendPartUsage(Component displayComponent, Part masterPart, double quantity, string note = null, Component contextComponent = null, int multiplier = 1)
        {
            return this.AppendPartUsageAs<PartUsage>(displayComponent, null, quantity, masterPart, note, contextComponent, multiplier);
        }

        public PartUsage AppendPartUsage(Component displayComponent, SupplierPart supplierPart, double quantity, Part masterPart = null, string note = null, Component contextComponent = null, int multiplier = 1)
        {
            return this.AppendPartUsageAs<PartUsage>(displayComponent, supplierPart, quantity, masterPart, note, contextComponent, multiplier);
        }


        public TPartUsage AppendPartUsageAs<TPartUsage>(Component component, SupplierPart supplierPart, double quantity, Part masterPart = null, string note = null, Component contextComponent = null, int multiplier = 1) 
            where TPartUsage : PartUsage
        {
            // STEP 1: Validate arguments and initialise new part usage of the correct type
                TPartUsage partUsage = PartUsage.NewPartUsageAs<TPartUsage>(component, supplierPart, quantity, masterPart, note, contextComponent);
                partUsage.Multiplier *= multiplier;     // Default multiplier shouild be one - unless quantity is translated into multiplier inside partUsage implementation (hence we apply our multiplier parameter to default multiplier)

            // STEP 2: Append part usage to collection
                this.AppendPartUsage(partUsage);

            return partUsage;
        }

        public void AppendPartSchedule(BuildingModel.Component displayComponent, PartSchedule schedule, string scheduleTitle, bool scheduleIsOptional = false, int multiplier = 1, Component contextComponent = null)
        {
            if (schedule == null)
            {
                if (scheduleIsOptional)
                    return;

                this.AppendError(
                    displayComponent,
                    String.Format("Part Schedule was not specified for {0}", scheduleTitle)
                );

                return;
            }

            if (multiplier == 0)
            {
                this.AppendError(
                    displayComponent,
                    string.Format(
                        "Part Schedule \"{0}\" for \"{1}\" was appended with a zero multiplier and parts from this schedule will not be included.",
                        schedule.Title, scheduleTitle
                    )
                );
                return;
            }


            var contextComponentEffective = contextComponent ?? displayComponent;

            foreach (ConditionalPartQuantity scheduleItem in schedule.Schedule.GetValuesAs<ConditionalPartQuantity>())  
            {
                // Evaluate Condition
                bool include = true;
                if (scheduleItem.Condition.Count > 0)
                {
                    foreach (var condition in scheduleItem.Condition.GetValuesAs<Condition>())
                    {
                        var component = GetContextComponent(condition, contextComponentEffective);
                        if (component == null || !condition.Evaluate(component))
                        {
                            include = false;
                            break;
                        }
                    }
                }

                if (!include)
                {
                    continue;
                }

                var supplierPart = DomainPartsCatalog.GetFirstSupplierPartAs<SupplierPart>(scheduleItem.Part, this.Domain);

                // Determine Part Quantity
                double quantity = 0.0;
                string note = "";
                if (scheduleItem.QuantityExpression != null)
                {
                    // Evaluate Quantity Expression
                    var component = GetContextComponent(scheduleItem.QuantityExpression, contextComponentEffective);
                    quantity = scheduleItem.QuantityExpression.Evaluate(component);

                    if (double.IsNaN(quantity))
                    {
                        quantity = 0.0;
                        note = String.Format("WARNING: Unable to determine quantity from \"{0}\" expression", scheduleItem.QuantityExpression.Title);
                    }
                }
                else
                {
                    // Use fixed quantity
                    quantity = scheduleItem.Quantity;       // Use Raw Quantity, not filtered quantity
                }


                // Determine whether quantities can be merged
                int partMultiplier = 1;
                if (multiplier != 1)
                {
                    if (scheduleItem.Part.IsGroupedByQuantity)
                    {
                        partMultiplier = multiplier;
                    }
                    else
                    {
                        quantity *= multiplier;
                    }
                }

                note = (String.IsNullOrEmpty(note))
                    ? (partMultiplier == 1)
                        ? schedule.Title
                        : String.Concat(schedule.Title, " x ", partMultiplier.ToString(CultureInfo.CurrentUICulture))
                    : String.Concat(schedule.Title, "\r\n", note);
                    

                // Append Part Usage to collection
                this.AppendPartUsage(
                    displayComponent: displayComponent, 
                    supplierPart: supplierPart, 
                    quantity: quantity, 
                    masterPart: scheduleItem.Part, 
                    note: String.Format("{0}: Parts for {1}", displayComponent.Title, note), 
                    multiplier: partMultiplier
                );

            } // END: foreach (ConditionalPartQuantity scheduleItem in schedule.Schedule.GetValuesAs<ConditionalPartQuantity>())
        }



        public List<QuotationLineItem> ToQuotationLineItems()
        {
            Dictionary<string, QuotationLineItem> result = new Dictionary<string, QuotationLineItem>();

            // Parts Item is always included
            result.Add(
                "Parts", 
                new QuotationLineItem(this.Environment)
                {
                    InitialState = ObjectInitState.New,
                    Item = "Parts",
                    Description = "Total for all parts required to build the shed, excluding foundations/slab and earthworks"
                }
            );


            // TEMP CODE: Apply domain parts catalog tax
            QuotationLineItem quoteItem = null;
            foreach (var item in this.TotalsByPartCombination)
            {
                // STEP 1: Determine item category for part combination
                    string categoryId = Part.GetCategoryName(item.Part);

                // STEP 2: Get or create quotation line item
                    if (quoteItem == null || !quoteItem.Item.Equals(categoryId))
                    {
                        if (!result.TryGetValue(item.Part.CategoryName, out quoteItem))
                        {
                            // Add items on demand
                            switch (categoryId)
                            {
                                case "Labour":
                                    quoteItem = new QuotationLineItem(this.Environment)
                                                    {
                                                        InitialState = ObjectInitState.New,
                                                        Item = categoryId,
                                                        Description = "Total for all labour required to erect the shed.",
                                                    };
                                    break;

                                case "Concrete":
                                    quoteItem = new QuotationLineItem(this.Environment)
                                                    {
                                                        InitialState = ObjectInitState.New,
                                                        Item = categoryId,
                                                        Description = "Total for all materials and labour required to build concrete slab and/or footings on a level prepared site."
                                                    };
                                    break;

                                default:
                                    quoteItem = new QuotationLineItem(this.Environment)
                                                    {
                                                        InitialState = ObjectInitState.New,
                                                        Item = categoryId
                                                    };
                                    break;

                            }

                            quoteItem.IsCustom = false;
                            quoteItem.IsExcluded = false;
                           
                            result.Add(categoryId, quoteItem);                            
                        }
                    }

                // STEP 3: Increment total amount
                    quoteItem.AmountCents += (int)(item.RetailPrice * 100);
                    quoteItem.AdjustmentCents += (int)(item.AdjustmentAmount * 100);
            }


            return result.Values.ToList();
        }



        /// <summary>
        /// 
        /// </summary>
        /// <param name="csvPath"></param>
        /// <param name="viewType"></param>
        public void ExportCsv(string csvPath, MaterialListViewType viewType, bool includePricing, bool includePricingAdjustment = false, bool includePricingTax = false, bool includePricingCost = false)
        {
            // STEP 1: Apply "main" include pricing option to pricing field options
                includePricingAdjustment &= includePricing;
                includePricingTax &= includePricing;
                includePricingCost &= includePricing;


            // STEP 2: Write CSV
            using (var textWriter = new StreamWriter(csvPath, append: false))
            {
                // 2a) Open CSV for writing
                CsvWriter csv = new CsvHelper.CsvWriter(textWriter);

                // 2b) Get source data
                    List<PartUsage> items;
                    switch (viewType)
                    {
                        case MaterialListViewType.PartsByComponent:
                            items = new List<PartUsage>(this.Content.GetValuesAs<PartUsage>());
                            items.Sort(DoExportCsv_SortPartsByComponent);
                            break;

                        case MaterialListViewType.PartsByType:
                            items = new List<PartUsage>(this.TotalsByPartCombination);
                            items.Sort(DoExportCsv_SortPartsByType);
                            break;

                        default:
                            throw new Exception("Internal error: Unknown MaterialList type in ExportCsv");
                    }

                // 2c) Write CSV Header
                    switch (viewType)
                    {
                        case MaterialListViewType.PartsByComponent:
                            // Indent Field
                            csv.WriteField("Section");

                            // Data: Component
                            csv.WriteField("Building Component");
                            break;

                        case MaterialListViewType.PartsByType:
                            // Indent Fields
                            csv.WriteField("Section:1");
                            csv.WriteField("Section:2");

                            // Data: Supplier
                            csv.WriteField("Supplier");
                            break;
                    }

                    csv.WriteField("Master Part Number");
                    csv.WriteField("Part Number");
                    csv.WriteField("Description");
                    csv.WriteField("Options");

                    csv.WriteField("Count");
                    csv.WriteField("Quantity");
                    csv.WriteField("Total Quantity");
                    csv.WriteField("Units");

                    csv.WriteField("Pack Quantity");

                    if (includePricingCost)
                    {
                        csv.WriteField("Pack Quantity Cost Price");
                        csv.WriteField("Cost Price");
                    }

                    if (includePricingAdjustment)
                    {
                        csv.WriteField("Discount or Surcharge (ex Tax)");
                    }

                    if (includePricingTax)
                    {
                        csv.WriteField("Sell Price (ex Tax)");
                        csv.WriteField("Tax Code");
                        csv.WriteField("Tax Amount");
                    }

                    if (includePricing)
                    {
                        csv.WriteField("Sell Price (inc Tax)");
                    }

                    csv.WriteField("Note");
                    csv.NextRecord();

                // 2d) Write rows
                    string groupLabelL1 = "";
                    string groupLabelL2 = "";
                    foreach (PartUsage item in items)
                    {
                        switch (viewType)
                        {
                            case MaterialListViewType.PartsByComponent:
                                {
                                    if (!String.Equals(groupLabelL1, item.ComponentTitle))
                                    {
                                        // Insert a title row
                                        csv.WriteField(String.Concat(item.ComponentTitle, " parts:"));
                                        csv.NextRecord();

                                        groupLabelL1 = item.ComponentTitle;
                                    }

                                    // BEGIN: Ordinary row
                                    csv.WriteField("");
                                    csv.WriteField(item.ComponentTitle);
                                }
                                break;

                            case MaterialListViewType.PartsByType:
                                {
                                    string supplierTitle = PartUsage.GetSupplierTitle(item, "Unknown Supplier");
                                    if (!String.Equals(groupLabelL1, supplierTitle))
                                    {
                                        csv.WriteField(String.Concat("Parts from ", supplierTitle, ":"));
                                        csv.NextRecord();

                                        groupLabelL1 = supplierTitle;
                                        groupLabelL2 = "";      // Reset L2 group
                                    }

                                    if (!String.Equals(groupLabelL2, item.PartNumber))
                                    {
                                        csv.WriteField("");
                                        csv.WriteField(String.Concat(item.PartTitle, " (", item.PartNumber, ") parts:"));
                                        csv.NextRecord();

                                        groupLabelL2 = item.PartNumber;
                                    }

                                    // BEGIN: Ordinary row
                                        // Empty Col 1
                                        csv.WriteField("");

                                        // Empty Col 2
                                        csv.WriteField("");

                                        // Supplier
                                        csv.WriteField(supplierTitle);
                                }
                                break;
                        }

                        // Master Part Number
                        csv.WriteField((item.Part != null) ? item.Part.PartNumber : "");

                        // Part Number
                        csv.WriteField(item.PartNumber);

                        // Description
                        csv.WriteField(item.PartTitle);

                        //Options
                        csv.WriteField(item.OptionsTitle);


                        switch (viewType)
                        {
                            case MaterialListViewType.PartsByComponent:
                                // Multiplier
                                csv.WriteField(item.Multiplier);

                                // Quantity
                                csv.WriteField(item.QuantityFormatted);
                                break;

                            case MaterialListViewType.PartsByType:
                                // Multiplier
                                csv.WriteField(item.MultiplierEffective);

                                // Quantity
                                csv.WriteField(
                                    (item.QuantityEffective != null) 
                                        ? item.QuantityEffective.Value.ToString(CultureInfo.InvariantCulture) 
                                        : ""
                                );
                                break;
                        }



                        // Total Quantity
                        csv.WriteField(item.TotalQuantityEffective);

                        // Units
                        csv.WriteField(item.GetQuantitySuffix("M"));

                        // Pack Quantity
                        csv.WriteField(
                            (item.SupplierPart != null) 
                                ? item.SupplierPart.UnitPriceQuantity.ToString() 
                                : "(Unknown)"
                        );



                        
                        if (includePricingCost)
                        {
                            // Pack Quantity Cost Price
                            csv.WriteField(item.UnitPrice.ToString("C"));

                            // Cost Price
                            csv.WriteField(item.CostPrice.ToString("C"));
                        }

                        if (includePricingAdjustment)
                        {
                            // Discount or Surcharge (ex Tax)
                            csv.WriteField(item.AdjustmentAmount.ToString("C"));
                        }

                        if (includePricingTax)
                        {
                            // Sell Price (ex Tax)
                            csv.WriteField(item.SalePrice.ToString("C"));

                            // Tax Code
                            csv.WriteField(item.TaxCode);

                            // Tax Amount
                            csv.WriteField(item.TaxAmount.ToString("C"));
                        }

                        if (includePricing)
                        {
                            // Sell Price (inc Tax)
                            csv.WriteField(item.TotalSalePrice.ToString("C"));
                        }

                        // Note
                        csv.WriteField(item.Note);

                        // END OF ROW
                        csv.NextRecord();
                    }
            }
        }


        #endregion // Public Methods





        #region Private Methods

        private bool TryGetFirstPartUsage(Dictionary<string, IList<PartUsage>> dictionary, string key, out PartUsage partUsage)
        {
                IList<PartUsage> entries;
                if (dictionary.TryGetValue(key, out entries) && (entries.Count > 0))
                {
                    partUsage = entries[0];
                    return true;
                }

            partUsage = null;
            return false;
        }

        private IList<PartUsage> AddPartUsageToGroup(Dictionary<string, IList<PartUsage>> dictionary, string key, PartUsage usage)
        {
            // STEP 1: Determine whether dictionary has an entry for the key
                IList<PartUsage> entries;
                if (!dictionary.TryGetValue(key, out entries))
                {
                    entries = new PartUsage[] { usage };
                    dictionary.Add(key, entries);
                }
                else if (!entries.Contains(usage))
                {
                    if (entries.IsReadOnly)
                    {
                        entries = new List<PartUsage>(entries);
                        dictionary[key] = entries;                        
                    }
                    entries.Add(usage);
                }

            return entries;
        }

        private IList<PartUsage> RemovePartUsageFromGroup(Dictionary<string, IList<PartUsage>> dictionary, string key, PartUsage usage)
        {
            // STEP 1: Determine whether dictionary has an entry for the key
                IList<PartUsage> entries;
                if (dictionary.TryGetValue(key, out entries))
                {
                    int idx = entries.IndexOf(usage);
                    if (idx > -1)
                    {
                        // Collection contains specified usage

                        if (entries.IsReadOnly && entries.Count == 1)
                        {
                            dictionary.Remove(key);
                        } else
                        {
                            entries.RemoveAt(idx);    
                        }
                    }
                }

            return entries;
        }


        private int DoExportCsv_SortPartsByComponent(PartUsage partUsage1, PartUsage partUsage2)
        {
            // Sort by Component
            int result = String.Compare(partUsage1.ComponentTitle, partUsage2.ComponentTitle, CultureInfo.InvariantCulture, CompareOptions.OrdinalIgnoreCase);
            if (result != 0)
                return result;

            // Within components, sort by part title
            return String.Compare(partUsage1.PartDefinition.Title, partUsage2.PartDefinition.Title, CultureInfo.InvariantCulture, CompareOptions.OrdinalIgnoreCase);
        }

        private int DoExportCsv_SortPartsByType(PartUsage partUsage1, PartUsage partUsage2)
        {
            // STEP 1: Sort by Supplier
                Supplier supplier1 = PartUsage.GetSupplier(partUsage1);
                Supplier supplier2 = PartUsage.GetSupplier(partUsage2);
                int result = String.Compare(supplier1.Title, supplier2.Title, CultureInfo.InvariantCulture, CompareOptions.OrdinalIgnoreCase);

                if (result != 0)
                    return result;

            // STEP 2: Sort by part description
                return String.Compare(PartUsage.GetPartTitle(partUsage1), PartUsage.GetPartTitle(partUsage2), CultureInfo.InvariantCulture, CompareOptions.OrdinalIgnoreCase);

            // Sort by supplier part number
            //return String.Compare(partUsage1.PartNumber, partUsage2.PartNumber, CultureInfo.InvariantCulture, CompareOptions.OrdinalIgnoreCase);
        }



        private BuildingModel.Component GetContextComponent(IExpressionElement element, BuildingModel.Component component)
        {
            if (component == null)
            {
                throw new ArgumentNullException("component");
            }

            // STEP 1: Try specified component
                if (element.ContextIsValid(component))
                {
                    return component;
                }

            // STEP 2: Try building
                if (element.ContextType == typeof(Building))
                {
                    return component.Building;
                }

            // STEP 3: Work our way up the heirarchy of components
                while (component.Parent != null && component.Parent != component)
                {
                    component = component.Parent;
                    if (element.ContextIsValid(component))
                    {
                        return component;
                    }
                }

            // RETURN: No context found
            return null;
        }


        protected override void OnEntityPropertyChanged(EntityPropertyChangedArgs e)
        {
            base.OnEntityPropertyChanged(e);

            switch (e.Property.Name)
            {
                case C_PROPNAME_Building:
                    this.Domain = this.Building.ProjectDomain ?? this.Building.Domain;
                    this.DomainPartsCatalog = DomainPartsCatalog.GetDomainPartsCatalogEffective(this.Domain);
                    break;
            }
        }

        protected override void OnEntityPropertyAssigned(EntityPropertyChangedArgs e)
        {
            base.OnEntityPropertyAssigned(e);

            switch (e.Property.Name)
            {
                case C_PROPNAME_Content:
                    CollectionPropertyChangedArgs args = Converters.CastTo<CollectionPropertyChangedArgs>(e);
                    CollectionPropertyValue.DetachCollectionPropertyEvents(Converters.CastTo<CollectionPropertyValue>(args.PreviousValue, ensureNonNull: false), null, OnContentItemAdded, OnContentItemRemoved, true );
                    CollectionPropertyValue.AttachCollectionPropertyEvents(Converters.CastTo<CollectionPropertyValue>(args.NewValue, ensureNonNull: false), null, OnContentItemAdded, OnContentItemRemoved, true);
                    break;
            }
        }

        private void OnContentItemRemoved(CollectionPropertyValue sender, CollectionPropertyItemRegistrationArgs e)
        {
            PartUsage item = Converters.CastTo<PartUsage>(e.Value);
            item.EntityPropertyChanged -= new EntityPropertyChangedEventHandler(OnPartUsageEntityPropertyChanged);

            this.RemovePartUsageFromGroup(this._contentsByAssemblyPartCombination, item.AssemblyPartCombinationGroupKey, item);
            this.RemovePartUsageFromGroup(this._contentsByPartCombination, item.PartCombinationGroupKey, item);

            this.InvalidateTotals();
        }

        private void OnContentItemAdded(CollectionPropertyValue sender, CollectionPropertyItemRegistrationArgs e)
        {
            PartUsage item = Converters.CastTo<PartUsage>(e.Value);
            item.EntityPropertyChanged += new EntityPropertyChangedEventHandler(OnPartUsageEntityPropertyChanged);

            this.AddPartUsageToGroup(this._contentsByAssemblyPartCombination, item.AssemblyPartCombinationGroupKey, item);
            this.AddPartUsageToGroup(this._contentsByPartCombination, item.PartCombinationGroupKey, item);

            this.InvalidateTotals();
        }

        private void OnPartUsageEntityPropertyChanged(Entity sender, EntityPropertyChangedArgs e)
        {
            if (
                (e.Property.Name == PartUsage.EntityType.PROPNAME_SupplierPart) 
                || (e.Property.Name == PartUsage.EntityType.PROPNAME_DisplayComponent) 
                || (e.Property.Name == PartQuantity.EntityType.PROPNAME_Part) 
                )
            {
                PartUsage item = Converters.CastTo<PartUsage>(e.Entity);

                this.RemovePartUsageFromGroup(this._contentsByAssemblyPartCombination, item.AssemblyPartCombinationGroupKey, item);
                this.RemovePartUsageFromGroup(this._contentsByPartCombination, item.PartCombinationGroupKey, item);

                this.AddPartUsageToGroup(this._contentsByAssemblyPartCombination, item.AssemblyPartCombinationGroupKey, item);
                this.AddPartUsageToGroup(this._contentsByPartCombination, item.PartCombinationGroupKey, item);
            }

            this.InvalidateTotals();
        }


        private void InvalidateTotals()
        {
            this._totalsByPartCombinationIsValid = false;
            this._totalsByPartCombinationList = null;
        }

        private string DoMergeNotes_TotalsByPartCombination(PartUsage baseUsage, PartUsage mergingUsage)
        {
            string noteLine = (mergingUsage.PartDefinitionPricingModel == PricingModel.Count)
                ? String.Format("{0} in {1}", mergingUsage.TotalQuantityEffective, mergingUsage.ComponentTitle)
                : String.Format("{0} in {1}", mergingUsage.CombinedQuantityFormatted, mergingUsage.ComponentTitle);

            if (!String.IsNullOrEmpty(mergingUsage.Note))
            {
                noteLine = mergingUsage.Note.Contains("\r\n") 
                    ? String.Concat(noteLine, "...\r\n", mergingUsage.Note) 
                    : String.Concat(noteLine, ": \"", mergingUsage.Note, "\"");
            }

            //string noteLine = (item.Quantity.IsEqualToModelDimension(1.0)) 
            //    ? String.Format("{0} in {1}", item.QuantityFormatted, item.ComponentTitle)
            //    : String.Format("{0}{1} in {2}", item.MultiplierFormatted, item.QuantityFormatted, item.ComponentTitle);

            return (String.IsNullOrEmpty(baseUsage.Note))
                ? noteLine
                : String.Concat(baseUsage.Note, "\r\n", noteLine);
        }

        #endregion  // Private methods







        #region Entity Type Definition

        public new class EntityType : Entity.EntityTypeBase
        {
            #region CMF Constants

            public static readonly Guid CMF_SCHEMAID = new Guid("8E844076-B5CD-4F33-8F59-3D2E610BF16B");

            public static readonly Guid CMF_CLASSID = new Guid("67608ABB-59F0-4BF2-AF95-20550E45CCFC");
            public static readonly string CMF_CLASSNAME = "ForeSite.Designer.MaterialList";

            public static readonly string PROPNAME_Content = MaterialList.C_PROPNAME_Content;
            public static readonly Guid PROPID_Content = new Guid("003F4F68-2C20-466E-8D9E-3125076C129E");

            public static readonly string PROPNAME_Building = MaterialList.C_PROPNAME_Building;
            public static readonly Guid PROPID_Building = new Guid("60C6450B-9A13-47AF-8825-289282206CC2");

            public static readonly string PROPNAME_DomainPartsCatalog = MaterialList.C_PROPNAME_DomainPartsCatalog;
            public static readonly Guid PROPID_DomainPartsCatalog = new Guid("BE9A6D1A-D02B-46F8-8E57-E16C172CE203");

            public static readonly string PROPNAME_Quotation = MaterialList.C_PROPNAME_Quotation;
            public static readonly Guid PROPID_Quotation = new Guid("18718F83-208A-4E42-B157-E967CE2A6FC5");

            public static readonly string PROPNAME_IsCurrent = MaterialList.C_PROPNAME_IsCurrent;
            public static readonly Guid PROPID_IsCurrent = new Guid("3C34B75C-EB5F-49A9-BB74-37266CD60001");

            #endregion // CMF Constants


            public EntityType(CMFSystem system)
                : base(system)
            {
            }

            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                return new MaterialList(environment, args);
            }

            protected override string DoGetDefaultClassName()
            {
                return CMF_CLASSNAME;
            }

            protected override void DoRegisterVirtualPropertiesSettings(Class entityClass)
            {
                CMFEnvironment environment = entityClass.Environment;

                // TODO: Remove this once CMF is updated
                    Property contentProperty = environment.Properties[PROPID_Content];
                    //contentProperty.CollectionIndexLinkedPropertyName = Mullion.EntityType.PROPNAME_Index;
                    contentProperty.CollectionParentLinkedPropertyName = PartUsage.EntityType.PROPNAME_Parent;
            }

            #region Storage Initialisation

            protected override OperationResult DoInitializeStorageProperties(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {

                new Property(environment)
                {
                    Id = PROPID_Building,
                    Domain = environment.Root,
                    Name = PROPNAME_Building,
                    InitialState = ObjectInitState.New,

                    Type = PropertyTypes.Simple,
                    ValueType = ValueTypes.EntityLink,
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

                new Property(environment)
                {
                    Id = PROPID_Quotation,
                    Domain = environment.Root,
                    Name = PROPNAME_Quotation,
                    InitialState = ObjectInitState.New,

                    Type = PropertyTypes.Simple,
                    ValueType = ValueTypes.EntityLink,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();

                new Property(environment)
                {
                    Id = PROPID_IsCurrent,
                    Domain = environment.Root,
                    Name = PROPNAME_IsCurrent,
                    InitialState = ObjectInitState.New,

                    Type = PropertyTypes.Simple,
                    ValueType = ValueTypes.Boolean,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();

                new Property(environment)
                {
                    Id = PROPID_Content,
                    Domain = environment.Root,
                    Name = PROPNAME_Content,
                    InitialState = ObjectInitState.New,

                    Type = PropertyTypes.OrderedChildEntity,
                    ValueType = ValueTypes.EntityChild,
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

                    Title = "Supplier Parts Catalogue",
                    Description = "Collection of parts offered by a single supplier",

                    PropertiesList = new[] 
                        {
                            environment.Properties[PROPID_Building],
                            environment.Properties[PROPID_DomainPartsCatalog],
                            environment.Properties[PROPID_Quotation],
                            environment.Properties[PROPID_IsCurrent],
                            environment.Properties[PROPID_Content],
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

                    BaseId = TitledEntity.EntityType.CMF_CLASSID,

                    Title = schema.Title,
                    Description = schema.Description,
                    EntityTypeClass = typeof(EntityType),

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
                //var pricingModelProperty = environment.Properties[PROPID_PricingModel];

                // STEP 2: Create new objects
                PropertySettings.SetDefaultPropertySettings(
                    PROPID_Building,
                    new SimplePropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Building",
                        Description = "Specifies which building the material list relates to",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                        //DefaultValue = null,
                    }
                );

                PropertySettings.SetDefaultPropertySettings(
                    PROPID_DomainPartsCatalog,
                    new SimplePropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Master Parts Catalogue",
                        Description = "Specifies which master (domain) parts catalogue the parts in this material list were sourced from",
                        IsUserVisible = true,
                        IsUserEditable = false,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                        //DefaultValue = null,
                    }
                );

                PropertySettings.SetDefaultPropertySettings(
                    PROPID_IsCurrent,
                    new SimplePropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Is Current?",
                        Description = "Flags whether the material list is up to date. This property will be No/False if the building has changed and the material list requires re-generation",
                        IsUserVisible = true,
                        IsUserEditable = false,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                        //DefaultValue = null,
                    }
                );

                PropertySettings.SetDefaultPropertySettings(
                    PROPID_Quotation,
                    new SimplePropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Quotation",
                        Description = "Specifies a target quotation, which the material list pricing will be sent to. User options for the quotation (such as any applied discounts) are examined when generating pricing.",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                        //DefaultValue = null,
                    }
                );

                PropertySettings.SetDefaultPropertySettings(
                    PROPID_Content,
                    new CollectionPropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Contents",
                        Description = "Parts in this material list",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsReadOnly = false,
                        IsGroupSettable = false,
                        DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                        MinimumItems = 0,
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
                    PROPID_Building,
                    new EntityValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        AllowedClassName = Building.EntityType.CMF_CLASSNAME,
                        IsOptional = false,
                    }
                );

                ValueSettings.SetDefaultValueSettings(
                    PROPID_DomainPartsCatalog,
                    new EntityValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        AllowedClassName = DomainPartsCatalog.EntityType.CMF_CLASSNAME,
                        IsOptional = false,
                    }
                );

                ValueSettings.SetDefaultValueSettings(
                    PROPID_Quotation,
                    new EntityValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        AllowedClassName = Quotation.EntityType.CMF_CLASSNAME,
                        IsOptional = true,
                    }
                );

                ValueSettings.SetDefaultValueSettings(
                    PROPID_IsCurrent,
                    new BooleanValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        NullValueIsAllowed = false,
                        DefaultValueNative = false
                    }
                );

                ValueSettings.SetDefaultValueSettings(
                    PROPID_Content,
                    new EntityValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        AllowedClassName = PartUsage.EntityType.CMF_CLASSNAME,
                        IsOptional = false,
                    }
                );

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            #endregion // Storage Initialisation

        }

        #endregion // Entity Type Definition
    }
}
