using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.CatiInterviewer.Api.DAL.Models;
using Confirmit.CatiInterviewer.WorkflowEngine.State;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.Mocks
{
    public class MemoryInterviewHistoryQueries : IInterviewHistoryQueries
    {
        private readonly TestContext _context;

        public readonly List<(int CompanyId, InterviewHistory InterviewHistory, DialHistory[] DialHistories)> Histories =
            new List<(int, InterviewHistory, DialHistory[])>();

        public MemoryInterviewHistoryQueries(TestContext context)
        {
            _context = context;
        }

        public Task<int> InsertAsync(int companyId, InterviewHistory interviewHistory, DialHistory[] dialHistories, int? sessionId)
        {
            interviewHistory.Id = _context.GetNextId();
            var interview = _context.Interviews.Single(x => x.Value.Id == interviewHistory.InterviewId).Value;
            interviewHistory.SurveyId = interview.Survey.SurveyId;
            interviewHistory.DialType = (int)interview.Data.DialType;
            interviewHistory.SessionId = sessionId;

            Histories.Add((companyId, interviewHistory, dialHistories));
            return Task.FromResult(interviewHistory.Id);
        }

        public Task<List<SurveyDescription>> GetWorkedOnSurveys(int companyId, int personId, DateTime startDate, DateTime endDate)
        {
            throw new NotImplementedException();
        }

        public Task<PersonalPerformanceMetrics> GetPersonalMetricsForInterviewer(int companyId, int persondId, int surveyId, DateTime startDate, DateTime endDate)
        {
            throw new NotImplementedException();
        }

        public Task<InterviewHistory> GetLastAsync(int companyId, string projectId, int interviewId)
        {
            var survey = _context.Surveys.Values.Single(x => x.ProjectId == projectId);

            var result = Histories
                .Where(x => x.CompanyId == companyId &&
                            x.InterviewHistory.SurveyId == survey.SurveyId &&
                            x.InterviewHistory.InterviewId == interviewId)
                .Select(x => x.InterviewHistory)
                .OrderByDescending(x => x.FiredTime)
                .FirstOrDefault();
            return Task.FromResult(result);
        }
    }
}