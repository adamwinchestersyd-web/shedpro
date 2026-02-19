using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows.Data;
using Resolv.Extensions.System;

namespace Resolv.WPF.DataBinding.Conversion
{
    public abstract class EnumToBooleanConverterBase<TEnum> : IValueConverter
        where TEnum : struct, IConvertible
    {
        protected EnumToBooleanConverterBase()
        {
            if (!typeof(TEnum).IsEnum)
            {
                throw new ArgumentException("Invalid implementation of EnumToBooleanConverterBase<TEnum>. TEnum must be an enumerated type");
            }
        } 



        /// <summary>
        /// Converts between model "Selection" enum and radio button IsChecked (when radio button's 
        /// value is passed as a parameter). Also converts back to Selection enum.
        /// </summary>

            public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
            {
                TEnum parameterNative;

                // STEP 1: Try string match
                    string parameterString = (parameter != null) ? parameter.ToString() : "";
                    if (!Enum.TryParse(parameterString, true, out parameterNative))
                        return false;

                // STEP 2: Try direct cast
                    if (value is TEnum)
                        return ((TEnum)value).Equals(parameterNative);

                // STEP 3: Try match of underlying numeric value                
                    int valueInt;
                    if ((value != null) && (int.TryParse(value.ToString(), out valueInt)))
                        return (System.Convert.ToInt32(parameterNative) == valueInt);

                // RETURN: Not Checked
                return false;
            }

            public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            {
                TEnum parameterNative;

                // STEP 1: Get Boolean Value
                    bool valueNative = (value != null) && System.Convert.ToBoolean(value);

                // STEP 2: Get specified enum value based on parameter as string representation
                    if (valueNative)
                    {
                        string parameterString = (parameter != null) ? parameter.ToString() : "";
                        if (Enum.TryParse(parameterString, true, out parameterNative))
                            return parameterNative;                        
                    }

                    // STEP 3: Get specified enum value based on parameter as integer representation
                    if (valueNative)
                    {
                        int parameterInt;
                        if (Converters.TryToInt32(parameter, out parameterInt))
                        {
                            // TODO: Need a method to get enum value from integer value in generic way
                        }
                    }
                        

                // RETURN: Default enum value (either input value was FALSE, or parameter 
                //         was not matched with an enum value)
                return typeof(TEnum).GetDefaultValue();
            }

    }
}
