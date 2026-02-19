using System.Windows;

namespace ForeSite.Presentation.Printing.Quotation
{
    public sealed class DefaultLayout : QuotationPrintLayout
    {
        public DefaultLayout()
        {

        }

        #region Overrides of PrintLayout

        public override string Label
        {
            get { return "Standard Quotation"; }
        }

        public override string Description
        {
            get { return "Standard quotation layout, suited to portrait orientation paper."; }
        }

        public override string TemplateUri
        {
            get { return "/Resources/Printing/Layout_Quotation.xaml"; }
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
                //return new Size() { Width = 1122.0, Height = 1587.0 }; //A3
                return new Size() {Width = 793.5, Height = 1122.0}; // A4
            }
        }

        public override Size? MaxPaperSize
        {
            get { return null; }
        }

        public override LayoutPageOrientation PageOrientationsAllowed
        {
            get { return LayoutPageOrientation.Portrait | LayoutPageOrientation.Landscape; }
        }

        #endregion
    }
}
