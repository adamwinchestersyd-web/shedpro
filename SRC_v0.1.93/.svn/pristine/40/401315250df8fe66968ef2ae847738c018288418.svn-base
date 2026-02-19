using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Media;
using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.Drawing;
using ForeSite.Designer.ViewModel;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Window = ForeSite.Designer.BuildingModel.Window;

namespace ForeSite.Designer.Dimensioning
{

    /// <summary>
    /// Dimensioner that adds "key" dimensions to a drawing - intended for use on printer elevations/plans.
    /// </summary>
    public class PresentationKeyDimensioner : Dimensioner
    {
        private const string TIERNAME_Bays = "Bays";
        private const string TIERNAME_AwningFrontBays = "AwningFrontBays";
        private const string TIERNAME_AwningRearBays = "AwningRearBays";

        private const string TIERNAME_ColumnsZ = "ColumnsZ";


        // TODO: Refactor this class. It's a copy/paste from KeyDimensioner at present!
        public PresentationKeyDimensioner()
            : base()
        {
        }

        protected override void DimensionComponent(DimensionedComponent component, DimensionBuildEventArgs e)
        {
            // STEP 1: Check Input
            Building building = component as Building;
            if (building == null)
                throw new ArgumentException("This dimensioner only accepts components of type \"Building\"", "component");

            DrawingController controller = e.DrawingController;
            if (controller == null)
                throw new ArgumentException("Could not get a reference to the current Drawing Controller", "e");

            AnnotationCollection dimensions = e.DimensionSet;
            if (dimensions == null)
                throw new ArgumentException("Could not get a reference to the output Dimension Set", "e");


            // STEP 2: Create Tiers / Specify Tier Order
            if (e.Pass == DimensionBuildPass.Building)
            {

                dimensions.EnsureTier("OverallX", ModelAxis.X, 10000, ModelAxisDirection.Rear | ModelAxisDirection.Bottom);
                dimensions.EnsureTier("OverallY", ModelAxis.Y, 10000);       // Default alignment
                dimensions.EnsureTier("OverallYApex", ModelAxis.Y, 10010);   // Default alignment

                dimensions.EnsureTier("OverallZ", ModelAxis.Z, 10000, ModelAxisDirection.Left | ModelAxisDirection.Bottom);
                dimensions.EnsureTier(TIERNAME_ColumnsZ, ModelAxis.Z, 9900, ModelAxisDirection.Left | ModelAxisDirection.Bottom);

                dimensions.EnsureTier("AwningFrontX", ModelAxis.X, 8000, ModelAxisDirection.Front | ModelAxisDirection.Bottom);
                dimensions.EnsureTier("AwningFrontY", ModelAxis.Y, 8100, ModelAxisDirection.Front);

                dimensions.EnsureTier("AwningRearX", ModelAxis.X, 9000, ModelAxisDirection.Rear | ModelAxisDirection.Bottom);
                dimensions.EnsureTier("AwningRearY", ModelAxis.Y, 9100);

                if (e.DrawingController is PlanDrawingController)
                {
                    dimensions.EnsureTier(TIERNAME_Bays, ModelAxis.X, 9990, ModelAxisDirection.Rear | ModelAxisDirection.Bottom);
                    dimensions.EnsureTier(TIERNAME_AwningFrontBays, ModelAxis.X, 9800, ModelAxisDirection.Front | ModelAxisDirection.Bottom);
                    dimensions.EnsureTier(TIERNAME_AwningRearBays, ModelAxis.X, 9800, ModelAxisDirection.Rear | ModelAxisDirection.Bottom);
                }
            }

            // STEP 3: Recurse through component tree, dimensioning all components
            // TODO: Swap standard procedure for one that only looks at select components (better performance).
            base.DimensionComponent(component, e);


            // STEP 4: After entire model has been recursed, include any locked dimensions in the 
            //         grid, which are not already in the drawing.
            if ((e.Pass == DimensionBuildPass.Building) && (e.DrawingController.DrawingOutputMode != DrawingOutputMode.OutputModePrinting))
            {
                DrawingLayer layer = dimensions.DrawingController.DrawingLayers.CurrentLayer;
                Grid grid = building.Grid;
                foreach (ModelAxis axis in new ModelAxis[] { ModelAxis.X, ModelAxis.Y, ModelAxis.Z })
                {
                    // Determine whether the axis can be dimensioned on this drawing
                    // Determine orientation of dimension tier on current drawing
                    DrawingAxis drawingAxis = controller.ToDrawingAxes(axis);

                    // Add dimension tier if it would be visible in the current drawing
                    if (drawingAxis == DrawingAxis.ZOrder)
                        continue;

                    // Get list of locked dimensions on this axis
                    List<GridDimension> lockedDims = grid.GetDimensionLocksSorted(axis);

                    // Append locked dimensions to tier(s)
                    DimensionTier lockedDimsTier = dimensions.EnsureTier(String.Format("LockedDimensions{0}", axis), axis, 11000);
                    foreach (GridDimension dim in lockedDims)
                    {
                        if (dimensions.ContainsDimension(dim.Id))
                            continue;

                        DimensionBase drawingDim = grid.GetDimensionInstance(dim.Name, null);
                        drawingDim.IsInteractive = true;
                        drawingDim.SizingMode = DimensionSizingMode.FullyFlexible;

                        dimensions.AddDimension(drawingDim, lockedDimsTier.Name, layer, true);
                    }
                }
            }

            // STEP 5: Scan over all dimensions on Z and X axes, checking that any dimensions 
            //         that are locked to (or have an end on one of) the building edge gridlines 
            //         will not attempt to move those gridlines when being resized. This preserves 
            //         the building size - if unlocked - whereever possible, but still allowing 
            //         it to change when there is no other option to apply the dimension's 
            //         length change
            if (e.Pass == DimensionBuildPass.Building)
            {
                Gridline[] buildingGridlines;
                buildingGridlines = new Gridline[] { building.GridlineRear, building.GridlineFront };
                ConfigureDimensionsLockedToGridlines(dimensions.GetDimensions<GridDimension>(ModelAxis.Z), buildingGridlines);

                buildingGridlines = new Gridline[] { building.GridlineLeft, building.GridlineRight };
                ConfigureDimensionsLockedToGridlines(dimensions.GetDimensions<GridDimension>(ModelAxis.X), buildingGridlines);
            }

            // STEP 6: Restore the building width dimension to a 0.5 length distribution (it 
            //         will have been modified by the previous step)
            if (e.Pass == DimensionBuildPass.Building)
            {
                DimensionBase buildingWidthDimension = building.GetDimensionInstance("Width", null);  // Need to get dimension instance because the building "Width" dimension is just an alias for a Grid Dimension
                foreach (GridDimension dimension in dimensions.GetDimensionsById<GridDimension>(buildingWidthDimension.Id))
                {
                    dimension.LengthDistribution = 0.5;
                }
            }
        }


