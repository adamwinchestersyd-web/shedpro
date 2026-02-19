using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;

using System.Windows.Input;
using System.Windows.Controls;
using System.Windows;
using System.Windows.Media;
using ForeSite.Presentation.Controls.AssistantOptions;
using ForeSite.UI;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;

using ForeSite.Designer.Drawing;
using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.ViewModel;
using ForeSite.Designer.Dimensioning;
using System.Diagnostics;


namespace ForeSite.Designer.Tools
{
    public class FloorSectionPointerTool : PointerTool
    {
        private const string ASSISTANT_TITLE_STR = "Edit Floors";
        private const string ASSISTANT_CONTENT_STR = "You can add sections of concrete slab and change the level of the floor in different areas of the building.\r\n\r\n Select one or more floor areas by clicking them in the drawing. To select multiple floor areas, hold the SHIFT key while clicking, or drag the mouse.";

        #region Field Declarations

        #endregion


        public FloorSectionPointerTool()
            : base()
        {

        }

        public override string Label
        {
            get { return "Floor Pointer Tool"; }
        }

        public override string Description
        {
            get { return "Allows selection and editing of sections of floor throughout the building"; }
        }



        public IList<PlanDrawingController> PlanDrawingControllers
        {
            get
            {
                List<PlanDrawingController> result = new List<PlanDrawingController>(this.DrawingControllers.Count);
                foreach (var controller in this.DrawingControllers)
                {
                    var planController = controller as PlanDrawingController;
                    if (planController != null)
                    {
                        result.Add(planController);
                    }
                }

                return result;
            }
        }


        #region Event Handling

        public override void OnDrawingElementAdd(DrawingElement element, DrawingCanvas canvas, DrawingController controller, ref bool cancelAdd)
        {
            // STEP 1: Perform base operations
                base.OnDrawingElementAdd(element, canvas, controller, ref cancelAdd);

            // STEP 2: Nothing to do for non plan controller
                var planController = controller as PlanDrawingController;
                if (planController == null)
                    return;

            // STEP 2: Ensure all selected / hovering planes are shaded
                switch (element.State)
                {
                    case DrawingElementState.SelectedOrange:
                    case DrawingElementState.MouseOverOrange:
                    case DrawingElementState.Selected:
                    case DrawingElementState.MouseOver:
                        {
                            var plane = element as Plane;
                            if (plane != null && plane.LinkedComponent is FloorSection && plane.ShadedIntensity == null)
                            {
                                plane.ShadedIntensity = 0.05;
                            }                            
                        }
                        break;
                }
        }

        public override void OnDrawingBuild(DrawingController controller, DrawingCanvas canvas)
        {
            //var planController = controller as PlanDrawingController;
            //if (planController == null)
            //    return;

            //// STEP 1: Add wall corners
            //var corners = this.BuildCornerVisuals(planController);
            //foreach (WallCornerVisualElement visual in corners)
            //{
            //    if (visual != null)
            //    {
            //        controller.AddDrawingElement(visual);
            //    }
            //}

            //// STEP 2: Add wall face direction arrows
            //var arrows = this.BuildFacingDirectionArrows(planController);
            //if (arrows != null)
            //{
            //    controller.AddDrawingElement(arrows);
            //}
        }

        public override void OnToolActivated()
        {
            // STEP 1: store view controllers      
                if (this.PlanDrawingControllers.Count == 0)
                {
                    MessageBox.Show("There is no plan view available for the wall pointer tool. You will not have access to the full functionality of this tool.", "No Plan View", MessageBoxButton.OK, MessageBoxImage.Warning);
                }

            // STEP 2: Call base
                base.OnToolActivated();

            // STEP 3: Refresh  
                this.DrawingControllersRefresh();
        }

        public override void OnToolDeactivated()
        {
            foreach (var planController in this.PlanDrawingControllers)
            {
                planController.ClearDrawingElements();
            }

            base.OnToolDeactivated();
        }


        private FloorSectionOptionsViewModel _floorSectionOptionsViewModel;
        public FloorSectionOptionsViewModel FloorSectionOptionsViewModel
        {
            get { return _floorSectionOptionsViewModel ?? (_floorSectionOptionsViewModel = new FloorSectionOptionsViewModel(this)); }
        }


        public override void ResetDefaultAssistantContent()
        {
            AssistantContent content = new AssistantContent(
                    ASSISTANT_TITLE_STR, 
                    ASSISTANT_CONTENT_STR, 
                    new FloorSectionOptions(this), 
                    AssistantContentStyle.Normal,
                    true
            );

            this.RaiseAssistantContentSet(content, AssistantContentPriority.Required);
        }

        //public override void OnMouseUp(MouseButtonEventArgs e, DrawingCanvas canvas, DrawingController controller, DrawingElement elTopHit)
        //{
        //    if (e.ChangedButton == MouseButton.Left)
        //    {
        //        if (elTopHit is FacingDirectionArrowPair)
        //        {
        //            var arrows = elTopHit as FacingDirectionArrowPair;
        //            ProcessFacingDirectionArrowsClick(arrows);
        //        }
        //        else
        //        {
        //            base.OnMouseUp(e, canvas, controller, elTopHit);
        //        }
        //    }

        //    foreach (var planController in this.PlanDrawingControllers)
        //    {
        //        planController.Refresh();
        //    }
        //}

