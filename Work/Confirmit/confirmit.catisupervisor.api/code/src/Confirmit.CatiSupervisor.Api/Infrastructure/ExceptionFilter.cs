using System;
using System.Net;
using System.Text;
using Confirmit.CatiSupervisor.Api.Common;
using Confirmit.NetCore.Common;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Logging;
using Microsoft.Net.Http.Headers;
using Microsoft.OData;
using Newtonsoft.Json;

namespace Confirmit.CatiSupervisor.Api.Infrastructure
{
    public class ExceptionFilter : IExceptionFilter
    {
        public void OnException(ExceptionContext context)
        {
            var exception = context.Exception;
            if (exception is AggregateException aggregateException)
                exception = aggregateException.InnerException;

            if (ShouldLogException(exception))
                LogException(context);

            context.HttpContext.Request.Headers["Accept"] = "application/json";
            context.Result = exception switch {
                ApiException e => new ObjectResult(e.Message) { StatusCode = (int)e.StatusCode },
                ODataException e => new BadRequestObjectResult(e.Message),
                UserMessageException e => new BadRequestObjectResult(e.FailedRequestReason),
                OperationCanceledException e => new ObjectResult(e.Message) { StatusCode = (int)HttpStatusCode.RequestTimeout },
                _ => context.Result
            };
        }

        private bool ShouldLogException(Exception exception)
        {
            return exception switch {
                ApiException _ => false,
                ODataException _ => false,
                UserMessageException _ => false,
                OperationCanceledException _ => false,
                _ => true
            };
        }

        private void LogException(ExceptionContext context)
        {
            var logger = (ILogger<ExceptionFilter>)context.HttpContext.RequestServices.GetService(typeof(ILogger<ExceptionFilter>));
            logger?.LogError(context.Exception, "Unhandled exception has occured.");

            var cc = (IConfirmitScopeContext)context.HttpContext.RequestServices.GetService(typeof(IConfirmitScopeContext));
            context.Result = new ContentResult {
                Content = JsonConvert.SerializeObject(new { cc?.CorrelationId }),
                ContentType = new MediaTypeHeaderValue("application/json") {
                    Encoding = Encoding.UTF8
                }.ToString(),
                StatusCode = (int)HttpStatusCode.InternalServerError
            };
        }
    }
}