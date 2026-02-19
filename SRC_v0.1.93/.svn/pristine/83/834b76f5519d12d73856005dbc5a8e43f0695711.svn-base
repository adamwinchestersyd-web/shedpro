using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;

using System.Windows.Input;
using System.Windows.Controls;
using System.Windows;
using System.Windows.Media;
using ForeSite.Designer.Dimensioning;
using ForeSite.UI;
using Resolv.CMF;
using Resolv.CMF.Commanding;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using ForeSite.Designer.Commanding;
using ForeSite.Designer.Drawing;
using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.ViewModel;
using ForeSite.Presentation.Controls.AssistantOptions;


namespace ForeSite.Designer.Tools
{
    public class AddRemoveGableInfillTool : Tool
    {
        private enum ACTIONPOINT_TYPE
        {
            NONE,
            INSERTION,
            REMOVAL
        };

        #region Constructors

        public AddRemoveGableInfillTool()
            : base()
        {
            _icon = App.Current.Resources["icon_toolbox_walls_gableinfilltool"] as DrawingImage;
        }

        #endregion



        #region Field Declarations

        private const int INSERTIONPT_X_OFFSET = 200;
        private const int REMOVALPT_X_OFFSET = 300;

        private List<ActionPoint> _actionPoints = new List<ActionPoint>();
        private bool _actionPointsSet;
        private PlanDrawingController _planDrawingController;
        Point _mouseCurrentPos;

        #endregion



        #region Properties

        public override string Label
        {
            get { return "Add / Remove Gable Infills"; }
        }

        public override string Description
        {
            get { return "Add or remove Gable Infills"; }
        }


        #endregion



        #region Event handling
        public override void OnDimensionsBuilding(BuildingModel.Component component, DimensionBuildEventArgs e)
        {
            
        }

        public override void OnDrawingBuild(DrawingController controller, DrawingCanvas canvas)
        {
            if (controller is PlanDrawingController)
            {
                if (!_actionPointsSet)
                    SetupActionPoints();

                foreach (ActionPoint pt in _actionPoints)
                {
                    if (pt.IsActive)
                    {
                        controller.AddDrawingElement(pt);
                        if (pt.IsUnderMousePointer(_mouseCurrentPos))
                            pt.ZoomFactor = 1.5;
                    }
                }
            }            
        }

        public override void OnDrawingElementAdd(DrawingElement element, DrawingCanvas canvas, DrawingController controller, ref bool cancelAdd)
        {
            //Grey out all the dimensions
            if (element is DimensionBase)
            {
                element.IsInteractive = false;
            }
        }

        public override void OnOperationCancelled(DrawingCanvas canvas, DrawingController controller)
        {
            // Do Nothing
        }

        public override void OnGotFocus(RoutedEventArgs e, DrawingCanvas canvas, DrawingController controller)
        {
            // Do Nothing
        }

        public override void OnKeyDown(KeyEventArgs e, DrawingCanvas canvas, DrawingController controller)
        {
            // Do Nothing
        }

        public override void OnKeyUp(KeyEventArgs e, DrawingCanvas canvas, DrawingController controller)
        {
            // Do nothing
        }

        public override void OnLostFocus(RoutedEventArgs e, DrawingCanvas canvas, DrawingController controller)
        {
            // Do Nothing
        }

        public override void OnMouseEnter(MouseEventArgs e, DrawingCanvas canvas, DrawingController controller, DrawingElement elTopHit)
        {
            // Do Nothing
        }

        public override void OnMouseLeave(MouseEventArgs e, DrawingCanvas canvas, DrawingController controller, DrawingElement elTopHit)
        {
            // Do Nothing
        }

        public override void OnMouseMove(MouseEventArgs e, DrawingCanvas canvas, DrawingController controller, DrawingElement elTopHit)
        {
            // Do Nothing
        }

        public override void OnMouseDown(MouseButtonEventArgs e, DrawingCanvas canvas, DrawingController controller, DrawingElement elTopHit)
        {
            // Do Nothing
        }

        public override void OnMouseUp(MouseButtonEventArgs e, DrawingCanvas canvas, DrawingController controller, DrawingElement elTopHit)
        {
            if (e.ChangedButton == MouseButton.Left)
            {
                if (elTopHit is ActionPoint)
                {
                    _mouseCurrentPos = e.GetPosition(canvas);
                    ActionPoint actionPt = elTopHit as ActionPoint;
                    ProcessActionPointClick(actionPt);
                }
            }
        }

        public override void OnToolActivated()
        {
            // STEP 1: Set default assistant content
                // Init Content
                    ResetDefaultAssistantContent();

            // STEP 2: store view controllers        
                _planDrawingController = null;
                foreach (DrawingController dc in DrawingControllers)
                {
                    if (dc is PlanDrawingController)
                    {
                        _planDrawingController = dc as PlanDrawingController;
                        break;
                    }
                }
                if (_planDrawingController == null)
                    throw new Exception("_planDrawingController not avaliable!");

                Building bld = _planDrawingController.Environment.Building;
                if (bld != null)
                    bld.EntityPropertyChanged += this.OnBuildingPropertyChanged;

                _actionPointsSet = false;
                DrawingControllersRefresh();            
        }

