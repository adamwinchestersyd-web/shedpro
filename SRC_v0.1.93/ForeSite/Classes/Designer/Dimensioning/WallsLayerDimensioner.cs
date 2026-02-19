using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Text;

using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.Drawing;
using ForeSite.Designer.ViewModel;
using Resolv.CMF.Entities;
using Resolv.Extensions.System;

namespace ForeSite.Designer.Dimensioning
{

    /// <summary>
    /// Dimensioner that adds dimensions to a drawing that relate to the walls layer. These dimensions 
    /// are intended to always be visible while the Walls layer is active.
    /// </summary>
    public class WallsLayerDimensioner : Dimensioner
    {
        private const string TIERNAME_WallGrappleLeftZ = "WallGrapplesLeftZ";
        private const string TIERNAME_WallGrappleRightZ = "WallGrapplesRightZ";
        private const string TIERNAME_WallGrappleRearX = "WallGrapplesRearX";
        private const string TIERNAME_WallGrappleFrontX = "WallGrapplesFrontX";


        public WallsLayerDimensioner()
            : base()
        {
        }

        protected override void DimensionComponent(DimensionedComponent component, DimensionBuildEventArgs e)
        {
            // STEP 1: Check Input
                if (component == null)
                    throw new ArgumentNullException("component");

                var building = component as Building;
                if (building == null)
                    throw new ArgumentException("This dimensioner only accepts components of type \"Building\"", "component");


            // STEP 2: Create Tiers / Specify Tier Order
                if (e.Pass == DimensionBuildPass.Building)
                {
                    var dimensions = e.DimensionSet;
                    dimensions.AddTier("WallsRearX", ModelAxis.X, 6000, (ModelAxisDirection.Rear | ModelAxisDirection.Bottom), (ModelAxisDirection.Top | ModelAxisDirection.Bottom | ModelAxisDirection.Rear));
                    dimensions.AddTier("WallsFrontX", ModelAxis.X, 6000, (ModelAxisDirection.Front | ModelAxisDirection.Bottom), (ModelAxisDirection.Top | ModelAxisDirection.Bottom | ModelAxisDirection.Front));

                    dimensions.AddTier("WallsLeftZ", ModelAxis.Z, 6000, (ModelAxisDirection.Left | ModelAxisDirection.Bottom), (ModelAxisDirection.Top | ModelAxisDirection.Bottom | ModelAxisDirection.Left));
                    dimensions.AddTier("WallsRightZ", ModelAxis.Z, 6000, (ModelAxisDirection.Right | ModelAxisDirection.Bottom), (ModelAxisDirection.Top | ModelAxisDirection.Bottom | ModelAxisDirection.Right));

                    dimensions.AddTier("WallsRearY", ModelAxis.Y, 6000, ModelAxisDirection.Rear);
                    dimensions.AddTier("WallsFrontY", ModelAxis.Y, 6000, ModelAxisDirection.Front);
                    dimensions.AddTier("WallsLeftY", ModelAxis.Y, 6000, ModelAxisDirection.Left);
                    dimensions.AddTier("WallsRightY", ModelAxis.Y, 6000, ModelAxisDirection.Right);                    
                }

            // STEP 3: Dimension all openings in all walls in the building
                building.AppendDimensions(this, e);

        }


