using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using ForeSite.Designer.Drawing;

namespace ForeSite.Presentation.Printing.BuildingDrawings
{
    public class FivePagePrintLayout : BuildingDrawingsPrintLayout
    {
        public FivePagePrintLayout()
        {
            
        }

        #region Overrides of PrintLayout

        public override string Label
        {
            get { return "Separate Pages"; }
        }

        public override string Description
        {
            get { return "Plan, Left , Right, Front, and Rear Elevations each on separate pages. Five pages total."; }
        }

        public override string TemplateUri
        {
            get { return "/Resources/Printing/Layout_FivePage.xaml"; }
        }

        public override int TemplatePageCount
        {
            get { return 5; }
        }

        public override Thickness? MinPageMargin
        {
            get { return new Thickness(24); }
        }

        public override Thickness? MaxPageMargin
        {
            get { return new Thickness(48); }
        }

        public override Size? MinPaperSize
        {
            get { return null; }
        }

        public override Size? MaxPaperSize
        {
            get { return null; }
        }

        public override LayoutPageOrientation PageOrientationsAllowed
        {
            get { return LayoutPageOrientation.Portrait | LayoutPageOrientation.Landscape; }
        }

        public override IList<string[]> CanvasScaleGroups
        {
            get { return null; }
        }

        public override void OnCanvasesDrawingInfoSet(BuildingDrawingsDocumentContext documentContext, Dictionary<string, DrawingCanvas> canvases)
        {
            // STEP 1: Delegate to default functionality
                base.OnCanvasesDrawingInfoSet(documentContext, canvases);

            // STEP 2: Set page numbers on canvases
                documentContext.FrontViewInfo.PageInfo.SectionPageNumber = 2;
                documentContext.RearViewInfo.PageInfo.SectionPageNumber = 3;
                documentContext.LeftViewInfo.PageInfo.SectionPageNumber = 4;
                documentContext.RightViewInfo.PageInfo.SectionPageNumber = 5;
        }

        #endregion
    }
}
