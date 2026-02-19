using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using ForeSite.Designer;
using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.Dimensioning;
using ForeSite.Designer.Drawing;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.UI;
using Resolv.Extensions.System.UI;
using Resolv.WPF.MVVM;

namespace ForeSite.Presentation.Controls.UI
{
    public class RoofEditorViewModel : ViewModel<Building>, IZoomableDocument
    {
        public RoofEditorViewModel(Building model, RoofDiagramDrawingController drawingController, FrameworkElement drawingCanvasContainer)
            : base(model)
        {
            this._zoomMode = ZoomMode.FixedFactor;
            this.DrawingController = drawingController;
            this.DrawingCanvasContainer = drawingCanvasContainer;
            this.DrawingCanvasContainer.SizeChanged += new SizeChangedEventHandler(DrawingCanvasContainer_SizeChanged);
        }

        void DrawingCanvasContainer_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            this.RefreshZoom();
        }


        public FrameworkElement DrawingCanvasContainer { get; set; }

        public RoofDiagramDrawingController DrawingController { get; private set; }


        public RoofPlaneId RoofPlaneId
        {
            get { return this.DrawingController != null ? this.DrawingController.RoofPlaneId : RoofPlaneId.NONE; }
            set
            {
                if (this.RoofPlaneId == value)
                    return;

                bool isFirstRoofPlaneId = this.RoofPlaneId == RoofPlaneId.NONE;

                this.DrawingController.RoofPlaneId = value;

                this.OnPropertyChanged("RoofPlaneId");
                this.RefreshZoom(forceToFit: isFirstRoofPlaneId);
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


        public void RefreshZoom(bool forceToFit = false)
        {
            if (this.ZoomMode != ZoomMode.ToFitFactor && !forceToFit)
                return;

            if (this.DrawingController.RoofPlaneId == RoofPlaneId.NONE)
                return;

            this.ZoomFactor = this.ZoomFactorToFit;

            //this.DrawingController.DrawingScalingFactor =
            //    this.DrawingController.GetMaxScalingFactor(new Size(this.DrawingCanvasContainer.ActualWidth, this.DrawingCanvasContainer.ActualHeight));
        }


        public OptionWrapper<RoofPlaneId>[] RoofPlanesAvailable
        {
            get
            {
                return new OptionWrapper<RoofPlaneId>[]
                {
                    //new OptionWrapper<RoofPlaneId>(RoofPlaneId.NONE, "-- Select a Roof Plane --"), 

                    new OptionWrapper<RoofPlaneId>(RoofPlaneId.FrontMain, "Main Building: Front Roof Face"), 
                    new OptionWrapper<RoofPlaneId>(RoofPlaneId.RearMain, "Main Building: Rear Roof Face"), 

                    new OptionWrapper<RoofPlaneId>(RoofPlaneId.FrontAwning, "Front Awning Roofs"), 
                    new OptionWrapper<RoofPlaneId>(RoofPlaneId.RearAwning, "Rear Awning Roofs"), 

                    new OptionWrapper<RoofPlaneId>(RoofPlaneId.ALL, "Complete Roof"), 
                };
            }
        }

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
        


        protected override void OnModelSet(Building model)
        {
            base.OnModelSet(model);

            // Subscribe to events
            var environment = model != null ? model.Environment as BuildingDesignEnvironment : null;
            SubscribeToEvironmentEvents(environment);
        }

        private void SubscribeToEvironmentEvents(BuildingDesignEnvironment environment)
        {
            if (environment == null)
                return;

            environment.EntityPropertyChanged += new EntityPropertyChangedEventHandler(Environment_EntityPropertyChanged);    
        }


        void Environment_EntityPropertyChanged(Entity sender, EntityPropertyChangedArgs e)
        {
            // Do nothing
        }

        #region Overrides of ViewModel<Building>

        public override string[] ViewModelPropertyNames
        {
            get { return new string[] { "RoofPlaneId" }; }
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

        #region Implementation of IZoomableDocument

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
                if (this.DrawingController.Environment == null || this.DrawingController.Environment.Building == null)
                    return 1.0;

                return this.DrawingController.GetMaxScalingFactor(new Size(this.DrawingCanvasContainer.ActualWidth, this.DrawingCanvasContainer.ActualHeight));
            }
        }

        #endregion
    }


