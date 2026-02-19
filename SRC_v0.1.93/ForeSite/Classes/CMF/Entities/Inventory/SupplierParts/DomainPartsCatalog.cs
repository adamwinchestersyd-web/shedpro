using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Text;
using ForeSite.CMF.Entities.Inventory.Parts;
using ForeSite.CMF.Storage;
using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.WindCode;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.DataTypes;
using Resolv.CMF.Schema.RSCMFV1;
using Resolv.CMF.Schema.ValueTypes;
using Resolv.CMF.Storage;
using Resolv.Extensions.System;

namespace ForeSite.CMF.Entities.Inventory.SupplierParts
{

    #region Supporting Types

    /// <summary>
    /// Wrapper class that holds information about a supplier part in the domain 
    /// catalogue, including information from the link that imports the supplier 
    /// part (such as price adjustments)
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public sealed class DomainPart<T> where T : SupplierPart
    {
        public DomainPart(T part, SupplierPartsCatalogLink partLink)
        {
            if (part == null)
                throw new ArgumentNullException("part");

            if (partLink == null)
                throw new ArgumentNullException("partLink");

            this.Part = part;
            this.PartLink = partLink;
        }


        public T Part { get; private set; }

        public SupplierPartsCatalogLink PartLink { get; private set; }


        public SupplierPartsCatalog PartCatalog
        {
            get { return this.Part.SupplierCatalog; }
        }

        public double PriceAdjustmentPercent
        {
            get { return this.PartLink.PriceAdjustmentPercent; }
        }


    }

    #endregion // Supporting Types

    public class DomainPartsCatalog : Entity, ITitledObject
    {
        #region Static Helper Methods

        public static double MarginToMarkupPercent(double margin)
        {
            return (margin / (100.0 - margin)) * 100.0;
        }

        public static double MarkupToMarginPercent(double markup)
        {
            return (markup / (100.0 + markup)) * 100.0;
        }

        #endregion // Static Helper Methods


        #region Domain parts Catalogue Query

        public static DomainPartsCatalog GetDomainPartsCatalogEffective(Domain domain)
        {
            // STEP 1: Validate args
                if (domain == null)
                {
                    throw new ArgumentNullException("domain", "Domain is required by GetDomainPartsCatalogEffective()");
                }

            // STEP 2: Use BuildingDesignEnvironment Cache if available
                // D.Scott: Disabled this code because BuildingDesignEnvironment.DomainPartsCatalog always uses the project's domain, which would ignore the domain argument passed to this method and may yield an unexpected result!
                //BuildingDesignEnvironment environment = domain.Environment as BuildingDesignEnvironment;
                //if (environment != null)
                //{
                //    return environment.DomainPartsCatalog;
                //}

            // STEP 3: Determine active catalogue
                DomainPartsCatalog catalog;
                MessageCollection messages = null;
                if (TryGetDomainPartsCatalogEffective(domain, out catalog, ref messages))
                {
                    return catalog;
                }

            // STEP 4: THROW Exception if no catalogue was found            
            throw new Exception(String.Concat("Could not get effective master parts catalogue for the domain/organisation \"", Entity.GetTitleOrName(domain), "\".", "\r\n", MessageCollection.GetMessageString(messages, includeDescription:true)));
        }

        public static bool TryGetDomainPartsCatalogEffective(Domain domain, out DomainPartsCatalog catalog, ref MessageCollection messages)
        {
            // STEP 1: Validate args & set working vars
                if (domain == null)
                {
                    throw new ArgumentNullException("domain");
                }

                CMFEnvironment environment = domain.Environment;
                if (environment == null)
                {
                    throw new ArgumentException("Domain not correctly initialised.");
                }

                var targetClass = environment.Classes[DomainPartsCatalog.EntityType.CMF_CLASSID];

            // STEP 2: Get all Domain Parts Catalogues visible in the specified domain
                catalog = null;
                IList<DomainPartsCatalog> catalogs = environment.Entities.GetEntitiesAs<DomainPartsCatalog>(domain, targetClass, subDomainLevels:0, parentDomainLevels:-1, subClassLevels:-1);

            // STEP 3: Resolve the most specific parts catalog
                if (catalogs.Count > 0)
                {
                    Domain catalogCandidateDomain = environment.Root;
                    foreach (DomainPartsCatalog catalogCandidate in catalogs)
                    {
                        if (!catalogCandidate.IsCurrent)
                            continue;

                        if ((catalog == null) || catalogCandidate.Domain.Equals(catalogCandidateDomain) || catalogCandidate.Domain.IsChildOf(catalogCandidateDomain))
                        {
                            catalogCandidateDomain = catalogCandidate.Domain;
                            catalog = catalogCandidate;
                        }
                    }
                }
                
            // STEP 4: RETURN: Success (if successful)
                if (catalog != null)
                {
                    return true;
                }

            // RETURN: Failure
            MessageCollection.Append(ref messages, MessageType.SystemError, String.Format("There is no master parts catalogue active for \"{0}\".", domain.GetTitleOrName()), "Ensure that there is at least one catalogue active for this organisation/domain and that the catalogue has not expired.", "ERR.NODOMAINPARTSCATALOG");
            return false;
        }

        

