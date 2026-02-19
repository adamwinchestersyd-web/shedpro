using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Resources;
using ForeSite.CMF.AccessControl;
using ForeSite.CMF.Entities.Projects;
using ForeSite.Designer;
using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.Dimensioning;
using ForeSite.Designer.Drawing;

namespace ForeSite.Presentation.Printing.Quotation
{
    public sealed class QuotationPrintSection : PrintSection
    {

        #region Constructors

        public QuotationPrintSection(PrintBatch parentBatch, Building model) 
            : base(parentBatch, model)
        {
        }

        #endregion // Constructors


        #region PrintSection Implementation

        public override string DefaultTitle
        {
            get { return "Quotation"; }
        }

        /// <summary>
        /// CLR Type from which layout templates for this section will be taken
        /// </summary>
        public override Type LayoutType
        {
            get { return typeof(QuotationPrintLayout); }
        }

        /// <summary>
        /// Minimum number of layouts that must be detected for the section to 
        /// be available to print. This would generally be zero, or one.
        /// </summary>
        public override int MinimumLayouts
        {
            get { return 1; }
        }

        /// <summary>
        /// Full path to base registry key for print section options
        /// </summary>
        protected override string OptionsBaseRegistrySubKeyName
        {
            get { return "Quotation"; }
        }

        protected override FixedDocument DoGetOutputDocument(object template)
        {
            // 1b) Get new instance of template to use as the basis for the new output document
                var outputDocument = Resolv.Extensions.System.Converters.CastTo<FixedDocument>(
                    template,
                    exceptionTemplate: "Invalid template specified in Quotatiuon layout. Expecting a {0} type, but got a {1}.",
                    ensureNonNull: true
                );

            // STEP 1: Create Output Document Context and initiate processing
                QuotationDocumentContext documentContext = new QuotationDocumentContext(
                    this.Building,
                    outputDocument, 
                    this, 
                    initializeDocumentContext: true, 
                    fillDocument: true
                );

            // RETURN: FixedDocument
                return documentContext.Document;
        }

        #endregion // PrintSection Implementation


        #region Options
        #endregion // Options


        protected override void OnModelSet(object model)
        {
            // STEP 1: Perform base actions
                base.OnModelSet(model);

            // STEP 2: Validate Model
                var building = this.Building;
        }

        public Building Building
        {
            get
            {
                return Resolv.Extensions.System.Converters.CastTo<Building>(
                    this.Model,
                    exceptionTemplate: "Invalid Model/Building in BuildingDrawingsPrintSection. Expecting a {0} type, but got a {1}.",
                    ensureNonNull: true
                );
            }
        }
    }
}
