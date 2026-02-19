using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.Drawing;
using ForeSite.Designer.Tools;
using Resolv.CMF.Entities;


namespace ForeSite.Designer.Dimensioning
{

    /// <summary>
    /// Dimensioner that adds dimensions for "selected" components. Generally this means additional 
    /// dimensions (e.g. for windows, dimensions to the next window, next column and next wall 
    /// corner are added).
    /// </summary>
    public class SelectedComponentDimensioner : Dimensioner
    {

        public SelectedComponentDimensioner()
            : base()
        {
        }

        protected override void DimensionComponent(DimensionedComponent component, DimensionBuildEventArgs e)
        {
            // STEP 1: Check Input
                var controller = e.DrawingController;
                if ((controller == null) || !(controller.CurrentTool is ISelectionSource))
                    return;     // Nothing to do

            // STEP 2: Create Tiers / Specify Tier Order
                if (e.Pass == DimensionBuildPass.Building)
                {
                    var dimensions = e.DimensionSet;

                    // Default Y Tier (always at left of drawing, regardless of which elevation is active)
                    dimensions.AddTier("SelectedComponentY", ModelAxis.Y, 0);

                    dimensions.AddTier("SelectedComponentFrontY", ModelAxis.Y, 10, ModelAxisDirection.Front);
                    dimensions.AddTier("SelectedComponentRearY", ModelAxis.Y, 20, ModelAxisDirection.Rear);
                    dimensions.AddTier("SelectedComponentLeftY", ModelAxis.Y, 30, ModelAxisDirection.Left);
                    dimensions.AddTier("SelectedComponentRightY", ModelAxis.Y, 40, ModelAxisDirection.Right);

                    dimensions.AddTier("SelectedComponentFrontX", ModelAxis.X, 50, (ModelAxisDirection.Front | ModelAxisDirection.Bottom), (ModelAxisDirection.Top | ModelAxisDirection.Bottom | ModelAxisDirection.Front));
                    dimensions.AddTier("SelectedComponentRearX", ModelAxis.X, 60, (ModelAxisDirection.Rear | ModelAxisDirection.Bottom), (ModelAxisDirection.Top | ModelAxisDirection.Bottom | ModelAxisDirection.Rear));
                    dimensions.AddTier("SelectedComponentLeftZ", ModelAxis.Z, 70, (ModelAxisDirection.Left | ModelAxisDirection.Bottom), (ModelAxisDirection.Top | ModelAxisDirection.Bottom | ModelAxisDirection.Left));
                    dimensions.AddTier("SelectedComponentRightZ", ModelAxis.Z, 80, (ModelAxisDirection.Right | ModelAxisDirection.Bottom), (ModelAxisDirection.Top | ModelAxisDirection.Bottom | ModelAxisDirection.Right));                    
                }

            // STEP 4: Iterate over selected components
                // Only add "selected component" dimensions for single selection
                ISelectionSource selectionTool = ((ISelectionSource)controller.CurrentTool);

                if (selectionTool.Selection.Count == 1)
                {
                    var targetComponent = selectionTool.Selection[0] as DimensionedComponent;
                    if (targetComponent != null && targetComponent.IsRenderable)
                    {
                        targetComponent.AppendDimensions(this, e);
                    }
                }
                    

        }


        public override void DimensionGrid(Grid target, DimensionBuildEventArgs e)
        {
            // Do nothing
        }

        public override void DimensionGridline(Gridline target, DimensionBuildEventArgs e)
        {
            // Do nothing
        }


        public override void DimensionBuilding(Building target, DimensionBuildEventArgs e)
        {
            // No nothing (all building dimensions are "key" dimensions included by the Key Dimensioner)
        }



        public override void DimensionBarnAwning(BarnAwning target, DimensionBuildEventArgs e)
        {
            // STEP 1: Only apply dimensions in first pass
                if (e.Pass != DimensionBuildPass.Building)
                    return;

            // STEP 2: Initialise working variables
                DrawingLayer layer = e.DrawingController.DrawingLayers["building"];
                var dimensions = e.DimensionSet;

            // STEP 3: Create and Append Dimensions
                //TODO: Move grapples shared between standard and barn to a shared method

                // 3a) Awning length
                DimensionBase lengthGrapple = target.GetDimensionInstance("LengthGrapple", null);
                dimensions.AddDimension(
                    lengthGrapple,
                    (target.Orientation == ModelAxisDirection.Rear ? "SelectedComponentRearX" : "SelectedComponentFrontX"), 
                    layer
                );

                // 3b) Awning Width
                DimensionBase widthGrapple = target.GetDimensionInstance("WidthGrapple", null);
                dimensions.AddDimension(widthGrapple, "SelectedComponentLeftZ", layer);
        }

