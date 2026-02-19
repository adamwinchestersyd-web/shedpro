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
using ForeSite.Designer.WindCode;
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
using Resolv.CMF.UI;


namespace ForeSite.Designer.Tools
{
    public enum AddAwningToolSteps
    {
        NONE,
        Step_1,
        Step_2
    };

    public class AddAwningTool : Tool, ISelectionSource, INotifyPropertyChanged, IDataErrorInfo
    {
        public event System.ComponentModel.PropertyChangedEventHandler PropertyChanged;

        #region Field Declarations

        private const int INSERTIONPT_Z_OFFSET = 50;
        public const int MIN_AWNING_WIDTH = 1000;
        public const int MIN_AWNING_HEIGHT = 1000;

        private List<InteriorInsertionArrow> _insertionPoints = new List<InteriorInsertionArrow>();
        private bool _insertionPointsSet;

        private Type _awningType;
        private int _awningWidth;
        private int _awningHeight;
        private bool _createWalls;
        private bool _removeBuildingSideWalls;
        private bool _createFloor;

        private SelectionRectangle _awningMarkingRect;
        private PlanDrawingController _planDrawingController;
        private DrawingAxisSnapOffsets _snapOffsets = new DrawingAxisSnapOffsets();
        private DrawingMouseBoundary _mouseBoundary;

        //This is the 'work in progress' awning temp created by the tool, it will be removed and real one swapped in 
        //it's place when leaving the awning tool.
        private Awning _dummyAwning; 
        private AwningAddOptions _awningAddOptions;

        private Point _mouseCurrentPos;
        protected Point _mouseDownPosition;
        protected bool _mouseLeftButtonDown;
        protected bool _mouseHeldAndDragged;
        protected bool _clickCreateMode;
        protected InteriorInsertionArrow _mouseDownInsertionPoint;
        protected InteriorInsertionArrow _mouseCurrentInsertionPoint;

        private int _commandQueueCounter;

        protected Dimensioner _dimensioner;
        protected EntitySelection _componentsSelected;

        AddAwningToolSteps _toolStep;
        bool _dummyAwningHasNeighbour;

        #endregion



        #region Properties

        public string DebugLabel
        {
            get { return String.Format("Add Awning Tool \"{0}\"", this.Name); }
        }

        public Type AwningType 
        {
            get { return _awningType; }
            set
            {
                if (_awningType == value) 
                    return;

                _awningType = value;
                _insertionPointsSet = false;
                
                OnPropertyChanged("AwningType");
                if (_awningAddOptions != null)
                    _awningAddOptions.ClearValidationResults();
                DrawingControllersRefresh();

                //Clear the canvas dimming if we haven't already done so;
                this.RefreshCanvasLock();
            }
        }

        public int AwningWidth
        {
            get { return _awningWidth; }
            set
            {
                if (_awningWidth == value) 
                    return;

                if (value < AddAwningTool.MIN_AWNING_WIDTH)
                    AwningWidthInputHasError = true;
                else
                    AwningWidthInputHasError = false;

                //Clear the canvas dimming if we haven't already done so;
                this.RefreshCanvasLock();

                var oldValue = _awningWidth;
                _awningWidth = value;
                if (_dummyAwning != null)
                {
                    Message errorMsg = new Message(MessageType.Warning, "", "");
                    if (PreemptiveAwningValidation(_dummyAwning,
                                                   _awningType,
                                                   _dummyAwning.LeftFrameIndex,
                                                   _dummyAwning.RightFrameIndex,
                                                   value,
                                                   _dummyAwning.RoofApexHeight,
                                                   _dummyAwning.Orientation,
                                                   ref errorMsg) == true)
                    {
                        //TODO: Can we set this via a modified version of the Wdith property? But how do we pass on PropertySetArgs to property setters?
                        _dummyAwning.SetNewOuterGridlineViaLength(value, PropertySetArgs.UserSpecifiedValue | PropertySetArgs.BypassValidation);
                        _dummyAwning.UpdateParentAwningStatus();
                    }
                    else
                    {
                        _awningWidth = oldValue;
                        MessageBox.Show(errorMsg.Title, "Error", MessageBoxButton.OK, MessageBoxImage.Exclamation);
                    }
                }
                OnPropertyChanged("AwningWidth");
                DrawingControllersRefresh();
            }
        } 

        public int AwningHeight
        {
            get { return _awningHeight; }
            set
            {
                if (_awningHeight == value) 
                    return;

                if (value < AddAwningTool.MIN_AWNING_HEIGHT)
                    AwningHeightInputHasError = true;
                else
                    AwningHeightInputHasError = false;

                //Clear the canvas dimming if we haven't already done so;
                this.RefreshCanvasLock();

                var oldValue = _awningHeight;
                _awningHeight = value;
                if (_dummyAwning != null)
                {
                    Message errorMsg = new Message(MessageType.Warning, "", "");
                    if (PreemptiveAwningValidation(_dummyAwning,
                                                   _awningType,
                                                   _dummyAwning.LeftFrameIndex,
                                                   _dummyAwning.RightFrameIndex,
                                                   _dummyAwning.Width,
                                                   value,
                                                   _dummyAwning.Orientation,
                                                   ref errorMsg) == true)
                    {
                        _dummyAwning.SetSimplePropertyValue(BarnAwning.EntityType.PROPNAME_RoofBaseHeight, value, PropertySetArgs.UserSpecifiedValue);
                    }
                    else
                    {
                        _awningHeight = oldValue;
                        MessageBox.Show(errorMsg.Title, "Error", MessageBoxButton.OK, MessageBoxImage.Exclamation);
                    }
                }
                _insertionPointsSet = false;
                OnPropertyChanged("AwningHeight");
                DrawingControllersRefresh();
            }
        }

