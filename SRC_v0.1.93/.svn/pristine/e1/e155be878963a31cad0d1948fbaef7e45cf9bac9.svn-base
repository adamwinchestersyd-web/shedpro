using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

using System.ComponentModel;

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
using System.Windows.Shapes;
using System.Collections.Specialized;
using ForeSite.CMF.AccessControl;
using ForeSite.Presentation.Controls.UI;
using ForeSite.Presentation.DocumentControls;
using ForeSite.Designer.Tools;
using ForeSite.UI;
using ForeSite.UI.DesignerUI;
using Resolv.CMF.Commanding;
using Resolv.WPF.Controls;


namespace ForeSite.Presentation
{
    /// <summary>
    /// Interaction logic for ApplicationWindow.xaml
    /// </summary>
    public partial class ApplicationWindow : Window
    {
        public ApplicationWindow()
        {
            InitializeComponent();

            this.Closing += new CancelEventHandler(ApplicationWindow_Closing);
        }




        #region Public Properties and Methods

        public App Application
        {
            get { return ((App)System.Windows.Application.Current); }
        }

        #endregion // Public Properties and Methods









        void ApplicationWindow_Closing(object sender, CancelEventArgs e)
        {
            while (this.Application.OpenDocuments.Count > 0)
            {
                Document doc = this.Application.OpenDocuments[0];


                if (doc.IsSynchronized == false)
                {
                    // The document is not synchronised, so a call to close it will likely result 
                    // in a prompt for the user to save. To make it easier to see *what* they are 
                    // being asked to save, we should focus the document.
                    tcWindows.SelectedItem = doc;
                }


                if (doc.Close() == false)
                {
                    // Either there was an error, or the user aborted closing the document
                    e.Cancel = true;
                    return;
                }
            }


            //e.Cancel = true;
        }


        protected void tcWindow_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            switch (e.Action)
            {
                case NotifyCollectionChangedAction.Add:
                    // OPTION 1: A new document has been opened (i.e. added to the OpenDocuments 
                    //           collection). We should do some custom initialisation and finally 
                    //           highlight the new document if requested.
                    foreach (Object obj in e.NewItems)
                    {
                        HandleDocumentAdd(obj as Document);
                    }
                    break;

                case NotifyCollectionChangedAction.Remove:
                    // OPTION 2: One or more documents have been closed (removed from the 
                    //           OpenDocuments collection).
                    foreach (Object obj in e.OldItems)
                    {
                        HandleDocumentRemove(obj as Document);
                    }
                    break;
            }
        }


        /// <summary>
        /// Actions to perform when a document is added to this window's 
        /// list of open documents
        /// </summary>
        /// <param name="doc"></param>
        protected void HandleDocumentAdd(Document doc)
        {
            // STEP 1: Check input
                if (doc == null)
                    return;

            // STEP 2: Initialise document viewer so that it will 
            //         fill the entire window
                doc.Viewer.Width = Double.NaN;
                doc.Viewer.Height = Double.NaN;
                doc.Viewer.HorizontalAlignment = HorizontalAlignment.Stretch;
                doc.Viewer.VerticalAlignment = VerticalAlignment.Stretch;

            // STEP 3: Set focus to this document if requested.
                if  (!(
                        ((doc.Flags & DocumentFlags.OpenInForeground) != DocumentFlags.OpenInForeground) && 
                        (tcWindows.Items.Count != 1)
                    ))
                {
                    // The new document will be set as the focus if either the 
                    // OpenInForeground flag is set, or it is the only tab. In 
                    // all other cases it will not be focused.
                    tcWindows.SelectedItem = doc;    
                }

            // STEP 4: Wire up event listeners
                doc.PanelVisibilityChange += new PanelVisibilityChangeHandler(HandleDocumentPanelVisibilityChange);
                
        }

        /// <summary>
        /// Actions to perform when a document is removed from this window's 
        /// list of open documents
        /// </summary>
        /// <param name="doc"></param>
        protected void HandleDocumentRemove(Document doc)
        {
            // STEP 1: Remove event listeners
            doc.PanelVisibilityChange -= new PanelVisibilityChangeHandler(HandleDocumentPanelVisibilityChange);
        }