        public override void DimensionBuilding(Building target, DimensionBuildEventArgs e)
        {
            // STEP 1: Only apply dimensions in first pass
                if (e.Pass != DimensionBuildPass.Building)
                    return;

            // STEP 2: Check Input
                var grid = target.Grid;
                Debug.Assert((grid != null), "Could not get a reference to the Building Grid");

                var controller = e.DrawingController;
                Debug.Assert((controller != null), "Could not get a reference to the active Drawing Controller");

                var dimensions = e.DimensionSet;
                Debug.Assert((dimensions != null), "Could not get a reference to the output Dimension Set");

                if ((grid == null) || (controller == null))
                    return;

                var wallLayer = controller.DrawingLayers["walls"];


            // STEP 3: Abort if nothing to do
            
                // 3a) ABORT if no walls
                    if (target.Walls.Count == 0)
                        return;

                // 3b) Only dimension user relocatable walls
                    if (!Wall.BuildingHasWalls<Wall>(target, userRelocatableOnly: true))
                        return;

                // 3c) Abort if we are not a top-down or bottom-up view
                    if (controller.DrawingViewDirection.GetAxis() != ModelAxis.Y)
                        return;


            // STEP 4: Add dimensions for resizing individual walls

                // 4a) Dimension side walls in "rear" half of building
                {
                    DimensionTier tier;
                    if (dimensions.TryGetTier("WallsRearX", out tier))
                    {
                        var gridline = target.GridlineCenter;
                        DimensionWallsByGridline(gridline, target.GridlineLeft, target.GridlineRight, ModelAxisDirection.Rear, tier, e);
                    }
                }

                // 4b) Dimension side walls in "front" half of building
                {
                    DimensionTier tier;
                    if (dimensions.TryGetTier("WallsFrontX", out tier))
                    {
                        var gridline = target.Grid.GridlinesZ[target.GridlineCenter.Index + 1] as Gridline;
                        DimensionWallsByGridline(gridline, target.GridlineLeft, target.GridlineRight, ModelAxisDirection.Front, tier, e);
                    }
                }

                // 4c) Dimension side walls in "left" half of building
                var xGridlineCenterIndex = target.Grid.GridlinesX.Count / 2;
                {
                    DimensionTier tier;
                    if (dimensions.TryGetTier("WallsLeftZ", out tier))
                    {
                        var gridline = target.Grid.GridlinesX[xGridlineCenterIndex] as Gridline;
                        DimensionWallsByGridline(gridline, target.GetBuildingOverallRearGridline(), target.GetBuildingOverallFrontGridline(), ModelAxisDirection.Left, tier, e);
                    }
                }

                // 4d) Dimension side walls in "right" half of building
                {
                    DimensionTier tier;
                    if (dimensions.TryGetTier("WallsRightZ", out tier))
                    {
                        var gridline = target.Grid.GridlinesX[xGridlineCenterIndex + 1] as Gridline;
                        DimensionWallsByGridline(gridline, target.GetBuildingOverallRearGridline(), target.GetBuildingOverallFrontGridline(), ModelAxisDirection.Right, tier, e);
                    }
                }


            // STEP 5: Add dimensions and grapples for modifying overall wall layout
                if (controller.DrawingOutputMode == DrawingOutputMode.OutputModeInteractive)
                {
                    // 5a) Z Axis
                    var gridAxisZ = grid.GetGridAxis(ModelAxis.Z);
                    this.DimensionGridAxis_WallDimensions(gridAxisZ, gridAxisZ.Gridlines.GetValuesAs<Gridline>(), dimensions, TIERNAME_WallGrappleLeftZ, ModelAxisDirection.Left | ModelAxisDirection.Bottom, controller, wallLayer);
                    this.DimensionGridAxis_WallDimensions(gridAxisZ, gridAxisZ.Gridlines.GetValuesAs<Gridline>(), dimensions, TIERNAME_WallGrappleRightZ, ModelAxisDirection.Right | ModelAxisDirection.Bottom, controller, wallLayer);

                    // 5b) X Axis
                    var gridAxisX = grid.GetGridAxis(ModelAxis.X);
                    this.DimensionGridAxis_WallDimensions(gridAxisX, target.GetBayGridlines(), dimensions, TIERNAME_WallGrappleRearX, ModelAxisDirection.Rear | ModelAxisDirection.Bottom, controller, wallLayer);
                    this.DimensionGridAxis_WallDimensions(gridAxisX, target.GetBayGridlines(), dimensions, TIERNAME_WallGrappleFrontX, ModelAxisDirection.Front | ModelAxisDirection.Bottom, controller, wallLayer);                    
                }
        }


