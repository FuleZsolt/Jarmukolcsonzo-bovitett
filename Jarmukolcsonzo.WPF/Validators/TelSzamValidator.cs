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
			string? telefonszam = value.ToString();
			if (!string.IsNullOrWhiteSpace(telefonszam))
			{
				string pattern = @"^(\+36|06)(20|30|70)\d{7}$";
				if (Regex.IsMatch(telefonszam, pattern))
				{
					return ValidationResult.ValidResult;
				}
			}
			return new ValidationResult(false, "Nem megfelelő a rendszám formátuma.");
		}
	}
}
