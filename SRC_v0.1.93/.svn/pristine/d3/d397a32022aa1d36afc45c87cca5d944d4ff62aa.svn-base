using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Windows;
using ForeSite.CMF.Entities;
using ForeSite.CMF.Entities.Projects;
using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.Drawing;

namespace ForeSite.Presentation.Printing
{
    public sealed class DrawingInfo : INotifyPropertyChanged
    {
        #region Constructors

        public DrawingInfo(Building building)
        {
            // STEP 1: Check args
                if (building == null)
                    throw new ArgumentNullException("building");

            // STEP 2: Initialise model references
                this.DoModelInit(building, null, null);
        }

        public DrawingInfo(Building building, PageInfo pageInfo) 
        {
            // STEP 1: Check args
                if (building == null)
                    throw new ArgumentNullException("building");

            // STEP 3: Initialise model references
                this.DoModelInit(building, null, pageInfo);
        }


        public DrawingInfo(DrawingCanvas canvas, PageInfo pageInfo) 
        {
            // STEP 1: Check args
                if (canvas == null)
                    throw new ArgumentNullException("canvas");

            // STEP 2: Initialise model references
                BuildingDesignEnvironment environment = (canvas.Controller != null) ? canvas.Controller.Environment : null;
                Building building = (environment != null) ? environment.Building : null;

                this.DoModelInit(building, canvas, pageInfo);
        }

        private void DoModelInit(Building building, DrawingCanvas canvas, PageInfo pageInfo)
        {
            var project = (building != null) ? building.ParentProject : null;
            var design = (building != null) ? building.BuildingDesign : null;
            var organization = (project != null) ? project.Domain as Organization : null;


            this._pageInfo = pageInfo;
            this._building = building;
            this._buildingDesign = design;
            this._project = project;
            this._organization = organization;

            this._drawingCanvas = canvas;
            this._drawingController = (canvas != null) ? canvas.Controller : null;

            // Clear cached data
            this._buildingInfo = null;


            // RAISE Change Events
            OnPropertyChanged(PageInfoPropertyName);
            OnPropertyChanged(BuildingPropertyName);
            OnPropertyChanged(BuildingDesignPropertyName);
            OnPropertyChanged(ProjectPropertyName);
            OnPropertyChanged(OrganizationPropertyName);

            OnPropertyChanged(DrawingCanvasPropertyName);
            OnPropertyChanged(DrawingControllerPropertyName);

            OnPropertyChanged(FootnotesPropertyName);
            OnPropertyChanged(FootnotesVisibilityPropertyName);
        }

        #endregion // Constructors



        public static string DrawingCanvasPropertyName = "DrawingCanvas";
        private DrawingCanvas _drawingCanvas;
        public DrawingCanvas DrawingCanvas
        {
            get { return _drawingCanvas; }
            set
            {
                if (value == null)
                    throw new ArgumentNullException("canvas");

                if (_drawingCanvas == value)
                    return;

                _drawingCanvas = value;
                OnPropertyChanged(DrawingCanvasPropertyName);


                this.DrawingController = _drawingCanvas.Controller;
            }
        }

        public static string DrawingControllerPropertyName = "DrawingController";
        private DrawingController _drawingController;
        public DrawingController DrawingController
        {
            get { return _drawingController; }
            set
            {
                if (_drawingController == value)
                    return;

                _drawingController = value;

                OnPropertyChanged(DrawingControllerPropertyName);
                OnPropertyChanged(FootnotesPropertyName);
                OnPropertyChanged(FootnotesVisibilityPropertyName);
            }
        }

        public static string BuildingPropertyName = "Building";
        private Building _building;
        public Building Building
        {
            get { return _building; }
            set
            {
                if (_building == value)
                    return;

                _building = value;
                _buildingInfo = null;

                OnPropertyChanged(BuildingPropertyName);
                OnPropertyChanged(BuildingInfoPropertyName);
            }
        }


        public static string BuildingInfoPropertyName = "BuildingInfo";
        public BuildingInfo BuildingInfo
        {
            get
            {
                if (_buildingInfo == null)
                {
                    this._buildingInfo = new BuildingInfo(this.Building.BuildingDesign);
                }

                return this._buildingInfo;
            }
        }
        private BuildingInfo _buildingInfo;


        public static string OrganizationPropertyName = "Organization";
        private Organization _organization;
        public Organization Organization
        {
            get { return _organization; }
            set
            {
                if (_organization == value)
                    return;

                _organization = value;

                OnPropertyChanged(OrganizationPropertyName);
            }
        }


        public static string BuildingDesignPropertyName = "BuildingDesign";
        private BuildingDesignResource _buildingDesign;
        public BuildingDesignResource BuildingDesign
        {
            get { return _buildingDesign; }
            set
            {
                if (_buildingDesign == value)
                    return;

                _buildingDesign = value;

                OnPropertyChanged(BuildingDesignPropertyName);
            }
        }


        public static string ProjectPropertyName = "Project";
        private Project _project;
        public Project Project
        {
            get { return _project; }
            set
            {
                if (_project == value)
                    return;

                _project = value;

                OnPropertyChanged(ProjectPropertyName);
            }
        }

        public static string FootnotesPropertyName = "Footnotes";
        public FootnoteCollection Footnotes
        {
            get
            {
                if (this._drawingController == null)
                    return null;

                return this._drawingController.Annotations != null 
                    ? this._drawingController.Annotations.Footnotes 
                    : null;
            }
        }


        public static string PageInfoPropertyName = "PageInfo";
        private PageInfo _pageInfo;
        public PageInfo PageInfo
        {
            get { return _pageInfo; }
            set
            {
                if (_pageInfo == value)
                    return;

                _pageInfo = value;

                OnPropertyChanged(PageInfoPropertyName);
            }
        }


        // TODO: Wire this event handler to Footnotes collection of drawing annotations in drawing controller. 
        // This will require that DrawingController and Annotations both implement INotifyPropertyChanged

        //void OnFootnotesPropertyChanged(object sender, PropertyChangedEventArgs e)
        //{
        //    switch (e.PropertyName)
        //    {
        //        case "Count":
        //            OnPropertyChanged(FootnotesVisibilityPropertyName);
        //            break;
        //    }
        //}


        public static string FootnotesVisibilityPropertyName = "FootnotesVisibility";
        public Visibility FootnotesVisibility
        {
            get { return (this.Footnotes != null && this.Footnotes.Count > 0) ? Visibility.Visible : Visibility.Collapsed; }
        }



        #region Implementation of INotifyPropertyChanged

        public event PropertyChangedEventHandler PropertyChanged;

        public void OnPropertyChanged(string propertyName)
        {
            this.OnPropertyChanged(new PropertyChangedEventArgs(propertyName));
        }

        private void OnPropertyChanged(PropertyChangedEventArgs e)
        {
            PropertyChangedEventHandler handler = PropertyChanged;
            if (handler != null) handler(this, e);
        }

        #endregion
    }
}
