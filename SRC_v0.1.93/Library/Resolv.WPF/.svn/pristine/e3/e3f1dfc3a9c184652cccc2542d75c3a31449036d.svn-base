using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows.Controls;

namespace Resolv.WPF.DataBinding.Validation
{
    public class NumericValidationRule : ValidationRule
    {
        public NumericValidationRule()
        {
            this.MaximumValue = double.NaN;
            this.MinimumValue = double.NaN;

            this.EmptyIsAllowed = true;
            this.FractionIsAllowed = true;
        }


        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            // TEST 1: Ensure value is provided
                if (value == null || value.ToString().Length == 0)
                {
                    return (this.EmptyIsAllowed) ? 
                        new ValidationResult(true, null) :  // RETURN: OK (the field will accept blank and assume some default value)
                        new ValidationResult(false, "This field is required. You must enter a number");
                }

            // TEST 2: Ensure value is a valid number
                double d;
                if (!Double.TryParse(value.ToString(), out d))
                    return new ValidationResult(false, "You must enter a valid number");

            // TEST 3: Ensure value is a whole number
                if (!FractionIsAllowed && ((d % 1) > 0.0000001))
                    return new ValidationResult(false, "You must enter whole numbers only. No fractions are allowed!");

            // TEST 4: Ensure number is in range
                if (!double.IsNaN(this.MaximumValue) && d > this.MaximumValue)
                    return GetOutOfRangeResult(d, cultureInfo);

                if (!double.IsNaN(this.MinimumValue) && d < this.MinimumValue)
                    return GetOutOfRangeResult(d, cultureInfo);

            // All tests passed
            return new ValidationResult(true, null);
        }

        private ValidationResult GetOutOfRangeResult(double value, CultureInfo cultureInfo)
        {
            if (double.IsNaN(this.MaximumValue) && double.IsNaN(this.MinimumValue)) 
                throw new InvalidOperationException("Cannot build an Out of Range validation message. There are no minimum or maximum values set for the Validation Rule");

            if (double.IsNaN(this.MinimumValue))
                return new ValidationResult(false, String.Format("You must enter a number less than {0}", GetFormattedNumber(this.MaximumValue, cultureInfo)));

            if (double.IsNaN(this.MaximumValue))
                return new ValidationResult(false, String.Format("You must enter a number greater than {0}", GetFormattedNumber(this.MinimumValue, cultureInfo)));

            return new ValidationResult(false, String.Format("You must enter a number between {0} and {1}", GetFormattedNumber(this.MinimumValue, cultureInfo), GetFormattedNumber(this.MaximumValue, cultureInfo)));
        }

        private string GetFormattedNumber(double value, CultureInfo cultureInfo)
        {
            return (this.FractionIsAllowed) ?
                value.ToString("N", cultureInfo) :
                value.ToString("N0", cultureInfo);
        }



        public bool EmptyIsAllowed { get; set; }

        public bool FractionIsAllowed { get; set; }


        public double MaximumValue { get; set; }

        public double MinimumValue { get; set; }
    }
}