        /// <summary>
        /// Appends dimensions and grapples for overall wall layout
        /// </summary>
        /// <param name="gridAxis"></param>
        /// <param name="gridlines"></param>
        /// <param name="dimensions"></param>
        /// <param name="dimensionTierNameBase"></param>
        /// <param name="alignment"> </param>
        /// <param name="controller"></param>
        /// <param name="layer"></param>
        public void DimensionGridAxis_WallDimensions(GridAxis gridAxis, IEnumerable<Gridline> gridlines, AnnotationCollection dimensions, string dimensionTierNameBase, ModelAxisDirection alignment, DrawingController controller, DrawingLayer layer)
        {
            // STEP 1: Check input / initialise working variables
                if (controller.DrawingViewDirection.GetAxis() != ModelAxis.Y)   // Only generate grapples in plan view
                    return;

                if ((gridAxis.Axis != ModelAxis.X) && (gridAxis.Axis != ModelAxis.Z))
                    throw new ArgumentOutOfRangeException("gridAxis", "DimensionGridAxis_WallDimensions only accepts horizontal grid axes (X or Z)");

                var grid = gridAxis.Grid;
                if (grid == null)
                    throw new ArgumentException("Could not get a reference to the parent grid", "gridAxis");

                var building = grid.Building;
                if (building == null)
                    throw new ArgumentException("Could not get a reference to the parent Building", "gridAxis");

                // Local copy of Axis enum
                var gridlinesAxis = gridAxis.Axis;
                var dimensionInstanceName = (gridlinesAxis == ModelAxis.Z) ? "WallGrappleZ" : "WallGrappleX";

            // STEP 2: Ensure we have the necessary tier
                var dimensionTierName = dimensionTierNameBase + ((gridlinesAxis == ModelAxis.Z) ? "Left" : "Rear");
                dimensions.EnsureTier(
                        dimensionTierName,
                        gridAxis.Axis,
                        6000,
                        alignment,
                        ModelAxisDirection.ALL
                    );

            // STEP 3: Iterate over specified gridlines
                Gridline gridlinePrev = null;
                foreach (var gridline in gridlines)
                {
                    // 3a) Try to get grapple for the specified gridline
                        var grapple = gridline.GetDimensionInstance(dimensionInstanceName, null);    // Will return NULL if no walls are on the gridline
                        if (grapple == null) continue;
                        dimensions.AddDimension(grapple, dimensionTierName, layer, autoCreateAdditionalTiers: false);

                    // 3b) Get dimension between gridlines
                        //if (gridlinePrev != null)
                        //{
                        //    var dim = grid.GetDimensionInstance(gridlinePrev, gridline, DimensionEndType.Movable, DimensionEndType.Movable, null) as GridDimension;
                        //    if (dim != null)
                        //    {
                        //        dim.DrawingRegions = DimensionRegion.DimensionLockIcon | DimensionRegion.DimensionText | DimensionRegion.DimensionBody;
                        //        dim.SizingMode = DimensionSizingMode.FullyFlexible;

                        //        dimensions.AddDimension(dim, dimensionTierName, layer, autoCreateAdditionalTiers: false);
                        //    }
                        //}

                    // 3c) Store reference to this gridline for future iterations
                    gridlinePrev = gridline;
                }
        }