        public override void DimensionStandardAwning(StandardAwning target, DimensionBuildEventArgs e)
        {
            // STEP 1: Only apply dimensions in first pass
                if (e.Pass != DimensionBuildPass.Building)
                    return;

            // STEP 2: Initialise working variables
                DrawingLayer layer = e.DrawingController.DrawingLayers["building"];
                AnnotationCollection dimensions = e.DimensionSet;

            // STEP 3: Add dimensions
                //TODO: Move grapples shared between standard and barn to a shared method
                DimensionBase LengthGrapple = target.GetDimensionInstance("LengthGrapple", null);
                if (target.Orientation == ModelAxisDirection.Rear)
                    dimensions.AddDimension(LengthGrapple, "SelectedComponentRearX", layer);
                else
                    dimensions.AddDimension(LengthGrapple, "SelectedComponentFrontX", layer);

                DimensionBase WidthGrapple = target.GetDimensionInstance("WidthGrapple", null);
                dimensions.AddDimension(WidthGrapple, "SelectedComponentLeftZ", layer);

        }


        public override void DimensionPortalFrame(PortalFrame target, DimensionBuildEventArgs e)
        {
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
            // STEP 1: Only apply dimensions in first pass
                if (e.Pass != DimensionBuildPass.Building)
                    return;

            // STEP 2: Initialise working variables
                DrawingLayer layer = e.DrawingController.DrawingLayers["walls"];
                AnnotationCollection dimensions = e.DimensionSet;

            // STEP 3: Overall Size Dimensions
                DimensionBase dim;

                dim = target.GetDimensionInstance("Length", null);
                if (dim != null)
                {
                    dim.LinkedComponent = target;
                    dimensions.AddDimension(dim, "SelectedComponentLeftZ", layer);  // TODO: Implement version of AddDimension that can either silently fail, or over-write a dimension that already exists.                    
                }
            
                dim = target.GetDimensionInstance("OffsetRear", null);
                if (dim != null)
                {
                    dim.LinkedComponent = target;
                    dimensions.AddDimension(dim, "SelectedComponentLeftZ", layer);                    
                }

                dim = target.GetDimensionInstance("OffsetFront", null);
                if (dim != null)
                {
                    dim.LinkedComponent = target;
                    dimensions.AddDimension(dim, "SelectedComponentLeftZ", layer);
                }


            // STEP 4: Height dimensions
                if (e.DrawingController is OrthographicDrawingController)
                {
                    string tierName = GetLeftHandYSelectedComponentTierName(e.DrawingController);
                    if (!String.IsNullOrEmpty(tierName))
                    {
                        dim = target.GetDimensionInstance("BottomHeight", null);
                        dimensions.AddDimension(dim, tierName, layer, false);
                        dim = target.GetDimensionInstance("Height", null);
                        dimensions.AddDimension(dim, tierName, layer, false);

                        dim = target.GetDimensionInstance("TopHeight", null);
                        dimensions.AddDimension(dim, tierName, layer, true);
                    }
                }


            //dim = Target.GetDimensionInstance("OffsetLeft", null);
            //dimensions.AddDimension(dim, "SelectedComponentRearX", layer);

            //dim = Target.GetDimensionInstance("OffsetRight", null);
            //dimensions.AddDimension(dim, "SelectedComponentRearX", layer);
        }

        /// <summary>
        /// Returns the name of the "selected component" Y tier that will appear at the left side of the drawing
        /// </summary>
        /// <param name="dc"></param>
        /// <returns></returns>
        private string GetLeftHandYSelectedComponentTierName(DrawingController dc)
        {
            switch (dc.DrawingViewDirection)
            {
                case ModelAxisDirection.Front:
                    return "SelectedComponentLeftY";
                case ModelAxisDirection.Rear:
                    return "SelectedComponentRightY";
                case ModelAxisDirection.Left:
                    return "SelectedComponentRearY";
                case ModelAxisDirection.Right:
                    return "SelectedComponentFrontY";
            }

            return null;
        }

