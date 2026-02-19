using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using ForeSite.CMF.Entities.Inventory.Attributes;
using ForeSite.CMF.Entities.Inventory.Parts.LinearMetal;
using ForeSite.Designer.BuildingModel.CMFSchema;
using Resolv.CMF;
using Resolv.CMF.Commanding;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.RSCMFV1;
using Resolv.CMF.Schema.ValueTypes;

using ForeSite.Designer.BuildingValidation;
using ForeSite.Designer.ViewModel;
using ForeSite.Designer.Drawing;
using ForeSite.Designer.Dimensioning;
using ForeSite.Designer.Commanding;
using System.Windows.Media;
using Resolv.CMF.Storage;
using Resolv.Extensions.System;


namespace ForeSite.Designer.BuildingModel
{
    public sealed class PortalFrame : DimensionedComponent, IAnchor, IMullionParent, IGridlineCoordinateSource, ISupportedFrame
    {
        #region Field and Constant Declarations

        private Gridline _gridlineX;

        private WallAlignment _wallAlignment = WallAlignment.Outside; //Default to outside

        private PortalFrameSupport _frontSupport;
        private PortalFrameSupport _rearSupport;

        private AwningFrame _frontAwningFrame;
        private AwningFrame _rearAwningFrame;

        private int _index = -1; //Must initalise the index otherwise the Index Poperty set won't execute correctly
        private double _offset;

        private ModelAxisDirection _openFaceDirection = ModelAxisDirection.Right;

        private OrderedChildEntityPropertyValue _mullions;
        private int _mullionCounter;
        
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
        public PortalFrame(CMFEnvironment environment, EntityInitArgs args = null) 
            : base(environment, environment.Root.Id, EntityType.CMF_CLASSNAME, args)
        {
            this.ChildAdded += new ComponentChildrenChangedEventHandler(this.HandleComponentAdded);
            this.ChildRemoved += new ComponentChildrenChangedEventHandler(this.HandleComponentRemoved);
        }

        /// <summary>
        /// Initialise a new/unsaved portal frame at the specified offset. This is required 
        /// due to the circular relationship between portal frames and their bound gridlines.
        /// </summary>
        /// <param name="environment"></param>
        /// <param name="offset"></param>
        public PortalFrame(CMFEnvironment environment, double offset)
            : base(environment, environment.Root.Id, EntityType.CMF_CLASSNAME, null)
        {
            this._offset = offset;      // A bit hack-ish - but get the offset property initialised before the two-way relationship with the bound gridline is put in place
            this.InitialState = ObjectInitState.New;
            this.SetSimplePropertyValue(PortalFrame.EntityType.PROPNAME_Offset, offset, PropertySetArgs.SystemSpecifiedValue | PropertySetArgs.BypassValidation);       // This won't raise a change as offset is already set.
        }

        #endregion // Constructors


        #region Component Implementation

        protected override string DoGetTitle()
        {
            return String.Format("Portal Frame {0}", this.Index + 1);
        }


        protected override void OnEntityPropertyChanged(EntityPropertyChangedArgs e)
        {
            // STEP 1: Delegate to base functionality
                base.OnEntityPropertyChanged(e);

            // STEP 2: Post property change actions
                Guid propertyId = e.Property.Id;
                if (propertyId == EntityType.PROPID_Index)
                {
                    this.RefreshTitle();
                }
        }

        #endregion // Component Implementation


        #region Bounding Coordinate Implementation

        protected override double DoGetBoundingCoordinate(ModelAxisDirection direction, ComponentBoundsType boundsType)
        {
            if (
                (boundsType.Id != ComponentBoundsType.OverallBoundsId)
                &&
                (boundsType.Id != ComponentBoundsType.FramingBoundsId)
            )
            {
                throw new ArgumentOutOfRangeException("boundsType");
            }


            switch (direction)
            {
                case ModelAxisDirection.Front:
                    return this.Building.FrontZCoordinate;

                case ModelAxisDirection.Rear:
                    return this.Building.RearZCoordinate;

                case ModelAxisDirection.Left:
                    return this.LeftXCoordinate;

                case ModelAxisDirection.Right:
                    return this.RightXCoordinate;

                case ModelAxisDirection.Bottom:
                    {
                        if (boundsType.Id == ComponentBoundsType.OverallBoundsId)
                        {
                            return Math.Min(this.RearSupport.SupportBottomYCoordinate, this.FrontSupport.SupportBottomYCoordinate);
                        }
                        
                        return this.Building.Height; // else (boundsType.Id == ComponentBoundsType.FramingBoundsId)
                    }


                case ModelAxisDirection.Top:
                    return this.Building.RoofApexHeight;

                default:
                    throw new ArgumentOutOfRangeException("direction");
            }
        }

        #endregion // Bounding Coordinate Implementation


        #region Bounding Gridline Properties

        public override bool DoGetHasBoundingXGridlines(ComponentBoundsType boundsType)
        {
            return true;
        }

        public override bool DoGetHasBoundingZGridlines(ComponentBoundsType boundsType)
        {
            return true;
        }

        public override bool DoGetHasBoundingYGridlines(ComponentBoundsType boundsType)
        {
            return true;
        }


        protected override Gridline DoGetLeftBoundingGridline(ComponentBoundsType boundsType)
        {
            return this.GridlineX;
        }
        protected override Gridline DoGetRightBoundingGridline(ComponentBoundsType boundsType)
        {
            return this.GridlineX;
        }

        protected override Gridline DoGetRearBoundingGridline(ComponentBoundsType boundsType)
        {
            return this.Building.GridlineRear;
        }
        protected override Gridline DoGetFrontBoundingGridline(ComponentBoundsType boundsType)
        {
            return this.Building.GridlineFront;
        }

        protected override Gridline DoGetBottomBoundingGridline(ComponentBoundsType boundsType)
        {
            return this.Building.GridlineBottom;
        }
        protected override Gridline DoGetTopBoundingGridline(ComponentBoundsType boundsType)
        {
            return this.Building.GridlineApex;
        }

        #endregion


        public override string ToString()
        {
            if (!this.IsRenderable)
                return base.ToString();

            var result = new StringBuilder("{PortalFrame: ");
            result.Append("Index=");
            result.Append(this.Index);
            result.Append(", ");

            var gridline = this.GridlineX;
            result.Append("GridlineXIndex=");
            result.Append(gridline != null ? gridline.Index.ToString(CultureInfo.InvariantCulture) : "[NULL]");
            result.Append(", ");

            result.Append("Offset=");
            result.Append(this.Offset);

            result.Append("}");

            return result.ToString();
        }


        private void HandleComponentAdded(Component sender, ChildrenChangedArgs e)
        {
            if (this.IsReading) 
                return;

            var mullion = e.Child as Mullion;
            if (mullion != null && mullion.Parent == this)
            {
                if (!_mullions.Contains(mullion))
                {
                    _mullions.AppendValue(mullion, PropertySetArgs.BypassValidation | PropertySetArgs.SuppressChangeNotifications);                        
                }

                // Invalidate intersecting floor sections and "bottom" floor section
                WallSupportSchema.InvalidateIntersectingFloorSections(mullion);
            }
        }

        private void HandleComponentRemoved(Component sender, ChildrenChangedArgs e)
        {
            if (this.IsReading)
                return;

            //This is all very cyclic... the e.Child.Parent != null test is to prevent OrderedChildEntityPropertyValue's _removeParentBackpointer operation,
            //which sets the parent to null, but still raises events, to reach here and be processed further (ie, in the case of OrderedChildEntityPropertyValue
            //removing one of it's collection values, we do NOT want to do the DeleteValue here!) - Study the possibility of making ChildrenChangedArgs carry
            //extra information so we can differ one raised by OrderedChildEntityPropertyValue and one raised by setting parent property!

            var mullion = e.Child as Mullion;
            if (mullion != null && mullion.Parent != null) 
            {
                if(_mullions.Contains(e.Child))
                {
                    // Clean up
                    _mullions.DeleteValue(_mullions.IndexOf(e.Child), PropertySetArgs.BypassValidation | PropertySetArgs.SuppressChangeNotifications, false);
                }

                // Invalidate intersecting floor sections and "bottom" floor section
                WallSupportSchema.InvalidateIntersectingFloorSections(mullion);
            }
        }


        #region Component Deletion

        protected override bool DoGetIsThisRemovable()
        {
            // TEST 1: Is this frame at either end of the shed?
                if (this.IsFirstFrame || this.IsLastFrame)
                    return false;

            // TEST 2: Is this frame at either end of a raking beam, or awning raking beam?
                // TODO: Implement this

            // TEST 3: Is this frame at either and of an awning
                if (
                    this.IsLeftPortalFrameOfAwning(ModelAxisDirection.Front) 
                    || this.IsRightPortalFrameOfAwning(ModelAxisDirection.Front)
                    || this.IsLeftPortalFrameOfAwning(ModelAxisDirection.Rear)
                    || this.IsRightPortalFrameOfAwning(ModelAxisDirection.Rear)
                    )
                    return false;

            // TEST 4: Are there any walls with corners on this frame?
                var wallCornerClass = this.Environment.Classes[WallCorner.EntityType.CMF_CLASSID];
                if (this.GridlineX.References.IsReferencedByType(wallCornerClass))
                    return false;

            // RETURN: Deletable
            return true;
        }

        protected override Command DoGetThisRemovalCommand()
        {
            return new PortalFrameRemoveCommand("Remove Portal Frame", "", this.Building, this.Index);
        }

        #endregion // Component Deletion

        //protected override void OnEntityPropertyChanged(EntityPropertyChangedArgs e)
        //{
        //    switch (e.Property.Name)
        //    {
        //        case EntityType.PROPNAME_WallAlignment:
        //            Format();
        //            break;
        //    }

        //    base.OnEntityPropertyChanged(e);
        //}


        
        #region CMF Properties

        /// <summary>
        /// A reference to the gridline that determines the X position of this portal frame. The 
        /// portal frame is centred on this gridline.
        /// </summary>
        public Gridline GridlineX
        {
            get { return _gridlineX; }
            set { AssignEntityReferenceWithEvents(ref _gridlineX, value, HandleXGridlinePropertyChanged); }
        }


        private bool HandleGridlinePropertyChanged_IsInterestingChange(EntityPropertyChangedArgs e)
        {
            if (e.Property.Name != Gridline.EntityType.PROPNAME_Coordinate) return false;
            var entityNative = e.Entity as Gridline;
            if (entityNative == null) return false;

            return true;
        }

        private void HandleXGridlinePropertyChanged(Entity sender, EntityPropertyChangedArgs e)
        {
            // STEP 1: Check event details (property name and type of source)
            if (!HandleGridlinePropertyChanged_IsInterestingChange(e)) return;

            // STEP 2: RAISE Anchor change event for left/right anchors if X gridline has moved
            this.OnAnchorPositionChanged(new AnchorPositionChangedEventArgs(ModelAxis.X));
        }


        private void HandleFrontGridlinePropertyChanged(Entity sender, EntityPropertyChangedArgs e)
        {
            // STEP 1: Check event details (property name and type of source)
            if (!HandleGridlinePropertyChanged_IsInterestingChange(e)) return;

            // STEP 2: RAISE Anchor change event for front anchor if front gridline has moved
            this.OnAnchorPositionChanged(new AnchorPositionChangedEventArgs(ModelAxisDirection.Front));
        }

