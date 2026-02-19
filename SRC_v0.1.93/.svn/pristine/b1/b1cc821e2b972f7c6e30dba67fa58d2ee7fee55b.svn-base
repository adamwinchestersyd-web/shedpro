using System;
using System.Collections.Generic;
using System.Data;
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
using Resolv.CMF.Schema.DataTypes;
using Resolv.CMF.Storage;
using Resolv.Extensions.System;


namespace ForeSite.Designer.BuildingModel
{
    #region Supporting Types

    public class MullionCreateArgsCollection 
        : PositionCandidateCollection<MullionCreateArgs>
    {
        private Gridline _axisGridline;

        #region Constructors

        public MullionCreateArgsCollection(Gridline axisGridline, double axisOffset = 0.0, Component defaultIntermediatePositionOwner = null) 
            : base(axisGridline.Building)
        {
            this.AxisGridline = axisGridline;
            this.AxisOffset = axisOffset;
            this.DefaultIntermediatePositionOwner = defaultIntermediatePositionOwner;
        }

        public MullionCreateArgsCollection(Gridline axisGridline, int initialCapacity, double axisOffset = 0.0, Component defaultIntermediatePositionOwner = null)
            : base(axisGridline.Building, initialCapacity)
        {
            this.AxisGridline = axisGridline;
            this.AxisOffset = axisOffset;
            this.DefaultIntermediatePositionOwner = defaultIntermediatePositionOwner;
        }


        public Component DefaultIntermediatePositionOwner
        {
            get; set; 
        }

        /// <summary>
        /// Specifies which axis the collection's sorting / positioning algorythms will work on
        /// </summary>
        public override ModelAxis PositionAxis
        {
            get; 
            protected set;
        }
       

        /// <summary>
        /// Specifies the axis gridline (i.e. the gridline at right angles to the position axis, as with walls/wall spans)
        /// </summary>
        public Gridline AxisGridline
        {
            get { return _axisGridline; }
            private set
            {
                if (value == null)
                    throw new ArgumentNullException("value", "MullionCreateArgsCollection.AxisGridline must not be null!");

                switch (value.Axis)
                {
                    case ModelAxis.X:
                        this.PositionAxis = ModelAxis.Z;
                        this.AxisPortalFrame = PortalFrame.FindPortalFrameUsingGridlineX(value); // throws an exception if portal frame cannot be found
                        break;

                    case ModelAxis.Z:
                        this.PositionAxis = ModelAxis.X;
                        break;
                    default:
                        // Invalid
                        throw new ArgumentException("MullionPositionCandidateCollection's Axis Gridline must be a Z or X gridline");
                }

                this._axisGridline = value;
                
            }
        }

        public PortalFrame AxisPortalFrame { get; private set; }

        public double AxisOffset { get; set; }


        protected override MullionCreateArgs DoNewIntermediatePosition(double positionCoordinate, ModelSpan positionRangeConstraint)
        {
            var result = new MullionCreateArgs(this.Building, this.PositionAxis)
                             {
                                 PositionCoordinate = positionCoordinate,
                                 PositionIsMovable = true,
                                 PositionIsOptional = true,
                                 PositionRangeConstraint = positionRangeConstraint,
                                 OwnerComponent = this.DefaultIntermediatePositionOwner
                             };

            // Set axis gridline properties
            switch (result.PositionAxis)
            {
                case ModelAxis.X:
                    result.ZGridline = this.AxisGridline;
                    result.ZOffset = this.AxisOffset;
                    break;

                case ModelAxis.Z:
                    result.PortalFrame = this.AxisPortalFrame;
                    result.XOffset = this.AxisOffset;
                    break;
            }


            return result;
        }

        #endregion // Constructors
    }


    public class MullionCreateArgs : PositionCandidate
    {
        #region Instance Members

        #region Field Declarations

        private IWallSupport _existingSupport;
        private Mullion _existingMullion;
        private Guid _id;

        private ModelAxisDirection _openFaceDirection;

        private double _zCoordinate;

        private Gridline _zGridline;
        private Gridline _zGridlineSpecified;

        #endregion // Field Declarations



        #region Constructors

        public MullionCreateArgs(Building building, ModelAxis positionAxis = ModelAxis.Z) 
            : base(building, positionAxis)
        {
            this.RefreshMullionSpan();
        }

        #endregion // Constructors



        private void RefreshMullionSpan()
        {
            this.PositionSpanLowerPadding = 0;
            this.PositionSpanUpperPadding = this.OpenFaceDirection.GetAxis() == ModelAxis.X
                                               ? this.Building.MullionProfileDepth
                                               : this.Building.MullionProfileBreadth;
        }

      


        public IWallSupport ExistingSupport
        {
            get { return _existingSupport; }
            set
            {
                if (_existingSupport == value)
                    return;

                _existingSupport = value;
                this.ExistingMullion = value as Mullion;
            }
        }

        
        public Mullion ExistingMullion
        {
            get { return _existingMullion; }
            set
            {
                if (_existingMullion == value)
                    return;

                _existingMullion = value;
                this.ExistingSupport = value;
            }
        }

        /// <summary>
        /// Gets or sets the component that will "own" the mullion. This 
        /// could be a wall opening, a wall corner, or a wall span
        /// </summary>
        public Component OwnerComponent { get; set; }


        /// <summary>
        /// Gets or sets the open face direction for the mullion. If no 
        /// value is specified (or the value is cleared by setting to 
        /// ModelAxisDirection.NONE, then a default direction will be 
        /// calculated - if possible - based on the mullion's owner and 
        /// its position.
        /// </summary>
        public ModelAxisDirection OpenFaceDirection
        {
            get
            {
                if (this._openFaceDirection == ModelAxisDirection.NONE)
                {
                    return Mullion.GetDefaultOpenFaceDirection(this.XGridline, this.ZGridline, this.OwnerComponent, this.XOffset, this.ZOffset);
                }

                return this._openFaceDirection;
            }
            set
            {
                if (this._openFaceDirection == value)
                    return;

                _openFaceDirection = value;

                this.RefreshMullionSpan();
            }
        }



        Guid Id
        {
            get
            {
                if (this._id == Guid.Empty && this.ExistingMullion != null)
                    return this.ExistingMullion.Id;

                return _id;
            }
            set { _id = value; }
        }

        #region X Position

        public PortalFrame PortalFrame { get; set; }

        public double XOffset { get; set; }

        public double XCoordinate
        {
            get { return GetCoordinate(this.XGridline, this.XOffset); }
            set
            {
                if (this.XCoordinate == value)
                    return;

                if (this.XGridline == null)
                {
                    this.PortalFrame = Mullion.FindXPortalFrame(this.Building, value);
                }

                this.XOffset = GetOffset(this.XGridline, value);
            }
        }

        public Gridline XGridline { get { return (this.PortalFrame != null) ? this.PortalFrame.GridlineX : null; } }

        #endregion // X Position


        #region Z Position

