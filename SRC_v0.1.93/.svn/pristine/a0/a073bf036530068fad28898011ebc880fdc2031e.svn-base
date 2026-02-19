using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Media;
using ForeSite.CMF.Entities.Inventory.Attributes;
using ForeSite.CMF.Entities.Inventory.Parts.LinearMetal;
using ForeSite.Designer.BuildingModel.CMFSchema;
using ForeSite.Designer.BuildingValidation;
using ForeSite.Designer.Drawing;
using ForeSite.Designer.ViewModel;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Storage;

namespace ForeSite.Designer.BuildingModel
{
    /// <summary>
    /// Represents a RAD/ClearOpening "Jamb" - actually regarded as a 
    /// type of mullion as it adds stiffness to walls. These mullions 
    /// are made from Z-section steel
    /// </summary>
    public sealed class OpeningMullion : Component, IWallSupport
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
        public OpeningMullion(CMFEnvironment environment, EntityInitArgs args = null) 
            : base(environment, environment.Root.Id, EntityType.CMF_CLASSNAME, args)
        {
        }

        #endregion // Constructors




        private IWallParentStructure _parentStructure;
        private void EnsureParentStructure(bool forceRefresh = false)
        {
            if (!forceRefresh && _parentStructure != null)
                return;

            if (!this.IsRenderable || this.IsDeleted)
                return;

            this._parentStructure = this.Building.GetParentStructure(this.SupportOriginXGridline, null, this.SupportOriginXCoordinate, this.SupportOriginZCoordinate);
        }
        public IWallParentStructure ParentStructure 
        {
            get
            {
                this.EnsureParentStructure(forceRefresh:false);
                return this._parentStructure;
            }
        }



        public void InvalidatePosition()
        {
            this._parentStructure = null;
        }




        #region CMF Properties

        public WallEnd OpeningEnd { get; set; }

        public ZSectionSteel Profile { get; set; }


        #region WallSupport Schema

        public bool IntersectingFloorSectionsNeedsRefresh
        {
            get;
            set;
        }

        public Dictionary<Guid, FloorSection> IntersectingFloorSections
        {
            get { return WallSupportSchema.GetIntersectingFloorSections(this, ref _intersectingFloorSections); }
            set { WallSupportSchema.SetIntersectingFloorSections(this, ref _intersectingFloorSections, value); }
        }
        private Dictionary<Guid, FloorSection> _intersectingFloorSections;


        public bool BottomFloorSectionNeedsRefresh
        {
            get;
            set;
        }

        public FloorSection BottomFloorSection
        {
            get { return WallSupportSchema.GetBottomFloorSection(this); }
            set { WallSupportSchema.SetBottomFloorSection(this, value); }
        }


        public double? BottomHeight
        {
            get { return this.GetSimplePropertyValue(WallSupportSchema.PROPNAME_BottomHeight, (double?)null); }
            set { this.SetSimplePropertyValue(WallSupportSchema.PROPNAME_BottomHeight, value); }
        }

        #endregion // WallSupport Schema


        #endregion // CMF Properties



        public Opening ParentOpening
        {
            get
            {
                var result = this.Parent as Opening;
                if (result != null)
                    return result;

                if (this.Parent == null) 
                    return null;

                throw new Exception("OpeningMullion is mis-configured with a parent that is not an opening!");
            }
        }


        protected override void OnParentAssigned(Component oldValue, Component parent)
        {
            // STEP 1: Delegate to base functionality
                base.OnParentAssigned(oldValue, parent);

            // STEP 2: Ensure parent BoundsChanged events are received
                Component.AttachBoundsChangedEventHandler(parent, oldValue,OnParentBoundsChanged);
        }

        private void OnParentBoundsChanged(Component sender, ComponentBoundsChangedArgs componentBoundsChangedArgs)
        {
            this.InvalidatePosition();
        }



        #region Building Validation

