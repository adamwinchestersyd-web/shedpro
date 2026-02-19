using System;
using System.Windows.Controls;
using ForeSite.Presentation.DocumentControls;
using Resolv.CMF;

namespace ForeSite.UI.SearchUI
{
    public sealed class SearchDocument : Document
    {
        #region Constructors
        public SearchDocument(CMFEnvironment environment)
            : base()
        {
            Viewer = new SearchViewer();
            this.Environment = environment;
            

            ToolBar = (ToolBar)App.Current.Resources["ContextToolBar_CloseOnly"];
        }

        #endregion // Constructors


        #region Public Properties

        public override bool IsSynchronized
        {
            get
            {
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
                // TODO: Generate Title here
                return "New Search";
            }
            set
            {
                base.Title = value;
            }
        }


        public CMFEnvironment Environment
        {
            get { return ((SearchViewer)this.Viewer).Environment; }
            set { ((SearchViewer)this.Viewer).Environment = value; }
        }

        #endregion


        #region Public Methods

        protected override void DoSave()
        {
            // Do Nothing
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
