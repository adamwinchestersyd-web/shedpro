using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using ForeSite.CMF.Entities.Inventory.Attributes;
using ForeSite.CMF.Entities.Inventory.Parts.LinearMetal;
using ForeSite.Designer.Commanding;
using Resolv.CMF;
using Resolv.CMF.Commanding;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.DataTypes;
using Resolv.CMF.Schema.RSCMFV1;
using Resolv.CMF.Schema.ValueTypes;

using ForeSite.Designer.ViewModel;
using ForeSite.Designer.Drawing;
using Resolv.CMF.Storage;
using Resolv.Extensions.System;

namespace ForeSite.Designer.BuildingModel
{
    public enum AwningRafterAttachmentLocation
    {
        EavePurlin,
        Column
    };


    public class AwningRoofGeometry
    {
        public AwningRoofGeometry(Awning awning, double elementsOffset = 1.0, GeometryType geometryType = GeometryType.AsConstructed)
        {
            if (geometryType == GeometryType.AsSupplied)
            {
                elementsOffset = 0.0;
            }

            this.LeftEndGeometry = new AwningEndGeometry(awning, ModelAxisDirection.Left, elementsOffset, geometryType);
            this.RightEndGeometry = new AwningEndGeometry(awning, ModelAxisDirection.Right, elementsOffset, geometryType);
        }

        public AwningEndGeometry LeftEndGeometry { get; private set; }
        public AwningEndGeometry RightEndGeometry { get; private set; }

        public AwningEndGeometry GetEndGeometry(ModelAxisDirection direction)
        {
            switch (direction)
            {
                case ModelAxisDirection.Left:
                    return this.LeftEndGeometry;

                case ModelAxisDirection.Right:
                    return this.RightEndGeometry;

                default:
                    throw new ArgumentOutOfRangeException("direction");
            }
        }
    }

    public class AwningEndGeometry
    {
        public AwningEndGeometry(Awning awning, ModelAxisDirection end, double elementsOffset = 1.0, GeometryType geometryType = GeometryType.AsConstructed)
        {
            this.Awning = awning;
            this.End = end;

            this.PortalFrame = awning.GetBoundingPortalFrame(end);

            double sheetRibHeight = this.Awning.RoofSheetingProfileRibDepth;
            if (double.IsNaN(sheetRibHeight))
                sheetRibHeight = 0.0;

            double endXDirection = (double) end.GetAxisIncrement();
            double roofX = (end == ModelAxisDirection.Left) ? awning.LeftXCoordinate : awning.RightXCoordinate;
            double roofOutsideZDirection = (double) awning.Orientation.GetAxisIncrement();



            this.GutterInnerTopPoint = this.RoofSheetOuterPoint;

            double roofInnerHOffset = 0.0;
            double roofInnerYOffset = 0.0;

            if (geometryType == GeometryType.AsConstructed && !awning.ObfuscatesShedGutter)
            {
                // Barn awning sheeting and flashings will be drawn from outside wall - but 
                // will be supplied to extend into wall ribs

                roofInnerHOffset = (awning.Building.WallSheetingProfileRibDepth + elementsOffset) * roofOutsideZDirection;
                roofInnerYOffset = (Math.Tan(awning.RoofPitchRadians) * Math.Abs(roofInnerHOffset)) * -1;
            }


            this.RoofSheetInnerPoint = new ModelPoint(roofX, awning.RoofApexHeight + roofInnerYOffset, awning.InnerZCoordinate + roofInnerHOffset);
            this.RoofSheetOuterPoint = new ModelPoint(roofX, awning.RoofBaseHeight, awning.OuterZCoordinate);


            this.HasBargeCap = awning.IsParentOfAwningFrameAt(awning.GetBoundingPortalFrame(end));
            if (this.HasBargeCap)
            {
                Awning neighbour = awning.GetNeighbourAwning(end);
                double roofJointZOffset = (neighbour != null)
                    ? neighbour.Width // Move outward from inside of awning to outside of neighbour
                    : 0.0; // Remain at inside of awning
                double roofJointYOffset = roofJointZOffset * (awning.RoofApexHeight - awning.RoofBaseHeight) / awning.Width;

                // This will either be the same as the inner point, or a point part way 
                // along the awning roof edge
                this.RoofSheetStepPoint = new ModelPoint(
                    roofX, 
                    awning.RoofApexHeight - roofJointYOffset, 
                    awning.InnerZCoordinate + ((double)awning.Orientation.GetAxisIncrement() * roofJointZOffset)
                );

                // Calculate points along "fold" of L flashing
                this.BargeCapFaceInnerTopPoint = this.RoofSheetStepPoint.MoveAndCopy(endXDirection * Building.BargeCapXOffset, sheetRibHeight + elementsOffset, 0.0);
                this.BargeCapFaceOuterTopPoint = this.RoofSheetOuterPoint.MoveAndCopy(endXDirection * Building.BargeCapXOffset, sheetRibHeight + elementsOffset, (roofOutsideZDirection * elementsOffset));

                // Get Barge Cap Flashing Profile
                this.BargeCapProfile = awning.Environment.GetEntityAs<LFlashing>(LFlashing.EntityType.ENTITYID_YLSM_BC);
                double bargeCapFaceHeight = Math.Cos(awning.RoofPitchRadians) * this.BargeCapProfile.ProfileDepth;

                // Calculate points at either end of L folds
                    // Vertical Face
                    this.BargeCapFaceOuterBottomPoint = this.BargeCapFaceOuterTopPoint.MoveAndCopy(0, -bargeCapFaceHeight, 0);
                    this.BargeCapFaceInnerBottomPoint = this.BargeCapFaceInnerTopPoint.MoveAndCopy(0, -bargeCapFaceHeight, 0);

                    // Horizontal Face
                    double bargeCapTopFaceOffset = (this.End == ModelAxisDirection.Left)
                                                       ? this.BargeCapProfile.ProfileBreadth
                                                       : -this.BargeCapProfile.ProfileBreadth;
                    this.BargeCapTopInnerInsidePoint = this.BargeCapFaceInnerTopPoint.MoveAndCopy(bargeCapTopFaceOffset, 0, 0);
                    this.BargeCapTopOuterInsidePoint = this.BargeCapFaceOuterTopPoint.MoveAndCopy(bargeCapTopFaceOffset, 0, 0);


                // Calculate gutter origins
                this.GutterInnerTopPoint = this.RoofSheetOuterPoint;
            } 
            else
            {
                // This awning abuts a wider neighbour, there is no flashing or barge capping, or "edge" to the roof
                this.RoofSheetStepPoint = this.RoofSheetOuterPoint;
                this.BargeCapProfile = null;

                this.BargeCapFaceOuterTopPoint = this.RoofSheetOuterPoint;
                this.BargeCapFaceInnerTopPoint = this.RoofSheetOuterPoint;
                this.BargeCapFaceInnerBottomPoint = this.RoofSheetOuterPoint;
                this.BargeCapFaceOuterBottomPoint = this.RoofSheetOuterPoint;
                this.BargeCapTopInnerInsidePoint = this.RoofSheetOuterPoint;
                this.BargeCapTopOuterInsidePoint = this.RoofSheetOuterPoint;

                this.GutterInnerTopPoint = this.RoofSheetOuterPoint;
            }

            //roofJointHeight = RoofBaseHeight + roofJointAdditionalHeight;
        }

        public Awning Awning { get; private set; }
        public ModelAxisDirection End { get; private set; }

        public PortalFrame PortalFrame { get; private set; }

        public LFlashing BargeCapProfile { get; set; }
        public ModelPoint BargeCapTopInnerInsidePoint { get; set; }
        public ModelPoint BargeCapTopOuterInsidePoint { get; set; }

        public ModelPoint BargeCapFaceInnerTopPoint { get; set; }
        public ModelPoint BargeCapFaceOuterTopPoint { get; set; }
        public ModelPoint BargeCapFaceInnerBottomPoint { get; set; }
        public ModelPoint BargeCapFaceOuterBottomPoint { get; set; }

        public double BargeCapLength
        {
            get { return this.BargeCapFaceInnerTopPoint.Subtract(this.BargeCapFaceOuterTopPoint).Length; }
        }

        public bool HasBargeCap { get; private set; }

        public Flashing AwningSideFlashingProfile { get; set; }
        public ModelPoint AwningSideFlashingInnerTopPoint { get; set; }
        public ModelPoint AwningSideFlashingOuterTopPoint { get; set; }
        public ModelPoint AwningSideFlashingInnerBottomPoint { get; set; }
        public ModelPoint AwningSideFlashingOuterBottomPoint { get; set; }

        public ModelPoint RoofSheetInnerPoint { get; set; }
        public ModelPoint RoofSheetOuterPoint { get; set; }

        // Where the awning abuts a narrower awning, this point is the inner 
        // "step" (i.e. the outermost point on the smaller neighbour awning roof sheet)
        public ModelPoint RoofSheetStepPoint { get; set; }


        public ModelPoint GutterInnerTopPoint { get; set; }
    }


    public abstract class Awning : DimensionedComponent, IAnchor, IGridlineCoordinateSource, IWallParentStructure, ISectionComponentRegionSource<FloorSection>, IRoofedStructure
    {
        private const double C_EAVE_PURLIN_MINLENGTH = 300.0;

        internal const string C_DIMENSIONNAME_WIDTH = "width";
        public static readonly string DimensionNameWidth = C_DIMENSIONNAME_WIDTH;


        #region Field Declarations

        protected PortalFrame _leftBoundFrame;
        protected PortalFrame _rightBoundFrame;
        //protected double _roofPitchDegrees;
        protected int _initialWidth;
        protected List<AwningPurlin> _purlins;
        protected ModelAxisDirection _orientation;
        protected int _index;

        protected bool _isDummyAwning = false;

        protected Gridline _gridlineInner;
        protected Gridline _gridlineOuter;
        protected Gridline _gridlineLeft;
        protected Gridline _gridlineRight;
        protected Gridline _gridlineBottom;
        protected Gridline _gridlineEave;
        protected Gridline _gridlineApex;

        #endregion



        #region Constructors

        protected Awning(CMFEnvironment environment, Guid domainEID, string className, EntityInitArgs args)
            : base(environment, domainEID, className, args)
        {
        }

        #endregion


        protected abstract string TitleBase { get; }

        protected override string DoGetTitle()
        {
            string orientation = (this.Orientation != ModelAxisDirection.NONE)
                                     ? this.Orientation.ToString()
                                     : "(Unknown Orientation)";

            return String.Concat(orientation, " ", this.TitleBase, " ",
                                 (this.LeftFrameIndex + 1).ToString(CultureInfo.InvariantCulture), "-",
                                 (this.RightFrameIndex + 1).ToString(CultureInfo.InvariantCulture));
        }


        #region CMF Properties

        /// <summary>
        /// Awning Number. 
        /// </summary>
        public int Index
        {
            get { return _index; }
            set
            {
                if (_index == value) 
                    return;

                _index = value;
                //RefreshName();
            }
        }


        public static AwningFrame GetAwningFrame(Building building, int frameIndex, ModelAxisDirection awningOrientation)
        {
            if (building == null || frameIndex < 0 || frameIndex >= building.Frames.Count)
                return null;

            PortalFrame portalFrame = building.Frames.GetValueAs<PortalFrame>(frameIndex);

            return portalFrame.GetAwningFrame(awningOrientation);
        }

        public AwningFrame GetAwningFrame(int frameIndex, bool includeOwnAwningFramesOnly = false)
        {
            AwningFrame result = GetAwningFrame(this.Building, frameIndex, this.Orientation);
            if (includeOwnAwningFramesOnly)
            {
                if (result != null && result.ParentAwning != this)
                    return null;
            }

            return result;
        }

        public PortalFrame GetBoundingPortalFrame(ModelAxisDirection direction)
        {
            switch (direction)
            {
                case ModelAxisDirection.Right:
                    return this.RightBoundingPortalFrame;

                case ModelAxisDirection.Left:
                    return this.LeftBoundingPortalFrame;

                default:
                    throw new ArgumentOutOfRangeException("direction");
            }
        }


        /// <summary>
        /// PortalFrame on the left end this awning is attached to (ie, the first frame)
        /// </summary>
        public PortalFrame LeftBoundingPortalFrame
        {
            get { return _leftBoundFrame; }
            set
            {
                if (_leftBoundFrame == value) 
                    return;

                AttachPropertyChangedEventHandler(value, _leftBoundFrame, this.OnEndFrameEntityPropertyChanged);

                this._leftBoundFrame = value;

                if (GridlineLeft != _leftBoundFrame.GridlineX)
                {
                    _gridlineLeft = _leftBoundFrame.GridlineX;
                }
            }
        }

        public AwningFrame LeftAwningFrame
        {
            get { return this.LeftBoundingPortalFrame.GetAwningFrame(this.Orientation); }
        }


        /// <summary>
        /// PortalFrame on the right end this awning is attached to (ie, the last frame)
        /// </summary>
        public PortalFrame RightBoundingPortalFrame
        {
            get { return _rightBoundFrame; }
            set
            {
                if (_rightBoundFrame == value) 
                    return;

                AttachPropertyChangedEventHandler(value, _rightBoundFrame, this.OnEndFrameEntityPropertyChanged);

                _rightBoundFrame = value;

                if (GridlineRight != _rightBoundFrame.GridlineX)
                {
                    _gridlineRight = RightBoundingPortalFrame.GridlineX;
                }
                    
            }
        }

        public AwningFrame RightAwningFrame
        {
            get { return this.RightBoundingPortalFrame.GetAwningFrame(this.Orientation); }
        }

        /// <summary>
        /// X coordinate of Left End
        /// </summary>
        public int LeftFrameIndex
        {
            get { return _leftBoundFrame.Index; }
        }

        /// <summary>
        /// X coordinate of Right End
        /// </summary>
        public int RightFrameIndex
        {
            get { return _rightBoundFrame.Index; }
        }

        /// <summary>
        /// Width of awning (i.e. distance out from the eave-line).
        /// </summary>
        public int Width
        {
            get { 
                // Read handling code
                // TODO: It would probably be better to avoid the call to "GetPropertyValue" during object initialisation. Perhaps 
                //       an InitPropertyValue() method should be implemented (which does not attempt to fetch previous value)
                
                return (int)(Math.Abs(GridlineOuter.Coordinate - GridlineInner.Coordinate)); 
            
            }
        }


        /// <summary>
        /// Returns TRUE if the awning contains walls that cause it to be considered an "enclosed" awning
        /// </summary>
        public bool ContainsEnclosingWalls
        {
            get
            {
                throw new NotImplementedException();
            }
        }




        public int InitialWidth
        {
            get { return _initialWidth; }
            set { _initialWidth = value; }
        }

        /// <summary>
        /// Height of awning (the awning roof apex height).
        /// To be overridden by derived implementation
        /// </summary>
        public abstract int RoofApexHeight { get; }


        public abstract int RoofBaseHeight
        {
            get; set;
        }

        public int RoofApexAdditionalHeight
        {
            get { return (int)(((double)Width) * Math.Tan(this.RoofPitchRadians)); }
        }

        public double Length
        {
            get { return RightXCoordinate - LeftXCoordinate; }
        }

        public double InnerZ
        {
            get { return GridlineInner.Coordinate; }
        }

        public double OuterZ
        {
            get { return GridlineOuter.Coordinate; }
        }

        #region Virtual Property

        public double RoofPitchDegrees
        {
            get
            {
                if (Building == null)        //TODO or return a NONE type?
                    throw new Exception("Awning Not initialised yet");

                return Building.AwningRoofPitchDegrees;
            }

            set
            {
                if (Building == null)
                    throw new Exception("Building Not initialised yet");

                Building.SetSimplePropertyValue(Building.EntityType.PROPNAME_AwningRoofPitchDegrees, value, PropertySetArgs.SystemSpecifiedValue); 
            }
        }

        #endregion

        public double RoofPitchRadians
        {
            get { return (double)RoofPitchDegrees * (Math.PI / 180); }
        }


        public double BargeCapVerticalOffset
        {
            get
            {
                return this.Building.RoofSheetingProfile.RibDepth * Math.Cos(this.RoofPitchRadians);
            }
        }