        public override void Validate(Validator validator, ValidationMessageCollection messages)
        {
            // Do nothing
        }

        #endregion // Building Validation


        #region Bounding Coordinate Implementation

        protected override double DoGetBoundingCoordinate(ModelAxisDirection direction, ComponentBoundsType boundsType)
        {
            switch (direction)
            {
                case ModelAxisDirection.Front:
                    return this.SupportFrontZCoordinate;

                case ModelAxisDirection.Rear:
                    return this.SupportRearZCoordinate;

                case ModelAxisDirection.Left:
                    return this.SupportLeftXCoordinate;

                case ModelAxisDirection.Right:
                    return this.SupportRightXCoordinate;

                case ModelAxisDirection.Bottom:
                    return this.SupportBottomYCoordinate;

                case ModelAxisDirection.Top:
                    return this.SupportTopYCoordinate;

                default:
                    throw new ArgumentOutOfRangeException("direction");
            }
        }

        #endregion // Bounding Coordinate Implementation


        #region Bounding Gridline Properties

        public override bool DoGetHasBoundingXGridlines(ComponentBoundsType boundsType)
        {
            return false;
        }

        public override bool DoGetHasBoundingZGridlines(ComponentBoundsType boundsType)
        {
            return false;
        }

        public override bool DoGetHasBoundingYGridlines(ComponentBoundsType boundsType)
        {
            return false;
        }

        #endregion



        #region ViewModel Generation

        public bool AppendModelPlanesForOrtho(ModelPlaneCollection planes, DrawingController drawingController, DrawingLayer layer, Component planesComponent = null)
        {
            // STEP 1: Initialise variables
                if (planesComponent == null)
                    planesComponent = this.Parent;

                if (planes == null)
                    return false;

                // Origin Point
                ModelPoint origin = new ModelPoint(this.SupportOriginXCoordinate, this.SupportBottomYCoordinate, this.SupportOriginZCoordinate);

                // Framing Steel Properties
                double profileDepth = this.ProfileZedDepth;
                double profileE = this.ProfileZedE;

                // Little cheat to stop the edge of the Z section peeking through the wall sheeting 
                // (reduce the size of the "F" arm of the Z slightly, while keeping the origin 
                // calculated for a wider Z section).
                double profileF = Math.Min(
                    Math.Abs(this.ParentWall.InnerCoordinate - this.ParentWall.OuterCoordinate) - 5.0, 
                    this.ProfileZedF
                );
                double profileLip = this.ProfileZedLip;


            // STEP 2: Build Shape (Planes)
                ModelPlane[] mullionPlanes = ModelShapes.BuildZSection(planesComponent, layer, origin, this.SupportTopYCoordinate - this.SupportBottomYCoordinate, profileDepth, profileE, profileF, profileLip, Colors.LightGray);

                ModelPlane.RotateOnAxis(
                    mullionPlanes,
                    origin,
                    ModelAxis.X,
                    90);

            // STEP 5: Flip Z section (spin it around X axis onto its "back") for End1
                if (this.OpeningEnd == OpeningSide.Left.GetOpeningEnd(this.OpenFaceDirection))
                {
                    ModelPlane.RotateOnAxis(
                        mullionPlanes,
                        new ModelPoint(origin.X, (this.SupportBottomYCoordinate + this.SupportTopYCoordinate) / 2.0, origin.Z),
                        ModelAxis.X,
                        180
                    );
                }

            // STEP 4: Rotate Z section around Y axis according to orientation of wall.
                ModelPlane.RotateOnAxis(
                    mullionPlanes, 
                    origin, 
                    ModelAxis.Y, 
                    ModelAxisDirection.Right.GetHorizontalClockwiseAngleTo(this.OpenFaceDirection)
                );

            // STEP 5: Append Model Planes
                planes.Add(mullionPlanes);

            // RETURN: Success
            return true;
        }

