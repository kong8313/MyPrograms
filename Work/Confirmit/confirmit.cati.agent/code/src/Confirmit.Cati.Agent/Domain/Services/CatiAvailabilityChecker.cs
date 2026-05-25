using Confirmit.Configuration;

namespace Confirmit.Cati.Agent.Domain.Services
{
    public class CatiAvailabilityChecker : ICatiAvailabilityChecker
    {
        public bool IsAvailable()
        {
            var multimodeBaseUrl = ConfirmitConfiguration.GetStringValue("MultimodeBaseURL", string.Empty);
            return !string.IsNullOrEmpty(multimodeBaseUrl) && !string.IsNullOrEmpty(ConfigSettings.CatiSqlServerName);
        }
    }
}