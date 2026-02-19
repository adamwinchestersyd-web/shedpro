using System;
using System.Collections.Generic;
using System.Globalization;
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
using Resolv.CMF.Schema.ValueTypes;
using Resolv.CMF.Storage;


namespace ForeSite.Designer.BuildingModel
{
    /// <summary>
    /// <para>Represents an extension to one end of a portal frame, to support an awning.</para>
    /// <para><see cref="Parent"/> property for this class is a reference to the containing <see cref="ForeSite.Designer.BuildingModel.Awning">Awning</see> object.</para>
    /// </summary>
    public abstract class AwningFrame : DimensionedComponent, IAnchor, IMullionParent, ISupportedFrame
    {
        #region Field and Constant Declarations

        protected const int PURLIN_THICKNESS = 60;
        protected const int RAFTER_DRAWING_OFFSET = 1;
        protected const int BRACKET_DRAWING_OFFSET = 1;
        protected const int BRACKET_LENGTH = 100;
        // NOTE: AC and GP Brackets are available in 100, 150, 200 and 250 length

        protected int _index = -1;
        protected Awning _parentAwning;
        protected AwningSupport _support;   
     
        protected ModelAxisDirection _columnOpenFaceDirection = ModelAxisDirection.Right;
        protected ModelAxisDirection _rafterOpenFaceDirection = ModelAxisDirection.Left;

        protected OrderedChildEntityPropertyValue _mullions;
        protected int _mullionCounter;

        #endregion



        #region Constructors

        protected AwningFrame(CMFEnvironment environment, Guid domainEID, string className, EntityInitArgs args)
            : base(environment, domainEID, className, args)
        {
            this.ChildAdded += new ComponentChildrenChangedEventHandler(this.HandleComponentAdded);
            this.ChildRemoved += new ComponentChildrenChangedEventHandler(this.HandleComponentRemoved);
        }

        #endregion // Constructors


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


        protected abstract string TitleBase { get; }

        protected override string DoGetTitle()
        {
            var parentFrame = this.ParentFrame;
            string position = (parentFrame != null)
                                          ? (parentFrame.Index + 1).ToString(CultureInfo.InvariantCulture)
                                          : "(Unknown Position)";

            string orientation = this.ParentAwning != null
                                     ? this.ParentAwning.Orientation.ToString()
                                     : "(Unknown Orientation)";

            return String.Concat(orientation, " ", this.TitleBase, " ", position);
        }


        #region Bounding Coordinate Implementation

        protected override double DoGetBoundingCoordinate(ModelAxisDirection direction, ComponentBoundsType boundsType)
        {
            if (boundsType.Id == ComponentBoundsType.OverallBoundsId)
            {
                switch (direction)
                {
                    case ModelAxisDirection.Front:
                    case ModelAxisDirection.Rear:
                        return (direction == this.ParentAwning.Orientation)
                            ? this.ParentAwning.OuterZCoordinate
                            : this.ParentAwning.InnerZCoordinate;

                    case ModelAxisDirection.Left:    
                    case ModelAxisDirection.Right:
                        return this.ParentFrame.GetBoundingCoordinate(direction, ComponentBoundsType.OverallBounds);

                    case ModelAxisDirection.Bottom:
                    case ModelAxisDirection.Top:
                        // TODO: Refine this
                        return this.ParentAwning.GetBoundingCoordinate(direction, ComponentBoundsType.OverallBounds);

                    default:
                        throw new ArgumentOutOfRangeException("direction");
                }
            }

            if (boundsType.Id == ComponentBoundsType.FramingBoundsId)
            {
                switch (direction)
                {
                    case ModelAxisDirection.Front:
                    case ModelAxisDirection.Rear:
                        return (direction == this.ParentAwning.Orientation)
                            ? this.ParentAwning.OuterZCoordinate
                            : this.ParentAwning.InnerZCoordinate;

                    case ModelAxisDirection.Left:
                        return this.RafterLeftXCoordinate;

                    case ModelAxisDirection.Right:
                        return this.RafterRightXCoordinate;

                    case ModelAxisDirection.Bottom:
                        return this.ParentAwning.GetHeightAtRafterBottom(this.ParentAwning.OuterZCoordinate);

                    case ModelAxisDirection.Top:
                        return this.ParentAwning.GetHeightAtRafterBottom(this.ParentAwning.InnerZCoordinate) + this.ParentAwning.RafterCrossSectionHeight;

                    default:
                        throw new ArgumentOutOfRangeException("direction");
                }
            }

            throw new ArgumentOutOfRangeException("boundsType");
        }

        #endregion // Bounding Coordinate Implementation


        private void HandleComponentAdded(Component sender, ChildrenChangedArgs e)
        {
            if (this.IsReading)
                return;

            if (e.Child is Mullion)
            {
                if (!_mullions.Contains(e.Child) && (e.Child).Parent == this)
                    _mullions.AppendValue(e.Child, PropertySetArgs.BypassValidation | PropertySetArgs.SuppressChangeNotifications);
            }
        }

