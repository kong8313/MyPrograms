using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.DAL.Models;

namespace Confirmit.CatiInterviewer.Api.Services.Interfaces
{
    public interface IPerformanceMetricsService
    {
        Task<InterviewerPerformanceMetrics> GetInterviewerPerformanceMetrics(int companyId, int persondId, int? surveyId);
        Task<List<SurveyDescription>> GetSurveysWorkedOn(int companyId, int persondId);
    }
}
