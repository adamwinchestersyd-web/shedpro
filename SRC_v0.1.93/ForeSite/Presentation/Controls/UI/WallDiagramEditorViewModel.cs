using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using ForeSite.CMF.AccessControl;
using ForeSite.Designer;
using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.Drawing;
using Resolv.CMF.Entities;
using Resolv.Extensions.System.UI;
using Resolv.WPF.MVVM;

namespace ForeSite.Presentation.Controls.UI
{
    public class WallDiagramEditorViewModel : ViewModel<Building>, IZoomableDocument
    {
        private WallSpan _wallSpan;
        private bool _geometryTypeOptionsAreUserEditable;


        public WallDiagramEditorViewModel(Building model, PlanDrawingController keyDiagramDrawingController, FrameworkElement keyDiagramDrawingCanvasContainer, WallDiagramDrawingController drawingController, FrameworkElement drawingCanvasContainer)
            : base(model)
        {
            this._zoomMode = ZoomMode.FixedFactor;
            this.KeyDiagramDrawingController = keyDiagramDrawingController;
            this.DrawingController = drawingController;
            this.GeometryType = GeometryType.AsSupplied;

            this.DrawingCanvasContainer = drawingCanvasContainer;
            if (this.DrawingCanvasContainer != null)
            {
                this.DrawingCanvasContainer.SizeChanged += new SizeChangedEventHandler(DrawingCanvasContainer_SizeChanged);
            }

            this.KeyDiagramDrawingCanvasContainer = keyDiagramDrawingCanvasContainer;
            if (this.KeyDiagramDrawingCanvasContainer != null)
            {
                this.KeyDiagramDrawingCanvasContainer.SizeChanged += new SizeChangedEventHandler(KeyDiagramDrawingCanvasContainer_SizeChanged);
            }
        }

        private void KeyDiagramDrawingCanvasContainer_SizeChanged(object sender, SizeChangedEventArgs sizeChangedEventArgs)
        {
            this.RefreshKeyDiagramZoom();
        }

        void DrawingCanvasContainer_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            this.RefreshZoom();
        }


        public FrameworkElement DrawingCanvasContainer { get; set; }
        public WallDiagramDrawingController DrawingController { get; private set; }


        public FrameworkElement KeyDiagramDrawingCanvasContainer { get; set; }
        public PlanDrawingController KeyDiagramDrawingController { get; private set; }


        public WallSpan WallSpan
        {
            get { return _wallSpan; }
            set
            {
                if (_wallSpan == value)
                    return;

                bool isFirstWallSpan = (_wallSpan == null);

                _wallSpan = value;

                this.OnPropertyChanged("WallSpan");

                this.DrawingController.WallSpan = _wallSpan;
                this.RefreshZoom(forceToFit: isFirstWallSpan);
            }
        }



        public GeometryType GeometryType
        {
            get { return this.DrawingController.GeometryType; }
            set
            {
                if (this.DrawingController.GeometryType == value)
                    return;

                this.DrawingController.GeometryType = value;

                this.OnPropertyChanged("GeometryType");
                this.RefreshZoom();
            }
        }

        public void RefreshKeyDiagramZoom()
        {
            var container = this.KeyDiagramDrawingCanvasContainer;
            if (container == null)
                return;

            var maxScalingFactor = this.KeyDiagramDrawingController.GetMaxScalingFactor(new Size(container.ActualWidth, container.ActualHeight));

            this.KeyDiagramDrawingController.DrawingScalingFactor = maxScalingFactor;
        }

        public void RefreshZoom(bool forceToFit = false)
        {
            if (this.ZoomMode != ZoomMode.ToFitFactor && !forceToFit)
                return;

            if (this.DrawingController.WallSpan == null)
                return;

            this.ZoomFactor = this.ZoomFactorToFit;

            //this.DrawingController.DrawingScalingFactor =
            //    this.DrawingController.GetMaxScalingFactor(new Size(this.DrawingCanvasContainer.ActualWidth, this.DrawingCanvasContainer.ActualHeight));
        }

        public WallSpan[] WallSpansAvailable
        {
            get
            {
                if (this.ModelNative == null || this.ModelNative.WallSpans == null)
                    return new WallSpan[0];

                return this.ModelNative.WallSpans.ToArray<WallSpan>();
            }
        }

