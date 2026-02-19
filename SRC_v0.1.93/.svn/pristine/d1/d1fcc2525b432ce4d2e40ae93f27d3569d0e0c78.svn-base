using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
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
using PropertyChangedEventHandler = System.ComponentModel.PropertyChangedEventHandler;


namespace ForeSite.Presentation.DocumentControls
{
    public partial class DocumentWithAssistantViewer : UserControl, IAssistantSource, IPanelsSource, INotifyPropertyChanged
    {
        public static readonly string PROPERTYNAME_ViewerContent = "ViewerContent";
        public static readonly string PROPERTYNAME_VerticalScrollbarVisibility = "VerticalScrollbarVisibility";
        public static readonly string PROPERTYNAME_ViewerContentCanScroll = "ViewerContentCanScroll";

        private PanelMetaDataCollection _panelsInfo;
        private double _sidePanelWidthLastVisible;

        #region Events

        public event PropertyChangedEventHandler PropertyChanged;

        #endregion 


        #region Constructors

        public DocumentWithAssistantViewer()
        {
            InitializeComponent();
            this.ViewerContentCanScroll = true;
        }

        #endregion Constructors

        private bool _viewerContentCanScroll;
        public bool ViewerContentCanScroll
        {
            get { return _viewerContentCanScroll; }
            set
            {
                if (_viewerContentCanScroll == value)
                    return;
                
                _viewerContentCanScroll = value;
                OnPropertyChanged(new PropertyChangedEventArgs(PROPERTYNAME_ViewerContentCanScroll));

                // Show / Hide
                if (mainContentNonScrolling != null)
                {
                    mainContentNonScrolling.Visibility = (value) ? Visibility.Hidden : Visibility.Visible;
                }
                if (mainContentScrolling != null)
                {
                    mainContentScrolling.Visibility = (value) ? Visibility.Visible : Visibility.Hidden;
                }

                this.ViewerContentContainer.Content = this.ViewerContent;
            }
        }

        protected ContentControl ViewerContentContainer
        {
            get { return this.ViewerContentCanScroll ? (ContentControl)this.mainContentScrolling : (ContentControl)this.mainContentNonScrolling; }
        }

        private Control _viewerContent;
        public Control ViewerContent
        {
            get { return this._viewerContent; }
            set
            {
                // Abort if nothing to do
                    
                    if (this._viewerContent == value)
                        return;

                // STEP 1: Keep reference to "current" Content
                    var viewerContentPrev = this._viewerContent;

                // STEP 2: Invalidate Panels Info
                    this._panelsInfo = null;

                // STEP 3: Detach event handlers from previous content
                    var prevPanelsSource = viewerContentPrev as IPanelsSource;
                    if (prevPanelsSource != null)
                    {
                        prevPanelsSource.PanelVisibilityChange -= new PanelVisibilityChangeHandler(viewerContent_PanelVisibilityChange);
                    }

                    var prevAssistantSource = viewerContentPrev as IAssistantSource;
                    if (prevAssistantSource != null)
                    {
                        ctlAssistant.DetachSource(prevAssistantSource);
                    }

                // STEP 4: Update viewer content
                    this._viewerContent = value;
                    this.ViewerContentContainer.Content = value;

                // STEP 5: Attach event handlers from previous content
                    var panelsSource = this._viewerContent as IPanelsSource;
                    if (panelsSource != null)
                    {
                        panelsSource.PanelVisibilityChange += new PanelVisibilityChangeHandler(viewerContent_PanelVisibilityChange);
                    }

                    var assistantSource = this._viewerContent as IAssistantSource;
                    if (assistantSource != null)
                    {
                        ctlAssistant.AttachSource(assistantSource);
                    }

                // STEP 6: Raise Change event for ViewerContent
                    OnPropertyChanged(new PropertyChangedEventArgs(PROPERTYNAME_ViewerContent));
            }
        }

        public ScrollBarVisibility VerticalScrollBarVisibility
        {
            get { return mainContentScrolling.VerticalScrollBarVisibility; }
            set
            {
                if (mainContentScrolling.VerticalScrollBarVisibility == value)
                    return;

                mainContentScrolling.VerticalScrollBarVisibility = value;
                OnPropertyChanged(new PropertyChangedEventArgs(PROPERTYNAME_VerticalScrollbarVisibility));
            }
        }

        void viewerContent_PanelVisibilityChange(object sender, PanelVisibilityArgs e)
        {
            // Bubble the event
            OnPanelVisibilityChange(e.PanelOwner, e.PanelInfo, e.PreviousVisbility);
        }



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


        #region IAssistantSource Members

        public event AssistantContentSetHandler AssistantContentSet;

        #endregion


        #region IPanelsSource Members

