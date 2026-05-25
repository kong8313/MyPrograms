using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.CatiInterviewer.Api.DAL.Models;
using Confirmit.CatiInterviewer.Api.Logging;
using Confirmit.CatiInterviewer.Api.Services.ActivityLogging;
using Confirmit.CatiInterviewer.Api.Services.Providers;
using Confirmit.CatiInterviewer.WorkflowEngine.Interfaces;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;
using Microsoft.Extensions.Logging;

namespace Confirmit.CatiInterviewer.Api.Services
{
    public class LoginAttemptManager
    {
        private readonly ILogger<LoginAttemptManager> _logger;
        private readonly IPersonQueries _personQueries;
        private readonly AuthSettingsProvider _settingsProvider;
        private readonly ActivityLoggerHelper _activityLoggerHelper;

        public LoginAttemptManager(ILogger<LoginAttemptManager> logger, IPersonQueries personQueries, AuthSettingsProvider settingsProvider, ActivityLoggerHelper activityLoggerHelper)
        {
            _logger = logger;
            _personQueries = personQueries;
            _settingsProvider = settingsProvider;
            _activityLoggerHelper = activityLoggerHelper;
        }

        public async Task ProcessLoginAttempt(Company company, Person person, bool isPasswordValid)
        {
            var failedLoginAttempts = await _personQueries.GetFailedLoginAttempts(company.Id, person.Id);

            if (FailedLoginAttemptsExceededMaximum(failedLoginAttempts, person.CompanyId))
            {
                await LockPerson(person, company, failedLoginAttempts);
            }
            else if (!person.IsLocked)
            {
                if (isPasswordValid)
                {
                    await _personQueries.SetFailedLoginAttempts(company.Id, person.Id, 0);
                }
                else
                {
                    await SetFailedLoginAttempts(person, company, failedLoginAttempts + 1);
                }
            }
        }

        private bool FailedLoginAttemptsExceededMaximum(int failedLoginAttempts, int companyId)
        {
            if (_settingsProvider.GetAccountLockingEnabled(companyId))
            {
                return failedLoginAttempts >= _settingsProvider.GetMaxFailedLoginAttempts(companyId);
            }
            else
            {
                return failedLoginAttempts >= _settingsProvider.GetMaxFailedLoginAttemptsForced(companyId);
            }
        }

        private async Task SetFailedLoginAttempts(Person person, Company company, int failedLoginAttempts)
        {
            await _personQueries.SetFailedLoginAttempts(person.CompanyId, person.Id, failedLoginAttempts);

            if (FailedLoginAttemptsExceededMaximum(failedLoginAttempts, person.CompanyId))
            {
                await LockPerson(person, company, failedLoginAttempts);
            }
            else
            {
                LogFailedLoginAttempt(person, company, failedLoginAttempts);
            }
        }

        private async Task LockPerson(Person person, Company company, int failedLoginAttempts)
        {
            DateTime lockedDate = DateTime.UtcNow;

            await _personQueries.LockPerson(person.CompanyId, person.Id, true, lockedDate);
            LogPersonIsLocked(person, company, failedLoginAttempts);
        }

        private void LogFailedLoginAttempt(Person person, Company company, int failedLoginAttempts)
        {
            using (_logger.BeginScope(LoggingFieldsProvider.GetAuthLoggingFields(company, person)))
            {
                _logger.LogWarning($"Failed login attempt occured. Password is incorrect. Current number of failed login attempts: '{failedLoginAttempts}'.");
            }

            _activityLoggerHelper.LogActivityNow(
                ActivityEventType.InterviewerLoginFailed,
                ActivityEventNames.InterviewerLoginFailed,
                company.Id,
                person.Id,
                new Dictionary<string, string>
                {
                    ["FailedLoginAttempts"] = failedLoginAttempts.ToString()
                });
        }

        private void LogPersonIsLocked(Person person, Company company, int failedLoginAttempts)
        {
            using (_logger.BeginScope(LoggingFieldsProvider.GetAuthLoggingFields(company, person)))
            {
                _logger.LogWarning($"User account has been locked after exceeding the maximum amount of failed login attempts of '{failedLoginAttempts}'.");
            }

            _activityLoggerHelper.LogActivityNow(
                ActivityEventType.InterviewerLocked,
                ActivityEventNames.InterviewerLocked,
                company.Id,
                person.Id,
                new Dictionary<string, string>
                {
                    ["FailedLoginAttempts"] = failedLoginAttempts.ToString(),
                    ["Reason"] = "ExceededMaxFailedLoginAttempts"
                });
        }
    }
}