        private void HandleComponentRemoved(Component sender, ChildrenChangedArgs e)
        {
            //This is all very cyclic... the e.Child.Parent != null test is to prevent OrderedChildEntityPropertyValue's _removeParentBackpointer operation,
            //which sets the parent to null, but still raises events, to reach here and be processed further (ie, in the case of OrderedChildEntityPropertyValue
            //removing one of it's collection values, we do NOT want to do the DeleteValue here!) - Study the possibility of making ChildrenChangedArgs carry
            //extra information so we can differ one raised by OrderedChildEntityPropertyValue and one raised by setting parent property!
            if (!(e.Child is Mullion) || (e.Child).Parent == null) return;

            if (_mullions.Contains(e.Child))
            {
                _mullions.DeleteValue(
                    _mullions.IndexOf(e.Child), 
                    PropertySetArgs.BypassValidation | PropertySetArgs.SuppressChangeNotifications, 
                    false
                    );
            }
        }


        #region Public Methods

        /// <summary>
        /// Returns the next "non raking beam" support in the given direction 
        /// from this awning frame. This may return a support in a neighbour 
        /// awning, provided the neighbouring awning connects with this 
        /// awning.
        /// </summary>
        /// <param name="direction"></param>
        /// <returns></returns>
        public ISupport GetNeighborAwningColumn(ModelAxisDirection direction)
        {
            AwningFrame neighborAwningFrame = this.GetNeighborAwningFrame(direction);
            while (neighborAwningFrame != null)
            {
                if (neighborAwningFrame.Support != null && !neighborAwningFrame.Support.SupportIsSpan)
                {
                    return neighborAwningFrame.Support;
                }

                neighborAwningFrame = neighborAwningFrame.GetNeighborAwningFrame(direction);
            }

            // RETURN: Neighbouring column not found
            return null;
        }

        public AwningFrame GetNeighborAwningFrame(ModelAxisDirection direction)
        {
            int directionIncrement = (int)direction.GetAxisIncrement();

            PortalFrame portalFrame = this.ParentFrame;
            if (portalFrame == null)
                return null;

            PortalFrame neighbourFrame = portalFrame.GetNeighborFrame(direction);
            if (neighbourFrame == null)
                return null;

            return neighbourFrame.GetAwningFrame(this.Orientation);
        }


        public override string ToString()
        {
            if (!this.IsRenderable)
                return base.ToString();

            var result = new StringBuilder("{");
            result.Append(this.Class.Title);
            result.Append(": ");

            var portalFrame = this.ParentFrame;
            result.Append("PortalFrameIndex=");
            result.Append(portalFrame != null ? portalFrame.Index.ToString() : "[NULL]");
            result.Append(", ");

            result.Append("Orientation=");
            result.Append(this.Orientation);
            result.Append(", ");

            var awning = this.ParentAwning;
            result.Append("Awning=");
            result.Append(awning != null ? awning.ToString() : "[NULL]");
            result.Append(", ");

            result.Append("Id=");
            result.Append(this.Id.ToString());

            result.Append("}");

            return result.ToString();
        }

        public bool ContainsZCoordinate(double zCoordinate, bool raiseExceptions = true)
        {
            if (this.ParentAwning == null)
            {
                if (raiseExceptions) throw new Exception("Internal Error: Awning frame not initialised with Awning reference. Cannot determine whether Z coordinate is within bounds");
                return false;
            }

            return (zCoordinate <= this.ParentAwning.FrontZCoordinate)
                    && (zCoordinate >= this.ParentAwning.RearZCoordinate);
        }

        #endregion // Public Methods



        #region CMF Properties


        /// <summary>
        /// Collection of child Mullion objects
        /// </summary>
        public OrderedChildEntityPropertyValue Mullions
        {
            get { return _mullions; }
            //set; // NOTE: InitNew will need to instantiate a collection for this property
        }


        /// <summary>
        /// References the portal frame this awning extension is attached to
        /// </summary>
        public PortalFrame ParentFrame
        {
            get { return _parent as PortalFrame; } 
        }

        /// <summary>
        /// References the awning this awning frame is attached to
        /// It is not the real 'parent' component of this awning frame.
        /// Merely a logical reference
        /// </summary>
        public Awning ParentAwning
        {
            get { return _parentAwning; }
            set
            {
                if (_parentAwning != value)
                {
                    _parentAwning = value;
                }
            }
        }

        /// <summary>
        /// Specifies whether this awning frame is on the Front or Rear side of the shed.
        /// </summary>
        public ModelAxisDirection Orientation
        {
            get
            {
                return _parentAwning != null ? _parentAwning.Orientation : ModelAxisDirection.NONE;
            }
        }

