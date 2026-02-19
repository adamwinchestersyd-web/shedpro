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
    public class OnePageLandscapePrintLayout : BuildingDrawingsPrintLayout
    {
        /*
         *             Name = "One Page - Landscape";
            Description = "Plan, Left, right, front and rear elevations all on the same page.";
            _templatePath = "/Resources/Printing/Layout_OnePage_Landscape.xaml";
            _pageMargin = new Thickness(30);
            _orientation = LayoutOrientation.Landscape;
            //_minPaperSize = new Size() { Width = 1122.0, Height = 1587.0 }; //A3
            _minPaperSize = new Size() { Width = 793.0, Height = 1056.0 }; // Union of A4 and Letter
            _maxPaperSize = null;
            _pageCount = 2;
         */
        public OnePageLandscapePrintLayout()
        {

        }

        #region Overrides of PrintLayout

        public override string Label
        {
            get { return "One Page - Landscape"; }
        }

        public override string Description
        {
            get { return "Plan, Left, right, front and rear elevations all on the same page."; }
        }

        public override string TemplateUri
        {
            get { return "/Resources/Printing/Layout_OnePage_Landscape.xaml"; }
        }

        public override int TemplatePageCount
        {
            get { return 1; }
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
                return new Size() { Width = 1122.0, Height = 1587.0 }; //A3
            }
        }

        public override Size? MaxPaperSize
        {
            get { return null; }
        }

        public override LayoutPageOrientation PageOrientationsAllowed
        {
            get { return LayoutPageOrientation.Landscape; }
        }

        public override IList<string[]> CanvasScaleGroups
        {
            get { return new string[][] { new string[] {"LeftViewCanvas", "RightViewCanvas", "FrontViewCanvas", "RearViewCanvas"}}; }
        }

        #endregion


        public override void OnCanvasesDrawingInfoSet(BuildingDrawingsDocumentContext documentContext, Dictionary<string, DrawingCanvas> canvases)
        {
            base.OnCanvasesDrawingInfoSet(documentContext, canvases);

            foreach (var direction in new ModelAxisDirection[] { ModelAxisDirection.Left, ModelAxisDirection.Right, ModelAxisDirection.Rear, ModelAxisDirection.Front })
            {
                var viewInfo = documentContext.GetViewInfo(direction);
                if (viewInfo == null || viewInfo.Footnotes == null)
                    continue;

                foreach (var footnote in viewInfo.Footnotes)
                {
                    documentContext.PlanViewInfo.Footnotes.EnsureFootnote(footnote.Id, footnote.Content);

                    // TEMP CODE: This is a terrible Hack! Need to respond to events from Footnotes collection 
                    //            from within LayoutViewInfo and raise this event from inside.
                    documentContext.PlanViewInfo.OnPropertyChanged(DrawingInfo.FootnotesVisibilityPropertyName);
                }
            }
        }
    }
}
