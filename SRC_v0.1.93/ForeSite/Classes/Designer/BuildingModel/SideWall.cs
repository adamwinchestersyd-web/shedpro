using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Diagnostics;

using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;

using ForeSite.Designer.BuildingValidation;
using ForeSite.Designer.ViewModel;
using ForeSite.Designer.Drawing;
using ForeSite.Designer.Dimensioning;

using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using Resolv.CMF.Schema.DataTypes;
using Resolv.CMF.Schema.RSCMFV1;
using Resolv.CMF.Schema.ValueTypes;
using Resolv.CMF.Storage;

namespace ForeSite.Designer.BuildingModel
{
    public class SideWall : Wall, IAnchor
    {
        #region Constant and Variable Declarations

        protected PortalFrame _end1PortalFrame;
        protected PortalFrame _end2PortalFrame;

        #endregion // Declarations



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
        public SideWall(CMFEnvironment environment, EntityInitArgs args = null) 
            : base(environment, environment.Root.Id, EntityType.CMF_CLASSNAME, args)
        {
        }

        protected SideWall(CMFEnvironment environment, Guid domainEID, string className, EntityInitArgs args)
            : base(environment, domainEID, className, args)
        {
        }

        #endregion // Constructors



        #region Virtual Property

        /// <summary>
        /// Side walls do not support WallAlignment.Flush
        /// </summary>
        public override WallAlignment WallAlignment
        {
            get { return WallAlignment.Outside; }
            set { return;}
        }

        #endregion


        public override bool IsRenderable
        {
            get
            {
                if (!base.IsRenderable)
                    return false;

                if (this.AxisGridline == null || this.ParentStructures == null || this.ParentStructures.Count == 0)
                    return false;

                return true;
            }
        }


        #region Derived Properties

        public PortalFrame End1PortalFrame
        {
            get { return End1WallCorner.PortalFrame;  }
        }

        public PortalFrame End2PortalFrame
        {
            get { return End2WallCorner.PortalFrame; }
        }

        public override Gridline AxisGridline
        {
            get { return End1WallCorner != null? End1WallCorner.GridlineZ : null; }
        }

        public override Gridline End1Gridline
        {
            get { return End1WallCorner != null? End1WallCorner.GridlineX : null; }
        }

        public override Gridline End2Gridline
        {
            get { return End2WallCorner != null? End2WallCorner.GridlineX : null; }
        }

        public override double End1HCoordinate
        {
            get
            {
                if (this.End1Gridline == null || this.Building == null)
                    return double.NaN;

                return End1Gridline.Coordinate - Building.FramingProfileBreadth / 2;
            }
        }

        public override double End2HCoordinate
        {
            get
            {
                if (this.End1Gridline == null || this.Building == null)
                    return double.NaN;

                return End2Gridline.Coordinate + Building.FramingProfileBreadth / 2;
            }
        }

        public override double OuterCoordinate
        {
            get
            {
                // STEP 1: ABORT if we cannot continue
                    var gridline = this.AxisGridline;
                    if (gridline == null)
                        return double.NaN;

                // STEP 2: RETURN gridline coordinate if wall faces gridline primary wall direction
                    if (this.WallFaceDirection == gridline.PrimaryWallDirectionEffective)   // Returns PrimaryWallDirection, with Rear used as a default for gridlines with no primary wall direction set yet
                        return gridline.Coordinate;

                // STEP 3: RETURN gridline coordinate offset with support and girt thickness if 
                //         wall faces opposite direction to gridline primary wall direction
                    if (this.End1WallCorner == null)
                        return double.NaN;

                    var support = this.End1WallCorner.Support;
                    if (support == null)
                        return double.NaN;

                    switch (WallFaceDirection)
                    {
                        case ModelAxisDirection.Front:
                            return support.SupportFrontZCoordinate + Building.GirtDepth;

                        case ModelAxisDirection.Rear:
                            return support.SupportRearZCoordinate - Building.GirtDepth;

                        default:
                            throw new Exception("WallFaceDirection is Invalid! Should be either Front or Rear");
                    }
            }
        }

