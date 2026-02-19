using System;
using System.Data;
using System.Globalization;
using ForeSite.CMF.Entities.Inventory.Parts;
using ForeSite.CMF.Entities.Inventory.Parts.Openings;
using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.Drawing;
using ForeSite.Designer.ViewModel;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.DataTypes;
using Resolv.CMF.Schema.RSCMFV1;
using Resolv.CMF.Storage;
using Resolv.Extensions.System;

namespace ForeSite.CMF.Entities.Inventory.SupplierParts
{
    /// <summary>
    /// Base class for an opening definition object. Opening definitions describe a 
    /// particular "class" of opening, with various attributes.
    /// </summary>
    public class SupplierPartsCollection : Entity, ISupplierPartsCatalogEntry
    {
        #region Field Declarations

        private OrderedChildEntityPropertyValue _content;
        private EntityPropertyValueStatus _contentStatus;

        #endregion // Field Declarations


        #region Property Name Constants

        private const string PROPNAME_Content = "SupplierPartsCollection.Content";

        #endregion // Property Name Constants


        #region Constructors

        /// <summary>
        /// Instantiate a entity of this type, using the default Entity class (if no other class 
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
        public SupplierPartsCollection(CMFEnvironment environment, EntityInitArgs args = null)
            : base(environment, environment.Root.Id, EntityType.CMF_CLASSNAME, args)
        {
        }

        protected SupplierPartsCollection(CMFEnvironment environment, Guid domainId, string className, EntityInitArgs args)
            : base(environment, domainId, className, args)
        {
        }

        #endregion


        #region ISupplierPartsCatalogEntry Implementation

        /// <summary>
        /// Returns the specified supplier part
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        public SupplierPart this[int index]
        {
            get
            {
                return this.Content.GetValueAs<SupplierPart>(index);
            }
        }

        public int SupplierPartsCount
        {
            get { return this.Content.Count; }
        }

        #endregion // ISupplierPartsCatalogEntry Implementation



        protected override PropertyValuePolicy DoGetEntityPropertyValuePolicy(Property property, PropertySettings settings)
        {
            // STEP 1: Call on base functionality
                var result = base.DoGetEntityPropertyValuePolicy(property, settings);

            // STEP 2: Special case handling for certain properties
                switch (property.Name)
                {
                    case PROPNAME_Content:
                    {
                        // Get master part
                        Part masterPart = this.Part;
                        if (masterPart != null)
                        {
                            var policy = new EntityValuePolicy(property, null, result.TargetEntities);
                            foreach (var cmfClass in masterPart.SupplierPartClasses)
                            {
                                policy.AddAllowedClassName(cmfClass.Name);
                            }
                            result.SetValuePolicy(policy);
                        }
                        break;
                    }
                }

            // RETURN: Property Value Policy
            return result;
        }



        #region Implementation of ITitledObject

        public string Title
        {
            get
            {
                var masterPart = this.Part;

                string masterPartNumber = ((masterPart != null) && (!String.IsNullOrEmpty(masterPart.PartNumber)))
                                               ? String.Concat(" (", masterPart.PartNumber, ")")
                                               : "";

                return String.Concat(
                    this.SupplierPartsCount.ToString(CultureInfo.CurrentUICulture),
                    (this.SupplierPartsCount == 1) ? " part" : " parts",
                    masterPartNumber
                );
            }
            set { throw new ReadOnlyException(); }
        }

        public bool TitleIsEditable
        {
            get { return false; }
        }

        public string Description
        {
            get { return ""; }
            set { throw new ReadOnlyException(); }
        }

        public bool DescriptionIsEditable
        {
            get { return false; }
        }

        #endregion





        protected override void OnEntityPropertyChanged(EntityPropertyChangedArgs e)
        {
            base.OnEntityPropertyChanged(e);

            switch (e.Property.Name)
            {
                case PROPNAME_Content:
                    // Sync Master Part and Supplier Catalog to added parts
                    var collectionChangeArgs = e as CollectionPropertyChangedArgs;
                    if (collectionChangeArgs != null)
                    {
                        if (collectionChangeArgs.ChangeType == EntityPropertyChangeType.ItemAdded)
                        {
                            var item = collectionChangeArgs.NewValue as SupplierPart;
                            if (item != null)
                            {
                                item.SupplierCatalog = this.SupplierCatalog;
                                item.Part = this.Part;
                            }
                        }
                    }
                    break;

                case SupplierPart.C_PROPNAME_SupplierCatalog:
                    {
                        // Propagate change to supplier parts
                        var catalog = this.SupplierCatalog;
                        foreach (var item in this.Content.GetValuesAs<SupplierPart>())
                        {
                            item.SupplierCatalog = catalog;
                        }                        
                    }
                    break;

                case SupplierPart.C_PROPNAME_Part:
                    {
                        // Propagate change to supplier parts
                        var part = this.Part;
                        foreach (var item in this.Content.GetValuesAs<SupplierPart>())
                        {
                            item.Part = part;
                        }
                    }
                    break;
            }
        }



        #region CMF Properties

