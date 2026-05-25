using System;
using System.ServiceModel;
using System.ServiceModel.Channels;
using Confirmit.CatiInterviewer.Api.Services.Behaviors;
using Confirmit.CatiInterviewer.Api.Services.Interfaces;
using Confirmit.CatiInterviewer.Api.Services.Providers;
using Confirmit.Configuration;
using Confirmit.NetCore.Common;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using MultimideManagmentService;
using SupervisorService;

namespace Confirmit.CatiInterviewer.Api.Services.Factories
{
    public class MultimodeServiceFactory: IMultimodeServiceFactory
    {
        public static string MultimodeWebServiceURL => ConfirmitConfiguration.GetStringValue("MultimodeWebServiceURL", string.Empty);
        public static bool IsCatiInContainer => MultimodeWebServiceURL.Equals("http://cati-backend-master/Rel/ManagementMultimodeInstance");
        private readonly IConfirmitScopeContext _scopeContext;
        private readonly UrlSettingsProvider _urlSettingsProvider;

        public MultimodeServiceFactory(IConfirmitScopeContext scopeContext, IOptions<UrlSettingsProvider> urlSettings)
        {
            _scopeContext = scopeContext;
            _urlSettingsProvider = urlSettings.Value;
        }

        public ISupervisorService CreateSupervisorService(int companyId)
        {
            string url;
            if (!string.IsNullOrEmpty(_urlSettingsProvider.ClusterSuffix))
            {
                url = $"http://cati-backend-{companyId}.{_urlSettingsProvider.ClusterSuffix}/Rel/SupervisorMultimodeInstance{companyId}";
            }
            else if (IsCatiInContainer)
            {
                url = $"http://cati-backend-{companyId}/Rel/SupervisorMultimodeInstance{companyId}";
            }
            else
            {
                var baseUrl = MultimodeWebServiceURL.Replace("ManagementMultimodeInstance", "SupervisorMultimodeInstance");
                url = baseUrl + companyId;
            }

            var binding = url.StartsWith("https", StringComparison.OrdinalIgnoreCase)
                ? GetBinding<BasicHttpsBinding>()
                : GetBinding<BasicHttpBinding>();

            var customBinding = new CustomBinding(binding);

            var supervisorServiceClient = new supervisorServiceClient(
                customBinding,
                new EndpointAddress(url));
            supervisorServiceClient.Endpoint.EndpointBehaviors.Add(new WcfLoggingHeadersBehavior(_scopeContext));

            return supervisorServiceClient;
        }

        public IMultimodeManagementService CreateManagementService(int companyId)
        {
            return CreateMultimodeManagementService(companyId);
        }

        public ITelephonyManagementService CreateTelephonyManagementService(int companyId)
        {
            return CreateMultimodeManagementService(companyId);
        }

        private ManagementServiceClient CreateMultimodeManagementService(int companyId)
        {
            string url;
            if (!string.IsNullOrEmpty(_urlSettingsProvider.ClusterSuffix))
            {
                url = $"http://cati-backend-{companyId}.{_urlSettingsProvider.ClusterSuffix}/Rel/ManagementMultimodeInstance{companyId}";
            } else if (IsCatiInContainer)
            {
                url = $"http://cati-backend-{companyId}/Rel/ManagementMultimodeInstance{companyId}";
            }
            else
            {
                url = MultimodeWebServiceURL + companyId;
            }

            var binding = url.StartsWith("https", StringComparison.OrdinalIgnoreCase)
                ? GetBinding<BasicHttpsBinding>()
                : GetBinding<BasicHttpBinding>();

            var customBinding = new CustomBinding(binding);

            var managementServiceClient = new ManagementServiceClient(
                customBinding,
                new EndpointAddress(url));
            managementServiceClient.Endpoint.EndpointBehaviors.Add(new WcfLoggingHeadersBehavior(_scopeContext));

            return managementServiceClient;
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
    }
}
