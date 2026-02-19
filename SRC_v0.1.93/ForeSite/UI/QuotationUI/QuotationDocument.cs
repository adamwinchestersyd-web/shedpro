using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ForeSite.CMF.Entities.Quotations;
using ForeSite.Presentation.Controls.EntityEditors;
using System.Windows.Controls;

namespace ForeSite.UI.QuotationUI
{
    public sealed class QuotationDocument : Document
    {
        #region Constructors

        public QuotationDocument(Quotation quotation)
            : base()
        {
            this.Quotation = quotation;

            QuotationViewer quotationViewer = new QuotationViewer();
            this.Viewer = quotationViewer;
            quotationViewer.EntityEditorTargetQuotation = quotation;

            ToolBar = (ToolBar)App.Current.Resources["ContextToolBar_Entity"];
        }

        #endregion // Constructors


        #region Public Properties

        public Quotation Quotation { get; private set; }

        public override bool IsSynchronized
        {
            get { return true; }
            protected set {
                // do nothing 
            }
        }


        public override string Title
        {
            get
            {
                if (this.Quotation == null)
                {
                    return "Empty Quotation";
                }

                string buildingTitle = (this.Quotation.Subject != null) ? this.Quotation.Subject.Title : "(Nothing)";

                return String.Format("Quotation {0} for {1}", this.Quotation.ContractNumber, buildingTitle);
            }
            set
            {
                base.Title = value;
            }
        }

        #endregion


        #region Public Methods

        protected override void DoSave()
        {
            // Do Nothing
        }

        #endregion // Public Methods


        #region IPanelsSource Members

        public override object GetPanelControl(string id)
        {
            switch (id.ToLower())
            {
                case "assistant":
                    return null;

                default:
                    throw new ArgumentException("Invalid Panel ID specified. Cannot get Panel Visibility");
            }
        }

        public override PanelVisibility GetPanelVisibility(string id)
        {
            switch (id.ToLower())
            {
                case "assistant":
                    return PanelVisibility.Visible;

                default:
                    throw new ArgumentException("Invalid Panel ID specified. Cannot get Panel Visibility");
            }
        }

        public override void SetPanelVisibility(string id, PanelVisibility visibility)
        {
            switch (id.ToLower())
            {
                case "assistant":
                    break;

                default:
                    throw new ArgumentException("Invalid Panel ID specified. Cannot get Panel Visibility");
            }
        }

        #endregion


    }
}
