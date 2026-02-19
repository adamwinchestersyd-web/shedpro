using System;
using System.Collections.Generic;
using System.Linq;
using System.Printing;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Threading;
using ForeSite.CMF.Entities.Projects;
using ForeSite.Designer;
using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.Dimensioning;
using ForeSite.Designer.Drawing;
using Resolv.WPF.MVVM;

namespace ForeSite.Presentation.Printing.BuildingDrawings
{
    public class BuildingDrawingsDocumentContext : BuildingDocumentContext<BuildingDrawingsPrintSection, BuildingDrawingsPrintLayout>
    {
        #region Constants

        public static readonly string PlanViewInfoPropertyName = "PlanViewInfo";
        public static readonly string LeftViewInfoPropertyName = "LeftViewInfo";
        public static readonly string RightViewInfoPropertyName = "RightViewInfo";
        public static readonly string FrontViewInfoPropertyName = "FrontViewInfo";
        public static readonly string RearViewInfoPropertyName = "RearViewInfo";
        public static readonly string TopViewInfoPropertyName = "TopViewInfo";
        public static readonly string BottomViewInfoPropertyName = "BottomViewInfo";


        internal const string PlanViewCanvasName = "PlanViewCanvas";
        internal const string LeftViewCanvasName = "LeftViewCanvas";
        internal const string RightViewCanvasName = "RightViewCanvas";
        internal const string FrontViewCanvasName = "FrontViewCanvas";
        internal const string RearViewCanvasName = "RearViewCanvas";
        internal const string TopViewCanvasName = "TopViewCanvas";
        internal const string BottomViewCanvasName = "BottomViewCanvas";


        #endregion // Constants



        #region Constructors

        public BuildingDrawingsDocumentContext(Building model, FixedDocument document, BuildingDrawingsPrintSection printSection, bool fillDocument = true)
            : base(model, document, printSection, null, initializeDocumentContext: true, fillDocument: fillDocument)
        {
        }

        #endregion // Constructors



        #region Runtime Data Properties


        #region Layout Properties

        public BuildingDrawingsPrintLayout PrintLayoutNative
        {
            get { return Resolv.Extensions.System.Converters.CastTo<BuildingDrawingsPrintLayout>(this.PrintLayout); }
        }

        public string PlanWatermarkText { get; private set; }

        public DrawingMode ElevationDrawingMode { get; private set; }

        public DrawingOutputScaleMode ScaleMode { get; private set; }


        #endregion // Layout Properties



        #region Canvas Details

        public DrawingInfo GetViewInfo(ModelAxisDirection direction)
        {
            switch (direction)
            {
                case ModelAxisDirection.Left:
                    return this.LeftViewInfo;

                case ModelAxisDirection.Right:
                    return this.RightViewInfo;

                case ModelAxisDirection.Front:
                    return this.FrontViewInfo;

                case ModelAxisDirection.Rear:
                    return this.RearViewInfo;

                case ModelAxisDirection.Top:
                    return this.PlanViewInfo;

                default:
                    throw new ArgumentOutOfRangeException("direction");
            }
        }


        private DrawingInfo _planViewInfo;
        public DrawingInfo PlanViewInfo
        {
            get { return this._planViewInfo; }
            set
            {
                if (this._planViewInfo == value)
                    return;

                this._planViewInfo = value;

                OnPropertyChanged(PlanViewInfoPropertyName);
            }
        }


        private DrawingInfo _leftViewInfo;
        public DrawingInfo LeftViewInfo
        {
            get { return this._leftViewInfo; }
            set
            {
                if (this._leftViewInfo == value)
                    return;

                this._leftViewInfo = value;

                OnPropertyChanged(LeftViewInfoPropertyName);
            }
        }


        private DrawingInfo _rightViewInfo;
        public DrawingInfo RightViewInfo
        {
            get { return this._rightViewInfo; }
            set
            {
                if (this._rightViewInfo == value)
                    return;

                this._rightViewInfo = value;

                OnPropertyChanged(RightViewInfoPropertyName);
            }
        }

