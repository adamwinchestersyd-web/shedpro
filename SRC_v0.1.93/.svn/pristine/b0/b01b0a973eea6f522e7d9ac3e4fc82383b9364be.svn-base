using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

using System.Windows.Media;
using ForeSite.CMF.Entities.Inventory.Attributes;
using ForeSite.CMF.Entities.Inventory.Parts.LinearMetal;
using ForeSite.Designer.BuildingModel.CMFSchema;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;

using ForeSite.Designer.BuildingValidation;
using ForeSite.Designer.ViewModel;
using ForeSite.Designer.Drawing;
using ForeSite.Designer.Dimensioning;
using Resolv.CMF.Schema.RSCMFV1;
using Resolv.CMF.Storage;


namespace ForeSite.Designer.BuildingModel
{
    #region Supporting Types

    public struct KneeBraceGeometry
    {
        public KneeBraceGeometry(ZSectionSteel profile, ModelPoint topPointAtRafter, ModelPoint topPointAtColumn, ModelAxisDirection rafterClosedFaceDirection)
            : this()
        {
            double direction = (topPointAtColumn.Z > topPointAtRafter.Z) ? 1.0 : -1.0;


            this.RafterClosedFaceDirection = rafterClosedFaceDirection;
            this.TopPointAtRafter = topPointAtRafter;
            this.TopPointAtColumn = topPointAtColumn;

            this.Profile = profile;

            this.AngleRadians = (direction > 0)
                ? Math.Atan2(topPointAtRafter.Y - topPointAtColumn.Y, topPointAtRafter.Z - topPointAtColumn.Z) - Math.PI
                : Math.Atan2(topPointAtRafter.Y - topPointAtColumn.Y, topPointAtRafter.Z - topPointAtColumn.Z);
             

            this.Length = Math.Sqrt(
                Math.Pow(Math.Abs(topPointAtRafter.Y - topPointAtColumn.Y), 2) 
                + Math.Pow(Math.Abs(topPointAtRafter.Z - topPointAtColumn.Z), 2)
            );


            if (profile != null)
            {
                double profileHalfDepth = profile.ProfileDepth / 2.0;

                // Angle between vertical and end of knee brace is the same as angle between length of knee brace and horizontal.

                // Calculate Y and Z offsets
                double xOffset = 2.0 * ((double)this.RafterClosedFaceDirection.GetAxisIncrement());
                double zOffset = Math.Sin(this.AngleRadians) * profileHalfDepth;
                double yOffset = Math.Cos(this.AngleRadians) * profileHalfDepth * -1.0;

                // Calculate mid points
                this.MidPointAtRafter = new ModelPoint(this.TopPointAtRafter.X + xOffset, this.TopPointAtRafter.Y + yOffset, this.TopPointAtRafter.Z + zOffset);
                this.MidPointAtColumn = new ModelPoint(this.TopPointAtColumn.X + xOffset, this.TopPointAtColumn.Y + yOffset, this.TopPointAtColumn.Z + zOffset);
            }
        }

        public ModelAxisDirection RafterClosedFaceDirection { get; private set; }

        public ZSectionSteel Profile { get; private set; }

        public double Length { get; private set; }

        public double AngleRadians { get; private set; }

        public double AngleDegrees { 
            get { return this.AngleRadians*(180.0/Math.PI); }
        }

        public ModelPoint TopPointAtRafter { get; private set; }

        public ModelPoint TopPointAtColumn { get; private set; }

        public ModelPoint MidPointAtRafter { get; private set; }

        public ModelPoint MidPointAtColumn { get; private set; }


    }

    #endregion // Supporting Types


    public sealed class Column : PortalFrameSupport, IEnclosableWallSupport
    {
        #region Field Declarations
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
        public Column(CMFEnvironment environment, EntityInitArgs args = null) 
            : base(environment, environment.Root.Id, EntityType.CMF_CLASSNAME, args)
        {
        }

        #endregion // Constructors



        #region CMF Properties

        public bool IsKneeBraceFitted
        {
            get; 
            set;
        }

        public bool HasFlashing
        {
            get;
            set;
        }

