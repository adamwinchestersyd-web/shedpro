using System;
using Resolv.CMF.Entities;
using Resolv.CMF.Entities.Contact;
using Resolv.CMF.MVVM.Validation;
using Resolv.WPF.MVVM.Validation;

namespace ForeSite.Presentation.Wizards.Common
{
    public abstract class ContactCreateViewModel : WizardPageViewModel
    {
        protected const string PROPNAME_Contact = "Contact";
        private Contact _contact;

        private string _promptLabel;

        protected ContactCreateViewModel(WizardViewModel wizardViewModel)
            : base(wizardViewModel)
        {
        }



        /// <summary>
        /// Contact being edited
        /// </summary>
        public Contact Contact
        {
            get { return _contact; }
            set
            {
                var contactPrevious = _contact;
                if (!AssignPropertyValue(PROPNAME_Contact, value, ref _contact))
                    return;

                // Unsubscribe from previous Entity events
                if (contactPrevious != null)
                {
                    contactPrevious.EntityPropertyChanged -= OnContactPropertyChanged;
                }

                // Subscribe to new Entity events
                if (_contact != null)
                {
                    this._contact.EntityPropertyChanged += OnContactPropertyChanged;
                }
               
            }
        }


        void OnContactPropertyChanged(Entity sender, EntityPropertyChangedArgs e)
        {
            // Refresh Page Validation
            FlagPropertyValue(PROPNAME_Contact, refreshIsValid:true);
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


        #region ViewModel Implementation

        public override string[] ViewModelPropertyNames
        {
            get { return new string[] { PROPNAME_Contact }; }
        }

        protected override bool DoTryCommitPropertyValue(string propertyName)
        {
            switch (propertyName)
            {
                case PROPNAME_Contact:
                    return true;

                default:
                    return false;
            }
        }

        protected override bool DoTryValidatePropertyValue(string propertyName, out bool propertyIsValid)
        {
            switch (propertyName)
            {
                case PROPNAME_Contact:
                    {
                        var contact = this.Contact;

                        // Test 1: Ensure Contact is not null
                        propertyIsValid = EntityValidation.Validate(this.ValidationErrors, PROPNAME_Contact, contact, emptyIsAllowed: false);

                        // Test 2: Check that Contact has title
                        if (propertyIsValid && String.IsNullOrEmpty(contact.Title))
                        {
                            this.ValidationErrors.AddError(PROPNAME_Contact, "EmptyTitle", "The selected contact has no name. Please select a valid contact.");
                            propertyIsValid = false;
                        }

                        return true;
                    }

                default:
                    propertyIsValid = false;
                    return false;
            }
        }

        #endregion // ViewModel Implementation


    }
}