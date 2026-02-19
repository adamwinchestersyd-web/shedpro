using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using System.Windows.Media;

using Resolv.CMF;
using Resolv.CMF.Entities;

using ForeSite.Designer.BuildingValidation;
using ForeSite.Designer.ViewModel;
using ForeSite.Designer.Drawing;
using ForeSite.Designer.Dimensioning;

using Resolv.CMF.Storage;

namespace ForeSite.Designer.BuildingModel
{
    public class AwningRakingBeam : AwningSupport
    {
        #region Constant Declarations

        public static readonly double ColumnGap = RAKING_BEAM_COLUMN_GAP;

        private const double RAKING_BEAM_COLUMN_GAP = 25;
        private const int BEAM_DRAWING_OFFSET = 1;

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
        public AwningRakingBeam(CMFEnvironment environment, EntityInitArgs args = null) 
            : base(environment, environment.Root.Id, EntityType.CMF_CLASSNAME, args)
        {
        }

        #endregion // Constructors



        #region CMF Properties

        // No CMF properties required, other than inherited Position (front | rear) property

        #endregion // CMF Properties



        #region Public Properties

            #region Bounding Gridline Properties

            protected override Gridline DoGetLeftBoundingGridline(ComponentBoundsType boundsType)
            {
                return this.SupportPortalFrame.LeftNeighbourFrame.GridlineX;
            }
            protected override Gridline DoGetRightBoundingGridline(ComponentBoundsType boundsType)
            {
                return this.SupportPortalFrame.RightNeighbourFrame.GridlineX;
            }

            protected override Gridline DoGetBottomBoundingGridline(ComponentBoundsType boundsType)
            {
                return this.ParentAwning.GridlineEave;
            }

            #endregion // Bounding Gridline Properties

        public double ProfileBreadth
        {
            get { return this.Building.AwningRakingBeamMaterial.ProfileBreadth; }
        }

        public double ProfileDepth
        {
            get { return this.Building.AwningRakingBeamMaterial.ProfileDepth; }
        }

        public double ProfileLip
        {
            get { return this.Building.AwningRakingBeamMaterial.ProfileLip; }
        }



        public Gridline SupportLeftXGridline
        {
            get { return this.GetPortalFrameAt(-1).GridlineX; }
        }

        public Gridline SupportRightXGridline
        {
            get { return this.GetPortalFrameAt(1).GridlineX; }
        }

        #endregion // Public Properties



        #region ISupport Interface

        public override bool SupportIsSpan
        {
            get { return true; }
        }

        public override bool SupportRequiresFooting
        {
            get { return false; }
        }

        public override bool SupportRequiresPad
        {
            get { return false; }
        }

        /// <summary>
        /// Gets the left end X coordinate of the beam. 
        /// </summary>
        public override double SupportLeftXCoordinate
        {
            get
            {
                //return this.LeftPortalFrame.RightXCoordinate + RAKING_BEAM_COLUMN_GAP;

                AwningFrame awningFrame = this.GetAwningFrameAt(-1);
                if (awningFrame == this.ParentAwning.LeftAwningFrame)
                {
                    return awningFrame.RafterLeftXCoordinate;
                }

                return this.GetNeighborSupportCoordinate(ModelAxisDirection.Left, ModelAxisDirection.Right) + RAKING_BEAM_COLUMN_GAP;
            }
        }

        /// <summary>
        /// Gets the right end X coordinate of the beam
        /// </summary>
        public override double SupportRightXCoordinate
        {
            get
            {
                AwningFrame awningFrame = this.GetAwningFrameAt(1);
                if (awningFrame == this.ParentAwning.RightAwningFrame)
                {
                    return awningFrame.RafterRightXCoordinate;
                }

                //return this.RightPortalFrame.LeftXCoordinate - RAKING_BEAM_COLUMN_GAP;
                return this.GetNeighborSupportCoordinate(ModelAxisDirection.Right, ModelAxisDirection.Left) + RAKING_BEAM_COLUMN_GAP;
            }
        }

        private double GetNeighborSupportCoordinate(ModelAxisDirection supportOffset,
            ModelAxisDirection coordinateDirection)
        {
            if (supportOffset.GetAxis() != ModelAxis.X)
                throw new ArgumentOutOfRangeException("supportOffset", "supportOffset must be left or right");

            int offset = (int) supportOffset.GetAxisIncrement();
            AwningFrame awningFrame = this.GetAwningFrameAt(offset);
            AwningSupport support = awningFrame.Support;
            if (support == null)
            {
                throw new Exception("Building model not valid. Unable to get left or right coordinate of awning raking beam because neighbour frame does not have a support");
            }

            return support.GetBoundingCoordinate(coordinateDirection, ComponentBoundsType.OverallBounds);
        }


        public override double SupportFrontZCoordinate
        {
            get { return this.SupportOriginZCoordinate + (this.ProfileBreadth / 2); }
        }

        public override double SupportRearZCoordinate
        {
            get { return this.SupportOriginZCoordinate - (this.ProfileBreadth / 2); }
        }


        public override double SupportTopYCoordinate
        {
            get { return this.SupportOriginYCoordinate + (this.ProfileDepth / 2); }
        }

        public override double SupportBottomYCoordinate
        {
            get { return this.SupportOriginYCoordinate - (this.ProfileDepth / 2); }
        }


        public override double SupportOriginXCoordinate
        {
            get { return this.SupportOriginXGridline.Coordinate; }
        }



        public double SupportOriginYCoordinate
        {
            get
            {
                // TODO: Verify construction of Awning raking beams and where they should be positioned vertically
                return this.ParentAwning.RoofBaseHeight - this.ProfileDepth;
            }
        }


