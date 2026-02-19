using System;
using ForeSite.CMF.AccessControl;
using ForeSite.CMF.Entities;
using Resolv.CMF.Entities;

namespace ForeSite.Presentation.Wizards.ProjectWizard
{
    /// <summary>
    /// Interaction logic for CustomerCreate.xaml
    /// </summary>
    public partial class ProjectDetailsPage : WizardPage
    {
        public ProjectDetailsPage(ProjectDetailsViewModel model, string key, string title = "") 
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
            // Pass Model information to embedded user control
            if (this.vecMain == null)
                return;

            var modelNative = this.PageViewModel as ProjectDetailsViewModel;
            var environment = (modelNative != null) ? modelNative.ProjectWizardViewModel.Environment : null;
            this.vecMain.SourceEntity = (modelNative != null) ? modelNative.Project : null;

            Guid filterDomainId = (modelNative != null) 
                ? modelNative.ProjectWizardViewModel.ActiveDomainId 
                : Domain.RootDomainId;

            // TEMP CODE: This should be initialised by the "Controller" attached property
            staffSelector.Environment = environment;

            // TEMP CODE: This could be put into XAML
            staffSelector.FilterDomainId = filterDomainId;
            staffSelector.FilterContactCategoryNames = ContactCategories.StaffCategoryName;

            // TEMP CODE: List of visible domains should be filtered by user permission
            cboDomain.TargetDomainEID = filterDomainId;
        }


    }
}
