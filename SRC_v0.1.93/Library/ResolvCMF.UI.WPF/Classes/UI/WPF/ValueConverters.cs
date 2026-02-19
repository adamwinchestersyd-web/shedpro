using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Data;
using Resolv.WPF.DataBinding.Conversion;

namespace Resolv.CMF.UI.WPF
{
    public enum ContactOption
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
    public class ContactOptionToBooleanConverter : EnumToBooleanConverterBase<ContactOption>
    {
    }



    [Obsolete]
    public class ContactTypeVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            string pramStr = parameter.ToString();
            if (pramStr != "Individual" && pramStr != "Organization")
                throw new Exception("Invalid converter parameter");

            switch ((ContactType)value)
            {
                case ContactType.Individual:
                    return pramStr == "Individual" ? Visibility.Visible : Visibility.Collapsed;

                case ContactType.Organization:
                    return pramStr == "Individual" ? Visibility.Collapsed : Visibility.Visible;

                default:
                    throw new Exception("value is outside the range of ContactType");
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