        private void ConfigureDimensionsLockedToGridlines(IEnumerable<GridDimension> dimensions, Gridline[] gridlines)
        {
            foreach (GridDimension dimension in dimensions)
            {
                foreach (Gridline gridline in gridlines)
                {
                    ConfigureDimensionEndLockedToGridlines(dimension, DimensionEnd.End1, gridline);
                    ConfigureDimensionEndLockedToGridlines(dimension, DimensionEnd.End2, gridline);
                }
            }

        }


        private void ConfigureDimensionEndLockedToGridlines(GridDimension dimension, DimensionEnd dimensionEnd, Gridline gridline)
        {

            // STEP 1: Check arguments / abort if nothing to do
            // 1a) If the length distribution already favours the other end there is no need to proceed
            if (dimension.GetLengthApplication(dimensionEnd).IsEqualToModelDimension(0.0))
                return;

            // STEP 2: Get a reference to the specified end
            Gridline dimensionEndGridline = dimension.GetEndGridline(dimensionEnd);

            // STEP 3: Abort if the specified gridline is not on the dimension end, or 
            //         is not locked to the dimension end (nothing to do)
            if (
                    (dimensionEndGridline != gridline) &&
                    !dimensionEndGridline.RelatedGridlines.GetRelationshipType(gridline).HasFlag(GridlineRelationshipType.Locked)
                )
                return;

            // STEP 3: Ensure, if we are dealing with a dimension end that is "locked" to the specified 
            //         gridline, that the gridline is on the same "end" of the dimension 
            if (dimensionEndGridline != gridline)
            {
                Gridline otherDimensionEndGridline = dimension.GetEndGridline(dimensionEnd == DimensionEnd.End1 ? DimensionEnd.End2 : DimensionEnd.End1);
                if ((otherDimensionEndGridline.Index < dimensionEndGridline.Index) && (gridline.Index < dimensionEndGridline.Index))
                    return;
                if ((otherDimensionEndGridline.Index > dimensionEndGridline.Index) && (gridline.Index > dimensionEndGridline.Index))
                    return;
            }

            // STEP 4: Set the length application to 0 as this end should not be favoured
            dimension.SetLengthApplication(dimensionEnd, 0.0);
        }



