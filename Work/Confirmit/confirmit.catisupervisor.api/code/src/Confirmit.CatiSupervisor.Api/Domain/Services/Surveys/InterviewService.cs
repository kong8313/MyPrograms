using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database.FilterModels;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database.Surveys;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey.CallManagement;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Confirmit.CatiSupervisor.Api.Infrastructure.ActivityEvents;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.NetCore.Cati.Framework.Services;
using Confirmit.NetCore.Cati.Framework.Services.Timezone;
using Confirmit.NetCore.Rest.Resource;
using Dapper;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Transactions;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.Surveys
{
    public class InterviewService
    {
        private readonly SurveysQueries _surveysQueries;
        private readonly InterviewsQueries _interviewQueries;
        private readonly CallQueries _callQueries;
        private readonly ITimezoneService _timezoneService;
        private readonly IUserInfoProvider _userInfoProvider;
        private readonly AppointmentQueries _appointmentQueries;
        private readonly ITaskQueries _taskQueries;
        private readonly InterviewersQueries _interviewersQueries;
        private readonly ISystemSettingsCache _systemSettingsCache;
        private readonly InterviewerActivityLogService _interviewerActivityLogService;
        private readonly LinkedInterviewProvider _linkedInterviewProvider;

        public InterviewService(
            SurveysQueries surveysQueries,
            InterviewsQueries interviewQueries,
            CallQueries callQueries,
            ITimezoneService timezoneService,
            IUserInfoProvider userInfoProvider,
            AppointmentQueries appointmentQueries,
            ITaskQueries taskQueries,
            InterviewersQueries interviewersQueries,
            ISystemSettingsCache systemSettingsCache,
            InterviewerActivityLogService interviewerActivityLogService,
            LinkedInterviewProvider linkedInterviewProvider)
        {
            _surveysQueries = surveysQueries;
            _interviewQueries = interviewQueries;
            _callQueries = callQueries;
            _timezoneService = timezoneService;
            _userInfoProvider = userInfoProvider;
            _appointmentQueries = appointmentQueries;
            _taskQueries = taskQueries;
            _interviewersQueries = interviewersQueries;
            _systemSettingsCache = systemSettingsCache;
            _interviewerActivityLogService = interviewerActivityLogService;
            _linkedInterviewProvider = linkedInterviewProvider;
        }

        public async Task<Interview> GetInterview(int companyId, string projectId, int interviewId)
        {
            var surveyId = await _surveysQueries.GetSurveyIdByProjectId(companyId, projectId);
            var interview = await _interviewQueries.GetInterview(companyId, surveyId, interviewId);

            if (interview != null)
            {
                interview.Call = await _callQueries.GetCall(companyId, surveyId, interviewId);
                var utcAndLocalTimes = await GetUtcAndLocalAppointmentTimes(surveyId, interview);
                interview.AppointmentTimeUtc = utcAndLocalTimes.Item1;
                interview.AppointmentTimeLocal = utcAndLocalTimes.Item2;
            }


            return interview;
        }

        private async Task<(DateTime?, DateTime?)> GetUtcAndLocalAppointmentTimes(int surveyId, Interview interview)
        {
            var appointment = await _appointmentQueries.GetNewlyCreatedAppointment(_userInfoProvider.CompanyId, surveyId, interview.Id);

            if (appointment == null)
            {
                return (null, null);
            }

            int tzid = appointment.Tzid.GetValueOrDefault();
            if (tzid == 0)
            {
                tzid = await _timezoneService.GetTimezoneIdOrDefaultCallCenterTimezoneId(
                    _userInfoProvider.CompanyId, interview.TimezoneId);
            }

            var localTime = await _timezoneService.ConvertTimeFromUtc(_userInfoProvider.CompanyId, tzid, appointment.Time);
            return (appointment.Time, localTime);
        }

        public IQueryable<InterviewsListItemOdata> GetInterviewsIQueryable(int companyId, int surveyId)
        {
            var filter = new InterviewsFilterModel() { SurveyId = surveyId };
            return _interviewQueries.GetInterviewsIQueryable(filter);
        }

        public async Task<ResourceCollection<InterviewsListItem>> GetInterviewsResourceCollection(
            int companyId,
            int pageSize, int page,
            InterviewsFilterModel filter)
        {
            using (var reader = await _interviewQueries.GetReaderWithPaging(companyId, pageSize, page, filter))
            {
                var data = GetFromReader(reader).ToList();
                var totalCount = await _interviewQueries.GetCount(companyId, filter);
                return new ResourceCollection<InterviewsListItem>()
                {
                    TotalCount = totalCount,
                    ItemCount = data.Count,
                    Items = data
                };
            }
        }

        public async IAsyncEnumerable<InterviewsListItem> GetInterviewsStream(int companyId, InterviewsFilterModel filter)
        {
            using (var reader = await _interviewQueries.GetReader(companyId, filter))
            {
                var data = GetFromReader(reader);
                foreach (var item in data)
                {
                    yield return item;
                }
            }
        }

        public async Task<int?> GetNumberOfCallsWithNonDefaultShiftType(int companyId, string projectId)
        {
            var survey = await _surveysQueries.GetSurveyByProjectId(companyId, projectId);
            if (survey == null)
            {
                return null;
            }

            return await _callQueries.GetNumberOfCallsWithNonDefaultShiftType(companyId, survey.Sid);
        }

        private IEnumerable<InterviewsListItem> GetFromReader(IDataReader reader)
        {
            var parser = reader.GetRowParser<InterviewsListItem>();

            while (reader.Read())
            {
                var interview = parser(reader);

                interview.TimeOfLastCall = interview.TimeOfLastCall?.ToUniversalTime();
                interview.AppointmentTime = interview.AppointmentTime?.ToUniversalTime();
                interview.AppointmentExpiration = interview.AppointmentExpiration?.ToUniversalTime();
                interview.TimeToCall = interview.TimeToCall?.ToUniversalTime();
                interview.ExpireTime = interview.ExpireTime?.ToUniversalTime();
                
                yield return interview;
            }
        }

        public async Task SetNextLinkedInterview(int companyId, string projectId, int interviewId, int interviewerId)
        {
            var activityEvent = new InterviewerActivityEvent(companyId, interviewerId);

            var assignmentListMode = (await _interviewersQueries.GetByIdAsync(interviewerId)).AssignmentsListMode;
            var surveyId = (await _surveysQueries.GetSurveyByProjectId(companyId, projectId)).Sid;
            using (var transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                var callId = await _taskQueries.SetNextInterviewForPerson(companyId, interviewerId, surveyId,
                    interviewId, assignmentListMode);

                if (callId.HasValue)
                {
                    await _taskQueries.UpdateLinkedCallId(companyId, interviewerId, callId);
                }

                transactionScope.Complete();
            }

            activityEvent.UpdateEventPropertiesFromTask(interviewerId, interviewId, surveyId, projectId);
            await _interviewerActivityLogService.SaveAsync(activityEvent);
        }

        public async Task SetNextLinkedInterviewToPrevious(int companyId, int interviewerId)
        {
            var task = await _taskQueries.GetByPerson(companyId, interviewerId);
            var activityEvent = new InterviewerActivityEvent(companyId, interviewerId);
            activityEvent.SetData(new { task.LinkedChain });

            if (!string.IsNullOrEmpty(task.LinkedChain))
            {
                var previousInterview = JsonConvert.DeserializeObject<List<LinkedChainItem>>(task.LinkedChain)
                    ?.LastOrDefault();

                if (previousInterview != null)
                {
                    var assignmentListMode = (await _interviewersQueries.GetByIdAsync(interviewerId)).AssignmentsListMode;
                    var timezoneId = await _timezoneService.GetDefaultCallCenterTimezoneId(companyId);
                    var fcdBehaviorType = _systemSettingsCache.Get<int>("FCD.BehaviorType", companyId, int.Parse);

                    using (var transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
                    {
                        int? callId = await _taskQueries.SetNextLinkedInterviewToPrevious(companyId, interviewerId,
                            previousInterview.SurveyId,
                            previousInterview.InterviewId, assignmentListMode);

                        if (callId.HasValue)
                        {
                            await _taskQueries.UpdateLinkedCallId(companyId, interviewerId, callId);
                        }

                        var newCallEntity = new BvSvySchedule
                        {
                            SurveySid = previousInterview.SurveyId,
                            InterviewId = previousInterview.InterviewId,
                            CallState = (int)CallState.InterviewInProgress,
                            ExpireTime = new DateTime(9999, 1, 1),
                            Priority = 1,
                            OldPriority = 0,
                            ShiftTypeId = (int)CallShiftType.None,
                            Type = (byte)CallTypes.Outbound
                        };

                        var newCallId = await _callQueries.AddCall(
                            companyId, newCallEntity, (int)CallOutcome.Connected, timezoneId, fcdBehaviorType);

                        await _taskQueries.UpdateLinkedCallId(companyId, interviewerId, newCallId);

                        transactionScope.Complete();
                    }
                }
            }

            var projectId = await _surveysQueries.GetProjectIdById(companyId, task.SurveySid);
            activityEvent.UpdateEventPropertiesFromTask(task, projectId);
            await _interviewerActivityLogService.SaveAsync(activityEvent);
        }

        public async Task<CatiInterview[]> GetInterviews(
            int companyId,
            string[] surveyList,
            string telephoneNumber,
            string respondentName,
            string filter,
            int interviewerId)
        {
            var activityEvent = new InterviewerActivityEvent(companyId, interviewerId);
            activityEvent.SetData(new { surveyList, telephoneNumber, respondentName, filter });

            var result = await _linkedInterviewProvider.Find(
                companyId, interviewerId, surveyList, telephoneNumber, respondentName, filter);

            var task = await _taskQueries.GetByPerson(companyId, interviewerId);
            var projectId = task != null ? await _surveysQueries.GetProjectIdById(companyId, task.SurveySid) : string.Empty;
            activityEvent.UpdateEventPropertiesFromTask(task, projectId);
            await _interviewerActivityLogService.SaveAsync(activityEvent);

            return result;
        }

        public async Task<CatiInterview[]> GetLinkedInterviews(int companyId, int interviewerId)
        {
            var task = await _taskQueries.GetByPerson(companyId, interviewerId);
            var activityEvent = new InterviewerActivityEvent(companyId, interviewerId);
            activityEvent.SetData(new { task.LinkedChain });

            CatiInterview[] interviews = await _linkedInterviewProvider.GetLinkedInterviews(companyId, task.LinkedChain);

            var projectId = await _surveysQueries.GetProjectIdById(companyId, task.SurveySid);
            activityEvent.UpdateEventPropertiesFromTask(task, projectId);
            await _interviewerActivityLogService.SaveAsync(activityEvent);

            return interviews;
        }
    }
}