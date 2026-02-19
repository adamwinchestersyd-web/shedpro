using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Media;
using ForeSite.CMF.Entities.Inventory.Parts.Hardware;
using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.Drawing;
using ForeSite.Designer.ViewModel;
using Resolv.CMF.Entities;
using Window = ForeSite.Designer.BuildingModel.Window;

namespace ForeSite.Designer.Dimensioning
{

    /// <summary>
    /// Dimensioner that adds "key" dimensions to a drawing (i.e. dimensions that are common to all layers)
    /// </summary>
    public class OpeningsLayerDimensioner : Dimensioner
    {
        private const double C_OPENINGLABEL_OFFSET = 5.0;

        private const string TierName_OpeningsRearX = "OpeningsRearX";
        private const string TierName_OpeningsFrontX = "OpeningsFrontX";
        private const string TierName_OpeningsLeftZ = "OpeningsLeftZ";
        private const string TierName_OpeningsRightZ = "OpeningsRightZ";
        private const string TierName_OpeningsRearY = "OpeningsRearY";
        private const string TierName_OpeningsFrontY = "OpeningsFrontY";
        private const string TierName_OpeningsLeftY = "OpeningsLeftY";
        private const string TierName_OpeningsRightY = "OpeningsRightY";

        //private const string TierName_OpeningsLabelsRearX = "OpeningsLabelsRearX";
        //private const string TierName_OpeningsLabelsFrontX = "OpeningsLabelsFrontX";
        //private const string TierName_OpeningsLabelsLeftZ = "OpeningsLabelsLeftZ";
        //private const string TierName_OpeningsLabelsRightZ = "OpeningsLabelsRightZ";
        //private const string TierName_OpeningsLabelsRearY = "OpeningsLabelsRearY";
        //private const string TierName_OpeningsLabelsFrontY = "OpeningsLabelsFrontY";
        //private const string TierName_OpeningsLabelsLeftY = "OpeningsLabelsLeftY";
        //private const string TierName_OpeningsLabelsRightY = "OpeningsLabelsRightY";


        public OpeningsLayerDimensioner()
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

                    dimensions.AddTier(TierName_OpeningsRearX, ModelAxis.X, 5010, (ModelAxisDirection.Rear | ModelAxisDirection.Bottom), (ModelAxisDirection.Top | ModelAxisDirection.Bottom | ModelAxisDirection.Rear));
                    dimensions.AddTier(TierName_OpeningsFrontX, ModelAxis.X, 5010, (ModelAxisDirection.Front | ModelAxisDirection.Bottom), (ModelAxisDirection.Top | ModelAxisDirection.Bottom | ModelAxisDirection.Front));

                    dimensions.AddTier(TierName_OpeningsLeftZ, ModelAxis.Z, 5010, (ModelAxisDirection.Left | ModelAxisDirection.Bottom), (ModelAxisDirection.Top | ModelAxisDirection.Bottom | ModelAxisDirection.Left));
                    dimensions.AddTier(TierName_OpeningsRightZ, ModelAxis.Z, 5010, (ModelAxisDirection.Right | ModelAxisDirection.Bottom), (ModelAxisDirection.Top | ModelAxisDirection.Bottom | ModelAxisDirection.Right));

                    dimensions.AddTier(TierName_OpeningsRearY, ModelAxis.Y, 5010, ModelAxisDirection.Rear);
                    dimensions.AddTier(TierName_OpeningsFrontY, ModelAxis.Y, 5010, ModelAxisDirection.Front);
                    dimensions.AddTier(TierName_OpeningsLeftY, ModelAxis.Y, 5010, ModelAxisDirection.Left);
                    dimensions.AddTier(TierName_OpeningsRightY, ModelAxis.Y, 5010, ModelAxisDirection.Right);

                    //dimensions.AddTier(TierName_OpeningsLabelsRearX, ModelAxis.X, 5000, (ModelAxisDirection.Rear | ModelAxisDirection.Bottom), (ModelAxisDirection.Top | ModelAxisDirection.Bottom | ModelAxisDirection.Rear));
                    //dimensions.AddTier(TierName_OpeningsLabelsFrontX, ModelAxis.X, 5000, (ModelAxisDirection.Front | ModelAxisDirection.Bottom), (ModelAxisDirection.Top | ModelAxisDirection.Bottom | ModelAxisDirection.Front));

