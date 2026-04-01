using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace Jarmukolcsonzo.WPF.Validators
{
	public class NevValidator : ValidationRule
	{
		public override ValidationResult Validate(object value, CultureInfo cultureInfo)
		{
            string? valueText = value.ToString();
            if (!string.IsNullOrEmpty(valueText))
            {
                // \p{L} --> bármilyen betű
                // több szóból is állhat
                // minden névrész betűvel kezdődik
                // lehet benne kötőjel, de nem a végén
                // nem lehet dupla szóköz
                var pattern = @"^\\p{L}+(?:[ -]\\p{L}+)*$";
                if (!Regex.IsMatch(valueText, pattern))
                {
                    return new ValidationResult(false,
                        "Érvénytelen név formátum.");
                }
                return ValidationResult.ValidResult;
            }
            return new ValidationResult(true, "Kötelező mező.");
        }
	}
}