        //YingZ: This is a misnomer really - as it affects the Support's open face direction if it's an AwningColumn type...
        public ModelAxisDirection ColumnOpenFaceDirection
        {
            get { return _columnOpenFaceDirection; }
            set
            {
                /*if ((value != ModelAxisDirection.Left) && (value != ModelAxisDirection.Right)&&
                    (value != ModelAxisDirection.Front) && (value != ModelAxisDirection.Rear))
                {
                    throw new ArgumentException("AwningFrame OpenFaceDirection must be either left, right, front or rear");
                }

                if(ParentFrame != null)
                {
                    if (ParentFrame.Index == ParentAwning.LeftFrameIndex && value == ModelAxisDirection.Left)
                        throw new ArgumentException("The left most awning frame in an awning must NOT face left");

                    if (ParentFrame.Index == ParentAwning.RightFrameIndex && value == ModelAxisDirection.Right)
                        throw new ArgumentException("The right most awning frame in an awning must NOT face right");
                }
                if (ParentAwning != null)
                {
                    if (ParentAwning.Orientation == ModelAxisDirection.Front && value == ModelAxisDirection.Front)
                        throw new ArgumentException("If an awning faces front, it's awning frame must NOT also face front");

                    if (ParentAwning.Orientation == ModelAxisDirection.Rear && value == ModelAxisDirection.Rear)
                        throw new ArgumentException("If an awning faces rear, it's awning frame must NOT also face rear");
                }*/

                _columnOpenFaceDirection = value;
            }
        }

        public ModelAxisDirection RafterOpenFaceDirection
        {
            get { return _rafterOpenFaceDirection; }
            set
            {
                if (value != ModelAxisDirection.Left && value != ModelAxisDirection.Right)
                {
                    throw new ArgumentException("AwningFrame RaferOpenFaceDirection must be either left or right.");
                }

                _rafterOpenFaceDirection = value;
            }
        }

        /// <summary>
        /// Column, or RakingBeam object supporting the end of the awning frame
        /// </summary>
        public AwningSupport Support
        {
            get { return _support; }
            set
            {
                if (_support == value) return;

                if (_support != null)
                {
                    _support.SetSimplePropertyValue(
                        Component.EntityType.PROPNAME_Parent,
                        (Entity) null,
                        (PropertySetArgs.SystemSpecifiedValue | PropertySetArgs.BypassValidation)
                        );
                }

                _support = value;

                if (_support != null)
                {
                    _support.SetSimplePropertyValue(
                        Component.EntityType.PROPNAME_Parent,
                        this,
                        (PropertySetArgs.SystemSpecifiedValue | PropertySetArgs.BypassValidation)
                        );
                }
            }
        }

        public bool ColumnIsRemoved
        {
            get
            {
                bool test = (this.Support is AwningRakingBeam);
                return test;
            }
            set
            {
                // TODO: This property should be made virtual to prevent setting during loading
                if (this.IsBuildingModelReading)
                    return;

                if (this.ColumnIsRemoved == value)
                    return;

                this.DoNewSupport(value);
            }
        }


        protected void DoNewSupport(bool columnIsRemoved)
        {
            // STEP 1: Initialise Support
                AwningSupport sup = (columnIsRemoved) 
                    ? (AwningSupport) new AwningRakingBeam(this.Environment)
                    : (AwningSupport) new AwningColumn(this.Environment);

                sup.InitialState = ObjectInitState.New;

            // STEP 2: Prepare existing support for finalisation
                if (this.Support != null)
                {
                    this.Support.Destroy();
                }

            // STEP 3: Replace existing support
                this.SetSimplePropertyValue(EntityType.PROPNAME_Support, sup, PropertySetArgs.SystemSpecifiedValue | PropertySetArgs.BypassValidation);
        }


        #endregion


        #region CMF Methods

        protected override void OnParentAssigned(Component oldValue, Component parent)
        {
            // STEP 1: Delegate to base functionality
                base.OnParentAssigned(oldValue, parent);

            // STEP 2: Ensure event listeners are subscribed for parent
                Entity.AttachPropertyChangedEventHandler(parent, oldValue, OnParentFrameEntityPropertyChanged);
        }

        private void OnParentFrameEntityPropertyChanged(Entity sender, EntityPropertyChangedArgs e)
        {
            // STEP 1: React to certain property changes in parent awning frame
                if (e.Property.Id == PortalFrame.EntityType.PROPID_Index)
                {
                    this.RefreshTitle();
                }
        }

        protected override void OnEntityPropertyChanged(EntityPropertyChangedArgs e)
        {
            // STEP 1: Delegate to base functionality
                base.OnEntityPropertyChanged(e);

            // STEP 2: Post property change actions
                if (e.Property.Id == EntityType.PROPID_ParentAwning)
                {
                    this.RefreshTitle();
                }
        }

        #endregion // CMF Methods


        #region Virtual Properties

        public WallSupportCapType ColumnCapType
        {
            get
            {
                var column = this.Support as AwningColumn;
                return (column != null) ? column.CapType : WallSupportCapType.None;
            }

            set
            {
                var column = this.Support as AwningColumn;
                if (column != null)
                    column.CapType = value;
                else
                    throw new Exception("This Property can only be set if the protal frame's front support is a column");
            }
        }


