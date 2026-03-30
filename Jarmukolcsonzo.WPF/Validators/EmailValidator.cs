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
	public class EmailValidator : ValidationRule
	{
		public override ValidationResult Validate(object value, CultureInfo cultureInfo)
		{
			string? email = value.ToString();
			if (!string.IsNullOrWhiteSpace(email))
			{
				string pattern = @"^[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,}$";
				if (Regex.IsMatch(email, pattern))
				{
					return ValidationResult.ValidResult;
				}
			}
			return new ValidationResult(false, "Nem megfelelő az E-mail cím formátuma.");
		}
	}
}