        public override double SupportOriginZCoordinate
        {
            get
            {
                double result = (Building.Width / 2) + this.ParentAwning.Width - (this.ProfileBreadth / 2) + BEAM_DRAWING_OFFSET;

                if (this.ParentAwningFrame.Orientation == ModelAxisDirection.Rear)
                    result = -result;

                return result;
            }
        }



        public override double SupportXSize
        {
            get { return Math.Abs(this.SupportRightXCoordinate - this.SupportLeftXCoordinate); }
        }

        public override double SupportZSize
        {
            get { return this.ProfileBreadth; }
        }


        #endregion // ISupport Interface



        #region ViewModel Generation

        public override void AppendModelPlanesForOrtho(ModelPlaneCollection planes, DrawingController drawingController)
        {
            // Nothing to do

            //// STEP 1: Check Input
            //    PortalFrame portalFrame = this.SupportPortalFrame;
            //    if ((portalFrame.Index <= 0) || (portalFrame.Index >= Building.Frames.Count))
            //        return;

            //// STEP 2: Initialise Variables
            //    // Drawing Layer
            //    DrawingLayer layer = DrawingController.DrawingLayers["building"];

            //// STEP 3: Get X Coordinates of frames on either side of raking beam 
            ////         and calculate length of beam
            //    double xOrigin = this.SupportLeftXCoordinate;
            //    double xDest = this.SupportRightXCoordinate;

            //    double length = Math.Abs(xDest - xOrigin);

            //    ModelPoint origin = new ModelPoint(xOrigin, this.SupportOriginYCoordinate, this.SupportOriginZCoordinate);                

            //// STEP 4: Build Beam
            //    ModelPlane[] planes = ModelShapes.BuildCSection(this.ParentAwningFrame, layer, origin, length, this.ProfileDepth, this.ProfileBreadth, this.ProfileLip, Colors.LightGray);

            //    ModelPlane.Rotate(planes, origin, 0, -90, 0);

            //    if (this.SupportPosition == ModelAxisDirection.Rear)
            //        ModelPlane.Rotate(planes, origin, 0, 0, 180);

            //    Planes.Add(planes);           
        }

        public override void AppendModelPlanesForPlan(ModelPlaneCollection planes, DrawingController drawingController)
        {
            // Do Nothing
        }

        #endregion



        #region Dimensioning Methods

        public override string[] GetAvailableDimensionNames()
        {
            return new string[] { };
        }

        public override DimensionBase GetDimensionInstance(string Name, DrawingController controller)
        {
            throw new NotImplementedException("Dimensions for awning raking beans not implemented");
        }

        public override string[] GetLinkedDimensionIds(string name)
        {
            return base.GetLinkedDimensionIds(name);
        }

        /*public override PropertySetResult SetDimensionLength(string name, double length, double lengthDistribution, PropertySetArgs propertySetArgs)
        {
            throw new NotImplementedException("Dimensions for awing raking beams not implemented");
        }*/

        public override void AppendDimensions(Dimensioner dimensioner, DimensionBuildEventArgs e)
        {
            // TODO: Implement This
        }

        #endregion



        #region IAnchor Interface

        // TODO: Raise this event when appropriate
        // public event AnchorPositionChangedEventHandler AnchorPositionChanged;

        public override double GetAnchorCoordinate(ModelAxisDirection edge)
        {
            switch (edge)
            {
                case ModelAxisDirection.Front:
                    return SupportFrontZCoordinate;

                case ModelAxisDirection.Rear:
                    return SupportRearZCoordinate;

                case ModelAxisDirection.Left:
                    return this.SupportLeftXCoordinate;

                case ModelAxisDirection.Right:
                    return SupportRightXCoordinate;

                case ModelAxisDirection.Top:
                    return this.SupportTopYCoordinate;

                case ModelAxisDirection.Bottom:
                    return this.SupportBottomYCoordinate;

                default:
                    throw new ArgumentNullException("Invalid edge, edge must be Front, Rear, Left, Right, Top or Bottom", "edge");
            }
        }


        public override Gridline GetAnchorGridline(ModelAxisDirection edge)
        {
            switch (edge)
            {
                case ModelAxisDirection.Front:
                case ModelAxisDirection.Rear:
                    return this.SupportOriginZGridline;

                case ModelAxisDirection.Left:
                    return this.SupportLeftXGridline;

                case ModelAxisDirection.Right:
                    return this.SupportRightXGridline;

                case ModelAxisDirection.Top:
                case ModelAxisDirection.Bottom:
                    return (this.Building != null) ? this.Building.GridlineEave : null;

                default:
                    throw new ArgumentNullException("Invalid edge, edge must be Front, Rear, Left, Right, Top or Bottom", "edge");
            }
        }

        #endregion IAnchor Interface


        #region Validation

        public override void Validate(Validator Validator, ValidationMessageCollection Messages)
        {
            Validator.ValidateAwningRakingBeam(this, Messages);
        }

        #endregion


        #region CMFType Implementation

        public new class EntityType : EntityTypeBase
        {
            #region Property Name Constants

            public static readonly Guid CMF_CLASSID = new Guid("AC259A01-D119-42A2-9054-52CF70659224");
            public static readonly Guid CMF_SCHEMAID = new Guid("B573DE3C-85CA-4E4D-94AE-00F7714C6C6A");

            public const string CMF_CLASSNAME = "AwningRakingBeam"; //"DimensionedComponent.AwningSupport.AwningRakingBeam"

            #endregion

            public EntityType(CMFSystem system)
                : base(system)
            {
            }

            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
			{
                return new AwningRakingBeam(environment, args);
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
