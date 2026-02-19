using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Media;
using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.Drawing;
using ForeSite.Designer.ViewModel;
using Window = ForeSite.Designer.BuildingModel.Window;

namespace ForeSite.Designer.Dimensioning
{

    /// <summary>
    /// Dimensioner that adds "key" dimensions to a drawing (i.e. dimensions that are common to all layers)
    /// </summary>
    public class KeyDimensioner : Dimensioner
    {

        public KeyDimensioner()
            : base()
        {
        }

        protected override void DimensionComponent(DimensionedComponent component, DimensionBuildEventArgs e)
        {
            // STEP 1: Check Input
                var building = component as Building;
                if (building == null)
                    throw new ArgumentException("This dimensioner only accepts components of type \"Building\"", "component");

                var controller = e.DrawingController;
                if (controller == null)
                    throw new ArgumentException("Could not get a reference to the current Drawing Controller", "e");

                var dimensions = e.DimensionSet;
                if (dimensions == null)
                    throw new ArgumentException("Could not get a reference to the output Dimension Set", "e");


            // STEP 2: Create Tiers / Specify Tier Order
                if (e.Pass == DimensionBuildPass.Building)
                {

                    dimensions.EnsureTier("OverallX", ModelAxis.X, 10000, ModelAxisDirection.Rear | ModelAxisDirection.Bottom);
                    dimensions.EnsureTier("OverallY", ModelAxis.Y, 10000);       // Default alignment
                    dimensions.EnsureTier("OverallYApex", ModelAxis.Y, 10010);   // Default alignment

                    dimensions.EnsureTier("OverallZ", ModelAxis.Z, 10000, ModelAxisDirection.Left | ModelAxisDirection.Bottom);

                    dimensions.EnsureTier("AwningFrontX", ModelAxis.X, 8000, ModelAxisDirection.Front | ModelAxisDirection.Bottom);
                    dimensions.EnsureTier("AwningFrontY", ModelAxis.Y, 8100, ModelAxisDirection.Front);

                    dimensions.EnsureTier("AwningRearX", ModelAxis.X, 9000, ModelAxisDirection.Rear | ModelAxisDirection.Bottom);
                    dimensions.EnsureTier("AwningRearY", ModelAxis.Y, 9100);

                    dimensions.EnsureTier("Bays", ModelAxis.X, 9990, ModelAxisDirection.Rear | ModelAxisDirection.Bottom);
                }

            // STEP 3: Recurse through component tree, dimensioning all components
                // TODO: Swap standard procedure for one that only looks at select components (better performance).
                base.DimensionComponent(component, e);


            // STEP 4: After entire model has been recursed, include any locked dimensions in the 
            //         grid, which are not already in the drawing.
                if ((e.Pass == DimensionBuildPass.Building) && (e.DrawingController.DrawingOutputMode != DrawingOutputMode.OutputModePrinting))
                {
                    DrawingLayer layer = dimensions.DrawingController.DrawingLayers.CurrentLayer;
                    var grid = building.Grid;
                    foreach (ModelAxis axis in new ModelAxis[] { ModelAxis.X, ModelAxis.Y, ModelAxis.Z })
                    {
                        // Determine whether the axis can be dimensioned on this drawing
                        // Determine orientation of dimension tier on current drawing
                        DrawingAxis drawingAxis = controller.ToDrawingAxes(axis);

                        // Add dimension tier if it would be visible in the current drawing
                        if (drawingAxis == DrawingAxis.ZOrder)
                            continue;

                        // Get list of locked dimensions on this axis
                        var lockedDims = grid.GetDimensionLocksSorted(axis);

                        // Append locked dimensions to tier(s)
                        var lockedDimsTier = dimensions.EnsureTier(String.Format("LockedDimensions{0}", axis), axis, 11000);
                        foreach (GridDimension dim in lockedDims)
                        {
                            if (dimensions.ContainsDimension(dim.Id))
                                continue;

                            var drawingDim = grid.GetDimensionInstance(dim.Name, null);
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
                    var buildingWidthDimension = building.GetDimensionInstance("Width", null);  // Need to get dimension instance because the building "Width" dimension is just an alias for a Grid Dimension
                    foreach (var dimension in dimensions.GetDimensionsById<GridDimension>(buildingWidthDimension.Id))
                    {
                        dimension.LengthDistribution = 0.5;
                    }
                }
        }


        private void ConfigureDimensionsLockedToGridlines(IEnumerable<GridDimension> dimensions, Gridline[] gridlines)
        {
            foreach (var dimension in dimensions)
            {
                foreach (var gridline in gridlines)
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
                    var dimensionEndGridline = dimension.GetEndGridline(dimensionEnd);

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
                    var otherDimensionEndGridline = dimension.GetEndGridline(dimensionEnd == DimensionEnd.End1 ? DimensionEnd.End2 : DimensionEnd.End1);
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
                                dimensions.AddDimension(dim, "Bays", layer);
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
            // STEP 1: Only apply dimensions in first pass
                if (e.Pass != DimensionBuildPass.Building)
                    return;

            // STEP 2: Initialise working variables
                // 2a) Make overall building dimensions active on "all layers", by always using 
                //     the drawing's current layer.
                DrawingLayer layer = e.DrawingController.DrawingLayers.CurrentLayer;

                // 2b) Initialise working variables
                AnnotationCollection dimensions = e.DimensionSet;

            // STEP 3: Add dimensions
                // TODO: Determine whether it is even necessary to ever pass a drawingcontroller reference to GetDimensionInstance()
                DimensionBase dim = null;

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
                dimensions.AddDimension(dim, "Bays", layer);

                // From lst portal frame to building right edge
                dim = target.GetDimensionInstance("LastFrame", null);
                dimensions.AddDimension(dim, "Bays", layer);

            // STEP 4: Add annotations
                AnnotateBuildingRoofPitch(target, e);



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
                    

                // 2b) Determine which tiers to work on depending on whether awning is on the 
                //     front, or the rear, of the shed.
                    string tiernameDimsX = "";
                    string tiernameDimsY = "";

                    switch (target.Orientation)
                    {
                        case ModelAxisDirection.Front:
                            tiernameDimsX = "AwningFrontX";
                            tiernameDimsY = "AwningFrontY";
                            break;

                        case ModelAxisDirection.Rear:
                            tiernameDimsX = "AwningRearX";
                            tiernameDimsY = "AwningRearY";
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
                dimensions.AddDimension(dim, "Bays", layer);

                dim = target.GetDimensionInstance("FrameWidth", null);
                dimensions.AddDimension(dim, "Bays", layer);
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

        public static void AnnotateBuildingRoofPitch(Building building, DimensionBuildEventArgs e)
        {
            var controller = e.DrawingController;
            if (controller == null)
                return;

            // Show label in end elevations only
            if (controller.DrawingViewDirection.GetAxis() != ModelAxis.X)
                return;


            var originPoint = (controller.DrawingViewDirection == ModelAxisDirection.Left)
                                  ? new ModelPoint(0.0, building.RoofApexHeight, -building.Width/2.0)
                                  : new ModelPoint(building.Length, building.RoofApexHeight, building.Width/2.0);

            var label = new RoofPitchLabel()
                            {
                                ModelOrigin = originPoint,
                                DrawingController = controller,
                                DrawingLayer = controller.DrawingLayers["building"],
                                LinkedComponent = building,
                                Alignment = DrawingViewAlignment.Top | DrawingViewAlignment.Left,
                            };

            e.DimensionSet.AddAnnotation(label);
        }
    }
}
