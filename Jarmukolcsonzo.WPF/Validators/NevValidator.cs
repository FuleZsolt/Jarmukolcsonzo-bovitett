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
			string? nev = value.ToString();
			if (!string.IsNullOrWhiteSpace(nev))
			{
				string pattern = @"^[A-Za-zÁÉÍÓÖŐÚÜŰáéíóöőúüű]+$";
				if (Regex.IsMatch(nev, pattern))
				{
					return ValidationResult.ValidResult;
				}
			}
			return new ValidationResult(false, "Nem megfelelő a rendszám formátuma.");
		}
	}
}
