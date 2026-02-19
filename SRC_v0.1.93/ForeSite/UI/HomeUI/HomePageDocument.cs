using System;
using ForeSite.Presentation.DocumentControls;

namespace ForeSite.UI.HomeUI
{
    public sealed class HomePageDocument : Document
    {
        #region Constructors
        public HomePageDocument()
            : base()
        {
            this.Viewer = new HomePageViewer();
            this.Flags = DocumentFlags.OpenInForeground;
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
                return "Home";
            }
            set
            {
                // Do Nothing
            }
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