        public MetalFinish ColumnCapFinish
        {
            get
            {
                if (Support is AwningColumn)
                    return ((AwningColumn)Support).CapFinish;
                else
                    return null;
            }

            set
            {
                if (Support is AwningColumn)
                    ((AwningColumn)Support).CapFinish = value;
                else
                    throw new Exception("This Property can only be set if the awning frame's support is an awningcolumn");
            }
        }

        #endregion



        #region Derived Properties

        public virtual CSectionSteel RafterMaterial
        {
            get
            {
                var result = this.ParentAwning.RafterMaterial;
                if (result == null)
                    throw new Exception("AwningFrame not correctly initialised with parent awning. There is no Awning Rafter Material defined");

                return result;
            }
        }


        public abstract ModelPoint ApexBracketOrigin { get; }


        public virtual double ApexBracketLength
        {
            get
            {
                var rafterProfile = this.RafterMaterial;
                return rafterProfile.ProfileDepth - 9 - (2 * rafterProfile.ProfileLip);
            }
        }

        public virtual double ApexBracketProfileSize
        {
            get { return 70.0; }
        }



        public Gridline EaveZGridline
        {
            get 
            { 
                return (this.ParentAwning != null) 
                    ? this.ParentAwning.GridlineOuter 
                    : null; 
            }
        }


        //public double RafterZOffset
        //{
        //    get
        //    {
        //        return (Building.Width / 2) - Building.GirtDepth + ParentAwning.Width;
        //    }
        //}





        /// <summary>
        /// Gets the X position of the rafter centre
        /// </summary>
        public double RafterCenterXCoordinate
        {
            get
            {
                double halfAwningRafterBreadth = Building.AwningRafterProfileBreadth / 2;

                if (ParentFrame.Index == 0)
                    return halfAwningRafterBreadth;

                if (ParentFrame.Index == Building.Frames.Count - 1)
                    return Building.Length - halfAwningRafterBreadth;

                return (this.RafterOpenFaceDirection == ModelAxisDirection.Left)
                                    ? this.ParentFrame.Offset + halfAwningRafterBreadth
                                    : this.ParentFrame.RightXCoordinate - halfAwningRafterBreadth;
            }
        }

        public double RafterLeftXCoordinate
        {
            get { return this.RafterCenterXCoordinate - (this.RafterMaterial.ProfileBreadth / 2); }
        }

        public double RafterRightXCoordinate
        {
            get { return this.RafterCenterXCoordinate + (this.RafterMaterial.ProfileBreadth / 2); }
        }


        //public double LeftXCoordinate
        //{
        //    get
        //    {
        //        return this.Offset;
        //    }
        //}

        ///// <summary>
        ///// Returns the X coordinate (in global space) of the right edge of the frame
        ///// </summary>
        //public double RightXCoordinate
        //{
        //    get
        //    {
        //        return this.Offset + this.RafterMaterial.ProfileBreadth;
        //    }
        //}

        ///// <summary>
        ///// Returns the X coordinate (in global space) of the center of the frame
        ///// </summary>
        //public double CenterXCoordinate
        //{
        //    get
        //    {
        //        return this.Offset + (this.RafterMaterial.ProfileBreadth / 2);
        //    }
        //}

        //public double ToolElementsOffsetX
        //{
        //    get
        //    {
        //        double framingOffsetX = 0;
        //        if (ColumnOpenFaceDirection == ModelAxisDirection.Left || ColumnOpenFaceDirection == ModelAxisDirection.Right)
        //            framingOffsetX = Building.AwningFramingProfileBreadth / 2;
        //        else if (ColumnOpenFaceDirection == ModelAxisDirection.Front || ColumnOpenFaceDirection == ModelAxisDirection.Rear)
        //            framingOffsetX = Building.AwningFramingProfileDepth / 2;                

        //        if(RafterOpenFaceDirection == ModelAxisDirection.Left)
        //            return ParentFrame.Offset + Building.AwningRafterProfileBreadth + framingOffsetX;
                
        //        if (RafterOpenFaceDirection == ModelAxisDirection.Right)
        //            return ParentFrame.Offset + Building.AwningRafterProfileBreadth - framingOffsetX;
                
        //        throw new Exception("RafterOpenFaceDirection is not Left or Right - something serious went wrong!");
        //    }
        //}

        //public double ToolElementsOffsetZ
        //{
        //    get
        //    {
        //        double framingOffset = 0;
        //        if (ColumnOpenFaceDirection == ModelAxisDirection.Left || ColumnOpenFaceDirection == ModelAxisDirection.Right)
        //            framingOffset = Building.AwningFramingProfileBreadth;
        //        else if (ColumnOpenFaceDirection == ModelAxisDirection.Front || ColumnOpenFaceDirection == ModelAxisDirection.Rear)
        //            framingOffset = Building.AwningFramingProfileDepth;

        //        return (Building.Width / 2) + ParentAwning.Width - framingOffset;
        //    }
        //}


