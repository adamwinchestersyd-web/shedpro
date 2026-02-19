using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using ForeSite.CMF.Entities.Inventory.Attributes;
using ForeSite.CMF.Entities.Inventory.SupplierParts;
using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.Commanding;
using ForeSite.Designer.Dimensioning;
using ForeSite.Designer.Drawing;
using ForeSite.Designer.Tools;
using ForeSite.Designer.ViewModel;
using ForeSite.Presentation.Controls.AssistantOptions;
using ForeSite.UI;
using Resolv.CMF;
using Resolv.CMF.Commanding;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.UI;
using Resolv.Extensions.System;
using Component = ForeSite.Designer.BuildingModel.Component;
using PropertyChangedEventHandler = System.ComponentModel.PropertyChangedEventHandler;




namespace ForeSite.Designer.Tools
{

    #region Supporting Types

    ///// <summary>
    ///// Information about a Fixed Anchor Link
    ///// </summary>
    //public struct EndAnchorLinkInformation
    //{
    //    public WallEnd End { get; set; }
    //    public double Offset { get; set; }
    //    public IAnchor Anchor { get; set; }
    //}


    public class AddOpeningActionPoint : ActionPoint
    {
        private const double ICON_WIDTH = 16.0;
        private const double ICON_HALFWIDTH = ICON_WIDTH / 2.0;
        private const double ICON_HEIGHT = 16.0;

        private const double HIT_RECT_INFLATE = 3.0;  //TODO: consider if the hit rect properties are useful for ALL the action points and move to base class if necessary

        private const double ICON_OFFSET = 10.0;

        private bool _originIsSet;

        //private double _openingY;
        //private double _openingWidth;
        //private double _openingHeight;
        //private IAnchor _end1Anchor;
        //private IAnchor _end2Anchor;
        //private Opening _previousOpening;
        //private Opening _nextOpening;
        private ISupport _supportToRemove;

        //private double _end1AnchorOffset;
        //private bool _end1AnchorOffsetIsLocked;
        //private double _end2AnchorOffset;
        //private bool _end2AnchorOffsetIsLocked;


        private OpeningArgs _commandArgs;


        //public AddOpeningActionPoint(DrawingController controller, Wall parentWall, IAnchor end1Anchor, IAnchor end2Anchor, Opening previousOpening, Opening nextOpening, double openingWidth, double openingHeight, double openingY)
        //    : base(parentWall)
        //{
        //    this.DrawingController = controller;

        //    this.End1Anchor = end1Anchor;
        //    this.End2Anchor = end2Anchor;
        //    this.PreviousOpening = previousOpening;
        //    this.NextOpening = nextOpening;

        //    this.OpeningWidth = openingWidth;
        //    this.OpeningHeight = openingHeight;
        //    this.OpeningY = openingY;
        //}


        public AddOpeningActionPoint(DrawingController controller, OpeningArgs commandArgs)
            : base(commandArgs.Wall)
        {
            this.DrawingController = controller;

            this.CommandArgs = commandArgs;
        }


        public OpeningArgs CommandArgs
        {
            get { return this._commandArgs; }
            private set
            {
                if (value == null)
                    throw new ArgumentNullException("CommandArgs");

                if (this._commandArgs == value)
                    return;

                this._commandArgs = value;
            }
        }


        public Wall ParentWall
        {
            get { return this.CommandArgs.Wall; }
        }


        private double _openingHPosition;
        public double OpeningHPosition
        {
            get
            {
                this.EnsurePosition();
                return _openingHPosition;
            }
            private set { _openingHPosition = value; }
        }
        
        


        ///// <summary>
        ///// Proposed base height of the opening to be inserted
        ///// </summary>
        //public double OpeningY
        //{
        //    get { return _openingY; }
        //    set
        //    {
        //        if (_openingY == value) return;
        //        _openingY = value;
        //        _clearCachedData();
        //    }
        //}




        ///// <summary>
        ///// Proposed width of the opening to be inserted
        ///// </summary>
        //public double OpeningWidth
        //{
        //    get { return _openingWidth; }
        //    set
        //    {
        //        if (_openingWidth == value) return;
        //        _openingWidth = value;
        //        _clearCachedData();
        //    }
        //}



        ///// <summary>
        ///// Proposed height of the opening to be inserted
        ///// </summary>
        //public double OpeningHeight
        //{
        //    get { return _openingHeight; }
        //    set
        //    {
        //        if (_openingHeight == value) return;
        //        _openingHeight = value;
        //        _clearCachedData();
        //    }
        //}


        //public IAnchor End1Anchor
        //{
        //    get { return _end1Anchor; }
        //    set
        //    {
        //        if (_end1Anchor == value) return;
        //        _end1Anchor = value;
        //        _clearCachedData();
        //    }
        //}

        
        //public IAnchor End2Anchor
        //{
        //    get { return _end2Anchor; }
        //    set
        //    {
        //        if (_end2Anchor == value) return;
        //        _end2Anchor = value;
        //        _clearCachedData();
        //    }
        //}

        
        //public Opening PreviousOpening
        //{
        //    get { return _previousOpening; }
        //    set
        //    {
        //        if (_previousOpening == value) return;
        //        _previousOpening = value;
        //        _clearCachedData();
        //    }
        //}

        
        //public Opening NextOpening
        //{
        //    get { return _nextOpening; }
        //    set
        //    {
        //        if (_nextOpening == value) return;
        //        _nextOpening = value;
        //        _clearCachedData();
        //    }
        //}

        //private List<EndAnchorLinkInformation> _endAnchorLinks;
        //public List<EndAnchorLinkInformation> EndAnchorLinks
        //{
        //    get { return _endAnchorLinks ?? (_endAnchorLinks = new List<EndAnchorLinkInformation>()); }
        //}


        //public double End1AnchorOffset
        //{
        //    get { return _end1AnchorOffset; }
        //    set
        //    {
        //        if (_end1AnchorOffset == value) return;
        //        _end1AnchorOffset = value;
        //        _clearCachedData();
        //    }
        //}

        
        //public bool End1AnchorOffsetIsLocked
        //{
        //    get { return _end1AnchorOffsetIsLocked; }
        //    set
        //    {
        //        if (_end1AnchorOffsetIsLocked == value) return;
        //        _end1AnchorOffsetIsLocked = value;
        //        _clearCachedData();
        //    }
        //}

        
        //public double End2AnchorOffset
        //{
        //    get { return _end2AnchorOffset; }
        //    set
        //    {
        //        if (_end2AnchorOffset == value) return;
        //        _end2AnchorOffset = value;
        //        _clearCachedData();
        //    }
        //}

        
        //public bool End2AnchorOffsetIsLocked
        //{
        //    get { return _end2AnchorOffsetIsLocked; }
        //    set
        //    {
        //        if (_end2AnchorOffsetIsLocked == value) return;
        //        _end2AnchorOffsetIsLocked = value;
        //        _clearCachedData();
        //    }
        //}


        /// <summary>
        /// Gets or sets a support to remove in the process of adding the opening
        /// </summary>
        //public ISupport SupportToRemove
        //{
        //    get { return _supportToRemove; }
        //    set
        //    {
        //        if (_supportToRemove == value) return;

        //        _supportToRemove = value;

        //        _clearCachedData();
        //    }
        //}


        public override ModelPoint PointOrigin
        {
            get
            {
                this.EnsurePosition();

                return base.PointOrigin;
            }
            set
            {
                base.PointOrigin = value;
                this._originIsSet = true;
            }
        }

        private void EnsurePosition()
        {
            if (!this._originIsSet)
                this._refreshPosition();
        }


        //public void FillOpeningCreateCommandArgs(OpeningCreateCommandArgs args, Building building, CMFName openingClassName, OpeningSupplierPart openingDefinition, MetalFinish flashingFinish, MetalFinish openingFinish)
        //{
        //    if (args == null)
        //        throw new ArgumentNullException("args", "OpeningCreateCommandArgs passed to AddOpeningActionPoint.FillOpeningCreateCommandArgs cannot be null");

        //    args.End1Anchor = this.End1Anchor;
        //    args.End2Anchor = this.End2Anchor;
        //    args.End1AnchorOffset = this.End1AnchorOffset;
        //    args.End2AnchorOffset = this.End2AnchorOffset;
        //    args.End1AnchorOffsetIsLocked = this.End1AnchorOffsetIsLocked;
        //    args.End2AnchorOffsetIsLocked = this.End2AnchorOffsetIsLocked;

