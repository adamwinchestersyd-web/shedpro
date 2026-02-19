using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using ForeSite.CMF.Entities.Inventory.Attributes;
using ForeSite.CMF.Entities.Inventory.Parts;
using ForeSite.CMF.Entities.Inventory.Parts.Floors;
using ForeSite.CMF.Entities.Inventory.Parts.Hardware;
using ForeSite.CMF.Entities.Inventory.Parts.LinearMetal;
using ForeSite.CMF.Entities.Inventory.Parts.Openings;
using ForeSite.CMF.Entities.Inventory.Parts.SheetMetal;
using ForeSite.Designer.BuildingModel.Conditions;
using ForeSite.Designer.WindCode;
using Microsoft.VisualBasic.FileIO;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Entities.Location;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.DataTypes;
using Resolv.CMF.Schema.RSCMFV1;
using Resolv.CMF.Storage;
using Resolv.CMF.Storage.Importers;
using Resolv.Extensions.System;

namespace ForeSite.CMF.Entities.Inventory.SupplierParts
{
    public class SupplierPartsCatalog : TitledEntity
    {

        #region Constants

        private const string PROPNAME_Content = "SupplierPartsCatalog.Content";
        private const string PROPNAME_Supplier = "ForeSite.Supplier";
        //private const string PROPNAME_Price = "Part.Price";



        internal static readonly Guid LaborCatalogId = new Guid("BF5607A0-22DA-49E7-8FE3-6742C1D4F803");

        internal static readonly Guid LysaghtCatalogId = new Guid("22824159-B419-4F30-8008-6DD507A02B52");
        internal static readonly Guid BDRadCatalogId = new Guid("A35B497D-4D47-4A26-A7B6-17D2BBD06E53");
        internal static readonly Guid LysaghtRadCatalogId = new Guid("90341B1A-1417-49E0-BCC2-441312AE67D1");

        internal static readonly Guid AllviewWindowCatalogId = new Guid("011D7CE8-67DA-495D-B3A8-2D1A010376DC");
        internal static readonly Guid CustomerWindowCatalogId = new Guid("30231A1E-8E3B-448F-AE36-EB884DCC0D35");

        internal static readonly Guid StramitCatalogId = new Guid("EFE80FE7-FBDC-4A8D-BD42-4B9605BE805F");
        internal static readonly Guid TaureanRadCatalogId = new Guid("8D9E7688-9775-43A7-AA42-D96663CCF0CA");

        internal static readonly Guid ConcreteCatalogId = new Guid("89E6F5A4-13A7-41C9-8BDE-C46EEB6FC3B9");

        #endregion


        // Index of Supplier parts and variations by part number
        private Dictionary<String, IPart> _partsByNumberIndex;
        private int _partsByNumberIndexAveragePartNumberLength;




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
        public SupplierPartsCatalog(CMFEnvironment environment, EntityInitArgs args = null)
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
        protected SupplierPartsCatalog(CMFEnvironment environment, Guid defaultDomainId, string defaultClassName, EntityInitArgs args = null) 
            : base(environment, defaultDomainId, defaultClassName, args)
        {
        }

        #endregion // Constructors


        public IEnumerable<IPart> PartsAndVariations
        {
            get
            {
                foreach (ISupplierPartsCatalogEntry entry in this.Content.GetValuesAs<ISupplierPartsCatalogEntry>())
                {
                    for (int i = 0; i < entry.SupplierPartsCount; i++)
                    {
                        SupplierPart part = entry[i];
                        yield return part;


                        foreach (
                            SupplierPartVariation variation in
                            part.Variations.GetValuesEntitiesAs<SupplierPartVariation>())
                        {
                            yield return variation;
                        }
                    }
                }
                
            }
        }



        #region Properties

