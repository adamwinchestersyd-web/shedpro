using System;
using System.Collections.Generic;
using System.ComponentModel;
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
    public enum ShedLengthOption
    {
        DoNotIncreaseLength,
        IncreaseLengthBy,
        IncreaseLengthTo
    };

    public enum InsertPortalFrameToolMode
    {
        Normal,
        AdditionalBaysRequired
    };

    public class InsertPortalFrameToolStartArgs : ToolArgs
    {
        public InsertPortalFrameToolStartArgs(InsertPortalFrameToolMode launchingMode)
        {
            LaunchingMode = launchingMode;
        }

        public InsertPortalFrameToolMode LaunchingMode
        {
            get;
            private set;
        }
    }

    public class InsertPortalFrameTool : Tool, INotifyPropertyChanged
    {
        public event System.ComponentModel.PropertyChangedEventHandler PropertyChanged;

        #region Field Declarations

        private const int EDGE_X_OFFSET = 120;
        private const int INSERTIONPT_Z_OFFSET = 70;

        private List<ActionPoint> _actionPoints = new List<ActionPoint>();
        private bool _actionPointsSet;
        private PlanDrawingController _planDrawingController;

        private PortalFrameInsertOptions _portalFrameInsertOptions;
        private AdditionalBaysRequiredOptions _additionalBaysRequiredOptions;
        private ShedLengthOption _shedLengthOption = ShedLengthOption.DoNotIncreaseLength;

        private int _increaseShedLengthBy;
        private int _increaseShedLengthTo;

        private bool _canInsertPortalFrame = true;
        private const string DEFAULTMODE_TITLE_STR = "Insert Portal Frame";
        private const string DEFAULTMODE_CONTENT_STR = "Select the location where you would like to insert a portal frame.\n\n" +
                                                     "Bays must have their size unlocked before you can devide them. " +
                                                     "Click the lock icon on the bay's dimension to toggle the locked / unlocked state.";
        private const string DEFAULTMODE_ERR_STR = "\n\n" + "Warning\n" + "All bays are currently locked, no portal frame can be added in this State. " +
                                                  "Please elect to increase the building length or unlock at least one bay to enable editing.";

        string ADDITIONALBAYMODE_CONTENT_STR_BLOCKA = "All of the unlocked bays are already as large as the current wind code allows. " +
                                                        "In order to enlarge the shed you will need to insert ";
        string ADDITIONALBAYMODE_CONTENT_STR_BLOCKB = "Select where you would like to insert the bay by clicking on the plan.";
        string ADDITIONALBAYMODE_CONTENT_STR_BLOCKC = "All of the bays are locked. You need to unlock one or more bays in order to insert new ones";
        #endregion



        #region constructors

        public InsertPortalFrameTool()
            : base()
        {
            _icon = App.Current.Resources["icon_toolbox_building_insertportalframetool"] as DrawingImage;
        }

        #endregion



        #region Properties


        public override string Label
        {
            get { return "Add Bay"; }
        }

        public override string Description
        {
            get { return "Insert a bay/portal frame at a specified position along the building"; }
        }

        public int IncreaseShedLengthBy
        {
            get { return _increaseShedLengthBy; }
            set
            {
                if (value <= 0)
                    throw new Exception("Value must be larger than 0!");

                if (value != _increaseShedLengthBy)
                {
                    _increaseShedLengthBy = value;
                }
                OnPropertyChanged("IncreaseShedLengthBy");
            }
        }

        public int IncreaseShedLengthTo
        {
            get { return _increaseShedLengthTo; }
            set
            {
                if (_planDrawingController != null)
                {
                    Building bld = _planDrawingController.Environment.Building;
                    if (value <= bld.Length)
                        throw new Exception("Value must be larger than " + bld.Length + " !");
                }

                if (value != _increaseShedLengthTo)
                {
                    _increaseShedLengthTo = value;
                    OnPropertyChanged("IncreaseShedLengthTo");
                }
            }
        }

        public ShedLengthOption ShedLengthOption
        {
            get { return _shedLengthOption; }
            set
            {
                if (value != _shedLengthOption)
                {
                    _shedLengthOption = value;
                    SetupActionPoints();
                    OnPropertyChanged("ShedLengthOption");
                    DrawingControllersRefresh();
                }
            }
        }

        private InsertPortalFrameToolMode Mode
        {
            get
            {
                InsertPortalFrameToolStartArgs args = ActivationArgs as InsertPortalFrameToolStartArgs;
                if (args == null)
                    return InsertPortalFrameToolMode.Normal;
                else
                    return args.LaunchingMode;
            }
        }

        protected void OnPropertyChanged(string name)
        {
            System.ComponentModel.PropertyChangedEventHandler handler = PropertyChanged;
            if (handler != null)
                handler(this, new PropertyChangedEventArgs(name));
        }

        //BE WARE - fairly expensive loop behind the scene.
        

        #endregion



        #region Event handling

        public override void OnDimensionsBuilding(BuildingModel.Component component, DimensionBuildEventArgs e)
        {
            //Do nothing
        }

        public override void OnDrawingBuild(DrawingController controller, DrawingCanvas canvas)
        {
            if (controller.GetType() == typeof(PlanDrawingController))
            {
                if (!_actionPointsSet)
                {
                    SetupActionPoints();

                    foreach (ActionPoint pt in _actionPoints)
                    {
                        if (pt.IsActive)
                            controller.AddDrawingElement(pt);
                    }
                }
            }            
        }

        public override void OnDrawingElementAdd(DrawingElement element, DrawingCanvas canvas, DrawingController controller, ref bool cancelAdd)
        {
            //Grey out all the dimensions - TODO enable the lock icons...
            if (element is DimensionBase)
            {
                DimensionBase dim = element as DimensionBase;

                //TODO: FIX THIS - no longer works because all dim has 'Grid' as Linked Component and a name based on gridlines...
                if (/*dim.LinkedComponent is PortalFrame &&*/ dim.Name.ToLower() == "bayleft")  
                {
                    dim.InteractiveRegions = DimensionRegion.DimensionLockIcon;
                    dim.DrawingRegions = DimensionRegion.DimensionBody | DimensionRegion.DimensionLockIcon | DimensionRegion.DimensionText;
                }
                else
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
            
        }

        public override void OnMouseUp(MouseButtonEventArgs e, DrawingCanvas canvas, DrawingController controller, DrawingElement elTopHit)
        {
            if (e.ChangedButton == MouseButton.Left)
            {
                if (elTopHit is ActionPoint)
                {
                    ActionPoint actionPt = elTopHit as ActionPoint;
                    ProcessActionPointClick(actionPt);
                }
            }
            //SetCursor(canvas, controller, elTopHit);

            //YingZ: This is placed here rather than in OnDimensionLockUpdated to prevent an event calling order bug.
            //ie, if we call DrawingControllersRefresh in OnDimensionLockUpdated, this will clear the dims from drawing
            //controllers but we are still wired to call the dim's OnMouseUp which will in turn try to re-draw itself
            //(if the lock icon is clicked) and result in a crash.
            if (!_actionPointsSet)
            {
                /*if (Mode == InsertPortalFrameToolMode.AdditionalBaysRequired)
                {
                    Building bld = _planDrawingController.Environment.Building;
                    if (bld == null)
                        throw new Exception("Can not get valid reference to Building");
                    int additionalBaysRequired = Math.Max(Environment.Validator.GetMinimumBaysRequiredForOpenLength(bld, (double)bld.Length) - bld.BayCount, 0);
                    if (additionalBaysRequired == 0)
                        OnToolFinished();
                }*/
                DrawingControllersRefresh();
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
                    throw new Exception("InsertPortalFrameTool: _planDrawingController not avaliable!");

                Building bld = _planDrawingController.Environment.Building;
                if (bld != null)
                    _planDrawingController.Environment.EntityPropertyChanged += HandleEntityPropertyChanged;

            // STEP 2: Set upassistant option and default assistant content
                // 1a) Init values for databinding
                IncreaseShedLengthBy = 3800;
                IncreaseShedLengthTo = (int)(bld.Length + 4000);
                // 1b) Set content
                ResetDefaultAssistantContent();


            // STEP 3: Set up the insertion points              
                _actionPointsSet = false;
                DrawingControllersRefresh();            
        }


        public override void OnToolDeactivated()
        {
            if (_planDrawingController != null)
            {
                Building bld = _planDrawingController.Environment.Building;
                if (bld != null)
                    _planDrawingController.Environment.EntityPropertyChanged -= HandleEntityPropertyChanged;

                //YingZ: The error style does not clear itself upon tool exit.
                if (_portalFrameInsertOptions != null)
                    _portalFrameInsertOptions.ClearValidationResults();
            }

            RaiseAssistantContentSet(null);

            RaiseToolFinished(new ToolFinishedArgs(null, null, ToolTerminatingMode.Deactivated));
        }

        public override void OnToolFinished()
        {
            RaiseToolFinished(new ToolFinishedArgs(null, null, ToolTerminatingMode.Finished));
        }

        /*
        private void OnDimensionLockUpdated(Entity sender, DimensionLockUpdatedArgs e)
        {
            if ((e.Component is PortalFrame && e.DimensionName.ToLower() == "bayleft"))
            {
                _actionPointsSet = false;
            }
        }*/


        private void HandleEntityPropertyChanged(Entity sender, EntityPropertyChangedArgs e)
        {
            ForeSite.Designer.BuildingModel.Component cpo = e.Entity as ForeSite.Designer.BuildingModel.Component;

            if (cpo != null)
            {
                if ((cpo is ForeSite.Designer.BuildingModel.Grid && e.Property.Name == DimensionedComponent.EntityType.PROPNAME_DimensionsLocked &&
                     e is CollectionPropertyChangedArgs && (e.Flags & PropertySetArgs.SystemSpecifiedValue) != PropertySetArgs.SystemSpecifiedValue) ||
                   (cpo is ForeSite.Designer.BuildingModel.Building && (e.Property.Name == Building.EntityType.PROPNAME_Length || e.Property.Name == Building.EntityType.PROPNAME_Width)) ||
                   (cpo is ForeSite.Designer.BuildingModel.PortalFrame && e.Property.Name == PortalFrame.EntityType.PROPNAME_Offset))
                {
                    _actionPointsSet = false;
                }
            }
        }

        #endregion



        #region Helper methods


        public String getADDITIONALBAYMODE_TITLE_STR(int additionalBaysRequired)
        {
            if (additionalBaysRequired <= 0)
                return "Extra bay needed!";
            else if (additionalBaysRequired == 1)
                return "An extra bay is needed!";
            else
                return additionalBaysRequired + " Extra bays needed!";
        }

        public String getADDITIONALBAYMODE_CONTENT_STR(int additionalBaysRequired)
        {
            if (additionalBaysRequired <= 0)
                return ADDITIONALBAYMODE_CONTENT_STR_BLOCKC;
            else if (additionalBaysRequired == 1)
                return ADDITIONALBAYMODE_CONTENT_STR_BLOCKA + "an extra bay.\n\n" + ADDITIONALBAYMODE_CONTENT_STR_BLOCKB;
            else
                return ADDITIONALBAYMODE_CONTENT_STR_BLOCKA + additionalBaysRequired + " extra bays.\n\n" + ADDITIONALBAYMODE_CONTENT_STR_BLOCKB;
        }

        public override void ResetDefaultAssistantContent()
        {
            AssistantContent content = null;

            switch (Mode)
            {
                case InsertPortalFrameToolMode.AdditionalBaysRequired:
                    {
                        Building bld = _planDrawingController.Environment.Building;
                        if (bld == null)
                            throw new Exception("Can not get valid reference to Building");

                        GridDimension bldLengthDim = bld.GetDimensionInstance("Length", null) as GridDimension;

                        int openBays = bld.BayCount - bld.LockedBaysCount;
                        int functionalOpenBays = bld.BayCount - bld.FixedBaysCount; 
                        double windCodeConformingBldLength = Environment.Validator.GetMaximumLengthForCurrentOpenBays(bld);
                        int additionalBaysRequired = Math.Max(Environment.Validator.GetMinimumBaysRequiredForOpenLength(bld, (double)bld.Length) - bld.BayCount, 0);

                        _additionalBaysRequiredOptions = new AdditionalBaysRequiredOptions(this, bldLengthDim, windCodeConformingBldLength, openBays);

                        content = new AssistantContent(getADDITIONALBAYMODE_TITLE_STR(additionalBaysRequired),
                                                       getADDITIONALBAYMODE_CONTENT_STR(additionalBaysRequired),
                                                       _additionalBaysRequiredOptions,
                                                       AssistantContentStyle.Error,
                                                       true);
                    }
                    break;

                case InsertPortalFrameToolMode.Normal:
                    {
                        if (_portalFrameInsertOptions == null)
                            _portalFrameInsertOptions = new PortalFrameInsertOptions(this);
                        if (!_canInsertPortalFrame)
                        {
                            content = new AssistantContent(
                                     DEFAULTMODE_TITLE_STR, DEFAULTMODE_CONTENT_STR + DEFAULTMODE_ERR_STR, _portalFrameInsertOptions, AssistantContentStyle.Normal, true);
                        }
                        else
                        {
                            content = new AssistantContent(
                                    DEFAULTMODE_TITLE_STR, DEFAULTMODE_CONTENT_STR, _portalFrameInsertOptions, AssistantContentStyle.Normal, true);
                        }
                    }
                    break;

                default:
                    throw new Exception("Unhandled InsertPortalFrameToolMode");
            }

            this.RaiseAssistantContentSet(content, AssistantContentPriority.Required);
        }

        private void AddActionPointToList(double xPos, double zPos, ForeSite.Designer.BuildingModel.Component leftNeighbour, ModelAxisDirection orientation)
        {
            DrawingLayer layer = _planDrawingController.DrawingLayers["building"];

            if (orientation == ModelAxisDirection.Rear)
                zPos = -zPos;

            ActionPoint newPoint = null;
            newPoint = new ExteriorInsertionArrow(
                new ModelPoint(xPos, 0, zPos),
                orientation,
                leftNeighbour);

            if (newPoint != null)
            {
                //newPoint.PointOrigin2D = _planDrawingController.ToDrawingPoint(newPoint.PointOrigin);
                newPoint.DrawingLayer = layer;
                newPoint.IsActive = true;
                _actionPoints.Add(newPoint);
            }
        }

        private void SetupActionPoints()
        {
            _actionPointsSet = true;
            _actionPoints.Clear();
            Building bld = _planDrawingController.Environment.Building;
            DrawingLayer layer = _planDrawingController.DrawingLayers["building"];

            //TODO: need to take into consideration stuff such as walls, openings etc when those sections of codes are done!!!
            double x = 0;
            double z = (bld.Width / 2) + INSERTIONPT_Z_OFFSET;

            bool buildingLengthLocked = bld.IsGridDimensionLocked("Length");
            bool allBaysLocked = true;
            for(int i = 1; i < bld.Frames.Count; i++)
            {
                if (!((PortalFrame)bld.Frames[i]).IsGridDimensionLocked("BayLeft"))
                {
                    allBaysLocked = false;
                    break;
                }
            }

            if(allBaysLocked && _shedLengthOption == ShedLengthOption.DoNotIncreaseLength)
            {
                if (_canInsertPortalFrame)
                    _canInsertPortalFrame = false;

                ResetDefaultAssistantContent();
            }
            else
            {
                if (!_canInsertPortalFrame)
                    _canInsertPortalFrame = true;

                ResetDefaultAssistantContent();

                DimensionedComponent rightNeighbour = null;
                for (int i = -1; i < bld.Frames.Count; i++) //Taking into consideration the first and last
                {
                    if (i == -1)
                    {
                        rightNeighbour = (PortalFrame)bld.Frames[i + 1];
                        x = -EDGE_X_OFFSET;
                        AddActionPointToList(x, z, rightNeighbour, ModelAxisDirection.Front);
                        AddActionPointToList(x, z, rightNeighbour, ModelAxisDirection.Rear);
                    }
                    else if (i == bld.Frames.Count - 1)
                    {
                        rightNeighbour = null;
                        x = bld.Length + EDGE_X_OFFSET;
                        AddActionPointToList(x, z, rightNeighbour, ModelAxisDirection.Front);
                        AddActionPointToList(x, z, rightNeighbour, ModelAxisDirection.Rear);
                    }
                    else
                    {
                        rightNeighbour = (PortalFrame)bld.Frames[i + 1];
                        x = ((PortalFrame)bld.Frames[i]).RightXCoordinate + (((PortalFrame)bld.Frames[i + 1]).Offset - ((PortalFrame)bld.Frames[i]).RightXCoordinate) / 2;

                        if (!rightNeighbour.IsGridDimensionLocked("BayLeft"))
                        {
                            AddActionPointToList(x, z, rightNeighbour, ModelAxisDirection.Front);
                            AddActionPointToList(x, z, rightNeighbour, ModelAxisDirection.Rear);
                        }
                    }
                }
            }

            
        }

        private void ProcessActionPointClick(ActionPoint actionPoint)
        {
            // Check state
            if (Environment == null)
                return;

            // STEP 1: Initialise variables
                //Note: portalFrame is allowed to be null here. eg the last insertion point just outside
                //the shed boundary will NOT have an associated portal frame
                PortalFrame portalFrameClicked = actionPoint.LinkedComponent as PortalFrame;

                // Get reference to top level Building object
                Building bld = Environment.Building;


                Command command = null;
                SequenceCommand sequenceCommand = new SequenceCommand("Add Portal Frame", "", Environment, true);
                //PropertySetArgs defaultArgs = PropertySetArgs.SystemSpecifiedValue;// | PropertySetArgs.BypassValidation;

            // STEP 2: Determine insertion index 
                int newFrameIndex = (portalFrameClicked != null) ? portalFrameClicked.Index : bld.Frames.Count;

                command = new PortalFrameCreateCommand("InsertPortalFrame", "Insert new portal frame", bld, newFrameIndex);
                sequenceCommand.AddCommand(command);

            // STEP 3: Increase shed length if requests
                bool increaseLength = false;
                int newLength = 0;
                switch (_shedLengthOption)
                {
                    case ShedLengthOption.IncreaseLengthBy:
                        if (_portalFrameInsertOptions.IncreaseLengthByInputHasError) //There's an input error, don't proceed any further
                            return;

                        increaseLength = true;
                        newLength = (int)(bld.Length + IncreaseShedLengthBy);
                        break;

                    case ShedLengthOption.IncreaseLengthTo:
                        if (_portalFrameInsertOptions.IncreaseLengthToInputHasError) //There's an input error, don't proceed any further
                            return;

                        increaseLength = true;
                        newLength = IncreaseShedLengthTo;
                        break;

                    default:
                        break;
                }

                if (increaseLength)
                {
                    DimensionBase bldLengthDim = bld.GetDimensionInstance("Length", null);
                    command = new GridDimensionLengthSetCommand(
                                    "Increase building length",
                                    "",
                                    bldLengthDim as GridDimension,
                                    newLength,
                                    true,
                                    PropertySetArgs.UserSpecifiedValue,
                                    this.Environment,
                                    true
                                );

                    sequenceCommand.AddCommand(command);
                }

                //bld.Grid.DeleteAGridlineTest();
            
            // STEP 4: Execute command sequence (optional shed length set and 
            //         then portal frame insert)
                sequenceCommand.Execute();

                if ((sequenceCommand.Result & OperationResult.Success) == OperationResult.Success)
                {
                    if ((Environment != null) && (Environment.CommandQueue != null))
                        Environment.CommandQueue.AddCommand(sequenceCommand);
                }
                else
                {
                    //TODO: add a failure message popup here
                }

            // STEP 5: Clean up and finish tool
                _actionPointsSet = false;

                switch (Mode)
                {
                    case InsertPortalFrameToolMode.Normal:
                        OnToolFinished(); //end
                        break;

                    case InsertPortalFrameToolMode.AdditionalBaysRequired:
                        int openBays = bld.BayCount - bld.FixedBaysCount;
                        int additionalBaysRequired = Math.Max(Environment.Validator.GetMinimumBaysRequiredForOpenLength(bld, (double)bld.Length) - bld.BayCount, 0);
                        if(additionalBaysRequired == 0)
                            OnToolFinished();
                        break;

                    default:
                        throw new Exception("Unhandled InsertPortalFrameToolMode");
                }                
        }

        public override void SetCursor(DrawingCanvas canvas, DrawingController controller, DrawingElement elTopHit)
        {
            base.SetCursor(canvas, controller, elTopHit);
        }

        #endregion




    }
}
