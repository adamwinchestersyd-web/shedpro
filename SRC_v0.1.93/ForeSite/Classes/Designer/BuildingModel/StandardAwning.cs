using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Media;
using System.Windows.Media.Media3D;

using System.Diagnostics;

using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;

using ForeSite.Designer.ViewModel;
using ForeSite.Designer.Drawing;
using ForeSite.Designer.Dimensioning;
using Resolv.CMF.Storage;


namespace ForeSite.Designer.BuildingModel
{
    /// <summary>
    /// Defines behaviour for fixed-size openings
    /// </summary>
    public sealed class StandardAwning : Awning
    {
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
        public StandardAwning(CMFEnvironment environment, EntityInitArgs args = null) 
            : base(environment, environment.Root.Id, EntityType.CMF_CLASSNAME, args)
        {
        }

        #endregion // Constructors


        #region Awning Implementation

        protected override string TitleBase
        {
            get { return "Standard Awning"; }
        }

        public override double RafterInsideCenterZCoordinate
        {
            get
            {
                // Begin at face of eave purlin
                return ((this.Building.Width / 2.0) + (this.RafterProfileZDelta / 2.0)) * (double)this.Orientation.GetAxisIncrement();
            }
        }
        public override double RafterInsideCenterYCoordinate
        {
            get { return this.Building.Height - (this.RafterProfileYDelta / 2.0); }
        }

        #endregion // Awning Implementation


        #region CMF Properties

        public override int RoofApexHeight
        {
            get
            {
                //For a standard type awning, the hight (apex height) of the awning roof is the same 
                //as the building side wall height
                return (int)Building.Height;
            }     
        }

        public override int RoofBaseHeight
        {
            get { return RoofApexHeight - RoofApexAdditionalHeight; }
            set { throw new Exception("RoofBaseHeight can not be set for StandardAwning."); }
        }

        public override bool ObfuscatesShedGutter
        {
            get { return true; }
        }

        public override AwningRafterAttachmentLocation RafterAttachmentType
        {
            get { return AwningRafterAttachmentLocation.EavePurlin; }
        }

        #endregion



        #region Validation

        public override void Validate(ForeSite.Designer.BuildingValidation.Validator Validator, ForeSite.Designer.BuildingValidation.ValidationMessageCollection Messages)
        {
            Validator.ValidateStandardAwning(this, Messages);
        }

        #endregion



        #region IGridlineCoordinateSource interface

        public override double GetCoordinate(Gridline gridline)
        {
            processCommonGridlineRequest(gridline);

            if (gridline == GridlineEave)
                return RoofBaseHeight;
            else if (gridline == GridlineApex)
                throw new Exception("Invalid Request. StandardAwning's ApexGridline should use Building as a CoordinateSource.");
            else
                throw new Exception("Requested gridline not found, no coordinate can be found via IGridlineCoordinateSource");
        }

        public override PropertySetResult SetCoordinate(Gridline gridline, double coordinate, PropertySetArgs propertySetArgs)
        {
            processCommonGridlineRequest(gridline);

            if (gridline == GridlineEave)
                throw new Exception("Invalid Request. StandardAwning's EaveGridline Coordinate can not be set.");
            else if (gridline == GridlineApex)
                throw new Exception("Invalid Request. StandardAwning's ApexGridline should use Building as a CoordinateSource.");
            else
                throw new Exception("Requested gridline not found, no coordinate can be found via IGridlineCoordinateSource");
        }

        #endregion