        public override void DimensionSideWall(SideWall target, DimensionBuildEventArgs e)
        {
            // STEP 1: Only apply dimensions in first pass
                if (e.Pass != DimensionBuildPass.Building)
                    return;

            // STEP 2: Initialise working variables
                DrawingLayer layer = e.DrawingController.DrawingLayers["walls"];
                AnnotationCollection dimensions = e.DimensionSet;


            // STEP 3: Overall Size Dimensions
                DimensionBase dim;

                // 3a) Wall Length
                dim = target.GetDimensionInstance("Length", null);
                dim.LinkedComponent = target;
                dimensions.AddDimension(dim, "SelectedComponentRearX", layer);  // TODO: Implement version of AddDimension that can either silently fail, or over-write a dimension that already exists.

            // STEP 4: Dimensions from selected component (wall) to edge of building
                // 4a) Wall rear end to rear edge of building
                dim = target.GetDimensionInstance("OffsetRear", null);
                dim.LinkedComponent = target;
                dimensions.AddDimension(dim, "SelectedComponentLeftZ", layer);

                // 4b) Wall front end to front edge of building 
                dim = target.GetDimensionInstance("OffsetFront", null);
                dim.LinkedComponent = target;
                dimensions.AddDimension(dim, "SelectedComponentLeftZ", layer);

                // 4c) Wall "perpendicular offset" from left face of wall to left of building
                dim = target.GetDimensionInstance("OffsetLeft", null);
                if (dim != null)
                {
                    dim.LinkedComponent = target;
                    dimensions.AddDimension(dim, "SelectedComponentRearX", layer);
                }

                // 4d) Wall "perpendicular offset" from right face of wall to right of building
                dim = target.GetDimensionInstance("OffsetRight", null);
                if (dim != null)
                {
                    dim.LinkedComponent = target;
                    dimensions.AddDimension(dim, "SelectedComponentRearX", layer);
                }

                //dim = Target.GetDimensionInstance("GrappleZ", null);
                //dimensions.AddDimension(dim, "SelectedComponentLeftZ", layer);

                //dim = Target.GetDimensionInstance("GrappleEnd1X", null);
                //dimensions.AddDimension(dim, "SelectedComponentRearX", layer);

                //dim = Target.GetDimensionInstance("GrappleEnd2X", null);
                //dimensions.AddDimension(dim, "SelectedComponentRearX", layer);

                // STEP 4: Height dimensions
                if (e.DrawingController is OrthographicDrawingController)
                {
                    string tierName = GetLeftHandYSelectedComponentTierName(e.DrawingController);
                    if (!String.IsNullOrEmpty(tierName))
                    {
                        dim = target.GetDimensionInstance("BottomHeight", null);
                        dimensions.AddDimension(dim, tierName, layer, false);
                        dim = target.GetDimensionInstance("Height", null);
                        dimensions.AddDimension(dim, tierName, layer, false);

                        if (target.BottomHeightCoordinate > target.Building.GroundPlaneMinY)
                        {
                            dim = target.GetDimensionInstance("TopHeight", null);
                            dimensions.AddDimension(dim, tierName, layer, true);                            
                        }
                    }
                }
        
        }

        public override void DimensionOpening(Opening target, DimensionBuildEventArgs e)
        {
            // STEP 1: Only apply dimensions in second pass
                if (e.Pass != DimensionBuildPass.Built)
                    return;

            // STEP 2: Initialise working variables
                DrawingController controller = e.DrawingController;
                if (controller == null) return;

                var layer = controller.DrawingLayers["openings"];

                AnnotationCollection dimensions = e.DimensionSet;
                if (dimensions == null) return;
                

            // STEP 3: Determine which front or rear, and left or right, edges the 
            //         opening is located closest to.

                // TODO: Need a Component.Bounds property that will return a cube

                string widthTierName;
                string heightTierName = "";

                var ptCenter = target.GetCenterPoint(WallBoundsType.Sheeting);
                var bounds = controller.ViewModelBounds;

                switch (controller.DrawingViewDirection.GetAxis())
                {
                    case ModelAxis.Y:
                        // Plan or Top view
                        widthTierName = (target.Axis == ModelAxis.X) ? 
                            DimensionTier.GetClosestTierName(ptCenter, ModelAxis.Z, bounds, "SelectedComponentRearX","SelectedComponentFrontX") : 
                            DimensionTier.GetClosestTierName(ptCenter, ModelAxis.X, bounds, "SelectedComponentLeftZ", "SelectedComponentRightZ");

                        break;

                    case ModelAxis.X:
                        heightTierName = DimensionTier.GetClosestTierName(ptCenter, ModelAxis.Z, bounds, "SelectedComponentRearY", "SelectedComponentFrontY");
                        widthTierName = (target.Axis == ModelAxis.X)
                                        ? DimensionTier.GetClosestTierName(ptCenter, ModelAxis.Z, bounds, "SelectedComponentRearX", "SelectedComponentFrontX")
                                        : DimensionTier.GetClosestTierName(ptCenter, ModelAxis.X, bounds, "SelectedComponentLeftZ", "SelectedComponentRightZ");

                        break;

                    case ModelAxis.Z:
                        heightTierName = DimensionTier.GetClosestTierName(ptCenter, ModelAxis.X, bounds, "SelectedComponentLeftY", "SelectedComponentRightY");
                        widthTierName = (target.Axis == ModelAxis.X)
                                        ? DimensionTier.GetClosestTierName(ptCenter, ModelAxis.Z, bounds, "SelectedComponentRearX", "SelectedComponentFrontX")
                                        : DimensionTier.GetClosestTierName(ptCenter, ModelAxis.X, bounds, "SelectedComponentLeftZ", "SelectedComponentRightZ");
                        break;

                    default:
                        return;
                }

            // STEP 3: Generate a list of dimensions for the width tier
                DimensionTier widthTier;
                if (dimensions.TryGetTier(widthTierName, out widthTier))
                {
                    DimensionOpening_AppendAnchorLinkDimensions(target, WallEnd.End1, dimensions, widthTier, layer, controller);
                    DimensionOpening_AppendAnchorLinkDimensions(target, WallEnd.End2, dimensions, widthTier, layer, controller);                    
                }

            // STEP 4: Generate opening height dimension(s)
                DimensionBase dim;

                // Dimension: Height
                dim = target.GetDimensionInstance(Opening.DimensionName_Height, null);
                if (!dimensions.ContainsDimension(dim.Id))
                    dimensions.AddDimension(dim, heightTierName, layer);

                // Dimension: Base Height
                dim = target.GetDimensionInstance(Opening.DimensionName_Y, null);
                if (!dimensions.ContainsDimension(dim.Id))
                    dimensions.AddDimension(dim, heightTierName, layer);

        }