        public Entity FlashingMaterial
        {
            get;
            set;
        }

        /// <summary>
        /// Reference to C-Section steel part. Set and updated by Validator
        /// </summary>
        public Entity ColumnMaterial
        {
            get;
            set;
        }


        #region WallSupport Schema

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
            // RETURN: "No girt break" if the specified wall span is invalid
            if (wallSpan == null)
                return new ModelVerticalRect();

            // RETURN: Interference test performed by wall span
            return (wallSpan.GetWallSupportGirtBreak(this));
        }

        public LinearMetal WallSupportProfile
        {
            get
            {
                return this.Building.ColumnMaterial;
            }
        }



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

        #endregion



        #region Public Properties (Non CMF)

        private const double C_KNEE_BRACE_RAFTER_OFFSET = 1000.0;
        private const double C_KNEE_BRACE_COLUMN_OFFSET = 1000.0;

        public KneeBraceGeometry KneeBraceGeometry
        {
            get
            {
                const double C_OFFSET = 10.0;
                var frameClosedFaceDirection = this.SupportPortalFrame.OpenFaceDirection.ToInverse();
                var frameClosedFaceX = this.SupportPortalFrame.GetBoundingCoordinate(frameClosedFaceDirection, ComponentBoundsType.OverallBounds);
                double direction = (double)this.SupportPosition.GetAxisIncrement();

                var ptRafterTopAtColumn = new ModelPoint(
                    frameClosedFaceX,
                    this.Building.RafterTopYAtColumn,
                    this.Building.RafterZOffset * direction
                );

                double roofPitch = this.Building.RoofPitchRadians;
                var topPointAtRafter = new ModelPoint(
                    frameClosedFaceX,
                    ptRafterTopAtColumn.Y + (Math.Sin(roofPitch) * C_KNEE_BRACE_RAFTER_OFFSET),             // Point 1000 along rafter top at top of rafter
                    ptRafterTopAtColumn.Z + ((C_OFFSET + (Math.Cos(roofPitch) * C_KNEE_BRACE_RAFTER_OFFSET)) * -direction)
                );


                var topPointAtColumn = new ModelPoint(
                    frameClosedFaceX,
                    this.SupportTopYCoordinate - C_KNEE_BRACE_COLUMN_OFFSET,
                    (this.Building.RafterZOffset + this.Building.FramingProfileDepth - C_OFFSET) * direction       // Point 1000 down from top of column at outside
                );

                return new KneeBraceGeometry(this.Building.KneeBraceMaterial, topPointAtRafter, topPointAtColumn, frameClosedFaceDirection);
            }
        }




        #endregion


        #region ISupport Interface

        public override bool SupportIsSpan 
        {
            get { return false; }
        }

        public override bool SupportRequiresFooting
        {
            get { return true; }
        }

        public override bool SupportRequiresPad
        {
            get { return true; }
        }


        public override double SupportOriginZCoordinate
        {
            get
            {
                switch (this.SupportPosition)
                {
                    case ModelAxisDirection.Front:
                        return Building.FrontZCoordinate - Building.GirtDepth - (this.SupportZSize / 2.0);

                    case ModelAxisDirection.Rear:
                        return Building.RearZCoordinate + Building.GirtDepth + (this.SupportZSize / 2.0);

                    default:
                        throw new Exception("Invalid SupportPosition property");
                }
            }
        }



        #endregion // ISupport Interface



        protected override void OnDeleted(EventArgs e)
        {
            // STEP 1: Unlink support bottom floor and intersecting floor sections
                WallSupportSchema.InvalidateIntersectingFloorSections(this);

            // STEP 2: Delegate to base functionality
                base.OnDeleted(e);
        }


        #region IWallSupport Interface

        
        public WallSupportCapType CapType
        {
            get { return _capType; }
            set { SetSimplePropertyValue(EnclosableWallSupportSchema.PROPNAME_CapType, value, PropertySetArgs.SystemSpecifiedValue); }
        }
        private WallSupportCapType _capType;