        public override void AppendModelPlanesForOrtho(ModelPlaneCollection planes, DrawingController drawingController)
        {
            // Do Nothing
            this.AppendModelPlanesForOrtho(planes, drawingController, drawingController.DrawingLayers[DrawingLayer.OpeningsLayerName], this.Parent);
        }

        public override void AppendModelPlanesForPlan(ModelPlaneCollection planes, DrawingController drawingController)
        {
            // STEP 1: Attempt to get reference 
                // Drawing Layer
                DrawingLayer layer = drawingController.DrawingLayers[DrawingLayer.OpeningsLayerName];

                // Framing Steel Properties
                double profileDepth = this.ProfileZedDepth;
                double profileE = this.ProfileZedE;
                double profileF = this.ProfileZedF - 1.0;
                double profileLip = this.ProfileZedLip;

            // STEP 2: Initialise Variables
                // Origin Point
                ModelPoint origin = new ModelPoint(this.SupportOriginXCoordinate, 10.0, this.SupportOriginZCoordinate);

            // STEP 3: Build Z section Plan
                ModelPlane[] mullionPlanes = ModelShapes.BuildZSectionPlan(this.Parent, layer, origin, SupportTopYCoordinate, profileDepth, profileE, profileF, profileLip);

            // STEP 4: Flip Z section (spin it around Z axis onto its "back") for End1
                if (this.OpeningEnd == OpeningSide.Left.GetOpeningEnd(this.OpenFaceDirection))
                {
                    ModelPlane.RotateOnAxis(mullionPlanes, origin, ModelAxis.X, 180);
                }

            // STEP 5: Rotate Z section around Y axis according to orientation of wall.
                ModelPlane.RotateOnAxis(
                    mullionPlanes, 
                    origin, 
                    ModelAxis.Y, 
                    ModelAxisDirection.Right.GetHorizontalClockwiseAngleTo(this.OpenFaceDirection)
                );

            // APPEND Result
                planes.Add(mullionPlanes);
        }

        #endregion





        #region IAnchor Interface

        public double GetAnchorCoordinate(ModelAxisDirection edge)
        {
            switch (edge)
            {
                case ModelAxisDirection.Front:
                    return this.SupportFrontZCoordinate;

                case ModelAxisDirection.Rear:
                    return this.SupportRearZCoordinate;

                case ModelAxisDirection.Left:
                    return this.SupportLeftXCoordinate;

                case ModelAxisDirection.Right:
                    return this.SupportRightXCoordinate;

                case ModelAxisDirection.Top:
                    return this.SupportTopYCoordinate;

                case ModelAxisDirection.Bottom:
                    return this.SupportBottomYCoordinate;

                default:
                    throw new ArgumentNullException("Invalid edge, edge must be Front, Rear, Left, Right, Top or Bottom", "edge");
            }
        }

        public Gridline GetAnchorGridline(ModelAxisDirection edge)
        {
            switch (edge.GetAxis())
            {
                case ModelAxis.X:
                    return this.SupportOriginXGridline;
                case ModelAxis.Z:
                    return this.SupportOriginZGridline;
                case ModelAxis.Y:
                    switch (edge)
                    {
                        case ModelAxisDirection.Top:
                            return this.Building.GridlineApex;
                        case ModelAxisDirection.Bottom:
                            return this.Building.GridlineBottom;
                    }
                    break;
            }

            throw new ArgumentOutOfRangeException("edge");
        }

        public event AnchorPositionChangedEventHandler AnchorPositionChanged;

        #endregion // IAnchor Interface


        #region Implementation of ISupport

        public bool SupportIsSpan
        {
            get { return false; }
        }

        public bool SupportRequiresFooting
        {
            get { return false; }
        }

        public bool SupportRequiresPad
        {
            get { return true; }
        }

        public bool SupportPositionCanBeSpanned
        {
            get { return false; }
        }