        private void HandleRearGridlinePropertyChanged(Entity sender, EntityPropertyChangedArgs e)
        {
            // STEP 1: Check event details (property name and type of source)
            if (!HandleGridlinePropertyChanged_IsInterestingChange(e)) return;

            // STEP 2: RAISE Anchor change event for rear anchor if rear gridline has moved
            this.OnAnchorPositionChanged(new AnchorPositionChangedEventArgs(ModelAxisDirection.Rear));
        }


        protected void OnAnchorPositionChanged(AnchorPositionChangedEventArgs e)
        {
            if (this.AnchorPositionChanged != null)
                this.AnchorPositionChanged(this, e);
        }


        protected override void OnParentAssigned(Component oldValue, Component parent)
        {
            // STEP 1: Delegate to base functionality
                base.OnParentAssigned(oldValue, parent);

            // STEP 2: Determine old building front / rear gridlines
                var oldBuilding = oldValue as Building;
                Gridline oldGridlineRear = (oldBuilding != null) ? oldBuilding.GridlineRear : null;
                Gridline oldGridlineFront = (oldBuilding != null) ? oldBuilding.GridlineFront : null;

            // STEP 3: Determine new building front / rear gridlines
                var newBuilding = parent as Building;
                Gridline newGridlineRear = (newBuilding != null) ? newBuilding.GridlineRear : null;
                Gridline newGridlineFront = (newBuilding != null) ? newBuilding.GridlineFront : null;

            // STEP 4: Maintain event listeners for front / rear gridlines
                AttachPropertyChangedEventHandler(newGridlineRear, oldGridlineRear, HandleRearGridlinePropertyChanged);
                AttachPropertyChangedEventHandler(newGridlineFront, oldGridlineFront, HandleFrontGridlinePropertyChanged);
        }


        /// <summary>
        /// Specifies whether the (end)walls on this portal frame is fixed to the 
        /// "outside" of the supporting columns/mullions, or is mounted "flush" 
        /// with them.
        /// </summary>
        public WallAlignment WallAlignment
        {
            get { return _wallAlignment; }
            set { this.SetSimplePropertyValue(EntityType.PROPNAME_WallAlignment, (int)value, PropertySetArgs.SystemSpecifiedValue);  }
        }


        /// <summary>
        /// Collection of child Mullion objects
        /// </summary>
        public OrderedChildEntityPropertyValue Mullions
        {
            get { return _mullions; }
            protected set { _mullions = value; }    // NOTE: InitNew will need to instantiate a collection for this property
        }

        public bool FrontColumnIsRemoved
        {
            get
            {
                return (FrontSupport is RakingBeam);
            }
            set
            {
                this.SetColumnIsRemoved(ModelAxisDirection.Front, value, raisePropertyChangeEvent: true, forceSupportSet:false);
            }
        }

        public bool RearColumnIsRemoved
        {
            get
            {
                return (RearSupport is RakingBeam);
            }
            set
            {
                this.SetColumnIsRemoved(ModelAxisDirection.Rear, value, raisePropertyChangeEvent: true, forceSupportSet: false);
            }
        }


        public ModelAxisDirection OpenFaceDirection
        {
            get { return _openFaceDirection; }
            set 
            {
                if ((value != ModelAxisDirection.Left) && (value != ModelAxisDirection.Right))
                {
                    throw new ArgumentException("OpenFaceDirection must be either left, or right");
                }

                if (_openFaceDirection != value)
                {
                    _openFaceDirection = value;
                }
            }
        }


        /// <summary>
        /// Front Column or Raking Beam object.
        /// </summary>
        public PortalFrameSupport FrontSupport
        {
            get { return _frontSupport; }
            set
            {
                SetSupport(ref _frontSupport, value);
            }
        }

        /// <summary>
        /// Rear Column or Raking Beam object.
        /// </summary>
        public PortalFrameSupport RearSupport
        {
            get { return _rearSupport; }
            set { SetSupport(ref _rearSupport, value); }
        }


        private void SetSupport(ref PortalFrameSupport supportField, PortalFrameSupport value)
        {
            if (supportField == value)
                return;

            var previousValue = supportField;

            supportField = value;

            // Ensure parent/child relationship
            if (value != null)
            {
                value.SetSimplePropertyValue(Component.EntityType.PROPNAME_Parent, this, PropertySetArgs.SystemSpecifiedValue | PropertySetArgs.BypassValidation);    
            }
            

            if (previousValue != null)
            {
                previousValue.SetSimplePropertyValue(Component.EntityType.PROPNAME_Parent, null, PropertySetArgs.SystemSpecifiedValue | PropertySetArgs.BypassValidation); 
                previousValue.Delete(false);    
            }
        }


        /// <summary>
        /// Front extension to portal frame to support an awning
        /// </summary>
        public AwningFrame FrontAwningFrame
        {
            get { return _frontAwningFrame; }
            set { this.SetAwningFrame(ref _frontAwningFrame, value); }
        }

        /// <summary>
        /// Rear extension to portal frame to support an awning
        /// </summary>
        public AwningFrame RearAwningFrame
        {
            get { return _rearAwningFrame; }
            set { this.SetAwningFrame(ref _rearAwningFrame, value); }
        }


        private void SetAwningFrame(ref AwningFrame awningFrameField, AwningFrame value)
        {
            if (awningFrameField == value)
                return;

            var previousValue = awningFrameField;

            awningFrameField = value;

            // Ensure parent/child relationship
            if (value != null)
            {
                value.SetSimplePropertyValue(Component.EntityType.PROPNAME_Parent, this, PropertySetArgs.SystemSpecifiedValue | PropertySetArgs.BypassValidation);
            }

            // Delete old value
            if (previousValue != null)
            {
                previousValue.SetSimplePropertyValue(Component.EntityType.PROPNAME_Parent, null, PropertySetArgs.SystemSpecifiedValue | PropertySetArgs.BypassValidation);
                previousValue.Delete(false);
            }
        }


