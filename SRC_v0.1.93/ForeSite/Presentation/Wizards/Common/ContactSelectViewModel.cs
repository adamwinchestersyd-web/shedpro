using System;
using System.Collections.Generic;
using ForeSite.Presentation.Wizards.ProjectWizard;
using Resolv.CMF.Entities.Contact;
using Resolv.CMF.MVVM.Validation;
using Resolv.WPF.MVVM.Validation;

namespace ForeSite.Presentation.Wizards.Common
{
    public abstract class ContactSelectViewModel : WizardPageViewModel
    {
        protected const string PROPNAME_Contact = "Contact";
        private Contact _contact;

        private string _promptLabel;

        protected ContactSelectViewModel(WizardViewModel wizardViewModel)
            : base(wizardViewModel)
        {
            // STEP 1: Initialise local contact value to match current value in Wizard
            // ReSharper disable DoNotCallOverridableMethodsInConstructor
            this.Contact = this.WizardContact;
            // ReSharper restore DoNotCallOverridableMethodsInConstructor
        }


        
        /// <summary>
        /// The selected contact
        /// </summary>
        public Contact Contact
        {
            get { return _contact; }
            set
            {
                AssignPropertyValue(PROPNAME_Contact, value, ref _contact);
            }
        }


        /// <summary>
        /// Prompt to display to the user
        /// </summary>
        public string PromptLabel
        {
            get { return _promptLabel; }
            set
            {
                if (_promptLabel == value)
                    return;

                _promptLabel = value;

                OnPropertyChanged("PromptLabel");
            }
        }

        //public override bool Validate()
        //{
        //    var contact = this.Contact;

        //    // TODO: Delegate this to the entity layer. Entities need an IsValid property

        //    // Ensure that required fields are set
        //    if (contact == null)
        //        return false;

        //    // All tests passed
        //    return true;
        //}

        public override bool UpdateWizardModel()
        {
            if (this.Model == null)
                return true;

            // STEP 1: Set contact in wizard model appropriately
            this.WizardContact = this.Contact;

            return true;
        }

        /// <summary>
        /// Pass through to get/set appropriate contact property in Wizard model
        /// </summary>
        protected abstract Contact WizardContact { get; set; }


        /// <summary>
        /// Derived ViewModels must implement this and return either: null 
        /// (all categories), or an array of category IDs to restrict the list 
        /// of available contacts
        /// </summary>
        public abstract Guid[] ContactCategoryFilter { get; }


        #region ViewModel Implementation

        public override string[] ViewModelPropertyNames
        {
            get { return new[] { PROPNAME_Contact }; }
        }

        protected override bool DoTryValidatePropertyValue(string propertyName, out bool propertyIsValid)
        {
            switch (propertyName)
            {
                case PROPNAME_Contact:
                    // Test 1: Ensure Project is not null
                    propertyIsValid = EntityValidation.Validate(this.ValidationErrors, PROPNAME_Contact, this.Contact, emptyIsAllowed: false);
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
                case PROPNAME_Contact:
                    // Nothing to do as we do not use a two-stage store with contact
                    return true;

                default:
                    return false;
            }
        }

        #endregion // ViewModel Implementation

    }
}