    /// <summary>
    /// Interaction logic for BuildingDesignRoofEditor.xaml
    /// </summary>
    public partial class BuildingDesignRoofEditor : UserControl, ICMFViewer, IZoomableDocument
    {
        #region Dependency Property Declarations

        public static readonly DependencyProperty ViewModelProperty =
            DependencyProperty.Register(
                "ViewModel",
                typeof(RoofEditorViewModel),
                typeof(BuildingDesignRoofEditor)
            );

        #endregion // Dependency Property Declarations



        #region Fields and Constants

        private BuildingDesignEnvironment _environment;

        #endregion // Fields and Constants


        #region Constructors

        public BuildingDesignRoofEditor()
        {
            InitializeComponent();
        }

        #endregion // Constructors


        #region Event Handlers

        protected override void OnInitialized(EventArgs e)
        {
            base.OnInitialized(e);

            this.DrawingController = new RoofDiagramDrawingController
            {
                Identifier = "RoofFramingView",
                DrawingCanvas = this.ctlDrawingCanvas,
                DrawingScalingFactor = 1 / 20.0,
                DrawingOutputMode = DrawingOutputMode.OutputModeInteractive,
                DrawingMode = DrawingMode.LineDrawingWithShading,
            };
        }

        #endregion // Event Handlers



        #region Public Properties

        public RoofDiagramDrawingController DrawingController { get; private set; }

        public RoofEditorViewModel ViewModel
        {
            get { return this.GetValue(ViewModelProperty) as RoofEditorViewModel; }
            set { this.SetValue(ViewModelProperty, value); }
        }

        #endregion // Public Properties



        #region Implementation of ICMFViewer

        /// <summary>
        /// Gets or sets the environment viewed by the control
        /// </summary>
        public CMFEnvironment Environment
        {
            get { return _environment; }
            set
            {
                var environment = Resolv.Extensions.System.Converters.CastTo<BuildingDesignEnvironment>(value, ensureNonNull:false);
                if (environment == this._environment)
                    return;

                this._environment = environment;

                this.DrawingController.Environment = this._environment;

                this.ViewModel = new RoofEditorViewModel(this._environment.Building, this.DrawingController, this.ctlDrawingCanvasContainer);
            }
        }

        /// <summary>
        /// Specifies whether the environment should be disposed when the control is closed
        /// </summary>
        public bool EnvironmentDisposeOnClose
        {
            get { return false; }
            set { throw new ReadOnlyException(); }
        }

        /// <summary>
        /// Returns TRUE if this control supports auto-disposal of its environment when it is closed
        /// </summary>
        public bool EnvironmentDisposeOnCloseIsSupported
        {
            get { return false; }
        }

        /// <summary>
        /// Closes the control, releasing event handlers and optionally disposing of the environment 
        /// in the process (if EnvironmentDisposeOnClose is set).
        /// 
        /// If the control would normally provide a prompt to save unsaved changes then it should prompt 
        /// the user to save their changes and provide them with a chance to cancel.
        /// </summary>
        /// <param name="forceClose">If the control would normally provide a prompt to save unsaved changes it can be bypassed by supplying forceClose=true. Unsaved changes will be discarded</param>
        /// <returns>TRUE if the entity editor was closed. FALSE if the entity editor was not closed (due to an error, or the user opting to cancel the close following a Yes/No/Cancel prompt to save changes.</returns>
        public bool CMFViewerClose(bool forceClose)
        {
            return true;
        }

        #endregion


        #region IZoomableDocument Interface

        public ZoomMode[] ZoomModesSupported
        {
            get { return this.ViewModel.ZoomModesSupported; }
        }

        /// <summary>
        /// Gets or sets the current zoom mode
        /// </summary>
        public ZoomMode ZoomMode
        {
            get { return this.ViewModel.ZoomMode; }
            set { this.ViewModel.ZoomMode = value; }
        }

        public double ZoomFactor
        {
            get { return this.ViewModel.ZoomFactor; }
            set { this.ViewModel.ZoomFactor = value; }
        }

        public double ZoomFactorToFit
        {
            get { return this.ViewModel.ZoomFactorToFit; }
        }

        #endregion // IZoomableDocument Interface
    }
}
