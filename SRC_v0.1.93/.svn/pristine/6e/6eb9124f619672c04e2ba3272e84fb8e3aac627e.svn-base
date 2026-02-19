using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.Dimensioning;
using ForeSite.Designer.Drawing;

namespace ForeSite.Presentation.Printing.WallDiagrams
{
    public abstract class WallDiagramsDocumentContext : BuildingDocumentContext<WallDiagramsPrintSection, WallDiagramsPrintLayout>
    {
        protected WallDiagramsDocumentContext(Building model, FixedDocument document, WallDiagramsPrintSection printSection, bool initializeDocumentContext, bool fillDocument)
            : base(model, document, printSection, null, initializeDocumentContext, fillDocument)
        {
        }


        #region DocumentContext Implementation

        public override bool IsPrintSectionRequired
        {
            get { return true; }
        }

        public override bool IsPrintLayoutRequired
        {
            get { return true; }
        }

        protected override void OnInitialize(WallDiagramsPrintSection printSection)
        {
            // Nothing to do
        }



        //protected abstract PageContext<WallSpan> DoNewPageContext(WallSpan model, FixedPage page, PageInfo pageInfo);
        //// new WallSheetingDiagramPageContext(wallSpan, fixedPage, this, pageInfo);


        public PlanDrawingController GetKeyDrawingController(DrawingCanvas canvas, Size? availableSize = null, bool forceRefresh = false)
        {
            if (this._keyDrawingController == null || forceRefresh)
            {
                this._keyDrawingController = this.InitializeKeyDrawingController(canvas, availableSize);
            }

            return this._keyDrawingController;
        }

        protected PlanDrawingController InitializeKeyDrawingController(DrawingCanvas canvas, Size? availableSize = null)
        {
            if (canvas == null)
                throw new ArgumentNullException("canvas");

            Size drawingSize = (availableSize != null)
                                   ? availableSize.Value
                                   : new Size(canvas.ActualWidth, canvas.ActualHeight);


            var result = new PlanDrawingController()
            {
                Identifier = String.Concat(this.Title, " - OutputKeyPlan"),
                DrawingCanvas = canvas,
                DrawingScalingFactor = 1 / 200.0,
                DrawingOutputMode = DrawingOutputMode.OutputModePrinting,
                DrawingPadding = new Thickness(10, 15, 10, 15),
                DrawingMode = DrawingMode.LineDrawingWithShading,
                KeyDimensioner = new WallsKeyDiagramDimensioner()
            };
            result.Environment = this.ModelNative.BuildingDesignEnvironment;
            result.DrawingScalingFactor = result.GetMaxScalingFactor(drawingSize);
            result.Refresh(true);

            return result;
        }

        private PlanDrawingController _keyDrawingController;

        #endregion
    }
}