        public ModelAxisDirection SupportPosition
        {
            get { return ModelAxisDirection.NONE; }
        }

        public ISupportedFrame SupportFrame
        {
            get
            {
                var portalFrame = this.SupportPortalFrame;
                if (portalFrame == null) return null;

                return Mullion.FindMullionParent(portalFrame, this.SupportOriginZGridline, false) as ISupportedFrame;
            }
        }

        public PortalFrame SupportPortalFrame
        {
            get
            {
                var opening = this.ParentOpening;
                if (opening == null) return null;

                if (opening.Axis != ModelAxis.Z) 
                    return null;

                return PortalFrame.FindPortalFrameUsingGridlineX(opening.ParentWall.AxisGridline);
            }
        }

        public double SupportRearZCoordinate
        {
            get { return this.SupportOriginZCoordinate - (this.SupportZSize / 2.0); }
        }

        public double SupportFrontZCoordinate
        {
            get { return this.SupportOriginZCoordinate + (this.SupportZSize / 2.0); }
        }

        public double SupportLeftXCoordinate
        {
            get { return this.SupportOriginXCoordinate - (this.SupportXSize / 2.0); }
        }

        public double SupportRightXCoordinate
        {
            get { return this.SupportOriginXCoordinate + (this.SupportXSize / 2.0); }
        }

        public double SupportBottomYCoordinate
        {
            get { return WallSupportSchema.GetBottomHeightEffective(this); }
        }

        public double SupportTopYCoordinate
        {
            get
            {
                var parentStructure = this.ParentStructure;
                    
                var awning = parentStructure as Awning;
                if (awning != null)
                {
                    return awning.GetHeightAtRafterBottom(this.SupportOriginZCoordinate) + awning.RafterCrossSectionHeight;
                }

                var building = parentStructure as Building;
                if (building != null)
                {
                    return building.GetHeightAtRafterBottom(this.SupportOriginZCoordinate) + building.RafterCrossSectionHeight;
                }


                // RETURN: Something!
                // this.Building.GetHeightAtRafterBottom(this.SupportOriginZCoordinate);
                return this.SupportBottomYCoordinate;
            }
        }

        public double SupportZSize
        {
            get 
            {
                switch (this.ParentOpening.ParentWall.Axis)
                {
                    case ModelAxis.X:
                        // Side wall: short side of Zed parallel to axis
                        return this.ProfileZedBreadth;

                    case ModelAxis.Z:
                        // End wall: long side of Zed (and wall) parallel to axis
                        return this.ProfileZedDepth;
                }
                throw new Exception("Unexpected Parent Opening Axis in OpeningMullion");
            }
        }

        public double SupportXSize
        {
            get
            {
                switch (this.ParentOpening.ParentWall.Axis)
                {
                    case ModelAxis.X:
                        // Side wall: long side of Zed (and wall) parallel to axis
                        return this.ProfileZedDepth;

                    case ModelAxis.Z:
                        // End wall: short side of Zed parallel to axis
                        return this.ProfileZedBreadth;
                }
                throw new Exception("Unexpected Parent Opening Axis in OpeningMullion");
            }
        }

        public double SupportOriginZCoordinate
        {
            get { return GetOriginCoordinate(ModelAxis.Z); }
        }


        public double SupportOriginXCoordinate
        {
            get { return GetOriginCoordinate(ModelAxis.X); }
        }

