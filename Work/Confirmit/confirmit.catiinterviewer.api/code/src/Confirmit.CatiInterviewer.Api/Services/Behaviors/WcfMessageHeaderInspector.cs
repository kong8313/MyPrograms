using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Dispatcher;
using Confirmit.Common;
using Confirmit.NetCore.Common;
using Confirmit.NetCore.Rest;
using Microsoft.Extensions.DependencyInjection;

namespace Confirmit.CatiInterviewer.Api.Services.Behaviors
{
    public class WcfMessageHeaderInspector: IClientMessageInspector
    {
        private readonly IConfirmitScopeContext _scopeContext;
        private const string HeadersNamespace = "https://www.confirmit.com/InterviewerApi/WcfMessageHeaderInspector";

        public WcfMessageHeaderInspector(IConfirmitScopeContext scopeContext)
        {
            _scopeContext = scopeContext;
        }

        public void AfterReceiveReply(ref Message reply, object correlationState)
        {
        }

        public object BeforeSendRequest(ref Message request, IClientChannel channel)
        {
            var correlationIdHeader = MessageHeader.CreateHeader(ConfirmitHeaders.CorrelationId, HeadersNamespace, _scopeContext.CorrelationId);
            var referrerServiceHeader = MessageHeader.CreateHeader(ConfirmitHeaders.ReferrerService, HeadersNamespace, _scopeContext.ReferrerService);
            var initiatingServiceHeader = MessageHeader.CreateHeader(ConfirmitHeaders.InitiatingService, HeadersNamespace, _scopeContext.InitiatingService);
            request.Headers.Add(correlationIdHeader);
            request.Headers.Add(referrerServiceHeader);
            request.Headers.Add(initiatingServiceHeader);
            return null;
        }
    }
}
