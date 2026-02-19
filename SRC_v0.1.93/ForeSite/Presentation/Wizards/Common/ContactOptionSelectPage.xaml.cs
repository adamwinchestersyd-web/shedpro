using System;
using System.Globalization;
using System.Windows.Data;

namespace ForeSite.Presentation.Wizards.Common
{
    /// <summary>
    /// Interaction logic for CustomerNewOrExisting.xaml
    /// </summary>
    public partial class ContactOptionSelectPage : WizardPage
    {
        public ContactOptionSelectPage(ContactOptionSelectViewModel model, string key, string title = "") 
            : base(model, key)
        {
            this.InitializeComponent();

            // Override XAML title
            if (!String.IsNullOrEmpty(title))
                this.Title = title;
        }

        public override bool ContentCanScroll
        {
            get { return true; }
        }

        private void RadioButton_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            // Advance to next page (if possible)
            if (this.WizardViewModel != null)
            {
                this.WizardViewModel.GoToNextPage();
            }
        }
    }


    #region Supporting Types

    /*public enum ContactOption
    {
        UNSPECIFIED = 0,
        New = 1,
        Existing = 2,

        /// <summary>
        /// Contact will use the same value as a related property
        /// </summary>
        Linked = 3
    }



    /// <summary>
    /// Converts between model "Selection" enum and radio button IsChecked (when radio button's 
    /// value is passed as a parameter). Also converts back to Selection enum.
    /// </summary>
    public class ContactOptionToIsCheckedConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            string parameterString = (parameter != null) ? parameter.ToString() : "";
            ContactOption parameterNative;
            if (!Enum.TryParse(parameterString, true, out parameterNative))
                return false;


            int valueInt;
            if (value is ContactOption)
                return ((ContactOption)value) == parameterNative;
            else if ((value != null) && (int.TryParse(value.ToString(), out valueInt)))
            {
                return ((ContactOption)valueInt) == parameterNative;
            }
            else
            {
                return false;
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            // Get IsChecked state
            bool valueNative = (value != null) ? System.Convert.ToBoolean(value) : false;

            // Get option associated with radio button
            string parameterString = (parameter != null) ? parameter.ToString() : "";
            ContactOption parameterNative;
            if (!Enum.TryParse(parameterString, true, out parameterNative))
                return ContactOption.UNSPECIFIED;

            // Return option associated with radio button if it is checked
            return valueNative ? parameterNative : ContactOption.UNSPECIFIED;
        }
    }*/

    #endregion // Supporting Types
}
