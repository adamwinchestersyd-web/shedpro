using System;
using System.Windows.Controls;
using ForeSite.Presentation.DocumentControls;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Entities.Contact;

namespace ForeSite.UI.ContactUI
{
    public sealed class ContactDocument : Document
    {
        private Contact _contact;


        #region Constructors
        public ContactDocument(Contact contact)
            : base()
        {
            this.Contact = contact;

            this.Flags = DocumentFlags.OpenInForeground;
            this.ToolBar = ToolBar = (ToolBar)App.Current.Resources["ContextToolBar_Entity"];

        }

        #endregion // Constructors



        #region Public Properties


        public Contact Contact
        {
            get { return this._contact; }
            private set
            {
                Entity.AssignEntityReferenceWithEvents(ref this._contact, value, this.OnProjectEntityPropertyChanged);

                this.Viewer = new ContactEditor();
                ((ContactEditor)this.Viewer).Environment = value.Environment;
                ((ContactEditor)this.Viewer).DataSource = value;

                this.RefreshTitle();

                this.OnPropertyChanged("Contact");
            }
        }

        private void OnProjectEntityPropertyChanged(Entity sender, EntityPropertyChangedArgs e)
        {
            if (e.Property.Name == TitledEntity.EntityType.PROPNAME_Title)
            {
                this.RefreshTitle();
            }
        }

        private void RefreshTitle()
        {
            this.Title = String.Concat("Contact: ", NamedCMFObject.GetTitleOrName(this.Contact));
        }


        public override bool IsSynchronized
        {
            get
            {
                if (this.Contact == null)
                    return true;


                if (!this.Contact.IsSynchronized)
                    return false;

                if (this.Contact.AddressWork != null && !this.Contact.AddressWork.IsSynchronized)
                    return false;

                return true;
            }

            protected set
            {
                // do nothing
            }
        }



        #endregion



        #region Public Methods

        protected override void DoSave()
        {
            //TODO: Check if a 'totally empty' contact should be allowed to be saved...
            this.Contact.Save(new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllChildren});
        }

        #endregion // Public Methods



        #region IPanelsSource Members

        public override object GetPanelControl(string id)
        {
            switch (id.ToLower())
            {
                case "assistant":
                    return null;

                default:
                    throw new ArgumentException("Invalid Panel ID specified. Cannot get Panel Visibility");
            }
        }

        public override PanelVisibility GetPanelVisibility(string id)
        {
            switch (id.ToLower())
            {
                case "assistant":
                    return PanelVisibility.Visible;

                default:
                    throw new ArgumentException("Invalid Panel ID specified. Cannot get Panel Visibility");
            }
        }

        public override void SetPanelVisibility(string id, PanelVisibility visibility)
        {
            switch (id.ToLower())
            {
                case "assistant":
                    break;

                default:
                    throw new ArgumentException("Invalid Panel ID specified. Cannot get Panel Visibility");
            }
        }

        #endregion
    }
}
