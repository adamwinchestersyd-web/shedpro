using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;

namespace ForeSite.Presentation.Printing.WallDiagrams
{
    public sealed class DefaultLayout : WallDiagramsPrintLayout
    {
        public DefaultLayout()
        {

        }

        #region Overrides of PrintLayout

        public override string Label
        {
            get { return "Separate Pages"; }
        }

        public override string Description
        {
            get { return "One Wall Per Page"; }
        }

        public override string TemplateUri
        {
            get { return "/Resources/Printing/Layout_WallDiagram.xaml"; }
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
