using System;
using System.Net;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.ServiceModel;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Polly;
using Refit;

namespace Confirmit.CatiInterviewer.Api.Services.Retry
{
    public class RefitRetryCaller : HttpRetryCallerBase
    {
        public RefitRetryCaller(ILogger<RefitRetryCaller> logger) : base(logger) { }

        private static PolicyBuilder<ApiResponse<TResult>> GetRefitPolicyBuilder<TResult>()
        {
            return Policy<ApiResponse<TResult>>
                .Handle<HttpRequestException>(IsTransientWebException)
                .Or<WebException>(IsTransientWebException)
                .Or<CommunicationException>()
                .OrResult(IsTransientStatusCode);
        }

        public async Task<ApiResponse<TResult>> CallAsync<TResult>(
            Func<Task<ApiResponse<TResult>>> apiCall,
            string externalService = "",
            [CallerMemberName] string methodName = "")
        {
            var policy = GetRefitPolicyBuilder<TResult>()
                .WaitAndRetryAsync(RetryAttemptSpans, OnRefitRetryAsync);

            try
            {
                var result = await policy.ExecuteAsync(async _ => await apiCall(), new Context(methodName));

                if (IsTransientStatusCode(result))
                {
                    LogError(methodName, result.Error, externalService, result.Error.RequestMessage.RequestUri?.ToString());
                    throw result.Error;
                }
                return result;
            }
            catch (Exception e) when
            (
                e is HttpRequestException rEx && IsTransientWebException(rEx) ||
                e is WebException wEx && IsTransientWebException(wEx) ||
                e is CommunicationException
            )
            {
                LogError(methodName, e, externalService);
                throw;
            }
        }

        private Task OnRefitRetryAsync<TResult>(DelegateResult<ApiResponse<TResult>> result, TimeSpan timespan, int retryCount,
            Context context)
        {
            if (!result.Result.IsSuccessStatusCode)
                LogWarning(context.OperationKey, retryCount, result.Result.Error);

            return OnRetryAsync(result, timespan, retryCount, context);
        }

        private static bool IsTransientStatusCode<TResponse>(ApiResponse<TResponse> response)
        {
            return IsTransientStatusCode(response.StatusCode);
        }

        private void LogError(string methodName, Exception ex, string externalServiceName, string requestURL = "")
        {
            var message = GetMessage(methodName, ex, externalServiceName, requestURL);
            _logger.Log(LogLevel.Error, ex, message, externalServiceName, requestURL);
        }

        private string GetMessage(string methodName, Exception ex, string externalServiceName, string requestURL = "")
        {
            return
$@"{methodName} failed when calling API '{externalServiceName}' 
Url: '{requestURL}' 
Error: {ex?.Message}";
        }

        protected override PolicyBuilder<TResult> GetPolicyBuilder<TResult>() => throw new NotImplementedException();
        protected override PolicyBuilder GetPolicyBuilder() => throw new NotImplementedException();
    }
}