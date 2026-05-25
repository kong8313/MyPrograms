using System.ServiceModel.Channels;
using System.ServiceModel.Description;
using System.ServiceModel.Dispatcher;
using Confirmit.NetCore.Common;

namespace Confirmit.CatiInterviewer.Api.Services.Behaviors
{
    public class WcfLoggingHeadersBehavior: IEndpointBehavior
    {
        private readonly IConfirmitScopeContext _scopeContext;

        public WcfLoggingHeadersBehavior(IConfirmitScopeContext scopeContext)
        {
            _scopeContext = scopeContext;
        }

        public void AddBindingParameters(ServiceEndpoint endpoint, BindingParameterCollection bindingParameters)
        {
        }

        public void ApplyClientBehavior(ServiceEndpoint endpoint, ClientRuntime clientRuntime)
        {
            clientRuntime.ClientMessageInspectors.Add(new WcfMessageHeaderInspector(_scopeContext));
        }

        public void ApplyDispatchBehavior(ServiceEndpoint endpoint, EndpointDispatcher endpointDispatcher)
        {
        }

        public void Validate(ServiceEndpoint endpoint)
        {
        }
    }
}
