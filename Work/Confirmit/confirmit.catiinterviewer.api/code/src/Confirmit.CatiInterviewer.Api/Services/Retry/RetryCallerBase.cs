using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.Common.Exceptions;
using Confirmit.CatiInterviewer.Api.Services.Interfaces;
using Microsoft.Extensions.Logging;
using Polly;

namespace Confirmit.CatiInterviewer.Api.Services.Retry
{
    public abstract class RetryCallerBase : IRetryCaller
    {
        protected readonly ILogger _logger;

        protected RetryCallerBase(ILogger<RetryCallerBase> logger)
        {
            _logger = logger;
        }

        protected abstract TimeSpan[] GetRetryAttemptSpans();

        protected abstract PolicyBuilder<TResult> GetPolicyBuilder<TResult>();
        protected abstract PolicyBuilder GetPolicyBuilder();

        public async Task<TResult> CallAsync<TResult>(Func<Task<TResult>> apiCall, [CallerMemberName] string methodName = "")
        {
            var policy = GetPolicyBuilder<TResult>()
                .WaitAndRetryAsync(GetRetryAttemptSpans(), OnRetryAsync);

            try
            {
                return await policy.ExecuteAsync(async _ => await apiCall(), new Context(methodName));
            }
            catch (Exception e)
            {
                LogError(methodName, e);
                throw;
            }
        }

        public async Task CallAsync(Func<Task> apiCall, [CallerMemberName] string methodName = "")
        {
            var policy = GetPolicyBuilder()
                .WaitAndRetryAsync(GetRetryAttemptSpans().Length, i => GetRetryAttemptSpans()[i - 1], OnRetryAsync);

            try
            {
                await policy.ExecuteAsync(async _ => await apiCall(), new Context(methodName));
            }
            catch (DesktopConsoleConflictException e)
            {
                _logger.Log(LogLevel.Warning, e, e?.Message);
                throw;
            }
            catch (Exception e)
            {
                LogError(methodName, e);
                throw;
            }
        }

        protected Task OnRetryAsync<TResult>(DelegateResult<TResult> result, TimeSpan timespan, int retryCount,
            Context context)
        {
            if (result.Exception != null)
                LogWarning(context.OperationKey, retryCount, result.Exception);

            return Task.CompletedTask;
        }

        protected Task OnRetryAsync(Exception ex, TimeSpan timespan, int retryCount,
            Context context)
        {
            if (ex != null)
                LogWarning(context.OperationKey, retryCount, ex);

            return Task.CompletedTask;
        }

        protected void LogWarning(string methodName, int retryAttempt, Exception ex = null)
        {
            var message = GetMessage(methodName, ex, retryAttempt);
            _logger.Log(LogLevel.Warning, ex, message);
        }

        protected void LogError(string methodName, Exception ex)
        {
            var message = GetMessage(methodName, ex);
            _logger.Log(LogLevel.Error, ex, message);
        }

        private string GetMessage(string methodName, Exception ex, int? retryAttempt = null)
        {
            return retryAttempt.HasValue
                ? $"Retry #{retryAttempt} failed of {methodName}, due to {ex?.Message}."
                : $"All retries failed of {methodName}, due to {ex?.Message}.";
        }
    }
}