        public override double SheetingOuterCoordinate
        {
            get
            {
                if (this.Building == null)
                    return double.NaN;

                switch (WallFaceDirection)
                {
                    case ModelAxisDirection.Front:
                        return OuterCoordinate + Building.WallSheetingProfileRibDepth;

                    case ModelAxisDirection.Rear:
                        return OuterCoordinate - Building.WallSheetingProfileRibDepth;

                    default:
                        throw new Exception("WallFaceDirection is Invalid! Should be either Front or Rear");
                }
            }
        }

        /// <summary>
        /// This is the Z coordinate that touches the support.
        /// </summary>
        public override double InnerCoordinate
        {
            get
            {
                if (this.Building == null)
                    return double.NaN;

                double Z;
                switch (WallFaceDirection)
                {
                    case ModelAxisDirection.Front:
                        Z = OuterCoordinate - Building.GirtDepth;
                        break;

                    case ModelAxisDirection.Rear:
                        Z = OuterCoordinate + Building.GirtDepth;
                        break;

                    default:
                        throw new Exception("WallFaceDirection is Invalid! Should be either Front or Rear");
                }
                return Z;
            }
        }


        public override ModelAxis Axis
        {
            get { return ModelAxis.X; }
        }

        public override string TitlePrefix
        {
            get { return "SideWall Section"; }
        }

        #endregion



        #region     Wall Implementation


        protected override List<IWallParentStructure> GetParentStructures()
        {
            var result = new List<IWallParentStructure>();

            // STEP 1: Is wall in main building?
                if (this.AxisGridline.Index <= this.Building.GridlineFront.Index && this.AxisGridline.Index >= this.Building.GridlineRear.Index)
                {
                    result.Add(this.Building);
                }

            // STEP 2: Is wall outside of the main building? And if so, which awning(s) 
            //         (front or rear) does it pass through?
                ModelAxisDirection awningDirection = ModelAxisDirection.NONE;
                if (this.AxisGridline.Index > this.Building.GridlineFront.Index)
                    awningDirection = ModelAxisDirection.Front;
                else if (this.AxisGridline.Index < this.Building.GridlineRear.Index)
                    awningDirection = ModelAxisDirection.Rear;

            // STEP 3: If wall is in awning space, then establish a list of every unique awning that the 
            //         wall passes through
                if (awningDirection != ModelAxisDirection.NONE)
                {
                    Awning awning = null;
                    for (int idx = this.End1PortalFrame.Index; idx <= this.End2PortalFrame.Index; idx++)
                    {
                        var portalFrame = this.Building.Frames[idx] as PortalFrame;
                        var awningFrame = portalFrame.GetAwningFrame(awningDirection);

                        if ((awningFrame != null) && (awningFrame.ParentAwning != null) && (awningFrame.ParentAwning != awning))
                        {
                            awning = awningFrame.ParentAwning;
                            result.Add(awning);
                        }
                    }
                }

            // RETURN: A list of parent structures under which the wall "lives"
            return result;

        }

        public override bool IsUserRelocatable
        {
            get { return true; }
        }

        public override bool IsSplittable
        {
            get { return true; }
        }

        #endregion // Wall Implementation