        /// <summary>
        /// Gets a collection of available GeometryType options
        /// </summary>
        public OptionWrapper<GeometryType>[] GeometryTypesAvailable
        {
            get
            {
                return new OptionWrapper<GeometryType>[]
                {
                    new OptionWrapper<GeometryType>(GeometryType.AsConstructed, "As Constructed"), 
                    new OptionWrapper<GeometryType>(GeometryType.AsSupplied, "As Supplied"), 
                };
            }
        }

        /// <summary>
        /// Gets the visibility of Geometry Type related options
        /// </summary>
        public Visibility GeometryTypeOptionsVisibility
        {
            get
            {
                return this.GeometryTypeOptionsAreUserEditable ? Visibility.Visible : Visibility.Collapsed;
            }
        }

        /// <summary>
        /// Gets or sets whether the Geometry Type option(s) should 
        /// be visible to the user
        /// </summary>
        public bool GeometryTypeOptionsAreUserEditable
        {
            get { return _geometryTypeOptionsAreUserEditable; }
            set
            {
                if (_geometryTypeOptionsAreUserEditable == value)
                    return;

                _geometryTypeOptionsAreUserEditable = value;

                this.OnPropertyChanged("GeometryTypeOptionsAreUserEditable");
                this.OnPropertyChanged("GeometryTypeOptionsAreUserVisibility");
            }
        }



        protected override void OnModelSet(Building model)
        {
            // STEP 1: Delegate to base functionality
            base.OnModelSet(model);

            // Subscribe to events
            var environment = model != null ? model.Environment as BuildingDesignEnvironment : null;
            SubscribeToEvironmentEvents(environment);

            // Refresh permission-based options
            // Is View Type Selectable
            this.GeometryTypeOptionsAreUserEditable =
                (environment != null)
                && environment.CurrentUser.HasPermission(environment.Building.Domain, Permissions.UiOverrideDrawingGeometryType);
        }



        private void SubscribeToEvironmentEvents(BuildingDesignEnvironment environment)
        {
            if (environment == null)
                return;

            environment.EntityPropertyChanged += new EntityPropertyChangedEventHandler(Environment_EntityPropertyChanged);
        }


        void Environment_EntityPropertyChanged(Entity sender, EntityPropertyChangedArgs e)
        {
            if (e.Property.Name == Building.EntityType.PROPNAME_WallSpans)
            {
                this.OnPropertyChanged("WallSpansAvailable");
            }
        }

        #region Overrides of ViewModel<Building>

        public override string[] ViewModelPropertyNames
        {
            get { return new string[] { "WallSpan", "WallSpansAvailable" }; }
        }

        protected override bool DoTryValidatePropertyValue(string propertyName, out bool propertyIsValid)
        {
            propertyIsValid = true;
            return true;
        }

        protected override bool DoTryCommitPropertyValue(string propertyName)
        {
            return true;
        }

        #endregion

        public ZoomMode[] ZoomModesSupported
        {
            get { return new ZoomMode[] { ZoomMode.FixedFactor, ZoomMode.ToFitFactor }; }
        }

        private ZoomMode _zoomMode;

        /// <summary>
        /// Gets or sets the current zoom mode
        /// </summary>
        public ZoomMode ZoomMode
        {
            get { return _zoomMode; }
            set
            {
                switch (value)
                {
                    case ZoomMode.FixedFactor:
                        _zoomMode = value;
                        break;

                    case ZoomMode.ToFitFactor:
                        _zoomMode = value;
                        this.ZoomFactor = this.ZoomFactorToFit;
                        break;
                    default:
                        throw new ArgumentOutOfRangeException("value", "Unsupported Zoom Mode");
                }
            }
        }

        public double ZoomFactor
        {
            get { return this.DrawingController.DrawingScalingFactor; }
            set
            {
                if (this.ZoomMode == ZoomMode.FixedFactor)
                {
                    this.DrawingController.DrawingScalingFactor = value;
                }
                else
                {
                    throw new InvalidOperationException("Cannot manually zoom an automatically sized view");
                }
            }
        }

        public double ZoomFactorToFit
        {
            get
            {
                if (this.DrawingController.WallSpan == null)
                    return 1.0;
                
                return this.DrawingController.GetMaxScalingFactor(new Size(this.DrawingCanvasContainer.ActualWidth, this.DrawingCanvasContainer.ActualHeight));
            }
        }
    }
}