        public override double PositionCoordinate
        {
            get
            {
                switch (this.PositionAxis)
                {
                    case ModelAxis.X:
                        return this.XCoordinate;

                    case ModelAxis.Z:
                        return this.ZCoordinate;

                    default:
                        throw new InvalidOperationException("Cannot return MullionCreateArgs.PositionCoordinate until axis is established");
                }
            }
            set
            {
                switch (this.PositionAxis)
                {
                    case ModelAxis.X:
                        this.XCoordinate = value;
                        return;

                    case ModelAxis.Z:
                        this.ZCoordinate = value;
                        return;

                    default:
                        throw new InvalidOperationException("Cannot set MullionCreateArgs.PositionCoordinate until axis is established");
                }
            }
        }

        /// <summary>
        /// Alias for Position property. Specifies the z position
        /// </summary>
        public double ZCoordinate
        {
            get { return this._zCoordinate; }
            set
            {
                if (this._zCoordinate == value)
                    return;

                this._zCoordinate = value;
                this._zGridline = null;     // Clear cached gridline reference
            }
        }
        
        public Gridline ZGridline
        {
            get
            {
                if (this._zGridline == null)
                {
                    this._zGridline =
                        this._zGridlineSpecified
                        ?? Mullion.FindZGridline(this.Building, this.ZCoordinate);
                }

                return _zGridline;
            }
            set
            {
                _zGridlineSpecified = value;
                _zGridline = value;
            }
        }

        /// <summary>
        /// Gets the Z-Offset required to achieve the specified coordinate
        /// </summary>
        public double ZOffset
        {
            get { return GetOffset(this.ZGridline, this.ZCoordinate); }
            set
            {
                if (this.ZGridline == null)
                    throw new InvalidOperationException("Cannot set MullionCreateArgs.ZOffset until a ZGridline is established. Use ZCoordinate instead");

                this.ZCoordinate = GetCoordinate(this.ZGridline, value);
            }
        }

        #endregion // Z Position


        #endregion // Instance Members


        #region Static Helper Methods

        public static double GetCoordinate(Gridline gridline, double offset)
        {
            double baseCoord = gridline != null ? gridline.Coordinate : 0.0;
            return baseCoord + offset;
        }
        public static double GetOffset(Gridline gridline, double coordinate)
        {
            double baseCoord = gridline != null ? gridline.Coordinate : 0.0;
            return coordinate - baseCoord;
        }



        public OperationResult ReconcileMullion(out Mullion resultMullion)
        {
            // OPTION 1: Reconcile existing Mullion
            if (this.ExistingMullion != null)
            {
                resultMullion = this.ExistingMullion;
                return this.FillMullion(resultMullion);
            }

            // OPTION 2: Create new mullion using arguments
            return this.CreateMullion(out resultMullion);
        }

        /// <summary>
        /// Applies the properties in this Arguments object to the 
        /// specified mullion instance, updating its properties.
        /// </summary>
        /// <param name="targetMullion"></param>
        /// <returns></returns>
        public OperationResult FillMullion(Mullion targetMullion)
        {
            if (this.Building == null)
                throw new InvalidOperationException("Cannot create mullion from MullionCreateArgs if there is no valid Building reference set");

            if (targetMullion == null)
                throw new ArgumentNullException("targetMullion");

            targetMullion.OwnerComponent = this.OwnerComponent;
            targetMullion.Domain = this.Building.Domain;
            targetMullion.OpenFaceDirection = this.OpenFaceDirection;

            targetMullion.ZOffset = this.ZOffset;
            targetMullion.XOffset = this.XOffset;

            // Setting both gridline properties will join the mullion to the building model as the parent is refreshed
            targetMullion.SupportOriginXGridline = this.XGridline;
            targetMullion.SupportOriginZGridline = this.ZGridline;

            return OperationResult.Success | OperationResult.DataChanged;
        }


        /// <summary>
        /// Creates and initialises a new mullion based on this arguments object.
        /// </summary>
        /// <param name="resultMullion"></param>
        /// <returns></returns>
        public OperationResult CreateMullion(out Mullion resultMullion)
        {
            if (this.Building == null)
                throw new InvalidOperationException("Cannot create mullion from MullionCreateArgs if there is no valid Building reference set");

            resultMullion = new Mullion(this.Building.Environment);

            if (this.Id != Guid.Empty && (this.ExistingMullion == null || this.ExistingMullion.Id != this.Id))
            {
                resultMullion.Id = this.Id;
            }

            resultMullion.InitialState = ObjectInitState.New;
            this.ExistingMullion = resultMullion;

            return this.FillMullion(resultMullion);
        }


        /// <summary>
        /// Initialises Mullion Create arguments from a specified wall support. If the wall 
        /// support is not a mullion, then the mullion create args returned will be flagged 
        /// as "fixed framing"
        /// </summary>
        /// <param name="wallSupport"></param>
        /// <param name="positionAxis"></param>
        /// <param name="parentWallSpan">(optional) specifies the wall span for which the mullion search is being performed. Mullions owned by other wall spans will be returned as "non movable".</param>
        /// <returns></returns>
        public static MullionCreateArgs FromWallSupport(IWallSupport wallSupport, ModelAxis positionAxis = ModelAxis.Z, WallSpan parentWallSpan = null)
        {
            // STEP 1: Validate Arguments
                if (wallSupport == null)
                    throw new ArgumentNullException("wallSupport");

            // STEP 2: Handle translation of non-mullions to position candidate
                // 2a) Raking Beams etc (this should not happen)
                if (wallSupport.SupportIsSpan)
                    return null;

                // 2b) Columns / Awning Columns etc
                var mullion = wallSupport as Mullion;
                if (mullion == null)
                {
                    return new MullionCreateArgs(wallSupport.Building, positionAxis)
                    {
                        ExistingSupport = wallSupport,
                        ZGridline = wallSupport.SupportOriginZGridline,
                        ZCoordinate = wallSupport.SupportOriginZCoordinate,
                        //ZOffset = wallSupport.ZOffset,

                        PositionSpanUpperPadding = wallSupport.SupportFrontZCoordinate - wallSupport.SupportOriginZCoordinate,
                        PositionSpanLowerPadding = wallSupport.SupportOriginZCoordinate - wallSupport.SupportRearZCoordinate,

                        PortalFrame = wallSupport.SupportPortalFrame,
                        XCoordinate = wallSupport.SupportOriginXCoordinate,
                        //XOffset = wallSupport.XOffset,

                        OpenFaceDirection = wallSupport.OpenFaceDirection,
                        OwnerComponent = wallSupport.OwnerComponent,

                        PositionIsMovable = false,
                        PositionIsOptional = false,
                        PositionIsFixedFraming = true,
                    };
                }

            // STEP 3: Translate mullions into position candidate args
                bool isOwned = 
                    (parentWallSpan != null && mullion.OwnerComponent == parentWallSpan) 
                    || (parentWallSpan == null && mullion.OwnerComponent is WallSpan);

                return new MullionCreateArgs(mullion.Building, positionAxis)
                {
                    ExistingMullion = mullion,
                    ZGridline = mullion.SupportOriginZGridline,
                    ZCoordinate = mullion.SupportOriginZCoordinate,
                    ZOffset = mullion.ZOffset,

                    PortalFrame = mullion.SupportPortalFrame,
                    XCoordinate = mullion.SupportOriginXCoordinate,

                    PositionSpanUpperPadding = wallSupport.SupportFrontZCoordinate - wallSupport.SupportOriginZCoordinate,
                    PositionSpanLowerPadding = wallSupport.SupportOriginZCoordinate - wallSupport.SupportRearZCoordinate,

                    OpenFaceDirection = mullion.OpenFaceDirection,
                    OwnerComponent = mullion.OwnerComponent,

                    PositionIsMovable = isOwned,
                    PositionIsOptional = isOwned,
                    PositionIsFixedFraming = mullion.OwnerComponent is WallCorner,
                };
        }