        public override void DimensionGrid(Grid target, DimensionBuildEventArgs e)
        {
            //DEBUG
            //return;

            /*
            // STEP 1: Create dimensions for portal frames (along x axis)
                Resolv.CMF.Schema.Class portalFrameClass = Grid.Environment.Classes["DimensionedComponent.PortalFrame"];
                DrawingLayer layer = dimensions.DrawingController.DrawingLayers["building"];

                foreach (Gridline gridline in Grid.GridlinesX)
                {
                    if (gridline.References.IsReferencedByType(portalFrameClass))
                    {
                        // We have identified a gridline that contains a portal frame
                        for (int i = gridline.Index + 1; i < Grid.GridlinesX.Count; i++)
                        {
                            Gridline gridline2 = (Gridline)Grid.GridlinesX.GetValue(i);
                            if (gridline2.References.IsReferencedByType(portalFrameClass))
                            {
                                DimensionBase dim = Grid.GetDimensionInstance(gridline, gridline2, GridDimensionEndType.Fixed, GridDimensionEndType.Movable, null);
                                dim.SizingMode = DimensionSizingMode.FullyFlexible;
                                dimensions.AddDimension(dim, TIERNAME_Bays, layer);
                                break;
                            }
                        }
                    }
                }

            */


            // STEP 1: Add wall grapples to Z gridlines (X gridline wall grapples are 
            //         associated with portal frames)


            // 1b) Abort if we're not in a plan controller with the walls layer selected
            //var wallLayer = dimensions.DrawingController.DrawingLayers["walls"];
            //if (!(dimensions.DrawingController is PlanDrawingController)) return;
            //if (dimensions.DrawingController.DrawingLayers.CurrentLayer != wallLayer) return;

            //// 1c) Ensure we have a grappleZ tier
            //dimensions.EnsureTier("WallGrappleZ", ModelAxis.Z, 700, DrawingAlignment.Left);

            //// 1d) Add grapple for the specified gridline
            //var dim = target.GetDimensionInstance("WallGrappleZ", null);    // Will return NULL if no walls are on the gridline
            //if (dim != null)
            //    dimensions.AddDimension(dim, "WallGrappleZ", wallLayer);

        }


        public override void DimensionGridline(Gridline target, DimensionBuildEventArgs e)
        {
            //// 1a) Abort if gridline doesn't meet our criteria
            //if (target.Axis != ModelAxis.Z) return;

        }

