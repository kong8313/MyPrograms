using Confirmit.CatiInterviewer.Api.Services.Interfaces;
using Confirmit.Configuration;

namespace Confirmit.CatiInterviewer.Api.Services
{
    public class ConfirmitConfigurationService : IConfirmitConfigurationService
    {
        public string GetConfirmitUrl()
        {
            return ConfirmitConfiguration.ConfirmitUrl;
        }

        public string GetWebCatiConsoleDomain()
        {
            return ConfirmitConfiguration.GetStringValue("WebCATIConsoleDomain", string.Empty);
        }
        
        public string GetMultimodeBaseURL()
        {
            return ConfirmitConfiguration.GetStringValue("MultimodeBaseURL", string.Empty);
        }
        
        public string DeployUrl()
        {
            return ConfirmitConfiguration.GetStringValue("DeployURL", "").TrimEnd('/');
        }

        public bool EnforceSslOnSite()
        {
            return ConfirmitConfiguration.EnforceSslOnSite;
        }
    }
}