        protected override void OnWallCornerPropertyChanged(Entity sender, EntityPropertyChangedArgs e)
        {
            if (sender != e.Entity) return;     // Event that has bubbled up
            if ((this.IsReading) || (e.Entity == null) || e.Entity.IsReading) return;
            if (sender != this.End1WallCorner && sender != this.End2WallCorner) return;

            switch (e.Property.Name)
            {
                case WallCorner.EntityType.PROPNAME_GridlineX:
                    if(sender == this.End1WallCorner)
                    {
                        var property = this.Class.GetProperty(EntityType.PROPNAME_End1Gridline);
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
                    else
                    {
                        var property = this.Class.GetProperty(EntityType.PROPNAME_End2Gridline);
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
                    break;

                case WallCorner.EntityType.PROPNAME_GridlineZ:
                    {
                        var property = this.Class.GetProperty(EntityType.PROPNAME_AxisGridline);
                        OnEntityPropertyChanged(
                            new SimplePropertyChangedArgs(
                                this,
                                property,
                                new SimplePropertyValue(this, property,
                                                        ((SimplePropertyChangedArgs) e).PreviousValue),
                                new SimplePropertyValue(this, property, ((SimplePropertyChangedArgs) e).NewValue),
                                EntityPropertyChangeType.ItemValueChanged,
                                e.Flags
                                )
                            );
                    }
                    break;
            }

            base.OnWallCornerPropertyChanged(sender, e);
        }




        #region IGridlineCoordinateSource interface

        public double GetCoordinate(Gridline gridline)
        {
            /*if (gridline == GridlineZ)
                throw new Exception("Invalid Request. Sidewall's GridlineZ should be a coordinate based gridline.");
            else if(gridline == GridlineEnd1X)
                throw new Exception("Invalid Request. Sidewall's GridlineEnd1X should use PortalFrame as a CoordinateSource.");
            else if (gridline == GridlineEnd2X)
                throw new Exception("Invalid Request. Sidewall's GridlineEnd2X should use PortalFrame as a CoordinateSource.");*/

            throw new Exception("Invalid request, side wall gridlines can not return coordinates directly.");
        }

        public PropertySetResult SetCoordinate(Gridline gridline, double coordinate, PropertySetArgs propertySetArgs)
        {
            /*if (gridline == GridlineZ)
                throw new Exception("Invalid Request. Sidewall's GridlineZ should be a coordinate based gridline.");
            else if (gridline == GridlineEnd1X)
                throw new Exception("Invalid Request. Sidewall's GridlineEnd1X should use PortalFrame as a CoordinateSource.");
            else if (gridline == GridlineEnd2X)
                throw new Exception("Invalid Request. Sidewall's GridlineEnd2X should use PortalFrame as a CoordinateSource.");*/

            throw new Exception("Invalid request, coordinates for side wall gridlines can not be set.");
        }

        #endregion



        #region Dimensioning Methods

        public override string[] GetAvailableDimensionNames()
        {
            return new string[] { "Length", "OffsetFront", "OffsetRear", "OffsetLeft", "OffsetRight" };
        }

        public override DimensionBase GetDimensionInstance(string name, DrawingController controller)
        {
            DimensionBase dim;
            Grid grid = Building.Grid; 

            switch (name.ToLower())
            {
                case "offsetfront":
                    {
                        GridDimension dimGrid = grid.GetDimensionInstance(AxisGridline, Building.GetBuildingOverallFrontGridline(), DimensionEndType.Movable, DimensionEndType.Movable, null) as GridDimension;
                        dimGrid.LengthDistribution = 1.0;       // NOTE: This may be the wrong way around
                        dimGrid.SizingMode = DimensionSizingMode.FullyFlexible;
                        //dim.End1Offset = ; //TODO
                        //dim.End2Offset = ;
                        //dim.IsInteractive = false;
                        return dimGrid;                        
                    }


                case "offsetrear":
                    {
                        GridDimension dimGrid = grid.GetDimensionInstance(Building.GetBuildingOverallRearGridline(), AxisGridline, DimensionEndType.Movable, DimensionEndType.Movable, null) as GridDimension;
                        dimGrid.SizingMode = DimensionSizingMode.FullyFlexible;
                        dimGrid.LengthDistribution = 0.0;       // NOTE: This may be the wrong way around
                        //TODO!!!
                        //dim.LengthMinimum = Math.Abs(bld.GetBuildingOverAllRearZCoord() - FindDimSetterRearZClamp());
                        //dim.LengthMaximum = Math.Abs(bld.GetBuildingOverAllRearZCoord() - FindDimSetterFrontZClamp());
                        //dim.End1Offset = ; //TODO
                        //dim.End2Offset = ;
                        return dimGrid;                        
                    }


                case "offsetleft":
                    if (End1PortalFrame.Index == 0)
                        return null;
                    else
                    {
                        dim = grid.GetDimensionInstance(Building.GridlineLeft, End1Gridline, DimensionEndType.Movable, DimensionEndType.Movable, null);
                        dim.SizingMode = DimensionSizingMode.FullyFlexible;
                        //TODO!!!
                        //dim.LengthMinimum = Math.Abs(bld.GetBuildingOverAllRearZCoord() - FindDimSetterRearZClamp());
                        //dim.LengthMaximum = Math.Abs(bld.GetBuildingOverAllRearZCoord() - FindDimSetterFrontZClamp());

                        //TODO, these will depend on the corner type and connected walls ONCE we put wall corner in properly
                        //dim.End1Offset = ; 
                        dim.End2Offset = -Building.FramingProfileBreadth / 2;
                        return dim;
                    }

                case "offsetright":
                    if (End2PortalFrame.Index == Building.Frames.Count - 1)
                        return null;
                    else
                    {
                        dim = grid.GetDimensionInstance(End2Gridline, Building.GridlineRight, DimensionEndType.Movable, DimensionEndType.Movable, null);
                        dim.SizingMode = DimensionSizingMode.FullyFlexible;
                        //TODO!!!
                        //dim.LengthMinimum = Math.Abs(bld.GetBuildingOverAllRearZCoord() - FindDimSetterRearZClamp());
                        //dim.LengthMaximum = Math.Abs(bld.GetBuildingOverAllRearZCoord() - FindDimSetterFrontZClamp());

                        //TODO, these will depend on the corner type and connected walls ONCE we put wall corner in properly
                        dim.End1Offset = Building.FramingProfileBreadth / 2;
                        //dim.End2Offset = ;
                        return dim;
                    }


                case "grappleend1x":
                    {
                        dim = new GridlineGrapple(this.End1Gridline, this.End1Gridline, DimensionEndType.Movable, DimensionEndType.Movable, ModelAxis.X, "GrappleEnd1X", this);

                        //TODO: need to have some kind of logic to prevent layout change and limit the movement
                        List<Gridline> stops = new List<Gridline>();
                        for (int i = 0; i < this.End2WallCorner.PortalFrame.Index; i++)
                            stops.Add((Building.Frames[i] as PortalFrame).GridlineX);

                        if (stops.Count == 1)
                            return null;

                        ((GridlineGrapple)dim).GridlineStops = stops;
                        dim.SizingMode = DimensionSizingMode.GridlineStopsOnly | DimensionSizingMode.Draggable;

                        return dim;
                    }


                case "grappleend2x":
                    {
                        dim = new GridlineGrapple(this.End2Gridline, this.End2Gridline, DimensionEndType.Movable, DimensionEndType.Movable, ModelAxis.X, "GrappleEnd2X", this);

                        //TODO: need to have some kind of logic to prevent layout change and limit the movement
                        List<Gridline> stops = new List<Gridline>();
                        for (int i = this.End1WallCorner.PortalFrame.Index + 1; i < this.Building.Frames.Count; i++)
                            stops.Add((Building.Frames[i] as PortalFrame).GridlineX);

                        if (stops.Count == 1)
                            return null;

                        ((GridlineGrapple)dim).GridlineStops = stops;
                        dim.SizingMode = DimensionSizingMode.GridlineStopsOnly | DimensionSizingMode.Draggable;

                        return dim;
                    }

                case "grapplez":
                    {
                        dim = new GridlineGrapple(AxisGridline, AxisGridline, DimensionEndType.Movable, DimensionEndType.Movable, ModelAxis.Z, "GrappleZ", this);

                        List<Gridline> stops = new List<Gridline>();
                        for (int i = 0; i < this.Building.Grid.GridlinesZ.Count; i++)
                            stops.Add(Building.Grid.GridlinesZ[i] as Gridline);

                        ((GridlineGrapple)dim).GridlineStops = stops;
                        dim.SizingMode = DimensionSizingMode.FullyFlexible | DimensionSizingMode.Draggable;

                        return dim;
                    }

                    
                    
                default:
                    return base.GetDimensionInstance(name, controller);
            }
        }

        public override string[] GetLinkedDimensionIds(string name)
        {
            return base.GetLinkedDimensionIds(name);
        }

        public override void AppendDimensions(Dimensioner dimensioner, DimensionBuildEventArgs e)
        {
            dimensioner.DimensionSideWall(this, e);
        }

        private double FindDimSetterFrontZClamp()
        {
            double zClamp = Building.GetBuildingOverallFrontZCoord() - Building.GirtDepth;

            double minAwningZClamp = Building.GetBuildingOverallFrontZCoord();
            foreach (Awning awning in Building.Awnings.GetValuesEntitiesAs<Awning>())
            {
                double awningsZClampRecurseLeft = minAwningZClamp;
                double awningsZClampRecurseRight = minAwningZClamp;

                if (awning.Orientation == ModelAxisDirection.Front &&
                    !(awning.RightFrameIndex <= this.End1PortalFrame.Index || awning.LeftFrameIndex >= this.End2PortalFrame.Index))
                {
                    awningsZClampRecurseLeft = awning.OuterZCoordinate;
                    awningsZClampRecurseRight = awning.OuterZCoordinate;

                    Awning awningToRecurse = awning;
                    bool breakForLoop = false;

                    while(awningToRecurse.RightFrameIndex > this.End1PortalFrame.Index)
                    {
                        if (Math.Round(awningsZClampRecurseLeft, 2) > Math.Round(awningToRecurse.OuterZCoordinate, 2))
                            awningsZClampRecurseLeft = awningToRecurse.OuterZCoordinate;
                        
                        Awning leftNeighbour = awningToRecurse.GetNeighbourAwningLeft();
                        if (leftNeighbour == null)
                        {
                            if (awningToRecurse.LeftFrameIndex > this.End1PortalFrame.Index)
                            {
                                zClamp = Building.FrontZCoordinate - Building.GirtDepth;
                                breakForLoop = true;
                            }                            
                            break;
                        }
                        else
                            awningToRecurse = leftNeighbour;
                    }
                    if (breakForLoop)
                        break;

                    awningToRecurse = awning;                    
                    while (awningToRecurse.LeftFrameIndex < this.End2PortalFrame.Index)
                    {
                        if (Math.Round(awningsZClampRecurseRight, 2) > Math.Round(awningToRecurse.OuterZCoordinate, 2))
                            awningsZClampRecurseRight = awningToRecurse.OuterZCoordinate;

                        Awning rightNeighbour = awningToRecurse.GetNeighbourAwningRight();
                        if (rightNeighbour == null)
                        {
                            if (awningToRecurse.RightFrameIndex < this.End2PortalFrame.Index)
                            {
                                zClamp = Building.FrontZCoordinate - Building.GirtDepth;
                                breakForLoop = true;
                            }
                            break;
                        }
                        else
                            awningToRecurse = rightNeighbour;
                    }
                    if (breakForLoop)
                        break;                    
                }
                minAwningZClamp = Math.Min(awningsZClampRecurseLeft, awningsZClampRecurseRight);
                if (Math.Round(minAwningZClamp - Building.GirtDepth, 2) < Math.Round(zClamp, 2))
                    zClamp = minAwningZClamp - Building.GirtDepth;
            }

            foreach (Wall wall in Building.Walls.GetValuesEntitiesAs<Wall>())
            {
                if (wall.Axis == ModelAxis.X && wall.OuterCoordinate > this.OuterCoordinate &&
                    !(((SideWall)wall).End2PortalFrame.Index <= this.End1PortalFrame.Index || ((SideWall)wall).End1PortalFrame.Index >= this.End2PortalFrame.Index))
                {
                    if (Math.Round(wall.OuterCoordinate, 2) < Math.Round(zClamp, 2))
                        zClamp = wall.OuterCoordinate;
                }
            }

            return zClamp;
        }

        private double FindDimSetterRearZClamp()
        {
            double zClamp = Building.GetBuildingOverallRearZCoord() + Building.GirtDepth;

            double maxAwningZClamp = Building.GetBuildingOverallRearZCoord();
            foreach (Awning awning in Building.Awnings.GetValuesEntitiesAs<Awning>())
            {
                double awningsZClampRecurseLeft = maxAwningZClamp;
                double awningsZClampRecurseRight = maxAwningZClamp;

                if (awning.Orientation == ModelAxisDirection.Rear &&
                    !(awning.RightFrameIndex <= this.End1PortalFrame.Index || awning.LeftFrameIndex >= this.End2PortalFrame.Index))
                {
                    awningsZClampRecurseLeft = awning.OuterZCoordinate;
                    awningsZClampRecurseRight = awning.OuterZCoordinate;

                    Awning awningToRecurse = awning;
                    bool breakForLoop = false;

                    while (awningToRecurse.RightFrameIndex > this.End1PortalFrame.Index)
                    {
                        if (Math.Round(awningsZClampRecurseLeft, 2) < Math.Round(awningToRecurse.OuterZCoordinate, 2))
                            awningsZClampRecurseLeft = awningToRecurse.OuterZCoordinate;

                        Awning leftNeighbour = awningToRecurse.GetNeighbourAwningLeft();
                        if (leftNeighbour == null)
                        {
                            if (awningToRecurse.LeftFrameIndex > this.End1PortalFrame.Index)
                            {
                                zClamp = Building.RearZCoordinate + Building.GirtDepth;
                                breakForLoop = true;
                            }
                            break;
                        }
                        else
                            awningToRecurse = leftNeighbour;
                    }
                    if (breakForLoop)
                        break;

                    awningToRecurse = awning;
                    while (awningToRecurse.LeftFrameIndex < this.End2PortalFrame.Index)
                    {
                        if (Math.Round(awningsZClampRecurseRight, 2) < Math.Round(awningToRecurse.OuterZCoordinate, 2))
                            awningsZClampRecurseRight = awningToRecurse.OuterZCoordinate;

                        Awning rightNeighbour = awningToRecurse.GetNeighbourAwningRight();
                        if (rightNeighbour == null)
                        {
                            if (awningToRecurse.RightFrameIndex < this.End2PortalFrame.Index)
                            {
                                zClamp = Building.RearZCoordinate + Building.GirtDepth;
                                breakForLoop = true;
                            }
                            break;
                        }
                        else
                            awningToRecurse = rightNeighbour;
                    }
                    if (breakForLoop)
                        break;
                }
                maxAwningZClamp = Math.Max(awningsZClampRecurseLeft, awningsZClampRecurseRight);
                if (Math.Round(maxAwningZClamp + Building.GirtDepth, 2) > Math.Round(zClamp, 2))
                    zClamp = maxAwningZClamp + Building.GirtDepth;
            }

            foreach (Wall wall in Building.Walls.ValuesEntities)
            {
                if (wall.Axis == ModelAxis.X && wall.OuterCoordinate < this.OuterCoordinate &&
                    !(((SideWall)wall).End2PortalFrame.Index <= this.End1PortalFrame.Index || ((SideWall)wall).End1PortalFrame.Index >= this.End2PortalFrame.Index))
                {
                    if (Math.Round(wall.OuterCoordinate, 2) > Math.Round(zClamp, 2))
                        zClamp = wall.OuterCoordinate;
                }
            }

            return zClamp;
        }

        public SideWall GetNextSideWallLeft()
        {
            SideWall result = null;

            if (this._end1PortalFrame.Index == 0)
                return null;

            foreach (Wall wall in Building.Walls.GetValuesEntitiesAs<Wall>())
            {
                if (wall.Axis == ModelAxis.X && wall.AxisGridline == this.AxisGridline)
                {
                    if (wall.End2Gridline.Index <= this.End1Gridline.Index)
                    {
                        if (result == null || wall.End2Gridline.Index > result.End2Gridline.Index)
                        {
                            // Current awning is "closer" to the left of this awning
                            result = wall as SideWall;
                        }
                    }
                }
            }

            return result;
        }

        public SideWall GetNextSideWallRight()
        {
            SideWall result = null;

            if (this._end2PortalFrame.Index == Building.Frames.Count - 1)
                return null;

            foreach (Wall wall in Building.Walls.GetValuesEntitiesAs<Wall>())
            {
                if (wall.Axis == ModelAxis.X && wall.AxisGridline == this.AxisGridline)
                {
                    if (wall.End2Gridline.Index <= this.End1Gridline.Index)
                    {
                        if (result == null || wall.End2Gridline.Index > result.End2Gridline.Index)
                        {
                            // Current awning is "closer" to the left of this awning
                            result = wall as SideWall;
                        }
                    }
                }
            }

            return result;
        }

        #endregion



        #region Validation

        public override void Validate(Validator Validator, ValidationMessageCollection Messages)
        {
            Validator.ValidateSideWall(this, Messages);
        }

        #endregion



        #region IAnchor Implementation

        public override double GetAnchorCoordinate(ModelAxisDirection edge)
        {
            switch (edge)
            {
                case ModelAxisDirection.Front:
                case ModelAxisDirection.Rear:
                    return (this.WallFaceDirection == edge)
                               ? this.OuterCoordinate
                               : this.InnerCoordinate;

                case ModelAxisDirection.Left:
                    return this.End1SheetingHCoordinate;

                case ModelAxisDirection.Right:
                    return this.End2SheetingHCoordinate;

                case ModelAxisDirection.Top:
                    return this.ActualTopHeight;

                case ModelAxisDirection.Bottom:
                    return this.BottomHeightCoordinate;

                default:
                    throw new ArgumentOutOfRangeException("edge", "Unrecognised edge value. Must be Top, Bottom, Right, Left, Front or Rear only");
            }
        }

        public override Gridline GetAnchorGridline(ModelAxisDirection edge)
        {
            switch (edge)
            {
                case ModelAxisDirection.Left:
                    return this.End1Gridline;

                case ModelAxisDirection.Right:
                    return this.End2Gridline;
                    

                case ModelAxisDirection.Front:
                case ModelAxisDirection.Rear:
                    return this.AxisGridline;


                case ModelAxisDirection.Top:
                    return (this.Building != null)
                               ? this.Building.GridlineApex
                               : null;

                case ModelAxisDirection.Bottom:
                    return (this.Building != null)
                               ? this.Building.GridlineBottom
                               : null;

                default:
                    return null;
            }
        }
        
        #endregion // IAnchor Implementation



        #region CMF Methods

        protected override bool DoTryGetClrPropertyValue(string clrPropertyName, out object value)
        {
            switch (clrPropertyName)
            {
                default:
                    return base.DoTryGetClrPropertyValue(clrPropertyName, out value);
            }
        }

        protected override bool DoTrySetClrPropertyValue(string clrPropertyName, object value)
        {
            switch (clrPropertyName)
            {
                default:
                    return base.DoTrySetClrPropertyValue(clrPropertyName, value);
            }
        }


        #endregion 
        


        #region CMFType Implementation

        public new class EntityType : EntityTypeBase
        {
            #region Property Name Constants

            public static readonly Guid CMF_CLASSID = new Guid("DDDF2EC3-3227-4D9F-A1D5-F62E79D7441A");
            public static readonly Guid CMF_SCHEMAID = new Guid("D8733003-118B-4824-B9F2-1C54773139F4");

            public const string CMF_CLASSNAME = "SideWall";

            //Virtual
            public const string PROPNAME_AxisGridline = "SideWall.AxisGridline";
            public static readonly Guid PROPID_AxisGridline = new Guid("5A62F449-7883-46CC-B595-0B4BD40C8961");

            public const string PROPNAME_End1Gridline = "SideWall.End1Gridline";
            public static readonly Guid PROPID_End1Gridline = new Guid("2F1ECEB6-121D-4B2C-AAB4-B165A74C1C64");

            public const string PROPNAME_End2Gridline = "SideWall.End2Gridline";
            public static readonly Guid PROPID_End2Gridline = new Guid("EDF9CB5B-377A-49AD-800B-68B256279FE0");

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
                        Id = PROPID_AxisGridline,
                        Name = PROPNAME_AxisGridline,
                        Domain = environment.Root,
                        InitialState = ObjectInitState.Virtual,

                        Type = PropertyTypes.Simple,
                        ValueType = ValueTypes.EntityLink,
                        Scope = PropertyScope.Entity,
                        StorageType = PropertyStorageType.CLRStorage,
                        ClrPropertyName = "AxisGridline"
                    }
                );

                entityClass.RegisterVirtualProperty(
                    new Property(environment)
                    {
                        Id = PROPID_End1Gridline,
                        Name = PROPNAME_End1Gridline,
                        Domain = environment.Root,
                        InitialState = ObjectInitState.Virtual,

                        Type = PropertyTypes.Simple,
                        ValueType = ValueTypes.EntityLink,
                        Scope = PropertyScope.Entity,
                        StorageType = PropertyStorageType.CLRStorage,
                        ClrPropertyName = "End1Gridline"
                    }
                );


                entityClass.RegisterVirtualProperty(
                    new Property(environment)
                    {
                        Id = PROPID_End2Gridline,
                        Name = PROPNAME_End2Gridline,
                        Domain = environment.Root,
                        InitialState = ObjectInitState.Virtual,

                        Type = PropertyTypes.Simple,
                        ValueType = ValueTypes.EntityLink,
                        Scope = PropertyScope.Entity,
                        StorageType = PropertyStorageType.CLRStorage,
                        ClrPropertyName = "End2Gridline"
                    }
                );

            }


