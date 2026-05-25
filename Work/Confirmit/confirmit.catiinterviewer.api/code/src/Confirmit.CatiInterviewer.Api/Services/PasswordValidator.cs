using System;
using Confirmit.CatiInterviewer.Api.Common.Enums;
using Confirmit.CatiInterviewer.Api.Services.Providers;

namespace Confirmit.CatiInterviewer.Api.Services
{
    public class PasswordValidator
    {
        private readonly PasswordSettingsProvider _passwordSettingsProvider;

        public PasswordValidator(PasswordSettingsProvider passwordSettingsProvider)
        {
            _passwordSettingsProvider = passwordSettingsProvider;
        }

        public bool ValidatePassword(string password, string salt, string hash)
        {
            return StringComparer.InvariantCulture.Equals(PasswordUtility.ComputePasswordHash(password, salt), hash);
        }

        public ValidateNewPasswordResult ValidateNewPassword(int companyId, string oldPassword, string newPassword)
        {
            if (!_passwordSettingsProvider.GetIsResetToSamePasswordEnabled(companyId))
            {
                if (!CheckOldAndNewPasswordsDiffer(oldPassword, newPassword))
                {
                    return ValidateNewPasswordResult.TheSamePassword;
                }
            }

            if (_passwordSettingsProvider.GetIsMinimumPasswordLengthEnforced(companyId))
            {
                if (!CheckPasswordLengthIsOk(newPassword,
                    _passwordSettingsProvider.GetMinimumPasswordLength(companyId)))
                {
                    return ValidateNewPasswordResult.TooShortPassword;
                }
            }

            if (_passwordSettingsProvider.GetIsComplexPasswordEnforced(companyId))
            {
                if (!CheckPasswordComplexity(newPassword))
                {
                    return ValidateNewPasswordResult.NonCompliantPassword;
                }
            }

            return ValidateNewPasswordResult.Success;
        }

        private static bool CheckOldAndNewPasswordsDiffer(string oldPassword, string newPassword)
        {
            if (string.IsNullOrEmpty(oldPassword) && string.IsNullOrEmpty(newPassword))
            {
                return false;
            }

            if (!string.IsNullOrEmpty(oldPassword) && oldPassword.Equals(newPassword))
            {
                return false;
            }

            return true;
        }

        private static bool CheckPasswordLengthIsOk(string password, int minimumPasswordLength)
        {
            if (string.IsNullOrEmpty(password) || password.Length < minimumPasswordLength)
            {
                return false;
            }

            return true;
        }

        private static bool CheckPasswordComplexity(string password)
        {
            if (string.IsNullOrEmpty(password))
            {
                return false;
            }

            var capitalsCount = 0;
            var nonAlphanumericCount = 0;

            foreach (var ch in password)
            {
                if (char.IsUpper(ch))
                {
                    capitalsCount++;
                }

                if (!(char.IsLetterOrDigit(ch) || char.IsWhiteSpace(ch)))
                {
                    nonAlphanumericCount++;
                }
            }

            if ((capitalsCount < 1) || (nonAlphanumericCount < 1))
            {
                return false;
            }

            return true;
        }
    }
}
