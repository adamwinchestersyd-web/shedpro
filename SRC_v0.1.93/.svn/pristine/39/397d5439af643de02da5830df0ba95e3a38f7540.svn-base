using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using Resolv.CMF.Commanding;
using ForeSite.CMF.Entities;
using ForeSite.CMF.Entities.Projects;
using ForeSite.Designer;
using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.Commanding;
using ForeSite.Designer.BuildingValidation;
using ForeSite.Presentation.Wizards.Common;

namespace ForeSite.Presentation.Wizards.BuildingWizard
{
    public class BuildingDetailsViewModel : ForeSite.Presentation.Wizards.Common.BuildingDetailsViewModel
    {        

        public BuildingDetailsViewModel(BuildingWizardViewModel wizardViewModel)
            : base(wizardViewModel)
        {
        }

        public BuildingWizardViewModel ProjectWizardViewModel
        {
            get { return this.Model as BuildingWizardViewModel; }
        }

        public override Project Project
        {
            get { return this.ProjectWizardViewModel.Project; }
        }
    }
}