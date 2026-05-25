using System.ServiceModel.Channels;
using System.ServiceModel.Description;  
using System.ServiceModel.Dispatcher;  

namespace Confirmit.CatiSupervisor.Api.Domain.Services.WebServices;

public class SupervisorMessageHeaderBehavior(string username) : IEndpointBehavior
{
    public void ApplyClientBehavior(ServiceEndpoint endpoint, ClientRuntime clientRuntime)  
    {  
        clientRuntime.ClientMessageInspectors.Add(new SupervisorMessageHeaderInspector(username));
    }  
  
    public void AddBindingParameters(ServiceEndpoint endpoint, BindingParameterCollection bindingParameters) { }  
    public void ApplyDispatchBehavior(ServiceEndpoint endpoint, EndpointDispatcher endpointDispatcher) { }  
    public void Validate(ServiceEndpoint endpoint) { }  
}