        //    args.Height = this.OpeningHeight;
        //    args.Width = this.OpeningWidth;
        //    args.NextOpening = this.NextOpening;
        //    args.PreviousOpening = this.PreviousOpening;
        //    args.Y = this.OpeningY;

        //    args.OpeningClassName = openingClassName;
        //    args.OpeningDefinition = openingDefinition;

        //    args.FlashingFinish = (flashingFinish != null && flashingFinish.Id != Entity.InheritedValueEntityId) ? flashingFinish : null;
        //    args.OpeningFinish = (openingFinish != null && openingFinish.Id != Entity.InheritedValueEntityId) ? openingFinish : null;

        //    args.Wall = this.ParentWall;
        //}


        private void _clearCachedData()
        {
            _originIsSet = false;
        }

        public void _refreshPosition()
        {
            // STEP 1: Determine Horizontal Position (X or Z coordinate)
            if (Opening.GetEndAnchorOffsetIsLocked(this.CommandArgs, WallEnd.End1))
                {
                    // OPTION 1: Position explicitly set by fixed anchor link
                    this._openingHPosition = Opening.GetEnd1AnchorHCoordinate(this.ParentWall, Opening.GetEndAnchor(this.CommandArgs, WallEnd.End1))
                            + Opening.GetEndAnchorOffset(this.CommandArgs, WallEnd.End1)
                            + (this.CommandArgs.Width / 2.0);
                }
                else if (Opening.GetEndAnchorOffsetIsLocked(this.CommandArgs, WallEnd.End2))
                {
                    // OPTION 2: Position explicitly set by fixed anchor link
                    this._openingHPosition = Opening.GetEnd2AnchorHCoordinate(this.ParentWall, Opening.GetEndAnchor(this.CommandArgs, WallEnd.End2))
                            - Opening.GetEndAnchorOffset(this.CommandArgs, WallEnd.End2)
                            - (this.CommandArgs.Width / 2.0);
                }
                else if (this.CommandArgs.SupportToRemove != null)
                {
                    // OPTION 3: Position determined by support to be removed 
                    //           (center between edges of support)
                        this._openingHPosition = (
                            Opening.GetEnd1AnchorHCoordinate(this.ParentWall, this.CommandArgs.SupportToRemove) +
                            Opening.GetEnd2AnchorHCoordinate(this.ParentWall, this.CommandArgs.SupportToRemove)
                        ) / 2.0;
                } 
                else
                {
                    // OPTION 4: Position centered between previous/next openings or anchors.
                        this._openingHPosition = 
                            (
                                Opening.GetEnd1AnchorHCoordinate(this.ParentWall, Opening.GetEndAnchor(this.CommandArgs, WallEnd.End1), this.CommandArgs.PreviousOpening) +
                                Opening.GetEnd2AnchorHCoordinate(this.ParentWall, Opening.GetEndAnchor(this.CommandArgs, WallEnd.End2), this.CommandArgs.NextOpening)
                            ) / 2.0;    
                }

            // STEP 2: Set Position properties (orientation and origin point)
                // 2a) Orientation
                    this.Orientation = (this.ParentWall.WallFaceDirection.AtHorizontalAngle(180));

                // 2b) Origin Point
                    // NOTE: this.ParentWall.Axis = X for side wall OR Z for End Wall
                    this.PointOrigin = new ModelPoint(this.ParentWall.Axis, this._openingHPosition, 0.0, this.ParentWall.OuterCoordinate);

            // STEP 3: Determine maximum / minimum bounds
                
        }

        //private double GetEndAnchorCoordinate(IAnchor endAnchor, WallEnd openingEnd)
        //{
        //    if (openingEnd != WallEnd.End1 && openingEnd != WallEnd.End2)
        //        throw new ArgumentOutOfRangeException("openingEnd");

        //    return (openingEnd == WallEnd.End1)
        //               ? GetEnd1AnchorHCoordinate(endAnchor)
        //               : GetEnd2AnchorHCoordinate(endAnchor);
        //}

        //private double GetEnd1AnchorHCoordinate(IAnchor end1)
        //{
        //    return (this.ParentWall.Axis == ModelAxis.X)
        //                       ? end1.GetAnchorCoordinate(ModelAxisDirection.Right)
        //                       : end1.GetAnchorCoordinate(ModelAxisDirection.Front);
        //}

        //private double GetEnd2AnchorHCoordinate(IAnchor end2)
        //{
        //    return (this.ParentWall.Axis == ModelAxis.X)
        //                       ? end2.GetAnchorCoordinate(ModelAxisDirection.Left)
        //                       : end2.GetAnchorCoordinate(ModelAxisDirection.Rear);
        //}


        /// <summary>
        /// Draw a visual representation of this dimension
        /// </summary>
        /// <param name="drawingController"></param>
        public override void Draw(DrawingController drawingController)
        {
            RotateTransform rotTransform = null;

            // STEP 1: Map model points to on-canvas points
            var origin = drawingController.ToDrawingPoint(this.PointOrigin);

            // STEP 2: Sort out the direction
            switch (_orientation)
            {
                case ModelAxisDirection.Front:
                    origin.Y -= ICON_OFFSET;
                    _iconRect = new Rect(origin.X - ICON_HALFWIDTH * _zoomFactor, origin.Y - ICON_HEIGHT * _zoomFactor, ICON_WIDTH * _zoomFactor, ICON_HEIGHT * _zoomFactor);
                    //_hitRect = _iconRect;
                    //_hitRect.Inflate(HIT_RECT_INFLATE, HIT_RECT_INFLATE);
                    rotTransform = new RotateTransform(180, origin.X, origin.Y);
                    break;

                case ModelAxisDirection.Rear:
                    origin.Y += ICON_OFFSET;
                    _iconRect = new Rect(origin.X - ICON_HALFWIDTH * _zoomFactor, origin.Y, ICON_WIDTH * _zoomFactor, ICON_HEIGHT * _zoomFactor);
                    //_hitRect = _iconRect;
                    //_hitRect.Inflate(HIT_RECT_INFLATE, HIT_RECT_INFLATE);
                    break;

                case ModelAxisDirection.Left:
                    origin.X += ICON_OFFSET;
                    _iconRect = new Rect(origin.X - ICON_HALFWIDTH * _zoomFactor, origin.Y - ICON_HEIGHT * _zoomFactor, ICON_WIDTH * _zoomFactor, ICON_HEIGHT * _zoomFactor);
                    //_hitRect = _iconRect;
                    //_hitRect.Inflate(HIT_RECT_INFLATE, HIT_RECT_INFLATE);
                    rotTransform = new RotateTransform(270, origin.X, origin.Y);
                    break;

                case ModelAxisDirection.Right:
                    origin.X -= ICON_OFFSET;
                    _iconRect = new Rect(origin.X - ICON_HALFWIDTH * _zoomFactor, origin.Y - ICON_HEIGHT * _zoomFactor, ICON_WIDTH * _zoomFactor, ICON_HEIGHT * _zoomFactor);
                    //_hitRect = _iconRect;
                    //_hitRect.Inflate(HIT_RECT_INFLATE, HIT_RECT_INFLATE);
                    rotTransform = new RotateTransform(90, origin.X, origin.Y);
                    break;

                default:
                    throw new Exception("InteriorInsertionPoint does not support the direction" + _orientation);
            }

            // STEP 4: Render
            DrawingContext dc = RenderOpen();


            //var transBrush = new SolidColorBrush(Color.FromArgb(0x00, 0x00, 0x00, 0x00));
            //dc.DrawRectangle(transBrush, null, _hitRect);

            if (rotTransform != null)
                dc.PushTransform(rotTransform);

            // Set colour (blue or red) depending on whether the opening insertion will also remove a support
            var fillBrush = (this.CommandArgs.SupportToRemove == null)
                ? new SolidColorBrush(Color.FromRgb(0x00, 0x00, 0xFF))
                : new SolidColorBrush(Color.FromRgb(0xFF, 0x00, 0x00));

            //Draw the arrow shape - this can be easily substituted with a vector based Image if we want something fancy
            var figure = new PathFigure() { StartPoint = new Point(origin.X, origin.Y) };

            var firstLine = new LineSegment(new Point(origin.X - ICON_HALFWIDTH * _zoomFactor, origin.Y + ICON_HEIGHT * _zoomFactor), false);
            firstLine.Freeze();
            figure.Segments.Add(firstLine);

            var secondLine = new LineSegment(new Point(origin.X + ICON_HALFWIDTH * _zoomFactor, origin.Y + ICON_HEIGHT * _zoomFactor), false);
            secondLine.Freeze();
            figure.Segments.Add(secondLine);

            figure.Freeze();

            var triangle = new PathGeometry();
            triangle.Figures.Add(figure);
            triangle.Freeze();

            

            dc.DrawGeometry(fillBrush, null, triangle);

            if (rotTransform != null)
                dc.Pop();

            //dc.DrawEllipse(Brushes.Red, null, origin, ICON_HALFWIDTH, ICON_HALFWIDTH);

            if (dc != null)
                dc.Close();
        }


