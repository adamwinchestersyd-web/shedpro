using System;
using System.Diagnostics;
using System.Windows;
using ForeSite.CMF.Entities;
using ForeSite.CMF.Entities.Projects;
using ForeSite.Designer.BuildingModel;
using ForeSite.Presentation.Wizards.Common;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Entities.Contact;
using Resolv.CMF.Entities.Location;
using Resolv.CMF.UI.WPF;
using Resolv.WPF.DataBinding.Conversion;

namespace ForeSite.Presentation.Wizards.ProjectWizard
{
    #region Supporting Types

    public enum SiteAddressSource : int
    {
        UNSPECIFIED = 0,
        CustomerAddress = 1,
        CustomAddress = 2
    }


    public sealed class SiteAddressSourceToBooleanConverter : EnumToBooleanConverterBase<SiteAddressSource>
    {

    }

    #endregion // Supporting Types

    public class ProjectWizardViewModel : WizardViewModel
    {
        #region Wizard Step Identifiers

        private const string C_PAGEKEY_CUSTOMER_OPTION = "CustomerOption";
        private const string C_PAGEKEY_CUSTOMER_SELECT = "CustomerSelect";
        private const string C_PAGEKEY_CUSTOMER_CREATE = "CustomerCreate";

        private const string C_PAGEKEY_LIASON_OPTION = "CustomerLiasonOption";
        private const string C_PAGEKEY_LIASON_SELECT = "CustomerLiasonSelect";
        private const string C_PAGEKEY_LIASON_CREATE = "CustomerLiasonCreate";

        private const string C_PAGEKEY_PROJECT = "Project";

        private const string C_PAGEKEY_BUILDING = "Building";

        #endregion // Wizard Step Identifiers


        #region Field Declarations

        private BuildingDetailsViewModel _buildingDetails;

        #endregion // Field Declarations


        #region Constructors

        public ProjectWizardViewModel(CMFEnvironment environment) 
            : base(environment, "New Project")
        {
            if (!(environment is BuildingDesignEnvironment))
                throw new Exception("Internal Error: ProjectWizardViewModel cannot be initialised using a CMF Environment that is not derived from BuildingDesignEnvironment");

            // Set initial page
            //this.CurrentPageKey = C_PAGEKEY_CUSTOMER_OPTION;

            this.Project = new Project(this.Environment, new EntityInitArgs(ObjectInitState.New))
            {
                Domain = this.Environment.CurrentUserSessionDomain,
                Staff = (this.Environment.CurrentUser != null) 
                    ? this.Environment.CurrentUser.Details as Contact 
                    : null
            };

            // Default site address to customer address
            this.SiteAddressSource = SiteAddressSource.CustomerAddress;

        }

        #endregion // Constructors


        #region Public Properties

        public SiteAddressSource SiteAddressSource { get; set; }
        public Address SiteAddressCustom { get; set; }

        public ContactOption CustomerOption { get; set; }
        public Contact CustomerContact
        {
            get { return this.Project.Customer; }
            set { this.Project.Customer = value; }
        }

        public ContactOption CustomerLiasonOption { get; set; }
        public Contact CustomerLiasonContact
        {
            get { return this.Project.Liaison; }
            set { this.Project.Liaison = value; }
        }

        public Contact StaffContact
        {
            get { return this.Project.Staff; }
            set
            {
                this.Project.Staff = value;
            }
        }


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

        public Project Project
        {
            get; 
            set;
        }

        #endregion // Public Properties



        /// <summary>
        /// Gets the domain within which the current user may operate
        /// </summary>
        public Guid ActiveDomainId
        {
            get
            {
                var environment = this.Environment;
                return (environment != null && environment.CurrentUserSession != null && environment.CurrentUser != null)
                    ? environment.CurrentUserSession.DomainId
                    : Domain.RootDomainId;
            }
        }



        public override string StartPageKey
        {
            get { return C_PAGEKEY_CUSTOMER_OPTION; }
        }


