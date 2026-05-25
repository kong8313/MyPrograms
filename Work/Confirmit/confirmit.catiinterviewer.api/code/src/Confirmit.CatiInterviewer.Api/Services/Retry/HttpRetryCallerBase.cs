using System;
using System.Net;
using System.Net.Http;
using Microsoft.Extensions.Logging;

namespace Confirmit.CatiInterviewer.Api.Services.Retry
{
    /// <summary>
    ///     Based on
    ///     https://stashosl.firmglobal.com/projects/nuget/repos/confirmit.rest.client/browse/code/src/Confirmit.Rest.Client/Http/Handlers/RetryHandler.cs
    /// </summary>
    public abstract class HttpRetryCallerBase : RetryCallerBase
    {
        protected HttpRetryCallerBase(ILogger<HttpRetryCallerBase> logger) : base(logger) { }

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
        
        protected static bool IsTransientWebException(HttpRequestException exception)
        {
            // On all platforms except Windows .NET Standard the InnerException is a WebException with a related status
            if (!(exception.InnerException is WebException webException))
                return false;

            return IsTransientWebExceptionStatus(webException.Status);
        }

        protected static bool IsTransientWebException(WebException exception)
        {
            return IsTransientWebExceptionStatus(exception.Status);
        }

        protected static bool IsTransientWebExceptionStatus(WebExceptionStatus status)
        {
            // ReSharper disable once SwitchStatementMissingSomeCases this is done by design
            switch (status)
            {
                case WebExceptionStatus.SendFailure:
                case WebExceptionStatus.ReceiveFailure:
                case WebExceptionStatus.ConnectFailure:
                case WebExceptionStatus.NameResolutionFailure:
                case WebExceptionStatus.RequestCanceled:
                case WebExceptionStatus.ConnectionClosed:
                case WebExceptionStatus.ProxyNameResolutionFailure:
                case WebExceptionStatus.KeepAliveFailure:
                case WebExceptionStatus.Timeout:
                case WebExceptionStatus.Pending:
                    return true;
                default:
                    return false;
            }
        }

        protected static bool IsTransientStatusCode(HttpStatusCode statusCode)
        {
            return statusCode == HttpStatusCode.InternalServerError ||
                   statusCode == HttpStatusCode.GatewayTimeout ||
                   statusCode == HttpStatusCode.RequestTimeout ||
                   statusCode == HttpStatusCode.ServiceUnavailable ||
                   statusCode == HttpStatusCode.BadGateway;
        }
    }
}