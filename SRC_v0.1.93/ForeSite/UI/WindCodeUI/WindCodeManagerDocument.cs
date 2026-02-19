using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using ForeSite.Designer.WindCode;
using Resolv.CMF;
using Resolv.CMF.UI;
using Resolv.CMF.UI.WPF.EntityEditors;

namespace ForeSite.UI.WindCodeUI
{
    public sealed class WindCodeManagerDocument : Document
    {
        #region Constructors

        public WindCodeManagerDocument()
            : base()
        {
            this.Title = "Manage Wind Codes";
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

            ICMFViewer viewer;

            if (this.Environment == null)
            {
                viewer = this.ViewerDirectoryControl as ICMFViewer;
                if (viewer != null)
                    viewer.CMFViewerClose(true);

                return;
            }

            if (this.Viewer == null)
            {
                var wrapper = new DocumentControl
                                  {
                                        Title = "manage wind codes", 
                                        Viewer = new EntityDirectoryControl()
                                        {
                                            EntityEditorControlType = typeof(WindCodeViewer)
                                        }
                                  };

                this.Viewer = wrapper;
            }

            var editor = this.ViewerDirectoryControl;
            if (editor != null)
            {
                editor.Environment = this.Environment;
                editor.FilterClass = this.Environment.Classes[WindCode.EntityType.CMF_CLASSID];

                if (editor.EnvironmentDisposeOnCloseIsSupported)
                    editor.EnvironmentDisposeOnClose = false;
            }

        }

        public EntityDirectoryControl ViewerDirectoryControl
        {
            get
            {
                var result = this.Viewer as EntityDirectoryControl;
                if (result != null)
                    return result;

                var resultContainer = this.Viewer as DocumentControl;
                return (resultContainer != null) 
                    ? resultContainer.Viewer as EntityDirectoryControl 
                    : null;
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
