using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Confirmit.NetCore.Common;
using Confirmit.NetCore.Rest;

namespace Confirmit.CatiInterviewer.Api.Services.Handlers
{
    public class ConfirmitHttpClientHandler : AuthenticatedHttpClientHandler
    {
        private readonly IConfirmitScopeContext _scopeContext;
        public ConfirmitHttpClientHandler(Func<Task<string>> getToken, IConfirmitScopeContext scopeContext) : base(getToken)
        {
            _scopeContext = scopeContext;
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            request.Headers.TryAddWithoutValidation(ConfirmitHeaders.CorrelationId, _scopeContext.CorrelationId);
            request.Headers.TryAddWithoutValidation(ConfirmitHeaders.InitiatingService, _scopeContext.InitiatingService);
            request.Headers.TryAddWithoutValidation(ConfirmitHeaders.ReferrerService, _scopeContext.ApplicationName);

            return await base.SendAsync(request, cancellationToken);
        }
    }
}