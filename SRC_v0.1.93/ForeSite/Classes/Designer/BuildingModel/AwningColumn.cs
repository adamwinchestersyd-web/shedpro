using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Media;
using ForeSite.CMF.Entities.Inventory.Attributes;
using ForeSite.CMF.Entities.Inventory.Parts.LinearMetal;
using ForeSite.Designer.BuildingModel.CMFSchema;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.RSCMFV1;
using Resolv.CMF.Schema.ValueTypes;

using ForeSite.Designer.BuildingValidation;
using ForeSite.Designer.ViewModel;
using ForeSite.Designer.Drawing;
using ForeSite.Designer.Dimensioning;
using Resolv.CMF.Storage;


namespace ForeSite.Designer.BuildingModel
{
    public sealed class AwningColumn : AwningSupport, IEnclosableWallSupport
    {
        

        #region Field Declarations

        //Artifically offset the position by 1mm so the C section clips properly
        private const int COLUMN_DRAWING_OFFSET = 1;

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
        public AwningColumn(CMFEnvironment environment, EntityInitArgs args = null) 
            : base(environment, environment.Root.Id, EntityType.CMF_CLASSNAME, args)
        {
        }

        #endregion // Constructors



        #region Properties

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
            get
            {
                var result = this.Building.AwningColumnMaterial;
                if (result == null)
                    throw new Exception("AwningColumn not correctly initialised. There is no Awning Column Material defined via a Building reference");

                return result;
            }
        }

        #endregion



        #region Derived properties
        #endregion // Derived properties



        #region ISupport Interface

        public override bool SupportIsSpan { get { return false; } }

        public override bool SupportRequiresFooting
        {
            get { return true; }
        }

        public override bool SupportRequiresPad
        {
            get { return true; }
        }

        public override double SupportRearZCoordinate
        {
            get
            {
                switch (ParentAwningFrame.Orientation)
                {
                    case ModelAxisDirection.Front:
                        return ParentAwning.FrontZCoordinate - ParentAwning.PurlinMaterial.ProfileBreadth - this.SupportZSize;

                    case ModelAxisDirection.Rear:
                        return ParentAwning.RearZCoordinate + ParentAwning.PurlinMaterial.ProfileBreadth;

                    default:
                        throw new Exception("Invalid Orientation in parent awning frame!");
                }
            }
        }

        public override double SupportFrontZCoordinate
        {
            get
            {
                return this.SupportRearZCoordinate + SupportZSize;
            }
        }


        public override double SupportLeftXCoordinate
        {
            get
            {
                switch (ParentAwningFrame.RafterOpenFaceDirection)
                {
                    case ModelAxisDirection.Left:
                        // Rafter faces left, column attached to right
                        return ParentAwningFrame.RafterRightXCoordinate;

                    case ModelAxisDirection.Right:
                        return ParentAwningFrame.RafterLeftXCoordinate - this.SupportXSize;

                    default:
                        // INVALID VALUE:
                        throw new InvalidOperationException("Invalid Rafter Open Face Direction in parent awning frame!");
                }
            }
        }

        public override double SupportRightXCoordinate
        {
            get { return this.SupportLeftXCoordinate + this.SupportXSize; }
        }

        public override double SupportBottomYCoordinate
        {
            get { return WallSupportSchema.GetBottomHeightEffective(this); }
        }

        public override double SupportTopYCoordinate
        {
            get { return this.ParentAwning.RoofBaseHeight; }
        }


        public override double SupportXSize
        {
            get
            {
                switch (this.OpenFaceDirection)
                {
                    case ModelAxisDirection.Left:
                    case ModelAxisDirection.Right:
                        return Building.AwningFramingProfileBreadth;

                    case ModelAxisDirection.Front:
                    case ModelAxisDirection.Rear:
                        return Building.AwningFramingProfileDepth;

                    default:
                        throw new Exception("Invalid OpenfaceDirection");
                }
            }
        }

        public override double SupportZSize
        {
            get
            {
                switch (ParentAwningFrame.ColumnOpenFaceDirection)
                {
                    case ModelAxisDirection.Left:
                    case ModelAxisDirection.Right:
                        return Building.AwningFramingProfileDepth;

                    case ModelAxisDirection.Front:
                    case ModelAxisDirection.Rear:
                        return Building.AwningFramingProfileBreadth;

                    default:
                        throw new Exception("Invalid OpenfaceDirection");
                }
            }
        }