        public override void DimensionBuilding(Building target, DimensionBuildEventArgs e)
        {
            // STEP 1: Initialise working variables
                DrawingLayer layer = e.DrawingController.DrawingLayers["building"];
                AnnotationCollection dimensions = e.DimensionSet;
                DimensionBase dim = null;

            switch (e.Pass)
            {
                case DimensionBuildPass.Building:
                    // Overall Size Dimensions
                    dim = target.GetDimensionInstance("Length", null);
                    dimensions.AddDimension(dim, "OverallX", layer);

                    dim = target.GetDimensionInstance("Width", null);
                    dimensions.AddDimension(dim, "OverallZ", layer);

                    dim = target.GetDimensionInstance("Height", null);
                    dimensions.AddDimension(dim, "OverallY", layer);

                    // Height / Gable Height Dimensions
                    dim = target.GetDimensionInstance("GableHeight", null);
                    dimensions.AddDimension(dim, "OverallY", layer);

                    // Overall height to apex
                    dim = target.GetDimensionInstance("ApexHeight", null);
                    dimensions.AddDimension(dim, "OverallYApex", layer);

                    // From building left edge to the first portal frame
                    dim = target.GetDimensionInstance("FirstFrame", null);
                    dimensions.AddDimension(dim, TIERNAME_Bays, layer);

                    // From lst portal frame to building right edge
                    dim = target.GetDimensionInstance("LastFrame", null);
                    dimensions.AddDimension(dim, TIERNAME_Bays, layer);

                    PortalFrame frame0 = target.Frames.GetValueAs<PortalFrame>(0);
                    if (frame0 != null)
                    {
                        PortalFrameSupport rearSupport = frame0.RearSupport;
                        PortalFrameSupport frontSupport = frame0.FrontSupport;
                        if (rearSupport != null)
                        {
                            dimensions.AddDimension(rearSupport.GetDimensionInstance("OverallZSize", e.DrawingController), TIERNAME_ColumnsZ, layer);
                        }
                        if (frontSupport != null)
                        {
                            dimensions.AddDimension(frontSupport.GetDimensionInstance("OverallZSize", e.DrawingController), TIERNAME_ColumnsZ, layer);
                        }


                        if (rearSupport != null && frontSupport != null)
                        {
                            dim = new Dimension(
                                rearSupport.GetBoundingCoordinate(ModelAxisDirection.Front, ComponentBoundsType.OverallBounds),
                                frontSupport.GetBoundingCoordinate(ModelAxisDirection.Rear, ComponentBoundsType.OverallBounds),
                                ModelAxis.Z,
                                "ColumnSpacingZ",
                                target
                            );
                            dimensions.AddDimension(dim, TIERNAME_ColumnsZ, layer);
                        }

                        
                    }
                    break;


                case DimensionBuildPass.Built:
                    // Add roof pitch indicator to end elevations
                    KeyDimensioner.AnnotateBuildingRoofPitch(target, e);

                    // Add Not for Council Submission label
                    // STEP 1: Only apply dimensions in first pass
                    //if (e.Pass != DimensionBuildPass.Building)
                    //    return;

                    //if (e.DrawingController.OutputMode == DrawingOutputMode.OutputModePrinting)
                    //{
                        //var notForCouncilWatermark = new Label
                        //{
                        //    Text = "Not for Council Approval",
                        //    TextBrush = new SolidColorBrush(Color.FromArgb(40, 255, 0, 0)),
                        //    DrawingLayer = layer
                        //};

                        //notForCouncilWatermark.SetFontSizeToFitWidth(e.DrawingController.DrawingBounds.Width, e.DrawingController);
                        //notForCouncilWatermark.Origin = new Point(
                        //    x: e.DrawingController.DrawingBounds.Left,
                        //    y: e.DrawingController.DrawingBounds.Top + ((e.DrawingController.DrawingBounds.Height - notForCouncilWatermark.Height) / 2.0)
                        //);

                        //e.DimensionSet.AddAnnotation(notForCouncilWatermark);
                    //}


                    break;
            }



        }