        /// <summary>
        /// Gets the furthest "out" coordinate from all awning columns in this awning
        /// </summary>
        public double AwningColumnsOuterZCoordinate
        {
            get { return this.GetAwningColumnsCoordinate(this.Orientation); }
        }

        /// <summary>
        /// Gets the furthest "in" coordinate from all awning columns in this awning
        /// </summary>
        public double AwningColumnsInnerZCoordinate
        {
            get { return this.GetAwningColumnsCoordinate(this.Orientation.ToInverse()); }
        }


        private double GetAwningColumnsCoordinate(ModelAxisDirection direction)
        {
                double directionMultiplier = (double)direction.GetAxisIncrement();

                double result = double.NaN;

                foreach (AwningFrame awningFrame in this.GetAwningFrames())
                {
                    if (awningFrame.Support == null || awningFrame.Support.SupportIsSpan)
                    {
                        continue;
                    }

                    double awningColumnCoordinate = awningFrame.Support.GetBoundingCoordinate(direction, ComponentBoundsType.OverallBounds);

                    if (
                        double.IsNaN(result)
                        ||
                        (awningColumnCoordinate * directionMultiplier) > (result * directionMultiplier))
                    {
                        result = awningColumnCoordinate;
                    }

                }

            // RETURN: Futhest out, or in, coordinate
            return result;
        }


        /// <summary>
        /// Gets all awning frames in this awning that are "owned" by the awning. If 
        /// this awning connects with a wider awning, then the frame at the join will 
        /// not be returned by this method (as it will be owned by the wider awning)
        /// </summary>
        /// <returns></returns>
        public IList<AwningFrame> GetAwningFrames()
        {
            List<AwningFrame> result = new List<AwningFrame>(this.RightFrameIndex - this.LeftFrameIndex + 1);

            int leftFrameIndex = this.LeftFrameIndex;
            int rightFrameIndex = this.RightFrameIndex;

            for (int i = leftFrameIndex; i <= rightFrameIndex; i++)
            {
                AwningFrame frame = this.GetAwningFrame(i);
                if (frame.ParentAwning == this)
                {
                    result.Add(frame);
                }
            }

            return result;
        }


        //public double BargeCapVerticalHeight
        //{
        //    get { return this.Building.BargeCapProfileHeight * Math.Cos(this.RoofPitchRadians); }
        //}

        //public double BargeCapProfileHeight
        //{
        //    get { return this.Building.BargeCapProfileHeight; }
        //}

        //public double BargeCapProfileWidth
        //{
        //    get { return this.Building.BargeCapProfileWidth; }
        //}

        /// <summary>
        /// Non user-editable property. Set by administrator
        /// </summary>
        public double RoofEndOverhangSize
        {
            get { return this.Building.RoofEndOverhangSize; }
        }

        /// <summary>
        /// Non user-editable property. Set by administrator
        /// </summary>
        public double GutterHeight
        {
            get { return this.Building.GutterInsideHeight; }
        }

        /// <summary>
        /// Non user-editable property. Set by administrator
        /// </summary>
        public double GutterWidth
        {
            get { return this.Building.GutterWidth; }
        }





        /// <summary>
        /// Specifies whether the awning is attached to the front, or the rear of the building
        /// </summary>
        public ModelAxisDirection Orientation
        {
            get { return _orientation; }
            set
            {
                if ((value != ModelAxisDirection.Front) && (value != ModelAxisDirection.Rear))
                {
                    throw new ArgumentException("Orientation must be either front, or rear");
                }

                _orientation = value;
            }
        }

        public abstract bool ObfuscatesShedGutter { get; }

        public abstract AwningRafterAttachmentLocation RafterAttachmentType { get; }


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
            return this.GridlineLeft;
        }
        protected override Gridline DoGetRightBoundingGridline(ComponentBoundsType boundsType)
        {
            return this.GridlineRight;
        }

        protected override Gridline DoGetRearBoundingGridline(ComponentBoundsType boundsType)
        {
            return (this.Orientation == ModelAxisDirection.Front) ? this.GridlineInner : this.GridlineOuter;
        }
        protected override Gridline DoGetFrontBoundingGridline(ComponentBoundsType boundsType)
        {
            return (this.Orientation == ModelAxisDirection.Front) ? this.GridlineOuter : this.GridlineInner;
        }

        protected override Gridline DoGetBottomBoundingGridline(ComponentBoundsType boundsType)
        {
            return this.GridlineBottom;
        }
        protected override Gridline DoGetTopBoundingGridline(ComponentBoundsType boundsType)
        {
            return this.GridlineApex;
        }



        public Gridline GridlineInner
        {
            get { return _gridlineInner; }
            set
            {
                Entity.AssignEntityReferenceWithEvents(ref _gridlineInner, value, OnBoundGridlineEntityPropertyChanged);
            }
        }

        public Gridline GridlineOuter
        {
            get { return _gridlineOuter; }
            set
            {
                Entity.AssignEntityReferenceWithEvents(ref _gridlineOuter, value, OnBoundGridlineEntityPropertyChanged);
            }
        }

        private void OnBoundGridlineEntityPropertyChanged(Entity sender, EntityPropertyChangedArgs e)
        {
            if (e.Property == null)
                return;

            switch (e.Property.Name)
            {
                case Gridline.EntityType.PROPNAME_Coordinate:
                case Gridline.EntityType.PROPNAME_RelativeSource:
                case SimpleGridline.EntityType.PROPNAME_RelativeOffset:
                    this.OnBoundsChanged();
                    break;
            }
        }

        public Gridline GridlineLeft
        {
            get { return _gridlineLeft; }
            set 
            {
                Gridline prevValue = _gridlineLeft;
                Entity.AssignEntityReferenceWithEvents(ref _gridlineLeft, value, OnBoundGridlineEntityPropertyChanged);
                if (prevValue == value)
                    return;

                if (!this.IsReading)
                {
                    PortalFrame frame = PortalFrame.FindPortalFrameUsingGridlineX(_gridlineLeft);

                    if (frame == null)
                        throw new Exception("Can not find PortalFrame associated with Gridline!");

                    this.LeftBoundingPortalFrame = frame;
                }

                
            }
        }

        public Gridline GridlineRight
        {
            get { return _gridlineRight; }
            set
            {
                Gridline prevValue = _gridlineRight;
                Entity.AssignEntityReferenceWithEvents(ref _gridlineRight, value, OnBoundGridlineEntityPropertyChanged);
                if (prevValue == value)
                    return;

                if (!this.IsReading)
                {
                    PortalFrame frame = PortalFrame.FindPortalFrameUsingGridlineX(_gridlineRight);

                    if (frame == null)
                        throw new Exception("Can not find PortalFrame associated with Gridline!");

                    this.RightBoundingPortalFrame = frame;                    
                }
            }
        }

        public Gridline GridlineBottom
        {
            get { return _gridlineBottom; }
            set
            {
                Entity.AssignEntityReferenceWithEvents(ref _gridlineBottom, value, OnBoundGridlineEntityPropertyChanged);
            }
        }

        public Gridline GridlineEave
        {
            get { return _gridlineEave; }
            set
            {
                Entity.AssignEntityReferenceWithEvents(ref _gridlineEave, value, OnBoundGridlineEntityPropertyChanged);
            }
        }

        public Gridline GridlineApex
        {
            get { return _gridlineApex; }
            set
            {
                Entity.AssignEntityReferenceWithEvents(ref _gridlineApex, value, OnBoundGridlineEntityPropertyChanged);
            }
        }

        #endregion


        #region Bounding Coordinate Implementation

        protected override double DoGetBoundingCoordinate(ModelAxisDirection direction, ComponentBoundsType boundsType)
        {
            switch (direction)
            {
                case ModelAxisDirection.Front:
                case ModelAxisDirection.Rear:
                    return (direction == this.Orientation)
                        ? this.OuterZCoordinate
                        : this.InnerZCoordinate;

                case ModelAxisDirection.Left:
                    return this.LeftXCoordinate;

                case ModelAxisDirection.Right:
                    return this.RightXCoordinate;

                case ModelAxisDirection.Bottom:
                    // TODO: Refine this to take into account bottom of all supports
                    return this.GridlineBottom.Coordinate;

                case ModelAxisDirection.Top:
                    return this.RoofApexHeight;
                    

                default:
                    throw new ArgumentOutOfRangeException("direction");
            }
        }

        #endregion // Bounding Coordinate Implementation





        #region Derived Properties

        /// <summary>
        /// Returns the Z difference between the top and bottom edges of the rafter 
        /// profile at either end (due to the rafter being angled). A rafter that 
        /// was horizontal would have a zero ZLength since the top and bottom edge 
        /// of the profile end would be directly above one another.
        /// </summary>
        protected double RafterProfileZDelta
        {
            get { return Math.Sin(this.RoofPitchRadians) * this.RafterMaterial.ProfileDepth; }
        }

        /// <summary>
        /// Returns the Y difference between the top and bottom edges of the 
        /// rafter (taken at any vertical slice through the rafter)
        /// </summary>
        protected double RafterProfileYDelta
        {
            get { return Math.Cos(this.RoofPitchRadians) * this.RafterMaterial.ProfileDepth; }
        }




        public virtual double RafterOutsideCenterYCoordinate
        {
            get { return this.RoofBaseHeight - (this.RafterProfileYDelta / 2); }
        }
        public virtual double RafterOutsideCenterZCoordinate
        {
            get
            {
                return this.OuterZCoordinate - ((this.Building.AwningPurlinMaterial.ProfileBreadth + (RafterProfileZDelta / 2)) * (double)this.Orientation.GetAxisIncrement());
            }
        }

        public abstract double RafterInsideCenterZCoordinate { get; }
        public abstract double RafterInsideCenterYCoordinate { get; }


        //// Rafter Length
        //public double RafterLength
        //{
        //    get
        //    {
        //        // STEP 1: Calculate bottom outside corner
        //        double roofPitch = this.RoofPitchRadians;
        //        //double offsetY = Math.Cos(roofPitch) * profileWidth;
        //        double offsetZ = Math.Sin(roofPitch) * this.Building.AwningRafterProfileDepth;

        //        return (this.Width - offsetZ) / Math.Cos(roofPitch);
        //    }
        //}



        public virtual double RafterLength
        {
            get
            {
                return
                    Math.Sqrt(
                        Math.Pow(Math.Abs(this.RafterOutsideCenterYCoordinate - this.RafterInsideCenterYCoordinate), 2)
                        +
                        Math.Pow(Math.Abs(this.RafterOutsideCenterZCoordinate - this.RafterInsideCenterZCoordinate), 2)
                        );
            }
        }


        public virtual CSectionSteel RafterMaterial
        {
            get
            {
                var result = this.Building.AwningRafterMaterial;
                if (result == null)
                    throw new Exception("AwningFrame not correctly initialised. There is no Awning Rafter Material defined");

                return result;
            }
        }


        public virtual CSectionSteel PurlinMaterial
        {
            get
            {
                var result = this.Building.AwningPurlinMaterial;
                if (result == null)
                    throw new Exception("AwningFrame not correctly initialised. There is no Awning Purlin Material defined");

                return result;
            }
        }



        public double RoofSheetingProfileCapWidth
        {
            get { return (this.Building != null) ? this.Building.RoofSheetingProfileRibWidth : double.NaN; }
        }

        public double RoofSheetingProfileWidth
        {
            get { return (this.Building != null) ? this.Building.RoofSheetingProfilePanWidth : double.NaN; }
        }

        public double RoofSheetingProfileRibDepth
        {
            get { return (this.Building != null) ? this.Building.RoofSheetingSheetingRibDepth : double.NaN; }
        }

        public bool IsParentOfAwningFrameAt(PortalFrame portalframe)
        {
            // STEP 1: Get reference to awning frame at appropriate side of shed
                AwningFrame awningFrame = portalframe.GetAwningFrame(this.Orientation);

            // RETURN: TRUE if this awning owns the awning frame, or FALSE if 
            //         another (neighbouring) awning owns the frame
            return (awningFrame != null) && awningFrame.ParentAwning.Equals(this);
        }



        public double LeftXCoordinate
        {
            get 
            {
                if (this.LeftAwningFrame == null)
                    return _leftBoundFrame.CenterXCoordinate;

                return IsParentOfAwningFrameAt(_leftBoundFrame)
                    ? this.LeftAwningFrame.RafterLeftXCoordinate 
                    : this.LeftAwningFrame.RafterRightXCoordinate;
            }
        }

        public double RightXCoordinate
        {
            get 
            {
                if (this.RightAwningFrame == null)
                    return _rightBoundFrame.CenterXCoordinate;

                return IsParentOfAwningFrameAt(_rightBoundFrame) 
                    ? this.RightAwningFrame.RafterRightXCoordinate 
                    : this.RightAwningFrame.RafterLeftXCoordinate;
            }
        }

        public double InnerZCoordinate
        {
            get
            {
                switch (_orientation) 
                {
                    case ModelAxisDirection.Front:
                        return Building.FrontZCoordinate;
                    case ModelAxisDirection.Rear:
                        return Building.RearZCoordinate;
                    default:
                        throw new Exception("Invalid Awning Orientation");
                }
            }
        }

        public double OuterZCoordinate
        {
            get
            {
                switch (_orientation)
                {
                    case ModelAxisDirection.Front:
                        return InnerZCoordinate + Width;
                    case ModelAxisDirection.Rear:
                        return InnerZCoordinate - Width;
                    default:
                        throw new Exception("Invalid Awning Orientation");
                }
            }
        }

        public double RearZCoordinate
        {
            get
            {
                switch (_orientation)
                {
                    case ModelAxisDirection.Front:
                        return InnerZCoordinate;
                    case ModelAxisDirection.Rear:
                        return OuterZCoordinate;
                    default:
                        throw new Exception("Invalid Awning Orientation");
                }
            }
        }

        public double FrontZCoordinate
        {
            get
            {
                switch (_orientation)
                {
                    case ModelAxisDirection.Front:
                        return OuterZCoordinate;
                    case ModelAxisDirection.Rear:
                        return InnerZCoordinate;
                    default:
                        throw new Exception("Invalid Awning Orientation");
                }
            }
        }

        /// <summary>
        /// Returns the Z-Coordinate for the point along the roof plane that crosses a particular 
        /// height (i.e. a point along the roof plane intersecting with a horizontal line of a 
        /// specified height).
        /// </summary>
        /// <param name="height">The height to intersect with the roof plane</param>
        /// <returns></returns>
        public double GetRoofProfileZCoordinateAtHeight(double height)
        {
            // STEP 1: Check Input
            if ((height < this.RoofBaseHeight) || (height > this.RoofApexHeight))
                throw new ArgumentException("Height is not within the roof", "height");

            // STEP 2: Determine height difference from apex (at Z=0) and the specified height
            double distanceY = this.RoofApexHeight - height;

            // STEP 3: Determine horizontal distance to reach specified height
            double offsetZ = distanceY / Math.Tan(this.RoofPitchRadians);

            // RETURN: Either positive or negative Z-Coordinate, depending on which roof plane was 
            //         selected. This could be changed if ever a non-symetrical roof profile were 
            //         to be implemented.
            if (Orientation == ModelAxisDirection.Front)
                return this.InnerZCoordinate + offsetZ;
            else
                return this.InnerZCoordinate - offsetZ;
        }

        #endregion





        #region FloorSection Regions

        public IList<SectionComponentRegion<FloorSection>> GetFloorSectionRegions()
        {
            var result = new List<SectionComponentRegion<FloorSection>>();

            if (this.IsRenderable)
            {
                // TEMP CODE: Always re-build list of existing floor sections
                this.Building.InavlidateFloorSectionsByAnchors();

                // Append floor sections / region info
                this.AppendSectionComponentRegions(result);
            }

            return result;
        }

        public void AppendSectionComponentRegions(List<SectionComponentRegion<FloorSection>> regions)
        {
            FloorSection.AppendSectionComponentRegions(regions, this, this.AppendFloorSectionComponentRegions_GetAnchor, this.LeftBoundingPortalFrame, this.RightBoundingPortalFrame);
        }

