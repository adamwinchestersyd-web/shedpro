using System;
using System.IO;
using System.Linq;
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
    public partial class SourceSelectPage : WizardPage
    {
        public SourceSelectPage(SourceSelectViewModel model, string key, string title = "") 
            : base(model, key)
        {
            this.InitializeComponent();

            // Override XAML title
            if (!String.IsNullOrEmpty(title))
                this.Title = title;
        }




        public SourceSelectViewModel PageViewModelNative
        {
            get { return this.PageViewModel as SourceSelectViewModel; }
        }


      



        private void btFilePathBrowse_Click(object sender, System.Windows.RoutedEventArgs e)
        {



            var dialog = new CommonOpenFileDialog
            {
                EnsurePathExists = true,
                EnsureFileExists = false,
                AllowNonFileSystemItems = true,
                Multiselect = false,
                IsFolderPicker = false,
                InitialDirectory = this.PageViewModelNative.FileDirectory,
                Title = "Select a file to import"
            };
            //dialog.Filters.Add(new CommonFileDialogFilter("JPEG Images", "jpg"));
            //dialog.IsFolderPicker = true;

            CommonFileDialogResult result = dialog.ShowDialog();
            switch (result)
            {
                case CommonFileDialogResult.Cancel:
                case CommonFileDialogResult.None:
                    return;

                case CommonFileDialogResult.Ok:
                    if (String.IsNullOrEmpty(dialog.FileName))
                    {
                        MessageBox.Show("You must select a file", "Nothing selected", MessageBoxButton.OK, MessageBoxImage.Exclamation);
                        return;
                    }

                    //this.txtSourceDirectory.Text = dialog.FileName;
                    this.PageViewModelNative.FilePath = dialog.FileNames.FirstOrDefault();
                    return;
            }
        }
    }
}
