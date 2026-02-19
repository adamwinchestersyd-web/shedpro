using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using ForeSite.CMF.Entities.Inventory.Parts;
using ForeSite.Designer.MaterialList;
using ForeSite.Designer.WindCode;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Entities.Conditions;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.DataTypes;
using Resolv.CMF.Schema.RSCMFV1;
using Resolv.CMF.Storage;

namespace ForeSite.CMF.Entities.Inventory.SupplierParts
{

    #region Supporting Types

    public class SupplierPartVariationFormatProvider : IFormatProvider, ICustomFormatter
    {
        public object GetFormat(Type formatType)
        {
            if (formatType == typeof(ICustomFormatter))
                return this;
            else
                return null;
        }

        public string Format(string fmt, object arg, IFormatProvider formatProvider)
        {
            // STEP 1: Handle null values
                if (arg == null)
                {
                    return "(Nothing Selected)";
                }

            // STEP 2: Provide default formatting if arg is not an Int64. 
                var argNative = arg as SupplierPartVariation;
                if (argNative == null)
                {
                    try
                    {
                        return HandleOtherFormats(fmt, arg);
                    }
                    catch (FormatException e)
                    {
                        throw new FormatException(String.Format("The format of '{0}' is invalid.", fmt), e);
                    }
                }

            // STEP 3: Convert supplier part variation into textual representation
                StringBuilder result = new StringBuilder();
                
                if (argNative.Conditions.Count == 0)
                {
                    result.Append("In All Cases:\r\n");
                }
                else
                {
                    result.Append("When:\r\n");
                    foreach (var condition in argNative.Conditions.GetValuesAs<Condition>())
                    {
                        result.Append("* ");
                        result.Append(condition.Title);
                        result.Append("\r\n");
                    }
                }


                result.Append("Price: $");
                result.AppendFormat("{0:0.00}", argNative.UnitPrice);

                if (!String.IsNullOrEmpty(argNative.PartNumber))
                {
                    result.Append(", Part Number:");
                    result.Append(argNative.PartNumber);
                }

            // RETURN: String Representation of variation
            return result.ToString();
        }


        private string HandleOtherFormats(string format, object arg)
        {
            if (arg is IFormattable)
                return ((IFormattable)arg).ToString(format, CultureInfo.CurrentCulture);
            
            if (arg != null)
                return arg.ToString();
            
            return String.Empty;
        }

    }

    #endregion

    public abstract class SupplierPartVariation : Entity, IPart
    {
        #region Constants

        internal const string C_PROPNAME_ParentSupplierPart = "SupplierPartVariation.ParentSupplierPart";
        internal const string C_PROPNAME_Conditions = "SupplierPartVariation.Conditions";

        #endregion


        #region Field Declarations

        private EntityPropertyValueStatus _partTitleStatus;
        private string _partTitle;

        private EntityPropertyValueStatus _partNumberStatus;
        private string _partNumber;

        private EntityPropertyValueStatus _descriptionStatus;
        private string _description;

        #endregion // Field Declarations


        #region Constructors

        /// <summary>
        /// Constructor available to subclasses for instantiation using default entity class
        /// </summary>
        /// <param name="environment"></param>
        /// <param name="defaultDomainId">Default domain ID for entity and class reference</param>
        /// <param name="defaultClassName">Default class name to use. If a class is specified in the EntityInitArgs it will be used instead</param>
        /// <param name="args"></param>
        protected SupplierPartVariation(CMFEnvironment environment, Guid defaultDomainId, string defaultClassName, EntityInitArgs args = null)
            : base(environment, defaultDomainId, defaultClassName, args)
        {
        }

        #endregion // Constructors


        #region Properties

        /// <summary>
        /// Gets the master part associated with this part variation
        /// </summary>
        public Part ParentPart
        {
            get { 
                var supplierPart = this.ParentSupplierPart;
                return supplierPart != null ? supplierPart.Part : null;
            }
        }

        public SupplierPartsCatalog SupplierCatalog
        {
            get
            {
                return (this.ParentSupplierPart != null) 
                    ? this.ParentSupplierPart.SupplierCatalog 
                    : null;
            }
        }