        private SectionComponentAnchor AppendFloorSectionComponentRegions_GetAnchor(ISectionComponentRegionSource<FloorSection> parentComponent, int frameIndex, ModelAxisDirection direction)
        {
            var building = this.Building;
            if (building == null)
                throw new InvalidOperationException("Cannot call AppendFloorSectionComponentRegions_GetAnchor() on an Awning with no building reference");

            switch (direction)
            {
                case ModelAxisDirection.Left:
                case ModelAxisDirection.Right:
                    AwningFrame frame = this.GetAwningFrame(frameIndex);
                    return new SectionComponentAnchor(frame, direction.ToInverse(), 0, false);

                case ModelAxisDirection.Front:
                case ModelAxisDirection.Rear:
                    return new SectionComponentAnchor(this, direction, 0, false);

                case ModelAxisDirection.Bottom:
                case ModelAxisDirection.Top:
                    return new SectionComponentAnchor(this, ModelAxisDirection.Bottom, 0, false);

                //case ModelAxisDirection.Bottom:
                //    return new SectionComponentAnchor(this, direction, 0, false);
                //case ModelAxisDirection.Top:
                //    return new SectionComponentAnchor(this, ModelAxisDirection.Bottom, 0, false);

                default:
                    throw new ArgumentOutOfRangeException("direction");
            }
        }


        public Gridline GetSectionComponentRegionSourceBoundingGridline(ModelAxisDirection direction, Type sectionComponentType)
        {
            if (sectionComponentType.IsAssignableFrom(typeof(FloorSection)))
            {
                switch (direction)
                {
                    case ModelAxisDirection.Left:
                        return this.LeftBoundingPortalFrame.GridlineX;

                    case ModelAxisDirection.Right:
                        return this.RightBoundingPortalFrame.GridlineX;

                    case ModelAxisDirection.Front:
                    case ModelAxisDirection.Rear:
                        return this.GetBoundingGridline(direction);

                    case ModelAxisDirection.Top:
                    case ModelAxisDirection.Bottom:
                        return this.GridlineBottom;
                }
            }

            throw new NotSupportedException(String.Format("Building does not support Section Component Regions of type {0}", sectionComponentType.Name));
        }

        #endregion // FloorSection Regions


        public override string ToString()
        {
            if (!this.IsRenderable)
                return base.ToString();

            var result = new StringBuilder("{");
            result.Append(this.Class.Title);
            result.Append(": ");

            result.Append("FrameIndexes=");
            result.Append(this.LeftFrameIndex);
            result.Append("...");
            result.Append(this.RightFrameIndex);
            result.Append(", ");

            result.Append("Orientation=");
            result.Append(this.Orientation);
            result.Append(", ");

            result.Append("Width=");
            result.Append(this.Width);
            result.Append(", ");

            result.Append("GridlineEave=");
            result.Append(this.GridlineEave);
            result.Append(", ");

            result.Append("Id=");
            result.Append(this.Id.ToString());

            result.Append("}");

            return result.ToString();
        }


        protected override void OnEntityPropertyAssigned(EntityPropertyChangedArgs e)
        {
            // STEP 1: Call on base functionality
                base.OnEntityPropertyAssigned(e);

            // STEP 2: Attach event listeners
                switch (e.Property.Name)
                {
                    case Component.EntityType.PROPNAME_Parent:
                        var eNative = e as SimplePropertyChangedArgs;
                        if (eNative != null)
                        {
                            var prev = eNative.PreviousValue != null ? eNative.PreviousValue.Value as Building : null;
                            var curr = eNative.NewValue != null ? eNative.NewValue.Value as Building : null;

                            //Detach event handler
                            if (prev != null)
                                prev.EntityPropertyChanged -= this.OnBuildingPropertyChanged;

                            //Attach event handler
                            if (curr != null)
                                curr.EntityPropertyChanged += this.OnBuildingPropertyChanged;
                        }
                        break;

                    case Awning.EntityType.PROPNAME_RightFrame:
                    case Awning.EntityType.PROPNAME_LeftFrame:
                        var changeArgsNative = (SimplePropertyChangedArgs)e;
                        PortalFrame oldFrame = (changeArgsNative.PreviousValue != null)
                                                   ? changeArgsNative.PreviousValue.GetValueAs((PortalFrame)null)
                                                   : null;
                        PortalFrame newFrame = (changeArgsNative.NewValue != null)
                                                   ? changeArgsNative.NewValue.GetValueAs((PortalFrame)null)
                                                   : null;

                        AttachPropertyChangedEventHandler(newFrame, oldFrame, OnEndFrameEntityPropertyChanged);
                        break;
                }
        }


        protected override void OnEntityPropertyChanged(EntityPropertyChangedArgs e)
        {
            // STEP 1: ABORT if nothing to do
                if (e.Property == null || this.IsBuildingModelReading)
                {
                    base.OnEntityPropertyChanged(e);
                    return;
                }
                
            // STEP 2: Respond to selected property changes
                // 2a) Look for property changes that affect bounds
                    switch (e.Property.Name)
                    {
                        case Awning.EntityType.PROPNAME_Width:
                        case Awning.EntityType.PROPNAME_RoofPitchDegrees:
                        case Awning.EntityType.PROPNAME_RightFrame:
                        case Awning.EntityType.PROPNAME_LeftFrame:
                            this.OnWallParentStructureBoundsChanged();
                            break;
                    }

                // 2b) Look for property changes that affect title
                switch (e.Property.Name)
                {
                    case Awning.EntityType.PROPNAME_Orientation:
                    case Awning.EntityType.PROPNAME_RightFrame:
                    case Awning.EntityType.PROPNAME_LeftFrame:
                    case Awning.EntityType.PROPNAME_GridlineRight:
                    case Awning.EntityType.PROPNAME_GridlineLeft:
                        this.RefreshTitle();
                        break;
                }


            
            // STEP 3: Call on base functionality after custom actions 
            //         run in previous step
                base.OnEntityPropertyChanged(e);
        }

        private void OnEndFrameEntityPropertyChanged(Entity sender, EntityPropertyChangedArgs entityPropertyChangedArgs)
        {
            if (entityPropertyChangedArgs.Entity != this.LeftBoundingPortalFrame && entityPropertyChangedArgs.Entity != this.RightBoundingPortalFrame)
                return;

            switch (entityPropertyChangedArgs.Property.Name)
            {
                case PortalFrame.EntityType.PROPNAME_Index:
                    this.RefreshTitle();
                    break;
            }
        }

        protected virtual void OnBuildingPropertyChanged(Entity sender, EntityPropertyChangedArgs e)
        {
            if (e.Entity != this.Parent)
                return;

            if (e.Property.Name == Building.EntityType.PROPNAME_AwningRoofPitchDegrees)
            {
                var property = this.Class.GetProperty(EntityType.PROPNAME_RoofPitchDegrees);
                OnEntityPropertyChanged(
                    new SimplePropertyChangedArgs(
                        this,
                        property,
                        new SimplePropertyValue(this, property, ((SimplePropertyChangedArgs)e).PreviousValue),
                        new SimplePropertyValue(this, property, ((SimplePropertyChangedArgs)e).NewValue),
                        EntityPropertyChangeType.ItemValueChanged,
                        e.Flags
                    )
                );
            }
        }


        #region IAnchor interface

        public event AnchorPositionChangedEventHandler AnchorPositionChanged;

        public double GetAnchorCoordinate(ModelAxisDirection edge)
        {
            switch(edge)
            {
                case ModelAxisDirection.Front:
                    return FrontZCoordinate;

                case ModelAxisDirection.Rear:
                    return RearZCoordinate;

                case ModelAxisDirection.Left:
                    return LeftXCoordinate;

                case ModelAxisDirection.Right:
                    return RightXCoordinate;

                case ModelAxisDirection.Top:
                    return RoofApexHeight;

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
                    return this.DoGetFrontBoundingGridline(ComponentBoundsType.OverallBounds);

                case ModelAxisDirection.Rear:
                    return this.DoGetRearBoundingGridline(ComponentBoundsType.OverallBounds);

                case ModelAxisDirection.Left:
                    return GridlineLeft;

                case ModelAxisDirection.Right:
                    return GridlineRight;

                case ModelAxisDirection.Top:
                    return GridlineApex;  

                case ModelAxisDirection.Bottom:
                    return GridlineBottom;

                default:
                    throw new ArgumentNullException("Invalid edge, edge must be Front, Rear, Left, Right, Top or Bottom", "edge");
            }
        }

        #endregion



        #region Helper methods

        public ModelSpanCollection GetAwningEndFlashingZSpans(ModelAxisDirection end)
        {
            if (end != ModelAxisDirection.Left && end != ModelAxisDirection.Right)
            {
                throw new ArgumentOutOfRangeException("end");
            }

            //// STEP 1: Get Walls along specified index
            //    Gridline axisGridline = this.GetBoundingGridline(end);
            //    IList<Wall> walls = Wall.GetWallsAlongAxis(this.Building, axisGridline, this.GridlineInner, this.GridlineOuter, ComponentInterferenceTestType.IntersectsOrAbutsComponent);

            //// STEP 2: Intialise ModelSpanCollection representing overall end span
            //    ModelSpanCollection result = new ModelSpanCollection(ModelAxis.Z, this.InnerZCoordinate, this.OuterZCoordinate);

            //// STEP 3: Subtract each intersecting wall's horizontal span
            //    foreach (Wall wall in walls)
            //    {
            //        if (wall.TopHeight != null && wall.TopHeight.Value < this.GridlineEave.Coordinate)
            //            continue;

            //        var wallBounds = wall.GetWallBounds(WallBoundsType.Sheeting, GeometryType.AsConstructed);
            //        wallBounds.Intersect();

            //        var horizontalSpan = new ModelSpan(wall.End1HCoordinate, wall.End2HCoordinate)
            //    }

            // STEP 1: Establish vertical height to test walls at
                double yCoordinate = this.GridlineEave.Coordinate - (this.RafterCrossSectionHeight/2.0);
            
            // STEP 2: Take slice through wall spans along axis between specified bounding gridlines on the perpendicular axis
                Gridline axisGridline = this.GetBoundingGridline(end);
                ModelSpanCollection wallCoverageHSpans = WallSpan.GetHorizontalSliceAlongAxis(this.Building, yCoordinate, axisGridline, this.GridlineInner, this.GridlineOuter, ComponentInterferenceTestType.IntersectsOrAbutsComponent);

            // STEP 3: Get overall range of awning flashing
                ModelSpanCollection result = new ModelSpanCollection(ModelAxis.Z, this.RearZCoordinate, this.FrontZCoordinate);

            // STEP 4: Subtract wall span horizontal ranges from overall awning range (leaving exposed area to be covered with flashing)
                result.Subtract(wallCoverageHSpans);

            return result;
        }

        public NumericBounds[] GetAwningEndFlashingLengths(ModelAxisDirection end)
        {
            // STEP 1: Get horizontal coordinate ranges where flashing is required
                ModelSpanCollection horizontalFlashingRanges = this.GetAwningEndFlashingZSpans(end);

            // STEP 2: ABORT if nothing to do
                if (horizontalFlashingRanges == null || horizontalFlashingRanges.Count == 0)
                {
                    return new NumericBounds[0];
                }

            // STEP 3: Convert horizontal coordinate ranges into lengths along rafter
                // TODO: If required for consistency, or for rendering, then we could ensure that lengths are always ordered in a predictable way for front and rear awnings (e.g. from inside to outside)
                double zOffset = horizontalFlashingRanges.Min;
                double zAdjustment = Math.Cos(this.RoofPitchRadians);

                NumericBounds[] result = new NumericBounds[horizontalFlashingRanges.Count];
                for (int index = 0; index < horizontalFlashingRanges.Count; index++)
                {
                    ModelSpan item = horizontalFlashingRanges[index];

                    // TODO: Use Trig to convert H distances to lengths on hypotenuse
                    result[index] = new NumericBounds(
                        (item.Min - zOffset) / zAdjustment,     // length of adjacent side divided by Cosine(roofPitch)
                        (item.Max - zOffset) / zAdjustment, ModelPoint.Precision
// length of adjacent side divided by Cosine(roofPitch)
                    );
                }

            // RETURN: Lengths of flashing
            return result;
        }


        public ModelSpanCollection GetAwningEaveFlashingXSpans()
        {
            // STEP 1: Establish vertical height to test walls at
                double yCoordinate = this.GridlineEave.Coordinate - (this.RafterCrossSectionHeight/2.0);
            
            // STEP 2: Take slice through wall spans along axis between specified bounding gridlines on the perpendicular axis
                ModelSpanCollection wallCoverageHSpans = WallSpan.GetHorizontalSliceAlongAxis(this.Building, yCoordinate, this.GridlineOuter, this.GridlineLeft, this.GridlineRight, ComponentInterferenceTestType.IntersectsOrAbutsComponent);

            // STEP 3: Get overall range of awning flashing
                ModelSpanCollection result = new ModelSpanCollection(ModelAxis.X, this.LeftXCoordinate, this.RightXCoordinate);

            // STEP 4: Subtract wall span horizontal ranges from overall awning range (leaving exposed area to be covered with flashing)
                result.Subtract(wallCoverageHSpans);

            return result;
        }

        public NumericBounds[] GetAwningEaveFlashingLengths()
        {
            // STEP 1: Get horizontal coordinate ranges where flashing is required
                ModelSpanCollection horizontalFlashingRanges = this.GetAwningEaveFlashingXSpans();

            // RETURN: model spans as numeric ranges
            return horizontalFlashingRanges.ToNumericRangeValues();
        }


        /*
        /// <summary>
        /// Updates the name property, based on the current index value
        /// </summary>
        public override void RefreshName()
        {
            //TODO: Let the subtypes (standard, barn) handle this or just have a generic name?
            SetSimplePropertyValue(Entity.EntityType.PROPNAME_Name, GetNameForIndex(_index), PropertySetArgs.SystemSpecifiedValue | PropertySetArgs.BypassValidation);
        }

        public static string GetNameForIndex(int index)
        {
            return ("Awning-" + index.ToString());
        }
        */

        #endregion



        /// <summary>
        /// Return an instantiated, uninitialised awning frame of the correct type for the awning
        /// </summary>
        /// <returns></returns>
        public abstract AwningFrame NewAwningFrame();



        #region ViewModel Generation

        public override void AppendModelPlanesForPlan(ModelPlaneCollection planes, DrawingController drawingController)
        {
            // STEP 1: Prepare values
            DrawingLayer layer = drawingController.DrawingLayers["building"];
            ModelPlane plane = null;

            //Work out the overhang size depending on the neighbouring awnings
            double leftX = LeftXCoordinate;
            double rightX = this.RightXCoordinate;
            //if (LeftFrameIndex == Building.Frames.FirstIndex)
            //    leftX -= (int)Building.GirtDepth;
            //if (RightFrameIndex == Building.Frames.LastIndex)
            //    rightX += (int)Building.GirtDepth;

            ModelPoint ApexLeft;
            ModelPoint ApexRight;
            ModelPoint BaseLeft;
            ModelPoint BaseRight;
            ModelPoint JointLeft;
            ModelPoint JointRight;

            int jointOffset;
            Awning neighbour;

            double flashingThickness = RoofEndOverhangSize;
            if (IsParentOfAwningFrameAt(_leftBoundFrame))
            {
                jointOffset = 0;
                neighbour = GetNeighbourAwningLeft();
                if (neighbour != null)
                {
                    jointOffset = neighbour.Width;
                    if (_orientation == ModelAxisDirection.Rear)
                        jointOffset = -jointOffset;
                }

                ApexLeft = new ModelPoint(leftX - flashingThickness, -100, InnerZ);
                BaseLeft = new ModelPoint(leftX - flashingThickness, -100, OuterZ);
                JointLeft = new ModelPoint(leftX - flashingThickness, -100, InnerZ + jointOffset);
            }
            else
            {
                ApexLeft = new ModelPoint(leftX + flashingThickness, -100, InnerZ);
                BaseLeft = new ModelPoint(leftX + flashingThickness, -100, OuterZ);
                JointLeft = BaseLeft;
            }

            if (IsParentOfAwningFrameAt(_rightBoundFrame))
            {
                jointOffset = 0;
                neighbour = GetNeighbourAwningRight();
                if (neighbour != null)
                {
                    jointOffset = neighbour.Width;
                    if (_orientation == ModelAxisDirection.Rear)
                        jointOffset = -jointOffset;
                }

                ApexRight = new ModelPoint(rightX + flashingThickness, -100, InnerZ);
                BaseRight = new ModelPoint(rightX + flashingThickness, -100, OuterZ);
                JointRight = new ModelPoint(rightX + flashingThickness, -100, InnerZ + jointOffset);
            }
            else
            {
                ApexRight = new ModelPoint(rightX - flashingThickness, -100, InnerZ);
                BaseRight = new ModelPoint(rightX - flashingThickness, -100, OuterZ);
                JointRight = BaseRight;
            }

            ModelPoint[] ptsRoofPlane = new ModelPoint[] {
                    BaseLeft,
                    BaseRight,
                    ApexRight,
                    ApexLeft
                };

            // STEP 2: Generate Roof Outline for awning
            plane = new ModelPlane(
                ptsRoofPlane,
                ModelAxisDirection.Top, ModelPlaneVisibility.SingleSided,
                this, layer, false,
                Colors.Transparent
            );

            plane.AddLine(
                    new ModelPoint[] {
                        JointLeft,        
                        BaseLeft,
                        BaseRight,
                        JointRight
                    },
                DrawingLineStyle.RoofOutline,
                false
            );

            planes.Add(plane);
        }