        private void DimensionWallsByGridline(Gridline startGridline, Gridline end1Gridline, Gridline end2Gridline, ModelAxisDirection direction, DimensionTier startTier, DimensionBuildEventArgs e)
        {
            // STEP 1: Check arguments and abort if unable to continue
                var controller = e.DrawingController;
                if (controller == null) return;

                if (startGridline == null)
                    throw new ArgumentNullException("startGridline");

                if (startGridline.Axis != ModelAxis.X && startGridline.Axis != ModelAxis.Z)
                    throw new ArgumentException("Invalid gridline for start point in OpeningsLayerDimensioner.DimensionWallsOpeningsByGridline(). Must be an X or Z axis gridline.", "startGridline");

                if (startTier == null)
                    throw new ArgumentNullException("startTier");

                if (controller.ToDrawingAxes(startTier.ModelAxis) == DrawingAxis.ZOrder)
                    return;

            // Initialise gridline index increment
                var directionStep = (int)direction.GetAxisIncrement();  // -1 or 1
                if (directionStep == 0) throw new Exception("Error. Could not determine Axis Increment (step) in OpeningsLayerDimensioner.DimensionWallsOpeningsByGridline()");

                var building = startGridline.Building;
                if ((building == null) || (building.Grid == null))
                    return;

            // STEP 2: Initialise working variables
                var gridAxis = building.Grid.GetGridAxis(startGridline.Axis);
                var gridlineCollection = gridAxis.Gridlines;

                var gridlineIdx = startGridline.Index;
                DimensionTier currentTier = startTier;
                var currentTierNestingLevel = 1;

                var layer = e.DrawingController.DrawingLayers["walls"];

            // STEP 3: Iterate over gridlines, starting from the specified start point and picking up walls along each gridline encountered
                while (gridlineIdx >= 0 && gridlineIdx < gridlineCollection.Count)
                {
                    var gridline = gridlineCollection[gridlineIdx] as Gridline;

                    this.DimensionWallsByGridline(building, gridline, end1Gridline, end2Gridline, startTier, ref currentTier, ref currentTierNestingLevel, e.DimensionSet, layer);

                    gridlineIdx += directionStep;

                    // FLAG that a new tier must be created
                    if (currentTier.DimensionsCount > 0)
                        currentTier = null;
                }
        }


