using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;

namespace ForeSite.UI
{
    /// <summary>
    /// A Panels Source provides a control mechanism over a number of "panels" (toggleable areas 
    /// of the window, which can dispay various information)
    /// </summary>
    public interface IPanelsSource
    {
        PanelMetaDataCollection PanelsInfo
        {
            get;
        }

        PanelVisibility GetPanelVisibility(string id);
        void SetPanelVisibility(string id, PanelVisibility visibility);

        Object GetPanelControl(string id);

        event PanelVisibilityChangeHandler PanelVisibilityChange;

        void OnPanelVisibilityChange(IPanelsSource panelOwner, PanelMetaData panelInfo, PanelVisibility previousVisibility);
    }

    [Flags]
    public enum PanelVisibility
    {
        Hidden = 0,
        Visible = 1,
        Foreground = 2
    }

    public delegate void PanelVisibilityChangeHandler(object sender, PanelVisibilityArgs e);


    public class PanelVisibilityArgs : EventArgs
    {
        public PanelVisibilityArgs(IPanelsSource panelOwner, PanelMetaData panelInfo, PanelVisibility previousVisibility)
            : base()
        {
            PanelOwner = panelOwner;
            PanelInfo = panelInfo;
            PreviousVisbility = previousVisibility;
        }

        public IPanelsSource PanelOwner
        {
            get;
            set;
        }

        public PanelMetaData PanelInfo
        {
            get;
            set;
        }

        public PanelVisibility PreviousVisbility
        {
            get;
            set;
        }

        public bool Handled
        {
            get;
            set;
        }
    }

}