        private DrawingInfo _frontViewInfo;
        public DrawingInfo FrontViewInfo
        {
            get { return this._frontViewInfo; }
            set
            {
                if (this._frontViewInfo == value)
                    return;

                this._frontViewInfo = value;

                OnPropertyChanged(FrontViewInfoPropertyName);
            }
        }

        private DrawingInfo _rearViewInfo;
        public DrawingInfo RearViewInfo
        {
            get { return this._rearViewInfo; }
            set
            {
                if (this._rearViewInfo == value)
                    return;

                this._rearViewInfo = value;

                OnPropertyChanged(RearViewInfoPropertyName);
            }
        }
        
        
        public string[] CanvasNames
        {
            get
            {
                return new string[] { PlanViewCanvasName, LeftViewCanvasName, RightViewCanvasName, FrontViewCanvasName, RearViewCanvasName, TopViewCanvasName, BottomViewCanvasName };
            }
        }


        public void InitCanvas(DrawingCanvas canvas, BuildingDesignEnvironment environment)
        {
            // STEP 1: Initialise DrawingController
            DrawingController dc = null;
            switch (canvas.Name)
            {
                case PlanViewCanvasName:
                    dc = new PlanDrawingController();
                    break;
                case LeftViewCanvasName:
                    dc = new OrthographicDrawingController();
                    ((OrthographicDrawingController)dc).DrawingViewDirection = ModelAxisDirection.Left;
                    break;
                case RightViewCanvasName:
                    dc = new OrthographicDrawingController();
                    ((OrthographicDrawingController)dc).DrawingViewDirection = ModelAxisDirection.Right;
                    break;
                case FrontViewCanvasName:
                    dc = new OrthographicDrawingController();
                    ((OrthographicDrawingController)dc).DrawingViewDirection = ModelAxisDirection.Front;
                    break;
                case RearViewCanvasName:
                    dc = new OrthographicDrawingController();
                    ((OrthographicDrawingController)dc).DrawingViewDirection = ModelAxisDirection.Rear;
                    break;
                case TopViewCanvasName:
                    dc = new OrthographicDrawingController();
                    ((OrthographicDrawingController)dc).DrawingViewDirection = ModelAxisDirection.Top;
                    break;
                case BottomViewCanvasName:
                    dc = new OrthographicDrawingController();
                    ((OrthographicDrawingController)dc).DrawingViewDirection = ModelAxisDirection.Bottom;
                    break;

                default:
                    // Unrecognised canvas
                    return;
            }

            // STEP 2: Perform common DrawingController configuration
            dc.DrawingOutputMode = DrawingOutputMode.OutputModePrinting;

            dc.DrawingPadding = new Thickness(12, 24, 12, 12);

            dc.DrawingStyles.DimensionTierPadding = 18.0;
            dc.DrawingStyles.DimensionTierSpacing = 8.0;
            dc.DrawingStyles.DimensionEndCapOverhang = 0.0;
            dc.DrawingStyles.DimensionTextPadding = 1.0;
            dc.DrawingStyles.DimensionTextStackSpacing = 1.0;

            dc.DrawingStyles.LineWidthFineDetail = 0.125;

            dc.DrawingStyles.DimensionFontSize = this.DefaultDimensionFontSize;
            dc.DrawingStyles.AnnotationFontSize = this.DefaultAnnotationFontSize;
            dc.KeyDimensioner = new OutputDimensioner();
            dc.DrawingCanvas = canvas;  // Sets canvas.Controller backpointer

            dc.Environment = environment;

            // STEP 3: Set Bindable Property with reference to canvas
            //SetDrawingCanvasInfo(canvas); //(Do this as last step)
        }



