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
using Resolv.Extensions.System;

namespace ForeSite.Presentation.Printing.WallDiagrams.WallFramingDiagrams
{
    /// <summary>
    /// DocumentContext for generation / data binding of a set of Wall Sheeting 
    /// diagrams. This class works in conjunction with WallFramingDiagramsPageContext
    /// </summary>
    public class WallFramingDiagramsDocumentContext : WallDiagramsDocumentContext
    {
        #region Constructors

        public WallFramingDiagramsDocumentContext(Building model, FixedDocument document, WallFramingDiagramsPrintSection printSection, bool initializeDocumentContext, bool fillDocument) 
            : base(model, document, printSection, initializeDocumentContext, fillDocument)
        {
        }

        #endregion // Constructors


        #region Options

        /// <summary>
        /// Gets or sets the type of geometry (as constructed, or as supplied) shown in the diagrams
        /// </summary>
        public GeometryType GeometryType
        {
            get { return _geometryType; }
            set { AssignPropertyValue(GeometryTypePropertyName, value, ref _geometryType); }
        }
        private GeometryType _geometryType;
        public static readonly string GeometryTypePropertyName = "GeometryType";

        #endregion // Options


        #region BuildingDocumentContext Implementation

        protected override string DoGetDefaultPageInfoSectionTitle()
        {
            return "Wall Framing Layout";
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
                        "\" selected in WallFramingDiagramsPrintSection. Expecting a {0} type, but got a {1}."
                        ),
                    ensureNonNull: true
                    );

                FixedPage page = pageContent.GetPageRoot(false);
                if (page == null)
                    throw new Exception("Internal Error: WallFramingDiagramsDocumentContext could not get FixedPage from template");

                result.Pages.Add(pageContent);

                string geometryTypeLabel = this.GeometryType.ToStringDescription();
                PageInfo pageInfo = this.GetDefaultPageInfo();
                pageInfo.PageTitle = String.Format("{0} Framing: {1}", wallSpan.Title, geometryTypeLabel);
                pageInfo.SectionPageNumber = pageNumber;
                pageInfo.SectionPageCount = wallSpans.Length;

                PageContext<WallSpan> pageContext = new WallFramingDiagramsPageContext(wallSpan, page, this, pageInfo);
                pageContext.FillContent();
            }
        }

        #endregion
    }
}
