using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.CatiInterviewer.Api.DAL.Models;
using Dapper;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.Mocks
{
    public class MemoryInterviewQueries : IInterviewQueries
    {
        private readonly TestContext _context;
        private readonly MemoryCallQueries _memoryCallQueries;
        public int LinkedInterviewSessionId = 0;

        public MemoryInterviewQueries(TestContext context,
            MemoryCallQueries memoryCallQueries)
        {
            _context = context;
            _memoryCallQueries = memoryCallQueries;
            foreach (var interview in context.Interviews.Values.OrderBy(x => x.Tag))
            {
                AddInterview(interview);
            }
        }

        public List<Interview> Interviews { get; set; } = new List<Interview>();
        public Dictionary<string, RespondentStub> Respondents { get; set; } = new Dictionary<string, RespondentStub>();

        public Task<Interview> GetAsync(int companyId, int surveyId, int interviewId)
        {
            Interview result = null;

            if (companyId == _context.Company.Id)
            {
                result = Interviews.SingleOrDefault(interview =>
                    interview.InterviewId == interviewId
                    && interview.SurveyId == surveyId);
            }

            return Task.FromResult(result);
        }

        public Task<DataTable> GetSurveyInterviews(int companyId, int surveyId, int personId, AssignmentListMode personAssignmentMode, int dialTypeId,
            List<string> searchableColumnNames, string filterQuery, DynamicParameters filterParams, int? interviewsCountShownInManualMode,
            bool orderByPriority, bool useRandomization, int randomizationPoolSize, bool manualCallsInsideShiftOnly)
        {
            throw new NotImplementedException();
        }

        internal void AddInterview(InterviewRef interview)
        {
            var surveyId = interview.Survey.SurveyId;
            var newInterview = new Interview()
            {
                SID = "SID." + interview.Tag,
                InterviewId = interview.Id,
                SurveyId = surveyId,
                TimezoneId = string.IsNullOrEmpty(interview.Data.TimeZoneId) ? 1 : int.Parse(interview.Data.TimeZoneId),
                RespondentName = interview.Data.RespondentName,
                PhoneNumber = interview.Data.TelephoneNumber,
                DialingMode = interview.Data.DialingMode
            };

            Interviews.Add(newInterview);
            Respondents[interview.Tag] = new RespondentStub(interview.Id);
            _memoryCallQueries.AddCall(interview);
        }

        internal int? AddInterview(string surveyTag, Confirmit.NetCore.Cati.TestFramework.Data.Interview interview)
        {
            var survey = _context.Surveys[surveyTag];
            var id = _context.Interviews.Values.Select(x => x.Id).DefaultIfEmpty().Max() + 1;
            var interviewRef = new InterviewRef(survey, id, interview);
            _context.Interviews[interviewRef.Tag] = interviewRef;
            AddInterview(interviewRef);
            return id;
        }

        internal void RemoveCallForInterview(string interviewTag)
        {
            _memoryCallQueries.DeleteCallForInterview(interviewTag);

        }

        public Task<int> IncrementCallAttemptCount(string projectId, int interviewId)
        {
            var interview = _context.Interviews.Values.Single(x => x.Survey.ProjectId == projectId && x.Id == interviewId);
            var respondent = Respondents[interview.Tag];

            respondent.CallAttempt++;
            respondent.TotalAttempt++;

            Respondents[interview.Tag] = respondent;

            return Task.FromResult(respondent.CallAttempt);
        }

        public Task<int> GetCallAttemptCount(string projectId, int interviewId)
        {
            var interview = _context.Interviews.Values.Single(x => x.Survey.ProjectId == projectId && x.Id == interviewId);
            var respondent = Respondents[interview.Tag];
            
            return Task.FromResult(respondent.CallAttempt);
        }

        public Task<int> GetNextLinkedInterviewSessionId(int companyId)
        {
            LinkedInterviewSessionId++;
            return Task.FromResult(LinkedInterviewSessionId);
        }

        public Task SetInterviewStatusToBlacklist(int companyId, int surveyId, int interviewId)
        {
            var interview = Interviews.SingleOrDefault(x => x.InterviewId == interviewId && x.SurveyId == surveyId);
            if (interview != null)
            {
                interview.TransientState = CallOutcome.Blacklist;
            }

            return Task.CompletedTask;
        }

        public Task SetCallStateAsToBeDeleted(int companyId, int surveyId, int interviewId)
        {
            _memoryCallQueries.Calls.Single(x => x.Value.InterviewId == interviewId && x.Value.SurveyId == surveyId)
                .Value.CallState = CallState.ToBeDeleted;
            return Task.CompletedTask;
        }

        public Task<(int?, string)> GetItsAndStatusFromSurvey(string projectId, int interviewId)
        {
            var interview = _context.Interviews.Values.Single(x => x.Survey.ProjectId == projectId && x.Id == interviewId);
            var respondent = Respondents[interview.Tag];
            return Task.FromResult((respondent.Its, respondent.Status));
        }

        public Task<Dictionary<string, string>> GetCustomFieldsFromRespondentBatch(string projectId, int interviewId, List<string> fieldNames)
        {
            throw new NotImplementedException();
        }
    }
}