        public virtual void SetDrawingCanvasInfo(DrawingCanvas canvas)
        {
            switch (canvas.Name)
            {
                case PlanViewCanvasName:
                    this.PlanViewInfo = new DrawingInfo(canvas, this.GetDefaultPageInfo());
                    break;

                case LeftViewCanvasName:
                    this.LeftViewInfo = new DrawingInfo(canvas, this.GetDefaultPageInfo());
                    break;

                case RightViewCanvasName:
                    this.RightViewInfo = new DrawingInfo(canvas, this.GetDefaultPageInfo());
                    break;

                case FrontViewCanvasName:
                    this.FrontViewInfo = new DrawingInfo(canvas, this.GetDefaultPageInfo());
                    break;

                case RearViewCanvasName:
                    this.RearViewInfo = new DrawingInfo(canvas, this.GetDefaultPageInfo());
                    break;
            }
        }




        #endregion // Canvas Details



        #endregion // Runtime Data Properties


        #region BuildingDocumentContext Implementation

        protected override string DoGetDefaultPageInfoSectionTitle()
        {
            return "Building Drawings";
        }

        protected override string DoGetDefaultPageInfoPageTitle(int pageNumber)
        {
            return "";
        }

        #endregion


        #region DocumentContext Implementation

        protected override void OnInitialize(BuildingDrawingsPrintSection printSection)
        {
            // STEP 1: Copy over implementation-specific properties
                this.ScaleMode = printSection.ScaleMode;

                this.PlanWatermarkText = printSection.PlanWatermarkText;

                this.ElevationDrawingMode = printSection.ShowColorElevations 
                    ? DrawingMode.FilledDrawing 
                    : DrawingMode.LineDrawing;
            
        }


