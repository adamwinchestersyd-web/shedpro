using System.Windows.Documents;
using ForeSite.Designer.BuildingModel;

namespace ForeSite.Presentation.Printing.Quotation
{
    public abstract class QuotationPrintLayout : PrintLayout
    {

        ///// <summary>
        ///// A collection containing sets of canvas names that should share 
        ///// the same scale.
        ///// </summary>
        //public abstract IList<string[]> CanvasScaleGroups { get; }


        ///// <summary>
        ///// Called after canvases are initialised. This method can be overridden to 
        ///// perform layout-specific initialisation at this point
        ///// </summary>
        ///// <param name="documentContext"> </param>
        ///// <param name="canvases"></param>
        //public virtual void OnCanvasesDrawingInfoSet(BuildingDrawingsDocumentContext documentContext, Dictionary<string, DrawingCanvas> canvases)
        //{
        //    // Default Implementation: Do nothing
        //}

        //public virtual void OnCanvasesInitialize(BuildingDrawingsDocumentContext documentContext, Dictionary<string, DrawingCanvas> canvases)
        //{
        //    // DEFAULT: Do nothing
        //}

        //public virtual void OnCanvasesDrawingBuilt(BuildingDrawingsDocumentContext documentContext, Dictionary<string, DrawingCanvas> canvases)
        //{
        //    // DEFAULT: Do nothing
        //}

        public override IDocumentContext NewDocumentContext(object model, FixedDocument document, PrintSection printSection)
        {
            Building modelNative = Resolv.Extensions.System.Converters.CastTo<Building>(model);
            QuotationPrintSection printSectionNative = Resolv.Extensions.System.Converters.CastTo<QuotationPrintSection>(printSection);

            return new QuotationDocumentContext(modelNative, document, printSectionNative, false, false);
        }

        public override bool IsDocumentContextRequired
        {
            get { return true; }
        }
    }
}