        public SupplierPartsCatalog SupplierCatalog
        {
            get { return GetSimplePropertyValue(SupplierPart.EntityType.PROPNAME_SupplierCatalog, (SupplierPartsCatalog)null, loadUnloaded: true, resolveInheritedValues: true); }
            set { SetSimplePropertyValue(SupplierPart.EntityType.PROPNAME_SupplierCatalog, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public Part Part
        {
            get { return GetSimplePropertyValue(SupplierPart.EntityType.PROPNAME_Part, (Part)null, loadUnloaded: true, resolveInheritedValues: true); }
            set { SetSimplePropertyValue(SupplierPart.EntityType.PROPNAME_Part, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public OrderedChildEntityPropertyValue Content
        {
            get { return _content; }
            set { SetSimplePropertyValue(EntityType.PROPNAME_Content, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        #endregion


        #region CMF Methods

        #region Custom Properties

        protected override PropertySetResult DoSetCustomPropertyValue(Property property, PropertyValue propertyValue, PropertyValue previousPropertyValue, PropertySetArgs args, PropertyAssignmentType assignmentType)
        {
            switch (property.Name)
            {
                case PROPNAME_Content:
                    return SetCollectionValue(ref _content, property, propertyValue, previousPropertyValue);

                default:
                    return base.DoSetCustomPropertyValue(property, propertyValue, previousPropertyValue, args, assignmentType);
            }
        }

        protected override PropertyValue DoGetCustomPropertyValue(Property property)
        {
            switch (property.Name)
            {
                case PROPNAME_Content:
                    return this._content;

                default:
                    return base.DoGetCustomPropertyValue(property);
            }


        }


        protected override EntityPropertyValueStatus DoGetCustomPropertyValueStatus(Property property)
        {
            switch (property.Name)
            {
                case PROPNAME_Content:
                    return this._contentStatus;

                //case PROPNAME_Part:
                //    return this._partStatus;

                default:
                    return base.DoGetCustomPropertyValueStatus(property);
            }

        }

        protected override bool DoSetCustomPropertyValueStatus(Property property, EntityPropertyValueStatus status)
        {
            switch (property.Name)
            {
                case PROPNAME_Content:
                    this._contentStatus = status;
                    return true;

                default:
                    return base.DoSetCustomPropertyValueStatus(property, status);
            }
        }


        #endregion
        

        #endregion // CMF Methods



        #region CMFType Implementation

        public new class EntityType : EntityTypeBase
        {
            #region Property Name Constants

            public static readonly Guid CMF_CLASSID = new Guid("184AACE0-261C-44A5-AB0C-D5A32E09EF80");
            public static readonly string CMF_CLASSNAME = "ForeSite.Inventory.SupplierPartsCollection";

            public static readonly Guid CMF_SCHEMAID = new Guid("A855C52B-8FD0-4DB2-A2C5-57FF7CE39DD8");
            public static readonly string CMF_SCHEMANAME = CMF_CLASSNAME;

            public static readonly string PROPNAME_Content = SupplierPartsCollection.PROPNAME_Content;
            public static readonly Guid PROPID_Content = new Guid("C7B9DD97-CB51-4810-A536-DCC1A5A2AF4E");

            #endregion

            public EntityType(CMFSystem system)
                : base(system)
            {
            }

            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                return new SupplierPartsCollection(environment, args);
            }

            protected override string DoGetDefaultClassName()
            {
                return CMF_CLASSNAME;
            }


            #region Entity Storage Initialisation

            protected override OperationResult DoInitializeStorageProperties(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Create new objects
                new Property(environment)
                {
                    Id = PROPID_Content,
                    Domain = environment.Root,
                    Name = PROPNAME_Content,
                    InitialState = ObjectInitState.New,

                    Type = PropertyTypes.OrderedChildEntity,
                    ValueType = ValueTypes.EntityChild,
                    StorageType = PropertyStorageType.CustomStorage,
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
                    Id = CMF_SCHEMAID,
                    Domain = environment.Root,
                    Name = CMF_CLASSNAME,
                    InitialState = ObjectInitState.New,

                    Title = "Supplier Parts Collection",
                    Description = "Collection of supplier parts associated with a single master part definition",

                    PropertiesList = new[] 
                    {
                        environment.Properties[SupplierPart.EntityType.PROPID_Part],
                        environment.Properties[SupplierPart.EntityType.PROPID_SupplierCatalog],
                        environment.Properties[PROPID_Content],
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

                    BaseId = Entity.EntityType.CMF_CLASSID,

                    Title = "Supplier Parts Collection",
                    Description = "A collection of alternative supplier parts that may be used in place of a given master part",
                    EntityTypeClass = typeof(EntityType),

                    IsAbstract = true,

                    SchemataList = new[]
					    {
					        environment.Schemata[EntityType.CMF_SCHEMAID],
					    }
                }.Save(new CMFObjectSaveArgs { Depth = ObjectTreeDepth.AllReferenced });

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStoragePropertySettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                PropertySettings.SetDefaultPropertySettings(
                    PROPID_Content,
                    new CollectionPropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Contents",
                        Description = "Supplier parts that may be used in place of the specified master part",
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
                ValueSettings.SetDefaultValueSettings(
                    PROPID_Content,
                    new EntityValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        AllowedClassNamesList = new[]
                            {
                                SupplierPart.EntityType.CMF_CLASSNAME,
                            },
                        IsOptional = false,
                    }
                );

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            #endregion // Entity Storage Initialisation
        }

        #endregion



    }
}