        #endregion // Static Helper Methods
    }


    #endregion // Supporting Types


    public class Mullion : DimensionedComponent, IEnclosableWallSupport
    {

        #region Constants

        internal const string C_PROPNAME_Index = "Mullion.Index";
        internal const string C_PROPNAME_OpenFaceDirection = "Mullion.OpenFaceDirection";
        internal const string C_PROPNAME_GridlineZ = "Mullion.GridlineZ";
        internal const string C_PROPNAME_GridlineX = "Mullion.GridlineX";

        internal const string C_PROPNAME_YBase = "Mullion.YBase";
        internal const string C_PROPNAME_YBaseMode = "Mullion.YBaseMode";

        internal const string C_PROPNAME_XOffset = "Mullion.XOffset";

        internal const string C_PROPNAME_ZOffset = "Mullion.ZOffset";
        internal const string C_PROPNAME_ZOffsetMode = "Mullion.ZOffsetMode";

        internal const string C_PROPNAME_RearZCoordinate = "Mullion.RearZCoordinate";
        internal const string C_PROPNAME_CapFinish = "Mullion.CapFinish";
        internal const string C_PROPNAME_IsCapped = "Mullion.IsCapped";
        internal const string C_PROPNAME_IsEncased = "Mullion.IsEncased";
        internal const string C_PROPNAME_OwnerComponent = "Mullion.OwnerComponent";

        internal const double C_OFF_FLOOR_TOLERANCE = 100.0;

        /// <summary>
        /// Specifies the minimum distance off the "floor" where a mullion will be 
        /// considered a stub-mullion, which does not connect with the floor
        /// </summary>
        public static readonly double StubMullionFloorClearanceTolerance = C_OFF_FLOOR_TOLERANCE;
        public static readonly double StubMullionMaximumHeightFraction = 0.33;
        public static readonly double StubMullionMinimumHeight = 500.0;

        #endregion // Constants



        #region Fields

        //private double _rearZCoordinate;
        private Gridline _gridlineX;
        private Gridline _gridlineZ;
        private Component _ownerComponent;

        #endregion // Fields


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
        public Mullion(CMFEnvironment environment, EntityInitArgs args = null) 
            : base(environment, environment.Root.Id, EntityType.CMF_CLASSNAME, args)
        {
        }

        #endregion // Constructors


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


        public override bool IsRenderable
        {
            get
            {
                if (!base.IsRenderable)
                    return false;


                if (this.SupportOriginZGridline == null && double.IsNaN(this.ZOffset))
                    return false;

                if (this.SupportOriginXGridline == null)
                    return false;

                // RETURN: Is Renderable (all required properties set)
                return true;
            }
        }


        protected override string DoGetTitle()
        {
            string parentTitle = (this.Parent != null) ? this.Parent.Title : "Unknown";

            string componentType = this.IsStubMullion ? " Stub Mullion " : " Mullion ";

            return string.Concat(
                parentTitle, 
                componentType, 
                (this.Index + 1).ToString(CultureInfo.InvariantCulture)
            );
        }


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


        #region CMF Properties

        public int Index
        {
            get;
            set;
        }
        
        public ModelAxisDirection OpenFaceDirection
        {
            get;
            set;
        }

        public Entity Material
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
                return this.Building.MullionMaterial;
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


        public ComponentPositionMode BottomHeightMode
        {
            get { return this.GetSimplePropertyValue(WallSupportSchema.PROPNAME_BottomHeightMode, (ComponentPositionMode)ComponentPositionMode.UNSPECIFIED); }
            set { this.SetSimplePropertyValue(WallSupportSchema.PROPNAME_BottomHeightMode, value); }
        }

        public double? BottomHeight
        {
            get { return this.GetSimplePropertyValue(WallSupportSchema.PROPNAME_BottomHeight, (double?)null); }
            set { this.SetSimplePropertyValue(WallSupportSchema.PROPNAME_BottomHeight, value); }
        }

        #endregion // WallSupport Schema

        #endregion


        public override string ToString()
        {
            if (!this.IsRenderable)
                return base.ToString();

            var result = new StringBuilder("{Mullion: ");
            var frame = this.SupportPortalFrame;
            result.Append("PortalFrameIndex=");
            result.Append(frame != null ? frame.Index.ToString(CultureInfo.InvariantCulture) : "[NULL]");
            result.Append(", ");

            var zGridline = this.SupportOriginZGridline;
            result.Append("ZGridlineIndex=");
            result.Append(zGridline != null ? zGridline.Index.ToString(CultureInfo.InvariantCulture) : "[NULL]");
            result.Append(", ");

            result.Append("ZCoordinate=");
            result.Append(this.SupportOriginZCoordinate);
            result.Append(", ");

            result.Append("ZOffset=");
            result.Append(this.ZOffset);


            result.Append("}");

            return result.ToString();
        }


        #region Derived Properties

        public virtual double ProfileBreadth
        {
            get { return (this.Building != null ? Building.MullionProfileBreadth : 0.0); }
        }

        public virtual double ProfileDepth
        {
            get { return (this.Building != null ? Building.MullionProfileDepth : 0.0); }
        }

        public virtual double ProfileLip
        {
            get { return (this.Building != null ? Building.MullionProfileLip : 0.0); }
        }

        #endregion


        public bool IsStubMullion
        {
            get
            {
                var floor = this.BottomFloorSection;
                if (floor == null)
                    return false;

                if (this.BottomHeight == null)
                    return false;

                return ((this.BottomHeight - floor.TopYCoordinate) > Mullion.StubMullionFloorClearanceTolerance);
            }
        }

        /// <summary>
        /// Gets the length of the mullion member (C-Section)
        /// </summary>
        public double Length
        {
            get { return Math.Abs(this.SupportTopYCoordinate - this.SupportBottomYCoordinate); }
        }


        #region ISupport Interface

        public bool SupportPositionCanBeSpanned
        {
            get { return false; }
        }

        public bool SupportIsSpan
        {
            get { return false; }
        }

        public bool SupportRequiresFooting
        {
            get { return !this.IsStubMullion; }
        }

        public bool SupportRequiresPad
        {
            get { return !this.IsStubMullion; }
        }

        public ModelAxisDirection SupportPosition
        {
            get { return ModelAxisDirection.NONE; }
        }


        //public double SupportRearZCoordinate
        //{
        //    get
        //    {
        //        return (SupportOriginZGridline != null)
        //            ? SupportOriginZGridline.Coordinate + this.ZOffset - (this.SupportZSize / 2.0)
        //            : this._rearZCoordinate;
        //    }
        //    set
        //    {
        //        if (this.SupportOriginZGridline != null)
        //        {
        //            // Ignore attempts to set this "sometimes writable" property when loading data
        //            if (this.IsReading)
        //                return;

        //            // Property is read only when gridline reference is set
        //            //throw new Exception("Mullion is a support for a wall corner. Its Z coordinate is determined by GridlineZ and cannot be set.");
        //            value -= this.SupportOriginZGridline.Coordinate;
        //        }