                    //dimensions.AddTier(TierName_OpeningsLabelsLeftZ, ModelAxis.Z, 5000, (ModelAxisDirection.Left | ModelAxisDirection.Bottom), (ModelAxisDirection.Top | ModelAxisDirection.Bottom | ModelAxisDirection.Left));
                    //dimensions.AddTier(TierName_OpeningsLabelsRightZ, ModelAxis.Z, 5000, (ModelAxisDirection.Right | ModelAxisDirection.Bottom), (ModelAxisDirection.Top | ModelAxisDirection.Bottom | ModelAxisDirection.Right));

                    //dimensions.AddTier(TierName_OpeningsLabelsRearY, ModelAxis.Y, 5000, ModelAxisDirection.Rear);
                    //dimensions.AddTier(TierName_OpeningsLabelsFrontY, ModelAxis.Y, 5000, ModelAxisDirection.Front);
                    //dimensions.AddTier(TierName_OpeningsLabelsLeftY, ModelAxis.Y, 5000, ModelAxisDirection.Left);
                    //dimensions.AddTier(TierName_OpeningsLabelsRightY, ModelAxis.Y, 5000, ModelAxisDirection.Right);
                }

            // STEP 4: Dimension all openings in all walls in the building
                building.AppendDimensions(this, e);

        }


        public override void DimensionBuilding(Building target, DimensionBuildEventArgs e)
        {
            // STEP 1: Only apply dimensions in first pass
                if (e.Pass != DimensionBuildPass.Building)
                    return;

            // STEP 2: Add dimensions
                // 2a) Dimension side walls in "rear" half of building
                {
                    DimensionTier tier;
                    if (e.DimensionSet.TryGetTier("OpeningsRearX", out tier))
                    {
                        var gridline = target.GridlineCenter;
                        DimensionWallsOpeningsByGridline(gridline, ModelAxisDirection.Rear, tier, e);
                    }
                }

                // 2b) Dimension side walls in "front" half of building
                {
                    DimensionTier tier;
                    if (e.DimensionSet.TryGetTier("OpeningsFrontX", out tier))
                    {
                        var gridline = target.Grid.GridlinesZ[target.GridlineCenter.Index + 1] as Gridline;
                        DimensionWallsOpeningsByGridline(gridline, ModelAxisDirection.Front, tier, e);
                    }
                }



                // Determine threshhold for center of shed
                var buildingCenterX = target.Length/2;
                int xGridlineCenterIndex = target.Grid.GridlinesX.Count / 2;
                foreach (var gridline in target.Grid.GridlinesX.GetValuesAs<Gridline>())
                {
                    if (gridline.Coordinate >= buildingCenterX)
                    {
                        xGridlineCenterIndex = gridline.Index;
                        break;
                    }
                }

                // 2c) Dimension side walls in "right" half of building
                {
                    DimensionTier tier;
                    if (e.DimensionSet.TryGetTier("OpeningsRightZ", out tier))
                    {
                        var gridline = target.Grid.GridlinesX[xGridlineCenterIndex] as Gridline;
                        DimensionWallsOpeningsByGridline(gridline, ModelAxisDirection.Right, tier, e);
                    }
                }

                // 2c) Dimension side walls in "left" half of building
                {
                    DimensionTier tier;
                    if (e.DimensionSet.TryGetTier("OpeningsLeftZ", out tier))
                    {
                        int idx = Math.Max(0, xGridlineCenterIndex - 1);
                        var gridline = target.Grid.GridlinesX[idx] as Gridline;
                        DimensionWallsOpeningsByGridline(gridline, ModelAxisDirection.Left, tier, e);
                    }
                }






        }

        private void DimensionWallsOpeningsByGridline(Gridline startGridline, ModelAxisDirection direction, DimensionTier startTier, DimensionBuildEventArgs e, ModelAxisDirection wallFaceDirectionsFilter = ModelAxisDirection.ALL)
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
                var currentTierNestingLevel = 0;
                var layer = controller.DrawingLayers["openings"];

            // STEP 3: Iterate over gridlines, starting from the specified start point and picking up walls along each gridline encountered
                while (gridlineIdx >= 0 && gridlineIdx < gridlineCollection.Count)
                {
                    var gridline = gridlineCollection[gridlineIdx] as Gridline;

                    this.DimensionWallsOpeningsByGridline(building, gridline, startTier, ref currentTier, ref currentTierNestingLevel, e.DimensionSet, layer);

                    gridlineIdx += directionStep;

                    // FLAG that a new tier must be created
                    if (currentTier.DimensionsCount > 0)
                        currentTier = null;
                }
                
        }


        private void DimensionWallsOpeningsByGridline(Building building, Gridline gridline, DimensionTier startTier, ref DimensionTier currentTier, ref int currentTierNestingLevel, AnnotationCollection dimensions, DrawingLayer layer)
        {
            const int C_TIER_WEIGHT_STEP = 10;

            // STEP 1: Check Input
                if (gridline == null) return;

            // STEP 2: Initialise working variables
                var controller = dimensions.DrawingController;
                int openingsDimensioned = 0;
                List<Opening> openingsWithLockedAnchorOffsets = null;

            // STEP 3: Get walls along gridline, grouped into "sets" of end-to-end walls
                List<List<Wall>> walls = Wall.GetWallsAlongAxisGroupedAndSorted(building, gridline);
                if (walls == null || walls.Count == 0) return;


            // STEP 4: Create two new tiers: one for end-to-end opening dimensions and one for locked 
            //         anchor dimensions and opening-to-end-of-wall dimensions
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

            
            // STEP 5: Iterate over walls along gridline
                foreach (List<Wall> wallSet in walls)
                {
                    Wall wallPrevious = null;
                    Opening openingPrevious = null;

                    // Working list of dimensions to be added as a "set"
                    var dimensionsToAdd = new List<DimensionBase>();

                    foreach (var wall in wallSet)
                    {
                        // 5a) Get Openings
                            var openings = wall.GetOpeningsSorted();
                            if (openings == null || (openings.Length == 0)) continue;

                        // 5b) Iterate over openings in wall, adding "lower" dimension for each
                            foreach (var opening in openings)
                            {
                                openingsDimensioned++;

                                DimensionBase dimPrev = null;
                                if (opening.PreviousOpening != null)
                                {
                                    // OPTION 1: Opening has an adjacent opening "before" it (horizontally).
                                    dimPrev = opening.GetDimensionInstance(Opening.DimensionName_End1AdjacentOpeningOffset, controller);
                                } 
                                else if (openingPrevious != null)
                                {
                                    // OPTION 2: Opening has an adjacent opening "below" it (horizontally), but it is *not* part 
                                    //           of the same set of openings (the two openings are located between different anchors).

                                    // Add a non-editable dimension across the anchor(s) between the openings
                                    var openingPrevBounds = openingPrevious.GetBounds(WallBoundsType.FramingInline);
                                    var openingBounds = opening.GetBounds(WallBoundsType.FramingInline);

                                    dimPrev = new Dimension(
                                                openingPrevBounds.HMax, 
                                                openingBounds.HMin, 
                                                opening.Axis, 
                                                String.Concat("openings_", openingPrevious.Name, "_", opening.Name), 
                                                wall
                                                )
                                                  {
                                                      IsInteractive = false, 
                                                      SizingMode = DimensionSizingMode.NONE
                                                  };
                                } 
                                else
                                {
                                    // OPTION 3: Opening has no opening "before" it. We will need to add a dimension from the opening 
                                    //           to its nearest anchor.
                                    DimensionWallsOpeningsByGridline_DimensionEndOpening(
                                        WallEnd.End1,
                                        opening,
                                        wall,
                                        dimensionsToAdd,
                                        currentTier,
                                        currentTierExtra,
                                        dimensions,
                                        layer,
                                        controller
                                    );

                                }

                                if (dimPrev != null)
                                    dimensionsToAdd.Add(dimPrev);


                                // Add width dimension
                                var dimWidth = opening.GetDimensionInstance(Opening.DimensionName_Width, controller);
                                dimWidth.DrawingRegions = DimensionRegion.DimensionText | DimensionRegion.DimensionBody | DimensionRegion.DimensionLockIcon;
                                dimensionsToAdd.Add(dimWidth);


                                // Determine whether one of the anchor dimensions is locked
                                if (Opening.GetEndAnchorOffsetIsLocked(opening, WallEnd.End1) || Opening.GetEndAnchorOffsetIsLocked(opening, WallEnd.End2))
                                {
                                    if (openingsWithLockedAnchorOffsets == null)
                                        openingsWithLockedAnchorOffsets = new List<Opening>();

                                    openingsWithLockedAnchorOffsets.Add(opening);
                                }


                                openingPrevious = opening;
                            }   // foreach (var opening in openings)


                            wallPrevious = wall;
                        }   // foreach (var wall in wallSet)


                    // 5c) Add "right" dimension, on last opening in the wallset only
                        if (openingPrevious != null && (openingPrevious.NextOpening == null))
                        {
                            DimensionWallsOpeningsByGridline_DimensionEndOpening(
                                WallEnd.End2, 
                                openingPrevious,
                                wallPrevious, 
                                dimensionsToAdd,
                                currentTier, 
                                currentTierExtra,
                                dimensions, 
                                layer, 
                                controller
                            );
                        }

                    // 5d) Add set of opening dimensions as a whole
                        dimensions.AddDimensions(dimensionsToAdd, currentTier.Name, layer, autoCreateAdditionalTiers:true);

                }   // foreach (List<Wall> wallSet in walls)

            // STEP 6: ABORT if nothing further to do
                if (openingsDimensioned == 0) return;

            // STEP 7: Add additional tier(s) for locked anchor dimensions
                if (openingsWithLockedAnchorOffsets != null)
                {
                    foreach (var opening in openingsWithLockedAnchorOffsets)
                    {
                        AppendOpeningLockedAnchorDimensions(opening, WallEnd.End1, dimensions, currentTierExtra, controller, layer);
                        AppendOpeningLockedAnchorDimensions(opening, WallEnd.End2, dimensions, currentTierExtra, controller, layer);
                    }
                }

        }


        /// <summary>
        /// Method to dimension the "lead in" and "lead out" dimensions in a row of 
        /// openings in an row of walls.
        /// </summary>
        /// <param name="wallEnd"></param>
        private void DimensionWallsOpeningsByGridline_DimensionEndOpening(WallEnd wallEnd, Opening opening, Wall wall, List<DimensionBase> baseTierDimensions, DimensionTier baseTier, DimensionTier extraTier, AnnotationCollection dimensions, DrawingLayer layer, DrawingController controller)
        {
            DimensionEnd dimensionEnd = wallEnd.ToDimensionEnd();


            // STEP 1: Append "inner" dimension between opening and immediate anchor.
                var dimInnerAnchor = opening.GetEndAnchorDimensionInstance(wallEnd, 0, controller);
                baseTierDimensions.Add(dimInnerAnchor);


            // STEP 2: Generate non-editable dimension from end of wall to coordinate 
            //         on "inside" of inner anchor
                string extraLengthDimName = String.Concat(
                    "WallEnd", 
                    (wallEnd == WallEnd.End1) ? "1" : "2",
                    "OutsideToSupportInside"
                );
                double extraLengthDimEnd1 = (wallEnd == WallEnd.End1)
                               ? wall.GetSheetingHCoordinate(wallEnd)
                               : dimInnerAnchor.GetEndCoordinate(dimensionEnd);

                double extraLengthDimEnd2 = (wallEnd == WallEnd.End1)
                               ? dimInnerAnchor.GetEndCoordinate(dimensionEnd)
                               : wall.GetSheetingHCoordinate(wallEnd);

                baseTierDimensions.Add(
                    new Dimension(extraLengthDimEnd1, extraLengthDimEnd2, wall.Axis, extraLengthDimName, wall)
                    {
                        IsInteractive = false, 
                        SizingMode = DimensionSizingMode.NONE
                    }
                );


            // STEP 3: Add dimensions between the opening and the wall end, and optionally, to the building 
            //         edge (if the wall does not end at the building)
                IAnchor dimNextAnchor = Opening.GetEndAnchor(opening, wallEnd, 0);
                IAnchor wallEndAnchor = opening.GetWallEndAnchor(wallEnd);
                IAnchor buildingEdgeAnchor = opening.GetBuildingEdgeAnchor(wallEnd);

                // 3a) Wall End
                    var dimWallEnd = opening.GetEndAnchorDimensionInstance(wallEnd, OpeningEndAnchorAlias.WallEndAnchor, controller);
                    dimensions.AddDimension(dimWallEnd, extraTier.Name, layer, autoCreateAdditionalTiers: true);

                // 3b) Building Edge (disabled on output mode, since the walls layer dimensioner will also be used)
                    // TODO: Clean up architecture. Include configurable property of this class to control visibility of this dimension
                    if (controller.DrawingOutputMode != DrawingOutputMode.OutputModePrinting)
                    {
                        if (dimNextAnchor != buildingEdgeAnchor && buildingEdgeAnchor != wallEndAnchor)
                        {
                            var dimBuildingEdge = opening.GetEndAnchorDimensionInstance(wallEnd, OpeningEndAnchorAlias.BuildingEdgeAnchor, controller);
                            dimensions.AddDimension(dimBuildingEdge, extraTier.Name, layer, autoCreateAdditionalTiers: true);
                        }                    
                    }


            // STEP 4: Add Label
                // TODO: Label!

        }



        /// <summary>
        /// Appends any locked AnchorLink dimensions for the specified opening, from the specified end.
        /// </summary>
        /// <param name="opening"></param>
        /// <param name="openingEnd"></param>
        /// <param name="dimensions"></param>
        /// <param name="tier"></param>
        /// <param name="controller"></param>
        /// <param name="layer"></param>
        /// <returns></returns>
        private bool AppendOpeningLockedAnchorDimensions(Opening opening, WallEnd openingEnd, AnnotationCollection dimensions, DimensionTier tier, DrawingController controller, DrawingLayer layer)
        {
            var anchorLinks = opening.GetEndAnchorLinks(openingEnd);
            bool result = false;

            for (int i = 0; i < anchorLinks.Count; i++)
            {
                var anchorLink = anchorLinks.GetValueAs<AnchorLink>(i);
                if (!anchorLink.OffsetIsLocked) continue;

                var dim = opening.GetEndAnchorDimensionInstance(openingEnd, i, controller);
                if (dimensions.ContainsDimension(dim.Id)) 
                    continue;

                dimensions.AddDimension(dim, tier.Name, layer, autoCreateAdditionalTiers:true);
                result = true;
            }

            return result;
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


        #region Static Helper Methods


        public static void AnnotateRADDrive(RAD target, DimensionBuildEventArgs e)
        {
            // STEP 1: Determine drive type
                if (target == null || target.DrivePart == null || target.DrivePart.Id == RadDrivePart.NoDriveId)
                    return;

                string driveTypeLabel = "?";
                if (target.DrivePart.Id == RadDrivePart.MotorDriveId)
                    driveTypeLabel = "R";

                if (target.DrivePart.Id == RadDrivePart.ChainDriveId)
                    driveTypeLabel = "C";

            // Initialise working variables
            var controller = e.DrawingController;
            if (!(controller is PlanDrawingController))
                return;

            var dimensions = e.DimensionSet;
            var layer = controller.DrawingLayers["openings"];


            // STEP 1: Get bounds of door
                var faceDirectionAxis = target.FaceDirection.GetAxis();
                if (faceDirectionAxis != ModelAxis.X && faceDirectionAxis != ModelAxis.Z)
                    return;

                var driveDirection = target.DriveSide.GetDirection(target.FaceDirection);

                double h = (driveDirection.GetAxisIncrement() > 0) ? target.RADDoorHMaxCoordinate : target.RADDoorHMinCoordinate;
                double hPerpendicular = target.RADDoorDrumCenterPerpendicularCoordinate;

                double x = (faceDirectionAxis == ModelAxis.X) ? hPerpendicular : h;
                double z = (faceDirectionAxis == ModelAxis.X) ? h : hPerpendicular;

            // STEP 2: 
                var label = new Label
                {
                    Text = driveTypeLabel,
                    ModelOrigin = new ModelPoint(x, 10.0, z),
                    ModelAlignment = driveDirection,
                    DrawingLayer = layer,
                    LinkedComponent = target,
                    BorderBrush = e.DrawingController.DrawingStyles.GetBrush(DrawingElementState.Active),
                    FillBrush = Brushes.White,
                    BorderThickness = new Thickness(1.0),
                    Padding = new Thickness(2.0, 0.0, 2.0, 0.0),
                    //FontSize = 10,        // use default annotation font size from drawing styles
                };

                const double C_OFFSET = 5.0;
                switch (driveDirection)
                {
                    case ModelAxisDirection.Left:
                        label.XOffset = 5.0;
                        break;

                    case ModelAxisDirection.Right:
                        label.XOffset = -5.0;
                        break;

                    case ModelAxisDirection.Front:
                        label.YOffset = -5.0;
                        break;

                    case ModelAxisDirection.Rear:
                        label.YOffset = 5.0;
                        break;
                }
                
                dimensions.AddAnnotation(label);
        }
    


        public static void AnnotateOpening(Opening target, DimensionBuildEventArgs e, double openingLabelOffset = C_OPENINGLABEL_OFFSET)
        {
            // Initialise working variables
            var dimensions = e.DimensionSet;
            var controller = e.DrawingController;
            var layer = controller.DrawingLayers["openings"];

            // Add label in plan view
            if (controller is PlanDrawingController)
            {
                var labelText = target.Label;
                if (!String.IsNullOrEmpty(labelText))
                {
                    var label = new Label
                    {
                        Text = target.Label,
                        ModelOrigin = target.GetLabelCenterPoint(controller.DrawingViewDirection),
                        DrawingLayer = layer,
                        LinkedComponent = target,
                        //FontSize = 10,        // use default annotation font size from drawing styles
                    };

                    var hangDirection = target.GetLabelHangDirection(controller.DrawingViewDirection);

                    switch (target.FaceDirection)
                    {
                        case ModelAxisDirection.Left:
                            label.XOffset = (hangDirection == target.FaceDirection) ? -openingLabelOffset : openingLabelOffset;
                            label.TextTopDirection = DrawingAxisDirection.Left;
                            label.Alignment =
                                DrawingViewAlignment.HorizontalCenter |
                                ((hangDirection == target.FaceDirection) ? DrawingViewAlignment.Bottom : DrawingViewAlignment.Top);
                            break;

                        case ModelAxisDirection.Right:
                            label.XOffset = (hangDirection != target.FaceDirection) ? -openingLabelOffset : openingLabelOffset;
                            label.TextTopDirection = DrawingAxisDirection.Left;
                            label.Alignment =
                                DrawingViewAlignment.HorizontalCenter |
                                ((hangDirection != target.FaceDirection) ? DrawingViewAlignment.Bottom : DrawingViewAlignment.Top);
                            break;

                        case ModelAxisDirection.Front:
                            label.YOffset = (hangDirection != target.FaceDirection) ? -openingLabelOffset : openingLabelOffset;
                            label.TextTopDirection = DrawingAxisDirection.Top;
                            label.Alignment =
                                DrawingViewAlignment.HorizontalCenter |
                                ((hangDirection != target.FaceDirection) ? DrawingViewAlignment.Bottom : DrawingViewAlignment.Top);
                            break;

                        case ModelAxisDirection.Rear:
                            label.YOffset = (hangDirection == target.FaceDirection) ? -openingLabelOffset : openingLabelOffset;
                            label.TextTopDirection = DrawingAxisDirection.Top;
                            label.Alignment =
                                DrawingViewAlignment.HorizontalCenter |
                                ((hangDirection == target.FaceDirection) ? DrawingViewAlignment.Bottom : DrawingViewAlignment.Top);
                            break;
                    }

                    dimensions.AddAnnotation(label);
                }
            }
        }

        #endregion 
    }
}
