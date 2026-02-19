using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using Resolv.CMF;
using Resolv.CMF.AccessControl;
using Resolv.CMF.Entities;
using Resolv.CMF.Entities.Contact;
using Resolv.CMF.UI;

namespace ForeSite.UI.UserUI
{
    /// <summary>
    /// Interaction logic for ContactEditor.xaml
    /// </summary>
    public partial class UserEditor : UserControl
    {
        private User _targetUser;
        private CMFEnvironment _environment;


        public UserEditor()
        {
            InitializeComponent();
        }


        


        #region Properties

        /*
        public CMFEnvironment Environment
        {
            get { return this.ctlContactDetails.Environment; }
            set { this.ctlContactDetails.Environment = value; }
        }*/

        public CMFEnvironment Environment
        {
            get { return _environment; }
            set { _environment = value; }
        }

        public User Target
        {
            get { return _targetUser; }
            set
            {
                if (_targetUser == value)
                    return;

                var environment = (value != null) ? value.Environment : null;
                var userContact = (value != null) ? value.Details as Contact : null;

                _targetUser = value;



                this.Environment = environment;

                if (userContact == null && _targetUser != null)
                {
                    _targetUser.Details = userContact = new Contact(_targetUser.Environment) { InitialState = ObjectInitState.New };
                }

                this.ctlContactDetails.Environment = environment;
                this.ctlContactDetails.DataSource = userContact;

                //this.ctlContactProperties.EntityEditorTarget = new EntitySelection(userContact);
                this.userEditorController.Source = new EntitySelection(_targetUser);
            }
        }

        #endregion

    }



}
