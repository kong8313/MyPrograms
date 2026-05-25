using System;
using Confirmit.CatiInterviewer.WorkflowEngine.Interfaces;

namespace Confirmit.CatiInterviewer.Api.Services.Providers
{
    public class PasswordSettingsProvider
    {
        private readonly IConfigurationService _configurationService;

        public PasswordSettingsProvider(IConfigurationService configurationService)
        {
            _configurationService = configurationService;
        }

        public int GetPasswordExpirationPeriodInDays(int companyId)
        {
            var result = _configurationService.GetSetting("InterviewerPassword.ExpirationPeriodInDays", companyId);
            return Convert.ToInt32(result);
        }

        public bool GetIsComplexPasswordEnforced(int companyId)
        {
            var result = _configurationService.GetSetting("InterviewerPassword.IsComplexPasswordEnforced", companyId);
            return Convert.ToBoolean(result);
        }

        public bool GetIsExpirationEnabled(int companyId)
        {
            var result = _configurationService.GetSetting("InterviewerPassword.IsExpirationEnabled", companyId);
            return Convert.ToBoolean(result);
        }

        public bool GetIsMinimumPasswordLengthEnforced(int companyId)
        {
            var result = _configurationService.GetSetting("InterviewerPassword.IsMinimumPasswordLengthEnforced", companyId);
            return Convert.ToBoolean(result);
        }

        public bool GetIsResetToSamePasswordEnabled(int companyId)
        {
            var result = _configurationService.GetSetting("InterviewerPassword.IsResetToSamePasswordEnabled", companyId);
            return Convert.ToBoolean(result);
        }

        public int GetMinimumPasswordLength(int companyId)
        {
            var result = _configurationService.GetSetting("InterviewerPassword.MinimumPasswordLength", companyId);
            return Convert.ToInt32(result);
        }
        
        public bool IsChangeAfterFirstLoginRequired(int companyId)
        {
            var result = _configurationService.GetSetting("InterviewerPassword.IsChangeAfterFirstLoginRequired", companyId, "False");
            return Convert.ToBoolean(result);
        }
    }
}
