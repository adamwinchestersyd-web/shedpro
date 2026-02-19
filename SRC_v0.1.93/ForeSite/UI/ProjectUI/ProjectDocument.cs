using System;
using System.Windows.Controls;
using ForeSite.CMF.Entities;
using ForeSite.CMF.Entities.Projects;
using ForeSite.Presentation.DocumentControls;
using Resolv.CMF;
using Resolv.CMF.Entities;

namespace ForeSite.UI.ProjectUI
{
    public sealed class ProjectDocument : Document
    {
        private Project _project;


        #region Constructors
        public ProjectDocument(Project project)
            : base()
        {
            

            this.Flags = DocumentFlags.OpenInForeground;
            this.ToolBar = ToolBar = (ToolBar)System.Windows.Application.Current.Resources["ContextToolBar_Entity"];

            this.Project = project;


        }

        #endregion // Constructors


        #region Public Properties

        public Project Project
        {
            get { return this._project; }
            private set
            {
                Entity.AssignEntityReferenceWithEvents(ref this._project, value, this.OnProjectEntityPropertyChanged);

                this.Viewer = new ProjectViewer();
                ((ProjectViewer)this.Viewer).Environment = _project.Environment;
                ((ProjectViewer)this.Viewer).DataSource = _project;

                this.RefreshTitle();

                this.OnPropertyChanged("Project");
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
            this.Title = String.Concat("Project: ", NamedCMFObject.GetTitleOrName(this.Project));
        }

        public override bool IsSynchronized
        {
            get
            {
                if (this.Project == null)
                    return true;


                if (!this.Project.IsSynchronized)
                    return false;

                if (this.Project.Address != null && !this.Project.Address.IsSynchronized)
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
            this._project.Save(new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllChildren });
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
