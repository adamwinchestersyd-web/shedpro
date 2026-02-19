using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;

using System.Windows.Input;
using System.Windows.Controls;
using System.Windows;
using System.Windows.Media;
using ForeSite.UI;
using Resolv.CMF;
using Resolv.CMF.Commanding;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using ForeSite.Designer.Commanding;
using ForeSite.Designer.Drawing;
using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.ViewModel;
using ForeSite.Designer.Dimensioning;
using ForeSite.Presentation.Controls.AssistantOptions;


namespace ForeSite.Designer.Tools
{

    public class AddRemoveFloorSectionTool : Tool, INotifyPropertyChanged
    {
        public event System.ComponentModel.PropertyChangedEventHandler PropertyChanged;

        enum FloorSectionActionPointType
        {
            NONE,
            InsertionPoint,
            RemovalPoint
        };

        #region Field Declarations

        private PlanDrawingController _planDrawingController;       

        private List<ActionPoint> _actionPoints = new List<ActionPoint>();
        private bool _actionPointsSet;

        private List<FloorSection> _dummyFloors = new List<FloorSection>();
        private List<MarkingRectangle> _dummyFloorMarkingRects = new List<MarkingRectangle>();

        private int _floorSectionHeight;

        private AddRemoveFloorSectionOptions _floorSectionOptions;

        private const string ASSISTANT_TITLE_STR = "Insert Floor Section";
        private const string ASSISTANT_CONTENT_STR = "Add sections of floor by clicking the (+) icons across the building plan." +
                                                     "You can remove exsisting floor sections by click the (X) icons.";

       // private int _commandQueueCounter;

        Point _mouseCurrentPos;

        #endregion


        #region Properties

        public override string Label
        {
            get { return "Add / Remove Floor"; }
        }

        public override string Description
        {
            get { return "Allows you to add and remove sections of floor"; }
        }


        public int FloorSectionHeight
        {
            get { return _floorSectionHeight; }
            set
            {
                if (value == _floorSectionHeight)
                    return;

                    _floorSectionHeight = value;

                OnPropertyChanged("FloorSectionHeight");
            }
        }

        protected void OnPropertyChanged(string name)
        {
            System.ComponentModel.PropertyChangedEventHandler handler = PropertyChanged;
            if (handler != null)
                handler(this, new PropertyChangedEventArgs(name));
        }

        #endregion



        #region constructor

        public AddRemoveFloorSectionTool()
            : base()
        {
            _icon = App.Current.Resources["icon_toolbox_floor_removereplacefloortool"] as DrawingImage;
            //_overrideElementCursor = true;
        }

        #endregion



        #region Event handling

        public override void OnDimensionsBuilding(BuildingModel.Component component, DimensionBuildEventArgs e)
        {
            // Do nothing
        }

