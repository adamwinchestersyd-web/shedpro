using System;
using System.Collections.Generic;

using System.Windows;
using System.Windows.Media;

using ForeSite.Designer.ViewModel;
using ForeSite.Designer.Drawing;
using ForeSite.Designer.BuildingValidation;
using ForeSite.Designer.Dimensioning;

using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.ValueTypes;
using Resolv.CMF.Storage;

namespace ForeSite.Designer.BuildingModel
{
    /// <summary>
    /// Base class for building components that expose dimensions
    /// </summary>
    public abstract class DimensionedComponent : Component, IDimensionSource
    {
        protected AssociativeCollectionPropertyValue _dimensionsLocked;

        #region Constructors

        protected DimensionedComponent(CMFEnvironment environment, Guid domainEID, string className, EntityInitArgs args)
            : base(environment, domainEID, className, args)
        {
        }

        #endregion // Constructors



        #region CMF Properties

        protected AssociativeCollectionPropertyValue DimensionsLocked
        {
            get 
            {
                if (_dimensionsLocked == null)
                    this.DimensionsLocked = new AssociativeCollectionPropertyValue(this, this.Class.GetProperty(EntityType.PROPNAME_DimensionsLocked));
               
                return _dimensionsLocked; 
            }

            set
            {
                if (_dimensionsLocked == value) return;

                // Unsubscribe from events
                if (_dimensionsLocked != null)
                    _dimensionsLocked.CollectionPropertyChanged -= new CollectionPropertyChangedEventHandler(_dimensionsLocked_CollectionPropertyChanged);

                // Set reference
                _dimensionsLocked = value;

                // Subscribe to events
                _dimensionsLocked.CollectionPropertyChanged += new CollectionPropertyChangedEventHandler(_dimensionsLocked_CollectionPropertyChanged);
            }
        }

        #endregion



        #region IDimensionSource methods

        /// <summary>
        /// Ensure that dimensions have a unique component name - even for 
        /// components that do not have a name set. Nameless components will 
        /// return a Class name and GUID id.
        /// </summary>
        string IDimensionSource.Name
        {
            get { return this.GetNameOrIdentity(); }
        }

        /// <summary>
        /// Invokes the appropriate dimensioning method on the specified dimensioner
        /// </summary>
        /// <param name="dimensioner"></param>
        /// <param name="e">Context for the dimensioning operation. Information such as the drawing controller, dimension set being built and the "pass" in progress</param>
        public virtual void AppendDimensions(Dimensioner dimensioner, DimensionBuildEventArgs e)
        {
            // Default Implementation: Do nothing
        }

        /// <summary>
        /// Gets an array of allowed dimension names for this component
        /// </summary>
        /// <returns></returns>
        public virtual string[] GetAvailableDimensionNames()
        {
            return new string[] { "OverallXSize", "OverallZSize", "OverallYSize" };
        }

        /// <summary>
        /// Returns an array of dimension Ids (component name / dimension name) that are 
        /// "linked" to the specified dimension and will (therefore) change if the specified 
        /// dimension is resized.
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public virtual string[] GetLinkedDimensionIds(string name)
        {
            // Default implementation returns no linked dimensions
            return new string[0];
        }
        

        /// <summary>
        /// Returns the length of a specified dimension only. Returns double.NaN if 
        /// it was not possible to fetch the specified dimension.
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public double GetDimensionLength(string name)
        {
            var dimension = this.GetDimensionInstance(name, null);
            return (dimension != null) ? dimension.Length : double.NaN;
        }

