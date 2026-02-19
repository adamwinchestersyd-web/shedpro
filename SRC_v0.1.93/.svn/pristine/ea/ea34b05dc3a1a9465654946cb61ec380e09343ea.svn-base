using System;
using System.ComponentModel;
using System.Collections.Generic;
using System.Globalization;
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
using System.Windows.Threading;

using ForeSite.Designer.Tools;
using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.Commanding;
using ForeSite.Designer.Drawing;
using ForeSite.Designer.BuildingValidation;
using ForeSite.Designer.BuildingValidation.Solutions;

using Resolv.CMF;
using Resolv.CMF.Commanding;

namespace ForeSite.Presentation.Controls.AssistantOptions
{
    /// <summary>
    /// Interaction logic for AdditionalBaysRequiredOptions.xaml
    /// </summary>
    public partial class AdditionalBaysRequiredOptions : UserControl
    {
        Tool _tool;
        GridDimension _bldLengthDim;
        double _windCodeConformingBldLength;
        int _numOpenBays;   //Number of non-explicitly-locked bays. ie this number may contain implicitly locked bays.

        private Solution _undoLengthIncreaseSolution;
        private Solution _makeSmallerIncreaseSolution;



        #region Constructors
        
        public AdditionalBaysRequiredOptions(Tool tool, GridDimension bldLengthDim, double windCodeConformingBldLength, int numOpenBays)
            : this()
        {
            Tool = tool;
            _bldLengthDim = bldLengthDim;
            _windCodeConformingBldLength = windCodeConformingBldLength;
            _numOpenBays = numOpenBays;

            generateSolutions();

            if (UndoLengthIncreaseSolution != null)
                undoLengthIncreaseLink.DataContext = UndoLengthIncreaseSolution;
            if (MakeSmallerIncreaseSolution != null)
                makeSmallerIncreaseLink.DataContext = MakeSmallerIncreaseSolution;

        }

        public AdditionalBaysRequiredOptions()
        {
            InitializeComponent();
        }

        #endregion



        #region Properties

        public Tool Tool
        {
            get { return _tool; }
            set
            {
                _tool = value;
                this.DataContext = _tool;
            }
        }

        public BuildingDesignEnvironment Environment
        {
            get { return (this._tool != null) ? this._tool.Environment as BuildingDesignEnvironment : null; }
        }

        public Solution UndoLengthIncreaseSolution
        {
            get { return _undoLengthIncreaseSolution; }
        }

        public Solution MakeSmallerIncreaseSolution
        {
            get { return _makeSmallerIncreaseSolution; }
        }

        #endregion


        //This same method is now being used by at least 2 controls, it should be moved to a base class - but how do we
        //parse ref to _tool?
        private void Hyperlink_RequestNavigate(object sender, RequestNavigateEventArgs e)
        {

            Hyperlink clickedLink = e.Source as Hyperlink;
            Solution solution = (clickedLink != null) ? clickedLink.Tag as Solution : null;
            if (solution == null)
            {
                MessageBox.Show("Could not launch solution. Unable to get reference to clicked solution", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            //Reset to default assistant option, this is done BEFORE performing the solution, because the solution may cause errors.
            _tool.ResetDefaultAssistantContent();

            // Activate the solution
            solution.Perform();

            _tool.OnToolFinished();
        }

        private void generateSolutions()
        {
            _undoLengthIncreaseSolution = new UndoSolution(_tool.Environment, "Cancel the length increase", "");

            string bayStr = _numOpenBays > 1 ? " open bays" : " open bay";
            string desc;

            if (!_bldLengthDim.IsDimensionLockedImplicitly)
            {
                shrinkBldSolution.Visibility = System.Windows.Visibility.Visible;
                desc = "A shed with the current open bay configuration (" + _numOpenBays + bayStr + ") may have a maximum length of " + _windCodeConformingBldLength + "mm.\n\n" +
                          "Click this option to set the shed to this length. You may need to unlock other, non wind code conforming bays to ensure the entire shed conform to regulations.";

                Command command = new GridDimensionLengthSetCommand(
                        "Set building length to a safe value comforming to wind code",
                        "",
                        _bldLengthDim,
                        _windCodeConformingBldLength,
                        true,
                        PropertySetArgs.UserSpecifiedValue,
                        this.Environment,
                        true
                    );

                command.ExecuteInBatch = true;
                _makeSmallerIncreaseSolution = new CommandSolution(_tool.Environment, "Make a smaller increase", desc, command);
            }
            else
            {
                shrinkBldSolution.Visibility = System.Windows.Visibility.Collapsed;

                string numStr = _numOpenBays > 0 ?
                    "A shed with the current configuration (" + _numOpenBays + bayStr + ") may have a maximum length of " + _windCodeConformingBldLength + "mm.\n\n" : "";
                desc = "Set building length to a safe value comforming to wind code\n\n" +
                        numStr +
                       "Currently, the building length is functionally locked. Unlock the building length to enable this solution.";
            }

            shrinkBldDescription.Text = desc;
            
        }


        #region Event handling


        #endregion
    }

}