        /// <summary>
        /// Returns a true/false value indicating whether this awning frame is 
        /// the left-most frame in its parent awning
        /// </summary>
        public bool IsLeftEndFrame
        {
            get
            {
                if (ParentAwning == null)
                    throw new InvalidOperationException("Parent Awning not set. Cannot determine IsLeftEndFrame");

                if (ParentFrame == null)
                    throw new InvalidOperationException("AwningFrame parent (Portal Frame) not set. Cannot determine IsLeftEndFrame");

                return ((ParentFrame != null) && (ParentFrame == ParentAwning.LeftBoundingPortalFrame));
            }
        }

        /// <summary>
        /// Returns a true/false value indicating whether this awning frame is 
        /// the right-most frame in its parent awning
        /// </summary>
        public bool IsRightEndFrame
        {
            get
            {
                if (ParentAwning == null)
                    throw new InvalidOperationException("Parent Awning not set. Cannot determine IsRightEndFrame");

                if (ParentFrame == null)
                    throw new InvalidOperationException("AwningFrame parent (Portal Frame) not set. Cannot determine IsRightEndFrame");

                return ((ParentFrame != null) && (ParentFrame == ParentAwning.RightBoundingPortalFrame));
            }
        }


        #endregion


        #region ISupportedFrame Interface

        private void _validateSupportPosition(ModelAxisDirection position)
        {
            if (position != this.Orientation)
                throw new ArgumentOutOfRangeException("position", String.Format("There is no support at {0} within this awning frame.", position));
        }

        public OperationResult SetColumnIsRemoved(ModelAxisDirection supportPosition, bool value)
        {
            _validateSupportPosition(supportPosition);

            return this.SetSimplePropertyValue(EntityType.PROPNAME_ColumnIsRemoved, value, PropertySetArgs.SystemSpecifiedValue).Status;
        }

        public bool GetColumnIsRemoved(ModelAxisDirection supportPosition)
        {
            _validateSupportPosition(supportPosition);

            return this.ColumnIsRemoved;
        }

        public ISupport GetSupport(ModelAxisDirection supportPosition)
        {
            _validateSupportPosition(supportPosition);

            return this.Support;
        }

        #endregion // ISupportedFrame Interface



        #region IAnchor interface

        public event AnchorPositionChangedEventHandler AnchorPositionChanged;

        public double GetAnchorCoordinate(ModelAxisDirection edge)
        {
            switch (edge)
            {
                case ModelAxisDirection.Front:
                    throw new NotImplementedException(); //TODO: maybe access the ParentAwning to get these data?

                case ModelAxisDirection.Rear:
                    throw new NotImplementedException();

                case ModelAxisDirection.Left:
                    return this.RafterLeftXCoordinate;

                case ModelAxisDirection.Right:
                    //return ((PortalFrame)Parent).CenterXCoordinate;
                    return this.RafterRightXCoordinate;

                case ModelAxisDirection.Top:
                    throw new NotImplementedException();

                case ModelAxisDirection.Bottom:
                    throw new NotImplementedException();

                default:
                    throw new ArgumentNullException("Invalid edge, edge must be Front, Rear, Left, Right, Top or Bottom", "edge");
            }
        }


        public Gridline GetAnchorGridline(ModelAxisDirection edge)
        {
            switch (edge)
            {
                case ModelAxisDirection.Front:
                    throw new NotImplementedException();

                case ModelAxisDirection.Rear:
                    throw new NotImplementedException(); 

                case ModelAxisDirection.Left:
                case ModelAxisDirection.Right:
                    var frame = this._parent as PortalFrame;
                    return (frame != null) ? frame.GridlineX : null;

                case ModelAxisDirection.Top:
                    throw new NotImplementedException();

                case ModelAxisDirection.Bottom:
                    throw new NotImplementedException();

                default:
                    throw new ArgumentNullException("Invalid edge, edge must be Front, Rear, Left, Right, Top or Bottom", "edge");
            }
        }

        #endregion



        #region Hierarchy Navigation

        public override Component GetChild(int Index)
        {

            if (Index == 0)
                return _support;

            int offset = 1;
            if (_mullions != null && ((offset + _mullions.Count) > Index))
                return (Mullion)_mullions[Index - offset];
            else
                offset += _mullions.Count;

            throw new ArgumentOutOfRangeException("Index");
        }

        public override int GetChildCount()
        {
            int childCount = 1;

            if (_mullions != null)
                childCount += _mullions.Count;

            return childCount;
        }

        #endregion



        #region ViewModel Generation


