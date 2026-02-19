using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;

using Resolv.CMF;
using Resolv.CMF.Commanding;
using Resolv.CMF.UI;

namespace ForeSite.UI.SupplierPartsUI
{
    public sealed class SupplierPartsCatalogDocument : Document
    {

        #region Constructors
        public SupplierPartsCatalogDocument()
            : base()
        {
            this.Title = "Supplier Parts and Pricing";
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
                viewer = this.Viewer as ICMFViewer;
                if (viewer != null)
                    viewer.CMFViewerClose(true);

                return;
            }

            if (this.Viewer == null)
            {
                this.Viewer = new SupplierPartsInventoryEditor();
            }

            viewer = this.Viewer as ICMFViewer;
            if (viewer != null)
            {
                viewer.Environment = this.Environment;
                if (viewer.EnvironmentDisposeOnCloseIsSupported)
                    viewer.EnvironmentDisposeOnClose = false;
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