using System;
using ForeSite.CMF.Entities;
using ForeSite.CMF.Entities.Projects;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Entities.Contact;
using Resolv.CMF.Entities.Location;
using Resolv.CMF.MVVM.Validation;
using Resolv.WPF.DataBinding.Conversion;
using Resolv.WPF.MVVM.Validation;

namespace ForeSite.Presentation.Wizards.ProjectWizard
{
    public sealed class ProjectDetailsViewModel : WizardPageViewModel
    {
        private const string PROPNAME_Project = "Project";
        private const string PROPNAME_ProjectLabel = "ProjectLabel";
        private const string PROPNAME_SiteAddressSource = "SiteAddressSource";
        private const string PROPNAME_SiteAddressCustom = "SiteAddressCustom";
        private const string PROPNAME_SiteAddress = "SiteAddress";


        private SiteAddressSource _siteAddressSource;
        private Address _siteAddressCustom;


        //private string _promptLabel; //YingZ: Not currently used

        public ProjectDetailsViewModel(ProjectWizardViewModel wizardViewModel)
            : base(wizardViewModel)
        {
            // STEP 1: Create a new project if one doesn't already exist in the "parent" wizard view model
                if (this.Project == null)
                {

                    this.Project.Domain = this.ProjectWizardViewModel.Environment.CurrentUserSessionDomain;      // Default to user's chosen login domain
                }

            // STEP 2: Subscribe to events
                // Listen for property changes in "bound" project and update our own Validity property accordingly
                this.Project.EntityPropertyChanged += OnProjectPropertyChanged;

            // STEP 3: Copy billing contact address if no other site address is yet specified
                if ((this.Project != null) && (this.Project.Address == null))
                {
                    if ((this.ProjectWizardViewModel != null) && (this.ProjectWizardViewModel.CustomerContact != null))
                    {
                        Contact customer = this.ProjectWizardViewModel.CustomerContact;
                        if (customer.AddressHome != null)
                            this.Project.Address = (customer.AddressHome.Duplicate() as Address);
                        else if (customer.AddressWork != null)
                            this.Project.Address = (customer.AddressWork.Duplicate() as Address);
                    }
                }

            // STEP 4: Set default project label
                //if ((this.Project != null) && (String.IsNullOrEmpty(this.Project.Title)))
                //{
                //    // Generate a default label

                //    // Customer Name (if available)
                //        if ((this.ProjectWizardViewModel != null) && (this.ProjectWizardViewModel.CustomerContact != null))
                //            this.Project.Title = String.Concat(this.ProjectWizardViewModel.CustomerContact.Title, ", ");
                //        else
                //            this.Project.Title = ""; // ensure string is not null

                //    // Append month
                //        this.Project.Title += DateTime.Now.ToString("MMM yyyy");
                //}

            // STEP 5: Set project number
                if ((this.Project != null) && (String.IsNullOrEmpty(this.Project.Code)))
                {
                    this.Project.Code = DateTime.Now.ToString("yyMMdd'-'ssf");
                }

            // STEP 6: Set address source
                this.SiteAddressSource = wizardViewModel.SiteAddressSource;

            // STEP 7: Set custom address
                this.SiteAddressCustom = wizardViewModel.SiteAddressCustom;

        }

        private string _projectLabel;
        public string ProjectLabel
        {
            get { return GetPropertyDisplayValue(this._projectLabel, this.Project.Label); }
            set { AssignPropertyValue(PROPNAME_ProjectLabel, value, ref _projectLabel, this.Project.Label); }
        }
        

        public Project Project
        {
            get
            {
                return this.ProjectWizardViewModel != null 
                    ? this.ProjectWizardViewModel.Project
                    : null;
            }
            set
            {
                if (this.ProjectWizardViewModel == null)
                    throw new InvalidOperationException("Cannot Set Project in ProjectDetailsViewModel because the page view model does not have a reference to a ProjectWizardViewModel");

                if (this.ProjectWizardViewModel.Project == value)
                    return;

                var oldProject = this.ProjectWizardViewModel.Project;
                if (oldProject != null)
                {
                    oldProject.EntityPropertyChanged += OnProjectPropertyChanged;
                }

                this.ProjectWizardViewModel.Project = value;

                if (value != null)
                {
                    value.EntityPropertyChanged -= OnProjectPropertyChanged;
                    value.EntityPropertyChanged += OnProjectPropertyChanged;
                }

                FlagPropertyValue(PROPNAME_Project, refreshIsValid: true);
                OnPropertyChanged(PROPNAME_Project);
            }
        }


        void OnProjectPropertyChanged(Entity sender, EntityPropertyChangedArgs e)
        {
            // Refresh page validation when project property changes
            FlagPropertyValue(PROPNAME_Project, refreshIsValid: true);

            if (e.Property.Name == TitledEntity.EntityType.PROPNAME_Title)
            {
                FlagPropertyValue(PROPNAME_ProjectLabel, refreshIsValid:true);
            }
        }


        public ProjectWizardViewModel ProjectWizardViewModel
        {
            get { return this.Model as ProjectWizardViewModel; }
        }




        public override bool UpdateWizardModel()
        {
            // STEP 1: Apply local project values to Project object
                // 1a) Apply address selection to project
                    this.Project.Address = this.GetSiteAddress(this.SiteAddressSource, ensureUnlinkedAddress:true);

                // Remaining fields are directly tied to the project object and will have already been applied

            // STEP 2: Store "Address Source" option
                this.ProjectWizardViewModel.SiteAddressSource = this.SiteAddressSource;

            // STEP 3: Store Custom Address
                this.ProjectWizardViewModel.SiteAddressCustom = this.SiteAddressCustom;

            // Nothing to do here as our Project entity is a shared reference with the wizard view model
            return true;
        }


