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

namespace ForeSite.Presentation.Wizards.ProjectWizard
{
    public class BuildingDetailsViewModel : ForeSite.Presentation.Wizards.Common.BuildingDetailsViewModel
    {        

        public BuildingDetailsViewModel(ProjectWizardViewModel wizardViewModel)
            : base(wizardViewModel)
        {
        }        

        public ProjectWizardViewModel ProjectWizardViewModel
        {
            get { return this.Model as ProjectWizardViewModel; }
        }


        public override Project Project
        {
            get { return this.ProjectWizardViewModel.Project; }
        }
    }
}