        protected override string DoGetNextPageKey()
        {
            switch (this.CurrentPageKey)
            {
                // Step 1 Page: Customer new/existing selection
                case C_PAGEKEY_CUSTOMER_OPTION:
                {
                    var currentPageModel = this.GetCurrentPageViewModelAs<CustomerOptionSelectViewModel>();  // Will throw exception if current page model is null or wrong type
                    switch (currentPageModel.Option)
                    {
                        case ContactOption.New:
                            // return C_PAGEKEY_BUILDING;  //DEBUG USE
                            return C_PAGEKEY_CUSTOMER_CREATE;   // go to "create customer" step
                        case ContactOption.Existing:
                            return C_PAGEKEY_CUSTOMER_SELECT;   // go to "select customer" step
                        default:
                            return C_PAGEKEY_UNKNOWN;           // Using "linked" details not supported!!!
                    }
                }

                // Step 1a,1b Pages:
                case C_PAGEKEY_CUSTOMER_SELECT:
                case C_PAGEKEY_CUSTOMER_CREATE:
                    return C_PAGEKEY_LIASON_OPTION;

                // Step 2: Page: Customer Liason linked/new/existing selection
                case C_PAGEKEY_LIASON_OPTION:
                {
                    var currentPageModel = this.GetCurrentPageViewModelAs<CustomerLiasonOptionSelectViewModel>();  // Will throw exception if current page model is null or wrong type
                    switch (currentPageModel.Option)
                    {
                        case ContactOption.New:
                            return C_PAGEKEY_LIASON_CREATE; // go to "create liason" step
                        case ContactOption.Existing:
                            return C_PAGEKEY_LIASON_SELECT; // go to "select liason" step
                        case ContactOption.Linked:
                            return C_PAGEKEY_PROJECT;  // Skip to step 3
                        default:
                            return C_PAGEKEY_UNKNOWN;
                    }
                }

                // Step 2a,2b Pages:
                case C_PAGEKEY_LIASON_CREATE:
                case C_PAGEKEY_LIASON_SELECT:
                    return C_PAGEKEY_PROJECT;  // Go to step 3

                // Step 3 Page: Project Details
                case C_PAGEKEY_PROJECT:
                    return C_PAGEKEY_BUILDING;  // Go to Step 4

                // Step 4 Page: Building Details
                case C_PAGEKEY_BUILDING:
                    return "";      // End of wizard
            }

            return base.DoGetNextPageKey();
        }

        protected override bool DoFinish()
        {
            // STEP 1: ABORT if nothing to do
                if (!this.CurrentPage.PageViewModel.UpdateWizardModel())
                    return false;

            // STEP 2: Populate project with specified new design
                Project project;
                BuildingDesignResource buildingDesign;

                if (!this.CreateProjectAndBuildingDesign(out project, out buildingDesign))
                {
                    return false;
                }

            // STEP 4: Launch Building Design Viewer
                App application = (App)Application.Current;
                application.NewDocument_BuildingDesign(buildingDesign);

            //Close Wizard
            return true;
        }


        /// <summary>
        /// Completes the wizard and creates the resulting project and building design
        /// </summary>
        /// <param name="project"></param>
        /// <param name="buildingDesign"></param>
        /// <returns></returns>
        public bool CreateProjectAndBuildingDesign(out Project project, out BuildingDesignResource buildingDesign)
        {
            project = null;
            buildingDesign = null;

            // STEP 1: ABORT if nothing to do
                if (this.CurrentPage != null && !this.CurrentPage.PageViewModel.UpdateWizardModel())
                    return false;

            // STEP 2: Populate project with specified new design
                buildingDesign = this.BuildingDetails.GetBuildingDesign();
                buildingDesign.Title = "Design #1";
                this.Project.Resources.AppendValue(buildingDesign, PropertySetArgs.UserSpecifiedValue);

            // STEP 3: Save the project
                project = this.Project;
                project.Save(new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced });

            // RETURN: Success
            return true;
        }

        public bool CreateProjectAndBuildingDesign()
        {
            Project project;
            BuildingDesignResource buildingDesign;

            return this.CreateProjectAndBuildingDesign(out project, out buildingDesign);
        }


        public override bool DoGetCanFinish()
        {
            if (this.CurrentPageKey != C_PAGEKEY_BUILDING)
                return false;

            if (!this.CurrentPage.PageViewModel.IsValid)
                return false;

            return true;
        }

        protected override WizardPage DoInitializePage(string key)
        {
            switch (key)
            {
                case C_PAGEKEY_CUSTOMER_OPTION:
                    return new ContactOptionSelectPage(new CustomerOptionSelectViewModel(this), C_PAGEKEY_CUSTOMER_OPTION, "step 1: select customer");

                case C_PAGEKEY_CUSTOMER_CREATE:
                    return new ContactCreatePage(new CustomerCreateViewModel(this), C_PAGEKEY_CUSTOMER_CREATE, "step 1: enter new customer details");

                case C_PAGEKEY_CUSTOMER_SELECT:
                    return new ContactSelectPage(new CustomerSelectViewModel(this), C_PAGEKEY_CUSTOMER_SELECT, "step 1: select existing customer");


                case C_PAGEKEY_LIASON_OPTION:
                    return new ContactOptionSelectPage(new CustomerLiasonOptionSelectViewModel(this), C_PAGEKEY_LIASON_OPTION, "step 2: select customer contact");

                case C_PAGEKEY_LIASON_CREATE:
                    return new ContactCreatePage(new CustomerLiasonCreateViewModel(this), C_PAGEKEY_LIASON_CREATE, "step 2: enter new customer contact details");

                case C_PAGEKEY_LIASON_SELECT:
                    return new ContactSelectPage(new CustomerLiasonSelectViewModel(this), C_PAGEKEY_LIASON_SELECT, "step 2: select existing customer contact");


                case C_PAGEKEY_PROJECT:
                    return new ProjectDetailsPage(new ProjectDetailsViewModel(this), C_PAGEKEY_PROJECT, "step 3: project details");

                case C_PAGEKEY_BUILDING:
                    return new BuildingDetailsPage(this.BuildingDetails, C_PAGEKEY_BUILDING, "step 4: building details");


                default:
                    return null;    // This will result in a "not found" exception
            }
        }
    }

}
