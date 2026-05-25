using System;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.DAL;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.CatiInterviewer.Api.DAL.Models;
using Confirmit.CatiInterviewer.Api.Services.Interfaces;
using Confirmit.CatiInterviewer.WorkflowEngine.Interfaces;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;
using Confirmit.CatiInterviewer.WorkflowEngine.State;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.NetCore.Cati.Framework.Services;

namespace Confirmit.CatiInterviewer.Api.Services
{
    public class HistoryService : IHistoryService
    {
        private readonly IInterviewHistoryQueries _interviewHistoryQueries;
        private readonly ITimeBreaksHistoryQueries _timeBreaksHistoryQueries;
        private readonly IPersonSessionHistoryQueries _personSessionHistoryQueries;
        private readonly IHistoryCustomFieldsService _historyCustomFieldsService;
        private readonly ISystemSettingsCache _systemSettingsCache;

        public HistoryService(IInterviewHistoryQueries interviewHistoryQueries,
            ITimeBreaksHistoryQueries timeBreaksHistoryQueries,
            IPersonSessionHistoryQueries personSessionHistoryQueries,
            ISystemSettingsCache systemSettingsCache,
            IHistoryCustomFieldsService historyCustomFieldsService)
        {
            _interviewHistoryQueries = interviewHistoryQueries;
            _timeBreaksHistoryQueries = timeBreaksHistoryQueries;
            _personSessionHistoryQueries = personSessionHistoryQueries;
            _systemSettingsCache = systemSettingsCache;
            _historyCustomFieldsService = historyCustomFieldsService;
        }

        public async Task<int> AddLoginRecord(PersonInfo person)
        {
            return await _personSessionHistoryQueries.InsertStartSessionAsync(person.CompanyId, person.CallCenterId,
                person.Id, person.DialType, person.Name);
        }

        public async Task AddLogoutRecord(int? sessionId)
        {
            if (sessionId == null)
                throw new ArgumentNullException(nameof(sessionId));

            await _personSessionHistoryQueries.InsertStopSessionAsync(sessionId.Value);
        }

        public async Task<int> AddCompleteInterviewRecord(PersonInfo person,
            DateTime interviewCompleteTime,
            int waitingDurationSeconds,
            int displayTimeMilliseconds,
            int interviewDurationSeconds,
            int openEndReviewDurationSeconds,
            int? previewDurationSeconds,
            int connectedTimeSeconds,
            int wrapTimeSeconds,
            InterviewInfo interview,
            string projectId,
            int its,
            int? appointmentId,
            int? linkedInterviewSessionId,
            int? callAttemptNumber,
            DialHistory[] dialHistories,
            DialType dialType,
            int? sessionId)
        {
            if (!bool.Parse(_systemSettingsCache.Get("Console.IncludeOpenEndReviewTimeInInterviewDuration", person.CompanyId, "True")))
            {
                interviewCompleteTime = interviewCompleteTime.AddSeconds(-openEndReviewDurationSeconds);
                interviewDurationSeconds -= openEndReviewDurationSeconds;
            }
            
            var customFields = await _historyCustomFieldsService.GetCustomFields(projectId, interview.InterviewId, person.CompanyId);

            var history = new InterviewHistory() {
                SurveyId = interview.SurveyId,
                InterviewId = interview.InterviewId,
                TelephoneNumber = interview.PhoneNumber,
                CallCenterID = person.CallCenterId,
                PersonSID = person.Id,
                ITS = (short)its,

                FiredTime = interviewCompleteTime, //stateTimes.LastInterviewCompleteTime.Value,
                WaitingTime = waitingDurationSeconds, //(int)stateTimes.LastWaitingTime.TotalSeconds,
                Duration = interviewDurationSeconds, //(int)stateTimes.LastInterviewingTime.TotalSeconds,
                OpenEndReviewDuration = openEndReviewDurationSeconds, //(int)stateTimes.LastOpenendReviewDuration.TotalSeconds,
                DisplayTime = displayTimeMilliseconds,
                PreviewTime = previewDurationSeconds,
                ConnectedTime = connectedTimeSeconds,
                WrapTime = wrapTimeSeconds,
                AppointmentID = appointmentId,
                LinkedInterviewSessionId = linkedInterviewSessionId,

                RoleID = 2, //Interviewer,
                ConfirmitDuration = 0,
                BatchId = 0,
                DialType = (int)dialType,
                CallAttemptNumber = callAttemptNumber
            };

            foreach (var customField in customFields)
            {
                switch (customField.Id)
                {
                    case 1:
                        history.Custom1 = customField.Value;
                        break;
                    case 2:
                        history.Custom2 = customField.Value;
                        break;
                    case 3:
                        history.Custom3 = customField.Value;
                        break;
                    case 4:
                        history.Custom4 = customField.Value;
                        break;
                    case 5:
                        history.Custom5 = customField.Value;
                        break;
                }
            }

            return await _interviewHistoryQueries.InsertAsync(person.CompanyId, history, dialHistories, sessionId);
        }

        public async Task AddBreakStartedRecord(PersonInfo person, int surveyId, int breakTypeId, int? sessionId)
        {
            await _timeBreaksHistoryQueries.StartInterviewerBreakAsync(person.CompanyId, person.Id, person.CallCenterId,
                surveyId, breakTypeId, person.DialType, sessionId);
        }

        public async Task AddBreakFinishedRecord(PersonInfo person)
        {
            await _timeBreaksHistoryQueries.FinishInterviewerBreakAsync(person.CompanyId, person.Id);
        }
    }
}
