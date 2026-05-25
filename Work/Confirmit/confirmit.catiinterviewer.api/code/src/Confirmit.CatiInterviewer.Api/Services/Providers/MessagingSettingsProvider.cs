using Confirmit.CatiInterviewer.WorkflowEngine.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Confirmit.CatiInterviewer.Api.Services.Providers
{
    public class MessagingSettingsProvider
    {
        private readonly IConfigurationService _configurationService;

        public MessagingSettingsProvider(IConfigurationService configurationService)
        {
            _configurationService = configurationService;
        }

        public bool GetIsMessagingEnabled(int companyId)
        {
            var result = _configurationService.GetSetting("Console.EnableMessageFormToolbarButton", companyId);
            return Convert.ToBoolean(result);
        }

        public bool GetIsTwoWayMessagingEnabled(int companyId)
        {
            var result = _configurationService.GetSetting("Console.EnableTwoWayMessaging", companyId);
            return Convert.ToBoolean(result);
        }
    }
}
