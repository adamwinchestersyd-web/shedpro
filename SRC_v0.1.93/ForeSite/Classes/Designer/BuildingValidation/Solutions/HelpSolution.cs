using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;


using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.Tools;
using Resolv.CMF;
using Resolv.CMF.Commanding;
using System.Windows;
using Window = System.Windows.Window;


namespace ForeSite.Designer.BuildingValidation.Solutions
{

    /// <summary>
    /// Displays the specified title and text in a pop up help window
    /// </summary>
    public sealed class HelpSolution : Solution
    {
        #region Constructors

        public HelpSolution(ValidationMessage message, string label, string description, string helpTitle, string helpText, Window ownerWindow = null) 
            : base(message, label, description)
        {
            this.HelpTitle = helpTitle;
            this.HelpText = helpText;

            this.OwnerWindow = ownerWindow;
        }


        #endregion // Constructors


        public string HelpTitle { get; set; }
        public string HelpText { get; set; }

        public Window OwnerWindow { get; set; }


        protected override bool PerformSolution()
        {
            if (string.IsNullOrEmpty(this.HelpText))
            {
                return false;
            }

            Window ownerWindow = this.OwnerWindow ?? Application.Current.MainWindow;

            if (ownerWindow != null)
            {
                MessageBox.Show(ownerWindow, this.HelpText, this.HelpTitle, MessageBoxButton.OK, MessageBoxImage.Information, MessageBoxResult.OK);
            }
            else
            {
                MessageBox.Show(this.HelpText, this.HelpTitle, MessageBoxButton.OK, MessageBoxImage.Information, MessageBoxResult.OK);
            }

            return true;
        }

    }
}
