using System;
using System.Security.Cryptography.X509Certificates;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Description;
using System.ServiceModel.Dispatcher;
using System.ServiceModel.Security;
using Confirmit.Configuration;
using Confirmit.Configuration.Bootstrap;
using ConfirmitCatiSupervisor.Api.xIntegrationTests;
using SupervisorServiceTestFramework;

namespace Confirmit.NetCore.Cati.TestFramework.SystemBuilder.Services
{
    public class SupervisorMessageHeaderInspector : IClientMessageInspector
    {
        /// <summary>
        /// The namespace to create message header with.
        /// </summary>
        private const string Namespace = "http://confirmit.com/2009/09/SupervisorMessageHeaderBehavior";

        /// <summary>
        /// The name of a custom header.
        /// </summary>
        private const string Name = "Username";

        /// <summary>
        /// Adds the user name as a custom header to the WCF message.
        /// </summary>
        /// <param name="request">The message to be sent to the service.</param>
        /// <param name="channel">The WCF client object channel.</param>
        /// <returns>
        /// The object that is returned as the <paramref name="correlationState "/>argument of the <see cref="M:System.ServiceModel.Dispatcher.IClientMessageInspector.AfterReceiveReply(System.ServiceModel.Channels.Message@,System.Object)"/> method. This is null if no correlation state is used.The best practice is to make this a <see cref="T:System.Guid"/> to ensure that no two <paramref name="correlationState"/> objects are the same.
        /// </returns>
        public object BeforeSendRequest(ref System.ServiceModel.Channels.Message request, IClientChannel channel)
        {
            string currentContextUserName = null;//Thread.CurrentPrincipal.Identity.Name;

            var userNameHeader = MessageHeader.CreateHeader(Name, Namespace, currentContextUserName);

            request.Headers.Add(userNameHeader);

            return null;
        }

        /// <summary>
        /// Enables inspection or modification of a message after a reply message is received but prior to passing it back to the client application.
        /// </summary>
        /// <param name="reply">The message to be transformed into types and handed back to the client application.</param>
        /// <param name="correlationState">Correlation state data.</param>
        public void AfterReceiveReply(ref System.ServiceModel.Channels.Message reply, object correlationState)
        {
        }
    }

    public class SupervisorMessageHeaderBehavior : IEndpointBehavior
    {
        public void AddBindingParameters(ServiceEndpoint endpoint, BindingParameterCollection bindingParameters)
        {
        }

        public void ApplyClientBehavior(ServiceEndpoint endpoint, ClientRuntime clientRuntime)
        {
            clientRuntime.ClientMessageInspectors.Add(new SupervisorMessageHeaderInspector());
        }

        public void ApplyDispatchBehavior(ServiceEndpoint endpoint, EndpointDispatcher endpointDispatcher)
        {
        }

        public void Validate(ServiceEndpoint endpoint)
        {
        }
    }

    public class CatiWebServices
    {
        private const int ManagenemtServiceTimeout = 10; // in minutes
        public static string MultimodeWebServiceURL = ConfirmitConfiguration.GetStringValue("MultimodeWebServiceURL", String.Empty);

        private bool _httpsForMultimodeInternalServices => MultimodeWebServiceURL.StartsWith("https", StringComparison.OrdinalIgnoreCase);

        private CustomBinding GetCustomBinding()
        {
            HttpBindingBase bindingBase;
            CustomBinding binding;
            var timeout = TimeSpan.FromMinutes(ManagenemtServiceTimeout);

            if (_httpsForMultimodeInternalServices)
            {
                bindingBase = new BasicHttpsBinding
                {
                    CloseTimeout = timeout,
                    OpenTimeout = timeout,
                    SendTimeout = timeout,
                    MaxReceivedMessageSize = 16777216,
                    ReaderQuotas = { MaxArrayLength = 2147483647, MaxStringContentLength = 5242880, MaxDepth = 128 }
                };

                binding = new CustomBinding(bindingBase);
                //binding.Elements.Find<HttpsTransportBindingElement>().KeepAliveEnabled = false;
            }
            else
            {
                bindingBase = new BasicHttpBinding
                {
                    CloseTimeout = timeout,
                    OpenTimeout = timeout,
                    SendTimeout = timeout,
                    MaxReceivedMessageSize = 16777216,
                    ReaderQuotas = { MaxArrayLength = 2147483647, MaxStringContentLength = 5242880, MaxDepth = 128 }
                };

                binding = new CustomBinding(bindingBase);
                //binding.Elements.Find<HttpTransportBindingElement>().KeepAliveEnabled = false;
            }
            return binding;
        }

        /// <summary>
        /// Gets the instance of multimode management service client for specified company ID.
        /// </summary>
        /// <param name="companyId">The company id to get service for.</param>
        /// <returns>Instance of multimode management service client.</returns>
        public IManagementService GetMultimodeManagementService(int companyId)
        {
            var binding = GetCustomBinding();
            string url;
            if (IsCatiInContainer)
            {
                url = $"http://cati-backend-{companyId}/Rel/ManagementMultimodeInstance{companyId}";
            }
            else
            {
                url = MultimodeWebServiceURL + companyId;
            }
            var endpointAddress = new EndpointAddress(url);

            var factory = new ChannelFactory<IManagementService>(binding, endpointAddress);

            factory.Endpoint.EndpointBehaviors.Add(new SupervisorMessageHeaderBehavior());

            return factory.CreateChannel();
        }

        public static bool IsCatiInContainer => BootstrapConfig.IsContainerEnvironment;

        public InstanceManagementServiceClient GetMultimodeInstanceService()
        {
            var binding = MultimodeWebServiceURL.StartsWith("https", StringComparison.OrdinalIgnoreCase)
                ? (HttpBindingBase)new BasicHttpsBinding()
                : new BasicHttpBinding();

            return new InstanceManagementServiceClient(binding, new EndpointAddress(MultimodeWebServiceURL));
        }

        public supervisorServiceClient GetMultimodeSupervisorService(int companyId)
        {
            var binding = MultimodeWebServiceURL.StartsWith("https", StringComparison.OrdinalIgnoreCase)
                ? (HttpBindingBase)new BasicHttpsBinding()
                : new BasicHttpBinding();

            string url;
            if (IsCatiInContainer)
            {
                url = $"http://cati-backend-{companyId}/Rel/SupervisorMultimodeInstance{companyId}";
            }
            else
            {
                url = MultimodeWebServiceURL.Replace("ManagementMultimodeInstance", "SupervisorMultimodeInstance") + companyId;
            }

            var service = new supervisorServiceClient(binding, new EndpointAddress(url));

            service.ClientCredentials.ServiceCertificate.SslCertificateAuthentication =
                new X509ServiceCertificateAuthentication()
                {
                    CertificateValidationMode = X509CertificateValidationMode.None,
                    RevocationMode = X509RevocationMode.NoCheck
                };

            return service;
        }
    }
}
