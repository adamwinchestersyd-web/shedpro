using System;
using System.IO;
using ForeSite.CMF.Entities.Inventory.SupplierParts;
using ForeSite.CMF.Operations;
using Resolv.CMF;

namespace ForeSite.Presentation.Wizards.SupplierPricingImportWizard
{
    public class SupplierPricingImportWizardViewModel : WizardViewModel
    {
        #region Wizard Step Identifiers

        private const string C_PAGEKEY_SOURCE_SELECT = "SourceSelect";
        private const string C_PAGEKEY_REVIEW = "Review";
        private const string C_PAGEKEY_SUMMARY = "Summary";

        #endregion // Wizard Step Identifiers



        #region Field Declarations

        private SupplierPricingImportOperation _operation;

        #endregion // Field Declarations


        public SupplierPricingImportWizardViewModel(SupplierPartsCatalog catalog) : base(catalog.Environment, String.Format("Update \"{0}\" Pricing", catalog.Title))
        {
            this.Operation = new SupplierPricingImportOperation(catalog);
        }


        public SupplierPartsCatalog Catalog
        {
            get { return this.Operation.Catalog; }
        }

        public string CSVFilePath
        {
            get { return this.Operation.CSVFilePath; }
            set
            {
                if (this.Operation.CSVFilePath == value)
                    return;

                this.Operation = new SupplierPricingImportOperation(this.Catalog);
                this.Operation.CSVFilePath = value;
            }
        }

        public string CSVFileDirectory
        {
            get
            {
                if (!File.Exists(this.CSVFilePath))
                    return "";

                return Path.GetDirectoryName(this.CSVFilePath);
            }
        }


        public String OperationReport
        {
            get
            {
                return (this.Operation != null) 
                    ? this.Operation.GetReport() 
                    : null;
            }
        }


        protected SupplierPricingImportOperation Operation
        {
            get { return this._operation; }
            private set
            {
                if (value == null)
                    throw new ArgumentNullException("Operation", "SupplierPricingImportWizardViewModel.Operation must not be null");

                this._operation = value;
            }
        }



        /// <summary>
        /// Items in the catalog that were found in the CSV and have updated pricing information
        /// </summary>
        public MessageCollection OperationUpdateResults
        {
            get
            {
                return this.Operation.UpdateResults;
            }
        }


        /// <summary>
        /// Items in the CSV which are already up to date (price in CSV matches DB catalogue price)
        /// </summary>
        public MessageCollection OperationNoUpdateResults
        {
            get
            {
                return this.Operation.NoUpdateResults;
            }
        }

        /// <summary>
        /// Items in the catalog that were found in the CSV, but had errors in the pricing information
        /// </summary>
        public MessageCollection OperationErrorResults
        {
            get { return this.Operation.ErrorResults; }
        }


        /// <summary>
        /// Items in the CSV that were not found in the catalog
        /// </summary>
        public MessageCollection OperationNoMatchResults
        {
            get { return this.Operation.NoMatchResults; }
        }

        /// <summary>
        /// Items in the Catalog that were not in the CSV
        /// </summary>
        public MessageCollection OperationMissingResults
        {
            get { return this.Operation.MissingResults; }
        }



        /// <summary>
        /// Items updated using the Apply() step
        /// </summary>
        public MessageCollection OperationUpdatedResults
        {
            get
            {
                return this.Operation.UpdatedResults;
            }
        }






        public override bool DoGetCanFinish()
        {
            if (this.CurrentPageKey != C_PAGEKEY_SUMMARY)
                return false;

            if (!this.CurrentPage.PageViewModel.IsValid)
                return false;

            return true;
        }

        protected override WizardPage DoInitializePage(string key)
        {
            switch (key)
            {
                case C_PAGEKEY_SOURCE_SELECT:
                    return new SourceSelectPage(new SourceSelectViewModel(this), C_PAGEKEY_SOURCE_SELECT, "step 1: select file" );

                case C_PAGEKEY_REVIEW:
                    return new ReviewPage(new ReviewViewModel(this), C_PAGEKEY_REVIEW, "step 2: preview pricing update");

                case C_PAGEKEY_SUMMARY:
                    return new SummaryPage(new SummaryViewModel(this), C_PAGEKEY_SUMMARY, "update complete");

                default:
                    return null;    // This will result in a "not found" exception
            }
        }

        protected override bool DoFinish()
        {
            //Close Wizard
            return true;
        }


        protected override string DoGetPreviousPageKey()
        {
            switch (this.CurrentPageKey)
            {
                case C_PAGEKEY_REVIEW:
                    return C_PAGEKEY_SOURCE_SELECT;

                case C_PAGEKEY_SOURCE_SELECT: // First page, cannot go back
                case C_PAGEKEY_SUMMARY: // Summary page, cannot go back
                    return ""; 

                default:
                    return base.DoGetPreviousPageKey();
            }
        }

        protected override string DoGetNextPageKey()
        {
            switch (this.CurrentPageKey)
            {
                case C_PAGEKEY_SOURCE_SELECT:
                    return C_PAGEKEY_REVIEW;

                case C_PAGEKEY_REVIEW:
                    return C_PAGEKEY_SUMMARY;

                case C_PAGEKEY_SUMMARY:
                    return ""; // End of Wizard

                default:
                    return base.DoGetNextPageKey();
            }
        }

        public override string StartPageKey { get { return C_PAGEKEY_SOURCE_SELECT; } }


        protected override void OnWizardPageChanging(WizardPageChangingArgs e)
        {
            switch (e.PreviousPageKey)
            {
                case C_PAGEKEY_SOURCE_SELECT:
                    if (e.NewPageKey == C_PAGEKEY_REVIEW)
                    {
                        // Advancing to next page
                        this.Operation.Import(forceImport:true);        // Ensure a fresh read of the CSV file is done every time between steps
                    }
                    break;

                case C_PAGEKEY_REVIEW:
                    if (e.NewPageKey == C_PAGEKEY_SUMMARY)
                    {
                        // Advancing to next page: Apply Import
                        this.Operation.Apply(true);
                    }
                    break;
            }

            base.OnWizardPageChanging(e);
        }
    }
}
