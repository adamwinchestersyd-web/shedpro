using System;
using System.Diagnostics;
using ForeSite.CMF.Entities;
using ForeSite.CMF.Entities.Projects;
using ForeSite.Designer.BuildingModel;
using ForeSite.Presentation.Wizards.Common;
using Resolv.CMF;
using Resolv.CMF.Entities.Contact;
using Resolv.CMF.UI.WPF;

namespace ForeSite.Presentation.Wizards.BuildingWizard
{
    public class BuildingWizardViewModel : WizardViewModel
    {
        private const string C_PAGEKEY_BUILDING = "Building";

        private BuildingDetailsViewModel _buildingDetails;

        #region Constructors

        public BuildingWizardViewModel(CMFEnvironment environment) 
            : base(environment, "New Building")
        {
            if (!(environment is BuildingDesignEnvironment))
                throw new Exception("Internal Error: BuildingWizardViewModel cannot be initialised using a CMF Environment that is not derived from BuildingDesignEnvironment");

            this.Environment = environment;
            
        }

        public BuildingWizardViewModel(CMFEnvironment environment, Project project)
            : this(environment)
        {
            this.Project = project;
        }

        #endregion // Constructors



        #region Public Properties

        public BuildingDetailsViewModel BuildingDetails
        {
            get
            {
                if (this._buildingDetails == null)
                    this._buildingDetails = new BuildingDetailsViewModel(this);

                return _buildingDetails;
            }
            set { this._buildingDetails = value; }
        }

        public Project Project { get; private set; }

        #endregion // Public Properties



        public override string StartPageKey
        {
            get { return C_PAGEKEY_BUILDING; }
        }

        protected override string DoGetNextPageKey()
        {
            switch (this.CurrentPageKey)
            {
                // This wizard only has 1 page - Building Details
                case C_PAGEKEY_BUILDING:
                    return "";      // End of wizard
            }

            return base.DoGetNextPageKey();
        }

        protected override bool DoFinish()
        {
            // STEP 1: ABORT if wizard model is not valid
                if (!this.CurrentPage.PageViewModel.UpdateWizardModel())
                    return false;

            // STEP 2: Create and Save building design
                BuildingDesignResource buildingDesign;
                if (!this.CreateBuildingDesign(out buildingDesign))
                {
                    // RETURN: Failure (do not close wizard)
                    return false;
                }

            // STEP 3: Launch Building Design Viewer
                App application = (App)System.Windows.Application.Current;
                application.NewDocument_BuildingDesign(buildingDesign);

            // RETURN: SUCCESS (Close Wizard)
            return true;
        }


        public bool CreateBuildingDesign(out BuildingDesignResource buildingDesign)
        {
            buildingDesign = null;

            // Ensure model properties are applied
            if (!this.CurrentPage.PageViewModel.UpdateWizardModel())
                return false;

            //Construct the project
            buildingDesign = this.BuildingDetails.GetBuildingDesign();
            buildingDesign.Title = "Design #" + (this.Project.GetResourceCount(buildingDesign.Class) + 1);

            if (this.Project != null)
            {
                this.Project.Resources.AppendValue(buildingDesign, PropertySetArgs.UserSpecifiedValue);
                this.Project.Save();
            }

            return true;
        }


        public override bool DoGetCanFinish()
        {
            if (!this.CurrentPage.PageViewModel.IsValid)
                return false;

            return true;
        }

        protected override WizardPage DoInitializePage(string key)
        {
            switch (key)
            {
                case C_PAGEKEY_BUILDING:
                    return new BuildingDetailsPage(this.BuildingDetails, C_PAGEKEY_BUILDING, "new building details");

                default:
                    return null;    // This will result in a "not found" exception
            }
        }
    }

}
