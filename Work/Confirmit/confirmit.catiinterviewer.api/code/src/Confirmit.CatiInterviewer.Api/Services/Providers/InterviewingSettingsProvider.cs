using System;
using Confirmit.CatiInterviewer.WorkflowEngine.Interfaces;

namespace Confirmit.CatiInterviewer.Api.Services.Providers
{
    public class InterviewingSettingsProvider
    {
        private readonly IConfigurationService _configurationService;

        public InterviewingSettingsProvider(IConfigurationService configurationService)
        {
            _configurationService = configurationService;
        }

        public int GetInterviewsCountShownInManualMode(int companyId)
        {
            var result = _configurationService.GetSetting("Console.InterviewsCountShownInManualMode", companyId);
            return Convert.ToInt32(result);
        }

        public string GetCompanyLogoUrl(int companyId)
        {
            var result = _configurationService.GetSettingWithNoCache("Console.CompanyLogoUrl", companyId);
            return Convert.ToString(result);
        }

        public bool GetOrderInterviewsByPriority(int companyId)
        {
            var result = _configurationService.GetSetting("Console.OrderInterviewsByPriority", companyId, "True");
            return Convert.ToBoolean(result);
        }

        public bool GetEnableInterviewsRandomization(int companyId)
        {
            var result = _configurationService.GetSetting("Console.EnableInterviewsRandomization", companyId, "False");
            return Convert.ToBoolean(result);
        }
        
        public int GetRandomizationInterviewCount(int companyId)
        {
            var result = _configurationService.GetSetting("Console.RandomizationInterviewCount", companyId, "25000");
            return Convert.ToInt32(result);
        }
        
        public bool GetManualCallsInsideShiftOnly(int companyId)
        {
            var result = _configurationService.GetSetting("Console.ManualCallsInsideShiftOnly", companyId, "False");
            return Convert.ToBoolean(result);
        }
    }
}