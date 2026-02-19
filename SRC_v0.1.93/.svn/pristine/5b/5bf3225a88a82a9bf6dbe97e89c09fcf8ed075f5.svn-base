using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Documents;
using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.Drawing;

namespace ForeSite.Presentation.Printing.WallDiagrams.WallSheetingDiagrams
{
    public class WallSheetingDiagramsPageContext : WallDiagramsPageContext
    {
        public WallSheetingDiagramsPageContext(WallSpan wallSpan, FixedPage page, WallDiagramsDocumentContext parentContext, PageInfo pageInfo) 
            : base(wallSpan, page, parentContext, pageInfo)
        {
        }

        #region Overrides of WallDiagramPageContext

        protected override DrawingController DoInitializeMainController(DrawingCanvas canvas)
        {
            var result = new WallSheetingDrawingController()
                                                 {
                                                     Identifier = String.Format("WallSheetingDiagram_{0}", this.ModelNative.Title),
                                                     DrawingCanvas = canvas,
                                                     DrawingScalingFactor = 1 / 200.0,
                                                     DrawingOutputMode = DrawingOutputMode.OutputModePrinting,
                                                     DrawingPadding = new Thickness(30, 30, 30, 120),
                                                     DrawingMode = DrawingMode.LineDrawingWithShading,
                                                     DrawingTitle = String.Format("{0} Sheeting Layout", this.ModelNative.Title),
                                                     Environment = this.ModelNative.BuildingDesignEnvironment,
                                                     WallSpan = this.ModelNative
                                                 };
            result.DrawingScalingFactor = result.GetMaxScalingFactor(new Size(canvas.ActualWidth, canvas.ActualHeight));
            return result;
        }

        #endregion
    }
}