        public override double SupportOriginXCoordinate
        {
            get { return this.SupportLeftXCoordinate + (this.SupportXSize / 2.0); }
        }

        public override double SupportOriginZCoordinate
        {
            get { return this.SupportRearZCoordinate + (this.SupportZSize / 2.0); }
        }


        #endregion



        #region IWallSupport Interface

        protected override void OnDeleted(EventArgs e)
        {
            // STEP 1: Unlink support bottom floor
                WallSupportSchema.SetBottomFloorSection(this, null);
                //this.BottomFloorSection = null;

            // STEP 2: Delegate to base functionality
                base.OnDeleted(e);
        }


        #region WallSupport Schema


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

        public LinearMetal WallSupportProfile { 
            get
            {
                return this.Building.AwningColumnMaterial;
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



        public ModelAxisDirection OpenFaceDirection
        {
            get { return ParentAwningFrame.ColumnOpenFaceDirection; }
        }

        public double ZOffset
        {
            get { return 0.0; }
            set { throw new ReadOnlyException("Cannot change Z offset for awning column"); }
        }

        public bool ZOffsetIsLocked
        {
            get { return true; }
        }

        public double XOffset
        {
            get { return 0.0; }
            set { throw new ReadOnlyException("Cannot change X offset for awning column"); }
        }

        public bool XOffsetIsLocked
        {
            get { return true; }
        }

        public Component OwnerComponent
        {
            get { return this.ParentAwningFrame; }
            set { throw new ReadOnlyException("Cannot set Awning Column OwnerComponent"); }
        }



        public double GetAxisCoordinate(ModelAxis axis)
        {
            switch(axis)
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

        public event AnchorPositionChangedEventHandler AnchorPositionChanged;

        public override double GetAnchorCoordinate(ModelAxisDirection edge)
        {
            switch (edge)
            {
                case ModelAxisDirection.Front:
                    return SupportRearZCoordinate;

                case ModelAxisDirection.Rear:
                    return SupportFrontZCoordinate;

                case ModelAxisDirection.Left:
                    return SupportLeftXCoordinate;

                case ModelAxisDirection.Right:
                    return SupportRightXCoordinate;

                case ModelAxisDirection.Top:
                    throw new NotImplementedException(); //TODO: awning eave height?

                case ModelAxisDirection.Bottom:
                    throw new NotImplementedException(); //TODO: 0.0?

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
                    throw new NotImplementedException(); //TODO: parent awning gridline?

                case ModelAxisDirection.Bottom:
                    throw new NotImplementedException();

                default:
                    throw new ArgumentNullException("Invalid edge, edge must be Front, Rear, Left, Right, Top or Bottom", "edge");
            }
        }

        #endregion

        #endregion



        #region Component Implementation

        public override bool IsRenderable
        {
            get
            {
                if (!base.IsRenderable)
                return false;
                
                var parentAwningFrame = this.Parent as AwningFrame;
                if (parentAwningFrame == null)
                    return false;

                return true;
            }
        }

        #endregion // Component Implementation


        #region CMF Methods

        protected override void OnEntityPropertyAssigned(EntityPropertyChangedArgs e)
        {
            // STEP 1: Handle interesting property assignments
                if (e.Property != null)
                {
                    switch (e.Property.Name)
                    {
                        case Component.EntityType.PROPNAME_Parent:
                        {
                            var eNative = e as SimplePropertyChangedArgs;
                            if (eNative != null)
                            {
                                this.OnParentAwningFrameChanged(
                                    previousAwningFrame: (eNative.PreviousValue != null) ? eNative.PreviousValue.Value as AwningFrame : null,
                                    newAwningFrame: (eNative.NewValue != null) ? eNative.NewValue.Value as AwningFrame : null,
                                    raiseChangeEvents: eNative.IsValueChanged
                                );
                            }
                        }
                        break;
                    }
                }

            // STEP 2: Delegate to base implementation
                base.OnEntityPropertyAssigned(e);
        }


        #endregion // CMF Methods


        /// <summary>
        /// Reacts to changes in properties of the parent Awning Frame (such as its awning property)
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnParentAwningFrameEntityPropertyAssigned(Entity sender, EntityPropertyChangedArgs e)
        {
            // STEP 1: Validate state / arguments
                var awningFrame = e.Entity as AwningFrame;
                if (awningFrame == null || awningFrame != this.ParentAwningFrame) 
                    return;

            // STEP 2: Respond to interesting property changes from our parent awning frame
                switch (e.Property.Name)
                {
                    case AwningFrame.EntityType.PROPNAME_RafterOpenFaceDirection:
                        // TODO: Invalidate cached data
                        break;

                    case AwningFrame.EntityType.PROPNAME_ParentAwning:
                        {
                            var eNative = e as SimplePropertyChangedArgs;
                            if (eNative == null)
                                return;    
                        
                            this.OnParentAwningChanged(
                                previousAwning: (eNative.PreviousValue != null) ? eNative.PreviousValue.Value as Awning : null,
                                newAwning: (eNative.NewValue != null) ? eNative.NewValue.Value as Awning : null,
                                raiseChangeEvents: eNative.IsValueChanged
                            );
                        }
                        break;
                }
        }



        private void OnParentAwningEntityPropertyAssigned(Entity sender, EntityPropertyChangedArgs e)
        {
            // STEP 1: Validate state / arguments
                var parent = e.Entity as Awning;
                if (parent == null) 
                    return;

                if (e.Property == null)
                    return;


            // STEP 2: Respond to interesting property changes from our parent awning
                switch (e.Property.Name)
                {
                    case Awning.EntityType.PROPNAME_GridlineOuter:
                        {
                            var eNative = e as SimplePropertyChangedArgs;
                            if (eNative == null) return;

                            this.OnParentAwningOuterGridlineChanged(
                                previousGridline: (eNative.PreviousValue != null) ? eNative.PreviousValue.Value as Gridline : null,
                                newGridline: (eNative.NewValue != null) ? eNative.NewValue.Value as Gridline : null,
                                raiseChangeEvents: eNative.IsValueChanged
                            );
                        }
                        break;
                }
        }


        private void OnParentAwningFrameChanged(AwningFrame previousAwningFrame, AwningFrame newAwningFrame, bool raiseChangeEvents)
        {
            // STEP 1: Detach event handler
                Awning previousAwning = null;
                if (previousAwningFrame != null)
                {
                    previousAwningFrame.EntityPropertyAssigned -= this.OnParentAwningFrameEntityPropertyAssigned;
                    previousAwning = previousAwningFrame.ParentAwning;
                }

            // STEP 2: Attach event handler
                Awning newAwning = null;
                if (newAwningFrame != null)
                {
                    newAwningFrame.EntityPropertyAssigned -= this.OnParentAwningFrameEntityPropertyAssigned;
                    newAwningFrame.EntityPropertyAssigned += this.OnParentAwningFrameEntityPropertyAssigned;
                    newAwning = newAwningFrame.ParentAwning;
                }
                

            // STEP 3: Handle change in parent awning
                this.OnParentAwningChanged(previousAwning, newAwning, raiseChangeEvents);

        }


        private void OnParentAwningChanged(Awning previousAwning, Awning newAwning, bool raiseChangeEvents)
        {
            // STEP 1: Manage event listeners
                if (previousAwning != null)
                {
                    previousAwning.EntityPropertyAssigned -= this.OnParentAwningEntityPropertyAssigned;
                }
                    
                if (newAwning != null)
                {
                    newAwning.EntityPropertyAssigned -= this.OnParentAwningEntityPropertyAssigned;
                    newAwning.EntityPropertyAssigned += this.OnParentAwningEntityPropertyAssigned;
                }

            // STEP 2: ABORT if nothing has changed
                if (previousAwning == newAwning)
                    return;

                if ((previousAwning != null && newAwning != null) && (previousAwning.GridlineOuter == newAwning.GridlineOuter))
                    return;

            // STEP 3: Raise GridlineZ changed
                this.OnParentAwningOuterGridlineChanged(
                    previousGridline: (previousAwning != null) ? previousAwning.GridlineOuter : null,
                    newGridline: (newAwning != null) ? newAwning.GridlineOuter : null,
                    raiseChangeEvents: raiseChangeEvents
                );

        }


        private void OnParentAwningOuterGridlineChanged(Gridline previousGridline, Gridline newGridline, bool raiseChangeEvents)
        {
            if (previousGridline == newGridline)
                return;

            if (raiseChangeEvents)
            {
                var property = this.Class.GetProperty(EntityType.PROPNAME_GridlineZ);
                OnEntityPropertyChanged(
                    new SimplePropertyChangedArgs(
                        this,
                        property,
                        new SimplePropertyValue(this, property, previousGridline),
                        new SimplePropertyValue(this, property, newGridline),
                        EntityPropertyChangeType.ItemValueChanged,
                        PropertySetArgs.SystemSpecifiedValue
                    )
                );
            }
        }




        #region ViewModel Generation

        public override void AppendModelPlanesForOrtho(ModelPlaneCollection planes, DrawingController drawingController)
        {
            // STEP 1: Get references
                AwningFrame awningFrame = ParentAwningFrame;
                Building building = Building;
                Awning awning = ParentAwning;

            // STEP 2: Initialise variables
                // Drawing Layer
                DrawingLayer layer = drawingController.DrawingLayers["building"];
                
                // Framing Steel Properties
                double profileDepth = building.AwningFramingProfileDepth;
                double profileBreadth = building.AwningFramingProfileBreadth;
                double profileLip = building.AwningFramingProfileLip;
                ModelAxisDirection columnOpenFaceDirection = awningFrame.ColumnOpenFaceDirection;

            // STEP 3: Calculate Origin Point for column (in centre of column at base)
                    ModelPoint origin = new ModelPoint(
                            this.SupportOriginXCoordinate - ((int)this.ParentAwningFrame.RafterOpenFaceDirection.GetAxisIncrement() * COLUMN_DRAWING_OFFSET), 
                            this.SupportBottomYCoordinate, 
                            this.SupportOriginZCoordinate - ((int)this.ParentAwning.Orientation.GetAxisIncrement() * (2 * COLUMN_DRAWING_OFFSET))
                        );

            // STEP 4: Build column C section in correct rotation
                ModelPlane[] columnPlanes = ModelShapes.BuildCSection(
                    component: awningFrame, 
                    drawingLayer: layer, 
                    origin: origin,
                    length: Math.Abs(this.SupportTopYCoordinate - origin.Y), 
                    profileDepth: profileDepth, 
                    profileBreadth: profileBreadth, 
                    profileLip: profileLip, 
                    fillColor: Colors.LightGray
                    );

                double rotationZ = 0;
                if (columnOpenFaceDirection == ModelAxisDirection.Left)    
                    rotationZ = 180;
                if (columnOpenFaceDirection == ModelAxisDirection.Front)
                    rotationZ = 270;
                if (columnOpenFaceDirection == ModelAxisDirection.Rear)
                    rotationZ = 90;

                ModelPlane.Rotate(columnPlanes, origin, rotationZ, 0, 90);
            
            // STEP 5: Append column planes to ViewModel
                planes.Add(columnPlanes);

                switch (this.CapType)
                {
                    case WallSupportCapType.Capped:
                        planes.Add(ModelShapes.BuildWallCornerSupportCap(DrawingView.Ortho, awningFrame, layer, this,
                                                                             profileDepth + 1, profileBreadth + 1,
                                                                             profileBreadth + 1, awning.RoofBaseHeight));
                        break;

                    case WallSupportCapType.Encased:
                        planes.Add(ModelShapes.BuildWallCornerSupportEncasement(DrawingView.Ortho, awningFrame, layer, this,
                                                                                          Building.AwningFramingEncasementDepth,
                                                                                          Building.AwningFramingEncasementBreadthTop,
                                                                                          Building.AwningFramingEncasementBreadthBottom,
                                                                                          Building.AwningFramingEncasementBreadthGap,
                                                                                          awning.RoofBaseHeight));
                        break;
                }
        }

        public override void AppendModelPlanesForPlan(ModelPlaneCollection planes, DrawingController drawingController)
        {
            // STEP 1: Get reference
            AwningFrame awningFrame = this.Parent as AwningFrame;
            if (awningFrame == null)
                throw new Exception("Error while generating view model. Could not get parent AwningFrame of AwningColumn");

            PortalFrame portalFrame = awningFrame.Parent as PortalFrame;
            if (portalFrame == null)
                throw new Exception("Error while generating view model. Could not get parent PortalFrame of AwningColumn");

            Awning awning = awningFrame.ParentAwning;
            if (awning == null)
                throw new Exception("Error while generating view model. Could not get parent Awning for AwningColumn");

            // STEP 2: Initialise Variables
                // Framing Steel Properties
                double profileDepth = Building.AwningFramingProfileDepth;
                double profileBreadth = Building.AwningFramingProfileBreadth;
                double profileLip = Building.AwningFramingProfileLip;
                double rafterProfileBreadth = Building.AwningRafterProfileBreadth;
                double rafterProfileDepth = Building.AwningRafterProfileDepth;
                double portalFrameProfileBreadth = Building.FramingProfileBreadth;
                double girtHeight = Building.GirtDepth;
                ModelAxisDirection openDirection = awningFrame.ColumnOpenFaceDirection;

                ModelPoint origin = new ModelPoint();
                if (portalFrame.Index == awning.RightFrameIndex)
                {
                    double xOffset;
                    if (portalFrame.Index == Building.Frames.Count - 1)
                        xOffset = Building.Length - rafterProfileBreadth;
                    else
                        xOffset = portalFrame.Offset;

                    if (openDirection == ModelAxisDirection.Left || openDirection == ModelAxisDirection.Right)
                        origin.X = xOffset - profileBreadth;
                    else if (openDirection == ModelAxisDirection.Front || openDirection == ModelAxisDirection.Rear)
                        origin.X = xOffset - profileDepth;
                }
                else
                {
                    if (portalFrame.Index == 0)
                        origin.X = rafterProfileBreadth;
                    else
                    {
                        if (awningFrame.RafterOpenFaceDirection == ModelAxisDirection.Left)
                            origin.X = portalFrame.Offset + rafterProfileBreadth;
                        else if (awningFrame.RafterOpenFaceDirection == ModelAxisDirection.Right)
                        {
                            if (openDirection == ModelAxisDirection.Left || openDirection == ModelAxisDirection.Right)
                                origin.X = portalFrame.Offset - profileBreadth;
                            else if (openDirection == ModelAxisDirection.Front || openDirection == ModelAxisDirection.Rear)
                                origin.X = portalFrame.Offset - profileDepth;
                        }
                    }
                }
                origin.Y = 10;


                switch (this.ParentAwningFrame.Orientation)
                {
                    case ModelAxisDirection.Front:
                        if (openDirection == ModelAxisDirection.Left || openDirection == ModelAxisDirection.Right)
                            origin.Z = (int)((Building.Width / 2) + awning.Width - girtHeight - profileDepth);
                        else if (openDirection == ModelAxisDirection.Front || openDirection == ModelAxisDirection.Rear)
                            origin.Z = (int)((Building.Width / 2) + awning.Width - girtHeight - profileBreadth);
                        break;
                    case ModelAxisDirection.Rear:
                        origin.Z = (int)((Building.Width / -2) - awning.Width + girtHeight);
                        break;
                }

                double xTransform = 0;
                if (openDirection == ModelAxisDirection.Left)
                {
                    xTransform = -1;
                    origin.X += (int)profileBreadth;
                }
                else if (openDirection == ModelAxisDirection.Right)
                {
                    xTransform = 1;
                }
                else if (openDirection == ModelAxisDirection.Front)
                {
                    xTransform = 1;
                    origin.X += (int)profileDepth;
                }
                else if (openDirection == ModelAxisDirection.Rear)
                {
                    xTransform = 1;
                    origin.Z += (int)profileBreadth;
                }
                else
                {
                    throw new Exception("Direction not supported. Only Left or Right, Front or Rear facing columns may be generated.");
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
                    awningFrame, layer, true, Colors.Transparent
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

                double rotationY = 0;
                if (openDirection == ModelAxisDirection.Front)
                    rotationY = 90;
                else if (openDirection == ModelAxisDirection.Rear)
                    rotationY = 270;

                plane.Rotate(origin, 0, rotationY, 0);

                planes.Add(plane);


                switch (this.CapType)
                {
                    case WallSupportCapType.Capped:
                        planes.Add(ModelShapes.BuildWallCornerSupportCap(DrawingView.Plan, awningFrame, layer, this, profileDepth, profileBreadth, profileBreadth));
                        break;

                    case WallSupportCapType.Encased:
                        planes.Add(ModelShapes.BuildWallCornerSupportEncasement(DrawingView.Plan, awningFrame, layer, this,
                                                                                      Building.AwningFramingEncasementDepth,
                                                                                      Building.AwningFramingEncasementBreadthTop,
                                                                                      Building.AwningFramingEncasementBreadthBottom,
                                                                                      Building.AwningFramingEncasementBreadthGap)
                        );
                        break;
                }
        }

        #endregion



        #region Dimensioning Methods

        public override string[] GetAvailableDimensionNames()
        {
            return base.GetAvailableDimensionNames();
        }

        public override DimensionBase GetDimensionInstance(string name, DrawingController controller)
        {
            return base.GetDimensionInstance(name, controller);
        }

        public override string[] GetLinkedDimensionIds(string name)
        {
            return base.GetLinkedDimensionIds(name);
        }

        /*public override PropertySetResult SetDimensionLength(string name, double length, double lengthDistribution, PropertySetArgs propertySetArgs)
        {
            throw new NotImplementedException();
        }*/

        public override void AppendDimensions(Dimensioner dimensioner, DimensionBuildEventArgs e)
        {
            // TODO: Implement This
        }

        #endregion



        #region Validation

        public override void Validate(Validator Validator, ValidationMessageCollection Messages)
        {
            Validator.ValidateAwningColumn(this, Messages);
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

                default:
                    return base.DoTrySetClrPropertyValue(clrPropertyName, value);
            }
        }

        #endregion



        #region CMFType Implementation

        public new class EntityType : EntityTypeBase
        {
            #region Property Name Constants

            public static readonly Guid CMF_CLASSID = new Guid("7B04E067-2CB4-4BDC-9ED5-B8E554E906CD");
            public static readonly Guid CMF_SCHEMAID = new Guid("9B9ACA18-5450-49F4-9E3B-862F0FEE07E2");

            public const string CMF_CLASSNAME = "AwningColumn"; //"DimensionedComponent.AwningSupport.AwningColumn"

            public const string PROPNAME_CapFinish = "AwningColumn.CapFinish";
            public const string PROPNAME_IsCapped = "AwningColumn.IsCapped";
            public const string PROPNAME_IsEncased = "AwningColumn.IsEncased";

            public static readonly Guid PROPID_CapFinish = new Guid("F0C2415C-A63F-45E2-AE37-1D50076CEB4D");
            public static readonly Guid PROPID_IsCapped = new Guid("8CC2D2EC-B3B8-4ECC-8F2F-297F61AD9AD4");
            public static readonly Guid PROPID_IsEncased = new Guid("D0EDC5BE-69F0-4F79-857B-547F340B64CC");

            //virtual
            //public const string PROPNAME_GridlineX = "AwningColumn.GridlineX";
            public const string PROPNAME_GridlineZ = "AwningColumn.GridlineZ";
            public static readonly Guid PROPID_GridlineZ = new Guid("10A09BE4-C425-4E55-AD63-1C7C6D8CF305");

            #endregion

            public EntityType(CMFSystem system)
                : base(system)
            {
            }





            protected override void DoRegisterVirtualProperties(Class entityClass)
            {
                var environment = entityClass.Environment;
                entityClass.RegisterVirtualProperty(
                    new Property(environment)
                    {
                        Id = PROPID_GridlineZ,
                        Name = PROPNAME_GridlineZ,
                        Domain = environment.Root,
                        InitialState = ObjectInitState.Virtual,

                        Type = PropertyTypes.Simple,
                        ValueType = ValueTypes.EntityLink,
                        Scope = PropertyScope.Entity,
                        StorageType = PropertyStorageType.CLRStorage,
                        ClrPropertyName = "SupportOriginZGridline"
                    }
                );
            }



            protected override void DoRegisterVirtualPropertiesSettings(Class entityClass)
            {
                var environment = entityClass.Environment;

                entityClass.GetProperty(PROPNAME_GridlineZ).Settings =
                    new SimplePropertySettings(environment, new EntityInitArgs(ObjectInitState.Virtual))
                    {
                        Domain = entityClass.Domain,
                        Title = "Z Gridline",
                        Description = "Specifies where the awning column is aligned (from front-to-back) relative to the building",
                        IsUserVisible = false,
                        IsUserEditable = false,
                        IsOptional = false,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        DisplaySuggestion = PropertyDisplaySuggestion.Textbox
                    };
            }


            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                return new AwningColumn(environment, args);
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
