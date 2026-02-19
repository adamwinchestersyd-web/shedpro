using System.Collections.Generic;
using System.Windows.Documents;
using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.Drawing;

namespace ForeSite.Presentation.Printing.BuildingDrawings
{
    public abstract class BuildingDrawingsPrintLayout : PrintLayout
    {

        /// <summary>
        /// A collection containing sets of canvas names that should share 
        /// the same scale.
        /// </summary>
        public abstract IList<string[]> CanvasScaleGroups { get; }


        /// <summary>
        /// Called after canvases are initialised. This method can be overridden to 
        /// perform layout-specific initialisation at this point
        /// </summary>
        /// <param name="documentContext"> </param>
        /// <param name="canvases"></param>
        public virtual void OnCanvasesDrawingInfoSet(BuildingDrawingsDocumentContext documentContext, Dictionary<string, DrawingCanvas> canvases)
        {
            // Default Implementation: Do nothing
        }

        public virtual void OnCanvasesInitialize(BuildingDrawingsDocumentContext documentContext, Dictionary<string, DrawingCanvas> canvases)
        {
            // DEFAULT: Do nothing
        }

        public virtual void OnCanvasesDrawingBuilt(BuildingDrawingsDocumentContext documentContext, Dictionary<string, DrawingCanvas> canvases)
        {
            // DEFAULT: Do nothing
        }



        public override bool IsDocumentContextRequired
        {
            get { return true; }
        }

        public override IDocumentContext NewDocumentContext(object model, FixedDocument document, PrintSection printSection)
        {
            var modelNative = Resolv.Extensions.System.Converters.CastTo<Building>(model);
            var printSectionNative = Resolv.Extensions.System.Converters.CastTo<BuildingDrawingsPrintSection>(printSection);

            return new BuildingDrawingsDocumentContext(modelNative, document, printSectionNative, false);
        }
    }
}
