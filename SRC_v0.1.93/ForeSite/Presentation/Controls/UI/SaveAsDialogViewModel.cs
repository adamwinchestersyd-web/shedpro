using System;
using System.ComponentModel;
using System.Diagnostics;
using ForeSite.CMF.Entities;
using ForeSite.Designer.BuildingModel;
using ForeSite.Presentation.Wizards.Common;
using Resolv.CMF;
using Resolv.CMF.Entities.Contact;
using Resolv.CMF.UI.WPF;

namespace ForeSite.Presentation.Controls.UI
{
    public class SaveAsDialogViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        #region Constructors

        public SaveAsDialogViewModel(string suggestedName, string prompt)
        {
            this.NewName = suggestedName;
            this.Prompt = prompt;
        }

        #endregion // Constructors



        #region Public Properties

        public string NewName { get; set; }
        public string Description { get; set; }
        public string Prompt { get; set; }

        #endregion // Public Properties
    }

}