        public override void AppendModelPlanesForOrtho(ModelPlaneCollection planes, DrawingController drawingController)
        {
            const double DRAWING_OFFSET = 1.0;
            //return;

            // STEP 1: Get reference to parent building
                DrawingLayer layer = drawingController.DrawingLayers["building"];

                Building building = this.Building;
                if (building == null) 
                    return;

                var leftAwningFrame = this.LeftAwningFrame;
                var rightAwningFrame = this.RightAwningFrame;
                if (leftAwningFrame == null || rightAwningFrame == null)
                    return;


                Color roofColor = MetalFinish.GetDisplayColor(building.RoofSheetingFinish);
                Color gutterColor = MetalFinish.GetDisplayColor(building.GutterFinish);
                Color bargeCapColor = MetalFinish.GetDisplayColor(building.BargeCapFinishEffective);

            var awningGeometry = new AwningRoofGeometry(this);

            // STEP 3: Build Roof
                ModelPlane roofPlane = new ModelPlane(
                    new ModelPoint[] {
                                awningGeometry.LeftEndGeometry.RoofSheetOuterPoint,
                                awningGeometry.RightEndGeometry.RoofSheetOuterPoint,
                                awningGeometry.RightEndGeometry.RoofSheetInnerPoint,
                                awningGeometry.LeftEndGeometry.RoofSheetInnerPoint
                            },
                        new Vector3D(0, 1, (double)this.Orientation.GetAxisIncrement()), 
                        ModelPlaneVisibility.DoubleSided,
                        this, layer, true, roofColor, DrawingLineStyle.NONE
                    );

                // Eave Edge of roof sheet
                roofPlane.AddLine(
                        new ModelPoint[] {
                            awningGeometry.LeftEndGeometry.RoofSheetOuterPoint,
                            awningGeometry.RightEndGeometry.RoofSheetOuterPoint,
                        },
                    DrawingLineStyle.Outline,
                    false
                );

                // Left edge of roof sheet
                if (awningGeometry.LeftEndGeometry.HasBargeCap)
                {
                    roofPlane.AddLine(
                            new ModelPoint[] {
                            awningGeometry.LeftEndGeometry.RoofSheetStepPoint,
                            awningGeometry.LeftEndGeometry.RoofSheetOuterPoint,
                        },
                        DrawingLineStyle.Outline,
                        false
                    );
                }

                // Right edge of roof sheet
                if (awningGeometry.RightEndGeometry.HasBargeCap)
                {
                    roofPlane.AddLine(
                            new ModelPoint[] {
                            awningGeometry.RightEndGeometry.RoofSheetStepPoint,
                            awningGeometry.RightEndGeometry.RoofSheetOuterPoint,
                        },
                        DrawingLineStyle.Outline,
                        false
                    );
                }

                //This line is actually invisible for standard awning
                    if (!this.ObfuscatesShedGutter)
                    {
                        roofPlane.AddLine(
                                new ModelPoint[] {
                                    awningGeometry.LeftEndGeometry.RoofSheetInnerPoint,
                                    awningGeometry.RightEndGeometry.RoofSheetInnerPoint
                        },
                            DrawingLineStyle.Outline,
                            false
                        );
                    }

                // Draw Sheeting lines
                double hCoord = awningGeometry.LeftEndGeometry.RoofSheetInnerPoint.X;
                ModelShapes.BuildVerticalSheetingProfileLines(roofPlane, ModelAxis.X, 0.0, ref hCoord, awningGeometry.RightEndGeometry.RoofSheetOuterPoint.X, awningGeometry.LeftEndGeometry.RoofSheetOuterPoint.Y, awningGeometry.LeftEndGeometry.RoofSheetOuterPoint.Z, awningGeometry.LeftEndGeometry.RoofSheetInnerPoint.Y, awningGeometry.LeftEndGeometry.RoofSheetInnerPoint.Z, this.RoofSheetingProfileWidth, this.RoofSheetingProfileCapWidth);
                planes.Add(roofPlane);


            // STEP 4: Build Gutters + Flashing
                // 4a) Gutter
                    if (building.GutterProfile != null)
                    {
                        var guttersInfo = this.GetGuttersInfo(this.Orientation, GeometryType.AsConstructed);
                        foreach (var gutter in guttersInfo)
                        {
                            planes.Add(
                                ModelShapes.BuildGutter(this, layer, building.GutterProfile, gutter.GutterOrigin, gutter.GutterFaceDirection, gutter.GutterLength, gutterColor)
                            );

                            if (gutter.DownpipesInfo != null && building.DownpipeProfile != null)
                            {
                                foreach (var downpipe in gutter.DownpipesInfo)
                                {
                                    planes.Add(downpipe.GetModelPlanes(this, layer));
                                }
                            }
                        }
                    }
                    

                // 4b) Flashings
                    if (awningGeometry.LeftEndGeometry.HasBargeCap)
                    {
                        planes.Add(
                            ModelShapes.BuildBargeCap(
                                this, 
                                awningGeometry.LeftEndGeometry.BargeCapProfile,
                                awningGeometry.LeftEndGeometry.BargeCapFaceInnerTopPoint,
                                awningGeometry.LeftEndGeometry.BargeCapFaceOuterTopPoint,
                                ModelAxisDirection.Left, 
                                layer, 
                                bargeCapColor,
                                DrawingLineStyle.Outline
                            )
                        );
                    }
                    if (awningGeometry.RightEndGeometry.HasBargeCap)
                    {
                        planes.Add(
                            ModelShapes.BuildBargeCap(
                                this,
                                awningGeometry.RightEndGeometry.BargeCapProfile,
                                awningGeometry.RightEndGeometry.BargeCapFaceInnerTopPoint,
                                awningGeometry.RightEndGeometry.BargeCapFaceOuterTopPoint,
                                ModelAxisDirection.Right,
                                layer,
                                bargeCapColor,
                                DrawingLineStyle.Outline
                            )
                        );
                    }
                    //if (IsParentOfAwningFrameAt(_leftBoundFrame))
                    //{
                    //    AppendModelPlanes_BargeCap(Planes, awningGeometry.LeftEndGeometry.RoofSheetStepPoint, awningGeometry.LeftEndGeometry.RoofSheetOuterPoint, ModelAxisDirection.Left, layer, bargeCapColor, DrawingLineStyle.Outline);
                    //}

                    //if (IsParentOfAwningFrameAt(_rightBoundFrame))
                    //{
                    //    AppendModelPlanes_BargeCap(Planes, awningGeometry.RightEndGeometry.RoofSheetStepPoint, awningGeometry.RightEndGeometry.RoofSheetOuterPoint, ModelAxisDirection.Right, layer, bargeCapColor, DrawingLineStyle.Outline);
                    //}

            // STEP 5: Purlins
                double purlinProfileDepth = Building.AwningPurlinMaterial.ProfileDepth;
                double purlinProfileBreadth = Building.AwningPurlinMaterial.ProfileBreadth;
                double purlinProfileLip = Building.AwningPurlinMaterial.ProfileLip;

                double purlinOriginX = leftAwningFrame.RafterLeftXCoordinate;
                double purlinDestX = rightAwningFrame.RafterRightXCoordinate;
                double purlinLength = purlinDestX - purlinOriginX;
                double rotateX = 0;

                ModelPlane[] eavePurlinPlanes;
                ModelPoint eavePurlinOrigin;
                double eavePurlinZ = OuterZ - (((purlinProfileBreadth / 2) - DRAWING_OFFSET) * (int)this.Orientation.GetAxisIncrement());
                if (_orientation == ModelAxisDirection.Front)
                {
                    rotateX = 180;
                }

                eavePurlinOrigin = new ModelPoint(purlinOriginX, RoofBaseHeight - (purlinProfileDepth / 2), eavePurlinZ);
                eavePurlinPlanes = ModelShapes.BuildCSection(this, layer, eavePurlinOrigin, purlinLength, purlinProfileDepth, purlinProfileBreadth, purlinProfileLip, Colors.LightGray);
                ModelPlane.Rotate(eavePurlinPlanes, eavePurlinOrigin, rotateX, -90, 0);

                planes.Add(eavePurlinPlanes);

            //////////////BARN AWNING ONLY!!!!
            /*if (this is BarnAwning)
            {
                //Purling that bolt the barn awning to the shed portal frames
                //actually, does it use a joint panel instead?
                ModelPlane[] barnPurlinPlanes;
                ModelPoint barnPurlinOrigin;
                double barnPurlinZ = zValue + purlingProfileBreadth / 2;

                if (_orientation == ModelAxisDirection.Front)
                {
                    purlingXOffset = -purlingXOffset;
                    barnPurlinZ -= purlingProfileBreadth;
                    rotateX = 180;
                }

                barnPurlinOrigin = new ModelPoint(purlingOriginX + purlingXOffset, RoofApexHeight - (purlingProfileDepth / 2), barnPurlinZ);
                barnPurlinPlanes = ModelShapes.BuildCSection(this, layer, barnPurlinOrigin, purlingLength, purlingProfileDepth, purlingProfileBreadth, purlingProfileLip, Colors.LightGray);
                ModelPlane.Rotate(barnPurlinPlanes, barnPurlinOrigin, rotateX, -90, 0);

                Planes.Add(barnPurlinPlanes);
            }
            */
        }

        public double LeftBargeCapFaceXCoordinate
        {
            get { return this.LeftXCoordinate - this.Building.RoofEndOverhangSize; }
        }


        //private void AppendModelPlanes_BargeCap(ModelPlaneCollection planes, ModelPoint roofInnerOutsideTop, ModelPoint roofOuterOutsideTop, ModelAxisDirection awningEnd, DrawingLayer drawingLayer, Color fillColor, DrawingLineStyle outlineStyle)
        //{
        //    if (awningEnd.GetAxis() != ModelAxis.X)
        //        throw new ArgumentOutOfRangeException("awningEnd");

        //    if (roofInnerOutsideTop.X != roofOuterOutsideTop.X)
        //        throw new InvalidOperationException("Cannot call Awning.AppendModelPlanes_Bargecap with points that havbe different X components");

        //    var roofEndOffset = this.Building.RoofEndOverhangSize * (double)awningEnd.GetAxisIncrement();

        //    var bargeCapYHeight = this.BargeCapVerticalHeight;
        //    var bargeCapYOffset = this.BargeCapVerticalOffset;

        //    var insideXOffset = (double)awningEnd.AtHorizontalAngle(180).GetAxisIncrement() * this.BargeCapProfileWidth;

        //    var ptInnerOutsideTop = new ModelPoint(roofInnerOutsideTop.X + roofEndOffset, roofInnerOutsideTop.Y + bargeCapYOffset, roofInnerOutsideTop.Z);
        //    var ptOuterOutsideTop = new ModelPoint(roofOuterOutsideTop.X + roofEndOffset, roofOuterOutsideTop.Y + bargeCapYOffset, roofOuterOutsideTop.Z + (2.0 * (double)this.Orientation.GetAxisIncrement()));

        //    // End (Vertical) Face
        //    planes.Add(
        //        new ModelPlane(
        //            new ModelPoint[] {
        //                ptInnerOutsideTop,
        //                new ModelPoint(ptInnerOutsideTop.X, ptInnerOutsideTop.Y - bargeCapYHeight, ptInnerOutsideTop.Z), 
        //                new ModelPoint(ptOuterOutsideTop.X, ptOuterOutsideTop.Y - bargeCapYHeight, ptOuterOutsideTop.Z), 
        //                ptOuterOutsideTop
        //            },
        //            new Vector3D((double)awningEnd.GetAxisIncrement(), 0, 0),
        //            ModelPlaneVisibility.VisibleAllDirections,
        //            this,
        //            drawingLayer, true, fillColor, outlineStyle
        //        )
        //    );

        //    // Top Face
        //    var ptInnerInsideTop = new ModelPoint(ptInnerOutsideTop.X + insideXOffset, ptInnerOutsideTop.Y, ptInnerOutsideTop.Z);
        //    planes.Add(
        //        new ModelPlane(
        //            new ModelPoint[] {
        //                ptOuterOutsideTop,
        //                ptInnerOutsideTop,
        //                ptInnerInsideTop, 
        //                new ModelPoint(ptOuterOutsideTop.X + insideXOffset, ptOuterOutsideTop.Y, ptOuterOutsideTop.Z), 
        //            },
        //            new Vector3D(0, 1, (int)this.Orientation.GetAxisIncrement()),
        //            ModelPlaneVisibility.SingleSided,
        //            this,
        //            drawingLayer, true, fillColor, outlineStyle
        //        )
        //    );
        //}


        protected void AppendModelPlanes_EndFlashing(Building building,
            ModelPlaneCollection Planes, double X, double innerZ, double outerZ, ModelAxisDirection VisibleDirection,
            Component Component, DrawingLayer DrawingLayer, bool ObscuresPlanesBehind,
            Color FillColor, DrawingLineStyle OutlineStyle)
        {
            Vector3D faceDirection;

            if (VisibleDirection == ModelAxisDirection.Left)
                faceDirection = new Vector3D(-1, 0, 0);
            else if (VisibleDirection == ModelAxisDirection.Right)
                faceDirection = new Vector3D(1, 0, 0);
            else
                throw new ArgumentException("Unsupported direction", "VisibleDirection");

            double gutterWidth = GutterWidth;
            double gutterHeight = GutterHeight;

            double gutterOffset = 0;
            if (Orientation == ModelAxisDirection.Front)
                gutterOffset = gutterWidth;
            else if (Orientation == ModelAxisDirection.Rear)
                gutterOffset = -gutterWidth;


            Planes.Add(
                new ModelPlane(
                    new ModelPoint[] {
                        new ModelPoint( X, RoofApexHeight, innerZ),
                        new ModelPoint( X, RoofBaseHeight, outerZ),
                        new ModelPoint( X, RoofBaseHeight, outerZ + gutterOffset),
                        new ModelPoint( X, RoofBaseHeight - gutterHeight, outerZ + gutterOffset),
                        new ModelPoint( X, RoofBaseHeight - gutterHeight, outerZ),
                        new ModelPoint( X, RoofApexHeight - gutterHeight, innerZ)
                    },
                    faceDirection, ModelPlaneVisibility.SingleSided,
                    Component, DrawingLayer, ObscuresPlanesBehind, FillColor, OutlineStyle
                )
            );
        }

        #endregion



        #region Dimensioning Methods
        /// <summary>
        /// Gets a reference to the next "widest" awning on the same side of the shed as this awning.
        /// </summary>
        /// <returns>A reference to the next "widest" awning, or NULL if this awning is the narrowest on its side of the shed</returns>
        public Awning GetNextAwningIn()
        {
            Awning result = null;

            foreach (Awning awning in Building.Awnings.GetValuesEntitiesAs<Awning>())
            {
                if ((awning != this) && (awning.Orientation == this.Orientation))
                {
                    if (awning.Width < (this.Width - ModelPoint.Precision))
                    {
                        if ((result == null) || (awning.Width > result.Width))
                        {
                            // Current awning width is "closer" to the width of this awning
                            result = awning;
                        }
                    }
                }
            }

            return result;
        }