        #endregion // Domain parts Catalogue Query


        // TODO: Add date effective and end date (or implement these mechanisms in entity revisions)

        #region Constants

        internal const string C_PROPNAME_EffectiveDate = "DomainPartsCatalog.EffectiveDate";
        internal const string C_PROPNAME_ExpiryDate = "DomainPartsCatalog.ExpiryDate";

        internal const string C_PROPNAME_MarkupPercent = "DomainPartsCatalog.MarkupPercent";
        internal const string C_PROPNAME_MinimumMarkupPercent = "DomainPartsCatalog.MinimumMarkupPercent";

        internal const string C_PROPNAME_MarginPercent = "DomainPartsCatalog.MarginPercent";
        internal const string C_PROPNAME_MinimumMarginPercent = "DomainPartsCatalog.MinimumMarginPercent";

        internal const string C_PROPNAME_Content = "DomainPartsCatalog.Content";

        internal const string C_PROPNAME_RoyaltyOrganization = "DomainPartsCatalog.RoyaltyOrganization";
        internal const string C_PROPNAME_RoyaltyMarkupPercent = "DomainPartsCatalog.RoyaltyMarkupPercent";

        internal const string C_PROPNAME_RoyaltyMarginPercent = "DomainPartsCatalog.RoyaltyMarginPercent";


        internal static readonly Guid YLSMCatalogId = new Guid("CA516CE4-FEF9-41EF-AEA5-7013552379F2");
        internal static readonly Guid DesignerShedsCatalogId = new Guid("699F2D81-2AAE-478E-A677-762105341D9B");

        internal static readonly Guid AcmeShedsCatalogId = new Guid("9E89A70F-CF07-4B78-84E3-9FF71F00AB41");
        internal static readonly Guid AcmeShedsNoosaCatalogId = new Guid("844CAE82-71E3-4128-9E9E-A106EC0D3154");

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
        public DomainPartsCatalog(CMFEnvironment environment, EntityInitArgs args = null)
            : base(environment, environment.Root.Id, DomainPartsCatalog.EntityType.CMF_CLASSNAME, args)
        {

        }

        /// <summary>
        /// Constructor available to subclasses for instantiation using default entity class
        /// </summary>
        /// <param name="environment"></param>
        /// <param name="defaultDomainId">Default domain ID for entity and class reference</param>
        /// <param name="defaultClassName">Default class name to use. If a class is specified in the EntityInitArgs it will be used instead</param>
        /// <param name="args"></param>
        protected DomainPartsCatalog(CMFEnvironment environment, Guid defaultDomainId, string defaultClassName, EntityInitArgs args = null)
            : base(environment, defaultDomainId, defaultClassName, args)
        {
        }

        #endregion // Constructors





        #region Properties

        public DateTime? EffectiveDate
        {
            get { return this.GetSimpleDatePropertyValue(C_PROPNAME_EffectiveDate, includeTime: false, storeUtc: false, loadUnloaded: true, resolveInheritedValues: true); }
            set { this.SetSimpleDatePropertyValue(C_PROPNAME_EffectiveDate, value, includeTime: false, storeUtc: false); }
        }

        public DateTime? ExpiryDate
        {
            get { return this.GetSimpleDatePropertyValue(C_PROPNAME_ExpiryDate, includeTime: false, storeUtc: false, loadUnloaded: true, resolveInheritedValues: true); }
            set { this.SetSimpleDatePropertyValue(C_PROPNAME_ExpiryDate, value, includeTime: false, storeUtc: false); }
        }