        //        this.ZOffset = value;
        //    }
        //}


        public double SupportRearZCoordinate
        {
            get { return this.SupportOriginZCoordinate - (this.SupportZSize / 2.0); }
            //set { this.ZOffset = value - this.SupportOriginZGridline.Coordinate + (this.SupportZSize / 2.0); }
        }

        public double SupportFrontZCoordinate
        {
            get { return this.SupportOriginZCoordinate + (this.SupportZSize / 2.0); }
            //set { this.ZOffset = value - this.SupportOriginZGridline.Coordinate - (this.SupportZSize / 2.0); }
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
                //TODO: Check the result is accurate
                //TODO: Special case for mullion placed within the boundary of roof angle bracket
                //TODO: Now we have the IWallParentStructure interface, we can call 
                //TODO: Add GetHeightAtRafterBottom method from Building or Awning to get the height instead of calculating it here (ying)

                var mullionParent = this.Parent as IMullionParent;

                if (mullionParent == null)
                {
                    if (this.Parent != null)
                        throw new Exception("Mullion Parent does not implement IMullionParent");

                    return 0.0;
                }
                    

                var rafterHeightRear = mullionParent.GetMullionTopCoordinateAt(this.SupportRearZCoordinate);
                var rafterHeightFront = mullionParent.GetMullionTopCoordinateAt(this.SupportFrontZCoordinate);
                return Math.Min(rafterHeightFront, rafterHeightRear);
            }
        }


        public double SupportXSize
        {
            get
            {
                switch (OpenFaceDirection)
                {
                    case ModelAxisDirection.Left:
                    case ModelAxisDirection.Right:
                        return this.ProfileBreadth;

                    case ModelAxisDirection.Front:
                    case ModelAxisDirection.Rear:
                        return this.ProfileDepth;

                    default:
                        throw new Exception("Invalid OpenfaceDirection");
                }
            }
        }

        public double SupportZSize
        {
            get
            {
                switch (OpenFaceDirection)
                {
                    case ModelAxisDirection.Left:
                    case ModelAxisDirection.Right:
                        return this.ProfileDepth;

                    case ModelAxisDirection.Front:
                    case ModelAxisDirection.Rear:
                        return this.ProfileBreadth;

                    default:
                        throw new Exception("Invalid OpenfaceDirection");
                }
            }
        }

