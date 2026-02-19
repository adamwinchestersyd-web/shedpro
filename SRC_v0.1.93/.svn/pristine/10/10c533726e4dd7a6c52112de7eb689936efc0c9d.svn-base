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
    public enum AddWallToolSteps
    {
        NONE,
        Step1PlaceWall,
        Step2ConfirmWall,
        Step3AddAnother,
    };

    public class AddWallTool : Tool, INotifyPropertyChanged
    {
        public event System.ComponentModel.PropertyChangedEventHandler PropertyChanged;

        #region Field Declarations

        private const int ROUNDING_DIGIT = 3;
        private const int SNAP_CATCH_OFFSET = 300;
        private const int AXIS_OFFSET = 24;
        private const int MOUSE_MOVE_TOLERANCE = 10;

        private const int WALL_BOUNDARYOFFSET_X = 50;
        private const int WALL_BOUNDARYOFFSET_Y = 10;


        private PlanDrawingController _planDrawingController;
        private DrawingControllerViewInfo _planDrawingControllerViewInfo;

        private FacingDirectionArrowPair _arrowPair;
        private bool _facingDirectionArrowsSet;

        private const string ASSISTANT_TITLE_STR_STEP_1 = "Add Wall: Step 1 of 2";
        private const string ASSISTANT_TITLE_STR_STEP_2 = "Add Wall: Step 2 of 2";

        private const string ASSISTANT_CONTENT_STR_STEP_1 = "Drag the mouse to mark a section of wall to be added. " +
                                                            "Walls can run along the length of the shed or at 90 degrees, across the shed.";
        private const string ASSISTANT_CONTENT_STR_STEP_2 = "Select the arrows to Choose wall facing direction and click Done to create the wall." +
                                                            "Note under certain conditions, only one facing direction is valid for the intended wall.";

        private MarkingRectangle _wallMarkingRect;

        //private DrawingSnapGrid _snapGrid;
        private DrawingAxisSnapOffsets _snapOffsetsXAxis = new DrawingAxisSnapOffsets();
        private DrawingAxisSnapOffsets _snapOffsetsYAxis = new DrawingAxisSnapOffsets();

        private DrawingMouseBoundary _mousePromptBoundary;          //The boundary where the mouse 'prompt' can move within
        private DrawingMouseBoundary _mouseDraggingBoundary;        //The boundary for mouse movement after we initiates drag action to create walls
        private Point _mouseStartPos;
        private Point _mouseCurrPos;
        private Point _mouseEndPos;

        private Object _mouseDownPortalFrame;
        private Object _mouseUpPortalFrame;

        private Object _mouseDownZGridline;
        private Object _mouseUpZGridline;

        private bool _mouseLeftButtonDown = false;

        private WallAddOptions _wallAddOptions;
        private AddWallToolSteps _toolStep;

        //Wall Creation Params
        private MarkingRectangle _markingRectCopy;
        private int _zoomFactor = 1;

        private Gridline _end1GridlineZ = null;
        private Gridline _end2GridlineZ = null;
        private double _end1ZCoord;
        private double _end2ZCoord;
        private PortalFrame _end1PortalFrame;
        private PortalFrame _end2PortalFrame;
        private bool _isEnd1GridlineZOutEdgeGridline = false;
        private bool _isEnd2GridlineZOutEdgeGridline = false;

        private Class _wallType;
        private ModelAxisDirection _wallFaceDir;
        private bool _clickCreateMode;
        private bool _mouseHeldAndDragged;

        #endregion


        #region Constructors

        public AddWallTool()
            : base()
        {
            _icon = System.Windows.Application.Current.Resources["icon_toolbox_walls_addwalltool"] as DrawingImage;
        }

        #endregion


        #region Properties

        public override string Label
        {
            get { return "Add Wall"; }
        }

        public override string Description
        {
            get { return "Allows you to add sections of wall"; }
        }

        public AddWallToolSteps ToolStep
        {
            get
            {
                return _toolStep;
            }
            set
            {
                if (_toolStep == value) 
                    return;

                SetToolStep(value);
            }
        }

        private void SetToolStep(AddWallToolSteps step)
        {
            _toolStep = step;
            OnPropertyChanged("ToolStep");

            // Perform common actions
                // Clear cached data
                _facingDirectionArrowsSet = false;

            // Perform step-specific actions
            switch (_toolStep)
            {
                case AddWallToolSteps.Step1PlaceWall:
                    this.CleanupParams();
                    break;

                case AddWallToolSteps.Step2ConfirmWall:
                    this.RepositionMarkingRect();
                    break;

                case AddWallToolSteps.Step3AddAnother:
                    this.CreateWall();
                    this.ToolStep = AddWallToolSteps.Step1PlaceWall;        // Go back to step 1
                    return;
            }

            // Refresh display
            this.ResetDefaultAssistantContent();
            this.DrawingControllersRefresh();
        }

        private Building Building
        {
            get { return _planDrawingController == null ? null : _planDrawingController.Environment.Building; }
        }

        private Class SideWallClass
        {
            get { return Building.Environment.Classes[SideWall.EntityType.CMF_CLASSID]; }
        }

        private Class EndWallClass
        {
            get { return Building.Environment.Classes[EndWall.EntityType.CMF_CLASSID]; }
        }

        protected void OnPropertyChanged(string name)
        {
            PropertyChangedEventHandler handler = PropertyChanged;
            if (handler != null)
                handler(this, new PropertyChangedEventArgs(name));
        }

        #endregion



        #region Event handling

        public override void OnDimensionsBuilding(BuildingModel.Component component, DimensionBuildEventArgs e)
        {
            // Do nothing
        }

        public override void OnDrawingBuild(DrawingController controller, DrawingCanvas canvas)
        {
            if (!(controller is PlanDrawingController)) 
                return;


            switch(ToolStep)
            {
                case AddWallToolSteps.Step1PlaceWall:
                    InitialiseMousePromptBoundary();
                    InitializeSnapGrid();
                    break;

                case AddWallToolSteps.Step2ConfirmWall:
                    if (_wallType.InheritsFrom(SideWallClass) &&  _isEnd1GridlineZOutEdgeGridline)
                        break;
                        
                    if (!_facingDirectionArrowsSet)
                    {
                        SetupFacingDirectionArrows(controller);
                    }
                    controller.AddDrawingElement(_arrowPair);
                    break;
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
            if (e.Key == Key.Escape)
            {
                //cancel the drag action
                _clickCreateMode = false;
            }
        }

        public override void OnKeyUp(KeyEventArgs e, DrawingCanvas canvas, DrawingController controller)
        {
            if (e.Key == Key.Escape)
            {
                //cancel the drag action
                _clickCreateMode = false;
            }

            if (ToolStep == AddWallToolSteps.Step2ConfirmWall && e.Key == Key.Enter)
                OnToolFinished();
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

            //SetCursor(canvas, controller, elTopHit);

            switch (ToolStep)
            {
                case AddWallToolSteps.Step1PlaceWall:                    
                    double wallThickness = Building.WallThickness * _planDrawingController.DrawingScalingFactor;

                    _mouseCurrPos = _mousePromptBoundary.GetContainedPoint(e.GetPosition(canvas));

                    //STEP 1a: free mouse movement within the building boundary, display wall create prompt
                    if (!_mouseLeftButtonDown && !_clickCreateMode)
                    {
                        _mouseStartPos = _mousePromptBoundary.GetContainedPoint(e.GetPosition(canvas));

                        bool dummyBool;
                        bool ySnapped;
                        _mouseStartPos.X = _snapOffsetsXAxis.GetSnappedCoord(_mouseStartPos.X, out _mouseDownPortalFrame, out dummyBool);
                        _mouseStartPos.Y = _snapOffsetsYAxis.GetSnappedCoord(_mouseStartPos.Y, out _mouseDownZGridline, out dummyBool);

                        _mouseCurrPos.X = _snapOffsetsXAxis.GetSnappedCoord(_mouseCurrPos.X, out _mouseUpPortalFrame, out dummyBool);                        
                        _mouseCurrPos.Y = _snapOffsetsYAxis.GetSnappedCoord(_mouseCurrPos.Y, out _mouseUpZGridline, out ySnapped);

                        _zoomFactor = 1;
                        if (ySnapped)
                            _zoomFactor = 3;
                        else
                        {
                            foreach (EndWall wall in Building.Walls.GetValuesEntitiesAs<EndWall>())
                            {
                                if(wall.PortalFrame == _mouseUpPortalFrame &&
                                   _planDrawingController.ToDrawingPoint(wall.End1HCoordinate, ModelAxis.Z).Y <= _mouseCurrPos.Y &&
                                   _planDrawingController.ToDrawingPoint(wall.End2HCoordinate, ModelAxis.Z).Y >= _mouseCurrPos.Y)
                                    _zoomFactor = 3;
                            }
                        }

                        DrawWallCreatePrompt(controller);
                    }
                    //STEP 1b: we are in drag/ create wall mode
                    else
                    {
                        Building bld = _planDrawingController.Environment.Building;

                        //more restricted mosemovement for when we are in drag/create mode
                        _mouseCurrPos = _mouseDraggingBoundary.GetContainedPoint(_mouseCurrPos);

                        //Determine if we are further away from the origin point in the X or Y axis
                        double xDiff = Math.Abs(_mouseCurrPos.X - _mouseStartPos.X);
                        double yDiff = Math.Abs(_mouseCurrPos.Y - _mouseStartPos.Y);

                        Point pt1 = _mouseStartPos;
                        Point pt2 = new Point();
                        if (xDiff >= yDiff) //sidewall
                            _mouseCurrPos.Y = _mouseStartPos.Y;
                        else //endwall
                            _mouseCurrPos.X = _mouseStartPos.X;

                        //Snap mouse to the nearest snap point
                        bool dummyBool;
                        _mouseCurrPos.X = _snapOffsetsXAxis.GetSnappedCoord(_mouseCurrPos.X, out _mouseUpPortalFrame, out dummyBool);
                        _mouseCurrPos.Y = _snapOffsetsYAxis.GetSnappedCoord(_mouseCurrPos.Y, out _mouseUpZGridline, out dummyBool);

                        if (Math.Abs(_mouseStartPos.X - _mouseCurrPos.X) > MOUSE_MOVE_TOLERANCE || Math.Abs(_mouseStartPos.Y - _mouseCurrPos.Y) > MOUSE_MOVE_TOLERANCE)
                        {
                            if (_mouseLeftButtonDown == true && _mouseStartPos != _mouseCurrPos)
                                _mouseHeldAndDragged = true;

                            if (xDiff >= yDiff) //make this a sidewall
                            {
                                pt1.Y = _mouseStartPos.Y - wallThickness / 2;
                                pt2.X = _mouseCurrPos.X;
                                pt2.Y = _mouseStartPos.Y + wallThickness / 2;
                            }
                            else //Make this an endwall
                            {
                                pt1.X = _mouseStartPos.X - wallThickness / 2;
                                pt2.X = pt1.X + wallThickness;
                                pt2.Y = _mouseCurrPos.Y;
                            }

                            //Set the marking rect
                            if (_wallMarkingRect == null)
                                _wallMarkingRect = new SelectionRectangle(controller);

                            Point corner1 = new Point(Math.Min(pt1.X, pt2.X), Math.Min(pt1.Y, pt2.Y));
                            Point corner2 = new Point(Math.Max(pt1.X, pt2.X), Math.Max(pt1.Y, pt2.Y));
                            _wallMarkingRect.Corner1 = corner1;
                            _wallMarkingRect.Corner2 = corner2;
                        }
                        else
                        {
                            DrawWallCreatePrompt(controller);
                        }                        
                    }
                    
                    break;

                case AddWallToolSteps.Step2ConfirmWall:
                    break;
            }
        }

        private void DrawWallCreatePrompt(DrawingController controller)
        {
            if (controller is OrthographicDrawingController)
                return;

            double wallThickness = Building.WallThickness * _planDrawingController.DrawingScalingFactor;

            var pt1 = new Point(_mouseStartPos.X - (wallThickness / 2) * _zoomFactor, _mouseStartPos.Y - (wallThickness / 2) * _zoomFactor);
            var pt2 = new Point(_mouseStartPos.X + (wallThickness / 2) * _zoomFactor, _mouseStartPos.Y + (wallThickness / 2) * _zoomFactor);

            //Set the marking rect as "prompt"
            if (_wallMarkingRect == null)
                _wallMarkingRect = new SelectionRectangle(controller);

            var corner1 = new Point(Math.Min(pt1.X, pt2.X), Math.Min(pt1.Y, pt2.Y));
            var corner2 = new Point(Math.Max(pt1.X, pt2.X), Math.Max(pt1.Y, pt2.Y));
            _wallMarkingRect.Corner1 = corner1;
            _wallMarkingRect.Corner2 = corner2;
        }

        public override void OnMouseDown(MouseButtonEventArgs e, DrawingCanvas canvas, DrawingController controller, DrawingElement elTopHit)
        {
            if (controller is OrthographicDrawingController)
                return;

            if (e.ChangedButton == MouseButton.Left)
            {
                switch (ToolStep)
                {
                    case AddWallToolSteps.Step1PlaceWall:
                        _mouseHeldAndDragged = false;

                        if (_clickCreateMode)
                            return;
                            
                        _mouseLeftButtonDown = true;

                        InitializeMouseDraggingBoundary(_mouseStartPos);


                        break;

                    case AddWallToolSteps.Step2ConfirmWall:
                        break;
                }
            }
        }

        public override void OnMouseUp(MouseButtonEventArgs e, DrawingCanvas canvas, DrawingController controller, DrawingElement elTopHit)
        {      
            if (controller is OrthographicDrawingController)
                return;

            if (e.ChangedButton == MouseButton.Left)
            {
                _mouseLeftButtonDown = false;

                switch (ToolStep)
                {
                    case AddWallToolSteps.Step1PlaceWall:

                        _mouseEndPos = e.GetPosition(canvas);

                        if (_mouseStartPos == _mouseCurrPos)
                        {
                            if (_clickCreateMode || _mouseHeldAndDragged)
                                _clickCreateMode = false;
                            else
                                _clickCreateMode = true;

                            return;
                        }

                        if (_wallMarkingRect != null)
                        {
                            Building bld = _planDrawingController.Environment.Building;
                            double wallThickness = bld.WallThickness * _planDrawingController.DrawingScalingFactor;

                            if (_wallMarkingRect.Rectangle.Left != _wallMarkingRect.Rectangle.Right &&
                                _wallMarkingRect.Rectangle.Top != _wallMarkingRect.Rectangle.Bottom &&
                                Math.Round(_wallMarkingRect.Rectangle.Right - _wallMarkingRect.Rectangle.Left,
                                            ROUNDING_DIGIT) >= Math.Round(wallThickness, ROUNDING_DIGIT) &&
                                Math.Round(_wallMarkingRect.Rectangle.Bottom - _wallMarkingRect.Rectangle.Top,
                                            ROUNDING_DIGIT) >= Math.Round(wallThickness, ROUNDING_DIGIT))
                            {
                                _markingRectCopy = new MarkingRectangle(controller, DrawingElementState.UNDEFINED,
                                                                        true);
                                _markingRectCopy.Corner1 = _wallMarkingRect.Corner1;
                                _markingRectCopy.Corner2 = _wallMarkingRect.Corner2;
                                InitializeWallCreationParams(_markingRectCopy);

                                this.ToolStep = AddWallToolSteps.Step2ConfirmWall;
                            }
                            else
                                CleanupParams();
                        }

                        _clickCreateMode = false;
                        break;

                    case AddWallToolSteps.Step2ConfirmWall:
                        if (elTopHit is FacingDirectionArrowPair)
                        {
                            FacingDirectionArrowPair arrows = elTopHit as FacingDirectionArrowPair;
                            ProcessFacingDirectionArrowsClick(arrows);
                        }
                        break;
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
                    throw new Exception("AddWallTool: _planDrawingController not avaliable!");

            // STEP 2: Initialise members
                if (_wallAddOptions == null)
                    _wallAddOptions = new WallAddOptions(this);

            // STEP 2: Set tool state & refresh drawing controllers
                this.SetToolStep(AddWallToolSteps.Step1PlaceWall);
        }

        public override void OnToolDeactivated()
        {
            if (this.ToolStep == AddWallToolSteps.Step2ConfirmWall)
            {
                CreateWall();
            }

            this.CleanupParams();
            this.RaiseAssistantContentSet(null);

            this.RaiseToolFinished(new ToolFinishedArgs(null, null, ToolTerminatingMode.Deactivated));
        }

        #endregion



        #region Helper methods

        public override void ResetDefaultAssistantContent()
        {
            AssistantContent content = null;

            switch (ToolStep)
            {
                case AddWallToolSteps.Step1PlaceWall:
                    content = new AssistantContent(
                    ASSISTANT_TITLE_STR_STEP_1,
                    ASSISTANT_CONTENT_STR_STEP_1,
                    _wallAddOptions,
                    AssistantContentStyle.Normal,
                    true
                    );
                    break;

                case AddWallToolSteps.Step2ConfirmWall:
                     content = new AssistantContent(
                    ASSISTANT_TITLE_STR_STEP_2,
                    ASSISTANT_CONTENT_STR_STEP_2,
                    _wallAddOptions,
                    AssistantContentStyle.Normal,
                    true
                    );
                    break;

                default:
                    throw new Exception("invalid AddAwningToolSteps.");
            }

            this.RaiseAssistantContentSet(content, AssistantContentPriority.Required);
        }

        private void ProcessFacingDirectionArrowsClick(FacingDirectionArrowPair arrows)
        {
            if (_wallType.InheritsFrom(EndWallClass))
            {
                if (arrows.Arrow1Highlighted)
                    _wallFaceDir = ModelAxisDirection.Left;
                else if (arrows.Arrow2Highlighted)
                    _wallFaceDir = ModelAxisDirection.Right;
            }
            else if (_wallType.InheritsFrom(SideWallClass))
            {
                if (arrows.Arrow1Highlighted)
                {
                    _end1ZCoord = _end2ZCoord = _planDrawingController.ToModelPoint(new Point(0, _markingRectCopy.Rectangle.Top)).Z;
                    _wallFaceDir = ModelAxisDirection.Rear;
                }
                else if (arrows.Arrow2Highlighted)
                {
                    _end1ZCoord = _end2ZCoord = _planDrawingController.ToModelPoint(new Point(0, _markingRectCopy.Rectangle.Bottom)).Z;
                    _wallFaceDir = ModelAxisDirection.Front;
                }
            }

            RepositionMarkingRect(); 
        }

        private void RepositionMarkingRect()
        {
            Point corner1 = _markingRectCopy.Corner1;
            Point corner2 = _markingRectCopy.Corner2;

            if (_wallType.InheritsFrom(EndWallClass))
            {
                double xoffset = ((Building.WallThickness + Building.FramingProfileBreadth) / 2) * _planDrawingController.DrawingScalingFactor;
                switch (_wallFaceDir)
                {
                    case ModelAxisDirection.Left:
                        corner1.X -= xoffset;
                        corner2.X -= xoffset;                        
                        break;

                    case ModelAxisDirection.Right:
                        corner1.X += xoffset;
                        corner2.X += xoffset;
                        break;
                }
            }
            else if (_wallType.InheritsFrom(SideWallClass))
            {
                double yoffset = 0;
                if (_end1GridlineZ != null)
                {
                    if (_isEnd1GridlineZOutEdgeGridline || _end1GridlineZ.PrimaryWallDirection == ModelAxisDirection.NONE)
                    {
                        yoffset = -((Building.WallThickness / 2) * _planDrawingController.DrawingScalingFactor);                        
                    }
                    else
                    {
                        if (_end1GridlineZ.PrimaryWallDirection != _wallFaceDir)
                            yoffset = (Building.MullionProfileDepth + 2 * Building.WallThickness - (Building.WallThickness / 2)) * _planDrawingController.DrawingScalingFactor;
                        else
                            yoffset = -((Building.WallThickness / 2) * _planDrawingController.DrawingScalingFactor);
                    }
                }

                switch (_wallFaceDir)
                {
                    case ModelAxisDirection.Rear:
                        corner1.Y -= yoffset;
                        corner2.Y -= yoffset;
                        break;

                    case ModelAxisDirection.Front:
                        corner1.Y += yoffset;
                        corner2.Y += yoffset;
                        break;
                }                
            }           

            _wallMarkingRect.Corner1 = corner1;
            _wallMarkingRect.Corner2 = corner2;
        }

        private void SetupFacingDirectionArrows(DrawingController controller)
        {
            DrawingLayer layer = _planDrawingController.DrawingLayers["walls"];
            DrawingAxis orientationAxis = DrawingAxis.X;
            if (_wallType.InheritsFrom(SideWallClass))
                orientationAxis = DrawingAxis.X;
            else if (_wallType.InheritsFrom(EndWallClass))
                orientationAxis = DrawingAxis.Y;

            double xPos = controller.ToModelPoint(new Point(_markingRectCopy.Corner1.X + (_markingRectCopy.Corner2.X - _markingRectCopy.Corner1.X)/2, 0)).X;
            double zPos = controller.ToModelPoint(new Point(0, _markingRectCopy.Corner1.Y + (_markingRectCopy.Corner2.Y - _markingRectCopy.Corner1.Y)/2)).Z;

            _arrowPair = new FacingDirectionArrowPair(new ModelPoint(xPos, 0, zPos), orientationAxis);

            _arrowPair.PointOrigin2D = controller.ToDrawingPoint(_arrowPair.PointOrigin);
            _arrowPair.AxisOffset2D = AXIS_OFFSET;
            _arrowPair.DrawingLayer = layer;

            if (_wallFaceDir == ModelAxisDirection.Left || _wallFaceDir == ModelAxisDirection.Rear)
                _arrowPair.Arrow1Highlighted = true;
            else if (_wallFaceDir == ModelAxisDirection.Right || _wallFaceDir == ModelAxisDirection.Front)
                _arrowPair.Arrow2Highlighted = true;

            _facingDirectionArrowsSet = true;
        }


        public override void SetCursor(DrawingCanvas canvas, DrawingController controller, DrawingElement elTopHit)
        {
            switch (ToolStep)
            {
                case AddWallToolSteps.Step1PlaceWall:
                   canvas.Cursor = Cursors.Cross;
                    break;

                case AddWallToolSteps.Step2ConfirmWall:
                    canvas.Cursor = Cursors.Arrow;
                    break;
            }
        }

        private void InitialiseMousePromptBoundary()
        {
            if (_planDrawingController == null)
                return;

            Building bld = _planDrawingController.Environment.Building;

            _mousePromptBoundary = new DrawingMouseBoundary();
            Rect mainBldRect = new Rect(new Point(_planDrawingController.ToDrawingPoint(new ModelPoint(((PortalFrame)bld.Frames[0]).LeftXCoordinate, 0, 0)).X,
                                                              _planDrawingController.ToDrawingPoint(new ModelPoint(0.0, 0.0, bld.Width / -2)).Y),
                                                    new Point(_planDrawingController.ToDrawingPoint(new ModelPoint(((PortalFrame)bld.Frames[bld.Frames.Count - 1]).RightXCoordinate, 0, 0)).X,
                                                              _planDrawingController.ToDrawingPoint(new ModelPoint(0.0, 0.0, bld.Width / 2)).Y));
            _mousePromptBoundary.AddBoundaryRect(mainBldRect);

            foreach (Awning awning in bld.Awnings.GetValuesEntitiesAs<Awning>())
            {
                double left = _planDrawingController.ToDrawingPoint(new ModelPoint(awning.LeftBoundingPortalFrame.CenterXCoordinate, 0, 0)).X;
                double right = _planDrawingController.ToDrawingPoint(new ModelPoint(awning.RightBoundingPortalFrame.CenterXCoordinate, 0, 0)).X;
                double inner = _planDrawingController.ToDrawingPoint(new ModelPoint(0.0, 0.0, awning.InnerZCoordinate)).Y;
                double outer = _planDrawingController.ToDrawingPoint(new ModelPoint(0.0, 0.0, awning.OuterZCoordinate)).Y;
                double top = Math.Min(inner, outer);
                double bottom = Math.Max(inner, outer);

                var awningRect = new Rect(new Point(left, top), new Point(right, bottom));
                _mousePromptBoundary.AddBoundaryRect(awningRect);
            }
        }


        private void updateWallBoundaryForCoordinate(Point mousePos, Wall wall, ref double minLimitX, ref double maxLimitX, ref double minLimitY, ref double maxLimitY)
        {
            if (!wall.IsUserRelocatable)
                return;

            double wallEnd1Coord = double.NaN;
            double wallEnd2Coord = double.NaN;
            double coordinate = double.NaN;
            double min = double.NaN;
            double max = double.NaN;

            if (wall.Axis == ModelAxis.X)
            {
                if(_mouseDownZGridline != wall.AxisGridline) return;

                min = minLimitX;
                max = maxLimitX;
                coordinate = mousePos.X;
                wallEnd1Coord = _planDrawingController.ToDrawingPoint(new ModelPoint(wall.End1Gridline.Coordinate, 0, 0)).X;
                wallEnd2Coord = _planDrawingController.ToDrawingPoint(new ModelPoint(wall.End2Gridline.Coordinate, 0, 0)).X;
            }
            else if (wall.Axis == ModelAxis.Z)
            {
                if (_mouseDownPortalFrame != ((EndWall)wall).PortalFrame) return;

                min = minLimitY;
                max = maxLimitY;
                coordinate = mousePos.Y;
                wallEnd1Coord = _planDrawingController.ToDrawingPoint(new ModelPoint(0.0, 0.0, wall.End1Gridline.Coordinate)).Y;
                wallEnd2Coord = _planDrawingController.ToDrawingPoint(new ModelPoint(0.0, 0.0, wall.End2Gridline.Coordinate)).Y;
            }


            if (wallEnd1Coord < coordinate && wallEnd2Coord > coordinate) //Special case, mouse is inside an existing side wall
            {
                //clamp the axis movement completely! 
                //Or just return here...
                min = coordinate;
                max = coordinate;
            }
            else if (wallEnd1Coord == coordinate && wallEnd2Coord > coordinate)
            {
                //clamp the axis max only
                max = coordinate;
            }
            else if (wallEnd2Coord == coordinate && wallEnd1Coord < coordinate)
            {
                //clamp the axis min only
                min = coordinate;
            }
            else if (wallEnd2Coord < coordinate) //To the left of the mouse pos
            {
                if (wallEnd2Coord > min)
                    min = wallEnd2Coord;
            }
            else if (wallEnd1Coord > coordinate) //To the right of the mouse pos
            {
                if (wallEnd1Coord < max)
                    max = wallEnd1Coord;
            }

            if (wall.Axis == ModelAxis.X)
            {
                minLimitX = min;
                maxLimitX = max;
            }
            else if (wall.Axis == ModelAxis.Z)
            {
                minLimitY = min;
                maxLimitY = max;
            }
        }


        private void InitializeMouseDraggingBoundary(Point mouseDownPos)
        {
            Building bld = _planDrawingController.Environment.Building;

            double leftLimit = _mousePromptBoundary.GetBoundaryPointLeftFrom(mouseDownPos).X;
            double rightLimit = _mousePromptBoundary.GetBoundaryPointRightFrom(mouseDownPos).X;
            double topLimit = _mousePromptBoundary.GetBoundaryPointUpFrom(mouseDownPos).Y;
            double bottomLimit = _mousePromptBoundary.GetBoundaryPointDownFrom(mouseDownPos).Y;

            foreach (Wall wall in bld.Walls.GetValuesEntitiesAs<Wall>())
                updateWallBoundaryForCoordinate(mouseDownPos, wall, ref leftLimit, ref rightLimit, ref topLimit, ref bottomLimit);

            
            Rect leftRect = new Rect(new Point(leftLimit, mouseDownPos.Y), mouseDownPos);            
            Rect rightRect = new Rect(new Point(rightLimit, mouseDownPos.Y), mouseDownPos);
            Rect upRect = new Rect(new Point(mouseDownPos.X, topLimit), mouseDownPos);
            Rect downRect = new Rect(new Point(mouseDownPos.X, bottomLimit), mouseDownPos);

            _mouseDraggingBoundary = new DrawingMouseBoundary();
            _mouseDraggingBoundary.AddBoundaryRect(leftRect);
            _mouseDraggingBoundary.AddBoundaryRect(rightRect);            
            _mouseDraggingBoundary.AddBoundaryRect(upRect);            
            _mouseDraggingBoundary.AddBoundaryRect(downRect);

        }

        private void InitializeSnapGrid()
        {
            if (_planDrawingController == null)
                return;

            Building bld = _planDrawingController.Environment.Building;

            //X Axis
            Dictionary<Double, Object> portalFrameXPositions = new Dictionary<double, Object>();
            foreach (PortalFrame frame in bld.Frames.GetValuesEntitiesAs<PortalFrame>())
                portalFrameXPositions.Add(_planDrawingController.ToDrawingPoint(new ModelPoint(frame.CenterXCoordinate, 0, 0)).X, frame);

            _snapOffsetsXAxis.GenerateSnappingPoints(portalFrameXPositions, WALL_BOUNDARYOFFSET_X, _planDrawingController, SnappingMode.CenterlinePriority);

            //Z Axis
            Dictionary<Double, Object> gridlineZPositions = new Dictionary<double, Object>();
            foreach (Gridline zGridline in bld.Grid.GridlinesZ.GetValuesEntitiesAs<Gridline>())
                gridlineZPositions.Add(_planDrawingController.ToDrawingPoint(new ModelPoint(0.0, 0.0, zGridline.Coordinate)).Y, zGridline);
  
            _snapOffsetsYAxis.GenerateSnappingPoints(gridlineZPositions, SNAP_CATCH_OFFSET, _planDrawingController, SnappingMode.TolerancePriority);            
        }


        private void InitializeWallCreationParams(MarkingRectangle markingRect)
        {
            Building bld = _planDrawingController.Environment.Building;

            Gridline mouseDownZGridline = _mouseDownZGridline as Gridline;
            Gridline mouseUpZGridline = _mouseUpZGridline as Gridline;
            PortalFrame mouseDownPortalFrame = _mouseDownPortalFrame as PortalFrame;
            PortalFrame mouseUpPortalFrame = _mouseUpPortalFrame as PortalFrame;

            _end1GridlineZ = null;
            _end2GridlineZ = null;

            // STEP 1: Make sure we were snapped to portal frame(s)
            if (mouseDownPortalFrame == null)
                throw new Exception("Can not get valid reference to mouseDownPortalFrame.");
            if (mouseUpPortalFrame == null)
                throw new Exception("Can not get valid reference to mouseUpPortalFrame.");

            // STEP 2: Analyse the marking rect and set up command params              
            if (mouseDownPortalFrame == mouseUpPortalFrame) //Endwall
            {
                //Mark the wall type to create
                _wallType = EndWallClass;

                _end1PortalFrame = _end2PortalFrame = mouseDownPortalFrame;

                //TODO: Not fully working?
                _end1ZCoord = _planDrawingController.ToModelPoint(new Point(0, _markingRectCopy.Rectangle.Top)).Z;
                _end2ZCoord = _planDrawingController.ToModelPoint(new Point(0, _markingRectCopy.Rectangle.Bottom)).Z;

                //Make sure end1 coordinate is always smaller than end2 coord.
                if (_mouseEndPos.Y > _mouseStartPos.Y)
                {
                    _end1GridlineZ = mouseDownZGridline;
                    _end2GridlineZ = mouseUpZGridline;
                }
                else
                {
                    _end1GridlineZ = mouseUpZGridline;
                    _end2GridlineZ = mouseDownZGridline;                    
                }
                
                _isEnd1GridlineZOutEdgeGridline = Building.IsGridlineZOuterEdgeGridline(_end1GridlineZ);
                _isEnd2GridlineZOutEdgeGridline = Building.IsGridlineZOuterEdgeGridline(_end2GridlineZ);

                //Set the default facing direction                    
                if (mouseDownPortalFrame.Index == 0)
                    _wallFaceDir = ModelAxisDirection.Left;
                else
                    _wallFaceDir = ModelAxisDirection.Right;
                
            }
            else //Sidewall
            {
                //Mark the wall type to create
                _wallType = SideWallClass;

                _end1GridlineZ = _end2GridlineZ = mouseDownZGridline;
                _isEnd1GridlineZOutEdgeGridline = _isEnd2GridlineZOutEdgeGridline = Building.IsGridlineZOuterEdgeGridline(_end1GridlineZ);

                //Make sure end1 coordinate is always smaller than end2 coord.
                if (mouseDownPortalFrame.Index < mouseUpPortalFrame.Index)
                {                   
                    _end1PortalFrame = mouseDownPortalFrame;
                    _end2PortalFrame = mouseUpPortalFrame;
                }
                else
                {              
                    _end1PortalFrame = mouseUpPortalFrame;
                    _end2PortalFrame = mouseDownPortalFrame;
                }

                //Set the default facing direction                
                if (markingRect.Rectangle.Bottom >= _planDrawingController.ToDrawingPoint(new ModelPoint(0.0, 0.0, 0.0)).Y)
                {
                    _wallFaceDir = ModelAxisDirection.Front;
                    _end1ZCoord = _end2ZCoord = _planDrawingController.ToModelPoint(new Point(0, _markingRectCopy.Rectangle.Bottom)).Z;
                }
                else
                {
                    _wallFaceDir = ModelAxisDirection.Rear;
                    _end1ZCoord = _end2ZCoord = _planDrawingController.ToModelPoint(new Point(0, _markingRectCopy.Rectangle.Top)).Z;
                }
            }
        }

        private void CleanupParams()
        {
            if (_wallMarkingRect != null)
            {
                _wallMarkingRect.DrawingController.RemovePersistentElement(_wallMarkingRect);
                _wallMarkingRect.DrawingController = null;
                _wallMarkingRect = null;
            }

            if (_markingRectCopy != null)
            {
                _markingRectCopy.DrawingController.RemovePersistentElement(_markingRectCopy);
                _markingRectCopy.DrawingController = null;
                _markingRectCopy = null;
            } 

            _mouseDownPortalFrame = null;
            _mouseUpPortalFrame = null;
            _mouseDownZGridline = null;
            _mouseUpZGridline = null;
        }


        public void CreateWall()
        {
            Domain domain = Building.Environment.Root;
            PropertySetArgs propSetArgs = PropertySetArgs.UserSpecifiedValue;// PropertySetArgs.SystemSpecifiedValue | PropertySetArgs.BypassValidation;
            WallCreateSequenceCommand command = new WallCreateSequenceCommand("Create a new wall",
                                                                              "Create a new wall via wall tool",
                                                                              Building,
                                                                              _end1PortalFrame,
                                                                              _end2PortalFrame,
                                                                              _end1GridlineZ == null ? null : _end1GridlineZ.Name,
                                                                              _end2GridlineZ == null ? null : _end2GridlineZ.Name,
                                                                              _end1ZCoord,
                                                                              _end2ZCoord,
                                                                              _wallType,
                                                                              _wallFaceDir,
                                                                              WallAlignment.UNSPECIFIED,
                                                                              propSetArgs);

            command.Environment = this.Environment;
            command.ExecuteInBatch = true;
            command.Execute();

            if ((command.Result & OperationResult.Success) == OperationResult.Success)
            {
                if ((Environment != null) && (Environment.CommandQueue != null))
                    Environment.CommandQueue.AddCommand(command);
            }
            else
            {
                //TODO: add a failure message popup here
                MessageBox.Show(
                    "The wall create command failed to complete. The following erorr(s) were encountered:\r\n" + command.ResultMessages.ToString(false, true, true),
                    "Command Failed"
                );
            }
        }

        #endregion

    }
}
