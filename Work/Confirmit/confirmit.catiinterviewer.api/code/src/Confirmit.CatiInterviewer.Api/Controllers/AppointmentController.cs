using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.Common.Enums;
using Confirmit.CatiInterviewer.Api.Controllers.Dto;
using Confirmit.CatiInterviewer.Api.Logging;
using Confirmit.CatiInterviewer.Api.Services;
using Confirmit.CatiInterviewer.Api.Services.ActivityLogging;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Interviewing;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using Confirmit.CatiInterviewer.WorkflowEngine.Interfaces;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;
using Confirmit.CatiInterviewer.WorkflowEngine.Services;
using Confirmit.CatiInterviewer.WorkflowEngine.State;
using Confirmit.NetCore.Cati.Framework.Services.Timezone;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace Confirmit.CatiInterviewer.Api.Controllers
{
    [Authorize(Policy = "CatiInterviewerPolicy")]
    [ApiController]
    public class AppointmentController : ControllerBase
    {
        private readonly AuthService _authService;
        private readonly AppointmentService _appointmentService;
        private readonly DispatcherFactory _dispatcherFactory;
        private readonly ITimezoneService _timezoneService;
        private readonly ActivityLoggerHelper _activityLoggerHelper;
        public AppointmentController(
            AuthService authService,
            AppointmentService appointmentService,
            DispatcherFactory dispatcherFactory,
            ITimezoneService timezoneService,
            ActivityLoggerHelper activityLoggerHelper)
        {
            _authService = authService;
            _appointmentService = appointmentService;
            _dispatcherFactory = dispatcherFactory;
            _timezoneService = timezoneService;
            _activityLoggerHelper = activityLoggerHelper;
        }

        [Route("consoles/current/appointments/current")]
        [HttpGet]
        [SwaggerResponse(200, "Ok, interview appointment.")]
        [LoggingScope]
        public async Task<ActionResult<AppointmentData>> GetInterviewAppointment()
        {
            var state = await GetConsoleState();

            if (state == null)
                return Unauthorized();

            if (!(state.ActiveOperation() is InterviewingOperationController.State operationState))
                return BadRequest(new MessageData { Message = MessageCode.InterviewNotFound });

            var capture = _activityLoggerHelper.StartCapture(
                ActivityEventType.InterviewAppointmentFetched,
                ActivityEventNames.InterviewAppointmentFetched,
                state.Person.CompanyId,
                state.Person.Id,
                operationState.Survey.Id,
                operationState.Survey.ProjectId,
                null,
                operationState.Interview.InterviewId);

            var result = await _appointmentService.GetInterviewAppointmentAsync(
                state.Person.CompanyId,
                operationState.Survey.ProjectId, 
                operationState.Interview);

            capture
                .WithDetail("HasAppointment", (result != null).ToString())
                .Save();

            return Ok(result);
        }

        [Route("consoles/current/appointments/current")]
        [HttpPut]
        [SwaggerResponse(204, "Appointment has been created.")]
        [SwaggerResponse(400, "Bad request.")]
        [LoggingScope]
        public async Task<IActionResult> InsertOrUpdateAppointment(NewAppointmentData data, bool allowOutsideShift)
        {
            var dispatcher = GetDispatcher();
            var state = await GetConsoleState();

            if (state == null)
                return Unauthorized();

            if (!(state.ActiveOperation() is InterviewingOperationController.State operationState))
                return BadRequest(new MessageData { Message = MessageCode.InterviewNotFound });

            var enableTimeZoneAdjustment = state.Settings.EnableAppointmentTimeZoneAdjustment;

            var validateResult = await _appointmentService.ValidateAppointment(data, state.Person.CompanyId, enableTimeZoneAdjustment);
            if (validateResult != ValidateAppointmentMessage.Success)
                return MessagesToResponseConverter.ToResponse(validateResult);

            var shiftMatching = await _appointmentService.GetExactShiftMatching(state.Person.CompanyId,
                operationState.Survey.ProjectId, operationState.Interview, data);
            if (!allowOutsideShift && !shiftMatching)
                //Appointment is not allowed outside shift and it isn't exact shift matched
                return BadRequest(new MessageData { Message = MessageCode.IsNotInShift});
           
            var appointment = await _appointmentService.InsertOrUpdateAsync(state.Person.CompanyId, operationState.Interview, data, enableTimeZoneAdjustment);

            var operation = (InterviewingOperationController.State)state.ActiveOperation();

            var timeZone = await _timezoneService.GetTimezoneInfo(state.Person.CompanyId, appointment.TimeZoneId.Value);
            var bias = await _timezoneService.GetDifferenceFromUtc(state.Person.CompanyId, appointment.TimeZoneId.Value, appointment.Time);

            var appointmentInfo = new AppointmentInfo
            {
                Id = appointment.Id,
                AppointmentDateTime = appointment.Time,
                ExpirationDateTime = appointment.ExpTime,
                InterviewId = appointment.InterviewId,
                OutsideShift = !shiftMatching,
                ProjectId = operation.Survey.ProjectId,
                TimeZoneId = appointment.TimeZoneId,
                TimezoneDisplayName = timeZone.DisplayName,
                TimezoneDifference = Convert.ToInt32(bias.TotalMinutes),
            };

            await dispatcher.RaiseEventAsync(new UpdateAppointmentEvent {Appointment = appointmentInfo});

            return NoContent();
        }

        [Route("consoles/current/appointments")]
        [HttpGet]
        [SwaggerResponse(200, "Ok, interview appointment.")]
        [SwaggerResponse(401, "Unauthorized, console/task entity doesn't exist")]
        [LoggingScope]
        public async Task<ActionResult<AppointmentData>> GetAllAppointmentList()
        {
            var state = await GetConsoleState();

            if (state == null)
                return Unauthorized();

            var capture = _activityLoggerHelper.StartCapture(
                ActivityEventType.InterviewerAppointmentsListFetched,
                ActivityEventNames.InterviewerAppointmentsListFetched,
                state.Person.CompanyId,
                state.Person.Id);

            var result = await _appointmentService.GetAllAppointmentListAsync(state.Person.CompanyId, state.Person.Id);

            capture
                .WithDetail("AppointmentsCount", result.Count().ToString())
                .Save();

            return Ok(result);
        }

        private async Task<ConsoleState> GetConsoleState()
        {
            return (ConsoleState)HttpContext.Items["State"] ?? await GetDispatcher().GetAsync();
        }

        private IDispatcher GetDispatcher()
        {
            var (companyId, personId) = _authService.GetAuthInfoFromHttpContext(HttpContext);

            return _dispatcherFactory.Create(companyId, personId);
        }
    }
}