        /// <summary>
        /// Adds dimensions for each "interesting" anchor on the specified side of the opening
        /// </summary>
        /// <param name="target"></param>
        /// <param name="targetOpeningEnd"></param>
        /// <param name="dimensions"></param>
        /// <param name="tier"></param>
        /// <param name="layer"></param>
        /// <param name="controller"></param>
        private void DimensionOpening_AppendAnchorLinkDimensions(Opening target, WallEnd targetOpeningEnd, AnnotationCollection dimensions, DimensionTier tier, DrawingLayer layer, DrawingController controller)
        {
            // STEP 1: Initialise working variables
                //var axis = target.Axis;
                var anchorLinks = target.GetEndAnchorLinks(targetOpeningEnd);

                Dictionary<Guid, Component> anchorComponentsDimensioned = new Dictionary<Guid, Component>(4);

            // STEP 2: Add anchor link dimensions for standard "interesting" anchors
                // 2a) Inner anchor
                    var innerAnchor = target.GetEndAnchorLinkArgs(targetOpeningEnd, 0);
                    if (innerAnchor != null)
                    {
                        DimensionOpening_AppendAnchorLinkDimension(
                            target, 
                            targetOpeningEnd,
                            innerAnchor.TargetAnchorComponent,
                            anchorComponentsDimensioned, 
                            dimensions, 
                            tier, 
                            layer,
                            controller
                        );
                    }

                // 2b) Wall end
                    var wallEndAnchor = target.GetEndAnchorByAlias(targetOpeningEnd, OpeningEndAnchorAlias.WallEndAnchor);
                    var wallEndAnchorDim = target.GetEndAnchorDimensionInstance(targetOpeningEnd, OpeningEndAnchorAlias.WallEndAnchor, controller);
                    if (wallEndAnchorDim != null)
                    {
                        DimensionOpening_AppendAnchorLinkDimension(
                            target,
                            targetOpeningEnd,
                            wallEndAnchor as Component,
                            anchorComponentsDimensioned,
                            dimensions,
                            tier,
                            layer,
                            controller,
                            wallEndAnchorDim
                        );
                    }

                // 2c) Building Edge
                    var buildingEdgeAnchor = target.GetEndAnchorByAlias(targetOpeningEnd, OpeningEndAnchorAlias.BuildingEdgeAnchor);
                    var buildingEdgeAnchorDim = target.GetEndAnchorDimensionInstance(targetOpeningEnd, OpeningEndAnchorAlias.BuildingEdgeAnchor, controller);
                    if (buildingEdgeAnchorDim != null)
                    {
                        DimensionOpening_AppendAnchorLinkDimension(
                            target,
                            targetOpeningEnd,
                            buildingEdgeAnchor as Component,
                            anchorComponentsDimensioned,
                            dimensions,
                            tier,
                            layer,
                            controller,
                            buildingEdgeAnchorDim
                        );
                    }

            // STEP 3: Ensure anchor link dimensions for ALL defined anchor links. These 
            //         dimensions will only be added if corresponding dimensions have not 
            //         already been added in step 2.
                for (int i = 0; i < anchorLinks.Count; i++)
                {
                    AnchorLink anchorLink = anchorLinks.GetValueAs<AnchorLink>(i);
                    if (anchorLink == null) continue;

                    DimensionOpening_AppendAnchorLinkDimension(target, targetOpeningEnd, anchorLink.TargetAnchorComponent, anchorComponentsDimensioned, dimensions, tier, layer, controller);
                }

            // STEP 3: Add candidate anchor link dimensions
                //switch (axis)
                //{
                //    case ModelAxis.X:
                //        // 3a) Get wall end
                //        var wallEndCorner = target.Wall.GetWallCorner(targetOpeningEnd);
                //        Component wallEndPortalFrame = wallEndCorner != null ? wallEndCorner.PortalFrame as Component : null;
                //        DimensionOpening_AppendAnchorLinkDimension(target, targetOpeningEnd, wallEndPortalFrame, anchorComponentsDimensioned, dimensions, tier, layer, controller);

                //        // 3b) Get end portal frame
                //        var buildingEndFrame = (targetOpeningEnd == WallEnd.End1)
                //                                ? target.Building.LeftBoundPortalFrame
                //                                : target.Building.RightBoundPortalFrame;

                //        DimensionOpening_AppendAnchorLinkDimension(target, targetOpeningEnd, buildingEndFrame, anchorComponentsDimensioned, dimensions, tier, layer, controller);

                //        break;


                //    case ModelAxis.Z:
                //        break;
                //}
                
        }

