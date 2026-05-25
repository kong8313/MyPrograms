using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.Controllers.Dto;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.CatiInterviewer.Api.DAL.Models;
using Confirmit.CatiInterviewer.Api.Logging;
using Confirmit.CatiInterviewer.Api.Services;
using Confirmit.CatiInterviewer.Api.Services.ActivityLogging;
using Confirmit.CatiInterviewer.Api.Services.Interfaces;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using Confirmit.CatiInterviewer.WorkflowEngine.Interfaces;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;
using Confirmit.CatiInterviewer.WorkflowEngine.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Swashbuckle.AspNetCore.Annotations;

namespace Confirmit.CatiInterviewer.Api.Controllers
{
    [Authorize(Policy = "TrustedSubsystemPolicy")]
    [ApiController]
    public class NotificationsController : ControllerBase
    {
        private readonly NotificationService _notificationService;
        private readonly IMessageBrokerService _messageBrokerService;
        private readonly DispatcherFactory _dispatcherFactory;
        private readonly IMonitoringQueries _monitoringQueries;
        private readonly ILogger<NotificationsController> _logger;
        private readonly IIvrService _ivrService;
        private readonly ActivityLoggerHelper _activityLoggerHelper;

        public NotificationsController(
            NotificationService notificationService,
            IMessageBrokerService messageBrokerService,
            DispatcherFactory dispatcherFactory,
            IMonitoringQueries monitoringQueries,
            ILogger<NotificationsController> logger, 
            IIvrService ivrService,
            ActivityLoggerHelper activityLoggerHelper)
        {
            _notificationService = notificationService;
            _messageBrokerService = messageBrokerService;
            _dispatcherFactory = dispatcherFactory;
            _monitoringQueries = monitoringQueries;
            _logger = logger;
            _ivrService = ivrService;
            _activityLoggerHelper = activityLoggerHelper;
        }

        [Route("notifications/schedule")]
        [HttpPut]
        [SwaggerResponse(200, "Ok")]
        public async Task<ActionResult> ScheduleAsync(NotificationData data)
        {
            using (_logger.BeginScope(LoggingFieldsProvider.GetNotificationsLoggingFields(data.CompanyId)))
            {
                await _notificationService.ScheduleCallForAllIdleWebConsolesOperationAsync(data.CompanyId);
                await _notificationService.CancelExpiredIvrTransfersAsync(data.CompanyId);
                await _ivrService.ExecutePeriodicalWork(data.CompanyId);
            }

            return Ok();
        }

        [Route("notifications/terminate")]
        [HttpPut]
        [SwaggerResponse(200, "Ok")]
        public async Task<ActionResult> TerminateAsync(TerminateNotificationData data)
        {
            using (_logger.BeginScope(LoggingFieldsProvider.GetNotificationsLoggingFields(data.CompanyId, data.PersonId)))
            {
                var dispatcher = _dispatcherFactory.Create(data.CompanyId, data.PersonId);
                var state = await dispatcher.GetAsync();

                _messageBrokerService.SendConsoleStateChangedNotification(data.CompanyId, data.PersonId, state?.ConnectionState?.MessageBrokerRoutingKey);

                // In case EnforceManualSelection setting is enabled otherwise does nothing
                await dispatcher.PersonService.SynchronizeTaskChoices(data.CompanyId, data.PersonId);
                if (data.MonitoringSessionId.HasValue)
                {
                    dispatcher.RecordingService.NotifySupervisorInterviewerLogout(data.CompanyId,
                        data.MonitoringSessionId.Value);
                }

                // Log forced logout activity
                _activityLoggerHelper.LogActivityNow(
                    ActivityEventType.InterviewerSessionForcedLogout,
                    ActivityEventNames.InterviewerSessionForcedLogout,
                    data.CompanyId,
                    data.PersonId,
                    new Dictionary<string, string>());
            }

            return Ok();
        }

        [Route("notifications/liveMonitoring")]
        [HttpPut]
        [SwaggerResponse(200, "Ok")]
        public async Task<IActionResult> UpdateLiveMonitoringStatusAsync(UpdateLiveMonitoringStateNotificationData data)
        {
            using (_logger.BeginScope(LoggingFieldsProvider.GetNotificationsLoggingFields(data.CompanyId, data.PersonId)))
            {
                PersonMonitoring record = null;

                if (data.LiveMonitoringStarted)
                {
                    record = await _monitoringQueries.GetMonitoringRecord(data.CompanyId, data.PersonId);

                    if (record == null)
                    {
                        _logger.LogError("Monitoring record does not exist");
                    }
                }

                var dispatcher = _dispatcherFactory.Create(data.CompanyId, data.PersonId);

                await dispatcher.RaiseEventAsync(new UpdateLiveMonitoringStateEvent
                { Started = data.LiveMonitoringStarted, SessionId = record?.SessionId });
            }

            return Ok();
        }

        [Route("notifications/transferFinish")]
        [HttpPut]
        [SwaggerResponse(200, "Ok")]
        public IActionResult UpdateTransferFinishAsync(TransferFinishNotificationData data)
        {
            using (_logger.BeginScope(LoggingFieldsProvider.GetNotificationsLoggingFields(data.CompanyId)))
            {
                _notificationService.ProcessTransferFinishNotification(data.CompanyId, data.SurveyId, data.InterviewId, data.TransferId);
            }

            return Ok();
        }

        [Route("notifications/automaticsurvey")]
        [HttpPut]
        [SwaggerResponse(200, "Ok")]
        public async Task<IActionResult> ChangeAutomaticSurveyAsync(ChangeAutomaticSurveyNotificationData data)
        {
            using (_logger.BeginScope(LoggingFieldsProvider.GetNotificationsLoggingFields(data.CompanyId, data.PersonId)))
            {
                var dispatcher = _dispatcherFactory.Create(data.CompanyId, data.PersonId);
                // In case user is logged in desktop console, we can't raise this event and get error.
                try
                {
                    await dispatcher.RaiseEventAsync(new ChangeAutomaticSurveyIntentEvent(data.NewSurveyId));
                }
                catch
                {
                }
            }

            return Ok();
        }

        [Route("notifications/newMessage")]
        [HttpPut]
        [SwaggerResponse(200, "Ok")]
        public async Task<IActionResult> SendNewMessage(NewOneWayMessageNotificationData data)
        {
            foreach (var personId in data.Ids)
            {
                using (_logger.BeginScope(LoggingFieldsProvider.GetNotificationsLoggingFields(data.CompanyId, personId)))
                {
                    var dispatcher = _dispatcherFactory.Create(data.CompanyId, personId);
                    await dispatcher.RaiseEventAsync(new NewMessageEvent() { Message = data.Message, SupervisorName = data.SupervisorName });
                }
            }

            return Ok();
        }
    }
}
