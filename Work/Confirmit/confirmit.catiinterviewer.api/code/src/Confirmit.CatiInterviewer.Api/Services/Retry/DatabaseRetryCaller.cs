using System;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using Polly;

namespace Confirmit.CatiInterviewer.Api.Services.Retry
{
    public class DatabaseRetryCaller : RetryCallerBase
    {
        public DatabaseRetryCaller(ILogger<HttpRetryCaller> logger) : base(logger) { }

        protected static TimeSpan[] RetryAttemptSpans =
        {
            TimeSpan.FromSeconds(0.1),
            TimeSpan.FromSeconds(0.2),
            TimeSpan.FromSeconds(0.3)
        };
        
        protected override TimeSpan[] GetRetryAttemptSpans()
        {
            return RetryAttemptSpans;
        }

        protected override PolicyBuilder<TResult> GetPolicyBuilder<TResult>()
        {
            return Policy<TResult>
                .Handle<SqlException>();
        }

        protected override PolicyBuilder GetPolicyBuilder()
        {
            return Policy
                .Handle<SqlException>();
        }
    }
}