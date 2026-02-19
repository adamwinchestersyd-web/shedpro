using System;
using System.Collections.Generic;
using System.ComponentModel;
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

using ForeSite.Designer.Tools;
using ForeSite.Designer.BuildingModel;

using Resolv.CMF;
using Resolv.CMF.Entities;

namespace ForeSite.Presentation.Controls.AssistantOptions
{
    /// <summary>
    /// Interaction logic for BarnAwningAddOptions.xaml
    /// </summary>
    public partial class AwningAddOptions : UserControl
    {
        Tool _tool;

        #region Constructors

        public AwningAddOptions(Tool tool)
            : this()
        {
            Tool = tool;

            string[] styleStr = new string[] { "Standard", "Barn" };
            cboAwningType.ItemsSource = styleStr;
        }

        public AwningAddOptions()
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

        #endregion



        #region Event handling

        private void ValidationError(object sender, ValidationErrorEventArgs e)
        {
            TextBox textBox = sender as TextBox;
            if (textBox.Name == "txtWidth")
                ((AddAwningTool)Tool).AwningWidthInputHasError = Validation.GetHasError(textBox);
            else if (textBox.Name == "txtHeight")
                ((AddAwningTool)Tool).AwningHeightInputHasError = Validation.GetHasError(textBox);
        }

        private void btDone_Click(object sender, RoutedEventArgs e)
        {
            if (Tool != null)
                Tool.OnToolFinished();
        }

        private void btCancel_Click(object sender, RoutedEventArgs e)
        {
            if (Tool != null)
                Tool.OnToolCancelled();
        }        

        private void OnTextboxKeyAction(object sender, KeyEventArgs e)
        {
            switch (e.Key)
            {
                case Key.Enter:
                    {
                        Control c = sender as TextBox;
                        BindingExpression bindingExpression = c.GetBindingExpression(TextBox.TextProperty);
                        bindingExpression.UpdateSource();
                        e.Handled = true;
                    }
                    break;

                case Key.Escape:
                    {
                        Control c = sender as TextBox;
                        BindingExpression bindingExpression = c.GetBindingExpression(TextBox.TextProperty);
                        bindingExpression.UpdateTarget();
                        e.Handled = true;
                    }
                    break;

                default:
                    e.Handled = false;
                    break;
            }
        }

        private void OnRadioBtnClickAction(object sender, RoutedEventArgs e)
        {
            //Data binding to radio buttons has it's quirks in WPF, see 
            //http://geekswithblogs.net/claraoscura/archive/2008/10/17/125901.aspx and
            //http://pstaev.blogspot.com/2008/10/binding-ischecked-property-of.html
            //Since we are only interested in a simple one way flow of data, using the click event is sufficient for us.
            AddAwningTool tool = Tool as AddAwningTool;
            if (tool == null)
                throw new Exception("Can not get reference to AddAwningTool");

            if (rbDontCreateWalls.IsChecked == true)
                tool.CreateWalls = false;
            else if (rbCreateWalls.IsChecked == true)
                tool.CreateWalls = true;
        }

        #endregion



        #region Helper

        public void ClearValidationResults()
        {
            //Clear (if any) validation error result by updating the target. This actually 
            //works better than Validation.ClearInvalid
            BindingExpression expression;
            expression = txtWidth.GetBindingExpression(TextBox.TextProperty);
            expression.UpdateTarget();

            expression = txtHeight.GetBindingExpression(TextBox.TextProperty);
            expression.UpdateTarget();
        }

        #endregion
    }

    public class AwningTypeConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            if (value == typeof(StandardAwning))
                return ("Standard");
            else if (value ==typeof(BarnAwning) )
                return ("Barn");
            else
                throw new Exception("AwningTypeConverter: Unknown type!");
        }

        public object ConvertBack(object value, Type targetType,
          object parameter, System.Globalization.CultureInfo culture)
        {
            string test = value.ToString();

            if (value.ToString().Equals("Standard"))
                return typeof(StandardAwning);
            else if (value.ToString().Equals("Barn"))
                return typeof(BarnAwning);
            else
                throw new Exception("AwningTypeConverter: Unknown type!");
            
        }
    }

    public class AwningAddOptionHeightEnabledConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            string awningTypeString = null;
            AddAwningToolSteps toolStep = AddAwningToolSteps.NONE;
            bool hasNeighbour = false;
            if (values[0] != null)
                awningTypeString = values[0].ToString();
            if (values[1] != DependencyProperty.UnsetValue)
                toolStep = (AddAwningToolSteps)values[1];
            if (values[2] != DependencyProperty.UnsetValue)
                hasNeighbour = (bool)values[2];

            if (awningTypeString == null || toolStep == AddAwningToolSteps.NONE)
                return Visibility.Visible;
            
            if (awningTypeString.Equals("Standard"))
                return Visibility.Collapsed;
            
            switch (toolStep)
            {                        
                case AddAwningToolSteps.NONE:
                case AddAwningToolSteps.Step_1:
                    return Visibility.Visible;
                case AddAwningToolSteps.Step_2:
                    if(hasNeighbour)
                        return Visibility.Collapsed;
                    else
                        return Visibility.Visible;
                default:
                    throw new Exception("value is outside the range of AwningToolSteps");
            }
        }


        public static bool AwningHeightOptionIsVisible(Type awningType)
        {
            throw new NotImplementedException();
        }

        public object[] ConvertBack(object value, Type[] targetType,
          object parameter, System.Globalization.CultureInfo culture)
        { throw new NotImplementedException(); }
    }

    public class AwningAddOptionElementVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            switch((AddAwningToolSteps)value)
            {
                case AddAwningToolSteps.Step_1:
                    return Visibility.Visible;
                case AddAwningToolSteps.Step_2:
                    return Visibility.Collapsed;
                default:
                    throw new Exception("value is outside the range of AwningToolSteps"); 
            }
        }

        public object ConvertBack(object value, Type targetType,
          object parameter, System.Globalization.CultureInfo culture)
        { throw new NotImplementedException(); }
    }
}