        public override void OnToolDeactivated()
        {
            if (_planDrawingController != null)
            {
                Building bld = _planDrawingController.Environment.Building;
                if (bld != null)
                    bld.EntityPropertyChanged -= this.OnBuildingPropertyChanged;
            }
            RaiseAssistantContentSet(null);
            RaiseToolFinished(new ToolFinishedArgs(null, null, ToolTerminatingMode.Deactivated));
        }

        public override void OnToolFinished()
        {
            RaiseToolFinished(new ToolFinishedArgs(null, null, ToolTerminatingMode.Finished));
        }

        private void OnBuildingPropertyChanged(Entity sender, EntityPropertyChangedArgs e)
        {
            switch (e.Property.Name)
            {
                case Building.EntityType.PROPNAME_IsLeftGableInfilled:
                case Building.EntityType.PROPNAME_IsRightGableInfilled:
                    _actionPointsSet = false;
                    DrawingControllersRefresh();
                    break;
            }
        }
        #endregion



        #region Helper methods

        public override void ResetDefaultAssistantContent()
        {
            AssistantContent content = new AssistantContent(
                    "Add / Remove Gable Infill",
                    "You can add gable infills by clicking on the insetion points at either end of the building.\n"
                );

            this.RaiseAssistantContentSet(content, AssistantContentPriority.Required);
        }

        private void SetupActionPoints()
        {
            _actionPoints.Clear();
            Building bld = _planDrawingController.Environment.Building;

            DrawingLayer layer = _planDrawingController.DrawingLayers["walls"];            

            AddActionPoint(bld.IsLeftGableInfilled, ModelAxisDirection.Left);
            AddActionPoint(bld.IsRightGableInfilled, ModelAxisDirection.Right);

            _actionPointsSet = true;
        }

        private void AddActionPoint(bool existingGarbleInfill, ModelAxisDirection direction)
        {
            Building bld = _planDrawingController.Environment.Building;

            ACTIONPOINT_TYPE actionPointType;
            if (!existingGarbleInfill)
                actionPointType = ACTIONPOINT_TYPE.INSERTION;
            else
                actionPointType = ACTIONPOINT_TYPE.REMOVAL;

            double x = 0;
            switch(direction)
            {
                case ModelAxisDirection.Left:
                    x = !existingGarbleInfill ? -INSERTIONPT_X_OFFSET : -REMOVALPT_X_OFFSET;
                    break;

                case ModelAxisDirection.Right:
                    x = !existingGarbleInfill ? bld.Length + INSERTIONPT_X_OFFSET : bld.Length + REMOVALPT_X_OFFSET;
                    break;

                default:
                    throw new Exception("Invalid direction");
            }

            ActionPoint newPoint = null;
            DrawingLayer layer = _planDrawingController.DrawingLayers["walls"];
            switch (actionPointType)
            {
                case ACTIONPOINT_TYPE.INSERTION:
                    newPoint = new InteriorInsertionArrow(
                        new ModelPoint(x, 0, 0),
                        direction,
                        bld);
                    break;

                case ACTIONPOINT_TYPE.REMOVAL:
                    newPoint = new RemovalCircle(
                        new ModelPoint(x, 0, 0),
                        direction,
                        bld);
                    break;

                default:
                    newPoint = null;
                    break;
            }

            if (newPoint != null)
            {
                //newPoint.PointOrigin2D = _planDrawingController.ToDrawingPoint(newPoint.PointOrigin);
                newPoint.DrawingLayer = layer;
                newPoint.IsActive = true;
                _actionPoints.Add(newPoint);
            }
        }

        private void ProcessActionPointClick(ActionPoint actionPoint)
        {
            Building bld = _planDrawingController.Environment.Building;

            bool startBatchEdit = (Environment != null) && !Environment.IsBatchEditInProgress;

            if (startBatchEdit)
                Environment.BatchEditBegin();

            switch (actionPoint.Orientation)
            {
                case ModelAxisDirection.Left:
                    //TODO: Check why using the property setter causes the tool to break? After the first update, the click no longer works
                    //bld.SetSimplePropertyValue(Building.EntityType.PROPNAME_IsLeftGableInfilled,
                    //                           !bld.IsLeftGableInfilled, PropertySetArgs.SystemSpecifiedValue);
                    bld.IsLeftGableInfilled = !bld.IsLeftGableInfilled;
                    break;

                case ModelAxisDirection.Right:
                    //bld.SetSimplePropertyValue(Building.EntityType.PROPNAME_IsRightGableInfilled,
                    //                           !bld.IsRightGableInfilled, PropertySetArgs.SystemSpecifiedValue);

                    bld.IsRightGableInfilled = !bld.IsRightGableInfilled;
                    break;

                default:
                    throw new Exception("Action point orientation is invalid!!!");
            }

            _actionPointsSet = false;

            if (startBatchEdit)
                Environment.BatchEditFinish();
        }

        #endregion



    }
}
