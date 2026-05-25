using System;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.Common.Enums;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.CatiInterviewer.Api.DAL.Models;
using Confirmit.CatiInterviewer.Api.Services.Providers;

namespace Confirmit.CatiInterviewer.Api.Services
{
    public class PasswordManager
    {
        private readonly PasswordSettingsProvider _passwordSettingsProvider;
        private readonly PasswordValidator _passwordValidator;
        private readonly IPersonQueries _personQueries;

        public PasswordManager(PasswordSettingsProvider passwordSettingsProvider, PasswordValidator passwordValidator, IPersonQueries personQueries)
        {
            _passwordSettingsProvider = passwordSettingsProvider;
            _passwordValidator = passwordValidator;
            _personQueries = personQueries;
        }

        public bool IsPasswordExpired(Person person)
        {
            return person.PwdSetDate.AddDays(_passwordSettingsProvider.GetPasswordExpirationPeriodInDays(person.CompanyId))
                       .CompareTo(DateTime.UtcNow) < 0;
        }
        
        public async Task<ValidateNewPasswordResult> ChangePassword(int companyId, int personId, string oldPassword, string newPassword)
        {
            var validateResult = _passwordValidator.ValidateNewPassword(companyId, oldPassword, newPassword);

            if (validateResult == ValidateNewPasswordResult.Success)
            {
                var salt = PasswordUtility.GenerateSaltValue();
                await _personQueries.SavePassword(companyId, personId, PasswordUtility.ComputePasswordHash(newPassword, salt), salt, DateTime.UtcNow);
            }
            return validateResult;
        }
    }
}
