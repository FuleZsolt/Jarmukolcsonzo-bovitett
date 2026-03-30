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
			string? irszam = value.ToString();
			if (!string.IsNullOrWhiteSpace(irszam))
			{
				string pattern = @"^\d{4}$";
				if (Regex.IsMatch(irszam, pattern))
				{
					return ValidationResult.ValidResult;
				}
			}
			return new ValidationResult(false, "Nem megfelelő az irányítószám formátuma.");
		}
	}
}
