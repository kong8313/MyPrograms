using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.Common.Enums;
using Confirmit.CatiInterviewer.Api.Controllers.Dto;
using Confirmit.CatiInterviewer.Api.DAL;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.CatiInterviewer.Api.DAL.Models;
using Confirmit.CatiInterviewer.Api.Services.Interfaces;
using Confirmit.CatiInterviewer.Api.Services.Retry;
using Confirmit.CatiInterviewer.WorkflowEngine.Interfaces;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;
using Confirmit.NetCore.Cati.Framework.Repositories.SystemSettings;
using Confirmit.NetCore.Cati.Framework.Services;
using Confirmit.NetCore.Cati.Framework.Services.Timezone;
using Microsoft.Extensions.Logging;

namespace Confirmit.CatiInterviewer.Api.Services
{
    public class AppointmentService
    {
        private readonly IAppointmentQueries _appointmentQueries;
        private readonly IMultimodeServiceFactory _multimodeServiceFactory;
        private readonly ITimezoneService _timezoneService;
        private readonly ITimeService _timeService;
        private readonly ISystemSettingsCache _systemSettingsCache;
        private readonly ILogger<AppointmentService> _logger;
        private readonly WebServiceRetryCaller _webServiceRetryCaller;
        private readonly ITimezoneQueries _timezoneQueries;

        public AppointmentService(
            IAppointmentQueries appointmentQueries,
            IMultimodeServiceFactory multimodeServiceFactory,
            ITimezoneService timezoneService,
            ITimeService timeService,
            ISystemSettingsCache systemSettingsCache,
            ILogger<AppointmentService> logger,
            WebServiceRetryCaller webServiceRetryCaller,
            ITimezoneQueries timezoneQueries)
        {
            _appointmentQueries = appointmentQueries;
            _multimodeServiceFactory = multimodeServiceFactory;
            _timezoneService = timezoneService;
            _timeService = timeService;
            _systemSettingsCache = systemSettingsCache;
            _logger = logger;
            _webServiceRetryCaller = webServiceRetryCaller;
            _timezoneQueries = timezoneQueries;
        }

        public async Task<ValidateAppointmentMessage> ValidateAppointment(NewAppointmentData data, int companyId, bool enableTimeZoneAdjustment)
        {
            if (data.AppointmentDateTime.ToUniversalTime() <= _timeService.GetUtcNow())
            {
                _logger.LogWarning(
                    $"Validate appointment failed. AppointmentDateTime [utc: {data.AppointmentDateTime.ToUniversalTime()}] less current time.");
                return ValidateAppointmentMessage.InvalidAppointmentDateTime;
            }

            if (data.ExpirationDateTime != null &&
                data.ExpirationDateTime?.ToUniversalTime() <= data.AppointmentDateTime.ToUniversalTime())
            {
                _logger.LogWarning(
                    $"Validate appointment failed. ExpirationDateTime [utc: {data.ExpirationDateTime?.ToUniversalTime()}] less AppointmentDateTime [utc: {data.AppointmentDateTime.ToUniversalTime()}].");
                return ValidateAppointmentMessage.InvalidExpirationDateTime;
            }

            if (enableTimeZoneAdjustment && data.TimeZoneId != null)
            {
                var timeZone = await _timezoneQueries.GetById(companyId, data.TimeZoneId.Value);

                if (timeZone == null)
                {
                    _logger.LogWarning(
                    $"Validate appointment failed. Time zone with Id {data.TimeZoneId} does not exist in the database.");
                    return ValidateAppointmentMessage.InvalidTimeZoneId;
                }
            }

            return ValidateAppointmentMessage.Success;
        }

        public async Task<Appointment> InsertOrUpdateAsync(int companyId, InterviewInfo interview, NewAppointmentData data, bool enableTimeZoneAdjustment)
        {
            await _appointmentQueries.TryDeleteActiveBySurveyAndInterviewAsync(companyId, interview.SurveyId, interview.InterviewId);

            var appointment = await GetNewAppointment(companyId, interview, data, enableTimeZoneAdjustment);
            var appointmentId = await _appointmentQueries.InsertAsync(companyId, appointment);
            appointment.Id = appointmentId;

            return appointment;
        }

