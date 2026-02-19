using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Printing;
using System.Windows.Markup;
using System.Windows.Threading;
using ForeSite.CMF.AccessControl;
using ForeSite.CMF.Entities.Quotations;
using ForeSite.Designer.Commanding;
using ForeSite.Designer.MaterialList;
using ForeSite.UI;
using Resolv.CMF.Commanding;

using ForeSite.Designer;
using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.BuildingValidation;

using ForeSite.Designer.Drawing;
using ForeSite.Designer.Tools;
using ForeSite.Designer.Dimensioning;
using ForeSite.Presentation.Printing;
using ForeSite.Presentation.Controls.UI;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.UI;
using Resolv.CMF.UI.WPF;
using Resolv.CMF.UI.WPF.Diagnostic;
using Resolv.Extensions.System.IO;
using Resolv.Extensions.System.UI;
using Component = ForeSite.Designer.BuildingModel.Component;
using Path = System.IO.Path;


namespace ForeSite.Presentation.DocumentControls
{
    public class DrawingControllerInfo
    {
        public DrawingController DrawingController { get; set; }
        public bool ZoomIsActive { get; set; }
        public bool IsVisible { get; set; }
    }


    public class QuotationLineItemTextDecorationsValueConverter : MarkupExtension, IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool)
            {
                return DoConvert((bool) value);
            }

            QuotationLineItem lineItem = value as QuotationLineItem;
            if (lineItem != null)
            {
                return DoConvert(lineItem.IsExcluded);
            }

            return null;
        }

        private TextDecorationCollection DoConvert(bool isExcludedPropertyValue)
        {
            return isExcludedPropertyValue ? TextDecorations.Strikethrough : null;
        }


        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return null;
        }


        /// <summary>
        /// MarkupExtension override. Provide self as value (so that this ValueConverter 
        /// can be used without being added as a resource)
        /// </summary>
        /// <param name="serviceProvider"></param>
        /// <returns></returns>
        public override object ProvideValue(IServiceProvider serviceProvider)
        {
            return this;
        }
    }



    /// <summary>
    /// Interaction logic for BuildingDesignViewer.xaml
    /// </summary>
    //public partial class BuildingDesignViewer : UserControl, Resolv.CMF.Commanding.ICommandSource, IValidationSource, IPanelsSource, IAssistantSource
    public partial class BuildingDesignViewer : UserControl, IPanelsSource, IAssistantSource, IZoomableDocument
    {
        public static readonly DependencyPropertyKey MessageVisibilityPropertyKey =
            DependencyProperty.RegisterReadOnly(
                "MessageVisibility",
                typeof(Visibility),
                typeof(BuildingDesignViewer),
                new FrameworkPropertyMetadata(Visibility.Collapsed, FrameworkPropertyMetadataOptions.None)
            );
        public static readonly DependencyProperty MessageVisibilityProperty =
            MessageVisibilityPropertyKey.DependencyProperty;


        public static readonly DependencyProperty MessageProperty =
            DependencyProperty.Register(
                "Message",
                typeof(Message),
                typeof(BuildingDesignViewer),
                new UIPropertyMetadata((Message)null, OnMessagePropertyChanged)
            );

        private static void OnMessagePropertyChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
        {
            BuildingDesignViewer viewer = dependencyObject as BuildingDesignViewer;
            if (viewer == null)
                return;

            Message message = e.NewValue as Message;

            viewer.MessageVisibility = (message != null) ? Visibility.Visible : Visibility.Collapsed;

        }


        public static readonly DependencyProperty QuotationPublishControlsVisibilityProperty =
            DependencyProperty.Register(
                "QuotationPublishControlsVisibility",
                typeof(Visibility),
                typeof(BuildingDesignViewer),
                new UIPropertyMetadata(Visibility.Collapsed)
            );


        /// <summary>
        /// Gets or sets whether the building is editable. When set to non-editable, editing controls will be disabled
        /// </summary>
        public static readonly DependencyProperty BuildingIsEditableProperty =
            DependencyProperty.Register(
                "BuildingIsEditable",
                typeof(Boolean),
                typeof(BuildingDesignViewer),
                new UIPropertyMetadata(true)
            );


        /// <summary>
        /// Gets or sets whether the pricing tab is visible. By default this property is 
        /// automatically assigned based on user permissions.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        public static readonly DependencyProperty PricingVisibilityProperty =
            DependencyProperty.Register(
                "PricingVisibility",
                typeof(Visibility),
                typeof(BuildingDesignViewer),
                new UIPropertyMetadata(Visibility.Collapsed)
            );

        /// <summary>
        /// Gets or sets whether the parts list is visible. By default this property is 
        /// automatically assigned based on user permissions.
        /// </summary>
        /// <remarks>
        /// 
        /// </remarks>
        public static readonly DependencyProperty PartsListVisibilityProperty =
            DependencyProperty.Register(
                "PartsListVisibility",
                typeof(Visibility),
                typeof(BuildingDesignViewer),
                new UIPropertyMetadata(Visibility.Collapsed)
            );

        /// <summary>
        /// Gets or sets whether the "sell price" column in the parts list is visible. By 
        /// default this property is set by user permissions.
        /// </summary>
        public static readonly DependencyProperty PartsListPricingIsVisibleProperty =
            DependencyProperty.Register(
                "PartsListPricingIsVisible",
                typeof(bool),
                typeof(BuildingDesignViewer),
                new UIPropertyMetadata(false)
            );

        /// <summary>
        /// Gets or sets whether "cost price" column in the parts list is visible. By default 
        /// this property is set by user permissions.
        /// </summary>
        public static readonly DependencyProperty PartsListCostPricingIsVisibleProperty =
            DependencyProperty.Register(
                "PartsListCostPricingIsVisible",
                typeof(bool),
                typeof(BuildingDesignViewer),
                new UIPropertyMetadata(false)
            );


        #region Field and Constant Declarations

        //private string _toolboxDefaultToolName = "PointerTool";
        //private string _toolboxAwningToolName = "AwningTool";
        //private string _toolboxColumnToolName = "RemoveReplaceColumnTool";
        //private string _toolboxPortalFrameToolName = "InsertPortalFrameTool";

        private Toolbox _toolbox;

        private DrawingController _dctElevation = null;
        private DrawingController _dctPlan = null;

        private BuildingDesignEnvironment _environment = null;

        //private SavedPrintSetting _printSettings = new SavedPrintSetting();

        //private CommandQueue _commandQueue = null;
        //private Validator _validator = null;
        //private ValidationMessageCollection _validationMessages = null;

        private PanelMetaDataCollection _panelsInfo = null;

        // Stores the size of the grid row that the elevation panel resides within. Updated 
        // only when elevation is hidden
        private double _elevationHeightLastVisible = 75;    // Percent of free space

        // Stores the size of the grid column that the side panel resides within. Updated 
        // only when side panel is hidden
        private double _sidePanelWidthLastVisible = 250;    // Pixels

        private string _prevSideTabItem;

        #endregion // Field and Constant Declarations


        #region Constructors

        public BuildingDesignViewer()
        {
            _panelsInfo = new PanelMetaDataCollection();

            _panelsInfo.Add("assistant", "Assistant", "Provides instructions on how to use the program and guides you through many common tasks", App.Current.Resources["icon_toolbar_panel_assistant"] as ImageSource);
            _panelsInfo.Add("properties", "Properties", "Allows you to change properties of parts of the building, such as colour/finish and sizes", App.Current.Resources["icon_toolbar_panel_properties"] as ImageSource);
            _panelsInfo.Add("errors", "Errors", "Displays any errors in the current building design and suggests solutions to remedy the problems", App.Current.Resources["icon_toolbar_panel_errors"] as ImageSource);
            _panelsInfo.Add("elevation", "Elevation", "Front, rear, or side view of the building", App.Current.Resources["icon_toolbar_panel_elevation"] as ImageSource);

            this._zoomMode = ZoomMode.FixedFactor;

            InitializeComponent();

            OrthographicDrawingController odct = _dctElevation as OrthographicDrawingController;

            ctrlElevationViewDirection.ElevationViewDirectionButtonEvent += new ElevationViewDirectionButtonEventHandler(ElevationViewDirectionButtons_ButtonClick);
            odct.ViewDirectionChanged += new ViewDirectionChangedEventHandler(ctrlElevationViewDirection.UpdateElevationViewDirection);
        }

        #endregion Constructors

        

        #region GridSplitter Resizing Fix HACK
        /* The following property and Binding update are necessary to fix an 
         * issue whereby users can resize fixed-size Grid columns/rows 
         * indefinitely - causing content to disappear off the 
         * window/page/usercontrol. MaxWidth for the fixed column is bound 
         * to a changeable property that takes into account the smallest 
         * possible size of the other columns.
         */

        public double SecondaryPaneMaxWidth
        {
            get
            {
                return Math.Max(
                    this.RootGrid.ActualWidth - this.RootGrid.ColumnDefinitions[0].MinWidth - this.RootGrid.ColumnDefinitions[1].MinWidth,
                    0
                    );
            }
        }

        protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
        {
            base.OnRenderSizeChanged(sizeInfo);

            // Refresh Binding
            RootGrid.ColumnDefinitions[2].GetBindingExpression(ColumnDefinition.MaxWidthProperty).UpdateTarget();
        }

        #endregion



        #region Public Interface




        #region UI Properties for Binding

        /// <summary>
        /// Determines whether the building should be editable, and sets a message explaining why 
        /// it is not editable in cases where the building is locked
        /// </summary>
        public void RefreshBuildingIsEditable()
        {
            const string C_MESSAGECODE_BUILDING_LOCKED_PUBLISHED_QUOTE = "BuildingLocked.PublishedQuote";

            bool buildingHasQuote = (this.Environment.PublishedQuotation != null);
            if (buildingHasQuote)
            {
                this.BuildingIsEditable = false;
                this.Message = new Message(MessageType.Information, "Building is Locked", "This building is locked to prevent further modifications because a quotation has been generated. To modify this design, save it as a new design and modify the copy", C_MESSAGECODE_BUILDING_LOCKED_PUBLISHED_QUOTE);
            }
            else
            {
                this.BuildingIsEditable = true;
                if (this.Message != null && this.Message.Code == C_MESSAGECODE_BUILDING_LOCKED_PUBLISHED_QUOTE)
                {
                    this.Message = null;
                }
            }

        }

        public void RefreshPublishedQuotationDisplay()
        {
            if (this.Environment.PublishedQuotation != null)
            {
                bool changed = this.ctlQuotationViewer.EntityEditorTargetQuotation != this.Environment.PublishedQuotation;
                this.ctlQuotationViewer.EntityEditorTargetQuotation = this.Environment.PublishedQuotation;

                if (changed)
                {
                    this.tabPricingCurrentQuotation.IsSelected = true;
                }

                this.QuotationPublishControlsVisibility = Visibility.Collapsed;
            }
            else
            {
                this.ctlQuotationViewer.EntityEditorTargetQuotation = null;
                this.tabPricingEdit.IsSelected = true;

                this.QuotationPublishControlsVisibility = Visibility.Visible;
            }
        }




        public bool BuildingIsEditable
        {
            get { return (bool)this.GetValue(BuildingIsEditableProperty); }
            protected set { this.SetValue(BuildingIsEditableProperty, value); }
        }


        public Visibility QuotationPublishControlsVisibility
        {
            get { return (Visibility)this.GetValue(QuotationPublishControlsVisibilityProperty); }
            protected set { this.SetValue(QuotationPublishControlsVisibilityProperty, value); }
        }


        public Visibility MessageVisibility
        {
            get { return (Visibility)this.GetValue(MessageVisibilityProperty); }
            protected set { this.SetValue(MessageVisibilityPropertyKey, value); }
        }

        public Message Message
        {
            get { return (Message)this.GetValue(MessageProperty); }
            set { this.SetValue(MessageProperty, value); }
        }


        public Visibility PricingVisibility
        {
            get { return (Visibility)this.GetValue(PricingVisibilityProperty); }
            set { this.SetValue(PricingVisibilityProperty, value); }
        }

        public Visibility PartsListVisibility
        {
            get { return (Visibility)this.GetValue(PartsListVisibilityProperty); }
            set { this.SetValue(PartsListVisibilityProperty, value); }
        }

        public bool PartsListPricingIsVisible
        {
            get
            {
                return (bool)this.GetValue(PartsListPricingIsVisibleProperty);
            }
            set { this.SetValue(PartsListPricingIsVisibleProperty, value); }
        }

        public bool PartsListPricingIsExportable { get; set; }


        public bool PartsListCostPricingIsVisible
        {
            get
            {
                return (bool)this.GetValue(PartsListCostPricingIsVisibleProperty);
            }
            set { this.SetValue(PartsListCostPricingIsVisibleProperty, value); }
        }

        public bool PartsListCostPricingIsExportable { get; set; }


        #endregion

        public Toolbox Toolbox
        {
            get
            {
                if (_toolbox == null)
                    _toolbox = new Toolbox();

                return _toolbox;
            }
        }


        public string CurrentToolName
        {
            get
            {
                if (CurrentTool == null)
                    return "";
                else
                    return CurrentTool.Name;
            }

            ///Note: With CurrentToolName Property setter, it is not possible to start the desired tool with 
            //activation arguments! Tools will only be lunached in default mode. Whether this will cause 
            //any issues remains to be seen. 
            set
            {
                // STEP 1: Attempt to get tool
                if (!_toolbox.Contains(value))
                    throw new ArgumentException("Specified tool not found in toolbox");

                // STEP 2: Set CurrentTool property based on toolbox collection member
                setCurrentTool(_toolbox[value]);
            }
        }


        public Tool CurrentTool
        {
            get
            {
                return _dctPlan.CurrentTool;
            }
        }


        public DrawingLayer CurrentLayer
        {
            get
            {
                if (this._dctPlan == null)
                    throw new InvalidOperationException("Cannot get current layer reference until Plan Drawing Controller is initialised");

                string name = this.CurrentLayerName;
                return (!String.IsNullOrEmpty(name)) ? this._dctPlan.DrawingLayers[name] : null;
            }
            set
            {
                if (value == null)
                    throw new ArgumentNullException("value");

                this.CurrentLayerName = value.Name;
            }
        }

        public string CurrentLayerName
        {
            get
            {
                var currentTab = tcLayer.SelectedItem as TabItem;
                return (currentTab != null && currentTab.Tag != null) ? currentTab.Tag.ToString() : "";
            }
            set
            {
                // Attempt to find the layer tab that matches the specified layer name. If a match is 
                // found, make it the current selection.
                foreach (TabItem item in tcLayer.Items)
                {
                    if (String.Equals(value, item.Tag.ToString(), StringComparison.InvariantCultureIgnoreCase))
                    {
                        tcLayer.SelectedItem = item;
                        break;
                    }
                }
            }
        }


        public ModelAxisDirection ElevationViewDirection
        {
            get
            {
                var odct = _dctElevation as OrthographicDrawingController;

                return (odct != null) ?
                    odct.DrawingViewDirection :
                    ModelAxisDirection.NONE;
            }
            set
            {
                var odct = _dctElevation as OrthographicDrawingController;
                if (odct == null)
                    throw new InvalidOperationException("Cannot set elevation view direction. Elevation view controller not initialised!");

                odct.DrawingViewDirection = value;
            }

        }


        [Conditional("DEBUG")]
        public void SetEnvironmentDebug()
        {
            // Show parts list pricing on debug build, for users with permission
            this.PartsListPricingIsVisible = this.PartsListPricingIsExportable;
            this.PartsListCostPricingIsVisible = this.PartsListCostPricingIsExportable;
        }


        public BuildingDesignEnvironment Environment
        {
            get { return _environment; }
            set
            {
                if (_environment == value) 
                    return;

                // STEP 1: Get reference to previous environment
                    BuildingDesignEnvironment environmentPrevious = _environment;

                // STEP 2: Unsubscribe from previous environment events
                    if (environmentPrevious != null)
                    {
                        environmentPrevious.ValidationUpdated -= new ValidationUpdatedEventHandler(HandleValidationUpdated);
                        environmentPrevious.ToolStartRequest -= new ToolStartRequestEventHandler(HandleToolStartRequest);
                        //environmentPrevious.ToolEndRequest -= new ToolEndRequestEventHandler(HandleToolEndRequest);
                        environmentPrevious.SelectionRequest -= new SelectionRequestEventHandler(HandleSelectionRequest);
                        environmentPrevious.SelectionToolSuggestionRequest -= new SelectionToolSuggestionRequestEventHandler(HandleSelectionToolSuggestionRequest);
                        environmentPrevious.LockDrawingCanvasRequest -= new LockDrawingCanvasEventHandler(HandleLockDrawingCanvasRequest);

                        environmentPrevious.MaterialListInvalidated -= new EventHandler(HandleMaterialsListInvalidated);
                        environmentPrevious.MaterialListRefreshed -= new EventHandler(HandleMaterialsListRefreshed);

                        environmentPrevious.QuotationPublished -= HandleQuotationPublished;
                    }

                // STEP 3: Update stored reference
                    _environment = value;

                // STEP 4: Apply user permissions to UI
                    // 4a) User Permissions
                        if (_environment != null && _environment.Building != null && _environment.Building.Domain != null)
                        {
                            // OPTION 1: from Environment
                            this.PricingVisibility = _environment.CurrentUser.HasPermission(_environment.Building.Domain, Permissions.UiAccessQuotes) ? Visibility.Visible : Visibility.Collapsed;
                            this.PartsListVisibility = _environment.CurrentUser.HasPermission(_environment.Building.Domain, Permissions.UiAccessMaterialList) ? Visibility.Visible : Visibility.Collapsed;

                            this.PartsListPricingIsExportable = _environment.CurrentUser.HasPermission(_environment.Building.Domain, Permissions.UiAccessMaterialListPricing);
                            this.PartsListPricingIsVisible = false;

                            this.PartsListCostPricingIsExportable = _environment.CurrentUser.HasPermission(_environment.Building.Domain, Permissions.UiAccessMaterialListPricing) && _environment.CurrentUser.HasPermission(_environment.Building.Domain, Permissions.UiAccessMaterialListBuyPricing);
                            this.PartsListCostPricingIsVisible = false;
                        }
                        else
                        {
                            // OPTION 2: Defaults
                            this.PricingVisibility = Visibility.Collapsed;
                            this.PartsListVisibility = Visibility.Collapsed;
                            this.PartsListPricingIsExportable = false;
                            this.PartsListPricingIsVisible = false;
                            this.PartsListCostPricingIsExportable = false;
                            this.PartsListCostPricingIsVisible = false;
                        }

                    // 4b) Lock editing controls
                        this.RefreshBuildingIsEditable();

                    // 4c) Refresh Current Quotation
                        this.RefreshPublishedQuotationDisplay();

                    
                // STEP 5: Bind to new environment events
                    if (_environment != null)
                    {
                        _environment.ValidationUpdated += new ValidationUpdatedEventHandler(HandleValidationUpdated);
                        _environment.ToolStartRequest += new ToolStartRequestEventHandler(HandleToolStartRequest);
                        //_environment.ToolEndRequest += new ToolEndRequestEventHandler(HandleToolEndRequest);
                        _environment.SelectionRequest += new SelectionRequestEventHandler(HandleSelectionRequest);
                        _environment.SelectionToolSuggestionRequest += new SelectionToolSuggestionRequestEventHandler(HandleSelectionToolSuggestionRequest);
                        _environment.LockDrawingCanvasRequest += new LockDrawingCanvasEventHandler(HandleLockDrawingCanvasRequest);

                        _environment.MaterialListInvalidated += new EventHandler(HandleMaterialsListInvalidated);
                        _environment.MaterialListRefreshed += new EventHandler(HandleMaterialsListRefreshed);

                        _environment.QuotationPublished += HandleQuotationPublished;
                    }

                // STEP 6: Pass Environment reference to child controls
                    _dctElevation.Environment = value;
                    _dctPlan.Environment = value;
                    this.ctlSelectionDetails.ctlPropertySheetPanel.Environment = _environment;
                    this.ctlWallSheetingEditor.Environment = _environment;
                    this.ctlWallFramingEditor.Environment = _environment;
                    this.ctlRoofEditor.Environment = _environment;

                    //EntitySelection quotationSource = (this._environment != null) 
                    //    ? new EntitySelection(new Entity[] { this._environment.DraftQuotation })
                    //   : new EntitySelection(new Entity[0]);
                    //this.QuotationController.Source = quotationSource;

                    this.ctlQuotationEditor.EntityEditorTargetQuotation = (this._environment != null)
                        ? this._environment.DraftQuotation
                        : null;

                // STEP 7: Refresh the tool box:
                    this.ToolboxRefresh();

                // STEP 8: Perform additional setup if this is a debug build
                    this.SetEnvironmentDebug();
            }
        }

        private void HandleQuotationPublished(object sender, QuotationPublishedEventArgs quotationPublishedEventArgs)
        {
            this.RefreshBuildingIsEditable();
            this.RefreshPublishedQuotationDisplay();
        }


        public bool CanExecuteCommandQueue()
        {
            //Add other conditions if necessary
            return (CurrentTool.GetType() == typeof(PointerTool) ||
                    CurrentTool.GetType() == typeof(RemoveReplaceColumnTool) ||
                    (CurrentTool.GetType() == typeof(WallPointerTool)));
        }


        public List<DrawingControllerInfo> ActiveDrawingControllers { get; private set; }

        /// <summary>
        /// Gets or sets the scaling factor of whatever canvas(es) have the focus
        /// </summary>
        public double DrawingScalingFactor
        {
            get { return (this.CurrentZoomSource != null) ? this.CurrentZoomSource.ZoomFactor : double.NaN; }
            set
            {
                if (this.CurrentZoomSource != null)
                {
                    this.CurrentZoomSource.ZoomFactor = value;    
                }
            }
        }

        /// <summary>
        /// Returns the largest scale factor, which will fit both elevation and plan 
        /// onscreen without scrolling
        /// </summary>
        public double DrawingScaleFactorToFit
        {
            get { return (this.CurrentZoomSource != null) ? this.CurrentZoomSource.ZoomFactorToFit : double.NaN; }
        }

        public ZoomMode DrawingZoomMode
        {
            get { return (this.CurrentZoomSource != null) ? this.CurrentZoomSource.ZoomMode : ZoomMode.NONE; }
            set
            {
                if (this.CurrentZoomSource != null)
                {
                    this.CurrentZoomSource.ZoomMode = value;    
                }
            }
        }


        public IZoomableDocument CurrentZoomSource
        {
            get { return _currentZoomSource; }
            set { _currentZoomSource = value; }
        }
        private IZoomableDocument _currentZoomSource;



        public void Print()
        {
            //Do printer dialog user setting save/ load here.
            BuildingPrintBatch printBatch = new BuildingPrintBatch(this.Environment.Building);
            printBatch.LoadSettings();
            var printDialog = new ForesitePrintDialog(printBatch);

            printDialog.ShowDialog();
        }

        public void PrintPreview()
        {
            //Do printer dialog user setting save/ load here.
            //ShedDesignerPrintSettings settings = ((ForeSite.App)System.Windows.Application.Current).ShedDesignerPrintSettings;
            //settings.RefreshSettingsFromUserSession(this.Environment);

            BuildingPrintBatch printBatch = new BuildingPrintBatch(this.Environment.Building);
            printBatch.LoadSettings();
            if (printBatch.DefaultPrintSettings.Printer == null)
            {
                MessageBox.Show("No Printer Avaliable.");
                return;
            }

            //settings.PrepareForPrinting(this.Environment);
            PrintPreview previewWindow = new PrintPreview(printBatch);
            previewWindow.ShowDialog();
        }


#endregion // Public Interface



#region Event Handlers

        private void stackDrawingTools_Click(object sender, RoutedEventArgs e)
        {
            ToggleButton bt = e.OriginalSource as ToggleButton;

            if (bt == null)
                return;
            else if (bt.Tag is string)
            {
                if (bt.Tag as String != CurrentToolName)
                {
                    CurrentToolName = (string)bt.Tag;
                }
                else
                {
                    // Override default toggle behaviour
                    bt.IsChecked = true;
                }
            }
        }


        private void viewerPlan_ScrollChanged(object sender, ScrollChangedEventArgs e)
        {
            if (this.ElevationViewDirection == ModelAxisDirection.Front)
                viewerElevation.ScrollToHorizontalOffset(viewerPlan.HorizontalOffset);
        }


        private void viewerElevation_ScrollChanged(object sender, ScrollChangedEventArgs e)
        {
            if (this.ElevationViewDirection == ModelAxisDirection.Front)
                viewerPlan.ScrollToHorizontalOffset(viewerElevation.HorizontalOffset);
        }


        private void ElevationViewDirectionButtons_ButtonClick(object sender, RoutedEventArgs e)
        {
            Button btn = e.Source as Button;
            if (btn == null) return;

            OrthographicDrawingController odct = _dctElevation as OrthographicDrawingController;
            if (odct == null) return;

            switch (btn.Name)
            {
                case "btElevationViewDirectionFront":
                case "btElevationFront":
                    odct.DrawingViewDirection = ModelAxisDirection.Front;
                    break;

                case "btElevationViewDirectionRear":
                case "btElevationRear":
                    odct.DrawingViewDirection = ModelAxisDirection.Rear;
                    break;

                case "btElevationViewDirectionLeft":
                case "btElevationLeft":
                    odct.DrawingViewDirection = ModelAxisDirection.Left;
                    break;

                case "btElevationViewDirectionRight":
                case "btElevationRight":
                    odct.DrawingViewDirection = ModelAxisDirection.Right;
                    break;

                case "btElevationTop":
                    odct.DrawingViewDirection = ModelAxisDirection.Top;
                    break;

                case "btElevationBottom":
                    odct.DrawingViewDirection = ModelAxisDirection.Bottom;
                    break;

                default:
                    break;
            }
        }


        private void tcLayer_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            //YingZ: Not sure why, but changing the selection in a DimensionComboBox
            //trigs this event handler - we HAVE to make sure all the items are actually TabItem
            foreach (Object item in e.RemovedItems)
            {
                if (!(item is TabItem))
                    return;
            }
                        
            // STEP 1: Check that we can get a reference to the correct TabControl 
            //         and TabItem
                TabControl tc = sender as TabControl;
                if (tc == null)
                    return;

                TabItem currentTab = tc.SelectedItem as TabItem;
                if (currentTab == null)
                    return;

            // STEP 2: Determine whether the currently selected Tab is a layer tab that should 
            //         use the shared plan/elevation, or whether it's an options tab with its 
            //         own controls.
                string currentLayerName = this.CurrentLayerName;

            // STEP 3: Update current zoom source
                if (!String.IsNullOrEmpty(currentLayerName))
                {
                    this.CurrentZoomSource = this;
                }
                else if (tabOptions.IsSelected)
                {
                    if (tabOptionsWallSheeting.IsSelected)
                    {
                        this.CurrentZoomSource = ctlWallSheetingEditor;
                    }
                    else if (tabOptionsWallFraming.IsSelected)
                    {
                        this.CurrentZoomSource = ctlWallFramingEditor;
                    }
                    else if (tabOptionsRoof.IsSelected)
                    {
                        this.CurrentZoomSource = ctlRoofEditor;
                    }
                    else
                    {
                        this.CurrentZoomSource = null;
                    }
                }
                else
                {
                    this.CurrentZoomSource = null;
                }
                

            // STEP 3: Pass layer change into DrawingControllers
                if (!String.IsNullOrEmpty(currentLayerName))
                {
                    if (_dctElevation != null)
                        _dctElevation.DrawingLayers.CurrentLayerName = currentLayerName;

                    if (_dctPlan != null)
                        _dctPlan.DrawingLayers.CurrentLayerName = currentLayerName;                    
                }

            // STEP 4: Move Plan Canvas from one TabItem's content to the next
                if (e.RemovedItems.Count != 1 || e.AddedItems.Count != 1)
                    return;

                TabItem previousTab = (TabItem)e.RemovedItems[0];
                string previousLayerName = previousTab.Tag != null ? previousTab.Tag.ToString() : null;

                TabItem canvasDestinationTab = String.IsNullOrEmpty(currentLayerName) ? (TabItem)tc.Items[0] : (TabItem)e.AddedItems[0];
                TabItem canvasSourceTab = String.IsNullOrEmpty(previousLayerName) ? (TabItem) tc.Items[0] : previousTab;

                if (canvasDestinationTab != canvasSourceTab)
                {
                    UIElement originalContent = canvasSourceTab.Content as UIElement;
                    canvasSourceTab.Content = null;

                    // Swap canvases to the new tab
                    canvasDestinationTab.Content = originalContent;
                }

                this.ElevationIsAvailable = !String.IsNullOrEmpty(currentLayerName);

            // STEP 5: Update drawing toolbox
                ToolboxRefresh();

            // STEP 6: Check selection
                SelectionClear();

            // STEP 7: Perform custom actions for specific tabs
                if (tabPricing.IsSelected)
                {
                    Dispatcher.BeginInvoke(new Action(this.OnTabPricingShow), DispatcherPriority.ContextIdle, null);    // Call OnTabPricingShow after immediate WPF code finishes
                }
        }

        private void btElevationColor_Checked(object sender, RoutedEventArgs e)
        {
            ((OrthographicDrawingController)_dctElevation).DrawingMode = DrawingMode.FilledDrawing;
        }

        private void btElevationColor_Unchecked(object sender, RoutedEventArgs e)
        {
            ((OrthographicDrawingController)_dctElevation).DrawingMode = DrawingMode.LineDrawing;
        }


        private void OnBuildingChildRemoved(Entity sender, ChildrenChangedArgs e)
        {
            if (CurrentTool is ISelectionSource)
                (CurrentTool as ISelectionSource).SelectionRemove(e.Child);
        }


        private void OnTabPricingShow()
        {
            Debug.Print("BuildingDesignViewer.OnTabPricingShow()");
            //this.EnsureQuotation();     // Refresh Quotation if necessary
            //this.RefreshQuotationDisplay(refreshLineItems:false);
        }



        private void HandleLockDrawingCanvasRequest(object sender, LockDrawingCanvasArgs args)
        {
            //Set canvas lock via controller
            _dctElevation.SetCanvasLock(args.IsLocked);
            _dctPlan.SetCanvasLock(args.IsLocked);

            //Display or hide message
            if (args.IsLocked)
            {
                canvasMessage.Visibility = System.Windows.Visibility.Visible;
                canvasMessage.Text = args.Message;
            }
            else
                canvasMessage.Visibility = System.Windows.Visibility.Collapsed;
        }


        private void resetDrawingCanvas()
        {
            _dctElevation.SetCanvasLock(false);
            _dctPlan.SetCanvasLock(false);

            //hide message(s)
            canvasMessage.Visibility = System.Windows.Visibility.Collapsed;
        }

        private void HandleSelectionToolSuggestionRequest(object sender, SelectionToolSuggestionRequestArgs args)
        {
            if (args == null)
                throw new ArgumentNullException("args");

            if (args.RequestedSelection is Wall)
            {
                args.ToolName = "WallPointerTool";
                args.LayerName = DrawingLayer.WallsLayerName;
            }
            else
            {
                args.ToolName = "PointerTool";

                if (args.RequestedSelection is FloorSection)
                    args.LayerName = DrawingLayer.FloorLayerName;
                else if (args.RequestedSelection is Opening)
                    args.LayerName = DrawingLayer.OpeningsLayerName;
                else
                    args.LayerName = DrawingLayer.BuildingLayerName;
            }

            args.Result = OperationResult.Success;
        }

        private void HandleSelectionRequest(object sender, SelectionRequestArgs args)
        {
            // STEP 1: Actuvate specified tool if requested
                OperationResult toolStartResult = 0;
                if (args.RequestedTool != null)
                {
                    HandleToolStartRequest(this, args.RequestedTool);
                    toolStartResult = args.RequestedTool.Result;
                }
                else if (args.RequestedToolChoiceMode == SelectionRequestToolChoice.UseDefaultSelectionTool)
                {
                    string defaultToolName = Toolbox.GetDefaultToolName(this.CurrentLayerName);
                    if (!String.IsNullOrEmpty(defaultToolName))
                    {
                        if (this.CurrentTool.Name != defaultToolName)
                            this.CurrentToolName = defaultToolName;

                        toolStartResult = OperationResult.Success;                        
                    } 
                    else
                    {
                        toolStartResult = OperationResult.Failure;
                    }
                }

            // STEP 2: Check that a tool could be found
                if ((toolStartResult & OperationResult.Success) != OperationResult.Success)
                {
                    // Abort
                    args.Result = OperationResult.Failure;
                    return;
                }

            // STEP 3: Ensure that current tool is a selection source
                if (!(this.CurrentTool is ISelectionSource))
                {
                    // Abort
                    args.Result = OperationResult.Failure;
                    return;
                }

            
            // STEP 4: Apply selection to current tool
                // 4a) Prepare selection collection
                    List<Entity> selection = new List<Entity>();
                    foreach (Component item in args.RequestedSelection) 
                    {
                        selection.Add(item);
                    }

                // 4b) Apply selection
                    ((ISelectionSource)this.CurrentTool).SelectionSet(selection);

        }

        void HandleToolEndRequest(object sender)
        {
            CurrentTool.OnToolFinished();
        }

        void HandleToolStartRequest(object sender, ToolStartArgs args)
        {
            args.Result = OperationResult.Failure;

            // STEP 1: Check input
                if (String.IsNullOrEmpty(args.RequestedToolName))
                    return;

            // STEP 2: Attempt to get a reference to specified tool
                Tool tool = _toolbox[args.RequestedToolName];
                if (tool == null)
                    return;
                else
                    args.ActiveTool = tool;

            // STEP 3: Handle layer selection
                if (!String.IsNullOrEmpty(args.RequestedLayerName))
                {
                    // OPTION 3a: The request includes an explicit layer preference. Select that layer
                    this.CurrentLayerName = args.RequestedLayerName;
                }
                else
                {
                    // OPTION 3b: Ensure that a layer is active that the specified tool is allowed in
                    string currentLayerName = this.CurrentLayerName;
                    string[] toolLayerNames = args.ActiveTool.LayerNames.Split(new char[] { ',' });

                    if (!toolLayerNames.Contains(currentLayerName))
                    {
                        if (toolLayerNames.Length > 0)
                            this.CurrentLayerName = toolLayerNames[0];
                    }
                }

            // STEP 4: Activate specified tool
                setCurrentTool(tool, args.RequestedToolActivationArgs);

            // RETURN: Success
            args.Result = OperationResult.Success;
                
        }


        protected void HandleValidationUpdated(Validator sender, ValidationUpdatedArgs e)
        {
            // STEP 1: Check state
                if (_environment == null)
                    return;

            // STEP 2: Notify errors panel of update
                if (ctlErrors != null)
                {
                    // TODO: Change this so that ctlErrors has a BoundValidator property, and the 
                    //       event handler is not publicly accessible
                    ctlErrors.OnValidationUpdated(sender, e);
                }

                
            // STEP 3: Show errors panel if there were validation errors or (non-dismissed) warnings
                //YingZ: using the IsSelected is more robust but awkward...
                /*
                if (((TabItem)GetPanelControl("assistant")).IsSelected)
                    _prevSideTabItem = "assistant";
                else if (((TabItem)GetPanelControl("properties")).IsSelected)
                    _prevSideTabItem = "properties";
                //else if (GetPanelVisibility("elevation") == (PanelVisibility.Visible | PanelVisibility.Foreground))
                //    _prevSideTab = "elevation";
                else if (((TabItem)GetPanelControl("errors")).IsSelected)
                    _prevSideTabItem = "assistant"; //note this variation
                 * */
                //So trying to use the header of the selected item...
                TabItem tab = (TabItem)tcSidePanels.SelectedItem;
                if ((string)tab.Header != "Errors")
                    _prevSideTabItem = (string)tab.Header;

                if (ctlErrors.MessageCount > 0)  // ValidationMessages uses lazy instantiation. Will never be null
                {
                    if (CurrentTool.PanelPriority == BuildingDesignViewerPanelPriority.ErrorPriority)
                        SetPanelVisibility("Errors", PanelVisibility.Visible | PanelVisibility.Foreground);
                }
                else
                {
                    if (_prevSideTabItem != null)
                        SetPanelVisibility(_prevSideTabItem, PanelVisibility.Visible | PanelVisibility.Foreground);
                }
        }

