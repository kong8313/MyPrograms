using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.DAL.Models;
using Confirmit.CatiInterviewer.WorkflowEngine.State;

namespace Confirmit.CatiInterviewer.Api.DAL.Interfaces
{
    public interface IInterviewHistoryQueries
    {
        Task<int> InsertAsync(int companyId, InterviewHistory interviewHistory, DialHistory[] dialHistories, int? sessionId);

        Task<List<SurveyDescription>> GetWorkedOnSurveys(int companyId, int personId, DateTime startDate, DateTime endDate);

        Task<PersonalPerformanceMetrics> GetPersonalMetricsForInterviewer(int companyId, int persondId, int surveyId, DateTime startDate, DateTime endDate);
    }
}