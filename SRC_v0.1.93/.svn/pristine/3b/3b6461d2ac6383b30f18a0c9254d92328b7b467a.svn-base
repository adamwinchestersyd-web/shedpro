using System;
using System.Collections.Generic;
using System.Linq;
using System.Printing;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using ForeSite.CMF.Entities.Quotations;
using ForeSite.Designer.BuildingModel;
using ForeSite.Presentation.Printing;
using ForeSite.Presentation.Printing.Quotation;
using Resolv.CMF.UI.WPF;

namespace ForeSite.Presentation.Controls.EntityEditors
{
    /// <summary>
    /// Interaction logic for QuotationViewer.xaml
    /// </summary>
    public partial class QuotationViewer : EntityEditorBase
    {
        public QuotationViewer()
        {
            this.InitializeComponent();
            this.Refresh();
        }


        protected override void OnEntityEditorTargetChanged(EventArgs e)
        {
            this.Refresh();

            // Raise event
            base.OnEntityEditorTargetChanged(e);
        }

        public BuildingDesignEnvironment BuildingEnvironment
        {
            get { return Resolv.Extensions.System.Converters.CastTo<BuildingDesignEnvironment>(this.Environment, false); }
        }


        public Building EntityEditorTargetBuilding
        {
            get
            {
                if (this.EntityEditorTargetQuotation == null)
                    return null;

                if (this.EntityEditorTargetQuotation.Subject == null)
                    return null;

                return this.EntityEditorTargetQuotation.Subject.Building;
            }
        }

        public Quotation EntityEditorTargetQuotation
        {
            get { return Resolv.Extensions.System.Converters.CastTo<Quotation>(this.EntityEditorTargetEntity, false); }
            set { this.EntityEditorTargetEntity = value; }
        }


        public void Refresh()
        {
            Building building = this.EntityEditorTargetBuilding;
            Quotation quotation = this.EntityEditorTargetQuotation;

            if (building != null && quotation != null)
            {
                FixedDocument printDocument = new FixedDocument();
                BuildingPrintBatch printBatch = new BuildingPrintBatch(this.EntityEditorTargetBuilding);
                QuotationPrintSection printSection = new QuotationPrintSection(printBatch, this.EntityEditorTargetBuilding);
                printSection.PageMediaSize = new PageMediaSize(PageMediaSizeName.ISOA4);
                printSection.PageOrientation = PageOrientation.Portrait;

                QuotationDocumentContext context = new QuotationDocumentContext(this.EntityEditorTargetBuilding, printDocument, printSection, true, false);
                this.ctlDesignSummary.DataContext = context.DefaultViewInfo;
                this.ctlQuoteDetail.DataContext = context;

                this.ctlDesignSummary.Visibility = Visibility.Visible;
                this.ctlQuoteDetail.Visibility = Visibility.Visible;
                this.ctlSeparator.Visibility = Visibility.Visible;

                //// STEP 1: Initialise default page info
                //    PageInfo result = new PageInfo()
                //    {
                //        SectionTitle = "Quotation",
                //        PageTitle = "Quotation",
                //        SectionPageNumber = 1,
                //        SectionPageCount = 1,

                //    };

                //// STEP 2: Apply contract information if applicable
                //    if (quotation != null)
                //    {
                //        result.PublishedDate = quotation.Date;
                //        result.ValidityDate = quotation.ExpiryDate;
                //        result.ContractNumber = quotation.ContractNumber;
                //    }
                //    else
                //    {
                //        result.PrintDateIsVisible = true;
                //        result.PublishedDate = null;
                //        result.ValidityDate = null;
                //    }


            }
            else
            {
                this.ctlDesignSummary.DataContext = null;
                this.ctlDesignSummary.Visibility = Visibility.Collapsed;
                
                this.ctlQuoteDetail.DataContext = null;
                this.ctlQuoteDetail.Visibility = Visibility.Collapsed;

                this.ctlSeparator.Visibility = Visibility.Collapsed;
            }
        }


    }
}