        public ModelPlane[] GetRafterPlanes(DrawingLayer layer, Color? color = null)
        {
            // STEP 1: Validate arguments and ABORT if not possible to continue
                if (!this.IsRenderable)
                    return null;

                var building = this.Building;

                Awning parentAwning = this.ParentAwning;
                if (parentAwning == null)
                    return null;

            // STEP 2: Initialise working values
                Color rafterColor = color ?? Colors.LightGray;
                double rafterLength = parentAwning.RafterLength;
                double roofPitch = parentAwning.RoofPitchDegrees;

                double awningRafterProfileDepth = building.AwningRafterProfileDepth;
                double awningRafterProfileBreadth = building.AwningRafterProfileBreadth;
                double awningRafterProfileLip = building.AwningRafterProfileLip;

            // STEP 3: Generate rafter planes
                ModelPoint origin = new ModelPoint(this.RafterCenterXCoordinate, parentAwning.RafterOutsideCenterYCoordinate, parentAwning.RafterOutsideCenterZCoordinate);
                ModelPlane[] rafterPlanes = ModelShapes.BuildCSection(this, layer, origin, rafterLength, awningRafterProfileDepth, awningRafterProfileBreadth, awningRafterProfileLip, rafterColor);

            // STEP 4: Rotate rafter planes into position
                switch (this.Orientation)
                {
                    case ModelAxisDirection.Front:
                        if (RafterOpenFaceDirection == ModelAxisDirection.Left)
                        {
                            ModelPlane.Rotate(rafterPlanes, origin, 180, 0, 180);
                        }
                        else
                        {
                            ModelPlane.Rotate(rafterPlanes, origin, 0, 0, 180);
                        }

                        ModelPlane.Rotate(rafterPlanes, origin, 0, 0, -roofPitch);
                        break;

                    case ModelAxisDirection.Rear:
                        if (RafterOpenFaceDirection == ModelAxisDirection.Left)
                        {
                            ModelPlane.Rotate(rafterPlanes, origin, -180, 0, 0);
                        }

                        ModelPlane.Rotate(rafterPlanes, origin, 0, 0, roofPitch);
                        break;

                    default:
                        rafterPlanes = null;
                        break;
                }

            // RETURN: Rafter Tie Planes
            return rafterPlanes;
        }


        public ModelPlane[] GetApexACBracketPlanes(DrawingLayer layer, Color? color = null)
        {
            Color bracketColor = color ?? Color.FromRgb(0xC0, 0xC0, 0xC0);

            ModelPoint bracketOrigin = this.ApexBracketOrigin;
            ModelPlane[] acBracketPlanes = ModelShapes.BuildACBracket(this, layer, bracketOrigin, this.ApexBracketLength, this.ApexBracketProfileSize, bracketColor);

            if (this.Orientation == ModelAxisDirection.Front)
            {
                if (RafterOpenFaceDirection == ModelAxisDirection.Left)
                    ModelPlane.Rotate(acBracketPlanes, bracketOrigin, 180, 0, -270);
                else
                    ModelPlane.Rotate(acBracketPlanes, bracketOrigin, 0, 0, -270);
            }
            else if (this.Orientation == ModelAxisDirection.Rear)
            {
                if (RafterOpenFaceDirection == ModelAxisDirection.Left)
                    ModelPlane.Rotate(acBracketPlanes, bracketOrigin, 180, 0, 90);
                else
                    ModelPlane.Rotate(acBracketPlanes, bracketOrigin, -180, 0, 90);
            }

            return acBracketPlanes;
        }


        public override void AppendModelPlanesForOrtho(ModelPlaneCollection planes, DrawingController drawingController)
        {
            #region DISCARDS
            // STEP 1: Initialise Variables
                //DrawingLayer layer = drawingController.DrawingLayers["building"];

                //double awningRafterProfileDepth = Building.AwningRafterProfileDepth;
                //double awningRafterProfileBreadth = Building.AwningRafterProfileBreadth;
                //double awningRafterProfileLip = Building.AwningRafterProfileLip;

                //Awning parentAwning = this.ParentAwning;
                //if (parentAwning == null)
                //    return;

                //double rafterLength = parentAwning.RafterLength;

                //double roofPitch = ParentAwning.RoofPitchDegrees;
                //double roofPitchRadians = ParentAwning.RoofPitchRadians;

            // STEP 2: Append Rafter
                //ModelPlane[] rafterPlanes;
                //ModelPoint origin = new ModelPoint(this.RafterCenterXCoordinate, parentAwning.RafterOutsideCenterYCoordinate, parentAwning.RafterOutsideCenterZCoordinate);
                //rafterPlanes = ModelShapes.BuildCSection(this, layer, origin, rafterLength, awningRafterProfileDepth, awningRafterProfileBreadth, awningRafterProfileLip, Colors.LightGray);

                //if (Orientation == ModelAxisDirection.Front)
                //{
                //    if (RafterOpenFaceDirection == ModelAxisDirection.Left)
                //        ModelPlane.Rotate(rafterPlanes, origin, 180, 0, 180);
                //    else
                //        ModelPlane.Rotate(rafterPlanes, origin, 0, 0, 180);

                //    ModelPlane.Rotate(rafterPlanes, origin, 0, 0, -roofPitch);
                //}
                //else if (Orientation == ModelAxisDirection.Rear)
                //{
                //    if (RafterOpenFaceDirection == ModelAxisDirection.Left)
                //        ModelPlane.Rotate(rafterPlanes, origin, -180, 0, 0);

                //    ModelPlane.Rotate(rafterPlanes, origin, 0, 0, roofPitch);
                //}

            // STEP 4: AC bracket                
                //ModelPoint bracketOrigin = this.ApexBracketOrigin;
                //ModelPlane[] acBracketPlanes = ModelShapes.BuildACBracket(this, layer, bracketOrigin, this.ApexBracketLength, this.ApexBracketProfileSize, Color.FromRgb(0xC0, 0xC0, 0xC0));

                //if (Orientation == ModelAxisDirection.Front)
                //{
                //    if (RafterOpenFaceDirection == ModelAxisDirection.Left)
                //        ModelPlane.Rotate(acBracketPlanes, bracketOrigin, 180, 0, -270);
                //    else
                //        ModelPlane.Rotate(acBracketPlanes, bracketOrigin, 0, 0, -270);
                //}
                //else if (Orientation == ModelAxisDirection.Rear)
                //{
                //    if (RafterOpenFaceDirection == ModelAxisDirection.Left)
                //        ModelPlane.Rotate(acBracketPlanes, bracketOrigin, 180, 0, 90);
                //    else
                //        ModelPlane.Rotate(acBracketPlanes, bracketOrigin, -180, 0, 90);
                //}

                //Planes.Add(acBracketPlanes);
            #endregion // DISCARDS

            // STEP 1: Append planes for awning rafter
                DrawingLayer layer = drawingController.DrawingLayers["building"];
                planes.Add(this.GetRafterPlanes(layer));
        }