        private void RefreshCanvasLock()
        {
            // STEP 1: ABORT if we cannot continue (e.g. when tool is still initialising)
                if (this.Environment == null)
                    return;

            // STEP 2: Check state and ABORT on error
                Building building = this.Environment.Building;
                WindCodeSettings windCodeSettings = (building != null && building.Validator != null) ? building.Validator.WindCodeSettings : null;
                if (windCodeSettings == null)
                {
                    this.Environment.RequestDrawingCanvasLock(this, true, "Internal Error. Cannot Initialise Awning Tool");
                    return;
                }

            // STEP 3: Perform Tool State Checks
                // CHECK 1: Are Awnings Allowed by the wind code?
                    if (!windCodeSettings.AwningIsAllowed)
                    {
                        //var windCode = building.WindCode;
                        //message: String.Format("The \"{0}\"wind code does not allow awnings. You can change the wind code via the main building properties.", NamedCMFObject.GetTitleOrName(windCode))

                        this.Environment.RequestDrawingCanvasLock(
                            sender: this,
                            isLocked: true,
                            message: "The current wind code does not allow awnings. You can change the wind code via the main building properties"
                        );

                        return;
                    }


                // CHECK 2: Is the Awning Width Set?
                    if (this.AwningWidth == 0 || this.AwningWidthInputHasError)
                    {
                        this.Environment.RequestDrawingCanvasLock(this, true, "To begin, please specify a width for the new awning in the assistant panel >>");
                        return;
                    }

                // CHECK 3: Is the Awning Height required? If so, is it set?
                    if (
                        (this.AwningType == typeof(BarnAwning))
                        && (this.AwningHeight == 0 || this.AwningHeightInputHasError)
                        )
                    {
                        this.Environment.RequestDrawingCanvasLock(this, true, "Please specify a height for the new barn awning in the assistant panel >>");
                        return;
                    }

            // STEP 4: Clear the canvas dimming if we haven't already done so;
                this.Environment.RequestDrawingCanvasLock(this, false, null);
        }

        public bool AwningWidthInputHasError
        {
            get;
            set;
        }

        public bool AwningHeightInputHasError
        {
            get;
            set;
        }

        public bool CreateWalls
        {
            get { return _createWalls; }
            set
            {
                if (_createWalls != value)
                {
                    _createWalls = value;
                    OnPropertyChanged("CreateWalls");
                    DrawingControllersRefresh();
                }
            }
        }

        public bool RemoveBuildingSideWalls
        {
            get { return _removeBuildingSideWalls; }
            set
            {
                if (_removeBuildingSideWalls != value)
                {
                    _removeBuildingSideWalls = value;
                    OnPropertyChanged("RemoveBuildingSideWalls");
                    DrawingControllersRefresh();
                }
            }
        }

        

        public bool CreateFloor
        {
            get { return _createFloor; }
            set
            {
                if (_createFloor != value)
                {
                    _createFloor = value;
                    OnPropertyChanged("CreateFloor");
                    DrawingControllersRefresh();
                }
            }
        }

        public AddAwningToolSteps ToolStep
        {
            get 
            {
                return _toolStep;
            }
            set
            {
                if (_toolStep != value)
                {
                    _toolStep = value;
                    OnPropertyChanged("ToolStep");
                }
            }
        }

        public bool DummyAwningHasNeighbour
        {
            get
            {
                return _dummyAwningHasNeighbour;
            }
            set
            {
                if (_dummyAwningHasNeighbour != value)
                {
                    _dummyAwningHasNeighbour = value;
                    OnPropertyChanged("DummyAwningHasNeighbour");
                }
            }
        }

        public override string Label
        {
            get { return "Add Awning"; }
        }

        public override string Description
        {
            get { return "Add a single awning to one side of the shed"; }
        }

        protected void OnPropertyChanged(string name)
        {
            System.ComponentModel.PropertyChangedEventHandler handler = PropertyChanged;
            if (handler != null)
                handler(this, new PropertyChangedEventArgs(name));
        }

        #endregion



        #region constructor

        public AddAwningTool()
            : base()
        {
            AwningType = typeof(StandardAwning);
            _icon = App.Current.Resources["icon_toolbox_building_awningtool"] as DrawingImage;
            _dimensioner = new SelectedComponentDimensioner();
            _overrideElementCursor = true;
        }

        #endregion



        protected override void OnEnvironmentChanged(BuildingDesignEnvironment previousEnvironment, BuildingDesignEnvironment environment)
        {
            // STEP 1: Delegate to inherited functionality
                base.OnEnvironmentChanged(previousEnvironment, environment);

            // STEP 2: Initialise Entity Selection based on Environment
                this.Selection = (environment != null) 
                    ? new EntitySelection(environment.Building.Domain) 
                    : null;
        }




        #region IDataErrorInfo Members

        public string Error
        {
            get { throw new NotImplementedException(); }
        }

        public string this[string columnName]
        {
            get
            {
                string result = null;

                switch (columnName)
                {
                    case "AwningWidth":
                        if (AwningWidth < AddAwningTool.MIN_AWNING_WIDTH)
                        {
                            AwningWidthInputHasError = true;
                            result = "Awning Width must be equal or larger than 1000!";
                        }
                        break;

                    case "AwningHeight":
                        if (_awningType == typeof(StandardAwning))
                            AwningHeightInputHasError = false;
                        else if (AwningHeight < AddAwningTool.MIN_AWNING_HEIGHT)
                        {
                            AwningHeightInputHasError = true;
                            result = "Awning Height must be equal or larger than 1000!";
                        }
                        break;

                    default:
                        break;
                }

                return result;
            }
        }

        #endregion



        #region Event handling