        protected void HandleDocumentPanelVisibilityChange(object sender, PanelVisibilityArgs e)
        {
            // STEP 1: Check input and abort processing if we are not 
            //         interested in the event
                if (sender != CurrentDocument)
                    return;     // We're not interested in the event

                if (e.PanelInfo == null)
                    return;     // We cannot do anything with the event

                if (e.PanelOwner == null)
                    return;     // We cannot do anything with the event

            // STEP 2: Attempt to get a reference to the panel button
                ToggleButton bt = _viewToolbarGetPanelToggleButton(e.PanelInfo.Id);
                if (bt == null)
                    return;

            // STEP 3: Set toggle button state according to visibility
                PanelVisibility vis = e.PanelOwner.GetPanelVisibility(e.PanelInfo.Id);
                bt.IsChecked = ((vis & PanelVisibility.Visible) == PanelVisibility.Visible);
        }



        protected override void OnInitialized(EventArgs e)
        {
            base.OnInitialized(e);

            // Listen in to changes in the tcWindows Items collection (which is 
            // linked to the Application's OpenDocuments collection)
            ((INotifyCollectionChanged)tcWindows.Items).CollectionChanged += new NotifyCollectionChangedEventHandler(tcWindow_CollectionChanged);

            // Take the user to the home page straight away
            ((App)App.Current).NewHomePage();
        }

        public void ShowNotImplemented(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("This function is not implemented", "Not Implemented", MessageBoxButton.OK, MessageBoxImage.Information);
        }



        #region WPF Command Binding Implementation