        public Supplier Supplier //Convenience wrapper
        {
            get { return GetSimplePropertyValue(PROPNAME_Supplier, (Supplier)null, loadUnloaded:true, resolveInheritedValues:true); }
            set { SetSimplePropertyValue(PROPNAME_Supplier, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public AssociativeChildEntityPropertyValue Content //Convenience wrapper
        {
            get { return (AssociativeChildEntityPropertyValue)GetPropertyValue(PROPNAME_Content, loadUnloaded: true, resolveInheritedValues: true); }
            set { SetPropertyValue(PROPNAME_Content, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        #endregion


        public int ImportParts(string csvData, Class entityClass = null)
        {
            // STEP 1: Check / cooerce arguments
                // 1a) Default to GenericSupplierPart unless caller specifies another class
                    if (entityClass == null)
                    {
                        entityClass = this.Environment.Classes[GenericSupplierPart.EntityType.CMF_CLASSID];
                    }
            

            CSVImporter importer = new CSVImporter(
                entityClass,
                new string[]
                {
                    "SupplierPartNumber",
                    "PartNumber",

                    "PartTitle",

                    "UnitQty",
                    "UnitPrice",
                    "UnitIncrement",
                    "MinimumQuantity",
                    "UnitOptions"
                },
                new string[]
                    {
                        Part.EntityType.PROPNAME_PartNumber, 
                        SupplierPart.EntityType.PROPNAME_Part,

                        Part.EntityType.PROPNAME_PartTitle,

                        SupplierPart.EntityType.PROPNAME_UnitPriceQuantity, 
                        SupplierPart.EntityType.PROPNAME_UnitPrice,
                        SupplierPart.EntityType.PROPNAME_UnitIncrement,
                        SupplierPart.EntityType.PROPNAME_MinimumQuantity,
                        SupplierPart.EntityType.PROPNAME_UnitOptions,
                    }
                );

            importer.PropertyValuePreFilter = ImportParts_PropertyValuePreFilter;
            importer.EntityFilter = ImportParts_EntityFilter;


            int partsImported = 0;

            IList<SupplierPart> entities = importer.ImportEntitiesFromString<SupplierPart>(csvData);
            foreach (SupplierPart entity in entities)
            {
                if (entity.Part == null)
                    continue;

                this.AddSupplierPart(entity.Part, entity);
                partsImported++;
            }


            return partsImported;
        }

        private void ImportParts_EntityFilter(ref Entity entity)
        {
            // Ensure that UnitIncrement is assigned
            SupplierPart part = entity as SupplierPart;
            if (part == null)
                return;

            // By-Count parts that are supplied in sets should have their unit increments respect the pack quantity
            if (part.PricingModel == PricingModel.Count && part.UnitPriceQuantity != 1.0)
            {
                part.UnitIncrement = part.UnitPriceQuantity;

                //switch (part.PricingModel)
                //{
                //    case PricingModel.Count:

                //        break;
                //}
            }
        }

        private void ImportParts_PropertyValuePreFilter(Property property, ref string value)
        {
            switch (property.Name)
            {
                case SupplierPart.C_PROPNAME_Part:
                    value = Part.PartNumberToName(value);
                    return;
            }
        }


        /// <summary>
        /// Attempts to get a part (or part variation) by it's supplier part 
        /// number (NOTE: this is *not* the master part number)
        /// </summary>
        /// <param name="supplierPartNumber"></param>
        /// <param name="part"></param>
        /// <returns></returns>
        public bool TryGetPartByNumber(string supplierPartNumber, out IPart part)
        {
            this.RefreshPartsByNumberIndex(forceRefresh:false);

            return this._partsByNumberIndex.TryGetValue(supplierPartNumber, out part);
        }


        /// <summary>
        /// Attempts to get a part (or part variation) by its supplier part number, using 
        /// a loose search algorythm that will match numbers with/without leading zeros. 
        /// NOTE: This is slower than TryGetPartByNumber
        /// </summary>
        /// <returns></returns>
        public bool TryFindPartByNumber(string supplierPartNumber, out IPart part)
        {
            // STEP 1: Try straight index search with exact match
                if (this.TryGetPartByNumber(supplierPartNumber, out part))
                {
                    return true;
                }

            // STEP 2: Trim string and try exact match again 
                string searchKey = supplierPartNumber.Trim();
                if (!searchKey.Equals(supplierPartNumber) && this.TryGetPartByNumber(searchKey, out part))
                {
                    return true;
                }

            // STEP 3: Pad string with leading zeros, starting with the highest number of zeros (to fill 
            //         complete length) and then looking for fewer leading zeros
                int keyLength = this.GetAverageSupplierPartNumberLength();
                for (int i = searchKey.Length; i < keyLength; i++)
                {
                    string searchKeyPadding = new String('0', keyLength - i);
                    string searchKeyPadded = String.Concat(searchKeyPadding, searchKey);

                    if (this.TryGetPartByNumber(searchKeyPadded, out part))
                    {
                        return true;
                    }
                }

            // RETURN: Not found
            part = null;
            return false;
        }



        protected void InvalidatePartsByNumberIndex()
        {
            this._partsByNumberIndex = null;
        }


        protected int GetAverageSupplierPartNumberLength()
        {
            if (this._partsByNumberIndex == null)
            {
                this.RefreshPartsByNumberIndex();
            }

            return this._partsByNumberIndexAveragePartNumberLength;
        }
        
        protected void RefreshPartsByNumberIndex(bool forceRefresh = false)
        {
            if (this._partsByNumberIndex != null && !forceRefresh)
            {
                return;
            }

            this._partsByNumberIndex = new Dictionary<string, IPart>(this.Content.Count);


            int i = 0;
            int totalLength = 0;
            foreach (IPart item in this.PartsAndVariations)
            {
                string partNumber = item.PartNumber;
                if (string.IsNullOrEmpty(partNumber))
                    continue;

                this._partsByNumberIndex[partNumber] = item;

                totalLength += partNumber.Length;
                i++;
            }

            this._partsByNumberIndexAveragePartNumberLength = totalLength / i;
        }


        public SupplierPart GetSupplierPart(Part masterPart, bool exceptionOnMultipleParts = true)
        {
            return this.GetSupplierPartAs<SupplierPart>(masterPart, exceptionOnMultipleParts);
        }


        public TSupplierPart GetSupplierPartAs<TSupplierPart>(Part masterPart, bool exceptionOnMultipleParts = true)
            where TSupplierPart : SupplierPart
        {
            TSupplierPart result;
            if (!TryGetSupplierPartAs(masterPart, out result, exceptionOnMultipleParts))
            {
                throw new KeyNotFoundException(String.Format("There is no supplier part in the \"{0}\" catalog matching master part \"{1}\"", this.GetTitleOrNameOrIdentity(), masterPart.GetTitleOrNameOrIdentity()));
            }

            return result;
        }


        /// <summary>
        /// Returns the first supplier part in the catalog matching the specificed master 
        /// part. A strict check that the catalog contains only one matching part may be 
        /// enforced using the exceptionOnMultipleParts argument.
        /// </summary>
        /// <param name="masterPart"></param>
        /// <param name="part"></param>
        /// <param name="exceptionOnMultipleParts">If TRUE then an exception will be thrown if thre is more than one supplier part defined in this catalog for the master part</param>
        /// <returns></returns>
        public bool TryGetSupplierPart(Part masterPart, out SupplierPart part, bool exceptionOnMultipleParts = true)
        {
            return TryGetSupplierPartAs(masterPart, out part, exceptionOnMultipleParts);
        }


        /// <summary>
        /// Returns the first supplier part in the catalog matching the specificed master 
        /// part. A strict check that the catalog contains only one matching part may be 
        /// enforced using the exceptionOnMultipleParts argument.
        /// </summary>
        /// <param name="masterPart"></param>
        /// <param name="part"></param>
        /// <param name="exceptionOnMultipleParts">If TRUE then an exception will be thrown if thre is more than one supplier part defined in this catalog for the master part</param>
        /// <returns></returns>
        public bool TryGetSupplierPartAs<TSupplierPart>(Part masterPart, out TSupplierPart part, bool exceptionOnMultipleParts = true) 
            where TSupplierPart : SupplierPart
        {
            // STEP 1: Attempt to get parts catalog 
                ISupplierPartsCatalogEntry parts;
                if (!TryGetSupplierParts(masterPart, out parts))
                {
                    part = null;
                    return false;
                }

            // STEP 2: Test number of parts
                if (exceptionOnMultipleParts && parts.SupplierPartsCount > 1)
                {
                    // TODO: Add specific exception class for this exception
                    throw new Exception(string.Format("Error: There are multiple supplier parts defined for part \"{0}\" in the catalog \"{1}\".", masterPart.GetTitleOrNameOrIdentity(), this.GetTitleOrNameOrIdentity()));
                }

            // STEP 3: GET result
                part = Converters.CastTo<TSupplierPart>(parts[0]);

            // RETURN: SUCCESS
            return true;
        }


        public IEnumerable<TSupplierPart> GetSupplierPartsAs<TSupplierPart>(Guid masterPartId) 
            where TSupplierPart : SupplierPart
        {
            Part masterPart = this.Environment.GetEntityAs<Part>(masterPartId);

            if (!this.TryGetSupplierParts(masterPart, out ISupplierPartsCatalogEntry catalogEntry))
            {
                return null;
            }

            return catalogEntry.CastTo<SupplierPartsCollection>().Content.GetValuesAs<TSupplierPart>();
        }


        public bool TryGetSupplierParts(Part masterPart, out ISupplierPartsCatalogEntry parts)
        {
            return this.Content.TryGetValueAs(GetContentKey(masterPart), out parts);
        }

        public ISupplierPartsCatalogEntry GetSupplierParts(Part masterPart)
        {
            ISupplierPartsCatalogEntry result;
            return (this.TryGetSupplierParts(masterPart, out result)) ? result : null;
        }

        public void AddSupplierPart(Part masterPart, SupplierPart supplierPart)
        {
            this.SetSupplierPart(masterPart, supplierPart, allowReplace:false);
        }


        /// <summary>
        /// Adds a new supplier part, with variations based on the type of finish (Zincalum vs Colorbond)
        /// </summary>
        /// <returns></returns>
        public SupplierPart AddSupplierPartWithFinishVariations(Guid masterPartId, string zincalumePartNumber, double zincalumePrice, string colorbondPartNumber, double colorbondPrice, double? zincalumeUnitPriceQuantity = null, double? colorbondUnitPriceQuantity = null, double? zincalumeUnitIncrement = null, double? colorbondUnitIncrement = null, double? zincalumeMinimumQuantity = null, double? colorbondMinimumQuantity = null, UnitOptions? zincalumeUnitOptions = null, UnitOptions? colorbondUnitOptions = null)
        {
            // STEP 1: Get master part object
                if (Guid.Empty == masterPartId)
                {
                    throw new ArgumentNullException("masterPartId", "A valid master Part Id must be supplied");
                }

                Part masterPart = this.Environment.GetEntityAs<Part>(masterPartId);


            // STEP 2: Create new part instance
                SupplierPart supplierPart = SupplierPart.NewFinishedPart(masterPart, zincalumePartNumber, zincalumePrice, colorbondPartNumber, colorbondPrice, zincalumeUnitPriceQuantity, colorbondUnitPriceQuantity, zincalumeUnitIncrement, colorbondUnitIncrement, zincalumeMinimumQuantity, colorbondMinimumQuantity, zincalumeUnitOptions, colorbondUnitOptions);

            // STEP 3: Append supplier part to this catalogue
                this.AddSupplierPart(masterPart, supplierPart);

            // RETURN: Reference to created part
            return supplierPart;
        }

        /// <summary>
        /// Adds a new supplier part, with variations based on the type of finish (Zincalum vs Colorbond)
        /// </summary>
        /// <returns></returns>
        public SupplierPart AddSupplierPartWithFinishVariations(Part masterPart, string zincalumePartNumber, double zincalumePrice, string colorbondPartNumber, double colorbondPrice, double? zincalumeUnitPriceQuantity = null, double? colorbondUnitPriceQuantity = null, double? zincalumeUnitIncrement = null, double? colorbondUnitIncrement = null, double? zincalumeMinimumQuantity = null, double? colorbondMinimumQuantity = null, UnitOptions? zincalumeUnitOptions = null, UnitOptions? colorbondUnitOptions = null)
        {
            // STEP 1: Create new part instance
                SupplierPart supplierPart = SupplierPart.NewFinishedPart(masterPart, zincalumePartNumber, zincalumePrice, colorbondPartNumber, colorbondPrice, zincalumeUnitPriceQuantity, colorbondUnitPriceQuantity, zincalumeUnitIncrement, colorbondUnitIncrement, zincalumeMinimumQuantity, colorbondMinimumQuantity, zincalumeUnitOptions, colorbondUnitOptions);

            // STEP 2: Append supplier part to this catalogue
                this.AddSupplierPart(masterPart, supplierPart);

            // RETURN: Reference to created part
            return supplierPart;
        }

        public Entity[] DeleteSupplierParts(Part masterPart, bool commitImmediately)
        {
            // STEP 1: Enumerate matching supplier parts for master part in this catalog
                ISupplierPartsCatalogEntry catalogEntry;
                if (!this.TryGetSupplierParts(masterPart, out catalogEntry))
                {
                    // RETURN: NO SUPPLIER PARTS FOUND
                    return new Entity[0];
                }

            // STEP 2: Determine whether entry in catalog is a collection or a single part
                SupplierPartsCollection supplierPartsCollection = catalogEntry as SupplierPartsCollection;
                int additionalElements = (supplierPartsCollection != null) ? 1 : 0;

            // STEP 3: Populate return value and Delete supplier parts
                Entity[] result = new Entity[catalogEntry.SupplierPartsCount + additionalElements];
                for (int idx = 0; idx < catalogEntry.SupplierPartsCount; idx++)
                {
                    result[idx] = catalogEntry[idx];
                    result[idx].Delete(commitImmediately);
                }

            // STEP 3: Remove supplier parts collection intermediate entity (if applicable)
                if (supplierPartsCollection != null)
                {
                    supplierPartsCollection.Delete(commitImmediately);
                    result[result.Length - 1] = supplierPartsCollection;
                }

            // STEP 4: Remove entry from catalog
                string contentKey = GetContentKey(masterPart);
                this.Content.RemoveValue(contentKey, PropertySetArgs.UserSpecifiedValue);
                if (commitImmediately)
                {
                    this.Save();
                }

            // RETURN: List of deleted entities
            return result;
        }


        public Entity[] DeleteSupplierPartsAndMasterPart(Guid masterPartId, bool commitImmediately)
        {
            // STEP 1: Validate Args
                if (Guid.Empty == masterPartId)
                {
                    throw new ArgumentNullException("masterPartId");
                }

            // STEP 2: Get master part
                Part masterPart = this.Environment.GetEntityAs<Part>(masterPartId);

            // STEP 3: Delete supplier parts and catalog entry
                Entity[] result = this.DeleteSupplierParts(masterPart, commitImmediately);

            // STEP 4: Delete master part
                masterPart.Delete(commitImmediately);

            return result;
        }



        public string GetContentKey(Part masterPart)
        {
            if (masterPart == null)
                throw new ArgumentNullException("masterPart");

            return masterPart.PartNumber;
        }

        private void SetSupplierPart(Part masterPart, SupplierPart supplierPart, bool allowReplace = false)
        {
            if (masterPart == null)
                throw new ArgumentNullException("masterPart");

            switch (masterPart.SupplierPartRelationship)
            {
                case SupplierPartRelationship.OneToMany:
                    {
                        ISupplierPartsCatalogEntry entry;
                        SupplierPartsCollection collectionEntry;

                        // Check for existing collection
                        if (TryGetSupplierParts(masterPart, out entry))
                        {
                            // Ensure entry is a collection
                            collectionEntry = Converters.CastTo<SupplierPartsCollection>(entry, ensureNonNull:true);
                        }
                        else
                        {
                            // Create new collection and add it to the catalogue
                            collectionEntry = new SupplierPartsCollection(this.Environment)
                            {
                                InitialState = ObjectInitState.New,
                                Part = masterPart
                            };

                            this.Content.AppendValue(GetContentKey(masterPart), collectionEntry, PropertySetArgs.SystemSpecifiedValue);
                        }

                        // Append supplier part to collection
                        collectionEntry.Content.AppendValue(supplierPart, PropertySetArgs.SystemSpecifiedValue);

                    }
                    break;

                case SupplierPartRelationship.OneToOne:
                    {
                        string contentKey = GetContentKey(masterPart);
                        if (!allowReplace)
                        {
                            if (this.Content.ContainsKey(contentKey))
                                throw new InvalidOperationException(String.Format("Catalogue \"{0}\" already defines a supplier part for part \"{1}\". Cannot add this part twice.", this.Title, masterPart.GetTitleOrNameOrIdentity()));
                        }
                        this.Content.SetValue(contentKey, supplierPart, PropertySetArgs.SystemSpecifiedValue);
                    }
                    break;

                default:
                    throw new ArgumentException(String.Format("Master part definition (\"{0}\") does not correctly specify a supplier part relationship. Relationship may only be one-to-one or one-to-many", masterPart.Title));
            }
        }


        protected override void OnEntityPropertyChanged(EntityPropertyChangedArgs e)
        {
            // STEP 1: Ensure that parts added directly to catalogue have 
            //         their master part relationship in place
                switch (e.Property.Name)
                {
                    case PROPNAME_Content:
                    {
                        var args = (CollectionPropertyChangedArgs)e;
                        var item = args.NewValue as SupplierPart;

                        if (item != null && args.NewKey != null)
                        {
                            Part masterPart;
                            if (
                                (args.ChangeType != EntityPropertyChangeType.ItemRemoved)
                                && this.Environment.TryGetEntityAs<Part>(this.DomainId, Part.PartNumberToName(args.NewKey.ToString()), out masterPart))
                            {
                                item.Part = masterPart;
                            }
                        }
                        break;
                    }
                }

            // STEP 2: Invalidate Supplier Part Number index if needed
                switch (e.Property.Name)
                {
                    case PROPNAME_Content:
                        this.InvalidatePartsByNumberIndex();
                        break;
                }

            // STEP 3: Call on base functionality
                base.OnEntityPropertyChanged(e);            
        }



        protected override PropertyValuePolicy DoGetEntityPropertyValuePolicy(Property property, PropertySettings settings)
        {
            // STEP 1: Call on base functionality
                var result = base.DoGetEntityPropertyValuePolicy(property, settings);

            // STEP 2: Special case handling for certain properties
                switch (property.Name)
                {
                    case PROPNAME_Content:
                    {
                        // Set value policies per item in the catalogue
                        foreach (var key in this.Content.KeysNative)
                        {
                            // Get master part
                            Entity masterPartEntity;
                            if (!this.Environment.TryGetEntityAs<Entity>(this.DomainId, Part.PartNumberToName(key), out masterPartEntity))
                                continue;

                            var masterPart = masterPartEntity as Part;
                            if (masterPart == null)
                                continue;

                            EntityValuePolicy policy = new EntityValuePolicy(property, key, result.TargetEntities);
                            switch (masterPart.SupplierPartRelationship)
                            {
                                case SupplierPartRelationship.OneToOne:
                                    foreach (var cmfClass in masterPart.SupplierPartClasses)
                                    {
                                        policy.AddAllowedClassName(cmfClass.Name);
                                    }
                                    break;

                                case SupplierPartRelationship.OneToMany:
                                    policy.AddAllowedClassName(SupplierPartsCollection.EntityType.CMF_CLASSNAME);
                                    break;

                                default:
                                    continue;
                            }

                            result.SetValuePolicy(policy, key);
                        }
                        break;
                    }
                }

            // RETURN: Property Value Policy
            return result;
        }



        #region Entity Type Definition

        public new class EntityType : Entity.EntityTypeBase
        {
            #region CMF Constants

            public static readonly Guid CMF_SCHEMAID = new Guid("A77CFB4E-AB82-4F7E-9648-CDDFE2B03C76");

            public static readonly Guid CMF_CLASSID = new Guid("AF71F369-CC04-4A69-9239-0C1061493B85");
            public static readonly string CMF_CLASSNAME = "ForeSite.Inventory.SupplierPartsCatalog";

            public static readonly string PROPNAME_Supplier = SupplierPartsCatalog.PROPNAME_Supplier;
            public static readonly Guid PROPID_Supplier = new Guid("3C5CDAEA-CCDF-4205-9811-71F0D60CB179");

            public static readonly string PROPNAME_Content = SupplierPartsCatalog.PROPNAME_Content;
            public static readonly Guid PROPID_Content = new Guid("98D9D273-D2A8-4DC4-8701-B3B93328CCC9");






            #endregion // CMF Constants


            public EntityType(CMFSystem system)
                : base(system)
            {
            }

            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                return new SupplierPartsCatalog(environment, args);
            }

            protected override string DoGetDefaultClassName()
            {
                return CMF_CLASSNAME;
            }




            #region Virtual Properties

            protected override void DoRegisterVirtualPropertiesSettings(Class entityClass)
            {
                // TODO: Remove these when CollectionPropertySettings has these properties!
                Property contentProp = entityClass.Environment.Properties[PROPID_Content];

                //framesProp.Settings = SimplePropertySettings.InitNew(Environment.Root, "Frames", "", false, false, false, false, false, null);
                //contentProp.CollectionIndexLinkedPropertyName = PROPNAME;
                contentProp.CollectionParentLinkedPropertyName = SupplierPart.EntityType.PROPNAME_SupplierCatalog;
            }

            #endregion // Virtual Properties


            #region Storage Initialisation



            protected override OperationResult DoInitializeStorageProperties(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                new Property(environment)
                {
                    Id = PROPID_Supplier,
                    Domain = environment.Root,
                    Name = PROPNAME_Supplier,
                    InitialState = ObjectInitState.New,

                    Type = PropertyTypes.Simple,
                    ValueType = ValueTypes.EntityLink,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();

                new Property(environment)
                {
                    Id = PROPID_Content,
                    Domain = environment.Root,
                    Name = PROPNAME_Content,
                    InitialState = ObjectInitState.New,

                    Type = PropertyTypes.AssociativeChildEntity,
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
                            environment.Properties[PROPID_Supplier],
                            environment.Properties[PROPID_Content]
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
                        PROPID_Supplier,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Supplier",
                            Description = "Specifies which supplier provides the parts in this catalogue",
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
                            Description = "Parts in this catalogue",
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
                        PROPID_Supplier,
                        new EntityValueSettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            AllowedClassName = Supplier.EntityType.CMF_CLASSNAME,
                            IsOptional = false,
                        }
                    );

                    ValueSettings.SetDefaultValueSettings(
                        PROPID_Content,
                        new EntityValueSettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            AllowedClassNamesList = new[]
                            {
                                GenericSupplierPart.EntityType.CMF_CLASSNAME,
                                RadSupplierPart.EntityType.CMF_CLASSNAME,
                                PADoorSupplierPart.EntityType.CMF_CLASSNAME,
                                WindowSupplierPart.EntityType.CMF_CLASSNAME,
                                SlidingGlassDoorSupplierPart.EntityType.CMF_CLASSNAME,
                            },
                            IsOptional = false,
                        }
                    );

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }


            protected override OperationResult DoInitializeEntities(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                //var customerWindowCatalog = new SupplierPartsCatalog(environment)
                //{
                //    Id = ENTITYID_CustomerCatalog,
                //    InitialState = ObjectInitState.New,
                //    Title = "Customer Supplied Windows and Doors",
                //    Description = "Catalog of window and door sizes not available through Your Local Shed Market. Customers must supply these parts themselves if required.",
                //    Supplier = customerSupplier
                //};


                // RETURN: SUCCESS
                return OperationResult.Success; // | OperationResult.DataChanged;
            }






            #endregion // Storage Initialisation

        }

        #endregion // Entity Type Definition
    }


}

