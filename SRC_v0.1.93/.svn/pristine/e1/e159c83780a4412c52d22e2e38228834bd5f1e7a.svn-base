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
    public delegate void DimensionDrawingControlFinishedHandler(DimensionDrawingControl sender);

    /// <summary>
    /// Interaction logic for PortalFrameInsertOptions.xaml
    /// </summary>
    public partial class DimensionSetOptions : UserControl
    {
        DimensionBase _dim;
        Tool _tool;
        private List<Solution> _solutions;

        private Solution _minUnsafeSolution;
        private Solution _minSafeSolution;
        private Solution _maxUnsafeSolution;
        private Solution _maxSafeSolution;

        private bool _solutionLaunchingInProgress = false;

        #region Constructors

        public DimensionSetOptions(DimensionBase dim, Tool tool)
            : this()
        {
            if (tool == null || tool.Environment == null)
                throw new Exception("Tool or Environment is invalid.");

            Dimension = dim;
            _tool = tool;
            generateSolutions();

            if (DisplayPresetsPanel)
            {
                if (Solutions.Count > 0)
                {
                    presetsPanel.ItemsSource = Solutions;
                }
            }
            else
            {
                if (MinUnSafeSolution != null)
                    minUnsafeLink.DataContext = MinUnSafeSolution;
                if (MinSafeSolution != null)
                    minSafeLink.DataContext = MinSafeSolution;
                if (MaxUnsafeSolution != null)
                    maxUnsafeLink.DataContext = MaxUnsafeSolution;
                if (MaxSafeSolution != null)
                    maxSafeLink.DataContext = MaxSafeSolution;
            }

            minMaxPanel.DataContext = this;
            presetsListPanel.DataContext = this;
        }

        public DimensionSetOptions()
        {
            InitializeComponent();
        }

        #endregion



        #region Properties

        public DimensionBase Dimension
        {
            get { return _dim; }
            set
            {
                _dim = value;
                this.DataContext = _dim;
            }
        }

        public BuildingDesignEnvironment Environment
        {
            get { return (this._tool != null) ? this._tool.Environment as BuildingDesignEnvironment : null; }
        }

        public List<Solution> Solutions
        {
            get { return _solutions; }
        }

        public Solution MinUnSafeSolution
        {
            get { return _minUnsafeSolution; }
        }

        public Solution MinSafeSolution
        {
            get { return _minSafeSolution; }
        }

        public Solution MaxUnsafeSolution
        {
            get { return _maxUnsafeSolution; }
        }

        public Solution MaxSafeSolution
        {
            get { return _maxSafeSolution; }
        }

        public bool DisplayMinMaxPanel
        {
            get { return (_dim != null && !(_dim is GridlineGrapple)); }
        }

        public bool DisplayPresetsPanel
        {
            get { return (_dim != null && _dim is GridlineGrapple); }
        }

        public bool DisplayMinUnsafe
        {
            get { return _dim != null && (_dim.LengthMinimumSet && (_dim.LengthMinimumSafe != _dim.LengthMinimum)); }
        }

        public bool DisplayMinSafe
        {
            get { return _dim != null && (_dim.LengthMinimumSet || (_dim.LengthMinimumSafe != _dim.LengthMinimum)); }
        }

        public bool DisplayMaxUnsafe
        {
            get { return _dim != null && (_dim.LengthMaximumSet && (_dim.LengthMaximumSafe != _dim.LengthMaximum)); }
        }

        public bool DisplayMaxSafe
        {
            get { return _dim != null && (_dim.LengthMaximumSet || (_dim.LengthMaximumSafe != _dim.LengthMaximum)); }
        }

        public bool DisplayUnsafeTip
        {
            get { return DisplayMinUnsafe || DisplayMaxUnsafe; }
        }

        #endregion


        private void PreviewSolutionClicked(object sender, RoutedEventArgs e)
        {
            _solutionLaunchingInProgress = true;
        }

        public void HandleTextEntryControlFinished(DimensionDrawingControl sender)
        {
            if(!_solutionLaunchingInProgress)
                _tool.ResetDefaultAssistantContent();
        }

        /*public void HandleToolSelectionChanged(ISelectionSource sender)
        {
            _tool.ResetDefaultAssistantContent();
        }*/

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
            _solutionLaunchingInProgress = false;
        }

        private Command generateLengthSetCommand(DimensionBase dim, double length, string cmdName)
        {

            Command command = null;
            if (dim is GridlineGrapple)
            {
                GridlineGrapple grapple = dim as GridlineGrapple;
                command = new GridlineGrappleSetCommand(
                    cmdName,
                    "",
                    grapple,
                    grapple.GetOpenEndForSettingViaTextInput(),
                    length,         // TODO: May need to add handling for end1/end2 offsets in GrappleGridlineSetCommand
                    PropertySetArgs.UserSpecifiedValue,
                    this.Environment, 
                    true
                );
            }
            else if (dim is GridDimension)
            {
                command = new GridDimensionLengthSetCommand(
                    cmdName,
                    "",
                    dim as GridDimension,
                    length,
                    true,
                    PropertySetArgs.UserSpecifiedValue,
                    this.Environment,
                    true
                );
            }
            else if (dim is Dimension)
            {
                command = new DimensionLengthSetCommand(
                    cmdName,
                    "",
                    dim as Dimension,
                    length,
                    true,
                    PropertySetArgs.UserSpecifiedValue,
                    this.Environment,
                    true
                );
            }
            else
                throw new Exception("Unhandled Dimension type");

            return command;
        }

        private void generateSolutions()
        {
            _solutions = new List<Solution>();

            if (DisplayPresetsPanel)
            {
                _solutions = new List<Solution>();

                foreach (double coord in _dim.LengthStopsDisplayList)
                {
                    Command cmd = generateLengthSetCommand(_dim, _dim.DisplayLengthToActualLength(coord), "Set to preset Length");
                    cmd.ExecuteInBatch = true;
                    Solutions.Add(
                        new CommandSolution(
                            _tool.Environment,
                            coord.ToString(),
                            "",
                            cmd
                        )
                    );
                }
            }
            else
            {
                if (DisplayMinSafe)
                {
                    Command cmd = generateLengthSetCommand(_dim, _dim.DisplayLengthToActualLength(_dim.LengthMinimumSafe), "Set to Minimum Safe Length");
                    cmd.ExecuteInBatch = true;
                    _minSafeSolution = new CommandSolution(_tool.Environment, _dim.LengthMinimumSafe.ToString("#,###mm"), "", cmd);
                }

                if (DisplayMinUnsafe)
                {
                    Command cmd = generateLengthSetCommand(_dim, _dim.DisplayLengthToActualLength(_dim.LengthMinimum), "Set to Minimum Unsafe Length");
                    cmd.ExecuteInBatch = true;
                    _minUnsafeSolution = new CommandSolution(_tool.Environment, _dim.LengthMinimum.ToString("#,###mm"), "", cmd);
                }

                if (DisplayMaxSafe)
                {
                    Command cmd = generateLengthSetCommand(_dim, _dim.DisplayLengthToActualLength(_dim.LengthMaximumSafe), "Set to Maximum Safe Length");
                    cmd.ExecuteInBatch = true;
                    _maxSafeSolution = new CommandSolution(_tool.Environment, _dim.LengthMaximumSafe.ToString("#,###mm"), "", cmd);
                }

                if (DisplayMaxUnsafe)
                {
                    Command cmd = generateLengthSetCommand(_dim, _dim.DisplayLengthToActualLength(_dim.LengthMaximum), "Set to Maximum Unsafe Length");
                    cmd.ExecuteInBatch = true;
                    _maxUnsafeSolution = new CommandSolution(_tool.Environment, _dim.LengthMaximum.ToString("#,###mm"), "", cmd);
                }
            }
        }
    }

    public class DimensionSetOptionElementVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            if(((bool)value) == true)
                return Visibility.Visible;
            else
                return Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType,
          object parameter, System.Globalization.CultureInfo culture)
        { throw new NotImplementedException(); }
    }

    public class DimensionSetOptionPanelVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            if (((bool)value) == true)
                return Visibility.Visible;
            else
                return Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType,
          object parameter, System.Globalization.CultureInfo culture)
        { throw new NotImplementedException(); }
    }

}