        public double GetOriginCoordinate(ModelAxis axis)
        {
            if (axis != ModelAxis.X && axis != ModelAxis.Z)
                throw new ArgumentOutOfRangeException("axis");


            var parentOpening = this.ParentOpening;
            if (parentOpening == null) return double.NaN;

            var parentWall = this.ParentWall;
            if (parentWall == null) return double.NaN;


            if (axis == parentWall.Axis)
            {
                // Coordinate along wall axis
                var openingEdgeDirection = parentOpening.GetOpeningEndDirection(this.OpeningEnd);
                
                // Get coordinate of opening edge at the same end as this OpeningMullion
                var openingEdgeCoordinate = parentOpening.GetAnchorCoordinate(openingEdgeDirection);

                // Move outward from opening edge coordinate by half the profile "depth"
                return openingEdgeCoordinate + ((double)openingEdgeDirection.GetAxisIncrement() * (this.ProfileZedDepth / 2.0));    
            }

            // Coordinate perpendicular to wall axis
            // return parentWall.OuterCoordinate - (this.ProfileZedF * (double)parentWall.WallFaceDirection.GetAxisIncrement());      // Origin is at back of girt
            return parentWall.InnerCoordinate - (double)parentWall.WallFaceDirection.GetAxisIncrement();
        }

        public Gridline SupportOriginXGridline
        {
            get
            {
                if (this.ParentOpening == null) return null;
                if (this.ParentOpening.ParentWall == null) return null;

                return (this.ParentOpening.ParentWall.Axis == ModelAxis.Z)    // End Wall
                           ? this.ParentOpening.ParentWall.AxisGridline       
                           : null;
            }
        }

        public Gridline SupportOriginZGridline
        {
            get
            {
                if (this.ParentOpening == null) return null;
                if (this.ParentOpening.ParentWall == null) return null;

                if (this.ParentOpening.ParentWall.Axis == ModelAxis.X)    // Side Wall
                    return this.ParentOpening.ParentWall.AxisGridline;

                var parentFrame = this.SupportPortalFrame;
                Gridline result;
                Mullion.FindMullionParent(parentFrame, this.SupportOriginZCoordinate, out result, false);

                //this.InvalidatePosition();

                return result;
            }
        }

        #endregion



        public Wall ParentWall
        {
            get
            {
                var parentOpening = this.ParentOpening;
                if (parentOpening == null) return null;

                return parentOpening.ParentWall;
            }
        }


        public ModelAxis ParentOpeningAxis
        {
            get
            {
                if (this.ParentOpening == null) return ModelAxis.NONE;
                if (this.ParentOpening.ParentWall == null) return ModelAxis.NONE;

                return this.ParentOpening.ParentWall.Axis;
            }
        }



        public double ProfileZedBreadth
        {
            get
            {
                return (this.Profile != null) ? this.Profile.ProfileBreadth : 0.0;
            }
        }

        public double ProfileZedDepth
        {
            get
            {
                return (this.Profile != null) ? this.Profile.ProfileDepth : 0.0;
            }
        }
        public double ProfileZedE
        {
            get
            {
                return (this.Profile != null) ? this.Profile.ProfileBreadthE : 0.0;
            }
        }
        public double ProfileZedF
        {
            get
            {
                return (this.Profile != null) ? this.Profile.ProfileBreadthF : 0.0;
            }
        }
        public double ProfileZedLip
        {
            get
            {
                return (this.Profile != null) ? this.Profile.ProfileLip : 0.0;
            }
        }




        #region Implementation of IWallSupport

        public LinearMetal WallSupportProfile
        {
            get
            {
                return this.Profile;
            }
        }


        public WallSpan ParentWallSpan
        {
            get { 
                Wall wall = this.ParentWall;
                if (wall == null)
                    return null;

                return wall.WallSpan;
            }
        }

