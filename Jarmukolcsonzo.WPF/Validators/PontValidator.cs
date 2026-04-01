using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace Jarmukolcsonzo.WPF.Validators
{
    internal class PontValidator : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            string? valueText = value.ToString();
            if (!string.IsNullOrWhiteSpace(valueText))
            {
                bool p = decimal.TryParse(valueText, out decimal result);

                if (!p)
                {
                    return new ValidationResult(false,
                        "Érvénytelen adat, számot adjon meg!");
                }

            }
            return ValidationResult.ValidResult;
        }
    }
}
