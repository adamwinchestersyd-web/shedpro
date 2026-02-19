using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Resolv.CMF;
using Resolv.Extensions.System;

namespace ForeSite.Presentation.Wizards.SupplierPricingImportWizard
{
    public class ReviewViewModel : WizardPageViewModel
    {
        #region Model Property Names

        #endregion


        #region Members

        #endregion // Members


        public ReviewViewModel(SupplierPricingImportWizardViewModel wizardViewModel) 
            : base(wizardViewModel)
        {
        }


        public SupplierPricingImportWizardViewModel WizardModel
        {
            get { return Converters.CastTo<SupplierPricingImportWizardViewModel>(this.ModelNative); }
        }



        public string OperationUpdateResultsLabel
        {
            get
            {
                int count = (this.WizardModel != null && this.WizardModel.OperationUpdateResults != null)
                    ? this.WizardModel.OperationUpdateResults.Count
                    : 0;

                return String.Format("Items to be Updated ({0})", count);
            }
        }


        /// <summary>
        /// Items in the catalog that were found in the CSV and have updated pricing information
        /// </summary>
        public MessageCollection OperationUpdateResults
        {
            get
            {
                return this.WizardModel.OperationUpdateResults;
            }
        }

        public string OperationNoUpdateResultsLabel
        {
            get
            {
                int count = (this.WizardModel != null && this.WizardModel.OperationNoUpdateResults != null)
                    ? this.WizardModel.OperationNoUpdateResults.Count
                    : 0;

                return String.Format("Items to be Skipped ({0})", count);
            }
        }


        /// <summary>
        /// Items in the catalog that were found in the CSV and have updated pricing information
        /// </summary>
        public MessageCollection OperationNoUpdateResults
        {
            get
            {
                return this.WizardModel.OperationNoUpdateResults;
            }
        }


        public string OperationErrorResultsLabel
        {
            get
            {
                int count = (this.WizardModel != null && this.WizardModel.OperationErrorResults != null)
                    ? this.WizardModel.OperationErrorResults.Count
                    : 0;

                return String.Format("Errors ({0})", count);
            }
        }

        /// <summary>
        /// Items in the catalog that were found in the CSV, but had errors in the pricing information
        /// </summary>
        public MessageCollection OperationErrorResults
        {
            get
            {
                return this.WizardModel.OperationErrorResults;
            }
        }



        public string OperationNoMatchResultsLabel
        {
            get
            {
                int count = (this.WizardModel != null && this.WizardModel.OperationNoMatchResults != null)
                    ? this.WizardModel.OperationNoMatchResults.Count
                    : 0;

                return String.Format("Not in Catalogue ({0})", count);
            }
        }

        /// <summary>
        /// Items in the CSV that were not found in the catalog
        /// </summary>
        public MessageCollection OperationNoMatchResults
        {
            get
            {
                return this.WizardModel.OperationNoMatchResults;
            }
        }


        public string OperationMissingResultsLabel
        {
            get
            {
                int count = (this.WizardModel != null && this.WizardModel.OperationMissingResults != null)
                    ? this.WizardModel.OperationMissingResults.Count
                    : 0;

                return String.Format("Items without Updates ({0})", count);
            }
        }

        /// <summary>
        /// Items in the Catalog that were not in the CSV
        /// </summary>
        public MessageCollection OperationMissingResults
        {
            get
            {
                return this.WizardModel.OperationMissingResults;
            }
        }



        public string OperationReport
        {
            get
            {
                return (this.WizardModel != null) 
                    ? this.WizardModel.OperationReport 
                    : null;
            }
        }



        public string FilePath
        {
            get { return this.WizardModel.CSVFilePath; }
        }






        public override string[] ViewModelPropertyNames
        {
            get
            {
                return new string[]
                {
                    PROPNAME_OperationUpdateResults,
                    PROPNAME_OperationNoUpdateResults,
                    PROPNAME_OperationErrorResults,
                    PROPNAME_OperationNoMatchResults,
                    PROPNAME_OperationMissingResults,
                    PROPNAME_OperationUpdateResultsLabel,
                    PROPNAME_OperationNoUpdateResultsLabel,
                    PROPNAME_OperationErrorResultsLabel,
                    PROPNAME_OperationNoMatchResultsLabel,
                    PROPNAME_OperationMissingResultsLabel
                };
            }
        }

        private const string PROPNAME_OperationUpdateResults = "OperationUpdateResults";
        private const string PROPNAME_OperationNoUpdateResults = "OperationNoUpdateResults";
        private const string PROPNAME_OperationErrorResults = "OperationErrorResults";
        private const string PROPNAME_OperationNoMatchResults = "OperationNoMatchResults";
        private const string PROPNAME_OperationMissingResults = "OperationMissingResults";
        private const string PROPNAME_OperationUpdateResultsLabel = "OperationUpdateResultsLabel";
        private const string PROPNAME_OperationNoUpdateResultsLabel = "OperationNoUpdateResultsLabel";
        private const string PROPNAME_OperationErrorResultsLabel = "OperationErrorResultsLabel";
        private const string PROPNAME_OperationNoMatchResultsLabel = "OperationNoMatchResultsLabel";
        private const string PROPNAME_OperationMissingResultsLabel = "OperationMissingResultsLabel";



        protected override bool DoTryValidatePropertyValue(string propertyName, out bool propertyIsValid)
        {
            switch (propertyName)
            {
                case PROPNAME_OperationUpdateResults:
                case PROPNAME_OperationNoUpdateResults:
                case PROPNAME_OperationErrorResults:
                case PROPNAME_OperationNoMatchResults:
                case PROPNAME_OperationMissingResults:
                case PROPNAME_OperationUpdateResultsLabel:
                case PROPNAME_OperationNoUpdateResultsLabel:
                case PROPNAME_OperationErrorResultsLabel:
                case PROPNAME_OperationNoMatchResultsLabel:
                case PROPNAME_OperationMissingResultsLabel:
                    propertyIsValid = true;
                    return true;

                default:
                    propertyIsValid = false;
                    return false;
            }
        }

        protected override bool DoTryCommitPropertyValue(string propertyName)
        {
            switch (propertyName)
            {
                case PROPNAME_OperationUpdateResults:
                case PROPNAME_OperationNoUpdateResults:
                case PROPNAME_OperationErrorResults:
                case PROPNAME_OperationNoMatchResults:
                case PROPNAME_OperationMissingResults:
                case PROPNAME_OperationUpdateResultsLabel:
                case PROPNAME_OperationNoUpdateResultsLabel:
                case PROPNAME_OperationErrorResultsLabel:
                case PROPNAME_OperationNoMatchResultsLabel:
                case PROPNAME_OperationMissingResultsLabel:
                    return true;

                default:
                    return false;
            }
        }

        public override bool UpdateWizardModel()
        {
            return true;
        }

        internal override void OnPageEnter()
        {
            base.OnPageEnter();
            this.SetAssistantContent("Preview Import", "The information at left shows what will be updated when you click \"next\".\r\n\r\n If the results are not what you expect, edit the CSV file and return to the previous step to re-import the CSV pricing");
            this.RefreshBindings();
        }
    }
}