        //TODO: Find a way to prevent new gridlines being created and addded if an exisiting one is already in place 
        //(mostly due to loading exisiting design)
        protected override void InitializeComponentSourceGridlines(Grid grid)
        {
            PropertySetArgs propSetArgs = PropertySetArgs.BypassValidation | PropertySetArgs.SystemSpecifiedValue | PropertySetArgs.SuppressChangeNotifications;

            base.InitializeComponentSourceGridlines(grid);

            Gridline gridline = this.GridlineEave;
            if (gridline == null)
            {
                gridline = new BoundGridline(this.Environment.Root, ModelAxis.Y, GridlinePositionMode.Absolute, null, this); //Absolute or Fixed?
                this.SetSimplePropertyValue(Awning.EntityType.PROPNAME_GridlineEave, gridline, propSetArgs);
                grid.RegisterGridline(gridline); //This step is so easy to miss!!!!
            }

            gridline = this.GridlineApex;
            if (gridline == null)
            {
                this.SetSimplePropertyValue(Awning.EntityType.PROPNAME_GridlineApex, Building.GridlineEave, propSetArgs);
            }
        }

        protected override void OnBuildingPropertyChanged(Entity sender, EntityPropertyChangedArgs e)
        {
            // STEP 1: Delegate to base
                base.OnBuildingPropertyChanged(sender, e);

            // STEP 2: ABORT if no need to continue
                if (e.Entity != this.Parent)
                    return;

            // STEP 3: Notify walls of change in height
                switch (e.Property.Name)
                {
                    case Building.PROPNAME_Height:
                        this.OnWallParentStructureBoundsChanged();
                        break;
                }
        }


        #region Dimensioning Methods

        public override DimensionBase GetDimensionInstance(string name, DrawingController controller)
        {
            DimensionBase dim = null;
            Grid grid = Building.Grid;

            switch (name.ToLower())
            {
                case "lengthgrapple":
                    dim = new GridlineGrapple(GridlineLeft, GridlineRight, DimensionEndType.Movable, DimensionEndType.Movable, ModelAxis.X, "LengthGrapple", this);

                    int snapStartIdx = 0;
                    int snapEndIdx = Building.Frames.Count - 1;

                    Awning left = GetNextAwningLeft();
                    Awning right = GetNextAwningRight();

                    if (left != null)
                    {
                        if (left.GetType() == this.GetType())
                            snapStartIdx = left.RightFrameIndex;
                        else
                            snapStartIdx = left.RightFrameIndex + 1;
                    }
                    if (right != null)
                    {
                        if (right.GetType() == this.GetType())
                            snapEndIdx = right.LeftFrameIndex;
                        else
                            snapEndIdx = right.LeftFrameIndex - 1;
                    }

                    List<Gridline> stops = new List<Gridline>();
                    for (int i = snapStartIdx; i <= snapEndIdx; i++)
                        stops.Add((Building.Frames[i] as PortalFrame).GridlineX);

                    ((GridlineGrapple)dim).GridlineStops = stops;
                    dim.SizingMode = DimensionSizingMode.GridlineStopsOnly | DimensionSizingMode.Draggable;

                    return dim;

                default:
                    return base.GetDimensionInstance(name, controller);
            }
        }

        public override void AppendDimensions(Dimensioner dimensioner, DimensionBuildEventArgs e)
        {
            dimensioner.DimensionStandardAwning(this, e);
        }

        #endregion



        #region Awning Overrides

        public override AwningFrame NewAwningFrame()
        {
            return new StandardAwningFrame(this.Environment);
        }

        #endregion  // Awning Overrides



        #region IWallParentStructure Implementation

        // Currently implemented at base Awning class

        #endregion



        #region CMFType Implementation

        public new class EntityType : EntityTypeBase
        {
            #region Property Name Constants

            public static readonly Guid CMF_CLASSID = new Guid("251D8D99-4581-451C-9C7B-6F52BFB7656F");
            public static readonly Guid CMF_SCHEMAID = new Guid("501DA42B-3012-4F5F-99E4-121EB2616BEF");

            public const string CMF_CLASSNAME = "StandardAwning"; //"DimensionedComponent.StandardAwning"

            #endregion

            public EntityType(CMFSystem system)
                : base(system)
            {
            }


			protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
			{
                return new StandardAwning(environment, args);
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