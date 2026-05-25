using System;
using System.Net;
using System.Net.Http;
using System.ServiceModel;
using Confirmit.NetCore.Identity.Sdk.Clients.Exceptions;
using Microsoft.Extensions.Logging;
using Polly;

namespace Confirmit.CatiInterviewer.Api.Services.Retry
{
    public class HttpRetryCaller : HttpRetryCallerBase
    {
        public HttpRetryCaller(ILogger<HttpRetryCaller> logger) : base(logger) { }

        protected override PolicyBuilder<TResult> GetPolicyBuilder<TResult>()
        {
            return Policy<TResult>
                .Handle<HttpRequestException>(IsTransientWebException)
                .Or<WebException>(IsTransientWebException)
                .Or<TimeoutException>()
                .Or<CommunicationException>()
                .Or<TrustedSubsystemAuthenticationException>();
        }

        protected override PolicyBuilder GetPolicyBuilder()
        {
            return Policy
                .Handle<HttpRequestException>(IsTransientWebException)
                .Or<WebException>(IsTransientWebException)
                .Or<TimeoutException>()
                .Or<CommunicationException>()
                .Or<TrustedSubsystemAuthenticationException>();
        }
    }
}