        public override void OnDimensionsBuilding(BuildingModel.Component component, DimensionBuildEventArgs e)
        {
            base.OnDimensionsBuilding(component, e);

            if (_dimensioner != null)
                _dimensioner.OnDimensionsBuilding(this.Environment.Building, e);
        }

        public override void OnDrawingBuild(DrawingController controller, DrawingCanvas canvas)
        { 
            //We are only interested in the plan drawing controller
            if (controller.GetType() == typeof(PlanDrawingController))
            {
                if (!_insertionPointsSet)
                {
                    _insertionPoints.Clear();

                    if (AwningType == typeof(BarnAwning))
                    {
                        if (AwningWidth != 0 && AwningHeight != 0)
                            SetupInsertionPoints();
                    }
                    else
                    {
                        if (AwningWidth != 0)
                            SetupInsertionPoints();
                    }
                }

                foreach (InteriorInsertionArrow pt in _insertionPoints)
                {
                    if (pt.IsActive)
                        controller.AddDrawingElement(pt);                       
                }
            }
        }

        public override void OnDrawingElementAdd(DrawingElement element, DrawingCanvas canvas, DrawingController controller, ref bool cancelAdd)
        {
            //Set dimensions not related to awnings to non-interactive.
            if (element is DimensionBase)
            {
                DimensionBase dim = element as DimensionBase;
                element.IsInteractive = false;
                if (_dummyAwning != null)
                {
                    if (dim is GridlineGrapple)
                    {
                        if (dim.Id.StartsWith("StandardAwning") || dim.Id.StartsWith("BarnAwning"))
                        {
                            element.IsInteractive = true;
                        }
                    }
                }
            }

            if (_dummyAwning != null && _dummyAwning.Equals(element.LinkedComponent))
            {
                element.State = DrawingElementState.Selected;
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
            if (e.Key == Key.Escape)
            {
                //cancel the drag action
                _clickCreateMode = false;
                _mouseCurrentInsertionPoint = null;
                _mouseDownInsertionPoint = null;
                //elTopHit = null;
            }
        }

        public override void OnKeyUp(KeyEventArgs e, DrawingCanvas canvas, DrawingController controller)
        {
            if (e.Key == Key.Escape)
            {
                //cancel the drag action
                _clickCreateMode = false;
                _mouseCurrentInsertionPoint = null;
                _mouseDownInsertionPoint = null;
                //elTopHit = null;
            }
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

        public override bool SetInputCapture(IInterativeElement target)
        {
            InputCaptureTarget = target;
            return true;
        }

        public override void OnMouseMove(MouseEventArgs e, DrawingCanvas canvas, DrawingController controller, DrawingElement elTopHit)
        {
            _mouseCurrentPos = e.GetPosition(canvas); 
            if (_insertionPoints.Count > 0)
            {
                if (_mouseDownInsertionPoint != null)
                {
                    if (_mouseLeftButtonDown == true || _clickCreateMode)
                    {
                        // STEP 1: Setup the awning marking rect's params
                        Building bld = controller.Environment.Building;
                        PortalFrame staringFrame = _mouseDownInsertionPoint.LinkedComponent as PortalFrame;
                        if (staringFrame == null)
                            throw new Exception("Internal Error: Could not get reference to staringFrame");
                        double bldEdge;
                        double awningWidthOffet;
                        if (_mouseDownInsertionPoint.Orientation == ModelAxisDirection.Rear)
                        {
                            bldEdge = bld.Width / -2;
                            awningWidthOffet = -_awningWidth;
                        }
                        else
                        {
                            bldEdge = bld.Width / 2;
                            awningWidthOffet = _awningWidth;
                        }

                        // STEP 2: Init the awning marking rect
                        if (_awningMarkingRect == null)
                            _awningMarkingRect = new SelectionRectangle(controller);   // Two-way relationship, which also adds the SelectionRectangle to the linked DrawingCanvas

                        // STEP 3: Calculate the staring point                 
                        ModelPoint _pointOrigin;
                        _pointOrigin = new ModelPoint(staringFrame.LeftXCoordinate + (bld.FramingProfileBreadth / 2), 0, bldEdge);
                        _awningMarkingRect.Corner1 = controller.ToDrawingPoint(_pointOrigin);

                        // STEP 4: Calculate the end point
                        //X-cord is actually not significant because it will be overwritten
                        Point endPt = controller.ToDrawingPoint(new ModelPoint(0.0, 0.0, bldEdge + awningWidthOffet));

                        //Overwrite with the mouse's X pos
                        endPt.X = e.GetPosition(canvas).X;

                        //Copy Y-cord
                        double endY = endPt.Y;

                        //Clamp
                        endPt = _mouseBoundary.GetContainedPoint(endPt);
                        //And reset Y-cord, maybe add a couple new wrapper methods for ClampMousePos that takes an X or Y cord only?
                        endPt.Y = endY;

                        //Snap
                        endPt.X = _snapOffsets.GetSnappedCoord(endPt.X);

                        // Set end point
                        _awningMarkingRect.Corner2 = endPt;

                        // STEP 5: Get hold of  the snapped insertion point - maybe a rename
                        _mouseCurrentInsertionPoint = null;
                        foreach (InteriorInsertionArrow pt in _insertionPoints)
                        {
                            if (endPt.X == pt.GetPointOrigin2D(controller).X && pt.Orientation == _mouseDownInsertionPoint.Orientation)
                            {
                                _mouseCurrentInsertionPoint = pt;
                                break;
                            }
                        }

                        if (_mouseLeftButtonDown == true && _mouseDownInsertionPoint != _mouseCurrentInsertionPoint)
                        {
                            _mouseHeldAndDragged = true;
                        }
                    }
                }
            }
        }

        public override void OnMouseDown(MouseButtonEventArgs e, DrawingCanvas canvas, DrawingController controller, DrawingElement elTopHit)
        {
            // DEBUG CODE:
            //Debug.Print("AwningTool.OnMouseDown()");

            if (e.ChangedButton == MouseButton.Left)
            {
                    _mouseHeldAndDragged = false;

                // STEP 0: Check for any input errors
                    if (AwningWidthInputHasError || AwningHeightInputHasError)
                        return;

                    if (_clickCreateMode)
                        return;

                // STEP 1: Record params associated with mouse down
                    _mouseLeftButtonDown = true;
                    _mouseDownPosition = e.GetPosition(canvas);

                // STEP 2: Set up clamping regions and snap offsets if necessary
                    _mouseDownInsertionPoint = elTopHit as InteriorInsertionArrow;
                    if (_mouseDownInsertionPoint != null)
                    {
                        SetupSnapOffsets(_mouseDownInsertionPoint.Orientation);
                        SetupClampRegion(_mouseDownInsertionPoint);
                    }

                    SetCursor(canvas, controller, elTopHit);
            }            
        }

        public override void OnMouseUp(MouseButtonEventArgs e, DrawingCanvas canvas, DrawingController controller, DrawingElement elTopHit)
        {            
            if (e.ChangedButton == MouseButton.Left)
            {
                // STEP 1: Clear downed button 
                    _mouseLeftButtonDown = false;

                // STEP 2: Clear the marking rectangle
                    if (_awningMarkingRect != null)
                    {
                        _awningMarkingRect.DrawingController.RemovePersistentElement(_awningMarkingRect);
                        _awningMarkingRect.DrawingController = null;
                        _awningMarkingRect = null;
                    }

                    
                    if (_mouseCurrentInsertionPoint == null)
                        _mouseCurrentInsertionPoint = elTopHit as InteriorInsertionArrow;


                // STEP 3: Don't proceed any further under these conditions
                    if (_mouseDownInsertionPoint == null || _mouseCurrentInsertionPoint == null) //If the mouse down or mouse up point didn't end up on an InteriorInsertionPoint
                    {
                        //_clickCreateMode = false;
                        return;
                    }
                    else if (_mouseDownInsertionPoint.Orientation != _mouseCurrentInsertionPoint.Orientation) //If the mouse down/up InteriorInsertionPoint's direction don't match
                    {
                        //_clickCreateMode = false;
                        return;
                    }
                    //else if (IsInsertionPointLocked(_mouseDownInsertionPoint) || IsInsertionPointLocked(_mouseUpInsertionPoint)) //If the mouse down/ up InsertionPoints are already part of an exsisting awning
                    //    return;

                    if (_mouseDownInsertionPoint == _mouseCurrentInsertionPoint)
                    {
                        if (_clickCreateMode || _mouseHeldAndDragged)
                        {
                            _mouseDownInsertionPoint = null;
                            _mouseCurrentInsertionPoint = null;
                            _clickCreateMode = false;
                        }
                        else
                            _clickCreateMode = true;

                        return;
                    }

                // STEP 4: Set up params used for awning creation
                    Building bld = controller.Environment.Building;
                    PortalFrame mouseDownFrame = _mouseDownInsertionPoint.LinkedComponent as PortalFrame;
                    if (mouseDownFrame == null)
                        throw new Exception("Internal Error: Could not get reference to mouseDownFrame");
                    PortalFrame mouseUpFrame = _mouseCurrentInsertionPoint.LinkedComponent as PortalFrame;
                    if (mouseUpFrame == null)
                        throw new Exception("Internal Error: Could not get reference to mouseUpFrame");

                    if(mouseDownFrame.Index == mouseUpFrame.Index) //User didn't really move...
                        return;

                    //Always make sure startIndex < endIndex
                    int startIndex = Math.Min(mouseDownFrame.Index, mouseUpFrame.Index);
                    int endIndex = Math.Max(mouseDownFrame.Index, mouseUpFrame.Index);

                    double roofPitchDegrees = 3;
                    if (this.CreateWalls)
                    {
                        // BUSINESS RULE: Set enclosed awnings to 5 degree pitch to ensure better 
                        // drainage of roof and reduce liklihood of leaks.

                        // TODO: Think of a way to make validator responsible for this (i.e. validator 
                        //       could test for walls enclosing the awning and set roof pitch 
                        //       accordingly. This would mean that if users manually added walls to 
                        //       an existing awning that the rule would still be enforced.
                        roofPitchDegrees = 5;
                    }

                    // DEBUG CODE: Create a steep gutter that will be visible from the opposite side of the shed
                    //roofPitchDegrees = 20;

                // STEP 5: Create a dummy awning 
                    Message errorMsg = new Message(MessageType.Warning, "", "");
                    _dummyAwning = null;
                    if (PreemptiveAwningValidation(
                        null, _awningType, startIndex, endIndex, _awningWidth, _awningHeight, _mouseDownInsertionPoint.Orientation, ref errorMsg) == true)
                    {
                        _dummyAwning = CreateDummyAwning(
                            bld, _awningType, startIndex, endIndex, _awningWidth, _awningHeight, roofPitchDegrees, _mouseDownInsertionPoint.Orientation);
                    }
                    else                    
                        MessageBox.Show(errorMsg.Title, "Error", MessageBoxButton.OK, MessageBoxImage.Exclamation);
                
                // STEP 6: Set selection to the dummy awning and update the tool step
                    if (_dummyAwning != null)
                    {
                        this.Selection.Clear();
                        SelectionSet(_dummyAwning);

                        //Update the assistant
                        UpdateAwningToolStep();

                        //Refresh the dc
                        _insertionPoints.Clear();
                        _planDrawingController.Refresh();
                    } 

                // STEP 7: Clean up
                    _clickCreateMode = false;
                    _mouseCurrentInsertionPoint = null;
                    _mouseDownInsertionPoint = null;
                    elTopHit = null;
            }
        }

        public override void OnToolActivated()
        {
            // STEP 0: add the drawing canvas curtain if necessary
                this.RefreshCanvasLock();

            // STEP 1: Set default assistant content
                ToolStep = AddAwningToolSteps.Step_1;
                DummyAwningHasNeighbour = false;
                if (_awningAddOptions == null)
                {
                    AwningWidth = 0;
                    AwningHeight = 0;
                    _awningAddOptions = new AwningAddOptions(this);
                }
               
                //Init Content
                ResetDefaultAssistantContent();

            // STEP 2: Refresh view
                DrawingControllersRefresh();

            // STEP 3: Find the plan view drawing controller
                _planDrawingController = null;
                foreach (DrawingController dc in DrawingControllers)
                {
                    if(dc is PlanDrawingController)
                    {
                        _planDrawingController = dc as PlanDrawingController;
                    }

                    if (dc is OrthographicDrawingController)
                    {
                        SetViewDirection(dc, ModelAxisDirection.Right);
                    }
                }
                if (_planDrawingController == null)
                    throw new Exception("AwningTool: _planDrawingController not avaliable!");

            // STEP 4: Set up params
                _insertionPointsSet = false;

            // STEP 5: Refresh dc
                _planDrawingController.Refresh(); 
            
            // STEP 6: Record the CommandQueue in it's current status when tool is activated
            // This is used to purge command 'noise' that we do not wish to retain, eg, after
            // using the tool to create a dummy awning, any changes to it's dimension will be
            // recorded as commands by the DimensionTextBox, but since we treat the awning tool
            // as a single step, we need to purge these.
                if ((Environment != null) && (Environment.CommandQueue != null))
                    _commandQueueCounter = Environment.CommandQueue.Count;
        }

        public override void OnToolDeactivated()
        {
            //MUST clear the artificially selected dummy awning from selection list first!!
            SelectionClear();

            if (_planDrawingController != null)
                CreateRealAwning(_planDrawingController.Environment.Building);
         
            processToolFinishing();
        }

        public override void OnToolCancelled()
        {
            //MUST clear the artificially selected dummy awning from selection list first!!
            SelectionClear();

            if (_planDrawingController != null)
                PurgeDummyAwning(_planDrawingController.Environment.Building);

            processToolFinishing();
        }

        private void processToolFinishing()
        {
            _dummyAwning = null;

            RaiseAssistantContentSet(null);

            // Restore any orthographic views back to their original view directions
            RestoreViewDirections();

            if (_awningAddOptions != null)
                _awningAddOptions.ClearValidationResults();

            RaiseToolFinished(new ToolFinishedArgs(null, null, ToolTerminatingMode.Deactivated));
        }

        private void OnDummyAwningPropertyChanged(Entity sender, EntityPropertyChangedArgs e)
        {
            if (sender is Awning)
            {
                if (e.Property.Name == Awning.EntityType.PROPNAME_GridlineOuter)
                    AwningWidth = (sender as Awning).Width;
            }

            if (sender is BarnAwning)
            {
                if (e.Property.Name == BarnAwning.EntityType.PROPNAME_RoofBaseHeight)
                    AwningHeight = (sender as BarnAwning).RoofBaseHeight;
            }
        }

        #endregion



        #region Helper methods

        public override void ResetDefaultAssistantContent()
        {
            AssistantContent content = null;

            switch (ToolStep)
            {
                case AddAwningToolSteps.Step_1:
                    content = new AssistantContent(
                           "Add Awning: Step 1 of 2",
                           "Select the location where you would like to add an awning by dragging the mouse over two or more insertion points on the plan.",
                           _awningAddOptions,
                           AssistantContentStyle.Normal,
                           true
                       );
                    break;

                case AddAwningToolSteps.Step_2:
                    DummyAwningHasNeighbour = (_dummyAwning.GetNeighbourAwningLeft() != null || _dummyAwning.GetNeighbourAwningRight() != null);
                    content = new AssistantContent(
                            "Add Awning: Step 2 of 2",
                            "Congratulations, you've added a new awning. You can choose from the options below to customise the new awning.",
                            _awningAddOptions,
                            AssistantContentStyle.Normal,
                            true
                        );
                    break;

                default:
                    throw new Exception("invalid AddAwningToolSteps.");
            }

            this.RaiseAssistantContentSet(content, AssistantContentPriority.Required);      
        }


        private bool PreemptiveAwningValidation(Awning awning, Type awningType, int startIndex, int endIndex, int width, int height, ModelAxisDirection orientation, ref Message errorMsg)
        {
            Building bld = null;
            if (_planDrawingController != null)
                bld = _planDrawingController.Environment.Building;

            AwningFrame leftNeighbourFrame = ((PortalFrame)bld.Frames[startIndex]).GetAwningFrame(orientation);
            Awning leftNeighbour = leftNeighbourFrame != null ? leftNeighbourFrame.ParentAwning : null;

            if (leftNeighbour != null && awning == leftNeighbour)
                leftNeighbour = leftNeighbour.GetNeighbourAwningLeft();

            if (leftNeighbour != null && leftNeighbour.GetType() != awningType)
            {
                errorMsg.Title = "Standard Awning and Barn Awning can not be placed next to each other!";
                return false;
            }

            AwningFrame rightNeighbourFrame = ((PortalFrame)bld.Frames[endIndex]).GetAwningFrame(orientation);
            Awning rightNeighbour = rightNeighbourFrame != null ? rightNeighbourFrame.ParentAwning : null;

            if (rightNeighbour != null && awning == rightNeighbour)
                rightNeighbour = rightNeighbour.GetNeighbourAwningLeft();
            if (rightNeighbour != null && rightNeighbour.GetType() != awningType)
            {
                errorMsg.Title = "Standard Awning and Barn Awning can not be placed next to each other!";
                return false;
            }

            if (awningType == typeof(BarnAwning))
            {
                if (leftNeighbour != null && leftNeighbour.RoofBaseHeight != height)
                {
                    errorMsg.Title = "The new Barn Awning must match it's neighbour's Height!";
                    return false;
                }

                if (rightNeighbour != null && rightNeighbour.RoofBaseHeight != height)
                {
                    errorMsg.Title = "The new Barn Awning must match it's neighbour's Height!";
                    return false;
                }
            }

            return true;
        }

        public override void SetCursor(DrawingCanvas canvas, DrawingController controller, DrawingElement elTopHit)
        {
            if (AwningWidthInputHasError || AwningHeightInputHasError)
                canvas.Cursor = Cursors.No;
            else
            {
                if (elTopHit != null)
                {
                    if (elTopHit is InteriorInsertionArrow)
                    {
                        if (_mouseLeftButtonDown && _mouseDownInsertionPoint != null)
                            canvas.Cursor = Cursors.SizeWE;
                        else if (!_mouseLeftButtonDown)
                            canvas.Cursor = Cursors.Hand;
                    }
                    else if (elTopHit is DimensionBase)
                    {
                        canvas.Cursor = ((DimensionBase)elTopHit).GetCursor(_mouseCurrentPos, this);
                    }
                    else
                    {
                        if (_clickCreateMode == true)
                            canvas.Cursor = Cursors.SizeWE;
                        else if (_mouseDownInsertionPoint != null && _mouseLeftButtonDown == true)
                            canvas.Cursor = Cursors.SizeWE;
                        else
                            canvas.Cursor = Cursors.Arrow;
                    }
                }
                else
                {
                    if (_clickCreateMode == true)
                        canvas.Cursor = Cursors.SizeWE;
                    else if (_mouseDownInsertionPoint != null && _mouseLeftButtonDown == true)
                        canvas.Cursor = Cursors.SizeWE;
                    else
                        canvas.Cursor = Cursors.Arrow;
                }
            }
        }

        private void UpdateAwningToolStep()
        {
            ToolStep = AddAwningToolSteps.Step_2;
            ResetDefaultAssistantContent();   
        }

        private void SetupInsertionPoints()
        {
            _insertionPoints.Clear();

            if (AwningWidthInputHasError || AwningHeightInputHasError)
                return;

            Building bld = _planDrawingController.Environment.Building;

            InteriorInsertionArrow newPoint;
            double z = (bld.Width / 2) - bld.GirtDepth - bld.FramingProfileDepth - INSERTIONPT_Z_OFFSET;

            List<bool> frontInsertionPtsActive = new List<bool>(bld.Frames.Count);
            List<bool> rearInsertionPtsActive = new List<bool>(bld.Frames.Count);

            foreach (PortalFrame frame in bld.Frames.GetValuesEntitiesAs<PortalFrame>())
            {
                bool skipFront = false;
                bool skipRear = false;

                if (frame.Index == bld.Frames.FirstIndex) //first
                {
                    if (frame.FrontAwningFrame != null)
                        skipFront = true;
                    if (frame.RearAwningFrame != null)
                        skipRear = true;
                }
                else if (frame.Index == bld.Frames.LastIndex) //last
                {
                    if (frame.FrontAwningFrame != null)
                        skipFront = true;
                    if (frame.RearAwningFrame != null)
                        skipRear = true;
                }
                else //somewhere in the middle
                {
                    if (frame.FrontAwningFrame != null)
                    {
                        Awning awning = frame.FrontAwningFrame.ParentAwning;
                        if (frame.Index == awning.LeftFrameIndex)
                        {
                            if (awning.GetNeighbourAwningLeft() != null ||
                                (awning.GetNextAwningLeft() != null && awning.GetNextAwningLeft().GetType() != awning.GetType()) ||
                                awning.GetType() != _awningType || 
                                (awning is BarnAwning && awning.RoofBaseHeight != _awningHeight))
                                skipFront = true;
                        }
                        else if (frame.Index == awning.RightFrameIndex)
                        {
                            if (awning.GetNeighbourAwningRight() != null ||
                                (awning.GetNextAwningRight() != null && awning.GetNextAwningRight().GetType() != awning.GetType()) || 
                                awning.GetType() != _awningType ||
                                (awning is BarnAwning && awning.RoofBaseHeight != _awningHeight))
                                skipFront = true;
                        }
                        else
                            skipFront = true;
                    }
                    if (frame.RearAwningFrame != null)
                    {
                        Awning awning = frame.RearAwningFrame.ParentAwning;
                        if (frame.Index == awning.LeftFrameIndex)
                        {
                            if (awning.GetNeighbourAwningLeft() != null || 
                                (awning.GetNextAwningLeft() != null && awning.GetNextAwningLeft().GetType() != awning.GetType()) ||
                                awning.GetType() != _awningType ||
                                (awning is BarnAwning && awning.RoofBaseHeight != _awningHeight))
                                skipRear = true;
                        }
                        else if (frame.Index == awning.RightFrameIndex)
                        {
                            if (awning.GetNeighbourAwningRight() != null ||
                                (awning.GetNextAwningRight() != null && awning.GetNextAwningRight().GetType() != awning.GetType()) ||
                                awning.GetType() != _awningType ||
                                (awning is BarnAwning && awning.RoofBaseHeight != _awningHeight))
                                skipRear = true;
                        }
                        else
                            skipRear = true;
                    }
                }

                frontInsertionPtsActive.Add(!skipFront);
                rearInsertionPtsActive.Add(!skipRear);
            }

            for (int i = 0; i < bld.Frames.Count; i++)
            {
                bool addFrontInsertionPt = frontInsertionPtsActive[i];
                bool addRearInsertionPt = rearInsertionPtsActive[i];

                //Some modifications for special cases
                if (i == bld.Frames.FirstIndex) //first
                {
                    if (!frontInsertionPtsActive[i + 1])
                        addFrontInsertionPt = false;

                    if (!rearInsertionPtsActive[i + 1])
                        addRearInsertionPt = false;
                }
                else if (i == bld.Frames.LastIndex) //last
                {
                    if (!frontInsertionPtsActive[i - 1])
                        addFrontInsertionPt = false;

                    if (!rearInsertionPtsActive[i - 1])
                        addRearInsertionPt = false;
                }
                else
                {
                    if (!frontInsertionPtsActive[i - 1] && !frontInsertionPtsActive[i + 1])
                        addFrontInsertionPt = false;

                    if (!rearInsertionPtsActive[i - 1] && !rearInsertionPtsActive[i + 1])
                        addRearInsertionPt = false;
                }

                PortalFrame frame = (PortalFrame)bld.Frames[i];
                DrawingLayer layer = _planDrawingController.DrawingLayers["building"];
                if (addFrontInsertionPt)
                {
                    newPoint = new InteriorInsertionArrow(
                        new ModelPoint(frame.RightXCoordinate - bld.FramingProfileBreadth / 2, 0, z),
                        ModelAxisDirection.Front,
                        frame as ForeSite.Designer.BuildingModel.Component);
                    //newPoint.PointOrigin2D = _planDrawingController.ToDrawingPoint(newPoint.PointOrigin);
                    newPoint.DrawingLayer = layer;
                    newPoint.IsActive = true;
                    _insertionPoints.Add(newPoint);
                }

                if (addRearInsertionPt)
                {
                    newPoint = new InteriorInsertionArrow(
                        new ModelPoint(frame.RightXCoordinate - bld.FramingProfileBreadth / 2, 0, -z),
                        ModelAxisDirection.Rear,
                        frame as ForeSite.Designer.BuildingModel.Component);
                    //newPoint.PointOrigin2D = _planDrawingController.ToDrawingPoint(newPoint.PointOrigin);
                    newPoint.DrawingLayer = layer;
                    newPoint.IsActive = true;
                    _insertionPoints.Add(newPoint);
                }
            }

            _insertionPointsSet = true;
        }

        private void SetupSnapOffsets(ModelAxisDirection orientation)
        {

            List<double> activeInsertionPts = new List<double>();
            foreach (InteriorInsertionArrow pt in _insertionPoints)
            {
                if (pt.Orientation == orientation)
                    activeInsertionPts.Add(pt.GetPointOrigin2D(pt.DrawingController).X);
            }
            _snapOffsets.GenerateSnappingPoints(activeInsertionPts, 0, _planDrawingController, SnappingMode.CenterlinePriority);
        }

        private void SetupClampRegion(InteriorInsertionArrow insertionPt)
        {
            ModelAxisDirection orientation = insertionPt.Orientation;
            PortalFrame portalFrame = insertionPt.LinkedComponent as PortalFrame;
            Building bld = _planDrawingController.Environment.Building;
            double frameOffset = bld.FramingProfileBreadth / 2;

            double minClamp;
            double maxClamp;

            Awning nextLeftAwning = portalFrame.GetNextAwningLeft(orientation);
            if (nextLeftAwning == null)
                minClamp = _planDrawingController.ToDrawingPoint(new ModelPoint((bld.Frames[0] as PortalFrame).Offset + frameOffset, 0, 0)).X;
            else if (nextLeftAwning.RightBoundingPortalFrame == portalFrame)
                minClamp = _planDrawingController.ToDrawingPoint(new ModelPoint(portalFrame.Offset + frameOffset, 0, 0)).X;
            else
            {
                bool nextLeftAwningRightFrameHasInsertionPt = false;
                foreach (InteriorInsertionArrow pt in _insertionPoints)
                {
                    if (pt.Orientation == orientation && pt.LinkedComponent == nextLeftAwning.RightBoundingPortalFrame)
                    {
                        nextLeftAwningRightFrameHasInsertionPt = true;
                        break;
                    }
                }
                if(nextLeftAwningRightFrameHasInsertionPt)
                    minClamp = _planDrawingController.ToDrawingPoint(new ModelPoint(nextLeftAwning.RightBoundingPortalFrame.Offset + frameOffset, 0, 0)).X;
                else
                    minClamp = _planDrawingController.ToDrawingPoint(new ModelPoint((bld.Frames[nextLeftAwning.RightFrameIndex + 1] as PortalFrame).Offset + frameOffset, 0, 0)).X;
            }

            Awning nextRightAwning = portalFrame.GetNextAwningRight(orientation);
            if (nextRightAwning == null)
                maxClamp = _planDrawingController.ToDrawingPoint(new ModelPoint((bld.Frames[bld.Frames.LastIndex] as PortalFrame).Offset + frameOffset, 0, 0)).X;
            else if (nextRightAwning.LeftBoundingPortalFrame == portalFrame)
                maxClamp = _planDrawingController.ToDrawingPoint(new ModelPoint(portalFrame.Offset + frameOffset, 0, 0)).X;
            else
            {
                bool nextRightAwningLeftFrameHasInsertionPt = false;
                foreach (InteriorInsertionArrow pt in _insertionPoints)
                {
                    if (pt.Orientation == orientation && pt.LinkedComponent == nextRightAwning.LeftBoundingPortalFrame)
                    {
                        nextRightAwningLeftFrameHasInsertionPt = true;
                        break;
                    }
                }
                if (nextRightAwningLeftFrameHasInsertionPt)
                    maxClamp = _planDrawingController.ToDrawingPoint(new ModelPoint(nextRightAwning.LeftBoundingPortalFrame.Offset + frameOffset, 0, 0)).X;
                else
                    maxClamp = _planDrawingController.ToDrawingPoint(new ModelPoint((bld.Frames[nextRightAwning.LeftFrameIndex - 1] as PortalFrame).Offset + frameOffset, 0, 0)).X;
            }

            _mouseBoundary = new DrawingMouseBoundary(); 
            _mouseBoundary.AddBoundaryRect(new Rect(new Point(minClamp, 0), new Point(maxClamp, 0)));

        }

        //TODO: Overhaul this so we do not create an actual awning (dummy awning) during the preview stage!
        private Awning CreateDummyAwning(Building building, Type awningType, int leftFrameIndex, int rightFrameIndex, int width, int height, double roofPitchDegrees, ModelAxisDirection orientation)
        {
            CMFSystem system = building.System;
            _dummyAwning = null;
            if (awningType == typeof(StandardAwning))
                _dummyAwning = new StandardAwning(this.Environment, new EntityInitArgs(ObjectInitState.New));
            else
                if (awningType == typeof(BarnAwning))
                    _dummyAwning = new BarnAwning(this.Environment, new EntityInitArgs(ObjectInitState.New));
                else
                    throw new Exception("Building: AwningInitialize - the awning type specified is invalid.");

            bool startBatchEdit = (Environment != null) ? !Environment.IsBatchEditInProgress : false;
            if (startBatchEdit)
                Environment.BatchEditBegin();

            //TODO: To be overhauled
            AwningCreateCommand.AddAwning(building, _dummyAwning, leftFrameIndex, rightFrameIndex, roofPitchDegrees, width, height, orientation);

            if (startBatchEdit)
                Environment.BatchEditFinish();

            _dummyAwning.EntityPropertyChanged += OnDummyAwningPropertyChanged;

            return _dummyAwning;
        }

        private void PurgeDummyAwning(Building building)
        {
            if (_dummyAwning == null)
                return;

            var manageBatch = building.Environment.TryBatchEditBegin();

            int leftFrameIndex = _dummyAwning.LeftFrameIndex;
            int rightFrameIndex = _dummyAwning.RightFrameIndex;
            ModelAxisDirection orientation = _dummyAwning.Orientation;
            _dummyAwning.EntityPropertyChanged -= OnDummyAwningPropertyChanged;
            AwningRemoveCommand.RemoveAwning(building, _dummyAwning);

            if (manageBatch)
                building.Environment.BatchEditFinish();
        }

        private void CreateRealAwning(Building building)
        {
            if (_dummyAwning == null)
                return;

            var manageBatch = building.Environment.TryBatchEditBegin();

            Type awningType = _dummyAwning.GetType();
            int leftFrameIndex = _dummyAwning.LeftFrameIndex;
            int rightFrameIndex = _dummyAwning.RightFrameIndex;
            int width = _dummyAwning.Width;
            int height = _dummyAwning.RoofBaseHeight;
            ModelAxisDirection orientation = _dummyAwning.Orientation;

            PurgeDummyAwning(building);            

            var command = new AwningCreateSequenceCommand("Create new awning sequence", "Create awning sequence",
                                                          building, awningType, leftFrameIndex, rightFrameIndex, width,
                                                          height, orientation, CreateWalls,
                                                          RemoveBuildingSideWalls, CreateFloor);

            command.ExecuteInBatch = true;
            command.Execute();

            if (manageBatch)
                building.Environment.BatchEditFinish();
        }



        #endregion



        #region Delegates & Events

        protected void OnSelectionChanged()
        {
            if (SelectionChanged != null)
            {
                SelectionChanged(this);
            }

        }
        #endregion



        #region ISelectionSource Members

        public event SelectionChangedHandler SelectionChanged;

        public EntitySelection Selection
        {
            get { return _componentsSelected; }
            protected set
            {
                if (_componentsSelected == value)
                    return;

                var previousSelection = _componentsSelected;
                _componentsSelected = value;

                if (previousSelection != null)
                {
                    previousSelection.Dispose();
                }


                #if DEBUG
                if (this._componentsSelected != null)
                {
                    this._componentsSelected.DebugLabel = String.Format("{0} Selection", this.DebugLabel);
                }
                #endif

                OnSelectionChanged();
            }
        }

        /// <summary>
        /// Awning tool will not add any further selection once the initial one was made.
        /// </summary>
        public void SelectionAdd(Entity item)
        {
            //DO NOTHING
        }

        /// <summary>
        /// Remove a component from the current selection.
        /// Nothing to do in this tool as we will never change the selection collection.
        /// </summary>
        /// <param name="item">The component to remove from the selection</param>
        public void SelectionRemove(Entity item)
        {
            //DO NOTHING
        }

        /// <summary>
        /// Clear the selected dummy awning.
        /// </summary>
        public void SelectionClear()
        {
            // STEP 1: Clear the selected item (should be the only one)
                _componentsSelected.Clear();

            // STEP 2: RAISE a change event
                OnSelectionChanged();

            // STEP 3: TEST CODE: Try refreshing entire drawing
                DrawingControllersRefresh();
        }

        public void SelectionSet(Entity item)
        {
            // STEP 1: Sychronise collection
                Entity.EntityCollectionSync(_componentsSelected, item);

            // STEP 2: RAISE a change event
                OnSelectionChanged();

            // STEP 3: TEST CODE: Try refreshing entire drawing
                DrawingControllersRefresh();
        }

        /// <summary>
        /// Awning tool does not have a multiple selection mode.
        /// </summary>
        public void SelectionSet(IList<Entity> items)
        {
            //DO NOTHING
        }

        #endregion
    }
}