        public override void AppendModelPlanesForPlan(ModelPlaneCollection planes, DrawingController drawingController)
        {
            // Nothing to do here
        }

        #endregion



        #region Dimensioning Methods

        public override string[] GetAvailableDimensionNames()
        {
            throw new NotImplementedException();
        }

        public override DimensionBase GetDimensionInstance(string name, DrawingController controller)
        {
            throw new NotImplementedException();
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
            Validator.ValidateAwningFrame(this, Messages);
        }

        #endregion

        

        protected override OperationResult DoInitializeNew(CMFObjectInitArgs args)
        {
			// STEP 1: Delegate to base functionality and ABORT if unsuccessful
				var result = base.DoInitializeNew(args);
				if (!result.IsSuccess())
				    return result;

            // STEP 2: Create support objects as Columns (default)
                this.DoNewSupport(columnIsRemoved:false);

            // RETURN: Union of base result and this result
            return result | OperationResult.DataChanged;
        }


        #region IMullionParent methods

        public Gridline MullionsGridlineX
        {
            get
            {
                return (this.ParentFrame != null) ? this.ParentFrame.GridlineX : null;    
            }
        }

        public double GetMullionTopCoordinateAt(double zCoordinate)
        {
            return this.ParentAwning.GetHeightAtRafterBottom(zCoordinate);
        }

        #endregion



        #region CMF Methods

        protected override bool DoTryGetClrPropertyValue(string clrPropertyName, out object value)
        {
            switch (clrPropertyName)
            {
                case "ColumnOpenFaceDirection":
                    value = this.ColumnOpenFaceDirection;
                    return true;

                case "RafterOpenFaceDirection":
                    value = this.RafterOpenFaceDirection;
                    return true;

                case "ParentAwning":
                    value = this.ParentAwning;
                    return true;

                case "Support":
                    value = this.Support;
                    return true;

                case "ColumnIsRemoved":
                    value = this.ColumnIsRemoved;
                    return true;

                case "Mullions":
                    value = this.Mullions;
                    return true;

                default:
                    return base.DoTryGetClrPropertyValue(clrPropertyName, out value);
            }
        }