        public SupplierPart ParentSupplierPart //Convenience wrapper
        {
            get { return GetSimplePropertyValue(C_PROPNAME_ParentSupplierPart, (SupplierPart)null, loadUnloaded: true, resolveInheritedValues: true); }
            set { SetSimplePropertyValue(C_PROPNAME_ParentSupplierPart, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public OrderedChildEntityPropertyValue Conditions //Convenience wrapper
        {
            get { return (OrderedChildEntityPropertyValue)GetPropertyValue(C_PROPNAME_Conditions, loadUnloaded: true, resolveInheritedValues: true); }
            set { SetSimplePropertyValue(C_PROPNAME_Conditions, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public Condition[] ConditionsList
        {
            get { return this.Conditions.ToArray<Condition>(); }
            set { this.Conditions.SetValues(value, PropertySetArgs.SystemSpecifiedValue); }
        }


        public string PartTitle 
        {
            get { return GetSimplePropertyValue(Part.EntityType.PROPNAME_PartTitle, (string)null, loadUnloaded: true, resolveInheritedValues: true); }
            set { SetSimplePropertyValue(Part.EntityType.PROPNAME_PartTitle, value, PropertySetArgs.SystemSpecifiedValue); }
        }


        public string PartNumber
        {
            get { return GetSimplePropertyValue(Part.EntityType.PROPNAME_PartNumber, (string)null, loadUnloaded: true, resolveInheritedValues: true); }
            set { SetSimplePropertyValue(Part.EntityType.PROPNAME_PartNumber, value, PropertySetArgs.SystemSpecifiedValue); }
        }


        public UnitOptions? UnitOptions
        {
            get { return GetSimplePropertyValue(SupplierPart.EntityType.PROPNAME_UnitOptions, (UnitOptions?)null, loadUnloaded: true, resolveInheritedValues: true); }
            set { SetSimplePropertyValue(SupplierPart.EntityType.PROPNAME_UnitOptions, value, PropertySetArgs.SystemSpecifiedValue); }
        }


        public double? MinimumQuantity
        {
            get { return GetSimplePropertyValue(SupplierPart.EntityType.PROPNAME_MinimumQuantity, (double?)null, loadUnloaded: true, resolveInheritedValues: true); }
            set { SetSimplePropertyValue(SupplierPart.EntityType.PROPNAME_MinimumQuantity, value, PropertySetArgs.SystemSpecifiedValue); }
        }


        public double? UnitIncrement
        {
            get { return GetSimplePropertyValue(SupplierPart.EntityType.PROPNAME_UnitIncrement, (double?)null, loadUnloaded: true, resolveInheritedValues: true); }
            set { SetSimplePropertyValue(SupplierPart.EntityType.PROPNAME_UnitIncrement, value, PropertySetArgs.SystemSpecifiedValue); }
        }


        public double? UnitPrice
        {
            get { return GetSimplePropertyValue(SupplierPart.EntityType.PROPNAME_UnitPrice, (double?)null, loadUnloaded: true, resolveInheritedValues: true); }
            set { SetSimplePropertyValue(SupplierPart.EntityType.PROPNAME_UnitPrice, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public double? UnitPriceQuantity
        {
            get { return GetSimplePropertyValue(SupplierPart.EntityType.PROPNAME_UnitPriceQuantity, (double?)null, loadUnloaded: true, resolveInheritedValues: true); }
            set { SetSimplePropertyValue(SupplierPart.EntityType.PROPNAME_UnitPriceQuantity, value, PropertySetArgs.SystemSpecifiedValue); }
        }




        public Parts.PricingModel PricingModel
        {
            get
            {
                Part part = this.ParentPart;
                return (part != null) ? part.PricingModel : PricingModel.UNSPECIFIED;
            }
        }

        public virtual bool IsGroupedByQuantity
        {
            get
            {
                Part part = this.ParentPart;
                return (part != null) 
                    ? part.IsGroupedByQuantity 
                    : true;
            }
        }


        #endregion


        #region Implementation of ITitledObject

        //public string Title
        //{
        //    get
        //    {
        //        var localPartNumber = this.PartNumber;
        //        if (!string.IsNullOrEmpty(localPartNumber))
        //            return localPartNumber;

        //        var masterPart = this.Part;
        //        var masterPartNumber = (masterPart != null) ? masterPart.Title : "";

        //        return (!string.IsNullOrEmpty(masterPartNumber))
        //                   ? String.Concat("[", masterPartNumber, "(Variation)]")
        //                   : "(Unspecified Supplier Part Variation)";
        //    }
        //    set { throw new ReadOnlyException(); }
        //}

        public virtual string Title
        {
            get
            {
                if (this.IsReading)
                    return "{Title Not Yet Loaded}";

                var masterPart = this.ParentPart;
                var supplierPart = this.ParentSupplierPart;

                if (
                    ((masterPart != null) && (masterPart.IsReading)) || 
                    ((supplierPart != null) && supplierPart.IsReading)
                   )
                    return "{Title Dependencies Not Yet Loaded}";


                // STEP 1: Get supplier part number
                    var supplierPartNumber = this.PartNumber;
                    if (String.IsNullOrWhiteSpace(supplierPartNumber))
                    {
                        supplierPartNumber = (supplierPart != null) ? supplierPart.PartNumber : "";    
                    }
                
                // STEP 2: Get part title
                    // PREFERENCE 1: This part (variation) title
                    var partTitle = this.PartTitle;

                    // PREFERENCE 2: Supplier part title
                    if (String.IsNullOrWhiteSpace(partTitle))
                    {
                        partTitle = (supplierPart != null) ? supplierPart.PartTitle : "";
                    }

                    // PREFERENCE 3: Master part title
                    if (String.IsNullOrWhiteSpace(partTitle))
                    {
                        partTitle = (masterPart != null) ? masterPart.PartTitle : "";
                    }

                // STEP 3: Get master part number
                    string masterPartNumber = ((masterPart != null) && (!String.IsNullOrEmpty(masterPart.PartNumber)))
                                                   ? String.Concat(" (", masterPart.PartNumber, ")")
                                                   : "";

                // STEP 4: Assemble title
                    string titleDivider = (String.IsNullOrWhiteSpace(supplierPartNumber) || String.IsNullOrWhiteSpace(partTitle)) ? "" : ": ";
                    string result = String.Concat(supplierPartNumber, titleDivider, partTitle, masterPartNumber);

                // RETURN: Title or "UNKNOWN"
                return (!string.IsNullOrEmpty(result))
                           ? result
                           : "(Untitled Supplier Part Variation)";
            }
            set { this.PartTitle = value; }
        }

        public bool TitleIsEditable
        {
            get { return true; }
        }

        public string Description
        {
            get { return GetValue(TitledEntity.EntityType.PROPNAME_Description, _descriptionStatus, ref _description); }
            set { SetSimplePropertyValue(TitledEntity.EntityType.PROPNAME_Description, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public bool DescriptionIsEditable
        {
            get { return true; }
        }

        #endregion


        #region CMF Methods

        protected override void OnEntityPropertyChanged(EntityPropertyChangedArgs e)
        {
            // STEP 1: Delegate to base
            base.OnEntityPropertyChanged(e);

            // STEP 2: Handle specific property changes
            switch (e.Property.Name)
            {
                case SupplierPart.C_PROPNAME_Part:
                case SupplierPartVariation.C_PROPNAME_ParentSupplierPart:
                    // Assign defaults for increment and unit quantity on assignment of master part
                    Part.SetUnitDefaults(this);
                    break;
            }
        }

        #endregion // CMF Methods


        #region Custom Properties

        protected override PropertySetResult DoSetCustomPropertyValue(Property property, PropertyValue propertyValue, PropertyValue previousPropertyValue, PropertySetArgs args, PropertyAssignmentType assignmentType)
        {
            // Properties from this assembly
            switch (property.Name)
            {
                case Part.PROPNAME_PartNumber:
                    return SetSimpleValue(ref this._partNumber, property, propertyValue, previousPropertyValue, null);

                case Part.PROPNAME_PartTitle:
                    return SetSimpleValue(ref this._partTitle, property, propertyValue, previousPropertyValue, null);

            }

            // Properties declared in other assemblies
            if (property.Name == TitledEntity.EntityType.PROPNAME_Description)
            {
                return SetSimpleValue(ref this._description, property, propertyValue, previousPropertyValue, null);
            }

            // DEFAULT
            return base.DoSetCustomPropertyValue(property, propertyValue, previousPropertyValue, args, assignmentType);
        }

        protected override PropertyValue DoGetCustomPropertyValue(Property property)
        {
            // Properties from this assembly
            switch (property.Name)
            {
                case Part.PROPNAME_PartNumber:
                    return new SimplePropertyValue(this, property, this._partNumber);

                case Part.PROPNAME_PartTitle:
                    return new SimplePropertyValue(this, property, this._partTitle);

            }

            // Properties declared in other assemblies
            if (property.Name == TitledEntity.EntityType.PROPNAME_Description)
            {
                return new SimplePropertyValue(this, property, this._description);
            }

            // DEFAULT
            return base.DoGetCustomPropertyValue(property);
        }


        protected override EntityPropertyValueStatus DoGetCustomPropertyValueStatus(Property property)
        {
            // Properties from this assembly
            switch (property.Name)
            {
                case Part.PROPNAME_PartNumber:
                    return _partNumberStatus;

                case Part.PROPNAME_PartTitle:
                    return _partTitleStatus;

            }

            // Properties declared in other assemblies
            if (property.Name == TitledEntity.EntityType.PROPNAME_Description)
            {
                return _descriptionStatus;
            }

            // DEFAULT
            return base.DoGetCustomPropertyValueStatus(property);
        }

        protected override bool DoSetCustomPropertyValueStatus(Property property, EntityPropertyValueStatus status)
        {
            // Properties from this assembly
            switch (property.Name)
            {
                case Part.PROPNAME_PartNumber:
                    _partNumberStatus = status;
                    return true;

                case Part.PROPNAME_PartTitle:
                    _partTitleStatus = status;
                    return true;

            }

            // Properties declared in other assemblies
            if (property.Name == TitledEntity.EntityType.PROPNAME_Description)
            {
                _descriptionStatus = status;
                return true;
            }

            // DEFAULT
            return base.DoSetCustomPropertyValueStatus(property, status);
        }


        #endregion



        #region Entity Type Definition

        public new class EntityType : Entity.EntityTypeBase
        {
            #region CMF Constants

            public static readonly Guid CMF_SCHEMAID = new Guid("4C9BEBBA-547A-4DDB-9048-A244E4B26AAA");

            public static readonly Guid CMF_CLASSID = new Guid("EF0D659C-55BA-43C1-9681-80C82D1D6AB9");
            public static readonly string CMF_CLASSNAME = "ForeSite.Inventory.SupplierPartVariation";

            public static readonly string PROPNAME_ParentSupplierPart = SupplierPartVariation.C_PROPNAME_ParentSupplierPart;
            public static readonly Guid PROPID_ParentSupplierPart = new Guid("0E303948-FC82-48EE-8055-10F96F1AC04B");

            public static readonly string PROPNAME_Conditions = SupplierPartVariation.C_PROPNAME_Conditions;
            public static readonly Guid PROPID_Conditions = new Guid("61C04459-9F2D-43B3-81A5-8A09D939CBA7");


            #endregion // CMF Constants


            public EntityType(CMFSystem system)
                : base(system)
            {
            }

            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                throw new InvalidOperationException("Cannot create instance of abstract entity class");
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
                    Id = PROPID_ParentSupplierPart,
                    Domain = environment.Root,
                    Name = PROPNAME_ParentSupplierPart,
                    InitialState = ObjectInitState.New,

                    Type = SimplePropertyType.Instance,
                    ValueType = ValueTypes.EntityLink,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();

                new Property(environment)
                {
                    Id = PROPID_Conditions,
                    Domain = environment.Root,
                    Name = PROPNAME_Conditions,
                    InitialState = ObjectInitState.New,

                    Type = OrderedChildEntityPropertyType.Instance,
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

                        Title = "Supplier Part Variation",
                        Description = "Specifies a variation of a supplier part, which may be priced differently or use a different part number. Examples include: Windows with coloured finishes costing extra, or differing sizes of roll-a-doors.",

                        PropertiesList = new[] 
                            {
                                environment.Properties[PROPID_ParentSupplierPart],
                                environment.Properties[PROPID_Conditions],

                                environment.Properties[SupplierPart.EntityType.PROPID_UnitOptions],
                                environment.Properties[SupplierPart.EntityType.PROPID_UnitIncrement],
                                environment.Properties[SupplierPart.EntityType.PROPID_MinimumQuantity],

                                environment.Properties[SupplierPart.EntityType.PROPID_UnitPrice],
                                environment.Properties[SupplierPart.EntityType.PROPID_UnitPriceQuantity],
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
                        EntityTypeClass = typeof(SupplierPartVariation.EntityType),

                        IsAbstract = true,

                        SchemataList = new[]
                            {
                                environment.Schemata[CMF_SCHEMAID],
                                environment.Schemata[Part.EntityType.CMF_SCHEMAID_PartDescription]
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
                        PROPID_ParentSupplierPart,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Supplier Part",
                            Description = "Specifies the supplier part that this is a variation of",
                            IsUserVisible = true,
                            IsUserEditable = false,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                            DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                            //DefaultValue = null,
                        }
                    );

                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_Conditions,
                        new CollectionPropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Conditions",
                            Description = "Specifies part attributes or other conditions that must be met for this part/pricing to be used. All conditions specified must be met for this variation to be applied",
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
                    //var pricingModelPropertySettings = (SimplePropertySettings)environment.Properties[PROPID_PricingModel].Settings;

                // STEP 2: Create new objects
                    ValueSettings.SetDefaultValueSettings(
                        PROPID_ParentSupplierPart,
                        new EntityValueSettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            AllowedClassName = SupplierPart.EntityType.CMF_CLASSNAME,
                            IsOptional = false,
                        }
                    );

                    ValueSettings.SetDefaultValueSettings(
                        PROPID_Conditions,
                        new EntityValueSettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            AllowedClassName = Condition.EntityType.CMF_CLASSNAME,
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
