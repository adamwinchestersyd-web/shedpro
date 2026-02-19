using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Documents;
using ForeSite.Designer;
using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.Dimensioning;
using ForeSite.Designer.Drawing;

namespace ForeSite.Presentation.Printing.RoofDiagrams
{
    public sealed class RoofDiagramsPageContext : PageContext<Building>
    {
        private const string DefaultViewInfoPropertyName = "DefaultViewInfo";
        private const string ParentContextPropertyName = "ParentContext";

        private DrawingInfo _defaultViewInfo;
        private RoofDiagramsDocumentContext _parentContext;



        public RoofDiagramsPageContext(Building building, FixedPage page, RoofDiagramsDocumentContext parentContext, PageInfo pageInfo = null, RoofPlaneId roofPlaneId = RoofPlaneId.ALL)
            : base(building, page, null, parentContext.PrintLayout, false, false)
        {
            this.PageInfo = pageInfo;
            this.ParentContext = parentContext;
            this.RoofPlaneId = roofPlaneId;

            this.SetPageProperties(parentContext.PageWidth, parentContext.PageHeight, parentContext.PageMargin);

            this.Initialize(page, null, parentContext.PrintLayout, forceReinitialize: false);
        }


        public RoofPlaneId RoofPlaneId { get; private set; }

        
        public RoofDiagramsDocumentContext ParentContext
        {
            get { return _parentContext; }
            private set { AssignPropertyValue(ParentContextPropertyName, value, ref _parentContext); }
        }


        public DrawingInfo DefaultViewInfo
        {
            get { return this._defaultViewInfo; }
            set
            {
                if (this._defaultViewInfo == value)
                    return;

                this._defaultViewInfo = value;

                OnPropertyChanged(DefaultViewInfoPropertyName);
            }
        }


        #region Overrides of DocumentContentContext<Building>

        protected override void DoFillContent()
        {
            var page = this.Page;

            // STEP 1: Assign page sizes and refresh bindings
                this.SetDocumentPageProperties();

            // STEP 2: Initialise main canvas
                DrawingCanvas mainDrawingCanvas = page.FindName("mainDrawingCanvas") as DrawingCanvas;
                if (mainDrawingCanvas != null)
                {
                    var mainController = new RoofDiagramDrawingController()
                    {
                        Identifier = String.Format("RoofDiagram_{0}", this.ModelNative.Title),
                        DrawingCanvas = mainDrawingCanvas,
                        DrawingScalingFactor = 1 / 200.0,
                        DrawingOutputMode = DrawingOutputMode.OutputModePrinting,
                        DrawingPadding = new Thickness(30, 30, 30, 120),
                        DrawingMode = DrawingMode.LineDrawingWithShading,
                        DrawingTitle = "Roof Framing Layout",
                        Environment = this.ModelNative.BuildingDesignEnvironment,
                        GeometryType = GeometryType.AsConstructed,
                        RoofPlaneId = this.RoofPlaneId
                    };
                    mainController.DrawingScalingFactor = mainController.GetMaxScalingFactor(new Size(mainDrawingCanvas.ActualWidth, mainDrawingCanvas.ActualHeight));
                    mainController.Refresh(true);

                    this.DefaultViewInfo = new DrawingInfo(mainDrawingCanvas, this.PageInfo);
                }
                else
                {
                    this.DefaultViewInfo = this.ParentContext.DefaultViewInfo;    
                }

            // STEP 4: Refresh bindings again to get title block and other data bound items connected
                this.RefreshBindings();
        }

        public override bool IsPrintSectionRequired
        {
            get { return false; }
        }

        public override bool IsPrintLayoutRequired
        {
            get { return true; }
        }
        

        #endregion
    }
}