        private void AboutCommand_CanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = true;
            e.Handled = true;
        }

        private void AboutCommand_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            ContainerWindow.Show("AboutForeSite", "About ShedPro CS", ContainerWindowEditMode.ReadOnly, AboutCommand_GetUIElement, null, singleInstanceOnly: true, width:495, height:205);
        }

        private UIElement AboutCommand_GetUIElement(string s, object o)
        {
            return ((App)System.Windows.Application.Current).GetBanner();
        }


        private void CurrentUserDetailsCommand_CanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = this.Application != null && this.Application.FsMainEnvironment != null && this.Application.FsMainEnvironment.CurrentUser != null;
            e.Handled = true;
        }

        private void CurrentUserDetailsCommand_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            this.Application.NewDocument(this.Application.FsMainEnvironment.CurrentUser, openNewEnvironment:true);
        }


        private void NewHomePageCommand_CanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = true;
            e.Handled = true;
        }

        private void NewHomePageCommand_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            Document doc = ((ForeSite.App)App.Current).NewHomePage();

            if (doc != null)
                tcWindows.SelectedItem = doc;
        }



        private void NewSearchCommand_CanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = true;
            e.Handled = true;
        }

        private void NewSearchCommand_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            ((ForeSite.App)App.Current).NewSearch();
        }


        private void NewDocumentCommand_CanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = true;
            e.Handled = true;
        }

        private void NewDocumentCommand_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            //((ForeSite.App)App.Current).NewDocument_BuildingDesign();
        }


        private void NewNoteDocumentCommand_CanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = true;
            e.Handled = true;
        }
        private void NewNoteDocumentCommand_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            ((ForeSite.App)App.Current).NewDocument_Note();
        }


        private void NewBuildingDesignDocumentCommand_CanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = true;
            e.Handled = true;
        }
        private void NewBuildingDesignDocumentCommand_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            ((ForeSite.App)App.Current).NewDocument_BuildingDesign();
        }


        private void NewProjectDocumentCommand_CanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = true;
            e.Handled = true;
        }
        private void NewProjectDocumentCommand_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            ((ForeSite.App)App.Current).NewDocument_Project();
        }


        private void NewProjectWizardCommand_CanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = true;
            e.Handled = true;
        }
        private void NewProjectWizardCommand_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            ((ForeSite.App)App.Current).NewDocument_ProjectWizard();
        }

        private void NewContactDocumentCommand_CanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = true;
            e.Handled = true;
        }
        private void NewContactDocumentCommand_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            ((ForeSite.App)App.Current).NewDocument_Contact();
        }


        private void CloseCurrentDocumentCommand_CanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = (CurrentDocument != null);
            e.Handled = true;
        }

        private void CloseCurrentDocumentCommand_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            if (CurrentDocument != null)
            {
                CurrentDocument.Close();
            }
        }

        private void SaveCurrentDocumentCommand_CanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = (CurrentDocument != null) && (CurrentDocument.IsSynchronized == false);
            e.Handled = true;
        }

        private void SaveCurrentDocumentCommand_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            if (CurrentDocument != null)
            {
                CurrentDocument.Save();
            }
        }

        private void SaveCurrentDocumentAsCommand_CanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            // TEMP CODE: If "Save As" functionality is required for other documents then implement a 
            //            proper "interface" for requesting whether command can execute and for 
            //            requesting new name from user etc
            BuildingDesignDocument doc = this.CurrentDocument as BuildingDesignDocument;
            e.CanExecute = doc != null; 
            e.Handled = true;
        }

        private void SaveCurrentDocumentAsCommand_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            // TEMP CODE: If "Save As" functionality is required for other documents then implement a 
            //            proper "interface" for requesting whether command can execute and for 
            //            requesting new name from user etc
            BuildingDesignDocument doc = this.CurrentDocument as BuildingDesignDocument;
            if (doc != null)
                doc.SaveAs();
        }

        private void PrintCurrentDocumentCommand_CanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = (CurrentDocument != null) && (CurrentDocument.IsPrintAllowed == true);
            e.Handled = true;
        }

        private void PrintCurrentDocumentCommand_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            if (CurrentDocument != null)
            {
                CurrentDocument.Print();
            }
        }

        private void PrintPreviewCommand_CanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = (CurrentDocument != null) && (CurrentDocument.IsPrintAllowed == true);
            e.Handled = true;
        }

        private void PrintPreviewCommand_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            if (CurrentDocument != null)
            {
                CurrentDocument.PrintPreview();
            }
        }

        private void UndoCommand_CanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = (
                false &&        // TEMP: Disable undo/redo
                (CurrentDocument != null) && 
                (CurrentDocument.CommandQueue != null) && 
                (CurrentDocument.CommandQueue.CanUndo) &&
                (CurrentDocument.Viewer as BuildingDesignViewer).CanExecuteCommandQueue()
            );
            e.Handled = true;
        }

        private void UndoCommand_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            if (CurrentDocument != null)
                CurrentDocument.CommandQueue.Undo();
        }

        private void RedoCommand_CanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = (
                false &&        // TEMP: Disable undo/redo
                (CurrentDocument != null) && 
                (CurrentDocument.CommandQueue != null) && 
                (CurrentDocument.CommandQueue.CanRedo) &&
                (CurrentDocument.Viewer as BuildingDesignViewer).CanExecuteCommandQueue()
            );
            e.Handled = true;
        }

        private void RedoCommand_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            if (CurrentDocument != null)
                CurrentDocument.CommandQueue.Redo();
        }

        private void ZoomCommand_CanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            RoutedUICommand cmd = e.Command as RoutedUICommand;
            BuildingDesignDocument doc = CurrentDocument as BuildingDesignDocument;

            const double DRAWING_SCALE_MAX = 1;
            const double DRAWING_SCALE_MIN = 0.001;

            // Check Input
                if ((doc == null) || (cmd == null))
                {
                    e.CanExecute = false;
                    e.Handled = true;
                    return;
                }

            // STEP 2: Determine whether command can execute
                switch (cmd.Name) {
                    case "ZoomInCommand":
                        e.CanExecute = (doc.DrawingScalingFactor < DRAWING_SCALE_MAX);
                        break;

                    case "ZoomOutCommand":
                        e.CanExecute = (doc.DrawingScalingFactor > DRAWING_SCALE_MIN);
                        break;

                    case "ZoomToFitCommand":
                        //e.CanExecute = (doc.DrawingScalingFactor != doc.DrawingScalingFactorToFit);
                        e.CanExecute = true;
                        break;

                    default:
                        e.CanExecute = false;
                        break;

                }

            e.Handled = true;
        }

        private void ZoomCommand_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            RoutedUICommand cmd = e.Command as RoutedUICommand;
            BuildingDesignDocument doc = CurrentDocument as BuildingDesignDocument;

            const double DRAWING_SCALE_ZOOMFACTOR = 1.1;

            if (doc == null)
                return;

            switch (cmd.Name)
            {
                case "ZoomInCommand":
                    doc.DrawingScalingFactor *= DRAWING_SCALE_ZOOMFACTOR;
                    e.Handled = true;
                    break;

                case "ZoomOutCommand":
                    doc.DrawingScalingFactor /= DRAWING_SCALE_ZOOMFACTOR;
                    e.Handled = true;
                    break;

                case "ZoomToFitCommand":
                    doc.DrawingScalingFactor = doc.DrawingScalingFactorToFit;
                    e.Handled = true;
                    break;
            }

        }



        private void NewWindCodeManagerDocumentCommand_CanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            var environment = this.Application.FsMainEnvironment;
            e.CanExecute = (environment.CurrentUser.HasPermission(environment.Root, Permissions.UiAccessEngineeringAdministration));
            e.Handled = true;
        }
        private void NewWindCodeManagerDocumentCommand_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            this.Application.NewDocument_WindCodeManager();
        }


        private void NewInventoryManagerDocumentCommand_CanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            var environment = this.Application.FsMainEnvironment;
            e.CanExecute = (environment.CurrentUser.HasPermission(environment.Root, Permissions.UiAccessEngineeringAdministration));
            e.Handled = true;
        }
        private void NewInventoryManagerDocumentCommand_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            this.Application.NewDocument_InventoryManager();
        }


        private void NewPartScheduleManagerDocumentCommand_CanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            var environment = this.Application.FsMainEnvironment;
            e.CanExecute = (environment.CurrentUser.HasPermission(environment.Root, Permissions.UiAccessEngineeringAdministration));
            e.Handled = true;
        }
        private void NewPartScheduleManagerDocumentCommand_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            this.Application.NewDocument_PartScheduleManager();
        }


        private void NewSupplierPartsInventoryManagerDocumentCommand_CanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            var environment = this.Application.FsMainEnvironment;
            e.CanExecute = (environment.CurrentUser.HasPermission(environment.Root, Permissions.UiAccessSupplierPartsAdministration));
            e.Handled = true;
        }
        private void NewSupplierPartsInventoryManagerDocumentCommand_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            this.Application.NewDocument_SupplierPartsInventoryManager();
        }



        /*
        private void ZoomOutCommand_CanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = false;
            e.Handled = true;
        }

        private void ZoomOutCommand_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            if (CurrentDocument != null)
            {

            }
        }


        private void ZoomToFitCommand_CanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = false;
            e.Handled = true;
        }

        private void ZoomToFitCommand_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            if (CurrentDocument != null)
            {

            }
        } */


        private void NewUserManagerDocumentCommand_CanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            var environment = this.Application.FsMainEnvironment;
            e.CanExecute = (environment.CurrentUser.HasPermission(environment.Root, Permissions.UiAccessUserAdministration));
            e.Handled = true;
        }

        private void NewUserManagerDocumentCommand_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            this.Application.NewDocument_UserManager();
        }



        private void ExitCommand_CanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = true;
            e.Handled = true;
        }

        private void ExitCommand_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            this.Close();
        }


        #endregion // WPF Command Binding Implementation



        private void tcWindows_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Document doc = CurrentDocument;

            // STEP 1: Check current document. If there is no current document (or if the 
            //         current item in the collection is not recognised) then initialise 
            //         window properties to defaults.
                if (doc == null) 
                {
                    this.Title = this.Application.Title;
                }

            // STEP 2: Set window properties for current document
                if (doc != null)
                {
                    this.Title = String.Concat(this.Application.Title, ": ", doc.Title);
                }

            // STEP 3: Insert context sensitive toolbar into toolbar grid
                _contextToolbarDisconnect();
                _contextToolbarConnect(doc);

            // STEP 4: Set up "view" toolbar
                _viewToolbarClear();
                _viewToolbarPopulate(doc);
                
        }

        private void _contextToolbarConnect(Document doc)
        {
            // STEP 1: Ensure we have a reference to a valid document + toolbar
                if (doc == null)
                    return;

                if (doc.ToolBar == null)
                    return;

            // STEP 2: Configure the toolbar for use
                doc.ToolBar.Name = "tbContext";
                Grid.SetColumn(doc.ToolBar, 1);

                if (doc.ToolBar.Parent != null)
                {
                    if (doc.ToolBar.Parent is ItemsControl)
                        ((ItemsControl)doc.ToolBar.Parent).Items.Remove(doc.ToolBar);

                    if (doc.ToolBar.Parent is Panel)
                        ((Panel)doc.ToolBar.Parent).Children.Remove(doc.ToolBar);
                }


            // STEP 3: Include the toolbar in the layout
            ToolbarContainer.Children.Add(doc.ToolBar);

        }

        private void _contextToolbarDisconnect()
        {
            DependencyObject objToolbar = LogicalTreeHelper.FindLogicalNode(ToolbarContainer, "tbContext");
            ToolBar tb = objToolbar as ToolBar;

            if (tb != null)
            {
                ToolbarContainer.Children.Remove(tb);
            }
        }
       
        
        private void _viewToolbarPopulate(Document doc)
        {
            if ((doc == null) || (doc.PanelsInfo == null))
                return;

            foreach (PanelMetaData item in doc.PanelsInfo)
            {
                ToggleButton bt = new ToggleButton();
                if (item.Icon != null)
                {
                    Image img = new Image();
                    img.Source = item.Icon;
                    bt.Content = img;
                }
                else
                {
                    bt.Content = item.Label;
                }
                bt.Tag = item;
                bt.Click += new RoutedEventHandler(handleViewToolbarButtonClick);
                bt.IsChecked = ((doc.GetPanelVisibility(item.Id) & PanelVisibility.Visible) == PanelVisibility.Visible);

                StackPanel tooltip = new StackPanel();
                tooltip.MaxWidth = 300;
                TextBlock txt;

                txt = new TextBlock();
                txt.TextWrapping = TextWrapping.Wrap;
                txt.Text = item.Label;
                txt.FontWeight = FontWeights.Bold;
                tooltip.Children.Add(txt);

                txt = new TextBlock();
                txt.TextWrapping = TextWrapping.Wrap;
                txt.Text = item.Description;
                txt.FontWeight = FontWeights.Normal;
                tooltip.Children.Add(txt);

                bt.ToolTip = tooltip;

                

                tbView.Items.Add(bt);
            }
        }

        private ToggleButton _viewToolbarGetPanelToggleButton(string panelId)
        {
            panelId = panelId.ToLower();    // Perform case-insensitive match

            // Search each button in the toolbar to see if we can find one 
            // linked to the specified panel
            foreach (Object obj in tbView.Items)
            {
                if (obj is ToggleButton)
                {
                    ToggleButton bt = (ToggleButton)obj;

                    if (
                            (bt.Tag is PanelMetaData) &&
                            (((PanelMetaData)bt.Tag).Id.ToLower() == panelId)
                        )
                    {
                        return bt;
                    }
                }
            }

            // Button not found
            return null;
        }




        void handleViewToolbarButtonClick(object sender, RoutedEventArgs e)
        {
            ToggleButton bt = e.Source as ToggleButton;
            PanelVisibility vis = PanelVisibility.Hidden;

            if ((bt != null) && (bt.Tag is PanelMetaData))
            {
                vis = bt.IsChecked.Value ? PanelVisibility.Visible | PanelVisibility.Foreground : PanelVisibility.Hidden;


                CurrentDocument.SetPanelVisibility(((PanelMetaData)bt.Tag).Id, vis);
            }
        }

        private void _viewToolbarClear()
        {
            int idx = 0;
            while (idx < tbView.Items.Count)
            {
                FrameworkElement item = (tbView.Items[idx] as FrameworkElement);

                if ((item != null) && (item.Tag is PanelMetaData))
                {
                    // The current item is a control that is linked to a panel 
                    // in some way. Remove it.
                    tbView.Items.RemoveAt(idx);
                }
                else
                {
                    // The current item is not linked to a panel. We'll consider 
                    // it a "persistent" part of the toolbar and leave it alone.
                    idx++;
                }
            }
        }



        public Document CurrentDocument
        {
            get
            {
                return tcWindows.SelectedItem as Document;
            }
        }
        
    }
}