        private Address GetSiteAddress(SiteAddressSource source, bool ensureUnlinkedAddress)
        {
            switch (source)
            {
                case SiteAddressSource.CustomerAddress:
                    var result = (ensureUnlinkedAddress) 
                        ? this.ProjectWizardViewModel.CustomerContact.AddressWork.Duplicate() as Address
                        : this.ProjectWizardViewModel.CustomerContact.AddressWork;
                    return result;

                case SiteAddressSource.CustomAddress:
                    return this.SiteAddressCustom;

                default:
                    return null;
            }
        }

        public Address SiteAddress
        {
            get { return GetSiteAddress(this.SiteAddressSource, ensureUnlinkedAddress: false); }
        }



        public SiteAddressSource SiteAddressSource
        {
            get { return _siteAddressSource; }
            set
            {
                if (_siteAddressSource == value)
                    return;

                _siteAddressSource = value;

                FlagPropertyValue(PROPNAME_SiteAddressSource, refreshIsValid:true, refreshBindings:true);
                OnPropertyChanged(PROPNAME_SiteAddress);
            }
        }

        

        /// <summary>
        /// Holds the in-progress custom site address - even if the site address source is switched 
        /// to the customer's address
        /// </summary>
        public Address SiteAddressCustom
        {
            get 
            {
                if (this._siteAddressCustom == null)
                {
                    this.SiteAddressCustom = new Address(this.ProjectWizardViewModel.Environment) { InitialState = ObjectInitState.New };
                }
                
                return _siteAddressCustom; 
            }
            set
            {
                if (_siteAddressCustom == value)
                    return;

                _siteAddressCustom = value;

                OnPropertyChanged(PROPNAME_SiteAddressCustom);
            }
        }

        #region ViewModel Implementation

        public override string[] ViewModelPropertyNames
        {
            get { return new[] { PROPNAME_ProjectLabel, PROPNAME_Project, PROPNAME_SiteAddressSource }; }
        }

        protected override bool DoTryValidatePropertyValue(string propertyName, out bool propertyIsValid)
        {
            switch (propertyName)
            {
                case PROPNAME_ProjectLabel:
                    {
                        // Test 1: Check that Project has title
                        propertyIsValid = !String.IsNullOrEmpty(this.ProjectLabel);
                        if (!propertyIsValid)
                        {
                            this.ValidationErrors.AddError(PROPNAME_ProjectLabel, "EmptyProjectTitle", "You must enter a title for the new project. Type something descriptive, ideally incorporating the client's name - e.g. \"Bob Jones, Alligator Creek, Tractor Shed\"");
                        }

                        return true;
                    }

                case PROPNAME_Project:
                    {
                        var project = this.Project;

                        // Test 1: Ensure Project is not null
                        propertyIsValid = EntityValidation.Validate(this.ValidationErrors, PROPNAME_Project, project, emptyIsAllowed: false);

                        //// Test 2: Check that Project has title
                        //if (propertyIsValid && String.IsNullOrEmpty(project.Title))
                        //{
                        //    this.ValidationErrors.AddError(PROPNAME_Project, "EmptyProjectTitle", "You must enter a title for the new project, or provide information that can be used to generate one automatically");
                        //    propertyIsValid = false;
                        //}

                        return true;
                    }

                case PROPNAME_SiteAddressSource:
                    {
                        propertyIsValid = true;
                        if ((this.SiteAddressSource == SiteAddressSource.UNSPECIFIED) || this.SiteAddress == null)
                        {
                            switch (this.SiteAddressSource)
                            {
                                case SiteAddressSource.UNSPECIFIED:
                                    this.ValidationErrors.AddError(PROPNAME_SiteAddressSource, "UnknownProjectAddressSource", "Please select whether to use the customer's address as the site address, or enter a site address below");
                                    break;
                                case SiteAddressSource.CustomerAddress:
                                    this.ValidationErrors.AddError(PROPNAME_SiteAddressSource, "EmptyProjectAddressSource", "You cannot use the customer address because an address has not been set. Either go back and enter a customer address, or use a specified site address below");
                                    break;
                                case SiteAddressSource.CustomAddress:
                                    this.ValidationErrors.AddError(PROPNAME_SiteAddressSource, "EmptyProjectAddressSource", "You have not specified a valid site address. Please enter one now.");
                                    break;
                            }
                            propertyIsValid = false;               
                        }

                    }
                    return true;

                default:
                    propertyIsValid = false;
                    return false;
            }
        }

        protected override bool DoTryCommitPropertyValue(string propertyName)
        {
            switch (propertyName)
            {
                case PROPNAME_ProjectLabel:
                    this.Project.Title = this._projectLabel;
                    return true;

                case PROPNAME_Project:
                case PROPNAME_SiteAddressSource:
                    return true;        // Nothing to do

                default:
                    return false;
            }
        }

        #endregion // ViewModel Implementation




        internal override void OnPageEnter()
        {
            base.OnPageEnter();

            this.SetAssistantContent("Enter Project Details", "Enter a descriptive name for the project (e.g. Fred Jones Farm Shed). If the site address is different from the customer's billing address then you should enter the details here.");
        }
    }
}