            protected override void DoRegisterVirtualPropertiesSettings(Class entityClass)
            {
                var environment = entityClass.Environment;

                // STEP 1: Default settings for virtual properties
                    entityClass.GetProperty(PROPNAME_AxisGridline).Settings =
                        new SimplePropertySettings(environment, new EntityInitArgs(ObjectInitState.Virtual))
                        {
                            Domain = entityClass.Domain,
                            Title = "Axis Gridline",
                            Description = "",
                            IsUserVisible = false,
                            IsUserEditable = true,
                            IsOptional = false,
                            IsReadOnly = false,
                            IsGroupSettable = false,
                            DisplaySuggestion = PropertyDisplaySuggestion.ComboBox
                        };

                    entityClass.GetProperty(PROPNAME_End1Gridline).Settings =
                        new SimplePropertySettings(environment, new EntityInitArgs(ObjectInitState.Virtual))
                        {
                            Domain = entityClass.Domain,
                            Title = "End 1 Gridline",
                            Description = "",
                            IsUserVisible = false,
                            IsUserEditable = true,
                            IsOptional = false,
                            IsReadOnly = false,
                            IsGroupSettable = false,
                            DisplaySuggestion = PropertyDisplaySuggestion.ComboBox
                        };

                    entityClass.GetProperty(PROPNAME_End2Gridline).Settings =
                        new SimplePropertySettings(environment, new EntityInitArgs(ObjectInitState.Virtual))
                        {
                            Domain = entityClass.Domain,
                            Title = "End 2 Gridline",
                            Description = "",
                            IsUserVisible = false,
                            IsUserEditable = true,
                            IsOptional = false,
                            IsReadOnly = false,
                            IsGroupSettable = false,
                            DisplaySuggestion = PropertyDisplaySuggestion.ComboBox
                        };


                // STEP 2: Settings overrides for inherited virtual properties


            }



			protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
			{
                return new SideWall(environment, args);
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