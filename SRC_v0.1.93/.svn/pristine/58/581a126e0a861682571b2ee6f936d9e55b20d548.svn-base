using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ForeSite.CMF.AccessControl;
using ForeSite.CMF.Entities;
using ForeSite.Presentation.Wizards.Common;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Entities.Contact;
using Resolv.CMF.UI.WPF;

namespace ForeSite.Presentation.Wizards.ProjectWizard
{
    /// <summary>
    /// View model for customer "option" page (new, existing)
    /// </summary>
    public class CustomerOptionSelectViewModel : ContactOptionSelectViewModel
    {
        public CustomerOptionSelectViewModel(ProjectWizardViewModel model)
            : base(model)
        {
            this.CreateEnabled = true;
            this.CreateLabel = "Enter new customer details ...";
            this.SelectEnabled = true;
            this.SelectLabel = "Select an existing customer";
        }


        public ProjectWizardViewModel ProjectWizardViewModel
        {
            get { return this.Model as ProjectWizardViewModel; }
        }

        protected override Contact WizardContact
        {
            get { return this.ProjectWizardViewModel.CustomerContact; }
            set { this.ProjectWizardViewModel.CustomerContact = value; }
        }

        protected override ContactOption WizardContactOption
        {
            get { return this.ProjectWizardViewModel.CustomerOption; }
            set { this.ProjectWizardViewModel.CustomerOption = value; }
        }

        // This should not be used for a customer selection
        protected override Contact WizardLinkTargetContact
        {
            get { return null; }
        }


        protected override Contact DoNewContact()
        {
            var result = base.DoNewContact();
            result.Categories.AppendValue(result.Environment.GetEntityAs<Container>(ContactCategories.CustomersCategoryId), PropertySetArgs.SystemSpecifiedValue);

            return result;
        }


        internal override void OnPageEnter()
        {
            base.OnPageEnter();
            this.SetAssistantContent("Begin a new Project", "To begin a new project, select whether this project will be for an existing customer (from a previous project), or whether this is a new customer.");
        }
    }


    /// <summary>
    /// View model for customer creation page
    /// </summary>
    public class CustomerCreateViewModel : ContactCreateViewModel
    {
        public CustomerCreateViewModel(ProjectWizardViewModel model)
            : base(model)
        {
            // Get contact (to edit) from Customer property
            this.Contact = model.CustomerContact;

            this.PromptLabel = "Enter details of the customer who will be the billing contact. You may enter separate details for the contact person later if required.";
        }

        public override bool UpdateWizardModel()
        {
            // Nothing to do here, as customer reference bound to editor
            return true;
        }

        internal override void OnPageEnter()
        {
            base.OnPageEnter();
            this.SetAssistantContent("Create Customer", "Please enter details for the new customer. This customer will be the billing contact for the new project. \r\n\r\nIf you wish to enter separate contact details for communications then you may do so in the next step.");
        }
    }



    /// <summary>
    /// View model for (existing) customer selection page
    /// </summary>
    public sealed class CustomerSelectViewModel : ContactSelectViewModel
    {
        public CustomerSelectViewModel(ProjectWizardViewModel model)
            : base(model)
        {
            this.PromptLabel = "Select an existing person or organisation who will be the customer for this project";
        }

        public ProjectWizardViewModel ProjectWizardViewModel
        {
            get { return this.Model as ProjectWizardViewModel; }
        }

        protected override Contact WizardContact
        {
            get { return this.ProjectWizardViewModel.CustomerContact; }
            set { this.ProjectWizardViewModel.CustomerContact = value; }
        }

        public override Guid[] ContactCategoryFilter
        {
            get { return new Guid[] { ContactCategories.CustomersCategoryId }; }
        }

        internal override void OnPageEnter()
        {
            base.OnPageEnter();
            this.SetAssistantContent("Select an Existing Customer", "Please select an existing customer (from a previous project) from the list. This customer will be the billing contact for the new project. \r\n\r\nIf you wish to enter separate contact details for communications then you may do so in the next step.");
        }
    }


    /// <summary>
    /// View model for customer liason "option" page (new, existing, use same as billing)
    /// </summary>
    public sealed class CustomerLiasonOptionSelectViewModel : ContactOptionSelectViewModel
    {
        public CustomerLiasonOptionSelectViewModel(ProjectWizardViewModel model)
            : base(model)
        {
            this.LinkEnabled = true;
            this.LinkLabel = "Use customer details (customer billing details and contact details are the same)";
            this.CreateEnabled = true;
            this.CreateLabel = "Enter new contact details ...";
            this.SelectEnabled = true;
            this.SelectLabel = "Select an existing customer contact";

            // Default to using "Linked" liason
            if (this.Option == ContactOption.UNSPECIFIED)
                this.Option = ContactOption.Linked;
        }