        public MetalFinish CapFinish
        {
            get
            {
                // TODO: Implement this as an override
                if (this.Building != null)
                    return this.Building.ColumnCapFinishEffective;

                if (this.Environment != null)
                    return this.Environment.GetEntityAs<MetalFinish>(MetalFinishIds.Zincalume);

                return null;
            }
            set
            {
                // Swallow attempts to set for now 
            }
        }
        private MetalFinish _capFinish;


        public ModelAxisDirection OpenFaceDirection
        {
            get 
            { 
                return (this.SupportPortalFrame != null) 
                    ? SupportPortalFrame.OpenFaceDirection 
                    : ModelAxisDirection.NONE; 
            }
        }


        public double ZOffset
        {
            get { return 0.0; }
            set { throw new ReadOnlyException("Cannot change Z offset for column"); }
        }

        public bool ZOffsetIsLocked
        {
            get { return true; }
        }

        public double XOffset
        {
            get { return 0.0; }
            set { throw new ReadOnlyException("Cannot change X offset for column"); }
        }

        public bool XOffsetIsLocked
        {
            get { return true; }
        }

        public Component OwnerComponent
        {
            get { return this.SupportPortalFrame; }
            set { throw new ReadOnlyException("Cannot set Awning Column OwnerComponent"); }
        }


        public override double SupportRearZCoordinate
        {
            get
            {
                switch (SupportPosition)
                {
                    case ModelAxisDirection.Front:
                        return Building.FrontZCoordinate - Building.GirtDepth - this.SupportZSize;

                    case ModelAxisDirection.Rear:
                        return Building.RearZCoordinate + Building.GirtDepth;

                    default:
                        throw new Exception("Invalid SupportPosition property");
                }
            }
        }

        public override double SupportFrontZCoordinate
        {
            get { return this.SupportRearZCoordinate + this.SupportZSize; }
        }

        public override double SupportLeftXCoordinate
        {
            get 
            { 
                return (this.SupportPortalFrame != null) 
                    ? this.SupportPortalFrame.LeftXCoordinate
                    : 0.0; 
            }
        }

        public override double SupportRightXCoordinate
        {
            get { return this.SupportLeftXCoordinate + this.SupportXSize; }
        }


        public override double SupportTopYCoordinate
        {
            get { return (this.Building != null) ? this.Building.Height : 0.0; }
        }

        public override double SupportBottomYCoordinate
        {
            get { return WallSupportSchema.GetBottomHeightEffective(this); }
        }



        public override double SupportXSize
        {
            get { return Building.FramingProfileBreadth; }
        }

        public override double SupportZSize
        {
            get { return Building.FramingProfileDepth; }
        }



        public double GetAxisCoordinate(ModelAxis axis)
        {
            switch (axis)
            {
                case ModelAxis.X:
                    return SupportOriginXGridline.Coordinate + XOffset;

                case ModelAxis.Z:
                    return SupportOriginZGridline.Coordinate + ZOffset;

                default:
                    throw new ArgumentOutOfRangeException("axis");
            }
        }

        #region IAnchor interface

        // TODO: Raise AnchorPositionChanged event when necessary

        public override double GetAnchorCoordinate(ModelAxisDirection edge)
        {
            switch (edge)
            {
                case ModelAxisDirection.Front:
                    return SupportFrontZCoordinate;

                case ModelAxisDirection.Rear:
                    return SupportRearZCoordinate;

                case ModelAxisDirection.Left:
                    return SupportLeftXCoordinate;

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
                    return SupportOriginZGridline;

                case ModelAxisDirection.Left:
                case ModelAxisDirection.Right:
                    return SupportOriginXGridline;

                case ModelAxisDirection.Top:
                    return (this.Building != null) ? this.Building.GridlineEave : null;

                case ModelAxisDirection.Bottom:
                    return (this.Building != null) ? this.Building.GridlineBottom : null;

                default:
                    throw new ArgumentNullException("Invalid edge, edge must be Front, Rear, Left, Right, Top or Bottom", "edge");
            }
        }

        #endregion
        #endregion



        #region ViewModel Generation

