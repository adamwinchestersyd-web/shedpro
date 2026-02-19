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

namespace ForeSite.Presentation.Printing.WallDiagrams.WallSheetingDiagrams
{
    /// <summary>
    /// DocumentContext for generation / data binding of a set of Wall Sheeting 
    /// diagrams. This class works in conjunction with WallSheetingDiagramsPageContext
    /// </summary>
    public class WallSheetingDiagramsDocumentContext : WallDiagramsDocumentContext
    {
        public WallSheetingDiagramsDocumentContext(Building model, FixedDocument document, WallSheetingDiagramsPrintSection printSection, bool initializeDocumentContext, bool fillDocument) 
            : base(model, document, printSection, initializeDocumentContext, fillDocument)
        {
        }


        #region BuildingDocumentContext Implementation

        protected override string DoGetDefaultPageInfoSectionTitle()
        {
            return "Wall Sheeting Layout";
        }

        protected override string DoGetDefaultPageInfoPageTitle(int pageNumber)
        {
            return "";
        }

        #endregion


        #region DocumentContext Implementation

        protected override void DoFillContent()
        {
            var result = this.Document;
            var layout = this.PrintLayoutNative;

            result.DocumentPaginator.PageSize = this.PageDimensions;

            var wallSpans = this.ModelNative.WallSpans.ToArray<WallSpan>();
            int pageNumber = 0;
            foreach (WallSpan wallSpan in wallSpans)
            {
                if (!wallSpan.IsRenderable)
                {
                    continue;
                }

                pageNumber++;
                PageContent pageContent = Resolv.Extensions.System.Converters.CastTo<PageContent>(
                    source: layout.GetTemplateAs<object>(),
                    exceptionTemplate: String.Concat(
                        "Invalid template specified in layout \"",
                        layout.Label,
                        "\" selected in WallSheetingDiagramsPrintSection. Expecting a {0} type, but got a {1}."
                        ),
                    ensureNonNull: true
                    );

                FixedPage page = pageContent.GetPageRoot(false);
                if (page == null)
                    throw new Exception("Internal Error: WallSheetingDiagramDocumentContext could not get FixedPage from template");

                result.Pages.Add(pageContent);
                PageInfo pageInfo = this.GetDefaultPageInfo();
                pageInfo.PageTitle = String.Format("{0} Sheeting", wallSpan.Title);
                pageInfo.SectionPageNumber = pageNumber;
                pageInfo.SectionPageCount = wallSpans.Length;

                PageContext<WallSpan> pageContext = new WallSheetingDiagramsPageContext(wallSpan, page, this, pageInfo);
                pageContext.FillContent();
            }
        }

        #endregion
    }
}
