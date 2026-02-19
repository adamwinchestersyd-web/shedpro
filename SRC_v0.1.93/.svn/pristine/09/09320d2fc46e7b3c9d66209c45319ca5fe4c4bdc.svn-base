using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using ForeSite.Presentation.Wizards.Common;
using ForeSite.Presentation.Wizards.ProjectWizard;
using Microsoft.WindowsAPICodePack.Dialogs;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Entities.Contact;
using Resolv.CMF.Schema;


namespace ForeSite.Presentation.Wizards.SupplierPricingImportWizard
{
    /// <summary>
    /// Interaction logic for CustomerCreate.xaml
    /// </summary>
    public partial class ReviewPage : WizardPage
    {
        public ReviewPage(ReviewViewModel model, string key, string title = "") 
            : base(model, key)
        {
            this.InitializeComponent();

            // Override XAML title
            if (!String.IsNullOrEmpty(title))
                this.Title = title;
        }




        public ReviewViewModel PageViewModelNative
        {
            get { return this.PageViewModel as ReviewViewModel; }
        }










        private void btReportExportClipboard_Click(object sender, RoutedEventArgs e)
        {
            // STEP 1: Get Report
                string report = this.PageViewModelNative.OperationReport;
            
            // STEP 2: Copy to Clipboard
                Clipboard.SetText(report, TextDataFormat.Text);

            // STEP 3: Confirm to User
                if (!this._promptShown)
                {
                    MessageBox.Show(
                        messageBoxText: "The summary information shown on this page has been copied to the windows clipboard. You can paste it into a word processor, or into notepad by selecting Edit --> Paste (or pressing Ctrl + V) in your chosen word processor or text editor.", 
                        caption: "Report Available on Clipboard", 
                        button: MessageBoxButton.OK, 
                        icon: MessageBoxImage.Information
                    );

                    this._promptShown = true;
                }
        }

        private bool _promptShown = false;

    }
}