        public ModelPlane[] GetKneeBraceModelPlanes(Component component, DrawingLayer layer)
        {
            // STEP 1: Get Geometry
                var geometry = this.KneeBraceGeometry;

            // STEP 2: Build Model planes
                // Origin is at front and centre of Z section drawn along Z axis
                var originPoint = (this.SupportPosition == ModelAxisDirection.Rear)
                                      ? new ModelPoint(
                                          geometry.MidPointAtRafter.X,
                                          geometry.MidPointAtRafter.Y,
                                          geometry.MidPointAtRafter.Z - geometry.Length
                                       )
                                      : geometry.MidPointAtRafter;

                var kneeBracePlanes = ModelShapes.BuildZSection(component, layer, originPoint, geometry.Length, geometry.Profile.ProfileDepth, geometry.Profile.ProfileBreadthE, geometry.Profile.ProfileBreadthF, geometry.Profile.ProfileLip, Colors.LightGray);

                // Ensure that lower flange is rotated to be located underneath rafter
                if (geometry.RafterClosedFaceDirection == ModelAxisDirection.Right)
                {
                    ModelPlane.RotateOnAxis(
                        kneeBracePlanes,
                        new ModelPoint(originPoint.X, originPoint.Y, originPoint.Z + (geometry.Length / 2.0)),
                        ModelAxis.Y,
                        180
                    );
                }

            // STEP 3: Rotate Knee Brace on Z-Plane (around X-Axis)
                ModelPlane.RotateOnAxis(kneeBracePlanes, geometry.MidPointAtRafter, ModelAxis.X, geometry.AngleDegrees);

            // RETURN: Knee Brace Planes
            return kneeBracePlanes;
        }

        public override void AppendModelPlanesForOrtho(ModelPlaneCollection planes, DrawingController drawingController)
        {
            if (!this.IsRenderable)
                return;

            //Debug
            //return;

            // STEP 1: Attempt to get a reference to parent portal frame
                PortalFrame frame = this.Parent as PortalFrame;
                if (frame == null)
                    throw new Exception("Error while generating view model. Could not get parent PortalFrame of Column");

            // STEP 2: Initialise variables
                // Drawing Layer
                DrawingLayer layer = drawingController.DrawingLayers["building"];
                
                // Framing Steel Properties
                double profileDepth = Building.FramingProfileDepth;
                double profileBreadth = Building.FramingProfileBreadth;
                double profileLip = Building.FramingProfileLip;
                double girtHeight = Building.GirtDepth;
                double rotationZ = 0;

                // Origin Point
                ModelPoint origin = new ModelPoint();
                origin.X = frame.Offset + (profileBreadth / 2);
                origin.Y = this.SupportBottomYCoordinate;
                origin.Z = (int)((Building.Width / 2) - girtHeight - (profileDepth / 2)); //TODO: Check if this is correct??! What is the Girt?

                if (SupportPosition == ModelAxisDirection.Rear)
                    origin.Z = -origin.Z;
                else if (SupportPosition != ModelAxisDirection.Front)
                    throw new Exception("Invalid ColumnPosition property");


                ModelPlane[] columnPlanes = ModelShapes.BuildCSection(frame, layer, origin, Math.Abs(this.SupportTopYCoordinate - origin.Y), profileDepth, profileBreadth, profileLip, Colors.LightGray);

                if (frame.OpenFaceDirection == ModelAxisDirection.Left)    
                    rotationZ = 180;

                ModelPlane.Rotate(columnPlanes, origin, rotationZ, 0, 90);
                
                planes.Add(columnPlanes);

                switch (this.CapType)
                {
                    case WallSupportCapType.Capped:
                        planes.Add(ModelShapes.BuildWallCornerSupportCap(DrawingView.Ortho, frame, layer, this,
                                                                             profileDepth + 1, profileBreadth + 3, //Why is offset of 2 not enough?
                                                                             profileBreadth + 3, Building.Height));
                        break;

                    case WallSupportCapType.Encased:
                        planes.Add(ModelShapes.BuildWallCornerSupportEncasement(DrawingView.Ortho, frame, layer, this,
                                                                                          Building.FramingEncasementDepth,
                                                                                          Building.FramingEncasementBreadthTop,
                                                                                          Building.FramingEncasementBreadthBottom,
                                                                                          Building.FramingEncasementBreadthGap,
                                                                                          Building.Height));
                        break;
                }

            // Knee Brace
            if (this.IsKneeBraceFitted)
            {
                // Append model planes
                planes.Add(this.GetKneeBraceModelPlanes(this.SupportPortalFrame, layer));
            }
        }

