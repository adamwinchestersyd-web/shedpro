using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using Resolv.Extensions.System;

namespace ForeSite.Presentation.Wizards.SupplierPricingImportWizard
{
    public class SourceSelectViewModel : WizardPageViewModel
    {
        #region Model Property Names

        internal const string PROPNAME_FilePath = "FilePath";

        #endregion


        #region Members

        private string _filePath;

        #endregion // Members


        public SourceSelectViewModel(SupplierPricingImportWizardViewModel wizardViewModel) : base(wizardViewModel)
        {
        }


        public SupplierPricingImportWizardViewModel WizardModel
        {
            get { return Converters.CastTo<SupplierPricingImportWizardViewModel>(this.ModelNative); }
        }



        public string FilePath
        {
            get
            {
                return GetPropertyDisplayValue(_filePath, this.WizardModel.CSVFilePath);
            }
            set
            {
                AssignPropertyValue(PROPNAME_FilePath, value, ref _filePath, this.WizardModel.CSVFilePath);
            }
        }


        public string FileDirectory
        {
            get
            {
                if (!File.Exists(this.FilePath))
                    return "";

                return Path.GetDirectoryName(this.FilePath);
            }
        }



        public override string[] ViewModelPropertyNames
        {
            get { return new [] { PROPNAME_FilePath }; }
        }



        protected override bool DoTryValidatePropertyValue(string propertyName, out bool propertyIsValid)
        {
            switch (propertyName)
            {
                case PROPNAME_FilePath:
                    if (string.IsNullOrEmpty(this.FilePath))
                    {
                        this.ValidationErrors.AddError(
                            propertyName,
                            "ERR.REQUIRED",
                            "Please select a CSV (Comma Separated Values) file containing pricing information"
                        );
                        propertyIsValid = false;
                    }
                    else if (!File.Exists(this.FilePath))
                    {
                        this.ValidationErrors.AddError(
                            propertyName,
                            "ERR.INVALID",
                            "The file does not exist"
                        );
                        propertyIsValid = false;
                    }
                    else
                    {
                        propertyIsValid = true;
                    }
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
                // String properties
                case PROPNAME_FilePath:
                    this.WizardModel.CSVFilePath = this.FilePath;
                    return true;        

                default:
                    return false;
            }
        }

        public override bool UpdateWizardModel()
        {
            // Nothing to do. File path is applied to Wizard Model on property commit (DoTryCommitPropertyValue)
            return true;
        }

        internal override void OnPageEnter()
        {
            base.OnPageEnter();
            this.SetAssistantContent("Select File to Import", "Browse to a CSV (Comma Separated Values) file containing updated pricing information.\r\n\r\n Ensure that the file has column names in the first row, and that - at a minimum - the columns listed to the left are defined in the file.");
        }
    }
}