        /// <summary>
        /// Returns a section through the support that will form a gap in any girts 
        /// passing through the support. Returns an EMPTY rect if the support does not cause 
        /// a break in girts passing it (e.g. in an outside aligned wall, or a 
        /// mullion that is aligned to the back of wall girts)
        /// </summary>
        /// <param name="wallSpan"></param>
        /// <param name="boundsType"></param>
        /// <param name="geometryType"></param>
        /// <returns></returns>
        public ModelVerticalRect GetWallSupportGirtBreak(WallSpan wallSpan, WallBoundsType boundsType, GeometryType geometryType)
        {
            // RETURN: "No girt break" if the specified wall span is not our parent
                if (wallSpan == null || this.ParentWallSpan != wallSpan)
                    return new ModelVerticalRect();

            // STEP 1: Determine alignment of Z-Section
                double flangeCoord;
                switch (this.ParentOpeningAxis)
                {
                    case ModelAxis.X:
                        flangeCoord = (this.OpeningEnd == WallEnd.End2)
                                          ? this.SupportLeftXCoordinate
                                          : this.SupportRightXCoordinate;
                        break;

                    case ModelAxis.Z:
                        flangeCoord = (this.OpeningEnd == WallEnd.End2)
                                          ? this.SupportRearZCoordinate
                                          : this.SupportFrontZCoordinate;
                        break;

                    default:
                        return new ModelVerticalRect();
                }


                const double C_ALLOWANCE_INNER = 5.0;
                const double C_ALLOWANCE_OUTER = 20.0;

                double upperAllowance;
                double lowerAllowance;
            
                if (this.OpeningEnd == WallEnd.End2)
                {
                    upperAllowance = C_ALLOWANCE_OUTER;
                    lowerAllowance = C_ALLOWANCE_INNER;
                } 
                else
                {
                    upperAllowance = C_ALLOWANCE_INNER;
                    lowerAllowance = C_ALLOWANCE_OUTER;                    
                }

            // RETURN: Slice at Z section flange
                return new ModelVerticalRect(flangeCoord - lowerAllowance, flangeCoord + upperAllowance, this.SupportBottomYCoordinate, this.SupportTopYCoordinate, this.ParentOpeningAxis);
        }

        public bool IsCapped
        {
            get { return false; }
            set { throw new NotSupportedException(); }
        }

        public bool IsEncased
        {
            get { return false; }
            set { throw new NotSupportedException(); }
        }

        public MetalFinish CapFinish
        {
            get { return null; }
            set { throw new NotSupportedException(); }
        }

        public ModelAxisDirection OpenFaceDirection
        {
            get { return this.ParentOpening.ParentWall.WallFaceDirection.ToInverse(); }
        }

        public double ZOffset
        {
            get; set;
        }

        public bool ZOffsetIsLocked
        {
            get { return false; }
        }

        public double XOffset
        {
            get; set; 
        }

        public bool XOffsetIsLocked
        {
            get { return false; }
        }

        public Component OwnerComponent
        {
            get { return this.ParentOpening; }
            set 
            { 
                throw new ReadOnlyException();
            }
        }

        public double GetAxisCoordinate(ModelAxis axis)
        {
            switch (axis)
            {
                case ModelAxis.X:
                    return SupportOriginXCoordinate;

                case ModelAxis.Z:
                    return SupportOriginZCoordinate;

                default:
                    throw new ArgumentOutOfRangeException("axis");
            }
        }



        #region CMFType Implementation

        public new class EntityType : EntityTypeBase
        {
            #region Property Name Constants

            public static readonly Guid CMF_CLASSID = new Guid("A2A9467A-C35E-439C-ABE8-98C792058A83");
            public static readonly Guid CMF_SCHEMAID = new Guid("09B7189D-30F2-4D46-96A1-8E34C7A29AFA");

            public const string CMF_CLASSNAME = "OpeningMullion";


            public static readonly Guid PROPID_OpeningEnd = new Guid("4ED5AB20-38D4-432B-B2B2-193A670F8556");
            public static readonly string PROPNAME_OpeningEnd = "OpeningMullion.OpeningEnd";

            public static readonly Guid PROPID_Profile = new Guid("ADFDA75D-624C-456D-8A64-822BF33244E6");
            public static readonly string PROPNAME_Profile = "OpeningMullion.Profile";

            #endregion


            public EntityType(CMFSystem system)
                : base(system)
            {
            }


			protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
			{
                return new OpeningMullion(environment, args);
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

        #endregion
    }
}
