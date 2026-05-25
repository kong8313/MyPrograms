using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.Common.Enums;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.CatiInterviewer.Api.DAL.Models;
using Confirmit.CatiInterviewer.Api.Logging;
using Confirmit.CatiInterviewer.Api.Services.Providers;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace Confirmit.CatiInterviewer.Api.Services
{
    public class AuthService
    {
        private readonly IPersonQueries _personQueries;
        private readonly PasswordManager _passwordManager;
        private readonly PasswordValidator _passwordValidator;
        private readonly PasswordSettingsProvider _passwordSettingProvider;
        private readonly AuthSettingsProvider _authSettingsProvider;
        private readonly LoginAttemptManager _loginAttemptManager;
        private readonly LicenseService _licenseService;
        private readonly ILogger<LoginAttemptManager> _logger;

        public const string CompanyIdClaimType = "cid";
        public const string PersonIdClaimType = "pid";

        public AuthService(
            IPersonQueries personQueries,
            PasswordManager passwordManager,
            PasswordValidator passwordValidator,
            PasswordSettingsProvider passwordSettingsProvider, LoginAttemptManager loginAttemptManager,
            LicenseService licenseService, AuthSettingsProvider authSettingsProvider,
            ILogger<LoginAttemptManager> logger)
        {
            _personQueries = personQueries;
            _passwordManager = passwordManager;
            _passwordValidator = passwordValidator;
            _passwordSettingProvider = passwordSettingsProvider;
            _loginAttemptManager = loginAttemptManager;
            _licenseService = licenseService;
            _authSettingsProvider = authSettingsProvider;
            _logger = logger;
        }

        public async Task<Person> AuthAsync(Company company, string login, string password)
        {
            var person = await _personQueries.TryGetByNameAsync(company.Id, login);

            if (person == null)
            {
                LogPersonNotFound(company, login);
                return null;
            }

            var isPasswordValid = _passwordValidator.ValidatePassword(password, person.PwdSaltTxt, person.PwdHashTxt);

            await _loginAttemptManager.ProcessLoginAttempt(company, person, isPasswordValid);

            person.CompanyName = company.Name;

            return !isPasswordValid ? null : person;
        }

        public string ValidateStationId(string stationId)
        {
            const string validMask = @"^[a-zA-Z]{1,8}\d{0,6}L?$";

            if (string.IsNullOrEmpty(stationId) || Regex.IsMatch(stationId, validMask))
            {
                return stationId;
            }
            return string.Empty;
        }

        public async Task<ValidatePersonMessage> ValidatePerson(Person person)
        {
            if (person.IsLocked)
            {
                return ValidatePersonMessage.Unauthorized;
            }

            if (_passwordSettingProvider.GetIsExpirationEnabled(person.CompanyId) && _passwordManager.IsPasswordExpired(person))
            {
                return ValidatePersonMessage.PasswordExpired;
            }
            
            if (_passwordSettingProvider.IsChangeAfterFirstLoginRequired(person.CompanyId) && person.PasswordNeedsChange)
            {
                return ValidatePersonMessage.PasswordNeedsChange;
            }

            var checkResult = await _licenseService.CheckIfMaxConcurrentInterviewersCountExceeded(person.AgentType, person.CompanyId);
            if (!checkResult) return ValidatePersonMessage.ExceededMaximumCatiInterviewersCount;

            return ValidatePersonMessage.Success;
        }

        public (int companyId, int personId) GetAuthInfoFromHttpContext(HttpContext httpContext)
        {
            var companyId = int.Parse(httpContext.User.Claims.Single(x => x.Type == CompanyIdClaimType).Value);
            var personId = int.Parse(httpContext.User.Claims.Single(x => x.Type == PersonIdClaimType).Value);

            return (companyId, personId);
        }

        private void LogPersonNotFound(Company company, string personName)
        {
            using (_logger.BeginScope(LoggingFieldsProvider.GetAuthLoggingFields(company, personName)))
            {
                _logger.LogWarning($"Failed login attempt occured. Person not found.");
            }
        }
    }
}
