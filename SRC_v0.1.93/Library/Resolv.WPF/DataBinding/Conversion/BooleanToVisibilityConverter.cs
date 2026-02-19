using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Data;
using Resolv.Extensions.System;

namespace Resolv.WPF.DataBinding.Conversion
{
    /// <summary>
    /// Converts a boolean property to a visible / collapsed visibility value, where 
    /// a true value in the bound property equates to a visibility of Visible and 
    /// false=Visibility.Collapsed. This can be negated by supplying a conversion 
    /// parameter of True (for negate=true) in the binding.
    /// </summary>
    public class BooleanToVisibilityConverter : IValueConverter
    {

        //public BooleanToVisibilityConverter()
        //{
        //    Debug.Print("BooleanToVisibilityConverter Initialised");
        //}

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (GetNegateParameter(parameter))
            {
                return (value == null)
                    ? Visibility.Visible
                    : ((bool)value) ? Visibility.Collapsed : Visibility.Visible;                                
            }


            return (value == null)
                ? Visibility.Collapsed
                : ((bool)value) ? Visibility.Visible : Visibility.Collapsed;
        }


        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (GetNegateParameter(parameter))
            {
                return (Visibility)value != Visibility.Visible;
            }

            return (Visibility)value == Visibility.Visible;
        }


        private bool GetNegateParameter(object parameter)
        {
            // STEP 1: Look for "NEGATE" as a string
                if (parameter != null)
                {
                    string stringParameter = parameter.ToString();
                    if (string.Equals(stringParameter, "negate", StringComparison.OrdinalIgnoreCase))
                        return true;
                }

            // STEP 2: Allow boolean true/false
                bool result;
                Converters.TryToBool(parameter, out result);        // Negate will be initialised FALSE if conversion fails

            return result;
        }
    }
}