        //private void ProcessFacingDirectionArrowsClick(FacingDirectionArrowPair arrows)
        //{
        //    bool startBatchEdit = (Environment != null) && !Environment.IsBatchEditInProgress;

        //    if (startBatchEdit)
        //        Environment.BatchEditBegin();

        //    foreach (Entity item in this.Selection)
        //    {
        //        var wall = item as Wall;
        //        if (wall != null)
        //        {
        //            ModelAxisDirection faceDir = ModelAxisDirection.NONE;

        //            if (arrows.Arrow1Highlighted)
        //            {
        //                if (wall.Axis == ModelAxis.Z)
        //                    faceDir = ModelAxisDirection.Left;
        //                else if (wall.Axis == ModelAxis.X)
        //                    faceDir = ModelAxisDirection.Rear;
        //            }
        //            else if (arrows.Arrow2Highlighted)
        //            {
        //                if (wall.Axis == ModelAxis.Z)
        //                    faceDir = ModelAxisDirection.Right;
        //                else if (wall.Axis == ModelAxis.X)
        //                    faceDir = ModelAxisDirection.Front;
        //            }

        //            wall.SetSimplePropertyValue(Wall.EntityType.PROPNAME_WallFaceDirection,
        //                                        (int)faceDir,
        //                                        PropertySetArgs.UserSpecifiedValue);
        //        }
        //    }

        //    if (startBatchEdit)
        //        Environment.BatchEditFinish();
        //}

        

        #endregion


        #region helpers

        //private FacingDirectionArrowPair BuildFacingDirectionArrows(PlanDrawingController controller)
        //{
        //    // STEP 1: Determine whether to display the arrows or not
        //    if (this.Selection.Count <= 0)
        //        return null;

        //    if (!(this.Selection[0] is Wall))
        //        return null;

        //    var firstWall = (Wall)this.Selection[0];
        //    if (!firstWall.IsUserRelocatable)
        //        return null;

        //    // STEP 2: Get information about first wall in selection
        //    ModelAxis axis = firstWall.Axis;
        //    DrawingAxis orientationAxis = firstWall.Axis == ModelAxis.X ? DrawingAxis.X : DrawingAxis.Y;

        //    double depth = firstWall.AxisGridline.Coordinate;

        //    ModelAxisDirection wallFacing = firstWall.WallFaceDirection;
        //    Gridline axisGridline = firstWall.AxisGridline;

        //    double lMin = firstWall.End1SheetingHCoordinate;
        //    double lMax = firstWall.End2SheetingHCoordinate;


        //    // STEP 3: Ensure all other selected walls match the orientation 
        //    //         of the first wall (so they can be switched together)
        //    for (int i = 1; i < this.Selection.Count; i++)
        //    {
        //        var wall = (Wall)this.Selection[i];
        //        if (wall == null || wallFacing != wall.WallFaceDirection || axisGridline != wall.AxisGridline || !wall.IsUserRelocatable)
        //            return null;

        //        if (wall.End1SheetingHCoordinate < lMin)
        //            lMin = wall.End1SheetingHCoordinate;

        //        if (wall.End2SheetingHCoordinate > lMax)
        //            lMax = wall.End2SheetingHCoordinate;
        //    }

        //    //STEP 4: Set up the arrows
        //    double centerPos = lMin + (lMax - lMin) / 2;
        //    double xPos = axis == ModelAxis.X ? centerPos : depth;
        //    double zPos = axis == ModelAxis.Z ? centerPos : depth;

        //    DrawingLayer layer = controller.DrawingLayers["walls"];
        //    FacingDirectionArrowPair result = new FacingDirectionArrowPair(new ModelPoint(xPos, 0, zPos), orientationAxis);

        //    result.PointOrigin2D = controller.ToDrawingPoint(result.PointOrigin);
        //    result.AxisOffset2D = FACING_DIR_ARROW_AXIS_OFFSET;
        //    result.DrawingLayer = layer;

        //    switch (wallFacing)
        //    {
        //        case ModelAxisDirection.Rear:
        //        case ModelAxisDirection.Left:
        //            result.Arrow1Highlighted = true;
        //            break;

        //        case ModelAxisDirection.Front:
        //        case ModelAxisDirection.Right:
        //            result.Arrow2Highlighted = true;
        //            break;
        //    }

        //    // RETURN: Wall Face Direction Selection Arrows
        //    return result;
        //}

        //private WallCornerVisualElement[] BuildCornerVisuals(PlanDrawingController controller)
        //{
        //    Building bld = controller.Environment.Building;
        //    DrawingLayer layer = controller.DrawingLayers["walls"];

        //    var result = new WallCornerVisualElement[bld.WallCorners.Count];
        //    int i = 0;

        //    foreach (var wallCorner in bld.WallCorners.GetValuesAs<WallCorner>())
        //    {
        //        //This is here to prevent a crash when a redraw is requested when we delete
        //        //and uncouple a support from a corner but have not yet deleted the corner itself in
        //        //the validator - can we find a better solution??!
        //        if (!wallCorner.IsRenderable || (wallCorner.Support == null))
        //            continue;

        //        WallCornerVisualElement visual = new WallCornerVisualElement(wallCorner.Origin, wallCorner) { DrawingLayer = layer };

        //        result[i] = visual;
        //        i++;
        //    }

        //    return result;
        //}

        #endregion

    }
}
