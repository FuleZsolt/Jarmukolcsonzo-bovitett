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
	public class TelSzamValidator : ValidationRule
	{
		public override ValidationResult Validate(object value, CultureInfo cultureInfo)
		{
            string? valueText = value.ToString(); if (!string.IsNullOrWhiteSpace(valueText))
            {
                //kezdődhet + jellel
                // csak számok lehetnek benne és kötőjel vagy / jel
                var pattern = @"^\+?[0-9\-/]+$";
                int digitCount = valueText.Count(char.IsDigit);

                if (!Regex.IsMatch(valueText, pattern)
                    || digitCount < 10
                    || digitCount > 15)
                {
                    return new ValidationResult(false, "Érvénytelen telefonszám formátum.");
                }
                return ValidationResult.ValidResult;
            }
            return new ValidationResult(false, "Kötelező mező.");
        }
	}
}