        public override void AppendModelPlanesForPlan(ModelPlaneCollection planes, DrawingController drawingController)
        {
            // STEP 1: Attempt to get a reference to parent portal frame
            PortalFrame frame = this.Parent as PortalFrame;
            if (frame == null)
                throw new Exception("Error while generating view model for plan. Could not get parent PortalFrame of Column");

            // STEP 2: Initialise Variables
                // Origin Point
                ModelPoint origin = new ModelPoint();
                origin.X = frame.Offset;
                origin.Y = 0;

                double profileDepth = Building.FramingProfileDepth;
                double profileBreadth = Building.FramingProfileBreadth;
                double profileLip = Building.FramingProfileLip;
                double girtHeight = Building.GirtDepth;

                if (SupportPosition == ModelAxisDirection.Front)
                    origin.Z = (int)((Building.Width / 2) - girtHeight - profileDepth);
                else if (SupportPosition == ModelAxisDirection.Rear)
                    origin.Z = (int)((Building.Width / -2) + girtHeight);
                else
                    throw new Exception("Invalid ColumnPosition property");

                // Open Face Direction
                ModelAxisDirection openDirection = frame.OpenFaceDirection;

                double xTransform;
                if (openDirection == ModelAxisDirection.Left)
                {
                    xTransform = -1;
                    origin.X += (int)profileBreadth;
                }
                else if (openDirection == ModelAxisDirection.Right)
                {
                    xTransform = 1;
                }
                else
                {
                    throw new Exception("Direction not supported. Only Left or Right facing columns may be generated.");
                }

                // Column "length" (i.e. height)
                double length = Building.Height;

                // X Coordinate of Open Face
                double openFaceX = origin.X + (profileBreadth * xTransform);

                // Drawing Layer
                DrawingLayer layer = drawingController.DrawingLayers["building"];

            // STEP 3: Generate Plane for column
                ModelPlane plane = new ModelPlane(
                    new ModelPoint[] {
                            new ModelPoint(origin.X, origin.Y, origin.Z),
                            new ModelPoint(openFaceX, origin.Y, origin.Z),
                            new ModelPoint(openFaceX, origin.Y, origin.Z + profileDepth),
                            new ModelPoint(origin.X, origin.Y, origin.Z + profileDepth)
                        },
                    openDirection | ModelAxisDirection.Top | ModelAxisDirection.Bottom, ModelPlaneVisibility.VisibleAllDirections,
                    frame, layer, true, Colors.Transparent
                    );

                plane.AddLine(
                    new ModelPoint[] {
                        new ModelPoint(openFaceX, origin.Y, origin.Z + profileLip),
                        new ModelPoint(openFaceX, origin.Y, origin.Z),
                        new ModelPoint(origin.X, origin.Y, origin.Z),
                        new ModelPoint(origin.X, origin.Y, origin.Z + profileDepth),
                        new ModelPoint(openFaceX, origin.Y, origin.Z + profileDepth),
                        new ModelPoint(openFaceX, origin.Y, origin.Z + profileDepth - profileLip)
                    }, 
                    DrawingLineStyle.Outline, 
                    false
                );

                planes.Add(plane);

            switch (this.CapType)
            {
                case WallSupportCapType.Capped:
                    planes.Add(ModelShapes.BuildWallCornerSupportCap(DrawingView.Plan, frame, layer, this, profileDepth, profileBreadth, profileBreadth));
                    break;

                case WallSupportCapType.Encased:
                    planes.Add(ModelShapes.BuildWallCornerSupportEncasement(DrawingView.Plan, frame, layer, this,
                                                                                  Building.FramingEncasementDepth,
                                                                                  Building.FramingEncasementBreadthTop,
                                                                                  Building.FramingEncasementBreadthBottom,
                                                                                  Building.FramingEncasementBreadthGap));
                    break;
            }
        }

        #endregion



        #region Dimensioning Methods