        public override void OnDrawingBuild(DrawingController controller, DrawingCanvas canvas)
        {
            if (controller.GetType() != typeof (PlanDrawingController)) return;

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

        public override void OnDrawingElementAdd(DrawingElement element, DrawingCanvas canvas, DrawingController controller, ref bool cancelAdd)
        {
            // Do nothing
        }

        public override void OnOperationCancelled(DrawingCanvas canvas, DrawingController controller)
        {
            // Do nothing
        }

        public override void OnGotFocus(RoutedEventArgs e, DrawingCanvas canvas, DrawingController controller)
        {
            // Do nothing
        }

        public override void OnKeyDown(KeyEventArgs e, DrawingCanvas canvas, DrawingController controller)
        {
            // Do nothing
        }

        public override void OnKeyUp(KeyEventArgs e, DrawingCanvas canvas, DrawingController controller)
        {
            // Do nothing
        }

        public override void OnLostFocus(RoutedEventArgs e, DrawingCanvas canvas, DrawingController controller)
        {
            // Do nothing
        }

        public override void OnMouseEnter(MouseEventArgs e, DrawingCanvas canvas, DrawingController controller, DrawingElement elTopHit)
        {
            // Do nothing
        }

        public override void OnMouseLeave(MouseEventArgs e, DrawingCanvas canvas, DrawingController controller, DrawingElement elTopHit)
        {
            // Do nothing
        }

        public override void OnMouseMove(MouseEventArgs e, DrawingCanvas canvas, DrawingController controller, DrawingElement elTopHit)
        {
            if (controller is OrthographicDrawingController)
                return;
        }

        public override void OnMouseDown(MouseButtonEventArgs e, DrawingCanvas canvas, DrawingController controller, DrawingElement elTopHit)
        {
            if (controller is OrthographicDrawingController)
                return;  
        }

        public override void OnMouseUp(MouseButtonEventArgs e, DrawingCanvas canvas, DrawingController controller, DrawingElement elTopHit)
        {
            if (controller is OrthographicDrawingController)
                return;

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
            // STEP 1: store view controllers      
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
                    throw new Exception("AddRemoveFloorSectionTool: _planDrawingController not avaliable!");

                Building bld = _planDrawingController.Environment.Building;
                //if (bld != null)
                //    _planDrawingController.Environment.EntityPropertyChanged += HandleEntityPropertyChanged;

            // STEP 2: Set upassistant option and default assistant content
            // 1a) Init values for databinding
                FloorSectionHeight = 0;

            // 1b) Hook up the assistant option panel
                if (_floorSectionOptions == null)
                    _floorSectionOptions = new AddRemoveFloorSectionOptions(this);

            // 1b) Set content
                ResetDefaultAssistantContent();

            // STEP 3: Set up the insertion points              
                _actionPointsSet = false;
                DrawingControllersRefresh();   
        }

        public override void OnToolDeactivated()
        {
            ClearMarkingRectangles();
            RaiseAssistantContentSet(null);

            RaiseToolFinished(new ToolFinishedArgs(null, null, ToolTerminatingMode.Deactivated));
        }
                       
        public override void OnToolFinished()
        {
            ClearMarkingRectangles();
            RaiseToolFinished(new ToolFinishedArgs(null, null, ToolTerminatingMode.Finished));
        }

        #endregion


        public override void ResetDefaultAssistantContent()
        {
            AssistantContent content = new AssistantContent(
                    ASSISTANT_TITLE_STR, ASSISTANT_CONTENT_STR, _floorSectionOptions, AssistantContentStyle.Normal, true);
            
            this.RaiseAssistantContentSet(content, AssistantContentPriority.Required);
        }



        #region Helper methods


        private void AddActionPointToList(ForeSite.Designer.BuildingModel.Component floor, FloorSectionActionPointType actionPointType)
        {
            ActionPoint newPoint = null;
            DrawingLayer layer = _planDrawingController.DrawingLayers["floor"];

            double x = 0;
            double z = 0;
            x = ((SectionComponent)floor).LeftAnchorXCoordinate + (((SectionComponent)floor).RightAnchorXCoordinate - ((SectionComponent)floor).LeftAnchorXCoordinate) / 2;
            z = ((SectionComponent)floor).RearAnchorZCoordinate + (((SectionComponent)floor).FrontAnchorZCoordinate - ((SectionComponent)floor).RearAnchorZCoordinate) / 2;

            switch (actionPointType)
            {
                case FloorSectionActionPointType.InsertionPoint:
                    newPoint = new InsertionCircle(
                        new ModelPoint(x, 0, z),
                        ModelAxisDirection.ALL,
                        floor);
                    break;

                case FloorSectionActionPointType.RemovalPoint:
                    newPoint = new RemovalCircle(
                        new ModelPoint(x, 0, z),
                        ModelAxisDirection.ALL,
                        floor);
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

        public void ClearMarkingRectangles()
        {
            if (_dummyFloorMarkingRects.Count == 0)
                return;

            foreach (MarkingRectangle rect in _dummyFloorMarkingRects)
            {
                rect.DrawingController.RemovePersistentElement(rect);
                rect.DrawingController = null;
                //rect = null;
            }
            _dummyFloorMarkingRects.Clear();
        }

        //YingZ: We create a set of 'dummy floors' but do not 'add' them to the building
        //UNTIL the action point is clicked
        private void SetupActionPoints()
        {
            _actionPoints.Clear();
            _dummyFloors.Clear();
            
            ClearMarkingRectangles();
            Building bld = _planDrawingController.Environment.Building;
            DrawingLayer layer = _planDrawingController.DrawingLayers["floor"];


            var regions = bld.GetFloorSectionRegions();
            foreach (var region in regions)
            {
                PopulateDummyFloors(bld, region);
            }


            //List<FloorSection> exsisitingFloors = new List<FloorSection>(); //Copy
            //foreach (FloorSection floor in bld.FloorSections.GetValuesEntitiesAs<FloorSection>())
            //{
            //    exsisitingFloors.Add(floor);
            //}

            //for (int i = 0; i < bld.Frames.Count - 1; i++)
            //{
            //    //TODO: check why the left/right and front/rear anchors and their alignment positioning is reversed???

            //    SectionComponentAnchor leftAnchor = new SectionComponentAnchor((PortalFrame)bld.Frames[i], ModelAxisDirection.Right, 0, false);
            //    SectionComponentAnchor rightAnchor = new SectionComponentAnchor((PortalFrame)bld.Frames[i + 1], ModelAxisDirection.Left, 0, false);

            //    //SectionComponentAnchor frontAnchor = new SectionComponentAnchor(bld, ModelAxisDirection.Front, 0, false);
            //    //SectionComponentAnchor rearAnchor = new SectionComponentAnchor(bld, ModelAxisDirection.Rear, 0, false);
                
            //    SortedList<double, BuildingModel.Component> yAxisAnchors = new SortedList<double, BuildingModel.Component>();

            //    //Building rear and front edge
            //    yAxisAnchors.Add(bld.RearZCoordinate, bld);
            //    yAxisAnchors.Add(bld.FrontZCoordinate, bld);

            //    //Any walls that span past this pair of portalFrame
            //    foreach (Wall wall in bld.Walls.GetValuesEntitiesAs<Wall>())
            //    {
            //        if (wall is SideWall &&
            //            (((SideWall)wall).End1PortalFrame.Index <= i && ((SideWall)wall).End2PortalFrame.Index >= i + 1) &&
            //            (Math.Round(wall.OuterCoordinate, 2) > Math.Round(bld.RearZCoordinate, 2) && Math.Round(wall.OuterCoordinate, 2) < Math.Round(bld.FrontZCoordinate, 2)))
            //        {
            //            yAxisAnchors.Add(wall.OuterCoordinate, wall);
            //        }
            //    }

            //    for (int j = 0; j < yAxisAnchors.Count - 1; j++)
            //    {
            //        var rearAnchor = new SectionComponentAnchor(
            //            yAxisAnchors.Values[j], 
            //            (yAxisAnchors.Values[j] is Building) ? ModelAxisDirection.Rear : ModelAxisDirection.Front, 
            //            0, 
            //            false);
            //        var frontAnchor = new SectionComponentAnchor(
            //            yAxisAnchors.Values[j + 1], 
            //            (yAxisAnchors.Values[j + 1] is Building) ? ModelAxisDirection.Front : ModelAxisDirection.Rear,
            //            0, 
            //            false);

            //        PopulateDummyFloors(bld, exsisitingFloors, leftAnchor, rightAnchor, frontAnchor, rearAnchor);
            //    }
            //}

            ////YingZ: consider combine this loop with the main shed loop for better performance
            //foreach (Awning awning in bld.Awnings.GetValuesEntitiesAs<Awning>()) 
            //{
            //    ModelAxisDirection orientation = awning.Orientation;

            //    for (int i = awning.LeftBoundingPortalFrame.Index; i < awning.RightBoundingPortalFrame.Index; i++)
            //    {
            //        SectionComponentAnchor leftAnchor = new SectionComponentAnchor(((PortalFrame)bld.Frames[i]).GetAwningFrame(orientation), ModelAxisDirection.Right, 0, false);
            //        SectionComponentAnchor rightAnchor = new SectionComponentAnchor(((PortalFrame)bld.Frames[i + 1]).GetAwningFrame(orientation), ModelAxisDirection.Left, 0, false);
            //        //SectionComponentAnchor frontAnchor = new SectionComponentAnchor(awning, ModelAxisDirection.Front, 0, false);
            //        //SectionComponentAnchor rearAnchor = new SectionComponentAnchor(awning, ModelAxisDirection.Rear, 0, false);

            //        //PopulateDummyFloors(bld, exsisitingFloors, leftAnchor, rightAnchor, frontAnchor, rearAnchor);

            //        SortedList<double, ForeSite.Designer.BuildingModel.Component> yAxisAnchors = new SortedList<double, ForeSite.Designer.BuildingModel.Component>();

            //        //Building rear and front edge
            //        yAxisAnchors.Add(awning.RearZCoordinate, awning);
            //        yAxisAnchors.Add(awning.FrontZCoordinate, awning);

            //        //Any walls that span past this pair of portalFrame
            //        foreach (Wall wall in bld.Walls.GetValuesEntitiesAs<Wall>())
            //        {
            //            if (wall is SideWall &&
            //                (((SideWall)wall).End1PortalFrame.Index <= i && ((SideWall)wall).End2PortalFrame.Index >= i + 1) &&
            //                (Math.Round(wall.OuterCoordinate, 2) > Math.Round(awning.RearZCoordinate, 2) && Math.Round(wall.OuterCoordinate, 2) < Math.Round(awning.FrontZCoordinate, 2)))
            //            {
            //                yAxisAnchors.Add(wall.OuterCoordinate, wall);
            //            }
            //        }

            //        for (int j = 0; j < yAxisAnchors.Count - 1; j++)
            //        {
            //            var rearAnchor = new SectionComponentAnchor(
            //                yAxisAnchors.Values[j],
            //                (yAxisAnchors.Values[j] is Awning) ? ModelAxisDirection.Rear : ModelAxisDirection.Front, 
            //                0, 
            //                false
            //            );
            //            var frontAnchor = new SectionComponentAnchor(
            //                yAxisAnchors.Values[j + 1],
            //                (yAxisAnchors.Values[j + 1] is Awning) ? ModelAxisDirection.Front : ModelAxisDirection.Rear,
            //                0, 
            //                false
            //            );

            //            PopulateDummyFloors(bld, exsisitingFloors, leftAnchor, rightAnchor, frontAnchor, rearAnchor);
            //        }
            //    }
            //}
            
            _actionPointsSet = true;
        }

        private void PopulateDummyFloors(Building bld, SectionComponentRegion<FloorSection> region)
        {
            FloorSection[] floorsAtCurrLocation = region.CurrentSectionComponents;

            if (floorsAtCurrLocation != null)
            {
                AddActionPointToList(floorsAtCurrLocation[0], FloorSectionActionPointType.RemovalPoint);

                MarkingRectangle markingRect = new MarkingRectangle(_planDrawingController, DrawingElementState.Selected, false);
                ModelPoint ptRL = floorsAtCurrLocation[0].RearLeftPoint;
                ModelPoint ptFR = floorsAtCurrLocation[0].FrontRightPoint;

                markingRect.Corner1 = new Point(_planDrawingController.ToDrawingPoint(ptRL).X, _planDrawingController.ToDrawingPoint(ptRL).Y);
                markingRect.Corner2 = new Point(_planDrawingController.ToDrawingPoint(ptFR).X, _planDrawingController.ToDrawingPoint(ptFR).Y);
                _dummyFloorMarkingRects.Add(markingRect);
            }
            else
            {
                FloorSection floor = new FloorSection(bld.Environment);
                floor.InitialState = ObjectInitState.New;
                floor.TopYOffset = 0.0; //The real value is to be set when we add the real floor section

                //SectionComponentAnchors anchors = new SectionComponentAnchors(region.Anchors.LeftAnchor, region.Anchors.RightAnchor, region.Anchors.FrontAnchor, region.Anchors.RearAnchor, null, null);
                floor.Anchors = region.Anchors;

                _dummyFloors.Add(floor);
                AddActionPointToList(floor, FloorSectionActionPointType.InsertionPoint);

                MarkingRectangle markingRect = new MarkingRectangle(_planDrawingController, DrawingElementState.MouseOver, false);
                ModelPoint ptRL = floor.RearLeftPoint;
                ModelPoint ptFR = floor.FrontRightPoint;

                markingRect.Corner1 = new Point(_planDrawingController.ToDrawingPoint(ptRL).X, _planDrawingController.ToDrawingPoint(ptRL).Y);
                markingRect.Corner2 = new Point(_planDrawingController.ToDrawingPoint(ptFR).X, _planDrawingController.ToDrawingPoint(ptFR).Y);
                _dummyFloorMarkingRects.Add(markingRect);
            }
        }

        private void ProcessActionPointClick(ActionPoint actionPoint)
        {
            FloorSection floor = actionPoint.LinkedComponent as FloorSection;

            if (actionPoint is InsertionCircle)
                CreateNewFloorSection(floor);
            else if (actionPoint is RemovalCircle)
                RemoveExistingFloorSection(floor);

            _actionPointsSet = false;
            DrawingControllersRefresh();

            
        }

        private void RemoveExistingFloorSection(FloorSection floor)
        {
            Building bld = _planDrawingController.Environment.Building;

            Command command = new FloorSectionRemoveCommand("Remove Floor Section",
                                                            "Remove existing floor section",
                                                             bld,
                                                             floor);

            if (command != null)
            {
                bool startBatchEdit = (Environment != null) ? !Environment.IsBatchEditInProgress : false;

                if (startBatchEdit)
                    Environment.BatchEditBegin();

                command.Execute();

                if ((command.Result & OperationResult.Success) == OperationResult.Success)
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

                // Finish Batch Edit (if we started one)
                if (startBatchEdit)
                    Environment.BatchEditFinish();
            }
        }

        private void CreateNewFloorSection(FloorSection dummyFloor)
        {
            Building bld = _planDrawingController.Environment.Building;

            dummyFloor.TopYOffset = FloorSectionHeight;
            Command command = new FloorSectionCreateCommand("Add Floor Section",
                                                            "Add new floor section",
                                                            bld, 
                                                            dummyFloor);

            if (command != null)
            {
                bool startBatchEdit = (Environment != null) ? !Environment.IsBatchEditInProgress : false;

                if (startBatchEdit)
                    Environment.BatchEditBegin();

                command.Execute();

                if ((command.Result & OperationResult.Success) == OperationResult.Success)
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

                // Finish Batch Edit (if we started one)
                if (startBatchEdit)
                    Environment.BatchEditFinish();
            }
        }

        

        #endregion

    }
}
