using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Resolv.CMF;
using Resolv.Extensions.System;

namespace ForeSite.Presentation.Wizards.SupplierPricingImportWizard
{
    public class SummaryViewModel : WizardPageViewModel
    {
        #region Model Property Names

        #endregion


        #region Members

        #endregion // Members


        public SummaryViewModel(SupplierPricingImportWizardViewModel wizardViewModel) : base(wizardViewModel)
        {
        }


        public SupplierPricingImportWizardViewModel WizardModel
        {
            get { return Converters.CastTo<SupplierPricingImportWizardViewModel>(this.ModelNative); }
        }



        public string OperationUpdatedResultsLabel
        {
            get
            {
                int count = (this.WizardModel != null && this.WizardModel.OperationUpdatedResults != null)
                    ? this.WizardModel.OperationUpdatedResults.Count
                    : 0;

                return String.Format("Items to be Updated ({0})", count);
            }
        }


        /// <summary>
        /// Items in the catalog that were found in the CSV and have updated pricing information
        /// </summary>
        public MessageCollection OperationUpdatedResults
        {
            get
            {
                return this.WizardModel.OperationUpdatedResults;
            }
        }
        







        public string FilePath
        {
            get { return this.WizardModel.CSVFilePath; }
        }








        private const string PROPNAME_OperationUpdatedResults = "OperationUpdatedResults";
        private const string PROPNAME_OperationUpdatedResultsLabel = "OperationUpdatedResultsLabel";


        public override string[] ViewModelPropertyNames
        {
            get
            {
                return new string[]
                {
                    PROPNAME_OperationUpdatedResults,
                    PROPNAME_OperationUpdatedResultsLabel,
                };
            }
        }





        protected override bool DoTryValidatePropertyValue(string propertyName, out bool propertyIsValid)
        {
            switch (propertyName)
            {
                case PROPNAME_OperationUpdatedResults:
                case PROPNAME_OperationUpdatedResultsLabel:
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
                case PROPNAME_OperationUpdatedResults:
                case PROPNAME_OperationUpdatedResultsLabel:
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
            this.SetAssistantContent("Import Complete", "The actions that were performed are listed to the left.");
            this.RefreshBindings();
        }
    }
}
