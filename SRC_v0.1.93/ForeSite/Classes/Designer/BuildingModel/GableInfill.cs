using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;

using ForeSite.Designer.ViewModel;
using ForeSite.Designer.Drawing;
using ForeSite.Designer.BuildingValidation;
using Resolv.CMF.Storage;
using Resolv.Extensions.System;


namespace ForeSite.Designer.BuildingModel
{
    /// <summary>
    /// <para>
    /// Gable InFill component. (A gable infill is a triagular section of sheeting 
    /// that covers the roof section at the end of the shed, between the eave line 
    /// and the apex of the roof). 
    /// </para>
    /// <para>
    /// It is essentially an end-wall with less reinforcement, which has a base 
    /// height equal to the eave height).
    /// </para>
    /// </summary>
    public class GableInfill : EndWall
    {
        public static readonly double DefaultBottomHeightOffset = 400.0;


        private double? _bottomHeightOffset;
        public bool _bottomHeightIsRefreshing;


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
        public GableInfill(CMFEnvironment environment, EntityInitArgs args = null) 
            : base(environment, environment.Root.Id, EntityType.CMF_CLASSNAME, args)
        {
        }

        #endregion // Constructors


        #region Properties

        public override bool IsUserRelocatable
        {
            get { return false; }
        }

        public override bool IsSplittable
        {
            get { return false; }
        }

        public override PlanDisplayMode PlanDisplayMode
        {
            get
            {
                return PlanDisplayMode.Ghosted;
            }
        }

        public override string TitlePrefix
        {
            get { return "Gable Infill Section"; }
        }

        public ModelAxisDirection Position{ get; set; }


        protected override void OnEntityPropertyChanged(EntityPropertyChangedArgs e)
        {
            // STEP 1: Base functionality
                base.OnEntityPropertyChanged(e);

            // STEP 2: Special cases
                // 2a) Clear bottom height offset on set of bottom height value
                if (e.Property.Name == Wall.EntityType.PROPNAME_BottomHeight)
                {
                    if (!this._bottomHeightIsRefreshing && !this.IsReading)
                    {
                        this.BottomHeightOffset = null;
                        this.SetDimensionLocked("bottomheight", false, PropertySetArgs.SystemSpecifiedValue);
                    }
                }
        }

        /// <summary>
        /// Positive value to extend downwards
        /// </summary>
        public double? BottomHeightOffset
        {
            get { return _bottomHeightOffset; }
            set
            {
                if (object.Equals(_bottomHeightOffset, value))
                    return;

                if (_bottomHeightOffset != null && value != null && _bottomHeightOffset.Value.IsEqualToModelDimension(value.Value))
                    return;

                _bottomHeightOffset = value;

                this.RefreshBottomHeight();
            }
        }

        protected void RefreshBottomHeight()
        {
            if (this._bottomHeightOffset == null) 
                return;

            if (this.Building == null)
                return;

            this._bottomHeightIsRefreshing = true;
            if (this.IsReading)
                this._bottomHeight = Building.Height - this._bottomHeightOffset.Value;    // Avoid calls that might trigger a RefreshAllProperties during initialisation
            else
                this.BottomHeight = Building.Height - this._bottomHeightOffset.Value;
            this._bottomHeightIsRefreshing = false;
        }

        protected void RefreshBottomHeightOffset()
        {
            if (this.Building == null)
                return;

            this.BottomHeightOffset = this.Building.Height - this.BottomHeight;
        }

        #endregion


        protected override void OnComponentAdded(Building building)
        {
            // STEP 1: Delegate to base functionality
                base.OnComponentAdded(building);

            // STEP 2: Refresh bottom height property if it is linked to building height
                this.RefreshBottomHeight();
        }

        protected override void OnParentStructurePropertyChanged(Entity sender, EntityPropertyChangedArgs e)
        {
            if (sender != e.Entity) return;     // Event that has bubbled up
            if ((this.IsReading) || (e.Entity == null) || e.Entity.IsReading) return;

            base.OnParentStructurePropertyChanged(sender, e);

            switch (e.Property.Name)
            {
                case Building.PROPNAME_Height:
                    var offset = this.BottomHeightOffset;
                    if (offset != null)
                    {
                        this.BottomHeight = Building.Height - offset.Value;    
                    }
                    break;

                default:
                    break;
            }
        }


        #region IDimensionSource Implementation

