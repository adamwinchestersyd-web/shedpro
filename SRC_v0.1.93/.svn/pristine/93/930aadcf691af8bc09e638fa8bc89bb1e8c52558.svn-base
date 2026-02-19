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

namespace ForeSite.Presentation.Controls.AssistantOptions
{
    /// <summary>
    /// Interaction logic for PortalFrameInsertOptions.xaml
    /// </summary>
    public partial class AddRemoveFloorSectionOptions : UserControl
    {
        Tool _tool;

        #region Constructors

        public AddRemoveFloorSectionOptions(Tool tool)
            : this()
        {
            Tool = tool;
        }

        public AddRemoveFloorSectionOptions()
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

        public bool FloorSectionHeightInputHasError
        {
            get;
            set;
        }

        #endregion


        #region Helper

        public void ClearValidationResults()
        {
            //Clear (if any) validation error result by updating the target. This actually 
            //works better than Validation.ClearInvalid
            BindingExpression expression;
            expression = txtFloorSectionHeight.GetBindingExpression(TextBox.TextProperty);
            expression.UpdateTarget();
        }

        #endregion


        #region Event handling

        private void btDone_Click(object sender, RoutedEventArgs e)
        {
            if (Tool != null)
                Tool.OnToolFinished();
        }


        private void ValidationError(object sender, ValidationErrorEventArgs e)
        {
            TextBox textBox = sender as TextBox;
            if (textBox.Name == "txtFloorSectionheight")
                FloorSectionHeightInputHasError = Validation.GetHasError(textBox);
        }

        #endregion
    }

    [ValueConversion(typeof(String), typeof(Int32))]
    public class StringToInt32Optional : ValidationRule, IValueConverter
    {
        public object Convert(object value, Type targetType,  object parameter, CultureInfo culture)
        {
            return value.ToString();
        }

        public object ConvertBack(object value, Type targetType,  object parameter, CultureInfo culture)
        {
            if (value == null || value.ToString().Length == 0)
                return 0;

            return (int)(Double.Parse(value.ToString()));
        }
        
        public override ValidationResult Validate(object value, System.Globalization.CultureInfo cultureInfo)
        {            
            if (value == null || value.ToString().Length == 0)
                return new ValidationResult(true, null);

            double d = 0;
            bool isNumber = Double.TryParse(value.ToString(), out d);

            if (isNumber)
            {
                string iStr = ((int)d).ToString();
                string dStr = d.ToString();

                if (iStr == dStr)
                    return new ValidationResult(true, null);
                else
                    return new ValidationResult(false, "Only interger values are allowed for this field!");
            }
            else
                return new ValidationResult(false, "This field only accept numeric values!");
        }
    }

    [ValueConversion(typeof(String), typeof(Int32))]
    public class StringToInt32Required : ValidationRule, IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value.ToString();
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return (int)(Double.Parse(value.ToString()));
        }

        public override ValidationResult Validate(object value, System.Globalization.CultureInfo cultureInfo)
        {
            if (value == null || value.ToString().Length == 0)
                return new ValidationResult(false, "This field is required. You must enter a number!");

            double d = 0;
            bool isNumber = Double.TryParse(value.ToString(), out d);

            if (isNumber)
            {
                string iStr = ((int)d).ToString();
                string dStr = d.ToString();

                if (iStr == dStr)
                    return new ValidationResult(true, null);
                else
                    return new ValidationResult(false, "Only interger values are allowed for this field!");
            }
            else
                return new ValidationResult(false, "This field only accept numeric values!");
        }
    }
}
