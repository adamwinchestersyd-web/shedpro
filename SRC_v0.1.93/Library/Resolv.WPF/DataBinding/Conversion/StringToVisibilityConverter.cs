using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Data;

namespace Resolv.WPF.DataBinding.Conversion
{
    /// <summary>
    /// Converts from string "LinkedProperty" or other similar values to a WPF Visibility value suitable for setting 
    /// control visibility between Visible and Collapsed
    /// </summary>
    public class StringToVisibilityCollapsedConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            // STEP 1: Get arguments as strings
                // Get value as string
                string valueNative = (value != null) ? System.Convert.ToString(value) : null;

                // Get parameter as string
                string trueValue = (parameter != null) ? System.Convert.ToString(parameter) : null;

            // STEP 2: RETURN Collapsed if value is null or empty string, Visible otherwise
                // OPTION 1: No "true value" was specified. Any non-null/non-empty string will convert to "visible"
                if (String.IsNullOrEmpty(trueValue))
                {
                    return string.IsNullOrEmpty(valueNative)
                        ? Visibility.Collapsed
                        : Visibility.Visible;                    
                }

                // OPTION 2: A specified "true" value was provided. We will return "visible" if the value 
                //           matches this "true value".
                return string.Equals(valueNative, trueValue, StringComparison.OrdinalIgnoreCase)
                           ? Visibility.Visible
                           : Visibility.Collapsed;

        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
