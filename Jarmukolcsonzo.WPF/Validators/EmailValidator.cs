using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Mail;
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
            string? valueText = value.ToString();
            if (!string.IsNullOrWhiteSpace(valueText))
            {
                bool validEmail = IsValidEmail(valueText);

                return validEmail
                    ? ValidationResult.ValidResult
                    : new ValidationResult(false, "Nem valid e-mail formátum. pl. pelda@pelda.hu");
            }
            return new ValidationResult(false, "Kötelező mező.");
        }

        public static bool IsValidEmail(string email)
        {
            try
            {
                MailAddress mail = new MailAddress(email);
                return true;
            }
            catch (Exception e)
            {
                return false;
            }
        }
	}
}
