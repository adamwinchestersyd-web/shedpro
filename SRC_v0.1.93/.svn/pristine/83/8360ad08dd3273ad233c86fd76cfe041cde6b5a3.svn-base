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
    public partial class PortalFrameInsertOptions : UserControl
    {
        Tool _tool;

        #region Constructors

        public PortalFrameInsertOptions(Tool tool)
            : this()
        {
            Tool = tool;
        }

        public PortalFrameInsertOptions()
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

        public bool IncreaseLengthByInputHasError
        {
            get;
            set;
        }

        public bool IncreaseLengthToInputHasError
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
            expression = txtIncreaseLengthBy.GetBindingExpression(TextBox.TextProperty);
            expression.UpdateTarget();

            expression = txtIncreaseLengthTo.GetBindingExpression(TextBox.TextProperty);
            expression.UpdateTarget();
        }

        #endregion


        #region Event handling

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

        private void OnRadioBtnClickAction(object sender, RoutedEventArgs e)
        {
            //Data binding to radio buttons has it's quirks in WPF, see 
            //http://geekswithblogs.net/claraoscura/archive/2008/10/17/125901.aspx and
            //http://pstaev.blogspot.com/2008/10/binding-ischecked-property-of.html
            //Since we are only interested in a simple one way flow of data, using the click event is sufficient for us.
            InsertPortalFrameTool tool = Tool as InsertPortalFrameTool;
            if (tool == null)
                throw new Exception("Error! PortalFrameInsertOptions::OnRadioBtnClickAction - can not get reference to InsertPortalFrameTool");

            if (rbDontChangeShedLength.IsChecked == true)
                tool.ShedLengthOption = ShedLengthOption.DoNotIncreaseLength;
            else if (rbIncreaseShedLengthBy.IsChecked == true)
                tool.ShedLengthOption = ShedLengthOption.IncreaseLengthBy;
            else if (rbIncreaseShedLengthTo.IsChecked == true)
                tool.ShedLengthOption = ShedLengthOption.IncreaseLengthTo;
        }

        private void ValidationError(object sender, ValidationErrorEventArgs e)
        {
            TextBox textBox = sender as TextBox;
            if (textBox.Name == "txtIncreaseLengthBy")
                IncreaseLengthByInputHasError = Validation.GetHasError(textBox);
            else if (textBox.Name == "txtIncreaseLengthTo")
                IncreaseLengthToInputHasError = Validation.GetHasError(textBox);
        }

        #endregion
    }

}