        public Gridline SupportOriginZGridline
        {
            get { return _gridlineZ; }
            set { SetSimplePropertyValue(EntityType.PROPNAME_GridlineZ, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public Gridline SupportOriginXGridline
        {
            get { return _gridlineX; }
            set { SetSimplePropertyValue(EntityType.PROPNAME_GridlineX, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public double SupportOriginXCoordinate
        {
            get
            {
                // RETURN: Center of profile
                return (this.SupportOriginXGridline.Coordinate + this.XOffset);
            }
        }

        public double SupportOriginZCoordinate
        {
            get
            {
                //return (SupportOriginZGridline != null)
                //    ? SupportOriginZGridline.Coordinate + this.ZOffset
                //    : this._rearZCoordinate + (this.SupportZSize / 2.0);

                // RETURN: Center of profile
                return (this.SupportOriginZGridline != null)
                    ? this.SupportOriginZGridline.Coordinate + this.ZOffset
                    : this.ZOffset;
            }
        }


        /// <summary>
        /// Gets the parent (supported frame)
        /// </summary>
        public ISupportedFrame SupportFrame
        {
            get 
            { 
                if (this.Parent == null) 
                    return null;

                var result = this.Parent as ISupportedFrame;
                if (result == null)
                    throw new Exception("Internal Error. Mullion is not a child of a SupportedFrame object");

                return result;
            }
        }

        /// <summary>
        /// Gets the portal frame that the support is positioned along
        /// </summary>
        public PortalFrame SupportPortalFrame
        {
            get
            {
                if (this.Parent == null)
                    return null;


                var parentPortalFrame = this.Parent as PortalFrame;
                if (parentPortalFrame != null)
                    return parentPortalFrame;

                var parentAwningFrame = this.Parent as AwningFrame;
                if (parentAwningFrame != null)
                    return parentAwningFrame.ParentFrame;

                throw new Exception("Internal Error. Mullion is not a child of a recognised ISupportedFrame type (Awning Frame or Portal Frame). Cannot get mullion's SupportPortalFrame.");

            }
        }


        #endregion // ISupport Interface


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


        protected override void OnParentChanged(Component oldValue, Component parent)
        {
            // STEP 1: Delegate to base functionality
                base.OnParentChanged(oldValue, parent);

            // STEP 2: ABORT if nothing to do
                if (this.IsReading)
                    return;

            // STEP 3: Maintain forward references to this mullion
                IMullionParent mullionParentPrevious = oldValue as IMullionParent;
                IMullionParent mullionParent = parent as IMullionParent;

                if (mullionParentPrevious != null)
                {
                    // Remove mullion from previous parent
                    mullionParentPrevious.Mullions.RemoveValue(this, PropertySetArgs.SystemSpecifiedValue);
                }

                if ((mullionParent != null) && (mullionParent.Mullions.IndexOf(this) == -1))
                {
                    // Add mullion to building model - provided it is not already joined
                    mullionParent.Mullions.AppendValue(this, PropertySetArgs.SystemSpecifiedValue);                    
                }
        }

        public Component OwnerComponent
        {
            get { return _ownerComponent; }
            set { this.SetSimplePropertyValue(EntityType.PROPNAME_OwnerComponent, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        
        public ComponentPositionMode ZOffsetMode
        {
            get { return _zOffsetMode; }
            set { this.SetSimplePropertyValue(EntityType.PROPNAME_ZOffsetMode, value, PropertySetArgs.SystemSpecifiedValue); }
        }
        private ComponentPositionMode _zOffsetMode;

        public double ZOffset
        {
            get;
            set;
        }

        public double XOffset
        {
            get;
            set;
        }

        public bool XOffsetIsLocked
        {
            get { return true; }
        }

        public bool ZOffsetIsLocked
        {
            get
            {
                return 
                    ((OwnerComponent != null) && !(OwnerComponent is WallSpan))     // ZOffset locked if the mullion is owned by anything other than a WallSpan
                    || 
                    GetDimensionInstance("ZOffset", null).IsDimensionLocked;                 // Free Mullions locked if ZOffset dimension is locked by the user
            }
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


        // TODO: Raise this event when necessary
        public event AnchorPositionChangedEventHandler AnchorPositionChanged;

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
            switch (edge)
            {
                case ModelAxisDirection.Front:
                case ModelAxisDirection.Rear:
                    return SupportOriginZGridline;

                case ModelAxisDirection.Left:
                case ModelAxisDirection.Right:
                    return SupportOriginXGridline;

                case ModelAxisDirection.Top:
                    throw new NotImplementedException();

                case ModelAxisDirection.Bottom:
                    throw new NotImplementedException();

                default:
                    throw new ArgumentNullException("Invalid edge, edge must be Front, Rear, Left, Right, Top or Bottom", "edge");
            }
        }

        #endregion

        #endregion



        #region ViewModel Generation

        public override void AppendModelPlanesForOrtho(ModelPlaneCollection planes1, DrawingController drawingController)
        {
            if (!this.IsRenderable)
                return;

            // STEP 1: Attempt to get reference 
                PortalFrame portalFrame = this.SupportPortalFrame;
                if (portalFrame == null)
                {
                    #if DEBUG
                    throw new Exception("Error while generating view model. Could not get refrence to PortalFrame");
                    #endif
                    return;     // This should never happen
                }

            // STEP 2: Initialise variables
                // Drawing Layer
                DrawingLayer layer = drawingController.DrawingLayers["walls"];

                Component clickableComponent = this.OwnerComponent ?? this;

                // Framing Steel Properties
                double profileDepth = this.ProfileDepth;
                double profileBreadth = this.ProfileBreadth;
                double profileLip = this.ProfileLip;

                double rotationX = 0;

                // Origin Point
                ModelPoint origin = new ModelPoint
                                    {
                                        X = this.SupportLeftXCoordinate + (SupportXSize/2),
                                        Y = this.SupportBottomYCoordinate,
                                        Z = this.SupportRearZCoordinate + (SupportZSize/2)
                                    };

            // Model Rotation
                if (OpenFaceDirection == ModelAxisDirection.Left)
                    rotationX = 180;
                else if (OpenFaceDirection == ModelAxisDirection.Front)
                    rotationX = 270;
                else if (OpenFaceDirection == ModelAxisDirection.Rear)
                    rotationX = 90;

            // STEP 3: Generate and rotate planes for mullion c-section
                ModelPlane[] planes = ModelShapes.BuildCSection(clickableComponent, layer, origin, this.Length, profileDepth, profileBreadth, profileLip, Colors.LightGray);
                ModelPlane.Rotate(planes, origin, rotationX, 0, 90);
                planes1.Add(planes);

            // STEP 4: Append Column Cap (and encasement) if fitted
                switch (this.CapType)
                {
                    case WallSupportCapType.Capped:
                        planes1.Add(ModelShapes.BuildWallCornerSupportCap(DrawingView.Ortho, clickableComponent, layer, this,
                                                                         profileDepth + 1, profileBreadth + 1,
                                                                         profileBreadth + 1, this.Length)
                        );
                        break;

                    case WallSupportCapType.Encased:
                        planes1.Add(ModelShapes.BuildWallCornerSupportEncasement(DrawingView.Ortho, clickableComponent, layer, this,
                                                                                      Building.MullionEncasementDepth,
                                                                                      Building.MullionEncasementBreadthTop,
                                                                                      Building.MullionEncasementBreadthBottom,
                                                                                      Building.MullionEncasementBreadthGap, 
                                                                                      this.Length)
                        );
                        break;
                }
        }

        public override void AppendModelPlanesForPlan(ModelPlaneCollection planes, DrawingController drawingController)
        {
            if (!this.IsRenderable)
                return;

            // STEP 1: Attempt to get reference 
                PortalFrame portalFrame = this.SupportPortalFrame;
                if (portalFrame == null)
                {
                    #if DEBUG
                    throw new Exception("Error while generating view model. Could not get refrence to PortalFrame");
                    #endif
                    return;
                }

                Component clickableComponent = this;

            // STEP 2: Initialise Variables
                // Origin Point
                ModelPoint origin = new ModelPoint
                {
                    X = this.SupportLeftXCoordinate, 
                    Y = 10.0, 
                    Z = this.SupportRearZCoordinate
                };

                double profileDepth = Building.MullionProfileDepth;
                double profileBreadth = Building.MullionProfileBreadth;
                double profileLip = Building.MullionProfileLip;

                double rotationY = 0;
                if (OpenFaceDirection == ModelAxisDirection.Left)
                {
                    rotationY = 180;
                    origin.X += SupportXSize;
                    origin.Z += profileDepth;
                }
                else if (OpenFaceDirection == ModelAxisDirection.Front)
                {
                    rotationY = 90;
                    origin.X += SupportXSize;
                }
                else if (OpenFaceDirection == ModelAxisDirection.Rear)
                {
                    rotationY = 270;
                    origin.Z += profileBreadth;
                }

            // X Coordinate of Open Face
            double openFaceX = origin.X + profileBreadth;

            // Drawing Layer
            DrawingLayer layer = drawingController.DrawingLayers["walls"];

            // STEP 3: Generate Plane for column
            ModelPlane plane = new ModelPlane(
                new ModelPoint[] {
                            new ModelPoint(origin.X, origin.Y, origin.Z),
                            new ModelPoint(openFaceX, origin.Y, origin.Z),
                            new ModelPoint(openFaceX, origin.Y, origin.Z + profileDepth),
                            new ModelPoint(origin.X, origin.Y, origin.Z + profileDepth)
                        },
                OpenFaceDirection | ModelAxisDirection.Top | ModelAxisDirection.Bottom, ModelPlaneVisibility.VisibleAllDirections,
                clickableComponent, layer, true, Colors.Transparent
                );

            var lineStyle = this.IsStubMullion ? DrawingLineStyle.RoofOutline : DrawingLineStyle.Outline;
            plane.AddLine(
                new ModelPoint[] {
                        new ModelPoint(openFaceX, origin.Y, origin.Z + profileLip),
                        new ModelPoint(openFaceX, origin.Y, origin.Z),
                        new ModelPoint(origin.X, origin.Y, origin.Z),
                        new ModelPoint(origin.X, origin.Y, origin.Z + profileDepth),
                        new ModelPoint(openFaceX, origin.Y, origin.Z + profileDepth),
                        new ModelPoint(openFaceX, origin.Y, origin.Z + profileDepth - profileLip)
                    },
                lineStyle,
                false
            );

            plane.Rotate(origin, 0, rotationY, 0);

            planes.Add(plane);

            switch (this.CapType)
            {
                case WallSupportCapType.Capped:
                    planes.Add(ModelShapes.BuildWallCornerSupportCap(DrawingView.Plan, clickableComponent, layer, this, profileDepth, profileBreadth, profileBreadth));
                    break;

                case WallSupportCapType.Encased:
                    planes.Add(ModelShapes.BuildWallCornerSupportEncasement(
                        DrawingView.Plan, clickableComponent, layer, this,
                        Building.MullionEncasementDepth,
                        Building.MullionEncasementBreadthTop,
                        Building.MullionEncasementBreadthBottom,
                        Building.MullionEncasementBreadthGap
                    ));
                    break;
            }




        }

        #endregion


        public void RefreshParent()
        {
            var building = this.Building ?? this.BuildingDesignEnvironment.Building;
            if (building == null)
                return;
            
            var zGridline = this.SupportOriginZGridline;
            var xGridline = this.SupportOriginXGridline;
            var portalFrame = (xGridline  != null) 
                ? PortalFrame.FindPortalFrameUsingGridlineX(this.SupportOriginXGridline, raiseExceptions: false)
                : null;

            IMullionParent parent = null;
            if (zGridline != null && portalFrame != null)
            {
                //parent = building.FindMullionParent(portalFrame, zGridline, false);
                Gridline zReferenceGridline;
                parent = FindMullionParent(portalFrame, this.SupportOriginZCoordinate, out zReferenceGridline, false);
            }

            var parentComponent = parent as Component;
            if (parentComponent == null)
                return;

            this.Parent = parentComponent;
        }



        protected override void OnEntityPropertyChanged(EntityPropertyChangedArgs e)
        {
            // Delegate to base methods
            base.OnEntityPropertyChanged(e);

            // Handle interesting property changes
            switch (e.Property.Name)
            {
                case C_PROPNAME_GridlineX:
                case C_PROPNAME_GridlineZ:
                    this.RefreshParent();
                    break;
            }

            switch (e.Property.Name)
            {
                case Component.EntityType.PROPNAME_Parent:
                case C_PROPNAME_Index:
                case WallSupportSchema.C_PROPNAME_BottomHeight:
                case WallSupportSchema.C_PROPNAME_BottomHeightMode:
                    this.RefreshTitle();
                    break;
            }
        }



        protected override void OnDeleted(EventArgs e)
        {
            this.SupportOriginXGridline = null;
            this.SupportOriginZGridline = null;    

            base.OnDeleted(e);
        }



        #region Dimensioning Methods

        public override string[] GetAvailableDimensionNames()
        {
            return new string[] { "ZOffset" };
        }

        public override DimensionBase GetDimensionInstance(string name, DrawingController controller)
        {
            DimensionBase dim;
            switch (name.ToLower())
            {
                case "zoffset":
                    dim = new Dimension(SupportOriginZGridline.Coordinate, ZOffset, ModelAxis.Z, "ZOffset", this);
                    dim.SizingMode = DimensionSizingMode.NONE;
                    return dim;

                default:
                    throw new ArgumentException(String.Format("No such dimension name '{0}'", name), "name");
            }
        }

        public override string[] GetLinkedDimensionIds(string name)
        {
            return base.GetLinkedDimensionIds(name);
        }

        /*public override PropertySetResult SetDimensionLength(string name, double length, PropertySetArgs propertySetArgs)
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
            Validator.ValidateMullion(this, Messages);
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

                case "Index":
                    value = this.Index;
                    return true;

                case "GridlineZ":
                    value = this.SupportOriginZGridline;
                    return true;

                case "GridlineX":
                    value = this.SupportOriginXGridline;
                    return true;

                case "XOffset":
                    value = this.XOffset;
                    return true;

                case "ZOffsetMode":
                    value = this.ZOffsetMode;
                    return true;

                case "ZOffset":
                    value = this.ZOffset;
                    return true;

                case "RearZCoordinate":
                    value = this.SupportRearZCoordinate;
                    return true;

                case "OpenFaceDirection":
                    value = this.OpenFaceDirection;
                    return true;

                case "OwnerComponent":
                    value = this.OwnerComponent;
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

                case "Index":
                    this.Index = (int)value;
                    return true;

                case "GridlineZ":
                    this.setGridline(ref _gridlineZ, (Gridline)value);
                    return true;

                case "GridlineX":
                    this.setGridline(ref _gridlineX, (Gridline)value);
                    return true;

                case "XOffset":
                    this.XOffset = Converters.ToDouble(value);
                    return true;

                case "ZOffset":
                    this.ZOffset = Converters.ToDouble(value);
                    return true;

                case "ZOffsetMode":
                    this._zOffsetMode = (ComponentPositionMode)value;
                    return true;

                case "RearZCoordinate":
                    // TODO: Remove writable RearZCoordinate from schema
                    if (!this.IsReading)
                    {
                        throw new ReadOnlyException("Cannot write to Mullion.RearZCoordinate");    
                    }

                    //this.SupportRearZCoordinate = Converters.ToDouble(value);
                    return true;

                case "OpenFaceDirection":
                    this.OpenFaceDirection = (ModelAxisDirection)value;
                    return true;

                case "OwnerComponent":
                    this._ownerComponent = (Component) value;
                    return true;

                default:
                    return base.DoTrySetClrPropertyValue(clrPropertyName, value);
            }
        }

        private void setGridline(ref Gridline gridlineToSet, Gridline value)
        {
            if (gridlineToSet == value) return;
            gridlineToSet = value;
        }
        
        #endregion



        #region CMFType Implementation

        public new class EntityType : EntityTypeBase
        {
            #region Property Name Constants

            public static readonly Guid CMF_CLASSID = new Guid("CB427108-91C3-4C11-8E44-42ACFC242AE6");
            public static readonly Guid CMF_SCHEMAID = new Guid("387E2A1D-5796-4520-AF84-C2DAE6119907");

            public const string CMF_CLASSNAME = "Mullion";

            public static readonly string PROPNAME_Index = C_PROPNAME_Index;
            public static readonly string PROPNAME_OpenFaceDirection = C_PROPNAME_OpenFaceDirection;
            
            public static readonly string PROPNAME_GridlineX = C_PROPNAME_GridlineX;
            public static readonly string PROPNAME_XOffset = C_PROPNAME_XOffset;

            public static readonly string PROPNAME_GridlineZ = C_PROPNAME_GridlineZ;
            public static readonly string PROPNAME_ZOffset = C_PROPNAME_ZOffset;
            public static readonly string PROPNAME_ZOffsetMode = C_PROPNAME_ZOffsetMode;
            public static readonly string PROPNAME_RearZCoordinate = C_PROPNAME_RearZCoordinate;

            public static readonly string PROPNAME_CapFinish = C_PROPNAME_CapFinish;
            public static readonly string PROPNAME_IsCapped = C_PROPNAME_IsCapped;
            public static readonly string PROPNAME_IsEncased = C_PROPNAME_IsEncased;
            public static readonly string PROPNAME_OwnerComponent = C_PROPNAME_OwnerComponent;


            public static readonly Guid PROPID_Index = new Guid("DB62E851-1C9B-42F2-AF9D-E5BA0861DA81");
            public static readonly Guid PROPID_OpenFaceDirection = new Guid("5A30AECC-0D43-481E-AFC1-DE65DDD9F05E");
            
            public static readonly Guid PROPID_GridlineX = new Guid("FBC432B9-5970-4495-BE9E-0B2729DE357A");
            public static readonly Guid PROPID_XOffset = new Guid("F951B106-A022-4695-8E85-24B083FC1570");

            public static readonly Guid PROPID_GridlineZ = new Guid("6C7857D0-81E0-48D6-8657-09D30B00B634");
            public static readonly Guid PROPID_ZOffset = new Guid("85A9C00D-E154-433B-94BC-85C6B35408E0");
            public static readonly Guid PROPID_ZOffsetMode = new Guid("F4DDBB12-0612-4355-9DDF-49908008676B");
            public static readonly Guid PROPID_RearZCoordinate = new Guid("7D255BB7-152E-4487-977E-74B72279E43E");

            public static readonly Guid PROPID_CapFinish = new Guid("3FC1EE94-BF4A-4915-AA98-734BB07FCA42");
            public static readonly Guid PROPID_IsCapped = new Guid("DBC0FE89-F327-4038-8A3C-FA7024180798");
            public static readonly Guid PROPID_IsEncased = new Guid("F6673F18-F7AF-451E-92E6-671A2CE12028");
            public static readonly Guid PROPID_OwnerComponent = new Guid("20D2C5AF-1496-4FD6-8AE1-51C379D98EFC");
        
            #endregion


            public EntityType(CMFSystem system)
                : base(system)
            {
            }


			protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
			{
                return new Mullion(environment, args);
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


        /// <summary>
        /// Gets the overall height of the mullion, from bottom (even if the bottom is 
        /// below zero coordinate), to top
        /// </summary>
        public double Height
        { 
            get { return this.SupportTopYCoordinate - this.SupportBottomYCoordinate; } 
        }




        #region Static Helper Methods


        public static List<IMullionParent> GetAllMullionParents(Building building)
        {
            if (building == null)
                throw new ArgumentNullException("building");

            // STEP 1: Initialise Result
                var estimatedResultSize = (Math.Max(building.Awnings.Count, 2) + 1) * building.Frames.Count;
                var result = new List<IMullionParent>(estimatedResultSize);

            // STEP 2: Walk over building appending mullion parents found in model
                foreach (var frame in building.Frames.GetValuesAs<PortalFrame>())
                {
                    result.Add(frame);

                    var frontAwningFrame = frame.GetAwningFrame(ModelAxisDirection.Front);
                    if (frontAwningFrame != null)
                    {
                        result.Add(frontAwningFrame);
                    }

                    var rearAwningFrame = frame.GetAwningFrame(ModelAxisDirection.Rear);
                    if (rearAwningFrame != null)
                    {
                        result.Add(rearAwningFrame);
                    }
                }

            // RETURN: All mullion parents in the building
            return result;
        }


        public static List<Mullion> GetAllMullions(Building building)
        {
            // STEP 1: Get all mullion parents in the building
                var mullionParents = GetAllMullionParents(building);

            // STEP 2: Prepare result collection at estimated size (average two mullions per parent)
                var result = new List<Mullion>(mullionParents.Count * 2);

            // STEP 3: Fill result collection
                for (int index = 0; index < mullionParents.Count; index++)
                {
                    var mullionParent = mullionParents[index];
                    foreach (var mullion in mullionParent.Mullions.GetValuesAs<Mullion>())
                    {
                        result.Add(mullion);
                    }
                }

            // RETURN: All mullions in building
            return result;
        }


        /// <summary>
        /// Returns the applicable mullion parent for a mullion that would be placed 
        /// at a specified intersection between portal frame and a Z gridline. This 
        /// will be either the portal frame, or one of its awning frames.
        /// </summary>
        /// <param name="portalFrame"></param>
        /// <param name="gridlineZ"></param>
        /// <param name="raiseExceptions"></param>
        /// <returns></returns>
        public static IMullionParent FindMullionParent(PortalFrame portalFrame, Gridline gridlineZ, bool raiseExceptions = true)
        {
            // STEP 1: Validate arguments
                if (portalFrame == null)
                {
                    throw new ArgumentNullException("portalFrame");
                }

                var building = portalFrame.Building;
                if (building == null)
                {
                    throw new ArgumentException("PortalFrame instance passed to Mullion.FindMullionParent is not correctly initialised with a building reference");
                }

                if (gridlineZ == null)
                {
                    if (raiseExceptions) throw new ArgumentNullException("gridlineZ");
                    return null;
                }

            // STEP 2: Test whether the specified gridline is within the main building (portal frame)
                if (gridlineZ.Index >= building.GridlineRear.Index && gridlineZ.Index <= building.GridlineFront.Index)
                    return portalFrame;
                
            // STEP 3: Test whether the specified gridline is within the rear awning frame
                var rearAwningFrame = portalFrame.RearAwningFrame;
                if (rearAwningFrame != null && gridlineZ.Index < building.GridlineRear.Index && gridlineZ.Index >= rearAwningFrame.EaveZGridline.Index)
                    return rearAwningFrame;

            // STEP 4: Test whether the specified gridline is within the rear awning frame
                var frontAwningFrame = portalFrame.FrontAwningFrame;
                if (frontAwningFrame != null && gridlineZ.Index > building.GridlineFront.Index && gridlineZ.Index <= frontAwningFrame.EaveZGridline.Index)
                    return frontAwningFrame;

            // STEP 5: THROW an out of range exception if we are to raise exceptions
                if (raiseExceptions)
                    throw new ArgumentOutOfRangeException("gridlineZ", "Could not find mullion at specified portal frame and gridline intersection. Gridline was outside the bounds of the building.");

            // RETURN: NOT FOUND
            return null;
        }

        /// <summary>
        /// Returns the applicable mullion parent for a mullion that would be placed at 
        /// a specific coordinate along a portal frame. A Reference gridline is also 
        /// returned, appropriate for "intermediate" mullions (that do not occur at a 
        /// Z/X gridline intersection)
        /// </summary>
        /// <param name="portalFrame"></param>
        /// <param name="zCoordinate"></param>
        /// <param name="zReferenceGridline"></param>
        /// <param name="raiseExceptions"></param>
        /// <returns></returns>
        public static IMullionParent FindMullionParent(PortalFrame portalFrame, double zCoordinate, out Gridline zReferenceGridline, bool raiseExceptions = true)
        {
            // STEP 1: Validate arguments
                if (portalFrame == null)
                {
                    if (raiseExceptions) throw new ArgumentNullException("portalFrame");
                    zReferenceGridline = null;
                    return null;
                }

                var building = portalFrame.Building;
                if (building == null)
                {
                    throw new ArgumentException("PortalFrame instance passed to Mullion.FindMullionParent is not correctly initialised with a building reference");
                }


                
            // STEP 2: Test main building
                if (zCoordinate >= building.RearZCoordinate && zCoordinate <= building.FrontZCoordinate)
                {
                    zReferenceGridline = building.GridlineCenter;
                    return portalFrame;
                }

            // STEP 3: Test rear awning
                var rearAwningFrame = portalFrame.RearAwningFrame;
                
                if (
                    rearAwningFrame != null
                    && rearAwningFrame.ContainsZCoordinate(zCoordinate)
                )
                {
                    zReferenceGridline = building.GridlineRear;
                    return rearAwningFrame;
                }

            // STEP 4: Test front awning
                var frontAwningFrame = portalFrame.FrontAwningFrame;
                if (
                    frontAwningFrame != null
                    && frontAwningFrame.ContainsZCoordinate(zCoordinate)
                )
                {
                    zReferenceGridline = building.GridlineFront;
                    return frontAwningFrame;
                }

            // NOT FOUND
            if (raiseExceptions)
                throw new ArgumentOutOfRangeException("zCoordinate", "zCoordinate is not within the building or its awnings");

            zReferenceGridline = null;
            return null;
        }


        public static ModelAxisDirection GetDefaultOpenFaceDirection(Gridline xGridline, Gridline zGridline, Component ownerComponent = null, double xOffset = 0.0, double zOffset = 0.0)
        {
            // STEP 1: Validate arguments and ABORT if not possible to proceed
                if (zGridline == null || xGridline == null)
                    return ModelAxisDirection.NONE;

            // STEP 2: Determine position of mullion
                double zCoordinate = zGridline.Coordinate + zOffset;
                double xCoordinate = xGridline.Coordinate + xOffset;
                PortalFrame xPortalFrame = PortalFrame.FindPortalFrameUsingGridlineX(xGridline, raiseExceptions: false);

            // STEP 3: Handle intermediate mullions
                WallSpan ownerWallSpan = ownerComponent as WallSpan;
                if (ownerWallSpan != null)
                {
                    switch (ownerWallSpan.Axis)
                    {
                        case ModelAxis.X:   // Side Wall Span
                            return (xPortalFrame != null && xPortalFrame.Index == 0) ? ModelAxisDirection.Left : ModelAxisDirection.Right;

                        case ModelAxis.Z: // End wall span
                            return (zCoordinate <= 0) ? ModelAxisDirection.Front : ModelAxisDirection.Rear;
                    }
                }

            // STEP 4: Handle wall corner mullions
                // TODO: Implement this

            // STEP 5: Default orientations
                return (xPortalFrame != null && xPortalFrame.Index == 0) ? ModelAxisDirection.Left : ModelAxisDirection.Right;

        }

        /// <summary>
        /// Gets all mullions linked to the specified grid intersection. Returns NULL 
        /// if no mullions are found, or a list of matching mullions (multiple 
        /// mullions may be bound to the one gridline intersection)
        /// </summary>
        /// <param name="gridline1"></param>
        /// <param name="gridline2"></param>
        /// <returns></returns>
        public static IList<Mullion> FindMullionsAt(Gridline gridline1, Gridline gridline2, NumericRange? zCoordinateRange = null)
        {
            // STEP 1: Convert ambiguous gridline parameters into X and Z gridline references
                Gridline gridlineX, gridlineZ;
                Grid.DetermineXandZGridline(gridline1, gridline2, out gridlineX, out gridlineZ);

            // STEP 2: Check for other types of support at the gridline intersections
                PortalFrame frame = PortalFrame.FindPortalFrameUsingGridlineX(gridlineX);

            // RETURN: Mullion(s)
            return FindMullionsAt(frame, gridlineZ, zCoordinateRange);
        }


        public static IList<Mullion> FindMullionsAt(PortalFrame portalFrame, Gridline gridlineZ, NumericRange? zCoordinateRange = null)
        {
            // STEP 1: Detemine mullion parent
                var mullionParent = Mullion.FindMullionParent(portalFrame, gridlineZ, false);
                if (mullionParent == null)
                {
                    return new List<Mullion>(0);
                }

            // STEP 2: Find mullions at specified gridline
                List<Mullion> result = null;
                foreach (var mullion in mullionParent.Mullions.GetValuesAs<Mullion>())
                {
                    // 2a) Skip mullions associated with other gridlines
                        if (mullion.SupportOriginZGridline != gridlineZ)
                            continue;

                    // 2b) Skip mullions outside of specified coordinate range (if specified)
                        if (
                            (zCoordinateRange != null)
                            && 
                            !zCoordinateRange.Value.Contains(mullion.SupportOriginZCoordinate, ModelPoint.Precision)
                            )
                        {
                            continue;
                        }

                    // 2c) initialise result if needed
                    if (result == null)
                    {
                        result = new List<Mullion>(mullionParent.Mullions.Count);
                    }

                    // 2d) append current mullion to result (matches all tests)
                    result.Add(mullion);
                }

            // RETURN: Mullion(s)
            return result;
        }

        /// <summary>
        /// Returns the first, closest mullion to the specified gridline and optional 
        /// target coordinate. If multiple mullions are the same distance from the 
        /// specified coordinate or gridline then the first (in order of mullion 
        /// parent's mullions collection) will be returned. However multiple mullions 
        /// should not occupy the same coordinate in a valid building model.
        /// </summary>
        /// <param name="portalFrame"></param>
        /// <param name="gridlineZ"></param>
        /// <param name="targetCoordinate">(optional) if provided this is the coordinate for which the closest mullion will be returned. If omitted then the mullion nearest to the gridline coordinate will be returned.</param>
        /// <param name="zCoordinateRange"></param>
        /// <returns></returns>
        public static Mullion FindMullionNearestTo(PortalFrame portalFrame, Gridline gridlineZ, double? targetCoordinate, NumericRange? zCoordinateRange = null)
        {
            // STEP 1: Get all mullions linked to the specified Z gridline
                var mullions = FindMullionsAt(portalFrame, gridlineZ, zCoordinateRange);
                if (mullions == null || mullions.Count == 0)
                    return null;

            // STEP 2: Initialise working values
                double zCoordinate = (targetCoordinate != null) ? targetCoordinate.Value : gridlineZ.Coordinate;
                Mullion result = null;
                double resultDistance = double.MaxValue;

            // STEP 3: Find the closest Mullion to the gridline
                foreach (var mullion in mullions)
                {
                    double mullionDistance = Math.Abs(mullion.SupportOriginZCoordinate - zCoordinate);
                    if (result == null || mullionDistance < resultDistance)
                    {
                        result = mullion;
                        resultDistance = mullionDistance;
                    }
                }

            // RETURN: First encountered Mullion that is nearest to specified Z coordinate 
            //         and associated with the specified z gridline
            return result;
        }


        /// <summary>
        /// Finds the appropriate gridline to join an intermediate mullion to
        /// </summary>
        /// <param name="building"></param>
        /// <param name="zCoordinate"></param>
        /// <returns></returns>
        public static Gridline FindZGridline(Building building, double zCoordinate)
        {
            if (building == null)
                return null;

            // STEP 1: Determine base gridline (gridline will always be "inside" mullion)
                var direction = (zCoordinate >= 0.0) ? ModelAxisIncrement.Down : ModelAxisIncrement.Up;

            // RETURN nearest gridline "inside" coordinate -or- centerline gridline
            return 
                building.Grid.FindNearestGridline(ModelAxis.Z, zCoordinate, direction) 
                ?? building.GridlineCenter;
        }

        /// <summary>
        /// Finds the appropriate X Gridline to join an intermediate mullion to
        /// </summary>
        /// <param name="building"></param>
        /// <param name="xCoordinate"></param>
        /// <returns></returns>
        public static Gridline FindXGridline(Building building, double xCoordinate)
        {
            if (building == null)
                return null;

            var gridline = building.Grid.FindNearestGridline(ModelAxis.X, xCoordinate, ModelAxisIncrement.UNKNOWN);
            if (gridline == null)
                return null;

            if (gridline.Index < building.LeftBoundingPortalFrame.GridlineX.Index)
            {
                gridline = building.LeftBoundingPortalFrame.GridlineX;
            }
            else if (gridline.Index > building.RightBoundingPortalFrame.GridlineX.Index)
            {
                gridline = building.RightBoundingPortalFrame.GridlineX;
            }

            return gridline;
        }

        /// <summary>
        /// Finds the appropriate portal frame to join an intermediate mullion to
        /// </summary>
        /// <param name="building"></param>
        /// <param name="xCoordinate"></param>
        /// <returns></returns>
        public static PortalFrame FindXPortalFrame(Building building, double xCoordinate)
        {
            // TODO: There is a potential problem with this method if ever the X axis were to contain gridlines not linked to portal frames (except for the overall building bounds gridlines). 
            // However, at present the only gridlines on the X axis are the building bounds 
            // and portal frame gridlines, so this method can be left as-is

            var xGridline = FindXGridline(building, xCoordinate);
            if (xGridline == null)
                return null;

            return PortalFrame.FindPortalFrameUsingGridlineX(xGridline, raiseExceptions: false);
        }

        #endregion Static Helper Methods
    }
}
