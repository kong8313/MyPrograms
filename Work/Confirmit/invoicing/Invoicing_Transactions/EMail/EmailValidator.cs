using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using InvoicingTransactions.Code;

namespace InvoicingTransactions.EMail
{
    public class EmailValidator
    {
        public static bool ValidateEmails(string emails, out string wrongEmail)
        {
            foreach (string email in ConvertToEmailArray(emails))
            {
                if (myStringUtils.IsEmailIgnored(email))
                {
                    continue;
                }

                // Regular expression pattern for valid email addresses
                const string pattern = @"^[a-zA-Z0-9_.+-]+@[a-zA-Z0-9-]+\.[a-zA-Z0-9-.]+$";

                // Regular expression object
                var check = new Regex(pattern, RegexOptions.IgnorePatternWhitespace);

                if (!check.IsMatch(email))
                {
                    wrongEmail = email;
                    return false;
                }
            }

            wrongEmail = string.Empty;
            return true;
        }

        private static IEnumerable<string> ConvertToEmailArray(string emails)
        {
            if (emails == null)
                return Array.Empty<string>();

            return emails.Split(new[] { ";", ",", " ", "\r", "\n" }, StringSplitOptions.RemoveEmptyEntries);
        }

        public static string ConvertToCorrectEmailsString(string emails)
        {
            var emailArray = ConvertToEmailArray(emails);

            return string.Join(",", emailArray);
        }
    }
}