using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database.Surveys;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api;

namespace Confirmit.CatiSupervisor.Api.Domain.Services
{
    public class LiveMonitoringService : ILiveMonitoringService
    {
        private readonly SurveysQueries _surveysQueries;
        
        public LiveMonitoringService(SurveysQueries surveysQueries)
        {
            _surveysQueries = surveysQueries;
        }

        public async Task<bool> IsLiveMonitoringEnabled(int companyId, InterviewerActivityData interviewerActivityData)
        {
            if (interviewerActivityData.ProjectId == null)
            {
                return true;
            }

            var survey = await _surveysQueries.GetSurveyByProjectId(companyId, interviewerActivityData.ProjectId);

            return survey != null && survey.IsLiveMonitoringEnabled == true ||
                   interviewerActivityData.Context.IsLiveMonitoringEnabled.GetValueOrDefault() == true;
        }
    }
}