        protected override bool DoTrySetClrPropertyValue(string clrPropertyName, object value)
        {
            switch (clrPropertyName)
            {
                case "ColumnOpenFaceDirection":
                    this.ColumnOpenFaceDirection = (ModelAxisDirection)value;
                    return true;

                case "RafterOpenFaceDirection":
                    this.RafterOpenFaceDirection = (ModelAxisDirection)value;
                    return true;

                case "ParentAwning":
                    this.ParentAwning = (Awning)value;
                    return true;

                case "Support":
                    this.Support = (AwningSupport)value;
                    return true;

                case "ColumnIsRemoved":
                    this.ColumnIsRemoved = (bool)value;
                    return true;

                case "Mullions":
                    if (!this.IsReading)
                        throw new Exception("Read only");

                    this._mullions = (OrderedChildEntityPropertyValue)value;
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

            public static readonly Guid CMF_CLASSID = new Guid("E0059780-20AF-44B5-A55F-3DBAA84E7EF0");
            public static readonly Guid CMF_SCHEMAID = new Guid("2CCC0C0F-64BD-4E55-AC0B-71EA6FDDF833");

            public const string CMF_CLASSNAME = "AwningFrame"; //"DimensionedComponent.AwningFrame"

            public const string PROPNAME_ColumnOpenFaceDirection = "AwningFrame.ColumnOpenFaceDirection";
            public const string PROPNAME_RafterOpenFaceDirection = "AwningFrame.RafterOpenFaceDirection";
            public const string PROPNAME_ParentAwning = "AwningFrame.ParentAwning";
            public const string PROPNAME_Support = "AwningFrame.Support";
            public const string PROPNAME_ColumnIsRemoved = "AwningFrame.ColumnIsRemoved";
            public const string PROPNAME_Mullions = "AwningFrame.Mullions";

            public static readonly Guid PROPID_ColumnOpenFaceDirection = new Guid("C0232D45-0E55-48A6-8B3B-B4CD9828251C");
            public static readonly Guid PROPID_RafterOpenFaceDirection = new Guid("018B7759-72E0-4AC0-80A2-555F2A86DF1F");
            public static readonly Guid PROPID_ParentAwning = new Guid("6A835E92-B31C-49E8-BC52-CB58EB6E710D");
            public static readonly Guid PROPID_Support = new Guid("6C627E23-E692-4601-A625-C44A2A1D4582");
            public static readonly Guid PROPID_ColumnIsRemoved = new Guid("B43A9B21-94A7-47C4-B3B5-B9746EAA4881");
            public static readonly Guid PROPID_Mullions = new Guid("FE77F305-0531-48DB-8A09-3B32DEDCC18A");

            //virtual
            public const string PROPNAME_ColumnCapType = "AwningFrame.ColumnCapType";
            public const string PROPNAME_ColumnCapFinish = "AwningFrame.ColumnCapFinish";
            public static readonly Guid PROPID_ColumnCapType = new Guid("A0AB994C-2DD7-457A-B091-058E7B1CEEC5");
            public static readonly Guid PROPID_ColumnCapFinish = new Guid("7A21328C-806B-4CD2-8774-51855949C602");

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
                        Id = PROPID_ColumnCapType,
                        Name = PROPNAME_ColumnCapType,
                        Domain = environment.Root,
                        InitialState = ObjectInitState.Virtual,

                        Type = PropertyTypes.Simple,
                        ValueType = ValueTypes.Enum,
                        Scope = PropertyScope.Entity,
                        StorageType = PropertyStorageType.CLRStorage,
                        ClrPropertyName = "ColumnCapType"
                    }
                );

                entityClass.RegisterVirtualProperty(
                    new Property(environment)
                    {
                        Id = PROPID_ColumnCapFinish,
                        Name = PROPNAME_ColumnCapFinish,
                        Domain = environment.Root,
                        InitialState = ObjectInitState.Virtual,

                        Type = PropertyTypes.Simple,
                        ValueType = ValueTypes.EntityLink,
                        Scope = PropertyScope.Entity,
                        StorageType = PropertyStorageType.CLRStorage,
                        ClrPropertyName = "ColumnCapFinish"
                    }
                );
            }


            protected override void DoRegisterVirtualPropertiesSettings(Class entityClass)
            {
                var environment = entityClass.Environment;

                Property mullionsProp = entityClass.Environment.Properties[PROPID_Mullions];
                mullionsProp.Settings =
                    new CollectionPropertySettings(environment, new EntityInitArgs(ObjectInitState.Virtual))
                    {
                        Domain = entityClass.Domain,
                        Title = "Mullions",
                        Description = "Collection of Mullions along the Awning Frame",
                        IsUserVisible = false,
                        IsUserEditable = false,
                        IsOptional = false,
                        IsReadOnly = false,
                        IsGroupSettable = false,
                        DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                        
                    };
                // TODO: Remove these when CollectionPropertySettings has these properties!
                mullionsProp.CollectionIndexLinkedPropertyName = Mullion.EntityType.PROPNAME_Index;
                mullionsProp.CollectionParentLinkedPropertyName = Component.EntityType.PROPNAME_Parent;


                entityClass.GetProperty(PROPNAME_ColumnCapType).Settings =
                    new SimplePropertySettings(environment, new EntityInitArgs(ObjectInitState.Virtual))
                    {
                        Domain = entityClass.Domain,
                        Title = "Awning Column Cap Type",
                        Description = "Adds a decorative sheetmetal cap to the \"open\" face of the awning column, closing the face and creating a sealed rectangular column. Alternatively the column can be encased on all sides with Colorbond or Zincalume sheetmetal for an improved appearance.",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsOptional = false,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                        ValueSettings = new EnumValueSettings(environment, typeof(WallSupportCapType))
                    };

                entityClass.GetProperty(PROPNAME_ColumnCapFinish).Settings =
                    new SimplePropertySettings(environment, new EntityInitArgs(ObjectInitState.Virtual))
                    {
                        Domain = entityClass.Domain,
                        Title = "Awning Column Cap Finish",
                        Description = "Specifies the type of finish to be used on the capped (or encased) awning column.",
                        IsUserVisible = true,
                        IsUserEditable = true,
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