        /// <summary>
        /// Gets a new instance of the specified dimension
        /// </summary>
        /// <param name="name"></param>
        /// <param name="controller"></param>
        /// <returns></returns>
        public virtual DimensionBase GetDimensionInstance(string name, DrawingController controller)
        {
            switch (name.ToLower())
            {
                case "overallysize":
                    {
                        Dimension result = new Dimension(
                            end1Coord: this.GetBoundingCoordinate(ModelAxisDirection.Bottom, ComponentBoundsType.OverallBounds),
                            end2Coord: this.GetBoundingCoordinate(ModelAxisDirection.Top, ComponentBoundsType.OverallBounds),
                            direction: ModelAxis.Y,
                            name: "OverallYSize",
                            component: this
                        );
                        result.IsInteractive = false;
                        return result;
                    }

                case "overallxsize":
                    {
                        Dimension result = new Dimension(
                            end1Coord: this.GetBoundingCoordinate(ModelAxisDirection.Left, ComponentBoundsType.OverallBounds),
                            end2Coord: this.GetBoundingCoordinate(ModelAxisDirection.Right, ComponentBoundsType.OverallBounds),
                            direction: ModelAxis.X,
                            name: "OverallXSize",
                            component: this
                        );
                        result.IsInteractive = false;
                        return result;
                    }

                case "overallzsize":
                    {
                        Dimension result = new Dimension(
                            end1Coord: this.GetBoundingCoordinate(ModelAxisDirection.Rear, ComponentBoundsType.OverallBounds),
                            end2Coord: this.GetBoundingCoordinate(ModelAxisDirection.Front, ComponentBoundsType.OverallBounds),
                            direction: ModelAxis.Z,
                            name: "OverallZSize",
                            component: this
                        );
                        result.IsInteractive = false;
                        return result;
                    }

                default:
                    throw new ArgumentOutOfRangeException("name", String.Format("Dimension {0} not found", name));
            }
            
        }


        public virtual PropertySetResult SetGrappleEnd(string name, DimensionEnd end, Gridline newGridline, double newCoord, Resolv.CMF.PropertySetArgs propertySetArgs)
        {
            // Default implementation has no dimensions
            throw new ArgumentException(String.Format("Grapple {0} not found in SetGrappleEnd() for class \"{1}\"", name, this.GetType().Name), "name");
        }

        public virtual PropertySetResult SetDimensionLength(string name, double length, PropertySetArgs propertySetArgs)
        {
            throw new ArgumentException(String.Format("Dimension {0} not found in SetDimensionLength() for class \"{1}\"", name, this.GetType().Name), "name");
        }


        public virtual bool IsDimensionLocked(string name)
        {
            // Default Implementation
            return DimensionsLocked.ContainsKey(name);
        }






        public virtual bool IsGridDimensionLocked(string name)
        {
            throw new ArgumentException(String.Format("Dimension {0} not found in IsGridDimensionLocked()", name), "name");
        }

        public virtual bool IsGridlineGrappleLocked(string name)
        {
            return IsDimensionLocked(name);
        }


        public virtual void SetGridDimensionLocked(string name, bool locked, PropertySetArgs propSetArgs)
        {
            throw new ArgumentException(String.Format("Dimension {0} not found in SetGridDimensionLocked() for class \"{1}\"", name, this.GetType().Name), "name");
        }

        public virtual void SetGrappleLocked(string name, bool locked, PropertySetArgs propSetArgs)
        {
            SetDimensionLocked(name, locked, propSetArgs);
        }



        public virtual bool IsDimensionLocked(DimensionBase dimension)
        {
            if (dimension is GridlineGrapple)
                return IsGridlineGrappleLocked(dimension.Name);
            
            if (dimension is GridDimension)
                return IsGridDimensionLocked(dimension.Name);
            
            if (dimension is Dimension)
                return IsDimensionLocked(dimension.Name);
            
            throw new Exception("Unsupported dimension type");
        }



        #endregion


        /// <summary>
        /// Applies a specified size to a given dimension
        /// </summary>
        /// <param name="name"></param>
        /// <param name="length"></param>
        /// 
        //public virtual PropertySetResult SetDimensionLength(string name, double length, PropertySetArgs propertySetArgs)
        //{
        //    // Default implementation has no dimensions
        //    throw new ArgumentException(String.Format("Dimension {0} not found", name), "name");
        //}


        public virtual void SetDimensionLocked(DimensionBase dimension, bool locked, PropertySetArgs propSetArgs)
        {
            if (dimension is GridlineGrapple)
                SetGrappleLocked(dimension.Name, locked, propSetArgs);
            else if (dimension is GridDimension)
                SetGridDimensionLocked(dimension.Name, locked, propSetArgs);
            else if (dimension is Dimension)
                SetDimensionLocked(dimension.Name, locked, propSetArgs);
            else
                throw new Exception("Unsupported dimension type");
        }