        /// <summary>
        /// Gets a reference to the next "tallest" awning on the same side of the shed as this awning.
        /// </summary>
        /// <returns>A reference to the next "tallest" awning, or NULL if this awning is the shortest on its side of the shed</returns>
        public Awning GetNextAwningDown()
        {
            Awning result = null;

            foreach (Awning awning in Building.Awnings.GetValuesEntitiesAs<Awning>())
            {
                if ((awning != this) && (awning.Orientation == this.Orientation))
                {
                    if (awning.RoofBaseHeight < this.RoofBaseHeight)
                    {
                        if ((result == null) || (awning.RoofBaseHeight > result.RoofBaseHeight))
                        {
                            result = awning;
                        }
                    }
                }
            }

            return result;
        }


        public Awning GetNeighbourAwning(ModelAxisDirection direction)
        {
            switch (direction)
            {
                case ModelAxisDirection.Left:
                    return this.GetNeighbourAwningLeft();

                case ModelAxisDirection.Right:
                    return this.GetNeighbourAwningRight();

                default:
                    throw new ArgumentOutOfRangeException("direction", "Awning.GetNeighborAwning only supports right and left directions");
            }
        }

        /// <summary>
        /// Gets a reference to the next awning left of this awning. Returns NULL if there are no awnings to the left
        /// </summary>
        /// <returns></returns>
        public Awning GetNextAwningLeft()
        {
            return _leftBoundFrame.GetNextAwningLeft(_orientation);
        }

        /// <summary>
        /// Gets a reference to the next awning right of this awning. Returns NULL if there are no awnings to the right
        /// </summary>
        /// <returns></returns>
        public Awning GetNextAwningRight()
        {
            return _rightBoundFrame.GetNextAwningRight(_orientation);
        }

        /// <summary>
        /// Gets a reference to the next awning left of this awning which ALSO must be right next to us (connected). 
        /// Returns NULL if there are no awnings to the immediate left
        /// </summary>
        /// <returns></returns>
        public Awning GetNeighbourAwningLeft()
        {
            Awning leftAwning = GetNextAwningLeft();
            if (leftAwning == null)
                return null;
            else
            {
                if (leftAwning.RightBoundingPortalFrame.Equals(_leftBoundFrame))
                    return leftAwning;
                else
                    return null;
            }
        }

        /// <summary>
        /// Gets a reference to the next awning right of this awning which ALSO must be right next to us (connected). 
        /// Returns NULL if there are no awnings to the immediate right
        /// </summary>
        /// <returns></returns>
        public Awning GetNeighbourAwningRight()
        {
            Awning rightAwning = GetNextAwningRight();
            if (rightAwning == null)
                return null;
            else
            {
                if (rightAwning.LeftBoundingPortalFrame.Equals(_rightBoundFrame))
                    return rightAwning;
                else
                    return null;
            }
        }

        public override string[] GetAvailableDimensionNames()
        {
            return new string[] { 
                "Width", 
                "Length", 
                "Height", 
                "ApexHeight", 
                "LeftDistribution",     // Distance from the left edge of the awning to the next "point of interest" - this could be the left end of the shed, or the right edge of another awning to the left.
                "RightDistribution",    // Distance from the right edge of the awning to the next "point of interest" (see LeftDistribution for explanation)
                "WidthAdditive",        // Width from next thinnest awning, or side of shed
                "HeightAdditive",       // Height from next shortest awning
                "WidthGrapple",
                "LengthGrapple",
                "LeftDistributionGrapple",
                "RightDistributionGrapple"
            };
        }

        //TODO: Need to take into consideration if there are any walls enclosing the awning AND the WallAlignment 
        //Outside vs. Flush
        protected double GridlineOffsetLeftFrame()
        {
            if (IsParentOfAwningFrameAt(_leftBoundFrame))
                return -(Building.FramingProfileBreadth / 2 + Building.GirtDepth);
            else
                return (Building.FramingProfileBreadth / 2 + Building.GirtDepth); 
        }

        protected double GridlineOffsetRightFrame()
        {
            if (IsParentOfAwningFrameAt(_rightBoundFrame))
                return (Building.FramingProfileBreadth / 2 + Building.GirtDepth);
            else
                return -(Building.FramingProfileBreadth / 2 + Building.GirtDepth);
        }

        //Reluctant to expose this as public, but appears the awning tool need it to adjust the dummy
        public PropertySetResult SetNewOuterGridlineViaLength(double length, Resolv.CMF.PropertySetArgs propertySetArgs)
        {
            return setNewOuterGridline(null, length, propertySetArgs);
        }

        //TODO: Check and re-arrange "eave" gridline if necessary - eave gridline may change or change order in it's collection
        //When we modify the awning width
        private PropertySetResult setNewOuterGridline(Gridline newGridline, double newCoord, Resolv.CMF.PropertySetArgs propertySetArgs)
        {
            PropertySetResult propSetResult = null;
            if (newGridline != null)
                propSetResult = SetSimplePropertyValue(Awning.EntityType.PROPNAME_GridlineOuter, newGridline, propertySetArgs);
            else
            {
                Grid grid = Building.Grid;
                Class simpleGridlineType = this.Environment.Classes[SimpleGridline.EntityType.CMF_CLASSID];
                //TODO: we should add some kind of tolerance, so any gridlines that comes within the dampened area should be considered as the one to find
                Gridline gridline = grid.FindGridlineByCoordinate(ModelAxis.Z, newCoord, simpleGridlineType);
                if (gridline == null)
                {
                    gridline = grid.RegisterNewSimpleGridlineWithCoord(ModelAxis.Z, _gridlineInner, newCoord);
                    //TODO: See if we can amke the RegisterNewSimpleGridlineWithCoord return PropertySetResult?
                    propSetResult = new PropertySetResult(OperationResult.Success, null);
                }
                else
                {
                    propSetResult = SetSimplePropertyValue(Awning.EntityType.PROPNAME_GridlineOuter, gridline, propertySetArgs);
                    //throw new Exception("Gridline already exist at the new coordinate, the grapple should snapped to it. Check Grapple code");//
                }

                this.SetSimplePropertyValue(Awning.EntityType.PROPNAME_GridlineOuter, gridline, propertySetArgs);

            }

            return propSetResult;
        }

        private PropertySetResult setNewEndGridline(DimensionEnd end, Gridline newGridline, Resolv.CMF.PropertySetArgs propertySetArgs)
        {
            PropertySetResult propSetResult;
            if (end == DimensionEnd.End1)
                propSetResult = SetSimplePropertyValue(Awning.EntityType.PROPNAME_GridlineLeft, newGridline, propertySetArgs);
            else if (end == DimensionEnd.End2)
                propSetResult = SetSimplePropertyValue(Awning.EntityType.PROPNAME_GridlineRight, newGridline, propertySetArgs);
            else
                throw new Exception("Invalid DimensionEnd");

            refreshAwningFrames(Orientation);

            return propSetResult;
        }

        //Temp, until the formatter takes over.
        private void refreshAwningFrames(ModelAxisDirection orientation)
        {
            for (int i = 0; i <= Building.Frames.Count - 1; i++)
            {
                PortalFrame portalFrame = Building.Frames.GetValueAs<PortalFrame>(i);
                AwningFrame awningFrameExisting = portalFrame.GetAwningFrame(orientation);

                Awning awningFrameParent = portalFrame.FindParentAwningForAwningFrame(orientation);


                if (awningFrameParent == null)
                {
                    if (awningFrameExisting != null)
                        portalFrame.RemoveAwningFrame(orientation);
                }
                else
                {
                    if(awningFrameExisting == null) //create a new one
                    {
                        portalFrame.AddNewAwningFrame(awningFrameParent);
                    }
                    else //check existing and reassign if necessary
                    {
                        // The portal frame has said that our new awning should be considered the 
                        // parent. Switch the awning frame parent awning
                        awningFrameExisting.ParentAwning = awningFrameParent;

                        // Update the open face direction to suit the new parent
                        // TODO: This is the sort of thing that could be carried out by a formatter 
                        //       (since you could construct a building with the awning frame facing 
                        //       in either direction)
                        if (awningFrameExisting.IsLeftEndFrame)
                            awningFrameExisting.SetSimplePropertyValue(AwningFrame.EntityType.PROPNAME_RafterOpenFaceDirection, (int)ModelAxisDirection.Left, PropertySetArgs.SystemSpecifiedValue);

                        if (awningFrameExisting.IsRightEndFrame)
                            awningFrameExisting.SetSimplePropertyValue(AwningFrame.EntityType.PROPNAME_RafterOpenFaceDirection, (int)ModelAxisDirection.Right, PropertySetArgs.SystemSpecifiedValue);
                    }
                }

            }

        }

        public override PropertySetResult SetGrappleEnd(string name, DimensionEnd end, Gridline newGridline, double newCoord, Resolv.CMF.PropertySetArgs propertySetArgs)
        {
            PropertySetResult propSetResult;
            switch (name.ToLower())
            {
                case "widthgrapple":
                    propSetResult = setNewOuterGridline(newGridline, newCoord, propertySetArgs);
                    break;

                case "lengthgrapple":
                    if (newGridline == null)
                        throw new Exception("End Gridline must not be null - they should be one of the snapped Portalframe X Gridlines.");
                    propSetResult = setNewEndGridline(end, newGridline, propertySetArgs);
                    break;

                default:
                    throw new ArgumentException(String.Format("No such dimension name '{0}'", name), "name");
            }

            return propSetResult;
        }


        public override DimensionBase GetDimensionInstance(string name, DrawingController controller)
        {
            DimensionBase dim = null;
            Grid grid = Building.Grid;            
            Gridline end1 = null; 
            Gridline end2 = null;
            Awning awningNext = null;

            switch (name.ToLower())
            {
                case "length": //TODO: How to set up the sizing mode? Chnages to chis dimension means assigning new gridlines...
                    dim = grid.GetDimensionInstance(GridlineLeft, GridlineRight, DimensionEndType.Movable, DimensionEndType.Movable, null);
                    dim.SizingMode = DimensionSizingMode.FullyFlexible;
                    dim.End1Offset = GridlineOffsetLeftFrame();
                    dim.End2Offset = GridlineOffsetRightFrame();
                    dim.LinkedComponent = this;
                    if (RightBoundingPortalFrame.Index == Building.Frames.Count - 1)
                        ((GridDimension)dim).LengthDistribution = 1;
                    return dim;

                case "width":
                    dim = grid.GetDimensionInstance(GridlineInner, GridlineOuter, DimensionEndType.Movable, DimensionEndType.Movable, null);
                    dim.SizingMode = DimensionSizingMode.FullyFlexible;
                    dim.LengthMaximum = 5000;  // Test Code: Maximum size of shed, 50m
                    dim.LengthMinimum = 1000;
                    dim.LinkedComponent = this;
                    return dim;

                case "height":
                    if (this is BarnAwning)
                    {
                        dim = grid.GetDimensionInstance(GridlineBottom, GridlineEave, DimensionEndType.Fixed, DimensionEndType.Movable, null);
                        dim.SizingMode = DimensionSizingMode.FullyFlexible;
                    }
                    else
                    {
                        dim = grid.GetDimensionInstance(GridlineBottom, GridlineEave, DimensionEndType.Fixed, DimensionEndType.Fixed, null);
                        dim.SizingMode = DimensionSizingMode.NONE;
                    }
                    dim.LengthMaximum = 6000;  // Test Code: Maximum size of shed, 50m
                    dim.LengthMinimum = 500;
                    dim.LinkedComponent = this;
                    return dim;

                case "apexheight":
                    dim = grid.GetDimensionInstance(GridlineBottom, GridlineApex, DimensionEndType.Fixed, DimensionEndType.Movable, null);
                    dim.SizingMode = DimensionSizingMode.NONE;
                    dim.LinkedComponent = this;
                    return dim;

                case "leftdistribution":
                    end2 = GridlineLeft;

                    awningNext = this.GetNextAwningLeft();
                    if (awningNext == null)
                        end1 = (Building.Frames[0] as PortalFrame).GridlineX;
                    else
                        end1 = awningNext.GridlineRight;

                    dim = grid.GetDimensionInstance(end1, end2, DimensionEndType.Movable, DimensionEndType.Movable, null);
                    dim.SizingMode = DimensionSizingMode.FullyFlexible;
                    if (awningNext != null)
                        ((GridDimension)dim).End1Offset = awningNext.GridlineOffsetRightFrame();
                    else
                        ((GridDimension)dim).End1Offset = -((Building.Frames[0] as PortalFrame).GridlineX.Coordinate - Building.GridlineLeft.Coordinate);

                    ((GridDimension)dim).End2Offset = GridlineOffsetLeftFrame();
                    dim.LinkedComponent = this;
                    return dim;

                case "rightdistribution":
                    end1 = GridlineRight;

                    awningNext = this.GetNextAwningRight();
                    if (awningNext == null)
                        end2 = (Building.Frames[Building.Frames.Count - 1] as PortalFrame).GridlineX;
                    else
                        end2 = awningNext.GridlineLeft;

                    dim = grid.GetDimensionInstance(end1, end2, DimensionEndType.Movable, DimensionEndType.Movable, null);
                    dim.SizingMode = DimensionSizingMode.FullyFlexible;
                    ((GridDimension)dim).End1Offset = GridlineOffsetRightFrame();
                    if (awningNext != null)
                        ((GridDimension)dim).End2Offset = awningNext.GridlineOffsetLeftFrame();
                    else
                    {
                        ((GridDimension)dim).End2Offset = Building.GridlineRight.Coordinate - (Building.Frames[Building.Frames.Count - 1] as PortalFrame).GridlineX.Coordinate;
                        ((GridDimension)dim).LengthDistribution = 1;
                    }
                    dim.LinkedComponent = this;
                    return dim;

                case "widthadditive":
                    end2 = GridlineOuter;

                    awningNext = this.GetNextAwningIn();
                    if (awningNext == null)
                        end1 = GridlineInner;
                    else
                        end1 = awningNext.GridlineOuter;

                    dim = grid.GetDimensionInstance(end1, end2, DimensionEndType.Fixed, DimensionEndType.Movable, null);
                    dim.SizingMode = DimensionSizingMode.FullyFlexible;
                    dim.LinkedComponent = this;
                    return dim;

                case "heightadditive":
                    end2 = GridlineEave;

                    awningNext = this.GetNextAwningDown();
                    if (awningNext == null)
                        end1 = GridlineBottom;
                    else
                        end1 = awningNext.GridlineEave;

                    dim = grid.GetDimensionInstance(end1, end2, DimensionEndType.Fixed, DimensionEndType.Movable, null);
                    dim.SizingMode = DimensionSizingMode.FullyFlexible;
                    dim.LinkedComponent = this;
                    return dim;


                case "lengthgrapple":
                    throw new Exception("Should be handled by derived class");
                  
                case "widthgrapple":
                    {

                        dim = new GridlineGrapple(GridlineInner, GridlineOuter, DimensionEndType.Fixed, DimensionEndType.Movable, ModelAxis.Z, "WidthGrapple", this);
                        List<Gridline> stops = new List<Gridline>();                        
                        if (Orientation == ModelAxisDirection.Rear)
                        {
                            for (int i = 0; i < Building.GridlineRear.Index; i++)
                                stops.Add(Building.Grid.GridlinesZ[i] as Gridline);
                        }
                        else
                        {
                            for (int i = Building.GridlineFront.Index + 1; i < Building.Grid.GridlinesZ.Count; i++)
                                stops.Add(Building.Grid.GridlinesZ[i] as Gridline);
                        }

                        ((GridlineGrapple)dim).GridlineStops = stops;
                        //dim.SnappingTolerance = 30;
                        dim.LengthMinimum = 1000;
                        dim.LengthMaximum = 4000;
                        dim.SizingMode = DimensionSizingMode.FullyFlexible | DimensionSizingMode.Draggable;
                        dim.LinkedComponent = this;
                        return dim;
                    }

                // Gets dimension to next column in (an awning column on the same side of the shed, or the portal frame columns)
                case "columnszdistribution":
                    {
                        awningNext = this.GetNextAwningIn();

                        double end1Coord = (awningNext == null)
                            ? this.Building.Frames.GetValueAs<PortalFrame>(0).GetSupport(this.Orientation).GetBoundingCoordinate(this.Orientation)
                            : awningNext.AwningColumnsOuterZCoordinate;

                        double end2Coord = this.AwningColumnsInnerZCoordinate;

                        if (double.IsNaN(end1Coord) || double.IsNaN(end2Coord))
                        {
                            return null;
                        }

                        Dimension result = new Dimension(end1Coord, end2Coord, ModelAxis.Z, name, this);
                        result.IsInteractive = false;
                        return result;

                    }

                case "columnszsize":
                {
                        double end1Coord = this.AwningColumnsInnerZCoordinate;
                        double end2Coord = this.AwningColumnsOuterZCoordinate;
                        if (double.IsNaN(end1Coord) || double.IsNaN(end2Coord))
                        {
                            return null;
                        }


                        Dimension result = new Dimension(
                            end1Coord: this.AwningColumnsInnerZCoordinate,
                            end2Coord: this.AwningColumnsOuterZCoordinate,
                            direction: ModelAxis.Z,
                            name: name,
                            component: this
                        );
                        result.IsInteractive = false;
                        return result;
                    }


                default:
                    return base.GetDimensionInstance(name, controller);
            }
        }


