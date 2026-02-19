using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows.Controls;
using System.Windows.Data;
using Resolv.Extensions.System;

namespace Resolv.WPF.DataBinding.Conversion
{
    [ValueConversion(typeof(String), typeof(Int32))]
    public class IntegerToStringConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value.ToString();
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            int result;
            if (Converters.TryToInt32(value, out result))
                return result;

            if (String.IsNullOrEmpty(value.ToString()))
                return EmptyValue;

            // Attempt to handle numbers with decimal points, but no fractions
            double dResult;
            if (Converters.TryToDouble(value, out dResult))
            {
                if ((dResult % 1.0) < 0.00000001)
                    return (int)dResult;

                if (this.ExceptionOnError)
                    throw new ArgumentException(String.Format("Value {0} is not a whole number", value));
            }

            // General "invalid number" exception
            if (this.ExceptionOnError)
                throw new ArgumentException(String.Format("Value {0} is not a recognisable number", value));

            // RETURN: Default value for "errors"
            return this.ErrorValue;
        }

        public int EmptyValue { get; set; }

        public int ErrorValue { get; set; }
        public bool ExceptionOnError { get; set; }

    }
}
