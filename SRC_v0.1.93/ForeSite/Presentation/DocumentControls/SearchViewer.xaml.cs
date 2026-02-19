using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using ForeSite.CMF.Entities;
using ForeSite.CMF.Entities.Projects;
using ForeSite.UI;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Entities.Contact;
using Resolv.CMF.Schema;

using ForeSite.Designer.BuildingModel;


namespace ForeSite.Presentation.DocumentControls
{
    /// <summary>
    /// Interaction logic for SearchViewer.xaml
    /// </summary>
    public partial class SearchViewer : UserControl
    {
        public SearchViewer()
        {
            InitializeComponent();
        }


        #region Public Properties and Methods

        public CMFEnvironment Environment
        {
            get { return ctlResults != null ? ctlResults.Environment : null; }
            set
            {
                if (ctlResults.Environment == value)
                    return;

                ctlResults.Environment = value;
                ctlResults.FilterDomainId = value.CurrentUserSessionDomain.Id;

                RefreshFilter();
                RefreshActionButtonState();
            }
        }


        public void OpenEntity(Entity entity, bool showErrorMessages = true)
        {
            if (entity == null)
            {
                if (showErrorMessages)
                {
                    MessageBox.Show("Please select an item before clicking Open", "Whoops!", MessageBoxButton.OK, MessageBoxImage.Exclamation);
                }
                return;
            }

            ((App)Application.Current).NewDocument(entity, openNewEnvironment: true, flags: DocumentFlags.OpenInForeground, changePropagationMode:EnvironmentChangePropagationMode.Live);
        }

        public void OpenEntityDiagnostics(Entity entity, bool showErrorMessages = true)
        {
            if (entity == null)
            {
                if (showErrorMessages)
                {
                    MessageBox.Show("Please select an item in the list above", "Whoops!", MessageBoxButton.OK, MessageBoxImage.Exclamation);
                }
                return;
            }

            var environment = new BasicEnvironment(((App) Application.Current).FsSession, isGlobal: false);
            var displayEntity = environment.GetEntity(entity.Id, ObjectDetailLevel.ALL);

            Resolv.CMF.UI.WPF.Diagnostic.EntityDiagnosticWindow.Show(displayEntity);
        }

        #endregion // Public Properties and Methods



        #region Protected Methods

        private void RefreshActionButtonState()
        {
            bool projectSelected = (ctlResults.SelectedEntity as Project) != null;
            bool contactSelected = (ctlResults.SelectedEntity as Contact) != null;
            bool buildingSelected = (ctlResults.SelectedEntity as BuildingDesignResource) != null;

            btDiag.IsEnabled = contactSelected || projectSelected || buildingSelected;
            btOpen.IsEnabled = contactSelected || projectSelected || buildingSelected;
        }


        private void RefreshFilter()
        {
            if (ctlResults == null || cboFilterClass == null)
                return;

            object selectedValue = cboFilterClass.SelectedValue;

            ctlResults.FilterClassName = (selectedValue != null) 
                ? selectedValue.ToString() 
                : "";
        }

        #endregion // Protected Methods



        #region Event Handlers

        private void btRefresh_Click(object sender, RoutedEventArgs e)
        {
            ctlResults.Refresh();
        }

        private void cboFilterClass_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            this.RefreshFilter();
        }


        private void ctlResults_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            OpenEntity(ctlResults.SelectedEntity);
        }

        private void ctlResults_SelectedEntityChanged(object sender, EventArgs e)
        {
            this.RefreshActionButtonState();
        }

        private void btOpen_Click(object sender, RoutedEventArgs e)
        {
            OpenEntity(ctlResults.SelectedEntity, showErrorMessages:true);
        }

        private void btDiag_Click(object sender, RoutedEventArgs e)
        {
            OpenEntityDiagnostics(ctlResults.SelectedEntity, showErrorMessages: true);
        }


        #endregion // Event Handlers



    }


    // DISCARDS!
    //public void Refresh()
    //{
    //    // STEP 1: ABORT if cannot continue
    //        if (this.lstResults == null)
    //            return;

    //    // STEP 2: Initialise empty result
    //    IList<Entity> items = null;

    //    // STEP 3: Get entities if possible
    //        if (this.Environment != null)
    //        {
    //            // 2a) Get filter values
    //            string filterClass = "";
    //            var filterClassComboItem = cboFilterClass.SelectedItem as ComboBoxItem;
    //            if ((filterClassComboItem != null) && (filterClassComboItem.Tag != null))
    //                filterClass = filterClassComboItem.Tag.ToString();

    //            var filterDomain = _environment.Root;

    //            // 2b) If necessary references and filter values are set, fetch items from storage
    //            if ((_environment != null) && (_environment.System != null) && !String.IsNullOrEmpty(filterClass))
    //            {
    //                CMFSystem sys = _environment.System;
    //                Class itemClass;
    //                if (_environment.Classes.TryGetItem(filterDomain.Id, filterClass, out itemClass))
    //                {
    //                    items = _environment.Entities.GetEntities(filterDomain, itemClass);
    //                }
    //            }
    //        }



    //    // STEP 5: Display resulting items, or clear list
    //    this.lstResults.ItemsSource = items;
    //}


    //private void lstResults_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    //{
    //    btOpen_Click(sender, null);
    //}

    //private void lstResults_SelectionChanged(object sender, SelectionChangedEventArgs e)
    //{
    //    RefreshActionButtonState();
    //}
}