        /// <summary>
        /// Applies a specified size to a given dimension
        /// </summary>
        /// <param name="dimension"></param>
        /// <param name="length"></param>
        /// 
        public virtual PropertySetResult SetDimensionLength(DimensionBase dimension, double length, PropertySetArgs propertySetArgs)
        {
            if (dimension == null)
            {
                return new PropertySetResult(OperationResult.Failure | OperationResult.Cancelled, null,
                                             MessageType.SystemError,
                                             "An internal error has occured. The dimension could not be set.",
                                             "No dimension was supplied to SetDimensionLength() method.",
                                             "ERR_DIMENSION_NULL");
            }

            return SetDimensionLength(dimension.Name, length, propertySetArgs);
        }


        public virtual void SetDimensionLocked(string name, bool locked, PropertySetArgs propSetArgs)
        {
            // STEP 1: Lazy-Initialise collection if required
                //if (_dimensionsLocked == null)
                //    _dimensionsLocked = new AssociativeCollectionPropertyValue(this, this.Class.GetProperty(EntityType.PROPNAME_DimensionsLocked));


            // STEP 2: TEMP CODE: Prevent validation on lock/unlock
                //YingZ: Flagging the dimension lock property change to bypass the validation for now as
                //iterator is cauing a bug (the unlocked bay will be resized by the validator)
                //Eventually we will need to implement a selective validation system, ie, depending upon
                //the property changed, the validator will selectively validate parts of the building.
                //E.g., unlock/ lock a dimension should NOT trigger an auto-bay resizing.
                propSetArgs |= PropertySetArgs.BypassValidation;


            // STEP 2: Update dictionary if necessary
                if (DimensionsLocked.ContainsKey(name))
                {
                    // OPTION 2a: The item exists in the collection. Only do something if we 
                    //            have been asked to unlock the dimension
                    if (!locked)
                    {
                        DimensionsLocked.DeleteValue(name, propSetArgs);
                    }
                }
                else
                {
                    // OPTION 2b: The item does not exist in the collection. Only do something 
                    //            if we have been asked to lock the dimension.
                    if (locked)
                    {
                        object prevValue;
                        DimensionsLocked.SetValue(name, true, propSetArgs, out prevValue);
                    }
                }

        }



        void _dimensionsLocked_CollectionPropertyChanged(PropertyValue sender, CollectionPropertyChangedArgs e)
        {
            switch (e.ChangeType)
            {
                case EntityPropertyChangeType.ItemAdded:
                    OnDimensionLocked(e.NewKey.ToString());
                    break;

                case EntityPropertyChangeType.ItemRemoved:
                    OnDimensionUnlocked(e.PreviousKey.ToString());
                    break;
            }
        }


        protected virtual void OnDimensionLocked(string dimensionName)
        {
            // Default implementation: Do nothing
        }
        protected virtual void OnDimensionUnlocked(string dimensionName)
        {
            // Default implementation: Do nothing
        }




        #region CMF Methods

        protected override bool DoTryGetClrPropertyValue(string clrPropertyName, out object value)
        {
            switch (clrPropertyName)
            {
                case "DimensionsLocked":
                    value = this.DimensionsLocked;
                    return true;

                default:
                    return base.DoTryGetClrPropertyValue(clrPropertyName, out value);
            }
        }

        protected override bool DoTrySetClrPropertyValue(string clrPropertyName, object value)
        {
            switch (clrPropertyName)
            {
                case "DimensionsLocked":
                    var valueNative = value as AssociativeCollectionPropertyValue;
                    if ((valueNative == null) && (value != null))
                        throw new ArgumentException("Type Mismatch: DimensionsLocked property must be an AssociativeCollectionPropertyValue", "value");

                    this.DimensionsLocked = valueNative;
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

            public static readonly Guid CMF_CLASSID = new Guid("A110DCAE-D8C4-43F8-9D41-550E67B63757");
            public static readonly Guid CMF_SCHEMAID = new Guid("6CDF51F8-D1DB-4A92-A9C7-09D10DDDFD31");

            public const string CMF_CLASSNAME = "DimensionedComponent"; //"Component.DimensionedComponent"

            public const string PROPNAME_DimensionsLocked = "DimensionedComponent.DimensionsLocked";

            public static readonly Guid PROPID_DimensionsLocked = new Guid("7E42BB7E-45B8-4797-B0A9-3B9DDF0BFD2C");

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