        protected override void DoFillContent()
        {
            // STEP 1: Initialise working variables
                var outputDocument = this.Document;
                var layout = this.PrintLayoutNative;

            // STEP 2: Refresh WPF data bindings in template
                this.RefreshBindings();

            // STEP 4: Initialise pages
                outputDocument.DocumentPaginator.PageSize = this.PageDimensions;
                this.SetDocumentPagesProperties();

            // STEP 3: Configure DrawingCanvas objects on template
                Dictionary<string, DrawingCanvas> canvases = new Dictionary<string, DrawingCanvas>();
                string[] canvasNames = this.CanvasNames;

                foreach (string canvasName in canvasNames)
                {
                    Object el = outputDocument.FindName(canvasName);
                    if (el is DrawingCanvas)
                    {
                        DrawingCanvas canvas = (DrawingCanvas)el;
                        canvases.Add(canvasName, canvas);
                        this.InitCanvas(canvas, this.BoundEnvironment);

                        canvas.InvalidateMeasure();
                        //canvas.UpdateLayout();
                    }
                }

            // STEP 5: Allow derived classes to further initialise Canvases
                foreach (DrawingCanvas canvas in canvases.Values)
                {
                    // TEMP CODE: Set DrawingCanvasInfo property here and refresh WPF bindings to ensure title block has grown as needed (to accomodate footnotes)
                    this.SetDrawingCanvasInfo(canvas);
                }
                this.OnCanvasesInitialize(this, canvases);
                

            // STEP 5: Refresh WPF bindings again
                foreach (DrawingCanvas canvas in canvases.Values)
                {
                    // TEMP CODE: Ensure dimensions are populated so that we can calculate tiers 
                    //            thicknesses. This isn't accurate however since dimensions may 
                    //            stack at smaller scales increasing the size required for tiers.
                    canvas.Controller.Refresh(forceRefresh:true);

                    // TEMP CODE: Set DrawingCanvasInfo property here and refresh WPF bindings to ensure title block has grown as needed (to accomodate footnotes)
                    this.SetDrawingCanvasInfo(canvas);
                    //InjectData(this);                    
                }
                this.OnCanvasesDrawingInfoSet(this, canvases);
                this.RefreshBindings();

            // STEP 6: Build collection of suggested scales
                Dictionary<string, double> scales = new Dictionary<string, double>(canvases.Count);
                foreach (DrawingCanvas canvas in canvases.Values)
                {
                    // TEMP CODE: Calculate largest scale possible in provided area
                    double scaleMax = canvas.Controller.GetMaxScalingFactor(new Size(canvas.ActualWidth, canvas.ActualHeight)) / (96.0 / 25.4); // TODO: Improve the method used to calculate optimum scale
                    if (this.ScaleMode == DrawingOutputScaleMode.UseFriendlyScale)
                    {
                        scaleMax = this.DoSnapToScale(scaleMax);
                    }

                    scales.Add(canvas.Name, scaleMax);
                }

            // Perform special processing here.
                this.DoScaleAdjustment(scales, this.PrintLayoutNative.CanvasScaleGroups);

            // STEP 7: Apply specified scales to each drawing canvas and set text of each textbox
                foreach (DrawingCanvas canvas in canvases.Values)
                {
                    // Set Scale
                    canvas.Controller.DrawingScale = scales[canvas.Name];

                    // Find matching title block and set scale
                    Object el = outputDocument.FindName(canvas.Name + "Title");
                    var textBlockElement = el as TextBlock;
                    if (textBlockElement != null)
                    {
                        textBlockElement.Text = canvas.Controller.DrawingTitleAndScale;
                    }

                    var labelElement = el as System.Windows.Controls.Label;
                    if (labelElement != null)
                    {
                        labelElement.DataContext = canvas.Controller;
                    }


                    // Add watermark
                    if (canvas.Controller is PlanDrawingController)
                    {
                        if (!String.IsNullOrEmpty(this.PlanWatermarkText))
                        {
                            var watermark = new DrawingWatermark();
                            watermark.Text = this.PlanWatermarkText;
                            canvas.Controller.AddPersistentElement(watermark);
                        }
                    }
                    else if (canvas.Controller is OrthographicDrawingController)
                    {
                        var orthoController = (OrthographicDrawingController)canvas.Controller;
                        orthoController.DrawingMode = this.ElevationDrawingMode;
                    }

                    // Refresh WPF bindings again
                    //InjectData(this);

                    canvas.InvalidateVisual();
                    canvas.RefreshDrawing(forceRefresh:true);
                }

                // Refresh WPF bindings again
                this.OnCanvasesDrawingBuilt(this, canvases);
                this.RefreshBindings();

            //// STEP 8: Update ViewInfo properties and refresh bindings again
            //    foreach (var canvas in canvases.Values)
            //    {
            //        SetDrawingCanvasInfo(canvas);
            //    }

            //    // Refresh WPF bindings again
            //    InjectData(this);
        }

        protected virtual void OnCanvasesInitialize(BuildingDrawingsDocumentContext buildingDrawingsDocumentContext, Dictionary<string, DrawingCanvas> canvases)
        {
            if (this.PrintLayoutNative != null)
            {
                this.PrintLayoutNative.OnCanvasesInitialize(buildingDrawingsDocumentContext, canvases);
            }
        }

        protected virtual void OnCanvasesDrawingBuilt(BuildingDrawingsDocumentContext buildingDrawingsDocumentContext, Dictionary<string, DrawingCanvas> canvases)
        {
            if (this.PrintLayoutNative != null)
            {
                this.PrintLayoutNative.OnCanvasesDrawingBuilt(buildingDrawingsDocumentContext, canvases);
            }
        }

        protected virtual void OnCanvasesDrawingInfoSet(BuildingDrawingsDocumentContext buildingDrawingsDocumentContext, Dictionary<string, DrawingCanvas> canvases)
        {
            if (this.PrintLayoutNative != null)
            {
                this.PrintLayoutNative.OnCanvasesDrawingInfoSet(buildingDrawingsDocumentContext, canvases);
            }
        }

        public override bool IsPrintSectionRequired
        {
            get { return true; }
        }

        public override bool IsPrintLayoutRequired
        {
            get { return true; }
        }

        #endregion // DocumentContext Implementation
    }
}