        private void DimensionWallsByGridline(Building building, Gridline gridline, Gridline end1Gridline, Gridline end2Gridline, DimensionTier startTier, ref DimensionTier currentTier, ref int currentTierNestingLevel, AnnotationCollection dimensions, DrawingLayer layer)
        {
            const int C_TIER_WEIGHT_STEP = 10;

            // STEP 1: Check Input
                if (gridline == null) return;

            // STEP 2: Initialise working variables
                var controller = dimensions.DrawingController;

            // STEP 3: Get walls along gridline, grouped into "sets" of end-to-end walls
                List<List<Wall>> walls = Wall.GetWallsAlongAxisGroupedAndSorted(building, gridline);
                if (walls == null || walls.Count == 0) return;

            // STEP 4: Create two new tiers: one for total length of wall spans and one for 
            //         lengths of individual walls
                if (currentTier == null)
                {
                    currentTierNestingLevel++;
                    string currentTierName = startTier.Name + (currentTierNestingLevel + 1).ToString(CultureInfo.InvariantCulture);
                    currentTier = dimensions.EnsureTier(currentTierName, startTier.ModelAxis, startTier.Weight + (currentTierNestingLevel*C_TIER_WEIGHT_STEP), startTier.Alignment, startTier.VisibleDirections);
                }

                if (currentTier == null)
                    return;     // Previous step failed to create a new tier (possibly it is hidden for the current view direction?)

                var currentTierExtra = dimensions.EnsureTier(
                    String.Concat(startTier.Name, "_EXTRA_", (currentTierNestingLevel + 1).ToString(CultureInfo.InvariantCulture)),
                    startTier.ModelAxis,
                    currentTier.Weight + (C_TIER_WEIGHT_STEP / 2),
                    startTier.Alignment,
                    startTier.VisibleDirections
                );

            // STEP 5: Iterate over walls found
                var wallSpansProcessed = new Dictionary<Guid, WallSpan>();
                foreach (List<Wall> wallSet in walls)
                {
                    GridDimension leadInDimension = null;
                    Wall lastWall = null;
                    WallSpan lastWallSpan = null;

                    foreach (Wall wall in wallSet)
                    {
                        var wallSpan = wall.WallSpan;
                        if (wallSpan == null || wallSpan.IsDeleted || !wallSpan.IsRenderable) 
                            continue;

                        

                        if (leadInDimension == null)
                        {
                            var wallSpanBounds = wallSpan.GetWallBounds(WallBoundsType.Sheeting, GeometryType.AsConstructed);

                            leadInDimension = building.Grid.GetDimensionInstance(end1Gridline, wall.End1Gridline);
                            leadInDimension.InteractiveRegions = DimensionRegion.ALL;
                            leadInDimension.SizingMode = DimensionSizingMode.FullyFlexible;
                            leadInDimension.End2Offset = wallSpanBounds.HMin - wallSpan.End1Gridline.Coordinate;

                            if (wall.End1Gridline != end1Gridline)
                                DimensionWallsByGridline_AddFilteredGridDimension(building, end1Gridline, end2Gridline, dimensions, leadInDimension, currentTierExtra.Name, layer, autoCreateAdditionalTiers: true);
                        }

                        
                        if (!wallSpansProcessed.ContainsKey(wallSpan.Id))
                        {
                            var wallSpanDim = (GridDimension)wallSpan.GetDimensionInstance("Length", null);
                            wallSpanDim.InteractiveRegions = DimensionRegion.ALL;
                            wallSpanDim.SizingMode = DimensionSizingMode.FullyFlexible;

                            DimensionWallsByGridline_AddFilteredGridDimension(building, end1Gridline, end2Gridline, dimensions, wallSpanDim, currentTierExtra.Name, layer, autoCreateAdditionalTiers: true);
                            wallSpansProcessed.Add(wallSpan.Id, wallSpan);
                        }

                        if (wall.End1Gridline != wallSpan.End1Gridline || wall.End2Gridline != wallSpan.End2Gridline)
                        {
                            var wallDim = (GridDimension)wall.GetDimensionInstance("Length", null);
                            wallDim.InteractiveRegions = DimensionRegion.ALL;
                            wallDim.SizingMode = DimensionSizingMode.FullyFlexible;

                            DimensionWallsByGridline_AddFilteredGridDimension(building, end1Gridline, end2Gridline, dimensions, wallDim, currentTier.Name, layer, autoCreateAdditionalTiers: true);
                        }

                        lastWall = wall;
                        lastWallSpan = wallSpan;
                    }

                    if ((lastWallSpan != null) && (lastWallSpan.End2Gridline != end2Gridline))
                    {
                        var lastWallSpanBounds = lastWallSpan.GetWallBounds(WallBoundsType.Sheeting, GeometryType.AsConstructed);

                        var leadOutDimension = building.Grid.GetDimensionInstance(lastWallSpan.End2Gridline, end2Gridline);
                        leadOutDimension.InteractiveRegions = DimensionRegion.ALL;
                        leadOutDimension.SizingMode = DimensionSizingMode.FullyFlexible;
                        leadOutDimension.End1Offset = lastWallSpanBounds.HMax - lastWallSpan.End2Gridline.Coordinate;

                        DimensionWallsByGridline_AddFilteredGridDimension(building, end1Gridline, end2Gridline, dimensions, leadOutDimension, currentTierExtra.Name, layer, autoCreateAdditionalTiers: true);
                    }
                }


        }

