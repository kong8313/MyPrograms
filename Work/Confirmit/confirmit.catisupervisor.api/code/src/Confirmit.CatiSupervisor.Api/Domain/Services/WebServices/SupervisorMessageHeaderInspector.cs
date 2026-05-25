using System.ServiceModel;  
using System.ServiceModel.Channels;  
using System.ServiceModel.Dispatcher;  

namespace Confirmit.CatiSupervisor.Api.Domain.Services.WebServices;
  
public class SupervisorMessageHeaderInspector(string username) : IClientMessageInspector
{  
    private const string HeaderNamespace = "http://confirmit.com/2009/09/SupervisorMessageHeaderBehavior";  
    private const string HeaderName = "Username";

    public object BeforeSendRequest(ref Message request, IClientChannel channel)  
    {  
        var header = MessageHeader.CreateHeader(HeaderName, HeaderNamespace, username);  
        request.Headers.Add(header);  
        return null;  
    }  
  
    public void AfterReceiveReply(ref Message reply, object correlationState) { }  
}