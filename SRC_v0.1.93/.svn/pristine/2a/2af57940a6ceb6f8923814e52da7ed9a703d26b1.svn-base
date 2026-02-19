using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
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
using ForeSite.Designer.BuildingValidation;

using Resolv.CMF;
using Resolv.CMF.Entities;


namespace ForeSite.Presentation.Controls.UI
{
    public partial class ErrorsPanel : UserControl
    {
        private int _errorCount = 0;
        private int _warningCount = 0;
        private ValidationMessageCollection _messages;


        public ErrorsPanel()
        {
            InitializeComponent();
        }


        public int ErrorCount
        {
            get { return _errorCount; }
        }

        public int WarningCount
        {
            get { return _warningCount; }
        }

        public int MessageCount
        {
            get { return _errorCount + _warningCount; }
        }




        public void OnValidationUpdated(Validator sender, ValidationUpdatedArgs e)
        {
            _messages = e.Messages;
            Refresh();
        }



        public void Refresh()
        {
            //STEP 1: Clear all children
                this.errorsForm.Children.Clear();

            // STEP 2: Create a child element for each error
                int errorCount = 0;
                int warningCount = 0;
                foreach (ValidationMessage message in _messages)
                {
                    if ((message != null) && (message.Environment != null) && (message.Environment.Building != null))
                    {
                        if (!message.Environment.Building.ValidationMessagesDismissed.ContainsKey(message.Name))
                        {
                            ErrorContentControl control = new ErrorContentControl();

                            if (message.Type == ValidationMessageType.Error)
                                errorCount++;
                            else
                                warningCount++;

                            control.ValidationMessage = message;
                            control.ParentErrorsPanel = this;

                            this.errorsForm.Children.Add(control);
                        }
                    }
                }

            // STEP 3: Display status message at bottom of control
                if ((errorCount == 0) && (warningCount == 0))
                {
                    txtSummary.Text = "Design is Valid";
                }
                else
                {
                    string warningSummary = (warningCount > 0) ? String.Format("{0} Warnings", warningCount) : "";
                    string errorSummary = (errorCount > 0) ? String.Format("{0} Errors", errorCount) : "";


                    txtSummary.Text = String.Concat(
                        errorSummary,
                        (((warningCount > 0) && (errorCount > 0)) ? ", " : ""),
                        warningSummary
                    );
                }

            // STEP 4: Record total number of errors and warnings
                _errorCount = errorCount;
                _warningCount = warningCount;
        }

        
    }
}
