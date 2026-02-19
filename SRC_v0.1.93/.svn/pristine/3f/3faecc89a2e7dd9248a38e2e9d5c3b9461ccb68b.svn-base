using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ForeSite.Designer.BuildingValidation;
using ForeSite.Designer.ViewModel;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Storage;
using Resolv.Extensions.System;


namespace ForeSite.Designer.BuildingModel
{
    public sealed class BoundGridline : Gridline
    {
        #region Constants and Fields

        private IGridlineCoordinateSource _coordinateSource;

        private double _lastCoordinateSet = double.NaN;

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
        public BoundGridline(CMFEnvironment environment, EntityInitArgs args = null) 
            : base(environment, environment.Root.Id, EntityType.CMF_CLASSNAME, args)
        {
        }


        public BoundGridline(Domain domain, ModelAxis axis, GridlinePositionMode positionMode, Gridline relativeSource, IGridlineCoordinateSource source)
            : base(domain.Environment, new EntityName(domain.System, domain.Id, EntityType.CMF_CLASSNAME), axis, positionMode, relativeSource)
        {
            // STEP 1: Check Input
                if (source == null)
                    throw new ArgumentNullException("source");

            // STEP 2: Set Coordinate Source Property
                // InitNew() is called in base (Gridline) constructor. CMF is initialised and ready to go.
                var sourceEntity = source as Entity;
                if (sourceEntity != null)
                {
                    // Use CMF to maintain "referenced by" links
                    SetSimplePropertyValue(
                        EntityType.PROPNAME_CoordinateSourceEntity, 
                        sourceEntity, 
                        (PropertySetArgs.SystemSpecifiedValue | PropertySetArgs.BypassValidation)
                    );
                }
                else
                {
                    // CoordinateSource is not an entity - set direct
                    this.CoordinateSource = source;
                }
        }

        #endregion


        #region CLR Properties

        public String CoordinateSourceWatchedProperty
        {
            get;
            set;
        }

        #endregion


        #region CMF Properties

        public IGridlineCoordinateSource CoordinateSource
        {
            get { return _coordinateSource; }
            set 
            {
                if (_coordinateSource == value)
                    return;

                // Hand over to CoordinateSourceEntity if the new value is an entity
                var valueEntity = value as Entity;
                if (valueEntity != null)
                {
                    this.CoordinateSourceEntity = valueEntity;
                    return;
                }
                    
                // Clean up previous Entity Coordinate Source event subscriptions
                if (_coordinateSource != null && _coordinateSource is Entity)
                    ((Entity)_coordinateSource).EntityPropertyChanged -= this.HandleCoordinateSourcePropertyChanged;

                // Set new value
                _coordinateSource = value;
            }
        }

        public Entity CoordinateSourceEntity
        {
            get { return _coordinateSource as Entity; }
            set
            {
                // Abort if nothing to do
                if (_coordinateSource == value)
                    return;

                // Validate value
                var valueCoordinateSource = Converters.CastTo<IGridlineCoordinateSource>(
                    source:value, 
                    exceptionTemplate: "Entities specified as a coordinate source must implement the IGridlineCoordinateSource interface. The specified entity cannot be used as a coordinate source.",
                    ensureNonNull:false
                );

                // Clean up previous Entity Coordinate Source event subscriptions
                if (_coordinateSource != null && _coordinateSource is Entity)
                    ((Entity)_coordinateSource).EntityPropertyChanged -= this.HandleCoordinateSourcePropertyChanged;

                // Set new value
                this._coordinateSource = valueCoordinateSource;

                // Subscribe to property change events from coordinate source
                if (this._coordinateSource != null)
                    ((Entity)this._coordinateSource).EntityPropertyChanged += this.HandleCoordinateSourcePropertyChanged;
            }
        }

        #endregion // CMF Properties


        #region Building Validation

        public override void Validate(Validator validator, ValidationMessageCollection messages)
        {
            // Do nothing
        }

        #endregion // Building Validation


        private void HandleCoordinateSourcePropertyChanged(Entity sender, EntityPropertyChangedArgs e)
        {
            // STEP 1: Validate state / arguments
                if (!(e.Entity is IGridlineCoordinateSource)) return;
                if (e.Property.Name != CoordinateSourceWatchedProperty) return;

            // STEP 2: Get new / previous coordinate from event
                var changeArgs = e as SimplePropertyChangedArgs;
                var prevValue = changeArgs != null ? Converters.ToDouble(changeArgs.PreviousValue, double.NaN, double.NaN) : double.NaN;
                var newValue = changeArgs != null ? Converters.ToDouble(changeArgs.NewValue, double.NaN, double.NaN) : double.NaN; 

            // STEP 3: Propagate changes to linked gridlines and raise PropertyChange event
                if (!double.IsNaN(newValue) && !double.IsNaN(prevValue))
                {
                    // Ignore "pingback" from property change events raised following a SetCoordinate operation
                    if (!double.IsNaN(this._lastCoordinateSet) && Math.Abs(this._lastCoordinateSet - this.Coordinate) < ModelPoint.Precision)
                        return;

                    // If the coordinate value has infact changed since we last updated, then store the 
                    // new (current) coordinate
                    this._lastCoordinateSet = this.CoordinateSource.CoordinateSourceToCoordinate(this, newValue);

                    // Perform actions on change (e.g. update linked gridlines)
                    OnCoordinateChange(prevValue, newValue, e.Flags, null, true);
                }
                    
        }


