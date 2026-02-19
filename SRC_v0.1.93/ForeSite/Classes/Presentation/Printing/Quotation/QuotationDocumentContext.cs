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


namespace ForeSite.Presentation.Printing.Quotation
{
    public class QuotationDocumentContext : BuildingDocumentContext<QuotationPrintSection, QuotationPrintLayout>
    {
        public QuotationDocumentContext(Building model, FixedDocument document, QuotationPrintSection printSection, bool initializeDocumentContext, bool fillDocument)
            : base(model, document, printSection, null, initializeDocumentContext, fillDocument)
        {
        }


        
        public BuildingDesignEnvironment Environment
        {
            get { return _environment; }
            set { this.AssignPropertyValue(EnvironmentPropertyName, value, ref _environment); }
        }
        private BuildingDesignEnvironment _environment;
        public static readonly string EnvironmentPropertyName = "Environment";



        public CMF.Entities.Quotations.Quotation Quotation
        {
            get { return _quotation; }
            set
            {
                this.AssignPropertyValue(QuotationPropertyName, value, ref _quotation);
                this.QuotationDetailsVisibility = (value != null) ? Visibility.Visible : Visibility.Collapsed;
            }
        }
        private CMF.Entities.Quotations.Quotation _quotation;
        public static readonly string QuotationPropertyName = "Quotation";


        public Visibility QuotationDetailsVisibility
        {
            get { return _quotationDetailsVisibility; }
            set { this.AssignPropertyValue(QuotationDetailsVisibilityPropertyName, value, ref _quotationDetailsVisibility); }
        }
        private Visibility _quotationDetailsVisibility;
        public static readonly string QuotationDetailsVisibilityPropertyName = "QuotationDetailsVisibility";


        protected override void OnModelSet(Building model)
        {
            // STEP 1: Perform base functions
                base.OnModelSet(model);

            // STEP 2: Assign quotation
                this.Environment = model.BuildingDesignEnvironment;
                this.Quotation = this.Environment.BuildingDesign.PublishedQuotation;
        }


        #region BuildingDocumentContext Implementation

        protected override string DoGetDefaultPageInfoSectionTitle()
        {
            return (this.Quotation != null) ? "Quotation" : "Specification";
        }

        protected override string DoGetDefaultPageInfoPageTitle(int pageNumber)
        {
            return "";
        }

        #endregion


        #region DocumentContext Implementation

        protected override void DoFillContent()
        {
            // STEP 1: Get references to established properties
                FixedDocument result = this.Document;       // This is now instantiated as a fixed two-page FixedDocument, ready for data binding
                //QuotationPrintLayout layout = this.PrintLayoutNative;

            // STEP 2: Ensure data is ready for binding
                this.Environment.EnsureQuotation(forceRefresh: false);

            // STEP 3: Apply Page Dimensions to resulting document
                result.DocumentPaginator.PageSize = this.PageDimensions;

            // STEP 4: Load single page template and add it to the result document (DISABLED)
                // This code is for variable-length print sections, loading a single page at a time.

                //PageContent pageContent = Resolv.Extensions.System.Converters.CastTo<PageContent>(
                //    source: layout.GetTemplateAs<object>(),
                //    exceptionTemplate: String.Concat(
                //        "Invalid template specified in layout \"",
                //        layout.Label,
                //        "\" selected in QuotationPrintSection. Expecting a {0} type, but got a {1}."
                //        ),
                //    ensureNonNull: true
                //    );

                //FixedPage page = pageContent.GetPageRoot(false);
                //if (page == null)
                //    throw new Exception("Internal Error: QuotationDocumentContext could not get FixedPage from template");

                //result.Pages.Add(pageContent);

            // STEP 5: Initialise (shared) page info
                PageInfo pageInfo = this.GetDefaultPageInfo();
                if (this.Quotation != null)
                {
                    pageInfo.PrintDateIsVisible = (this.Quotation.Date == null);
                }
                else
                {
                    pageInfo.PrintDateIsVisible = true;
                }

            // STEP 6: Apply page data for binding and refresh bindings
                this.DefaultViewInfo = new DrawingInfo(this.BoundBuilding, pageInfo);
                this.SetDocumentPagesProperties();
        }

        public override bool IsPrintSectionRequired
        {
            get { return true; }
        }

        public override bool IsPrintLayoutRequired
        {
            get { return true; }
        }

        protected override void OnInitialize(QuotationPrintSection printSection)
        {
            // Nothing to do
        }

        #endregion
    }
}
