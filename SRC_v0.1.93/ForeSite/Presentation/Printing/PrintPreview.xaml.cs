using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using ForeSite.Designer.BuildingModel;

namespace ForeSite.Presentation.Printing
{
    /// <summary>
    /// Interaction logic for PrintPreview.xaml
    /// </summary>
    public partial class PrintPreview : System.Windows.Window
    {
        private PrintBatch _printBatch;

        public BuildingDesignEnvironment Environment { get; private set; }

        public PrintPreview(PrintBatch printBatch)
        {
            if (printBatch == null)
                throw new Exception("Can not get valid reference to ShedDesignerPrintSettings");

            _printBatch = printBatch;

            this.Loaded += new RoutedEventHandler(PrintPreview_Loaded);
            InitializeComponent();

            this.Document = _printBatch.GetOutputDocument();
        }


        void PrintPreview_Loaded(object sender, RoutedEventArgs e)
        {
            var settings = this.PrintBatch.DefaultPrintSettings;

            if (settings != null && settings.Printer != null)
            {
                btPrint.ToolTip = "Print " + settings.CopyCount + (settings.CopyCount > 1 ? " copies" : " copy") + ", using the " + settings.Printer.Name + " printer";
            }
            else
            {
                btPrint.IsEnabled = false;
                btPrint.ToolTip = "Cannot print because there is no current printer selected";
            }
        }

        public PrintBatch PrintBatch
        {
            get { return _printBatch; }
            private set
            {
                if (value == null)
                    throw new ArgumentNullException("value", "PrintPreview.PrintBatch cannot be null");

                _printBatch = value;
            }
        }


        public IDocumentPaginatorSource Document
        {
            get { return viewer.Document; }
            set { viewer.Document = value; }

        }

        private void viewer_PageViewsChanged(object sender, EventArgs e)
        {
        }


        private void btPrint_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
            _printBatch.Print();
        }

        private void btSettings_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
            
            var printDialog = this.PrintBatch.GetSettingsDialog();
            if (printDialog == null)
            {
                MessageBox.Show("There are no user-editable settings for this print job", "No Settings Available", MessageBoxButton.OK, MessageBoxImage.Exclamation);
                return;
            }

            printDialog.ShowDialog();
        }

        private void btClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