        private void DimensionAwning(Awning target, DimensionBuildEventArgs e)
        {
            // STEP 1: Only apply dimensions in first pass
            if (e.Pass != DimensionBuildPass.Building)
                return;

            // STEP 2: Validate awning and initialise variables
            // 2a) Ensure awning is valid
            if ((target.LeftBoundingPortalFrame == null) || (target.RightBoundingPortalFrame == null))
                return;

            // 2b) ABORT if the awning is not visible from the current view direction
            if (e.DrawingController.DrawingViewDirection.GetAxis() == ModelAxis.Z && target.Orientation != e.DrawingController.DrawingViewDirection)
                return;

            Building building = target.Building;
            if (building == null)
                return;


            // 2b) Determine which tiers to work on depending on whether awning is on the 
            //     front, or the rear, of the shed.
            string tiernameDimsX = "";
            string tiernameDimsY = "";
            string tiernameBaysX = "";

            switch (target.Orientation)
            {
                case ModelAxisDirection.Front:
                    tiernameDimsX = "AwningFrontX";
                    tiernameDimsY = "AwningFrontY";
                    tiernameBaysX = TIERNAME_AwningFrontBays;
                    break;

                case ModelAxisDirection.Rear:
                    tiernameDimsX = "AwningRearX";
                    tiernameDimsY = "AwningRearY";
                    tiernameBaysX = TIERNAME_AwningRearBays;
                    break;

                default:
                    // Awning has invalid orientation property. Silently fail
                    return;
            }

            // 2c) Get reference to layer(s) required for dimensions
            DrawingLayer layer = e.DrawingController.DrawingLayers["building"];

            // 2d) Initialise working vars
            AnnotationCollection dimensions = e.DimensionSet;

            // STEP 3: Dimension awning width
            DimensionBase dimWidthAdd = target.GetDimensionInstance("WidthAdditive", null);
            dimensions.AddDimension(dimWidthAdd, "OverallZ", layer);

            // STEP 4: Dimension awning height
            DimensionBase dimHeightAdd = target.GetDimensionInstance("HeightAdditive", null);
            dimensions.AddDimension(dimHeightAdd, tiernameDimsY, layer);

            // STEP 5: Dimenion awning length
            if (!(target.LeftBoundingPortalFrame.IsFirstFrame && target.RightBoundingPortalFrame.IsLastFrame))
            {
                // We do not dimension full-length awning's length (it's the same as the 
                // shed length)

                // Awning length (distance between frames)
                DimensionBase dimLength = target.GetDimensionInstance("Length", null);
                dimensions.AddDimension(dimLength, tiernameDimsX, layer);

                // Awning distribution left (distance to next awning on left, or edge of shed)
                DimensionBase dimDistLeft = null;
                dimDistLeft = target.GetDimensionInstance("LeftDistribution", null);
                if (dimDistLeft != null && dimDistLeft.DisplayLength > 0)
                    dimensions.AddDimension(dimDistLeft, tiernameDimsX, layer);

                // Awning distribution right (distance to next awning on right, or edge of shed)
                if (target.GetNextAwningRight() == null)
                {
                    // Only include right distribution if awning is last awning right (otherwise this 
                    // awning's right distribution dimension will be the same as the next awning's 
                    // left distribution dimension, leading to duplicates)

                    DimensionBase dimDistRight = null;
                    dimDistRight = target.GetDimensionInstance("RightDistribution", null);
                    if (dimDistRight != null && dimDistRight.DisplayLength > 0)
                        dimensions.AddDimension(dimDistRight, tiernameDimsX, layer);
                }
            }


            // STEP 6: Dimension awning bays
                // 6a) Get starting frame and column
                    AwningFrame currentFrame = target.LeftAwningFrame;
                    if (currentFrame == null)
                        return;

                    AwningColumn currentColumn = (currentFrame.Support != null && !currentFrame.Support.SupportIsSpan) 
                        ? currentFrame.Support as AwningColumn
                        : null;

                // 6b) Get starting coordinate: either the edge of the awning, or the last column in the previous awning (if this awning follows on from another)
                    double leftX = target.GetBoundingCoordinate(ModelAxisDirection.Left, ComponentBoundsType.OverallBounds);    // Default to dimension to the end of the awning
                    if (target.GetNeighbourAwningLeft() != null)
                    {
                        ISupport leftAwningColumn = currentFrame.GetNeighborAwningColumn(ModelAxisDirection.Left);
                        if (leftAwningColumn != null)
                        {
                            // Dimension from previous column
                            leftX = leftAwningColumn.SupportRightXCoordinate;
                        }
                    }

                // 6c) 
                    do
                    {
                        if (currentColumn != null)
                        {
                            // Dimension from previous coordinate to left edge of this column
                            Dimension bayLeftdim = new Dimension(leftX, currentColumn.SupportLeftXCoordinate, ModelAxis.X, "AwningBayLeft", currentFrame);
                            dimensions.AddDimension(bayLeftdim, tiernameBaysX, layer);

                            // Dimension thickness of column
                            Dimension columnDim = new Dimension(currentColumn.SupportLeftXCoordinate,
                                currentColumn.SupportRightXCoordinate, ModelAxis.X, "ColumnSizeX", currentColumn);
                            dimensions.AddDimension(columnDim, tiernameBaysX, layer);

                            // Prepare for next iteration
                            leftX = currentColumn.SupportRightXCoordinate;

                            // Move to next column
                            currentColumn = currentFrame.GetNeighborAwningColumn(ModelAxisDirection.Right) as AwningColumn;
                        }
                        else
                        {
                            currentColumn = currentFrame.GetNeighborAwningColumn(ModelAxisDirection.Right) as AwningColumn;
                        }

                        currentFrame = (currentColumn != null) ? currentColumn.ParentAwningFrame : null;

                    } while (currentFrame != null && currentFrame.ParentAwning == target);


                // 6d) Lead out
                    if (target.GetNeighbourAwningRight() == null)
                    {
                        Dimension bayRightDim = new Dimension(leftX, target.GetBoundingCoordinate(ModelAxisDirection.Right, ComponentBoundsType.OverallBounds), ModelAxis.X, "AwningBayRight", currentFrame);
                        dimensions.AddDimension(bayRightDim, tiernameBaysX, layer);
                    } 


            // STEP 7: Dimension Awning Column locations (out from shed)
                Awning nextAwningIn = target.GetNextAwningIn();
                Gridline nextGridlineIn = (nextAwningIn != null)
                    ? nextAwningIn.GridlineOuter
                    : building.GetBoundingGridline(target.Orientation, ComponentBoundsType.OverallBounds);

                Gridline outerGridline = target.GridlineOuter;
                string columnsZDistributionDimName = String.Format(
                    "awning_columnszdistribution_{0}_{1}", 
                    NamedCMFObject.GetNameOrIdentity(nextGridlineIn),
                    NamedCMFObject.GetNameOrIdentity(target.GridlineOuter)
                );

                if (!dimensions.ContainsDimension(DimensionBase.GetDimensionId(building, columnsZDistributionDimName)))
                {
                    DimensionBase columnsZDistributionDim = target.GetDimensionInstance("ColumnsZDistribution", e.DrawingController);
                    columnsZDistributionDim.SourceComponent = building;
                    columnsZDistributionDim.Name = columnsZDistributionDimName;
                    

                    dimensions.AddDimension(columnsZDistributionDim, TIERNAME_ColumnsZ, layer);


                    DimensionBase columnsZSizeDim = target.GetDimensionInstance("ColumnsZSize", e.DrawingController);
                    dimensions.AddDimension(columnsZSizeDim, TIERNAME_ColumnsZ, layer);
                }


        }