        public PanelMetaDataCollection PanelsInfo
        {
            get
            {
                if (this._panelsInfo == null)
                {
                    // If our "main content" also exposes panels we'll merge in panels from that control
                    var mainContentPanelsSource = this.ViewerContent as IPanelsSource;
                    if (mainContentPanelsSource != null)
                        this._panelsInfo = mainContentPanelsSource.PanelsInfo;

                    // If the previous step was skipped, or returned null then we'll initalise our own collection
                    if (this._panelsInfo == null)
                        this._panelsInfo = new PanelMetaDataCollection();

                    // Override the child control's "assistant" panel if it defines one (ince we'll be returning 
                    // our assistant panel via GetPanelControl)
                    PanelMetaData pnlAssistant;
                    if (this._panelsInfo.TryGetItemById("assistant", out pnlAssistant))
                        this._panelsInfo.Remove(pnlAssistant);

                    this._panelsInfo.Add(
                        "assistant",
                        "Assistant", "Provides instructions on how to use the program and guides you through many common tasks",
                        System.Windows.Application.Current.Resources["icon_toolbar_panel_assistant"] as ImageSource
                    );
                }

                return this._panelsInfo;
            }
        }

        public object GetPanelControl(string id)
        {
            switch (id.ToLower())
            {
                case "assistant":
                    return tabAssistant;

                default:
                    // Delegate to child control if possible
                    var mainContentPanelsSource = this.ViewerContent as IPanelsSource;
                    if (mainContentPanelsSource != null)
                        return mainContentPanelsSource.GetPanelControl(id);
                    
                    // Child control is not a Panels Source. We have no panel matching the requested name
                    throw new ArgumentException("Invalid Panel ID specified. Cannot get Panel Visibility");
            }
        }

        public PanelVisibility GetPanelVisibility(string id)
        {
            PanelVisibility result = PanelVisibility.Hidden;

            TabItem tab = (TabItem)GetPanelControl(id);
            if (tab.Visibility == Visibility.Visible)
            {
                result |= PanelVisibility.Visible;
                result |= PanelVisibility.Foreground;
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
                var panel = GetPanelControl(id) as UIElement;
                if (panel == null)
                    throw new ArgumentException("Invalid Panel ID specified. Cannot get Panel");

            // STEP 3: Set panel visibility
                panel.Visibility = ((visibility & PanelVisibility.Visible) == PanelVisibility.Visible) ? 
                    Visibility.Visible : 
                    Visibility.Collapsed;

            // STEP 4: Show / Hide the side bar tabs depending on whether any tabs are visible or not. 
            //         Also ensure "foreground" tab is selected.
                RefreshSidebarTabs(panel, visibility);

            // STEP 5: Raise a Panel Visibility Change event
                OnPanelVisibilityChange(this, PanelsInfo.GetItemById(id), previousVisbility);
        }

        public void RefreshSidebarTabs(UIElement modifiedPanel, PanelVisibility modifiedPanelVisibility)
        {
            // Set tab to foreground if necessary
            if ((modifiedPanelVisibility & PanelVisibility.Foreground) == PanelVisibility.Foreground)
                tcSidePanels.SelectedItem = modifiedPanel;

            // If tab has been hidden, make sure it is not still the current item. We'll flag here that we 
                bool selectNewTab = ((modifiedPanel.Visibility == Visibility.Collapsed) && (tcSidePanels.SelectedItem == modifiedPanel));

            // Determine whether all tabs are hidden. Also select the first visible tab 
            // if we have flagged that we need to do this in the previous step.
                Visibility vis = Visibility.Collapsed;
                foreach (UIElement tab in tcSidePanels.Items)
                {
                    if (tab.Visibility == Visibility.Visible)
                    {
                        vis = Visibility.Visible;   // FLAG: That at least one tab is visible

                        // Select first visible tab if the previously highlighted tab is now hidden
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
                        splitterV.Visibility = Visibility.Collapsed;
                        colSidePanel.Width = new GridLength(0, GridUnitType.Pixel);
                    }
                    else
                    {
                        colSidePanelSplitter.Width = new GridLength(0, GridUnitType.Auto);
                        splitterV.Visibility = Visibility.Visible;
                        colSidePanel.Width = new GridLength(_sidePanelWidthLastVisible, GridUnitType.Pixel);
                    }
                }
        }




        public event PanelVisibilityChangeHandler PanelVisibilityChange;

        public virtual void OnPanelVisibilityChange(IPanelsSource panelOwner, PanelMetaData panelInfo, PanelVisibility previousVisibility)
        {
            if (PanelVisibilityChange != null)
            {
                PanelVisibilityChange(this, new PanelVisibilityArgs(panelOwner, panelInfo, previousVisibility));
            }
        }

        #endregion


        #region Event Handlers and Invocators

        public void OnPropertyChanged(PropertyChangedEventArgs e)
        {
            PropertyChangedEventHandler handler = PropertyChanged;
            if (handler != null) handler(this, e);
        }

        #endregion // Event Handlers and Invocators
    }
}
       

