using System;
using System.Threading.Tasks;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.CatiInterviewer.Api.Controllers.Dto.Notifications;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using Confirmit.CatiInterviewer.WorkflowEngine.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Swashbuckle.AspNetCore.Annotations;
using Confirmit.CatiInterviewer.Api.Logging;
using Newtonsoft.Json;

namespace Confirmit.CatiInterviewer.Api.Controllers
{
    [Authorize(Policy = "TrustedSubsystemPolicy")]
    [ApiController]
    public class DialerNotificationsController : ControllerBase
    {
        private readonly ILogger<DialerNotificationsController> _logger;
        private readonly DispatcherFactory _dispatcherFactory;
        private readonly IPersonQueries _personQueries;

        public DialerNotificationsController(
            ILogger<DialerNotificationsController> logger,
            DispatcherFactory dispatcherFactory,
            IPersonQueries personQueries)
        {
            _logger = logger;
            _dispatcherFactory = dispatcherFactory;
            _personQueries = personQueries;
        }

        [Route("notifications/dialerevents/calloutcome")]
        [HttpPut]
        [SwaggerResponse(200, "Ok")]
        public async Task<IActionResult> CallOutcomeAsync(CallOutcomeNotificationData data)
        {
            using (_logger.BeginScopeWithFields(
                       LoggingFieldsProvider.GetDilerNotificationsLoggingFields(data.CompanyId, data.PersonId,
                           data.DialerId, data.CampaignId, data.CallId)).WithContext(HttpContext))
            {
                var dispatcher = _dispatcherFactory.Create(data.CompanyId, data.PersonId);

                var childEvent = new CallOutcomeEvent(data.DialerId, data.TenantId, data.CampaignId, data.ContactId,
                    data.CallId, data.CallOutcome, data.DialerCallerId, data.RingTime, data.CallOutcomeMetadata);
                await dispatcher.RaiseEventAsync(new NotificationEvent(data.Id, childEvent));
            }
            return Ok();
        }

        [Route("notifications/dialerevents/agentstate")]
        [HttpPut]
        [SwaggerResponse(200, "Ok")]
        public async Task<IActionResult> AgentStateAsync(AgentStateNotificationData data)
        {
            using (_logger.BeginScopeWithFields(LoggingFieldsProvider.GetDilerNotificationsLoggingFields(data.CompanyId, data.PersonId, data.DialerId, data.CampaignId)).WithContext(HttpContext))
            {
                var dispatcher = _dispatcherFactory.Create(data.CompanyId, data.PersonId);
                var childEvent = new AgentStateEvent(data.DialerId, data.CampaignId, data.AgentState);
                await dispatcher.RaiseEventAsync(new NotificationEvent(data.Id, childEvent));
            }
            return Ok();
        }

        [Route("notifications/dialerevents/screenpop")]
        [HttpPut]
        [SwaggerResponse(200, "Ok")]
        public async Task<IActionResult> ScreenPopAsync(ScreenPopNotificationData data)
        {
            using (_logger.BeginScopeWithFields(LoggingFieldsProvider.GetDilerNotificationsLoggingFields(data.CompanyId, data.PersonId, data.DialerId, data.CampaignId, data.CallId)).WithContext(HttpContext))
            {
                var dispatcher = _dispatcherFactory.Create(data.CompanyId, data.PersonId);

                var childEvent = new ScreenPopEvent(data.DialerId, data.CustomerId, data.CampaignId, data.ContactId, data.CallId, data.CallDialingMode);
                await dispatcher.RaiseEventAsync(new NotificationEvent(data.Id, childEvent));
            }
            return Ok();
        }

