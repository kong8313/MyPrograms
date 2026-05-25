using System.Net;
using System.Text;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.Controllers;
using Confirmit.NetCore.Common;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Net.Http.Headers;
using Newtonsoft.Json;

namespace Confirmit.CatiInterviewer.Api
{
    internal class ExceptionLoggerFilter : IExceptionFilter, IAsyncExceptionFilter
    {
        public Task OnExceptionAsync(ExceptionContext context)
        {
            Process(context);
            return Task.CompletedTask;
        }

        public void OnException(ExceptionContext context)
        {
            Process(context);
        }

        private void Process(ExceptionContext context)
        {
            var logger = context.HttpContext.RequestServices.GetService<ILogger<ExceptionLoggerFilter>>();
            if (logger != null)
                using (logger.BeginScopeFromContext(context.HttpContext))
                {
                    logger.LogError(context.Exception, "Unhandled exception has occurred.");
                }

            var cc = (IConfirmitScopeContext)context.HttpContext.RequestServices.GetService(typeof(IConfirmitScopeContext));
            context.Result = new ContentResult
            {
                Content = JsonConvert.SerializeObject(new { cc?.CorrelationId }),
                ContentType = new MediaTypeHeaderValue("application/json")
                {
                    Encoding = Encoding.UTF8
                }.ToString(),
                StatusCode = (int)HttpStatusCode.InternalServerError
            };
        }
    }
}