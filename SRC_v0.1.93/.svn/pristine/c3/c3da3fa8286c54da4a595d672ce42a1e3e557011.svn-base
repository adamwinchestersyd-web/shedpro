using System;
using System.Collections.Generic;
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
using ForeSite.CMF.Entities.Inventory.SupplierParts;
using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.Tools;
using Resolv.CMF;
using Resolv.CMF.Commanding;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;

namespace ForeSite.Presentation.Controls.AssistantOptions
{
    /// <summary>
    /// Interaction logic for WindowAddOptions.xaml
    /// </summary>
    public partial class FloorSectionOptions : ToolOptions
    {
        #region Constructors

        public FloorSectionOptions(FloorSectionPointerTool tool) 
            : base(tool)
        {
            InitializeComponent();
        }

        public FloorSectionOptions()
            : base()
        {
            InitializeComponent();
        }

        #endregion // Constructors



        #region Public Properties

        #endregion // Public Properties


        protected override Resolv.WPF.MVVM.ViewModel<Tool> GetNewViewModel(Tool tool)
        {
            var floorPointerTool = Resolv.Extensions.System.Converters.CastTo<FloorSectionPointerTool>(tool);
            return floorPointerTool.FloorSectionOptionsViewModel;
        }

        private void OnApplyClick(object sender, RoutedEventArgs e)
        {
            var pointerTool = this.Tool as FloorSectionPointerTool;
            if (pointerTool == null)
            {
                MessageBox.Show("Error: Could not get a reference to the FloorSectionPointerTool", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var viewModel = this.ViewModel as FloorSectionOptionsViewModel;
            if (viewModel == null)
            {
                MessageBox.Show("Error: Could not get a reference to the FloorSectionPointerTool's FloorSectionOptionsViewModel", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;                
            }

            var sequence = new SequenceCommand("Edit Floors", "Change floor type and/or step down", this.Tool.Environment, true);
            
            foreach (var item in pointerTool.Selection)
            {
                var floor = item as FloorSection;
                if (floor == null)
                    continue;

                var definitionSetCommand = new CMFSimplePropertySetCommand("Set floor definition", "", floor, FloorSection.EntityType.PROPNAME_Definition, viewModel.FloorDefinition, PropertySetArgs.UserSpecifiedValue);
                sequence.AddCommand(definitionSetCommand);

                var stepDownSetCommand = new CMFSimplePropertySetCommand("Set floor step-down", "", floor, FloorSection.EntityType.PROPNAME_TopYOffset, viewModel.StepDown, PropertySetArgs.UserSpecifiedValue);
                sequence.AddCommand(stepDownSetCommand);
            }

            if (sequence.CommandsCount > 0)
            {
                sequence.Execute();
            }
        }

    }
}
