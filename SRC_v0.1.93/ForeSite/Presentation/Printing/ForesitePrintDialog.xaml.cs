using System;
using System.Printing;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

using ForeSite.Designer.BuildingModel;


namespace ForeSite.Presentation.Printing
{
    #region partial class ForesitePrintDialog
    public partial class ForesitePrintDialog : System.Windows.Window, INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private BuildingPrintBatch _printBatch;

        #region Properties

        public BuildingDesignEnvironment Environment { get; private set; }

        protected void OnPropertyChanged(string name)
        {
            PropertyChangedEventHandler handler = PropertyChanged;
            if (handler != null)
                handler(this, new PropertyChangedEventArgs(name));
        }
        #endregion


        #region Constructors
        public ForesitePrintDialog(BuildingPrintBatch printBatch)
        {
            this.PrintBatch = printBatch;
            InitializeComponent();
        }

        public BuildingPrintBatch PrintBatch
        {
            get { return _printBatch; }
            protected set
            {
                if (this._printBatch == value)
                    return;

                this._printBatch = value;

                OnPropertyChanged("PrintBatch");
            }
        }


        #endregion //Constructors

        private void SaveSettings()
        {
            this.PrintBatch.SaveSettings();
        }
        
        #region Number of Copies related stuff
        //public void NumberUpDown() 
        //{ 
        //    InitializeComponent();
        //    NumCopiesTxt.Text = Settings.CopyCount.ToString(); 
        //}

        private void NumCopiesUpClick(object sender, RoutedEventArgs e) 
        {
            if (PrintBatch.DefaultPrintSettings.CopyCount < 999)
                PrintBatch.DefaultPrintSettings.CopyCount++;
        }

        private void NumCopiesDownClick(object sender, RoutedEventArgs e) 
        {
            if (PrintBatch.DefaultPrintSettings.CopyCount > 1)
                PrintBatch.DefaultPrintSettings.CopyCount--;
        }

        private void NumCopiesTextChanged(object sender, TextChangedEventArgs e) 
        {
        //    int text = 1;
        //    if (!Int32.TryParse(NumCopiesTxt.Text, out text))
        //    {
        //        NumCopiesTxt.Text = Settings.CopyCount.ToString();
        //        NumCopiesTxt.SelectionStart = NumCopiesTxt.Text.Length;
        //    }
        //    else
        //        if(Settings != null)
        //            Settings.CopyCount = Int32.Parse(NumCopiesTxt.Text);
        }
        #endregion


        public void ShowPrinterConfigDialog(object sender, RoutedEventArgs e)
        {
            PrintBatch.DefaultPrintSettings.ShowPrinterConfigDialog(System.Windows.Application.Current.MainWindow);
        }

        private void PrintClick(object sender, RoutedEventArgs e)
        {
            if (PrintBatch.DefaultPrintSettings.Printer == null)
            {
                MessageBox.Show("No Printer Avaliable.");
                return;
            }

            this.SaveSettings();
            this.Close();

            //this.PrintBatch.Print();
            this.PrintBatch.QueuePrintJobs();
        }

        private void PrintPreviewClick(object sender, RoutedEventArgs e)
        {
            if (PrintBatch.DefaultPrintSettings.Printer == null)
            {
                MessageBox.Show("No Printer Avaliable.");
                return;
            }

            this.SaveSettings();
            this.Close();

            PrintPreview previewWindow = new PrintPreview(this.PrintBatch);
            previewWindow.ShowDialog();
        }

        private void CancelClick(object sender, RoutedEventArgs e)
        {
            this.Close();
        }




    }
    #endregion

    #region Value converters
    public class PrintStatusToDescriptionConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            switch ((PrintQueueStatus)value)
            {
                case PrintQueueStatus.None:
                    return "Ready";

                default: //Lots additiona errors that can be stacked... expand if necessary.
                    return "Not Ready. Please check printer.";
            }
        }

        public object ConvertBack(object value, Type targetType,
          object parameter, System.Globalization.CultureInfo culture)
        { throw new NotImplementedException(); }
    }

    public class NumCopiesToCollateEnabledConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            if (Int32.Parse(value.ToString()) > 1)
                return true;
            else
               return false;
        }

        public object ConvertBack(object value, Type targetType,
          object parameter, System.Globalization.CultureInfo culture)
        { throw new NotImplementedException(); }
    }

    public class CollateCheckBoxToImageIconConverter : IValueConverter
     {
         public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
         {
             if ((bool)value)
                 return "/Resources/Images/PrintingIcons/Icon_Print_Collate_True.bmp";
             else
                 return "/Resources/Images/PrintingIcons/Icon_Print_Collate_False.bmp";
         }

         public object ConvertBack(object value, Type targetType,
           object parameter, System.Globalization.CultureInfo culture)
         { throw new NotImplementedException(); }
     }
    #endregion
}
