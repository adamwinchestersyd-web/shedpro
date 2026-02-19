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
    public class RemoveReplaceColumnTool : Tool
    {
        protected enum ActionPointType
        {
            None,
            Insertion,
            Removal
        };

        #region Constructors

        public RemoveReplaceColumnTool()
            : base()
        {
            _icon = App.Current.Resources["icon_toolbox_building_removereplacecolumntool"] as DrawingImage;
        }

        #endregion



        #region Field Declarations

        private const double INSERTIONPT_Z_OFFSET = 10.0;
        private const double REMOVALPT_Z_OFFSET = 3.0;

        private List<ActionPoint> _actionPoints = new List<ActionPoint>();
        private bool _actionPointsSet;
        private PlanDrawingController _planDrawingController;
        Point _mouseCurrentPos;

        #endregion



        #region Properties

        public override string Label
        {
            get { return "Remove / Replace Columns"; }
        }

        public override string Description
        {
            get { return "To create extra wide bays, you may combine two bays by removing the column between them"; }
        }


        #endregion



        #region Event handling
        public override void OnDimensionsBuilding(BuildingModel.Component component, DimensionBuildEventArgs e)
        {
            
        }

        public override void OnDrawingBuild(DrawingController controller, DrawingCanvas canvas)
        {
            if (controller.GetType() == typeof(PlanDrawingController))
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
                    throw new Exception("RemoveReplaceColumnTool: _planDrawingController not avaliable!");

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
                case PortalFrame.EntityType.PROPNAME_FrontColumnIsRemoved:
                case PortalFrame.EntityType.PROPNAME_RearColumnIsRemoved:
                case AwningFrame.EntityType.PROPNAME_ColumnIsRemoved:
                //TODO: These needs to be either deprecated or re-connected to the right property change event
                /*case "addawning":   
                case "removeawning":
                case "enlargeawning":
                case "shrinkawning":*/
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
                    "Remove / Replace Columns",
                    "You can remove selected columns to allow for wide openings in walls. To remove a column, click the (X) icon.\n\n" +
                    "To replace a column that has been removed, click the blue triangular insertion point at the appropriate location."
                );

            this.RaiseAssistantContentSet(content, AssistantContentPriority.Required);
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="parentFrame">Reference to the Awning Frame, or Portal Frame that the support belongs to</param>
        /// <param name="support"></param>
        private void AddActionPoint(Component parentFrame, ISupport support)
        {
            // STEP 1: Check input and abort if we cannot continue
                if (support == null || parentFrame == null)
                    return;

            // STEP 2: Get details of support
                ModelAxisDirection orientation = support.SupportPosition;

                double supportEdgeZCoordinate = (orientation == ModelAxisDirection.Rear)
                                                   ? support.SupportFrontZCoordinate
                                                   : support.SupportRearZCoordinate;

            // STEP 3: Determine which type of insertion point (if any) to add
                ActionPointType actionPointType = ActionPointType.None;
                if (support.SupportIsSpan)
                {
                    actionPointType = ActionPointType.Insertion;
                } 
                else if (support.SupportPositionCanBeSpanned)
                {
                    actionPointType = ActionPointType.Removal;
                }


            // STEP 4: Initialise appropriate insertion point, or ABORT
                ActionPoint newPoint;
                double zScreenOffset = 0.0;
                switch (actionPointType)
                {
                    case ActionPointType.Insertion:
                        newPoint = new InteriorInsertionArrow(
                            new ModelPoint(support.SupportOriginXCoordinate, 0, supportEdgeZCoordinate),
                            orientation,
                            parentFrame);

                        zScreenOffset = INSERTIONPT_Z_OFFSET;
                        break;

                    case ActionPointType.Removal:
                        newPoint = new RemovalCircle(
                            new ModelPoint(support.SupportOriginXCoordinate, 0, supportEdgeZCoordinate),
                            orientation,
                            parentFrame);

                        zScreenOffset = REMOVALPT_Z_OFFSET;
                        break;

                    default:
                        return;
                }
            
            // STEP 5: Configure insertion point and add to drawing
                // 5a) Set direction of offset
                    if (orientation == ModelAxisDirection.Front)
                        zScreenOffset *= -1;

                // 5b) Apply screen coordinate offset to origin
                    DrawingAxis drawingAxis = _planDrawingController.ToDrawingAxes(ModelAxis.Z);
                    if (drawingAxis == DrawingAxis.X)
                        newPoint.XOffset = zScreenOffset;
                    else if (drawingAxis == DrawingAxis.Y)
                        newPoint.YOffset = zScreenOffset;

                // 5d) Initialise action point
                    //newPoint.PointOrigin2D = origin;
                    newPoint.DrawingLayer = _planDrawingController.DrawingLayers["building"];
                    newPoint.IsActive = true;

                // 5e) Add action point to collection
                    _actionPoints.Add(newPoint);
        }


        private void SetupActionPoints()
        {
            _actionPoints.Clear();

            Building bld = _planDrawingController.Environment.Building;
            if (bld == null) return;


            foreach (var portalFrame in bld.Frames.GetValuesAs<PortalFrame>())
            {
                // Process Front
                    AddActionPoint(portalFrame, portalFrame.FrontSupport);

                // Process Rear
                    AddActionPoint(portalFrame, portalFrame.RearSupport);

                // Process Front Awning Support (if applicable)
                var frontAwningFrame = portalFrame.FrontAwningFrame;
                if (frontAwningFrame != null)
                    AddActionPoint(frontAwningFrame, frontAwningFrame.Support);

                // Process Rear Awning Support (if applicable)
                var rearAwningFrame = portalFrame.RearAwningFrame;
                if (rearAwningFrame != null)
                    AddActionPoint(rearAwningFrame, rearAwningFrame.Support);
            }

            
            _actionPointsSet = true;
        }

        private void ProcessActionPointClick(ActionPoint actionPoint)
        {
            if (!(actionPoint is RemovalCircle) && !(actionPoint is InteriorInsertionArrow))
                return;

            bool removeColumn = (actionPoint is RemovalCircle);

            var frame = actionPoint.LinkedComponent as ISupportedFrame;
            if (frame == null)
            {
                return;
            }

            var command = new RemoveReplaceColumnCommand(
                this.Environment, 
                frame, 
                actionPoint.Orientation, 
                removeColumn)
            {
                ExecuteInBatch = true
            };

            command.Execute();


            if (command.Result.IsSuccess())
            {
                if ((Environment != null) && (Environment.CommandQueue != null))
                {
                    Environment.CommandQueue.AddCommand(command);
                }
            }
            else
            {
                //TODO: add a failure message popup here
            }
        }

        public override void SetCursor(DrawingCanvas canvas, DrawingController controller, DrawingElement elTopHit)
        {
            base.SetCursor(canvas, controller, elTopHit);
        }

        #endregion



    }
}