        private void DimensionOpening_AppendAnchorLinkDimension(Opening opening, WallEnd openingEnd, Component anchorLinkComponent, Dictionary<Guid, Component> anchorComponentsDimensioned, AnnotationCollection dimensions, DimensionTier tier, DrawingLayer layer, DrawingController controller, DimensionBase anchorLinkDimension = null)
        {
            // STEP 1: Check arguments and ABORT if not possible to continue
                if (anchorLinkComponent == null) return;

                IAnchor anchor = anchorLinkComponent as IAnchor;
                if (anchor == null) return;     // Anchor Component is invalid (not an anchor)

            // STEP 2: ABORT if we have already dimensioned a link to the specified anchor component
                if (anchorComponentsDimensioned.ContainsKey(anchorLinkComponent.Id)) return;

            // STEP 3: Get dimension 
                if (anchorLinkDimension == null)
                    anchorLinkDimension = opening.GetEndAnchorDimensionInstance(openingEnd, anchorLinkComponent, controller); // will return an anchor link dimension if an anchor link is defined to the specified anchor component

            // STEP 5: ABORT if dimension has already been added by another dimensioner.
                if (dimensions.ContainsDimension(anchorLinkDimension.Id)) return;

            // STEP 6: Append dimension
                dimensions.AddDimension(anchorLinkDimension, tier.Name, layer, autoCreateAdditionalTiers: true);

            // STEP 7: FLAG component as dimensioned
                anchorComponentsDimensioned.Add(anchorLinkComponent.Id, anchorLinkComponent);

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
            // STEP 1: Only apply dimensions in first pass
                if (e.Pass != DimensionBuildPass.Building)
                    return;

            // STEP 2: Initialise working variables
                DrawingLayer layer = e.DrawingController.DrawingLayers["floor"];
                AnnotationCollection dimensions = e.DimensionSet;

            // STEP 3: Add dimensions
                DimensionBase dim = null;
                dim = target.GetDimensionInstance("TopYOffset", null);

                if (!dimensions.ContainsDimension(dim.Id))
                    dimensions.AddDimension(dim, "SelectedComponentY", layer);

                // Offset Dimensions
                /*dim = Target.GetDimensionInstance("OffsetFront", null);
                dimensions.AddDimension(dim, "SelectedComponentLeftZ", layer);

                dim = Target.GetDimensionInstance("OffsetRear", null);
                dimensions.AddDimension(dim, "SelectedComponentLeftZ", layer);

                dim = Target.GetDimensionInstance("OffsetLeft", null);
                dimensions.AddDimension(dim, "SelectedComponentRearX", layer);

                dim = Target.GetDimensionInstance("OffsetRight", null);
                dimensions.AddDimension(dim, "SelectedComponentRearX", layer);*/
        }


    }
}