        protected override double DoGetCoordinate()
        {
            if (_coordinateSource == null)
            {
                if (this.IsReading)
                    return 0;

                throw new InvalidOperationException("CoordinateSource has not been set for this BoundGridline");
            }

            return _coordinateSource.GetCoordinate(this);
        }

        protected override PropertySetResult DoSetCoordinate(double coord, PropertySetArgs propertySetArgs)
        {
            // STEP 1: Get a reference to the Gridline Coordinate property definition
                Property coordinateProperty = this.Class.GetProperty(Gridline.EntityType.PROPNAME_Coordinate);

            // STEP 2: Check that CoordinateSource is defined
                if (_coordinateSource == null)
                {
                    // Coordinate comes from a base class, and will always be set before CoordinateSource 
                    // when reading. Because we're deriving coordinates from another entity there is no 
                    // need to attempt to propagate changes here. We should probably declare the (CMF) Coordinate 
                    // property in the SimpleGridline class instead of the base class.
                    if (this.IsReading)
                    {
                        return new PropertySetResult(
                            (OperationResult.Success | OperationResult.Cancelled), 
                            new IndeterminatePropertyValue(this.ToEntitySelection(), coordinateProperty )
                        );
                    }

                    throw new InvalidOperationException("CoordinateSource has not been set for this BoundGridline");
                }

            // STEP 3: Store last set coordinate, so that when property change event comes in from "watched property", 
            //         we can ignore it
                this._lastCoordinateSet = coord;

            // STEP 4: Record current value
                var coordPrevious = this.Coordinate;

            // STEP 5: Abort if nothing to do
                if (coordPrevious.IsEQ(coord, ModelPoint.EqualityTolerance))
                    return new PropertySetResult(
                        (OperationResult.Success | OperationResult.Cancelled),
                        this.GetPropertyValue(coordinateProperty, false, true)
                    );
            
            // STEP 5: Apply new coordinate to data source
                var result = _coordinateSource.SetCoordinate(this, coord, propertySetArgs);

            // STEP 6: RAISE PropertyChange event in associated "virtual" Coordinate property for this gridline
                if (result.IsSuccess())
                {
                    this.OnEntityPropertyChanged(
                        new SimplePropertyChangedArgs(
                            this,
                            coordinateProperty,
                            new SimplePropertyValue(this, coordinateProperty, coordPrevious),
                            new SimplePropertyValue(this, coordinateProperty, coord),
                            EntityPropertyChangeType.ItemValueChanged,
                            propertySetArgs
                        )
                    );
                }

            // RETURN: Result of property set operation on Coordinate Source
            return result;
        }



        #region CMF Methods

        protected override bool DoTryGetClrPropertyValue(string clrPropertyName, out object value)
        {
            switch (clrPropertyName)
            {
                case "Coordinate":
                    value = this.Coordinate;
                    return true;

                case "CoordinateSourceEntity":
                    value = this.CoordinateSourceEntity;
                    return true;

                default:
                    return base.DoTryGetClrPropertyValue(clrPropertyName, out value);
            }
        }

        protected override bool DoTrySetClrPropertyValue(string clrPropertyName, object value)
        {
            switch (clrPropertyName)
            {
                case "CoordinateSourceEntity":
                    this.CoordinateSourceEntity = (Entity)value;
                    return true;

                default:
                    return base.DoTrySetClrPropertyValue(clrPropertyName, value);
            }
        }

        #endregion



        #region CMFType Implementation

