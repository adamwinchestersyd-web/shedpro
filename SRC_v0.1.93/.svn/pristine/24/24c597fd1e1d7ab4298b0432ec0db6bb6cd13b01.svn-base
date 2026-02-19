using System;
using System.Windows;
using System.Windows.Controls;
using ForeSite.CMF.Entities.Projects;
using ForeSite.Designer.BuildingModel;
using ForeSite.Presentation.Controls.UI;
using ForeSite.Presentation.DocumentControls;
using Resolv.CMF;
using Resolv.CMF.Commanding;
using Resolv.CMF.Entities;

namespace ForeSite.UI.DesignerUI
{
    public sealed class BuildingDesignDocument : Document
    {
        private BuildingDesignEnvironment _environment;
        private Project _project;
        private BuildingDesignResource _buildingDesign;
        private Building _building;

        private static string SaveAsPrompt = "Please enter a name for the new design. The name should describe what is unique about this design when compared with other designs in the same project (e.g. \"8 bay with Barn Awnings\", or \"Extra High Roof\" etc). You may also provide a brief summary of the design in the description field.";
        

        #region Constructors
        public BuildingDesignDocument(BuildingDesignResource buildingDesign) : base()
        {
            //Initialise Building Design Environment
            var buildingEnvironment = buildingDesign.Environment as BuildingDesignEnvironment;
            if (buildingEnvironment == null)
                throw new ArgumentException("Specified building design is not instantiated inside a Building Design Environment!");

            if (!buildingDesign.Detail.HasFlag(ObjectDetailLevel.AllProperties))
            {
                buildingDesign.RefreshAllProperties(recurseIntoChildren:true);
            }

            var building = buildingEnvironment.Building;
            if (!building.Detail.HasFlag(ObjectDetailLevel.AllPropertiesAndChildren))
            {
                building.RefreshAllProperties(recurseIntoChildren: true);
            }


            //Instantiate validator. Environment will instantiate ValidationMessages collection if required.
            //buildingEnvironment.Validator = new StandardValidator2010();

            //Attach our command queue
            buildingEnvironment.CommandQueue = new CommandQueue();      // TODO: It may be useful to have a reference from a command queue to an active environment. May put this in at some stage

            this.BuildingEnvironment = buildingEnvironment;

            //Initialise Building Design Viewer
            BuildingDesignViewer viewer = new BuildingDesignViewer { Environment = BuildingEnvironment };
            this.Viewer = viewer;

            //YingZ: moved here from BuildingDesignViewer
            //Set Current tool
            viewer.CurrentToolName = "PointerTool";  

            //Document/Task specific toolbar
            ToolBar = (ToolBar)Application.Current.Resources["ContextToolBar_BuildingDesigner"];
        }

        #endregion // Constructors


        #region Public Properties

        public override CMFEnvironment Environment
        {
            get
            {
                return base.Environment;
            }
            set
            {
                BuildingDesignEnvironment buildingEnvironment = value as BuildingDesignEnvironment;
                if (buildingEnvironment == null)
                    throw new ArgumentException("Invalid environment for BuildingDesignDocument. Only a BuildingDesignEnvironment is valid");

                base.Environment = value;

                this.Project = buildingEnvironment.Project;
                this.BuildingDesign = buildingEnvironment.BuildingDesign;
                this.Building = buildingEnvironment.Building;
            }
        }




        public BuildingDesignEnvironment BuildingEnvironment 
        {
            get { return base.Environment as BuildingDesignEnvironment; }
            set { this.Environment = value; }
        }


        public override bool IsSynchronized
        {
            get 
            {
                if (this.Building != null)
                    return ((this.Building.State & ObjectState.Synchronized) == ObjectState.Synchronized);
                else
                    return true;
            }

            protected set
            {
                // do nothing
            }
        }



        public Project Project
        {
            get { return this._project; }
            private set
            {
                if (this._project == value)
                    return;

                Entity.AssignEntityReferenceWithEvents(ref this._project, value, this.OnProjectEntityPropertyChanged);
                this.RefreshTitle();

                OnPropertyChanged("Project");
            }
        }


        public BuildingDesignResource BuildingDesign
        {
            get { return this._buildingDesign; }
            set
            {
                if (this._buildingDesign == value)
                    return;

                Entity.AssignEntityReferenceWithEvents(ref this._buildingDesign, value, this.OnBuildingDesignEntityPropertyChanged);
                this.RefreshTitle();

                OnPropertyChanged("BuildingDesign");
            }
        }


