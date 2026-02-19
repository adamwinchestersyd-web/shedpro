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
    public partial class SummaryPage : WizardPage
    {
        public SummaryPage(SummaryViewModel model, string key, string title = "") 
            : base(model, key)
        {
            this.InitializeComponent();

            // Override XAML title
            if (!String.IsNullOrEmpty(title))
                this.Title = title;
        }




        public SummaryViewModel PageViewModelNative
        {
            get { return this.PageViewModel as SummaryViewModel; }
        }
        
    }
}