        public override void OnMouseEnter(MouseEventArgs e, Tool tool, ref bool handled)
        {
            base.OnMouseEnter(e, tool, ref handled);
            this.ZoomFactor = 1.5;
        }

        public override void OnMouseLeave(MouseEventArgs e, Tool tool, ref bool handled)
        {
            base.OnMouseLeave(e, tool, ref handled);
            this.ZoomFactor = 1.0;


        }

    }

    public enum AddOpeningToolStep : int
    {
        UNSPECIFIED = 0,
        Step1SelectInsertionPoint = 1,
        Step2Confirm = 2
    }

    #endregion // Supporting Types






    public abstract class AddOpeningTool : Tool, INotifyPropertyChanged, ISelectionSource
    {
        private const int EDGE_X_OFFSET = 120;
        private const int INSERTIONPT_Z_OFFSET = 70;
        private const string DEFAULTMODE_TITLE_STR = "Insert Opening";
        private const string DEFAULTMODE_CONTENT_STR = "Select the location where you would like to insert an opening.\n\n";

        internal const string C_PROPNAME_OpeningWidth = "OpeningWidth";
        internal const string C_PROPNAME_OpeningHeight = "OpeningHeight";
        internal const string C_PROPNAME_OpeningY = "OpeningY";
        internal const string C_PROPNAME_OpeningYTop = "OpeningYTop";
        internal const string C_PROPNAME_OpeningYAnchor = "OpeningYAnchor";
        internal const string C_PROPNAME_OpeningDefinition = "OpeningDefinition";
        internal const string C_PROPNAME_OpeningFinish = "OpeningFinish";
        internal const string C_PROPNAME_FlashingFinish = "FlashingFinish";




        #region Field Declarations

        private AddOpeningToolStep _toolStep;

        private int _openingY;
        private ModelAxisDirection _openingYTopAnchor = ModelAxisDirection.Bottom;
        private int _openingYTop;

        private int _openingHeight;
        private int _openingWidth;

        private OpeningSupplierPart _openingDefinition;
        private bool _includeOpeningInPartsList;

        private MetalFinish _flashingFinish;
        private MetalFinish _openingFinish;


        private OpeningAddOptionsViewModel _openingOptionsViewModel;

        private Opening _opening;   // Holds a reference to the working opening

        protected EntitySelection _componentsSelected;
        

        #endregion



        #region Constructors

