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
	public class IrszamValidator : ValidationRule
	{
		public override ValidationResult Validate(object value, CultureInfo cultureInfo)
		{
            string? valueText = value.ToString();
            if (!string.IsNullOrWhiteSpace(valueText))
            {
                bool isSzam = int.TryParse(valueText, out int irSzam);

                if (!isSzam || irSzam > 9999 || irSzam < 1000)
                {
                    return new ValidationResult(false, "Érvénytelen  formátum, az irányítószám egy négyjetyű szám.");
                }
                return ValidationResult.ValidResult;
            }
            return new ValidationResult(false, "Kötelező mező.");
        }
	}
}
