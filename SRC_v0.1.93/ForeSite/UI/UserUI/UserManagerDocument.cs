using System;
using System.Windows;
using System.Windows.Controls;
using ForeSite.Designer.MaterialList;
using ForeSite.Designer.WindCode;
using Resolv.CMF;
using Resolv.CMF.UI;
using Resolv.CMF.UI.WPF.EntityEditors;

namespace ForeSite.UI.UserUI
{
    public sealed class UserManagerDocument : Document
    {

        #region Constructors

        public UserManagerDocument()
            : base()
        {
            this.Title = "Manage Users and Organisations";
            this.ToolBar = Application.Current.Resources["ContextToolBar_CloseOnly"] as ToolBar;
        }

        #endregion // Constructors


        #region Public Properties

        public override bool IsSynchronized
        {
            get { return true; }

            protected set
            {
                // do nothing
            }
        }

        #endregion


        #region Implementation

        protected override void DoSave()
        {
            // Do nothing
        }

        protected override void OnEnvironmentChanged(CMFEnvironment environmentPrevious)
        {
            // Raise event etc
            base.OnEnvironmentChanged(environmentPrevious);

            ICMFViewer cmfViewer = this.Viewer as ICMFViewer;

            if (this.Environment == null)
            {
                if (cmfViewer != null)
                    cmfViewer.CMFViewerClose(true);

                return;
            }

            // STEP 2: Initialise Viewer if one was not provided to us
            if (cmfViewer == null)
            {
                cmfViewer = new UserManagerViewer();
                this.Viewer = (UserManagerViewer)cmfViewer;
            }

            // STEP 3: Pass environment reference to child Viewer
                cmfViewer.Environment = this.Environment;
                if (cmfViewer.EnvironmentDisposeOnCloseIsSupported)
                {
                    cmfViewer.EnvironmentDisposeOnClose = false;
                }
        }



        #endregion // Implementation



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