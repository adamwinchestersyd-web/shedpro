using System;
using ForeSite.Presentation.Wizards.ProjectWizard;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Entities.Contact;
using Resolv.CMF.Schema;

namespace ForeSite.Presentation.Wizards.Common
{
    /// <summary>
    /// Interaction logic for CustomerCreate.xaml
    /// </summary>
    public partial class ContactSelectPage : WizardPage
    {
        public ContactSelectPage(ContactSelectViewModel model, string key, string title = "") 
            : base(model, key)
        {
            this.InitializeComponent();

            // Override XAML title
            if (!String.IsNullOrEmpty(title))
                this.Title = title;

            this.Environment = (this.ProjectWizardViewModel.Environment);
        }


        public bool IsBinding { get; protected set; }

        private CMFEnvironment _environment;
        public CMFEnvironment Environment
        {
            get { return _environment; }
            set
            {
                if (_environment == value)
                    return;

                this._environment = value;

                this.BindModelData();
            }
        }


        public ProjectWizardViewModel ProjectWizardViewModel
        {
            get { return ((this.PageViewModel != null) ? this.PageViewModel.Model as ProjectWizardViewModel : null); }
        }

        
        public ContactSelectViewModel ViewModelNative
        {
            get { return this.PageViewModel as ContactSelectViewModel; }
        }

        protected override void OnDataContextSet(WizardPageViewModel model)
        {
            base.OnDataContextSet(model);
            this.BindModelData();
        }

        protected override void OnInitialized(EventArgs e)
        {
            base.OnInitialized(e);

            this.ctlEntitySelector.SelectedEntityChanged += new EventHandler(ctlEntitySelector_SelectedEntityChanged);

            this.BindModelData();
        }

        void ctlEntitySelector_SelectedEntityChanged(object sender, EventArgs e)
        {
            // Update model
            if (this.ViewModelNative == null)
                return;

            if (!this.IsBinding)
                this.ViewModelNative.Contact = ctlEntitySelector.SelectedEntity as Contact;
        }


        protected void BindModelData()
        {
            // STEP 1: ABORT if not possible to continue
                if (!this.IsInitialized)
                    return;

            // STEP 2: FLAG Binding in progress
                this.IsBinding = true;

            // STEP 3: Pass Model information to child entity selector control
                // 3a) Environment
                    this.ctlEntitySelector.Environment = this.Environment;  // This will trigger a refresh

                // 3b) Currently selected contact
                    this.ctlEntitySelector.SelectedEntity = (this.ViewModelNative != null) ? this.ViewModelNative.Contact : null;

                // 3c) Filter available contacts by category
                    var categoriesIdCriteria = (this.ViewModelNative != null) ? this.ViewModelNative.ContactCategoryFilter : null;
                    if (this.Environment != null && categoriesIdCriteria != null && categoriesIdCriteria.Length > 0)
                    {
                        var criteria = OrderedCollectionPropertyValue.GetFilterExpressionContainingAnyOf(
                            this.Environment.Properties.GetItem(Contact.EntityType.PROPID_Categories),
                            this.Environment.Entities.GetEntities(categoriesIdCriteria)
                        );
                        this.ctlEntitySelector.FilterExpression = criteria;
                    }

            // STEP 4: Initialise other control properties
                this.ctlEntitySelector.SortPropertyNames = String.Concat(Contact.EntityType.PROPNAME_NameLast, ",", Contact.EntityType.PROPNAME_NameFirst);

            // STEP 5: FLAG no longer binding
                this.IsBinding = false;
        }

        private void ctlEntitySelector_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            // Attempt to navigate to next page. Operation will silently fail if required input on this page is not set.
            if (this.WizardViewModel != null)
                this.WizardViewModel.GoToNextPage();
        }

    }
}