        public ProjectWizardViewModel ProjectWizardViewModel
        {
            get { return this.Model as ProjectWizardViewModel; }
        }


        protected override Contact WizardContact
        {
            get { return this.ProjectWizardViewModel.CustomerLiasonContact; }
            set { this.ProjectWizardViewModel.CustomerLiasonContact = value; }
        }

        protected override ContactOption WizardContactOption
        {
            get { return this.ProjectWizardViewModel.CustomerLiasonOption; }
            set { this.ProjectWizardViewModel.CustomerLiasonOption = value; }
        }

        protected override Contact WizardLinkTargetContact
        {
            get { return this.ProjectWizardViewModel.CustomerContact; }
        }

        protected override Contact DoNewContact()
        {
            var result = base.DoNewContact();
            result.Categories.AppendValue(result.Environment.GetEntityAs<Container>(ContactCategories.CustomersCategoryId), PropertySetArgs.SystemSpecifiedValue);

            return result;
        }

        internal override void OnPageEnter()
        {
            base.OnPageEnter();
            this.SetAssistantContent("Choose a Customer Contact", "The customer contact is the person who will receive communications (by phone and/or email) regarding the project. In most cases this person (or organisation) will be the same as the billing contact (in which case simply click continue to use the default option above). \r\n\r\nIf you wish to enter separate contact and billing details then you may choose to enter new contact details, or re-use a customer contact from a previous project.");
        }
    }


    /// <summary>
    /// View model for customer liason creation page
    /// </summary>
    public class CustomerLiasonCreateViewModel : ContactCreateViewModel
    {
        public CustomerLiasonCreateViewModel(ProjectWizardViewModel model)
            : base(model)
        {
            // Get contact (to edit) from Customer Liason property
            this.Contact = model.CustomerLiasonContact;

            this.PromptLabel = "Enter details for the person or organisation who will serve as a contact for the customer.";
        }

        public override bool UpdateWizardModel()
        {
            // Nothing to do here, as customer reference bound to editor
            return true;
        }

        internal override void OnPageEnter()
        {
            base.OnPageEnter();
            this.SetAssistantContent("Create a Customer Contact", "Please enter contact details for the person or organisation that will receive communications regarding this project on behalf of the customer.");
        }
    }


    /// <summary>
    /// View model for (existing) customer liason selection page
    /// </summary>
    public sealed class CustomerLiasonSelectViewModel : ContactSelectViewModel
    {
        public CustomerLiasonSelectViewModel(ProjectWizardViewModel model)
            : base(model)
        {
            this.PromptLabel = "Select an existing person or organisation who will be the customer contact for this project";
        }

        public ProjectWizardViewModel ProjectWizardViewModel
        {
            get { return this.Model as ProjectWizardViewModel; }
        }

        protected override Contact WizardContact
        {
            get { return this.ProjectWizardViewModel.CustomerLiasonContact; }
            set { this.ProjectWizardViewModel.CustomerLiasonContact = value; }
        }

        public override Guid[] ContactCategoryFilter
        {
            get { return new Guid[] { ContactCategories.CustomersCategoryId }; }
        }

        internal override void OnPageEnter()
        {
            base.OnPageEnter();
            this.SetAssistantContent("Select a Customer Contact", "Please choose a person or organisation from the list that will receive communications regarding this project on behalf of the customer.");
        }
    }



    /// <summary>
    /// View model for (existing) staff member selection page
    /// </summary>
    public sealed class StaffSelectViewModel : ContactSelectViewModel
    {
        public StaffSelectViewModel(ProjectWizardViewModel model)
            : base(model)
        {
            this.PromptLabel = "Select which staff member is responsible for this project";
        }

        public ProjectWizardViewModel ProjectWizardViewModel
        {
            get { return this.Model as ProjectWizardViewModel; }
        }

        protected override Contact WizardContact
        {
            get { return this.ProjectWizardViewModel.StaffContact; }
            set { this.ProjectWizardViewModel.StaffContact = value; }
        }

        public override Guid[] ContactCategoryFilter
        {
            get { return new Guid[] { ContactCategories.StaffCategoryId }; }
        }

        internal override void OnPageEnter()
        {
            base.OnPageEnter();
            this.SetAssistantContent("Select Staff Liason", "Select which staff member is managing this project");
        }
    }
}