        public override string[] GetLinkedDimensionIds(string name)
        {
            return base.GetLinkedDimensionIds(name);
        }

        #endregion


        #region Component Deletion

        protected override bool DoGetIsThisRemovable()
        {
            // TEST 1: Does this awning contain any walls?
                if (this.ContainsWalls)
                    return false;

            // RETURN: Deletable
            return true;
        }

        protected override Command DoGetThisRemovalCommand()
        {
            return new AwningRemoveCommand("Remove Awning", "", this.Building, this);
        }

        #endregion // Component Deletion


        #region IGridlineCoordinateSource interface

        protected void processCommonGridlineRequest(Gridline gridline)
        {
            if (gridline == GridlineInner)
                throw new Exception("Invalid Request. Awning's InnerGridline should use Building as a CoordinateSource.");
            else if (gridline == GridlineOuter)
                throw new Exception("Invalid Request. Awning's OuterGridline should be a coordinate based gridline.");
            else if (gridline == GridlineLeft)
                throw new Exception("Invalid Request. Awning's LeftGridline should use PortalFrame as a CoordinateSource.");
            else if (gridline == GridlineRight)
                throw new Exception("Invalid Request. Awning's RightGridline should use PortalFrame as a CoordinateSource.");
            else if (gridline == GridlineBottom)
                throw new Exception("Invalid Request. Awning's BottomGridline should use Building as a CoordinateSource.");
        }

        public abstract double GetCoordinate(Gridline gridline);
        public abstract PropertySetResult SetCoordinate(Gridline gridline, double coordinate, PropertySetArgs propertySetArgs);


        public virtual double CoordinateSourceToCoordinate(Gridline gridline, double propertyValue)
        {
            // Default
            return propertyValue;
        }

        public virtual double CoordinateSourceToPropertyValue(Gridline gridline, double coordinate)
        {
            // Default
            return coordinate;
        }

        #endregion


        //TODO: Find a way to prevent new gridlines being created and addded if an exisiting one is already in place 
        //(mostly due to loading exisiting design)
        protected override void InitializeComponentSourceGridlines(Grid grid)
        {
            PropertySetArgs propSetArgs = PropertySetArgs.BypassValidation | PropertySetArgs.SystemSpecifiedValue | PropertySetArgs.SuppressChangeNotifications;
            base.InitializeComponentSourceGridlines(grid);

            this.SetSimplePropertyValue(Awning.EntityType.PROPNAME_GridlineLeft, LeftBoundingPortalFrame.GridlineX, propSetArgs);
            this.SetSimplePropertyValue(Awning.EntityType.PROPNAME_GridlineRight, RightBoundingPortalFrame.GridlineX, propSetArgs);
            this.SetSimplePropertyValue(Awning.EntityType.PROPNAME_GridlineBottom, Building.GridlineBottom, propSetArgs);

            double relativeOffset = 0;
            if (Orientation == ModelAxisDirection.Rear)
            {
                this.SetSimplePropertyValue(Awning.EntityType.PROPNAME_GridlineInner, Building.GridlineRear, propSetArgs);
                relativeOffset = -InitialWidth;
            }
            else if (Orientation == ModelAxisDirection.Front)
            {
                this.SetSimplePropertyValue(Awning.EntityType.PROPNAME_GridlineInner, Building.GridlineFront, propSetArgs);
                relativeOffset = InitialWidth;
            }

            //YingZ: This (the if statement) is a temp hack - we will need to re-think and probably disable InitializeComponentSourceGridlines method call
            //if a component is loaded from a file.
            if (this.GridlineOuter == null)
            {
                Class simpleGridlineType = this.Environment.Classes[SimpleGridline.EntityType.CMF_CLASSID];
                Gridline gridline = grid.FindGridlineByCoordinate(_gridlineInner, relativeOffset, simpleGridlineType);
                if (gridline == null)
                {
                    gridline = grid.RegisterNewSimpleGridlineWithOffset(ModelAxis.Z, _gridlineInner, relativeOffset);
                    gridline.PrimaryWallDirection = Orientation;
                    gridline.PrimaryWallDirectionModifiable = false;
                }

                this.SetSimplePropertyValue(Awning.EntityType.PROPNAME_GridlineOuter, gridline, propSetArgs);
            }
        }


        #region IWallParentStructure

        public bool ContainsWalls
        {
            get
            {
                // STEP 1: Get Gridline Indicies
                    var xGridlinesMinIdx = this.GetBoundingGridline(ModelAxisDirection.Left).Index;
                    var xGridlinesMaxIdx = this.GetBoundingGridline(ModelAxisDirection.Right).Index;

                    var zGridlinesMinIdx = this.GetBoundingGridline(ModelAxisDirection.Rear).Index;
                    var zGridlinesMaxIdx = this.GetBoundingGridline(ModelAxisDirection.Front).Index;

                // STEP 2: Adjust "inner" gridline outside of main building to avoid picking up 
                //         building side-walls as part of the awning
                    switch (this.Orientation)
                    {
                        case ModelAxisDirection.Front:
                            zGridlinesMinIdx++;
                            break;

                        case ModelAxisDirection.Rear:
                            zGridlinesMaxIdx--;
                            break;

                        default:
                            throw new InvalidOperationException("Cannot call IWallParentStructure.ContainsWalls on an awning that has not been initialised with a valid orientation");
                    }
                    if (zGridlinesMaxIdx < zGridlinesMinIdx)
                        throw new InvalidOperationException("IWallParentStructure.ContainsWalls called on invalid awning (with front and rear linked to the same gridline)");

                // STEP 3: Perform interference test
                    return this.DoComponentInterferenceTestByBoundingGridlines(
                        this.Building.Walls.GetValuesAs<Component>(), ComponentInterferenceTestType.IntersectsOrAbutsComponent, ComponentBoundsType.OverallBounds,
                        true, xGridlinesMinIdx, xGridlinesMaxIdx,
                        true, zGridlinesMinIdx, zGridlinesMaxIdx,
                        false, -1, -1,
                        null
                    );
            }
        }


        /// <summary>
        /// Returns constraining geometry that specifies the largest possible wall 
        /// along the specified gridline.
        /// </summary>
        /// <param name="boundsType"></param>
        /// <param name="geometryType"></param>
        /// <param name="axis"></param>
        /// <param name="axisGridline"></param>
        /// <param name="axisGridlineOffset"></param>
        /// <param name="wallFaceDirection"></param>
        /// <returns></returns>
        public WallSectionCollection GetWallBoundsAvailable(WallBoundsType boundsType, GeometryType geometryType, ModelAxis axis, Gridline axisGridline, double axisGridlineOffset, ModelAxisDirection wallFaceDirection)
        {
            switch (axis)
            {
                case ModelAxis.X:
                    return DoGetSideWallBounds(boundsType, geometryType, axisGridline, axisGridlineOffset, wallFaceDirection);
                case ModelAxis.Z:
                    return DoGetEndWallBounds(boundsType, geometryType, axisGridline, axisGridlineOffset, wallFaceDirection);
                default:
                    throw new ArgumentOutOfRangeException("axis", "Illegal value for wall axis. Must be Z or X axis.");
            }
        }

        public event EventHandler WallParentStructureBoundsChanged;

        protected virtual void OnWallParentStructureBoundsChanged()
        {
            EventHandler handler = WallParentStructureBoundsChanged;
            if (handler != null) handler(this, EventArgs.Empty);
        }

        #endregion // IWallParentStructure

        private WallSectionCollection DoGetEndWallBounds(WallBoundsType boundsType, GeometryType geometryType, Gridline xGridline, double xGridlineOffset, ModelAxisDirection wallFaceDirection)
        {
            // STEP 1: Validate args
                if (xGridline.Axis != ModelAxis.X)
                    throw new ArgumentException("xGridline", "xGridline must be on the X axis (parallel with the side wall)");

            // STEP 2: Estabilish a few key coordinates
                double eaveHeight;
                double apexHeight;
                switch (boundsType)
                {
                    case WallBoundsType.FramingBehind:
                    case WallBoundsType.Sheeting:
                        eaveHeight = this.GridlineEave.Coordinate;
                        apexHeight = this.GridlineApex.Coordinate;
                        break;

                    //case WallBoundsType.RadAssembly:
                    //case WallBoundsType.FramingInline:
                    //case WallBoundsType.OpeningPart:
                    default:
                        // Offset eave and apex height so that line runs along bottom of awning rafters
                        eaveHeight = this.GridlineEave.Coordinate - this.RafterCrossSectionHeight;
                        apexHeight = this.GridlineApex.Coordinate - this.RafterCrossSectionHeight;
                        break;
                }

            // STEP 3: Build a collection of wall sections
                // 3a) SPECIAL CASE HANDLING: Add additional height to top profile line for as-supplied sheeting (so sheets are slightly longer than needed)
                    WallSectionLineCollection topProfile = new WallSectionLineCollection(ModelAxis.Z, xGridline.Coordinate + xGridlineOffset, wallFaceDirection);
                    double offset = (geometryType == GeometryType.AsSupplied && boundsType == WallBoundsType.Sheeting) 
                        ? Wall.C_EndWallTopAsSuppliedExtra 
                        : 0.0;

                // 3b) Create single profile line for top of end-wall bounds available
                    topProfile.Add(new WallSectionLine(this.OuterZCoordinate, eaveHeight + offset, this.InnerZCoordinate, apexHeight + offset, null));

            // STEP 4: Establish profile of bottom of wall (depending on floor sections)
                double bottomOffset = (boundsType == WallBoundsType.Sheeting) ? -FloorSection.WallFloorSectionOverlap : 0.0;
                var bottomProfile = this.DoGetWallBoundsBottomProfile(this.RearZCoordinate, this.FrontZCoordinate, xGridline, xGridlineOffset, wallFaceDirection, bottomOffset);

            // RETURN: Bounds for end wall
            return new WallSectionCollection(topProfile, bottomProfile);
        }


        private WallSectionCollection DoGetSideWallBounds(WallBoundsType boundsType, GeometryType geometryType, Gridline zGridline, double zGridlineOffset, ModelAxisDirection wallFaceDirection)
        {
            // STEP 1: Validate Arguments
                if (zGridline.Axis != ModelAxis.Z)
                    throw new ArgumentException("zGridline", "zGridline must be on the Z axis (parallel with the side wall)");

            // STEP 2: Initialise horizontal bounds
                double hMin = this.LeftXCoordinate;
                double hMax = this.RightXCoordinate;

            // STEP 3: Establish maximum height of wall. This depends on whether the wall is an exterior 
            //         side wall, or "interior" wall.
                double maxHeight;
                if ((zGridline == this.GridlineOuter) && (wallFaceDirection == this.Orientation))
                {
                    // OPTION 3a: Exterior Wall
                    maxHeight = (boundsType == WallBoundsType.Sheeting) ?
                        this.GridlineEave.Coordinate :
                        (this.GridlineEave.Coordinate - this.RafterCrossSectionHeight);
                }
                else
                {
                    // OPTION 3b: Interior Wall
                    // TODO: a z Coordinate will need to be calculated based on wall alignment properties of the gridline, and an algorythm for determining the offset (front to rear) of the sheeting. Perhaps we need an explict zCoordinate in addition to the gridline
                    maxHeight = this.GetHeightAtRafterBottom(zGridline.Coordinate + zGridlineOffset);

                    // MaxHeight of sheeting extends to just under roof purlins (slots can be cut for rafters). Max height for framing is rafter bottom.
                    if (boundsType == WallBoundsType.Sheeting)
                        maxHeight += Building.AwningRafterProfileDepth / Math.Cos(this.RoofPitchRadians);
                }

                var topProfile = new WallSectionLineCollection(ModelAxis.X, zGridline.Coordinate + zGridlineOffset, wallFaceDirection);
                topProfile.Add(
                    new WallSectionLine(
                        new WallSectionPoint(hMin, maxHeight, true),
                        new WallSectionPoint(hMax, maxHeight, true),
                        null
                    )
                );

            // STEP 4: Establish profile of bottom of wall (depending on floor sections)
                double bottomOffset = (boundsType == WallBoundsType.Sheeting) ? -FloorSection.WallFloorSectionOverlap : 0.0;
                var bottomProfile = this.DoGetWallBoundsBottomProfile(hMin, hMax, zGridline, zGridlineOffset, wallFaceDirection, bottomOffset);

            // RETURN: Bounds for side wall
            return new WallSectionCollection(topProfile, bottomProfile);
        }

        /// <summary>
        /// Returns the maximum height under the roofline at a particular point
        /// </summary>
        /// <param name="zCoordinate"></param>
        /// <returns></returns>
        public double GetHeightAtRafterBottom(double zCoordinate)
        {
            double additionalHeight = Math.Abs(zCoordinate - this.InnerZCoordinate) * Math.Tan(this.RoofPitchRadians);

            return this.RoofApexHeight - additionalHeight - this.RafterCrossSectionHeight;
        }

        /// <summary>
        /// Returns the height of a vertical cross-section through the rafter profiles
        /// </summary>
        public double RafterCrossSectionHeight
        {
            get
            {
                return this.Building.AwningRafterProfileDepth / Math.Cos(Building.RoofPitchRadians);
            }
        }




        /// <summary>
        /// Returns a collection of WallSectionPoints representing the bottom edge of a wall along the specified gridline
        /// </summary>
        /// <param name="startAxisCoordinate"></param>
        /// <param name="endAxisCoordinate"></param>
        /// <param name="frontFloors"></param>
        /// <param name="rearFloors"></param>
        /// <returns></returns>
        private WallSectionLineCollection DoGetWallBoundsBottomProfile(double startAxisCoordinate, double endAxisCoordinate, Gridline gridline, double gridlineOffset, ModelAxisDirection wallFaceDirection, double verticalOffset)
        {
            // TODO: Refactor this and combine building and awning implementations

            // STEP 1: Validate arguments
                if (gridline.Axis != wallFaceDirection.GetAxis())
                    throw new ArgumentException("wallFaceDirection must be perpendicular to gridline");

                var building = this.Building;
                if (building == null)
                    return null;

            // STEP 2: Get collection of floor sections along gridline, touching from either side
                var frontFloors = new SectionComponentCoordinateOrderedList(building.FloorSections.ValuesEntities, gridline, gridlineOffset, 0.5, wallFaceDirection.AtHorizontalAngle(180));
                var frontFloorsProfile = frontFloors.GetProfileLines(startAxisCoordinate, endAxisCoordinate, building.GroundPlaneMinY, wallFaceDirection);
                //int frontFloorIdx = -1;

                var rearFloors = new SectionComponentCoordinateOrderedList(building.FloorSections.ValuesEntities, gridline, gridlineOffset, 0.5, wallFaceDirection);
                var rearFloorsProfile = rearFloors.GetProfileLines(startAxisCoordinate, endAxisCoordinate, building.GroundPlaneMinY, wallFaceDirection);
                if (!verticalOffset.IsEqualToModelDimension(0))
                {
                    rearFloorsProfile.MoveYCoordinatesBy(-FloorSection.WallFloorSectionOverlap, building.GroundPlaneMinY, double.MaxValue);
                }
                //int rearFloorIdx = -1;

                var result = WallSectionLineCollection.Merge(new WallSectionLineCollection[] { frontFloorsProfile, rearFloorsProfile }, ModelAxisDirection.Top, 0.0);
                if (result != null)
                    result.PlaneCoordinate = gridline.Coordinate + gridlineOffset;

            return result;
        }



