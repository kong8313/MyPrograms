using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.Authorization;
using Confirmit.NetCore.Common;

namespace Confirmit.CatiInterviewer.Api.xIntegrationTests.Fixtures
{
    internal class ConsoleHttpClientHandler : DelegatingHandler
    {
        private ConsoleTokenProvider _consoleTokenProvider;
        private IConfirmitTokenService _confirmitTokenService;

        public ConsoleHttpClientHandler(IServiceProvider serviceProvider)
        {
            _consoleTokenProvider = (ConsoleTokenProvider)serviceProvider.GetService(typeof(ConsoleTokenProvider));
            _confirmitTokenService = (IConfirmitTokenService)serviceProvider.GetService(typeof(IConfirmitTokenService));


        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            // See if the request has an authorize header
            var token = _consoleTokenProvider.Token;
            if (token != null)
            {
                request.Headers.Add(AuthorizedInterviewerRequirementHandler.InterviewerTokenHeaderName, token);
            }

            token = _confirmitTokenService.GetToken();
            if( token != null )
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }

            return await base.SendAsync(request, cancellationToken).ConfigureAwait(false);
        }
    }
}