        public override void DimensionBarnAwning(BarnAwning target, DimensionBuildEventArgs e)
        {
            DimensionAwning(target, e);
        }

        public override void DimensionStandardAwning(StandardAwning target, DimensionBuildEventArgs e)
        {
            DimensionAwning(target, e);
        }

        public override void DimensionPortalFrame(PortalFrame target, DimensionBuildEventArgs e)
        {
            // STEP 1: Only apply dimensions in first pass
            if (e.Pass != DimensionBuildPass.Building)
                return;

            // STEP 2: Initialise working variables
            // 2a) Make portal frame dimensions active on "all layers", by always using 
            //     the drawing's current layer.
            DrawingLayer layer = e.DrawingController.DrawingLayers.CurrentLayer;

            // 2b) Initialise working vars
            AnnotationCollection dimensions = e.DimensionSet;

            // STEP 3: Add dimensions
            DimensionBase dim = null;

            dim = target.GetDimensionInstance("BayLeft", null);
            dimensions.AddDimension(dim, TIERNAME_Bays, layer);

            dim = target.GetDimensionInstance("FrameWidth", null);
            dimensions.AddDimension(dim, TIERNAME_Bays, layer);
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
            /*DimensionBase dim = null;
            DrawingLayer layer = dimensions.DrawingController.DrawingLayers["walls"];

            // Overall Size Dimensions
            dim = Target.GetDimensionInstance("Length", null);
            dimensions.AddDimension(dim, "WallZ", layer);  */



            //// STEP 1: 
            //    var building = target.Building;
            //    if (building == null) return;

            //    // Ignore "fixed" walls
            //    if (!target.IsUserRelocatable) return;

            //    // Only dimension plan view or end views
            //    if (
            //        (dimensions.DrawingController.DrawingViewDirection.GetAxis() == ModelAxis.X) || 
            //        (dimensions.DrawingController.DrawingViewDirection.GetAxis() == ModelAxis.Y))
            //        return;

            //// STEP 2: Establish alignment and tier
            //    var alignmentDirection = (target.AxisGridline.Coordinate < (target.Building.Length / 2)) ?
            //        ModelAxisDirection.Left :
            //        ModelAxisDirection.Right;

            //    var tierName = (alignmentDirection == ModelAxisDirection.Left) ? 
            //        "EndWallsLeft" :
            //        "EndWallsRight";

            //    var dimension = building.Grid.GetDimensionInstance(target.End1Gridline, target.End2Gridline);


        }

        public override void DimensionSideWall(SideWall target, DimensionBuildEventArgs e)
        {
            //Do nothing.
        }

        public override void DimensionOpening(Opening target, DimensionBuildEventArgs e)
        {
            OpeningsLayerDimensioner.AnnotateOpening(target, e);
            OpeningsLayerDimensioner.AnnotateRADDrive(target as RAD, e);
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
