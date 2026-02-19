using System;
using System.Globalization;
using System.Windows.Data;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Entities.Contact;
using Resolv.CMF.UI.WPF;

namespace ForeSite.Presentation.Wizards.Common
{
    public abstract class ContactOptionSelectViewModel : WizardPageViewModel
    {
        protected ContactOptionSelectViewModel(WizardViewModel wizardViewModel) 
            : base(wizardViewModel)
        {
            // Fetch current contact option value from overall wizard model
            // ReSharper disable DoNotCallOverridableMethodsInConstructor
            this._option = this.WizardContactOption;
            // ReSharper restore DoNotCallOverridableMethodsInConstructor
        }

        public bool CreateEnabled { get; set; }
        public string CreateLabel { get; set; }

        public bool SelectEnabled { get; set; }
        public string SelectLabel { get; set; }

        public bool LinkEnabled { get; set; }
        public string LinkLabel { get; set; }

        public Contact LinkTargetContact { get; set; }



        private ContactOption _option;
        public ContactOption Option
        {
            get { return _option; }
            set 
            {
                if (value == ContactOption.UNSPECIFIED) return;     // Radio buttons bindings will cause attempted updates from deselected radiobuttons. These will attempt to set UNSPECIFIED as a value. Ignore this!
                if (_option == value) return;

                //var prevValue = _selection;
                _option = value;

                OnPropertyChanged("Selection");
                RefreshIsValid();
            }
        }


        protected override bool DoGetIsValid()
        {
            return this.Option != ContactOption.UNSPECIFIED;
        }


        public override bool UpdateWizardModel()
        {
            if (this.Model == null)
                return true;

            // STEP 1: Apply "Option" to wizard model
            this.WizardContactOption = this.Option;

            // STEP 2: Set contact in wizard model appropriately
            switch (this.Option)
            {
                case ContactOption.New:
                    // Create new contact (if not already using a new unsaved contact, or if using linked contact)
                    if ((this.WizardContact == null) || (this.WizardContact.IsExisting) || (this.WizardContact == this.WizardLinkTargetContact))
                    {
                        // We're currently referencing either no contact, or an existing contact. Create a new contact
                        this.WizardContact = this.DoNewContact();
                    }
                    break;

                case ContactOption.Existing:
                    // Reference existing contact
                    if ((this.WizardContact != null) && (!this.WizardContact.IsExisting))
                    {
                        // We're currently referencing a new contact. Remove this new contact
                        this.WizardContact = null;
                    }
                    break;

                case ContactOption.Linked:
                    // Use same contact as another property
                    if (!Entity.EntityReferencesAreEqual(this.WizardContact, this.WizardLinkTargetContact))
                    {
                        this.WizardContact = this.WizardLinkTargetContact;
                    }
                    break;

                default:
                    // ERROR: Unexpected selection value
                    return false;
            }

            return true;
        }

        /// <summary>
        /// Initialise a new contact when the "New Contact" option is selected
        /// </summary>
        /// <returns></returns>
        protected virtual Contact DoNewContact()
        {
            CMFEnvironment env = this.ModelNative.Environment;
            var result = new Contact(env);
            result.Domain = env.CurrentUserSessionDomain;
            result.InitialState = ObjectInitState.New;
            result.ContactType = ContactType.Individual;
            result.Title = "";  // Ensure there is no default label (this will require the user to input a name in later steps)            

            return result;
        }


        /// <summary>
        /// Pass through to get/set appropriate contact property in Wizard model
        /// </summary>
        protected abstract Contact WizardLinkTargetContact { get; }

        /// <summary>
        /// Pass through to get/set appropriate contact property in Wizard model
        /// </summary>
        protected abstract Contact WizardContact { get; set; }

        /// <summary>
        /// Pass through to get/set appropriate "contact selection" property in Wizard model
        /// </summary>
        protected abstract ContactOption WizardContactOption { get; set; }



        #region ViewModel Implementation

        public override string[] ViewModelPropertyNames
        {
            get { return new string[0]; }
        }

        protected override bool DoTryValidatePropertyValue(string propertyName, out bool propertyIsValid)
        {
            propertyIsValid = false;
            return false;
        }

        protected override bool DoTryCommitPropertyValue(string propertyName)
        {
            return false;
        }

        #endregion // ViewModel Implementation
    }
}