        public new class EntityType : EntityTypeBase
        {
            #region Property Name Constants

            public static readonly Guid CMF_CLASSID = new Guid("88F48842-EBA4-405F-A2D0-DABF52C2EFE6");
            public static readonly Guid CMF_SCHEMAID = new Guid("8612E4C7-B41E-4FF3-8DDF-249A0EB82285");

            public const string CMF_CLASSNAME = "BoundGridline";

            //public const string PROPNAME_CoordinateSource = "BoundGridline.CoordinateSource";
            public const string PROPNAME_CoordinateSourceEntity = "BoundGridline.CoordinateSourceEntity";

            //public static readonly Guid PROPID_CoordinateSource = new Guid("9F944115-34FD-44E6-B30A-F1EE3B30F1DA");
            public static readonly Guid PROPID_CoordinateSourceEntity = new Guid("33F284D6-8B5F-4772-8014-5227DB94D16A");

            #endregion


            public EntityType(CMFSystem system)
                : base(system)
            {
            }


			protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
			{
                return new BoundGridline(environment, args);
			}

			protected override string DoGetDefaultClassName()
			{
				return CMF_CLASSNAME;
			}
					

			#region Entity Storage Initialisation

			protected override OperationResult DoInitializeStorageProperties(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
			{
					// STEP 1: Create new objects
							//new Property(environment)
							//{
							//    Id = PROPID_MyFloatProperty,
							//    Domain = environment.Root,
							//    Name = PROPNAME_MyFloatProperty,
							//    InitialState = ObjectInitState.New,

							//    Type = SimplePropertyType.Instance,
							//    ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.Float,
							//    StorageType = PropertyStorageType.CMFStorage,
							//}.Save();

							//new Property(environment)
							//{
							//    Id = PROPID_MyEntityProperty,
							//    Domain = environment.Root,
							//    Name = PROPNAME_MyEntityProperty,
							//    InitialState = ObjectInitState.New,

							//    Type = OrderedChildEntityPropertyType.Instance,
							//    ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.EntityLink,
							//    StorageType = PropertyStorageType.CMFStorage,
							//}.Save();

					// RETURN: SUCCESS
					//return OperationResult.Success | OperationResult.DataChanged;
					return OperationResult.Success;
			}

			protected override OperationResult DoInitializeStorageSchemata(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
			{
					// STEP 1: Create new objects
							//new Resolv.CMF.Schema.Schema(environment)
							//{
							//    Id = CMF_SchemaId,
							//    Domain = environment.Root,
							//    Name = CMF_SchemaName,
							//    InitialState = ObjectInitState.New,

							//    Title = "xxx_Title_xxx",
							//    Description = "",

							//    PropertiesList = new[] 
							//                    {
							//                        environment.Properties[PROPID_MyFloatProperty],
							//                        environment.Properties[PROPID_MyEntityProperty],
							//                    }
							//}.Save();

					// RETURN: SUCCESS
					//return OperationResult.Success | OperationResult.DataChanged;
					return OperationResult.Success;
			}

			protected override OperationResult DoInitializeStorageClasses(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
			{
					// STEP 1: Create new objects
							//new Class(environment)
							//{
							//    Id = CMF_ClassId,
							//    Domain = environment.Root,
							//    Name = CMF_ClassName,
							//    InitialState = ObjectInitState.New,

							//    BaseId = Entity.EntityType.CMF_CLASSID,

							//    Title = schema.Title,
							//    Description = schema.Description,
							//    EntityTypeClass = typeof(MyEntity.EntityType),

							//    SchemataList = new[]
							//                    {
							//                        environment.Schemata[CMF_SchemaId],
							//                    }
							//}.Save(new CMFObjectSaveArgs { Depth = ObjectTreeDepth.AllReferenced });

					// RETURN: SUCCESS
					//return OperationResult.Success | OperationResult.DataChanged;
					return OperationResult.Success;
			}

			protected override OperationResult DoInitializeStoragePropertySettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
			{
					// STEP 1: Create new objects
							//PropertySettings.SetDefaultPropertySettings(
							//    PROPID_MyFloatProperty,
							//    new SimplePropertySettings(environment)
							//    {
							//        InitialState = ObjectInitState.New,
							//        Title = "xxx_Title_xxx",
							//        Description = "xxx_Description_xxx",
							//        IsUserVisible = true,
							//        IsUserEditable = true,
							//        IsReadOnly = false,
							//        IsGroupSettable = true,
							//        DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
							//        //DefaultValue = null,
							//    }
							//);

							//PropertySettings.SetDefaultPropertySettings(
							//    PROPID_MyEntityProperty,
							//    new CollectionPropertySettings(environment)
							//    {
							//        InitialState = ObjectInitState.New,
							//        Title = "xxx_Title_xxx",
							//        Description = "xxx_Description_xxx",
							//        IsUserVisible = true,
							//        IsUserEditable = true,
							//        IsReadOnly = false,
							//        IsGroupSettable = false,
							//        DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
							//        MinimumItems = 1,
							//        MaximumItems = 10,
							//        //DefaultValue = null,
							//    }
							//);

					// RETURN: SUCCESS
					//return OperationResult.Success | OperationResult.DataChanged;
					return OperationResult.Success;
			}

			protected override OperationResult DoInitializeStorageValueSettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
			{
					// STEP 1: Create new objects
							//ValueSettings.SetDefaultValueSettings(
							//    PROPID_MyEntityProperty,
							//    new NumericValueSettings(environment)
							//    {
							//        InitialState = ObjectInitState.New,
							//        AllowedRange = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 100000, "xxx_Label_OPTIONAL_xxx")
							//    }
							//);

							//ValueSettings.SetDefaultValueSettings(
							//    PROPID_MyEntityProperty,
							//    new EntityValueSettings(environment)
							//    {
							//        InitialState = ObjectInitState.New,
							//        AllowedClassNamesList = new[]
							//                {
							//                    MyOtherEntity.EntityType.CMF_CLASSNAME
							//                }
							//    }
							//);

					// RETURN: SUCCESS
					//return OperationResult.Success | OperationResult.DataChanged;
					return OperationResult.Success;
			}

			#endregion // Entity Storage Initialisation
        }

        #endregion
    }
}