        public Building Building
        {
            get { return this._building; }
            private set
            {
                if (this._building == value)
                    return;

                this._building = value;
                this.RefreshTitle();

                OnPropertyChanged("Building");
            }
        }




        private void OnProjectEntityPropertyChanged(Entity sender, EntityPropertyChangedArgs e)
        {
            if (e.Property.Name == TitledEntity.EntityType.PROPNAME_Title)
            {
                this.RefreshTitle();
            }
        }

        private void OnBuildingDesignEntityPropertyChanged(Entity sender, EntityPropertyChangedArgs e)
        {
            if (e.Property.Name == TitledEntity.EntityType.PROPNAME_Title)
            {
                this.RefreshTitle();
            }
        }

        private void RefreshTitle()
        {
            this.Title = String.Concat("Design: ", NamedCMFObject.GetTitleOrName(this.Project), " - ", NamedCMFObject.GetTitleOrName(this.BuildingDesign));
        }


        public double DrawingScalingFactor
        {
            get { return ((BuildingDesignViewer)Viewer).DrawingScalingFactor; }
            set {
                ((BuildingDesignViewer)Viewer).DrawingScalingFactor = value;
            }
        }

        public double DrawingScalingFactorToFit
        {
            get
            {
                return ((BuildingDesignViewer)Viewer).DrawingScaleFactorToFit;
            }
        }

        public override CommandQueue CommandQueue
        {
            get
            {
                if (BuildingEnvironment != null)
                    return BuildingEnvironment.CommandQueue;
                else
                    return null;
            }
            protected set
            {
                BuildingEnvironment.CommandQueue = value;
            }
        }

        #endregion


        #region Public Methods

        public bool SaveAs()
        {
            if (this.Building == null)
                return false; // TODO return or throw exception?

            Project parentProject = this.BuildingEnvironment.BuildingDesign.Parent;
            var suggestedName = (parentProject != null) 
                ? "Design #" + (parentProject.GetResourceCount(this.BuildingDesign.Class) + 1) 
                : this.BuildingDesign.Name + " (Copy)";

            var viewModel = new SaveAsDialogViewModel(suggestedName, SaveAsPrompt);
            var dialog = new SaveAsDialog(viewModel);
            dialog.Owner = App.Current.MainWindow;
            var result = dialog.ShowDialog();

            if (result == null || result == false)
            {
                // cancelled, nothing to do
                return true;
            }

            // User has accepted the dialog
            string newName = viewModel.NewName;
            string description = viewModel.Description;

            BuildingDesignResource newDesign = null;
            try
            {
                newDesign = this.BuildingDesign.Duplicate() as BuildingDesignResource;
                if (newDesign == null)
                {
                    throw new Exception("Internal Error: Building design failed to duplicate");
                }
            }
            catch (Exception ex)
            { 
                MessageBox.Show(
                    String.Format(
                        "There was an error while saving a copy of your work!\n\nDetails of the error are as follows\nSource:{0}\nDescription:{1}",
                        ex.Source,
                        ex.Message
                    ),
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                );

                return false;
            }

            // Apply new name/label to duplicate building and save
            newDesign.Title = newName;
            newDesign.Description = description;
            newDesign.Save();

            
            //Append new building to the project
            if (parentProject != null)
            {
                parentProject.Resources.AppendValue(newDesign, PropertySetArgs.UserSpecifiedValue);
                parentProject.Save();                
            }

            // Switch to the new building
            this.Close();
            ((App)System.Windows.Application.Current).NewDocument_BuildingDesign(newDesign);

            // RETURN: Success
            return true;
        }

        protected override void DoSave()
        {
            if (this.BuildingDesign != null)
            {
                this.BuildingDesign.Save(new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllChildren });
            }
            else
            {
                this.Building.Save(new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllChildren });
            }
        }

        public override void Print()
        {
            ((BuildingDesignViewer)Viewer).Print();
        }

        public override void PrintPreview()
        {
            ((BuildingDesignViewer)Viewer).PrintPreview();
        }

        public override bool IsPrintAllowed
        {
            get
            {
                return true;
            }
        }

        #endregion // Public Methods


        public override void OnOpen()
        {
            // Call on base functionality
            base.OnOpen();

            // Zoom to fit
            //this.DrawingScalingFactor = this.DrawingScalingFactorToFit;
        }
    }
}
