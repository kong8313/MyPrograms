using System;
using System.ServiceModel;
using Confirmit.NetCore.Identity.Sdk.Clients.Exceptions;
using Microsoft.Extensions.Logging;
using Polly;

namespace Confirmit.CatiInterviewer.Api.Services.Retry
{
    public class WebServiceRetryCaller : RetryCallerBase
    {
        public WebServiceRetryCaller(ILogger<WebServiceRetryCaller> logger) : base(logger) { }

        protected static TimeSpan[] RetryAttemptSpans =
        {
            TimeSpan.FromSeconds(0.5),
            TimeSpan.FromSeconds(1),
            TimeSpan.FromSeconds(2),
            TimeSpan.FromSeconds(4),
            TimeSpan.FromSeconds(8)
        };
        
        protected override TimeSpan[] GetRetryAttemptSpans()
        {
            return RetryAttemptSpans;
        }
        
        protected override PolicyBuilder<TResult> GetPolicyBuilder<TResult>()
        {
            return Policy<TResult>
                .Handle<TimeoutException>()
                .Or<CommunicationException>()
                .Or<TrustedSubsystemAuthenticationException>();
        }

        protected override PolicyBuilder GetPolicyBuilder()
        {
            return Policy
                .Handle<TimeoutException>()
                .Or<CommunicationException>()
                .Or<TrustedSubsystemAuthenticationException>();
        }
    }
}