        public override void AppendDimensions(Dimensioner dimensioner, DimensionBuildEventArgs e)
        {
            dimensioner.DimensionColumn(this, e);
        }

        #endregion



        #region Validation

        public override void Validate(Validator Validator, ValidationMessageCollection Messages)
        {
            Validator.ValidateColumn(this, Messages);
        }

        #endregion


        #region CMF Methods

        protected override bool DoTryGetClrPropertyValue(string clrPropertyName, out object value)
        {
            switch (clrPropertyName)
            {
                case "CapType":
                    value = this.CapType;
                    return true;

                case "CapFinish":
                    value = this.CapFinish;
                    return true;

                case "IsKneeBraceFitted":
                    value = this.IsKneeBraceFitted;
                    return true;

                default:
                    return base.DoTryGetClrPropertyValue(clrPropertyName, out value);
            }
        }

        protected override bool DoTrySetClrPropertyValue(string clrPropertyName, object value)
        {
            switch (clrPropertyName)
            {
                case "CapType":
                    this._capType = (WallSupportCapType)value;
                    return true;

                case "CapFinish":
                    this._capFinish = (MetalFinish)value;
                    return true;

                case "IsKneeBraceFitted":
                    this.IsKneeBraceFitted = (bool)value;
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

            public static readonly Guid CMF_CLASSID = new Guid("B0476929-40EE-42CF-B5BF-FE8614FFDF1B");
            public static readonly Guid CMF_SCHEMAID = new Guid("9DC101D7-0248-45C1-B59A-356068FCE388");

            public static readonly string CMF_CLASSNAME = "Column"; //"DimensionedComponent.Support.Column"

            public static readonly string PROPNAME_IsKneeBraceFitted = "Column.IsKneeBraceFitted";
            public static readonly Guid PROPID_IsKneeBraceFitted = new Guid("BAEEF12D-8392-41A9-94A3-A504054B9C0F");

            #endregion

            public EntityType(CMFSystem system)
                : base(system)
            {
            }


			protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
			{
                return new Column(environment, args);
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
                        Id = PROPID_IsKneeBraceFitted,
                        Domain = environment.Root,
                        Name = PROPNAME_IsKneeBraceFitted,
                        InitialState = ObjectInitState.New,

                        Type = SimplePropertyType.Instance,
                        ValueType = ValueTypes.Boolean,
                        StorageType = PropertyStorageType.CLRStorage,
                        ClrPropertyName = "IsKneeBraceFitted"
                    }.Save();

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
				return OperationResult.Success | OperationResult.DataChanged;
			}

			protected override OperationResult DoInitializeStorageSchemata(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
			{
				// STEP 1: Create new objects
                new Resolv.CMF.Schema.Schema(environment)
                {
                    Id = CMF_SCHEMAID,
                    Domain = environment.Root,
                    Name = CMF_CLASSNAME,
                    InitialState = ObjectInitState.New,

                    Title = "Column Properties",
                    Description = "Properties specific to main building columns",

                    PropertiesList = new[] 
					{
					    environment.Properties[PROPID_IsKneeBraceFitted],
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

                    BaseId = PortalFrameSupport.EntityType.CMF_CLASSID,

                    Title = "Column",
                    Description = "Main building column used to support one end of a portal frame",
                    EntityTypeClass = typeof(Column.EntityType),

                    SchemataList = new[]
					{
                        environment.Schemata[WallSupportSchema.CMF_SchemaId],
                        environment.Schemata[EnclosableWallSupportSchema.CMF_SchemaId],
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
                    PROPID_IsKneeBraceFitted,
                    new SimplePropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Knee Brace is Fitted",
                        Description = "This property is maintained automatically. It will be set to true when the column is fitted with a knee brace. Knee braces are used where there is no end-wall sheeting on the portal frame to prevent it racking along its length",
                        IsUserVisible = true,
                        IsUserEditable = false,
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
				// STEP 1: Create new objects
                    ValueSettings.SetDefaultValueSettings(
                        PROPID_IsKneeBraceFitted,
                        new BooleanValueSettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            NullValueIsAllowed = false,
                            DefaultValueNative = false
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
