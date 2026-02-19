using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Documents;
using ForeSite.Designer;
using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.Drawing;

namespace ForeSite.Presentation.Printing.WallDiagrams.WallFramingDiagrams
{
    public class WallFramingDiagramsPageContext : WallDiagramsPageContext
    {
        public WallFramingDiagramsPageContext(WallSpan wallSpan, FixedPage page, WallDiagramsDocumentContext parentContext, PageInfo pageInfo) 
            : base(wallSpan, page, parentContext, pageInfo)
        {
        }

        #region Overrides of WallDiagramPageContext

        protected override DrawingController DoInitializeMainController(DrawingCanvas canvas)
        {
            var parentContext = Resolv.Extensions.System.Converters.CastTo<WallFramingDiagramsDocumentContext>(this.ParentContext);


            var result = new WallFramingDrawingController()
            {
                Identifier = String.Format("WallFramingDiagram_{0}", this.ModelNative.Title),
                DrawingCanvas = canvas,
                DrawingScalingFactor = 1 / 200.0,
                DrawingOutputMode = DrawingOutputMode.OutputModePrinting,
                //DrawingPadding = new Thickness(40, 30, 30, 120),
                DrawingPadding = new Thickness(10, 10, 10, 10),
                DrawingMode = DrawingMode.LineDrawingWithShading,
                DrawingTitle = String.Format("{0} Framing Layout", this.ModelNative.Title),
                Environment = this.ModelNative.BuildingDesignEnvironment,
                WallSpan = this.ModelNative,
                GeometryType = parentContext.GeometryType
            };
            result.DrawingStyles.DimensionTierPadding = 30.0;
            result.DrawingScalingFactor = result.GetMaxScalingFactor(new Size(canvas.ActualWidth, canvas.ActualHeight));
            return result;
        }

        #endregion
    }
}