        [Route("notifications/dialerevents/calldroppedbyrespondent")]
        [HttpPut]
        [SwaggerResponse(200, "Ok")]
        public async Task<IActionResult> CallDroppedByRespondentAsync(CallDroppedByRespondentNotificationData data)
        {
            using (_logger.BeginScopeWithFields(LoggingFieldsProvider.GetDilerNotificationsLoggingFields(data.CompanyId, data.PersonId, data.DialerId, data.CampaignId, data.CallId)).WithContext(HttpContext))
            {
                var dispatcher = _dispatcherFactory.Create(data.CompanyId, data.PersonId);

                var childEvent = new CallDroppedByRespondentEvent(data.DialerId, data.CampaignId, data.CallId);
                await dispatcher.RaiseEventAsync(new NotificationEvent(data.Id, childEvent));
            }
            return Ok();
        }
        
        [Route("notifications/dialerevents/ivrsubmit")]
        [HttpPut]
        [SwaggerResponse(200, "Ok")]
        public async Task<IActionResult> IvrSubmitAsync(IvrSubmitNotificationData data)
        {
            using (_logger.BeginScopeWithFields(LoggingFieldsProvider.GetDilerNotificationsLoggingFields(data.CompanyId, data.PersonId, data.DialerId, data.CampaignId)).WithContext(HttpContext))
            {
                var dispatcher = _dispatcherFactory.Create(data.CompanyId, data.PersonId);

                var childEvent = new IvrSubmitEvent(data.DialerId, data.CampaignId, data.PersonId, data.Variables);
                await dispatcher.RaiseEventAsync(new NotificationEvent(data.Id, childEvent));
            }
            return Ok();
        }
        
        [Route("notifications/dialerevents/customivrinterviewend")]
        [HttpPut]
        [SwaggerResponse(200, "Ok")]
        public async Task<IActionResult> CustomIvrInterviewEnd(CustomIvrInterviewEndNotificationData data)
        {
            using (_logger.BeginScopeWithFields(LoggingFieldsProvider.GetDilerNotificationsLoggingFields(data.CompanyId, data.PersonId, data.DialerId, data.CampaignId, data.CallId)).WithContext(HttpContext))
            {
                var dispatcher = _dispatcherFactory.Create(data.CompanyId, data.PersonId);

                var childEvent = new CustomIvrInterviewEndEvent(data.DialerId, data.CampaignId, data.PersonId, data.InterviewId, data.CallId, data.CallOutcome);
                await dispatcher.RaiseEventAsync(new NotificationEvent(data.Id, childEvent));
            }
            return Ok();
        }

        [Route("notifications/dialerevents/transferstate")]
        [HttpPut]
        [SwaggerResponse(200, "Ok")]
        public async Task<IActionResult> TransferStateAsync(TransferStateNotificationData data)
        {

            var evt = new TransferStateEvent()
            {
                DialerId = data.DialerId,
                TransferId = data.TransferId,
                ConnectionState = data.ConnectionState,
                Initiator = data.Initiator,
                Target = data.Target,
                Respondent = data.Respondent
            };

            if (data.Initiator.ParticipantType == ParticipantType.Agent)
            {
                var person = await _personQueries.TryGetActiveWebPersonByNameAsync(data.CompanyId, data.Initiator.Resource);
                if (person != null)
                {
                    using (_logger.BeginScopeWithFields(LoggingFieldsProvider.GetDilerTransferStateLoggingFields(data.CompanyId, person.Id, data.DialerId, data.TransferId)).WithContext(HttpContext))
                    {
                        var dispatcher = _dispatcherFactory.Create(data.CompanyId, person.Id);
                        await dispatcher.RaiseEventAsync(evt);
                    }
                }
            }

            if (data.Target.ParticipantType == ParticipantType.Agent)
            {
                var person = await _personQueries.TryGetActiveWebPersonByNameAsync(data.CompanyId, data.Target.Resource);
                if (person != null)
                {
                    using (_logger.BeginScopeWithFields(LoggingFieldsProvider.GetDilerTransferStateLoggingFields(data.CompanyId, person.Id, data.DialerId, data.TransferId)).WithContext(HttpContext))
                    {
                        var dispatcher = _dispatcherFactory.Create(data.CompanyId, person.Id);
                        await dispatcher.RaiseEventAsync(evt);
                    }
                }
            }
            return Ok();
        }
    }
}