#endregion // Event Handlers


        

        private void setCurrentTool(Tool tool)
        {
            resetDrawingCanvas(); 
            setCurrentTool(tool, null);
            
        }

        private void setCurrentTool(Tool tool, ToolArgs activationArgs)
        {
            Tool previousTool = CurrentTool;

            // STEP 1: Check Input and abort if there is nothing to do
            //if (previousTool == tool && previousTool.ActivationArgs == activationArgs)
            //    return;

            // STEP 2: Detach current tool from assistant panel and invoke OnDeactivated actions
            _toolDeactivate(previousTool);

            // STEP 3: Attach new tool to drawing controllers
            _dctPlan.CurrentTool = tool;
            _dctElevation.CurrentTool = tool;

            // STEP 4: Update Current Tool display
            // TODO: Include some code, or binding to display current tool in toolbar

            // STEP 5: Attach new tool to event handlers etc
            _toolActivate(tool, activationArgs);

            // STEP 6: Refresh Toolbox Button State
            ToolboxButtonStateRefresh();

        }



        /// <summary>
        /// Attaches event listeners and references to the CurrentTool
        /// </summary>
        private void _toolActivate(Tool tool, ToolArgs activationArgs)
        {
            // STEP 1: Check input and abort if nothing to do
                if (tool == null)
                    return;

            // STEP 2: Pass Environment/Building reference to tool. This must be done before using 
            //         the .Selection property below as it will initialise a new (observable) 
            //         Selection object.
                tool.Environment = Environment;

            // STEP 3: Attach ISelectionSource event handlers (if applicable)
                if (tool is ISelectionSource)
                {
                    // TODO: Implement SetSelectionSource method of PropertySheetPanel that can do this 
                    // (two overloads - one to accept an observablecollection, the other to accept a selectionsource).
                    ctlSelectionDetails.ItemsCollection = ((ISelectionSource)tool).Selection;
                    
                    // TODO: (24-Feb-2014) Figure out how to replace this!
                    //((ISelectionSource)tool).SelectionChanged += new SelectionChangedHandler(this.ctlSelectionDetails.ctlPropertySheetPanel.OnPropertyListChanged);
                }
                else
                {
                    ctlSelectionDetails.ItemsCollection = null;
                }

            // STEP 4: Attach IAssistantSource event handlers
                tool.AssistantContentSet += new AssistantContentSetHandler(CurrentTool_ContentSet);

            // STEP 5: Attach Tool event handlers
                tool.ToolFinished += new ToolFinishedEventHandler(CurrentTool_ToolFinished);

                var toolSelectionSource = tool as ISelectionSource;
                if (toolSelectionSource != null)
                {
                    toolSelectionSource.SelectionChanged += new SelectionChangedHandler(CurrentTool_SelectionChanged);
                }

            // STEP 6: Set requested (activating) args
                tool.ActivationArgs = activationArgs;

            // STEP 7: Notify tool that it is being activated
                tool.OnToolActivated();

            // STEP 8: Raise a SelectionChanged event to update any selection-based displays
                this.CurrentTool_SelectionChanged(toolSelectionSource); // Selection source passed to event handler may be NULL if the current tool is not a selection source
        }


        /// <summary>
        /// Detatches event listeners from the specified tool and nullifies various references
        /// </summary>
        private void _toolDeactivate(Tool tool)
        {
            // STEP 1: Check input and abort if nothing to do
                if (tool == null)
                    return;

            // STEP 2: Detatch ISelectionSource event handlers (if applicable)
                if (tool is ISelectionSource)
                {
                    // TODO: (24-Feb-2014): Figure out if this is still necessary!
                    //((ISelectionSource)tool).SelectionChanged -= new SelectionChangedHandler(this.ctlSelectionDetails.ctlPropertySheetPanel.OnPropertyListChanged);

                    ctlSelectionDetails.ItemsCollection = null;
                }

            // STEP 4: Detach IAssistantSource event handlers
                tool.AssistantContentSet -= new AssistantContentSetHandler(CurrentTool_ContentSet);

            // STEP 5: Detach Tool event handlers
                tool.ToolFinished -= new ToolFinishedEventHandler(CurrentTool_ToolFinished);

                var toolSelectionSource = tool as ISelectionSource;
                if (toolSelectionSource != null)
                {
                    toolSelectionSource.SelectionChanged -= new SelectionChangedHandler(CurrentTool_SelectionChanged);
                }

            // STEP 6: Notify tool that it is being Deactivated
                tool.OnToolDeactivated();

            // STEP 7: Cleanup: Reset Environment Reference
                tool.Environment = null;

            // STEP 8: Raise a SelectionChanged event to update any selection-based displays
                this.CurrentTool_SelectionChanged(null);    // There is no current selection source

        }



        public IEnumerable<Component> CurrentToolSelectedComponents
        {
            get
            {
                return GetSelectionSourceSelectedComponents(this.CurrentTool as ISelectionSource, breakOnNonComponent: false, throwErrorOnNonComponent: false);
            }
        }


        private static IEnumerable<Component> GetSelectionSourceSelectedComponents(ISelectionSource source, bool breakOnNonComponent = true, bool throwErrorOnNonComponent = false)
        {
            if (source == null)
                yield break;


                foreach (var entity in source.Selection)
                {
                    var component = entity as Component;
                    if (component == null)
                    {
                        if (throwErrorOnNonComponent)
                            throw new InvalidOperationException("Encountered unexpected non-component element in current tool selection");
                        
                        if (breakOnNonComponent)
                            yield break;
                        
                        // else
                        continue;
                    }

                    yield return component;
                }
        }


        void CurrentTool_SelectionChanged(ISelectionSource sender)
        {
            // STEP 1: Determine whether any item in current selection is deletable
                bool selectionContainsDeletable = false;
                foreach (var component in GetSelectionSourceSelectedComponents(sender, breakOnNonComponent:false, throwErrorOnNonComponent:false))
                {
                    selectionContainsDeletable |= (component.IsRemovable);
                }

            // STEP 2: Enable/Disable delete button accordingly
            this.btDeleteComponent.IsEnabled = selectionContainsDeletable;
        }

        private void CurrentTool_ContentSet(object sender, AssistantContentArgs e)
        {
            // STEP 1: RAISE a ContentSet event so that the Assistant control and 
            //         any other listeners can react
                if (AssistantContentSet != null)
                {
                    AssistantContentSet(this, e);
                }

            // STEP 2: Make assistant visible and focused if content is "required"
                if (e.Priority == AssistantContentPriority.Optional && (ctlErrors.MessageCount > 0))
                {
                    if (CurrentTool.PanelPriority == BuildingDesignViewerPanelPriority.ErrorPriority)
                        SetPanelVisibility("Errors", PanelVisibility.Visible | PanelVisibility.Foreground);
                }
                else
                    SetPanelVisibility("assistant", PanelVisibility.Visible | PanelVisibility.Foreground);
        }

        private void CurrentTool_ToolFinished(Tool sender, ToolFinishedArgs e)
        {
            // Initialise Vars
            Tool tool = null;

            // STEP 1: Determine if there has been a suggested tool
                if ((e != null) && (e.ToolSuggestion != null))
                    tool = e.ToolSuggestion;
                else
                    tool = ToolboxGetDefaultTool(); // There was no suggested tool, so we'll fall back to the "default"


            // STEP 2: Determine if there was a suggested selection 
            //         (if applicable to the new tool)
                if ((tool != null) && (tool is ISelectionSource))
                {
                    if ((e != null) && (e.SelectionSuggestion != null))
                    {
                        // There was a suggested selection. Apply it to the tool
                        ((ISelectionSource)tool).SelectionSet(e.SelectionSuggestion);
                    }
                }

            // STEP 3: Make the specified tool active
                setCurrentTool(tool);
        }


        

        protected override void OnInitialized(EventArgs e)
        {
            base.OnInitialized(e);


            // STEP 1: Set up elevation controller
                OrthographicDrawingController dctElevation = new OrthographicDrawingController();
                dctElevation.Identifier = "ElevationView";
                dctElevation.DrawingCanvas = canvasElevation;
                dctElevation.DrawingMode = DrawingMode.LineDrawing;
                dctElevation.DrawingViewDirection = ModelAxisDirection.Front;
                dctElevation.DrawingScalingFactor = 1/20.0;
                dctElevation.DrawingPadding = new Thickness(50, 50, 30, 30);
                dctElevation.DrawingMode = DrawingMode.LineDrawing;
                dctElevation.DrawingOutputMode = DrawingOutputMode.OutputModeInteractive;
                dctElevation.KeyDimensioner = new KeyDimensioner();
                dctElevation.SetLayerDimensioner(DrawingLayer.OpeningsLayerName, new OpeningsLayerDimensioner());
                dctElevation.SetLayerDimensioner(DrawingLayer.WallsLayerName, new WallsLayerDimensioner());

                _dctElevation = dctElevation;

            // STEP 2: Set up plan controller
                PlanDrawingController dctPlan = new PlanDrawingController();
                dctPlan.Identifier = "PlanView";
                dctPlan.DrawingCanvas = canvasPlan;
                dctPlan.DrawingScalingFactor = 1/20.0;
                dctPlan.DrawingPadding = new Thickness(50, 30, 30, 30);
                dctPlan.DrawingOutputMode = DrawingOutputMode.OutputModeInteractive;
                dctPlan.KeyDimensioner = new KeyDimensioner();
                dctPlan.SetLayerDimensioner(DrawingLayer.OpeningsLayerName, new OpeningsLayerDimensioner());
                dctPlan.SetLayerDimensioner(DrawingLayer.WallsLayerName, new WallsLayerDimensioner());
                dctPlan.SetLayerDimensioner(DrawingLayer.FloorLayerName, new FloorLayerDimensioner());

                _dctPlan = dctPlan;

            // STEP 3: Set up assistant
                ctlAssistant.AttachSource(this);

            // STEP 3: Set up toolbox
                Tool tool = null;

                tool = new PointerTool { LayerNamesExcludedList = new string[] { DrawingLayer.FloorLayerName, DrawingLayer.WallsLayerName } };
                Toolbox.Add(tool);
                Toolbox.SetDefaultToolName(tool.Name);


                // 3b) Building Layer Tools
                tool = new AddAwningTool { LayerNamesList = new string[] { DrawingLayer.BuildingLayerName } };
                Toolbox.Add(tool);

                tool = new RemoveReplaceColumnTool { LayerNamesList = new string[] { DrawingLayer.BuildingLayerName } };
                Toolbox.Add(tool);

                tool = new InsertPortalFrameTool { LayerNamesList = new string[] { DrawingLayer.BuildingLayerName } };
                Toolbox.Add(tool);

                tool = new EqualiseBayTool { LayerNamesList = new string[] { DrawingLayer.BuildingLayerName } };
                Toolbox.Add(tool);

                // 3c) Walls Layer Tools

                tool = new WallPointerTool { LayerNamesList = new string[] { DrawingLayer.WallsLayerName } };
                Toolbox.Add(tool);
                Toolbox.SetDefaultToolName(tool.Name, DrawingLayer.WallsLayerName);


                tool = new AddWallTool { LayerNamesList = new string[] { DrawingLayer.WallsLayerName } };
                Toolbox.Add(tool);

                tool = new AddRemoveGableInfillTool { LayerNamesList = new string[] { DrawingLayer.WallsLayerName } };
                Toolbox.Add(tool);




                // 3d) Openings Layer Tools

                tool = new AddOpeningRadTool { LayerNames = "openings" };
                Toolbox.Add(tool);

                tool = new AddOpeningPADoorTool { LayerNames = "openings" };
                Toolbox.Add(tool);

                tool = new AddOpeningWindowTool { LayerNames = "openings" };
                Toolbox.Add(tool);

                tool = new AddOpeningSlidingGlassDoorTool { LayerNames = "openings" };
                Toolbox.Add(tool);

                tool = new AddOpeningHoleTool { LayerNames = "openings" };
                Toolbox.Add(tool);


                // 3e) Floor Layer Tools

                tool = new FloorSectionPointerTool() { LayerNamesList = new string[] { DrawingLayer.FloorLayerName } };
                Toolbox.Add(tool);
                Toolbox.SetDefaultToolName(tool.Name, "floor");


            //YingZ: At this stage, the Environemnt of Building design document has yet to be set!
            //so we will end up with the pointer tool's enviroment = null;
            //I moved _toolboxRefresh to the Enviroment property setter. And current Tool name to
            //be set in BuildingDesignDocument constructor after initialisation of this viewer.
            // STEP 3: Set up current tool
            //_toolboxRefresh();
            //this.CurrentToolName = "PointerTool";      
     
            // Hide elevation on small screens
            //var currentScreen = Resolv.WPF.Screen.FromWindow(Application.Current.MainWindow);
            //if (currentScreen == null || currentScreen.DeviceBounds.Height <= 800)
            //{
            //    this.SetPanelVisibility("elevation", PanelVisibility.Hidden);
            //}

            // Hide elevation by default in small windows
            var mainWindow = Application.Current.MainWindow;
            if (mainWindow.ActualHeight <= 800)
            {
                this.SetPanelVisibility("elevation", PanelVisibility.Hidden);
            }
        }

        


        /// <summary>
        /// Clears the current selection
        /// </summary>
        private void SelectionClear()
        {
            // STEP 1: Check to see if the current tool supports selection, and if 
            //         not, abort further processing.
                ISelectionSource selSource = CurrentTool as ISelectionSource;
                if (selSource == null)
                    return;

            // STEP 2: Clear selection
                selSource.SelectionClear();
        }

        private void ToolboxRefresh()
        {
            bool currentToolValid = false;

            Style buttonStyle = App.Current.Resources["ButtonStyle_Toolbox"] as Style;


            // STEP 1: Determine current layer name
                DrawingLayer layer = this.CurrentLayer;
                string layerName = this.CurrentLayerName;

            // STEP 2: Determine current tool name
                string currentToolName = this.CurrentToolName;

            // STEP 2: Clear current toolbox
                stackDrawingTools.Children.Clear();

            // STEP 3: Generate toolbox buttons
                bool isEnabled = this.BuildingIsEditable;

                List<Tool> tools = Toolbox.GetLayerTools(layerName);
                foreach (Tool tool in tools)
                {
                    ToggleButton bt = new ToggleButton();

                    bt.Tag = tool.Name;
                    bt.Style = buttonStyle;

                    if (tool.Icon != null)
                    {
                        Image img = new Image();
                        img.Width = 24;
                        img.Height = 24;
                        img.Source = tool.Icon;
                        img.SnapsToDevicePixels = true;
                        bt.Content = img;

                        StackPanel tooltip = new StackPanel();
                        tooltip.MaxWidth = 300;
                        TextBlock txt;

                        txt = new TextBlock();
                        txt.TextWrapping = TextWrapping.Wrap;
                        txt.Text = tool.Label;
                        txt.FontWeight = FontWeights.Bold;
                        tooltip.Children.Add(txt);

                        txt = new TextBlock();
                        txt.TextWrapping = TextWrapping.Wrap;
                        txt.Text = tool.Description;
                        txt.FontWeight = FontWeights.Normal;
                        tooltip.Children.Add(txt);

                        bt.ToolTip = tooltip;
                        bt.IsEnabled = isEnabled;
                    }
                    else
                    {
                        bt.Content = tool.Label.Substring(0, 1).ToUpper();
                    }

                    stackDrawingTools.Children.Add(bt);

                    if (tool.Name == currentToolName)
                        currentToolValid = true;
                }

            // STEP 4: If current tool is no longer in toolbox, attempt to 
            //         set the default tool -- otherwise, ensure buttons are 
            //         checked/unchecked as appropriate
                if (currentToolValid == false)
                {
                    ToolboxActivateDefaultTool();      // No need to refresh buttons as this is done when changing tools anyway
                }
                else
                {
                    ToolboxButtonStateRefresh();
                }
                    
            // STEP 5: Show / Hide delete button
                this.btDeleteComponent.Visibility = (layer != null && layer.SupportsDeleteCommand) 
                    ? Visibility.Visible 
                    : Visibility.Collapsed;
        }



        private void ToolboxButtonStateRefresh()
        {
            if (stackDrawingTools.Children == null)
                return;

            string currentToolName = CurrentToolName;

            foreach (UIElement el in stackDrawingTools.Children)
            {
                ToggleButton bt = el as ToggleButton;
                if (bt != null)
                {
                    ((ToggleButton)el).IsChecked = (bt.Tag.ToString() == currentToolName);
                }
            }
        }

        /// <summary>
        /// Makes the "default" tool the currently active tool
        /// </summary>
        private void ToolboxActivateDefaultTool()
        {
            // STEP 1: Attempt to get a reference to the default tool
                Tool defaultTool = ToolboxGetDefaultTool();

            // STEP 2: Make default tool active
                if (defaultTool != null)
                    setCurrentTool(defaultTool);
                    // No need to refresh button state, as this is done when changing 
                    // current tool anyway.
        }

        private Tool ToolboxGetDefaultTool()
        {
            return Toolbox.GetDefaultTool(this.CurrentLayerName);
        }


        private void btDeleteComponent_Click(object sender, RoutedEventArgs e)
        {
            var deleteSequenceCommand = new SequenceCommand("Delete Selected Components", "", this.Environment, executeInBatch: true);
            foreach (var component in GetSelectionSourceSelectedComponents(this.CurrentTool as ISelectionSource))
            {
                deleteSequenceCommand.AddCommand(component.GetRemovalCommand());
            }

            if (deleteSequenceCommand.CommandsCount > 0)
            {
                deleteSequenceCommand.Execute();
                if (deleteSequenceCommand.Result.IsSuccess())
                {
                    Environment.CommandQueue.AddCommand(deleteSequenceCommand);
                }
            } else
            {
                MessageBox.Show("There were no components in the selection that can be deleted", "Cannot Delete", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }


        private void btMaterialListExport_Click(object sender, RoutedEventArgs e)
        {
            // STEP 1: Generate unique filename
                string filePath = FileSystem.GetTempFileName("csv");

            // STEP 2: Generate file
                this.SaveMaterialList(filePath, (MaterialListViewType)(tcPartsListViews.SelectedIndex + 1) );

            // STEP 3: Open file in Excel
                ShellHelpers.OpenFileWithFocus(filePath, "Parts List");
        }
        


        //private void btMaterialListPrint_Click(object sender, RoutedEventArgs e)
        //{
        //    PrintDialog materialListPrint = new PrintDialog();

        //    ListView partsList = (String.Equals(((TabItem)tcPartsListViews.SelectedItem).Tag.ToString(), "PartsByBuildingComponent"))
        //                             ? lvwPartsList
        //                             : lvwPartsListByPart;

        //    materialListPrint.PrintVisual(partsList, String.Concat(this.Environment.BuildingDesign.Title, ": Parts List"));
        //}

        private void btMaterialListRefresh_Click(object sender, RoutedEventArgs e)
        {
            this.Environment.EnsureMaterialList(forceRefresh: false);
        }




        private void btQuotePublish2_OnClick(object sender, RoutedEventArgs e)
        {
            this.PublishQuotation();
        }

        private void btQuotePublish_Click(object sender, RoutedEventArgs e)
        {
            this.PublishQuotation();
        }

        public void PublishQuotation()
        {
            // STEP 1: Ensure quotation is current
                this.ctlQuotationEditor.EnsureQuotation();

            // STEP 2: Request user confirmation
                Quotation publishedQuote = this.Environment.BuildingDesign.PublishedQuotation;
                bool publishedQuoteIsValid = publishedQuote != null && publishedQuote.ExpiryDate != null &&
                                             publishedQuote.ExpiryDate.Value > DateTime.Now;


                MessageBoxResult confirmationResult;
                if (publishedQuote != null)
                {
                    if (publishedQuoteIsValid)
                    {
                        confirmationResult = MessageBox.Show(
                            messageBoxText:
                            String.Format(
                                "There is already a valid quotation for this design, which expires on {0}. Your new quotation will supercede the current quotation. Are you sure you want to continue?",
                                publishedQuote.ExpiryDateFormatted),
                            caption: "Replace Current Quotation?",
                            button: MessageBoxButton.YesNo,
                            icon: MessageBoxImage.Question,
                            defaultResult: MessageBoxResult.No
                        );
                    }
                    else
                    {
                        confirmationResult = MessageBox.Show(
                            messageBoxText: String.Format("You are about to generate a new quotation, which will supercede the previous quotation which expired on {0}. Are you sure you want to continue?", publishedQuote.ExpiryDateFormatted),
                            caption: "Update Quotation?",
                            button: MessageBoxButton.YesNo,
                            icon: MessageBoxImage.Question,
                            defaultResult: MessageBoxResult.No
                        );
                    }
                }
                else
                {
                    confirmationResult = MessageBox.Show(
                        messageBoxText: "By Formalising this quotation the building design will be locked to prevent further modifications. Are you sure you want to continue?", 
                        caption: "Confirm Formal Quotation", 
                        button: MessageBoxButton.YesNo, 
                        icon: MessageBoxImage.Question, 
                        defaultResult: MessageBoxResult.No
                    );

                }

                if (confirmationResult != MessageBoxResult.Yes)
                {
                    return;
                }
                
            // STEP 3: Duplicate Draft quotation
                Quotation newQuote = Resolv.Extensions.System.Converters.CastTo<Quotation>(this.Environment.DraftQuotation.Duplicate());
                newQuote.InitializeDates();
                newQuote.InitializeContractNumber();

                this.Environment.Project.Resources.AppendValue(newQuote, PropertySetArgs.SystemSpecifiedValue);
                this.Environment.Project.Save();

                this.Environment.BuildingDesign.PublishedQuotation = newQuote;
                this.Environment.BuildingDesign.Save();
        }







       public void SaveMaterialList(string csvPath, MaterialListViewType viewType)
        {
            // Ensure Material List is up to date
            this.Environment.EnsureMaterialList(forceRefresh: false);

            bool includePricing = this.PartsListPricingIsExportable;
            bool includeCostPricing = includePricing && this.PartsListCostPricingIsExportable;

            // Export CSV
            this.Environment.MaterialList.ExportCsv(csvPath, viewType, includePricing, includePricing, includePricing, includeCostPricing);
        }


        void HandleMaterialsListRefreshed(object sender, EventArgs e)
        {
            // STEP 1: Reference material list
                var materialList = this.Environment.MaterialList;

            // STEP 2: Display Parts by Component
                this.lvwPartsList.ItemsSource = materialList.Content.ToArrayOf<PartUsage>();
                {
                    CollectionView view = (CollectionView)CollectionViewSource.GetDefaultView(lvwPartsList.ItemsSource);
                    PropertyGroupDescription groupDescription = new PropertyGroupDescription("ComponentTitle");
                    view.GroupDescriptions.Add(groupDescription);
                    //view.SortDescriptions.Add(new SortDescription("ComponentTitle", ListSortDirection.Ascending));                
                }

                // STEP 4: Display Parts by Type
                this.lvwPartsListByPart.ItemsSource = materialList.TotalsByPartCombination;
                {
                    CollectionView view = (CollectionView)CollectionViewSource.GetDefaultView(lvwPartsListByPart.ItemsSource);
                    PropertyGroupDescription groupDescription = new PropertyGroupDescription("PartTitle");
                    view.GroupDescriptions.Add(groupDescription);
                    view.SortDescriptions.Add(new SortDescription("PartTitle", ListSortDirection.Ascending));
                }

            // STEP 3: Disable refresh button
                this.btMaterialListRefresh.IsEnabled = false;
        }

        void HandleMaterialsListInvalidated(object sender, EventArgs e)
        {
            this.lvwPartsList.ItemsSource = null;
            this.lvwPartsListByPart.ItemsSource = null;
            this.btMaterialListRefresh.IsEnabled = true;
        }



#region Test and Debugging Code

        private void btTest1_Click(object sender, RoutedEventArgs e)
        {
            Building building = this.Environment.Building;
            EntityDiagnosticWindow.Show(building);
            //DiagnosticWindow.Show("Active Building Object", building.ToStringDiagnostic(5));
        }

        private void btTest2_Click(object sender, RoutedEventArgs e)
        {
            Building building = this.Environment.Building;
            Class wallClass = building.Environment.Classes[EndWall.EntityType.CMF_CLASSID];

            var createWallCommand = new WallCreateSequenceCommand(
                "Create End Wall",
                "",
                building,
                0,
                0,
                building.GridlineRear.Name,
                building.GridlineFront.Name,
                wallClass,
                ModelAxisDirection.Left, 
                WallAlignment.Outside, 
                PropertySetArgs.SystemSpecifiedValue
            );
            createWallCommand.Environment = this.Environment;
            createWallCommand.ExecuteInBatch = true;
            createWallCommand.Execute();

            var wall = createWallCommand.ResultWalls[0];

            var args = new RADArgs(building)
                {
                    Height = 3000,
                    Width = 4000,
                    OpeningClassName = new ClassName(building.System, building.Environment.Root.Id, RAD.EntityType.CMF_CLASSNAME),
                    Wall = wall
                };
            args.SetEndAnchor(WallEnd.End1, wall.End1WallCorner);
            args.SetEndAnchor(WallEnd.End2, wall.End2WallCorner);

            var createOpeningCommand = new OpeningRadCreateCommand(args)
                                           {
                                               Environment = this.Environment, 
                                               ExecuteInBatch = true
                                           };
            createOpeningCommand.Execute();

            //MessageBox.Show("This button is currently disabled");
        }

        private void btTest3_Click(object sender, RoutedEventArgs e)
        {
            Building building = this.Environment.Building;

            List<Wall> walls = Wall.GetWallsAlongAxis(building, building.Frames.GetValueAs<PortalFrame>(0).GridlineX, building.GridlineRear, building.GridlineFront);
            if (walls.Count == 0)
            {
                MessageBox.Show("Could not find an end wall at the left end of the shed!", "Whoops!", MessageBoxButton.OK, MessageBoxImage.Exclamation);
                return;
            }

            var wall = walls[0];
            Opening previousOpening = (wall.Openings.Count > 0)
                ? wall.Openings.GetValueAs<Opening>(wall.Openings.Count - 1)
                : null;

            var args = new RADArgs(building)
            {
                Height = 2500,
                Width = 2000,
                Y = 500.0,
                PreviousOpening = previousOpening,

                OpeningClassName = new ClassName(building.System, building.Environment.Root.Id, RAD.EntityType.CMF_CLASSNAME),
                Wall = wall
            };
            args.SetEndAnchor(WallEnd.End1, wall.End1WallCorner);
            args.SetEndAnchor(WallEnd.End2, wall.End2WallCorner);

            var createOpeningCommand = new OpeningRadCreateCommand(args)
            {
                Environment = this.Environment,
                ExecuteInBatch = true
            };
            createOpeningCommand.Execute();
        }

#endregion  // Test and Debugging Code



        private bool _elevationIsAvailable = true;
        private PanelVisibility _elevationVisibility;
        public bool ElevationIsAvailable
        {
            get { return _elevationIsAvailable; }
            set
            {
                if (value == _elevationIsAvailable)
                    return;

                if (!value)
                {
                    _elevationVisibility = this.GetPanelVisibility("elevation");
                    SetPanelVisibility("elevation", PanelVisibility.Hidden);
                    _elevationIsAvailable = false;
                }
                else
                {
                    // Restore previous elevation visibility
                    _elevationIsAvailable = true;
                    SetPanelVisibility("elevation", _elevationVisibility);
                }

            }
        }


#region IPanelsSource Members

        public PanelMetaDataCollection PanelsInfo
        {
            get { return _panelsInfo; }
        }


        public object GetPanelControl(string id)
        {
            switch (id.ToLower())
            {
                case "assistant":
                    return tabAssistant;

                case "properties":
                    return tabProperties;

                case "errors":
                    return tabErrors;

                case "elevation":
                    return panelElevation;

                default:
                    throw new ArgumentException("Invalid Panel ID specified. Cannot get Panel Visibility");
            }
        }

        public PanelVisibility GetPanelVisibility(string id)
        {
            PanelVisibility result = PanelVisibility.Hidden;

            switch (id.ToLower())
            {
                case "assistant":
                case "properties":
                case "errors":
                    TabItem tab = (TabItem)GetPanelControl(id);

                    if (tab.Visibility == Visibility.Visible)
                        result |= PanelVisibility.Visible;

                    // Test whether the requested panel is the selected tab and flag it 
                    // as "foreground"
                    if (tcSidePanels.SelectedItem == tab)
                        result |= PanelVisibility.Foreground;

                    break;

                case "elevation":
                    UIElement panel = (UIElement)GetPanelControl(id);
                    if (panel.Visibility == Visibility.Visible)
                        result |= PanelVisibility.Visible;
                    break;

                default:
                    throw new ArgumentException("Invalid Panel ID specified. Cannot get Panel Visibility");
            }


            return result;
        }

        public void SetPanelVisibility(string id, PanelVisibility visibility)
        {
            // STEP 1: Determine whether we need to take action
                PanelVisibility previousVisbility = GetPanelVisibility(id);
                if (previousVisbility == visibility)
                    return;

            // STEP 2: Get a reference to the specified panel
                UIElement panel = GetPanelControl(id) as UIElement;

                if (panel == null)
                    throw new ArgumentException("Invalid Panel ID specified. Cannot get Panel Visibility");

            // STEP 3: Processing
                switch (id.ToLower())
                {
                    case "assistant":
                    case "properties":
                    case "errors":
                        // 3a) Set Panel Visibility
                        panel.Visibility = visibility.HasFlag(PanelVisibility.Visible) ?
                            Visibility.Visible :
                            Visibility.Collapsed;

                        // 3b) Special processing for Tabs
                            // Set tab to foreground if necessary
                            if ((visibility & PanelVisibility.Foreground) == PanelVisibility.Foreground)
                                tcSidePanels.SelectedItem = panel;

                            // If tab has been hidden, make sure it is not still the current item. We'll flag here that we 
                                bool selectNewTab = ((panel.Visibility == Visibility.Collapsed) && (tcSidePanels.SelectedItem == panel));

                            // Determine whether all tabs are hidden. Also select the first visible tab 
                            // if we have flagged that we need to do this in the previous step.
                            Visibility vis = Visibility.Collapsed;
                            foreach (UIElement tab in tcSidePanels.Items)
                            {
                                if (tab.Visibility == Visibility.Visible)
                                {
                                    vis = Visibility.Visible;

                                    if (selectNewTab)
                                    {
                                        tcSidePanels.SelectedItem = tab;
                                        selectNewTab = false;
                                    }
                                }
                            }

                            // Hide entire tab control if no tabs are visible or Show it if 
                            // one of the tabs is visible + Update grid columns to suit 
                            // visibility of tab control
                            if (vis != tcSidePanels.Visibility)
                            {
                                // Set visibility
                                tcSidePanels.Visibility = vis;

                                // Update grid columns to suit
                                if (tcSidePanels.Visibility == Visibility.Collapsed)
                                {
                                    _sidePanelWidthLastVisible = colSidePanel.Width.Value;

                                    colSidePanelSplitter.Width = new GridLength(0, GridUnitType.Pixel);
                                    colSidePanel.Width = new GridLength(0, GridUnitType.Pixel);
                                }
                                else
                                {
                                    colSidePanelSplitter.Width = new GridLength(0, GridUnitType.Auto);
                                    colSidePanel.Width = new GridLength(_sidePanelWidthLastVisible, GridUnitType.Pixel);
                                }
                            }

                        break;

                    case "elevation":
                        // 3a) Special processing for Elevation
                        if (!_elevationIsAvailable)
                            return; // Ignore attempts to change panel visibility when elevation is not available

                        // 3b) Set Panel Visibility
                        panel.Visibility = visibility.HasFlag(PanelVisibility.Visible) ?
                            Visibility.Visible :
                            Visibility.Collapsed;

                        // 3c) Special processing for elevation
                        if (panel.Visibility == Visibility.Collapsed)
                        {
                            _elevationHeightLastVisible = rowElevation.Height.Value;

                            rowPlanElevationSplitter.Height = new GridLength(0, GridUnitType.Pixel);
                            rowElevation.Height = new GridLength(0, GridUnitType.Pixel);
                        }
                        else
                        {
                            rowPlanElevationSplitter.Height = new GridLength(0, GridUnitType.Auto);
                            rowElevation.Height = new GridLength(_elevationHeightLastVisible, GridUnitType.Star);
                        }
                        break;
                }

            // STEP 5: Raise a Panel Visibility Change event
                OnPanelVisibilityChange(this, PanelsInfo.GetItemById(id), previousVisbility);
        }

        //private void SetElevationVisibility(PanelVisibility visibility)
        //{
        //    const string ELEVATION_PANEL_ID = "elevation";

        //    PanelVisibility previousVisbility = GetPanelVisibility(ELEVATION_PANEL_ID);
        //    if (previousVisbility == visibility)
        //        return;

        //    UIElement panel = (UIElement)GetPanelControl(ELEVATION_PANEL_ID);

        //    // Set panel visibility
        //    panel.Visibility = visibility.HasFlag(PanelVisibility.Visible) ?
        //        Visibility.Visible :
        //        Visibility.Collapsed;

        //    // Special handling for elevation show/hide
        //    if (panel.Visibility == Visibility.Collapsed)
        //    {
        //        _elevationHeightLastVisible = rowElevation.Height.Value;

        //        rowPlanElevationSplitter.Height = new GridLength(0, GridUnitType.Pixel);
        //        rowElevation.Height = new GridLength(0, GridUnitType.Pixel);

        //    }
        //    else
        //    {
        //        rowPlanElevationSplitter.Height = new GridLength(0, GridUnitType.Auto);
        //        rowElevation.Height = new GridLength(_elevationHeightLastVisible, GridUnitType.Star);
        //    }

        //    // Raise a Panel Visibility Change event
        //    OnPanelVisibilityChange(this, PanelsInfo.GetItemById(ELEVATION_PANEL_ID), previousVisbility);
        //}

        public event PanelVisibilityChangeHandler PanelVisibilityChange;


        public void OnPanelVisibilityChange(IPanelsSource panelOwner, PanelMetaData panelInfo, PanelVisibility previousVisibility)
        {
            if (PanelVisibilityChange != null)
            {
                PanelVisibilityChange(this, new PanelVisibilityArgs(panelOwner, panelInfo, previousVisibility));
            }
        }

#endregion



#region IAssistantSource Members

        public event AssistantContentSetHandler AssistantContentSet;

#endregion

#region Implementation of IZoomableDocument

        public ZoomMode[] ZoomModesSupported
        {
            get { return new ZoomMode[] { ZoomMode.FixedFactor }; }
        }

        /// <summary>
        /// Gets or sets the current zoom mode
        /// </summary>
        public ZoomMode ZoomMode
        {
            get { return _zoomMode; }
            set
            {
                switch (value)
                {
                    case ZoomMode.FixedFactor:
                        _zoomMode = value;
                        break;

                    default:
                        throw new ArgumentOutOfRangeException("value", "Unsupported Zoom Mode");
                }
            }
        }
        private ZoomMode _zoomMode;

        /// <summary>
        /// Gets or sets the current scaling factor
        /// </summary>
        public double ZoomFactor
        {
            get { return _dctElevation.DrawingScalingFactor; }
            set
            {
                _dctElevation.DrawingScalingFactor = value;
                _dctPlan.DrawingScalingFactor = value;
            }
        }

        /// <summary>
        /// Returns the scaling factor required to "fit" the contents to the available viewport
        /// </summary>
        public double ZoomFactorToFit
        {
            get
            {
                // STEP 1: Establish largest scale possible for plan (which is always visible)
                    double factorMax = _dctPlan.GetMaxScalingFactor(
                        new Size(
                            viewerPlan.ActualWidth,
                            viewerPlan.ActualHeight
                            )
                        );

                // STEP 2: If the elevation is visible then find a common scale that will fit 
                //         both plan and elevation
                    if (panelElevation.Visibility == Visibility.Visible)
                    {
                        factorMax = Math.Min(
                            // Elevation Max Scale
                            _dctElevation.GetMaxScalingFactor(
                                new Size(
                                    viewerElevation.ActualWidth,
                                    viewerElevation.ActualHeight
                                    )
                                ),

                            // Plan Max Scale
                            factorMax
                        );
                    }

                // RETURN: Maximum scale for plan, or plan/elevation if elevation is visible
                return factorMax;
            }
        }


#endregion

    }
}