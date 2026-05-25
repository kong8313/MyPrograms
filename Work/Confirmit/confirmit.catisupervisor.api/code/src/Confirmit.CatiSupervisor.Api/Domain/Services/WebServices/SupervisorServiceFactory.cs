using System;
using System.ServiceModel;
using System.ServiceModel.Channels;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Confirmit.CatiSupervisor.Api.Infrastructure.Settings;
using Confirmit.Configuration;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using MultimodeSupervisorService;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.WebServices
{
    public class SupervisorServiceFactory
    {
        private readonly UrlSettingsProvider _urlSettingsProvider;
        private readonly IUserInfoProvider _userInfoProvider;

        public SupervisorServiceFactory(IUserInfoProvider userInfoProvider, IOptions<UrlSettingsProvider> urlSettings)
        {
            _userInfoProvider = userInfoProvider;
            _urlSettingsProvider = urlSettings.Value;
        }

        public ISupervisorService CreateForCurrentCompany()
        {
            return Create(_userInfoProvider.CompanyId);
        }

        public ISupervisorService Create(int companyId)
        {
            string url;
            if (!string.IsNullOrEmpty(_urlSettingsProvider.ClusterSuffix))
            {
                url = $"http://cati-backend-{companyId}.{_urlSettingsProvider.ClusterSuffix}/Rel/SupervisorMultimodeInstance{companyId}";
            }
            else if (MultimodeService.IsCatiInContainer)
            {
                url = $"http://cati-backend-{companyId}.horizons/Rel/SupervisorMultimodeInstance{companyId}";
            }
            else
            {
                var baseUrl = ConfirmitConfiguration.GetStringValue(
                    "MultimodeWebServiceURL",
                    string.Empty).Replace("ManagementMultimodeInstance", "SupervisorMultimodeInstance");

                url = baseUrl + companyId;
            }

            var binding = url.StartsWith("https", StringComparison.OrdinalIgnoreCase)
                ? GetBinding<BasicHttpsBinding>()
                : GetBinding<BasicHttpBinding>();

            var customBinding = new CustomBinding(binding);
            
            var client = new supervisorServiceClient(customBinding, new EndpointAddress(url));
            client.Endpoint.EndpointBehaviors.Add(new SupervisorMessageHeaderBehavior(_userInfoProvider.UserName));  
            return client;
        }

        private static HttpBindingBase GetBinding<T>() where T : HttpBindingBase, new()
        {
            HttpBindingBase binding = new T
            {
                MaxReceivedMessageSize = 256 * 1024 * 1024,
                ReaderQuotas = { MaxArrayLength = 2147483647, MaxStringContentLength = 5242880, MaxDepth = 128 }
            };

            return binding;
        }
    }
}
