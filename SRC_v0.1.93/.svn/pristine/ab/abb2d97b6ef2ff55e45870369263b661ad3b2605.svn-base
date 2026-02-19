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
    /// <summary>
    /// Interaction logic for BuildingDesignWallSheetingEditor.xaml
    /// </summary>
    public partial class BuildingDesignWallSheetingEditor : UserControl, ICMFViewer, IZoomableDocument
    {
        #region Dependency Property Declarations

        public static readonly DependencyProperty ViewModelProperty =
            DependencyProperty.Register(
                "ViewModel",
                typeof(WallDiagramEditorViewModel),
                typeof(BuildingDesignWallSheetingEditor)
            );

        #endregion // Dependency Property Declarations



        #region Fields and Constants

        private BuildingDesignEnvironment _environment;

        #endregion // Fields and Constants


        #region Constructors

        public BuildingDesignWallSheetingEditor()
        {
            InitializeComponent();
        }

        #endregion // Constructors


        #region Event Handlers

        protected override void OnInitialized(EventArgs e)
        {
            base.OnInitialized(e);

            this.DrawingController = new WallSheetingDrawingController
            {
                Identifier = "WallSheetingView",
                DrawingCanvas = this.ctlDrawingCanvas,
                DrawingScalingFactor = 1 / 20.0,
                DrawingOutputMode = DrawingOutputMode.OutputModeInteractive,
                DrawingPadding = new Thickness(30, 30, 30, 120),
                DrawingMode = DrawingMode.LineDrawingWithShading,
            };

            this.KeyDiagramDrawingController = new PlanDrawingController()
            {
                Identifier = "WallSheetingKeyPlan",
                DrawingCanvas = this.ctlKeyDiagramDrawingCanvas,
                DrawingScalingFactor = 1/200.0,
                DrawingOutputMode = DrawingOutputMode.OutputModeInteractive,
                DrawingPadding = new Thickness(10, 15, 10, 15),
                DrawingMode = DrawingMode.LineDrawingWithShading,
                KeyDimensioner = new WallsKeyDiagramDimensioner()
            };
        }

        #endregion // Event Handlers



        #region Public Properties

        public PlanDrawingController KeyDiagramDrawingController { get; private set; }

        public WallDiagramDrawingController DrawingController { get; private set; }

        public WallDiagramEditorViewModel ViewModel
        {
            get { return this.GetValue(ViewModelProperty) as WallDiagramEditorViewModel; }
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
                this.KeyDiagramDrawingController.Environment = this._environment;

                this.ViewModel = new WallDiagramEditorViewModel(
                    this._environment.Building,
                    this.KeyDiagramDrawingController, this.ctlKeyDiagramDrawingCanvasContainer,
                    this.DrawingController, this.ctlDrawingCanvasContainer) {ZoomMode = ZoomMode.FixedFactor};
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
