using System;
using System.Windows.Controls;
using ForeSite.Presentation.DocumentControls;

namespace ForeSite.UI.ProjectUI
{
    public sealed class NoteDocument : Document
    {
        private string _note;
        private bool _synchronized;

        #region Constructors

        public NoteDocument(String note)
            : base()
        {
            //_note = note;
            _note = "The note editor is not yet implemented. You cannot currently open or save notes.\nStay tuned however!";
            _synchronized = true;

            Viewer = new NoteViewer();
            Viewer.DataContext = this;

            ToolBar = (ToolBar)App.Current.Resources["ContextToolBar_Entity"];
        }

        #endregion // Constructors


        #region Public Properties

        public override bool IsSynchronized
        {
            get { return _synchronized; }
            protected set { _synchronized = value; }
        }


        public override string Title
        {
            get
            {
                return base.Title;
            }
            set
            {
                base.Title = value;
            }
        }

        public string Note
        {
            get
            {
                return _note;
            }
            set
            {
                if (_note != value)
                {
                    _note = value;
                    IsSynchronized = false;
                }
            }
        }

        #endregion


        #region Public Methods

        protected override void DoSave()
        {
           // Do Nothing
            _synchronized = true;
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
