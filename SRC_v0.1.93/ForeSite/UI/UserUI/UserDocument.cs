using System;
using System.Windows;
using System.Windows.Controls;
using ForeSite.Presentation.DocumentControls;
using Resolv.CMF;
using Resolv.CMF.AccessControl;
using Resolv.CMF.Entities.Contact;

namespace ForeSite.UI.UserUI
{
    public sealed class UserDocument : Document
    {
        private User _user;
        private CMFEnvironment _env;


        #region Constructors
        public UserDocument(User user)
            : base()
        {
            _user = user;
            _env = _user.Environment;
            this.Flags = DocumentFlags.OpenInForeground;
            this.ToolBar = ToolBar = (ToolBar)Application.Current.Resources["ContextToolBar_Entity"];
            this.Viewer = new UserEditor();
            ((UserEditor)this.Viewer).Environment = _env;
            ((UserEditor)this.Viewer).Target = _user;
        }

        #endregion // Constructors



        #region Public Properties

        public override bool IsSynchronized
        {
            get
            {
                if (_user != null)
                    return ((_user.State & ObjectState.Synchronized) == ObjectState.Synchronized);
                else
                    return true;
            }

            protected set
            {
                // do nothing
            }
        }

        public override string Title
        {
            get
            {
                if (_user == null)
                    return "(No User Selected)";

                return String.Concat(_user.Title, " user details");
            }
            set
            {
                // Silently swallow attempts to set title
            }
        }

        #endregion



        #region Public Methods

        protected override void DoSave()
        {
            //TODO: Check if a 'totally empty' contact should be allowed to be saved...
            this._user.Save(new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllChildren });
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