        public override PropertySetResult SetDimensionLength(string name, double length, PropertySetArgs propertySetArgs)
        {
            switch (name.ToLower())
            {
                case "height":
                    {
                        double offset = length - (this.Building.RoofApexHeight - this.Building.Height);
                        return this.SetSimplePropertyValue(EntityType.PROPNAME_BottomHeightOffset, offset, PropertySetArgs.SystemSpecifiedValue);
                    }

                case "bottomheight":
                    {
                        var setResult = base.SetDimensionLength(name, length, propertySetArgs);
                        return setResult;
                    }

                default:
                    return base.SetDimensionLength(name, length, propertySetArgs);
            }

        }

        public override void SetDimensionLocked(string name, bool locked, PropertySetArgs propSetArgs)
        {
            // STEP 1: Call on base functionality
            base.SetDimensionLocked(name, locked, propSetArgs);

            // STEP 2: Special case handling for bottom height dimension
            switch (name.ToLower())
            {
                case "height":
                    if (!locked)
                        this.BottomHeightOffset = null;
                    else
                        this.RefreshBottomHeightOffset();
                    break;
                case "bottomheight":
                    if (locked)
                        this.BottomHeightOffset = null;
                    else
                        this.RefreshBottomHeightOffset();
                    break;
            }
        }

        public override bool IsDimensionLocked(string name)
        {
            switch (name.ToLower())
            {
                case "height":
                    return (this.BottomHeightOffset != null);

                case "bottomheight":
                    return (this.BottomHeightOffset == null);

                default:
                    return base.IsDimensionLocked(name);
            }
        }

        public override DimensionBase GetDimensionInstance(string name, DrawingController controller)
        {
            // STEP 1: Call on base functionality
                var result = base.GetDimensionInstance(name, controller);

             //STEP 2: override specific dimensions
               switch (name.ToLower())
               {
                   case "height":
                       result.LengthMaximum = Math.Truncate(this.Building.RoofApexHeight - this.Building.GroundPlaneMinY);
                       result.LengthMaximumSafe = result.LengthMaximum;
                       result.InteractiveRegions = DimensionRegion.ALL;
                       result.DrawingRegions = DimensionRegion.ALL;
                       break;


                   case "bottomheight":
                       result.InteractiveRegions = DimensionRegion.ALL;
                       result.DrawingRegions = DimensionRegion.ALL;
                       break;

                   case "topheight":
                       // Hide this dimension
                       result = null;
                       break;
               }


            return result;
        }



        #endregion // IDimensionSource Implementation


        #region Validation

        public override void Validate(Validator Validator, ValidationMessageCollection Messages)
        {
            Validator.ValidateGableInfill(this, Messages);
        }

        #endregion


        #region CMF Methods

        protected override bool DoTryGetClrPropertyValue(string clrPropertyName, out object value)
        {
            switch (clrPropertyName)
            {
                case "Position":
                    value = this.Position;
                    return true;

                case "BottomHeightOffset":
                    value = this.BottomHeightOffset;
                    return true;

                default:
                    return base.DoTryGetClrPropertyValue(clrPropertyName, out value);
            }
        }

        protected override bool DoTrySetClrPropertyValue(string clrPropertyName, object value)
        {
            switch (clrPropertyName)
            {
                case "Position":
                    this.Position = (ModelAxisDirection)value;
                    return true;

                case "BottomHeightOffset":
                    this.BottomHeightOffset = (double?)value;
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

            public static readonly Guid CMF_CLASSID = new Guid("25879699-B3ED-48BB-9787-D77502A08C1B");
            public static readonly Guid CMF_SCHEMAID = new Guid("721B850E-3616-480B-9390-A2D88FFC7429");

            public const string CMF_CLASSNAME = "GableInfill"; //"EndWall.GableInfill"

            public const string PROPNAME_Position = "GableInfill.Position";
            public const string PROPNAME_BottomHeightOffset = "GableInfill.BottomHeightOffset";

            public static readonly Guid PROPID_Position = new Guid("FD25C298-13DA-42B1-BD79-736A978CF056");
            public static readonly Guid PROPID_BottomHeightOffset = new Guid("7F09819E-4F81-44F1-9C47-00DE3C2849DA");

            #endregion

            public EntityType(CMFSystem system)
                : base(system)
            {
            }



			protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
			{
                return new GableInfill(environment, args);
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
