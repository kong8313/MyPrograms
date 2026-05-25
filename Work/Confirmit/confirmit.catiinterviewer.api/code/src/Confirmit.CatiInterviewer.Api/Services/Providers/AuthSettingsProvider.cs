using System;
using Confirmit.CatiInterviewer.WorkflowEngine.Interfaces;

namespace Confirmit.CatiInterviewer.Api.Services.Providers
{
    public class AuthSettingsProvider
    {
        private readonly IConfigurationService _configurationService;

        public AuthSettingsProvider(IConfigurationService configurationService)
        {
            _configurationService = configurationService;
        }

        public int GetMaxFailedLoginAttempts(int companyId)
        {
            var result = _configurationService.GetSetting("AccountLocking.MaxFailedLoginAttempts", companyId);
            return Convert.ToInt32(result);
        }

        public int GetMaxFailedLoginAttemptsForced(int companyId)
        {
            var result = _configurationService.GetSetting("AccountLocking.MaxFailedLoginAttemptsForced", companyId);
            return Convert.ToInt32(result);
        }

        public bool GetAccountLockingEnabled(int companyId)
        {
            var result = _configurationService.GetSetting("AccountLocking.Enabled", companyId);
            return Convert.ToBoolean(result);
        }
    }
}
