using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Documents;
using ForeSite.Designer;
using ForeSite.Designer.Drawing;

namespace ForeSite.Presentation.Printing.BuildingDrawings
{
    public class TwoPagePortraitPrintLayout : BuildingDrawingsPrintLayout
    {
        /*
            Name = "Two Pages - Portrait";
            Description = "Plan on the first page with left, right, front and rear elevations on second page.";
            _templatePath = "/Resources/Printing/Layout_TwoPage_Portrait.xaml";
            _pageMargin = new Thickness(30);
            _orientation = LayoutOrientation.Portrait;
            _minPaperSize = new Size() { Width = 793.0, Height = 1056.0 }; //This is a taken from a union of A4(793x1122) and Letter(816x1056)
            _maxPaperSize = null;
            _pageCount = 2;

            _canvasScaleGroups = new List<string[]>(1);
            _canvasScaleGroups.Add(new string[] { "LeftViewCanvas", "RightViewCanvas", "FrontViewCanvas", "RearViewCanvas" });
         */
        public TwoPagePortraitPrintLayout()
        {

        }

        #region Overrides of PrintLayout

        public override string Label
        {
            get { return "Two Pages - Portrait"; }
        }

        public override string Description
        {
            get { return "Plan on the first page. Left, right, front and rear elevations on second page."; }
        }

        public override string TemplateUri
        {
            get { return "/Resources/Printing/Layout_TwoPage_Portrait.xaml"; }
        }

        public override int TemplatePageCount
        {
            get { return 2; }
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
            get
            {
                return new Size() { Width = 793.0, Height = 1056.0 }; //This is a taken from a union of A4(793x1122) and Letter(816x1056)
            }
        }

        public override Size? MaxPaperSize
        {
            get { return null; }
        }

        public override LayoutPageOrientation PageOrientationsAllowed
        {
            get { return LayoutPageOrientation.Portrait; }
        }

        public override IList<string[]> CanvasScaleGroups
        {
            get { return new string[][] { new string[] { "LeftViewCanvas", "RightViewCanvas", "FrontViewCanvas", "RearViewCanvas" } }; }
        }


        public override void OnCanvasesDrawingInfoSet(BuildingDrawingsDocumentContext documentContext, Dictionary<string, DrawingCanvas> canvases)
        {
            // STEP 1: Delegate to default functionality
                base.OnCanvasesDrawingInfoSet(documentContext, canvases);

            // STEP 2: Set page numbers on canvases
                documentContext.LeftViewInfo.PageInfo.SectionPageNumber = 2;
                documentContext.RightViewInfo.PageInfo.SectionPageNumber = 2;
                documentContext.FrontViewInfo.PageInfo.SectionPageNumber = 2;
                documentContext.RearViewInfo.PageInfo.SectionPageNumber = 2;
        }

        #endregion

    }
}