        #region Static methods

        /*public static void RemoveAwning(Building building, Awning awning)
        {
            int leftFrameIndex = awning.LeftFrameIndex;
            int rightFrameIndex = awning.RightFrameIndex;
            ModelAxisDirection orientation = awning.Orientation;

            //Clear up connected references
            awning.GridlineOuter.References.RemoveReference(awning, null);
            awning.GridlineEave.References.RemoveReference(awning, null);
            if (awning is BarnAwning)
                awning.GridlineApex.References.RemoveReference(awning, null);

            building.Awnings.DeleteValue(awning.Index, PropertySetArgs.SystemSpecifiedValue);
        }*/

        //TODO: This is not working properly yet!
        public static void MergeAwnings(Building building, Awning awningLeft, Awning awningMiddle, Awning awningRight)
        {
            throw new NotImplementedException();
            int newLeftFrameIndex = awningLeft.LeftFrameIndex;
            int newRightFrameIndex = awningRight.RightFrameIndex;

            //TODO
            /*if (awningMiddle != null)
                RemoveAwning(building, awningMiddle);

            RemoveAwning(building, awningRight);*/

            awningLeft.SetSimplePropertyValue(Awning.EntityType.PROPNAME_RightFrame, (PortalFrame)building.Frames[newRightFrameIndex], PropertySetArgs.SystemSpecifiedValue); //Always validate this!
        }

        //TODO: This is not working properly yet!
        public static void SeparateAwnings(Building building, Awning awningLeft, Awning awningMiddle, Awning awningRight)
        {
            throw new NotImplementedException();
            // STEP 1: restore the awning that was removed during the enlarge process
            if (awningMiddle != null)
                building.Awnings.InsertValue(awningMiddle.Index, awningMiddle, PropertySetArgs.SystemSpecifiedValue);

            building.Awnings.InsertValue(awningRight.Index, awningRight, PropertySetArgs.SystemSpecifiedValue);

            int orgRightFrameIndex;
            if(awningMiddle != null)
                orgRightFrameIndex = awningMiddle.LeftFrameIndex;
            else
                orgRightFrameIndex = awningRight.LeftFrameIndex;

            awningLeft.SetSimplePropertyValue(Awning.EntityType.PROPNAME_RightFrame, (PortalFrame)building.Frames[orgRightFrameIndex], PropertySetArgs.SystemSpecifiedValue);
        }

        

        //DEPRECATE
        public static void ShrinkAwning(Building building, Awning awningToShrink, Awning awningToRestore, int orgLeftFrameIndex, int orgRightFrameIndex)
        {
            // STEP 1: restore the awning that was removed during the enlarge process
            if (awningToRestore != null)
                building.Awnings.InsertValue(awningToRestore.Index, awningToRestore, PropertySetArgs.SystemSpecifiedValue);

            //STEP 2: restore awning frames if necessary, or remove them
            ModelAxisDirection orientation = awningToShrink.Orientation;
            for (int i = awningToShrink.LeftFrameIndex; i <= awningToShrink.RightFrameIndex; i++)
            {
                if (i < orgLeftFrameIndex || i > orgRightFrameIndex)
                {
                    PortalFrame frame = (PortalFrame)building.Frames[i];

                    if (awningToRestore != null && (i >= awningToRestore.LeftFrameIndex && i <= awningToRestore.RightFrameIndex)) //this one used to belong to the to be restored awning (or unrelated awning)
                    {
                        if (orientation == ModelAxisDirection.Front)
                            frame.FrontAwningFrame.ParentAwning = awningToRestore;
                        else if (orientation == ModelAxisDirection.Rear)
                            frame.RearAwningFrame.ParentAwning = awningToRestore;
                    }
                    else
                    {
                        if (orientation == ModelAxisDirection.Front)
                        {
                            if (frame.FrontAwningFrame.ParentAwning == awningToShrink)
                            {
                                frame.FrontAwningFrame.Parent = null;
                                frame.FrontAwningFrame = null;
                            }
                        }
                        else if (orientation == ModelAxisDirection.Rear)
                        {
                            if (frame.RearAwningFrame.ParentAwning == awningToShrink)
                            {
                                frame.RearAwningFrame.Parent = null;
                                frame.RearAwningFrame = null;
                            }
                        }
                    }
                }
            }

            //STEP 3: Set the new left and right frame index for the awning we want to enlarge.
            //Must use the SetSimplePropertyValue rather directly set the property in order for the property changed event to be raised.
            awningToShrink.SetSimplePropertyValue(EntityType.PROPNAME_LeftFrame, (PortalFrame)building.Frames[orgLeftFrameIndex], PropertySetArgs.SystemSpecifiedValue);
            awningToShrink.SetSimplePropertyValue(EntityType.PROPNAME_RightFrame, (PortalFrame)building.Frames[orgRightFrameIndex], PropertySetArgs.SystemSpecifiedValue);

            AwningFrame awningFrame = building.Frames.GetValueAs<PortalFrame>(orgRightFrameIndex).GetAwningFrame(orientation);

            // TODO: This should be performed on ParentAwning set, or in a validator/formatter. It is 
            //       duplicated in other operations!
            if (((PortalFrame)building.Frames[orgRightFrameIndex]).FindParentAwningForAwningFrame(orientation) == awningToShrink)
            {
                awningFrame.RafterOpenFaceDirection = ModelAxisDirection.Right;
            }
       }

        public void UpdateParentAwningStatus()
        {
            Awning leftNeighbour = GetNeighbourAwningLeft();
            Awning rightNeighbour = GetNeighbourAwningRight();

            if (leftNeighbour != null)
            {
                AwningFrame leftAwningFrame = LeftBoundingPortalFrame.GetAwningFrame(Orientation);
                if (leftNeighbour.Width > Width && leftAwningFrame.ParentAwning == this)
                {
                    leftAwningFrame.ParentAwning = leftNeighbour;
                    leftAwningFrame.RafterOpenFaceDirection = ModelAxisDirection.Right;
                }
                else if (leftNeighbour.Width <= Width && leftAwningFrame.ParentAwning == leftNeighbour)
                {
                    leftAwningFrame.ParentAwning = this;
                    leftAwningFrame.RafterOpenFaceDirection = ModelAxisDirection.Left;
                }
            }

            if (rightNeighbour != null)
            {
                AwningFrame rightAwningFrame = RightBoundingPortalFrame.GetAwningFrame(Orientation);
                if (rightNeighbour.Width >= Width && rightAwningFrame.ParentAwning == this)
                {
                    rightAwningFrame.ParentAwning = rightNeighbour;
                    rightAwningFrame.RafterOpenFaceDirection = ModelAxisDirection.Left;
                }
                else if (rightNeighbour.Width < Width && rightAwningFrame.ParentAwning == rightNeighbour)
                {
                    rightAwningFrame.ParentAwning = this;
                    rightAwningFrame.RafterOpenFaceDirection = ModelAxisDirection.Right;
                }
            }
        }


        /// <summary>
        /// Returns all awnings that use the specified gridline as an eave gridline
        /// </summary>
        /// <param name="outerGridlineCandidate"></param>
        /// <returns></returns>
        public static IList<Awning> GetAwningsWithOuterGridline(Gridline outerGridlineCandidate)
        {
            // STEP 1: Determine whether the specified gridline could possibly be an eave 
            //         gridline, and if so, which collection of awnings to interrogate
                var awningOrientation = GetAwningOrientationFromGridline(outerGridlineCandidate);
                if (awningOrientation == ModelAxisDirection.NONE)
                    return null;

            // STEP 2: 
                List<Awning> result = null;
                foreach (var awning in outerGridlineCandidate.Building.Awnings.GetValuesAs<Awning>())
                {
                    if (outerGridlineCandidate == awning.GridlineOuter)
                    {
                        if (result == null)
                            result = new List<Awning>();

                        if (awning.Orientation != awningOrientation)
                        {
                            throw new Exception("Invalid awning detected in GetAwningsWithEaveGridline(). Awning has eave gridline on wrong side of the building.");
                        }

                        result.Add(awning);
                    }
                }

            return result;
        }

        /// <summary>
        /// Gets a model axis direction indicating whether the (Z) gridline could be 
        /// within the bounds of a rear, or a front awning.
        /// </summary>
        /// <param name="gridline"></param>
        /// <param name="includeBuildingEaveGridlines">If set to TRUE then passing one 
        /// of the building Eave gridlines will return a front/rear awning alignment 
        /// accordingly</param>
        /// <returns></returns>
        public static ModelAxisDirection GetAwningOrientationFromGridline(Gridline gridline, bool includeBuildingEaveGridlines = false)
        {
            if (gridline == null)
                return ModelAxisDirection.NONE;

            if (gridline.Axis != ModelAxis.Z)
                return ModelAxisDirection.NONE;

            var building = gridline.Building;
            if (building == null)
                throw new ArgumentException("Gridline specified is not correctly initialised with a building reference");


            if (gridline.Index < building.GridlineRear.Index)
                return ModelAxisDirection.Rear;

            if (gridline.Index > building.GridlineFront.Index)
                return ModelAxisDirection.Front;

            if (includeBuildingEaveGridlines && gridline.Index == building.GridlineRear.Index)
                return ModelAxisDirection.Rear;

            if (includeBuildingEaveGridlines && gridline.Index == building.GridlineFront.Index)
                return ModelAxisDirection.Front;                

            // Gridline is somewhere within the main building (or is a building eave gridline and we have 
            // been instructed not to consider these as "awning" gridlines)
            return ModelAxisDirection.NONE;

        }


        public static IList<Awning> GetAwningsOnBuildingSide(Building building, ModelAxisDirection awningOrientation)
        {
            List<Awning> result = new List<Awning>(building.Awnings.Count);

            int frameIdx = 0;
            while (frameIdx < building.Frames.Count)
            {
                var awningFrame = GetAwningFrame(building, frameIdx, awningOrientation);
                if (awningFrame != null)
                {
                    // Get other end
                    var parentAwning = awningFrame.ParentAwning;
                    if (parentAwning != null)
                    {
                        result.Add(parentAwning);

                        if (parentAwning.RightFrameIndex > frameIdx)
                        {
                            frameIdx = parentAwning.RightFrameIndex + 1;
                            continue;
                        }
                    }
                }

                frameIdx++;
            }

            return result;
        }

        #endregion



        #region CMF Methods

        protected override bool DoTryGetClrPropertyValue(string clrPropertyName, out object value)
        {
            switch (clrPropertyName)
            {
                case "LeftFrame":
                    value = this.LeftBoundingPortalFrame;
                    return true;

                case "RightFrame":
                    value = this.RightBoundingPortalFrame;
                    return true;

                case "Width":
                    value = this.Width;
                    return true;

                //case "InitialWidth":
                //    value = this.InitialWidth;

                case "Index":
                    value = this.Index;
                    return true;

                case "RoofPitchDegrees":
                    value = this.RoofPitchDegrees;
                    return true;

                case "Orientation":
                    value = this.Orientation;
                    return true;

                case "GridlineInner":
                    value = this.GridlineInner;
                    return true;
   
                case "GridlineOuter":
                    value = this.GridlineOuter;
                    return true;
       
                case "GridlineLeft":
                    value = this.GridlineLeft;
                    return true;
      
                case "GridlineRight":
                    value = this.GridlineRight;
                    return true;
  
                case "GridlineBottom":
                    value = this.GridlineBottom;
                    return true;
  
                case "GridlineEave":
                    value = this.GridlineEave;
                    return true;
    
                case "GridlineApex":
                    value = this.GridlineApex;
                    return true;

                default:
                    return base.DoTryGetClrPropertyValue(clrPropertyName, out value);
            }
        }

