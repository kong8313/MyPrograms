using System;
using System.ServiceModel;
using System.Threading.Tasks;
using Confirmit.Configuration;
using InstanceManagementService;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.WebServices
{
    public class MultimodeService
    {
        private readonly InstanceManagementServiceClient _service;
        private static string MultimodeWebServiceURL => ConfirmitConfiguration.GetStringValue("MultimodeWebServiceURL", string.Empty);
        public static bool IsCatiInContainer => MultimodeWebServiceURL.Equals("http://cati-backend-master/Rel/ManagementMultimodeInstance");

        public MultimodeService(string clusterSuffix)
        {
            string url;
            if (!string.IsNullOrEmpty(clusterSuffix))
            {
                url = $"http://cati-backend-master.{clusterSuffix}/Rel/ManagementMultimodeInstance";
            }
            else if (IsCatiInContainer)
            {
                url = "http://cati-backend-master/Rel/ManagementMultimodeInstance";
            }
            else
            {
                url = ConfirmitConfiguration.GetStringValue("MultimodeWebServiceURL", null);
            }
            
            var binding = url.StartsWith("https", StringComparison.OrdinalIgnoreCase)
                ? (HttpBindingBase)new BasicHttpsBinding()
                : new BasicHttpBinding();
            
            binding.SendTimeout = TimeSpan.FromMinutes(5);

            _service = new InstanceManagementServiceClient(
                binding,
                new EndpointAddress(url));
        }

        public async Task InitializeMultimodeInstanceAsync(int companyId)
        {
            await _service.RegisterSchedulingServiceInstanceAsync(companyId.ToString());
        }

        public async Task DeinitializeMultimodeInstanceAsync(int companyId)
        {
            await _service.UnregisterSchedulingServiceInstanceAsync(companyId.ToString());
        }
    }
}