        /// <summary>
        /// Position (along shed length) of frame
        /// </summary>
        public double Offset
        {
            get { return _offset; }
            set { this.SetSimplePropertyValue(EntityType.PROPNAME_Offset, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        /// <summary>
        /// Frame Number. 0-based
        /// </summary>
        public int Index
        {
            get { return _index; }
            set { _index = value; }
        }

        /// <summary>
        /// Gets or sets whether there is an apex tie fitted to this frame. This property 
        /// is managed by the formatter
        /// </summary>
        public bool IsApexTieFitted
        {
            get; 
            set;
        }

        /// <summary>
        /// Gets or sets whether the bay to the left of the portal frame has a diagonal 
        /// cross brace attached to the underside of the purlins.
        /// </summary>
        public bool IsKBraceFitted 
        {
            get;
            set;
        }

        ///// <summary>
        ///// Reference to Rafter Material (C-Section Steel), set and updated by validator
        ///// </summary>
        //public Entity RafterMaterial
        //{
        //    get;
        //    set;
        //}

        /// <summary>
        /// Returns the X coordinate of the left edge of the frame
        /// </summary>
        public double LeftXCoordinate
        {
            get { return Offset; }
        }

        /// <summary>
        /// Returns the X coordinate (in global space) of the right edge of the frame
        /// </summary>
        public double RightXCoordinate
        {
            get { return Offset + Building.FramingProfileBreadth; }
        }

        /// <summary>
        /// Returns the X coordinate (in global space) of the center of the frame
        /// Since portal frames are always oriented facing left or right, this will be related to frame breadth
        /// </summary>
        public double CenterXCoordinate
        {
            get { return LeftXCoordinate + Building.FramingProfileBreadth / 2; }
        }

        ///// <summary>
        ///// Returns the X coordinate (in global space) of the left edge of the frame, plus 
        ///// the thickness of any side wall attached to the frame
        ///// </summary>
        //public double LeftBoundsXCoordinate
        //{
        //    get
        //    {
        //        // TODO: Include code here to determine if there is a side wall attached to 
        //        //       the frame and include it's thickness
        //        return LeftXCoordinate - Building.GirtDepth;
        //    }
        //}

        ///// <summary>
        ///// Returns the X coordinate (in global space) of the right edge of the frame, plus 
        ///// the thickness of any side wall attached to the frame
        ///// </summary>
        //public double RightBoundsXCoordinate
        //{
        //    get
        //    {
        //        // TODO: Include code here to determine if there is a side wall attached to 
        //        //       the frame and include it's thickness
        //        // TEST CODE: Always allow space for a wall
        //        return RightXCoordinate + Building.GirtDepth;
        //    }
        //}

        #endregion


        #region Derived Properties

        public double BayLeftSize
        {
            get
            {
                PortalFrame neighbour = this.LeftNeighbourFrame;
                return (neighbour != null) 
                    ? this.CenterXCoordinate - neighbour.CenterXCoordinate
                    : 0.0;
            }
        }

        public PortalFrame LeftNeighbourFrame
        {
            get
            {
                if (Index > 0)
                    return Building.Frames[Index - 1] as PortalFrame;

                return null;
            }
        }

        public PortalFrame RightNeighbourFrame
        {
            get
            {
                if (Index < Building.Frames.Count - 1)
                    return Building.Frames[Index + 1] as PortalFrame;

                return null;
            }
        }

        public double BayRightSize
        {
            get
            {
                PortalFrame neighbour = this.RightNeighbourFrame;
                return (neighbour != null)
                    ? neighbour.CenterXCoordinate - this.CenterXCoordinate
                    : 0.0;
            }
        }

        #endregion // DerivedProperties


        #region Virtual Properties

        public double ApexTieLength
        {
            get
            {
                if (!this.IsApexTieFitted)
                    return 0.0;

                return this.Building.Width / 3.0;
            }
        }

        public WallSupportCapType RearColumnCapType
        {
            get
            {
                var column = this.RearSupport as Column;
                return (column != null) ? column.CapType : WallSupportCapType.None;
            }

            set
            {
                var column = this.RearSupport as Column;
                if (column != null)
                    column.CapType = value;
                else
                    throw new Exception("This Property can only be set if the protal frame's rear support is a column");
            }
        }

        public MetalFinish RearColumnCapFinish
        {
            get
            {
                if (RearSupport is Column)
                    return ((Column)RearSupport).CapFinish;
                else
                    return null;
            }

            set
            {
                if (RearSupport is Column)
                    ((Column)RearSupport).CapFinish = value;
                else
                    throw new Exception("This Property can only be set if the protal frame's rear support is a column");
            }
        }

        public WallSupportCapType FrontColumnCapType
        {
            get
            {
                var column = this.FrontSupport as Column;
                return (column != null) ? column.CapType : WallSupportCapType.None;
            }

            set
            {
                var column = this.FrontSupport as Column;
                if (column != null)
                    column.CapType = value;
                else
                    throw new Exception("This Property can only be set if the protal frame's front support is a column");
            }
        }


        public MetalFinish FrontColumnCapFinish
        {
            get { return FrontSupport is Column ? ((Column) FrontSupport).CapFinish : null; }

            set
            {
                if (FrontSupport is Column)
                    ((Column)FrontSupport).CapFinish = value;
                else
                    throw new Exception("This Property can only be set if the protal frame's front support is a column");
            }
        }

        #endregion



        #region IAnchor interface


        // TODO: Raise this event when necessary
        public event AnchorPositionChangedEventHandler AnchorPositionChanged;

        public double GetAnchorCoordinate(ModelAxisDirection edge)
        {
            switch (edge)
            {
                case ModelAxisDirection.Left:
                    return this.LeftXCoordinate;

                case ModelAxisDirection.Right:
                    return this.RightXCoordinate;
                    //return CenterXCoordinate;

                case ModelAxisDirection.Front:
                case ModelAxisDirection.Rear:
                    var gridline = this.GetAnchorGridline(edge);
                    return (gridline != null) ? gridline.Coordinate : double.NaN;

                case ModelAxisDirection.Top:
                    return (this.Building != null) ? this.Building.RoofApexHeight : double.NaN;

                case ModelAxisDirection.Bottom:
                    return 0.0;

                default:
                    throw new ArgumentNullException("Invalid edge, edge must be Front, Rear, Left, Right, Top or Bottom", "edge");
            }
        }


        public Gridline GetAnchorGridline(ModelAxisDirection edge)
        {
            switch (edge)
            {
                case ModelAxisDirection.Front:
                    return (this.Building != null) ? this.Building.GridlineFront : null;

                case ModelAxisDirection.Rear:
                    return (this.Building != null) ? this.Building.GridlineRear : null;

                case ModelAxisDirection.Left:
                case ModelAxisDirection.Right:
                    return GridlineX;

                case ModelAxisDirection.Top:
                    return (this.Building != null) ? this.Building.GridlineApex : null;

                case ModelAxisDirection.Bottom:
                    return (this.Building != null) ? this.Building.GridlineBottom : null;

                default:
                    throw new ArgumentNullException("Invalid edge, edge must be Front, Rear, Left, Right, Top or Bottom", "edge");
            }
        }

        #endregion



        #region ISupportedFrame Interface

        private const string ERRMSG_SUPPORT_POSITION_OUT_OF_RANGE = "Invalid support position {0}. Valid support positions for a Portal Frame are Front and Rear";

        public OperationResult SetColumnIsRemoved(ModelAxisDirection supportPosition, bool value)
        {
            return this.SetColumnIsRemoved(supportPosition, value, true, false);
        }

        public OperationResult SetColumnIsRemoved(ModelAxisDirection supportPosition, bool value, bool raisePropertyChangeEvent, bool forceSupportSet)
        {
            // STEP 1: ABORT if nothing to do
                bool previousValue = this.GetColumnIsRemoved(supportPosition);
                bool columnRemovedPropertyHasChanged = value != previousValue;
                if (!forceSupportSet && !columnRemovedPropertyHasChanged)
                {
                    return OperationResult.Success | OperationResult.Cancelled;
                }

            // STEP 2: Determine which properties to work with / Validate args
                string supportIsRemovedPropertyName;
                string supportPropertyName;

                switch (supportPosition)
                {
                    case ModelAxisDirection.Front:
                        supportIsRemovedPropertyName = EntityType.PROPNAME_FrontColumnIsRemoved;
                        supportPropertyName = EntityType.PROPNAME_FrontSupport;
                        break;

                    case ModelAxisDirection.Rear:
                        supportIsRemovedPropertyName = EntityType.PROPNAME_RearColumnIsRemoved;
                        supportPropertyName = EntityType.PROPNAME_RearSupport;
                        break;

                    default:
                        throw new ArgumentOutOfRangeException("supportPosition", String.Format(ERRMSG_SUPPORT_POSITION_OUT_OF_RANGE, supportPosition));
                }

            // STEP 3: Instantiate and initialise appropriate support type
                PortalFrameSupport sup = (value)
                    ? (PortalFrameSupport)(new RakingBeam(this.Environment))
                    : (PortalFrameSupport)(new Column(this.Environment));

                // Initialise
                sup.InitialState = ObjectInitState.New;

                // Set Properties
                //sup.SetSimplePropertyValue(Support.PROP_SupportPosition, ModelAxisDirection.Front, PropertySetArgs.SystemSpecifiedValue | PropertySetArgs.BypassValidation);
                sup.SupportPosition = supportPosition;

            // STEP 4: Replace existing support
                Component previousSupport = this.GetSupport(supportPosition) as Component;
                this.SetSimplePropertyValue(supportPropertyName, sup, PropertySetArgs.SystemSpecifiedValue);

            // STEP 6: RAISE property change event for support is removed
                if (columnRemovedPropertyHasChanged && raisePropertyChangeEvent)
                {
                    this.OnEntityPropertyChanged(new SimplePropertyChangedArgs(this, supportIsRemovedPropertyName, previousValue, value, EntityPropertyChangeType.ValueChanged));    
                }

            // STEP 5: Prepare existing support for finalisation
                if (previousSupport != null)
                {
                    previousSupport.Delete(false);
                }
                
            // RETURN: SUCCESS
            return OperationResult.Success | OperationResult.DataChanged;
        }

        public bool GetColumnIsRemoved(ModelAxisDirection supportPosition)
        {
            switch (supportPosition)
            {
                case ModelAxisDirection.Front:
                    return this.FrontColumnIsRemoved;

                case ModelAxisDirection.Rear:
                    return this.RearColumnIsRemoved;

                default:
                    throw new ArgumentOutOfRangeException("supportPosition", String.Format(ERRMSG_SUPPORT_POSITION_OUT_OF_RANGE, supportPosition));
            }
        }

        public ISupport GetSupport(ModelAxisDirection supportPosition)
        {
            switch (supportPosition)
            {
                case ModelAxisDirection.Front:
                    return this.FrontSupport;

                case ModelAxisDirection.Rear:
                    return this.RearSupport;

                default:
                    throw new ArgumentOutOfRangeException("supportPosition", String.Format(ERRMSG_SUPPORT_POSITION_OUT_OF_RANGE, supportPosition));
            }
        }

        #endregion // ISupportedFrame Interface



        #region Hierarchy Navigation

        public override Component GetChild(int Index)
        {
            if(Index == 0)
                return _frontSupport;

            if(Index == 1)
                return _rearSupport;

            int offset = 2;
            if (_mullions != null && ((offset + _mullions.Count) > Index))
                return (Mullion)_mullions[Index - offset];
            else
                offset += _mullions.Count;

            if (_frontAwningFrame != null && ((offset + 1) > Index))
                return _frontAwningFrame;
            else
                offset += 1;

            if (_rearAwningFrame != null && ((offset + 1) > Index))
                return _rearAwningFrame;
            else
                offset += 1;

            throw new ArgumentOutOfRangeException("Index");

        }

        public override int GetChildCount()
        {
            int childCount = 2;

            if (_mullions != null)
                childCount += _mullions.Count;

            if (_frontAwningFrame != null)
                childCount++;
            if (_rearAwningFrame != null)
                childCount++;            

            return childCount;
        }

        #endregion



        #region ViewModel Generation


        public ModelPlane[] GetRafterPlanes(ModelAxisDirection direction, DrawingLayer layer)
        {
            // STEP 1: Check arguments / ABORT if not possible to continue
                if (!this.IsRenderable)
                    return null;

                switch (direction)
                {
                    case ModelAxisDirection.Front:
                    case ModelAxisDirection.Rear:
                        break;
                    default:
                        throw new ArgumentOutOfRangeException("direction", "Invalid Rafter direction specified in PortalFtame.GetRafterPlanes()");
                }
                
            // STEP 2: Initialise working variables
                // 2a) Rafter Profile Details
                    double profileDepth = this.Building.RafterProfileDepth;
                    double profileBreadth = this.Building.RafterProfileBreadth;
                    double profileLip = this.Building.RafterProfileLip;

                // 2b) Rafter position and dimensions
                    double rafterLength = this.Building.RafterLength;
                    double rafterZOrigin = (direction == ModelAxisDirection.Front) ? this.Building.RafterZOffset : -this.Building.RafterZOffset;
                    double rafterYOrigin = this.Building.RafterTopYAtColumn - (profileDepth / 2);
                    double rafterXOrigin = this.Offset + (this.Building.FramingProfileBreadth / 2);

                // 2c) Origin and rotation points
                    ModelPoint origin = new ModelPoint(rafterXOrigin, rafterYOrigin, rafterZOrigin);
                    ModelPoint rotateCenter = new ModelPoint(origin.X, this.Building.RafterTopYAtColumn, origin.Z);


            // STEP 3: Generate C-Section planes
                ModelPlane[] result = ModelShapes.BuildCSection(this, layer, origin, rafterLength, profileDepth, profileBreadth, profileLip, Colors.LightGray);

            // STEP 4: Rotate C-Section into correct position
                switch (direction)
                {
                    case ModelAxisDirection.Front:
                        if (OpenFaceDirection == ModelAxisDirection.Left)
                            ModelPlane.Rotate(result, origin, 180, 0, 180);
                        else
                            ModelPlane.Rotate(result, origin, 0, 0, 180);

                        ModelPlane.Rotate(result, rotateCenter, 0, 0, -this.Building.RoofPitchDegrees);
                        break;

                    case ModelAxisDirection.Rear:
                        if (OpenFaceDirection == ModelAxisDirection.Left)
                            ModelPlane.Rotate(result, origin, 180, 0, 0);

                        ModelPlane.Rotate(result, rotateCenter, 0, 0, this.Building.RoofPitchDegrees);
                        break;
                }

            // RETURN: C-Section planes
            return result;
        }


        public ModelPlane[] GetApexBracketPlanes(DrawingLayer layer, Color? color = null)
        {
            if (!this.IsRenderable)
                return null;

            Color bracketColor = color ?? Color.FromRgb(0xC6, 0xC6, 0xC6);

            double profileDepth = this.Building.RafterProfileDepth;
            double profileBreadth = this.Building.RafterProfileBreadth;

            double roofPitch = Building.RoofPitchDegrees;

            double rafterXOrigin = this.Offset + (Building.FramingProfileBreadth / 2);
            double rafterTopYAtApex = this.Building.RafterTopYAtApex;

            return ModelShapes.BuildApexBracket(this, layer, new ModelPoint(rafterXOrigin, rafterTopYAtApex, 0), roofPitch, OpenFaceDirection, profileDepth, profileBreadth, bracketColor);
        }


        public ModelPlane[] GetKneeBracketPlanes(ModelAxisDirection direction, DrawingLayer layer, Color? color = null, bool forceResult = false)
        {
            // STEP 1: Validate Arguments and ABORT if we cannot continue
                // 1a) ABORT if we cannot continue
                    if (!this.IsRenderable)
                        return null;

                // 1b) Get support at specified end of frame / validate Direction
                    var support = this.GetSupport(direction);       // Exception will be thrown if direction is not FRONT or REAR

                // 1c) ABORT if there is no bracket (and we are not being requested to return knee 
                //     bracket planes regardless of whether there is a knee bracket or not)
                    if (!forceResult && (support == null || support.SupportIsSpan))
                    {
                        return null;
                    }

            // STEP 2: Initialise working values
                    Color bracketColor = color ?? Color.FromRgb(0xC6, 0xC6, 0xC6);

                    double profileDepth = this.Building.RafterProfileDepth;
                    double profileBreadth = this.Building.RafterProfileBreadth;

                    double roofPitch = Building.RoofPitchDegrees;

                    double rafterXOrigin = this.Offset + (Building.FramingProfileBreadth / 2);
                    double rafterTopYAtColumn = Building.RafterTopYAtColumn;
                    double rafterZOrigin = (direction == ModelAxisDirection.Front) ? this.Building.RafterZOffset : -this.Building.RafterZOffset;

            // RETURN: Model planes for bracket
            return ModelShapes.BuildKneeBracket(
                    Component: this, 
                    DrawingLayer: layer, 
                    origin: new ModelPoint(rafterXOrigin, rafterTopYAtColumn, rafterZOrigin), 
                    roofPitch: roofPitch, 
                    columnHeight: this.Building.Height, 
                    openFaceDirection: this.OpenFaceDirection, 
                    position: direction, 
                    profileDepth: profileDepth, 
                    profileBreadth: profileBreadth, 
                    fillColor: bracketColor
                );
        }

        public ModelPlane[] GetApexTiePlanes(DrawingLayer layer, Color? color = null, bool forceResult = false)
        {
            // STEP 1: RETURN NULL if no apex tie is fitted (and we are not being requested to return apex 
            //         bracket planes regardless of whether there is an apex bracket or not)
                if (!this.IsApexTieFitted && !forceResult)
                    return null;

            // STEP 2: Initialise working values
                Color bracketColor = color ?? Color.FromRgb(0xC6, 0xC6, 0xC6);
                ZSectionSteel tieMaterial = this.Building.ApexTieMaterial;

                double tieZ = this.ApexTieLength / 2.0;
                double tieY = this.Building.GetHeightAtRafterBottom(tieZ) + (tieMaterial.ProfileDepth / 2.0) - 1.0;


                double tieX = (this.OpenFaceDirection == ModelAxisDirection.Right)
                                  ? this.LeftXCoordinate - 2.0
                                  : this.RightXCoordinate + 2.0;

            // STEP 3: Build Apex Bracket Planes    
                ModelPlane[] result = ModelShapes.BuildZSection(
                    this,
                    layer,
                    new ModelPoint(tieX, tieY, -tieZ), tieZ * 2.0, tieMaterial.ProfileDepth,
                    tieMaterial.ProfileBreadthE, tieMaterial.ProfileBreadthF, tieMaterial.ProfileLip, bracketColor);

                //ModelPlane.RotateOnAxis(tiePlanes, new ModelPoint(tieX, tieY, 0.0), ModelAxis.Z, 180.0);

            // STEP 4: Rotate result planes depending on frame open-face direction
                if (this.OpenFaceDirection == ModelAxisDirection.Left)
                {
                    ModelPlane.RotateOnAxis(result, new ModelPoint(tieX, 0.0, 0.0), ModelAxis.Y, 180.0);
                }

            // RETURN: Apex Tie Planes
            return result;
        }


        public override void AppendModelPlanesForOrtho(ModelPlaneCollection planes, DrawingController drawingController)
        {
            #region DISCARDS
                //double offsetX = this.Offset + (Building.FramingProfileBreadth / 2);
                //DrawingLayer layer = drawingController.DrawingLayers["building"];

                //ModelPlane[] rafterPlanes;
                //ModelPoint origin;
                //ModelPoint rotateCenter;

                //Color colorBracket = Color.FromRgb(0xC6, 0xC6, 0xC6);


                //double profileDepth = Building.RafterProfileDepth;
                //double profileBreadth = Building.RafterProfileBreadth;
                //double profileLip = Building.RafterProfileLip;

                //double rafterLength = Building.RafterLength;
                //double rafterZOffset = Building.RafterZOffset;

                //double roofPitch = Building.RoofPitchDegrees;
                //double rafterTopYAtColumn = Building.RafterTopYAtColumn;
                //double rafterTopYAtApex = Building.RafterTopYAtApex;

                // STEP 3: Append Front Rafter
                //origin = new ModelPoint(offsetX, rafterTopYAtColumn - (profileDepth / 2), rafterZOffset);
                //rotateCenter = new ModelPoint(origin.X, rafterTopYAtColumn, origin.Z);

                //rafterPlanes = ModelShapes.BuildCSection(this, layer, origin, rafterLength, profileDepth, profileBreadth, profileLip, Colors.LightGray);

                //if (OpenFaceDirection == ModelAxisDirection.Left)
                //    ModelPlane.Rotate(rafterPlanes, origin, 180, 0, 180);
                //else
                //    ModelPlane.Rotate(rafterPlanes, origin, 0, 0, 180);

                //ModelPlane.Rotate(rafterPlanes, rotateCenter, 0, 0, -roofPitch);

                //planes.Add(rafterPlanes);

            // STEP 4: Append Rear Rafter

                //origin.Z = -origin.Z;
                //rotateCenter = new ModelPoint(origin.X, rafterTopYAtColumn, origin.Z);

                //rafterPlanes = ModelShapes.BuildCSection(this, layer, origin, rafterLength, profileDepth, profileBreadth, profileLip, Colors.LightGray);

                //if (OpenFaceDirection == ModelAxisDirection.Left)
                //    ModelPlane.Rotate(rafterPlanes, origin, 180, 0, 0);

                //ModelPlane.Rotate(rafterPlanes, rotateCenter, 0, 0, roofPitch);

                //planes.Add(rafterPlanes);


            // STEP 5: Calculate apex height

                // STEP 6: Create Apex Bracket
                //ModelPlane[] apexBracketPlanes = ModelShapes.BuildApexBracket(this, layer, new ModelPoint(offsetX, rafterTopYAtApex, 0), roofPitch, OpenFaceDirection, profileDepth, profileBreadth, colorBracket);

                //// STEP 7: Create Knee Brackets
                //// Front Bracket
                //if (_frontSupport is Column)
                //{
                //    ModelPlane[] bracket = ModelShapes.BuildKneeBracket(
                //        this, layer,
                //        new ModelPoint(
                //            origin.X, rafterTopYAtColumn, rafterZOffset
                //        ),
                //        roofPitch,
                //        Building.Height,
                //        OpenFaceDirection, ModelAxisDirection.Front,
                //        profileDepth, profileBreadth, colorBracket);

                //    planes.Add(bracket);

                //}

                //// Rear Bracket
                //if (_rearSupport is Column)
                //{
                //    ModelPlane[] bracket = ModelShapes.BuildKneeBracket(
                //        this, layer,
                //        new ModelPoint(
                //            origin.X, rafterTopYAtColumn, -rafterZOffset
                //        ),
                //        roofPitch,
                //        Building.Height,
                //        OpenFaceDirection, ModelAxisDirection.Rear,
                //        profileDepth, profileBreadth, colorBracket);

                //    planes.Add(bracket);
                //}

                //// STEP 8: Create Apex Tie
                //if (this.IsApexTieFitted)
                //{
                //    ZSectionSteel tieMaterial = this.Building.ApexTieMaterial;

                //    double tieZ = this.ApexTieLength / 2.0;
                //    double tieY = this.Building.GetHeightAtRafterBottom(tieZ) + (tieMaterial.ProfileDepth / 2.0) - 1.0;


                //    double tieX = (this.OpenFaceDirection == ModelAxisDirection.Right)
                //                      ? this.LeftXCoordinate - 2.0
                //                      : this.RightXCoordinate + 2.0;


                //    var tiePlanes = ModelShapes.BuildZSection(
                //        this,
                //        layer,
                //        new ModelPoint(tieX, tieY, -tieZ), tieZ * 2.0, tieMaterial.ProfileDepth,
                //        tieMaterial.ProfileBreadthE, tieMaterial.ProfileBreadthF, tieMaterial.ProfileLip, colorBracket);

                //    //ModelPlane.RotateOnAxis(tiePlanes, new ModelPoint(tieX, tieY, 0.0), ModelAxis.Z, 180.0);

                //    if (this.OpenFaceDirection == ModelAxisDirection.Left)
                //    {
                //        ModelPlane.RotateOnAxis(tiePlanes, new ModelPoint(tieX, 0.0, 0.0), ModelAxis.Y, 180.0);
                //    }

                //    planes.Add(tiePlanes);
                //}

            #endregion // DISCARDS

            // STEP 1: Initialise Variables
                DrawingLayer layer = drawingController.DrawingLayers["building"];

            // STEP 2: Append Rafters
                planes.Add(this.GetRafterPlanes(ModelAxisDirection.Front, layer));
                planes.Add(this.GetRafterPlanes(ModelAxisDirection.Rear, layer));

            // STEP 4: Append Apex Bracket
                planes.Add(this.GetApexBracketPlanes(layer));

            // STEP 5: Append Knee Brackets
                planes.Add(this.GetKneeBracketPlanes(ModelAxisDirection.Front, layer));
                planes.Add(this.GetKneeBracketPlanes(ModelAxisDirection.Rear, layer));

            // STEP 8: Create Apex Tie
                planes.Add(this.GetApexTiePlanes(layer));

        }

        public override void AppendModelPlanesForPlan(ModelPlaneCollection planes, DrawingController drawingController)
        {
            // Nothing to do here
        }

        #endregion



        #region IGridlineCoordinateSource interface

        public double GetCoordinate(Gridline gridline)
        {
            if (gridline == GridlineX)
                return CenterXCoordinate;

            throw new Exception("Requested gridline not found, no coordinate can be found via IGridlineCoordinateSource");
        }

        public PropertySetResult SetCoordinate(Gridline gridline, double coordinate, PropertySetArgs propertySetArgs)
        {
            PropertySetResult propSetResult;

            if (gridline == GridlineX)
                propSetResult = SetSimplePropertyValue(EntityType.PROPNAME_Offset, CoordinateSourceToPropertyValue(gridline, coordinate), propertySetArgs);
            else
                throw new Exception("Requested gridline not found, no coordinate can be found via IGridlineCoordinateSource");

            return propSetResult;
        }

        public double CoordinateSourceToCoordinate(Gridline gridline, double propertyValue)
        {
            if (gridline == this.GridlineX)
                return propertyValue + Building.FramingProfileBreadth / 2;

            // Default
            return propertyValue;
        }

        public double CoordinateSourceToPropertyValue(Gridline gridline, double coordinate)
        {
            if (gridline == GridlineX)
                return coordinate - Building.FramingProfileBreadth / 2;

            // Default
            return coordinate;
        }




        //TODO: Find a way to prevent new gridlines being created and addded if an exisiting one is already in place (mostly due to loading exisiting design)
        protected override void InitializeComponentSourceGridlines(Grid grid)
        {
            base.InitializeComponentSourceGridlines(grid);

            //TODO: YZ: How to take into consideration there may already be a gridline on the exact coordinate 
            //          we are creating the new PortalFrame?

                // Check to see if we already have a gridline reference (which is possible if we're loading 
                // data from storage rather than creating a new object)
                Gridline gridline = this.GridlineX;

                if (gridline == null)
                {
                    // STEP 1: Create a gridline to align this portal frame (and all linked components) to. 
                    //         If we are not the first portal frame then the gridline will be relative to the 
                    //         previous gridline.
                        gridline = new BoundGridline(
                            this.Environment.Root, 
                            ModelAxis.X,
                            (Index == 0) ? GridlinePositionMode.Fixed : GridlinePositionMode.Absolute, 
                            null, 
                            this
                        );

                    // STEP 2: Link the gridline to this entity (using CMF property setter in order to 
                    //         maintain reference tracking)
                        this.SetSimplePropertyValue(EntityType.PROPNAME_GridlineX, gridline, PropertySetArgs.BypassValidation | PropertySetArgs.SystemSpecifiedValue | PropertySetArgs.SuppressChangeNotifications);

                    // STEP 3: Register gridline in Grid
                    grid.RegisterGridline(gridline);
                }
                ((BoundGridline)GridlineX).CoordinateSourceWatchedProperty = EntityType.PROPNAME_Offset;


            // STEP 4: Re-evaluate gridline relative source
                ConfigureGridlineX(this);
                //evaluateGridlineX();

            // STEP 5: Re-evaluate building "end" dimension locks
            //evaluateBuildingRightEndDim();
        }


        //public void ConfigureGridlineX()
        //{
        //    ConfigureGridlineX(this, false);
        //}


        private static void ConfigureGridlineX(PortalFrame target)
        {
            var building = target.Building;
            var grid = building.Grid;

            if (target.IsFirstFrame)
            {
                // OPTION 1: Frame is left most frame (fixed position)

                    // Lock dimension between building. left edge and first frame's gridline
                        DimensionBase leftEndDim = grid.GetDimensionInstance(building.GridlineLeft, target.GridlineX, DimensionEndType.Fixed, DimensionEndType.Fixed, null);
                        grid.SetDimensionLocked(leftEndDim, true, PropertySetArgs.SystemSpecifiedValue);

                    // Set gridline to use fixed positioning
                        target.GridlineX.SetSimplePropertyValue(Gridline.EntityType.PROPNAME_PositionMode, (int) GridlinePositionMode.Fixed, PropertySetArgs.SystemSpecifiedValue | PropertySetArgs.BypassValidation);

                    // The only ways to have a new Frame 0 are: if this is the first frame in the shed 
                    // (in which case there will be no right neighbour) - or if the frame has been 
                    // inserted "ahead" of a frame that was previously frame 0.

                    // An existing right neighbour means that the neighbour was formerly 
                    // frame 0. Undo frame0 configuration on that frame:
                        var rightNeighbour = target.RightNeighbourFrame;
                        if (rightNeighbour != null)
                        {
                            // Unlock dimension to building edge
                            leftEndDim = grid.GetDimensionInstance(building.GridlineLeft, rightNeighbour.GridlineX, DimensionEndType.Fixed, DimensionEndType.Fixed, null);
                            grid.SetDimensionLocked(leftEndDim, false, PropertySetArgs.SystemSpecifiedValue);

                            // RECURSE: Refresh right neighbour configuration
                            ConfigureGridlineX(rightNeighbour);
                        }
            }
            else if (target.IsLastFrame)
            {
                // OPTION 2: Frame is right most frame (absolute position, moves with right end of shed)

                    // Lock dimension between last frame's gridline and building right edge
                        DimensionBase rightEndDim = grid.GetDimensionInstance(target.GridlineX, building.GridlineRight, DimensionEndType.Fixed, DimensionEndType.Fixed, null);
                        grid.SetDimensionLocked(rightEndDim, true, PropertySetArgs.SystemSpecifiedValue);

                    // Set gridline to use absolute positioning
                        target.GridlineX.SetSimplePropertyValue(Gridline.EntityType.PROPNAME_PositionMode, (int)GridlinePositionMode.Absolute, PropertySetArgs.SystemSpecifiedValue | PropertySetArgs.BypassValidation);
                        target.GridlineX.SetSimplePropertyValue(Gridline.EntityType.PROPNAME_RelativeSource, (Gridline)null, PropertySetArgs.SystemSpecifiedValue | PropertySetArgs.BypassValidation);

                        // Set gridline to use relative positioning
                        //target.GridlineX.SetSimplePropertyValue(Gridline.EntityType.PROPNAME_RelativeSource, target.LeftNeighbourFrame.GridlineX, PropertySetArgs.SystemSpecifiedValue | PropertySetArgs.BypassValidation);
                        //target.GridlineX.SetSimplePropertyValue(Gridline.EntityType.PROPNAME_PositionMode, (int)GridlinePositionMode.Relative, PropertySetArgs.SystemSpecifiedValue | PropertySetArgs.BypassValidation);


                    // An existing left neighbour means that this frame was appended 
                    // to the right end of the shed. Undo LastFrame configuration on 
                    // that frame:
                        var leftNeighbour = target.LeftNeighbourFrame;
                        if (leftNeighbour != null && !leftNeighbour.IsFirstFrame)
                        {
                            // Unlock dimension to building edge
                            rightEndDim = grid.GetDimensionInstance(leftNeighbour.GridlineX, building.GridlineRight, DimensionEndType.Fixed, DimensionEndType.Fixed, null);
                            grid.SetDimensionLocked(rightEndDim, false, PropertySetArgs.SystemSpecifiedValue);

                            // RECURSE: Refresh left neighbour configuration (set gridline to relative)
                            ConfigureGridlineX(leftNeighbour);
                        }
            }
            else
            {
                // OPTION 3: Frame is middle frame in a shed with 3 or more frames (relative position to left neighbour)

                // Set gridline to use absolute positioning
                    target.GridlineX.SetSimplePropertyValue(Gridline.EntityType.PROPNAME_PositionMode, (int)GridlinePositionMode.Absolute, PropertySetArgs.SystemSpecifiedValue | PropertySetArgs.BypassValidation);
                    target.GridlineX.SetSimplePropertyValue(Gridline.EntityType.PROPNAME_RelativeSource, (Gridline)null, PropertySetArgs.SystemSpecifiedValue | PropertySetArgs.BypassValidation);

                    // Set up relative relationship between this (middle) frame and it's left neighbour
                    // Set gridline to use relative positioning
                        //target.GridlineX.SetSimplePropertyValue(Gridline.EntityType.PROPNAME_RelativeSource, target.LeftNeighbourFrame.GridlineX, PropertySetArgs.SystemSpecifiedValue | PropertySetArgs.BypassValidation);
                        //target.GridlineX.SetSimplePropertyValue(Gridline.EntityType.PROPNAME_PositionMode, (int)GridlinePositionMode.Relative, PropertySetArgs.SystemSpecifiedValue | PropertySetArgs.BypassValidation);

                        //var rightNeighbour = target.RightNeighbourFrame;
                        //if (rightNeighbour != null && !rightNeighbour.IsLastFrame)
                        //{
                        //    ConfigureGridlineX(rightNeighbour);
                        //}
            }
        }



        private void evaluateGridlineX()
        {
            OrderedChildEntityPropertyValue collection = Building.Grid.GridlinesX;

            bool shedHasAtLeastTwoPortalFrames = (Building.Frames.Count >= 2);
            if (shedHasAtLeastTwoPortalFrames && Index == 0)
            {
                //The second portal frame from the left used to be the first (left most one), and it's Gridline was 
                //set to be "Fixed", so we need to change that so it is now relative to the (new) one left of it.
                Gridline prevLeftMostPoralFrameGridlineX = (Building.Frames[1] as PortalFrame).GridlineX;
                prevLeftMostPoralFrameGridlineX.SetSimplePropertyValue(Gridline.EntityType.PROPNAME_PositionMode, (int)GridlinePositionMode.Relative, PropertySetArgs.SystemSpecifiedValue);
                prevLeftMostPoralFrameGridlineX.RelativeSource = GridlineX;

                //Remove the previous "Leftend locked dim"
                String dimName = Grid.GetDimensionName(Building.GridlineLeft, prevLeftMostPoralFrameGridlineX);
                Building.Grid.SetGridDimensionLocked(dimName, false, PropertySetArgs.SystemSpecifiedValue);
            }
            else if (Index < Building.Frames.Count - 1) //The one immidiately to the right should use our GridlineX as relative source
            {
                this.RightNeighbourFrame.GridlineX.RelativeSource = GridlineX;
            }

            if (Index == 0)
            {
                //Add the new one
                DimensionBase leftEndDim = Building.Grid.GetDimensionInstance(Building.GridlineLeft, GridlineX, DimensionEndType.Fixed, DimensionEndType.Fixed, null);
                Building.Grid.SetDimensionLocked(leftEndDim, true, PropertySetArgs.SystemSpecifiedValue);
            }
        }

        private void evaluateBuildingRightEndDim()
        {
            bool shedHasAtLeastTwoPortalFrames = (Building.Frames.Count >= 2);

            //Estabilish the Dimension between last portal frame gridline and shed right grid line
            if (shedHasAtLeastTwoPortalFrames && Index == Building.Frames.Count - 1)
            {
                if (Building.Frames.Count > 2) //Shed has more than 2 PortalFrames, remove the old "RightEnd locked dim"
                {
                    Gridline prevRightMostPoralFrameGridlineX = (Building.Frames[Building.Frames.Count - 2] as PortalFrame).GridlineX;
                    String dimName = Grid.GetDimensionName(prevRightMostPoralFrameGridlineX, Building.GridlineRight);
                    Building.Grid.SetGridDimensionLocked(dimName, false, PropertySetArgs.SystemSpecifiedValue);
                }

                //Add the new "RightEnd locked dim"
                DimensionBase rightEndDim = Building.Grid.GetDimensionInstance(GridlineX, Building.GridlineRight, DimensionEndType.Fixed, DimensionEndType.Fixed, null);
                Building.Grid.SetDimensionLocked(rightEndDim, true, PropertySetArgs.SystemSpecifiedValue);
            }
        }

        //This needs to be called when we have the ability to remove a gridline! 
        //This must be executed BEFORE removing the portalframe in question from collection.
        private void updateGridlineXUponRemoval()
        {
            //PropertySetArgs args = PropertySetArgs.SystemSpecifiedValue | PropertySetArgs.BypassValidation | PropertySetArgs.SuppressChangeNotifications;
            if (Index == 0) // I don;t even think a shed with just a single portal frame is possible but we cover for all eventuality.
            {
                if (this.RightNeighbourFrame != null)
                {
                    this.RightNeighbourFrame.GridlineX.RelativeSource = null;
                    //this.RightNeighbourFrame.GridlineX.SetSimplePropertyValue(Gridline.PROP_RelativeSource, null as PropertyValue, args);
                    this.RightNeighbourFrame.GridlineX.PositionMode = GridlinePositionMode.Fixed;
                }
            }
            else if (Index < Building.Frames.Count - 1)
            {
                this.RightNeighbourFrame.GridlineX.RelativeSource = this.LeftNeighbourFrame.GridlineX;
            }

            //TODO: TEST this out when we can properly test it.
            //Estabilish the Dimension between last portal frame gridline and shed right grid line
            bool shedHasAtLeastTwoPortalFrames = (Building.Frames.Count >= 2);
            if (shedHasAtLeastTwoPortalFrames && Index == Building.Frames.Count - 1)
            {
                Gridline prevRightMostPoralFrameGridlineX = (Building.Frames[Building.Frames.Count - 2] as PortalFrame).GridlineX;
                DimensionBase rightEndDim = Building.Grid.GetDimensionInstance(prevRightMostPoralFrameGridlineX, Building.GridlineRight, DimensionEndType.Fixed, DimensionEndType.Fixed, null);
                Building.Grid.SetDimensionLocked(rightEndDim, true, PropertySetArgs.SystemSpecifiedValue);
            }
        }                

        #endregion



        #region Dimensioning Methods

        public override string[] GetAvailableDimensionNames()
        {
            return new string[] { "BayLeft" , "FrameWidth" };
        }

        public override bool IsGridDimensionLocked(string name)
        {
            return Building.Grid.IsDimensionLocked(GetDimensionInstance(name, null));
        }

        public override void SetGridDimensionLocked(string name, bool locked, PropertySetArgs propSetArgs)
        {
            SetDimensionLocked(GetDimensionInstance(name, null), locked, propSetArgs);
        }

        public override DimensionBase GetDimensionInstance(string name, DrawingController controller)
        {
            DimensionBase dim;
            switch (name.ToLower())
            {
                case "bayleft":
                    {
                        if (_index == 0)
                            return null;

                        DimensionEndType end1Type = DimensionEndType.Movable;
                        DimensionEndType end2Type = DimensionEndType.Movable;

                        //if (Index == 1)
                        //    end1Type = DimensionEndType.Fixed;
                        //else if(Index == Building.Frames.Count - 1)
                        //    end2Type = DimensionEndType.Fixed;

                        PortalFrame prevFrame = (PortalFrame)Building.Frames[Index - 1];
                        dim = Building.Grid.GetDimensionInstance(prevFrame.GridlineX, GridlineX, end1Type, end2Type, controller) as GridDimension;
                        dim.SizingMode = DimensionSizingMode.FullyFlexible;
                        dim.End1Offset = Building.FramingProfileBreadth / 2;
                        dim.End2Offset = -(Building.FramingProfileBreadth / 2);
                        dim.LengthMinimum = Building.Validator.GetMinimumBaySize(Building.Length, Building.Width, Building.Height);
                        dim.LengthMaximum = Building.Validator.GetMaximumBaySize(Building.Length, Building.Width, Building.Height) - Building.FramingProfileBreadth;
                        dim.LinkedComponent = this;     // Set linked component to this portal frame. Dimension Source will remain as the Grid however.

                        // Ensure that length changes favour left end of bay in last bay
                        ((GridDimension)dim).LengthDistribution = this.IsLastFrame ? 1 : 0;

                        return dim;
                    }

                case "framewidth":
                    {
                        DimensionEndType end1Type = DimensionEndType.Fixed;
                        DimensionEndType end2Type = DimensionEndType.Fixed;

                        //PortalFrame prevFrame = (PortalFrame)Building.Frames[Index - 1];
                        dim = Building.Grid.GetDimensionInstance(GridlineX, GridlineX, end1Type, end2Type, null) as GridDimension;
                        dim.IsInteractive = false;
                        dim.End1Offset = -Building.FramingProfileBreadth / 2;
                        dim.End2Offset = Building.FramingProfileBreadth / 2;
                        dim.LinkedComponent = this;     // Set linked component to this portal frame. Dimension Source will remain as the Grid however.

                        return dim;
                    }

                default:
                    throw new ArgumentException(String.Format("No such dimension name '{0}'", name), "name");

            }
        }

        public override string[] GetLinkedDimensionIds(string name)
        {
            return base.GetLinkedDimensionIds(name);
        }

        public override void AppendDimensions(Dimensioner dimensioner, DimensionBuildEventArgs e)
        {
            dimensioner.DimensionPortalFrame(this, e);
        }

        #endregion



        #region Validation

        public override void Validate(Validator Validator, ValidationMessageCollection Messages)
        {
            Validator.ValidatePortalFrame(this, Messages);
        }

        #endregion



        #region IMullionParent methods

        public Gridline MullionsGridlineX
        {
            get
            {
                return this.GridlineX;    
            }
        }


        public double GetMullionTopCoordinateAt(double zCoordinate)
        {
            return this.Building.GetMullionTopCoordinateAt(zCoordinate);
        }

        #endregion



        #region CMF Methods

        protected override OperationResult DoInitializeNew(CMFObjectInitArgs args)
        {
			// STEP 1: Delegate to base functionality and ABORT if unsuccessful
				var result = base.DoInitializeNew(args);
				if (!result.IsSuccess())
					return result;

			// STEP 2: Perform class-specific initialisation
                // 2a) Create support objects as Columns (default)
                    this.SetColumnIsRemoved(ModelAxisDirection.Front, false, raisePropertyChangeEvent: false, forceSupportSet: true);
                    this.SetColumnIsRemoved(ModelAxisDirection.Rear, false, raisePropertyChangeEvent: false, forceSupportSet: true);

                // 2b) Mullions
                    _mullions = new OrderedChildEntityPropertyValue(this, Class.GetProperty(EntityType.PROPNAME_Mullions));

			// RETURN: Union of base result and this result
			return result | OperationResult.DataChanged;

        }

        protected override bool DoTryGetClrPropertyValue(string clrPropertyName, out object value)
        {
            switch (clrPropertyName)
            {
                case "WallAlignment":
                    value = this.WallAlignment;
                    return true;

                case "FrontSupport":
                    value = this.FrontSupport;
                    return true;

                case "RearSupport":
                    value = this.RearSupport;
                    return true;

                case "RearColumnIsRemoved":
                    value = this.RearColumnIsRemoved;
                    return true;

                case "FrontColumnIsRemoved":
                    value = this.FrontColumnIsRemoved;
                    return true;

                case "FrontAwningFrame":
                    value = this.FrontAwningFrame;
                    return true;

                case "RearAwningFrame":
                    value = this.RearAwningFrame;
                    return true;

                case "Index":
                    value = this.Index;
                    return true;

                case "Offset":
                    value = this.Offset;
                    return true;

                case "Mullions":
                    value = this.Mullions;
                    return true;

                case "OpenFaceDirection":
                    value = this.OpenFaceDirection;
                    return true;

                case "GridlineX":
                    value = this.GridlineX;
                    return true;

                case "IsApexTieFitted":
                    value = this.IsApexTieFitted;
                    return true;

                case "IsKBraceFitted":
                    value = this.IsKBraceFitted;
                    return true;

                default:
                    return base.DoTryGetClrPropertyValue(clrPropertyName, out value);
            }
        }

        protected override bool DoTrySetClrPropertyValue(string clrPropertyName, object value)
        {
            switch (clrPropertyName)
            {
                case "WallAlignment":
                    this._wallAlignment = (WallAlignment)value;
                    return true;

                case "FrontSupport":
                    this.FrontSupport = (PortalFrameSupport)value;
                    return true;

                case "RearSupport":
                    this.RearSupport = (PortalFrameSupport)value;
                    return true;

                case "RearColumnIsRemoved":
                    this.SetColumnIsRemoved(ModelAxisDirection.Rear, Converters.ToBool(value), raisePropertyChangeEvent: false, forceSupportSet: false);
                    return true;

                case "FrontColumnIsRemoved":
                    this.SetColumnIsRemoved(ModelAxisDirection.Front, Converters.ToBool(value), raisePropertyChangeEvent: false, forceSupportSet: false);
                    return true;

                case "FrontAwningFrame":
                    this.FrontAwningFrame = (AwningFrame)value;
                    return true;

                case "RearAwningFrame":
                    this.RearAwningFrame = (AwningFrame)value;
                    return true;

                case "Index":
                    this.Index = Converters.ToInt32(value);
                    return true;

                case "Offset":
                    this._offset = Converters.ToDouble(value);
                    return true;

                case "Mullions":
                    if (!this.IsReading)
                        throw new Exception("Read only");

                    this.Mullions = (OrderedChildEntityPropertyValue)value;
                    return true;

                case "OpenFaceDirection":
                    this.OpenFaceDirection = (ModelAxisDirection)value;
                    return true;

                case "GridlineX":
                    this.GridlineX = (Gridline)value;
                    return true;

                case "IsApexTieFitted":
                    this.IsApexTieFitted = (bool) value;
                    return true;

                case "IsKBraceFitted":
                    this.IsKBraceFitted = (bool)value;
                    return true;

                default:
                    return base.DoTrySetClrPropertyValue(clrPropertyName, value);
            }
        }

        #endregion



        #region CMFType Implementation

        public new class EntityType : EntityTypeBase
        {
            #region CMF Constants

            public static readonly Guid CMF_CLASSID = new Guid("AE3DF398-C6A1-4E04-A836-D2071C847AD9");
            public static readonly Guid CMF_SCHEMAID = new Guid("9AB176DA-1652-446D-9236-FD19C98013A2");

            public const string CMF_CLASSNAME = "PortalFrame"; //"DimensionedComponent.PortalFrame"

            public const string PROPNAME_Index = "PortalFrame.Index";
            public const string PROPNAME_WallAlignment = "PortalFrame.WallAlignment";
            public const string PROPNAME_FrontSupport = "PortalFrame.FrontSupport";
            public const string PROPNAME_RearSupport = "PortalFrame.RearSupport";
            public const string PROPNAME_FrontColumnIsRemoved = "PortalFrame.FrontColumnIsRemoved";
            public const string PROPNAME_RearColumnIsRemoved = "PortalFrame.RearColumnIsRemoved";
            public const string PROPNAME_FrontAwningFrame = "PortalFrame.FrontAwningFrame";
            public const string PROPNAME_RearAwningFrame = "PortalFrame.RearAwningFrame";
            public const string PROPNAME_Mullions = "PortalFrame.Mullions";
            public const string PROPNAME_OpenFaceDirection = "PortalFrame.OpenFaceDirection";
            public const string PROPNAME_Offset = "PortalFrame.Offset";
            public const string PROPNAME_GridlineX = "PortalFrame.GridlineX";
            public const string PROPNAME_IsApexTieFitted = "PortalFrame.IsApexTieFitted";

            public const string PROPNAME_IsKBraceFitted = "PortalFrame.IsKBraceFitted";


            public static readonly Guid PROPID_Index = new Guid("59098A10-CF88-4723-9F9E-0AA7EDC33E1B");
            public static readonly Guid PROPID_WallAlignment = new Guid("D27795F7-F31F-41C7-A9BC-FE4A39D47827");
            public static readonly Guid PROPID_FrontSupport = new Guid("C0896B31-20C5-401F-9275-39D72B99253A");
            public static readonly Guid PROPID_RearSupport = new Guid("D4053D44-C19C-46B3-BC66-6889E2B9D8BC");
            public static readonly Guid PROPID_FrontColumnIsRemoved = new Guid("DE1F71A8-1AED-4847-A78A-321DD3EFA0A2");
            public static readonly Guid PROPID_RearColumnIsRemoved = new Guid("7798D926-1E36-420F-BDBE-E00A39CD8626");
            public static readonly Guid PROPID_FrontAwningFrame = new Guid("C2E1ED07-6B70-4067-91FF-F0617495A84D");
            public static readonly Guid PROPID_RearAwningFrame = new Guid("134E2FE4-E42D-48C6-8848-4858C74C6E4E");
            public static readonly Guid PROPID_Mullions = new Guid("A6A5746B-07FD-4D3A-B91D-990A6C3EF788");
            public static readonly Guid PROPID_OpenFaceDirection = new Guid("235F52B6-6DE7-48C1-837C-21BB536DC786");
            public static readonly Guid PROPID_Offset = new Guid("59FB3347-0760-4520-BEFA-5E9531461926");
            public static readonly Guid PROPID_GridlineX = new Guid("FFD76468-4DAA-4527-A2A6-FC4B3774596E");
            public static readonly Guid PROPID_IsApexTieFitted = new Guid("C97893F5-1BEF-406D-BAE3-0F45FCAF9A34");

            public static readonly Guid PROPID_IsKBraceFitted = new Guid("3CB99EBE-6778-4F39-BD98-7C546C63E8D7");


            //virtual
            public const string PROPNAME_RearColumnCapType = "PortalFrame.RearColumnCapType";
            public const string PROPNAME_RearColumnCapFinish = "PortalFrame.RearColumnCapFinish";
            public const string PROPNAME_FrontColumnCapType = "PortalFrame.FrontColumnCapType";
            public const string PROPNAME_FrontColumnCapFinish = "PortalFrame.FrontColumnCapFinish";
            public static readonly Guid PROPID_RearColumnCapType = new Guid("20690212-EC19-4424-A629-C5A5C3B86E91");
            public static readonly Guid PROPID_RearColumnCapFinish = new Guid("285CC2B2-CBD0-45DC-A69E-CE7597EC7CE5");
            public static readonly Guid PROPID_FrontColumnCapType = new Guid("ACF1CA9F-61A5-4B57-B360-BB2762936A1C");
            public static readonly Guid PROPID_FrontColumnCapFinish = new Guid("8A605175-E69D-4672-BF6E-7523C0B6EEAE");

            #endregion


            public EntityType(CMFSystem system)
                : base(system)
            {
            }


			#region Virtual Properties Implementation
            protected override void DoRegisterVirtualProperties(Class entityClass)
            {
                var environment = entityClass.Environment;

                #region Front Column Properties

                entityClass.RegisterVirtualProperty(
                    new Property(environment)
                    {
                        Id = PROPID_FrontColumnIsRemoved,
                        Name = PROPNAME_FrontColumnIsRemoved,
                        Domain = environment.Root,
                        InitialState = ObjectInitState.Virtual,

                        Type = PropertyTypes.Simple,
                        ValueType = ValueTypes.Boolean,
                        Scope = PropertyScope.Entity,
                        StorageType = PropertyStorageType.CLRStorage,
                        ClrPropertyName = "FrontColumnIsRemoved"
                    }
                );

                entityClass.RegisterVirtualProperty(
                    new Property(environment)
                    {
                        Id = PROPID_FrontColumnCapType,
                        Name = PROPNAME_FrontColumnCapType,
                        Domain = environment.Root,
                        InitialState = ObjectInitState.Virtual,

                        Type = PropertyTypes.Simple,
                        ValueType = ValueTypes.Enum,
                        Scope = PropertyScope.Entity,
                        StorageType = PropertyStorageType.CLRStorage,
                        ClrPropertyName = "FrontColumnCapType"
                    }
                );

                entityClass.RegisterVirtualProperty(
                    new Property(environment)
                    {
                        Id = PROPID_FrontColumnCapFinish,
                        Name = PROPNAME_FrontColumnCapFinish,
                        Domain = environment.Root,
                        InitialState = ObjectInitState.Virtual,

                        Type = PropertyTypes.Simple,
                        ValueType = ValueTypes.EntityLink,
                        Scope = PropertyScope.Entity,
                        StorageType = PropertyStorageType.CLRStorage,
                        ClrPropertyName = "FrontColumnCapFinish"
                    }
                );

                #endregion // Front Column Properties


                #region Rear Column Properties

                entityClass.RegisterVirtualProperty(
                    new Property(environment)
                    {
                        Id = PROPID_RearColumnIsRemoved,
                        Name = PROPNAME_RearColumnIsRemoved,
                        Domain = environment.Root,
                        InitialState = ObjectInitState.Virtual,

                        Type = PropertyTypes.Simple,
                        ValueType = ValueTypes.Boolean,
                        Scope = PropertyScope.Entity,
                        StorageType = PropertyStorageType.CLRStorage,
                        ClrPropertyName = "RearColumnIsRemoved"
                    }
                );

                entityClass.RegisterVirtualProperty(
                    new Property(environment)
                    {
                        Id = PROPID_RearColumnCapType,
                        Name = PROPNAME_RearColumnCapType,
                        Domain = environment.Root,
                        InitialState = ObjectInitState.Virtual,

                        Type = PropertyTypes.Simple,
                        ValueType = ValueTypes.Enum,
                        Scope = PropertyScope.Entity,
                        StorageType = PropertyStorageType.CLRStorage,
                        ClrPropertyName = "RearColumnCapType"
                    }
                );

                entityClass.RegisterVirtualProperty(
                    new Property(environment)
                    {
                        Id = PROPID_RearColumnCapFinish,
                        Name = PROPNAME_RearColumnCapFinish,
                        Domain = environment.Root,
                        InitialState = ObjectInitState.Virtual,

                        Type = PropertyTypes.Simple,
                        ValueType = ValueTypes.EntityLink,
                        Scope = PropertyScope.Entity,
                        StorageType = PropertyStorageType.CLRStorage,
                        ClrPropertyName = "RearColumnCapFinish"
                    }
                );

                #endregion // Rear Column Properties

            }


            protected override void DoRegisterVirtualPropertiesSettings(Class entityClass)
            {
                var environment = entityClass.Environment;

                //TODO: Deprecate this lot?
                // TEMPORARY CODE: There is presently no way to store the CollectionIndexLinked... configuration 
                //                 in the database. This code will not be necessary once an 
                //                 OrderedChildEntityPropertySettings class is defined.

                // TODO: Remove this once CMF is updated
                Property mullionsProp = entityClass.Environment.Properties[PROPID_Mullions];
                //mullionsProp.Settings = SimplePropertySettings.InitNew(Environment.Root, "Mullions", "", false, false, false, false, false, null);
                mullionsProp.CollectionIndexLinkedPropertyName = Mullion.EntityType.PROPNAME_Index;
                mullionsProp.CollectionParentLinkedPropertyName = Component.EntityType.PROPNAME_Parent;


                #region Front Column Properties

                entityClass.GetProperty(PROPNAME_FrontColumnIsRemoved).Settings =
                    new SimplePropertySettings(environment, new EntityInitArgs(ObjectInitState.Virtual))
                    {
                        Domain = entityClass.Domain,
                        Title = "Front Column is Removed?",
                        Description = "Removes the front column from this portal frame, replacing it with a raking beam that spans two bays.",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsOptional = false,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        DisplaySuggestion = PropertyDisplaySuggestion.ComboBox
                    };

                entityClass.GetProperty(PROPNAME_FrontColumnCapType).Settings =
                    new SimplePropertySettings(environment, new EntityInitArgs(ObjectInitState.Virtual))
                    {
                        Domain = entityClass.Domain,
                        Title = "Front Column Cap Type",
                        Description = "Adds a decorative sheetmetal cap to the \"open\" face of the column, closing the face and creating a sealed rectangular column. Alternatively the column can be encased on all sides with Colorbond or Zincalume sheetmetal for an improved appearance.",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsOptional = false,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                        ValueSettings = new EnumValueSettings(environment, typeof(WallSupportCapType))
                    };

                entityClass.GetProperty(PROPNAME_FrontColumnCapFinish).Settings =
                    new SimplePropertySettings(environment, new EntityInitArgs(ObjectInitState.Virtual))
                    {
                        Domain = entityClass.Domain,
                        Title = "Front Column Cap Finish",
                        Description = "Specifies the type of finish to be used on the capped (or encased) column.",
                        IsUserVisible = true,
                        IsUserEditable = false,
                        IsOptional = false,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                        ValueSettings = new EntityValueSettings(environment)
                        {
                            InitialState = ObjectInitState.Virtual,
                            AllowedClassName = MetalFinish.EntityType.CMF_CLASSNAME
                        }
                    };

                #endregion // Front Column Properties


                #region Rear Column Properties

                entityClass.GetProperty(PROPNAME_RearColumnIsRemoved).Settings =
                    new SimplePropertySettings(environment, new EntityInitArgs(ObjectInitState.Virtual))
                    {
                        Domain = entityClass.Domain,
                        Title = "Rear Column is Removed?",
                        Description = "Removes the rear column from this portal frame, replacing it with a raking beam that spans two bays.",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsOptional = false,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        DisplaySuggestion = PropertyDisplaySuggestion.ComboBox
                    };

                entityClass.GetProperty(PROPNAME_RearColumnCapType).Settings =
                    new SimplePropertySettings(environment, new EntityInitArgs(ObjectInitState.Virtual))
                    {
                        Domain = entityClass.Domain,
                        Title = "Rear Column Cap Type",
                        Description = "Adds a decorative sheetmetal cap to the \"open\" face of the column, closing the face and creating a sealed rectangular column. Alternatively the column can be encased on all sides with Colorbond or Zincalume sheetmetal for an improved appearance.",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsOptional = false,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                        ValueSettings = new EnumValueSettings(environment, typeof(WallSupportCapType))
                    };

                entityClass.GetProperty(PROPNAME_RearColumnCapFinish).Settings =
                    new SimplePropertySettings(environment, new EntityInitArgs(ObjectInitState.Virtual))
                    {
                        Domain = entityClass.Domain,
                        Title = "Rear Column Cap Finish",
                        Description = "Specifies the type of finish to be used on the capped (or encased) column.",
                        IsUserVisible = true,
                        IsUserEditable = false,
                        IsOptional = false,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                        ValueSettings = new EntityValueSettings(environment)
                        {
                            InitialState = ObjectInitState.Virtual,
                            AllowedClassName = MetalFinish.EntityType.CMF_CLASSNAME
                        }
                    };

                #endregion // Rear Column Properties
            }
            #endregion // Virtual Properties Implementation




			protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
			{
                return new PortalFrame(environment, args);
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



        #region Public Methods

        public void SetAwningFrame(ModelAxisDirection awningOrientation, AwningFrame awningFrame)
        {
            switch (awningOrientation)
            {
                case ModelAxisDirection.Front:
                    this.FrontAwningFrame = awningFrame;
                    break;

                case ModelAxisDirection.Rear:
                    this.RearAwningFrame = awningFrame;
                    break;

                default:
                    throw new ArgumentException("Invalid awningOrientation specified. Can only be Front or Rear", "awningOrientation");
            }
        }

        public AwningFrame GetAwningFrame(ModelAxisDirection awningOrientation)
        {
            switch (awningOrientation)
            {
                case ModelAxisDirection.Front:
                    return FrontAwningFrame;

                case ModelAxisDirection.Rear:
                    return RearAwningFrame;

                default:
                    throw new ArgumentException("Invalid awningOrientation specified. Can only be Front or Rear", "awningOrientation");
            }
        }

        /// <summary>
        /// Returns TRUE if this portal frame is at the LEFT end of an awning on the specified 
        /// side of the shed (i.e. an awning frame extending from this portal frame is the end 
        /// support of the awning).
        /// </summary>
        /// <param name="awningOrientation">Specify FRONT or REAR only</param>
        /// <returns></returns>
        public bool IsLeftPortalFrameOfAwning(ModelAxisDirection awningOrientation)
        {
            AwningFrame awningFrame = GetAwningFrame(awningOrientation);
            return (awningFrame != null) ? (awningFrame.ParentAwning.LeftFrameIndex == Index) : false;
        }


        /// <summary>
        /// Returns TRUE if this portal frame is at the RIGHT end of an awning on the specified 
        /// side of the shed (i.e. an awning frame extending from this portal frame is the end 
        /// support of the awning).
        /// </summary>
        /// <param name="awningOrientation">Specify FRONT or REAR only</param>
        /// <returns></returns>
        public bool IsRightPortalFrameOfAwning(ModelAxisDirection awningOrientation)
        {
            AwningFrame awningFrame = GetAwningFrame(awningOrientation);
            return (awningFrame != null) ? (awningFrame.ParentAwning.RightFrameIndex == Index) : false;
        }


        /// <summary>
        /// Returns TRUE if this is the left-most frame in the building
        /// </summary>
        public bool IsFirstFrame
        {
            get { return (Index == 0); }
        }


        /// <summary>
        /// Returns TRUE if this is the right-most frame in the building
        /// </summary>
        public bool IsLastFrame
        {
            get
            {
                Building bld = this.Building;
                if (bld == null)
                    throw new InvalidOperationException("Could not get a reference to the parent building");

                return (this.Index == (bld.Frames.Count - 1));
            }
        }


        /// <summary>
        /// Returns a reference to the awning that is attached to the front, or rear end of 
        /// this portal frame.
        /// </summary>
        /// <param name="awningOrientation"></param>
        /// <returns></returns>
        public Awning GetAwning(ModelAxisDirection awningOrientation)
        {
            AwningFrame awningFrame = GetAwningFrame(awningOrientation);
            return (awningFrame != null) ? awningFrame.ParentAwning : null;
        }

        /// <summary>
        /// Returns a reference to the awning that should be considered the parent of any 
        /// awning frame attached to the specified end of this portal frame (based on a set 
        /// of rules about which awning should be considered the parent when two awnings join). 
        /// 
        /// This does not necessarily reflect the current parent awning of the awning frame 
        /// (if there is an awning frame).
        /// </summary>
        /// <param name="awningOrientation"></param>
        /// <returns></returns>
        public Awning FindParentAwningForAwningFrame(ModelAxisDirection awningOrientation)
        {
            // STEP 1: Initialise Variables

                int frameIndex = this.Index;

                List<Awning> awningCandidates = new List<Awning>(3);
                Awning returnValue = null;


            // STEP 2: Iterate over the list of awnings, looking for an awning on the 
            //         specified side of the shed, which passes by this frame
                foreach (Awning awning in Building.Awnings.GetValuesEntitiesAs<Awning>())
                {
                    if (awning.Orientation == awningOrientation)
                    {
                        if ((awning.LeftFrameIndex <= frameIndex) && (awning.RightFrameIndex >= frameIndex))
                        {
                            // We have found an awning that "passes" the frame. In the event that there 
                            // are multiple awnings that "pass" the frame (as is the case when two awnings 
                            // "join" at the frame), then the widest awning should be considered the 
                            // "owner" of the awning frame.

                            
                            if (returnValue == null)
                            {
                                // This is the first awning we have found
                                returnValue = awning;
                            }
                            else if (returnValue.GetType() == awning.GetType())
                            {
                                // We have previously found an awning. Check to see if this awning is 
                                // wider and if it is, then we'll return it.
                                if (awning.Width > returnValue.Width) {
                                    returnValue = awning;
                                }
                                else if (awning.Width == returnValue.Width)
                                {
                                    // equals length + height, the awning that extends the furthest right always 
                                    // gets to be the awning frame's awningParent. (simply to add a predictable 
                                    // order to otherwise equal awnings).
                                    if (awning.RightFrameIndex > returnValue.RightFrameIndex)
                                        returnValue = awning;
                                }

                            }
                            else
                            {
                                // ERROR - two awnings of different types are meeting at a portal frame

                                // TO CONSIDER: The shed is in an invalid state here. Should we return 
                                // a value? or return null?
                            }
                        }
                    }
                }


            // RETURN: The widest awning that "passes" this portal frame on the specified 
            // (front / rear) side.
            return returnValue;

        }

        /// <summary>
        /// Creates a new awning frame (attached to this portal frame) for 
        /// the specified awning.
        /// </summary>
        /// <param name="parentAwning">A reference to the parent awning (which must be positioned across this portal frame)</param>
        public void AddNewAwningFrame(Awning parentAwning)
        {
            // STEP 1: Check input / state
                // 1a) Ensure that parentAwning is supplied
                if (parentAwning == null)
                    throw new ArgumentException("parentAwning must contain a reference to a valid awning");

                // 1b) Ensure that parent awning is actually positioned across this portal frame
                int frameIndex = Index;
                if ((parentAwning.LeftFrameIndex > frameIndex) || (parentAwning.RightFrameIndex < frameIndex))
                    throw new ArgumentException("parentAwning must be positioned across this portal frame in order to create an attached awning frame");

                // 1c) Check for an existing awning frame on this portal frame
                AwningFrame awningFrameExisting = GetAwningFrame(parentAwning.Orientation);
                if (awningFrameExisting != null)
                {
                    if (awningFrameExisting.ParentAwning == parentAwning)
                        return;     // The specified awning already has an awning frame attached. No need to do anything
                    else
                        throw new InvalidOperationException(String.Format("Cannot add awning frame (for awning {2}) to portal frame {1} because another awning's frame is currently attached", parentAwning.Name, this.Name));
                }

            // STEP 2: Instantiate Awning Frame
                AwningFrame newAwningFrame = parentAwning.NewAwningFrame();
                newAwningFrame.InitialState = ObjectInitState.New;

            // STEP 3: Initialise Awning Frame
                // 3a) Set parent awning reference
                newAwningFrame.ParentAwning = parentAwning;

                // 3b) Ensure awning frame is pointing in the right direction
                // TODO: This really should be set somewhere in a formatter, or some sort of 
                // Add event handler. This code is duplicated in a number of places.
                if (this.Index == parentAwning.LeftFrameIndex)
                    newAwningFrame.RafterOpenFaceDirection = ModelAxisDirection.Left;
                else if (this.Index == parentAwning.RightFrameIndex)
                    newAwningFrame.RafterOpenFaceDirection = ModelAxisDirection.Right;

                // 3c) Set column direction and Add 
                newAwningFrame.ColumnOpenFaceDirection = (parentAwning.Orientation == ModelAxisDirection.Front) ? ModelAxisDirection.Rear : ModelAxisDirection.Front;

            // STEP 4: Attach the Awning frame to the appropriate "slot"
                if (parentAwning.Orientation == ModelAxisDirection.Front)
                {
                    FrontAwningFrame = newAwningFrame;
                }
                else if (parentAwning.Orientation == ModelAxisDirection.Rear)
                {
                    RearAwningFrame = newAwningFrame;
                }
        }

        public void RemoveAwningFrame(ModelAxisDirection orientation)
        {
            object prevValue = null;
            if (orientation == ModelAxisDirection.Front)
            {
                //FrontAwningFrame.SetSimplePropertyValue(PROP_Parent, null as PropertyValue, PropertySetArgs.SystemSpecifiedValue);
                prevValue = FrontAwningFrame.Parent;
                FrontAwningFrame.Parent = null;
                FrontAwningFrame = null;
            }
            else if (orientation == ModelAxisDirection.Rear)
            {
                //RearAwningFrame.SetSimplePropertyValue(PROP_Parent, null as PropertyValue, PropertySetArgs.SystemSpecifiedValue);
                prevValue = RearAwningFrame.Parent;
                RearAwningFrame.Parent = null;
                RearAwningFrame = null;
            }

            //YingZ: What a hack! I have entered a new issue in Redmine to address this so we can set null as a SimplePropertyValue
            var property = GetProperty(Component.EntityType.PROPNAME_Parent);
            OnEntityPropertyChanged(new SimplePropertyChangedArgs(this, property, new SimplePropertyValue(this, property, prevValue), new SimplePropertyValue(this, property, null), EntityPropertyChangeType.ItemValueChanged, PropertySetArgs.SystemSpecifiedValue));
        }

        /// <summary>
        /// Gets a reference to the next awning left of (or on) this portal frame. Returns NULL if there are no awnings to the left
        /// </summary>
        /// <returns></returns>
        public Awning GetNextAwningLeft(ModelAxisDirection orientation)
        {

            Awning result = null;

            if (this.Index == 0)
                return null;

            foreach (Awning awning in Building.Awnings.GetValuesEntitiesAs<Awning>())
            {
                if (awning.Orientation == orientation && awning.Building != null)
                {
                    if (awning.RightFrameIndex <= this.Index)
                    {
                        if ((result == null) || (awning.RightFrameIndex > result.RightFrameIndex))
                        {
                            // Current awning is "closer" to the left of this awning
                            result = awning;
                        }
                    }
                }
            }

            return result;
        }

        /// <summary>
        /// Gets a reference to the next awning right of (or on) this portal frame. Returns NULL if there are no awnings to the right
        /// </summary>
        /// <returns></returns>
        public Awning GetNextAwningRight(ModelAxisDirection orientation)
        {
            Awning result = null;

            if (this.Index == Building.Frames.Count - 1)
                return null;

            foreach (Awning awning in Building.Awnings.GetValuesEntitiesAs<Awning>())
            {
                if (awning.Orientation == orientation && awning.Building != null)
                {
                    if (awning.LeftFrameIndex >= this.Index)
                    {
                        if ((result == null) || (awning.LeftFrameIndex < result.LeftFrameIndex))
                        {
                            // Current awning is "closer" to the right of this awning
                            result = awning;
                        }
                    }
                }
            }

            return result;
        }


        /// <summary>
        /// Gets the immediate neighbouring portal frame to the left, or right 
        /// of this frame.
        /// </summary>
        /// <param name="direction"></param>
        /// <returns></returns>
        public PortalFrame GetNeighborFrame(ModelAxisDirection direction)
        {
            if (direction.GetAxis() != ModelAxis.X)
                throw new ArgumentOutOfRangeException("direction", "direction may be Left or Right only");

            return this.GetNeighborFrame((int) direction.GetAxisIncrement());
        }

        /// <summary>
        /// Gets a neighbouring portal frame, a specified offset from this frame. The 
        /// immediate left neighbour would be at offset = -1 and the immediate right 
        /// neighbour would be at offset 1.
        /// </summary>
        /// <param name="portalFrameIndexOffset"></param>
        /// <returns></returns>
        public PortalFrame GetNeighborFrame(int portalFrameIndexOffset)
        {
            if (portalFrameIndexOffset == 0)
                throw new ArgumentException("portalFrameIndexOffset must not be zero!");

            // STEP 1: Get references to parent objects
                var building = this.Building;
                if (building == null)
                    return null;

            // STEP 2: Determine index of the specified neighbour frame
                int neighbourIndex = this.Index + portalFrameIndexOffset;
                if (neighbourIndex < 0 || neighbourIndex >= building.Frames.Count)
                    return null;    // Index is out of range!

            // STEP 3: Get reference to neighbour frame
                var neighbourFrame = building.Frames.GetValueAs<PortalFrame>(neighbourIndex);
                if (neighbourFrame == null)
                    throw new Exception(String.Format("Internal error. No portal frame at index {0}", neighbourIndex));

            // RETURN: Appropriate (front or rear) support attached to neighbour frame
                return neighbourFrame;

        }


        /// <summary>
        /// Returns the outermost support along the axis of the portal frame. Ordinarily this 
        /// would be the portal frame's end support (column or raking beam). However, if 
        /// there is an awning frame attached to the specified end of the portal frame then 
        /// it will be the awning column, or awning raking beam that supports the frame.
        /// </summary>
        /// <param name="portalFrameEnd">The end of the portal frame to </param>
        /// <returns></returns>
        public ISupport GetOuterSupport(ModelAxisDirection portalFrameEnd)
        {
            // STEP 1: Validate arguments
                if (portalFrameEnd != ModelAxisDirection.Front && portalFrameEnd != ModelAxisDirection.Rear)
                    throw new ArgumentOutOfRangeException("portalFrameEnd", "Invalid portal frame end. Must be Front or Rear");

            // STEP 2: Determine whether the specified portal frame end has an awning frame attached
                AwningFrame frame = this.GetAwningFrame(portalFrameEnd);

            // RETURN: Appropriate support (either portal frame support, or awning support)
            return (frame == null)
                ? this.GetSupport(portalFrameEnd) 
                : frame.Support;
        }



        static public PortalFrame FindPortalFrameUsingGridlineX(Gridline gridlineX, bool raiseExceptions = true)
        {
            // STEP 1: Validate Arguments
                if (gridlineX == null)
                    throw new ArgumentNullException("gridlineX");

                if (gridlineX.Axis != ModelAxis.X)
                    throw new Exception("Gridline must be on the X Axis");
           
            // STEP 2: Get any entities that reference the specified gridline via a PortalFrame.GridlineX 
            //         property (there *should* be zero or one)
                EntityReferenceInfo[] references;
                int referenceCount = gridlineX.References.GetReferencesByProperty(
                        gridlineX.Environment.Properties[EntityType.PROPID_GridlineX], 
                        out references
                    );

            // STEP 3: Get appropriate portal frame, or null - OR throw an exception if 
            //         multiple references were found.
                PortalFrame result = null;
            
                if (referenceCount > 1)
                {
                    if (raiseExceptions)
                    {
                        throw new Exception("Multiple PortalFrames references the same gridline as GridlineX, unhandled error");
                    }
                }
                else if (referenceCount == 1)
                {
                    result = references[0].SourceEntity as PortalFrame;
                    if (result == null && raiseExceptions)
                        throw new Exception("FindPortalFrameUsingGridlineX failed. Source of reference via PortalFrame.GridlineX was not a Portal Frame!");                    
                }

            // RETURN: NULL if no portal frame was found OR a portal frame reference
            return result;
        }

        #endregion
    }
}
