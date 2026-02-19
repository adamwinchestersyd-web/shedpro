using System;
using ForeSite.CMF.Entities.Inventory.SupplierParts;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.DataTypes;
using Resolv.CMF.Schema.RSCMFV1;
using Resolv.CMF.Storage;
using Resolv.Extensions.System;

namespace ForeSite.CMF.Entities.Inventory.Parts.Openings
{
    /// <summary>
    /// Base class for an opening definition object. Opening definitions describe a 
    /// particular "class" of opening, with various attributes.
    /// </summary>
    public abstract class FixedOpeningPart : OpeningPart
    {
        #region Constant Declarations

        internal const string C_PROPNAME_Width = "FixedOpeningPart.Width";
        internal const string C_PROPNAME_Height = "FixedOpeningPart.Height";

        #endregion // Constant Declarations


        #region Field Declarations

        private EntityPropertyValueStatus _widthStatus;
        private double _width;

        private EntityPropertyValueStatus _heightStatus;
        private double _height;

        #endregion // Field Declarations


        #region Constructors

        protected FixedOpeningPart(CMFEnvironment environment, Guid domainId, string className, EntityInitArgs args)
            : base(environment, domainId, className, args)
        {
        }

        #endregion


        public override bool IsFixedSize
        {
            get { return true; }
        }


        #region CMF Properties

        public double Width
        {
            get { return GetValue(EntityType.PROPNAME_Width, this._widthStatus, ref this._width); }
            set { SetSimplePropertyValue(EntityType.PROPNAME_Width, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public double Height
        {
            get { return GetValue(EntityType.PROPNAME_Height, this._heightStatus, ref this._height); }
            set { SetSimplePropertyValue(EntityType.PROPNAME_Height, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        #endregion


        #region CMF Methods

        #region Custom Properties

        protected override PropertySetResult DoSetCustomPropertyValue(Property property, PropertyValue propertyValue, PropertyValue previousPropertyValue, PropertySetArgs args, PropertyAssignmentType assignmentType)
        {
            // Properties from this assembly
            switch (property.Name)
            {
                case FixedOpeningPart.C_PROPNAME_Width:
                    return SetSimpleValue(ref this._width, property, propertyValue, previousPropertyValue, 0.0);

                case FixedOpeningPart.C_PROPNAME_Height:
                    return SetSimpleValue(ref this._height, property, propertyValue, previousPropertyValue, 0.0);

            }

            // DEFAULT
            return base.DoSetCustomPropertyValue(property, propertyValue, previousPropertyValue, args, assignmentType);
        }

        protected override PropertyValue DoGetCustomPropertyValue(Property property)
        {
            // Properties from this assembly
            switch (property.Name)
            {
                case FixedOpeningPart.C_PROPNAME_Width:
                    return new SimplePropertyValue(this, property, this._width);

                case FixedOpeningPart.C_PROPNAME_Height:
                    return new SimplePropertyValue(this, property, this._height);

            }

            // DEFAULT
            return base.DoGetCustomPropertyValue(property);
        }


        protected override EntityPropertyValueStatus DoGetCustomPropertyValueStatus(Property property)
        {
            // Properties from this assembly
            switch (property.Name)
            {
                case FixedOpeningPart.C_PROPNAME_Width:
                    return _widthStatus;

                case FixedOpeningPart.C_PROPNAME_Height:
                    return _heightStatus;

            }

            // DEFAULT
            return base.DoGetCustomPropertyValueStatus(property);
        }

        protected override bool DoSetCustomPropertyValueStatus(Property property, EntityPropertyValueStatus status)
        {
            // Properties from this assembly
            switch (property.Name)
            {
                case FixedOpeningPart.C_PROPNAME_Width:
                    _widthStatus = status;
                    return true;

                case FixedOpeningPart.C_PROPNAME_Height:
                    _heightStatus = status;
                    return true;

            }

            // DEFAULT
            return base.DoSetCustomPropertyValueStatus(property, status);
        }

        #endregion

        #endregion // CMF Methods



        #region CMFType Implementation

        public new class EntityType : EntityTypeBase
        {
            #region Property Name Constants

            public static readonly Guid CMF_CLASSID = new Guid("831109EB-216D-44BA-9E1A-B8B6B2A917B8");
            public static readonly Guid CMF_SCHEMAID = new Guid("76317189-73D3-4920-AC7D-9FD51A557EC3");

            public static readonly string CMF_CLASSNAME = "ForeSite.Inventory.FixedOpeningPart";
            public static readonly string CMF_SCHEMANAME = CMF_CLASSNAME;

            public static readonly string PROPNAME_Width = C_PROPNAME_Width;
            public static readonly string PROPNAME_Height = C_PROPNAME_Height;

            public static readonly Guid PROPID_Width = new Guid("57303590-5801-4332-83DC-106B21B250E1");
            public static readonly Guid PROPID_Height = new Guid("D137E13D-A941-479E-9160-9061879D2558");

            #endregion

            public EntityType(CMFSystem system)
                : base(system)
            {
            }

            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                string className = (args != null && args.Class != null) ? args.Class.Name : CMF_CLASSNAME;
                throw new InvalidOperationException(String.Format("Cannot create a new entity of the type \"{0}\", because the class is abstract!", className));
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
                    Id = PROPID_Width,
                    Domain = environment.Root,
                    Name = PROPNAME_Width,
                    InitialState = ObjectInitState.New,

                    Type = PropertyTypes.Simple,
                    ValueType = ValueTypes.Float,
                    StorageType = PropertyStorageType.CustomStorage,
                }.Save();

                new Property(environment)
                {
                    Id = PROPID_Height,
                    Domain = environment.Root,
                    Name = PROPNAME_Height,
                    InitialState = ObjectInitState.New,

                    Type = PropertyTypes.Simple,
                    ValueType = ValueTypes.Float,
                    StorageType = PropertyStorageType.CustomStorage,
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
                    Name = CMF_SCHEMANAME,
                    InitialState = ObjectInitState.New,

                    Title = "Fixed Opening Supplier Part Properties",
                    Description = "Properties common to all fixed-opening supplier parts (e.g. opening width and height)",

                    PropertiesList = new[] 
					{
					    environment.Properties[PROPID_Width],
					    environment.Properties[PROPID_Height],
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

                    BaseId = OpeningPart.EntityType.CMF_CLASSID,

                    Title = "Fixed Opening Part",
                    Description = "Base Entity Type for Fixed Opening Master Part Definitions (such as PA Doors, Windows and Sliding Glass Doors)",
                    EntityTypeClass = typeof(EntityType),

                    IsAbstract = true,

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
                    PROPID_Width,
                    new SimplePropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Width",
                        Description = "Width of Opening",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                        //DefaultValue = null,
                    }
                );

                PropertySettings.SetDefaultPropertySettings(
                    PROPID_Height,
                    new SimplePropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Height",
                        Description = "Width of Opening",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                        //DefaultValue = null,
                    }
                );

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageValueSettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Create new objects
                ValueSettings.SetDefaultValueSettings(
                    PROPID_Width,
                    new NumericValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        AllowedRange = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 5000)
                    }
                );

                ValueSettings.SetDefaultValueSettings(
                    PROPID_Height,
                    new NumericValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        AllowedRange = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 5000)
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
