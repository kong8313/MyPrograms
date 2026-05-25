using System;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.Controllers;
using Confirmit.CatiInterviewer.Api.Services;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Services;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Confirmit.CatiInterviewer.Api.Logging
{
    public class LoggingScopeAttribute : ActionFilterAttribute
    {
        public override async Task OnActionExecutionAsync(
            ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var state = await GetDispatcher(context).GetAsync();
            context.HttpContext.Items.Add("State", state);

            var fields = LoggingService.GetCommonLoggingFields(state);
            var logger = context.HttpContext.RequestServices.GetService<ILogger<ConsolesController>>();

            using (logger.BeginScope(fields))
            {
                await next();
            }
        }

        private IDispatcher GetDispatcher(ActionExecutingContext filterContext)
        {
            var authService = filterContext.HttpContext.RequestServices.GetService<AuthService>();
            var (companyId, personId) = authService.GetAuthInfoFromHttpContext(filterContext.HttpContext);

            var dispatcherFactory = filterContext.HttpContext.RequestServices.GetService<DispatcherFactory>();
            return dispatcherFactory.Create(companyId, personId);
        }
    }
}
