using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.Controllers.Dto;
using Confirmit.CatiInterviewer.Api.Logging;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.LookupInterview;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using Confirmit.CatiInterviewer.WorkflowEngine.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Swashbuckle.AspNetCore.Annotations;

namespace Confirmit.CatiInterviewer.Api.Controllers
{
    [Authorize]
    [ApiController]
    public class NotificationsConsoleController : ControllerBase
    {
        private readonly DispatcherFactory _dispatcherFactory;

        private readonly ILogger<NotificationsConsoleController> _logger;

        public NotificationsConsoleController(DispatcherFactory dispatcherFactory,
            ILogger<NotificationsConsoleController> logger)
        {
            _dispatcherFactory = dispatcherFactory;
            _logger = logger;
        }

        [Route("notifications/console/connection")]
        [HttpPut]
        [SwaggerResponse(200, "Ok")]
        public async Task<IActionResult> UpdateConnectionStatusAsync(UpdateConnectionStateNotificationData data)
        {
            using (_logger.BeginScope(LoggingFieldsProvider.GetNotificationsLoggingFields(data.CompanyId, data.PersonId)))
            {
                var dispatcher = _dispatcherFactory.Create(data.CompanyId, data.PersonId);

                await dispatcher.RaiseEventAsync(new UpdateConnectionStateEvent
                { ConnectionId = data.ConnectionId, Connected = data.Connected, MessageBrokerRoutingKey = data.MessageBrokerRoutingKey });
            }

            return Ok();
        }

        [Route("notifications/console/unreadMessageCount")]
        [HttpPut]
        [SwaggerResponse(200, "Ok")]
        public async Task<IActionResult> UpdateUnreadMessageCountAsync(UpdateUnreadMesssageCountData data)
        {
            using (_logger.BeginScope(LoggingFieldsProvider.GetNotificationsLoggingFields(data.CompanyId, data.PersonId)))
            {
                var dispatcher = _dispatcherFactory.Create(data.CompanyId, data.PersonId);

                await dispatcher.RaiseEventAsync(new UpdateUnreadMessageCountEvent());
            }

            return Ok();
        }
    }
}