        protected override bool DoTrySetClrPropertyValue(string clrPropertyName, object value)
        {
            switch (clrPropertyName)
            {
                case "LeftFrame":
                    this.LeftBoundingPortalFrame = (PortalFrame)value;
                    return true;

                case "RightFrame":
                    this.RightBoundingPortalFrame = (PortalFrame)value;
                    return true;

                case "Width":
                    //throw new Exception("Read only");
                    // TODO: Make this property virtual
                    return true;

                //case "InitialWidth":
                //    this.InitialWidth = (int)value;
                //    return true;

                case "Index":
                    this.Index = (int)value;
                    return true;

                case "RoofPitchDegrees":
                    this.RoofPitchDegrees = Converters.ToDouble(value);
                    return true;

                case "Orientation":
                    this.Orientation = (ModelAxisDirection)value;
                    return true;

                case "GridlineInner":
                    this.GridlineInner = (Gridline)value;
                    return true;

                case "GridlineOuter":
                    this.GridlineOuter = (Gridline)value;
                    return true;

                case "GridlineLeft":
                    this.GridlineLeft = (Gridline)value;
                    return true;

                case "GridlineRight":
                    this.GridlineRight = (Gridline)value;
                    return true;

                case "GridlineBottom":
                    this.GridlineBottom = (Gridline)value;
                    return true;

                case "GridlineEave":
                    this.GridlineEave = (Gridline)value;
                    return true;

                case "GridlineApex":
                    this.GridlineApex = (Gridline)value;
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

            public static readonly Guid CMF_CLASSID = new Guid("EC0BE31F-2733-430C-A51E-870B85E60E7B");
            public static readonly Guid CMF_SCHEMAID = new Guid("0606C61D-B590-4652-9F33-D741D1216F30");

            public const string CMF_CLASSNAME = "Awning";

            public const string PROPNAME_Width = "Awning.Width";
            public const string PROPNAME_Index = "Awning.Index";
            public const string PROPNAME_LeftFrame = "Awning.LeftFrame";
            public const string PROPNAME_RightFrame = "Awning.RightFrame";
            public const string PROPNAME_Orientation = "Awning.Orientation";
            public const string PROPNAME_GridlineInner = "Awning.GridlineInner";
            public const string PROPNAME_GridlineOuter = "Awning.GridlineOuter";
            public const string PROPNAME_GridlineLeft = "Awning.GridlineLeft";
            public const string PROPNAME_GridlineRight = "Awning.GridlineRight";
            public const string PROPNAME_GridlineBottom = "Awning.GridlineBottom";
            public const string PROPNAME_GridlineEave = "Awning.GridlineEave";
            public const string PROPNAME_GridlineApex = "Awning.GridlineApex";
            
            public static readonly Guid PROPID_Width = new Guid("8B61ADD2-CD86-43FD-831E-632E0029FD96");
            public static readonly Guid PROPID_Index = new Guid("462C145C-B104-49F6-8FD6-918E62244CC8");
            public static readonly Guid PROPID_LeftFrame = new Guid("C5B6EDA9-B726-4998-866E-A887B802AD14");
            public static readonly Guid PROPID_RightFrame = new Guid("C1F9EEA7-0FF7-44F3-A0EA-47CDEF417CC3");
            public static readonly Guid PROPID_Orientation = new Guid("32F2785A-2582-44C9-8A0D-37049806E8FA");
            public static readonly Guid PROPID_GridlineInner = new Guid("43DB3A57-551F-4612-A771-47271B277BAD");
            public static readonly Guid PROPID_GridlineOuter = new Guid("D5907774-4010-489E-9DEB-CA012F725BCF");
            public static readonly Guid PROPID_GridlineLeft = new Guid("E9C51D0C-32DD-4817-9F14-8B1BB1E9D094");
            public static readonly Guid PROPID_GridlineRight = new Guid("6FA06EA9-ED57-45C3-91C9-54BE8E3792BE");
            public static readonly Guid PROPID_GridlineBottom = new Guid("5719516E-4A87-4306-A6E2-716A1A5A4155");
            public static readonly Guid PROPID_GridlineEave = new Guid("8CF35B7E-D0AC-4A51-B653-DE1F1133661D");
            public static readonly Guid PROPID_GridlineApex = new Guid("9305214D-A6FC-4FCD-A9F8-86AC2754FA25");

            //Virtual
            public const string PROPNAME_RoofPitchDegrees = "Awning.RoofPitchDegrees";
            public static readonly Guid PROPID_RoofPitchDegrees = new Guid("556CFFDB-443A-4E9D-AC65-0BC89542BB7E");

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
                        Id = PROPID_RoofPitchDegrees,
                        Name = PROPNAME_RoofPitchDegrees,
                        Domain = environment.Root,
                        InitialState = ObjectInitState.Virtual,

                        Type = PropertyTypes.Simple,
                        ValueType = ValueTypes.Integer,
                        Scope = PropertyScope.Entity,
                        StorageType = PropertyStorageType.CLRStorage,
                        ClrPropertyName = "RoofPitchDegrees"
                    }
                );
            }


            protected override void DoRegisterVirtualPropertiesSettings(Class entityClass)
            {
                var environment = entityClass.Environment;

                entityClass.GetProperty(PROPNAME_RoofPitchDegrees).Settings =
                    new SimplePropertySettings(environment, new EntityInitArgs(ObjectInitState.Virtual))
                    {
                        Domain = entityClass.Domain,
                        Title = "Awning Roof Pitch (Degrees)",
                        Description = "Specifies the pitch of the awning's roof",
                        IsUserVisible = true,
                        IsUserEditable = false,
                        IsOptional = true,
                        IsReadOnly = false,
                        IsGroupSettable = false,
                        DisplaySuggestion = PropertyDisplaySuggestion.Textbox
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



        /// <summary>
        /// Gets eave purlin runs between specified frames
        /// </summary>
        /// <returns></returns>
        public AwningPurlin GetEavePurlinRuns()
        {
            // STEP 1: Initialise result
                var building = this.Building;
                if (building == null)
                    throw new InvalidOperationException("Cannot call Awning.GetEavePurlinRuns until awning is intitialised with Building reference");

                var eavePurlin = new AwningPurlin(this.Environment)
                                     {
                                         InitialState = ObjectInitState.Virtual,
                                         //Namespace = building       // HACK: When building saves purlins, change this to set parent property (or have parent set via OrderedChildCollection)
                                     };

            // STEP 2: Determine start and end positions
                // 10mm is taken off each end of each eave purlin
                const double C_EAVE_PURLIN_TOLERANCE = 0.0;     // NOTE: Apparently 10mm tolerance is WRONG and there should be no tolerance

                AwningFrame startFrame = this.LeftAwningFrame;
                double xEnd1 = this.LeftXCoordinate + C_EAVE_PURLIN_TOLERANCE;
                int startFrameIndex = startFrame.ParentFrame.Index;

                AwningFrame endFrame = this.RightAwningFrame;
                double xEnd2 = this.RightXCoordinate - C_EAVE_PURLIN_TOLERANCE;
                int endFrameIndex = endFrame.ParentFrame.Index;

                double maxLength = building.Validator.MainBuildingEavePurlinLengthMaximum;
                const double C_MINLENGTH = 300.0;

            // STEP 3: Calculate included sections (avoiding raking beams) and join candidates 
            //         (column locations, where sections of eave purlin can be joined)
                List<NumericBounds> spans = new List<NumericBounds>();
                List<NumericBounds> rakingBeams = new List<NumericBounds>();
                List<NumericBounds> joinCandidates = new List<NumericBounds>(endFrameIndex - startFrameIndex);

                double xEnd1Current = xEnd1;
                for (int i = startFrameIndex; i < endFrameIndex; i++)
                {
                    AwningFrame awningFrame = this.GetAwningFrame(i);
                    AwningSupport frameSupport = awningFrame.Support;

                    // AwningFrame prevFrame = this.GetAwningFrame(i - 1, includeOwnAwningFramesOnly:true);
                    // AwningFrame nextFrame = this.GetAwningFrame(i + 1, includeOwnAwningFramesOnly: true);


                    if (frameSupport.SupportIsSpan)
                    {
                        // Skip over Raking Beams
                            // Calculate bounds of raking beam
                                NumericBounds rakingBeamSpan = new NumericBounds(
                                    lowerValue: frameSupport.GetBoundingCoordinate(ModelAxisDirection.Left, ComponentBoundsType.OverallBounds), 
                                    upperValue: frameSupport.GetBoundingCoordinate(ModelAxisDirection.Right, ComponentBoundsType.OverallBounds),
                                    precision: ModelPoint.Precision
                                );
                                rakingBeams.Add(rakingBeamSpan);

                            // Skip over raking beam bounds, with gap wither side (add span up to left end of raking beam)
                                double rakingBeamLeft = rakingBeamSpan.LowerValue - AwningRakingBeam.ColumnGap;
                                if ((rakingBeamLeft - xEnd1Current) > C_EAVE_PURLIN_MINLENGTH)
                                {
                                    spans.Add(new NumericBounds(xEnd1Current, rakingBeamLeft, ModelPoint.Precision));
                                }

                            // Increment end to next frame (resume eave purlin spans from right end of raking beam)
                                xEnd1Current = rakingBeamSpan.UpperValue + AwningRakingBeam.ColumnGap;
                    }
                    else
                    {
                        // Add a join candidate at center of column *if* we are not opposite 
                        // the center of a raking beam (i.e. raking beam on opposite side of 
                        // shed). This ensures that eave purlin runs will line up with 
                        // raking beams on the opposite side of the shed (apparently 
                        // required for construction)
                        joinCandidates.Add(new NumericBounds(frameSupport.SupportOriginXCoordinate, frameSupport.SupportOriginXCoordinate, ModelPoint.Precision));    
                        continue;
                    }
                }


                // Complete spans available
                if ((xEnd2 - xEnd1Current) >= C_EAVE_PURLIN_MINLENGTH)
                {
                    spans.Add(new NumericBounds(xEnd1Current, xEnd2, ModelPoint.Precision));
                }


            // STEP 4: Call on standard runs-generation code to calculate eave purlin sections
                List<NumericRange> runs = LinearRunComponent.GetRuns(
                    //spansSorted: new[] { new NumericBounds(xEnd1, xEnd2) }, 
                    spansSorted: spans,
                    maxMemberLength: maxLength,
                    mandatoryLapSpanLengthThreshold: double.PositiveInfinity,
                    mandatoryLapOvershootAllowance: 0.0,
                    minOverlap: 0.0, 
                    joinCandidates: joinCandidates, 
                    joinCandidatesOverlaps: null,
                    minLength: C_MINLENGTH
                );

            if (rakingBeams.Count > 0)
            {
                foreach (var rakingBeam in rakingBeams)
                {
                    runs.Add(rakingBeam.ToNumericRange());
                }
                runs.Sort();
            }

            eavePurlin.Runs.AppendValues(runs, PropertySetArgs.SystemSpecifiedValue);

            if (rakingBeams.Count > 0)
            {
                for (int index = 0; index < runs.Count; index++)
                {
                    var run = runs[index];
                    if (rakingBeams.Contains(run.ToNumericBounds()))
                    {
                        eavePurlin.RunsMaterialOverride.SetValue(index.ToString(), this.Building.AwningRakingBeamMaterial);
                        eavePurlin.RunsIsFixedFramingOverride.SetValue(index.ToString(), true);
                    }
                }
            }


            // RETURN: Eave Purlin LinearRunComponent
                return eavePurlin;
        }



        public ModelAxisDirection[] RoofPlaneIds
        {
            get { return new ModelAxisDirection[] { this.Orientation }; }
        }

        public RoofPlaneInfo GetRoofPlaneInfo(ModelAxisDirection roofPlaneId, WallBoundsType boundsType, GeometryType geometryType = GeometryType.AsSupplied)
        {
            if (roofPlaneId != this.Orientation)
            {
                throw new ArgumentOutOfRangeException("roofPlaneId", string.Format("Awning \"{0}\" does not support a roof plane ID of \"{1}\"", GetTitleOrName(this), roofPlaneId));
            }

            var geometry = new AwningRoofGeometry(this, geometryType: geometryType);

            return GetRoofPlaneInfo(geometry, roofPlaneId, boundsType, geometryType);
        }





        private RoofPlaneInfo GetRoofPlaneInfo(AwningRoofGeometry geometry, ModelAxisDirection roofPlaneId, WallBoundsType boundsType, GeometryType geometryType = GeometryType.AsSupplied)
        {
            return new RoofPlaneInfo(
                geometry.LeftEndGeometry.RoofSheetOuterPoint,
                geometry.RightEndGeometry.RoofSheetOuterPoint,
                geometry.LeftEndGeometry.RoofSheetInnerPoint,
                this.Building.RoofSheetingProfile,
                this.Building.RoofSheetingFinish
            );
        }

        public Gutter[] GetGuttersInfo(ModelAxisDirection roofPlaneId, GeometryType geometryType = GeometryType.AsSupplied)
        {
            var geometry = new AwningRoofGeometry(this, geometryType: geometryType);
            var roofPlaneInfo = GetRoofPlaneInfo(geometry, roofPlaneId, WallBoundsType.Sheeting, geometryType);


            double gutterLeft = geometry.LeftEndGeometry.GutterInnerTopPoint.X;
            double gutterRight = geometry.RightEndGeometry.GutterInnerTopPoint.X;


            // Get details of main roof upstream of the awning
            bool includeMainRoof = this.ObfuscatesShedGutter;
            if (!includeMainRoof)
            {
                var mainRoofGutterInfo = this.Building.GetGuttersInfo(roofPlaneId, geometryType);    
                foreach (var gutter in mainRoofGutterInfo)
                {
                    foreach (var downpipe in gutter.DownpipesInfo)
                    {
                        if (downpipe.Origin.X.IsBetweenModelDimension(gutterLeft, gutterRight))
                        {
                            includeMainRoof = true;
                            break;
                        }
                    }
                }
            }

            ModelRect catchmentArea = roofPlaneInfo.RoofCatchmentArea;
            if (includeMainRoof)
            {
                catchmentArea = new ModelRect(
                    new ModelPoint(catchmentArea.LowerPoint.X, catchmentArea.LowerPoint.Y, 0.0), 
                    new ModelPoint(catchmentArea.UpperPoint.X, catchmentArea.LowerPoint.Y, geometry.LeftEndGeometry.RoofSheetOuterPoint.Z)
                );
            }


            Gutter gutterInfo = new Gutter(
                this,
                ModelAxis.X,
                roofPlaneId,
                geometry.LeftEndGeometry.GutterInnerTopPoint,
                gutterRight - gutterLeft,
                this.Building.GutterProfile,
                this.Building.GutterFinish,
                catchmentArea
            );


            // Determine number of downpipes
            int downpipeCount = gutterInfo.DownpipesRequiredCount;
            DownpipeInfo[] downpipes = new DownpipeInfo[downpipeCount];
            for (int downpipeIdx = 0; downpipeIdx < downpipeCount; downpipeIdx++)
            {
                downpipes[downpipeIdx] = this.GetDownpipeInfo(gutterInfo, downpipeIdx, geometryType);
            }
            gutterInfo.DownpipesInfo = downpipes;




            return new Gutter[]
            {
                gutterInfo
            };
        }


        public DownpipeInfo GetDownpipeInfo(Gutter gutterInfo, int downpipeIndex, GeometryType geometryType)
        {
            if (gutterInfo.GutterAxis != ModelAxis.X)
                throw new ArgumentException("Building.GetDownpipeInfo does not support gutters in locations other than building sides");

            // First position is at left end of gutter
            if (downpipeIndex == 0)
            {
                return GetDownpipeInfoAt(gutterInfo, gutterInfo.GutterOrigin.X, geometryType);
            }
            // Second position is at right end of gutter
            if (downpipeIndex == 1)
            {
                return GetDownpipeInfoAt(gutterInfo, gutterInfo.GutterOrigin.X + gutterInfo.GutterLength, geometryType);
            }

            // Intermediate positions at nearest portal frames along awning
            double step = gutterInfo.GutterLength / (gutterInfo.DownpipesRequiredCount - 1);    // Split length up into default locations
            return this.GetDownpipeInfoAt(gutterInfo, gutterInfo.GutterOrigin.X + (step * (downpipeIndex - 1)), geometryType);    // 2nd position will result in 1*step (where step will be half of gutter where 3 downpipes are required)

        }

        private DownpipeInfo GetDownpipeInfoAt(Gutter gutterInfo, double hPosition, GeometryType geometryType)
        {
            // Get nearest portal frame
            PortalFrame startFrame = this.Building.FindNearestPortalFrame(hPosition);
            PortalFrame frame = startFrame;

            // Determine whether there is a raking beam nder the location
            int direction = -1;
            while (frame != null)
            {
                var awningFrame = frame.GetAwningFrame(gutterInfo.GutterFaceDirection);
                var awningFrameSupport = awningFrame != null ? awningFrame.Support : null;

                bool isValidPosition = (awningFrameSupport != null && awningFrameSupport.ParentAwning == this && !awningFrameSupport.SupportIsSpan);


                if (!isValidPosition)
                {
                    // Try next frame
                    int idx = frame.Index + direction;
                    if (idx < this.LeftBoundingPortalFrame.Index)
                    {
                        // Search in opposite direction
                        direction = 1;
                        idx = startFrame.Index + direction;
                    }
                    if (idx > this.RightBoundingPortalFrame.Index)
                    {
                        // Nowhere to go!
                        break;
                    }
                    frame = this.Building.Frames.GetValueAs<PortalFrame>(idx);
                    continue;
                }

                // Ensure that frame is within gutter
                if (awningFrameSupport.SupportOriginXCoordinate < gutterInfo.GutterOrigin.X)
                {
                    if (direction < 0)
                    {
                        // Reverse search from original frame and begin again
                        direction = 1;
                        frame = startFrame;
                        continue;
                    }
                    break;  // ERROR. Cannot continue
                }

                if (awningFrameSupport.SupportOriginXCoordinate > gutterInfo.GutterOrigin.X + gutterInfo.GutterLength)
                {
                    // We were unable to find a frame
                    break;
                }

                // Candidate frame is good
                return this.GetDownpipeInfoAt(gutterInfo, frame.GetAwningFrame(gutterInfo.GutterFaceDirection), geometryType);
            }

            // ERROR: Could not find viable frame
            return new DownpipeInfo(
                gutter: gutterInfo,
                geometryType: geometryType,
                profile: this.Building.DownpipeProfile,
                finish: this.Building.DownpipeFinishEffective,
                origin: new ModelPoint(
                    hPosition,
                    this.GetDownpipeOriginY(),
                    this.GetDownpipeOriginZ()
                    ),
                length: this.GetDownpipeOriginY()
            );

        }
        private double GetDownpipeOriginY()
        {
            double gutterProfileHeight = this.Building.GutterProfile != null
                ? this.Building.GutterProfile.ProfileDepthRear
                : 0.0;

            return this.RoofBaseHeight - gutterProfileHeight;
        }
        private double GetDownpipeOriginZ()
        {
            double gutterProfileBreadth = (this.Building.GutterProfile != null)
                ? this.Building.GutterProfile.ProfileBreadth
                : 0.0;

            return this.OuterZCoordinate + ((gutterProfileBreadth / 2.0) * (double)this.Orientation.GetAxisIncrement());
        }

        private DownpipeInfo GetDownpipeInfoAt(Gutter gutterInfo, AwningFrame frame, GeometryType geometryType)
        {
            var support = frame.GetSupport(gutterInfo.GutterFaceDirection);
            var bottomY = support.SupportBottomYCoordinate;

            double x = (frame.Support != null) 
                ? frame.Support.SupportOriginXCoordinate 
                : frame.RafterCenterXCoordinate;

            // RETURN: Downpipe of correct length
            return new DownpipeInfo(
                gutter: gutterInfo,
                geometryType: geometryType,
                profile: this.Building.DownpipeProfile,
                finish: this.Building.DownpipeFinishEffective,
                origin: new ModelPoint(
                    x,
                    this.GetDownpipeOriginY(),
                    this.GetDownpipeOriginZ()
                ),
                length: this.GetDownpipeOriginY() - bottomY
            );
        }
    }
}