        private void DimensionWallsByGridline_AddFilteredGridDimension(Building building, Gridline end1Gridline, Gridline end2Gridline, AnnotationCollection dimensions, GridDimension dimension, string tierName, DrawingLayer layer, bool autoCreateAdditionalTiers = true)
        {
            // STEP 1: Do not add dimensions that duplicate key dimensions
                if (dimension.End1Gridline == building.GridlineRear && dimension.End2Gridline == building.GridlineFront)
                    return;

                if (dimension.End1Gridline == building.GridlineLeft && dimension.End2Gridline == building.GridlineRight)
                    return;

                if (dimension.End1Gridline == end1Gridline && dimension.End2Gridline == end2Gridline)
                    return;

                if (
                    dimension.End1Gridline == building.LeftBoundingPortalFrame.GridlineX
                    && dimension.End2Gridline == building.RightBoundingPortalFrame.GridlineX
                    && dimension.End1DisplayCoordinate.IsEqualToModelDimension(0.0)
                    && dimension.End2DisplayCoordinate.IsEqualToModelDimension(building.Length)
                    )
                    return;

                // Users cannot modify dimension from edge of building to end frames. Hide these dimensions entirely if they are zero
                if (
                    (dimension.End1Gridline == building.GridlineLeft && dimension.End2Gridline == building.LeftBoundingPortalFrame.GridlineX)
                    || (dimension.End1Gridline == building.RightBoundingPortalFrame.GridlineX && dimension.End2Gridline == building.GridlineRight)
                    )
                {
                    dimension.IsInteractive = false;
                    if (dimension.DisplayLength == 0)
                        return;
                }

            // STEP 2: Do not repeat the same dimension on the same side of the drawing
                DimensionTier tier;
                if (!dimensions.TryGetTier(tierName, out tier))
                    return;


                List<GridDimension> dimensionsExisting;
                if (dimensions.TryGetDimensionsById(dimension.Id, out dimensionsExisting))
                {
                    foreach (var dimExisting in dimensionsExisting)
                    {
                        if (
                            dimExisting.End1Offset.IsEqualToModelDimension(dimension.End1Offset) && 
                            dimExisting.End2Offset.IsEqualToModelDimension(dimension.End2Offset) && 
                            (dimExisting.Tier.Alignment == tier.Alignment)
                           )
                            return;
                    }
                }

            // STEP 3: Add dimension
                dimensions.AddDimension(dimension, tierName, layer, autoCreateAdditionalTiers);
        }



        public override void DimensionGrid(Grid target, DimensionBuildEventArgs e)
        {
            // Do nothing
        }


        public override void DimensionGridline(Gridline target, DimensionBuildEventArgs e)
        {
            // Do nothing
        }


        private void DimensionAwning(Awning target, DimensionBuildEventArgs e)
        {
            //Do nothing.
        }

        public override void DimensionBarnAwning(BarnAwning target, DimensionBuildEventArgs e)
        {
            //Do nothing.
        }

        public override void DimensionStandardAwning(StandardAwning target, DimensionBuildEventArgs e)
        {
            //Do nothing.
        }

        public override void DimensionPortalFrame(PortalFrame target, DimensionBuildEventArgs e)
        {
            //Do nothing.
        }

        public override void DimensionAwningFrame(AwningFrame target, DimensionBuildEventArgs e)
        {
            // Do nothing
        }

        public override void DimensionColumn(Column target, DimensionBuildEventArgs e)
        {
            // Do nothing
        }

        public override void DimensionRakingBeam(RakingBeam target, DimensionBuildEventArgs e)
        {
            // Do nothing
        }

        public override void DimensionMullion(Mullion target, DimensionBuildEventArgs e)
        {
            // Do nothing
        }

        public override void DimensionEndWall(EndWall target, DimensionBuildEventArgs e)
        {
            //Do nothing.
        }

        public override void DimensionSideWall(SideWall target, DimensionBuildEventArgs e)
        {
            //Do nothing.
        }

        public override void DimensionOpening(Opening target, DimensionBuildEventArgs e)
        {
            // Do nothing
        }

        public override void DimensionOpeningClearOpening(ClearOpening target, DimensionBuildEventArgs e)
        {
            // Do nothing
        }

        public override void DimensionOpeningPADoor(PADoor target, DimensionBuildEventArgs e)
        {
            // Do nothing
        }

        public override void DimensionOpeningRAD(RAD target, DimensionBuildEventArgs e)
        {
            // Do nothing
        }

        public override void DimensionOpeningWindow(Window target, DimensionBuildEventArgs e)
        {
            // Do nothing
        }

        public override void DimensionFloorSection(FloorSection target, DimensionBuildEventArgs e)
        {
            // Do nothing
        }
    }
}
