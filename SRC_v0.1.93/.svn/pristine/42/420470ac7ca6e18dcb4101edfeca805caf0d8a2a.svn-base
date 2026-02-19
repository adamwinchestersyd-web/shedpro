using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using ForeSite.Designer;
using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.Dimensioning;
using ForeSite.Designer.Drawing;

namespace ForeSite.Presentation.Printing.RoofDiagrams
{
    public class RoofDiagramsDocumentContext : BuildingDocumentContext<RoofDiagramsPrintSection, RoofDiagramsPrintLayout>
    {
        public RoofDiagramsDocumentContext(Building model, FixedDocument document, RoofDiagramsPrintSection printSection, bool initializeDocumentContext, bool fillDocument)
            : base(model, document, printSection, null, initializeDocumentContext, fillDocument)
        {
        }


        #region DocumentContext Implementation

        protected override void DoFillContent()
        {
            FixedDocument result = this.Document;
            RoofDiagramsPrintLayout layout = this.PrintLayoutNative;

            result.DocumentPaginator.PageSize = this.PageDimensions;

            var wallSpans = this.ModelNative.WallSpans.ToArray<WallSpan>();
            int pageNumber = 0;


            Building building = this.BoundEnvironment.Building;
            if (building == null || !building.IsRenderable)
            {
                return;
            }

            foreach (RoofPlaneId roofPlaneId in new RoofPlaneId[] {RoofPlaneId.RearAwning, RoofPlaneId.RearMain, RoofPlaneId.FrontMain, RoofPlaneId.FrontAwning})
            {
                if (!building.GetRoofPlaneIdIsValid(roofPlaneId))
                {
                    continue;
                }


                pageNumber++;
                PageContent pageContent = Resolv.Extensions.System.Converters.CastTo<PageContent>(
                    source: layout.GetTemplateAs<object>(),
                    exceptionTemplate: String.Concat(
                        "Invalid template specified in layout \"",
                        layout.Label,
                        "\" selected in WallFramingDiagramsPrintSection. Expecting a {0} type, but got a {1}."
                        ),
                    ensureNonNull: true
                    );

                FixedPage page = pageContent.GetPageRoot(false);
                if (page == null)
                    throw new Exception("Internal Error: WallFramingDiagramsDocumentContext could not get FixedPage from template");

                result.Pages.Add(pageContent);

                PageInfo pageInfo = this.GetDefaultPageInfo();
                pageInfo.PageTitle = String.Format("{0} Framing: As Supplied", roofPlaneId.ToDescription());
                pageInfo.SectionPageNumber = pageNumber;
                pageInfo.SectionPageCount = wallSpans.Length;

                RoofDiagramsPageContext pageContext = new RoofDiagramsPageContext(building, page, this, pageInfo, roofPlaneId);
                pageContext.FillContent();
            }
        }


        private void DoFillContent_SinglePage()
        {
            var result = this.Document;
            var layout = this.PrintLayoutNative;

            result.DocumentPaginator.PageSize = this.PageDimensions;


            PageContent pageContent = Resolv.Extensions.System.Converters.CastTo<PageContent>(
                source: layout.GetTemplateAs<object>(),
                exceptionTemplate: String.Concat(
                    "Invalid template specified in layout \"",
                    layout.Label,
                    "\" selected in RoofDiagramsPrintSection. Expecting a {0} type, but got a {1}."
                    ),
                ensureNonNull: true
                );

            FixedPage page = pageContent.GetPageRoot(false);
            if (page == null)
                throw new Exception("Internal Error: RoofDiagramsDocumentContext could not get FixedPage from template");

            result.Pages.Add(pageContent);

            PageInfo pageInfo = this.GetDefaultPageInfo();
            pageInfo.SectionPageCount = result.Pages.Count;

            PageContext<Building> pageContext = new RoofDiagramsPageContext(this.BoundBuilding, page, this, pageInfo);
            pageContext.FillContent();
        }



        protected override string DoGetDefaultPageInfoSectionTitle()
        {
            return "Roof Framing Layout";
        }

        protected override string DoGetDefaultPageInfoPageTitle(int pageNumber)
        {
            return "Roof Framing Layout";
        }


        public override bool IsPrintSectionRequired
        {
            get { return true; }
        }

        public override bool IsPrintLayoutRequired
        {
            get { return true; }
        }

        protected override void OnInitialize(RoofDiagramsPrintSection printSection)
        {
            // Nothing to do
        }

        #endregion
    }
}