        protected AddOpeningTool()
            : base()
        {
            // Default to including parts in parts list
            this.IncludeOpeningInPartsList = true;

            // Set tool progress
            this.ToolStep = AddOpeningToolStep.Step1SelectInsertionPoint;
            this.Dimensioner = new SelectedComponentDimensioner();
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



        #region Properties

        public string DebugLabel
        {
            get { return String.Format("Add Opening Tool \"{0}\"", this.Name); }
        }


        public Dimensioner Dimensioner { get; set; }

        public OpeningAddOptionsViewModel OpeningOptionsViewModel
        {
            get { return _openingOptionsViewModel; }
            set
            {
                if (_openingOptionsViewModel == value) return;

                if (_openingOptionsViewModel != null)
                    _openingOptionsViewModel.IsValidChanged -= OnViewModelIsValidChanged;

                _openingOptionsViewModel = value;

                if (_openingOptionsViewModel != null)
                {
                    _openingOptionsViewModel.IsValidChanged -= OnViewModelIsValidChanged;
                    _openingOptionsViewModel.IsValidChanged += OnViewModelIsValidChanged;
                }
                
                OnPropertyChanged("OpeningOptionsViewModel");
                ValidateOptions();
            }
        }

        void OnViewModelIsValidChanged(object sender, EventArgs e)
        {
            ValidateOptions();
        }

        public AddOpeningToolStep ToolStep
        {
            get { return _toolStep; }
            set
            {
                if (_toolStep == value) return;
                
                var previousStep = _toolStep;
                
                _toolStep = value;

                OnToolStepChanged(previousStep, _toolStep);
                OnPropertyChanged("ToolStep");

                // TODO: Determine if this is needed (OnToolStepChanged contains a call to this method)
                this.DrawingControllersRefresh();
            }
        }

        protected virtual void OnToolStepChanged(AddOpeningToolStep previousStep, AddOpeningToolStep toolStep)
        {
            // STEP 1: Determine whether it is possible to start the tool (assistant content 
            //         will be set by this method call)
                if (!ValidateWalls()) 
                    return;

            // STEP 2: Switch Ortho Views if on step 2
                if (toolStep == AddOpeningToolStep.Step2Confirm)
                {
                    // 2a) Ensure that tool properties reflect added opening
                    this.SyncOpeningAndToolProperties();

                    // 2b) Set elevation view direction to face added opening
                    if ((this.Opening != null) && (this.Opening.ParentWall != null))
                    {
                        // Set orthographic views to look directly at the wall in which the opening was added
                        this.SetViewDirections(this.Opening.ParentWall.WallFaceDirection);
                    }
                }

            // STEP 3: Set up the view
                this.ResetDefaultAssistantContent();
                this.DrawingControllersRefresh();    // Triggers the OnDrawingBuild() handler, which will initialise the insertion points  
        }

        #endregion



        #region Event handling

        public override void OnDimensionsBuilding(Component component, DimensionBuildEventArgs e)
        {
            // Add dimensions for the active opening
            if ((this.Dimensioner != null) && (this.Opening != null))
                this.Dimensioner.OnDimensionsBuilding(this.Opening, e);

        }

        public override void OnDrawingBuild(DrawingController controller, DrawingCanvas canvas)
        {
            // STEP 1: ABORT if nothing to do
                // Only add insertion points to Plan views
                if (controller.GetType() != typeof (PlanDrawingController)) return;

                // Only add insertion points during "step 1"
                if (this.ToolStep != AddOpeningToolStep.Step1SelectInsertionPoint) return;

            // STEP 2: Instantiate action points
                var actionPoints = this.GetActionPoints(controller);

            // STEP 3: Add action points to drawing
                foreach (ActionPoint pt in actionPoints)
                {
                    if (!pt.IsActive) continue;

                    controller.AddDrawingElement(pt);
                }
        }

        public override void OnDrawingElementAdd(DrawingElement element, DrawingCanvas canvas, DrawingController controller, ref bool cancelAdd)
        {
            // No further processing for Action Points
            if ((element is ActionPoint)) return;

            // Grey out everything in Step 1, or Everything non-selected in Step 2
                switch (this.ToolStep)
                {
                    case AddOpeningToolStep.Step1SelectInsertionPoint:
                        element.IsLocked = true;
                        break;

                    case AddOpeningToolStep.Step2Confirm:
                        if ((this.Opening != null) && (element.LinkedComponent == this.Opening))
                        {
                            element.IsLocked = false;
                            element.State = DrawingElementState.Selected;
                        } else
                        {
                            element.IsLocked = true;
                        }
                        break;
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


        public override void OnLostFocus(RoutedEventArgs e, DrawingCanvas canvas, DrawingController controller)
        {
            // Do Nothing
        }

        //public override void OnKeyDown(KeyEventArgs e, DrawingCanvas canvas, DrawingController controller)
        //{
        //}

        //public override void OnKeyUp(KeyEventArgs e, DrawingCanvas canvas, DrawingController controller)
        //{
        //}

        //public override void OnMouseEnter(MouseEventArgs e, DrawingCanvas canvas, DrawingController controller, DrawingElement elTopHit)
        //{
        //}

        //public override void OnMouseLeave(MouseEventArgs e, DrawingCanvas canvas, DrawingController controller, DrawingElement elTopHit)
        //{
        //}

        //public override void OnMouseMove(MouseEventArgs e, DrawingCanvas canvas, DrawingController controller, DrawingElement elTopHit)
        //{
        //}

        //public override void OnMouseDown(MouseButtonEventArgs e, DrawingCanvas canvas, DrawingController controller, DrawingElement elTopHit)
        //{
        //}

        public override void OnMouseUp(MouseButtonEventArgs e, DrawingCanvas canvas, DrawingController controller, DrawingElement elTopHit)
        {
            if (e.ChangedButton == MouseButton.Left)
            {
                if (elTopHit is ActionPoint)
                {
                    var actionPt = elTopHit as AddOpeningActionPoint;
                    ProcessActionPointClick(actionPt);
                }
            }
            //SetCursor(canvas, controller, elTopHit);

            //YingZ: This is placed here rather than in OnDimensionLockUpdated to prevent an event calling order bug.
            //ie, if we call DrawingControllersRefresh in OnDimensionLockUpdated, this will clear the dims from drawing
            //controllers but we are still wired to call the dim's OnMouseUp which will in turn try to re-draw itself
            //(if the lock icon is clicked) and result in a crash.
            //if (!_actionPointsSet)
            //{
            //    /*if (Mode == InsertPortalFrameToolMode.AdditionalBaysRequired)
            //    {
            //        Building bld = _planDrawingController.Environment.Building;
            //        if (bld == null)
            //            throw new Exception("Can not get valid reference to Building");
            //        int additionalBaysRequired = Math.Max(Environment.Validator.GetMinimumBaysRequiredForOpenLength(bld, (double)bld.Length) - bld.BayCount, 0);
            //        if (additionalBaysRequired == 0)
            //            OnToolFinished();
            //    }*/
            //    DrawingControllersRefresh();
            //}
        }

        /// <summary>
        /// Specifies whether insertion points will be placed between temporary supports, such 
        /// as mullions (TRUE) - or whether these will be ignored (FALSE).
        /// 
        /// Supplied by concrete implementations of the Add Opening Tool
        /// </summary>
        public abstract bool OpeningInsertionPointsAvoidSupports { get; }


        protected virtual bool GetOptionsAreValid()
        {
            if (this.OpeningOptionsViewModel == null)
                return true;

            return this.OpeningOptionsViewModel.IsValid;
        }

        protected virtual bool ValidateOptions()
        {
            // STEP 1: Lock drawing if we are on the first step and the assistant 
            //         panel options are incorrect
                bool unlockDrawing = (this.ToolStep == AddOpeningToolStep.Step2Confirm) || this.GetOptionsAreValid();

            // STEP 2: Lock or unlock the canvas
                if (unlockDrawing)
                {
                    if (this.GetWallsAreValid())
                        this.Environment.RequestDrawingCanvasLock(this, false, "");
                }
                else
                {
                    this.Environment.RequestDrawingCanvasLock(this, true, "You must fix the errors highlighted in the assistant panel before you can continue");
                }

            // RETURN: TRUE if the canvas is unlocked
            return unlockDrawing;
        }


        protected virtual bool GetWallsAreValid()
        {
            // STEP 1: Get reference to walls collection
                bool isValid = true;
                var building = this.Environment.Building;
                if (building == null) isValid = false;

            // STEP 2: Perform tests
                // 2a) TEST 1: Is there at least one wall in the building?
                if (isValid && (building.Walls.Count == 0))
                    isValid = false;

                // 2b) TEST 2: Is there at least one user-editable wall in the building?
                if (isValid)
                {
                    isValid = false;
                    foreach (var wall in building.Walls.GetValuesAs<Wall>())
                    {
                        if (wall.IsUserRelocatable)
                        {
                            isValid = true; // We have found at least one user editable wall
                            break;
                        }
                    }
                }

            // RETURN: Result of walls check
            return isValid;
        }

        protected virtual bool ValidateWalls()
        {
            if (this.Environment == null) return false;

            // STEP 1: Get reference to walls collection
                bool isValid = GetWallsAreValid();

            // STEP 2: Set canvas lock
                if (isValid)
                {
                    if (this.GetOptionsAreValid())
                        this.Environment.RequestDrawingCanvasLock(this, false, "");

                    this.ResetDefaultAssistantContent();
                } 
                else
                {
                    this.Environment.RequestDrawingCanvasLock(this, true, "You must add at least one wall before trying to insert an opening");
                    this.RaiseAssistantContentSet(
                        new AssistantContent("Cannot add an Opening", "There are no user editable walls in the building. To add an opening you must first add at least one wall.")
                        );
                }

            // RETURN: TRUE if walls are valid for adding an opening
            return isValid;
        }


        public override void OnToolActivated()
        {
            if (this.ToolStep == AddOpeningToolStep.Step1SelectInsertionPoint)
            {
                // Ensure that initialisation procedures for step 1 are run
                OnToolStepChanged(AddOpeningToolStep.UNSPECIFIED, AddOpeningToolStep.Step1SelectInsertionPoint);
            }
            else
            {
                // Set the tool back to step 1. This will in turn call OnToolStepChanged()
                this.ToolStep = AddOpeningToolStep.Step1SelectInsertionPoint;       
            }
        }


        public override void OnToolDeactivated()
        {
            //if (_planDrawingController != null)
            //{
            //    Building bld = _planDrawingController.Environment.Building;
            //    if (bld != null)
            //        _planDrawingController.Environment.EntityPropertyChanged -= HandleEntityPropertyChanged;

            //    //YingZ: The error style does not clear itself upon tool exit.
            //    if (_portalFrameInsertOptions != null)
            //        _portalFrameInsertOptions.ClearValidationResults();
            //}

            // TODO: Need more virtual methods: OnToolClosing() and OnToolClosed(). Common "closing" code such as this should go in those methods
            this.UnsubscribeToOpeningEvents();
            RestoreViewDirections();

            RaiseAssistantContentSet(null);

            RaiseToolFinished(new ToolFinishedArgs(null, null, ToolTerminatingMode.Deactivated));
        }

        private void UnsubscribeToOpeningEvents()
        {
            if (this.Opening == null)
                return;

            this.Opening.EntityPropertyChanged -= this.OnOpeningEntityPropertyChanged;
        }

        public override void OnToolFinished()
        {
            // TODO: Need more virtual methods: OnToolClosing() and OnToolClosed(). Common "closing" code such as this should go in those methods
            this.UnsubscribeToOpeningEvents();
            RestoreViewDirections();

            RaiseToolFinished(new ToolFinishedArgs(null, null, ToolTerminatingMode.Finished));
        }



        #endregion


        

        public override void ResetDefaultAssistantContent()
        {
            // STEP 1: Get assistant content (including options control) for the step
                AssistantContent content = null;
                switch (this.ToolStep)
                {
                    case AddOpeningToolStep.Step1SelectInsertionPoint:
                        content = GetAssistantContentForStep1();
                        if (content == null)
                            content = new AssistantContent(DEFAULTMODE_TITLE_STR, DEFAULTMODE_CONTENT_STR);
                        break;

                    case AddOpeningToolStep.Step2Confirm:
                        content = GetAssistantContentForStep2();
                        break;

                    default:
                        throw new Exception(String.Format("Unrecognised Tool Step (\"{0}\") in Add Opening Tool.", this.ToolStep));
                }

            // STEP 2: Apply assistant content
                this.RaiseAssistantContentSet(content, AssistantContentPriority.Required);

            // STEP 3: Determine whether the assistant content includes an Options ViewModel
                OpeningAddOptionsViewModel viewModel = null;
                if ((content != null) && (content.OptionsControl != null))
                {
                    var options = content.OptionsControl as OpeningAddOptions;
                    if (options != null)
                        viewModel = options.ViewModel;
                }
                this.OpeningOptionsViewModel = viewModel;

            // STEP 4: Validate onscreen options
                ValidateOptions();
        }

        public abstract bool RakingBeamInsertionPointsEnabled { get; }

        protected abstract AssistantContent GetAssistantContentForStep1();

        protected abstract AssistantContent GetAssistantContentForStep2();

        public abstract OpeningAddOptionsViewModel GetNewOptionsViewModel();


        public ModelAxisDirection OpeningYAnchor
        {
            get { return _openingYTopAnchor; }
            set
            {
                if (_openingYTopAnchor == value) return;


                if (_openingYTopAnchor == ModelAxisDirection.Top)
                    this.OpeningY = this.OpeningY;
                else
                    this.OpeningYTop = this.OpeningYTop;

                _openingYTopAnchor = value;

                OnPropertyChanged(C_PROPNAME_OpeningYAnchor);
                OnOpeningAttributeChanged();
            }
        }

        public int OpeningYTop
        {
            get
            {
                return (this.OpeningYAnchor == ModelAxisDirection.Top)
                           ? _openingYTop
                           : this.OpeningY + this.OpeningHeight;                 
            }
            set
            {
                if (_openingYTop == value) return;
                _openingYTop = value;
                
                OnPropertyChanged(C_PROPNAME_OpeningYTop);
                OnOpeningAttributeChanged();

                if (this.OpeningYAnchor == ModelAxisDirection.Top)
                    OnPropertyChanged(C_PROPNAME_OpeningY);
            }
        }

        public int OpeningY
        {
            get 
            {
                return (this.OpeningYAnchor == ModelAxisDirection.Bottom)
                           ? _openingY
                           : this.OpeningYTop - this.OpeningHeight;
            }
            set
            {
                if (_openingY == value) return;
                _openingY = value;

                OnPropertyChanged(C_PROPNAME_OpeningY);
                OnOpeningAttributeChanged();

                if (this.OpeningYAnchor == ModelAxisDirection.Bottom)
                    OnPropertyChanged(C_PROPNAME_OpeningYTop);
            }
        }


        public int OpeningHeight
        {
            get { return _openingHeight; }
            set
            {
                if (_openingHeight == value) 
                    return;

                _openingHeight = value;
                
                OnPropertyChanged(C_PROPNAME_OpeningHeight);
                OnOpeningAttributeChanged();
            }
        }


        public int OpeningWidth
        {
            get { return _openingWidth; }
            set
            {
                if (_openingWidth == value) 
                    return;

                _openingWidth = value;

                OnPropertyChanged(C_PROPNAME_OpeningWidth);
                OnOpeningAttributeChanged();
            }
        }



        /// <summary>
        /// Gets or sets the material definition that will be used with the opening. For fixed sized openings 
        /// (such as PA doors and windows) this definition will determine many of the physical attributes 
        /// of the opening (such as its width and height)
        /// </summary>
        public OpeningSupplierPart OpeningDefinition
        {
            get { return _openingDefinition; }
            set
            {
                if (_openingDefinition == value) 
                    return;

                _openingDefinition = value;

                OnPropertyChanged(C_PROPNAME_OpeningDefinition);
                OnOpeningAttributeChanged();
            }
        }


        protected void OnOpeningAttributeChanged()
        {
            // If any of the attreibutes associated with the "to be inserted" opening change (such as 
            // width/height etc) then we should refresh the drawing, which will in turn cause the 
            // ActionPoints to be recalculated.
            this.DrawingControllersRefresh();
        }


        /// <summary>
        /// Gets or sets the finish to use for flashings. Can be NULL to inherit building or wall default
        /// </summary>
        public MetalFinish FlashingFinish
        {
            get { return _flashingFinish; }
            set
            {
                if (_flashingFinish == value) return;
                _flashingFinish = value;
                
                OnPropertyChanged(C_PROPNAME_FlashingFinish);
                OnOpeningAttributeChanged();
            }
        }


        /// <summary>
        /// Gets or sets the finish to use for the opening itself
        /// </summary>
        public MetalFinish OpeningFinish
        {
            get { return _openingFinish; }
            set
            {
                if (_openingFinish == value) return;
                _openingFinish = value;
                
                OnPropertyChanged(C_PROPNAME_OpeningFinish);
                OnOpeningAttributeChanged();
            }
        }



        public Class OpeningClass
        {
            get
            {
                var className = this.OpeningClassName;
                return this.Environment.Classes.GetItem(className.DomainEID, className.Name);
            }
        }

        protected abstract CMFName OpeningClassName { get; }

        /// <summary>
        /// Returns TRUE if the type of opening that is to be added will be a fixed size opening
        /// </summary>
        public abstract bool OpeningIsFixedSize { get; }


        public virtual double OpeningWidthMin 
        {
            get { return 500.0; }
        }

        public virtual double OpeningWidthMax
        {
            get { return 5000.0; }
        }

        public virtual double OpeningHeightMin
        {
            get { return 250.0; }
        }

        public virtual double OpeningHeightMax
        {
            get
            {
                // TODO: Remove magic number here and replace with a head-height-clearance property on building
                return this.Environment.Building.RoofApexHeight - 500.0 - this.OpeningY;
            }
        }

        public virtual double OpeningYMax
        {
            get
            {
                // TODO: Remove magic number here and replace with a head-height-clearance property on building
                return this.Environment.Building.RoofApexHeight - 500.0 - this.OpeningHeight;
            }
        }

        /// <summary>
        /// Set to TRUE to include the actual opening part (door, window, roll-a-door curtain + tracks) 
        /// in the opening. If set to FALSE then the part will be flagged as "customer to supply"
        /// </summary>
        public bool IncludeOpeningInPartsList
        {
            get { return _includeOpeningInPartsList; }
            set
            {
                if (_includeOpeningInPartsList == value) 
                    return;

                _includeOpeningInPartsList = value;

                OnPropertyChanged("IncludeOpeningInPartsList");
                OnOpeningAttributeChanged();
            }
        }


        public Opening Opening
        {
            get { return this._opening; }
            set
            {
                if (this._opening == value) 
                    return;

                Entity.AssignEntityReferenceWithEvents(ref this._opening, value, OnOpeningEntityPropertyChanged);

                if (this.Selection != null)
                {
                    if (this._opening == null)
                        this.Selection.Clear();
                    else if (this._componentsSelected.Count == 0)
                        this.Selection.Add(_opening);
                    else
                        this.Selection[0] = _opening;
                }

                this.OnSelectionChanged();
            }
        }

        protected bool IgnoreOpeningEntityPropertyChange { get; set; }

        protected virtual void OnOpeningEntityPropertyChanged(Entity sender, EntityPropertyChangedArgs entityPropertyChangedArgs)
        {
            if (this.IgnoreOpeningEntityPropertyChange)
                return;

            if (this.ToolStep != AddOpeningToolStep.Step2Confirm)
                return;

            if (entityPropertyChangedArgs == null || entityPropertyChangedArgs.Property == null)
                return;

            var sourceOpening = entityPropertyChangedArgs.Entity as Opening;
            if (sourceOpening == null)
                return;

            switch (entityPropertyChangedArgs.Property.Name)
            {
                case Opening.C_PROPNAME_Width:
                    this.SyncOpeningAndToolWidth(sourceOpening);
                    break;

                case Opening.C_PROPNAME_Height:
                    this.SyncOpeningAndToolHeight(sourceOpening);
                    break;

                case Opening.C_PROPNAME_Definition:
                    this.OpeningDefinition = sourceOpening.Definition;
                    break;
            }
        }


 

        protected virtual AddOpeningActionPoint InitializeActionPoint(DrawingController controller, DrawingLayer drawingLayer, OpeningArgs args)
        {
            var point = new AddOpeningActionPoint(controller, args)
            {
                DrawingLayer = drawingLayer,
                IsInteractive = true,
                IsActive = true,
            };

            return point;
        }


        protected virtual void ProcessActionPointClick(AddOpeningActionPoint actionPoint)
        {
            // Check state
            if (Environment == null)
                return;

            if (actionPoint == null)
                return;

            // STEP 1: Initialise variables
                // Initialise opening-class-specific creation command.
                var createOpeningCommand = DoNewOpeningCreateCommand(actionPoint.CommandArgs);

                // TODO: Provide means for derived tools to manipulate sequence command and add additional (property set etc) commands. Will need reference to created opening
                Command command;
                
                if (actionPoint.CommandArgs.SupportToRemove == null)
                {
                    // No need for a sequence command
                    command = createOpeningCommand;
                } 
                else
                {
                    // Create sequence command to remove specified support and add opening
                    command = new SequenceCommand("Remove column and add opening", "", this.Environment, true);

                    var sequence = command as SequenceCommand;

                    var removeColumnCommand = new RemoveReplaceColumnCommand(
                        environment: this.Environment,
                        parentFrame: actionPoint.CommandArgs.SupportToRemove.SupportFrame,
                        supportPosition:actionPoint.CommandArgs.SupportToRemove.SupportPosition,
                        supportIsRemoved:true
                    );

                    sequence.AddCommand(removeColumnCommand);

                    sequence.AddCommand(createOpeningCommand);
                }

                command.Environment = this.Environment;
                command.ExecuteInBatch = true;
                command.Execute();

            this.Opening = createOpeningCommand.ResultOpening;

            this.ToolStep = AddOpeningToolStep.Step2Confirm;
        }




        protected virtual void GetActionPoints_Fill_EndWall(List<ActionPoint> result, DrawingController controller, DrawingLayer layer, Wall wall, bool avoidSupports)
        {
            // STEP 1: Initialise working variables / check args and abort if not 
            //         possible to continue
                var building = this.Environment.Building;
                var endWall = wall as EndWall;
                if (endWall == null) return;

            // STEP 1: Include existing openings
                var openingsByAnchors = wall.GetOpeningsByAnchors();
                foreach (var anchors in openingsByAnchors.Keys)
                {
                    GetActionPoints_Fill_AnchorPair(result, wall, anchors, controller, layer, avoidSupports, openingsByAnchors);
                }

            // STEP 2: Provide default insertion points for possible rear-awning, middle and front-awning 
            //         sections of an end wall.
                IAnchor end1Anchor = endWall.End1WallCorner;
                IAnchor end2Anchor = null;

                // 2a) Rear awning section of wall
                    if (endWall.IsExtendedToRearAwning && !endWall.IsContainedWithinRearAwning)
                    {
                        end2Anchor = endWall.PortalFrame.RearSupport as IAnchor;

                        GetActionPoints_Fill_AnchorPairEmpty(result, wall, end1Anchor, end2Anchor, controller, layer, avoidSupports, openingsByAnchors);

                        end1Anchor = end2Anchor;
                    }

                // 2b) Mandatory section of wall (within main building, or for walls contained 
                //     wholy within an awning)
                    end2Anchor = (endWall.IsExtendedToFrontAwning && !endWall.IsContainedWithinFrontAwning)
                                     ? endWall.PortalFrame.FrontSupport as IAnchor  // Stop at the front column of the main building. Step 2c will "complete" the action points
                                     : endWall.End2WallCorner;  // Stop at the end of the wall

                    GetActionPoints_Fill_AnchorPairEmpty(result, wall, end1Anchor, end2Anchor, controller, layer, avoidSupports, openingsByAnchors);

                // 2c) Front awning section of wall (which also extends rearward under the main building)
                    if (endWall.IsExtendedToFrontAwning && !endWall.IsContainedWithinFrontAwning)
                    {
                        end1Anchor = end2Anchor;
                        end2Anchor = endWall.End2WallCorner;

                        GetActionPoints_Fill_AnchorPairEmpty(result, wall, end1Anchor, end2Anchor, controller, layer, avoidSupports, openingsByAnchors);
                    }
        }



        protected virtual void GetActionPoints_Fill_SideWall(List<ActionPoint> result, DrawingController controller, DrawingLayer layer, Wall wall, bool avoidSupports)
        {
            var building = this.Environment.Building;

            IWallSupport supportPrev = null;
            var openingsByAnchors = wall.GetOpeningsByAnchors();

            for (int idx = wall.End1WallCorner.PortalFrame.Index; idx < wall.End2WallCorner.PortalFrame.Index; idx++)
            {
                var portalFrame = building.Frames.GetValueAs<PortalFrame>(idx);
                var portalFrameNext = building.Frames.GetValueAs<PortalFrame>(idx + 1);
                var gridlineZ = wall.AxisGridline;

                var support = WallCorner.FindWallCornerSupport(portalFrame, gridlineZ, false);
                var supportNext = WallCorner.FindWallCornerSupport(portalFrameNext, gridlineZ, false);

                var anchorPair = new AnchorPair(building.Frames[idx] as IAnchor, building.Frames[idx + 1] as IAnchor, wall.Axis);


                if ((support != null) && (supportNext != null) && !support.SupportIsSpan && !supportNext.SupportIsSpan)
                {
                    // We are not anywhere within a two bay span

                    // Add action points for each bay
                    GetActionPoints_Fill_AnchorPair(result, wall, anchorPair, controller, layer, avoidSupports, openingsByAnchors);

                    // Determine whether a two-bay span insertion point can be shown (with facility to remove column)
                    if (this.RakingBeamInsertionPointsEnabled && (support.SupportPositionCanBeSpanned && supportPrev != null))
                    {
                        var args = this.DoNewOpeningCreateCommandArgs(
                            wall: wall,
                            end1Anchor: supportPrev.SupportPortalFrame,
                            end2Anchor: supportNext.SupportPortalFrame,
                            previousOpening: null,
                            nextOpening: null,
                            supportToRemove:support
                        );

                        // Create an insertion point at this support
                        var point = this.InitializeActionPoint(
                            controller: controller,
                            drawingLayer: layer,
                            args:args
                        );
                        result.Add(point);
                    }
                }
                else if ((supportPrev != null) && (supportNext != null) && !supportNext.SupportIsSpan && !supportPrev.SupportIsSpan)
                {
                    // We appear to be midway through a two bay span (with a valid support on either side 
                    // of the "current" support). Fill anchor points within the two (previous/next bay) 
                    // anchors.

                    // Get anchor pair consisting of previous and next portal frames
                    var anchorPairSpan = new AnchorPair(building.Frames[idx - 1] as IAnchor, building.Frames[idx + 1] as IAnchor, wall.Axis);

                    // Generate anchor point(s) between the two frames (taking into account any openings 
                    // already located between them)
                    GetActionPoints_Fill_AnchorPair(result, wall, anchorPairSpan, controller, layer, avoidSupports, openingsByAnchors);
                }

                supportPrev = support;
            }
        }

        /// <summary>
        /// Adds all required insertion points between two anchors
        /// </summary>
        /// <param name="result"></param>
        /// <param name="wall"></param>
        /// <param name="anchors"></param>
        /// <param name="controller"></param>
        /// <param name="layer"></param>
        /// <param name="avoidSupports"></param>
        protected virtual void GetActionPoints_Fill_AnchorPair(List<ActionPoint> result, Wall wall, AnchorPair anchors, DrawingController controller, DrawingLayer layer, bool avoidSupports, OpeningsByAnchorsCollection openingsByAnchors)
        {
            OpeningGroup anchorOpenings;
            if (openingsByAnchors.TryGetValue(anchors, out anchorOpenings))
            {
                // Add multiple insertion points (between openings or an opening and the adjacent anchor)
                Opening previousOpening = null;
                for (int i = 0; i <= anchorOpenings.OpeningsCount; i++)
                {
                    OpeningArgs openingArgs = (i < anchorOpenings.OpeningsCount) 
                        ? anchorOpenings.OpeningsByOrder[i] 
                        : null;

                    var opening = openingArgs != null ? openingArgs.ResultOpening : null;
                    if (opening == null && (i < anchorOpenings.Count))
                    {
                        continue;
                    }

                    this.GetActionPoints_Fill_AnchorPairSubSection(result, wall, anchors, previousOpening, opening, controller, layer, avoidSupports);

                    previousOpening = opening;
                }
            }
            else
            {
                // There are no openings within the pair of anchors. Add a single insertion 
                // point (or, if avoidSupports is set, then as many insertion points as 
                // needed to place openings between existing supports)
                GetActionPoints_Fill_AnchorPairSubSection(result, wall, anchors, null, null, controller, layer, avoidSupports);
            }
        }



        /// <summary>
        /// Adds insertion points between either: a pair of anchor points, an opening and 
        /// an anchor point (within two anchors), or a pair of openings (within two anchors).
        /// </summary>
        /// <param name="result"></param>
        /// <param name="wall"></param>
        /// <param name="anchors"></param>
        /// <param name="previousOpening"></param>
        /// <param name="nextOpening"></param>
        /// <param name="controller"></param>
        /// <param name="layer"></param>
        /// <param name="avoidSupports"></param>
        protected virtual void GetActionPoints_Fill_AnchorPairSubSection(List<ActionPoint> result, Wall wall, AnchorPair anchors, Opening previousOpening, Opening nextOpening, DrawingController controller, DrawingLayer layer, bool avoidSupports)
        {
            // STEP 1: Check arguments
                var wallSpan = wall.WallSpan;
                if (wallSpan == null)
                    return;

            // STEP 2: Determine bounds of "SubSection" that the insertion point will be placed within
                double hMinAnchor = anchors.Anchor1.GetAnchorCoordinate(wall.GetEndDirection(WallEnd.End2));
                double hMinContainer = (previousOpening != null)
                    ? previousOpening.GetAnchorCoordinate(wall.GetEndDirection(WallEnd.End2))
                    : hMinAnchor;

                double hMaxAnchor = anchors.Anchor2.GetAnchorCoordinate(wall.GetEndDirection(WallEnd.End1));
                double hMaxContainer = (nextOpening != null)
                    ? nextOpening.GetAnchorCoordinate(wall.GetEndDirection(WallEnd.End1))
                    : hMaxAnchor;

            // STEP 3: Add insertion point(s)
                double hMinPrev = hMinContainer;
                int supportsFound = 0;

                if (avoidSupports)
                {
                    var supports = wallSpan.AllSupportsSorted;
                    foreach (var support in supports)
                    {
                        // 3a) Only place insertion points between intermediate mullions (ignore 
                        //     other vertical supports)
                        Mullion supportMullion = support as Mullion;
                        if (supportMullion == null)
                            continue;

                        var hMinSupport = wallSpan.Axis == ModelAxis.X
                                              ? support.SupportLeftXCoordinate
                                              : support.SupportRearZCoordinate;

                        var hMaxSupport = wallSpan.Axis == ModelAxis.X
                                              ? support.SupportRightXCoordinate
                                              : support.SupportFrontZCoordinate;


                        // If Support is not within the range we are interested in then skip it
                            if (
                                !(hMaxSupport > hMinPrev && hMinSupport < hMaxContainer)
                                || support == anchors.Anchor1
                                || support == anchors.Anchor2
                                )
                                continue;

                        // Check that opening will fit within the space allowed
                            // TODO: Check that opening will fit within the space allowed

                        double hOpeningCenter = (hMinPrev + hMinSupport) / 2.0;

                        var args = this.DoNewOpeningCreateCommandArgs(
                            wall: wall,
                            end1Anchor: anchors.Anchor1,
                            end2Anchor: anchors.Anchor2,
                            previousOpening: previousOpening,
                            nextOpening: nextOpening
                        );

                        args.SetEndAnchor(
                            end:WallEnd.End1, 
                            targetAnchor:anchors.Anchor1, 
                            offset: (hOpeningCenter - hMinAnchor - (args.Width / 2.0)), 
                            offsetIsLocked:true
                        );

                        // Create an insertion point at this support
                        var point = this.InitializeActionPoint(
                            controller: controller,
                            drawingLayer: layer,
                            args: args
                        );
                        result.Add(point);


                        supportsFound++;
                        hMinPrev = hMaxSupport;
                    }
                }

                if (supportsFound == 0)
                {
                    // TODO: Determine whether an insertion point will fit in the space provided
                    var args = this.DoNewOpeningCreateCommandArgs(
                        wall: wall,
                        end1Anchor: anchors.Anchor1,
                        end2Anchor: anchors.Anchor2,
                        previousOpening: previousOpening,
                        nextOpening: nextOpening
                    );

                    // Create an insertion point at this support
                    var point = this.InitializeActionPoint(
                        controller: controller,
                        drawingLayer: layer,
                        args: args
                    );
                    result.Add(point);

                } 
                else
                {
                    // Add trailing insertion point
                    double hOpeningCenter = (hMinPrev + hMaxContainer) / 2.0;

                    var args = this.DoNewOpeningCreateCommandArgs(
                        wall: wall,
                        end1Anchor: anchors.Anchor1,
                        end2Anchor: anchors.Anchor2,
                        previousOpening: previousOpening,
                        nextOpening: nextOpening
                    );

                    args.SetEndAnchor(
                        end:WallEnd.End2, 
                        targetAnchor:anchors.Anchor2, 
                        offset: (hMaxContainer - hOpeningCenter - (args.Width / 2.0)),
                        offsetIsLocked: true
                    );

                    // Create an insertion point at this support
                    var point = this.InitializeActionPoint(
                        controller: controller,
                        drawingLayer: layer,
                        args: args
                    );
                    result.Add(point);
                }

        }



        protected virtual void GetActionPoints_Fill_AnchorPairEmpty(List<ActionPoint> result, Wall wall, IAnchor anchor1, IAnchor anchor2, DrawingController controller, DrawingLayer layer, bool avoidSupports, OpeningsByAnchorsCollection openingsByAnchors)
        {
            if ((anchor1 == null) || (anchor2 == null)) 
                return;

            // Do not fill anchor pairs that have already been processed because they have an opening between them.
            var anchors = new AnchorPair(anchor1, anchor2, wall.Axis);
            if (openingsByAnchors.ContainsKey(anchors)) 
                return;


            GetActionPoints_Fill_AnchorPair(result, wall, anchors, controller, layer, avoidSupports, openingsByAnchors);
        }

        


        /// <summary>
        /// Get action points for entire drawing
        /// </summary>
        /// <param name="controller"></param>
        /// <returns></returns>
        protected virtual List<ActionPoint> GetActionPoints(DrawingController controller)
        {
            // STEP 1: Attempt to get cached result
                List<ActionPoint> result = new List<ActionPoint>();

            // STEP 2: Initialise variables for building result
                Building bld = this.Environment.Building;
                DrawingLayer layer = controller.DrawingLayers["openings"];

                bool avoidSupports = this.OpeningInsertionPointsAvoidSupports;

            // STEP 3: Add Side Wall Opening Insertion Points
                foreach (Wall wall in bld.Walls.GetValuesAs<Wall>())
                {
                    // Skip walls such as TopSideWalls and Gable Infills
                    if (!wall.IsUserRelocatable) 
                        continue;

                    // Call appropriate Action Point generation algorythm for side or end walls
                    switch (wall.Axis)
                    {
                        case ModelAxis.X:
                            GetActionPoints_Fill_SideWall(result, controller, layer, wall, avoidSupports);
                            break;
                        case ModelAxis.Z:
                            GetActionPoints_Fill_EndWall(result, controller, layer, wall, avoidSupports);
                            break;
                    }
                }

            // RETURN: A list of action points for the specified controller
            return result;
        }


        protected abstract OpeningCreateCommand DoNewOpeningCreateCommand(OpeningArgs args);

        protected abstract OpeningArgs DoNewOpeningCreateCommandArgs(Building building);


        protected virtual OpeningArgs DoNewOpeningCreateCommandArgs(Wall wall, IAnchor end1Anchor, IAnchor end2Anchor, Opening previousOpening, Opening nextOpening, double? openingWidth = null, double? openingHeight = null, double? openingY = null, ISupport supportToRemove = null, double end1AnchorOffset = 0, bool end1AnchorOffsetIsLocked = false, double end2AnchorOffset = 0, bool end2AnchorOffsetIsLocked = false)
        {
            // STEP 1: Instantiate appropriate subclass of OpeningCreateCommandArgs
                var args = DoNewOpeningCreateCommandArgs(wall.Building);

            // STEP 2: Fill command args
                DoFillOpeningCreateCommandArgs(args, wall, end1Anchor, end2Anchor, previousOpening, nextOpening, openingWidth, openingHeight, openingY, supportToRemove, end1AnchorOffset, end1AnchorOffsetIsLocked, end2AnchorOffset, end2AnchorOffsetIsLocked);

            // RETURN: Initialised Args
            return args;
        }


        protected virtual void DoFillOpeningCreateCommandArgs(OpeningArgs args, Wall wall, IAnchor end1Anchor, IAnchor end2Anchor, Opening previousOpening, Opening nextOpening, double? openingWidth, double? openingHeight, double? openingY, ISupport supportToRemove = null, double end1AnchorOffset = 0, bool end1AnchorOffsetIsLocked = false, double end2AnchorOffset = 0, bool end2AnchorOffsetIsLocked = false)
        {
            args.Wall = wall;

            args.SetEndAnchor(WallEnd.End1, targetAnchor: end1Anchor, offset: end1AnchorOffset, offsetIsLocked: end1AnchorOffsetIsLocked);
            args.SetEndAnchor(WallEnd.End2, targetAnchor: end2Anchor, offset: end2AnchorOffset, offsetIsLocked: end2AnchorOffsetIsLocked);

            args.PreviousOpening = previousOpening;
            args.NextOpening = nextOpening;

            args.OpeningClassName = this.OpeningClassName;
            args.OpeningDefinition = this.OpeningDefinition;
            args.FlashingFinish = this.FlashingFinish;
            args.OpeningFinish = this.OpeningFinish;

            args.SupportToRemove = supportToRemove;

            if (openingWidth != null)
                args.Width = openingWidth.Value;

            if (openingHeight != null)
                args.Height = openingHeight.Value;

            args.Y = (openingY != null) ? openingY.Value : this.OpeningY;

            args.IncludeOpeningInPartsList = this.IncludeOpeningInPartsList;
        }


        public void SyncOpeningAndToolProperties()
        {
            if (this.ToolStep != AddOpeningToolStep.Step2Confirm)
                return;

            //if (this.Selection == null || this.Selection.Count == 0)
            //    return;

            this.IgnoreOpeningEntityPropertyChange = true;
            this.DoSyncOpeningAndToolProperties();
            this.IgnoreOpeningEntityPropertyChange = false;
        }

        protected virtual void DoSyncOpeningAndToolProperties()
        {
            var opening = this.Opening;
            if (opening == null)
                return;

            this.SyncOpeningAndToolWidth(opening);
            this.SyncOpeningAndToolHeight(opening);
            this.OpeningDefinition = opening.Definition;
        }

        protected void SyncOpeningAndToolWidth(Opening opening)
        {
            if (!opening.Width.IsEQ(this.OpeningWidth, 1.0))
                this.OpeningWidth = (int)opening.Width;
        }

        protected void SyncOpeningAndToolHeight(Opening opening)
        {
            if (!opening.Height.IsEQ(this.OpeningWidth, 1.0))
                this.OpeningHeight = (int)opening.Height;
        }



        #region ISelectionSource Members

        public event SelectionChangedHandler SelectionChanged;

        protected void OnSelectionChanged()
        {
            // Ensure selection and result Opening are in sync
                var selectedOpening = (this.Selection != null && this.Selection.Count > 0)
                                          ? this.Selection[0] as Opening
                                          : null;
                if (selectedOpening != this.Opening)
                {
                    this.Opening = selectedOpening;
                    return;                
                }

            // Sync opening properties
                this.SyncOpeningAndToolProperties();

            // RAISE Event
            SelectionChangedHandler handler = SelectionChanged;
            if (handler != null) 
                handler(this);
        }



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
        /// External code cannot set / change selection by this tool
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
        /// Clear the selected opening.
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



        #region INotifyPropertyChanged Interface

        public event PropertyChangedEventHandler PropertyChanged;


        protected void OnPropertyChanged(string propertyName)
        {
            this.OnPropertyChanged(new PropertyChangedEventArgs(propertyName));
        }


        protected virtual void OnPropertyChanged(PropertyChangedEventArgs e)
        {
            // STEP 1: Raise event
                PropertyChangedEventHandler handler = PropertyChanged;
                if (handler != null) handler(this, e);

            // STEP 2: Propogate property changes to new opening if we 
            //         are in step 2
                if ((this.Opening != null) && (this.ToolStep == AddOpeningToolStep.Step2Confirm))
                {
                    CMFSimplePropertySetCommand cmd = null;

                    switch (e.PropertyName)
                    {
                        case C_PROPNAME_OpeningWidth:
                            if (!this.Opening.IsFixedSize)
                            {
                                cmd = new CMFSimplePropertySetCommand(
                                    "Change Opening Width", "",
                                    this.Opening,
                                    Opening.EntityType.PROPNAME_Width,
                                    this.OpeningWidth,
                                    PropertySetArgs.SystemSpecifiedValue
                                )
                                {
                                    Environment = this.Environment,
                                    ExecuteInBatch = true
                                };                                
                            }
                            break;

                        case C_PROPNAME_OpeningHeight:
                            if (!this.Opening.IsFixedSize)
                            {
                                cmd = new CMFSimplePropertySetCommand(
                                    "Change Opening Height", "",
                                    this.Opening,
                                    Opening.EntityType.PROPNAME_Height,
                                    this.OpeningHeight,
                                    PropertySetArgs.SystemSpecifiedValue
                                    )
                                          {
                                              Environment = this.Environment,
                                              ExecuteInBatch = true
                                          };
                            }
                            break;

                        case C_PROPNAME_OpeningY:
                        case C_PROPNAME_OpeningYTop:
                        case C_PROPNAME_OpeningYAnchor:
                            cmd = new CMFSimplePropertySetCommand(
                                "Change Opening Base Height", "",
                                this.Opening,
                                Opening.EntityType.PROPNAME_Y,
                                this.OpeningY,      // This will allways be correct, no matter whether we are using head height or base height
                                PropertySetArgs.SystemSpecifiedValue
                            )
                            {
                                Environment = this.Environment,
                                ExecuteInBatch = true
                            };                                
                            break;

                        case C_PROPNAME_OpeningDefinition:
                            cmd = new CMFSimplePropertySetCommand(
                                "Change Opening Type", "",
                                this.Opening,
                                Opening.EntityType.PROPNAME_Definition,
                                this.OpeningDefinition,
                                PropertySetArgs.SystemSpecifiedValue
                            )
                                {
                                    Environment = this.Environment,
                                    ExecuteInBatch = true
                                };
                            break;

                        case C_PROPNAME_OpeningFinish:
                            cmd = new CMFSimplePropertySetCommand(
                                "Change Opening Finish", "",
                                this.Opening,
                                Building.EntityType.PROPNAME_OpeningFinish,
                                this.OpeningFinish,
                                PropertySetArgs.SystemSpecifiedValue
                            )
                                {
                                    Environment = this.Environment,
                                    ExecuteInBatch = true
                                };
                            break;

                        case C_PROPNAME_FlashingFinish:
                            cmd = new CMFSimplePropertySetCommand(
                                "Change Opening Flashing Finish", "",
                                this.Opening,
                                Building.EntityType.PROPNAME_FlashingFinish,
                                this.FlashingFinish,
                                PropertySetArgs.SystemSpecifiedValue
                            )
                                {
                                    Environment = this.Environment,
                                    ExecuteInBatch = true
                                };
                            break;

                    }

                    if (cmd != null)
                        cmd.Execute();
                }
        }

        #endregion // INotifyPropertyChanged Interface


        #region Static Helper Methods


        public static MetalFinish GetInheritedMetalFinish(CMFEnvironment environment, ref MetalFinish cachedInstance, MetalFinish inheritableFinish, string titleTemplate = "Default ({0})", bool forceRefresh = false)
        {
            if (cachedInstance == null || forceRefresh)
            {
                MetalFinish.GetDefaultMetalFinish(ref cachedInstance, environment, Entity.InheritedValueEntityId, inheritableFinish, titleTemplate, forceRefresh);
            }

            return cachedInstance;
        }

        public static MetalFinish GetInheritedMetalFinish(ref MetalFinish cachedInstance, Entity source, string defaultFinishPropertyName, string titleTemplate = "Default ({0})", bool forceRefresh = false)
        {
            if (cachedInstance == null || forceRefresh)
            {
                var env = source.Environment;
                var defaultFinish = source.GetSimplePropertyValue<MetalFinish>(defaultFinishPropertyName, null);

                MetalFinish.GetDefaultMetalFinish(ref cachedInstance, source.Environment, Entity.InheritedValueEntityId, defaultFinish, titleTemplate, forceRefresh);
            }

            return cachedInstance;
        }







        #endregion // Static Helper Methods

    }
}
