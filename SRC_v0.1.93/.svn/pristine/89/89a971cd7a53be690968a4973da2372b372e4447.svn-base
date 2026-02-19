using System;

namespace ForeSite.Presentation.Wizards.Common
{
    /// <summary>
    /// Interaction logic for CustomerCreate.xaml
    /// </summary>
    public partial class ContactCreatePage : WizardPage
    {
        public ContactCreatePage(ContactCreateViewModel model, string key, string title = "") 
            : base(model, key)
        {
            this.InitializeComponent();

            // Override XAML title
            if (!String.IsNullOrEmpty(title))
                this.Title = title;
        }


        public override bool ContentCanScroll
        {
            get { return true; }
        }

        protected override void OnDataContextSet(WizardPageViewModel model)
        {
            base.OnDataContextSet(model);
            this.BindModelData();
        }

        protected override void OnInitialized(EventArgs e)
        {
            base.OnInitialized(e);
            this.BindModelData();
        }


        protected void BindModelData()
        {
            // Pass Model information (Contact to edit) to child Contact editor control
            if (this.ctlContactDetails == null)
                return;

            var modelNative = this.PageViewModel as ContactCreateViewModel;
            if (modelNative != null)
            {
                this.ctlContactDetails.Environment = modelNative.ModelNative.Environment;
                this.ctlContactDetails.DataSource = modelNative.Contact;
            }
            else
            {
                this.ctlContactDetails.Environment = null;
                this.ctlContactDetails.DataSource = null;
            }
        }

    }
}
