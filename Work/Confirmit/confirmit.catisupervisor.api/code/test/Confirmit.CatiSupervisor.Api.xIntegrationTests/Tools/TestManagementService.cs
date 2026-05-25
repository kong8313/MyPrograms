using System;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Services.WebServices;
using Confirmit.Configuration;
using ManagementMultimodeInstance;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Tools
{
    public class TestManagementService
    {
        private readonly ManagementServiceClient _service;

        public TestManagementService(int companyId, string clusterSuffix = null)
        {
            string url;
            if (!string.IsNullOrEmpty(clusterSuffix))
            {
                url = $"http://cati-backend-{companyId}.{clusterSuffix}/Rel/ManagementMultimodeInstance{companyId}";
            }
            else if (MultimodeService.IsCatiInContainer)
            {
                url = $"http://cati-backend-{companyId}/Rel/ManagementMultimodeInstance{companyId}";
            }
            else
            {
                var defaultUrl = ConfirmitConfiguration.GetStringValue(
                    "MultimodeWebServiceURL",
                    string.Empty);

                url = defaultUrl + companyId;
            }

            var binding = url.StartsWith("https", StringComparison.OrdinalIgnoreCase)
                ? GetBinding<BasicHttpsBinding>()
                : GetBinding<BasicHttpBinding>();

            var customBinding = new CustomBinding(binding);

            _service = new ManagementServiceClient(
                customBinding,
                new EndpointAddress(url));
        }

        private static HttpBindingBase GetBinding<T>() where T : HttpBindingBase, new()
        {
            HttpBindingBase binding = new T
            {
                MaxReceivedMessageSize = 16777216,
                ReaderQuotas = { MaxArrayLength = 2147483647, MaxStringContentLength = 5242880, MaxDepth = 128 }
            };

            return binding;
        }

        public async Task Telephony_Login(int dialerId, long campaignId, string agentId, string agentName, AgentType agentType, 
            string agentExtension, string userId, bool isPredictive, bool isLocal)
        {
            await _service.Telephony_LoginAsync(new Telephony_LoginRequest(
                dialerId, campaignId, agentId, agentName, agentType, 
                agentExtension, userId, isPredictive, isLocal, Array.Empty<KeyValuePairOfstringstring>()));
        }
        
        public async Task Telephony_Logout(int dialerId, long campaignId, bool isPredictive, string agentId)
        {
            await _service.Telephony_LogoutAsync(new Telephony_LogoutRequest(dialerId, campaignId, isPredictive, agentId));
        }
    }
}