        public double MarkupPercent //Convenience wrapper
        {
            get { return GetSimplePropertyValue(C_PROPNAME_MarkupPercent, 0.0, loadUnloaded: true, resolveInheritedValues: true); }
            set { SetSimplePropertyValue(C_PROPNAME_MarkupPercent, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public double MinimumMarkupPercent //Convenience wrapper
        {
            get { return GetSimplePropertyValue(C_PROPNAME_MinimumMarkupPercent, 0.0, loadUnloaded: true, resolveInheritedValues: true); }
            set { SetSimplePropertyValue(C_PROPNAME_MinimumMarkupPercent, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public double MarginPercent //Convenience wrapper
        {
            get { return GetSimplePropertyValue(C_PROPNAME_MarginPercent, 0.0, loadUnloaded: true, resolveInheritedValues: true); }
            set { SetSimplePropertyValue(C_PROPNAME_MarginPercent, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public double MinimumMarginPercent //Convenience wrapper
        {
            get { return GetSimplePropertyValue(C_PROPNAME_MinimumMarginPercent, 0.0, loadUnloaded: true, resolveInheritedValues: true); }
            set { SetSimplePropertyValue(C_PROPNAME_MinimumMarginPercent, value, PropertySetArgs.SystemSpecifiedValue); }
        }



        public Domain RoyaltyOrganization //Convenience wrapper
        {
            get { return GetSimplePropertyValue(C_PROPNAME_RoyaltyOrganization, (Domain)null, loadUnloaded: true, resolveInheritedValues: true); }
            set { SetSimplePropertyValue(C_PROPNAME_RoyaltyOrganization, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public double RoyaltyMarkupPercent //Convenience wrapper
        {
            get { return GetSimplePropertyValue(C_PROPNAME_RoyaltyMarkupPercent, 0.0, loadUnloaded: true, resolveInheritedValues: true); }
            set { SetSimplePropertyValue(C_PROPNAME_RoyaltyMarkupPercent, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public double RoyaltyMarginPercent //Convenience wrapper
        {
            get { return GetSimplePropertyValue(C_PROPNAME_RoyaltyMarginPercent, 0.0, loadUnloaded: true, resolveInheritedValues: true); }
            set { SetSimplePropertyValue(C_PROPNAME_RoyaltyMarginPercent, value, PropertySetArgs.SystemSpecifiedValue); }
        }








        public double MaximumDiscount
        {
            get
            {
                double markupMultiplier = 1.0 + (this.MarkupPercent / 100.0);
                double minimumMarkupMultiplier = 1.0 + (this.MinimumMarkupPercent / 100.0);

                // RETURN: Percentage reduction from markup multiplier to minimum markup multiplier
                return (1.0 - (minimumMarkupMultiplier / markupMultiplier)) * 100.0;
            }
        }


        public OrderedChildEntityPropertyValue Content //Convenience wrapper
        {
            get { return (OrderedChildEntityPropertyValue)GetPropertyValue(C_PROPNAME_Content, loadUnloaded: true, resolveInheritedValues: true); }
            set { SetPropertyValue(C_PROPNAME_Content, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public IList<SupplierPartsCatalogLink> ContentList
        {
            get { return this.Content.ToArrayOf<SupplierPartsCatalogLink>(); }
            set { this.Content.SetValues(value); }
        }

        #endregion

        protected override OperationResult DoValidatePropertyValue(PropertyValue value, ref PropertyValuePolicy policy, ref MessageCollection validationMessages)
        {
            // STEP 1: Handle built-in validation
                OperationResult result = base.DoValidatePropertyValue(value, ref policy, ref validationMessages);
                if (!result.IsSuccess())
                {
                    return result;
                }

            // STEP 2: Additional special-case rules
                switch (value.Property.Name)
                {
                    case C_PROPNAME_EffectiveDate:
                    case C_PROPNAME_ExpiryDate:
                        return ValidateSimpleDateProperty(value as SimplePropertyValue, ref policy, false, false, ref validationMessages);
                }

            // RETURN: Result of base validation
            return result;
        }


        public bool IsCurrent
        {
            get
            {
                if (this.EffectiveDate != null && this.EffectiveDate.Value > DateTime.Now)
                    return false;

                if (this.ExpiryDate != null && this.ExpiryDate.Value < DateTime.Now)
                    return false;

                return true;
            }
        }


        #region Implementation of ITitledObject

        public string DomainTitle
        {
            get
            {
                var domain = this.Domain;
                return (domain != null) ? domain.Title : "(No Domain)";
            }
        }

        public string Title
        {
            get
            {
                DateTime? effectiveDate = this.EffectiveDate;
                DateTime? expiryDate = this.ExpiryDate;

                string effectiveDateLabel = (effectiveDate == null) ? null : String.Concat("from: ", effectiveDate.Value.ToString("d-MMM-yyyy"));
                string expiryDateLabel = (expiryDate == null) ? null : String.Concat("to: ", expiryDate.Value.ToString("d-MMM-yyyy"));

                string dateRangeLabel = effectiveDateLabel;
                if (!String.IsNullOrEmpty(dateRangeLabel) && !String.IsNullOrEmpty(expiryDateLabel))
                {
                    dateRangeLabel = String.Concat(effectiveDateLabel, ", ", expiryDateLabel);
                } else if (!String.IsNullOrEmpty(expiryDateLabel))
                {
                    dateRangeLabel = expiryDateLabel;
                }
                if (String.IsNullOrEmpty(dateRangeLabel))
                {
                    dateRangeLabel = "no expiry";
                }


                return String.Concat(this.DomainTitle, " (", dateRangeLabel, ")");
            }
            set { throw new ReadOnlyException(); }
        }

        public bool TitleIsEditable
        {
            get { return false; }
        }

        public string Description
        {
            get
            {
                if (this.Domain == null)
                    return "";

                return String.Format("Complete Parts Collection for \"{0}\" domain", this.Domain.Title);
            }
            set { throw new ReadOnlyException(); }
        }

        public bool DescriptionIsEditable
        {
            get { return false; }
        }

        #endregion


        public static IList<T> GetSupplierPartsAs<T>(Class partClass, Domain domain, int partSubClassLevels = -1, int limitResultCount = -1)
            where T : SupplierPart
        {
            DomainPartsCatalog domainCatalog = DomainPartsCatalog.GetDomainPartsCatalogEffective(domain);
            return domainCatalog.GetSupplierPartsAs<T>(partClass, partSubClassLevels, limitResultCount);
        }


        public static T GetFirstSupplierPartAs<T>(Part masterPart, Domain domain)
            where T : SupplierPart
        {
            T[] result = GetSupplierPartsAs<T>(masterPart, domain, 1);
            return (result.Length > 0) ? result[0] : null;
        }

        public static T[] GetSupplierPartsAs<T>(Part masterPart, Domain domain, int limitResultCount = -1)
            where T : SupplierPart
        {
            DomainPartsCatalog domainCatalog = DomainPartsCatalog.GetDomainPartsCatalogEffective(domain);
            return (domainCatalog != null) 
                ? domainCatalog.GetSupplierPartsAs<T>(masterPart, limitResultCount)
                : new T[0];
        }



        /// <summary>
        /// Returns all supplier parts of a specified type
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="partClass"></param>
        /// <param name="partSubClassLevels">Number of derived part classes to include. 0 for specified class only, -1 for unlimited child classes</param>
        /// <param name="limitResultCount"></param>
        /// <returns></returns>
        public IList<T> GetSupplierPartsAs<T>(Class partClass, int partSubClassLevels = -1, int limitResultCount = -1)
            where T : SupplierPart
        {
            // STEP 1: Validate arguments
                if (partClass == null)
                {
                    throw new ArgumentNullException("partClass");
                }

            // STEP 2: Get all supplier parts of the specified part class 
                CMFEnvironment environment = this.Environment;
                IList<T> items = environment.Entities.GetEntitiesAs<T>(this.Domain, partClass, -1, -1, partSubClassLevels);

            // STEP 3: Get index of catalogs that are imported into this domain catalog
                var catalogsIndex = this.GetSupplierCatalogsIndex();

            // STEP 4: Build result list
                // 4a) Limit result size if asked
                    int resultCount = (limitResultCount > -1)
                        ? Math.Min(items.Count, limitResultCount)
                        : items.Count;

                    List<T> result = new List<T>(resultCount);

                // 4b) Filter results returned from domain
                    foreach (T item in items)
                    {
                        if (result.Count > resultCount)
                        {
                            // Result limit reached
                            break;
                        }

                        if (item.SupplierCatalog == null)
                        {
                            continue;
                        }

                        if (catalogsIndex.ContainsKey(item.SupplierCatalog.Id))
                        {
                            result.Add(item);
                        }
                    }

            // RETURN: All parts in domain
            return result;
        }


        private Dictionary<Guid, SupplierPartsCatalogLink> GetSupplierCatalogsIndex()
        {
            var result = new Dictionary<Guid, SupplierPartsCatalogLink>(this.Content.Count);

            foreach (var item in this.Content.GetValuesEntitiesAs<SupplierPartsCatalogLink>())
            {
                if (item.Catalog == null)
                    continue;

                result[item.Catalog.Id] = item;
            }

            return result;
        }





        public T[] GetSupplierPartsAs<T>(Part masterPart, int limitResultCount = -1)
            where T : SupplierPart
        {
            IList<DomainPart<T>> domainParts = this.GetDomainPartsAs<T>(masterPart, limitResultCount);

            T[] result = new T[domainParts.Count];
            for (int i = 0; i < domainParts.Count; i++)
            {
                DomainPart<T> domainPart = domainParts[i];
                result[i] = domainPart.Part;
            }

            return result;
        }




        


        public DomainPart<T> GetFirstDomainPartAs<T>(Part masterPart)
            where T : SupplierPart
        {
            IList<DomainPart<T>> result = GetDomainPartsAs<T>(masterPart, 1);
            return (result.Count > 0) ? result[0] : null;
        }

        public IList<DomainPart<T>> GetDomainPartsAs<T>(Part masterPart)
            where T : SupplierPart
        {
            return GetDomainPartsAs<T>(masterPart, -1);
        }


        private IList<DomainPart<T>> GetDomainPartsAs<T>(Part masterPart, int limitResultCount)
            where T : SupplierPart
        {
            // STEP 1: Validate Arguments
                if (masterPart == null)
                    throw new ArgumentNullException("masterPart");

            // STEP 2: Get all matching supplier parts, up to the specified limit
                List<DomainPart<T>> result = new List<DomainPart<T>>((limitResultCount > -1) ? limitResultCount : 5);

                foreach (SupplierPartsCatalogLink catalogLink in this.Content.GetValuesEntitiesAs<SupplierPartsCatalogLink>())
                {
                    if (limitResultCount >= 0 && result.Count >= limitResultCount)
                        break;

                    AppendSupplierPartsAs(catalogLink, masterPart, limitResultCount, result);
                }

            // RETURN: Collection of domain parts matching the specified master part
            return result;
        }


        private static int AppendSupplierPartsAs<T>(SupplierPartsCatalogLink partsLink, Part masterPart, int limitResultCount, IList<DomainPart<T>> result)
            where T : SupplierPart
        {
            // STEP 1: Validate arguments
                if (result == null)
                    throw new ArgumentNullException("result");

                if (partsLink == null)
                    throw new ArgumentNullException("partsLink");

                SupplierPartsCatalog catalog = partsLink.Catalog;
                if (catalog == null)
                    return 0;


            // STEP 2: Determine whether the specified master part has an entry in the specified catalogue
                ISupplierPartsCatalogEntry entry;
                string contentKey = catalog.GetContentKey(masterPart);
                if (String.IsNullOrEmpty(contentKey) || !catalog.Content.TryGetValueAs<ISupplierPartsCatalogEntry>(contentKey, out entry))
                {
                    return 0;
                }

            // STEP 3: Append each supplier part found
                int addedCount = 0;

                for (int i = 0; i < entry.SupplierPartsCount; i++)
                {
                    T supplierPart = entry[i] as T;
                    if (supplierPart != null)
                    {
                        if (limitResultCount > 0 && result.Count >= limitResultCount)
                        {
                            break;
                        }

                        result.Add(new DomainPart<T>(supplierPart, partsLink));
                        addedCount++;
                    }
                }

            // RETURN: Number of matching supplier parts appended from this catalogue
            return addedCount;
        }




        protected override void OnEntityPropertyChanged(EntityPropertyChangedArgs e)
        {
            // STEP 1: Carry out base actions
                base.OnEntityPropertyChanged(e);

            // STEP 2: RAISE change events for derived properties
                switch (e.Property.Name)
                {
                    case C_PROPNAME_MarkupPercent:
                    case C_PROPNAME_MinimumMarkupPercent:
                    case C_PROPNAME_RoyaltyMarkupPercent:
                        this.OnMarkupOrMarginPropertyChanged(e, MarkupToMarginPercent);
                        break;

                    case C_PROPNAME_MarginPercent:
                    case C_PROPNAME_MinimumMarginPercent:
                    case C_PROPNAME_RoyaltyMarginPercent:
                        this.OnMarkupOrMarginPropertyChanged(e, MarginToMarkupPercent);
                        break;
            }
        }



        private void OnMarkupOrMarginPropertyChanged(EntityPropertyChangedArgs e, Func<double, double> converter)
        {
            // STEP 1: Get linked property value
                string relatedPropertyName = GetRelatedPropertyName(e.Property.Name);
                if (String.IsNullOrEmpty(relatedPropertyName)) return;
                double relatedPropertyValue = converter(this.GetSimplePropertyValue(e.Property.Name, 0.0));

            // STEP 2: If linked property value is *near* the desired value then do not update (this 
            //         will prevent endless loops due to floating point rounding errors)
                if (this.GetSimplePropertyValue(relatedPropertyName, 0.0).IsEQ(relatedPropertyValue, FloatValueType.Instance.PrecisionDefault))
                    return;

            // STEP 3: Update linked property value
                this.SetSimplePropertyValue(relatedPropertyName, relatedPropertyValue);
        }


        // Update Virtual Properties on linked property change
        //private void OnMarkupPropertyChanged(EntityPropertyChangedArgs e)
        //{
        //    // STEP 1: Get native property change args
        //        SimplePropertyChangedArgs propertyChangedArgs = e as SimplePropertyChangedArgs;
        //        if (propertyChangedArgs == null)
        //        {
        //            return;
        //        }

        //    // STEP 2: Determine which property is linked to the changed markup property
        //        //Property relatedProperty;
        //        //if (!this.Class.TryGetProperty(GetRelatedVirtualPropertyName(e.Property.Name), out relatedProperty))
        //        //{
        //        //    return;
        //        //}
        //        string relatedPropertyName = GetRelatedVirtualPropertyName(e.Property.Name);
        //        if (string.IsNullOrEmpty(relatedPropertyName))
        //        {
        //            return;
        //        }

        //    // STEP 3: Transform values
        //        double previousMarkupValue = propertyChangedArgs.PreviousValue.GetValueAs<double>(0.0);
        //        double markupValue = propertyChangedArgs.NewValue.GetValueAs<double>(0.0);

        //        //this.GetSimplePropertyValue(e.Property.Name, 0.0);
        //        double previousMarginValue = MarkupToMarginPercent(previousMarkupValue);
        //        double marginValue = MarkupToMarginPercent(markupValue);

        //    // STEP 4: Get changed args for related property value
        //        SimplePropertyChangedArgs marginChangedArgs = new SimplePropertyChangedArgs(e.Entity, relatedPropertyName, previousMarginValue, marginValue, EntityPropertyChangeType.ValueChanged, e.Flags);

        //    // STEP 5: RAISE changed event
        //        this.OnEntityPropertyChanged(marginChangedArgs);
        //}


        private static string GetRelatedPropertyName(string propertyName)
        {
            switch (propertyName)
            {
                case C_PROPNAME_MarginPercent:
                    return C_PROPNAME_MarkupPercent;

                case C_PROPNAME_MinimumMarginPercent:
                    return C_PROPNAME_MinimumMarkupPercent;

                case C_PROPNAME_RoyaltyMarginPercent:
                    return C_PROPNAME_RoyaltyMarkupPercent;

                case C_PROPNAME_MarkupPercent:
                    return C_PROPNAME_MarginPercent;

                case C_PROPNAME_MinimumMarkupPercent:
                    return C_PROPNAME_MinimumMarginPercent;

                case C_PROPNAME_RoyaltyMarkupPercent:
                    return C_PROPNAME_RoyaltyMarginPercent;
            }

            return null;
        }


        #region Entity Type Definition

        public new class EntityType : Entity.EntityTypeBase
        {
            #region CMF Constants

            public static readonly Guid CMF_SCHEMAID = new Guid("584E539A-A378-406B-A91A-2DE50C075158");

            public static readonly Guid CMF_CLASSID = new Guid("C3AD4FC7-C69A-4395-86A0-02DB60CAC99E");
            public static readonly string CMF_CLASSNAME = "ForeSite.Inventory.DomainPartsCatalog";

            #region CMF Properties
            public static readonly string PROPNAME_Content = DomainPartsCatalog.C_PROPNAME_Content;
            public static readonly Guid PROPID_Content = new Guid("D191E7BA-2683-4F38-9565-FB1839647A8B");

            public static readonly string PROPNAME_EffectiveDate = DomainPartsCatalog.C_PROPNAME_EffectiveDate;
            public static readonly Guid PROPID_EffectiveDate = new Guid("5C1C0432-EAF9-4494-9046-70F75CF61C2F");

            public static readonly string PROPNAME_ExpiryDate = DomainPartsCatalog.C_PROPNAME_ExpiryDate;
            public static readonly Guid PROPID_ExpiryDate = new Guid("80FA73F7-6637-411D-900C-1959D8D17902");

            public static readonly string PROPNAME_MarkupPercent = C_PROPNAME_MarkupPercent;
            public static readonly Guid PROPID_MarkupPercent = new Guid("F6850BBC-AD09-45DC-A3A9-89CBF4B7B1D8");

            public static readonly string PROPNAME_MinimumMarkupPercent = C_PROPNAME_MinimumMarkupPercent;
            public static readonly Guid PROPID_MinimumMarkupPercent = new Guid("577BD84F-E73D-4E69-B3EE-C2056A9745FA");


            public static readonly string PROPNAME_RoyaltyOrganization = C_PROPNAME_RoyaltyOrganization;
            public static readonly Guid PROPID_RoyaltyOrganization = new Guid("50EF45D1-F07F-475B-A7E0-A4C1B2CCC7E2");

            public static readonly string PROPNAME_RoyaltyMarkupPercent = C_PROPNAME_RoyaltyMarkupPercent;
            public static readonly Guid PROPID_RoyaltyMarkupPercent = new Guid("BCBC8D75-1911-42F9-8EF5-704894E9A586");

            public static readonly string PROPNAME_MarginPercent = C_PROPNAME_MarginPercent;
            public static readonly Guid PROPID_MarginPercent = new Guid("B50EE992-5ABF-401A-9CB6-A773BFE47DDD");

            public static readonly string PROPNAME_MinimumMarginPercent = C_PROPNAME_MinimumMarginPercent;
            public static readonly Guid PROPID_MinimumMarginPercent = new Guid("835ECB9A-B4EF-4775-97BA-9ADA2ADF7851");

            public static readonly string PROPNAME_RoyaltyMarginPercent = C_PROPNAME_RoyaltyMarginPercent;
            public static readonly Guid PROPID_RoyaltyMarginPercent = new Guid("1716BE32-64B5-4C7B-AE3D-CFA664534700");

            #endregion // CMF Properties


            #region Virtual Properties
            #endregion // Virtual Properties


            #endregion // CMF Constants


            public EntityType(CMFSystem system)
                : base(system)
            {
            }

            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                return new DomainPartsCatalog(environment, args);
            }

            protected override string DoGetDefaultClassName()
            {
                return CMF_CLASSNAME;
            }


            protected override void DoRegisterVirtualPropertiesSettings(Class entityClass)
            {
                var environment = entityClass.Environment;

                // Override Domain Property settings
                entityClass.RegisterPropertySettings(
                    entityClass.GetProperty(PROPNAME_Domain),
                    new SimplePropertySettings(environment, new EntityInitArgs(ObjectInitState.Virtual))
                    {
                        Domain = entityClass.Domain,
                        Title = "Domain / Organisation",
                        Description = "Specifies the highest level that this master parts catalogue may apply. Each master parts catalogue may be overridden by a catalogue linked to a lower level domain or organisation.",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                        ValueSettings = new EntityValueSettings(environment, new EntityInitArgs(ObjectInitState.Virtual))
                        {
                            AllowedClassName = Domain.EntityType.CMF_CLASSNAME,
                            IsOptional = false
                        }
                    }
                );


                

            }


            #region Storage Initialisation

            protected override OperationResult DoInitializeStorageProperties(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                new Property(environment)
                {
                    Id = PROPID_EffectiveDate,
                    Domain = environment.Root,
                    Name = PROPNAME_EffectiveDate,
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
                    Id = PROPID_MarkupPercent,
                    Domain = environment.Root,
                    Name = PROPNAME_MarkupPercent,
                    InitialState = ObjectInitState.New,

                    Type = PropertyTypes.Simple,
                    ValueType = ValueTypes.Float,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();


                new Property(environment)
                {
                    Id = PROPID_MarginPercent,
                    Domain = environment.Root,
                    Name = PROPNAME_MarginPercent,
                    InitialState = ObjectInitState.New,

                    Type = PropertyTypes.Simple,
                    ValueType = ValueTypes.Float,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();


                new Property(environment)
                    {
                        Id = PROPID_MinimumMarginPercent,
                        Domain = environment.Root,
                        Name = PROPNAME_MinimumMarginPercent,
                        InitialState = ObjectInitState.New,

                        Type = PropertyTypes.Simple,
                        ValueType = ValueTypes.Float,
                        StorageType = PropertyStorageType.CMFStorage,
                    }.Save();

                new Property(environment)
                {
                    Id = PROPID_MinimumMarkupPercent,
                    Domain = environment.Root,
                    Name = PROPNAME_MinimumMarkupPercent,
                    InitialState = ObjectInitState.New,

                    Type = PropertyTypes.Simple,
                    ValueType = ValueTypes.Float,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();




                new Property(environment)
                {
                    Id = PROPID_RoyaltyOrganization,
                    Domain = environment.Root,
                    Name = PROPNAME_RoyaltyOrganization,
                    InitialState = ObjectInitState.New,

                    Type = PropertyTypes.Simple,
                    ValueType = ValueTypes.EntityLink,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();


                new Property(environment)
                {
                    Id = PROPID_RoyaltyMarkupPercent,
                    Domain = environment.Root,
                    Name = PROPNAME_RoyaltyMarkupPercent,
                    InitialState = ObjectInitState.New,

                    Type = PropertyTypes.Simple,
                    ValueType = ValueTypes.Float,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();

                new Property(environment)
                {
                    Id = PROPID_RoyaltyMarginPercent,
                    Domain = environment.Root,
                    Name = PROPNAME_RoyaltyMarginPercent,
                    InitialState = ObjectInitState.New,

                    Type = PropertyTypes.Simple,
                    ValueType = ValueTypes.Float,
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

                    Title = "Domain Parts Catalogue",
                    Description = "Complete collection of all possible parts, mapped to suppliers along with pricing details",

                    PropertiesList = new[] 
                        {
                            environment.Properties[PROPID_EffectiveDate],
                            environment.Properties[PROPID_ExpiryDate],

                            environment.Properties[PROPID_MarkupPercent],
                            environment.Properties[PROPID_MarginPercent],
                            environment.Properties[PROPID_MinimumMarkupPercent],
                            environment.Properties[PROPID_MinimumMarginPercent],

                            environment.Properties[PROPID_RoyaltyOrganization],
                            environment.Properties[PROPID_RoyaltyMarkupPercent],
                            environment.Properties[PROPID_RoyaltyMarginPercent],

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

                        BaseId = Entity.EntityType.CMF_CLASSID,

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
                        PROPID_EffectiveDate,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Effective Date",
                            Description = "Date this quotation is valid until. If not accepted by this date, then the quotation will be considered void.",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = false,
                            DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                                //DefaultValue = null,
                            }
                    );

                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_ExpiryDate,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Expiry Date",
                            Description = "Date this master parts catalogue ceases to be in effect. This should be set to the earliest supplier pricing expiry.",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = false,
                            DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                                //DefaultValue = null,
                            }
                    );

                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_MarkupPercent,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Default Markup (%)",
                            Description = "Specifies a markup to apply to the adjusted supplier pricing. The percentage is expressed as a percentage of the adjusted cost price. e.g. if the part costs, $10, and the adjustment percentage is 50% (making the adjusted cost price $15), then a markup of 100% would bill the customer $30 for the part.",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                            DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                            //DefaultValue = null,
                        }
                    );

                PropertySettings.SetDefaultPropertySettings(
                    PROPID_MarginPercent,
                    new SimplePropertySettings(environment, new EntityInitArgs(ObjectInitState.New))
                    {
                        Title = "Default Margin (%)",
                        Description = "Specify the default gross profit margin to be maintained (this updates the default markup and vice-versa).",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                    }
                );


                PropertySettings.SetDefaultPropertySettings(
                        PROPID_MinimumMarkupPercent,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Minimum Markup Allowable (%)",
                            Description = "Prevents per-project discounting of pricing below a certain level. As with the markup percentage, this is expressed as a percentage of the adjusted cost price. Salespeople will not be allowed to apply discounts that would lower the sell price below this markup.",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                            DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                            //DefaultValue = null,
                        }
                    );



                PropertySettings.SetDefaultPropertySettings(
                    PROPID_MinimumMarginPercent,
                    new SimplePropertySettings(environment, new EntityInitArgs(ObjectInitState.New))
                    {
                        Title = "Minimum Margin Allowable (%)",
                        Description = "Specify the lowest allowable gross profit margin (this updates the minimum markup and vice-versa).",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                    }
                );


                PropertySettings.SetDefaultPropertySettings(
                    PROPID_RoyaltyOrganization,
                    new SimplePropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Royalty Payable To",
                        Description = "If royalties (e.g. franchise fees) are to be paid to a parent organisation, choose that organisation here.",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                            //DefaultValue = null,
                        }
                );


                PropertySettings.SetDefaultPropertySettings(
                        PROPID_RoyaltyMarkupPercent,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Royalty Markup (%)",
                            Description = "Specifies a markup applied to the supplier cost of all parts, to be paid as a royalty to the specified royalty organisation. The markup for the agent organisation is then applied to this new 'cost' price.",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                            DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                                //DefaultValue = null,
                            }
                    );


                PropertySettings.SetDefaultPropertySettings(
                    PROPID_RoyaltyMarginPercent,
                    new SimplePropertySettings(environment, new EntityInitArgs(ObjectInitState.New))
                    {
                        Title = "Royalty Margin (%)",
                        Description = "Specify the margin to be allocated to royalties for the franchisor (if applicable). The default and minimum markups are then applied to this new 'cost' price.",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                    }
                );


                PropertySettings.SetDefaultPropertySettings(
                        PROPID_Content,
                        new CollectionPropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Contents",
                            Description = "Supplier Parts Catalogues",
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
                        PROPID_EffectiveDate,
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
                        PROPID_MarkupPercent,
                        new NumericValueSettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            AllowedRange = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 1000.0),
                            IsOptional = false,
                            DefaultValueNative = 0.0,
                        }
                    );

                    ValueSettings.SetDefaultValueSettings(
                        PROPID_MarginPercent,
                        new NumericValueSettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            AllowedRange = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 1000.0),
                            IsOptional = false,
                            DefaultValueNative = 0.0,
                        }
                    );


                    ValueSettings.SetDefaultValueSettings(
                        PROPID_MinimumMarkupPercent,
                        new NumericValueSettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            AllowedRange = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 1000.0),
                            IsOptional = false,
                            DefaultValueNative = 0.0,
                        }
                    );

                    ValueSettings.SetDefaultValueSettings(
                        PROPID_MinimumMarginPercent,
                        new NumericValueSettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            AllowedRange = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 1000.0),
                            IsOptional = false,
                            DefaultValueNative = 0.0,
                        }
                    );


                    ValueSettings.SetDefaultValueSettings(
                        PROPID_RoyaltyOrganization,
                        new EntityValueSettings(environment, new EntityInitArgs(ObjectInitState.New))
                        {
                            AllowedClassName = Domain.EntityType.CMF_CLASSNAME,
                            IsOptional = true
                        }
                    );

                    ValueSettings.SetDefaultValueSettings(
                        PROPID_RoyaltyMarkupPercent,
                        new NumericValueSettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            AllowedRange = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 1000.0),
                            IsOptional = false,
                            DefaultValueNative = 0.0,
                        }
                    );

                    ValueSettings.SetDefaultValueSettings(
                        PROPID_RoyaltyMarginPercent,
                        new NumericValueSettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            AllowedRange = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 1000.0),
                            IsOptional = false,
                            DefaultValueNative = 0.0,
                        }
                    );



                    ValueSettings.SetDefaultValueSettings(
                        PROPID_Content,
                        new EntityValueSettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            AllowedClassName = SupplierPartsCatalogLink.EntityType.CMF_CLASSNAME,
                            IsOptional = false,
                        }
                    );

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeEntities(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // RETURN: SUCCESS
                return OperationResult.Success;
            }

            #endregion // Storage Initialisation

        }

        #endregion // Entity Type Definition
    }
}
