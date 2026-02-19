using System.ComponentModel;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using Resolv.CMF;
using Resolv.CMF.Storage.Exporters;
using Resolv.CMF.UI;
using Resolv.CMF.UI.WPF.EntityEditors;
using Resolv.Extensions.System.IO;
using Resolv.Extensions.System.UI;

namespace ForeSite.UI.InventoryUI
{
    /// <summary>
    /// Interaction logic for InventoryEditor.xaml
    /// </summary>
    public partial class InventoryEditor : UserControl, ICMFViewer, INotifyPropertyChanged
    {
        private CMFEnvironment _environment;

        public InventoryEditor()
        {
            InitializeComponent();
        }

        #region Implementation of ICMFViewer

        public CMFEnvironment Environment
        {
            get { return this._environment; }
            set 
            {
                if (this._environment == value)
                    return;

                this._environment = value;

                this.CSectionDirectory.Environment = this._environment;
                this.ZSectionDirectory.Environment = this._environment;
                this.TopHatDirectory.Environment = this._environment;

                this.FlashingDirectory.Environment = this._environment;

                this.SheetMetalDirectory.Environment = this._environment;

                this.BacketDirectory.Environment = this._environment;
                this.FixingDirectory.Environment = this._environment;

                this.OpeningsDirectory.Environment = this._environment;

                this.GuttersDirectory.Environment = this._environment; 
                this.DownpipesDirectory.Environment = this._environment;

                this.LaborDirectory.Environment = this._environment;

                this.GenericPartsDirectory.Environment = this._environment;


                OnPropertyChanged("Environment");
            }
        }

        public bool EnvironmentDisposeOnClose
        {
            get { return false; }
            set { throw new ReadOnlyException(); }
        }

        public bool EnvironmentDisposeOnCloseIsSupported
        {
            get { return false; }
        }

        public bool CMFViewerClose(bool forceClose)
        {
            this.CSectionDirectory.CMFViewerClose(forceClose);

            // RETURN: Success
            return true;
        }

        #endregion



        #region INotifyPropertyChanged Implementation

        public event System.ComponentModel.PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            this.OnPropertyChanged(new PropertyChangedEventArgs(propertyName));
        }

        protected void OnPropertyChanged(PropertyChangedEventArgs e)
        {
            var handler = this.PropertyChanged;
            if (handler != null)
                handler(this, e);
        }

        #endregion // INotifyPropertyChanged Implementation

        private void btExportCsv_OnClick(object sender, RoutedEventArgs e)
        {
            // Determine which tab is open
            EntityDirectoryControl selectedInventory = tcTabs.SelectedContent as EntityDirectoryControl;
            if (selectedInventory == null)
            {
                MessageBox.Show("Please select a tab before clicking Export", "Whoops!", MessageBoxButton.OK, MessageBoxImage.Exclamation);
                return;
            }

            var cmfClass = selectedInventory.FilterClass;
            if (cmfClass == null)
            {
                MessageBox.Show("Internal Error. Could not determine which type of inventory item is being displayed onscreen", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }


            CsvConfiguration csvConfig = new CsvConfiguration() { IncludeMappedPropertiesOnly = false, IncludeHiddenProperties = true, IncludeReadOnlyProperties = true, IncludeVirtualProperties = true };
            CsvExporter exporter = new CsvExporter(this.Environment.Root, new [] {cmfClass}, csvConfig );


            // STEP 1: Generate unique filename
                string filePath = FileSystem.GetTempFileName("csv");

            // STEP 2: Generate file
                exporter.ExportToFile(selectedInventory.Items, filePath);

            // STEP 3: Open file in Excel
                ShellHelpers.OpenFileWithFocus(filePath, "Parts List");
        }
    }
}