        public async Task<bool> GetExactShiftMatching(int companyId, string projectId, InterviewInfo interview, NewAppointmentData data)
        {
            var dateTime = data.AppointmentDateTime.ToUniversalTime();

            return await GetExactShiftMatching(companyId, projectId, dateTime, interview);
        }

        private async Task<bool> GetExactShiftMatching(int companyId, string projectId, DateTime dateTime, InterviewInfo interview)
        {
            var timezoneId = await GetTimezoneIdOrDefault(companyId, interview.TimezoneId);

            var service = _multimodeServiceFactory.CreateManagementService(companyId);
            return await _webServiceRetryCaller.CallAsync(
                async () => await service.IsTimeInShiftAsync(projectId, timezoneId, dateTime),
                nameof(service.IsTimeInShiftAsync));
        }

        public async Task<AppointmentData> GetInterviewAppointmentAsync(int companyId, string projectId, InterviewInfo interview)
        {
            var appointment =
                (await _appointmentQueries.GetActiveBySurveyAndInterviewAsync(companyId, interview.SurveyId, interview.InterviewId))
                .FirstOrDefault();

            return await GetAppointmentDataAsync(companyId, projectId, interview, appointment);
        }

        public async Task<IEnumerable<AppointmentData>> GetAllAppointmentListAsync(int companyId, int personId)
        {
            var appointments = await _appointmentQueries.GetAllAsync(companyId, personId);
            var result = new List<AppointmentData>();

            foreach (var appointment in appointments)
            {
                var timeZone = await _timezoneService.GetTimezoneInfo(companyId, appointment.TZID.Value);
                result.Add(new AppointmentData()
                {
                    Id = appointment.ID.Value,
                    InterviewId = appointment.InterviewSID.Value,
                    ProjectId = appointment.ProjectID,
                    ProjectName = appointment.projectName,
                    AppointmentDateTime = appointment.Time.Value,
                    ExpirationDateTime = appointment.ExpTime,
                    AppointmentDateTimeForRespondent = (await _timezoneService.ConvertTimeFromUtc(companyId, appointment.TZID.Value, appointment.Time.Value)),
                    TimezoneDisplayName = timeZone.DisplayName,
                });
            }

            return result;
        }

        private async Task<AppointmentData> GetAppointmentDataAsync(int companyId, string projectId, InterviewInfo interview, Appointment appointment)
        {
            if (appointment == null)
                return null;

            var shiftMatching = await GetExactShiftMatching(companyId, projectId, appointment.Time, interview);
            var timeZone = await _timezoneService.GetTimezoneInfo(companyId, appointment.TimeZoneId.Value);
            var bias = await _timezoneService.GetDifferenceFromUtc(companyId, appointment.TimeZoneId.Value, appointment.Time);

            return new AppointmentData
            {
                Id = appointment.Id,
                ProjectId = projectId,
                InterviewId = appointment.InterviewId,
                AppointmentDateTime = appointment.Time,
                ExpirationDateTime = appointment.ExpTime,
                State = appointment.State,
                OutsideShift = !shiftMatching,
                TimeZoneId = appointment.TimeZoneId,
                TimezoneDisplayName = timeZone.DisplayName,
                TimezoneDifference = Convert.ToInt32(bias.TotalMinutes),
            };
        }

        private async Task<Appointment> GetNewAppointment(int companyId, InterviewInfo interview,
            NewAppointmentData data, bool enableTimeZoneAdjustment)
        {
            var timezoneId = await GetTimezoneIdOrDefault(companyId, interview.TimezoneId);
            if (enableTimeZoneAdjustment)
            {
                timezoneId = data.TimeZoneId ?? timezoneId;
            }
            return new Appointment
            {
                SurveyId = interview.SurveyId,
                InterviewId = interview.InterviewId,
                Time = data.AppointmentDateTime.ToUniversalTime(),
                ExpTime = data.ExpirationDateTime?.ToUniversalTime(),
                TimeZoneId = timezoneId,
                State = 0 //new appointment state
            };
        }

        private async Task<int> GetTimezoneIdOrDefault(int companyId, int timeZoneId)
        {
            return timeZoneId == 0
                ? await _timezoneService.GetDefaultCallCenterTimezoneId(companyId)
                : timeZoneId;
        }
    }
}